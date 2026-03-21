# Extensibility: Adding New Task Types

## The Problem

The platform needs to support multiple task types, each with its own:
- Set of statuses (e.g., 3 for Procurement, 4 for Development)
- Custom data fields required at each status transition
- Validation rules for those fields

Adding a new task type should **not** require modifying any existing code — no changes to the service layer, controllers, database schema, migrations, or frontend.

## The Solution

The architecture uses the **Strategy Pattern** combined with a **Registry Pattern** and a **metadata-driven frontend**:

```
ITaskTypeDefinition (interface)
    │
    ├── ProcurementTaskDefinition     ─┐
    ├── DevelopmentTaskDefinition       ├── Each defines its own statuses,
    └── HiringTaskDefinition          ─┘   fields, and validation
    │
    ▼
TaskTypeRegistry          ← Auto-collects all implementations via DI
    │
    ▼
TaskService               ← Enforces generic workflow rules,
    │                        delegates type-specific validation
    ▼
TasksController
├── POST /api/tasks           ← Creates any task type
├── PUT  /api/tasks/{id}/status  ← Advances/reverses with validation
├── PUT  /api/tasks/{id}/close   ← Closes at final status
└── GET  /api/tasks/types        ← Returns metadata to frontend
    │
    ▼
React Frontend            ← Dynamically renders forms from metadata
                             (zero hardcoded task types)
```

## The Interface

Every task type implements `ITaskTypeDefinition`:

```csharp
public interface ITaskTypeDefinition
{
    string TypeName { get; }                                    // e.g. "Procurement"
    int FinalStatus { get; }                                    // e.g. 3
    IReadOnlyDictionary<int, string> StatusNames { get; }       // e.g. { 1: "Created", 2: "...", 3: "..." }
    IReadOnlyDictionary<int, string[]> RequiredFields { get; }  // e.g. { 2: ["priceQuote1", "priceQuote2"] }
    List<string> ValidateStatusData(int targetStatus, Dictionary<string, string> customFields);
}
```

## How to Add a New Task Type

For example, adding a **Maintenance** task type with 3 statuses:

### Step 1: Create one new file

Create `TaskTypes/MaintenanceTaskDefinition.cs`:

```csharp
public class MaintenanceTaskDefinition : ITaskTypeDefinition
{
    public string TypeName => "Maintenance";
    public int FinalStatus => 3;

    public IReadOnlyDictionary<int, string> StatusNames { get; } = new Dictionary<int, string>
    {
        { 1, "Reported" },
        { 2, "In progress" },
        { 3, "Resolved" }
    };

    public IReadOnlyDictionary<int, string[]> RequiredFields { get; } = new Dictionary<int, string[]>
    {
        { 1, Array.Empty<string>() },
        { 2, new[] { "technicianName", "estimatedHours" } },
        { 3, new[] { "resolutionNotes" } }
    };

    public List<string> ValidateStatusData(int targetStatus, Dictionary<string, string> customFields)
    {
        var errors = new List<string>();
        if (!RequiredFields.TryGetValue(targetStatus, out var required)) return errors;

        foreach (var field in required)
        {
            if (!customFields.TryGetValue(field, out var value) || string.IsNullOrWhiteSpace(value))
                errors.Add($"Field '{field}' is required for status {targetStatus}.");
        }
        return errors;
    }
}
```

### Step 2: Register it in Program.cs (one line)

```csharp
builder.Services.AddSingleton<ITaskTypeDefinition, MaintenanceTaskDefinition>();
```

### Step 3: There is no step 3

That's it. No other files are modified.

## Why This Works

Each layer is designed to be type-agnostic:

| Layer | Why it doesn't need changes |
|-------|----------------------------|
| **TaskTypeRegistry** | Auto-collects all `ITaskTypeDefinition` implementations from DI via `IEnumerable<ITaskTypeDefinition>` |
| **TaskService** | Enforces generic workflow rules (sequential forward moves, free backward moves, close only at final status). Delegates type-specific field validation to the resolved definition |
| **TasksController** | Delegates everything to `TaskService` and `TaskTypeRegistry` — no type-specific logic |
| **Database schema** | Custom fields are stored as a JSON string in a single `nvarchar(max)` column. Any key-value pairs work — no schema migration needed |
| **Frontend** | Calls `GET /api/tasks/types` on startup to fetch metadata for all task types. Renders status names, form fields, and validation rules dynamically from this metadata |

## Design Patterns Used

1. **Strategy Pattern** — `ITaskTypeDefinition` defines a contract; each task type provides its own implementation of statuses, fields, and validation
2. **Registry Pattern** — `TaskTypeRegistry` collects and indexes all strategy implementations, resolving them by type name at runtime
3. **Open/Closed Principle** — the system is open for extension (new task types) but closed for modification (existing code unchanged)
4. **Metadata-driven UI** — the frontend has zero knowledge of specific task types; it adapts entirely from backend metadata
