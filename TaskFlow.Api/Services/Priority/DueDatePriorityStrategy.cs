using TaskFlow.Api.Domain;
using TaskStatus = TaskFlow.Api.Domain.TaskStatus;

namespace TaskFlow.Api.Services.Priority;

public class DueDatePriorityStrategy : ITaskPriorityStrategy
{
    private const int HighPriorityWindowDays = 1;
    private const int NormalPriorityWindowDays = 3;

    public TaskPriority Calculate(TaskItem task, DateTime utcNow)
    {
        if (task.Status == TaskStatus.Done || task.DueDate is null)
            return TaskPriority.Low;

        if (task.DueDate <= utcNow.AddDays(HighPriorityWindowDays))
            return TaskPriority.High;

        if (task.DueDate <= utcNow.AddDays(NormalPriorityWindowDays))
            return TaskPriority.Normal;

        return TaskPriority.Low;
    }
}
