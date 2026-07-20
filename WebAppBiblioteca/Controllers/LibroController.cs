using Microsoft.AspNetCore.Mvc;
using WebAppBiblioteca.Dto;
using WebAppBiblioteca.Parametros.Libro;
using WebAppBiblioteca.Servicios;

namespace WebAppBiblioteca.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibroController : ControllerBase
    {
        private readonly IServicioLibro _servicioLibro;

        public LibroController(IServicioLibro servicioLibro)
        {
            _servicioLibro = servicioLibro;
        }

        [Route("[action]")]
        [HttpGet]
        public IActionResult ListarLibros()
        {
            Respuesta respuesta = new Respuesta();
            try
            {
                var list = _servicioLibro.ListarLibros();

                var libros = list.Select(l => new LibroDto
                {
                    Id = l.Id,
                    Titulo = l.Titulo,
                    Descripcion = l.Descripcion,
                    IdAutor = l.IdAutor,
                    IdCategoria = l.IdCategoria,
                    NombreAutor = l.NombreAutor,
                    NombreCategoria = l.NombreCategoria
                });

                respuesta.Value = libros;
                respuesta.isSucces = true;
            }
            catch (Exception ex)
            {
                respuesta.isSucces = false;
                respuesta.StatusMessage = ex.Message;
            }

            return Ok(respuesta);
        }

        [Route("[action]")]
        [HttpGet]
        public IActionResult ObtenerLibroPorId(Int64 id)
        {
            Respuesta respuesta = new Respuesta();
            try
            {
                var libro = _servicioLibro.ObtenerLibroPorId(id);
                if (libro == null)
                {
                    respuesta.isSucces = false;
                    respuesta.StatusMessage = "Libro no encontrado";
                    return Ok(respuesta);
                }

                respuesta.Value = new LibroDto
                {
                    Id = libro.Id,
                    Titulo = libro.Titulo,
                    Descripcion = libro.Descripcion,
                    IdAutor = libro.IdAutor,
                    IdCategoria = libro.IdCategoria,
                    NombreAutor = libro.NombreAutor,
                    NombreCategoria = libro.NombreCategoria
                };
                respuesta.isSucces = true;
            }
            catch (Exception ex)
            {
                respuesta.isSucces = false;
                respuesta.StatusMessage = ex.Message;
            }

            return Ok(respuesta);
        }

        [Route("[action]")]
        [HttpPost]
        public IActionResult CrearLibro(ParamCrearLibro param)
        {
            Respuesta respuesta = new Respuesta();
            try
            {
                if (string.IsNullOrEmpty(param.Titulo))
                {
                    respuesta.isSucces = false;
                    respuesta.StatusMessage = "El título es requerido";
                    return Ok(respuesta);
                }
                if (param.IdAutor <= 0 || param.IdCategoria <= 0)
                {
                    respuesta.isSucces = false;
                    respuesta.StatusMessage = "IdAutor e IdCategoria son requeridos";
                    return Ok(respuesta);
                }

                var libro = _servicioLibro.CrearLibro(param.Titulo, param.Descripcion, param.IdAutor, param.IdCategoria);

                respuesta.Value = libro;
                respuesta.isSucces = true;
            }
            catch (Exception ex)
            {
                respuesta.isSucces = false;
                respuesta.StatusMessage = ex.Message;
            }

            return Ok(respuesta);
        }

        [Route("[action]")]
        [HttpPut]
        public IActionResult ModificarLibro(ParamModificarLibro param)
        {
            Respuesta respuesta = new Respuesta();
            try
            {
                if (string.IsNullOrEmpty(param.Titulo))
                {
                    respuesta.isSucces = false;
                    respuesta.StatusMessage = "El título es requerido";
                    return Ok(respuesta);
                }
                if (param.IdAutor <= 0 || param.IdCategoria <= 0)
                {
                    respuesta.isSucces = false;
                    respuesta.StatusMessage = "IdAutor e IdCategoria son requeridos";
                    return Ok(respuesta);
                }

                var libro = _servicioLibro.ModificarLibro(param.Id, param.Titulo, param.Descripcion, param.IdAutor, param.IdCategoria);

                respuesta.Value = libro;
                respuesta.isSucces = true;
            }
            catch (Exception ex)
            {
                respuesta.isSucces = false;
                respuesta.StatusMessage = ex.Message;
            }

            return Ok(respuesta);
        }
    }
}
