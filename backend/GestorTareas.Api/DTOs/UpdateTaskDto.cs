using System.ComponentModel.DataAnnotations;

namespace GestorTareas.Api.DTOs;

// Lo que el cliente envía para actualizar (PUT = reemplazo completo de los campos editables).
public class UpdateTaskDto
{
    [Required(ErrorMessage = "El título es obligatorio.")]
    [MaxLength(200, ErrorMessage = "El título no puede exceder los 200 caracteres.")]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000, ErrorMessage = "La descripción no puede exceder los 1000 caracteres.")]
    public string? Description { get; set; }

    public bool IsCompleted { get; set; }

    // Formato esperado: "2026-12-20" (sin hora).
    public DateOnly? DueDate { get; set; }
}
