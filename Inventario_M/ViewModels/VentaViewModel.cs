using Inventario_M.models;
using Inventario_M.services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;

namespace Inventario_M.ViewModels
{
    public class VentaViewModel : INotifyPropertyChanged
    {
        private ProductoService _productoService = new ProductoService();

        public ObservableCollection<ProductoVenta> Productos { get; set; }
            = new ObservableCollection<ProductoVenta>();

        private string _codigoBusqueda;
        public string CodigoBusqueda
        {
            get => _codigoBusqueda;
            set
            {
                _codigoBusqueda = value;
                OnPropertyChanged(nameof(CodigoBusqueda));
            }
        }

        public ICommand BuscarPorCodigoCommand { get; }

        public VentaViewModel()
        {
            BuscarPorCodigoCommand = new RelayCommand(BuscarPorCodigo);
        }

        private void BuscarPorCodigo()
        {
            var producto = _productoService.ObtenerPorCodigo(CodigoBusqueda);

            if (producto == null) return;

            var existente = Productos.FirstOrDefault(p => p.IdProducto == producto.IdProducto);

            if (existente != null)
            {
                existente.Cantidad++;
            }
            else
            {
                Productos.Add(new ProductoVenta
                {
                    IdProducto = producto.IdProducto,
                    Nombre = producto.Nombre,
                    Precio = producto.Precio,
                    Cantidad = 1
                });
            }

            OnPropertyChanged(nameof(Productos));
            OnPropertyChanged(nameof(Total));
        }

        public double Total => Productos.Sum(p => p.Subtotal);

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}