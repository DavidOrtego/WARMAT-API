using WarmatApi.DTOs;
using WarmatApi.Repositories;

namespace WarmatApi.Services;

public class EstadisticasService : IEstadisticasService
{
    private readonly IEstadisticasRepository _repository;

    public EstadisticasService(IEstadisticasRepository repository)
    {
        _repository = repository;
    }

    public Task<ResumenVentasDto> GetResumenVentasAsync()
        => _repository.GetResumenVentasAsync();

    public Task<List<ProductosPorDisciplinaDto>> GetProductosPorDisciplinaAsync()
        => _repository.GetProductosPorDisciplinaAsync();
}
