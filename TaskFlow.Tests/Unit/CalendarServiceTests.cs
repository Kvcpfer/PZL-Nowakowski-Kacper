using Microsoft.Extensions.Options;
using TaskFlow.Api.Domain;
using TaskFlow.Api.Dtos;
using TaskFlow.Api.Integrations.Calendar;
using TaskFlow.Api.Services;
using TaskFlow.Tests.Support;
using TaskStatus = TaskFlow.Api.Domain.TaskStatus;

namespace TaskFlow.Tests.Unit;

[Trait("Category", "Unit")]
public class CalendarServiceTests
{
    private readonly FakeTaskService _tasks = new();
    private readonly FakeExternalCalendarClient _calendar = new();
    private readonly CalendarService _service;

    public CalendarServiceTests()
    {
        _tasks.StoredTask = new TaskResponse(7, "Test", null, TaskStatus.Todo,
            new DateTime(2026, 1, 1), new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc), 1, TaskPriority.Low);
        _service = new CalendarService(_tasks, _calendar, Options.Create(new CalendarOptions()));
    }

    [Fact]
    public async Task CheckDeadline_OnHoliday_ReturnsNameAndDate()
    {
        _calendar.Holidays = [new(new DateOnly(2026, 1, 1), "Nowy Rok", "PL")];

        var result = await _service.CheckDeadlineAsync(7, CancellationToken.None);

        Assert.NotNull(result);
        Assert.True(result.IsHoliday);
        Assert.Equal("Nowy Rok", result.HolidayName);
        Assert.Equal(new DateOnly(2026, 1, 1), result.Date);
        Assert.Equal("Checked", result.Status);
        Assert.Equal(1, _calendar.Calls);
        Assert.Equal(2026, _calendar.LastYear);
        Assert.Equal("PL", _calendar.LastCountry);
    }

    [Fact]
    public async Task CheckDeadline_NotOnHoliday_ReturnsFalse()
    {
        _calendar.Holidays = [new(new DateOnly(2026, 12, 25), "Święto", "PL")];

        var result = await _service.CheckDeadlineAsync(7, CancellationToken.None);

        Assert.NotNull(result);
        Assert.False(result.IsHoliday);
        Assert.Null(result.HolidayName);
    }

    [Fact]
    public async Task CheckDeadline_WithoutDueDate_SkipsCalendar()
    {
        _tasks.StoredTask = _tasks.StoredTask! with { DueDate = null };
        _calendar.Failure = CalendarFailure.Unavailable;

        var result = await _service.CheckDeadlineAsync(7, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("NoDueDate", result.Status);
        Assert.Null(result.IsHoliday);
        Assert.Equal(0, _calendar.Calls);
    }

    [Fact]
    public async Task CheckDeadline_MissingTask_SkipsCalendar()
    {
        _tasks.StoredTask = null;

        var result = await _service.CheckDeadlineAsync(7, CancellationToken.None);

        Assert.Null(result);
        Assert.Equal(0, _calendar.Calls);
    }

    [Fact]
    public async Task CheckDeadline_CalendarFailure_PropagatesFailure()
    {
        _calendar.Failure = CalendarFailure.RateLimited;

        var error = await Assert.ThrowsAsync<CalendarException>(() =>
            _service.CheckDeadlineAsync(7, CancellationToken.None));

        Assert.Equal(CalendarFailure.RateLimited, error.Failure);
    }

    [Fact]
    public async Task CheckDeadline_PassesCancellationToken()
    {
        using var cancellation = new CancellationTokenSource();

        await _service.CheckDeadlineAsync(7, cancellation.Token);

        Assert.Equal(cancellation.Token, _calendar.LastToken);
    }
}
