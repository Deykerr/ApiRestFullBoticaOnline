using BoticaOnlineAPI.Data;
using BoticaOnlineAPI.Models;
using BoticaOnlineAPI.DTOs;
using BoticaOnlineAPI.Repositories;

using Microsoft.EntityFrameworkCore;

namespace BoticaOnlineAPI.Repositories
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly BoticaDbContext _context;

        public PedidoRepository(BoticaDbContext context)
        {
            _context = context;
        }

        public async Task<Pedido?> GetPedidoConDetallesAsync(int id)
        {
            return await _context.Pedidos
                .Include(p => p.Detalles)
                .ThenInclude(d => d.Producto) 
                .FirstOrDefaultAsync(p => p.Id == id);
        }

       
        public async Task UpdateAsync(Pedido pedido)
        {
            _context.Pedidos.Update(pedido);
            await _context.SaveChangesAsync();
        }
        
         public async Task<IEnumerable<Pedido>> GetPedidosByClienteIdAsync(int clienteId, int page, int size)
        {
            return await _context.Pedidos
                .Where(p => p.ClienteId == clienteId)
                 .Include(p => p.Detalles)
                  .Include(p => p.Prescripcion) 
                  .Include(p => p.Cliente)
                .OrderByDescending(p => p.FechaPedido) // Ordenar por fecha más reciente
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync();
        }

        public async Task<(Pedido? pedido, string error)> CrearPedidoAsync(Pedido pedido, List<DetallePedidoCreacionDTO> detallesDto)
        {

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                decimal totalCalculado = 0;
                var listaDetalles = new List<DetallePedido>();


                foreach (var detalleDto in detallesDto)
                {

                    var producto = await _context.Productos
                        .FirstOrDefaultAsync(p => p.Id == detalleDto.ProductoId);

                    if (producto == null)
                    {
                        return (null, $"Producto ID {detalleDto.ProductoId} no existe.");
                    }


                    if (producto.Stock < detalleDto.Cantidad)
                    {
                        return (null, $"Stock insuficiente para {producto.Nombre}. Disponible: {producto.Stock}.");
                    }


                    producto.Stock -= detalleDto.Cantidad;
                    _context.Productos.Update(producto);

                    var detalle = new DetallePedido
                    {
                        ProductoId = detalleDto.ProductoId,
                        Cantidad = detalleDto.Cantidad,
                        PrecioUnitario = producto.Precio
                    };
                    listaDetalles.Add(detalle);

                    totalCalculado += detalle.Cantidad * detalle.PrecioUnitario;
                }


                pedido.Total = totalCalculado;
                pedido.Detalles = listaDetalles;
                pedido.Estado = "Procesando";

                _context.Pedidos.Add(pedido);
                await _context.SaveChangesAsync();


                await transaction.CommitAsync();

                return (pedido, string.Empty);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (null, $"Error al crear pedido: {ex.Message}");
            }
        }
    }
}