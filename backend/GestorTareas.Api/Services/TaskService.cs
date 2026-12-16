using GestorTareas.Api.Data;
using GestorTareas.Api.DTOs;
using GestorTareas.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GestorTareas.Api.Services;

// Implementación con EF Core. Recibe el DbContext por inyección de dependencias (constructor primario).
public class TaskService(AppDbContext db) : ITaskService
{
    public async Task<IReadOnlyList<TaskDto>> GetAllAsync(int userId)
    {
        // AsNoTracking: solo leemos, EF no necesita vigilar cambios en estos objetos.
        // Select(...) se traduce a SQL: solo se traen las columnas necesarias.
        return await db.Tasks
            .AsNoTracking()
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new TaskDto(t.Id, t.Title, t.Description, t.IsCompleted, t.DueDate, t.CreatedAt, t.UpdatedAt))
            .ToListAsync();
    }

    public async Task<TaskDto?> GetByIdAsync(int userId, int id)
    {
        var task = await db.Tasks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        return task is null ? null : ToDto(task);
    }

    public async Task<TaskDto> CreateAsync(int userId, CreateTaskDto dto)
    {
        var task = new TaskItem
        {
            Title = dto.Title.Trim(),
            Description = dto.Description?.Trim(),
            DueDate = dto.DueDate,
            CreatedAt = DateTime.UtcNow,
            // El dueño sale del token (lo pasa el controlador), nunca del body.
            UserId = userId
        };

        db.Tasks.Add(task);          // EF marca la entidad como "Added"...
        await db.SaveChangesAsync(); // ...y acá genera y ejecuta el INSERT. Después, task.Id ya tiene valor.

        return ToDto(task);
    }

    public async Task<bool> UpdateAsync(int userId, int id, UpdateTaskDto dto)
    {
        // Sin AsNoTracking: EF sigue esta entidad y detecta qué propiedades cambiaron.
        var task = await db.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        if (task is null) return false;

        task.Title = dto.Title.Trim();
        task.Description = dto.Description?.Trim();
        task.IsCompleted = dto.IsCompleted;
        task.DueDate = dto.DueDate;
        task.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(); // genera un UPDATE solo con las columnas modificadas
        return true;
    }

    public async Task<bool> DeleteAsync(int userId, int id)
    {
        var task = await db.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        if (task is null) return false;

        db.Tasks.Remove(task);
        await db.SaveChangesAsync();
        return true;
    }

    // Mapeo manual entidad -> DTO (simple y explícito; más adelante se podría usar una librería).
    private static TaskDto ToDto(TaskItem t) =>
        new(t.Id, t.Title, t.Description, t.IsCompleted, t.DueDate, t.CreatedAt, t.UpdatedAt);
}
