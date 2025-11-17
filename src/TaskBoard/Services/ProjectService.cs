using Microsoft.EntityFrameworkCore;
using TaskBoard.Data;
using TaskBoard.Data.Entities;

namespace TaskBoard.Services;

/// <summary>
/// Service for managing projects.
/// </summary>
public class ProjectService
{
  private readonly TaskBoardDbContext _context;

  /// <summary>
  /// Initializes a new instance of the ProjectService class.
  /// </summary>
  public ProjectService(TaskBoardDbContext context)
  {
    _context = context;
  }

  /// <summary>
  /// Gets all projects with pagination.
  /// </summary>
  public async Task<IEnumerable<Project>> ListAsync(int skip = 0, int take = 10, CancellationToken cancellationToken = default)
  {
    return await _context.Projects
      .OrderByDescending(p => p.CreatedAt)
      .Skip(skip)
      .Take(take)
      .ToListAsync(cancellationToken);
  }

  /// <summary>
  /// Gets a project by ID.
  /// </summary>
  public async Task<Project?> GetAsync(Guid id, CancellationToken cancellationToken = default)
  {
    return await _context.Projects
      .Include(p => p.Tasks)
      .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
  }

  /// <summary>
  /// Creates a new project.
  /// </summary>
  public async Task<Project> CreateAsync(string name, string? description, string ownerId, CancellationToken cancellationToken = default)
  {
    if (string.IsNullOrWhiteSpace(name))
      throw new ArgumentException("Project name cannot be empty.", nameof(name));

    var project = new Project
    {
      Id = Guid.NewGuid(),
      Name = name,
      Description = description,
      OwnerId = ownerId,
      CreatedAt = DateTime.UtcNow,
      UpdatedAt = DateTime.UtcNow
    };

    _context.Projects.Add(project);
    await _context.SaveChangesAsync(cancellationToken);
    return project;
  }

  /// <summary>
  /// Updates an existing project.
  /// </summary>
  public async Task<Project?> UpdateAsync(Guid id, string name, string? description, CancellationToken cancellationToken = default)
  {
    var project = await _context.Projects.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    if (project == null)
      return null;

    if (!string.IsNullOrWhiteSpace(name))
      project.Name = name;

    if (description != null)
      project.Description = description;

    project.UpdatedAt = DateTime.UtcNow;
    await _context.SaveChangesAsync(cancellationToken);
    return project;
  }

  /// <summary>
  /// Deletes a project.
  /// </summary>
  public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
  {
    var project = await _context.Projects.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    if (project == null)
      return false;

    _context.Projects.Remove(project);
    await _context.SaveChangesAsync(cancellationToken);
    return true;
  }
}
