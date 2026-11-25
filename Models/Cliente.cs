using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace WarmatApi.Models;

public class Cliente
{
    public int Id{get;set;}

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [MaxLength(100)]
    public string Nombre{get;set;} = string.Empty;

    [Required(ErrorMessage = "El email es obligatorio")]
    [EmailAddress(ErrorMessage = "El formato del email no es valido")]
    [MaxLength(150)]
    public string Email {get;set;} = string.Empty;

    public DateTime FechaNacimiento{get;set;}
    public bool EsCompetidor {get;set;}

    [JsonIgnore]
    public List<Pedido> Pedidos { get; set; } = new();
}