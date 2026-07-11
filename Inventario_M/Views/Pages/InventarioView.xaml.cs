using System.Windows;
using System.Windows.Controls;
using Inventario_M.ViewModels;
using System.Threading.Tasks;

namespace Inventario_M.Views.Pages
{
    public partial class InventarioView : UserControl
    {
        public InventarioView()
        {
            InitializeComponent();
            DataContext = new InventarioViewModel();
        }

        private void Guardar_Click(object sender, RoutedEventArgs e)
        {
            var vm = (InventarioViewModel)DataContext;

            foreach (var producto in vm.Productos)
            {
                // VALIDACIONES
                if (string.IsNullOrWhiteSpace(producto.Nombre))
                {
                    MostrarToast("El nombre no puede estar vacío");
                    return;
                }

                if (producto.Precio <= 0)
                {
                    MostrarToast($"Precio inválido en {producto.Nombre}");
                    return;
                }

                if (producto.Stock < 0)
                {
                    MostrarToast($"Stock inválido en {producto.Nombre}");
                    return;
                }
            }

            // CONFIRMACIÓN
            var result = MessageBox.Show(
                "¿Deseas guardar los cambios?",
                "Confirmación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            if (result != MessageBoxResult.Yes)
                return;

            // GUARDAR
            foreach (var producto in vm.Productos)
            {
                vm.GuardarProducto(producto);
            }

            MostrarToast("Cambios guardados correctamente");
        }
        private async void MostrarToast(string mensaje)
        {
            ToastText.Text = mensaje;
            ToastContainer.Visibility = Visibility.Visible;

            await Task.Delay(2000);

            ToastContainer.Visibility = Visibility.Collapsed;
        }
    }
}