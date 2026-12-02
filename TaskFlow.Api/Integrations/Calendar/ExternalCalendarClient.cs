using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Text.Json;
using TaskFlow.Api.Domain;

namespace TaskFlow.Api.Integrations.Calendar;

public partial class ExternalCalendarClient : IExternalCalendarClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ExternalCalendarClient> _logger;

    public ExternalCalendarClient(HttpClient httpClient, ILogger<ExternalCalendarClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<List<HolidayInfo>> GetHolidaysAsync(int year, string countryCode,
        CancellationToken cancellationToken = default)
    {
        var startedAt = Stopwatch.GetTimestamp();
        int? upstreamStatus = null;
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get,
                $"holidays/{year}/{Uri.EscapeDataString(countryCode)}");
            using var response = await _httpClient.SendAsync(request, cancellationToken);
            upstreamStatus = (int)response.StatusCode;
            EnsureSuccessfulStatus(response.StatusCode);

            var responseItems = await response.Content.ReadFromJsonAsync<List<HolidayApiResponse?>>(cancellationToken);
            var holidays = MapHolidays(responseItems, year, countryCode);
            LogCalendarSuccess("GetHolidays", year, countryCode, upstreamStatus, Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds);
            return holidays;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            LogCalendarCancelled("GetHolidays");
            throw;
        }
        catch (OperationCanceledException)
        {
            throw CreateFailureException(CalendarFailure.Timeout, upstreamStatus, startedAt);
        }
        catch (HttpRequestException)
        {
            throw CreateFailureException(CalendarFailure.Network, upstreamStatus, startedAt);
        }
        catch (JsonException)
        {
            throw CreateFailureException(CalendarFailure.InvalidResponse, upstreamStatus, startedAt);
        }
        catch (CalendarException error)
        {
            throw CreateFailureException(error.Failure, upstreamStatus, startedAt);
        }
    }

    private static void EnsureSuccessfulStatus(HttpStatusCode status)
    {
        if (status == HttpStatusCode.NotFound)
            throw new CalendarException(CalendarFailure.NotFound);
        if (status == HttpStatusCode.TooManyRequests)
            throw new CalendarException(CalendarFailure.RateLimited);
        if ((int)status >= 500)
            throw new CalendarException(CalendarFailure.Unavailable);
        if (status != HttpStatusCode.OK)
            throw new CalendarException(CalendarFailure.InvalidResponse);
    }

    private static List<HolidayInfo> MapHolidays(List<HolidayApiResponse?>? responseItems, int year, string countryCode)
    {
        if (responseItems is null)
            throw new CalendarException(CalendarFailure.InvalidResponse);

        var holidays = new List<HolidayInfo>();
        foreach (var item in responseItems)
        {
            if (item is null || string.IsNullOrWhiteSpace(item.Name) || item.Name.Length > 200
                || item.CountryCode != countryCode
                || !DateOnly.TryParseExact(item.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var date) || date.Year != year)
                throw new CalendarException(CalendarFailure.InvalidResponse);
            holidays.Add(new HolidayInfo(date, item.Name.Trim(), item.CountryCode));
        }
        return holidays;
    }

    private CalendarException CreateFailureException(CalendarFailure failure, int? upstreamStatus, long startedAt)
    {
        LogCalendarFailure("GetHolidays", failure, upstreamStatus, Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds);
        return new CalendarException(failure);
    }

    [LoggerMessage(9, LogLevel.Information, "Kalendarz {Operation}: rok {Year}, kraj {CountryCode}, HTTP {UpstreamStatus}, {ElapsedMs} ms")]
    private partial void LogCalendarSuccess(string operation, int year, string countryCode, int? upstreamStatus, double elapsedMs);

    [LoggerMessage(10, LogLevel.Information, "Anulowano operację kalendarza {Operation}")]
    private partial void LogCalendarCancelled(string operation);

    [LoggerMessage(11, LogLevel.Warning, "Kalendarz {Operation}: błąd {Failure}, HTTP {UpstreamStatus}, {ElapsedMs} ms")]
    private partial void LogCalendarFailure(string operation, CalendarFailure failure, int? upstreamStatus, double elapsedMs);
}
