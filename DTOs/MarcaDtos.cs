using System.ComponentModel.DataAnnotations;

namespace WarmatApi.DTOs;

public class MarcaResponseDto
{
    public int Id {get;set;}
    public string Nombre {get;set;} = string.Empty;
    public string Pais {get;set;} = string.Empty;
}

public class MarcaCreateUpdateDto
{
    [Required(ErrorMessage = "El nombre de la marca es obligatorio")]
    [MaxLength(50, ErrorMessage = "El nombre no puede superar los 50 caracteres")]
    public string Nombre { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "El país es obligatorio")]
    [MaxLength(50, ErrorMessage = "El país no puede superar los 50 caracteres")]
    public string Pais { get; set; } = string.Empty;
}