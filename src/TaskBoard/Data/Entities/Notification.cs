namespace TaskBoard.Data.Entities;

/// <summary>
/// Represents an event notification for task updates.
/// </summary>
public class Notification
{
  public Guid Id { get; set; }
  public string UserId { get; set; } = string.Empty;
  public Guid TaskId { get; set; }
  public NotificationEventType EventType { get; set; }
  public string? Message { get; set; }
  public bool Read { get; set; } = false;
  public DateTime CreatedAt { get; set; }

  // Navigation properties
  public Task Task { get; set; } = null!;
}

/// <summary>
/// Notification event type enumeration.
/// </summary>
public enum NotificationEventType
{
  TaskCreated = 0,
  TaskUpdated = 1,
  TaskStatusChanged = 2,
  TaskAssigned = 3
}
