using TaskStatus = TaskFlow.Api.Domain.TaskStatus;

namespace TaskFlow.Api.Dtos;

public class UpdateTaskRequest
{
    public required string Title { get; set; }
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public required TaskStatus Status { get; set; }
    public required int ProjectId { get; set; }
}
