using Microsoft.EntityFrameworkCore;
using TaskBoard.Data;
using TaskBoard.Data.Entities;
using Task = TaskBoard.Data.Entities.Task;
using TaskStatus = TaskBoard.Data.Entities.TaskStatus;

namespace TaskBoard.Services;

/// <summary>
/// Service for managing tasks.
/// </summary>
public class TaskService
{
  private readonly TaskBoardDbContext _context;

  /// <summary>
  /// Initializes a new instance of the TaskService class.
  /// </summary>
  public TaskService(TaskBoardDbContext context)
  {
    _context = context;
  }

  /// <summary>
  /// Gets all tasks for a project.
  /// </summary>
  public async Task<IEnumerable<Task>> ListAsync(Guid projectId, CancellationToken cancellationToken = default)
  {
    return await _context.Tasks
      .Where(t => t.ProjectId == projectId)
      .OrderBy(t => t.Status)
      .ThenBy(t => t.Position)
      .ToListAsync(cancellationToken);
  }

  /// <summary>
  /// Gets tasks for a project with filtering and pagination.
  /// </summary>
  public async Task<(IEnumerable<Task> Items, int Total)> ListWithFilterAsync(
    Guid projectId,
    string? search = null,
    TaskStatus? status = null,
    int pageNumber = 1,
    int pageSize = 10,
    CancellationToken cancellationToken = default)
  {
    var query = _context.Tasks
      .Where(t => t.ProjectId == projectId);

    // Apply search filter
    if (!string.IsNullOrWhiteSpace(search))
    {
      var searchTerm = search.ToLower();
      query = query.Where(t => t.Title.ToLower().Contains(searchTerm) || 
                               (t.Description != null && t.Description.ToLower().Contains(searchTerm)));
    }

    // Apply status filter
    if (status.HasValue)
    {
      query = query.Where(t => t.Status == status.Value);
    }

    var total = await query.CountAsync(cancellationToken);

    var items = await query
      .OrderBy(t => t.Status)
      .ThenBy(t => t.Position)
      .Skip((pageNumber - 1) * pageSize)
      .Take(pageSize)
      .ToListAsync(cancellationToken);

    return (items, total);
  }

  /// <summary>
  /// Gets a task by ID.
  /// </summary>
  public async Task<Task?> GetAsync(Guid id, CancellationToken cancellationToken = default)
  {
    return await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
  }

  /// <summary>
  /// Creates a new task.
  /// </summary>
  public async Task<Task> CreateAsync(Guid projectId, string title, string? description = null, CancellationToken cancellationToken = default)
  {
    if (string.IsNullOrWhiteSpace(title))
      throw new ArgumentException("Task title cannot be empty.", nameof(title));

    // Verify project exists
    var project = await _context.Projects.FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken);
    if (project == null)
      throw new InvalidOperationException($"Project with ID {projectId} not found.");

    // Calculate next position
    var maxPosition = await _context.Tasks
      .Where(t => t.ProjectId == projectId && t.Status == TaskStatus.ToDo)
      .MaxAsync(t => (int?)t.Position, cancellationToken) ?? -1;

    var task = new Task
    {
      Id = Guid.NewGuid(),
      ProjectId = projectId,
      Title = title,
      Description = description,
      Status = TaskStatus.ToDo,
      Position = maxPosition + 1,
      CreatedAt = DateTime.UtcNow,
      UpdatedAt = DateTime.UtcNow
    };

    _context.Tasks.Add(task);
    await _context.SaveChangesAsync(cancellationToken);
    return task;
  }

  /// <summary>
  /// Updates an existing task.
  /// </summary>
  public async Task<Task?> UpdateAsync(
    Guid id,
    string? title = null,
    string? description = null,
    TaskStatus? status = null,
    string? assignedToId = null,
    int? position = null,
    CancellationToken cancellationToken = default)
  {
    var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    if (task == null)
      return null;

    if (!string.IsNullOrWhiteSpace(title))
      task.Title = title;

    if (description != null)
      task.Description = description;

    if (status.HasValue)
      task.Status = status.Value;

    if (assignedToId != null)
      task.AssignedToId = assignedToId;

    if (position.HasValue && position >= 0)
      task.Position = position;

    task.UpdatedAt = DateTime.UtcNow;
    await _context.SaveChangesAsync(cancellationToken);
    return task;
  }

  /// <summary>
  /// Changes the status of a task and optionally its position.
  /// </summary>
  public async Task<Task?> ChangeStatusAsync(Guid id, TaskStatus newStatus, int? newPosition = null, CancellationToken cancellationToken = default)
  {
    return await UpdateAsync(id, status: newStatus, position: newPosition, cancellationToken: cancellationToken);
  }

  /// <summary>
  /// Deletes a task.
  /// </summary>
  public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
  {
    var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    if (task == null)
      return false;

    _context.Tasks.Remove(task);
    await _context.SaveChangesAsync(cancellationToken);
    return true;
  }
}
