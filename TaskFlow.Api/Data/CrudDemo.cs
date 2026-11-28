using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Domain;
using TaskFlow.Api.Dtos;
using TaskFlow.Api.Services;
using TaskStatus = TaskFlow.Api.Domain.TaskStatus;

namespace TaskFlow.Api.Data;

public static class CrudDemo
{
    public static async Task RunAsync(AppDbContext db, ITaskService service)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();

        var project = new Project
        {
            Name = "Ćwiczenie CRUD",
            Description = "Projekt utworzony podczas demonstracji."
        };
        db.Projects.Add(project);
        await db.SaveChangesAsync();

        var created = await service.CreateAsync(new CreateTaskRequest
        {
            Title = "Przećwicz zapis danych",
            Description = "Zadanie do sprawdzenia CRUD.",
            DueDate = DateTime.UtcNow.AddDays(7),
            ProjectId = project.Id
        });
        var task = created.Task ?? throw new InvalidOperationException(created.Error);
        var taskEntity = await db.Tasks.FindAsync(task.Id)
            ?? throw new InvalidOperationException("Nie znaleziono utworzonego zadania.");

        var comment = new Comment
        {
            Content = "Komentarz testowy do usunięcia.",
            TaskItemId = task.Id,
            TaskItem = taskEntity
        };
        db.Comments.Add(comment);
        await db.SaveChangesAsync();
        Console.WriteLine($"Create - projekt {project.Id}, zadanie {task.Id}, komentarz {comment.Id}.");

        var allTasks = await service.GetAllAsync();
        var todoTasks = await service.GetAllAsync(status: TaskStatus.Todo);
        var projectTasks = await service.GetAllAsync(projectId: project.Id);
        var byDueDate = await service.GetAllAsync(orderByDueDate: true);

        Console.WriteLine($"Read - wszystkie {allTasks.Count}, Todo {todoTasks.Count}, projekt {projectTasks.Count}.");
        Console.WriteLine("Terminy - " + string.Join(", ", byDueDate.Select(item => item.Id)));
        var untrackedTask = await db.Tasks.AsNoTracking().SingleAsync(item => item.Id == task.Id);
        Console.WriteLine($"AsNoTracking - stan odczytanego zadania {db.Entry(untrackedTask).State}.");

        var changed = await service.ChangeStatusAsync(task.Id, TaskStatus.Done);
        if (changed.Outcome != TaskServiceOutcome.Success)
            throw new InvalidOperationException(changed.Error);
        var saved = await service.GetByIdAsync(task.Id);
        Console.WriteLine($"Update - zapisany status {saved?.Status}.");

        var commentToDelete = await db.Comments.FindAsync(comment.Id);
        if (commentToDelete is null)
            throw new InvalidOperationException("Nie znaleziono utworzonego komentarza.");

        db.Comments.Remove(commentToDelete);
        await db.SaveChangesAsync();
        var commentExists = await db.Comments.AnyAsync(item => item.Id == comment.Id);
        Console.WriteLine($"Delete - komentarz istnieje {commentExists}.");

        if (!await service.DeleteAsync(task.Id))
            throw new InvalidOperationException("Nie udało się usunąć zadania demonstracyjnego.");
        db.Projects.Remove(project);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        Console.WriteLine("Gotowe - usunięto rekordy utworzone podczas demonstracji.");
    }
}
