using Microsoft.EntityFrameworkCore;
using BoticaOnlineAPI.Models;

namespace BoticaOnlineAPI.Data
{
    public class BoticaDbContext : DbContext
    {
        public BoticaDbContext(DbContextOptions<BoticaDbContext> options)
            : base(options)
        {
        }

        public DbSet<Producto> Productos { get; set; }
        public DbSet<Cliente> Clientes { get; set; } // ¡AÑADIDO!
        public DbSet<Pedido> Pedidos { get; set; } // ¡NUEVO!
        public DbSet<DetallePedido> DetallePedidos { get; set; } // ¡NUEVO!
                                                                 // Agrega DbSet para Clientes, Pedidos, Prescripciones
        public DbSet<Prescripcion> Prescripciones { get; set; } // ¡NUEVO!
           protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Llama a la implementación base para mantener cualquier configuración por defecto
            base.OnModelCreating(modelBuilder); 

            // Configuración explícita de la relación uno-a-uno entre Pedido y Prescripcion
            modelBuilder.Entity<Pedido>()
                .HasOne(p => p.Prescripcion) // Un Pedido tiene UNA Prescripción
                .WithOne(pr => pr.Pedido)    // Y esa Prescripción está asociada con UN Pedido
                .HasForeignKey<Pedido>(p => p.PrescripcionId) // <--- ¡LA CLAVE!
                .IsRequired(false); // Permite que PrescripcionId sea NULL (opcional)

            // Configuración de eliminación lógica para Producto (opcional, pero útil)
            modelBuilder.Entity<Producto>()
                .HasQueryFilter(p => !p.EsEliminado);
        }
    }
}