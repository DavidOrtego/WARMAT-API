using WarmatApi.DTOs;

namespace WarmatApi.Services;

public interface IClienteService
{
    Task<List<ClienteResponseDto>> GetAllAsync();
    Task<ClienteResponseDto?> GetByIdAsync(int id);
    Task<(ClienteResponseDto? Cliente, string? Error, bool IsConflict)> CreateAsync(ClienteCreateUpdateDto dto);
    Task<(bool Found, string? Error, bool IsConflict)> UpdateAsync(int id, ClienteCreateUpdateDto dto);
    Task<(bool Found, bool HasPedidos)> DeleteAsync(int id);
}