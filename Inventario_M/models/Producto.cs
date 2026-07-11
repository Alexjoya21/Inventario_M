using System;

namespace Inventario_M.models
{
    public class Producto
    {
        public string IdProducto { get; set; }
        public string Nombre { get; set; }
        public double Precio { get; set; }
        public int Stock { get; set; }
        public string Categoria { get; set; }
        public Boolean Activo { get; set; } = true;
    }
}