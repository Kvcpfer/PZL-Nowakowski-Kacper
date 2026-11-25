namespace TaskFlow.Api.Domain;

public class Project
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsArchived { get; set; }
    public List<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
