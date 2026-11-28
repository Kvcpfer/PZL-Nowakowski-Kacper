using TaskFlow.Api.Dtos;
using TaskFlow.Api.Services;

namespace TaskFlow.Api.Endpoints;

public static class TaskEndpoints
{
    public static void MapTaskEndpoints(this WebApplication app)
    {
        var tasks = app.MapGroup("/tasks");

        tasks.MapGet("", async (ITaskService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.GetAllAsync(cancellationToken: cancellationToken)));

        tasks.MapGet("/{id:int}", async (int id, ITaskService service, CancellationToken cancellationToken) =>
        {
            var task = await service.GetByIdAsync(id, cancellationToken);
            return task is null ? Results.NotFound() : Results.Ok(task);
        });

        tasks.MapPost("", async (CreateTaskRequest request, ITaskService service, CancellationToken cancellationToken) =>
        {
            var result = await service.CreateAsync(request, cancellationToken);
            return result.Outcome == TaskServiceOutcome.Success
                ? Results.Created($"/tasks/{result.Task!.Id}", result.Task)
                : ToHttpResult(result);
        });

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
