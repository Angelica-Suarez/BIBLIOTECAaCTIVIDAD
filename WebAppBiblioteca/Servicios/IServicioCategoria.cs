namespace WebAppBiblioteca.Servicios
{
    using Entity;
    public interface IServicioCategoria
    {
        public List<Categoria> ListarCategorias();
        public Categoria CrearCategoria(String nombre);
        public Categoria ObtenerCategoriaPorId(Int64 id);
        public Categoria ModificarCategoria(Int64 id, String nombre);
    }
}
