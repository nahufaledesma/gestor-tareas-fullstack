using GestorTareas.Api.DTOs;

namespace GestorTareas.Api.Services;

// Contrato del servicio: el controlador depende de esta interfaz, no de la implementación concreta.
public interface ITaskService
{
    Task<IReadOnlyList<TaskDto>> GetAllAsync(int userId);
    Task<TaskDto?> GetByIdAsync(int userId, int id);
    Task<TaskDto> CreateAsync(int userId, CreateTaskDto dto);
    Task<bool> UpdateAsync(int userId, int id, UpdateTaskDto dto);   // false = no existe o no es del usuario
    Task<bool> DeleteAsync(int userId, int id);                      // false = no existe o no es del usuario
}
