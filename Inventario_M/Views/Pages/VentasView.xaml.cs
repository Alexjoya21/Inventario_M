using Inventario_M.models;
using Inventario_M.services;
using Inventario_M.Services;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Inventario_M.Views.Pages
{
    public partial class VentasView : UserControl, INotifyPropertyChanged
    {
        private ProductoService _productoService = new ProductoService();
        private VentaService _ventaService = new VentaService();

        public ObservableCollection<ProductoVenta> ProductosVenta { get; set; }

        private double _total;
        public double Total
        {
            get => _total;
            set
            {
                _total = value;
                OnPropertyChanged(nameof(Total));
            }
        }

        private List<Producto> _sugerencias = new List<Producto>();

        public VentasView()
        {
            InitializeComponent();
            ProductosVenta = new ObservableCollection<ProductoVenta>();
            DataContext = this;

            Loaded += (s, e) => txtBusqueda.Focus();
        }

        // AGREGAR PRODUCTO
        private void AgregarProducto(Producto p)
        {
            if (p.Stock <= 0)
            {
                MessageBox.Show("Sin stock");
                return;
            }

            var existente = ProductosVenta.FirstOrDefault(x => x.IdProducto == p.IdProducto);

            if (existente != null)
            {
                existente.Cantidad++;
            }
            else
            {
                var nuevo = new ProductoVenta
                {
                    IdProducto = p.IdProducto,
                    Nombre = p.Nombre,
                    Precio = p.Precio,
                    Cantidad = 1
                };

                nuevo.PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName == "Cantidad")
                        CalcularTotal();
                };

                ProductosVenta.Add(nuevo);
            }

            SonidoOK();
            CalcularTotal();
        }

        // TOTAL
        private void CalcularTotal()
        {
            Total = ProductosVenta.Sum(x => x.Subtotal);
        }

        // COBRAR
        private void Cobrar_Click(object sender, RoutedEventArgs e)
        {
            if (ProductosVenta.Count == 0)
            {
                MessageBox.Show("No hay productos en la venta");
                return;
            }

            _ventaService.CrearVenta(ProductosVenta.ToList());

            MessageBox.Show("Venta realizada");

            ProductosVenta.Clear();
            Total = 0;

            txtBusqueda.Focus();
        }

        // AUTOCOMPLETADO
        private void Busqueda_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBusqueda.Text))
            {
                lstSugerencias.Visibility = Visibility.Collapsed;
                return;
            }

            _sugerencias = _productoService.BuscarGeneral(txtBusqueda.Text);

            if (_sugerencias.Count > 0)
            {
                lstSugerencias.ItemsSource = _sugerencias;
                lstSugerencias.Visibility = Visibility.Visible;
            }
            else
            {
                lstSugerencias.Visibility = Visibility.Collapsed;
            }
        }

        // DOBLE CLICK
        private void Sugerencia_DobleClick(object sender, MouseButtonEventArgs e)
        {
            if (lstSugerencias.SelectedItem is Producto producto)
            {
                AgregarProducto(producto);
                txtBusqueda.Clear();
                lstSugerencias.Visibility = Visibility.Collapsed;
            }
        }

        // TECLADO (ENTER + ↓)
        private void Busqueda_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                var producto = _productoService.ObtenerPorCodigo(txtBusqueda.Text);

                if (producto != null)
                {
                    AgregarProducto(producto);
                }
                else if (_sugerencias.Count > 0)
                {
                    AgregarProducto(_sugerencias[0]);
                }

                txtBusqueda.Clear();
                lstSugerencias.Visibility = Visibility.Collapsed;
            }

            if (e.Key == Key.Down)
            {
                lstSugerencias.Focus();
                lstSugerencias.SelectedIndex = 0;
            }
        }

        // SONIDO
        private void SonidoOK()
        {
            SystemSounds.Beep.Play();
        }

        // NOTIFICACIONES
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string nombre)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombre));
        }
    }
}