namespace StrategyExercise;

public enum TaskPriority
{
    Low,
    Normal,
    High
}

public record PriorityData(DateTime? DueDate, bool IsImportantClient, string TaskType);

public interface ITaskPriorityStrategy
{
    TaskPriority Calculate(PriorityData task, DateTime utcNow);
}

public class DueDatePriorityStrategy : ITaskPriorityStrategy
{
    public TaskPriority Calculate(PriorityData task, DateTime utcNow)
    {
        if (task.DueDate is null)
            return TaskPriority.Low;
        if (task.DueDate <= utcNow.AddDays(1))
            return TaskPriority.High;
        if (task.DueDate <= utcNow.AddDays(3))
            return TaskPriority.Normal;
        return TaskPriority.Low;
    }
}

public class ClientPriorityStrategy : ITaskPriorityStrategy
{
    public TaskPriority Calculate(PriorityData task, DateTime utcNow)
    {
        return task.IsImportantClient ? TaskPriority.High : TaskPriority.Normal;
    }
}

public class TaskTypePriorityStrategy : ITaskPriorityStrategy
{
    public TaskPriority Calculate(PriorityData task, DateTime utcNow)
    {
        return task.TaskType switch
        {
            "Bug" => TaskPriority.High,
            "Feature" => TaskPriority.Normal,
            _ => TaskPriority.Low
        };
    }
}
