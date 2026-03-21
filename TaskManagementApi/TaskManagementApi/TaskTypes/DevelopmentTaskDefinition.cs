namespace TaskManagementApi.TaskTypes;

public class DevelopmentTaskDefinition : ITaskTypeDefinition
{
    public string TypeName => "Development";
    public int FinalStatus => 4;

    public IReadOnlyDictionary<int, string> StatusNames { get; } = new Dictionary<int, string>
    {
        { 1, "Created" },
        { 2, "Specification completed" },
        { 3, "Development completed" },
        { 4, "Distribution completed" }
    };

    public IReadOnlyDictionary<int, string[]> RequiredFields { get; } = new Dictionary<int, string[]>
    {
        { 1, Array.Empty<string>() },
        { 2, new[] { "specificationText" } },
        { 3, new[] { "branchName" } },
        { 4, new[] { "versionNumber" } }
    };

    public List<string> ValidateStatusData(int targetStatus, Dictionary<string, string> customFields)
    {
        var errors = new List<string>();
        if (!RequiredFields.TryGetValue(targetStatus, out var required))
            return errors;

        foreach (var field in required)
        {
            if (!customFields.TryGetValue(field, out var value) || string.IsNullOrWhiteSpace(value))
                errors.Add($"Field '{field}' is required for status {targetStatus} ({StatusNames[targetStatus]}).");
        }
        return errors;
    }
}
