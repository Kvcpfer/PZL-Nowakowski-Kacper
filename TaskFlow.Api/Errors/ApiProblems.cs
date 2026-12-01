using Microsoft.AspNetCore.Mvc;

namespace TaskFlow.Api.Errors;

public static class ApiProblems
{
    public static ProblemDetails Create(HttpContext context, int status,
        string? errorCode = null, string? detail = null)
    {
        var (title, code, message) = status switch
        {
            400 => ("Bad Request", "INVALID_REQUEST", "Sprawdź treść żądania i parametry."),
            401 => ("Unauthorized", "UNAUTHORIZED", "Przekaż poprawny i ważny token JWT."),
            403 => ("Forbidden", "FORBIDDEN", "Nie masz uprawnień do tej operacji."),
            404 => ("Not Found", "ENDPOINT_NOT_FOUND", "Nie znaleziono podanego adresu."),
            405 => ("Method Not Allowed", "METHOD_NOT_ALLOWED", "Ta metoda HTTP nie jest obsługiwana."),
            409 => ("Conflict", "CONFLICT", "Operacja jest sprzeczna z obecnym stanem danych."),
            413 => ("Content Too Large", "PAYLOAD_TOO_LARGE", "Przesłane dane są zbyt duże."),
            415 => ("Unsupported Media Type", "UNSUPPORTED_MEDIA_TYPE", "Przekaż dane jako application/json."),
            500 => ("Internal Server Error", "INTERNAL_ERROR", "Nie udało się przetworzyć żądania. Podaj traceId przy zgłoszeniu błędu."),
            502 => ("Bad Gateway", "UPSTREAM_INVALID_RESPONSE", "Kalendarz zwrócił niepoprawną odpowiedź."),
            503 => ("Service Unavailable", "CALENDAR_UNAVAILABLE", "Kalendarz jest chwilowo niedostępny. Spróbuj później."),
            504 => ("Gateway Timeout", "CALENDAR_TIMEOUT", "Przekroczono czas oczekiwania na kalendarz."),
            _ => ("HTTP Error", "HTTP_ERROR", "Żądanie nie zostało wykonane.")
        };
        errorCode ??= code;
        context.Items["ErrorCode"] = errorCode;
        return new ProblemDetails
        {
            Type = $"urn:taskflow:error:{errorCode}",
            Title = title,
            Status = status,
            Detail = detail ?? message,
            Instance = context.Request.Path,
            Extensions =
            {
                ["errorCode"] = errorCode,
                ["traceId"] = context.TraceIdentifier
            }
        };
    }

    public static IResult Result(HttpContext context, int status,
        string? errorCode = null, string? detail = null)
    {
        return Results.Problem(Create(context, status, errorCode, detail));
    }

    public static ObjectResult ForController(HttpContext context, int status,
        string? errorCode = null, string? detail = null)
    {
        return new ObjectResult(Create(context, status, errorCode, detail))
        {
            StatusCode = status,
            ContentTypes = { "application/problem+json" }
        };
    }
}
