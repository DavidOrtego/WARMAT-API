using System.ComponentModel.DataAnnotations;

namespace WarmatApi.DTOs;

public class ProductoResponseDto
{
    public int Id {get;set;}
    public string Nombre { get; set; } = string.Empty;
    public string Talla { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public bool EsHomologado { get; set; }
    public int DisciplinaId { get; set; }
    public string DisciplinaNombre { get; set; } = string.Empty;
    public int MarcaId { get; set; }
    public string MarcaNombre { get; set; } = string.Empty;
}

public class ProductoCreateUpdateDto
{
    [Required(ErrorMessage = "El nombre del producto es obligatorio")]
    [MaxLength(100, ErrorMessage = "El nombre no puede superar los 100 carateres")]
    public string Nombre {get;set;} = string.Empty;
    [Required(ErrorMessage = "La talla es obligatoria")]
    [MaxLength(20, ErrorMessage = "La talla no puede superar los 20 caracteres")]
    public string Talla {get;set;} = string.Empty;
    [Range(0.01, 9999.9, ErrorMessage = "El precio debe ser mayor que 0")]
    public decimal Precio {get;set;}
     [Range(0, 10000, ErrorMessage = "El stock no puede ser negativo")]
    public int Stock { get; set; }
    public bool EsHomologado { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "El DisciplinaId debe ser mayor o igual a 1")]
    public int DisciplinaId { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "El MarcaId debe ser mayor o igual a 1")]
    public int MarcaId { get; set; }
}