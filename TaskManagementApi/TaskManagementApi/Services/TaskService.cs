using Microsoft.EntityFrameworkCore;
using TaskManagementApi.Data;
using TaskManagementApi.Models.Domain;
using TaskManagementApi.Models.DTOs;
using TaskManagementApi.TaskTypes;

namespace TaskManagementApi.Services;

public class TaskService : ITaskService
{
    private readonly AppDbContext _db;
    private readonly TaskTypeRegistry _registry;

    public TaskService(AppDbContext db, TaskTypeRegistry registry)
    {
        _db = db;
        _registry = registry;
    }

    public async Task<TaskResponse> CreateTask(CreateTaskRequest request)
    {
        var definition = _registry.GetDefinition(request.TaskType);

        var user = await _db.Users.FindAsync(request.AssignedUserId)
            ?? throw new ArgumentException("User not found.");

        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            TaskType = definition.TypeName,
            Title = request.Title,
            CurrentStatus = 1,
            IsClosed = false,
            AssignedUserId = request.AssignedUserId,
            CustomFields = new Dictionary<string, string>(),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.TaskItems.Add(task);
        await _db.SaveChangesAsync();

        task.AssignedUser = user;
        return MapToResponse(task, definition);
    }

    public async Task<TaskResponse> ChangeStatus(Guid taskId, ChangeStatusRequest request)
    {
        var task = await _db.TaskItems.Include(t => t.AssignedUser)
            .FirstOrDefaultAsync(t => t.Id == taskId)
            ?? throw new ArgumentException("Task not found.");

        if (task.IsClosed)
            throw new InvalidOperationException("Cannot modify a closed task.");

        var definition = _registry.GetDefinition(task.TaskType);

        if (request.TargetStatus < 1 || request.TargetStatus > definition.FinalStatus)
            throw new ArgumentException($"Status must be between 1 and {definition.FinalStatus}.");

        if (request.TargetStatus == task.CurrentStatus)
            throw new ArgumentException("Task is already at this status.");

        bool isForward = request.TargetStatus > task.CurrentStatus;

        // Forward moves must be sequential (no skipping)
        if (isForward && request.TargetStatus != task.CurrentStatus + 1)
            throw new InvalidOperationException("Forward status changes must be sequential (no skipping).");

        // Validate required fields for forward moves
        if (isForward)
        {
            var errors = definition.ValidateStatusData(request.TargetStatus, request.CustomFields);
            if (errors.Count > 0)
                throw new ArgumentException(string.Join(" ", errors));
        }

        // Validate assigned user exists
        var user = await _db.Users.FindAsync(request.AssignedUserId)
            ?? throw new ArgumentException("Assigned user not found.");

        // Merge custom fields on forward moves (create new dict to trigger EF change detection)
        if (isForward)
        {
            var merged = new Dictionary<string, string>(task.CustomFields);
            foreach (var kvp in request.CustomFields)
            {
                merged[kvp.Key] = kvp.Value;
            }
            task.CustomFields = merged;
        }

        task.CurrentStatus = request.TargetStatus;
        task.AssignedUserId = request.AssignedUserId;
        task.AssignedUser = user;
        task.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return MapToResponse(task, definition);
    }

    public async Task<TaskResponse> CloseTask(Guid taskId)
    {
        var task = await _db.TaskItems.Include(t => t.AssignedUser)
            .FirstOrDefaultAsync(t => t.Id == taskId)
            ?? throw new ArgumentException("Task not found.");

        if (task.IsClosed)
            throw new InvalidOperationException("Task is already closed.");

        var definition = _registry.GetDefinition(task.TaskType);

        if (task.CurrentStatus != definition.FinalStatus)
            throw new InvalidOperationException(
                $"Task can only be closed at final status ({definition.FinalStatus} - {definition.StatusNames[definition.FinalStatus]}). Current status: {task.CurrentStatus}.");

        task.IsClosed = true;
        task.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return MapToResponse(task, definition);
    }

    public async Task<List<TaskResponse>> GetUserTasks(Guid userId)
    {
        var tasks = await _db.TaskItems
            .Include(t => t.AssignedUser)
            .Where(t => t.AssignedUserId == userId)
            .OrderByDescending(t => t.UpdatedAt)
            .ToListAsync();

        return tasks.Select(t =>
        {
            var def = _registry.GetDefinition(t.TaskType);
            return MapToResponse(t, def);
        }).ToList();
    }

    public async Task<TaskResponse> GetTask(Guid taskId)
    {
        var task = await _db.TaskItems.Include(t => t.AssignedUser)
            .FirstOrDefaultAsync(t => t.Id == taskId)
            ?? throw new ArgumentException("Task not found.");

        var definition = _registry.GetDefinition(task.TaskType);
        return MapToResponse(task, definition);
    }

    private static TaskResponse MapToResponse(TaskItem task, ITaskTypeDefinition definition)
    {
        return new TaskResponse
        {
            Id = task.Id,
            TaskType = task.TaskType,
            Title = task.Title,
            CurrentStatus = task.CurrentStatus,
            CurrentStatusName = definition.StatusNames.TryGetValue(task.CurrentStatus, out var name) ? name : $"Status {task.CurrentStatus}",
            IsClosed = task.IsClosed,
            AssignedUserId = task.AssignedUserId,
            AssignedUserName = task.AssignedUser?.Name ?? string.Empty,
            CustomFields = task.CustomFields,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt
        };
    }
}
