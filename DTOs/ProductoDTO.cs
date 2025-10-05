namespace BoticaOnlineAPI.DTOs
{
    public class ProductoDTO
    {
        // Propiedades que se devuelven
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
    }
}