using Microsoft.Data.SqlClient;
using WarmatApi.Models;

namespace WarmatApi.Repositories;

public class DisciplinaRepository : IDisciplinaRepository
{
    private readonly string _connectionString;

    public DisciplinaRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection'.");
    }

    public async Task<List<Disciplina>> GetAllAsync()
    {
        var disciplinas = new List<Disciplina>();

        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = "SELECT Id, Nombre, Descripcion FROM Disciplinas ORDER BY Id";
        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();
        
        while (await reader.ReadAsync())
        {
            disciplinas.Add(new Disciplina
            {
                Id = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Descripcion = reader.GetString(2)
            });
        }
        return disciplinas;
    }

    public async Task<Disciplina?> GetByIdAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = "SELECT Id, Nombre, Descripcion FROM Disciplinas WHERE Id = @Id";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new Disciplina
            {
                Id = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Descripcion = reader.GetString(2)
            };
        }
        return null;
    }
    
    public async Task<int> CreateAsync(Disciplina disciplina)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

         const string sql = @"
            INSERT INTO Disciplinas (Nombre, Descripcion)
            OUTPUT INSERTED.Id
            VALUES (@Nombre, @Descripcion)";
        
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Nombre", disciplina.Nombre);
        command.Parameters.AddWithValue("@Descripcion", disciplina.Descripcion);
        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    public async Task<bool> UpdateAsync(Disciplina disciplina)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = @"
            UPDATE Disciplinas
            SET Nombre = @Nombre, Descripcion = @Descripcion
            WHERE Id = @Id";
        
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", disciplina.Id);
        command.Parameters.AddWithValue("@Nombre", disciplina.Nombre);
        command.Parameters.AddWithValue("@Descripcion", disciplina.Descripcion);

        var rows = await command.ExecuteNonQueryAsync();
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = "DELETE FROM Disciplinas WHERE Id = @Id";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);
        var rows = await command.ExecuteNonQueryAsync();
        return rows > 0;
    }

    public async Task<bool> TieneProductosAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        const string sql = "SELECT COUNT(1) FROM Productos WHERE DisciplinaId = @Id";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);
        var count = Convert.ToInt32(await command.ExecuteScalarAsync());
        return count > 0;
    }

    
}