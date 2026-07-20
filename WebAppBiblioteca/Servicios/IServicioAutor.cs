namespace WebAppBiblioteca.Servicios
{
    using Entity;
    public interface IServicioAutor
    {
        public List<Autor> ListarAutores();
        public Autor CrearAutor(String nombre);
        public Autor ObtenerAutorPorId(Int64 id);
        public Autor ModificarAutor(Int64 id, String nombre);
    }
}
