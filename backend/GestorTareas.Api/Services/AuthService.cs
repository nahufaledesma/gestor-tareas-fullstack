using GestorTareas.Api.Data;
using GestorTareas.Api.DTOs;
using GestorTareas.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace GestorTareas.Api.Services;

public class AuthService(
    AppDbContext db,
    IPasswordHasher<User> passwordHasher,
    ITokenService tokenService) : IAuthService
{
    private const int NameMaxLength = 100;   // tamaño de la columna Name

    // Hash de una contraseña aleatoria que nadie conoce. Se usa en el login cuando el email no existe.
    private static readonly string DummyHash =
        new PasswordHasher<User>().HashPassword(new User(), Guid.NewGuid().ToString());

    public async Task<UserDto?> RegisterAsync(RegisterDto dto)
    {
        var email = NormalizeEmail(dto.Email);

        if (await db.Users.AnyAsync(u => u.Email == email)) return null;

        var user = new User
        {
            Name = NameFromEmail(email),
            Email = email,
            CreatedAt = DateTime.UtcNow
        };
        // El hash incluye una "sal" aleatoria: dos usuarios con la misma contraseña tienen hashes distintos.
        user.PasswordHash = passwordHasher.HashPassword(user, dto.Password);

        db.Users.Add(user);
        try
        {
            await db.SaveChangesAsync();
        }
        // Dos registros simultáneos pueden pasar el AnyAsync de arriba. El índice único frena al segundo:
        // 2601 y 2627 son los códigos de SQL Server para "valor duplicado".
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return null;
        }

        return new UserDto(user.Id, user.Name, user.Email, user.CreatedAt);
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
    {
        var email = NormalizeEmail(dto.Email);
        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email);

        // Se verifica siempre un hash, aunque el email no exista. Si no, la respuesta sería mucho más rápida
        // en ese caso y midiendo el tiempo se podría averiguar qué emails están registrados.
        var result = passwordHasher.VerifyHashedPassword(
            user ?? new User(), user?.PasswordHash ?? DummyHash, dto.Password);

        if (user is null || result == PasswordVerificationResult.Failed) return null;

        return tokenService.CreateToken(user);
    }

    // "  Ana@Mail.com " y "ana@mail.com" son la misma cuenta.
    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    // El registro no pide nombre: se usa la parte del email anterior a la @.
    private static string NameFromEmail(string email)
    {
        var name = email.Split('@')[0];
        return name.Length <= NameMaxLength ? name : name[..NameMaxLength];
    }
}
