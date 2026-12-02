using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Data;
using TaskFlow.Api.Domain;
using TaskFlow.Api.Dtos;
using TaskFlow.Api.Services.Priority;
using TaskStatus = TaskFlow.Api.Domain.TaskStatus;

namespace TaskFlow.Api.Services;

public partial class TaskService : ITaskService
{
    private readonly AppDbContext _context;
    private readonly ITaskPriorityStrategy _priorityStrategy;
    private readonly ILogger<TaskService> _logger;

    public TaskService(AppDbContext context, ITaskPriorityStrategy priorityStrategy, ILogger<TaskService> logger)
    {
        _context = context;
        _priorityStrategy = priorityStrategy;
        _logger = logger;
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
        var error = TaskRequestValidator.ValidateDetails(request.Title, request.Description, request.ProjectId);
        if (error is not null)
            return new(TaskServiceOutcome.Invalid, Error: error, ErrorCode: "INVALID_TASK_DATA");

        var project = await _context.Projects.FindAsync([request.ProjectId], cancellationToken);
        if (project is null)
            return new(TaskServiceOutcome.NotFound, Error: "Nie znaleziono projektu.", ErrorCode: "PROJECT_NOT_FOUND");
        if (project.IsArchived)
            return new(TaskServiceOutcome.Conflict, Error: "Nie można dodać zadania do archiwalnego projektu.", ErrorCode: "PROJECT_ARCHIVED");

        var task = new TaskItem
        {
            Title = request.Title.Trim(),
            Description = request.Description,
            DueDate = request.DueDate is DateTime dueDate ? AsUtc(dueDate) : null,
            ProjectId = project.Id,
            Project = project
        };
        _context.Tasks.Add(task);
        await _context.SaveChangesAsync(cancellationToken);
        LogTaskCreated(task.Id, task.ProjectId);
        return new(TaskServiceOutcome.Success, ToResponse(task));
    }

    public async Task<TaskServiceResult> UpdateAsync(int id, UpdateTaskRequest request, CancellationToken cancellationToken = default)
    {
        var error = TaskRequestValidator.ValidateDetails(request.Title, request.Description, request.ProjectId);
        if (error is not null)
            return new(TaskServiceOutcome.Invalid, Error: error, ErrorCode: "INVALID_TASK_DATA");
        if (!Enum.IsDefined(request.Status))
            return new(TaskServiceOutcome.Invalid, Error: "Nieprawidłowy status zadania.", ErrorCode: "INVALID_TASK_STATUS");

        var task = await _context.Tasks.FindAsync([id], cancellationToken);
        if (task is null)
            return new(TaskServiceOutcome.NotFound, Error: "Nie znaleziono zadania.", ErrorCode: "TASK_NOT_FOUND");
        if (RequiresReopening(task, request.Status))
            return CompletedTaskConflict(id);

        var project = await _context.Projects.FindAsync([request.ProjectId], cancellationToken);
        if (project is null)
            return new(TaskServiceOutcome.NotFound, Error: "Nie znaleziono projektu.", ErrorCode: "PROJECT_NOT_FOUND");
        if (project.IsArchived)
            return new(TaskServiceOutcome.Conflict, Error: "Nie można zapisać zadania w archiwalnym projekcie.", ErrorCode: "PROJECT_ARCHIVED");

        var previousStatus = task.Status;
        task.Title = request.Title.Trim();
        task.Description = request.Description;
        task.DueDate = request.DueDate is DateTime dueDate ? AsUtc(dueDate) : null;
        task.Status = request.Status;
        task.ProjectId = project.Id;
        task.Project = project;
        await _context.SaveChangesAsync(cancellationToken);
        LogStatusChange(task, previousStatus);
        return new(TaskServiceOutcome.Success, ToResponse(task));
    }

    public async Task<TaskServiceResult> ChangeStatusAsync(int id, TaskStatus status, CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(status))
            return new(TaskServiceOutcome.Invalid, Error: "Nieprawidłowy status zadania.", ErrorCode: "INVALID_TASK_STATUS");

        var task = await _context.Tasks.FindAsync([id], cancellationToken);
        if (task is null)
            return new(TaskServiceOutcome.NotFound, Error: "Nie znaleziono zadania.", ErrorCode: "TASK_NOT_FOUND");
        if (RequiresReopening(task, status))
            return CompletedTaskConflict(id);

        var previousStatus = task.Status;
        task.Status = status;
        await _context.SaveChangesAsync(cancellationToken);
        LogStatusChange(task, previousStatus);
        return new(TaskServiceOutcome.Success, ToResponse(task));
    }

    public async Task<TaskServiceResult> ReopenAsync(int id, CancellationToken cancellationToken = default)
    {
        var task = await _context.Tasks.FindAsync([id], cancellationToken);
        if (task is null)
            return new(TaskServiceOutcome.NotFound, Error: "Nie znaleziono zadania.", ErrorCode: "TASK_NOT_FOUND");
        if (task.Status != TaskStatus.Done)
            return new(TaskServiceOutcome.Conflict, Error: "Ponownie otworzyć można tylko zakończone zadanie.", ErrorCode: "TASK_NOT_COMPLETED");

        var previousStatus = task.Status;
        task.Status = TaskStatus.Todo;
        await _context.SaveChangesAsync(cancellationToken);
        LogStatusChange(task, previousStatus);
        return new(TaskServiceOutcome.Success, ToResponse(task));
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var task = await _context.Tasks.FindAsync([id], cancellationToken);
        if (task is null)
            return false;

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync(cancellationToken);
        LogTaskDeleted(id);
        return true;
    }

    private TaskServiceResult CompletedTaskConflict(int id)
    {
        LogCompletedTaskRejected(id, "TASK_ALREADY_COMPLETED");
        return new(TaskServiceOutcome.Conflict,
            Error: "Użyj osobnej operacji ponownego otwarcia zadania.", ErrorCode: "TASK_ALREADY_COMPLETED");
    }

    private void LogStatusChange(TaskItem task, TaskStatus previousStatus)
    {
        if (task.Status != previousStatus)
            LogTaskStatusChanged(task.Id, previousStatus, task.Status);
    }

    private TaskResponse ToResponse(TaskItem task)
    {
        return new TaskResponse(task.Id, task.Title, task.Description, task.Status,
            AsUtc(task.CreatedAt), task.DueDate is DateTime dueDate ? AsUtc(dueDate) : null,
            task.ProjectId, _priorityStrategy.Calculate(task, DateTime.UtcNow));
    }

    private static bool RequiresReopening(TaskItem task, TaskStatus status)
    {
        return task.Status == TaskStatus.Done && status != TaskStatus.Done;
    }

    private static DateTime AsUtc(DateTime value)
    {
        return value.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(value, DateTimeKind.Utc)
            : value.ToUniversalTime();
    }

    [LoggerMessage(5, LogLevel.Information, "Utworzono zadanie {TaskId} w projekcie {ProjectId}")]
    private partial void LogTaskCreated(int taskId, int projectId);

    [LoggerMessage(6, LogLevel.Information, "Usunięto zadanie {TaskId}")]
    private partial void LogTaskDeleted(int taskId);

    [LoggerMessage(7, LogLevel.Warning, "Odrzucono zmianę zakończonego zadania {TaskId}, kod {ErrorCode}")]
    private partial void LogCompletedTaskRejected(int taskId, string errorCode);

    [LoggerMessage(8, LogLevel.Information, "Zmieniono status zadania {TaskId} z {PreviousStatus} na {Status}")]
    private partial void LogTaskStatusChanged(int taskId, TaskStatus previousStatus, TaskStatus status);
}
