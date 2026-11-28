using TaskFlow.Api.Dtos;
using TaskStatus = TaskFlow.Api.Domain.TaskStatus;

namespace TaskFlow.Api.Services;

public interface ITaskService
{
    Task<TaskResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<TaskResponse>> GetAllAsync(TaskStatus? status = null, int? projectId = null,
        bool orderByDueDate = false, CancellationToken cancellationToken = default);
    Task<TaskServiceResult> CreateAsync(CreateTaskRequest request, CancellationToken cancellationToken = default);
    Task<TaskServiceResult> UpdateAsync(int id, UpdateTaskRequest request, CancellationToken cancellationToken = default);
    Task<TaskServiceResult> ChangeStatusAsync(int id, TaskStatus status, CancellationToken cancellationToken = default);
    Task<TaskServiceResult> ReopenAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
