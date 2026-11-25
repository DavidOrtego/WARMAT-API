using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace WarmatApi.Models;

public class Producto
{
    public int Id {get;set;}

    [Required(ErrorMessage = "El nombre del producto es obligatorio")]
    [MaxLength(100)]
    public string Nombre {get;set;} = string.Empty;
    
    [Required]
    [MaxLength(20)]
    public string Talla {get;set;} = string.Empty;
    
    [Range(0.01, 9999.99, ErrorMessage = "El precio debe ser mayor que 0")]
    public decimal Precio {get;set;}

    [Range(0, 10000, ErrorMessage = "El stock no puede ser negativo")]
    public int Stock {get;set;}

    public bool EsHomologado { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "El id tiene que ser >1")]
    public int DisciplinaId { get; set; }
    public Disciplina? Disciplina { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "El id tiene que ser >1")]
    public int MarcaId { get; set; }
    public Marca? Marca { get; set; }

    [JsonIgnore]
    public List<Pedido> Pedidos { get; set; } = new();

}