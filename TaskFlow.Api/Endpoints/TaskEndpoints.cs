using TaskFlow.Api.Dtos;
using TaskFlow.Api.Services;
using TaskFlow.Api.Security;
using TaskStatus = TaskFlow.Api.Domain.TaskStatus;

namespace TaskFlow.Api.Endpoints;

public static class TaskEndpoints
{
    public static void MapTaskEndpoints(this WebApplication app)
    {
        MapTaskGroup(app.MapGroup("/api/tasks"), "/api/tasks");
        MapTaskGroup(app.MapGroup("/tasks").ExcludeFromDescription(), "/tasks");
    }

    private static void MapTaskGroup(RouteGroupBuilder tasks, string basePath)
    {
        tasks.RequireAuthorization().WithTags("Zadania");
        tasks.MapGet("", async (TaskStatus? status, int? projectId, bool? orderByDueDate,
            ITaskService service, CancellationToken cancellationToken) =>
        {
            if (status is not null && !Enum.IsDefined(status.Value))
                return Results.BadRequest(new { error = "Nieprawidłowy filtr statusu." });
            if (projectId is <= 0)
                return Results.BadRequest(new { error = "Identyfikator projektu musi być dodatni." });

            return Results.Ok(await service.GetAllAsync(status, projectId,
                orderByDueDate.GetValueOrDefault(), cancellationToken));
        }).WithSummary("Pobierz listę zadań")
            .WithDescription("Wymaga JWT. Opcjonalne filtry status i projectId oraz sortowanie orderByDueDate.")
            .Produces<List<TaskResponse>>().Produces(400).Produces(401);

        tasks.MapGet("/{id:int}", async (int id, ITaskService service, CancellationToken cancellationToken) =>
        {
            var task = await service.GetByIdAsync(id, cancellationToken);
            return task is null ? Results.NotFound() : Results.Ok(task);
        }).WithSummary("Pobierz zadanie po ID")
            .WithDescription("Wymaga JWT. Nieistniejący identyfikator daje 404.")
            .Produces<TaskResponse>().Produces(404).Produces(401);

        tasks.MapPost("", async (CreateTaskRequest request, ITaskService service, CancellationToken cancellationToken) =>
        {
            var result = await service.CreateAsync(request, cancellationToken);
            return result.Outcome == TaskServiceOutcome.Success
                ? Results.Created($"{basePath}/{result.Task!.Id}", result.Task)
                : ToHttpResult(result);
        }).WithSummary("Utwórz zadanie")
            .WithDescription("Wymaga JWT i CreateTaskRequest. Zwraca DTO, status 201 i nagłówek Location.")
            .Produces<TaskResponse>(201).Produces(400).Produces(404).Produces(409).Produces(401);

        tasks.MapPut("/{id:int}", async (int id, UpdateTaskRequest request,
            ITaskService service, CancellationToken cancellationToken) =>
            ToHttpResult(await service.UpdateAsync(id, request, cancellationToken)))
            .RequireAuthorization(AuthPolicies.CanWriteTasks).WithSummary("Zastąp dane zadania")
            .WithDescription("Wymaga claim permission=tasks.write. PUT zastępuje pola edytowalne i zachowuje regułę Done.")
            .Produces<TaskResponse>().Produces(400).Produces(404).Produces(409).Produces(401).Produces(403);

        tasks.MapPatch("/{id:int}/status", async (int id, ChangeTaskStatusRequest request,
            ITaskService service, CancellationToken cancellationToken) =>
            ToHttpResult(await service.ChangeStatusAsync(id, request.Status, cancellationToken)))
            .RequireAuthorization(AuthPolicies.CanWriteTasks).WithSummary("Zmień status zadania")
            .WithDescription("Wymaga claim permission=tasks.write. Cofnięcie Done wymaga osobnego otwarcia.")
            .Produces<TaskResponse>().Produces(400).Produces(404).Produces(409).Produces(401).Produces(403);

        tasks.MapPost("/{id:int}/reopen", async (int id, ITaskService service, CancellationToken cancellationToken) =>
            ToHttpResult(await service.ReopenAsync(id, cancellationToken)))
            .RequireAuthorization(AuthPolicies.CanWriteTasks).WithSummary("Otwórz ponownie zakończone zadanie")
            .WithDescription("Wymaga claim permission=tasks.write. Ustawia Todo tylko dla zakończonego zadania.")
            .Produces<TaskResponse>().Produces(404).Produces(409).Produces(401).Produces(403);

        tasks.MapDelete("/{id:int}", async (int id, ITaskService service, CancellationToken cancellationToken) =>
            await service.DeleteAsync(id, cancellationToken) ? Results.NoContent() : Results.NotFound())
            .RequireAuthorization(policy => policy.RequireRole("Manager", "Admin"))
            .WithSummary("Usuń zadanie")
            .WithDescription("Wymaga roli Manager lub Admin. Usuwa też komentarze zadania.")
            .Produces(204).Produces(404).Produces(401).Produces(403);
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
