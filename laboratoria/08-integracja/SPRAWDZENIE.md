# Jak uruchomić integrację kalendarza

Polecenia wykonuj w katalogu repozytorium `03-repozytorium-github`. Potrzebujesz .NET SDK 10 i Python 3, które są już przygotowane na tym Macu.

## 1. Przygotuj tokeny

```bash
python3 scripts/przygotuj_tokeny.py
```

Plik .local/tokens.json zawiera profile User, Manager i Admin. Tokeny są ważne 30 minut i nie trafiają do Git. Skrypt sprawdzający czyta je sam.

## 2. Uruchom aplikację

```bash
dotnet run --project TaskFlow.Api
```

Aplikacja działa na `http://127.0.0.1:5182`. Kalendarz jest opcjonalny. Gdy nie działa, pozostałe operacje zadań są dostępne, a sprawdzenie terminu zwraca kontrolowane 503.

## 3. Wykonaj automatyczne sprawdzenie

W drugim terminalu, w katalogu repozytorium:

```bash
python3 laboratoria/08-integracja/sprawdz_integracje.py
```

Skrypt sam uruchamia mock na porcie 5190, zmienia scenariusze i zatrzymuje go na końcu. Ten port musi być wolny. Nie uruchamiaj wcześniej osobnego mocka. API powinno korzystać z domyślnych ustawień, czyli UseStub=false i timeoutu 5 sekund.

Oczekiwany wynik to 35 poprawnych odpowiedzi HTTP. Dwa testy timeoutu zajmują łącznie około 10 sekund. Skrypt tworzy trzy zadania i usuwa je na końcu. Nie zmienia istniejących zadań. Sprawdza także brak JWT w żądaniach do kalendarza.

Jeżeli poprawny token daje 401, powtórz krok 1 i uruchom ponownie API. Jeżeli port 5190 jest zajęty przez ręcznie uruchomiony mock, zatrzymaj go przez Control+C.

## 4. Sprawdź ręcznie w Swaggerze

Zamiast skryptu sprawdzającego uruchom w drugim terminalu:

```bash
python3 laboratoria/08-integracja/mock_calendar.py
```

Otwórz `http://127.0.0.1:5182/swagger`. W Authorize wklej sam token Manager z lokalnego pliku i zatwierdź przez Apply credentials. Utwórz własne zadanie przez POST /api/tasks:

```json
{
  "title": "Sprawdzenie święta",
  "projectId": 1,
  "dueDate": "2026-01-01T10:00:00Z"
}
```

Z odpowiedzi skopiuj ID. W sekcji Kalendarz wywołaj GET /api/tasks/{id}/deadline-info z tym ID. Oczekuj IsHoliday=true, Source=Http i testowej nazwy święta. JSON używa małych początkowych liter, np. isHoliday i source. Termin jest sprawdzany według daty UTC zapisanej w zadaniu.

Żeby sprawdzić awarię, zatrzymaj mock i uruchom go ponownie z opcją:

```bash
python3 laboratoria/08-integracja/mock_calendar.py --scenario rate-limit
```

Ponowny odczyt deadline-info da 503 i CALENDAR_RATE_LIMITED. Dostępne są też scenariusze not-found, server-error, unavailable, timeout, slow-body, invalid-json, invalid-data, empty, null i redirect. Na końcu usuń wyłącznie własne zadanie przez DELETE.

## 5. Uruchom tryb bez sieci

Zatrzymaj API i mock przez Control+C. Uruchom:

```bash
dotnet run --project TaskFlow.Api -- --ExternalServices:Calendar:UseStub=true
```

Ten sam odczyt dla nowego zadania z terminem 1 stycznia zwróci święto i Source=Stub. Serwer HTTP kalendarza nie jest potrzebny. Stub zawiera te same dwa święta testowe. Żeby wrócić do HTTP, zatrzymaj API i uruchom je bez tej opcji.

## 6. Odczytaj log błędu

Problem Details zawiera errorCode i traceId. W logach terminala wyszukaj ten traceId. Wpis kalendarza ma pola Operation, UpstreamStatus, Failure i ElapsedMs, a scope zawiera TraceId. Dla sukcesu nie ma Failure. JWT, treść błędu dostawcy i cały adres konfiguracji nie są logowane.

Sprawdzenie kalendarza nie obejmuje weekendów ani pełnego kalendarza świąt. Jest to integracja demonstracyjna do ćwiczenia HTTP, async i obsługi awarii.
