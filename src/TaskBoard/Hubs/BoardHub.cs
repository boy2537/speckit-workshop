using Microsoft.AspNetCore.SignalR;

namespace TaskBoard.Hubs;

/// <summary>
/// SignalR hub for broadcasting board updates to connected clients.
/// </summary>
public class BoardHub : Hub
{
  /// <summary>
  /// Joins a project's board channel.
  /// </summary>
  public async Task JoinBoard(Guid projectId)
  {
    await Groups.AddToGroupAsync(Context.ConnectionId, $"board_{projectId}");
  }

  /// <summary>
  /// Leaves a project's board channel.
  /// </summary>
  public async Task LeaveBoard(Guid projectId)
  {
    await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"board_{projectId}");
  }

  /// <summary>
  /// Notifies all connected clients on a board that a task was updated.
  /// </summary>
  public async Task NotifyTaskUpdated(Guid projectId, object taskData)
  {
    await Clients.Group($"board_{projectId}").SendAsync("TaskUpdated", taskData);
  }

  /// <summary>
  /// Notifies all connected clients on a board that a task was created.
  /// </summary>
  public async Task NotifyTaskCreated(Guid projectId, object taskData)
  {
    await Clients.Group($"board_{projectId}").SendAsync("TaskCreated", taskData);
  }

  /// <summary>
  /// Notifies all connected clients on a board that a task was deleted.
  /// </summary>
  public async System.Threading.Tasks.Task NotifyTaskDeleted(Guid projectId, Guid taskId)
  {
    await Clients.Group($"board_{projectId}").SendAsync("TaskDeleted", taskId);
  }

  /// <summary>
  /// Notifies all connected clients on a board that a task status changed.
  /// </summary>
  public async System.Threading.Tasks.Task NotifyTaskStatusChanged(Guid projectId, Guid taskId, string newStatus)
  {
    await Clients.Group($"board_{projectId}").SendAsync("TaskStatusChanged", taskId, newStatus);
  }
}
