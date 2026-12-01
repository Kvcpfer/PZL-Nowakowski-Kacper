using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Text.Json;
using TaskFlow.Api.Domain;

namespace TaskFlow.Api.Integrations.Calendar;

public class ExternalCalendarClient : IExternalCalendarClient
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
        var start = Stopwatch.GetTimestamp();
        int? status = null;
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get,
                $"holidays/{year}/{Uri.EscapeDataString(countryCode)}");
            using var response = await _httpClient.SendAsync(request, cancellationToken);
            status = (int)response.StatusCode;
            if (response.StatusCode == HttpStatusCode.NotFound)
                throw new CalendarException(CalendarFailure.NotFound);
            if (response.StatusCode == HttpStatusCode.TooManyRequests)
                throw new CalendarException(CalendarFailure.RateLimited);
            if (status >= 500)
                throw new CalendarException(CalendarFailure.Unavailable);
            if (response.StatusCode != HttpStatusCode.OK)
                throw new CalendarException(CalendarFailure.InvalidResponse);

            var data = await response.Content.ReadFromJsonAsync<List<HolidayApiResponse?>>(cancellationToken);
            if (data is null)
                throw new CalendarException(CalendarFailure.InvalidResponse);
            var holidays = new List<HolidayInfo>();
            foreach (var item in data)
            {
                if (item is null || string.IsNullOrWhiteSpace(item.Name) || item.Name.Length > 200
                    || item.CountryCode != countryCode
                    || !DateOnly.TryParseExact(item.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out var date) || date.Year != year)
                    throw new CalendarException(CalendarFailure.InvalidResponse);
                holidays.Add(new HolidayInfo(date, item.Name.Trim(), item.CountryCode));
            }
            _logger.LogInformation("Kalendarz {Operation}: rok {Year}, kraj {CountryCode}, HTTP {UpstreamStatus}, {ElapsedMs} ms",
                "GetHolidays", year, countryCode, status, Stopwatch.GetElapsedTime(start).TotalMilliseconds);
            return holidays;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            _logger.LogInformation("Anulowano operację kalendarza {Operation}", "GetHolidays");
            throw;
        }
        catch (OperationCanceledException)
        {
            throw Failure(CalendarFailure.Timeout, status, start);
        }
        catch (HttpRequestException)
        {
            throw Failure(CalendarFailure.Network, status, start);
        }
        catch (JsonException)
        {
            throw Failure(CalendarFailure.InvalidResponse, status, start);
        }
        catch (CalendarException error)
        {
            throw Failure(error.Failure, status, start);
        }
    }

    private CalendarException Failure(CalendarFailure failure, int? status, long start)
    {
        _logger.LogWarning("Kalendarz {Operation}: błąd {Failure}, HTTP {UpstreamStatus}, {ElapsedMs} ms",
            "GetHolidays", failure, status, Stopwatch.GetElapsedTime(start).TotalMilliseconds);
        return new CalendarException(failure);
    }
}
