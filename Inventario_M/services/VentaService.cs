using Inventario_M.models;
using Inventario_M.services;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace Inventario_M.Services
{
    public class VentaService
    {
        private readonly DatabaseService _db = new DatabaseService();

        public void CrearVenta(List<ProductoVenta> productos)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            using var transaction = conn.BeginTransaction();

            try
            {
                // INSERTAR VENTA
                var cmdVenta = new MySqlCommand(
                    "INSERT INTO Venta (total) VALUES (0); SELECT LAST_INSERT_ID();",
                    conn, transaction);

                int idVenta = Convert.ToInt32(cmdVenta.ExecuteScalar());

                double total = 0;

                // INSERTAR DETALLE + ACTUALIZAR STOCK
                foreach (var item in productos)
                {
                    double subtotal = item.Cantidad * item.Precio;
                    total += subtotal;

                    // Insert detalle
                    var cmdDetalle = new MySqlCommand(@"
                        INSERT INTO DetalleVenta (IdVenta, IdProducto, cantidad, precioUnitario)
                        VALUES (@venta, @producto, @cantidad, @precio)",
                        conn, transaction);

                    cmdDetalle.Parameters.AddWithValue("@venta", idVenta);
                    cmdDetalle.Parameters.AddWithValue("@producto", item.IdProducto);
                    cmdDetalle.Parameters.AddWithValue("@cantidad", item.Cantidad);
                    cmdDetalle.Parameters.AddWithValue("@precio", item.Precio);

                    cmdDetalle.ExecuteNonQuery();

                    // Descontar stock
                    var cmdStock = new MySqlCommand(@"
                        UPDATE Producto 
                        SET stock = stock - @cantidad
                        WHERE IdProducto = @producto",
                        conn, transaction);

                    cmdStock.Parameters.AddWithValue("@cantidad", item.Cantidad);
                    cmdStock.Parameters.AddWithValue("@producto", item.IdProducto);

                    cmdStock.ExecuteNonQuery();
                }

                // ACTUALIZAR TOTAL
                var cmdTotal = new MySqlCommand(@"
                    UPDATE Venta SET total = @total WHERE IdVenta = @id",
                    conn, transaction);

                cmdTotal.Parameters.AddWithValue("@total", total);
                cmdTotal.Parameters.AddWithValue("@id", idVenta);

                cmdTotal.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}