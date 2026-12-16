using GestorTareas.Api.DTOs;
using GestorTareas.Api.Models;

namespace GestorTareas.Api.Services;

// Contrato para generar tokens: AuthService no necesita saber cómo se arma un JWT.
public interface ITokenService
{
    AuthResponseDto CreateToken(User user);
}
