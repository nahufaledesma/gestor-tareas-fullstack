using GestorTareas.Api.DTOs;

namespace GestorTareas.Api.Services;

public interface IAuthService
{
    Task<UserDto?> RegisterAsync(RegisterDto dto);       // null = el email ya está registrado
    Task<AuthResponseDto?> LoginAsync(LoginDto dto);     // null = credenciales incorrectas
}
