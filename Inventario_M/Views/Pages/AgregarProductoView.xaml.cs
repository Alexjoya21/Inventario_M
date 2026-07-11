using Inventario_M.models;
using Inventario_M.services;
using Inventario_M.Services;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Threading.Tasks;

namespace Inventario_M.Views.Pages
{
    public partial class AgregarProductoView : UserControl
    {
        private ProductoService _service = new ProductoService();

        public AgregarProductoView()
        {
            InitializeComponent();
        }

        // ESCANEO
        private void Codigo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                string codigo = txtCodigo.Text;

                // SIMULACION DE AUTOCOMPLETE
                txtNombre.Text = "Producto " + codigo;
                txtPrecio.Text = "10.00";
                txtStock.Text = "1";
            }
        }

        // STOCK +
        private void Mas_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtStock.Text, out int stock))
            {
                txtStock.Text = (stock + 1).ToString();
            }
        }

        // STOCK -
        private void Menos_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtStock.Text, out int stock) && stock > 0)
            {
                txtStock.Text = (stock - 1).ToString();
            }
        }

        // GUARDAR
        private void Guardar_Click(object sender, RoutedEventArgs e)
        {
            // VALIDACIONES

            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MostrarToast("Código requerido");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MostrarToast("Nombre requerido");
                return;
            }

            if (!double.TryParse(txtPrecio.Text, out double precio) || precio <= 0)
            {
                MostrarToast("Precio inválido");
                return;
            }

            if (!int.TryParse(txtStock.Text, out int stock) || stock < 0)
            {
                MostrarToast("Stock inválido");
                return;
            }

            if (cbCategoria.SelectedItem == null)
            {
                MostrarToast("Selecciona categoría");
                return;
            }

            string id = txtCodigo.Text;

            try
            {
                // SI YA EXISTE
                if (_service.ExisteProducto(id))
                {
                    _service.ActualizarStock(id, stock);
                    MostrarToast("Stock actualizado");
                }
                else
                {
                    var producto = new Producto
                    {
                        IdProducto = id,
                        Nombre = txtNombre.Text,
                        Precio = precio,
                        Stock = stock,
                        Categoria = (cbCategoria.SelectedItem as ComboBoxItem)?.Content.ToString(),
                        Activo = true
                    };

                    _service.InsertarProducto(producto);
                    MostrarToast("Producto agregado");
                }

                Limpiar();
            }
            catch (Exception ex)
            {
                MostrarToast("Error: " + ex.Message);
            }
        }

        private void Limpiar()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtPrecio.Clear();
            txtStock.Text = "0";
            cbCategoria.SelectedIndex = -1;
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