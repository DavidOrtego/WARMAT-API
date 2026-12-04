using WarmatApi.DTOs;
using WarmatApi.Models;
using WarmatApi.Repositories;

namespace WarmatApi.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _repository;

    public ClienteService(IClienteRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ClienteResponseDto>> GetAllAsync()
    {
        var clientes = await _repository.GetAllAsync();
        return clientes.Select(MapToDto).ToList();
    }

    public async Task<ClienteResponseDto?> GetByIdAsync(int id)
    {
        var cliente = await _repository.GetByIdAsync(id);
        return cliente is null ? null : MapToDto(cliente);
    }

    public async Task<(ClienteResponseDto? Cliente, string? Error, bool IsConflict)> CreateAsync(ClienteCreateUpdateDto dto)
    {
        if (dto.FechaNacimiento > DateTime.UtcNow || dto.FechaNacimiento.Year < 1900)
            return (null, "La fecha de nacimiento no es válida.", false);

        var emailNormalizado = dto.Email.Trim().ToLowerInvariant();
        if (await _repository.ExisteEmailAsync(emailNormalizado))
            return (null, $"Ya existe un cliente con el email '{emailNormalizado}'.", true);

        var nuevo = new Cliente
        {
            Nombre = dto.Nombre.Trim(),
            Email = emailNormalizado,
            FechaNacimiento = dto.FechaNacimiento,
            EsCompetidor = dto.EsCompetidor
        };

        var idGenerado = await _repository.CreateAsync(nuevo);
        nuevo.Id = idGenerado;

        return (MapToDto(nuevo), null, false);
    }

    public async Task<(bool Found, string? Error, bool IsConflict)> UpdateAsync(int id, ClienteCreateUpdateDto dto)
    {
        var existente = await _repository.GetByIdAsync(id);
        if (existente is null)
            return (false, null, false);

        if (dto.FechaNacimiento > DateTime.UtcNow || dto.FechaNacimiento.Year < 1900)
            return (true, "La fecha de nacimiento no es válida.", false);

        var emailNormalizado = dto.Email.Trim().ToLowerInvariant();
        if (await _repository.ExisteEmailAsync(emailNormalizado, excludeId: id))
            return (true, $"Ya existe otro cliente con el email '{emailNormalizado}'.", true);

        var cliente = new Cliente
        {
            Id = id,
            Nombre = dto.Nombre.Trim(),
            Email = emailNormalizado,
            FechaNacimiento = dto.FechaNacimiento,
            EsCompetidor = dto.EsCompetidor
        };

        await _repository.UpdateAsync(cliente);
        return (true, null, false);
    }

    public async Task<(bool Found, bool HasPedidos)> DeleteAsync(int id)
    {
        var existente = await _repository.GetByIdAsync(id);
        if (existente is null) return (false, false);

        if (await _repository.TienePedidosAsync(id))
            return (true, true);

        await _repository.DeleteAsync(id);
        return (true, false);
    }

    private static ClienteResponseDto MapToDto(Cliente c) => new()
    {
        Id = c.Id,
        Nombre = c.Nombre,
        Email = c.Email,
        FechaNacimiento = c.FechaNacimiento,
        EsCompetidor = c.EsCompetidor
    };
}