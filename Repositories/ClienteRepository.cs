using BoticaOnlineAPI.Data;
using BoticaOnlineAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BoticaOnlineAPI.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly BoticaDbContext _context;

        public ClienteRepository(BoticaDbContext context)
        {
            _context = context;
        }

        public async Task<Cliente?> GetByIdAsync(int id)
        {
            return await _context.Set<Cliente>().FindAsync(id);
        }

        public async Task<Cliente?> GetByEmailAsync(string email)
        {
            return await _context.Set<Cliente>()
                .FirstOrDefaultAsync(c => c.Email == email);
        }

        public async Task<Cliente> AddAsync(Cliente cliente)
        {
            _context.Set<Cliente>().Add(cliente);
            await _context.SaveChangesAsync();
            return cliente;
        }

        public async Task UpdateAsync(Cliente cliente)
        {
            _context.Set<Cliente>().Update(cliente);
            await _context.SaveChangesAsync();
        }
    }
}