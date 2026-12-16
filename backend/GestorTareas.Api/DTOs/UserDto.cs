namespace GestorTareas.Api.DTOs;

// Datos públicos de un usuario. Nunca incluye PasswordHash.
public record UserDto(int Id, string Name, string Email, DateTime CreatedAt);
