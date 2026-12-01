using WarmatApi.DTOs;

namespace WarmatApi.Services;

public interface IMarcaService
{
    Task<List<MarcaResponseDto>> GetAllAsync();
    Task<MarcaResponseDto?> GetByIdAsync(int id);
    Task<MarcaResponseDto> CreateAsync(MarcaCreateUpdateDto dto);
    Task<bool> UpdateAsync(int id, MarcaCreateUpdateDto dto);
    Task<(bool Found, bool HasProducts)> DeleteAsync(int id);
}