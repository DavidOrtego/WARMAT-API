using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace WarmatApi.Models;

public class Marca
{
    public int Id {get;set;}
    [Required(ErrorMessage = "El nombre de la marca es obligatorio")]
    [MaxLength(50)]
    public string Nombre {get;set;} = string.Empty;
    [Required]
    [MaxLength(50)]
    public string Pais {get;set;} = string.Empty;

    [JsonIgnore]
    public List<Producto> Productos { get; set; } = new();
}