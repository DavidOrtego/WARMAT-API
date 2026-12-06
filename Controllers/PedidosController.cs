using Microsoft.AspNetCore.Mvc;
using WarmatApi.DTOs;
using WarmatApi.Services;

namespace WarmatApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidosController : ControllerBase
{
    private readonly IPedidoService _service;

    public PedidosController(IPedidoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<PedidoResponseDto>>> GetAll([FromQuery] PedidoFilterDto filtro)
    {
        var pedidos = await _service.GetAllAsync(filtro);
        return Ok(pedidos);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PedidoResponseDto>> GetById(int id)
    {
        var pedido = await _service.GetByIdAsync(id);
        if (pedido is null)
        {
            return NotFound(new { message = $"No se encontró el pedido con id {id}." });
        }
        return Ok(pedido);
    }

    [HttpPost]
    public async Task<ActionResult<PedidoResponseDto>> Create([FromBody] PedidoCreateUpdateDto dto)
    {
        var (creado, error) = await _service.CreateAsync(dto);
        if (error is not null)
        {
            return BadRequest(new { message = error });
        }
        return CreatedAtAction(nameof(GetById), new { id = creado!.Id }, creado);
    }

     [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] PedidoCreateUpdateDto dto)
    {
        var (found, error) = await _service.UpdateAsync(id, dto);
        if (!found)
        {
            return NotFound(new { message = $"No se encontró el pedido con id {id}." });
        }
        if (error is not null)
        {
            return BadRequest(new { message = error });
        }
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var eliminado = await _service.DeleteAsync(id);
        if (!eliminado)
        {
            return NotFound(new { message = $"No se encontró el pedido con id {id}." });
        }
        return NoContent();
    }
}