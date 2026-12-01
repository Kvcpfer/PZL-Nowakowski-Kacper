using TaskFlow.Api.Domain;

namespace TaskFlow.Api.Integrations.Calendar;

public class StubExternalCalendarClient : IExternalCalendarClient
{
    public Task<List<HolidayInfo>> GetHolidaysAsync(int year, string countryCode,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(new List<HolidayInfo>
        {
            new(new DateOnly(year, 1, 1), "Nowy Rok - dane testowe", countryCode),
            new(new DateOnly(year, 12, 25), "Boże Narodzenie - dane testowe", countryCode)
        });
    }
}
