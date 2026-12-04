using Microsoft.Data.SqlClient;
using WarmatApi.Models;
using WarmatApi.DTOs;

namespace WarmatApi.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly string _connectionString;

    public PedidoRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection'.");
    }

        public async Task<List<Pedido>> GetAllAsync(PedidoFilterDto? filtro = null)
    {
        var pedidos = new List<Pedido>();

        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        var sql = @"
            SELECT pe.Id, pe.FechaCompra, pe.Total, pe.Entregado,
                   pe.ClienteId, c.Nombre AS ClienteNombre,
                   pe.ProductoId, pr.Nombre AS ProductoNombre
            FROM Pedidos pe
            INNER JOIN Clientes c ON pe.ClienteId = c.Id
            INNER JOIN Productos pr ON pe.ProductoId = pr.Id";

        var condiciones = new List<string>();
        var parametros = new List<SqlParameter>();

        if (filtro?.Entregado.HasValue == true)
        {
            condiciones.Add("pe.Entregado = @Entregado");
            parametros.Add(new SqlParameter("@Entregado", filtro.Entregado.Value));
        }

        if (condiciones.Count > 0)
            sql += " WHERE " + string.Join(" AND ", condiciones);

        var columnaOrden = filtro?.OrdenarPor?.ToLowerInvariant() switch
        {
            "fecha" => "pe.FechaCompra",
            "total" => "pe.Total",
            _ => "pe.Id"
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
            pedidos.Add(MapPedido(reader));
        }

        return pedidos;
    }

    public async Task<List<Pedido>> GetByClienteIdAsync(int clienteId)
    {
        var pedidos = new List<Pedido>();

        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = @"
            SELECT pe.Id, pe.FechaCompra, pe.Total, pe.Entregado,
                   pe.ClienteId, c.Nombre AS ClienteNombre,
                   pe.ProductoId, pr.Nombre AS ProductoNombre
            FROM Pedidos pe
            INNER JOIN Clientes c ON pe.ClienteId = c.Id
            INNER JOIN Productos pr ON pe.ProductoId = pr.Id
            WHERE pe.ClienteId = @ClienteId
            ORDER BY pe.Id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@ClienteId", clienteId);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            pedidos.Add(MapPedido(reader));
        }

        return pedidos;
    }

    public async Task<Pedido?> GetByIdAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = @"
            SELECT pe.Id, pe.FechaCompra, pe.Total, pe.Entregado,
                   pe.ClienteId, c.Nombre AS ClienteNombre,
                   pe.ProductoId, pr.Nombre AS ProductoNombre
            FROM Pedidos pe
            INNER JOIN Clientes c ON pe.ClienteId = c.Id
            INNER JOIN Productos pr ON pe.ProductoId = pr.Id
            WHERE pe.Id = @Id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return MapPedido(reader);
        }
        return null;
    }

    public async Task<int> CreateAsync(Pedido pedido)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = @"
            INSERT INTO Pedidos (FechaCompra, Total, Entregado, ClienteId, ProductoId)
            OUTPUT INSERTED.Id
            VALUES (@FechaCompra, @Total, @Entregado, @ClienteId, @ProductoId)";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@FechaCompra", pedido.FechaCompra);
        command.Parameters.AddWithValue("@Total", pedido.Total);
        command.Parameters.AddWithValue("@Entregado", pedido.Entregado);
        command.Parameters.AddWithValue("@ClienteId", pedido.ClienteId);
        command.Parameters.AddWithValue("@ProductoId", pedido.ProductoId);
        
        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    public async Task<bool> UpdateAsync(Pedido pedido)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = @"
            UPDATE Pedidos
            SET FechaCompra = @FechaCompra,
                Total = @Total,
                Entregado = @Entregado,
                ClienteId = @ClienteId,
                ProductoId = @ProductoId
            WHERE Id = @Id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", pedido.Id);
        command.Parameters.AddWithValue("@FechaCompra", pedido.FechaCompra);
        command.Parameters.AddWithValue("@Total", pedido.Total);
        command.Parameters.AddWithValue("@Entregado", pedido.Entregado);
        command.Parameters.AddWithValue("@ClienteId", pedido.ClienteId);
        command.Parameters.AddWithValue("@ProductoId", pedido.ProductoId);

        var rows = await command.ExecuteNonQueryAsync();
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = "DELETE FROM Pedidos WHERE Id = @Id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        var rows = await command.ExecuteNonQueryAsync();
        return rows > 0;
    }

    public static Pedido MapPedido(SqlDataReader reader)
    {
        var clienteId = reader.GetInt32(4);
        var productoId = reader.GetInt32(6);

        return new Pedido
        {
            Id = reader.GetInt32(0),
            FechaCompra = reader.GetDateTime(1),
            Total = reader.GetDecimal(2),
            Entregado = reader.GetBoolean(3),
            ClienteId = clienteId,
            Cliente = new Cliente { Id = clienteId, Nombre = reader.GetString(5) },
            ProductoId = productoId,
            Producto = new Producto { Id = productoId, Nombre = reader.GetString(7) }
        };
    }
}