using System.ComponentModel.DataAnnotations;

namespace GestorTareas.Api.DTOs;

// Lo que el cliente envía para crear una cuenta.
public class RegisterDto
{
    [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
    [MaxLength(200, ErrorMessage = "El correo electrónico no puede exceder los 200 caracteres.")]
    [RegularExpression(@"^[^@\s]+@[^@\s.]+(\.[^@\s.]+)+$", ErrorMessage = "El formato del correo electrónico no es válido.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [StringLength(128, MinimumLength = 8, ErrorMessage = "La contraseña debe tener entre 8 y 128 caracteres.")]
    public string Password { get; set; } = string.Empty;
}
