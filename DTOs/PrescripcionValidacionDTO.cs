using System.ComponentModel.DataAnnotations;

namespace BoticaOnlineAPI.DTOs
{
    public class PrescripcionValidacionDTO
    {
        [Required]
        public bool EsValida { get; set; } // true para Validada, false para Rechazada
        
        public string? Notas { get; set; } // Justificación
    }
}