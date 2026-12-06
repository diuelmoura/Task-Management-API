using Microsoft.AspNetCore.Mvc;
using TaskManagement.Api.DTOs;
using TaskManagement.Api.Services;

namespace TaskManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    // GET: api/tasks
    [HttpGet]
    [ProducesResponseType(typeof(List<TaskResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TaskResponseDto>>> GetAll(
        CancellationToken cancellationToken)
    {
        var tasks = await _taskService.GetAllAsync(cancellationToken);

        return Ok(tasks);
    }

    // GET: api/tasks/1
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TaskResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskResponseDto>> GetById(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var task = await _taskService.GetByIdAsync(
            id, cancellationToken);

        if (task is null)
        {
            return NotFound();
        }

        return Ok(task);
    }

    // POST: api/tasks
    [HttpPost]
    [ProducesResponseType(typeof(TaskResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TaskResponseDto>> Create(
        [FromBody] CreateTaskDto dto,
        CancellationToken cancellationToken)
    {
        var task = await _taskService.CreateAsync(
            dto, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = task.Id },
            task);
    }

    // PUT: api/tasks/1
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(TaskResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskResponseDto>> Update(
        [FromRoute] int id,
        [FromBody] UpdateTaskDto dto,
        CancellationToken cancellationToken)
    {
        var task = await _taskService.UpdateAsync(
            id, dto, cancellationToken);

        if (task is null)
        {
            return NotFound();
        }

        return Ok(task);
    }

    // PATCH: api/tasks/1/status
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(TaskResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskResponseDto>> UpdateStatus(
    [FromRoute] int id,
    [FromBody] UpdateTaskStatusDto dto,
    CancellationToken cancellationToken)
    {
        if (!dto.Status.HasValue)
        {
            return BadRequest("Status is required.");
        }

        var task = await _taskService.UpdateStatusAsync(
            id,
            dto.Status.Value,
            cancellationToken);

        if (task is null)
        {
            return NotFound();
        }

        return Ok(task);
    }

    // DELETE: api/tasks/1
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var deleted = await _taskService.DeleteAsync(
            id, cancellationToken);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}