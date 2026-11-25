namespace WarmatApi.Models;

public class Cliente
{
    public int Id{get;set;}
    public string Nombre{get;set;}
    public string EMail {get;set;}
    public DateTime AnoNacimiento{get;set;}
    public bool EsCompetidor {get;set;}

}