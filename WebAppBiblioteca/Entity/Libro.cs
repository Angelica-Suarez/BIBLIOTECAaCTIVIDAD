namespace WebAppBiblioteca.Entity
{
    public class Libro
    {
        public Int64 Id { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public Int64 IdAutor { get; set; }
        public Int64 IdCategoria { get; set; }

        // Campos de apoyo para el listado (JOIN con Autor y Categoria)
        public string? NombreAutor { get; set; }
        public string? NombreCategoria { get; set; }
    }
}
