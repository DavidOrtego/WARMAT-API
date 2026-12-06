using Microsoft.Data.SqlClient;
using WarmatApi.Models;

namespace WarmatApi.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly string _connectionString;

    public ClienteRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection'.");
    }

    public async Task<List<Cliente>> GetAllAsync()
    {
        var clientes = new List<Cliente>();

        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = "SELECT Id, Nombre, Email, FechaNacimiento, EsCompetidor FROM Clientes ORDER BY Id";
        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            clientes.Add(MapCliente(reader));
        }

        return clientes;
    }

    public async Task<Cliente?> GetByIdAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = "SELECT Id, Nombre, Email, FechaNacimiento, EsCompetidor FROM Clientes WHERE Id = @Id";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return MapCliente(reader);
        }

        return null;
    }

    public async Task<int> CreateAsync(Cliente cliente)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = @"
            INSERT INTO Clientes (Nombre, Email, FechaNacimiento, EsCompetidor)
            OUTPUT INSERTED.Id
            VALUES (@Nombre, @Email, @FechaNacimiento, @EsCompetidor)";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Nombre", cliente.Nombre);
        command.Parameters.AddWithValue("@Email", cliente.Email);
        command.Parameters.AddWithValue("@FechaNacimiento", cliente.FechaNacimiento);
        command.Parameters.AddWithValue("@EsCompetidor", cliente.EsCompetidor);

        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    public async Task<bool> UpdateAsync(Cliente cliente)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = @"
            UPDATE Clientes
            SET Nombre = @Nombre,
                Email = @Email,
                FechaNacimiento = @FechaNacimiento,
                EsCompetidor = @EsCompetidor
            WHERE Id = @Id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", cliente.Id);
        command.Parameters.AddWithValue("@Nombre", cliente.Nombre);
        command.Parameters.AddWithValue("@Email", cliente.Email);
        command.Parameters.AddWithValue("@FechaNacimiento", cliente.FechaNacimiento);
        command.Parameters.AddWithValue("@EsCompetidor", cliente.EsCompetidor);

        var rows = await command.ExecuteNonQueryAsync();
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = "DELETE FROM Clientes WHERE Id = @Id";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        var rows = await command.ExecuteNonQueryAsync();
        return rows > 0;
    }

    public async Task<bool> ExisteEmailAsync(string email, int? excludeId = null)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        var sql = excludeId.HasValue
            ? "SELECT COUNT(1) FROM Clientes WHERE LOWER(Email) = LOWER(@Email) AND Id <> @ExcludeId"
            : "SELECT COUNT(1) FROM Clientes WHERE LOWER(Email) = LOWER(@Email)";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Email", email);
        if (excludeId.HasValue)
            command.Parameters.AddWithValue("@ExcludeId", excludeId.Value);

        var count = Convert.ToInt32(await command.ExecuteScalarAsync());
        return count > 0;
    }

    public async Task<bool> TienePedidosAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = "SELECT COUNT(1) FROM Pedidos WHERE ClienteId = @Id";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        var count = Convert.ToInt32(await command.ExecuteScalarAsync());
        return count > 0;
    }

    private static Cliente MapCliente(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Nombre = reader.GetString(1),
        Email = reader.GetString(2),
        FechaNacimiento = reader.GetDateTime(3),
        EsCompetidor = reader.GetBoolean(4)
    };
}