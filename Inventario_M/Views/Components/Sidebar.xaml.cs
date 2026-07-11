using System.Windows;
using System.Windows.Controls;
using Inventario_M.Views;
using Inventario_M.Views.Pages;

namespace Inventario_M.Views.Components
{
    public partial class Sidebar : UserControl
    {
        public Sidebar()
        {
            InitializeComponent();
        }

        private void Ventas_Click(object sender, RoutedEventArgs e)
        {
            var main = (MainWindow)Window.GetWindow(this);
            main.CambiarVista(new VentasView());
        }

        private void Inventario_Click(object sender, RoutedEventArgs e)
        {
            var main = (MainWindow)Window.GetWindow(this);
            main.CambiarVista(new InventarioView());
        }

        private void AgregarProducto_Click(object sender, RoutedEventArgs e)
        {
            var main = (MainWindow)Window.GetWindow(this);
            main.CambiarVista(new AgregarProductoView());
        }
        private void Reportes_Click(object sender, RoutedEventArgs e)
        {
            var main = (MainWindow)Window.GetWindow(this);
            main.CambiarVista(new ReportesView());
        }
    }
}