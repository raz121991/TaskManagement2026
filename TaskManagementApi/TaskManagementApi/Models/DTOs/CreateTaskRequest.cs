namespace TaskManagementApi.Models.DTOs;

public class CreateTaskRequest
{
    public string TaskType { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public Guid AssignedUserId { get; set; }
}
