namespace BoticaOnlineAPI.DTOs
{
    // Usamos este DTO como target para JsonPatch
    public class ClienteActualizacionDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        // El email y la contraseña usualmente se cambian en endpoints separados.
    }
}