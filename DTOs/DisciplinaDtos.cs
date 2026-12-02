using System.ComponentModel.DataAnnotations;

namespace WarmatApi.DTOs;

public class DisciplinaResponseDto
{
    public int Id {get;set;}
    public string Nombre {get;set;} = string.Empty;
    public string Descripcion {get;set;} = string.Empty;
}

public class DisciplinaCreateUpdateDto
{
    [Required(ErrorMessage = "El nombre de la disciplina es obligatorio")]
    [MaxLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres")]
    public string Nombre {get;set;} = string.Empty;

    [MaxLength(255, ErrorMessage = "La descripción no puede superar los 255 caracteres")]
    public string Descripcion { get; set; } = string.Empty;
}