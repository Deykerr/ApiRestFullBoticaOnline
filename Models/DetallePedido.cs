using System.ComponentModel.DataAnnotations.Schema;

namespace BoticaOnlineAPI.Models
{
    public class DetallePedido
    {
        public int Id { get; set; }

        // Clave Foránea a Pedido
        public int PedidoId { get; set; }
        public Pedido Pedido { get; set; } = null!; // Propiedad de navegación

        // Clave Foránea a Producto
        public int ProductoId { get; set; }
        public Producto? Producto { get; set; }

        public int Cantidad { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PrecioUnitario { get; set; }
    }
}