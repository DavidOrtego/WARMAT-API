using WarmatApi.DTOs;

namespace WarmatApi.Services;

public interface IProductoService
{
    Task<List<ProductoResponseDto>> GetAllAsync(ProductoFilterDto? filtro = null);
    Task<List<ProductoResponseDto>> GetByDisciplinaIdAsync(int disciplinaId);
    Task<List<ProductoResponseDto>> GetByMarcaIdAsync(int marcaId);
    Task<ProductoResponseDto?> GetByIdAsync(int id);
    Task<(ProductoResponseDto? Producto, string? Error)> CreateAsync(ProductoCreateUpdateDto dto);
    Task<(bool Found, string? Error)> UpdateAsync(int id, ProductoCreateUpdateDto dto);
    Task<(bool Found, bool HasPedidos)> DeleteAsync(int id);
}