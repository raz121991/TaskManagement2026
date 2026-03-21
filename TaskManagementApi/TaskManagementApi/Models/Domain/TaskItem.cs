namespace TaskManagementApi.Models.Domain;

public class TaskItem
{
    public Guid Id { get; set; }
    public string TaskType { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int CurrentStatus { get; set; } = 1;
    public bool IsClosed { get; set; }
    public Guid AssignedUserId { get; set; }
    public User AssignedUser { get; set; } = null!;
    public Dictionary<string, string> CustomFields { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
