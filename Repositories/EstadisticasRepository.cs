using Microsoft.Data.SqlClient;
using WarmatApi.DTOs;

namespace WarmatApi.Repositories;

public class EstadisticasRepository : IEstadisticasRepository
{
    private readonly string _connectionString;

    public EstadisticasRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection'.");
    }

    public async Task<ResumenVentasDto> GetResumenVentasAsync()
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = @"
            SELECT
                COUNT(*) AS TotalPedidos,
                ISNULL(SUM(CASE WHEN Entregado = 1 THEN 1 ELSE 0 END), 0) AS PedidosEntregados,
                ISNULL(SUM(CASE WHEN Entregado = 0 THEN 1 ELSE 0 END), 0) AS PedidosPendientes,
                CAST(ISNULL(SUM(Total), 0) AS DECIMAL(10, 2)) AS IngresosTotales,
                CAST(ISNULL(AVG(Total), 0) AS DECIMAL(10, 2)) AS TicketMedio,
                CAST(ISNULL(MAX(Total), 0) AS DECIMAL(10, 2)) AS PedidoMaximo,
                CAST(ISNULL(MIN(Total), 0) AS DECIMAL(10, 2)) AS PedidoMinimo
            FROM Pedidos";

        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new ResumenVentasDto
            {
                TotalPedidos = reader.GetInt32(0),
                PedidosEntregados = reader.GetInt32(1),
                PedidosPendientes = reader.GetInt32(2),
                IngresosTotales = reader.GetDecimal(3),
                TicketMedio = reader.GetDecimal(4),
                PedidoMaximo = reader.GetDecimal(5),
                PedidoMinimo = reader.GetDecimal(6)
            };
        }

        return new ResumenVentasDto();
    }

    public async Task<List<ProductosPorDisciplinaDto>> GetProductosPorDisciplinaAsync()
    {
        var resultado = new List<ProductosPorDisciplinaDto>();

        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = @"
            SELECT
                d.Id AS DisciplinaId,
                d.Nombre AS DisciplinaNombre,
                COUNT(p.Id) AS TotalProductos,
                ISNULL(SUM(p.Stock), 0) AS StockTotal,
                CAST(ISNULL(AVG(p.Precio), 0) AS DECIMAL(10, 2)) AS PrecioPromedio,
                CAST(ISNULL(MAX(p.Precio), 0) AS DECIMAL(10, 2)) AS PrecioMaximo,
                CAST(ISNULL(MIN(p.Precio), 0) AS DECIMAL(10, 2)) AS PrecioMinimo
            FROM Disciplinas d
            LEFT JOIN Productos p ON p.DisciplinaId = d.Id
            GROUP BY d.Id, d.Nombre
            ORDER BY TotalProductos DESC, d.Nombre ASC";

        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            resultado.Add(new ProductosPorDisciplinaDto
            {
                DisciplinaId = reader.GetInt32(0),
                DisciplinaNombre = reader.GetString(1),
                TotalProductos = reader.GetInt32(2),
                StockTotal = reader.GetInt32(3),
                PrecioPromedio = reader.GetDecimal(4),
                PrecioMaximo = reader.GetDecimal(5),
                PrecioMinimo = reader.GetDecimal(6)
            });
        }

        return resultado;
    }
}
