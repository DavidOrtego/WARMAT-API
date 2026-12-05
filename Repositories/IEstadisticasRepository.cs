using WarmatApi.DTOs;

namespace WarmatApi.Repositories;

public interface IEstadisticasRepository
{
    Task<ResumenVentasDto> GetResumenVentasAsync();
    Task<List<ProductosPorDisciplinaDto>> GetProductosPorDisciplinaAsync();
}
