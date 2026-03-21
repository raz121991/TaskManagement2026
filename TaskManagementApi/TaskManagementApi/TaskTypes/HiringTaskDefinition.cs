namespace TaskManagementApi.TaskTypes;

public class HiringTaskDefinition : ITaskTypeDefinition
{
    public string TypeName => "Hiring";
    public int FinalStatus => 3;

    public IReadOnlyDictionary<int, string> StatusNames { get; } = new Dictionary<int, string>
    {
        { 1, "Position opened" },
        { 2, "Interviews completed" },
        { 3, "Offer accepted" }
    };

    public IReadOnlyDictionary<int, string[]> RequiredFields { get; } = new Dictionary<int, string[]>
    {
        { 1, Array.Empty<string>() },
        { 2, new[] { "candidateName", "interviewNotes" } },
        { 3, new[] { "offerDetails" } }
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
