using System.ComponentModel.DataAnnotations;

namespace BoticaOnlineAPI.DTOs
{
    public class ClienteRegistroDTO
    {
        [Required]
        public string Nombre { get; set; } = string.Empty;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
    }
}