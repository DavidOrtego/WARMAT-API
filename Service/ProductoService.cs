using WarmatApi.DTOs;
using WarmatApi.Models;
using WarmatApi.Repositories;

namespace WarmatApi.Services;

public class ProductoService : IProductoService
{
    private readonly IProductoRepository _productoRepository;
    private readonly IDisciplinaRepository _disciplinaRepository;
    private readonly IMarcaRepository _marcaRepository;

    public ProductoService(
        IProductoRepository productoRepository,
        IDisciplinaRepository disciplinaRepository,
        IMarcaRepository marcaRepository)
    {
        _productoRepository = productoRepository;
        _disciplinaRepository = disciplinaRepository;
        _marcaRepository = marcaRepository;
    }

    public async Task<List<ProductoResponseDto>> GetAllAsync(ProductoFilterDto? filtro = null)
    {
        var productos = await _productoRepository.GetAllAsync(filtro);
        return productos.Select(MapToDto).ToList();
    }

    public async Task<List<ProductoResponseDto>> GetByDisciplinaIdAsync(int disciplinaId)
    {
        var productos = await _productoRepository.GetByDisciplinaIdAsync(disciplinaId);
        return productos.Select(MapToDto).ToList();
    }

    public async Task<List<ProductoResponseDto>> GetByMarcaIdAsync(int marcaId)
    {
        var productos = await _productoRepository.GetByMarcaIdAsync(marcaId);
        return productos.Select(MapToDto).ToList();
    }

    public async Task<ProductoResponseDto?> GetByIdAsync(int id)
    {
        var producto = await _productoRepository.GetByIdAsync(id);
        return producto is null ? null : MapToDto(producto);
    }

    public async Task<(ProductoResponseDto? Producto, string? Error)> CreateAsync(ProductoCreateUpdateDto dto)
    {
        var disciplina = await _disciplinaRepository.GetByIdAsync(dto.DisciplinaId);
        if (disciplina is null)
            return (null, $"No existe la disciplina con id {dto.DisciplinaId}.");

        var marca = await _marcaRepository.GetByIdAsync(dto.MarcaId);
        if (marca is null)
            return (null, $"No existe la marca con id {dto.MarcaId}.");

        var nuevo = new Producto
        {
            Nombre = dto.Nombre.Trim(),
            Talla = dto.Talla.Trim(),
            Precio = dto.Precio,
            Stock = dto.Stock,
            EsHomologado = dto.EsHomologado,
            DisciplinaId = dto.DisciplinaId,
            MarcaId = dto.MarcaId
        };

        var idGenerado = await _productoRepository.CreateAsync(nuevo);

        var response = new ProductoResponseDto
        {
            Id = idGenerado,
            Nombre = nuevo.Nombre,
            Talla = nuevo.Talla,
            Precio = nuevo.Precio,
            Stock = nuevo.Stock,
            EsHomologado = nuevo.EsHomologado,
            DisciplinaId = disciplina.Id,
            DisciplinaNombre = disciplina.Nombre,
            MarcaId = marca.Id,
            MarcaNombre = marca.Nombre
        };

        return (response, null);
    }

    public async Task<(bool Found, string? Error)> UpdateAsync(int id, ProductoCreateUpdateDto dto)
    {
        var existente = await _productoRepository.GetByIdAsync(id);
        if (existente is null)
            return (false, null);

        var disciplina = await _disciplinaRepository.GetByIdAsync(dto.DisciplinaId);
        if (disciplina is null)
            return (true, $"No existe la disciplina con id {dto.DisciplinaId}.");

        var marca = await _marcaRepository.GetByIdAsync(dto.MarcaId);
        if (marca is null)
            return (true, $"No existe la marca con id {dto.MarcaId}.");

        var producto = new Producto
        {
            Id = id,
            Nombre = dto.Nombre.Trim(),
            Talla = dto.Talla.Trim(),
            Precio = dto.Precio,
            Stock = dto.Stock,
            EsHomologado = dto.EsHomologado,
            DisciplinaId = dto.DisciplinaId,
            MarcaId = dto.MarcaId
        };

        await _productoRepository.UpdateAsync(producto);
        return (true, null);
    }

    public async Task<(bool Found, bool HasPedidos)> DeleteAsync(int id)
    {
        var existente = await _productoRepository.GetByIdAsync(id);
        if (existente is null) return (false, false);

        if (await _productoRepository.TienePedidosAsync(id))
            return (true, true);

        await _productoRepository.DeleteAsync(id);
        return (true, false);
    }

    private static ProductoResponseDto MapToDto(Producto p) => new()
    {
        Id = p.Id,
        Nombre = p.Nombre,
        Talla = p.Talla,
        Precio = p.Precio,
        Stock = p.Stock,
        EsHomologado = p.EsHomologado,
        DisciplinaId = p.DisciplinaId,
        DisciplinaNombre = p.Disciplina?.Nombre ?? string.Empty,
        MarcaId = p.MarcaId,
        MarcaNombre = p.Marca?.Nombre ?? string.Empty
    };
}