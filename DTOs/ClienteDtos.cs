using System.ComponentModel.DataAnnotations;

namespace WarmatApi.DTOs;

public class ClienteResponseDto
{
    public int Id {get;set;}
    public string Nombre {get;set;} = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime FechaNacimiento{get;set;}
    public bool EsCompetidor {get;set;}

}

public class ClienteCreateUpdateDto
{
    [Required(ErrorMessage = "El nombre es obligatorio")]
    [MaxLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El email es obligatorio")]
    [EmailAddress(ErrorMessage = "El formato del email no es válido")]
    [MaxLength(150, ErrorMessage = "El email no puede superar los 150 caracteres")]
    public string Email { get; set; } = string.Empty;
    [Required(ErrorMessage = "La fecha de nacimiento es obligatoria")]
    public DateTime FechaNacimiento { get; set; }
    public bool EsCompetidor {get;set;}
}