# Architektura i przepływ danych

## Po co taki podział

TaskFlow jest jednym projektem ASP.NET Core z czytelnymi katalogami. Drugi projekt zawiera testy. Nie dodawałem mikroserwisów ani Repository do prostych zapytań EF.

```mermaid
flowchart LR
    Klient[Swagger lub skrypt HTTP] --> Potok[JWT, autoryzacja, błędy i logi]
    Potok --> Endpointy[Minimal API lub kontroler]
    Endpointy --> Usluga[ITaskService / TaskService]
    Usluga --> Walidacja[TaskRequestValidator]
    Usluga --> Priorytet[ITaskPriorityStrategy]
    Usluga --> EF[AppDbContext]
    EF --> Baza[(SQLite)]
    Endpointy --> Kalendarz[CalendarService]
    Kalendarz --> Usluga
    Kalendarz --> KlientAPI[IExternalCalendarClient]
    KlientAPI --> HTTP[HTTP albo jawny Stub]
```

## Przykład utworzenia zadania

1. Klient wysyła CreateTaskRequest do POST /api/tasks z ważnym JWT.
2. Potok sprawdza uwierzytelnienie. Bez tokenu jest 401.
3. Endpoint przekazuje DTO do ITaskService.
4. TaskService wywołuje walidator i sprawdza projekt.
5. AppDbContext zapisuje TaskItem przez SaveChangesAsync.
6. Usługa tworzy TaskResponse. Strategia oblicza priorytet, który nie jest osobną kolumną.
7. Endpoint zwraca 201, DTO i Location.

Usługa nie zwraca obiektów Results ani numerów HTTP. TaskServiceResult opisuje wynik, a endpoint dobiera odpowiedź 400, 404 lub 409.

## Model

```mermaid
erDiagram
    Project ||--o{ TaskItem : zawiera
    TaskItem ||--o{ Comment : ma
    Project {
        int Id PK
        string Name
        bool IsArchived
    }
    TaskItem {
        int Id PK
        string Title
        string Status
        datetime DueDate
        int ProjectId FK
    }
    Comment {
        int Id PK
        string Content
        int TaskItemId FK
    }
```

DueDate jest opcjonalny. ProjectId i TaskItemId są wymaganymi kluczami obcymi. Usuwanie projektu z zadaniami jest blokowane przez Restrict. Usunięcie zadania usuwa jego komentarze przez Cascade. Migracja tworzy tabele i dane przykładowe.

## DI, bezpieczeństwo i błędy

TaskService i AppDbContext są Scoped. Bezstanowa strategia priorytetu jest Singleton. Klient HTTP powstaje przez IHttpClientFactory. W demo IExternalCalendarClient ma implementację Stub wybraną jawnie przez konfigurację.

JWT potwierdza tożsamość. DELETE wymaga Manager lub Admin. Edycja, zmiana statusu i reopen wymagają permission=tasks.write. Sama rola Admin bez tego claim nie wystarcza do operacji objętych polityką. Dane nie mają właścicieli i pozostają wspólne.

Oczekiwany błąd biznesowy trafia do TaskServiceResult. Nieoczekiwany wyjątek obsługuje globalny handler. Problem Details zawiera status, errorCode i traceId zgodny z X-Trace-Id. Logi zapisują pola, identyfikatory i typ błędu, bez tokenu oraz treści zadania.

## Async i weryfikacja

EF i HttpClient korzystają z await i CancellationToken. To pozwala nie blokować wątku podczas I/O. Nie oznacza automatycznie szybszego wykonania pojedynczego zapytania.

Unit sprawdza reguły i kontrolowane zależności. Service sprawdza współpracę z SQLite w pamięci. Api sprawdza cały potok przez TestServer. CI kompiluje, uruchamia testy, kontroluje format, buduje obraz i wykonuje próbę kontenera.

Najłatwiej prześledzić przepływ w TaskEndpoints, TaskService, TaskRequestValidator i AppDbContext. Sprawdznie samego diagramu nie zastępuje odczytania tych metod.
