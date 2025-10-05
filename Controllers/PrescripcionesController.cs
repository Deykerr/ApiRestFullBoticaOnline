using Microsoft.AspNetCore.Mvc;
using BoticaOnlineAPI.Repositories;
using BoticaOnlineAPI.Models;
using BoticaOnlineAPI.DTOs;
using System.Net;

namespace BoticaOnlineAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class PrescripcionesController : ControllerBase
    {
        private readonly IPrescripcionRepository _prescripcionRepository;
        private readonly IPedidoRepository _pedidoRepository; 

        public PrescripcionesController(IPrescripcionRepository prescripcionRepository, IPedidoRepository pedidoRepository)
        {
            _prescripcionRepository = prescripcionRepository;
            _pedidoRepository = pedidoRepository;
        }

        // -------------------------------------------------------------------
        // ENDPOINT: Subir prescripción médica
        // MÉTODO: POST
        // RUTA: /api/v1/prescripciones
        // CÓDIGO ESPERADO: 201 Created
        // -------------------------------------------------------------------
        [HttpPost]
        public async Task<ActionResult<PrescripcionDTO>> SubirPrescripcion(PrescripcionSubidaDTO subidaDto)
        {

            var prescripcion = new Prescripcion
            {
                ClienteId = subidaDto.ClienteId,
                UrlArchivo = subidaDto.UrlArchivo, 
                EstadoValidacion = "Pendiente"
            };

            var nuevaPrescripcion = await _prescripcionRepository.AddAsync(prescripcion);

            var prescripcionDto = new PrescripcionDTO
            {
                Id = nuevaPrescripcion.Id,
                ClienteId = nuevaPrescripcion.ClienteId,
                UrlArchivo = nuevaPrescripcion.UrlArchivo,
                EstadoValidacion = nuevaPrescripcion.EstadoValidacion,
                FechaSubida = nuevaPrescripcion.FechaSubida.ToShortDateString()
            };

            // 201 Created
            return CreatedAtAction(nameof(GetPrescripcion), new { id = nuevaPrescripcion.Id }, prescripcionDto);
        }

        [HttpGet("{id}")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<ActionResult<PrescripcionDTO>> GetPrescripcion(int id)
        {
            var prescripcion = await _prescripcionRepository.GetByIdAsync(id);
            if (prescripcion == null) return NotFound();

            return Ok(new PrescripcionDTO
            {
                Id = prescripcion.Id,
                ClienteId = prescripcion.ClienteId,
                UrlArchivo = prescripcion.UrlArchivo,
                EstadoValidacion = prescripcion.EstadoValidacion,
                FechaSubida = prescripcion.FechaSubida.ToShortDateString(),
                NotasValidacion = prescripcion.NotasValidacion
            });
        }


        // -------------------------------------------------------------------
        // ENDPOINT: Validar prescripción (Solo Admin/Farmacéutico)
        // MÉTODO: PATCH
        // RUTA: /api/v1/prescripciones/{id}/validar
        // CÓDIGO ESPERADO: 200 OK / 403 Forbidden / 404 Not Found
        // -------------------------------------------------------------------
        [HttpPatch("{id}/validar")]
        public async Task<IActionResult> ValidarPrescripcion(int id, PrescripcionValidacionDTO validacionDto)
        {
            var prescripcion = await _prescripcionRepository.GetByIdAsync(id);

            if (prescripcion == null)
            {
                return NotFound(); 
            }
            
            prescripcion.EstadoValidacion = validacionDto.EsValida ? "Validada" : "Rechazada";
            prescripcion.NotasValidacion = validacionDto.Notas;

            await _prescripcionRepository.UpdateAsync(prescripcion);

            return Ok(new { mensaje = $"Prescripción {id} actualizada a {prescripcion.EstadoValidacion}" }); // 200 OK
        }

        // -------------------------------------------------------------------
        // ENDPOINT: Asociar prescripción a pedido
        // MÉTODO: PATCH
        // RUTA: /api/v1/pedidos/{pedidoId}/asociar-prescripcion/{prescripcionId}
        // CÓDIGO ESPERADO: 200 OK / 404 Not Found / 409 Conflict (si la prescripción no está validada)
        // -------------------------------------------------------------------
        [HttpPatch("/api/v1/pedidos/{pedidoId}/asociar-prescripcion/{prescripcionId}")]
        public async Task<IActionResult> AsociarPrescripcionAPedido(int pedidoId, int prescripcionId)
        {
            var pedido = await _pedidoRepository.GetPedidoConDetallesAsync(pedidoId);
            var prescripcion = await _prescripcionRepository.GetByIdAsync(prescripcionId);

            if (pedido == null || prescripcion == null)
            {
                return NotFound(new { errorMessage = "Pedido o Prescripción no encontrado." }); 
            }

            if (prescripcion.EstadoValidacion != "Validada")
            {
                 return Conflict(new { 
                    errorMessage = "La prescripción no ha sido validada y no puede asociarse al pedido.",
                    applicationErrorCode = "BOT-PRES-001"
                }); 
            }

            pedido.PrescripcionId = prescripcion.Id; 
            prescripcion.PedidoId = pedido.Id;

            await _pedidoRepository.UpdateAsync(pedido);
            await _prescripcionRepository.UpdateAsync(prescripcion);

            return Ok(new { mensaje = $"Prescripción {prescripcionId} asociada al Pedido {pedidoId}." }); // 200 OK
        }
    }
}