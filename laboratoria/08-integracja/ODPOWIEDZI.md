# Temat 8 - ćwiczenia utrwalające

Kacper Nowakowski

Repozytorium: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper
Pull request: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/9
Branch: `feature/external-api-integration`

## 1. Async czy nie?

| Operacja | Async | Uzasadnienie |
| --- | --- | --- |
| Pobranie danych z API | Tak | Oczekiwanie na sieć |
| Odczyt bazy | Tak | Oczekiwanie na bazę |
| Dodanie dwóch liczb | Nie | Krótka operacja obliczeniowa |
| Zapis pliku | Tak | Operacja wejścia i wyjścia |
| Request HTTP | Tak | Oczekiwanie na zewnętrzny system |

Async nie przyspiesza samej usługi zewnętrznej. Pozwala zwolnić wątek na czas oczekiwania. Nie trzeba opakowywać HTTP w Task.Run.

## 2. CancellationToken

```text
Controller / Minimal API
  -> Service
  -> IExternalCalendarClient
  -> HttpClient.SendAsync
  -> odczyt JSON
```

Każda metoda przyjmuje CancellationToken i przekazuje go dalej. Nie tworzy nowego, niezależnego tokenu w środku tego przepływu. W TaskFlow jest to endpoint deadline-info, CalendarService i ExternalCalendarClient. Przerwanie żądania anuluje oczekiwanie na kalendarz. Timeout klienta ogranicza oczekiwanie także wtedy, gdy użytkownik niczego nie anuluje.

## 3. DTO i własny model

```csharp
public class HolidayApiResponse
{
    [JsonPropertyName("holiday_date")]
    public string? Date { get; set; }

    [JsonPropertyName("holiday_name")]
    public string? Name { get; set; }

    [JsonPropertyName("country_code")]
    public string? CountryCode { get; set; }
}

public record HolidayInfo(DateOnly Date, string Name, string CountryCode);
```

Atrybuty pochodzą z System.Text.Json.Serialization. DTO dopuszcza brakujące pola, żeby je wykryć podczas walidacji. Mapping sprawdza datę w formacie yyyy-MM-dd, zgodność roku i kraju oraz niepustą nazwę o długości do 200 znaków. Własny model nie zależy od nazw pól dostawcy i nie jest zapisywany jako encja EF.

## 4. Statusy

| Wynik dostawcy | Reakcja |
| --- | --- |
| 200 | Walidacja JSON, mapping i odczyt święta |
| 404 | 404 CALENDAR_NOT_FOUND, brak kalendarza dla roku i kraju |
| 429 | 503 CALENDAR_RATE_LIMITED, informacja o chwilowym ograniczeniu dostawcy |
| 503 | 503 CALENDAR_UNAVAILABLE, kontrolowany komunikat |
| Timeout | 504 CALENDAR_TIMEOUT, zakończenie oczekiwania |

429 dostawcy nie oznacza, że użytkownik przekroczył limit samego TaskFlow. W tej integracji zwracam 503 opisujące chwilowy brak możliwości sprawdzenia kalendarza. Zewnętrzny błąd nie jest kopiowany do odpowiedzi.

## 5. Retry

| Przypadek | Ocena |
| --- | --- |
| GET zakończony 503 | Można ponowić ograniczoną liczbę razy z opóźnieniem |
| POST zakończony timeoutem | Wymaga ustalenia, czy zapis już nastąpił, np. przez klucz idempotencji |
| GET zakończony 400 | Trzeba poprawić dane żądania |
| GET z przejściowym błędem sieci | Można rozważyć ograniczone ponowienie |

Obecny klient nie wykonuje automatycznych ponowień. Jedno wywołanie daje najwyżej jedno żądanie HTTP. Przy 429 nie obciąża dalej dostawcy, a użytkownik otrzymuje informacjie o możliwości ponownej próby później.
