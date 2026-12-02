using Microsoft.AspNetCore.Mvc;
using WarmatApi.DTOs;
using WarmatApi.Services;

namespace WarmatApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DisciplinasController : ControllerBase
{
    private readonly IDisciplinaService _service;

    public DisciplinasController(IDisciplinaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<DisciplinaResponseDto>>> GetAll()
    {
        var disciplinas = await _service.GetAllAsync();
        return Ok(disciplinas);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DisciplinaResponseDto>> GetById(int id)
    {
        var disciplina = await _service.GetByIdAsync(id);
        if (disciplina is null)
        {
            return NotFound(new { message = $"No se encontró la disciplina con id {id}." });
        }
        return Ok(disciplina);
    }

    [HttpPost]
    public async Task<ActionResult<DisciplinaCreateUpdateDto>> Create([FromBody] DisciplinaCreateUpdateDto dto)
    {
        var creada = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new {id = creada.Id}, creada);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] DisciplinaCreateUpdateDto dto)
    {
        var actualizada = await _service.UpdateAsync(id, dto);
        if (!actualizada)
        {
            return NotFound(new {message = $"No se encontró la disciplina con id {id}."});
        }
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var (found, hasProducts) = await _service.DeleteAsync(id);
        if (!found){
            return NotFound(new { message = $"No se encontró la disciplina con id {id}." });
        }
        if (hasProducts){
            return Conflict(new { message = "No se puede eliminar la disciplina porque tiene productos asociados." });
        }
        return NoContent();
    }
}