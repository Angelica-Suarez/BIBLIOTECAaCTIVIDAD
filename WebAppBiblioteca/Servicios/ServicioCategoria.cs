using MySql.Data.MySqlClient;
using WebAppBiblioteca.Entity;

namespace WebAppBiblioteca.Servicios
{
    public class ServicioCategoria : IServicioCategoria
    {
        private readonly ConnectionConfig _connection;
        public ServicioCategoria(ConnectionConfig connectionConfig)
        {
            _connection = connectionConfig;
        }

        private MySqlConnection GetConnection()
        {
            MySqlConnection connection = new MySqlConnection(_connection.GetConnection());
            try
            {
                connection.Open();
                Console.WriteLine("¡Conexión exitosa!");
                return connection;
            }
            catch (MySqlException ex)
            {
                Console.WriteLine("Conexión fallida: " + ex.Message);
                return null;
            }
        }

        public List<Categoria> ListarCategorias()
        {
            MySqlConnection connection = GetConnection();
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM Categoria";
            var reader = command.ExecuteReader();
            List<Categoria> list = new List<Categoria>();
            while (reader.Read())
            {
                Categoria categoria = new Categoria()
                {
                    Id = reader.GetInt64("id"),
                    Nombre = reader.GetString("nombre")
                };
                list.Add(categoria);
            }
            reader.Close();
            connection.Close();

            return list;
        }

        public Categoria CrearCategoria(string nombre)
        {
            MySqlConnection connection = GetConnection();
            string query = @"INSERT INTO Categoria (Nombre)
         VALUES (@nombre); SELECT LAST_INSERT_ID();";
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = query;
            command.Parameters.AddWithValue("@nombre", nombre);
            Int64 lastInsertId = Convert.ToInt64(command.ExecuteScalar());

            connection.Close();
            Categoria categoria = new Categoria()
            {
                Id = lastInsertId,
                Nombre = nombre
            };
            return categoria;
        }

        public Categoria ObtenerCategoriaPorId(Int64 id)
        {
            MySqlConnection connection = GetConnection();
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM Categoria WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);

            Categoria categoria = null;
            var reader = command.ExecuteReader();
            if (reader.Read())
            {
                categoria = new Categoria()
                {
                    Id = reader.GetInt64("id"),
                    Nombre = reader.GetString("nombre")
                };
            }
            reader.Close();
            connection.Close();

            return categoria;
        }

        public Categoria ModificarCategoria(Int64 id, string nombre)
        {
            MySqlConnection connection = GetConnection();
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "UPDATE Categoria SET Nombre = @nombre WHERE Id = @id";
            command.Parameters.AddWithValue("@nombre", nombre);
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();
            connection.Close();

            Categoria categoria = new Categoria()
            {
                Id = id,
                Nombre = nombre
            };
            return categoria;
        }
    }
}
