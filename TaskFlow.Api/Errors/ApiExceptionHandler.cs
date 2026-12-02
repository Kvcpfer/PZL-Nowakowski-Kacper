using Microsoft.AspNetCore.Diagnostics;
using TaskFlow.Api.Integrations.Calendar;

namespace TaskFlow.Api.Errors;

public partial class ApiExceptionHandler : IExceptionHandler
{
    private readonly ILogger<ApiExceptionHandler> _logger;

    public ApiExceptionHandler(ILogger<ApiExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is CalendarException calendar)
        {
            var (calendarStatus, code, detail) = calendar.Failure switch
            {
                CalendarFailure.NotFound => (404, "CALENDAR_NOT_FOUND", "Brak kalendarza dla wybranego roku i kraju."),
                CalendarFailure.RateLimited => (503, "CALENDAR_RATE_LIMITED", "Dostawca kalendarza ograniczył liczbę zapytań. Spróbuj później."),
                CalendarFailure.Timeout => (504, "CALENDAR_TIMEOUT", "Przekroczono czas oczekiwania na kalendarz."),
                CalendarFailure.InvalidResponse => (502, "CALENDAR_INVALID_RESPONSE", "Kalendarz zwrócił niepoprawną odpowiedź."),
                _ => (503, "CALENDAR_UNAVAILABLE", "Kalendarz jest chwilowo niedostępny. Spróbuj później.")
            };
            LogCalendarFailure(code, httpContext.TraceIdentifier);
            await ApiProblems.Result(httpContext, calendarStatus, code, detail).ExecuteAsync(httpContext);
            return true;
        }

        var status = exception is BadHttpRequestException badRequest
            ? badRequest.StatusCode
            : StatusCodes.Status500InternalServerError;

        if (status < 500)
        {
            LogRejectedRequest(status, exception.GetType().Name, httpContext.TraceIdentifier);
        }
        else
        {
            LogUnexpectedError(exception.GetType().Name, httpContext.TraceIdentifier, exception.StackTrace);
        }

        await ApiProblems.Result(httpContext, status).ExecuteAsync(httpContext);
        return true;
    }

    [LoggerMessage(1, LogLevel.Warning, "Błąd integracji {ErrorCode}, traceId {TraceId}")]
    private partial void LogCalendarFailure(string errorCode, string traceId);

    [LoggerMessage(2, LogLevel.Warning, "Odrzucono żądanie. Status {StatusCode}, typ {ExceptionType}, traceId {TraceId}")]
    private partial void LogRejectedRequest(int statusCode, string exceptionType, string traceId);

    [LoggerMessage(3, LogLevel.Error, "Błąd obsługi żądania. Typ {ExceptionType}, traceId {TraceId}, stos {StackTrace}")]
    private partial void LogUnexpectedError(string exceptionType, string traceId, string? stackTrace);
}
