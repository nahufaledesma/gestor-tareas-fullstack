using GestorTareas.Api.DTOs;

namespace GestorTareas.Api.Services;

// Contrato del servicio: el controlador depende de esta interfaz, no de la implementación concreta.
public interface ITaskService
{
    Task<IReadOnlyList<TaskDto>> GetAllAsync();
    Task<TaskDto?> GetByIdAsync(int id);
    Task<TaskDto> CreateAsync(CreateTaskDto dto);
    Task<bool> UpdateAsync(int id, UpdateTaskDto dto);   // false = no existe
    Task<bool> DeleteAsync(int id);                      // false = no existe
}
