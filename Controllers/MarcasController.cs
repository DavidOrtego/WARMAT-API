using Microsoft.AspNetCore.Mvc;
using WarmatApi.DTOs;
using WarmatApi.Services;

namespace WarmatApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MarcasController : ControllerBase
{
    private readonly IMarcaService _service;

    public MarcasController(IMarcaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<MarcaResponseDto>>> GetAll()
    {
        var marcas = await _service.GetAllAsync();
        return Ok(marcas);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MarcaResponseDto>> GetById(int id)
    {
        var marca = await _service.GetByIdAsync(id);
        if (marca is null)
        {
            return NotFound(new { message= $"No se encontró la marca con id {id}." });
        }
        return Ok(marca);
    }

    [HttpPost]
    public async Task<ActionResult<MarcaResponseDto>> Create([FromBody] MarcaCreateUpdateDto dto)
    {
        var creada = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new {id = creada.Id},creada);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody]MarcaCreateUpdateDto dto)
    {
        var actualizada = await _service.UpdateAsync(id, dto);
        if (!actualizada)
        {
            return NotFound(new { message = $"No se encontró la marca con id {id}." });
        }
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var (found, hasProducts) = await _service.DeleteAsync(id);
        if (!found)
            return NotFound(new { message = $"No se encontró la marca con id {id}." });
        if (hasProducts)
            return Conflict(new { message = "No se puede eliminar la marca porque tiene productos asociados." });
        return NoContent();
    }
}