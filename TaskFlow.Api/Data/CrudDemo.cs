using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Domain;
using TaskStatus = TaskFlow.Api.Domain.TaskStatus;

namespace TaskFlow.Api.Data;

public static class CrudDemo
{
    public static async Task RunAsync(AppDbContext db)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();

        var project = new Project
        {
            Name = "Ćwiczenie CRUD",
            Description = "Projekt utworzony podczas demonstracji."
        };
        db.Projects.Add(project);
        await db.SaveChangesAsync();

        var task = new TaskItem
        {
            Title = "Przećwicz zapis danych",
            Description = "Zadanie do sprawdzenia CRUD.",
            DueDate = DateTime.UtcNow.AddDays(7),
            ProjectId = project.Id,
            Project = project
        };
        db.Tasks.Add(task);
        await db.SaveChangesAsync();

        var comment = new Comment
        {
            Content = "Komentarz testowy do usunięcia.",
            TaskItemId = task.Id,
            TaskItem = task
        };
        db.Comments.Add(comment);
        await db.SaveChangesAsync();
        Console.WriteLine($"Create - projekt {project.Id}, zadanie {task.Id}, komentarz {comment.Id}.");

        var allTasks = await db.Tasks.AsNoTracking().ToListAsync();
        var todoTasks = await db.Tasks.AsNoTracking()
            .Where(item => item.Status == TaskStatus.Todo)
            .ToListAsync();
        var projectTasks = await db.Tasks.AsNoTracking()
            .Where(item => item.ProjectId == project.Id)
            .ToListAsync();
        var byDueDate = await db.Tasks.AsNoTracking()
            .OrderBy(item => item.DueDate == null)
            .ThenBy(item => item.DueDate)
            .ThenBy(item => item.Id)
            .ToListAsync();

        Console.WriteLine($"Read - wszystkie {allTasks.Count}, Todo {todoTasks.Count}, projekt {projectTasks.Count}.");
        Console.WriteLine("Terminy - " + string.Join(", ", byDueDate.Select(item => item.Id)));
        Console.WriteLine($"AsNoTracking - stan odczytanego zadania {db.Entry(projectTasks[0]).State}.");

        var taskToEdit = await db.Tasks.FindAsync(task.Id);
        if (taskToEdit is null)
            throw new InvalidOperationException("Nie znaleziono utworzonego zadania.");

        taskToEdit.Status = TaskStatus.Done;
        await db.SaveChangesAsync();
        var savedStatus = await db.Tasks.AsNoTracking()
            .Where(item => item.Id == task.Id)
            .Select(item => item.Status)
            .SingleAsync();
        Console.WriteLine($"Update - zapisany status {savedStatus}.");

        var commentToDelete = await db.Comments.FindAsync(comment.Id);
        if (commentToDelete is null)
            throw new InvalidOperationException("Nie znaleziono utworzonego komentarza.");

        db.Comments.Remove(commentToDelete);
        await db.SaveChangesAsync();
        var commentExists = await db.Comments.AnyAsync(item => item.Id == comment.Id);
        Console.WriteLine($"Delete - komentarz istnieje {commentExists}.");

        db.Tasks.Remove(taskToEdit);
        db.Projects.Remove(project);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        Console.WriteLine("Gotowe - usunięto rekordy utworzone podczas demonstracji.");
    }
}
