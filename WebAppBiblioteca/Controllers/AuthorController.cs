using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using WebAppBiblioteca.Dto;
using WebAppBiblioteca.Parametros.Autor;
using WebAppBiblioteca.Servicios;

namespace WebAppBiblioteca.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        private readonly IServicioAutor _servicioAutor;

        public AuthorController(IServicioAutor servicioAutor) {

            _servicioAutor = servicioAutor;
        }
        [Route("[action]")]
        [HttpGet]
        public IActionResult ListarAutores() {
            Respuesta respuesta = new Respuesta();
            try
            {
                var  list  = _servicioAutor.ListarAutores();

                var autores = list.Select(a => new AutorDto
                {
                    Id = a.Id,
                    Nombre = a.Nombre,
                });

                respuesta.Value = autores;
                respuesta.isSucces = true;
            }
            catch (Exception ex) { 
                respuesta.isSucces = false;
                respuesta.StatusMessage = ex.Message;
            }
          
            return Ok(respuesta);
        }
        [Route("[action]")]
        [HttpPost]
        public IActionResult CrearAutor(ParamCrearAutor param) {
            Respuesta respuesta = new Respuesta();
            try
            {
                if (string.IsNullOrEmpty(param.Nombre))
                {
                    respuesta.isSucces = false;
                    respuesta.StatusMessage = "";
                    return Ok(respuesta);
                }
                param.Nombre = param.Nombre.ToUpper();

                var autor = _servicioAutor.CrearAutor(param.Nombre);

               
                respuesta.Value = autor;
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
        public IActionResult ObtenerAutorPorId(Int64 id)
        {
            Respuesta respuesta = new Respuesta();
            try
            {
                var autor = _servicioAutor.ObtenerAutorPorId(id);
                if (autor == null)
                {
                    respuesta.isSucces = false;
                    respuesta.StatusMessage = "Autor no encontrado";
                    return Ok(respuesta);
                }

                respuesta.Value = new AutorDto
                {
                    Id = autor.Id,
                    Nombre = autor.Nombre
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
        [HttpPut]
        public IActionResult ModificarAutor(ParamModificarAutor param)
        {
            Respuesta respuesta = new Respuesta();
            try
            {
                if (string.IsNullOrEmpty(param.Nombre))
                {
                    respuesta.isSucces = false;
                    respuesta.StatusMessage = "El nombre es requerido";
                    return Ok(respuesta);
                }
                param.Nombre = param.Nombre.ToUpper();

                var autor = _servicioAutor.ModificarAutor(param.Id, param.Nombre);

                respuesta.Value = autor;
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
