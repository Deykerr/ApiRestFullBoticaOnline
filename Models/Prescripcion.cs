using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BoticaOnlineAPI.Models
{
    public class Prescripcion
    {
        public int Id { get; set; }

      
        public int? ClienteId { get; set; }
        public Cliente? Cliente { get; set; }

      
        public int? PedidoId { get; set; }
        public Pedido? Pedido { get; set; }

   
        public string UrlArchivo { get; set; } = string.Empty;

        public DateTime FechaSubida { get; set; } = DateTime.Now;

    
        public string EstadoValidacion { get; set; } = "Pendiente"; 
        

        public string? NotasValidacion { get; set; }
    }
}