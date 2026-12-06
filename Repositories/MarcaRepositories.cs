using Microsoft.Data.SqlClient;
using WarmatApi.Models;

namespace WarmatApi.Repositories;

public class MarcaRepository : IMarcaRepository
{
    private readonly string _connectionString;

    public MarcaRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection'.");
    }

    public async Task<List<Marca>> GetAllAsync()
    {
        var marcas = new List<Marca>();

        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = "SELECT Id, Nombre, Pais FROM Marcas ORDER BY Id";
        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            marcas.Add(new Marca
            {
                Id = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Pais = reader.GetString(2)
            });
        }

        return marcas;
    }

    public async Task<Marca?> GetByIdAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = "SELECT Id, Nombre, Pais FROM Marcas WHERE Id = @Id";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new Marca
            {
                Id = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Pais = reader.GetString(2)
            };
        }

        return null;
    }

    public async Task<int> CreateAsync(Marca marca)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = @"
            INSERT INTO Marcas (Nombre, Pais)
            OUTPUT INSERTED.Id
            VALUES (@Nombre, @Pais)";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Nombre", marca.Nombre);
        command.Parameters.AddWithValue("@Pais", marca.Pais);

        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    public async Task<bool> UpdateAsync(Marca marca)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = @"
            UPDATE Marcas
            SET Nombre = @Nombre, Pais = @Pais
            WHERE Id = @Id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", marca.Id);
        command.Parameters.AddWithValue("@Nombre", marca.Nombre);
        command.Parameters.AddWithValue("@Pais", marca.Pais);

        var rows = await command.ExecuteNonQueryAsync();
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = "DELETE FROM Marcas WHERE Id = @Id";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        var rows = await command.ExecuteNonQueryAsync();
        return rows > 0;
    }

    public async Task<bool> TieneProductosAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = "SELECT COUNT(1) FROM Productos WHERE MarcaId = @Id";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        var count = Convert.ToInt32(await command.ExecuteScalarAsync());
        return count > 0;
    }
}