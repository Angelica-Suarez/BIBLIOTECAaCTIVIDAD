namespace WebAppBiblioteca.Servicios
{
    using Entity;
    public interface IServicioLibro
    {
        public List<Libro> ListarLibros();
        public Libro CrearLibro(string titulo, string descripcion, Int64 idAutor, Int64 idCategoria);
        public Libro ObtenerLibroPorId(Int64 id);
        public Libro ModificarLibro(Int64 id, string titulo, string descripcion, Int64 idAutor, Int64 idCategoria);
    }
}
