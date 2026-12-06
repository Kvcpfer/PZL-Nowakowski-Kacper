# Temat 7 - ćwiczenie wprowadzające

Kacper Nowakowski

Repozytorium: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper
Pull request: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/8
Branch: `feature/error-handling-logging`

## Wykonanie

1. Utworzyłem branch dla obsługi błędów i logowania.
2. Dodałem `ApiExceptionHandler`, zarejestrowany przez `AddExceptionHandler` i uruchamiany przez `UseExceptionHandler`.
3. Wspólna klasa `ApiProblems` tworzy Problem Details. Odpowiedź zawiera type, title, status, detail, instance, errorCode i traceId.
4. Brak zadania daje 404 z kodem `TASK_NOT_FOUND`. Dotyczy to Minimal API, aliasu i kontrolera.
5. Próba zmiany Done na Todo lub InProgress daje 409 z kodem `TASK_ALREADY_COMPLETED`. Zmiana nie jest zapisywana. Osobna operacja reopen nadal działa.
6. Kontrolowany wyjątek jest pod `GET /api/diagnostics/error`. Endpoint wymaga Development, opcji `ErrorDemo=true` i roli Admin. Zwraca 500 z ogólnym komunikatem.
7. `TaskService` otrzymuje `ILogger<TaskService>` przez konstruktor.
8. Zmiana statusu ma nazwane pola TaskId, PreviousStatus i Status. Information opisuje udaną operację, Warning konflikt, a Error nieoczekiwany wyjątek.
9. traceId z odpowiedzi jest zgodne z nagłówkiem `X-Trace-Id` i identyfikatorem w logu. Pochodzi z `HttpContext.TraceIdentifier`.
10. Sprawdziłem 400, 404, 409, 500, odrzucenie dostępu oraz logi. Skrypt wykonuje 34 żądania i usuwa własne zadanie testowe.

## Uruchomienie testu

W katalogu repozytorium:

```bash
python3 scripts/przygotuj_tokeny.py
dotnet run --project TaskFlow.Api -- --ErrorDemo=true
```

W drugim terminalu, w tym samym katalogu:

```bash
python3 laboratoria/07-bledy-i-logowanie/sprawdz_bledy.py
```

Sprawdzenie kończy się komunikatem o 34 poprawnych odpowiedziach HTTP. Przykład błędu 500 jest zapisywany lokalnie w `.local/problem-500.json`.
