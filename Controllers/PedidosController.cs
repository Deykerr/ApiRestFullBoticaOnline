using Microsoft.AspNetCore.Mvc;
using BoticaOnlineAPI.Repositories;
using BoticaOnlineAPI.Models;
using BoticaOnlineAPI.DTOs;
using System.Net;
using Microsoft.EntityFrameworkCore;

namespace BoticaOnlineAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly IPedidoRepository _pedidoRepository;
        private readonly IClienteRepository _clienteRepository;

        public PedidosController(IPedidoRepository pedidoRepository, IClienteRepository clienteRepository)
        {
            _pedidoRepository = pedidoRepository;
            _clienteRepository = clienteRepository;
        }

        // -------------------------------------------------------------------
        // ENDPOINT: Crear nuevo pedido
        // MÉTODO: POST
        // RUTA: /api/v1/pedidos
        // -------------------------------------------------------------------
        [HttpPost]
        public async Task<ActionResult<PedidoRespuestaDTO>> PostPedido(PedidoCreacionDTO pedidoDto)
        {
            var cliente = await _clienteRepository.GetByIdAsync(pedidoDto.ClienteId);
            if (cliente == null)
            {
                return NotFound(new { 
                    errorMessage = $"Cliente ID {pedidoDto.ClienteId} no existe.", 
                    httpStatusCode = (int)HttpStatusCode.NotFound 
                });
            }

            if (pedidoDto.Detalles == null || !pedidoDto.Detalles.Any())
            {
                 return BadRequest(new { 
                    errorMessage = "El pedido debe contener al menos un artículo.",
                    applicationErrorCode = "BOT-VAL-PED-001"
                }); 
            }
            
            var nuevoPedido = new Pedido
            {
                ClienteId = pedidoDto.ClienteId,
                FechaPedido = DateTime.Now,
            };

            var (pedidoCreado, error) = await _pedidoRepository.CrearPedidoAsync(nuevoPedido, pedidoDto.Detalles);

            if (pedidoCreado == null)
            {
                return BadRequest(new { 
                    errorMessage = error,
                    applicationErrorCode = "BOT-ERR-PED-002"
                });
            }

            var respuestaDto = new PedidoRespuestaDTO
            {
                Id = pedidoCreado.Id,
                ClienteId = pedidoCreado.ClienteId,
                Estado = pedidoCreado.Estado,
                Total = pedidoCreado.Total,
                FechaPedido = pedidoCreado.FechaPedido.ToShortDateString(),
            };

            return CreatedAtAction(nameof(GetPedido), new { id = respuestaDto.Id }, respuestaDto); // 201 Created
        }

        // -------------------------------------------------------------------
        // ENDPOINT: Obtener pedido por ID
        // MÉTODO: GET
        // RUTA: /api/v1/pedidos/{id}
        // CÓDIGO ESPERADO: 200 OK / 404 Not Found
        // -------------------------------------------------------------------
        [HttpGet("{id}")]
        public async Task<ActionResult<PedidoRespuestaDTO>> GetPedido(int id)
        {
            var pedido = await _pedidoRepository.GetPedidoConDetallesAsync(id);

            if (pedido == null)
            {
                return NotFound(new { 
                    errorMessage = "Pedido no encontrado.", 
                    httpStatusCode = (int)HttpStatusCode.NotFound 
                });
            }

            var detallesDto = pedido.Detalles.Select(d => new DetallePedidoDTO
            {
                ProductoId = d.ProductoId,
                ProductoNombre = d.Producto.Nombre, 
                Cantidad = d.Cantidad,
                PrecioUnitario = d.PrecioUnitario,
                Subtotal = d.Cantidad * d.PrecioUnitario
            }).ToList();

            var respuestaDto = new PedidoRespuestaDTO
            {
                Id = pedido.Id,
                ClienteId = pedido.ClienteId,
                Estado = pedido.Estado,
                Total = pedido.Total,
                FechaPedido = pedido.FechaPedido.ToString("yyyy-MM-dd"),
                Detalles = detallesDto
            };
            
            return Ok(respuestaDto); 
        }
    }
}