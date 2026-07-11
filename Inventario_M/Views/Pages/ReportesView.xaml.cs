using Inventario_M.Services;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Inventario_M.Views.Pages
{
    public partial class ReportesView : UserControl
    {
        private ReporteService _service = new ReporteService();

        public ReportesView()
        {
            InitializeComponent();
            Cargar("dia");
        }
        private List<VentaAgrupada> _ventas = new List<VentaAgrupada>();
        private void Cargar(string tipo)
        {

            _ventas = _service.ObtenerVentasAgrupadas(tipo);

            RenderVentas(_ventas);

            txtMasVendido.Text = "Más vendido: " + (_service.ProductoMasVendido() ?? "N/A");
            txtMenosVendido.Text = "Menos vendido: " + (_service.ProductoMenosVendido() ?? "N/A");
            txtTotal.Text = "Total: $" + _service.TotalVentas().ToString("N2");

            DibujarPastel();
        }

        private void Dia_Click(object sender, RoutedEventArgs e) => Cargar("dia");
        private void Semana_Click(object sender, RoutedEventArgs e) => Cargar("semana");
        private void Mes_Click(object sender, RoutedEventArgs e) => Cargar("mes");

        // PASTEL + LEYENDA

        private void DibujarPastel()
        {
            canvasPastel.Children.Clear();
            panelLeyenda.Children.Clear();

            var data = _service.TopProductos();

            if (data == null || data.Count == 0)
                return;

            double total = data.Sum(x => x.cantidad);
            double startAngle = 0;

            Random rnd = new Random();

            foreach (var item in data)
            {
                double porcentaje = item.cantidad / total;
                double sweepAngle = porcentaje * 360;

                var color = Color.FromRgb(
                    (byte)rnd.Next(80, 255),
                    (byte)rnd.Next(80, 255),
                    (byte)rnd.Next(80, 255));

                var segmento = CrearSegmento(startAngle, sweepAngle, color);

                canvasPastel.Children.Add(segmento);

                // TEXTO DENTRO DEL PASTEL
                double anguloMedio = startAngle + (sweepAngle / 2);
                double rad = (Math.PI / 180) * anguloMedio;

                double x = 150 + 60 * Math.Cos(rad);
                double y = 125 + 60 * Math.Sin(rad);

                var texto = new TextBlock
                {
                    Text = $"{Math.Round(porcentaje * 100)}%",
                    Foreground = Brushes.White,
                    FontWeight = FontWeights.Bold
                };

                Canvas.SetLeft(texto, x);
                Canvas.SetTop(texto, y);

                canvasPastel.Children.Add(texto);

                // LEYENDA
                var itemLeyenda = new StackPanel { Orientation = Orientation.Horizontal };

                itemLeyenda.Children.Add(new Rectangle
                {
                    Width = 15,
                    Height = 15,
                    Fill = new SolidColorBrush(color),
                    Margin = new Thickness(0, 0, 5, 0)
                });

                itemLeyenda.Children.Add(new TextBlock
                {
                    Text = $"{item.nombre} ({Math.Round(porcentaje * 100)}%)"
                });

                panelLeyenda.Children.Add(itemLeyenda);

                startAngle += sweepAngle;
            }
        }

        private Path CrearSegmento(double startAngle, double sweepAngle, Color color)
        {
            double radio = 100;
            double centroX = 150;
            double centroY = 125;

            double rad1 = (Math.PI / 180) * startAngle;
            double rad2 = (Math.PI / 180) * (startAngle + sweepAngle);

            Point p1 = new Point(centroX + radio * Math.Cos(rad1),
                                 centroY + radio * Math.Sin(rad1));

            Point p2 = new Point(centroX + radio * Math.Cos(rad2),
                                 centroY + radio * Math.Sin(rad2));

            bool isLargeArc = sweepAngle > 180;

            var figura = new PathFigure
            {
                StartPoint = new Point(centroX, centroY)
            };

            figura.Segments.Add(new LineSegment(p1, true));
            figura.Segments.Add(new ArcSegment(
                p2,
                new Size(radio, radio),
                0,
                isLargeArc,
                SweepDirection.Clockwise,
                true));

            figura.Segments.Add(new LineSegment(new Point(centroX, centroY), true));

            var geo = new PathGeometry();
            geo.Figures.Add(figura);

            return new Path
            {
                Data = geo,
                Fill = new SolidColorBrush(color)
            };
        }
        private void RenderVentas(List<VentaAgrupada> ventas)
        {
            contenedorVentas.Children.Clear();

            foreach (var venta in ventas)
            {
                var borde = new Border
                {
                    CornerRadius = new CornerRadius(10),
                    Background = Brushes.White,
                    Margin = new Thickness(0, 5, 0, 10),
                    Padding = new Thickness(10),
                    BorderBrush = Brushes.LightGray,
                    BorderThickness = new Thickness(1)
                };

                var expander = new Expander
                {
                    Header = $"Venta #{venta.IdVenta}   |   {venta.Fecha}   |   Total: ${venta.Total:N2}",
                    FontWeight = FontWeights.Bold,
                    Background = Brushes.Transparent
                };

                var grid = new DataGrid
                {
                    AutoGenerateColumns = false,
                    ItemsSource = venta.Detalles,
                    Margin = new Thickness(0, 5, 0, 5),
                    IsReadOnly = true,
                    HeadersVisibility = DataGridHeadersVisibility.Column
                };

                grid.Columns.Add(new DataGridTextColumn { Header = "Producto", Binding = new System.Windows.Data.Binding("Producto") });
                grid.Columns.Add(new DataGridTextColumn { Header = "Cantidad", Binding = new System.Windows.Data.Binding("Cantidad") });
                grid.Columns.Add(new DataGridTextColumn { Header = "Precio", Binding = new System.Windows.Data.Binding("Precio") });
                grid.Columns.Add(new DataGridTextColumn { Header = "Total", Binding = new System.Windows.Data.Binding("Total") });

                expander.Content = grid;
                borde.Child = expander;

                contenedorVentas.Children.Add(borde);
            }
        }
        private void Buscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            string filtro = txtBuscar.Text.ToLower();

            var filtrado = _ventas.Where(v =>
                v.IdVenta.ToString().Contains(filtro) ||
                v.Detalles.Any(d => d.Producto.ToLower().Contains(filtro))
            ).ToList();

            RenderVentas(filtrado);
        }
    }
}