using Inventario_M.models;
using Inventario_M.services;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Inventario_M.ViewModels
{
    public class InventarioViewModel : INotifyPropertyChanged
    {
        private ProductoService _service = new ProductoService();

        public ObservableCollection<Producto> Productos { get; set; }

        public InventarioViewModel()
        {
            var lista = _service.ObtenerTodos();
            Productos = new ObservableCollection<Producto>(lista);
        }

        private string _filtro;
        public string Filtro
        {
            get => _filtro;
            set
            {
                _filtro = value;
                OnPropertyChanged(nameof(Filtro));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string nombre)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombre));
        }

        public void GuardarProducto(Producto producto)
        {
            _service.ActualizarProducto(producto);
        }
    }
}