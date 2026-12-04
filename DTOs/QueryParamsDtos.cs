namespace WarmatApi.DTOs;

public class ProductoFilterDto
{
    public string? Buscar { get; set; }
    public string? Talla { get; set; }
    public bool? EsHomologado { get; set; }
    public string? OrdenarPor { get; set; } // nombre, precio
    public string? Orden { get; set; }      // asc, desc
}

public class PedidoFilterDto
{
    public bool? Entregado { get; set; }
    public string? OrdenarPor { get; set; } // fecha, total
    public string? Orden { get; set; }      // asc, desc
}
