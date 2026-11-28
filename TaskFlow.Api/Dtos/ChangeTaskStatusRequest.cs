using TaskStatus = TaskFlow.Api.Domain.TaskStatus;

namespace TaskFlow.Api.Dtos;

public class ChangeTaskStatusRequest
{
    public required TaskStatus Status { get; set; }
}
