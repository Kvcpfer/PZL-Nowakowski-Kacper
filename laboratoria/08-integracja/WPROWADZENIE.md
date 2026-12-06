# Temat 8 - ćwiczenie wprowadzające

Kacper Nowakowski

Repozytorium: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper
Pull request: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/9
Branch: `feature/external-api-integration`

## Wykonanie

1. Utworzyłem branch `feature/external-api-integration`.
2. Interfejs `IExternalCalendarClient` udostępnia `GetHolidaysAsync(year, countryCode, cancellationToken)`.
3. `HolidayApiResponse` opisuje zewnętrzne pola holiday_date, holiday_name i country_code.
4. `ExternalCalendarClient` otrzymuje HttpClient oraz ILogger przez konstruktor.
5. Rejestracja typed client przez AddHttpClient korzysta z IHttpClientFactory. Konfiguracja zawiera BaseAddress i timeout 5 sekund.
6. Klient wykonuje asynchroniczny GET `/holidays/{year}/{countryCode}`. Nie używa .Result ani .Wait().
7. Sprawdza datę, rok, kraj oraz nazwę. Mapuje DTO na własny `HolidayInfo` z DateOnly.
8. Token anulowania jest przekazywany przez endpoint, CalendarService i klienta do SendAsync oraz odczytu JSON.
9. Timeout obejmuje również oczekiwanie na treść odpowiedzi. Anulowanie przez użytkownika jest rozpoznawane osobno.
10. Obsłużono 404, 429, 500/503, brak połączenia, błędny JSON i timeout. API zwraca Problem Details z errorCode i traceId.
11. Log strukturalny zawiera operację, status dostawcy, czas i przyczynę błędu. Nie zawiera JWT ani treści odpowiedzi dostawcy.
12. Dodałem stub klienta bez HTTP oraz osobny mock serwera HTTP w Pythonie.

## Użycie w TaskFlow

`GET /api/tasks/{id}/deadline-info` wymaga JWT. CalendarService odczytuje zadanie i sprawdza jego termin. Odczyt nie zmienia zadania. Brak terminu daje NoDueDate bez wywołania kalendarza.

Mock i stub zawierają tylko dwa święta testowe: 1 stycznia i 25 grudnia. Nie jest to pełny kalendarz dni wolnych.

Sprawdzenie objęło 35 odpowiedzi HTTP integracji, 20 przypadków klienta i 11 odpowiedzi trybu stub. Dokładne polecenia są w `laboratoria/08-integracja/SPRAWDZENIE.md`.
