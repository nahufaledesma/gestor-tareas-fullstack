using System.ComponentModel.DataAnnotations;

namespace GestorTareas.Api.DTOs;

// Lo que el cliente envía para iniciar sesión.
public class LoginDto
{
    [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
    [EmailAddress(ErrorMessage = "El formato del correo electrónico no es válido.")]
    [MaxLength(200, ErrorMessage = "El correo electrónico no puede exceder los 200 caracteres.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [MaxLength(128, ErrorMessage = "La contraseña no puede exceder los 128 caracteres.")]
    public string Password { get; set; } = string.Empty;
}
