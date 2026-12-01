using Microsoft.Extensions.Options;
using TaskFlow.Api.Dtos;
using TaskFlow.Api.Integrations.Calendar;

namespace TaskFlow.Api.Services;

public class CalendarService
{
    private readonly ITaskService _tasks;
    private readonly IExternalCalendarClient _calendar;
    private readonly CalendarOptions _options;

    public CalendarService(ITaskService tasks, IExternalCalendarClient calendar, IOptions<CalendarOptions> options)
    {
        _tasks = tasks;
        _calendar = calendar;
        _options = options.Value;
    }

    public async Task<DeadlineInfoResponse?> CheckDeadlineAsync(int id, CancellationToken cancellationToken)
    {
        var task = await _tasks.GetByIdAsync(id, cancellationToken);
        if (task is null)
            return null;
        var source = _options.UseStub ? "Stub" : "Http";
        if (task.DueDate is null)
            return new(id, null, null, null, _options.CountryCode, source, "NoDueDate");

        var date = DateOnly.FromDateTime(task.DueDate.Value);
        var holidays = await _calendar.GetHolidaysAsync(date.Year, _options.CountryCode, cancellationToken);
        var holiday = holidays.FirstOrDefault(item => item.Date == date);
        return new(id, date, holiday is not null, holiday?.Name, _options.CountryCode, source, "Checked");
    }
}
