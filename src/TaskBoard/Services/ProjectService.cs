using Microsoft.EntityFrameworkCore;
using TaskBoard.Data;
using TaskBoard.Data.Entities;
using TaskBoard.DTOs;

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
  /// Gets projects with search filtering and pagination.
  /// </summary>
  public async Task<(IEnumerable<Project> Items, int Total)> ListWithSearchAsync(
    string? search = null,
    int pageNumber = 1,
    int pageSize = 10,
    CancellationToken cancellationToken = default)
  {
    var query = _context.Projects.AsQueryable();

    // Apply search filter
    if (!string.IsNullOrWhiteSpace(search))
    {
      var searchTerm = search.ToLower();
      query = query.Where(p => p.Name.ToLower().Contains(searchTerm) ||
                               (p.Description != null && p.Description.ToLower().Contains(searchTerm)));
    }

    var total = await query.CountAsync(cancellationToken);

    var items = await query
      .OrderByDescending(p => p.CreatedAt)
      .Skip((pageNumber - 1) * pageSize)
      .Take(pageSize)
      .ToListAsync(cancellationToken);

    return (items, total);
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
  /// Gets a project as a DTO by ID.
  /// </summary>
  public async Task<ProjectDto?> GetDtoAsync(Guid id, CancellationToken cancellationToken = default)
  {
    var project = await _context.Projects
      .Include(p => p.Tasks)
      .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    if (project == null)
      return null;

    return MapToDto(project);
  }

  /// <summary>
  /// Gets projects as DTOs with pagination.
  /// </summary>
  public async Task<IEnumerable<ProjectDto>> ListDtosAsync(int skip = 0, int take = 10, CancellationToken cancellationToken = default)
  {
    var projects = await _context.Projects
      .OrderByDescending(p => p.CreatedAt)
      .Skip(skip)
      .Take(take)
      .Include(p => p.Tasks)
      .ToListAsync(cancellationToken);

    return projects.Select(MapToDto);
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

  private ProjectDto MapToDto(Project project)
  {
    return new ProjectDto
    {
      Id = project.Id,
      Name = project.Name,
      Description = project.Description,
      OwnerId = project.OwnerId,
      CreatedAt = project.CreatedAt,
      UpdatedAt = project.UpdatedAt,
      TaskCount = project.Tasks?.Count ?? 0
    };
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
