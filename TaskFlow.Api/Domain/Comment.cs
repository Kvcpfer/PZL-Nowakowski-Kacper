namespace TaskFlow.Api.Domain;

public class Comment
{
    public int Id { get; set; }
    public required string Content { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int TaskItemId { get; set; }
    public required TaskItem TaskItem { get; set; }
}
