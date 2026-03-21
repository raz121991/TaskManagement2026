namespace TaskManagementApi.TaskTypes;

public interface ITaskTypeDefinition
{
    string TypeName { get; }
    int FinalStatus { get; }
    IReadOnlyDictionary<int, string> StatusNames { get; }
    IReadOnlyDictionary<int, string[]> RequiredFields { get; }
    List<string> ValidateStatusData(int targetStatus, Dictionary<string, string> customFields);
}
