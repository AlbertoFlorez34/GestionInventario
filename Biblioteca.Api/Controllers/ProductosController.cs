using Biblioteca.Application.UseCases.ConsultarProductoPorId;
using Biblioteca.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly ConsultarProductoPorIdUseCase _useCase;

        public ProductosController(ConsultarProductoPorIdUseCase useCase)
        {
            _useCase = useCase;
        }

        [HttpGet("{id}")]
        public IActionResult GetProducto(int id)
        {
            try
            {
                var producto = _useCase.Execute(id);
                return Ok(producto);
            }
            catch (ProductoNoEncontradoException)
            {
                return NotFound();
            }
        }
    }
}
