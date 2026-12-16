namespace GestorTareas.Api.Models;

// Entidad: representa una fila de la tabla Users.
public class User
{
    // Por convención, EF Core toma "Id" como clave primaria (IDENTITY en SQL Server).
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    // Hash generado por PasswordHasher<User> (nunca se guarda la contraseña en texto plano).
    public string PasswordHash { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Propiedad de navegación: un usuario tiene muchas tareas (relación 1 a N).
    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
