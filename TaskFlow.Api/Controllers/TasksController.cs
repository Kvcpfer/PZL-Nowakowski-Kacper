using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using TaskFlow.Api.Dtos;
using TaskFlow.Api.Errors;
using TaskFlow.Api.Services;
using TaskStatus = TaskFlow.Api.Domain.TaskStatus;

namespace TaskFlow.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/controller/tasks")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
public class TasksController : ControllerBase
{
    private readonly ITaskService _service;

    public TasksController(ITaskService service)
    {
        _service = service;
    }

    [HttpGet]
    [EndpointSummary("Lista zadań przez kontroler")]
    [EndpointDescription("Porównawczy odczyt z tymi samymi filtrami i wymaganiem JWT.")]
    [ProducesResponseType(typeof(List<TaskResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<List<TaskResponse>>> GetAll(
        [FromQuery, EnumDataType(typeof(TaskStatus))] TaskStatus? status,
        [FromQuery, Range(1, int.MaxValue)] int? projectId,
        [FromQuery] bool orderByDueDate = false, CancellationToken cancellationToken = default)
    {
        return Ok(await _service.GetAllAsync(status, projectId, orderByDueDate, cancellationToken));
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Jedno zadanie przez kontroler")]
    [EndpointDescription("Porównawczy odczyt. Wymaga JWT, brak rekordu daje 404.")]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var task = await _service.GetByIdAsync(id, cancellationToken);
        if (task is null)
            return ApiProblems.ForController(HttpContext, 404, "TASK_NOT_FOUND", "Nie znaleziono zadania.");
        return Ok(task);
    }
}
