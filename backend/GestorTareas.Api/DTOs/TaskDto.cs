namespace GestorTareas.Api.DTOs;

// Lo que la API devuelve al cliente. Un "record" es ideal para datos inmutables de solo lectura.
public record TaskDto(
    int Id,
    string Title,
    string? Description,
    bool IsCompleted,
    DateTime? DueDate,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
