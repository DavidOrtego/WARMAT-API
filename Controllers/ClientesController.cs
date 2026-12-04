using Microsoft.AspNetCore.Mvc;
using WarmatApi.DTOs;
using WarmatApi.Services;

namespace WarmatApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _service;
    private readonly IPedidoService _pedidoService;

    public ClientesController(IClienteService service, IPedidoService pedidoService)
    {
        _service = service;
        _pedidoService = pedidoService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ClienteResponseDto>>> GetAll()
    {
        var clientes = await _service.GetAllAsync();
        return Ok(clientes);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClienteResponseDto>> GetById(int id)
    {
        var cliente = await _service.GetByIdAsync(id);
        if (cliente is null)
            return NotFound(new { message = $"No se encontró el cliente con id {id}." });

        return Ok(cliente);
    }

    [HttpGet("{id:int}/pedidos")]
    public async Task<ActionResult<List<PedidoResponseDto>>> GetPedidos(int id)
    {
        var cliente = await _service.GetByIdAsync(id);
        if (cliente is null)
            return NotFound(new { message = $"No se encontró el cliente con id {id}." });

        var pedidos = await _pedidoService.GetByClienteIdAsync(id);
        return Ok(pedidos);
    }

    [HttpPost]
    public async Task<ActionResult<ClienteResponseDto>> Create([FromBody] ClienteCreateUpdateDto dto)
    {
        var (creado, error, isConflict) = await _service.CreateAsync(dto);
        if (error is not null)
            return isConflict ? Conflict(new { message = error }) : BadRequest(new { message = error });

        return CreatedAtAction(nameof(GetById), new { id = creado!.Id }, creado);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] ClienteCreateUpdateDto dto)
    {
        var (found, error, isConflict) = await _service.UpdateAsync(id, dto);
        if (!found)
            return NotFound(new { message = $"No se encontró el cliente con id {id}." });

        if (error is not null)
            return isConflict ? Conflict(new { message = error }) : BadRequest(new { message = error });

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var (found, hasPedidos) = await _service.DeleteAsync(id);

        if (!found)
            return NotFound(new { message = $"No se encontró el cliente con id {id}." });

        if (hasPedidos)
            return Conflict(new { message = "No se puede eliminar el cliente porque tiene pedidos asociados." });

        return NoContent();
    }
}