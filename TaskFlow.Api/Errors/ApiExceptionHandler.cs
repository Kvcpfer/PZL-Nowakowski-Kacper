using Microsoft.AspNetCore.Diagnostics;
using TaskFlow.Api.Integrations.Calendar;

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
            _logger.LogWarning("Błąd integracji {ErrorCode}, traceId {TraceId}", code, context.TraceIdentifier);
            await ApiProblems.Result(context, calendarStatus, code, detail).ExecuteAsync(context);
            return true;
        }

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
