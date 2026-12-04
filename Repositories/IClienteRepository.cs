using WarmatApi.Models;

namespace WarmatApi.Repositories;

public interface IClienteRepository
{
    Task<List<Cliente>> GetAllAsync();
    Task<Cliente?> GetByIdAsync(int id);
    Task<int> CreateAsync(Cliente cliente);
    Task<bool> UpdateAsync(Cliente cliente);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExisteEmailAsync(string email, int? excludeId = null);
    Task<bool> TienePedidosAsync(int id);
}