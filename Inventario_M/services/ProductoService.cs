using Inventario_M.models;
using MySql.Data.MySqlClient;
using System;

namespace Inventario_M.services
{
    public class ProductoService
    {
        private readonly DatabaseService _db = new DatabaseService();

        public Producto ObtenerPorCodigo(string codigo)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            string query = "SELECT * FROM Producto WHERE IdProducto = @codigo LIMIT 1";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@codigo", codigo);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Producto
                {
                    IdProducto = reader["IdProducto"].ToString(),
                    Nombre = reader["nombre"].ToString(),
                    Precio = Convert.ToDouble(reader["precio"]),
                    Stock = Convert.ToInt32(reader["stock"])
                };
            }

            return null;
        }
        public List<Producto> ObtenerTodos()
        {
            var lista = new List<Producto>();

            using var conn = _db.GetConnection();
            conn.Open();

            string query = "SELECT * FROM Producto";

            using var cmd = new MySqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Producto
                {
                    IdProducto = reader["IdProducto"].ToString(),
                    Nombre = reader["nombre"].ToString(),
                    Precio = Convert.ToDouble(reader["precio"]),
                    Stock = Convert.ToInt32(reader["stock"])
                });
            }

            return lista;
        }
        public void ActualizarProducto(Producto producto)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            string query = @"UPDATE Producto 
                     SET nombre = @nombre,
                         precio = @precio,
                         stock = @stock
                     WHERE IdProducto = @id";

            using var cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@nombre", producto.Nombre);
            cmd.Parameters.AddWithValue("@precio", producto.Precio);
            cmd.Parameters.AddWithValue("@stock", producto.Stock);
            cmd.Parameters.AddWithValue("@id", producto.IdProducto);

            cmd.ExecuteNonQuery();
        }
        public List<Producto> BuscarGeneral(string texto)
        {
            var lista = new List<Producto>();

            using var conn = _db.GetConnection();
            conn.Open();

            string query = @"SELECT * FROM Producto
                     WHERE IdProducto LIKE @txt
                     OR nombre LIKE @txt
                     OR categoria LIKE @txt
                     LIMIT 10";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@txt", "%" + texto + "%");

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Producto
                {
                    IdProducto = reader["IdProducto"].ToString(),
                    Nombre = reader["nombre"].ToString(),
                    Precio = Convert.ToDouble(reader["precio"]),
                    Stock = Convert.ToInt32(reader["stock"]),
                    Categoria = reader["categoria"].ToString()
                });
            }

            return lista;
        }
        public void InsertarProducto(Producto p)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            string query = @"INSERT INTO Producto 
        (IdProducto, nombre, precio, stock, categoria, activo)
        VALUES (@id, @nombre, @precio, @stock, @categoria, @activo)";

            using var cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@id", p.IdProducto);
            cmd.Parameters.AddWithValue("@nombre", p.Nombre);
            cmd.Parameters.AddWithValue("@precio", p.Precio);
            cmd.Parameters.AddWithValue("@stock", p.Stock);
            cmd.Parameters.AddWithValue("@categoria", p.Categoria);
            cmd.Parameters.AddWithValue("@activo", p.Activo);

            cmd.ExecuteNonQuery();
        }
        public bool ExisteProducto(string id)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            string query = "SELECT COUNT(*) FROM Producto WHERE IdProducto = @id";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);

            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }
        public void ActualizarStock(string id, int cantidad)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            string query = @"UPDATE Producto 
                     SET stock = stock + @cantidad
                     WHERE IdProducto = @id";

            using var cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@cantidad", cantidad);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }
    }
}