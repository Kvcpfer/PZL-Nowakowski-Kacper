using TaskFlow.Api.Domain;

namespace TaskFlow.Api.Integrations.Calendar;

public interface IExternalCalendarClient
{
    Task<List<HolidayInfo>> GetHolidaysAsync(int year, string countryCode,
        CancellationToken cancellationToken = default);
}
