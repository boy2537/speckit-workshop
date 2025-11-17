using Microsoft.EntityFrameworkCore;
using TaskBoard.Data.Entities;

namespace TaskBoard.Data;

/// <summary>
/// Entity Framework Core DbContext for the Task Board application.
/// </summary>
public class TaskBoardDbContext : DbContext
{
  /// <summary>
  /// Initializes a new instance of the TaskBoardDbContext class.
  /// </summary>
  /// <param name="options">The database context options.</param>
  public TaskBoardDbContext(DbContextOptions<TaskBoardDbContext> options) : base(options)
  {
  }

  /// <summary>
  /// Gets or sets the Projects DbSet.
  /// </summary>
  public DbSet<Project> Projects { get; set; }

  /// <summary>
  /// Gets or sets the Tasks DbSet.
  /// </summary>
  public DbSet<Entities.Task> Tasks { get; set; }

  /// <summary>
  /// Gets or sets the Notifications DbSet.
  /// </summary>
  public DbSet<Notification> Notifications { get; set; }

  /// <summary>
  /// Configures the model for the database.
  /// </summary>
  /// <param name="modelBuilder">The model builder.</param>
  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    // Project configuration
    modelBuilder.Entity<Project>(entity =>
    {
      entity.HasKey(e => e.Id);
      entity.Property(e => e.Name)
        .IsRequired()
        .HasMaxLength(255);
      entity.Property(e => e.Description)
        .HasMaxLength(500);
      entity.Property(e => e.OwnerId)
        .IsRequired();
      entity.Property(e => e.CreatedAt)
        .HasDefaultValueSql("CURRENT_TIMESTAMP");
      entity.Property(e => e.UpdatedAt)
        .HasDefaultValueSql("CURRENT_TIMESTAMP");

      // Relationships
      entity.HasMany(e => e.Tasks)
        .WithOne(e => e.Project)
        .HasForeignKey(e => e.ProjectId)
        .OnDelete(DeleteBehavior.Cascade);
    });

    // Task configuration
    modelBuilder.Entity<Entities.Task>(entity =>
    {
      entity.HasKey(e => e.Id);
      entity.Property(e => e.Title)
        .IsRequired()
        .HasMaxLength(255);
      entity.Property(e => e.Description)
        .HasMaxLength(1000);
      entity.Property(e => e.Status)
        .HasConversion<int>()
        .HasDefaultValue(Entities.TaskStatus.ToDo);
      entity.Property(e => e.CreatedAt)
        .HasDefaultValueSql("CURRENT_TIMESTAMP");
      entity.Property(e => e.UpdatedAt)
        .HasDefaultValueSql("CURRENT_TIMESTAMP");

      // Foreign key
      entity.HasOne(e => e.Project)
        .WithMany(e => e.Tasks)
        .HasForeignKey(e => e.ProjectId)
        .OnDelete(DeleteBehavior.Cascade);

      // Indexes for common queries
      entity.HasIndex(e => e.ProjectId);
      entity.HasIndex(e => new { e.ProjectId, e.Status });
    });

    // Notification configuration
    modelBuilder.Entity<Notification>(entity =>
    {
      entity.HasKey(e => e.Id);
      entity.Property(e => e.UserId)
        .IsRequired();
      entity.Property(e => e.EventType)
        .HasConversion<int>();
      entity.Property(e => e.CreatedAt)
        .HasDefaultValueSql("CURRENT_TIMESTAMP");

      // Foreign key
      entity.HasOne(e => e.Task)
        .WithMany()
        .HasForeignKey(e => e.TaskId)
        .OnDelete(DeleteBehavior.Cascade);

      // Indexes for common queries
      entity.HasIndex(e => e.UserId);
      entity.HasIndex(e => new { e.UserId, e.Read });
    });
  }
}
