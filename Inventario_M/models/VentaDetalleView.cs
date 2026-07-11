using System;
using System.Collections.Generic;
using System.Text;

namespace Inventario_M.models
{
    public class VentaDetalleView
    {
        public int IdVenta { get; set; }
        public DateTime Fecha { get; set; }
        public string Producto { get; set; }
        public int Cantidad { get; set; }
        public double Precio { get; set; }
        public double Total { get; set; }
    }
}
