using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json.Serialization;
using TaskFlow.Api.Data;
using TaskFlow.Api.Documentation;
using TaskFlow.Api.Dtos;
using TaskFlow.Api.Endpoints;
using TaskFlow.Api.Errors;
using TaskFlow.Api.Integrations.Calendar;
using TaskFlow.Api.Security;
using TaskFlow.Api.Services;
using TaskFlow.Api.Services.Priority;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddJsonConsole(options => options.IncludeScopes = true);
builder.Services.AddProblemDetails(options =>
    options.CustomizeProblemDetails = context =>
        context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier);
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = true);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("TaskFlow")));
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddSingleton<ITaskPriorityStrategy, DueDatePriorityStrategy>();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));
builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressMapClientErrors = true;
    options.InvalidModelStateResponseFactory = context =>
        ApiProblems.ForController(context.HttpContext, 400);
});
builder.Services.AddTaskFlowOpenApi();
builder.Services.AddCalendarIntegration(builder.Configuration);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.MapInboundClaims = false;
    options.IncludeErrorDetails = false;
    options.TokenValidationParameters.NameClaimType = "unique_name";
    options.TokenValidationParameters.RoleClaimType = "role";
    options.TokenValidationParameters.ClockSkew = TimeSpan.FromSeconds(30);
});
builder.Services.AddAuthorization(options =>
    options.AddPolicy(AuthPolicies.CanWriteTasks, policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "tasks.write")));

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();

    if (builder.Configuration.GetValue<bool>("DemoCrud"))
    {
        var service = scope.ServiceProvider.GetRequiredService<ITaskService>();
        await CrudDemo.RunAsync(db, service);
        return;
    }
}

app.UseMiddleware<RequestLoggingMiddleware>();
app.UseExceptionHandler();
app.UseStatusCodePages(context =>
    ApiProblems.Result(context.HttpContext, context.HttpContext.Response.StatusCode)
        .ExecuteAsync(context.HttpContext));
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "TaskFlow API"));
}

app.MapGet("/", () => new HealthResponse("TaskFlow", "ok"))
    .AllowAnonymous().ExcludeFromDescription();
app.MapGet("/api/health", () => new HealthResponse("TaskFlow", "ok"))
    .AllowAnonymous().WithTags("Stan aplikacji").WithSummary("Sprawdź działanie aplikacji")
    .WithDescription("Publiczny endpoint. Nie wymaga tokenu.").Produces<HealthResponse>();
app.MapGet("/api/me", (ClaimsPrincipal user) => new CurrentUserResponse(
    user.Identity?.Name, user.FindFirstValue("userId"),
    user.FindAll("role").Select(claim => claim.Value).ToArray(),
    user.FindAll("permission").Select(claim => claim.Value).ToArray()))
    .RequireAuthorization().WithTags("Użytkownik").WithSummary("Odczytaj swoją tożsamość")
    .WithDescription("Zwraca wybrane claims poprawnie zweryfikowanego JWT.")
    .Produces<CurrentUserResponse>().ProducesProblem(StatusCodes.Status401Unauthorized);

app.MapTaskEndpoints();
app.MapCalendarEndpoints();
app.MapErrorDemo();
app.MapControllers();

app.Run();

public partial class Program { }
