using System.Text.Json.Serialization;

namespace TaskFlow.Api.Integrations.Calendar;

public class HolidayApiResponse
{
    [JsonPropertyName("holiday_date")]
    public string? Date { get; set; }

    [JsonPropertyName("holiday_name")]
    public string? Name { get; set; }

    [JsonPropertyName("country_code")]
    public string? CountryCode { get; set; }
}
