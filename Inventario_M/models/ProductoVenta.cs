using System.ComponentModel;

namespace Inventario_M.models
{
    public class ProductoVenta : INotifyPropertyChanged
    {
        private int _cantidad;

        public string IdProducto { get; set; }
        public string Nombre { get; set; }
        public double Precio { get; set; }
        public string Categoria { get; set; }

        public int Cantidad
        {
            get => _cantidad;
            set
            {
                _cantidad = value;
                OnPropertyChanged(nameof(Cantidad));
                OnPropertyChanged(nameof(Subtotal));
            }
        }

        public double Subtotal => Precio * Cantidad;

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string nombre)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombre));
        }
    }
}