namespace TaskManagementApi.TaskTypes;

public class ProcurementTaskDefinition : ITaskTypeDefinition
{
    public string TypeName => "Procurement";
    public int FinalStatus => 3;

    public IReadOnlyDictionary<int, string> StatusNames { get; } = new Dictionary<int, string>
    {
        { 1, "Created" },
        { 2, "Supplier offers received" },
        { 3, "Purchase completed" }
    };

    public IReadOnlyDictionary<int, string[]> RequiredFields { get; } = new Dictionary<int, string[]>
    {
        { 1, Array.Empty<string>() },
        { 2, new[] { "priceQuote1", "priceQuote2" } },
        { 3, new[] { "receipt" } }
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
