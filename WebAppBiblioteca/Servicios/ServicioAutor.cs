using MySql.Data.MySqlClient;
using WebAppBiblioteca.Entity;

namespace WebAppBiblioteca.Servicios
{
    public class ServicioAutor : IServicioAutor
    {
        private readonly ConnectionConfig _connection;
        public ServicioAutor(ConnectionConfig connectionConfig)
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
        public List<Autor> ListarAutores()
        {
            MySqlConnection connection = GetConnection();
            MySqlCommand command =   connection.CreateCommand();
            command.CommandText = "select * from autor";
            var  reader =  command.ExecuteReader();
            List<Autor> list = new List<Autor>();
            while (reader.Read()) {
                int id = reader.GetInt32("id");
                string name = reader.GetString("nombre");
                Autor autor = new Autor()
                {
                    Id = id,
                    Nombre = name

                };
                list.Add(autor);
            }
            reader.Close();
            connection.Close();

            return list;
        }

        public Autor CrearAutor(string nombre)
        {
            MySqlConnection connection = GetConnection();
            string query = @"INSERT INTO Autor (nombre)
         VALUES (@nombre); SELECT LAST_INSERT_ID();";
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = query;
            command.Parameters.AddWithValue("@nombre", nombre);
            Int64 lastInsertId =  Convert.ToInt64(command.ExecuteScalar());
                
            connection.Close();
            Autor autor = new Autor()
            {
                Id = lastInsertId,
                Nombre = nombre
            };
            return autor;
        }

        public Autor ObtenerAutorPorId(Int64 id)
        {
            MySqlConnection connection = GetConnection();
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM Autor WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);

            Autor autor = null;
            var reader = command.ExecuteReader();
            if (reader.Read())
            {
                autor = new Autor()
                {
                    Id = reader.GetInt64("id"),
                    Nombre = reader.GetString("nombre")
                };
            }
            reader.Close();
            connection.Close();

            return autor;
        }

        public Autor ModificarAutor(Int64 id, string nombre)
        {
            MySqlConnection connection = GetConnection();
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "UPDATE Autor SET Nombre = @nombre WHERE Id = @id";
            command.Parameters.AddWithValue("@nombre", nombre);
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();
            connection.Close();

            Autor autor = new Autor()
            {
                Id = id,
                Nombre = nombre
            };
            return autor;
        }
    }
}
