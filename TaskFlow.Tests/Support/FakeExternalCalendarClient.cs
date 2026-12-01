using TaskFlow.Api.Domain;
using TaskFlow.Api.Integrations.Calendar;

namespace TaskFlow.Tests.Support;

public class FakeExternalCalendarClient : IExternalCalendarClient
{
    public List<HolidayInfo> Holidays { get; set; } = [];
    public CalendarFailure? Failure { get; set; }
    public Exception? Error { get; set; }
    public int Calls { get; private set; }
    public int? LastYear { get; private set; }
    public string? LastCountry { get; private set; }
    public CancellationToken LastToken { get; private set; }

    public Task<List<HolidayInfo>> GetHolidaysAsync(int year, string countryCode,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Calls++;
        LastYear = year;
        LastCountry = countryCode;
        LastToken = cancellationToken;
        if (Error is not null)
            throw Error;
        if (Failure is CalendarFailure failure)
            throw new CalendarException(failure);
        return Task.FromResult(Holidays);
    }
}
