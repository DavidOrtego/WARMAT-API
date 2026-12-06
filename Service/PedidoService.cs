using WarmatApi.DTOs;
using WarmatApi.Models;
using WarmatApi.Repositories;

namespace WarmatApi.Services;

public class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IClienteRepository _clienteRepository;
    private readonly IProductoRepository _productoRepository;

    public PedidoService(IPedidoRepository pedidoRepository,IClienteRepository clienteRepository,  IProductoRepository productoRepository)
    {
        _pedidoRepository = pedidoRepository;
        _clienteRepository = clienteRepository;
        _productoRepository = productoRepository;
    }

    public async Task<List<PedidoResponseDto>> GetAllAsync(PedidoFilterDto? filtro = null)
    {
        var pedidos = await _pedidoRepository.GetAllAsync(filtro);
        return pedidos.Select(MapToDto).ToList();
    }

    public async Task<List<PedidoResponseDto>> GetByClienteIdAsync(int clienteId)
    {
        var pedidos = await _pedidoRepository.GetByClienteIdAsync(clienteId);
        return pedidos.Select(MapToDto).ToList();
    }

    public async Task<PedidoResponseDto?> GetByIdAsync(int id)
    {
        var pedido = await _pedidoRepository.GetByIdAsync(id);
        return pedido is null ? null : MapToDto(pedido);
    }

    public async Task<(PedidoResponseDto? Pedido, string? Error)> CreateAsync(PedidoCreateUpdateDto dto)
    {
        var cliente = await _clienteRepository.GetByIdAsync(dto.ClienteId);
        if (cliente is null) {
            return(null, $"No existe el cliente con id {dto.ClienteId}.");
        }

        var producto = await _productoRepository.GetByIdAsync(dto.ProductoId);
        if (producto is null){
            return (null, $"No existe el producto con id {dto.ProductoId}.");
        }

        var nuevo = new Pedido
        {
            FechaCompra = dto.FechaCompra ?? DateTime.UtcNow,
            Total = dto.Total,
            Entregado = dto.Entregado,
            ClienteId = dto.ClienteId,
            ProductoId = dto.ProductoId
        };

        var idGenerado = await _pedidoRepository.CreateAsync(nuevo);

        var response = new PedidoResponseDto
        {
            Id = idGenerado,
            FechaCompra = nuevo.FechaCompra,
            Total = nuevo.Total,
            Entregado = nuevo.Entregado,
            ClienteId = cliente.Id,
            ClienteNombre = cliente.Nombre,
            ProductoId = producto.Id,
            ProductoNombre = producto.Nombre
        };
        return (response, null);
    }

    public async Task<(bool Found, string? Error)> UpdateAsync(int id, PedidoCreateUpdateDto dto)
    {
        var existente = await _pedidoRepository.GetByIdAsync(id);
        if (existente is null)
            return (false, null);

        var cliente = await _clienteRepository.GetByIdAsync(dto.ClienteId);
        if (cliente is null)
            return (true, $"No existe el cliente con id {dto.ClienteId}.");

        var producto = await _productoRepository.GetByIdAsync(dto.ProductoId);
        if (producto is null)
            return (true, $"No existe el producto con id {dto.ProductoId}.");

        var pedido = new Pedido
        {
            Id = id,
            FechaCompra = dto.FechaCompra ?? existente.FechaCompra,
            Total = dto.Total,
            Entregado = dto.Entregado,
            ClienteId = dto.ClienteId,
            ProductoId = dto.ProductoId
        };

        await _pedidoRepository.UpdateAsync(pedido);
        return (true, null);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _pedidoRepository.DeleteAsync(id);
    }

    private static PedidoResponseDto MapToDto(Pedido p) => new()
    {
        Id = p.Id,
        FechaCompra = p.FechaCompra,
        Total = p.Total,
        Entregado = p.Entregado,
        ClienteId = p.ClienteId,
        ClienteNombre = p.Cliente?.Nombre ?? string.Empty,
        ProductoId = p.ProductoId,
        ProductoNombre = p.Producto?.Nombre ?? string.Empty
    };
}