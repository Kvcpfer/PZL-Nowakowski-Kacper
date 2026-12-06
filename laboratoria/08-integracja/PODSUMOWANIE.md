# Temat 8 - integracja z kalendarzem

Kacper Nowakowski
Programowanie zaawansowane, laboratorium

Repozytorium: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper
Pull request: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/9
Branch: `feature/external-api-integration`

## Usługa

TaskFlow sprawdza, czy termin zadania wypada w święto. Wykorzystałem symulowane API kalendarza działające jako osobny proces HTTP na porcie 5190. API zwraca holiday_date, holiday_name i country_code. Dane są testowe, zawierają 1 stycznia i 25 grudnia. Nie wymagają prywatnych danych ani klucza API. Nie jest to pełny kalendarz świąt ani sprawdzenie weekendów.

```text
GET /api/tasks/{id}/deadline-info
  -> CalendarService
  -> IExternalCalendarClient
  -> ExternalCalendarClient + IHttpClientFactory
  -> GET /holidays/{year}/{countryCode}
```

Endpoint wymaga JWT, także dla roli User. Odczytuje dane zadania przez ITaskService. Nie zmienia terminu, statusu ani bazy. Dla zadania bez terminu zwraca NoDueDate i nie odpytuje kalendarza. Pole Source rozróżnia Http i Stub.

## Implementacja

Typed client ma BaseAddress i timeout z konfiguracji. Domyślnie jest to `http://127.0.0.1:5190/` oraz 5 sekund. Ustawienia są sprawdzane przy starcie. CancellationToken przechodzi od endpointu przez usługę do SendAsync i odczytu JSON. Anulowanie użytkownika nie jest zamieniane na timeout.

DTO zewnętrzne jest osobne od własnego HolidayInfo. Klient sprawdza null, datę, rok, kraj i nazwę. Błędy integracji trafiają jako CalendarException do globalnego handlera z Tematu 7. Zachowałem Problem Details, errorCode i traceId. Logi mają nazwane pola operacji, statusu dostawcy, przyczyny oraz czasu. Nie zapisują treści odpowiedzi ani danych uwierzytelniających.

Dostępny jest StubExternalCalendarClient zwracający dane bez HTTP. Włącza go konfiguracja UseStub=true. Nie jest włączany automatycznie po awarii. Przy awarii odczyt zwraca kontrolowany problem, a tworzenie i edycja zadań pozostają dostępne. Nie dodałem automatycznych retry ani cache.

## Tabela przetestowanych scenariuszy

| Scenariusz | Oczekiwany wynik | Wynik |
| --- | --- | --- |
| Poprawne 200, termin 1 stycznia | 200, IsHoliday=true, nazwa święta | OK |
| Poprawne 200, termin 2 lutego | 200, IsHoliday=false | OK |
| Brak terminu | 200 NoDueDate, brak żądania HTTP | OK |
| Brak zadania | 404 TASK_NOT_FOUND, brak żądania HTTP | OK |
| Brak JWT | 401, brak żądania do dostawcy | OK |
| Dostawca zwraca 404 | 404 CALENDAR_NOT_FOUND | OK |
| Dostawca zwraca 429 | 503 CALENDAR_RATE_LIMITED, bez retry | OK |
| Dostawca zwraca 500 lub 503 | 503 CALENDAR_UNAVAILABLE | OK |
| Dostawca jest wyłączony | 503 CALENDAR_UNAVAILABLE | OK |
| Błędny JSON, data lub null | 502 CALENDAR_INVALID_RESPONSE | OK |
| Pusta lista świąt | 200, IsHoliday=false | OK |
| Przekierowanie dostawcy | 502, brak automatycznego podążania | OK |
| Brak odpowiedzi przed timeoutem | 504 CALENDAR_TIMEOUT | OK |
| Nagłówki przychodzą, ale body czeka | 504 CALENDAR_TIMEOUT | OK |
| Użytkownik przerywa żądanie | Anulowanie integracji, bez zamiany na timeout | OK |
| Tryb Stub, usługa HTTP wyłączona | 200, Source=Stub | OK |

## Weryfikacja

1 grudnia 2026 kompilacja Release z --warnaserror przeszła bez błędów i ostrzeżeń. Skrypt sprawdz_integracje.py wykonał 35 żądań. Osobny program sprawdził 20 przypadków mappingu, błędów, timeoutu i anulowania. Tryb Stub potwierdziłem w 11 żądaniach na osobnej bazie, bez działającej usługi HTTP.

Sprawdziłem rzeczywiste przerwanie żądania HTTP: integracja została anulowana, a inne żądanie aplikacji nie czekało na kalendarz. Logi miały status dostawcy, czas i TraceId w scope. JWT i surowy komunikat dostawcy nie znalazły się w logach ani odpowiedziach. Mock potwierdził też brak Authorization w żądaniach od klienta kalendarza.

Przeszło 91 wcześniejszych prób API, 61 prób JWT i dokumentacji oraz 34 próby błędów z Tematu 7. Demonstracja CRUD nadal działa. Model jest zgodny z migracją. Nie dodałem tabel ani kolumn. Dane przykładowe zachowałem.

Instrukcja uruchomienia mocka, trybu Stub i sprawdzenia jest w `laboratoria/08-integracja/SPRAWDZENIE.md`. README ma sekcję Integracja z usługą zewnętrzną.
