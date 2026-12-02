using WarmatApi.Models;

namespace WarmatApi.Repositories;

public interface IDisciplinaRepository
{
    Task<List<Disciplina>> GetAllAsync();
    Task<Disciplina?> GetByIdAsync(int id);
    Task<int> CreateAsync(Disciplina disciplina);
    Task<bool> UpdateAsync(Disciplina disciplina);
    Task<bool> DeleteAsync(int id);
    Task<bool> TieneProductosAsync(int id);
}