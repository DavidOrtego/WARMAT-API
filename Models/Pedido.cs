namespace WarmatApi.Models;

public class Pedido
{
    public int Id {get;set;}
    public DateTime FechaCompra {get;set;}
    public decimal Total {get;set;}
    public bool Entregado {get;set;}
    public Cliente ClienteId{get;set;}
    public Producto ProductoId{get;set;}
}