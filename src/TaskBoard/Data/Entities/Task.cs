namespace TaskBoard.Data.Entities;

/// <summary>
/// Represents a task on a project board.
/// </summary>
public class Task
{
  public Guid Id { get; set; }
  public Guid ProjectId { get; set; }
  public string Title { get; set; } = string.Empty;
  public string? Description { get; set; }
  public TaskStatus Status { get; set; } = TaskStatus.ToDo;
  public string? AssignedToId { get; set; }
  public int? Position { get; set; }
  public DateTime CreatedAt { get; set; }
  public DateTime UpdatedAt { get; set; }

  // Navigation properties
  public Project Project { get; set; } = null!;
}

/// <summary>
/// Task status enumeration.
/// </summary>
public enum TaskStatus
{
  ToDo = 0,
  InProgress = 1,
  Done = 2
}
