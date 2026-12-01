using Microsoft.Extensions.Options;
using TaskFlow.Api.Services;

namespace TaskFlow.Api.Integrations.Calendar;

public static class CalendarRegistration
{
    public static void AddCalendarIntegration(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<CalendarOptions>().Bind(configuration.GetSection(CalendarOptions.Section))
            .Validate(options => Uri.TryCreate(options.BaseUrl, UriKind.Absolute, out var uri)
                && (uri.Scheme == "http" || uri.Scheme == "https") && uri.UserInfo == ""
                && uri.Query == "" && uri.Fragment == "" && options.BaseUrl.EndsWith('/'),
                "Kalendarz wymaga adresu HTTP lub HTTPS zakończonego /, bez danych logowania i query string.")
            .Validate(options => options.TimeoutSeconds is >= 1 and <= 30, "Timeout kalendarza musi wynosić od 1 do 30 sekund.")
            .Validate(options => options.CountryCode is { Length: 2 }
                && options.CountryCode.All(c => c is >= 'A' and <= 'Z'), "Kod kraju wymaga dwóch wielkich liter.")
            .ValidateOnStart();

        if (configuration.GetValue<bool>(CalendarOptions.Section + ":UseStub"))
            services.AddTransient<IExternalCalendarClient, StubExternalCalendarClient>();
        else
            services.AddHttpClient<IExternalCalendarClient, ExternalCalendarClient>((provider, client) =>
            {
                var options = provider.GetRequiredService<IOptions<CalendarOptions>>().Value;
                client.BaseAddress = new Uri(options.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
                client.MaxResponseContentBufferSize = 1024 * 1024;
            }).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
            {
                AllowAutoRedirect = false,
                UseCookies = false
            }).RemoveAllLoggers();

        services.AddScoped<CalendarService>();
    }
}
