namespace TaskFlow.Api.Endpoints;

public static class DiagnosticEndpoints
{
    public static void MapErrorDemo(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment() || !app.Configuration.GetValue<bool>("ErrorDemo"))
            return;

        app.MapGet("/api/diagnostics/error", ThrowTestException)
            .RequireAuthorization(policy => policy.RequireRole("Admin"))
            .WithTags("Diagnostyka").WithSummary("Sprawdź obsługę wyjątku")
            .WithDescription("Kontrolowany wyjątek. Tylko Development z ErrorDemo=true i rola Admin.")
            .ProducesProblem(500).ProducesProblem(401).ProducesProblem(403);
    }

    private static IResult ThrowTestException()
    {
        throw new InvalidOperationException("Kontrolowany wyjątek do sprawdzenia handlera.");
    }
}
