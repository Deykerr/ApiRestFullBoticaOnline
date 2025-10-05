namespace BoticaOnlineAPI.DTOs
{
    public class PrescripcionDTO
    {
        public int Id { get; set; }
        public int? ClienteId { get; set; }
        public int? PedidoId { get; set; }
        public string UrlArchivo { get; set; } = string.Empty;
        public string EstadoValidacion { get; set; } = string.Empty;
        public string FechaSubida { get; set; } = string.Empty;
        public string? NotasValidacion { get; set; }
    }
}