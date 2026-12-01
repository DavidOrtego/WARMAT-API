using WarmatApi.DTOs;
using WarmatApi.Models;
using WarmatApi.Repositories;

namespace WarmatApi.Services;

public class MarcaService : IMarcaService
{
    private readonly IMarcaRepository _repository;

    public MarcaService(IMarcaRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<MarcaResponseDto>> GetAllAsync()
    {
        var marcas = await _repository.GetAllAsync();
        return marcas.Select(m => new MarcaResponseDto
        {
            Id = m.Id,
            Nombre = m.Nombre,
            Pais = m.Pais
        }).ToList();
    }

    public async Task<MarcaResponseDto?> GetByIdAsync(int id)
    {
        var marca = await _repository.GetByIdAsync(id);
        if (marca is null) return null;

        return new MarcaResponseDto
        {
            Id = marca.Id,
            Nombre = marca.Nombre,
            Pais = marca.Pais
        };
    }

    public async Task<MarcaResponseDto> CreateAsync(MarcaCreateUpdateDto dto)
    {
        var nuevaMarca = new Marca
        {
            Nombre = dto.Nombre.Trim(),
            Pais = dto.Pais.Trim()
        };

        var idGenerado = await _repository.CreateAsync(nuevaMarca);

        return new MarcaResponseDto
        {
            Id = idGenerado,
            Nombre = nuevaMarca.Nombre,
            Pais = nuevaMarca.Pais
        };
    }

    public async Task<bool> UpdateAsync(int id, MarcaCreateUpdateDto dto)
    {
        var marca = new Marca
        {
            Id = id,
            Nombre = dto.Nombre.Trim(),
            Pais = dto.Pais.Trim()
        };

        return await _repository.UpdateAsync(marca);
    }

    public async Task<(bool Found, bool HasProducts)> DeleteAsync(int id)
    {
        var existe = await _repository.GetByIdAsync(id);
        if (existe is null) return (false, false);

        if (await _repository.TieneProductosAsync(id))
            return (true, true);

        await _repository.DeleteAsync(id);
        return (true, false);
    }
}