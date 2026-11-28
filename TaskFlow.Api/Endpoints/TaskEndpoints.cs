using TaskFlow.Api.Dtos;
using TaskFlow.Api.Services;
using TaskStatus = TaskFlow.Api.Domain.TaskStatus;

namespace TaskFlow.Api.Endpoints;

public static class TaskEndpoints
{
    public static void MapTaskEndpoints(this WebApplication app)
    {
        MapTaskGroup(app.MapGroup("/api/tasks"), "/api/tasks");
        MapTaskGroup(app.MapGroup("/tasks"), "/tasks");
    }

    private static void MapTaskGroup(RouteGroupBuilder tasks, string basePath)
    {
        tasks.MapGet("", async (TaskStatus? status, int? projectId, bool? orderByDueDate,
            ITaskService service, CancellationToken cancellationToken) =>
        {
            if (status is not null && !Enum.IsDefined(status.Value))
                return Results.BadRequest(new { error = "Nieprawidłowy filtr statusu." });
            if (projectId is <= 0)
                return Results.BadRequest(new { error = "Identyfikator projektu musi być dodatni." });

            return Results.Ok(await service.GetAllAsync(status, projectId,
                orderByDueDate.GetValueOrDefault(), cancellationToken));
        });

        tasks.MapGet("/{id:int}", async (int id, ITaskService service, CancellationToken cancellationToken) =>
        {
            var task = await service.GetByIdAsync(id, cancellationToken);
            return task is null ? Results.NotFound() : Results.Ok(task);
        });

        tasks.MapPost("", async (CreateTaskRequest request, ITaskService service, CancellationToken cancellationToken) =>
        {
            var result = await service.CreateAsync(request, cancellationToken);
            return result.Outcome == TaskServiceOutcome.Success
                ? Results.Created($"{basePath}/{result.Task!.Id}", result.Task)
                : ToHttpResult(result);
        });

        tasks.MapPut("/{id:int}", async (int id, UpdateTaskRequest request,
            ITaskService service, CancellationToken cancellationToken) =>
            ToHttpResult(await service.UpdateAsync(id, request, cancellationToken)));

        tasks.MapPatch("/{id:int}/status", async (int id, ChangeTaskStatusRequest request,
            ITaskService service, CancellationToken cancellationToken) =>
            ToHttpResult(await service.ChangeStatusAsync(id, request.Status, cancellationToken)));

        tasks.MapPost("/{id:int}/reopen", async (int id, ITaskService service, CancellationToken cancellationToken) =>
            ToHttpResult(await service.ReopenAsync(id, cancellationToken)));

        tasks.MapDelete("/{id:int}", async (int id, ITaskService service, CancellationToken cancellationToken) =>
            await service.DeleteAsync(id, cancellationToken) ? Results.NoContent() : Results.NotFound());
    }

    private static IResult ToHttpResult(TaskServiceResult result)
    {
        return result.Outcome switch
        {
            TaskServiceOutcome.Success => Results.Ok(result.Task),
            TaskServiceOutcome.NotFound => Results.NotFound(new { error = result.Error }),
            TaskServiceOutcome.Invalid => Results.BadRequest(new { error = result.Error }),
            TaskServiceOutcome.Conflict => Results.Conflict(new { error = result.Error }),
            _ => throw new InvalidOperationException("Nieznany wynik operacji.")
        };
    }
}
