namespace WarmatApi.DTOs;

public class ResumenVentasDto
{
    public int TotalPedidos { get; set; }
    public int PedidosEntregados { get; set; }
    public int PedidosPendientes { get; set; }
    public decimal IngresosTotales { get; set; }
    public decimal TicketMedio { get; set; }
    public decimal PedidoMaximo { get; set; }
    public decimal PedidoMinimo { get; set; }
}

public class ProductosPorDisciplinaDto
{
    public int DisciplinaId { get; set; }
    public string DisciplinaNombre { get; set; } = string.Empty;
    public int TotalProductos { get; set; }
    public int StockTotal { get; set; }
    public decimal PrecioPromedio { get; set; }
    public decimal PrecioMaximo { get; set; }
    public decimal PrecioMinimo { get; set; }
}
