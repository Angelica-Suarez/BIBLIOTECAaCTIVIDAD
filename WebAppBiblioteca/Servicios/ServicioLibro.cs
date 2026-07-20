using MySql.Data.MySqlClient;
using WebAppBiblioteca.Entity;

namespace WebAppBiblioteca.Servicios
{
    public class ServicioLibro : IServicioLibro
    {
        private readonly ConnectionConfig _connection;
        public ServicioLibro(ConnectionConfig connectionConfig)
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

        private const string SelectConJoin = @"
            SELECT l.Id, l.Titulo, l.Descripcion, l.IdAutor, l.IdCategoria,
                   a.Nombre AS NombreAutor, c.Nombre AS NombreCategoria
            FROM Libro l
            INNER JOIN Autor a ON l.IdAutor = a.Id
            INNER JOIN Categoria c ON l.IdCategoria = c.Id";

        public List<Libro> ListarLibros()
        {
            MySqlConnection connection = GetConnection();
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = SelectConJoin;
            var reader = command.ExecuteReader();
            List<Libro> list = new List<Libro>();
            while (reader.Read())
            {
                Libro libro = new Libro()
                {
                    Id = reader.GetInt64("Id"),
                    Titulo = reader.GetString("Titulo"),
                    Descripcion = reader.IsDBNull(reader.GetOrdinal("Descripcion")) ? null : reader.GetString("Descripcion"),
                    IdAutor = reader.GetInt64("IdAutor"),
                    IdCategoria = reader.GetInt64("IdCategoria"),
                    NombreAutor = reader.GetString("NombreAutor"),
                    NombreCategoria = reader.GetString("NombreCategoria")
                };
                list.Add(libro);
            }
            reader.Close();
            connection.Close();

            return list;
        }

        public Libro CrearLibro(string titulo, string descripcion, Int64 idAutor, Int64 idCategoria)
        {
            MySqlConnection connection = GetConnection();
            string query = @"INSERT INTO Libro (Titulo, Descripcion, IdAutor, IdCategoria)
         VALUES (@titulo, @descripcion, @idAutor, @idCategoria); SELECT LAST_INSERT_ID();";
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = query;
            command.Parameters.AddWithValue("@titulo", titulo);
            command.Parameters.AddWithValue("@descripcion", (object?)descripcion ?? DBNull.Value);
            command.Parameters.AddWithValue("@idAutor", idAutor);
            command.Parameters.AddWithValue("@idCategoria", idCategoria);
            Int64 lastInsertId = Convert.ToInt64(command.ExecuteScalar());

            connection.Close();
            Libro libro = new Libro()
            {
                Id = lastInsertId,
                Titulo = titulo,
                Descripcion = descripcion,
                IdAutor = idAutor,
                IdCategoria = idCategoria
            };
            return libro;
        }

        public Libro ObtenerLibroPorId(Int64 id)
        {
            MySqlConnection connection = GetConnection();
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = SelectConJoin + " WHERE l.Id = @id";
            command.Parameters.AddWithValue("@id", id);

            Libro libro = null;
            var reader = command.ExecuteReader();
            if (reader.Read())
            {
                libro = new Libro()
                {
                    Id = reader.GetInt64("Id"),
                    Titulo = reader.GetString("Titulo"),
                    Descripcion = reader.IsDBNull(reader.GetOrdinal("Descripcion")) ? null : reader.GetString("Descripcion"),
                    IdAutor = reader.GetInt64("IdAutor"),
                    IdCategoria = reader.GetInt64("IdCategoria"),
                    NombreAutor = reader.GetString("NombreAutor"),
                    NombreCategoria = reader.GetString("NombreCategoria")
                };
            }
            reader.Close();
            connection.Close();

            return libro;
        }

        public Libro ModificarLibro(Int64 id, string titulo, string descripcion, Int64 idAutor, Int64 idCategoria)
        {
            MySqlConnection connection = GetConnection();
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = @"UPDATE Libro
                SET Titulo = @titulo, Descripcion = @descripcion, IdAutor = @idAutor, IdCategoria = @idCategoria
                WHERE Id = @id";
            command.Parameters.AddWithValue("@titulo", titulo);
            command.Parameters.AddWithValue("@descripcion", (object?)descripcion ?? DBNull.Value);
            command.Parameters.AddWithValue("@idAutor", idAutor);
            command.Parameters.AddWithValue("@idCategoria", idCategoria);
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();
            connection.Close();

            Libro libro = new Libro()
            {
                Id = id,
                Titulo = titulo,
                Descripcion = descripcion,
                IdAutor = idAutor,
                IdCategoria = idCategoria
            };
            return libro;
        }
    }
}
