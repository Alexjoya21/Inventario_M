using MySql.Data.MySqlClient;

namespace Inventario_M.services
{
    public class DatabaseService
    {
        private string connectionString = "Server=localhost;Database=inventario_marlen;Uid=root;Pwd=root;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}