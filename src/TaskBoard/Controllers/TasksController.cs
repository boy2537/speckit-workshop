using Microsoft.AspNetCore.Mvc;
using TaskBoard.Services;
using TaskBoard.Data.Entities;
using Task = TaskBoard.Data.Entities.Task;

namespace TaskBoard.Controllers;

[ApiController]
public class TasksController : ControllerBase
{
    private readonly TaskService _taskService;

    public TasksController(TaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet("api/projects/{projectId:guid}/tasks")]
    public async Task<IActionResult> List(Guid projectId, CancellationToken cancellationToken = default)
    {
        var items = await _taskService.ListAsync(projectId, cancellationToken);
        return Ok(items);
    }

    public class CreateTaskRequest
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    [HttpPost("api/projects/{projectId:guid}/tasks")]
    public async Task<IActionResult> Create(Guid projectId, [FromBody] CreateTaskRequest req, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(req.Title))
            return BadRequest(new { error = "title is required" });

        try
        {
            var task = await _taskService.CreateAsync(projectId, req.Title.Trim(), req.Description?.Trim(), cancellationToken);
            return CreatedAtAction(nameof(Get), new { id = task.Id }, task);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    [HttpGet("api/tasks/{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken = default)
    {
        var task = await _taskService.GetAsync(id, cancellationToken);
        if (task == null) return NotFound();
        return Ok(task);
    }

    public class UpdateTaskRequest
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Status { get; set; }
        public string? AssignedToId { get; set; }
        public int? Position { get; set; }
    }

    [HttpPut("api/tasks/{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTaskRequest req, CancellationToken cancellationToken = default)
    {
        TaskBoard.Data.Entities.TaskStatus? status = null;
        if (!string.IsNullOrWhiteSpace(req.Status))
        {
            if (Enum.TryParse<TaskBoard.Data.Entities.TaskStatus>(req.Status, true, out var parsed))
                status = parsed;
            else
                return BadRequest(new { error = "invalid status" });
        }

        var updated = await _taskService.UpdateAsync(id, req.Title, req.Description, status, req.AssignedToId, req.Position, cancellationToken);
        if (updated == null) return NotFound();
        return Ok(updated);
    }

    /// <summary>
    /// Deletes a task by ID.
    /// </summary>
    /// <param name="id">The task ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>204 No Content if successful, 404 if not found.</returns>
    [HttpDelete("api/tasks/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken = default)
    {
        var success = await _taskService.DeleteAsync(id, cancellationToken);
        if (!success) return NotFound();
        return NoContent();
    }
}
