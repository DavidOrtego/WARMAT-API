namespace WarmatApi.Models;

public class Producto
{
    public int Id {get;set;}
    public string Nombre {get;set;}
    public string Talla {get;set;}
    public decimal Precio {get;set;}
    public int Stock {get;set;}
    public bool EsHomologado {get;set;}
    public Disciplina DisciplinaId {get;set;}
    public Marca MarcaId {get;set;}

}