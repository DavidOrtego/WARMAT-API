using WarmatApi.Models;

namespace WarmatApi.Repositories;

public interface IMarcaRepository
{
    Task<List<Marca>> GetAllAsync();
    Task<Marca?> GetByIdAsync(int id);
    Task<int> CreateAsync(Marca marca);
    Task<bool> UpdateAsync(Marca marca);
    Task<bool> DeleteAsync(int id);
    Task<bool> TieneProductosAsync(int id);
}