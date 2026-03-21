namespace TaskManagementApi.Models.DTOs;

public class TaskTypeMetadataResponse
{
    public string TypeName { get; set; } = string.Empty;
    public int FinalStatus { get; set; }
    public Dictionary<int, string> StatusNames { get; set; } = new();
    public Dictionary<int, string[]> RequiredFields { get; set; } = new();
}
