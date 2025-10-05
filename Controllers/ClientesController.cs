using Microsoft.AspNetCore.Mvc;
using BoticaOnlineAPI.Repositories;
using BoticaOnlineAPI.Models;
using BoticaOnlineAPI.DTOs;
using System.Net;
using Microsoft.AspNetCore.JsonPatch;

namespace BoticaOnlineAPI.Controllers
{
    // RUTA: /api/v1/clientes
    [ApiController]
    [Route("api/v1/[controller]")]
    public class ClientesController : ControllerBase
    {
        private readonly IClienteRepository _repository;
         private readonly IPedidoRepository _pedidoRepository;

        public ClientesController(IClienteRepository repository)
        {
            _repository = repository;
        }

        // -------------------------------------------------------------------
        // ENDPOINT: Registrar nuevo cliente
        // MÉTODO: POST
        // RUTA: /api/v1/clientes
        // -------------------------------------------------------------------
        [HttpPost]
        public async Task<ActionResult<ClientePerfilDTO>> RegistrarCliente(ClienteRegistroDTO registroDto)
        {

            var clienteExistente = await _repository.GetByEmailAsync(registroDto.Email);
            if (clienteExistente != null)
            {

                return Conflict(new
                {
                    errorMessage = "El email ya está registrado.",
                    applicationErrorCode = "BOT-CONF-001"
                });
            }

            // Simular Hashing de Contraseña
            var passwordHash = $"HASH_{registroDto.Password}";

            var cliente = new Cliente
            {
                Nombre = registroDto.Nombre,
                Email = registroDto.Email,
                PasswordHash = passwordHash,
                Telefono = registroDto.Telefono,
                Direccion = registroDto.Direccion
            };

            var nuevoCliente = await _repository.AddAsync(cliente);


            var clienteDto = new ClientePerfilDTO
            {
                Id = nuevoCliente.Id,
                Nombre = nuevoCliente.Nombre,
                Email = nuevoCliente.Email,
                Telefono = nuevoCliente.Telefono,
                Direccion = nuevoCliente.Direccion
            };


            return CreatedAtAction(nameof(GetPerfil), new { id = nuevoCliente.Id }, clienteDto);
        }

        // -------------------------------------------------------------------
        // ENDPOINT: Obtener perfil de cliente 
        // MÉTODO: GET
        // RUTA: /api/v1/clientes/perfil
        // -------------------------------------------------------------------
        [HttpGet("perfil")]
        public async Task<ActionResult<ClientePerfilDTO>> GetPerfil()
        {
            int clienteId = 1;

            var cliente = await _repository.GetByIdAsync(clienteId);

            if (cliente == null)
            {

                return Unauthorized(new
                {
                    errorMessage = "Acceso denegado. Cliente no autenticado.",
                    httpStatusCode = 401
                });
            }

            var clienteDto = new ClientePerfilDTO
            {
                Id = cliente.Id,
                Nombre = cliente.Nombre,
                Email = cliente.Email,
                Telefono = cliente.Telefono,
                Direccion = cliente.Direccion
            };

            return Ok(clienteDto);
        }


        // MÉTODO: GET
        // RUTA: /api/v1/clientes/{id}
        // CÓDIGO ESPERADO: 200 OK / 404 Not Found / 403 Forbidden
        // -------------------------------------------------------------------
        [HttpGet("{id}")] // Usa el ID en la ruta
        public async Task<ActionResult<ClientePerfilDTO>> GetClienteById(int id)
        {

            var cliente = await _repository.GetByIdAsync(id);

            if (cliente == null)
            {
                // Escenario: Cliente no encontrado
                return NotFound(new
                {
                    errorMessage = $"Cliente con ID {id} no fue encontrado.",
                    httpStatusCode = 404
                }); // 404 Not Found
            }

            // Mapeo a DTO
            var clienteDto = new ClientePerfilDTO
            {
                Id = cliente.Id,
                Nombre = cliente.Nombre,
                Email = cliente.Email,
                Telefono = cliente.Telefono,
                Direccion = cliente.Direccion
            };

            return Ok(clienteDto); // 200 OK
        }

        // ENDPOINT: Actualizar información de cliente por ID (SOLO ADMIN/EMPLEADO)
        // MÉTODO: PATCH
        // RUTA: /api/v1/clientes/{id} 
        // CÓDIGO ESPERADO: 200 OK / 400 Bad Request / 404 Not Found
        // -------------------------------------------------------------------
        [HttpPatch("{id}")] // Usa el ID en la ruta
        public async Task<IActionResult> PatchClienteById(int id, [FromBody] JsonPatchDocument<ClienteActualizacionDTO> patchDoc)
        {
            var cliente = await _repository.GetByIdAsync(id);

            if (cliente == null)
            {
                return NotFound(new
                {
                    errorMessage = $"Cliente con ID {id} no encontrado para actualizar.",
                    httpStatusCode = 404
                });
            }

            var clienteDtoToPatch = new ClienteActualizacionDTO
            {
                Nombre = cliente.Nombre,
                Telefono = cliente.Telefono,
                Direccion = cliente.Direccion
            };

            patchDoc.ApplyTo(clienteDtoToPatch, ModelState);

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); 
            }

            cliente.Nombre = clienteDtoToPatch.Nombre;
            cliente.Telefono = clienteDtoToPatch.Telefono;
            cliente.Direccion = clienteDtoToPatch.Direccion;

            await _repository.UpdateAsync(cliente);

            return Ok(new ClientePerfilDTO
            {
                Id = cliente.Id,
                Nombre = cliente.Nombre,
                Email = cliente.Email,
                Telefono = cliente.Telefono,
                Direccion = cliente.Direccion
            }); // 200 OK
        }

       
                // -------------------------------------------------------------------
        // MÉTODO: GET
        // RUTA: /api/v1/clientes/{clienteId}/pedidos
        // CÓDIGO ESPERADO: 200 OK / 404 Not Found
        // -------------------------------------------------------------------
        [HttpGet("{clienteId}/pedidos")]
        public async Task<ActionResult<IEnumerable<PedidoRespuestaDTO>>> GetPedidosByClienteId(
            int clienteId, 
            [FromQuery] int page = 1, 
            [FromQuery] int size = 10)
        {
            var cliente = await _repository.GetByIdAsync(clienteId);
            if (cliente == null)
            {
                return NotFound(new { 
                    errorMessage = $"Cliente con ID {clienteId} no encontrado.", 
                    httpStatusCode = 404 
                });
            }

 
            var pedidos = await _pedidoRepository.GetPedidosByClienteIdAsync(clienteId, page, size);

           var pedidosDto = pedidos.Select(p => new PedidoRespuestaDTO
            {
                Id = p.Id,
                ClienteId = p.ClienteId,
                Estado = p.Estado,
                Total = p.Total,
             
                FechaPedido = p.FechaPedido.ToString("yyyy-MM-dd"),
                
                
            }).ToList();
            
        
            return Ok(pedidosDto); 
        }

    }
}