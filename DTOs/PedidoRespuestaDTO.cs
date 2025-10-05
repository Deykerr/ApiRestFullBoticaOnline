namespace BoticaOnlineAPI.DTOs
{
    public class PedidoRespuestaDTO
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public string Estado { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public string FechaPedido { get; set; } = string.Empty;

       public List<DetallePedidoDTO> Detalles { get; set; } = new List<DetallePedidoDTO>();
    }
}