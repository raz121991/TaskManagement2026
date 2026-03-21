namespace TaskManagementApi.TaskTypes;

public class TaskTypeRegistry
{
    private readonly Dictionary<string, ITaskTypeDefinition> _definitions;

    public TaskTypeRegistry(IEnumerable<ITaskTypeDefinition> definitions)
    {
        _definitions = definitions.ToDictionary(d => d.TypeName, StringComparer.OrdinalIgnoreCase);
    }

    public ITaskTypeDefinition GetDefinition(string typeName)
    {
        if (!_definitions.TryGetValue(typeName, out var def))
            throw new ArgumentException($"Unknown task type: {typeName}");
        return def;
    }

    public IReadOnlyCollection<ITaskTypeDefinition> GetAll() => _definitions.Values;
}
