# Temat 8. Sprawdzenie kalendarza

Wymagania: .NET SDK 10 i Python 3. Polecenia dotyczą katalogu z TaskFlow.sln.

## Start API

```bash
python3 scripts/przygotuj_tokeny.py
dotnet run --project TaskFlow.Api
```

API działa na http://127.0.0.1:5182. Tokeny z `.local/tokens.json` są ważne 30 minut. Pozostałe operacje zadań działają także bez kalendarza; brak połączenia przy sprawdzaniu terminu daje 503.

## Sprawdzenie automatyczne

W drugim terminalu:

```bash
python3 laboratoria/08-integracja/sprawdz_integracje.py
```

Skrypt uruchamia mock na porcie 5190, zmienia scenariusze i zatrzymuje go na końcu. Wymaga wolnego portu, UseStub=false i timeoutu 5 sekund.

Oczekiwany wynik: 35 poprawnych odpowiedzi HTTP. Próby timeoutu zajmują łącznie około 10 sekund. Skrypt tworzy trzy zadania i usuwa je na końcu. Sprawdza też brak JWT w żądaniach do kalendarza.

## Próba ręczna

Zamiast sprawdzenia automatycznego, w drugim terminalu:

```bash
python3 laboratoria/08-integracja/mock_calendar.py
```

Swagger UI: http://127.0.0.1:5182/swagger. Profil Manager pozwala utworzyć zadanie z terminem:

```json
{
  "title": "Sprawdzenie święta",
  "projectId": 1,
  "dueDate": "2026-01-01T10:00:00Z"
}
```

GET /api/tasks/{id}/deadline-info dla identyfikatora z odpowiedzi zwraca isHoliday=true i source=Http. Kalendarz używa daty UTC zadania.

Po zatrzymaniu mocka przez Control+C dostępna jest próba limitu dostawcy:

```bash
python3 laboratoria/08-integracja/mock_calendar.py --scenario rate-limit
```

Odczyt deadline-info zwraca wtedy 503 i CALENDAR_RATE_LIMITED. Inne scenariusze: not-found, server-error, unavailable, timeout, slow-body, invalid-json, invalid-data, empty, null i redirect. DELETE usuwa zadanie utworzone do próby.

## Tryb Stub

Po zatrzymaniu API i mocka:

```bash
dotnet run --project TaskFlow.Api -- --ExternalServices:Calendar:UseStub=true
```

Stub zwraca testowe święta dla 1 stycznia i 25 grudnia, z source=Stub. Nie wymaga serwera HTTP. Start bez tej opcji przywraca klienta HTTP.

## Logi

traceId w Problem Details wskazuje wpis z polami Operation, UpstreamStatus, Failure i ElapsedMs. Scope zawiera TraceId. JWT i treść błędu dostawcy są pomijane w logach.

Mock i Stub służą do demonstracji integracji. Nie obejmują weekendów ani pełnej listy świąt.
