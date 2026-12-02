using WarmatApi.DTOs;
namespace WarmatApi.Services;
public interface IDisciplinaService
{
    Task<List<DisciplinaResponseDto>> GetAllAsync();
    Task<DisciplinaResponseDto?> GetByIdAsync(int id);
    Task<DisciplinaResponseDto> CreateAsync(DisciplinaCreateUpdateDto dto);
    Task<bool> UpdateAsync(int id, DisciplinaCreateUpdateDto dto);
    Task<(bool Found, bool HasProducts)> DeleteAsync(int id);
}