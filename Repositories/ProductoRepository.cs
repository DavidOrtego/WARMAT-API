using Microsoft.Data.SqlClient;
using WarmatApi.Models;
using WarmatApi.DTOs;

namespace WarmatApi.Repositories;
public class ProductoRepository : IProductoRepository
{
    private readonly string _connectionString;

    public ProductoRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("No se encontró la cadena de concexion 'DefaultConnection'.");
    }

        public async Task<List<Producto>> GetAllAsync(ProductoFilterDto? filtro = null)
    {
        var productos = new List<Producto>();

        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        var sql = @"
            SELECT p.Id, p.Nombre, p.Talla, p.Precio, p.Stock, p.EsHomologado,
                   p.DisciplinaId, d.Nombre AS DisciplinaNombre,
                   p.MarcaId, m.Nombre AS MarcaNombre
            FROM Productos p
            INNER JOIN Disciplinas d ON p.DisciplinaId = d.Id
            INNER JOIN Marcas m ON p.MarcaId = m.Id";

        var condiciones = new List<string>();
        var parametros = new List<SqlParameter>();

        if (filtro is not null)
        {
            if (!string.IsNullOrWhiteSpace(filtro.Buscar))
            {
                condiciones.Add("p.Nombre LIKE @Buscar");
                parametros.Add(new SqlParameter("@Buscar", $"%{filtro.Buscar.Trim()}%"));
            }

            if (!string.IsNullOrWhiteSpace(filtro.Talla))
            {
                condiciones.Add("LOWER(p.Talla) = LOWER(@Talla)");
                parametros.Add(new SqlParameter("@Talla", filtro.Talla.Trim()));
            }

            if (filtro.EsHomologado.HasValue)
            {
                condiciones.Add("p.EsHomologado = @EsHomologado");
                parametros.Add(new SqlParameter("@EsHomologado", filtro.EsHomologado.Value));
            }
        }

        if (condiciones.Count > 0)
            sql += " WHERE " + string.Join(" AND ", condiciones);

        var columnaOrden = filtro?.OrdenarPor?.ToLowerInvariant() switch
        {
            "nombre" => "p.Nombre",
            "precio" => "p.Precio",
            _ => "p.Id"
        };

        var direccion = filtro?.Orden?.Equals("desc", StringComparison.OrdinalIgnoreCase) == true
            ? "DESC"
            : "ASC";

        sql += $" ORDER BY {columnaOrden} {direccion}";

        using var command = new SqlCommand(sql, connection);
        if (parametros.Count > 0)
            command.Parameters.AddRange(parametros.ToArray());

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            productos.Add(MapProducto(reader));
        }

        return productos;
    }

    public async Task<List<Producto>> GetByDisciplinaIdAsync(int disciplinaId)
    {
        var productos = new List<Producto>();

        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = @"
            SELECT p.Id, p.Nombre, p.Talla, p.Precio, p.Stock, p.EsHomologado,
                   p.DisciplinaId, d.Nombre AS DisciplinaNombre,
                   p.MarcaId, m.Nombre AS MarcaNombre
            FROM Productos p
            INNER JOIN Disciplinas d ON p.DisciplinaId = d.Id
            INNER JOIN Marcas m ON p.MarcaId = m.Id
            WHERE p.DisciplinaId = @DisciplinaId
            ORDER BY p.Id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@DisciplinaId", disciplinaId);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            productos.Add(MapProducto(reader));
        }

        return productos;
    }

    public async Task<List<Producto>> GetByMarcaIdAsync(int marcaId)
    {
        var productos = new List<Producto>();

        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = @"
            SELECT p.Id, p.Nombre, p.Talla, p.Precio, p.Stock, p.EsHomologado,
                   p.DisciplinaId, d.Nombre AS DisciplinaNombre,
                   p.MarcaId, m.Nombre AS MarcaNombre
            FROM Productos p
            INNER JOIN Disciplinas d ON p.DisciplinaId = d.Id
            INNER JOIN Marcas m ON p.MarcaId = m.Id
            WHERE p.MarcaId = @MarcaId
            ORDER BY p.Id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@MarcaId", marcaId);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            productos.Add(MapProducto(reader));
        }

        return productos;
    }

    public async Task<Producto?> GetByIdAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = @"
            SELECT p.Id, p.Nombre, p.Talla, p.Precio, p.Stock, p.EsHomologado,
                   p.DisciplinaId, d.Nombre AS DisciplinaNombre,
                   p.MarcaId, m.Nombre AS MarcaNombre
            FROM Productos p
            INNER JOIN Disciplinas d ON p.DisciplinaId = d.Id
            INNER JOIN Marcas m ON p.MarcaId = m.Id
            WHERE p.Id = @Id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return MapProducto(reader);
        }
        return null;
    }

    public async Task<int> CreateAsync(Producto producto)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = @"
            INSERT INTO Productos (Nombre, Talla, Precio, Stock, EsHomologado, DisciplinaId, MarcaId)
            OUTPUT INSERTED.Id
            VALUES (@Nombre, @Talla, @Precio, @Stock, @EsHomologado, @DisciplinaId, @MarcaId)";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Nombre", producto.Nombre);
        command.Parameters.AddWithValue("@Talla", producto.Talla);
        command.Parameters.AddWithValue("@Precio", producto.Precio);
        command.Parameters.AddWithValue("@Stock", producto.Stock);
        command.Parameters.AddWithValue("@EsHomologado", producto.EsHomologado);
        command.Parameters.AddWithValue("@DisciplinaId", producto.DisciplinaId);
        command.Parameters.AddWithValue("@MarcaId", producto.MarcaId);

        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    public async Task<bool> UpdateAsync(Producto producto)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

         const string sql = @"
            UPDATE Productos
            SET Nombre = @Nombre,
                Talla = @Talla,
                Precio = @Precio,
                Stock = @Stock,
                EsHomologado = @EsHomologado,
                DisciplinaId = @DisciplinaId,
                MarcaId = @MarcaId
            WHERE Id = @Id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", producto.Id);
        command.Parameters.AddWithValue("@Nombre", producto.Nombre);
        command.Parameters.AddWithValue("@Talla", producto.Talla);
        command.Parameters.AddWithValue("@Precio", producto.Precio);
        command.Parameters.AddWithValue("@Stock", producto.Stock);
        command.Parameters.AddWithValue("@EsHomologado", producto.EsHomologado);
        command.Parameters.AddWithValue("@DisciplinaId", producto.DisciplinaId);
        command.Parameters.AddWithValue("@MarcaId", producto.MarcaId);
        
        var rows = await command.ExecuteNonQueryAsync();
        return rows > 0;
    }

        public async Task<bool> DeleteAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = "DELETE FROM Productos WHERE Id = @Id";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        var rows = await command.ExecuteNonQueryAsync();
        return rows > 0;
    }
    
    public async Task<bool> TienePedidosAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = "SELECT COUNT(1) FROM Pedidos WHERE ProductoId = @Id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        var count = Convert.ToInt32(await command.ExecuteScalarAsync());
        return count > 0;
    }
    private static Producto MapProducto(SqlDataReader reader)
    {
        var disciplinaId = reader.GetInt32(6);
        var marcaId = reader.GetInt32(8);
        return new Producto
        {
            Id = reader.GetInt32(0),
            Nombre = reader.GetString(1),
            Talla = reader.GetString(2),
            Precio = reader.GetDecimal(3),
            Stock = reader.GetInt32(4),
            EsHomologado = reader.GetBoolean(5),
            DisciplinaId = disciplinaId,
            Disciplina = new Disciplina { Id = disciplinaId, Nombre = reader.GetString(7) },
            MarcaId = marcaId,
            Marca = new Marca { Id = marcaId, Nombre = reader.GetString(9) }
        };
    }
}