using TaskManagementApi.Models.DTOs;

namespace TaskManagementApi.Services;

public interface ITaskService
{
    Task<TaskResponse> CreateTask(CreateTaskRequest request);
    Task<TaskResponse> ChangeStatus(Guid taskId, ChangeStatusRequest request);
    Task<TaskResponse> CloseTask(Guid taskId);
    Task<List<TaskResponse>> GetUserTasks(Guid userId);
    Task<TaskResponse> GetTask(Guid taskId);
}
