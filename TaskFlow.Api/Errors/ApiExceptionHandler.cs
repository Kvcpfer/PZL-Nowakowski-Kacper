using Microsoft.AspNetCore.Diagnostics;

namespace TaskFlow.Api.Errors;

public class ApiExceptionHandler : IExceptionHandler
{
    private readonly ILogger<ApiExceptionHandler> _logger;

    public ApiExceptionHandler(ILogger<ApiExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception,
        CancellationToken cancellationToken)
    {
        var status = exception is BadHttpRequestException badRequest
            ? badRequest.StatusCode
            : StatusCodes.Status500InternalServerError;

        if (status < 500)
        {
            _logger.LogWarning("Odrzucono żądanie. Status {StatusCode}, typ {ExceptionType}, traceId {TraceId}",
                status, exception.GetType().Name, context.TraceIdentifier);
        }
        else
        {
            _logger.LogError("Błąd obsługi żądania. Typ {ExceptionType}, traceId {TraceId}, stos {StackTrace}",
                exception.GetType().Name, context.TraceIdentifier, exception.StackTrace);
        }

        await ApiProblems.Result(context, status).ExecuteAsync(context);
        return true;
    }
}
