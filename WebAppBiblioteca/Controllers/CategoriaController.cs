using Microsoft.AspNetCore.Mvc;
using WebAppBiblioteca.Dto;
using WebAppBiblioteca.Parametros.Categoria;
using WebAppBiblioteca.Servicios;

namespace WebAppBiblioteca.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriaController : ControllerBase
    {
        private readonly IServicioCategoria _servicioCategoria;

        public CategoriaController(IServicioCategoria servicioCategoria)
        {
            _servicioCategoria = servicioCategoria;
        }

        [Route("[action]")]
        [HttpGet]
        public IActionResult ListarCategorias()
        {
            Respuesta respuesta = new Respuesta();
            try
            {
                var list = _servicioCategoria.ListarCategorias();

                var categorias = list.Select(c => new CategoriaDto
                {
                    Id = c.Id,
                    Nombre = c.Nombre
                });

                respuesta.Value = categorias;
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
        public IActionResult ObtenerCategoriaPorId(Int64 id)
        {
            Respuesta respuesta = new Respuesta();
            try
            {
                var categoria = _servicioCategoria.ObtenerCategoriaPorId(id);
                if (categoria == null)
                {
                    respuesta.isSucces = false;
                    respuesta.StatusMessage = "Categoría no encontrada";
                    return Ok(respuesta);
                }

                respuesta.Value = new CategoriaDto
                {
                    Id = categoria.Id,
                    Nombre = categoria.Nombre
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
        public IActionResult CrearCategoria(ParamCrearCategoria param)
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

                var categoria = _servicioCategoria.CrearCategoria(param.Nombre);

                respuesta.Value = categoria;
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
        public IActionResult ModificarCategoria(ParamModificarCategoria param)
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

                var categoria = _servicioCategoria.ModificarCategoria(param.Id, param.Nombre);

                respuesta.Value = categoria;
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
