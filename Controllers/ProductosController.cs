using Microsoft.AspNetCore.Mvc;
using WarmatApi.DTOs;
using WarmatApi.Services;

namespace WarmatApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private readonly IProductoService _service;

    public ProductosController(IProductoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductoResponseDto>>> GetAll([FromQuery] ProductoFilterDto filtro)
    {
        var productos = await _service.GetAllAsync(filtro);
        return Ok(productos);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductoResponseDto>> GetById(int id)
    {
        var producto = await _service.GetByIdAsync(id);
        if (producto is null)
            return NotFound(new { message = $"No se encontró el producto con id {id}." });

        return Ok(producto);
    }

    [HttpPost]
    public async Task<ActionResult<ProductoResponseDto>> Create([FromBody] ProductoCreateUpdateDto dto)
    {
        var (creado, error) = await _service.CreateAsync(dto);
        if (error is not null)
            return BadRequest(new { message = error });

        return CreatedAtAction(nameof(GetById), new { id = creado!.Id }, creado);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] ProductoCreateUpdateDto dto)
    {
        var (found, error) = await _service.UpdateAsync(id, dto);
        if (!found)
            return NotFound(new { message = $"No se encontró el producto con id {id}." });

        if (error is not null)
            return BadRequest(new { message = error });

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var (found, hasPedidos) = await _service.DeleteAsync(id);

        if (!found)
            return NotFound(new { message = $"No se encontró el producto con id {id}." });

        if (hasPedidos)
            return Conflict(new { message = "No se puede eliminar el producto porque tiene pedidos asociados." });

        return NoContent();
    }
}