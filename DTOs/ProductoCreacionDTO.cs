namespace BoticaOnlineAPI.DTOs
{
    public class ProductoCreacionDTO
    {
        // Propiedades que se pueden enviar en el POST
        public string Nombre { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
    }
}