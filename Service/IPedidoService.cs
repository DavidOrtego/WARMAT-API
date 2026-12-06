using WarmatApi.DTOs;

namespace WarmatApi.Services;

public interface IPedidoService
{
    Task<List<PedidoResponseDto>> GetAllAsync(PedidoFilterDto? filtro = null);
    Task<List<PedidoResponseDto>> GetByClienteIdAsync(int clienteId);
    Task<PedidoResponseDto?> GetByIdAsync(int id);
    Task<(PedidoResponseDto? Pedido, string? Error)> CreateAsync(PedidoCreateUpdateDto dto);
    Task<(bool Found, string? Error)> UpdateAsync(int id, PedidoCreateUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}