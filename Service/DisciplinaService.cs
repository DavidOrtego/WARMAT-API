using WarmatApi.DTOs;
using WarmatApi.Models;
using WarmatApi.Repositories;

namespace WarmatApi.Services;

public class DisciplinaService : IDisciplinaService
{
    private readonly IDisciplinaRepository _repository;

    public DisciplinaService(IDisciplinaRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<DisciplinaResponseDto>> GetAllAsync()
    {
        var disciplinas = await _repository.GetAllAsync();
        return disciplinas.Select(d => new DisciplinaResponseDto
        {
            Id = d.Id,
            Nombre = d.Nombre,
            Descripcion = d.Descripcion
        }).ToList();
    }

    public async Task<DisciplinaResponseDto?> GetByIdAsync(int id)
    {
        var disciplina = await _repository.GetByIdAsync(id);
        if (disciplina is null) return null;

        return new DisciplinaResponseDto
        {
            Id = disciplina.Id,
            Nombre = disciplina.Nombre,
            Descripcion = disciplina.Descripcion
        };
    }

    public async Task<DisciplinaResponseDto> CreateAsync(DisciplinaCreateUpdateDto dto)
    {
        var nueva = new Disciplina
        {
            Nombre = dto.Nombre.Trim(),
            Descripcion = dto.Descripcion.Trim()
        };

        var idGenrado = await _repository.CreateAsync(nueva);

        return new DisciplinaResponseDto
        {
            Id = idGenrado,
            Nombre = nueva.Nombre,
            Descripcion = nueva.Descripcion
        };
    }

    public async Task<bool> UpdateAsync(int id, DisciplinaCreateUpdateDto dto)
    {
        var disciplina = new Disciplina
        {
            Id = id,
            Nombre = dto.Nombre.Trim(),
            Descripcion = dto.Descripcion.Trim()
        };

        return await _repository.UpdateAsync(disciplina);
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