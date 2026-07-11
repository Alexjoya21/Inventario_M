using Inventario_M.models;
using System.Collections.Generic;

public class VentaAgrupada
{
    public int IdVenta { get; set; }
    public string Fecha { get; set; }
    public double Total { get; set; }

    public List<VentaDetalleView> Detalles { get; set; }
}