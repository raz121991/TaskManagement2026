namespace TaskManagementApi.Models.DTOs;

public class TaskResponse
{
    public Guid Id { get; set; }
    public string TaskType { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int CurrentStatus { get; set; }
    public string CurrentStatusName { get; set; } = string.Empty;
    public bool IsClosed { get; set; }
    public Guid AssignedUserId { get; set; }
    public string AssignedUserName { get; set; } = string.Empty;
    public Dictionary<string, string> CustomFields { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
