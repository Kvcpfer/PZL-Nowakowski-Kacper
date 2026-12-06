# TaskFlow

API do obsługi zadań w projektach. Projekt rozwijałem w kolejnych tematach laboratorium z programowania zaawansowanego.

Zadanie można utworzyć, odczytać, zmienić, zakończyć, ponownie otworzyć i usunąć. Lista obsługuje filtry, a osobna operacja sprawdza termin w demonstracyjnym kalendarzu. Aplikacja ma Swagger UI, bez osobnego frontendu.

Autor: Kacper Nowakowski. Projekt indywidualny.

## Wymagania

- .NET SDK zgodny z global.json: 10.0.404.
- Python 3 do skryptów demonstracyjnych.
- Docker z Compose do wariantu kontenerowego.

Używam C#, ASP.NET Core, EF Core, SQLite i xUnit. Projekt działa natywnie na macOS.

## Uruchomienie demo

Z katalogu repozytorium:

```bash
dotnet restore TaskFlow.sln
./Demo-TaskFlow.command
```

Skrypt uruchamia Development na http://127.0.0.1:5182. Tworzy lokalne tokeny na 30 minut, wybiera kalendarz Stub i osobną bazę `.local/demo/taskflow.db`.

Swagger: http://127.0.0.1:5182/swagger.

W drugim terminalu, z tego samego katalogu:

```bash
python3 scripts/demo_final.py
```

Oczekiwany wynik to 15 odpowiedzi zgodnych z oczekiwaniem. Skrypt tworzy własne zadanie, wykonuje CRUD, sprawdza 401, 403 i 409, a potem je usuwa. Control+C w pierwszym terminalu zatrzymuje API.

Zwykły start ze standardową bazą:

```bash
python3 scripts/przygotuj_tokeny.py
dotnet run --project TaskFlow.Api
```

Przy zwykłym starcie sprawdzenie terminu wymaga lokalnego mocka kalendarza na 5190. Można go uruchomić przez `python3 laboratoria/08-integracja/mock_calendar.py`. Pozostałe operacje API działają bez niego. Tryb bez HTTP wybiera `--ExternalServices:Calendar:UseStub=true`.

## Architektura i dependency injection

```text
TaskFlow.sln
TaskFlow.Api/
  Domain/          encje i reguły danych
  Dtos/            dane żądań i odpowiedzi
  Data/            DbContext, migracja i demonstracja CRUD
  Services/        operacje biznesowe i priorytet
  Endpoints/       Minimal API
  Controllers/     dwa odczyty porównawcze
  Security/        polityka uprawnień
  Errors/          Problem Details i logowanie
  Integrations/    klient kalendarza
TaskFlow.Tests/
  Unit/
  Services/
  Api/
  Support/
```

Endpoint przyjmuje dane, wywołuje ITaskService i dobiera odpowiedź HTTP. TaskService sprawdza reguły oraz zapisuje dane przez AppDbContext. TaskServiceResult nie zależy od HTTP.

TaskService i AppDbContext mają lifetime Scoped. Bezstanowa DueDatePriorityStrategy jest Singletonem. Zależności przekazuję przez konstruktor. SRP pokazuje podział na endpoint, usługę, walidator i strategię. DIP jest widoczne w użyciu interfejsów ITaskService i ITaskPriorityStrategy.

Wybrałem Strategy do obliczania priorytetu. Nie dodałem Repository, bo obecne zapytania EF są proste i skupione w usłudze. [Diagram architektury](laboratoria/12-finalizacja/ARCHITEKTURA.md) opisuje przepływ żądania.

## Model domenowy i baza danych

```mermaid
classDiagram
    Project "1" --> "0..*" TaskItem : Tasks
    TaskItem "1" --> "0..*" Comment : Comments
```

Project grupuje zadania. TaskItem ma tytuł, opis, status, datę utworzenia i termin. Comment należy do zadania. Status ma wartości Todo, InProgress i Done. Opis oraz termin są opcjonalne, a kolekcje inicjalizuję przy tworzeniu obiektu.

EF Core zapisuje dane w SQLite. Domyślne połączenie to `Data Source=taskflow.db;Foreign Keys=True`, a plik jest w TaskFlow.Api. Klucz Tasks.ProjectId ma Restrict, a Comments.TaskItemId Cascade. Usunięcie projektu z zadaniami jest blokowane; usunięcie zadania usuwa jego komentarze.

Migracja InitialCreate tworzy tabele i dane początkowe: jeden projekt, dwa zadania i komentarz. Aplikacja stosuje brakujące migracje przy starcie. Ręczne utworzenie bazy:

```bash
dotnet tool restore
dotnet ef database update --project TaskFlow.Api --startup-project TaskFlow.Api
```

SQLite nie wymusza długości tekstu przez samo HasMaxLength. Tytuł i opis sprawdza TaskRequestValidator, a wspólne limity są w TaskLimits. Tytuł po Trim ma 1-120 znaków, opis najwyżej 1000.

Bazy, pliki robocze i tokeny są pomijane przez Git. Demonstracja samego dostępu do danych:

```bash
dotnet run --project TaskFlow.Api -- --DemoCrud=true
```

## API

Bazowy adres: http://127.0.0.1:5182/api/tasks.

| Metoda i trasa | Działanie | Dostęp |
| --- | --- | --- |
| GET /api/health | Sprawdzenie działania | Publiczny |
| GET /api/tasks | Lista z filtrami | JWT |
| GET /api/tasks/{id} | Jedno zadanie | JWT |
| POST /api/tasks | Nowe zadanie | JWT |
| PUT /api/tasks/{id} | Pełna zmiana edytowalnych pól | tasks.write |
| PATCH /api/tasks/{id}/status | Zmiana statusu | tasks.write |
| POST /api/tasks/{id}/reopen | Ponowne otwarcie | tasks.write |
| DELETE /api/tasks/{id} | Usunięcie | Manager lub Admin |
| GET /api/tasks/{id}/deadline-info | Sprawdzenie terminu | JWT |
| GET /api/me | Tożsamość z tokenu | JWT |

Filtry listy: `status`, `projectId` i `orderByDueDate`, np. `/api/tasks?status=Todo&projectId=1&orderByDueDate=true`. Kontroler pod `/api/controller/tasks` ma porównawcze GET listy i GET po ID. Alias `/tasks` korzysta z tych samych usług i zabezpieczeń.

Przykład body POST:

```json
{
  "title": "Przygotować opis projektu",
  "description": "Uzupełnić README",
  "projectId": 1,
  "dueDate": "2027-01-15T12:00:00Z"
}
```

POST zwraca 201, DTO i Location. PUT wymaga tytułu, statusu i ProjectId. Pominięty opis lub termin ustawia null. Nie zmienia Id ani CreatedAt i nie tworzy drugiego rekordu po powtórzeniu. Statusy JSON są tekstowe, a daty w UTC.

Zadania Done nie można cofnąć zwykłą edycją. Odpowiedź to 409, a jawne reopen ustawia Todo. Błędne dane dają 400, brak rekordu 404, poprawne usunięcie 204. [TaskFlow.Api.http](TaskFlow.Api/TaskFlow.Api.http) zawiera przykładowe żądania.

## OpenAPI i Swagger UI

Dokument jest pod `/openapi/v1.json`, interfejs pod `/swagger`. Działają w Development. Opisy obejmują DTO, filtry, statusy, Problem Details i schemat Bearer. Alias `/tasks` jest pominięty w dokumentacji, aby nie powielać operacji.

## Uwierzytelnianie i autoryzacja

JWT Bearer sprawdza podpis, issuer, audience i ważność. Do lokalnych ćwiczeń używam dotnet user-jwts. Profile User, Manager i Admin są ważne 30 minut. User może odczytywać i tworzyć zadania. Manager i Admin mają też claim permission=tasks.write.

Polityka CanWriteTasks wymaga tego claim niezależnie od roli. DELETE wymaga Manager lub Admin. Brak poprawnego tokenu daje 401, brak uprawnienia 403. Zadania są wspólne, bez przypisania właściciela.

Klucz jest w user-secrets, tokeny w ignorowanym `.local/tokens.json`. Ustawienia Git zawierają tylko publiczny issuer i audience. Produkcja wymaga właściwego dostawcy tożsamości i jego konfiguracji; nie kopiuje lokalnego klucza. [Instrukcja JWT](laboratoria/06-openapi-i-auth/SPRAWDZENIE.md) opisuje ręczne próby dostępu.

## Obsługa błędów i logowanie

ApiExceptionHandler i ApiProblems tworzą wspólny Problem Details: type, title, status, detail, instance, errorCode i traceId. X-Trace-Id wskazuje to samo żądanie w logu. Nieoczekiwany wyjątek daje bezpieczne 500.

Logi JSON mają nazwane pola, m.in. TaskId, PreviousStatus, Status i TraceId. Information opisuje wykonanie operacji, Warning konflikt, Error nieoczekiwany wyjątek. Własne logi pomijają body, query string, tokeny i treść wyjątku. Surowe logi EF Core są wyłączone.

Kontrolowany endpoint `/api/diagnostics/error` wymaga Development, `--ErrorDemo=true` i roli Admin. Przy zwykłym starcie oraz w Production nie jest rejestrowany.

## Integracja z usługą zewnętrzną

CalendarService korzysta z IExternalCalendarClient. Typed client powstaje przez IHttpClientFactory. Konfiguracja `ExternalServices:Calendar` określa BaseUrl, TimeoutSeconds, CountryCode i UseStub. Domyślny adres to http://127.0.0.1:5190/, timeout 5 sekund i kraj PL.

Klient pobiera `/holidays/{year}/{countryCode}`, sprawdza DTO dostawcy i mapuje je na HolidayInfo. Async i CancellationToken przechodzą przez wszystkie warstwy. Obsługuję 404, 429, 500/503, błędne dane, brak połączenia i timeout. API zwraca kontrolowane 404, 502, 503 lub 504. Anulowanie użytkownika jest rozpoznawane osobno.

Mock HTTP i Stub mają dwie daty testowe: 1 stycznia i 25 grudnia. To demonstracja integracji, nie pełny kalendarz świąt. Source w odpowiedzi wskazuje Http albo Stub. Nie ma automatycznego retry, cache ani podmiany na Stub po awarii.

## Testy i jakość kodu

```bash
dotnet build TaskFlow.sln -c Release --no-incremental --warnaserror
dotnet test TaskFlow.sln -c Release --no-build
dotnet format whitespace TaskFlow.sln --no-restore --verify-no-changes --exclude TaskFlow.Api/Data/Migrations
```

Zestaw ma 71 przypadków: Unit 35, Service 15, Api 21. Testy korzystają z SQLite w pamięci, testowego hosta i kontrolowanych zależności. Nie wymagają uruchomionego API, tokenów ani dostępu do dostawcy kalendarza.

Analizatory Recommended działają z Nullable=enable. Dwa wyjątki w .editorconfig dotyczą CA1707 w nazwach testów i CA1861 w wygenerowanych migracjach. Pozostałe ostrzeżenia są traktowane jako błędy. Wyniki przed i po refaktoryzacji są w [raporcie Tematu 10](laboratoria/10-jakosc-i-refaktoryzacja/PODSUMOWANIE.md).

## Docker i CI/CD

```bash
docker build -t taskflow:local .
docker compose -p taskflow-demo up -d --no-build
python3 scripts/sprawdz_kontener.py
docker compose -p taskflow-demo down
```

Compose publikuje port 127.0.0.1:5184 i przechowuje SQLite w osobnym wolumenie. Kontener działa w Production jako użytkownik 1654. Health daje 200, zadania bez tokenu 401, Swagger i OpenAPI 404. Down zachowuje wolumen.

Dockerfile rozdziela SDK i runtime. Finalny obraz ma wynik publish. .dockerignore wyklucza lokalne bazy, sekrety, Git, bin i obj.

GitHub Actions wykonuje restore, build, analizatory, 71 testów, formatowanie, budowę i sprawdzenie kontenera. Raport TRX ma retencję 7 dni. Nieudany test zatrzymuje dalsze wymagane kroki. [Temat 11](laboratoria/11-docker-i-ci/WYNIK.md) zawiera wynik celowo błędnego testu i poprawnego przebiegu po naprawie. Workflow nie publikuje obrazu ani nie wdraża usługi. Branch protection nie jest skonfigurowane.

## Ograniczenia i dokumentacja

Główne ograniczenia to brak frontendu i produkcyjnego logowania, wspólne zadania, brak paginacji i kontroli równoległej edycji oraz demonstracyjny kalendarz. Pełny HTTP CRUD dotyczy zadań. Projekty i komentarze są w modelu i bazie.

- [Znane ograniczenia](laboratoria/12-finalizacja/OGRANICZENIA.md)
- [Architektura](laboratoria/12-finalizacja/ARCHITEKTURA.md)
- [Prezentacja](laboratoria/12-finalizacja/PREZENTACJA.md)
- [Demo krok po kroku](laboratoria/12-finalizacja/DEMO.md)
- [Wyniki sprawdzenia](laboratoria/12-finalizacja/WYNIK.md)
- [Zakres projektu](laboratoria/12-finalizacja/WKŁAD.md)
- [Zestawienie tematów i materiałów](ODDANIE.md)
