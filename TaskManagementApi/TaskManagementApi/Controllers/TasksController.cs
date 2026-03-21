using Microsoft.AspNetCore.Mvc;
using TaskManagementApi.Models.DTOs;
using TaskManagementApi.Services;
using TaskManagementApi.TaskTypes;

namespace TaskManagementApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;
    private readonly TaskTypeRegistry _registry;

    public TasksController(ITaskService taskService, TaskTypeRegistry registry)
    {
        _taskService = taskService;
        _registry = registry;
    }

    [HttpPost]
    public async Task<IActionResult> CreateTask([FromBody] CreateTaskRequest request)
    {
        try
        {
            var result = await _taskService.CreateTask(request);
            return CreatedAtAction(nameof(GetTask), new { id = result.Id }, result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> ChangeStatus(Guid id, [FromBody] ChangeStatusRequest request)
    {
        try
        {
            var result = await _taskService.ChangeStatus(id, request);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}/close")]
    public async Task<IActionResult> CloseTask(Guid id)
    {
        try
        {
            var result = await _taskService.CloseTask(id);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetTask(Guid id)
    {
        try
        {
            var result = await _taskService.GetTask(id);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetUserTasks(Guid userId)
    {
        var result = await _taskService.GetUserTasks(userId);
        return Ok(result);
    }

    [HttpGet("types")]
    public IActionResult GetTaskTypes()
    {
        var types = _registry.GetAll().Select(d => new TaskTypeMetadataResponse
        {
            TypeName = d.TypeName,
            FinalStatus = d.FinalStatus,
            StatusNames = new Dictionary<int, string>(d.StatusNames),
            RequiredFields = new Dictionary<int, string[]>(d.RequiredFields)
        }).ToList();

        return Ok(types);
    }
}
