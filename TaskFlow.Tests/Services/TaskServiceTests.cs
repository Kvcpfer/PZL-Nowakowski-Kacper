using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Domain;
using TaskFlow.Api.Dtos;
using TaskFlow.Api.Services;
using TaskFlow.Tests.Support;
using TaskStatus = TaskFlow.Api.Domain.TaskStatus;

namespace TaskFlow.Tests.Services;

[Trait("Category", "Service")]
public class TaskServiceTests
{
    [Fact]
    public async Task CreateTask_ValidData_PersistsTrimmedTitle()
    {
        using var db = new TestDatabase();
        var request = new CreateTaskRequest { Title = "  Nowe zadanie  ", ProjectId = 1 };

        var result = await db.Service.CreateAsync(request);

        Assert.Equal(TaskServiceOutcome.Success, result.Outcome);
        Assert.NotNull(result.Task);
        db.Context.ChangeTracker.Clear();
        var saved = await db.Context.Tasks.SingleAsync(task => task.Id == result.Task.Id);
        Assert.Equal("Nowe zadanie", saved.Title);
        Assert.Equal(TaskStatus.Todo, saved.Status);
        Assert.Equal(1, saved.ProjectId);
    }

    [Theory]
    [InlineData(0, TaskServiceOutcome.Invalid)]
    [InlineData(1, TaskServiceOutcome.Success)]
    [InlineData(120, TaskServiceOutcome.Success)]
    [InlineData(121, TaskServiceOutcome.Invalid)]
    public async Task CreateTask_TitleLength_RespectsBoundary(int length, TaskServiceOutcome expected)
    {
        using var db = new TestDatabase();
        var request = new CreateTaskRequest { Title = new string('a', length), ProjectId = 1 };

        var result = await db.Service.CreateAsync(request);

        Assert.Equal(expected, result.Outcome);
        Assert.Equal(expected == TaskServiceOutcome.Success ? 3 : 2, await db.Context.Tasks.CountAsync());
        if (expected == TaskServiceOutcome.Invalid)
            Assert.Equal("INVALID_TASK_DATA", result.ErrorCode);
    }

    [Fact]
    public async Task CreateTask_MissingProject_DoesNotSaveTask()
    {
        using var db = new TestDatabase();
        var request = new CreateTaskRequest { Title = "Test", ProjectId = 999 };

        var result = await db.Service.CreateAsync(request);

        Assert.Equal(TaskServiceOutcome.NotFound, result.Outcome);
        Assert.Equal("PROJECT_NOT_FOUND", result.ErrorCode);
        Assert.Equal(2, await db.Context.Tasks.CountAsync());
    }

    [Theory]
    [InlineData(1000, TaskServiceOutcome.Success)]
    [InlineData(1001, TaskServiceOutcome.Invalid)]
    public async Task TaskDetails_DescriptionLength_AppliesToCreateAndUpdate(int length, TaskServiceOutcome expected)
    {
        using var db = new TestDatabase();
        var description = new string('a', length);
        var before = await db.Service.GetByIdAsync(1);

        var created = await db.Service.CreateAsync(new CreateTaskRequest
        {
            Title = "Test",
            Description = description,
            ProjectId = 1
        });
        var updated = await db.Service.UpdateAsync(1, new UpdateTaskRequest
        {
            Title = "Zmiana",
            Description = description,
            Status = TaskStatus.Todo,
            ProjectId = 1
        });

        Assert.Equal(expected, created.Outcome);
        Assert.Equal(expected, updated.Outcome);
        db.Context.ChangeTracker.Clear();
        if (expected == TaskServiceOutcome.Invalid)
        {
            Assert.Equal("INVALID_TASK_DATA", created.ErrorCode);
            Assert.Equal("INVALID_TASK_DATA", updated.ErrorCode);
            Assert.Equal(before, await db.Service.GetByIdAsync(1));
            Assert.Equal(2, await db.Context.Tasks.CountAsync());
        }
        else
            Assert.Equal(description, (await db.Context.Tasks.SingleAsync(task => task.Id == 1)).Description);
    }

    [Fact]
    public async Task CreateTask_ArchivedProject_ReturnsConflict()
    {
        using var db = new TestDatabase();
        db.Context.Projects.Add(new Project { Id = 3, Name = "Archiwum", IsArchived = true });
        await db.Context.SaveChangesAsync();

        var result = await db.Service.CreateAsync(new CreateTaskRequest { Title = "Test", ProjectId = 3 });

        Assert.Equal(TaskServiceOutcome.Conflict, result.Outcome);
        Assert.Equal("PROJECT_ARCHIVED", result.ErrorCode);
        Assert.Equal(2, await db.Context.Tasks.CountAsync());
    }

    [Fact]
    public async Task ChangeStatus_TodoToDone_PersistsStatus()
    {
        using var db = new TestDatabase();

        var result = await db.Service.ChangeStatusAsync(1, TaskStatus.Done);

        Assert.Equal(TaskServiceOutcome.Success, result.Outcome);
        db.Context.ChangeTracker.Clear();
        Assert.Equal(TaskStatus.Done, (await db.Context.Tasks.SingleAsync(task => task.Id == 1)).Status);
    }

    [Theory]
    [InlineData(TaskStatus.Todo)]
    [InlineData(TaskStatus.InProgress)]
    public async Task ChangeStatus_FromDone_ReturnsConflictWithoutChange(TaskStatus next)
    {
        using var db = new TestDatabase();
        await db.Service.ChangeStatusAsync(1, TaskStatus.Done);

        var result = await db.Service.ChangeStatusAsync(1, next);

        Assert.Equal(TaskServiceOutcome.Conflict, result.Outcome);
        Assert.Equal("TASK_ALREADY_COMPLETED", result.ErrorCode);
        db.Context.ChangeTracker.Clear();
        Assert.Equal(TaskStatus.Done, (await db.Context.Tasks.SingleAsync(task => task.Id == 1)).Status);
    }

    [Fact]
    public async Task UpdateTask_FromDone_DoesNotChangeTitleOrStatus()
    {
        using var db = new TestDatabase();
        await db.Service.ChangeStatusAsync(1, TaskStatus.Done);
        var before = await db.Service.GetByIdAsync(1);
        var request = new UpdateTaskRequest { Title = "Nie zapisywać", Status = TaskStatus.Todo, ProjectId = 1 };

        var result = await db.Service.UpdateAsync(1, request);

        Assert.Equal("TASK_ALREADY_COMPLETED", result.ErrorCode);
        Assert.Equal(before, await db.Service.GetByIdAsync(1));
    }

    [Fact]
    public async Task Reopen_DoneTask_PersistsTodo()
    {
        using var db = new TestDatabase();
        await db.Service.ChangeStatusAsync(1, TaskStatus.Done);

        var result = await db.Service.ReopenAsync(1);

        Assert.Equal(TaskServiceOutcome.Success, result.Outcome);
        var reopened = await db.Service.GetByIdAsync(1);
        Assert.NotNull(reopened);
        Assert.Equal(TaskStatus.Todo, reopened.Status);
    }

    [Fact]
    public async Task DeleteTask_RemovesItsComments()
    {
        using var db = new TestDatabase();

        var result = await db.Service.DeleteAsync(1);

        Assert.True(result);
        Assert.False(await db.Context.Tasks.AnyAsync(task => task.Id == 1));
        Assert.Empty(await db.Context.Comments.ToListAsync());
        Assert.True(await db.Context.Projects.AnyAsync(project => project.Id == 1));
    }
}
