using Microsoft.EntityFrameworkCore;
using TaskBoard.Data;
using TaskBoard.Data.Entities;

namespace TaskBoard.Services;

/// <summary>
/// Service for sending notifications about task events.
/// </summary>
public class NotificationService
{
  private readonly TaskBoardDbContext _context;

  /// <summary>
  /// Initializes a new instance of the NotificationService class.
  /// </summary>
  public NotificationService(TaskBoardDbContext context)
  {
    _context = context;
  }

  /// <summary>
  /// Creates a notification for a user when a task is created.
  /// </summary>
  public async global::System.Threading.Tasks.Task NotifyTaskCreatedAsync(Guid taskId, string userId, CancellationToken cancellationToken = default)
  {
    await CreateNotificationAsync(taskId, userId, NotificationEventType.TaskCreated, "A new task was created", cancellationToken);
  }

  /// <summary>
  /// Creates a notification for a user when a task is updated.
  /// </summary>
  public async global::System.Threading.Tasks.Task NotifyTaskUpdatedAsync(Guid taskId, string userId, CancellationToken cancellationToken = default)
  {
    await CreateNotificationAsync(taskId, userId, NotificationEventType.TaskUpdated, "A task was updated", cancellationToken);
  }

  /// <summary>
  /// Creates a notification for a user when a task's status changes.
  /// </summary>
  public async global::System.Threading.Tasks.Task NotifyTaskStatusChangedAsync(Guid taskId, string userId, string newStatus, CancellationToken cancellationToken = default)
  {
    await CreateNotificationAsync(taskId, userId, NotificationEventType.TaskStatusChanged, $"Task status changed to {newStatus}", cancellationToken);
  }

  /// <summary>
  /// Creates a notification for a user when assigned to a task.
  /// </summary>
  public async global::System.Threading.Tasks.Task NotifyTaskAssignedAsync(Guid taskId, string userId, CancellationToken cancellationToken = default)
  {
    await CreateNotificationAsync(taskId, userId, NotificationEventType.TaskAssigned, "You were assigned to a task", cancellationToken);
  }

  /// <summary>
  /// Gets unread notifications for a user.
  /// </summary>
  public async global::System.Threading.Tasks.Task<IEnumerable<Notification>> GetUnreadAsync(string userId, CancellationToken cancellationToken = default)
  {
    return await _context.Notifications
      .Where(n => n.UserId == userId && !n.Read)
      .OrderByDescending(n => n.CreatedAt)
      .ToListAsync(cancellationToken);
  }

  /// <summary>
  /// Marks a notification as read.
  /// </summary>
  public async global::System.Threading.Tasks.Task MarkAsReadAsync(Guid notificationId, CancellationToken cancellationToken = default)
  {
    var notification = await _context.Notifications.FirstOrDefaultAsync(n => n.Id == notificationId, cancellationToken);
    if (notification != null)
    {
      notification.Read = true;
      await _context.SaveChangesAsync(cancellationToken);
    }
  }

  private async global::System.Threading.Tasks.Task CreateNotificationAsync(
    Guid taskId,
    string userId,
    NotificationEventType eventType,
    string? message,
    CancellationToken cancellationToken = default)
  {
    var notification = new Notification
    {
      Id = Guid.NewGuid(),
      UserId = userId,
      TaskId = taskId,
      EventType = eventType,
      Message = message,
      Read = false,
      CreatedAt = DateTime.UtcNow
    };

    _context.Notifications.Add(notification);
    await _context.SaveChangesAsync(cancellationToken);
  }
}
