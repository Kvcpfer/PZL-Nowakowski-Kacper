using TaskFlow.Api.Domain;
using TaskStatus = TaskFlow.Api.Domain.TaskStatus;

namespace TaskFlow.Api.Services.Priority;

public class DueDatePriorityStrategy : ITaskPriorityStrategy
{
    public TaskPriority Calculate(TaskItem task, DateTime utcNow)
    {
        if (task.Status == TaskStatus.Done || task.DueDate is null)
            return TaskPriority.Low;

        if (task.DueDate <= utcNow.AddDays(1))
            return TaskPriority.High;

        if (task.DueDate <= utcNow.AddDays(3))
            return TaskPriority.Normal;

        return TaskPriority.Low;
    }
}
