using TaskFlow.Api.Dtos;
using TaskFlow.Api.Errors;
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
        tasks.RequireAuthorization().WithTags("Zadania").ProducesProblem(500);
        tasks.MapGet("", async (TaskStatus? status, int? projectId, bool? orderByDueDate,
            ITaskService service, HttpContext context, CancellationToken cancellationToken) =>
        {
            if (status is not null && !Enum.IsDefined(status.Value))
                return ApiProblems.Result(context, 400, "INVALID_TASK_STATUS", "Nieprawidłowy filtr statusu.");
            if (projectId is <= 0)
                return ApiProblems.Result(context, 400, "INVALID_PROJECT_ID", "Identyfikator projektu musi być dodatni.");

            return Results.Ok(await service.GetAllAsync(status, projectId,
                orderByDueDate.GetValueOrDefault(), cancellationToken));
        }).WithSummary("Pobierz listę zadań")
            .WithDescription("Wymaga JWT. Opcjonalne filtry status i projectId oraz sortowanie orderByDueDate.")
            .Produces<List<TaskResponse>>().ProducesProblem(400).ProducesProblem(401);

        tasks.MapGet("/{id:int}", async (int id, ITaskService service, HttpContext context, CancellationToken cancellationToken) =>
        {
            var task = await service.GetByIdAsync(id, cancellationToken);
            if (task is null)
                return ApiProblems.Result(context, 404, "TASK_NOT_FOUND", "Nie znaleziono zadania.");
            return Results.Ok(task);
        }).WithSummary("Pobierz zadanie po ID")
            .WithDescription("Wymaga JWT. Nieistniejący identyfikator daje 404.")
            .Produces<TaskResponse>().ProducesProblem(404).ProducesProblem(401);

        tasks.MapPost("", async (CreateTaskRequest request, ITaskService service, HttpContext context, CancellationToken cancellationToken) =>
        {
            var result = await service.CreateAsync(request, cancellationToken);
            if (result.Outcome != TaskServiceOutcome.Success)
                return ToHttpResult(result, context);

            var task = result.Task ?? throw new InvalidOperationException("Brak zadania w wyniku utworzenia.");
            return Results.Created($"{basePath}/{task.Id}", task);
        }).WithSummary("Utwórz zadanie")
            .WithDescription("Wymaga JWT i CreateTaskRequest. Zwraca DTO, status 201 i nagłówek Location.")
            .Produces<TaskResponse>(201).ProducesProblem(400).ProducesProblem(404).ProducesProblem(409).ProducesProblem(401);

        tasks.MapPut("/{id:int}", async (int id, UpdateTaskRequest request,
            ITaskService service, HttpContext context, CancellationToken cancellationToken) =>
            ToHttpResult(await service.UpdateAsync(id, request, cancellationToken), context))
            .RequireAuthorization(AuthPolicies.CanWriteTasks).WithSummary("Zastąp dane zadania")
            .WithDescription("Wymaga claim permission=tasks.write. PUT zastępuje pola edytowalne i zachowuje regułę Done.")
            .Produces<TaskResponse>().ProducesProblem(400).ProducesProblem(404).ProducesProblem(409)
            .ProducesProblem(401).ProducesProblem(403);

        tasks.MapPatch("/{id:int}/status", async (int id, ChangeTaskStatusRequest request,
            ITaskService service, HttpContext context, CancellationToken cancellationToken) =>
            ToHttpResult(await service.ChangeStatusAsync(id, request.Status, cancellationToken), context))
            .RequireAuthorization(AuthPolicies.CanWriteTasks).WithSummary("Zmień status zadania")
            .WithDescription("Wymaga claim permission=tasks.write. Cofnięcie Done wymaga osobnego otwarcia.")
            .Produces<TaskResponse>().ProducesProblem(400).ProducesProblem(404).ProducesProblem(409)
            .ProducesProblem(401).ProducesProblem(403);

        tasks.MapPost("/{id:int}/reopen", async (int id, ITaskService service, HttpContext context, CancellationToken cancellationToken) =>
            ToHttpResult(await service.ReopenAsync(id, cancellationToken), context))
            .RequireAuthorization(AuthPolicies.CanWriteTasks).WithSummary("Otwórz ponownie zakończone zadanie")
            .WithDescription("Wymaga claim permission=tasks.write. Ustawia Todo tylko dla zakończonego zadania.")
            .Produces<TaskResponse>().ProducesProblem(404).ProducesProblem(409)
            .ProducesProblem(401).ProducesProblem(403);

        tasks.MapDelete("/{id:int}", async (int id, ITaskService service,
            HttpContext context, CancellationToken cancellationToken) =>
        {
            if (!await service.DeleteAsync(id, cancellationToken))
                return ApiProblems.Result(context, 404, "TASK_NOT_FOUND", "Nie znaleziono zadania.");
            return Results.NoContent();
        })
            .RequireAuthorization(policy => policy.RequireRole("Manager", "Admin"))
            .WithSummary("Usuń zadanie")
            .WithDescription("Wymaga roli Manager lub Admin. Usuwa też komentarze zadania.")
            .Produces(204).ProducesProblem(404).ProducesProblem(401).ProducesProblem(403);
    }

    private static IResult ToHttpResult(TaskServiceResult result, HttpContext context)
    {
        return result.Outcome switch
        {
            TaskServiceOutcome.Success => Results.Ok(result.Task),
            TaskServiceOutcome.NotFound => ApiProblems.Result(context, 404, result.ErrorCode, result.Error),
            TaskServiceOutcome.Invalid => ApiProblems.Result(context, 400, result.ErrorCode, result.Error),
            TaskServiceOutcome.Conflict => ApiProblems.Result(context, 409, result.ErrorCode, result.Error),
            _ => throw new InvalidOperationException("Nieznany wynik operacji.")
        };
    }
}
