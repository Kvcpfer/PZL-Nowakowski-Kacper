namespace TaskFlow.Api.Dtos;

public record DeadlineInfoResponse(int TaskId, DateOnly? Date, bool? IsHoliday,
    string? HolidayName, string CountryCode, string Source, string Status);
