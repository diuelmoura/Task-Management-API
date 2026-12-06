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
    [EndpointSummary("List all tasks")]
    [EndpointDescription(
        "Returns all registered tasks ordered by ID.\n\n" +
        "Returns an empty list if no tasks have been registered."
    )]
    [ProducesResponseType(typeof(List<TaskResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TaskResponseDto>>> GetAll(
        CancellationToken cancellationToken)
    {
        var tasks = await _taskService.GetAllAsync(cancellationToken);

        return Ok(tasks);
    }

    // GET: api/tasks/1
    [HttpGet("{id:int}")]
    [EndpointSummary("Get a task by ID")]
    [EndpointDescription(
        "Returns the details of a specific task using its unique ID.\n\n" +
        "Returns HTTP 404 Not Found if the task does not exist."
    )]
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
    [EndpointSummary("Create a new task")]
    [EndpointDescription(
        "Creates a new task.\n\n" +
        "Validation rules:\n\n" +
        "- Title is required (maximum 150 characters).\n" +
        "- Description is optional (maximum 1000 characters).\n\n" +
        "The ID and creation date are generated automatically.\n\n" +
        "The initial status is Pending (0).\n\n" +
        "Returns HTTP 201 Created when the task is successfully created.\n\n" +
        "Returns HTTP 400 Bad Request if the request is invalid."
    )]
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
    [EndpointSummary("Update task details")]
    [EndpointDescription(
        "Updates the title and description of an existing task.\n\n" +
        "Validation rules:\n\n" +
        "- Title is required (maximum 150 characters).\n" +
        "- Description is optional (maximum 1000 characters).\n\n" +
        "If the description is omitted or null, it is cleared.\n\n" +
        "The ID, status and creation date remain unchanged.\n\n" +
        "To update the status, use the PATCH endpoint.\n\n" +
        "Returns HTTP 400 Bad Request if the request is invalid.\n\n" +
        "Returns HTTP 404 Not Found if the task does not exist."
    )]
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
    [EndpointSummary("Update task status")]
    [EndpointDescription(
        "Updates only the status of an existing task. " +
        "Title, description and creation date remain unchanged.\n\n" +
        "Allowed status values:\n\n" +
        "- 0 = Pending\n" +
        "- 1 = InProgress\n" +
        "- 2 = Completed\n\n" +
        "Any other status value will return HTTP 400 Bad Request.\n\n" +
        "Returns HTTP 404 Not Found if the task does not exist."
    )]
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
    [EndpointSummary("Delete a task")]
    [EndpointDescription(
        "Permanently deletes an existing task using its unique ID.\n\n" +
        "Returns HTTP 204 No Content when the task is successfully deleted.\n\n" +
        "Returns HTTP 404 Not Found if the task does not exist."
    )]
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
