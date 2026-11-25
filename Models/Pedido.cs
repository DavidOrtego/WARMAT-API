using System.ComponentModel.DataAnnotations;

namespace WarmatApi.Models;

public class Pedido
{
    public int Id {get;set;}
    public DateTime FechaCompra {get;set;} = DateTime.UtcNow;

    [Range(0.01, 99999.99, ErrorMessage = "El total debe ser mayor que 0")]
    public decimal Total {get;set;}
    public bool Entregado {get;set;}

    [Range(1, int.MaxValue, ErrorMessage = "El id tiene que ser >1")]
    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "El id tiene que ser >1")]
    public int ProductoId { get; set; }
    public Producto? Producto { get; set; }
}