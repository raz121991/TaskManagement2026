namespace TaskManagementApi.Models.DTOs;

public class ChangeStatusRequest
{
    public int TargetStatus { get; set; }
    public Guid AssignedUserId { get; set; }
    public Dictionary<string, string> CustomFields { get; set; } = new();
}
