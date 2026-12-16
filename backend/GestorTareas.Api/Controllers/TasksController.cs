using GestorTareas.Api.DTOs;
using GestorTareas.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace GestorTareas.Api.Controllers;

// [ApiController]: valida el modelo automáticamente (400 si el DTO es inválido) y lee el body como JSON.
// [Route("api/[controller]")]: [controller] se reemplaza por el nombre de la clase sin "Controller" -> api/tasks
// [Authorize]: exige un JWT válido; sin token responde 401.
[ApiController]
[Authorize]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[Route("api/[controller]")]
public class TasksController(ITaskService taskService) : ControllerBase
{
    // GET api/tasks
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TaskDto>>> GetAll()
    {
        var tasks = await taskService.GetAllAsync(GetUserIdFromToken());
        return Ok(tasks);
    }

    // GET api/tasks/5   (":int" restringe la ruta a números)
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskDto>> GetById(int id)
    {
        var task = await taskService.GetByIdAsync(GetUserIdFromToken(), id);
        return task is null ? NotFound() : Ok(task);
    }

    // POST api/tasks
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TaskDto>> Create(CreateTaskDto dto)
    {
        var created = await taskService.CreateAsync(GetUserIdFromToken(), dto);
        // 201 Created + header Location: /api/tasks/{id}
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT api/tasks/5
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, UpdateTaskDto dto)
    {
        var updated = await taskService.UpdateAsync(GetUserIdFromToken(), id, dto);
        return updated ? NoContent() : NotFound();
    }

    // DELETE api/tasks/5
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await taskService.DeleteAsync(GetUserIdFromToken(), id);
        return deleted ? NoContent() : NotFound();
    }

    // El id del usuario viene en el claim "sub" del JWT, como texto.
    // [Authorize] valida firma y vencimiento; el "sub" siempre está porque TokenService lo agrega al crear el token.
    private int GetUserIdFromToken() =>
        int.Parse(User.FindFirstValue("sub")!);
}
