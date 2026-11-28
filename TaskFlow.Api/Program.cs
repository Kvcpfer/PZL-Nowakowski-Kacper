using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using TaskFlow.Api.Data;
using TaskFlow.Api.Endpoints;
using TaskFlow.Api.Services;
using TaskFlow.Api.Services.Priority;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("TaskFlow")));
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddSingleton<ITaskPriorityStrategy, DueDatePriorityStrategy>();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));
builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));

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

app.MapGet("/", () => new
{
    application = "TaskFlow",
    status = "ok"
});

app.MapTaskEndpoints();
app.MapControllers();

app.Run();
