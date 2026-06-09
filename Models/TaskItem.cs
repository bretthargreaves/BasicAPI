namespace BasicAPI.Models;

public class TaskItem
{
    public int Id { get; set; }
    public string TaskName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool Completed { get; set; }
    public DateTime? DueDate { get; set; }
}
