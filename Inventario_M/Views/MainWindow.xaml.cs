using Inventario_M.Views.Pages;
using System.Windows;
using System.Windows.Controls;

namespace Inventario_M.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainContent.Content = new VentasView(); // Vista inicial
        }

        public void CambiarVista(UserControl vista)
        {
            MainContent.Content = vista;
        }
    }
}