using BoticaOnlineAPI.Models;

namespace BoticaOnlineAPI.Repositories
{
    public interface IPrescripcionRepository
    {
        Task<Prescripcion> AddAsync(Prescripcion prescripcion);
        Task<Prescripcion?> GetByIdAsync(int id);
        Task UpdateAsync(Prescripcion prescripcion);
    }
}