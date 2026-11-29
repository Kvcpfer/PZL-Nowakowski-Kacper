# Temat 7 - ćwiczenia utrwalające

Kacper Nowakowski

Repozytorium: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper
Pull request: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/8

## 1. Dobierz status

| Sytuacja | Status | Powód |
| --- | --- | --- |
| Pusty request, gdy wymagane jest body | 400 Bad Request | Brak wymaganych danych |
| Nieistniejące zadanie | 404 Not Found | Zasób o tym ID nie istnieje |
| Niedozwolona zmiana statusu | 409 Conflict | Operacja koliduje ze stanem zadania |
| Nieoczekiwany wyjątek | 500 Internal Server Error | Techniczny błąd po stronie serwera |

## 2. Dobierz poziom logu

| Zdarzenie | Poziom |
| --- | --- |
| Aplikacja wystartowała | Information |
| Użytkownik podał nietypowy parametr | Warning |
| Połączenie z bazą nie powiodło się | Error |
| System utracił krytyczny komponent | Critical |

Critical oznacza poważną awarię systemu. Zwykły błędny parametr nie powinien mieć takiego poziomu. Pojedynczy brak zadania może być zapisany jako Information, bo nie oznacza awarii.

## 3. Bezpieczny komunikat

Zamiast informacji o błędzie logowania użytkownika sa na dbserver01 klient otrzymuje:

> Nie udało się przetworzyć żądania. Podaj traceId przy zgłoszeniu błędu.

Nie ujawniam nazwy serwera, loginu, SQL ani stosu wywołań. Log techniczny zawiera typ wyjątku i stos, ale pomija treść wyjątku, która też może zawierać poufne dane.

## 4. Structured logging

```csharp
logger.LogInformation("Task {TaskId} changed to {Status}", id, status);
```

TaskId i Status pozostają osobnymi polami. W aplikacji dodatkowo zapisuję PreviousStatus, żeby było wiadomo, z jakiego stanu nastąpiła zmiana.

## 5. Problem Details dla TASK_ALREADY_COMPLETED

```json
{
  "type": "urn:taskflow:error:TASK_ALREADY_COMPLETED",
  "title": "Conflict",
  "status": 409,
  "detail": "Użyj osobnej operacji ponownego otwarcia zadania.",
  "instance": "/api/tasks/17/status",
  "errorCode": "TASK_ALREADY_COMPLETED",
  "traceId": "przyklad-409"
}
```

ID 17 i traceId są przykładowe. Rzeczywisty identyfikator jest nadawany dla konkretnego żądania. Klient może na podstawie errorCode zaproponować osobne otwarcie zadania. Odpowiedz ma Content-Type `application/problem+json`.
