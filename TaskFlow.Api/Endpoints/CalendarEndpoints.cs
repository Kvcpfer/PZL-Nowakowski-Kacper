using TaskFlow.Api.Dtos;
using TaskFlow.Api.Errors;
using TaskFlow.Api.Services;

namespace TaskFlow.Api.Endpoints;

public static class CalendarEndpoints
{
    public static void MapCalendarEndpoints(this WebApplication app)
    {
        app.MapGet("/api/tasks/{id:int}/deadline-info", async (int id, CalendarService service,
            HttpContext context, CancellationToken cancellationToken) =>
        {
            var result = await service.CheckDeadlineAsync(id, cancellationToken);
            if (result is null)
                return ApiProblems.Result(context, 404, "TASK_NOT_FOUND", "Nie znaleziono zadania.");
            return Results.Ok(result);
        }).RequireAuthorization().WithTags("Kalendarz").WithSummary("Sprawdź święto w terminie zadania")
            .WithDescription("Opcjonalny odczyt kalendarza. Nie zmienia zadania. Brak terminu daje NoDueDate bez HTTP.")
            .Produces<DeadlineInfoResponse>().ProducesProblem(401).ProducesProblem(404)
            .ProducesProblem(502).ProducesProblem(503).ProducesProblem(504).ProducesProblem(500);
    }
}
