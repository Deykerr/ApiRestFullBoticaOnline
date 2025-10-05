using BoticaOnlineAPI.Data;
using BoticaOnlineAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BoticaOnlineAPI.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly BoticaDbContext _context;

        public ProductoRepository(BoticaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Producto>> GetAllAsync()
        {
            
            return await _context.Productos.Where(p => !p.EsEliminado).ToListAsync();
        }

        public async Task<Producto?> GetByIdAsync(int id)
        {
            
            return await _context.Productos
                .FirstOrDefaultAsync(p => p.Id == id && !p.EsEliminado);
        }

        public async Task<Producto> AddAsync(Producto producto)
        {
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();
            return producto;
        }

        public async Task UpdateAsync(Producto producto)
        {
            _context.Productos.Update(producto);
            await _context.SaveChangesAsync();
        }

        public async Task SoftDeleteAsync(Producto producto)
        {
            producto.EsEliminado = true; 
            _context.Productos.Update(producto);
            await _context.SaveChangesAsync();
        }
    }
}