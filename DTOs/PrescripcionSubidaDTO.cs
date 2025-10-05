using System.ComponentModel.DataAnnotations;

namespace BoticaOnlineAPI.DTOs
{
    public class PrescripcionSubidaDTO
    {
        [Required]
        public int ClienteId { get; set; }
        
        // En una app real, esto sería un IFormFile (el archivo). 
        // Aquí lo simplificamos a la URL donde se "guardó".
        [Required]
        public string UrlArchivo { get; set; } = string.Empty; 
    }
}