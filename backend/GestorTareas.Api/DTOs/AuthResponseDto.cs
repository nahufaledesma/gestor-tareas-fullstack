namespace GestorTareas.Api.DTOs;

// Respuesta de un login correcto: el JWT y el momento (UTC) en que vence.
public record AuthResponseDto(string Token, DateTime ExpiresAt);
