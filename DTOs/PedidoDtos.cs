using System.ComponentModel.DataAnnotations;

namespace WarmatApi.DTOs;

public class PedidoResponseDto
{
    public int Id {get;set;}
    public DateTime FechaCompra {get;set;}
    public decimal Total {get;set;}
    public bool Entregado {get;set;}
    public int ClienteId {get;set;}
    public string ClienteNombre {get;set;} = string.Empty;
    public int ProductoId {get;set;}
    public string ProductoNombre {get;set;} = string.Empty;
}

public class PedidoCreateUpdateDto
{
    public DateTime? FechaCompra { get; set; }

    [Range(0.01, 99999.99, ErrorMessage = "El total debe ser mayor que 0")]
    public decimal Total { get; set; }

    public bool Entregado { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "El ClienteId debe ser mayor o igual a 1")]
    public int ClienteId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "El ProductoId debe ser mayor o igual a 1")]
    public int ProductoId { get; set; }
}