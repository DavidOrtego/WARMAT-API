using WarmatApi.Models;

namespace WarmatApi.Repositories;

public interface IPedidoRepository
{
    Task<List<Pedido>> GetAllAsync();
    Task<Pedido?> GetByIdAsync(int id);
    Task<int> CreateAsync(Pedido pedido);
    Task<bool> UpdateAsync(Pedido pedido);
    Task<bool> DeleteAsync(int id);
}