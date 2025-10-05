using Microsoft.AspNetCore.Mvc;
using BoticaOnlineAPI.Repositories;
using BoticaOnlineAPI.Models;
using BoticaOnlineAPI.DTOs;
using Microsoft.AspNetCore.JsonPatch;
using System.Net;

namespace BoticaOnlineAPI.Controllers
{
    // RUTA: /api/v1/productos
    [ApiController]
    [Route("api/v1/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly IProductoRepository _repository;

        public ProductosController(IProductoRepository repository)
        {
            _repository = repository;
        }

        // -------------------------------------------------------------------
        // ENDPOINT: Listar todos los productos
        // MÉTODO: GET
        // RUTA: /api/v1/productos?page=1&size=10
        // CÓDIGO ESPERADO: 200 OK
        // -------------------------------------------------------------------
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductoDTO>>> GetProductos(
            [FromQuery] int page = 1,
            [FromQuery] int size = 10,
            [FromQuery] string? categoria = null)
        {
            var productos = await _repository.GetAllAsync();

            var productosDTO = productos
                .Select(p => new ProductoDTO
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    Categoria = p.Categoria,
                    Precio = p.Precio,
                    Stock = p.Stock
                })
                .Skip((page - 1) * size)
                .Take(size)
                .ToList();

            return Ok(productosDTO); // 200 OK
        }

        // -------------------------------------------------------------------
        // ENDPOINT: Obtener producto por ID
        // MÉTODO: GET
        // RUTA: /api/v1/productos/{id}
        // CÓDIGO ESPERADO: 200 OK / 404 Not Found
        // -------------------------------------------------------------------
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductoDTO>> GetProducto(int id)
        {
            var producto = await _repository.GetByIdAsync(id);

            if (producto == null)
            {
                return NotFound(new
                {
                    errorMessage = "El producto no fue encontrado.",
                    httpStatusCode = (int)HttpStatusCode.NotFound
                }); 
            }

            var productoDTO = new ProductoDTO
            {
                Id = producto.Id,
                Nombre = producto.Nombre,
                Categoria = producto.Categoria,
                Precio = producto.Precio,
                Stock = producto.Stock
            };

            return Ok(productoDTO); 
        }

        // -------------------------------------------------------------------
        // ENDPOINT: Crear nuevo producto (SOLO ADMINISTRADORES)
        // MÉTODO: POST
        // RUTA: /api/v1/productos
        // CÓDIGO ESPERADO: 201 Created / 400 Bad Request
        // -------------------------------------------------------------------
        [HttpPost]
        public async Task<ActionResult<ProductoDTO>> PostProducto(ProductoCreacionDTO productoDto)
        {
            var producto = new Producto
            {
                Nombre = productoDto.Nombre,
                Categoria = productoDto.Categoria,
                Precio = productoDto.Precio,
                Stock = productoDto.Stock
            };

            if (producto.Stock < 0)
            {
                return BadRequest(new
                {
                    errorMessage = "El stock inicial no puede ser negativo.",
                    applicationErrorCode = "BOT-VAL-001"
                });
            }

            var nuevoProducto = await _repository.AddAsync(producto);

            var nuevoProductoDTO = new ProductoDTO
            {
                Id = nuevoProducto.Id,
                Nombre = nuevoProducto.Nombre,
                Categoria = nuevoProducto.Categoria,
                Precio = nuevoProducto.Precio,
                Stock = nuevoProducto.Stock
            };

            return CreatedAtAction(nameof(GetProducto), new { id = nuevoProductoDTO.Id }, nuevoProductoDTO);
        }

        // -------------------------------------------------------------------
        // ENDPOINT: Eliminar producto (eliminación lógica)
        // MÉTODO: DELETE
        // RUTA: /api/v1/productos/{id}
        // CÓDIGO ESPERADO: 204 No Content / 404 Not Found
        // -------------------------------------------------------------------
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProducto(int id)
        {
            var producto = await _repository.GetByIdAsync(id);

            if (producto == null)
            {
                return NotFound();
            }

            await _repository.SoftDeleteAsync(producto);

            return NoContent();
        }

        // -------------------------------------------------------------------
        // ENDPOINT: Actualizar producto existente (Reemplazo Completo)
        // MÉTODO: PUT
        // RUTA: /api/v1/productos/{id}
        // CÓDIGO ESPERADO: 200 OK / 400 Bad Request / 404 Not Found
        // -------------------------------------------------------------------
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProducto(int id, ProductoActualizacionDTO productoDto)
        {

            var productoExistente = await _repository.GetByIdAsync(id);

            if (productoExistente == null)
            {
                return NotFound(new
                {
                    errorMessage = $"Producto con ID {id} no encontrado para actualizar.",
                    httpStatusCode = 404
                });
            }

            productoExistente.Nombre = productoDto.Nombre;
            productoExistente.Categoria = productoDto.Categoria;
            productoExistente.Precio = productoDto.Precio;
            productoExistente.Stock = productoDto.Stock;

            await _repository.UpdateAsync(productoExistente);

            var productoActualizadoDTO = new ProductoDTO
            {
                Id = productoExistente.Id,
                Nombre = productoExistente.Nombre,
                Categoria = productoExistente.Categoria,
                Precio = productoExistente.Precio,
                Stock = productoExistente.Stock
            };

            return Ok(productoActualizadoDTO);
        }

// -------------------------------------------------------------------
// ENDPOINT: Actualización parcial de un producto
// MÉTODO: PATCH
// RUTA: /api/v1/productos/{id}
// CÓDIGO ESPERADO: 200 OK / 404 Not Found
// -------------------------------------------------------------------
[HttpPatch("{id}")]
public async Task<IActionResult> PatchProducto(int id, [FromBody] JsonPatchDocument<ProductoActualizacionDTO> patchDoc)
{
    var productoExistente = await _repository.GetByIdAsync(id);

    if (productoExistente == null)
    {
        return NotFound(); // 404 Not Found
    }

    var productoDtoToPatch = new ProductoActualizacionDTO
    {
        Nombre = productoExistente.Nombre,
        Categoria = productoExistente.Categoria,
        Precio = productoExistente.Precio,
        Stock = productoExistente.Stock
    };

    patchDoc.ApplyTo(productoDtoToPatch, ModelState);

    if (!ModelState.IsValid)
    {
        return BadRequest(ModelState);
    }

    productoExistente.Nombre = productoDtoToPatch.Nombre;
    productoExistente.Categoria = productoDtoToPatch.Categoria;
    productoExistente.Precio = productoDtoToPatch.Precio;
    productoExistente.Stock = productoDtoToPatch.Stock;

    await _repository.UpdateAsync(productoExistente);

    return Ok(new ProductoDTO 
    { 
        Id = productoExistente.Id, 
        Nombre = productoExistente.Nombre, 
    }); // 200 OK
}

    }
}