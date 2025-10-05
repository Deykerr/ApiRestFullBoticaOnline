namespace BoticaOnlineAPI.DTOs
{
    public class ProductoActualizacionDTO
    {
        // El ID no se incluye aquí, se toma de la URL
        public string Nombre { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        // Se puede incluir si se desea la eliminación lógica, 
        // pero generalmente se maneja con DELETE:
        // public bool EsEliminado { get; set; } 
    }
}