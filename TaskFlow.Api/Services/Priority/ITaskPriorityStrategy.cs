using TaskFlow.Api.Domain;

namespace TaskFlow.Api.Services.Priority;

public interface ITaskPriorityStrategy
{
    TaskPriority Calculate(TaskItem task, DateTime utcNow);
}
