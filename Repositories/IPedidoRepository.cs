using BoticaOnlineAPI.Models;
using BoticaOnlineAPI.DTOs; 
namespace BoticaOnlineAPI.Repositories
{
    public interface IPedidoRepository
    {
        Task<(Pedido? pedido, string error)> CrearPedidoAsync(Pedido pedido, List<DetallePedidoCreacionDTO> detallesDto);
        Task<Pedido?> GetPedidoConDetallesAsync(int id);

        Task UpdateAsync(Pedido pedido); 
         Task<IEnumerable<Pedido>> GetPedidosByClienteIdAsync(int clienteId, int page, int size);
    }
}