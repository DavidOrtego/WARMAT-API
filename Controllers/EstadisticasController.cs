using Microsoft.AspNetCore.Mvc;
using WarmatApi.DTOs;
using WarmatApi.Services;

namespace WarmatApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EstadisticasController : ControllerBase
{
    private readonly IEstadisticasService _service;

    public EstadisticasController(IEstadisticasService service)
    {
        _service = service;
    }

    [HttpGet("ventas")]
    public async Task<ActionResult<ResumenVentasDto>> GetResumenVentas()
    {
        var resumen = await _service.GetResumenVentasAsync();
        return Ok(resumen);
    }

    [HttpGet("productos-por-disciplina")]
    public async Task<ActionResult<List<ProductosPorDisciplinaDto>>> GetProductosPorDisciplina()
    {
        var estadisticas = await _service.GetProductosPorDisciplinaAsync();
        return Ok(estadisticas);
    }
}
