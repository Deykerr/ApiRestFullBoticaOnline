using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BoticaOnlineAPI.Models
{
    public class Pedido
    {
        public int Id { get; set; }

        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; } = null!; 

        public DateTime FechaPedido { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }

        public string Estado { get; set; } = "Pendiente";

       
        public ICollection<DetallePedido> Detalles { get; set; } = new List<DetallePedido>();

        
    public int? PrescripcionId { get; set; } 
    public Prescripcion? Prescripcion { get; set; }
    }
}