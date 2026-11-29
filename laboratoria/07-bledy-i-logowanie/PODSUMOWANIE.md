# Temat 7 - obsługa błędów i logowanie

Kacper Nowakowski
Programowanie zaawansowane, laboratorium

## Adresy

- Repozytorium: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper
- Pull request: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/8
- Branch: `feature/error-handling-logging`

## Mechanizm

Dodałem centralny `ApiExceptionHandler` oraz wspólną klasę `ApiProblems`. Błędy w Minimal API i kontrolerze mają format Problem Details z Content-Type `application/problem+json`. Puste odpowiedzi błędów, np. 401 lub brak trasy, uzupełnia `UseStatusCodePages`.

Niepoprawny JSON i parametry trafiają do handlera jako `BadHttpRequestException`. Błędy walidacji, brak zasobu i konflikty biznesowe pozostają zwykłymi wynikami usługi. Inne wyjątki dają 500. Nie trzeba dodawać try/catch do każdego endpointu.

| Status | Przykład | errorCode |
| --- | --- | --- |
| 400 | Brak danych, błędny JSON | INVALID_REQUEST |
| 400 | Pusty tytuł | INVALID_TASK_DATA |
| 401 | Brak ważnego tokenu | UNAUTHORIZED |
| 403 | Brak roli lub uprawnienia | FORBIDDEN |
| 404 | Brak zadania lub projektu | TASK_NOT_FOUND / PROJECT_NOT_FOUND |
| 409 | Próba cofnięcia Done | TASK_ALREADY_COMPLETED |
| 409 | Reopen zadania, które nie jest Done | TASK_NOT_COMPLETED |
| 409 | Projekt archiwalny | PROJECT_ARCHIVED |
| 500 | Nieoczekiwany wyjątek lub awaria bazy | INTERNAL_ERROR |

Osobne kody mają także błędny filtr, brak trasy, niewłaściwa metoda i typ danych. Pełne zestawienie jest w README.

## Kontrolowany wyjątek

`GET /api/diagnostics/error` celowo rzuca `InvalidOperationException`. Jest dostępny tylko w Development po uruchomieniu z `--ErrorDemo=true` i wymaga roli Admin. Bez tej opcji nie jest rejestrowany. W Production pozostaje niedostępny nawet przy podaniu flagi.

## Przykładowa odpowiedź Problem Details

Poniższa odpowiedź pochodzi ze sprawdzenia kontrolowanego wyjątku. traceId zmienia się przy każdym żądaniu.

```json
{
  "type": "urn:taskflow:error:INTERNAL_ERROR",
  "title": "Internal Server Error",
  "status": 500,
  "detail": "Nie udało się przetworzyć żądania. Podaj traceId przy zgłoszeniu błędu.",
  "instance": "/api/diagnostics/error",
  "errorCode": "INTERNAL_ERROR",
  "traceId": "0HNQE1VL6OUCQ:00000001"
}
```

## Logi i diagnostyka

`ILogger<TaskService>` zapisuje utworzenie, zmianę statusu i usunięcie zadania jako Information. Próba cofnięcia Done jest Warning. Globalny handler zapisuje nieoczekiwane wyjątki jako Error. Logi konsoli mają format JSON i nazwane pola, np. TaskId, PreviousStatus, Status, ExceptionType oraz TraceId.

Klient przekazuje traceId z odpowiedzi. W logu wyszukuję ten sam identyfikator. Sprawdzam kod błędu, trasę, status HTTP, typ wyjątku i stos wywołań. Dla tego przykładu identyfikator to `0HNQE1VL6OUCQ:00000001`.

Treść requestu, query string, tokeny i klucz JWT nie są zapisywane przez dodany mechanizm. Nie zapisuję też Exception.Message ani całego obiektu wyjątku. Surowe logi EF Core są wyłączone, a awaria bazy jest zapisywana bezpiecznie przez handler. Dostęp do logów powinien mieć tylko administrator. Pliki robocze są w ignorowanym `.local`.

## Sprawdzenie

29 listopada 2026 wykonano:

- Kompilację Release z `--warnaserror`: 0 błędów i 0 ostrzeżeń.
- 34 żądania ze skryptu `sprawdz_bledy.py`, w tym 400, 404, 409 i dwa 500.
- Kontrolę zgodności traceId w treści, nagłówku i logach oraz nazwanych pól zmiany statusu.
- Próby z testowymi danymi w body i query string. Nie znalazły się w odpowiedzi ani w logu. Tokeny również nie trafiły do logów.
- 91 prób regresji CRUD, filtrów i obu podejść API oraz 61 prób JWT, ról, polityki i dokumentacji.
- 9 żądań w osobnej instancji Production, w tym awarię testowej bazy. Oba podejścia zwróciły bezpieczne 500.
- Demonstrację CRUD i zgodność modelu z migracją.

Baza użytkowa zachowała jeden projekt, dwa zadania i komentarz. Nie zmieniałem schematu ani migracji. Instrukcjia uruchomienia testu i analizy logu jest w `laboratoria/07-bledy-i-logowanie/SPRAWDZENIE.md`.
