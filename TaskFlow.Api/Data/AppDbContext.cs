using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Domain;
using TaskStatus = TaskFlow.Api.Domain.TaskStatus;

namespace TaskFlow.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Project> Projects => Set<Project>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<Comment> Comments => Set<Comment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var projects = modelBuilder.Entity<Project>();
        projects.Property(project => project.Name).IsRequired().HasMaxLength(100);
        projects.Property(project => project.Description).HasMaxLength(500);

        var tasks = modelBuilder.Entity<TaskItem>();
        tasks.Property(task => task.Title).IsRequired().HasMaxLength(TaskLimits.TitleMaxLength);
        tasks.Property(task => task.Description).HasMaxLength(TaskLimits.DescriptionMaxLength);
        tasks.Property(task => task.Status).HasConversion<string>().HasMaxLength(20);
        tasks.HasOne(task => task.Project)
            .WithMany(project => project.Tasks)
            .HasForeignKey(task => task.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);

        var comments = modelBuilder.Entity<Comment>();
        comments.Property(comment => comment.Content).IsRequired().HasMaxLength(500);
        comments.HasOne(comment => comment.TaskItem)
            .WithMany(task => task.Comments)
            .HasForeignKey(comment => comment.TaskItemId)
            .OnDelete(DeleteBehavior.Cascade);

        var createdAt = new DateTime(2026, 11, 26, 10, 0, 0, DateTimeKind.Utc);

        projects.HasData(new Project
        {
            Id = 1,
            Name = "Przygotowanie projektu",
            Description = "Dane przykładowe do nauki EF Core.",
            CreatedAt = createdAt,
            IsArchived = false
        });

        tasks.HasData(
            new
            {
                Id = 1,
                Title = "Sprawdź strukturę bazy",
                Description = "Odczytaj tabele i klucze obce.",
                Status = TaskStatus.Todo,
                CreatedAt = createdAt,
                DueDate = (DateTime?)new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc),
                ProjectId = 1
            },
            new
            {
                Id = 2,
                Title = "Przejrzyj migrację",
                Description = (string?)null,
                Status = TaskStatus.InProgress,
                CreatedAt = createdAt,
                DueDate = (DateTime?)null,
                ProjectId = 1
            });

        comments.HasData(new
        {
            Id = 1,
            Content = "Pierwszy komentarz w danych przykładowych.",
            CreatedAt = createdAt,
            TaskItemId = 1
        });
    }
}
