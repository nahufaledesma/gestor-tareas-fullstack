using GestorTareas.Api.DTOs;
using GestorTareas.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestorTareas.Api.Controllers;

// Sin [Authorize]: para registrarse o iniciar sesión todavía no se tiene un token.
[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService) : ControllerBase
{
    // POST api/auth/register
    [HttpPost("register")]
    [ProducesResponseType<UserDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserDto>> Register(RegisterDto dto)
    {
        var user = await authService.RegisterAsync(dto);

        // Problem(...) arma una respuesta con formato ProblemDetails.
        return user is null
            ? Problem(statusCode: StatusCodes.Status409Conflict, detail: "El correo electrónico ya está registrado.")
            : StatusCode(StatusCodes.Status201Created, user);
    }

    // POST api/auth/login
    [HttpPost("login")]
    [ProducesResponseType<AuthResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        var response = await authService.LoginAsync(dto);

        // Mensaje genérico a propósito: no dice si falló el email o la contraseña.
        return response is null
            ? Problem(statusCode: StatusCodes.Status401Unauthorized, detail: "Correo electrónico o contraseña incorrectos.")
            : Ok(response);
    }
}
