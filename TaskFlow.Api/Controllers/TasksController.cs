using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Api.Dtos;
using TaskFlow.Api.Services;
using TaskStatus = TaskFlow.Api.Domain.TaskStatus;

namespace TaskFlow.Api.Controllers;

[ApiController]
[Route("api/controller/tasks")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _service;

    public TasksController(ITaskService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<TaskResponse>>> GetAll(
        [FromQuery, EnumDataType(typeof(TaskStatus))] TaskStatus? status,
        [FromQuery, Range(1, int.MaxValue)] int? projectId,
        [FromQuery] bool orderByDueDate = false, CancellationToken cancellationToken = default)
    {
        return Ok(await _service.GetAllAsync(status, projectId, orderByDueDate, cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TaskResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var task = await _service.GetByIdAsync(id, cancellationToken);
        return task is null ? NotFound() : Ok(task);
    }
}
