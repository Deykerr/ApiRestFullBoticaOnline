using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BoticaOnlineAPI.DTOs
{
    public class PedidoCreacionDTO
    {
        // En un sistema con JWT, el ClienteId se tomaría del token de autenticación.
        // Lo incluimos aquí para simplificar las pruebas.
        [Required]
        public int ClienteId { get; set; } 
        
        [Required]
        public List<DetallePedidoCreacionDTO> Detalles { get; set; } = new List<DetallePedidoCreacionDTO>();
    }
}