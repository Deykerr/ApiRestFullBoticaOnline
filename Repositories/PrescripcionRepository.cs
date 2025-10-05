using BoticaOnlineAPI.Data;
using BoticaOnlineAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BoticaOnlineAPI.Repositories
{
    public class PrescripcionRepository : IPrescripcionRepository
    {
        private readonly BoticaDbContext _context;

        public PrescripcionRepository(BoticaDbContext context)
        {
            _context = context;
        }

        public async Task<Prescripcion> AddAsync(Prescripcion prescripcion)
        {
            _context.Set<Prescripcion>().Add(prescripcion);
            await _context.SaveChangesAsync();
            return prescripcion;
        }

        public async Task<Prescripcion?> GetByIdAsync(int id)
        {
            return await _context.Set<Prescripcion>().FindAsync(id);
        }

        public async Task UpdateAsync(Prescripcion prescripcion)
        {
            _context.Set<Prescripcion>().Update(prescripcion);
            await _context.SaveChangesAsync();
        }
    }
}