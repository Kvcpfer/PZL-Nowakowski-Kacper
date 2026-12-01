namespace TaskFlow.Api.Integrations.Calendar;

public class CalendarOptions
{
    public const string Section = "ExternalServices:Calendar";
    public string BaseUrl { get; set; } = "http://127.0.0.1:5190/";
    public int TimeoutSeconds { get; set; } = 5;
    public string CountryCode { get; set; } = "PL";
    public bool UseStub { get; set; }
}
