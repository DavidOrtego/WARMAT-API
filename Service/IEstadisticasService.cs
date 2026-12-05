using WarmatApi.DTOs;

namespace WarmatApi.Services;

public interface IEstadisticasService
{
    Task<ResumenVentasDto> GetResumenVentasAsync();
    Task<List<ProductosPorDisciplinaDto>> GetProductosPorDisciplinaAsync();
}
