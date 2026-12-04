using WarmatApi.Models;
using WarmatApi.DTOs;

namespace WarmatApi.Repositories;

public interface IPedidoRepository
{
    Task<List<Pedido>> GetAllAsync(PedidoFilterDto? filtro = null);
    Task<List<Pedido>> GetByClienteIdAsync(int clienteId);
    Task<Pedido?> GetByIdAsync(int id);
    Task<int> CreateAsync(Pedido pedido);
    Task<bool> UpdateAsync(Pedido pedido);
    Task<bool> DeleteAsync(int id);
}