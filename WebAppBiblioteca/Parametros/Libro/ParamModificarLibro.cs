namespace WebAppBiblioteca.Parametros.Libro
{
    public class ParamModificarLibro
    {
        public Int64 Id { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public Int64 IdAutor { get; set; }
        public Int64 IdCategoria { get; set; }
    }
}
