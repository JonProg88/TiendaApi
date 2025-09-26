using Microsoft.AspNetCore.Mvc;
using TiendaApi.Bussiness.Implements;
using TiendaApi.Bussiness.Interfaces;
using TiendaApi.Models;
using TiendaApi.Models.Common;

namespace TiendaApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
 
    public class TiendaController : Controller
    {
        private readonly IProductService _services;
        public TiendaController(IProductService services) { /// Se inyecta el servicio mediante al constructo
            _services = services;  
        }

        [HttpGet]
        //[Route("Listar")]
        public async Task<IActionResult> ListarPoductos()
        {
            var producto = await _services.GetAll();
           
            return Ok(ApiResponse<IEnumerable<Producto>>.Ok(producto, "Listado Obtenido"));
        }

        [HttpGet("{id:int}")]
    
        public async Task<IActionResult> GetById(int id)
        {
            var productoById = await _services.GetById(id);
            return productoById is null
                ?NotFound(ApiResponse<Producto>.Fail("Producto no encontrado"))
                : Ok(ApiResponse<Producto>.Ok(productoById, "Producto obtenido"));
           
        }

        [HttpPost]
   
        public async Task<IActionResult> AgregarProducto([FromBody] Producto product)
        {
            var newId = await _services.Create(product); /// Que ya haya registrado un nuevo producto
            var createdProducto = await _services.GetById(newId); /// 
            return CreatedAtAction(
                nameof(GetById),
                new { id = newId },
                ApiResponse<Producto>.Created(createdProducto!, "Producto creado"));

        }

        [HttpPut("{id:int}")]

        public async Task<IActionResult> Modificar(int id,[FromBody] Producto product)
        {
            product.Id = id; /// Asegurar que actualice el id correcto
            var affected = await _services.Update(product);
            return affected == 0
                ? NotFound(ApiResponse<object>.Fail("No se actualizo, quiza no existe en la tabla"))
                : Ok(ApiResponse<object>.Ok(null,"Producto actualizado"));
          
        }

        [HttpDelete("{id:int}")]
   
        public async Task<IActionResult> Eliminar(int id)
        {
            var affected = await _services.Delete(id);
            return affected == 0
                ? NotFound(ApiResponse<object>.Fail("No se elimino, quiza no existe"))
                : Ok(ApiResponse<object>.Ok(null, "Producto eliminado"));
        }

    }
}
