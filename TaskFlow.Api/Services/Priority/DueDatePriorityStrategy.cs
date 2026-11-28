using TaskFlow.Api.Domain;
using TaskStatus = TaskFlow.Api.Domain.TaskStatus;

namespace TaskFlow.Api.Services.Priority;

public class DueDatePriorityStrategy : ITas…212 tokens truncated…tyFrameworkCore;
using TaskFlow.Api.Data;
using TaskFlow.Api.Domain;
using TaskFlow.Api.Dtos;
using TaskFlow.Api.Services.Priority;
using TaskStatus = TaskFlow.Api.Domain.TaskStatus;

namespace TaskFlow.Api.Services;

public class TaskService : ITaskService
{
    private readonly AppDbContext _context;
    private readonly ITaskPriorityStrategy _priorityStrategy;

    public TaskService(AppDbContext context, ITaskPriorityStrategy priorityStrategy)
    {
        _context = context;
        _priorityStrategy = priorityStrategy;
    }

    public async Task<TaskResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var task = await _context.Tasks.AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        return task is null ? null : ToResponse(task);
    }

    public async Task<List<TaskResponse>> GetAllAsync(TaskStatus? status = null, int? projectId = null,
        bool orderByDueDate = false, CancellationToken cancellationToken = default)
    {
        var query = _context.Tasks.AsNoTracking();
        if (status is not null)
            query = query.Where(task => task.Status == status);
        if (projectId is not null)
            query = query.Where(task => task.ProjectId == projectId);

        query = orderByDueDate
            ? query.OrderBy(task => task.DueDate == null).ThenBy(task => task.DueDate).ThenBy(task => task.Id)
            : query.OrderBy(task => task.Id);

        var tasks = await query.ToListAsync(cancellationToken);
        return tasks.Select(ToResponse).ToList();
    }

    public async Task<TaskServiceResult> CreateAsync(CreateTaskRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Title) || request.Title.Trim().Length > 120)
            return new(TaskServiceOutcome.Invalid, Error: "Tytuł musi mieć od 1 do 120 znaków.");
        if (request.Description?.Length > 1000)
            return new(TaskServiceOutcome.Invalid, Error: "Opis może mieć najwyżej 1000 znaków.");

        var project = await _context.Projects.FindAsync([request.ProjectId], cancellationToken);
        if (project is null)
            return new(TaskServiceOutcome.NotFound, Error: "Nie znaleziono projektu.");
        if (project.IsArchived)
            return new(TaskServiceOutcome.Conflict, Error: "Nie można dodać zadania do archiwalnego projektu.");

        var task = new TaskItem
        {
            Title = request.Title.Trim(),
            Description = request.Description,
            DueDate = request.DueDate,
            ProjectId = project.Id,
            Project = project
        };
        _context.Tasks.Add(task);
        await _context.SaveChangesAsync(cancellationToken);
        return new(TaskServiceOutcome.Success, ToResponse(task));
    }

    public async Task<TaskServiceResult> ChangeStatusAsync(int id, TaskStatus status, CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(status))
            return new(TaskServiceOutcome.Invalid, Error: "Nieprawidłowy status zadania.");

        var task = await _context.Tasks.FindAsync([id], cancellationToken);
        if (task is null)
            return new(TaskServiceOutcome.NotFound, Error: "Nie znaleziono zadania.");
        if (task.Status == TaskStatus.Done && status != TaskStatus.Done)
            return new(TaskServiceOutcome.Conflict, Error: "Użyj osobnej operacji ponownego otwarcia zadania.");

        task.Status = status;
        await _context.SaveChangesAsync(cancellationToken);
        return new(TaskServiceOutcome.Success, ToResponse(task));
    }

    public async Task<TaskServiceResult> ReopenAsync(int id, CancellationToken cancellationToken = default)
    {
        var task = await _context.Tasks.FindAsync([id], cancellationToken);
        if (task is null)
            return new(TaskServiceOutcome.NotFound, Error: "Nie znaleziono zadania.");
        if (task.Status != TaskStatus.Done)
            return new(TaskServiceOutcome.Conflict, Error: "Ponownie otworzyć można tylko zakończone zadanie.");

        task.Status = TaskStatus.Todo;
        await _context.SaveChangesAsync(cancellationToken);
        return new(TaskServiceOutcome.Success, ToResponse(task));
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var task = await _context.Tasks.FindAsync([id], cancellationToken);
        if (task is null)
            return false;

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private TaskResponse ToResponse(TaskItem task)
    {
        return new TaskResponse(task.Id, task.Title, task.Description, task.Status,
            task.CreatedAt, task.DueDate, task.ProjectId, _priorityStrategy.Calculate(task, DateTime.UtcNow));
    }
}
