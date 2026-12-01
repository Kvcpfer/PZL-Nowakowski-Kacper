namespace TaskFlow.Api.Integrations.Calendar;

public enum CalendarFailure
{
    NotFound,
    RateLimited,
    Unavailable,
    Timeout,
    InvalidResponse,
    Network
}

public class CalendarException : Exception
{
    public CalendarFailure Failure { get; }

    public CalendarException(CalendarFailure failure) : base("Błąd integracji kalendarza.")
    {
        Failure = failure;
    }
}
