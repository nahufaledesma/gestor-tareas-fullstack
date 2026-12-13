using System.ComponentModel.DataAnnotations;

namespace GestorTareas.Api.DTOs;

// Lo que el cliente envía para crear una tarea. Solo los campos que puede decidir él:
// Id, CreatedAt y UserId los pone el servidor.
public class CreateTaskDto
{
    [Required(ErrorMessage = "El título es obligatorio.")]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    // Formato esperado: "2026-12-20" (sin hora).
    public DateOnly? DueDate { get; set; }
}
