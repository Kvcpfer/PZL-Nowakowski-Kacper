using System.Net;
using Microsoft.Extensions.Logging.Abstractions;
using TaskFlow.Api.Integrations.Calendar;

namespace TaskFlow.Tests.Unit;

[Trait("Category", "Unit")]
public class ExternalCalendarClientTests
{
    [Fact]
    public async Task GetHolidays_ValidResponse_MapsAndTrimsName()
    {
        using var http = CreateHttpClient(HttpStatusCode.OK,
            """[{"holiday_date":"2026-12-25","holiday_name":"  Święto  ","country_code":"PL"}]""");
        var client = new ExternalCalendarClient(http, NullLogger<ExternalCalendarClient>.Instance);

        var holidays = await client.GetHolidaysAsync(2026, "PL");

        var holiday = Assert.Single(holidays);
        Assert.Equal(new DateOnly(2026, 12, 25), holiday.Date);
        Assert.Equal("Święto", holiday.Name);
        Assert.Equal("PL", holiday.CountryCode);
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound, CalendarFailure.NotFound)]
    [InlineData(HttpStatusCode.TooManyRequests, CalendarFailure.RateLimited)]
    [InlineData(HttpStatusCode.InternalServerError, CalendarFailure.Unavailable)]
    [InlineData(HttpStatusCode.ServiceUnavailable, CalendarFailure.Unavailable)]
    [InlineData(HttpStatusCode.Redirect, CalendarFailure.InvalidResponse)]
    [InlineData(HttpStatusCode.BadRequest, CalendarFailure.InvalidResponse)]
    [InlineData(HttpStatusCode.NoContent, CalendarFailure.InvalidResponse)]
    public async Task GetHolidays_HttpError_PreservesFailure(HttpStatusCode status, CalendarFailure expected)
    {
        using var http = CreateHttpClient(status, "Nie należy czytać tej treści jako JSON.");
        var client = new ExternalCalendarClient(http, NullLogger<ExternalCalendarClient>.Instance);

        var error = await Assert.ThrowsAsync<CalendarException>(() => client.GetHolidaysAsync(2026, "PL"));

        Assert.Equal(expected, error.Failure);
    }

    [Theory]
    [InlineData("null")]
    [InlineData("[null]")]
    [InlineData("niepoprawny JSON")]
    [InlineData("""[{"holiday_date":"2025-12-25","holiday_name":"Święto","country_code":"PL"}]""")]
    [InlineData("""[{"holiday_date":"2026-02-30","holiday_name":"Święto","country_code":"PL"}]""")]
    [InlineData("""[{"holiday_date":"2026-12-25","holiday_name":"Święto","country_code":"DE"}]""")]
    [InlineData("""[{"holiday_date":null,"holiday_name":"Święto","country_code":"PL"}]""")]
    [InlineData("""[{"holiday_date":"2026-12-25","holiday_name":null,"country_code":"PL"}]""")]
    [InlineData("""[{"holiday_date":"2026-12-25","holiday_name":" ","country_code":"PL"}]""")]
    [InlineData("""[{"holiday_date":"2026-12-25","holiday_name":"Święto","country_code":null}]""")]
    public async Task GetHolidays_InvalidPayload_RejectsResponse(string body)
    {
        using var http = CreateHttpClient(HttpStatusCode.OK, body);
        var client = new ExternalCalendarClient(http, NullLogger<ExternalCalendarClient>.Instance);

        var error = await Assert.ThrowsAsync<CalendarException>(() => client.GetHolidaysAsync(2026, "PL"));

        Assert.Equal(CalendarFailure.InvalidResponse, error.Failure);
    }

    [Theory]
    [InlineData(200, true)]
    [InlineData(201, false)]
    public async Task GetHolidays_NameLength_RespectsBoundary(int length, bool valid)
    {
        var body = "[{\"holiday_date\":\"2026-12-25\",\"holiday_name\":\"" + new string('a', length)
            + "\",\"country_code\":\"PL\"}]";
        using var http = CreateHttpClient(HttpStatusCode.OK, body);
        var client = new ExternalCalendarClient(http, NullLogger<ExternalCalendarClient>.Instance);

        if (valid)
            Assert.Single(await client.GetHolidaysAsync(2026, "PL"));
        else
        {
            var error = await Assert.ThrowsAsync<CalendarException>(() => client.GetHolidaysAsync(2026, "PL"));
            Assert.Equal(CalendarFailure.InvalidResponse, error.Failure);
        }
    }

    [Fact]
    public async Task GetHolidays_EmptyArray_ReturnsEmptyList()
    {
        using var http = CreateHttpClient(HttpStatusCode.OK, "[]");
        var client = new ExternalCalendarClient(http, NullLogger<ExternalCalendarClient>.Instance);

        Assert.Empty(await client.GetHolidaysAsync(2026, "PL"));
    }

    private static HttpClient CreateHttpClient(HttpStatusCode status, string body)
    {
        return new HttpClient(new ReplyHandler(status, body)) { BaseAddress = new Uri("https://calendar.test/") };
    }

    private sealed class ReplyHandler : HttpMessageHandler
    {
        private readonly HttpStatusCode _status;
        private readonly string _body;

        public ReplyHandler(HttpStatusCode status, string body)
        {
            _status = status;
            _body = body;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(new HttpResponseMessage(_status) { Content = new StringContent(_body) });
        }
    }
}
