using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using TaskFlow.Api.Data;
using TaskFlow.Api.Services;
using TaskFlow.Api.Services.Priority;

namespace TaskFlow.Tests.Support;

public sealed class TestDatabase : IDisposable
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:;Foreign Keys=True");
    public AppDbContext Context { get; }
    public TaskService Service { get; }

    public TestDatabase()
    {
        _connection.Open();
        Context = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options);
        Context.Database.Migrate();
        Service = new TaskService(Context, new DueDatePriorityStrategy(), NullLogger<TaskService>.Instance);
    }

    public void Dispose()
    {
        Context.Dispose();
        _connection.Dispose();
    }
}
