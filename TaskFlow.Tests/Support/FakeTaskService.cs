using TaskFlow.Api.Dtos;
using TaskFlow.Api.Services;
using TaskStatus = TaskFlow.Api.Domain.TaskStatus;

namespace TaskFlow.Tests.Support;

public class FakeTaskService : ITaskService
{
    public TaskResponse? StoredTask { get; set; }

    public Task<TaskResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(StoredTask?.Id == id ? StoredTask : null);
    }

    public Task<List<TaskResponse>> GetAllAsync(TaskStatus? status = null, int? projectId = null,
        bool orderByDueDate = false, CancellationToken cancellationToken = default) => throw new NotSupportedException();
    public Task<TaskServiceResult> CreateAsync(CreateTaskRequest request, CancellationToken cancellationToken = default)
        => throw new NotSupportedException();
    public Task<TaskServiceResult> UpdateAsync(int id, UpdateTaskRequest request, CancellationToken cancellationToken = default)
        => throw new NotSupportedException();
    public Task<TaskServiceResult> ChangeStatusAsync(int id, TaskStatus status, CancellationToken cancellationToken = default)
        => throw new NotSupportedException();
    public Task<TaskServiceResult> ReopenAsync(int id, CancellationToken cancellationToken = default)
        => throw new NotSupportedException();
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default) => throw new NotSupportedException();
}
