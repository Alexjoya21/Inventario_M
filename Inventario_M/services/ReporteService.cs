using Inventario_M.models;
using Inventario_M.services;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace Inventario_M.Services
{
    public class ReporteService
    {
        private readonly DatabaseService _db = new DatabaseService();

        // VENTAS POR PERIODO
        public List<(string fecha, double total)> ObtenerVentasPorPeriodo(string tipo)
        {
            var lista = new List<(string, double)>();

            using var conn = _db.GetConnection();
            conn.Open();

            string formato = tipo switch
            {
                "dia" => "%H:00",
                "semana" => "%Y-%m-%d",
                "mes" => "%Y-%m-%d",
                _ => "%Y-%m-%d"
            };

            string query = $@"
                SELECT DATE_FORMAT(fecha, '{formato}') as periodo,
                       SUM(total) as total
                FROM Venta
                WHERE fecha >= 
                    CASE 
                        WHEN @tipo = 'dia' THEN NOW() - INTERVAL 1 DAY
                        WHEN @tipo = 'semana' THEN NOW() - INTERVAL 7 DAY
                        WHEN @tipo = 'mes' THEN NOW() - INTERVAL 30 DAY
                    END
                GROUP BY periodo
                ORDER BY periodo";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@tipo", tipo);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add((
                    reader["periodo"].ToString(),
                    Convert.ToDouble(reader["total"])
                ));
            }

            return lista;
        }

        // PRODUCTO MÁS VENDIDO
        public string ProductoMasVendido()
        {
            using var conn = _db.GetConnection();
            conn.Open();

            string query = @"
                SELECT p.nombre
                FROM DetalleVenta d
                JOIN Producto p ON p.IdProducto = d.IdProducto
                GROUP BY p.nombre
                ORDER BY SUM(d.cantidad) DESC
                LIMIT 1";

            using var cmd = new MySqlCommand(query, conn);

            return cmd.ExecuteScalar()?.ToString();
        }

        // PRODUCTO MENOS VENDIDO
        public string ProductoMenosVendido()
        {
            using var conn = _db.GetConnection();
            conn.Open();

            string query = @"
                SELECT p.nombre
                FROM DetalleVenta d
                JOIN Producto p ON p.IdProducto = d.IdProducto
                GROUP BY p.nombre
                ORDER BY SUM(d.cantidad) ASC
                LIMIT 1";

            using var cmd = new MySqlCommand(query, conn);

            return cmd.ExecuteScalar()?.ToString();
        }

        // TOTAL INGRESOS
        public double TotalVentas()
        {
            using var conn = _db.GetConnection();
            conn.Open();

            string query = "SELECT SUM(total) FROM Venta";

            using var cmd = new MySqlCommand(query, conn);

            return Convert.ToDouble(cmd.ExecuteScalar() ?? 0);
        }
        public List<(string nombre, double cantidad)> TopProductos()
        {
            var lista = new List<(string, double)>();

            using var conn = _db.GetConnection();
            conn.Open();

            string query = @"
        SELECT p.nombre, SUM(d.cantidad) as total
        FROM DetalleVenta d
        JOIN Producto p ON p.IdProducto = d.IdProducto
        GROUP BY p.nombre
        ORDER BY total DESC
        LIMIT 5";

            using var cmd = new MySqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add((
                    reader["nombre"].ToString(),
                    Convert.ToDouble(reader["total"])
                ));
            }

            return lista;
        }
        public List<VentaDetalleView> ObtenerDetalleVentas(string tipo)
        {
            var lista = new List<VentaDetalleView>();

            using var conn = _db.GetConnection();
            conn.Open();

            string filtro = tipo switch
            {
                "dia" => "DATE(v.fecha) = CURDATE()",
                "semana" => "YEARWEEK(v.fecha, 1) = YEARWEEK(CURDATE(), 1)",
                "mes" => "MONTH(v.fecha) = MONTH(CURDATE()) AND YEAR(v.fecha) = YEAR(CURDATE())",
                _ => "1=1"
            };

            string query = $@"
        SELECT v.IdVenta, v.fecha, p.nombre, d.cantidad, d.precioUnitario
        FROM Venta v
        JOIN DetalleVenta d ON v.IdVenta = d.IdVenta
        JOIN Producto p ON p.IdProducto = d.IdProducto
        WHERE {filtro}
        ORDER BY v.fecha DESC";

            using var cmd = new MySqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new VentaDetalleView
                {
                    IdVenta = Convert.ToInt32(reader["IdVenta"]),
                    Fecha = Convert.ToDateTime(reader["fecha"]),
                    Producto = reader["nombre"].ToString(),
                    Cantidad = Convert.ToInt32(reader["cantidad"]),
                    Precio = Convert.ToDouble(reader["precioUnitario"]),
                    Total = Convert.ToDouble(reader["cantidad"]) * Convert.ToDouble(reader["precioUnitario"])
                });
            }

            return lista;
        }
        public List<VentaAgrupada> ObtenerVentasAgrupadas(string tipo)
        {
            var lista = new List<VentaAgrupada>();

            using var conn = _db.GetConnection();
            conn.Open();

            string filtro = tipo switch
            {
                "dia" => "DATE(v.fecha) = CURDATE()",
                "semana" => "YEARWEEK(v.fecha, 1) = YEARWEEK(CURDATE(), 1)",
                "mes" => "MONTH(v.fecha) = MONTH(CURDATE()) AND YEAR(v.fecha) = YEAR(CURDATE())",
                _ => "1=1"
            };

            string query = $@"
        SELECT v.IdVenta, v.fecha, p.nombre, d.cantidad, d.precioUnitario
        FROM Venta v
        JOIN DetalleVenta d ON v.IdVenta = d.IdVenta
        JOIN Producto p ON p.IdProducto = d.IdProducto
        WHERE {filtro}
        ORDER BY v.IdVenta DESC";

            using var cmd = new MySqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            var temp = new Dictionary<int, VentaAgrupada>();

            while (reader.Read())
            {
                int id = Convert.ToInt32(reader["IdVenta"]);

                if (!temp.ContainsKey(id))
                {
                    temp[id] = new VentaAgrupada
                    {
                        IdVenta = id,
                        Fecha = Convert.ToDateTime(reader["fecha"]).ToString("g"),
                        Total = 0,
                        Detalles = new List<VentaDetalleView>()
                    };
                }

                var detalle = new VentaDetalleView
                {
                    Producto = reader["nombre"].ToString(),
                    Cantidad = Convert.ToInt32(reader["cantidad"]),
                    Precio = Convert.ToDouble(reader["precioUnitario"])
                };

                detalle.Total = detalle.Cantidad * detalle.Precio;

                temp[id].Detalles.Add(detalle);
                temp[id].Total += detalle.Total;
            }

            return temp.Values.ToList();
        }
    }
}