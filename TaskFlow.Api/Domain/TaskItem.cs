namespace TaskFlow.Api.Domain;

public class TaskItem
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public TaskStatus Status { get; set; } = TaskStatus.Todo;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DueDate { get; set; }
    public int ProjectId { get; set; }
    public required Project Project { get; set; }
    public List<Comment> Comments { get; set; } = new List<Comment>();
}
