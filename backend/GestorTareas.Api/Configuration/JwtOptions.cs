using System.ComponentModel.DataAnnotations;

namespace GestorTareas.Api.Configuration;

// Configuración tipada de la sección "Jwt".
// Issuer, Audience y ExpirationMinutes vienen de appsettings.json; Key viene SOLO de user-secrets.
public class JwtOptions
{
    public const string SectionName = "Jwt";

    // HMAC-SHA256 necesita una clave de al menos 256 bits (32 bytes).
    public const int MinKeyBytes = 32;

    // Quién emite el token.
    [Required]
    public string Issuer { get; set; } = string.Empty;

    // Para quién se emite.
    [Required]
    public string Audience { get; set; } = string.Empty;

    // Clave secreta con la que se firman los tokens: quien la tenga puede fabricar tokens válidos.
    [Required(ErrorMessage = "Falta Jwt:Key. Configurala con 'dotnet user-secrets set \"Jwt:Key\" ...' (ver README).")]
    public string Key { get; set; } = string.Empty;

    [Range(1, 1440)]
    public int ExpirationMinutes { get; set; } = 60;
}
