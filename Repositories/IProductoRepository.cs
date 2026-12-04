using WarmatApi.Models;
using WarmatApi.DTOs;

namespace WarmatApi.Repositories;

public interface IProductoRepository
{
    Task<List<Producto>> GetAllAsync(ProductoFilterDto? filtro = null);
    Task<List<Producto>> GetByDisciplinaIdAsync(int disciplinaId);
    Task<List<Producto>> GetByMarcaIdAsync(int marcaId);
    Task<Producto?> GetByIdAsync(int id);
    Task<int> CreateAsync(Producto producto);
    Task<bool> UpdateAsync(Producto producto);
    Task<bool> DeleteAsync(int id);
    Task<bool> TienePedidosAsync(int id);
}