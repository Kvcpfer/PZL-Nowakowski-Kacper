using TaskFlow.Api.Dtos;

namespace TaskFlow.Api.Services;

public enum TaskServiceOutcome
{
    Success,
    NotFound,
    Invalid,
    Conflict
}

public record TaskServiceResult(
    TaskServiceOutcome Outcome,
    TaskResponse? Task = null,
    string? Error = null,
    string? ErrorCode = null);
