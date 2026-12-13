namespace GestorTareas.Api.Models;

// Entidad "Task". Se llama TaskItem para no chocar con System.Threading.Tasks.Task,
// que usamos en todos los métodos async. En la base de datos la tabla se llama "Tasks".
public class TaskItem
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    // string? = columna que admite NULL (la descripción es opcional).
    public string? Description { get; set; }

    public bool IsCompleted { get; set; }

    public DateTime? DueDate { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // Clave foránea: cada tarea pertenece a un usuario.
    public int UserId { get; set; }

    // Navegación hacia el dueño. "null!" le indica al compilador que EF la completa.
    public User User { get; set; } = null!;
}
