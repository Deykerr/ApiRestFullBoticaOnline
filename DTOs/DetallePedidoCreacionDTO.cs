using System.ComponentModel.DataAnnotations;

namespace BoticaOnlineAPI.DTOs
{
    public class DetallePedidoCreacionDTO
    {
        [Required]
        public int ProductoId { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int Cantidad { get; set; }
    }
}