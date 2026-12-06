using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace WarmatApi.Models;

public class Disciplina
{
    public int Id {get;set;}

    [Required(ErrorMessage = "El nombre de disciplina es obligatorio")]
    [MaxLength(100)]
    public string Nombre {get;set;} = string.Empty;
    [MaxLength(255)] 
    public string Descripcion {get;set;} = string.Empty;

    [JsonIgnore]
    public List<Producto> Productos { get; set; } = new();
}