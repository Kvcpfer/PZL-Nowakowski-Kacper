# TaskFlow

Projekt na laboratoria z programowania zaawansowanego.

TaskFlow służy do organizowania projektów, zadań i komentarzy. Aktualny etap obejmuje zapis w SQLite, usługi, API zadań, JWT, wspólną obsługę błędów, logowanie i integrację kalendarza.

## Technologie

- C# i ASP.NET Core
- Entity Framework Core i SQLite
- Git i GitHub
- Testy automatyczne
- Docker

## Autor

Kacper Nowakowski. Projekt indywidualny.

## Status

Tematy 1-12 przygotowane. Aplikacja ma API zadań, bazę, JWT, integrację, 71 testów, Docker i GitHub Actions. Temat 12 zawiera końcową dokumentację oraz osobne demo. `GET /api/health` działa publicznie. Operacje zadań wymagają tokenu. Wysłanie pracy i indywidualne omówienie pozostają do wykonania.

## Uruchomienie

Potrzebujesz .NET SDK 10.0.404 lub nowszego patcha tej samej wersji feature band. Otwórz terminal w katalogu repozytorium i wykonaj polecenia poniżej.

```bash
dotnet restore TaskFlow.sln
dotnet build TaskFlow.sln
python3 scripts/przygotuj_tokeny.py
dotnet run --project TaskFlow.Api
```

Otwórz `http://127.0.0.1:5182/`. Oczekiwana odpowiedź ma status HTTP 200 i treść poniżej.

```json
{"application":"TaskFlow","status":"ok"}
```

Na Macu możesz najpierw uruchomić `Przygotuj-tokeny.command`, a następnie `Uruchom-TaskFlow.command`. Dokumentacja jest pod `http://127.0.0.1:5182/swagger`. Aplikację zatrzymasz przez Control+C w oknie terminala.

## Struktura

```text
TaskFlow.sln
TaskFlow.Tests/
  Unit/
  Services/
  Api/
  Support/
TaskFlow.Api/
  Program.cs
  appsettings.json
  Domain/
    Project.cs
    TaskItem.cs
    Comment.cs
    TaskStatus.cs
    TaskPriority.cs
  Dtos/
    CreateTaskRequest.cs
    UpdateTaskRequest.cs
    ChangeTaskStatusRequest.cs
    TaskResponse.cs
  Data/
    AppDbContext.cs
    CrudDemo.cs
    Migrations/
  Services/
    ITaskService.cs
    TaskService.cs
    TaskServiceResult.cs
    CalendarService.cs
    Priority/
  Endpoints/
    TaskEndpoints.cs
    DiagnosticEndpoints.cs
  Errors/
    ApiProblems.cs
    ApiExceptionHandler.cs
    RequestLoggingMiddleware.cs
  Controllers/
    TasksController.cs
  Documentation/
    OpenApiConfiguration.cs
  Security/
    AuthPolicies.cs
  Integrations/
    Calendar/
scripts/
  przygotuj_tokeny.py
laboratoria/
```

`TaskFlow.sln` grupuje projekty. `TaskFlow.Api.csproj` określa ustawienia aplikacji. `Program.cs` rejestruje zależności i uruchamia aplikację.

## Model domenowy

- `Project` opisuje projekt i grupuje jego zadania.
- `TaskItem` opisuje zadanie należące do jednego projektu i grupuje komentarze.
- `Comment` opisuje komentarz należący do jednego zadania.

Relacje to `Project 1:N TaskItem` oraz `TaskItem 1:N Comment`. Każda encja ma identyfikator `Id`. Klucze obce to `TaskItem.ProjectId` oraz `Comment.TaskItemId`.

```mermaid
classDiagram
    Project "1" --> "0..*" TaskItem : Tasks
    TaskItem "1" --> "0..*" Comment : Comments
```

Nazwy, tytuł i treść komentarza są wymagane. Opis projektu, opis zadania i termin zadania są opcjonalne. `TaskStatus` ma wartości `Todo`, `InProgress` i `Done`. `CreateTaskRequest` zawiera tytuł, opcjonalny opis i termin oraz identyfikator projektu.

Szczegóły właściwości i DTO znajdują się w [opisie modelu](laboratoria/02-model-domenowy/MODEL.md).

## Baza danych

Projekt korzysta z EF Core 10.0.15 i providera SQLite. `AppDbContext` udostępnia `Projects`, `Tasks` i `Comments`. Baza znajduje się w pliku `TaskFlow.Api/taskflow.db`.

Konfiguracja jest w `TaskFlow.Api/appsettings.json`.

```json
"ConnectionStrings": {
  "TaskFlow": "Data Source=taskflow.db;Foreign Keys=True"
}
```

Połączenie do lokalnego pliku SQLite jest zapisane bez hasła. Można je zmienić przez zmienną środowiskową `ConnectionStrings__TaskFlow`.

Migracja `InitialCreate` jest zapisana w `TaskFlow.Api/Data/Migrations`. Polecenie użyte do jej utworzenia było następujące.

```bash
dotnet ef migrations add InitialCreate --project TaskFlow.Api --startup-project TaskFlow.Api --output-dir Data/Migrations
```

Żeby odtworzyć bazę z zapisanej migracji, wykonaj polecenia poniżej w katalogu repozytorium.

```bash
dotnet tool restore
dotnet restore TaskFlow.sln
dotnet ef database update --project TaskFlow.Api --startup-project TaskFlow.Api
```

Aplikacja stosuje brakujące migracje także przy zwykłym uruchomieniu. Pierwsza migracja dodaje jeden projekt, dwa zadania i komentarz. Ponowne uruchomienie zachowuje zapisane dane.

Zadanie ma wymagany klucz `ProjectId`, a komentarz wymagany `TaskItemId`. Usunięcie projektu z zadaniami jest blokowane. Usunięcie zadania usuwa jego komentarze.

SQLite jest lokalną bazą plikową i przechowuje daty jako tekst. `HasMaxLength` opisuje długości w modelu EF Core. `TaskService` sprawdza długość tytułu i opisu przy tworzeniu zadania. Plik bazy i jej pliki robocze są pomijane przez Git. Priorytet jest obliczany przy odczycie i nie ma własnej kolumny. Temat 4 nie wymagał nowej migracji.

## Architektura i dependency injection

Przepływ operacji to `HTTP -> TaskEndpoints -> ITaskService -> TaskService -> AppDbContext -> SQLite`.

`TaskEndpoints` obsługuje żądania i statusy HTTP. `TaskService` pobiera i zapisuje zadania oraz sprawdza reguły biznesowe. `AppDbContext` odpowiada za mapowanie danych i ich zapis. To podział według SRP. Każda część ma inne powody do zmiany.

Główne interfejsy to `ITaskService` i `ITaskPriorityStrategy`. API korzysta z interfejsu usługi, a usługa z interfejsu strategii priorytetu. To przykłady DIP. Implementację strategii można podmienić bez zmiany endpointów.

```csharp
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddSingleton<ITaskPriorityStrategy, DueDatePriorityStrategy>();
```

`TaskService` i `AppDbContext` mają lifetime Scoped. W żądaniu HTTP korzystają z jednego zakresu. Konstruktor usługi otrzymuje kontekst i strategię. W demonstracji terminalowej zakres jest tworzony jawnie przez `CreateAsyncScope`.

`DueDatePriorityStrategy` jest bezstanowym Singletonem. Zwraca `High` dla zadania z terminem do jednego dnia, w tym zaległego, `Normal` do trzech dni i `Low` dla późniejszego terminu. Zadania zakończone i bez terminu mają `Low`. Strategia przyjmuje bieżący czas jako argument, co pozwala sprawdzić granice bez czekania.

Service Pattern porządkuje operacje zadań. Strategy wydziela sposób obliczania priorytetu. Nie dodano osobnego Repository, ponieważ proste zapytania są używane w jednej usłudze. Dodatkowe opakowanie `FindAsync`, `Add` i `SaveChangesAsync` powielałoby możliwości EF Core. Do tej decyzji można wrócić przy powtarzających się, złożonych zapytaniach.

Reguła biznesowa blokuje zmianę `Done` na inny status przez zwykłą zmianę statusu i przez pełny `PUT`. Trzeba użyć `ReopenAsync`, które ustawia `Todo`. Blokada obejmuje też próbę obejścia reguły przez `InProgress`. Do archiwalnego projektu nie można dodać ani przenieść zadania przez `PUT`.

W Temacie 3 operacje były w `CrudDemo`. Teraz tworzenie, odczyt, zmiana statusu i usuwanie zadania wywołują usługę. Dodano też cienkie endpointy korzystające z tej samej usługi. Demonstracja nadal koordynuje własne dane projektu i komentarza.

## API

Bazowy adres to `http://127.0.0.1:5182`. Główny zasób `/api/tasks` jest zrealizowany w Minimal API, w pliku `TaskEndpoints.cs`.

| Metoda | Adres | Działanie |
| --- | --- | --- |
| GET | /api/tasks | Lista zadań |
| GET | /api/tasks/{id} | Jedno zadanie |
| POST | /api/tasks | Utworzenie zadania |
| PUT | /api/tasks/{id} | Pełna zmiana edytowalnych pól |
| DELETE | /api/tasks/{id} | Usunięcie zadania i jego komentarzy |
| PATCH | /api/tasks/{id}/status | Zmiana samego statusu |
| POST | /api/tasks/{id}/reopen | Ponowne otwarcie zakończonego zadania |

Lista obsługuje opcjonalne parametry `status`, `projectId` oraz `orderByDueDate`. Można je łączyć.

```http
GET /api/tasks?status=Todo&projectId=1&orderByDueDate=true
Authorization: Bearer TOKEN_Z_LOKALNEGO_PLIKU
```

Przykładowy request tworzenia wygląda następująco. Nowe zadanie dostaje status Todo. Projekt o numerze 1 jest w danych przykładowych.

```http
POST /api/tasks
Authorization: Bearer TOKEN_Z_LOKALNEGO_PLIKU
Content-Type: application/json

{
  "title": "Sprawdzić API",
  "description": "Ćwiczenie HTTP",
  "projectId": 1,
  "dueDate": "2026-12-05T12:00:00Z"
}
```

`POST` zwraca 201, DTO utworzonego zadania i nagłówek Location, np. `/api/tasks/3`. Numer należy odczytać z odpowiedzi. Kolejny przykład zakłada, że utworzone zadanie ma numer 3.

```http
PUT /api/tasks/3
Authorization: Bearer TOKEN_Z_LOKALNEGO_PLIKU
Content-Type: application/json

{
  "title": "Sprawdzić API po zmianie",
  "description": null,
  "status": "InProgress",
  "projectId": 1,
  "dueDate": null
}
```

`PUT` wymaga tytułu, statusu i identyfikatora projektu. Zastępuje wszystkie edytowalne pola. Pominięty opis i termin zostają ustawione na null. Ponowienie tego samego żądania nie tworzy rekordu i nie zmienia Id ani CreatedAt. Można edytować tytuł zakończonego zadania, zachowując Done, ale jego cofnięcie wymaga jawnego otwarcia.

Statusy przesyła się jako tekst `Todo`, `InProgress` albo `Done`. Odpowiedź zawiera DTO `TaskResponse`, bez nawigacji do projektu i komentarzy. Błędne dane zwracają `400`, brak rekordu `404`, a naruszenie reguły `409`. Utworzenie zadania zwraca `201` z adresem w nagłówku Location, a usunięcie `204`. Dla chronionej trasy brak poprawnego JWT daje `401`, a brak uprawnień przy poprawnym tokenie `403`.

Daty odpowiedzi są w UTC z oznaczeniem Z. Termin z przesunięciem strefy jest przeliczany na UTC. Termin bez podanej strefy jest traktowany jako UTC. `Id`, `CreatedAt` i obliczany `Priority` nie należą do DTO wejściowych.

Wersja porównawcza w `TasksController.cs` udostępnia dwa odczyty pod osobnymi trasami.

```http
GET /api/controller/tasks?status=Todo
GET /api/controller/tasks/1
```

Kontroler używa `[ApiController]`, atrybutów tras i constructor injection. Minimal API używa `MapGroup` oraz parametrów endpointu do DI. Każde podejście ma w tym projekcie jeden plik warstwy HTTP, wspólne DTO i wspólną usługę. Kontroler zawiera dwa odczyty, a Minimal API pełny CRUD. Dla obecnej wielkości projektu pozostawiono Minimal API jako główne podejście.

Trasa `/tasks` z Tematu 4 nadal obsługuje te same operacje przez wspólne mapowanie i ma takie same zabezpieczenia. Przykładowe żądania są w `TaskFlow.Api/TaskFlow.Api.http`. Aktualne kroki uzyskania tokenu i sprawdzenia dostępu są w [instrukcji Tematu 6](laboratoria/06-openapi-i-auth/SPRAWDZENIE.md).

Sprawdznie z 28 listopada 2026 obejmowało kompilację Release bez błędów i ostrzeżeń, zachowanie wcześniejszego CRUD, 63 sprawdzenia usług oraz 91 odpowiedzi HTTP. Porównano dane obu odczytów, filtry, walidację, powtórzenie PUT, daty UTC i regułę Done. Próby HTTP korzystały z osobnego pliku bazy.

## OpenAPI i Swagger UI

W środowisku Development dokument OpenAPI jest pod `/openapi/v1.json`, a interaktywna dokumentacja pod `/swagger`. Generowanie obsługuje `Microsoft.AspNetCore.OpenApi` 10.0.15, a UI `Swashbuckle.AspNetCore.SwaggerUI` 10.0.1.

Dokumentacja pokazuje główne trasy, schematy DTO, wymagane pola, filtry i statusy. Chronione operacje mają oznaczenie Bearer. Dodatkowy opis 401 i 403 wyjaśnia różnicę między błędnym tokenem a brakiem uprawnień. W Production dokumentacja jest wyłączona.

## Uwierzytelnianie i autoryzacja

API korzysta z JWT Bearer. Do lokalnych ćwiczeń tokeny wystawia narzędzie SDK `dotnet user-jwts`. Skrypt `Przygotuj-tokeny.command` albo `python3 scripts/przygotuj_tokeny.py` tworzy trzy osobne profile na 30 minut i zapisuje tokeny w `.local/tokens.json`.

Token jest przesyłany w nagłówku `Authorization: Bearer TOKEN_Z_LOKALNEGO_PLIKU`. W Swaggerze kliknij Authorize, wklej sam token, wybierz Apply credentials i Close. Nie dodawaj słowa Bearer w polu Swaggera. Potem użyj Try it out i Execute.

| Operacja | Dostęp |
| --- | --- |
| GET /api/health i GET / | Anonimowy |
| GET /api/tasks, GET po ID i POST /api/tasks | Poprawny JWT |
| GET /api/controller/tasks i GET po ID | Poprawny JWT |
| GET /api/me | Poprawny JWT, odczyt wybranych claims |
| PUT zadania, PATCH statusu, POST reopen | Polityka CanWriteTasks |
| DELETE zadania | Rola Manager lub Admin |

`CanWriteTasks` wymaga uwierzytelnienia i claim `permission` o wartości `tasks.write`. Samo posiadanie roli Manager nie zastępuje claim. `userId` identyfikuje użytkownika w `/api/me`, a `unique_name` określa nazwę. Rola jest odczytywana z claim `role`.

| Profil lokalny | Rola | permission=tasks.write | Typowe użycie |
| --- | --- | --- | --- |
| User | User | Nie | Odczyt i utworzenie zadania |
| Manager | Manager | Tak | Edycja i usuwanie zadań |
| Admin | Admin | Tak | Pełen zakres operacji tego etapu |

Model dotyczy wspólnego zbioru zadań. Własność pojedynczego zadania nie jest jeszcze powiązana z kontem. Role i claims są sprawdzane przez serwer po weryfikacji podpisu, issuer, audience i ważności tokenu.

Klucz podpisujący jest w user-secrets w profilu dewelopera, poza repozytorium. `.local` jest ignorowane przez Git, a plik tokenów ma uprawnienia 600. W konfiguracji Development są tylko publiczne wartości issuer i audience. To lokalny model testowy. Wdrożenie wymaga podłączenia docelowego dostawcy tożsamości i konfiguracji środowiska.

Weryfikacja z 29 listopada 2026 potwierdziła 91 wcześniejszych prób HTTP z tokenem Manager, 61 prób dostępu i dokumentacji oraz 7 odpowiedzi w Production. Sprawdzono role, politykę, brak i wygaśnięcie tokenu, błędny podpis, issuer, audience oraz Swagger UI. Konfiugracja nie wymagała nowej migracji.

## Obsługa błędów i logowanie

Błędy mają Content-Type `application/problem+json`. Wspólna klasa `ApiProblems` tworzy pola type, title, status, detail, instance, errorCode i traceId. Type ma postać `urn:taskflow:error:KOD_BLEDU`, a instance zawiera ścieżkę bez query string. ErrorCode pozwala klientowi rozpoznać rodzaj problemu bez analizowania polskiego opisu.

| Status | errorCode | Przykład |
| --- | --- | --- |
| 400 | INVALID_REQUEST | Pusty request, błędny JSON lub format parametru |
| 400 | INVALID_TASK_DATA | Niepoprawny tytuł, opis albo projectId w DTO |
| 400 | INVALID_TASK_STATUS / INVALID_PROJECT_ID | Niepoprawny filtr w Minimal API |
| 401 | UNAUTHORIZED | Brak ważnego JWT |
| 403 | FORBIDDEN | Brak roli lub claim |
| 404 | TASK_NOT_FOUND / PROJECT_NOT_FOUND | Brak zasobu |
| 404 | ENDPOINT_NOT_FOUND | Brak trasy |
| 405 | METHOD_NOT_ALLOWED | Niewłaściwa metoda HTTP |
| 409 | TASK_ALREADY_COMPLETED | Próba cofnięcia zakończonego zadania |
| 409 | TASK_NOT_COMPLETED | Reopen dla zadania, które nie jest Done |
| 409 | PROJECT_ARCHIVED | Zapis w archiwalnym projekcie |
| 413 | PAYLOAD_TOO_LARGE | Zbyt duży request obsłużony w potoku aplikacji |
| 415 | UNSUPPORTED_MEDIA_TYPE | Body ma niewłaściwy Content-Type |
| 500 | INTERNAL_ERROR | Nieoczekiwany wyjątek |

`ApiExceptionHandler` obsługuje wyjątki z potoku HTTP centralnie przez `UseExceptionHandler`. `BadHttpRequestException` zachowuje status błędnego żądania, a pozostałe wyjątki dają 500. `ThrowOnBadRequest=true` kieruje błędy bindowania Minimal API do tego handlera także w Production. Walidacja kontrolera używa tego samego formatu. Puste odpowiedzi błędów, np. 401, uzupełnia `UseStatusCodePages`. Oczekiwane błędy biznesowe pozostają wynikami usługi.

Każde żądanie ma identyfikator `HttpContext.TraceIdentifier`. Ten sam identyfikator jest w Problem Details, nagłówku `X-Trace-Id` i scope logu jako TraceId. Middleware zapisuje metodę, wzorzec trasy, status, errorCode i czas obsługi. Klient może podać traceId, aby znaleźć odpowiadający mu wpis.

Logi konsoli są w JSON. `ILogger<TaskService>` zapisuje udane operacje na poziomie Information. Zmiana statusu ma pola TaskId, PreviousStatus i Status. Odrzucenie cofnięcia Done jest Warning. Handler zapisuje błędne żądanie jako Warning, a nieoczekiwany wyjątek jako Error z polami ExceptionType, TraceId i StackTrace. Mechanizm korzysta z [IExceptionHandler w ASP.NET Core 10](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling?view=aspnetcore-10.0#iexceptionhandler). Obsłużony wyjątek nie jest ponownie logowany przez domyślną diagnostykę frameworka.

Publiczne 500 zawiera ogólny komunikat. Nie zwracamy stosu, SQL, nazwy serwera ani treści wyjątku. Własne logi pomijają body, query string, nagłówki Authorization, tytuły i opisy zadań oraz Exception.Message. Surowe logi EF Core są wyłączone w appsettings, aby treść wyjątku z bazy nie omijała tego mechanizmu. Błąd jest nadal widoczny w bezpiecznym logu handlera. Nie włączamy EnableSensitiveDataLogging. Dostęp do logów należy ograniczyć do osób diagnozujących aplikację, a przy wdrożeniu ustalić czas ich przechowywania.

Kontrolowany test 500 włącza się poleceniem `dotnet run --project TaskFlow.Api -- --ErrorDemo=true`. GET `/api/diagnostics/error` wymaga roli Admin i jest rejestrowany tylko w Development z tą opcją. Nie działa w Production nawet z flagą. Po zwykłym starcie trasa nie istnieje.

Przy działającym API z ErrorDemo i świeżych lokalnych tokenach uruchom:

```bash
python3 laboratoria/07-bledy-i-logowanie/sprawdz_bledy.py
```

Skrypt sprawdza 34 odpowiedzi i sprząta własne zadanie. [Instrukcja krok po kroku](laboratoria/07-bledy-i-logowanie/SPRAWDZENIE.md) opisuje również analizę logu. Nie zmieniono modelu bazy ani zasad autoryzacji z Tematu 6.

## Integracja z usługą zewnętrzną

GET `/api/tasks/{id}/deadline-info` sprawdza, czy data terminu zadania wypada w święto. Wymaga JWT, odczytuje zadanie przez ITaskService i nie zmienia danych. CalendarService wywołuje IExternalCalendarClient. Brak terminu daje 200 z NoDueDate bez HTTP. Brak zadania daje 404 TASK_NOT_FOUND.

Integracja korzysta z symulowanego API uruchamianego jako osobny proces HTTP. Mock zawiera tylko 1 stycznia i 25 grudnia jako dane testowe. Nie jest pełnym kalendarzem świąt i nie sprawdza weekendów. Nie wymaga konta, prywatnych danych ani internetu.

`IExternalCalendarClient.GetHolidaysAsync` przyjmuje rok, kod kraju i CancellationToken. ExternalCalendarClient jest typed client rejestrowanym przez AddHttpClient, które korzysta z IHttpClientFactory. Factory zarządza handlerami i połączeniami. CalendarService jest Scoped, a klient Transient. Opis mechanizmu jest w [dokumentacji Microsoft](https://learn.microsoft.com/en-us/dotnet/core/extensions/httpclient-factory#typed-clients).

Konfiguracja znajduje się w appsettings.json:

```json
"ExternalServices": {
  "Calendar": {
    "BaseUrl": "http://127.0.0.1:5190/",
    "TimeoutSeconds": 5,
    "CountryCode": "PL",
    "UseStub": false
  }
}
```

BaseUrl musi być adresem HTTP lub HTTPS zakończonym ukośnikiem, bez danych logowania, query string i fragmentu. Timeout ma zakres 1-30 sekund, kod kraju to dwie wielkie litery. Wartości są sprawdzane przy starcie. Zmiany wymagają ponownego uruchomienia. Zmienne środowiskowe mają postać np. `ExternalServices__Calendar__TimeoutSeconds=3`.

Klient wysyła GET `holidays/{year}/{countryCode}` względem BaseAddress. HolidayApiResponse opisuje pola holiday_date, holiday_name i country_code. Jawny mapping na HolidayInfo sprawdza null, format daty yyyy-MM-dd, rok, kraj i nazwę do 200 znaków. Dane nie są dodawane do modelu EF Core. Endpoint zwraca taskId, date, isHoliday, holidayName, countryCode, source i status. Source ma wartość Http albo Stub, a status Checked albo NoDueDate. Date pochodzi z terminu UTC.

CancellationToken przechodzi przez endpoint, CalendarService, klienta, SendAsync i odczyt JSON. SendAsync buforuje odpowiedź, więc timeout obejmuje oczekiwanie na nagłówki i body. Bufor jest ograniczony do 1 MB. Anulowanie użytkownika jest przekazywane dalej jako anulowanie, osobno od timeoutu integracji. Nie użyto .Result, .Wait() ani Task.Run dla operacji HTTP.

| Wynik dostawcy | Odpowiedź TaskFlow |
| --- | --- |
| 200, poprawne dane | 200 z informacją o święcie |
| 200, pusta lista | 200, isHoliday=false |
| 404 | 404 CALENDAR_NOT_FOUND |
| 429 | 503 CALENDAR_RATE_LIMITED |
| 500/503 lub brak połączenia | 503 CALENDAR_UNAVAILABLE |
| Timeout | 504 CALENDAR_TIMEOUT |
| Błędny JSON, dane lub nieobsługiwany status | 502 CALENDAR_INVALID_RESPONSE |

CalendarException trafia do wspólnego handlera. Błędy zachowują Problem Details, errorCode i traceId z Tematu 7. Dla 429 opisujemy chwilowe ograniczenie dostawcy. Nie wykonujemy automatycznych retry. W razie awarii kalendarza tworzenie i edycja zadań nadal działają. Klient otrzymuje kontrolowany komunikat o niedostępności sprawdzenia terminu.

ILogger zapisuje operację, status dostawcy, czas i przyczynę błędu. TraceId znajduje się w scope logu. Wyłączono domyślne logi tego HttpClient, bo własne wpisy wystarczają do diagnostyki bez adresów i nagłówków. Klient nie przekazuje JWT użytkownika do kalendarza. Nie loguje body ani treści wyjątków dostawcy. Cookies i automatyczne przekierowania są wyłączone.

Ten dostawca testowy nie używa API key. Jeżeli zostanie zastąpiony usługą wymagającą klucza, klucz należy dodać do user-secrets, zmiennych środowiskowych albo magazynu sekretów i odczytać z konfiguracji klienta. Potrzebny będzie też adapter do formatu wybranego dostawcy. Rzeczywistego klucza nie należy dodawać do appsettings, kodu ani dokumentacji.

Ręczne uruchomienie mocka w drugim terminalu:

```bash
python3 laboratoria/08-integracja/mock_calendar.py
```

Przykład awarii: dodaj `--scenario unavailable` albo `--scenario timeout`. Tryb bez HTTP uruchamia się przez `dotnet run --project TaskFlow.Api -- --ExternalServices:Calendar:UseStub=true`. StubExternalCalendarClient zwraca dwa święta z pamięci. Przełączenie jest jawne, a odpowiedź ma Source=Stub.

Przy działającym API na porcie 5182, świeżych tokenach i wolnym porcie 5190 uruchom:

```bash
python3 laboratoria/08-integracja/sprawdz_integracje.py
```

Skrypt sam zarządza mockiem HTTP. Wykonuje 35 żądań, sprawdza sukces, awarie, timeout także podczas odbioru body, brak retry i nieprzekazywanie JWT. Na końcu usuwa własne zadania. [Instrukcja krok po kroku](laboratoria/08-integracja/SPRAWDZENIE.md) opisuje również Swagger i tryb Stub.

## Testy

Projekt TaskFlow.Tests jest częścią solution. Używa xUnit 2.9.3, Microsoft.NET.Test.Sdk 17.14.1 i Microsoft.AspNetCore.Mvc.Testing 10.0.15. Testy mają układ Arrange, Act, Assert: przygotowanie, wywołanie i sprawdzenie wyniku. Sekcje są oddzielone pustymi liniami. Jeden zestaw danych Theory oznacza jeden przypadek testowy.

```bash
dotnet test TaskFlow.sln -c Release
```

Polecenie uruchamia obecnie 71 przypadków. Nie wymaga ręcznego startu aplikacji, Dockera, serwera kalendarza ani tokenów. Pierwsze pobranie pakietów odbywa się przez NuGet. Same testy nie wywołują prawdziwego API zewnętrznego.

| Grupa / filtr | Liczba | Zakres |
| --- | --- | --- |
| Category=Unit | 35 | Priorytety, CalendarService i kontrakt klienta HTTP w pamięci, bez bazy |
| Category=Service | 15 | TaskService razem z SQLite w pamięci |
| Category=Api | 21 | Potok HTTP aplikacji przez WebApplicationFactory |

Przykład uruchomienia jednej grupy:

```bash
dotnet test TaskFlow.sln -c Release --filter "Category=Unit"
```

Unit sprawdza granice priorytetu przy stałym czasie, zadanie bez terminu i Done. CalendarServiceTests podstawia FakeTaskService oraz FakeExternalCalendarClient. Sprawdza święto, zwykłą datę, brak zadania lub terminu, przekazanie CancellationToken i błąd kalendarza. Te testy nie używają EF Core. ExternalCalendarClientTests sprawdza dodatkowo 21 przypadków mapowania, statusów HTTP i walidacji odpowiedzi. HttpMessageHandler zwraca dane w pamięci.

Testy Service uruchamiają prawdziwy SQLite :memory: z kluczami obcymi i tą samą migracją. Są testami współpracy usługi z bazą. Obejmują tworzenie, tytuł o długości 0/1/120/121 znaków, opis o długości 1000/1001 przy tworzeniu i edycji, brak i archiwizację projektu, Todo -> Done, konflikt przy cofaniu Done także przez aktualizację, reopen i kaskadowe usunięcie komentarzy.

Testy API korzystają z WebApplicationFactory<Program> i TestServer w środowisku Testing. Każdy test tworzy nową fabrykę z osobnym otwartym połączeniem SQLite :memory:. Fabryka podmienia konfigurację DbContext przed migracją i startem żądań. Zamykanie fabryki usuwa jej bazę. Osobny test potwierdza, że zapis w jednym hoście nie jest widoczny w drugim. Sposób konfiguracji opisuje [dokumentacja Microsoft](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests?view=aspnetcore-10.0).

API jest testowane dla 200 z DTO, 201 z Location, 400, 404, 409 oraz autoryzacji 401/403. Sprawdzany jest zapis danych i brak zmian po odrzuceniu operacji. Problem Details musi zawierać właściwy status, errorCode, type, title, detail i traceId zgodne z X-Trace-Id. Awarie kalendarza obejmują 502/503/504 i bezpieczne 500 przy nieoczekiwanym wyjątku.

FakeExternalCalendarClient jest rejestrowany w testowym DI. Kontroluje dane i błędy, liczy wywołania oraz zapisuje przekazany token. TestAuthHandler tworzy testowe tożsamości na potrzeby sprawdzania ról i claims. Jest częścią projektu testowego. Główna aplikacja nadal korzysta z JWT. Sprawdzono User, Manager, Admin i brak użytkownika oraz politykę tasks.write niezależnie od roli. Dodatkowy test z rzeczywistym Bearer odrzuca błędny token pomimo nagłówków testowych. Pełne próby podpisu i ważności JWT wykonano w Temacie 6.

Dane i zależności są tworzone osobno dla każdego testu. Testy nie korzystają z taskflow.db ani user-secrets. Zegar w testach priorytetu jest stały. Obiekty hosta, klienta i bazy są zamykane po sprawdzeniu.

Raport TRX można zapisać lokalnie:

```bash
dotnet test TaskFlow.sln -c Release --logger "trx;LogFileName=testy.trx" --results-directory .local/test-results
```

[Historyczny wynik Tematu 9](laboratoria/09-testy/WYNIK.md) zawiera rezultat dwóch uruchomień 48/48 i potwierdzenie, że pliki bazy aplikacji nie zostały zmienione. [Instrukcja krok po kroku](laboratoria/09-testy/SPRAWDZENIE.md) wyjaśnia grupy testów i przykład AAA. [Wynik Tematu 10](laboratoria/10-jakosc-i-refaktoryzacja/WYNIK.md) opisuje aktualny zestaw 71/71 oraz porównanie przed i po refaktoryzacji.

## Demonstracja CRUD

```bash
dotnet run --project TaskFlow.Api -- --DemoCrud=true
```

Program dodaje projekt, zadanie i komentarz. Następnie odczytuje dane, zapisuje status `Done` i usuwa komentarz testowy. Na końcu usuwa własne zadanie i projekt. W bazie zostają dane przykładowe z migracji. Cały przebieg jest objęty transakcją.

Demonstracja wykonuje cztery zapytania LINQ - wszystkie zadania, zadania `Todo`, zadania wybranego projektu oraz zadania uporządkowane po terminie. Odczyty korzystają z `AsNoTracking`, a operacje bazodanowe z metod asynchronicznych.

## Materiały Tematu 1

- [Sprawdzone środowisko](SRODOWISKO.md)
- [Sposób pracy z Git](PRACA-Z-GIT.md)
- [Odpowiedzi do ćwiczeń](laboratoria/01-git/ODPOWIEDZI.md)

## Materiały Tematu 2

- [Ćwiczenie wprowadzające](laboratoria/02-model-domenowy/WPROWADZENIE.md)
- [Ćwiczenia utrwalające](laboratoria/02-model-domenowy/ODPOWIEDZI.md)
- [Podsumowanie zadania](laboratoria/02-model-domenowy/PODSUMOWANIE.md)
- [Opis i diagram modelu](laboratoria/02-model-domenowy/MODEL.md)
- [Pull request](https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/3)

## Materiały Tematu 3

- [Ćwiczenie wprowadzające](laboratoria/03-ef-core-crud/WPROWADZENIE.md)
- [Ćwiczenia utrwalające](laboratoria/03-ef-core-crud/ODPOWIEDZI.md)
- [Podsumowanie zadania](laboratoria/03-ef-core-crud/PODSUMOWANIE.md)
- [Pull request](https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/4)

## Materiały Tematu 4

- [Ćwiczenie wprowadzające](laboratoria/04-uslugi-i-di/WPROWADZENIE.md)
- [Ćwiczenia utrwalające](laboratoria/04-uslugi-i-di/ODPOWIEDZI.md)
- [Podsumowanie zadania](laboratoria/04-uslugi-i-di/PODSUMOWANIE.md)
- [Jak sprawdzić działanie](laboratoria/04-uslugi-i-di/SPRAWDZENIE.md)
- [Przykład trzech strategii](laboratoria/04-uslugi-i-di/StrategyDemo/Program.cs)
- [Pull request](https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/5)

## Materiały Tematu 5

- [Ćwiczenie wprowadzające](laboratoria/05-api/WPROWADZENIE.md)
- [Ćwiczenia utrwalające](laboratoria/05-api/ODPOWIEDZI.md)
- [Podsumowanie zadania](laboratoria/05-api/PODSUMOWANIE.md)
- [Jak sprawdzić API](laboratoria/05-api/SPRAWDZENIE.md)
- [Pull request](https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/6)

## Materiały Tematu 6

- [Ćwiczenie wprowadzające](laboratoria/06-openapi-i-auth/WPROWADZENIE.md)
- [Ćwiczenia utrwalające](laboratoria/06-openapi-i-auth/ODPOWIEDZI.md)
- [Podsumowanie zadania](laboratoria/06-openapi-i-auth/PODSUMOWANIE.md)
- [Tokeny i sprawdzanie dostępu](laboratoria/06-openapi-i-auth/SPRAWDZENIE.md)
- [Pull request](https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/7)

## Materiały Tematu 7

- [Ćwiczenie wprowadzające](laboratoria/07-bledy-i-logowanie/WPROWADZENIE.md)
- [Ćwiczenia utrwalające](laboratoria/07-bledy-i-logowanie/ODPOWIEDZI.md)
- [Podsumowanie zadania](laboratoria/07-bledy-i-logowanie/PODSUMOWANIE.md)
- [Jak sprawdzić błędy i logi](laboratoria/07-bledy-i-logowanie/SPRAWDZENIE.md)
- [Skrypt sprawdzający](laboratoria/07-bledy-i-logowanie/sprawdz_bledy.py)
- [Pull request](https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/8)

## Materiały Tematu 8

- [Ćwiczenie wprowadzające](laboratoria/08-integracja/WPROWADZENIE.md)
- [Ćwiczenia utrwalające](laboratoria/08-integracja/ODPOWIEDZI.md)
- [Podsumowanie i tabela scenariuszy](laboratoria/08-integracja/PODSUMOWANIE.md)
- [Uruchomienie i sprawdzenie](laboratoria/08-integracja/SPRAWDZENIE.md)
- [Mock HTTP](laboratoria/08-integracja/mock_calendar.py)
- [Skrypt sprawdzający](laboratoria/08-integracja/sprawdz_integracje.py)
- [Pull request](https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/9)

## Materiały Tematu 9

- [Ćwiczenie wprowadzające](laboratoria/09-testy/WPROWADZENIE.md)
- [Ćwiczenia utrwalające](laboratoria/09-testy/ODPOWIEDZI.md)
- [Podsumowanie scenariuszy](laboratoria/09-testy/PODSUMOWANIE.md)
- [Uruchomienie krok po kroku](laboratoria/09-testy/SPRAWDZENIE.md)
- [Wynik wykonania](laboratoria/09-testy/WYNIK.md)
- [Pull request](https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/10)

## Jakość kodu i refaktoryzacja

Temat 10 porządkuje istniejące rozwiązanie. TaskRequestValidator sprawdza dane wejściowe, a TaskLimits zawiera limity używane przez walidator i model EF. ExternalCalendarClient ma osobne kroki kontroli statusu HTTP i mapowania danych. Progi priorytetu mają nazwane stałe.

Directory.Build.props włącza analizatory .NET na poziomie 10.0, w trybie Recommended. Nullable pozostaje włączone w obu projektach. LoggerMessage generuje metody logowania na podstawie krótkich deklaracji. Zachowano poziomy i pola logów, a wpisy dostały stałe EventId od 1 do 11.

W .editorconfig są dwa ograniczone wyjątki: CA1707 dla nazw testów oraz CA1861 dla tablic w wygenerowanych migracjach. [Raport](laboratoria/10-jakosc-i-refaktoryzacja/PODSUMOWANIE.md) opisuje przyczyny. Pozostałe ostrzeżenia nie są wyłączone.

```bash
dotnet build TaskFlow.sln -c Release --no-incremental --warnaserror
dotnet test TaskFlow.sln -c Release --no-build
dotnet format whitespace TaskFlow.sln --no-restore --verify-no-changes --exclude TaskFlow.Api/Data/Migrations
```

Końcowy wynik to 71/71 testów oraz 0 błędów i ostrzeżeń kompilacji. Dotychczasowe 48 testów pozostaje, dodano 23 przypadki walidacji i kontraktu kalendarza. Nie zmieniano reguły Done, uprawnień, statusów HTTP ani schematu bazy.

## Materiały Tematu 10

- [Przygotowanie i baseline](laboratoria/10-jakosc-i-refaktoryzacja/WPROWADZENIE.md)
- [Ćwiczenia utrwalające](laboratoria/10-jakosc-i-refaktoryzacja/ODPOWIEDZI.md)
- [Problemy i porównanie przed/po](laboratoria/10-jakosc-i-refaktoryzacja/PODSUMOWANIE.md)
- [Sprawdzenie krok po kroku](laboratoria/10-jakosc-i-refaktoryzacja/SPRAWDZENIE.md)
- [Wyniki kontroli](laboratoria/10-jakosc-i-refaktoryzacja/WYNIK.md)
- [Pull request](https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/11)

## Docker i CI/CD

Docker opisuje środowisko budowania i uruchomienia. Nie potrzebujesz Windows. Docker Desktop na Macu uruchamia kontenery Linux. Projekt nadal korzysta z SQLite.

### Budowanie i start

Otwórz terminal w katalogu repozytorium i uruchom Docker Desktop.

```bash
docker build -t taskflow:local .
docker compose -p taskflow-temat11 up -d --no-build
python3 scripts/sprawdz_kontener.py
```

Adres publicznego sprawdzenia to http://127.0.0.1:5184/api/health. Port hosta 5184 jest mapowany na 8080 kontenera i dostępny tylko lokalnie. Dotychczasowy port 5072 pozostaje osobną starszą aplikacją.

Dockerfile używa SDK 10.0.404 w etapie build i ASP.NET Runtime 10.0.15 w etapie final. Wykonuje restore, build i publish. Do finalnego obrazu trafia wynik publish. Aplikacja działa jako użytkownik 1654. .dockerignore dopuszcza tylko potrzebne pliki i wyklucza m.in. lokalną bazę, .git, bin, obj, dane IDE, logi oraz pliki z sekretami.

### Konfiguracja i baza

| Wartość w Compose | Znaczenie |
| --- | --- |
| ASPNETCORE_ENVIRONMENT=Production | Bez Swagger UI i endpointu demonstracji błędu |
| ConnectionStrings__TaskFlow=Data Source=/data/taskflow.db;Foreign Keys=True | Osobny plik SQLite w kontenerze |
| ExternalServices__Calendar__UseStub=true | Jawny wybór danych testowych kalendarza |
| taskflow-data:/data | Zachowanie danych poza warstwą kontenera |

Migracja stosuje się przy starcie. Wolumen projektu Compose nazywa się taskflow-temat11_taskflow-data. Nie kopiuje lokalnego taskflow.db z katalogu API. Kalendarz Stub nie wymaga serwera zewnętrznego. Dla rzeczywistej usługi należy wyłączyć UseStub i ustawić jej dostępny BaseUrl. Localhost kontenera oznacza ten kontener.

/api/tasks bez tokenu daje 401. Dokumentacja /swagger i /openapi w Production daje 404. Lokalnych tokenów i user-secrets nie kopiujemy do obrazu. Do wykonywania operacji chronionych trzeba przekazać poprawną konfigurację JWT w środowisku uruchomienia. Nie wpisuj kluczy do Dockerfile, Compose ani YAML w repozytorium.

```bash
docker compose -p taskflow-temat11 logs --tail 50 api
docker compose -p taskflow-temat11 down
```

Down usuwa kontener i sieć, zachowuje bazę w wolumenie. Opcja -v usuwa także dane, więc nie jest częścią zwykłego zatrzymania. [Instrukcja krok po kroku](laboratoria/11-docker-i-ci/SPRAWDZENIE.md) wyjaśnia polecenia i diagnozowanie problemów.

### Pipeline i quality gate

Workflow .github/workflows/ci.yml, TaskFlow CI, uruchamia się po push. Job na ubuntu-24.04 wykonuje:

1. Checkout bez zachowania poświadczeń Git.
2. Setup .NET według global.json.
3. Restore TaskFlow.sln.
4. Release build z analizatorami Recommended i --warnaserror.
5. Wszystkie 71 testów i zapis TRX.
6. Kontrolę whitespace z pominięciem wygenerowanych migracji.
7. Budowę obrazu taskflow:ci.
8. Start kontenera w Production i sprawdzenie health, 401 oraz wyłączonej dokumentacji.
9. Zapis artefaktu wyniki-testow na 7 dni oraz sprzątnięcie kontenera.

Nieudany build, test, wymagana kontrola jakości, Docker build lub sprawdzenie kontenera oznacza nieudany job. Dalsze wymagane kroki po błędzie są pomijane. Zapis raportu i sprzątanie mają if: always(), dzięki czemu nieudany test nie gubi wyniku TRX. Nie ma continue-on-error dla wymaganych kontroli.

Dwa ograniczone wyjątki analizatora z Tematu 10 pozostają opisane w .editorconfig. Uprawnienia repozytorium w CI to contents: read. Testy korzystają z SQLite w pamięci i kontrolowanych zależności, bez user-secrets i produkcyjnych danych. CI nie publikuje obrazu do registry i nie wdraża usługi na zewnętrzny serwer. Nie ustawiono branch protection; pozytywny wynik CI jest sprawdzany przed scaleniem.

Wymaganą próbę negatywną wykonano przez celowe oczekiwanie Low zamiast High dla 24 godzin w teście priorytetu. Rzeczywisty przebieg zakończył się 70 poprawnymi i 1 błędnym testem, z pominięciem Docker build. Potem przywrócono poprawne oczekiwanie High. [Wyniki i linki do przebiegów](laboratoria/11-docker-i-ci/WYNIK.md) pokazują przyczynę i naprawę.

Przy błędzie otwórz Actions, wybierz run i pierwszy czerwony krok. Sprawdź log oraz TRX z artefaktu. Porównuj tę samą wersję kodu i SDK. Nie wypisuj sekretów podczas diagnozy.

Akcje sprawdzono w oficjalnych repozytoriach: [checkout v7.0.1](https://github.com/actions/checkout/releases/tag/v7.0.1), [setup-dotnet v6.1.0](https://github.com/actions/setup-dotnet/releases/tag/v6.1.0) i [upload-artifact v7.0.2](https://github.com/actions/upload-artifact/releases/tag/v7.0.2).

## Materiały Tematu 11

- [Ćwiczenie wprowadzające](laboratoria/11-docker-i-ci/WPROWADZENIE.md)
- [Odpowiedzi do 15 ćwiczeń](laboratoria/11-docker-i-ci/ODPOWIEDZI.md)
- [Podsumowanie zadania](laboratoria/11-docker-i-ci/PODSUMOWANIE.md)
- [Sprawdzenie krok po kroku](laboratoria/11-docker-i-ci/SPRAWDZENIE.md)
- [Wynik poprawnego i kontrolowanego błędnego CI](laboratoria/11-docker-i-ci/WYNIK.md)
- [Pull request](https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/12)


## Finalizacja projektu

Materiały końcowe są w [laboratoria/12-finalizacja](laboratoria/12-finalizacja/PODSUMOWANIE.md). Prezentacja jest w Markdown, a screeny są osobnymi plikami. To jeden projekt rozwijany w kolejnych tematach.

Na Macu najłatwiejszy start pokazu:

```bash
./Demo-TaskFlow.command
```

W drugim terminalu, z katalogu repozytorium:

```bash
python3 scripts/demo_final.py
```

Demo używa osobnej bazy i jawnego Stub. Wykonuje 15 żądań, sprawdza CRUD, JWT, odmowy i konflikt biznesowy, po czym usuwa własne zadanie. API zatrzymasz przez Control+C w pierwszym terminalu. Tokeny wygasają po 30 minutach. Szczegóły są w [DEMO.md](laboratoria/12-finalizacja/DEMO.md).

- [Prezentacja Markdown](laboratoria/12-finalizacja/PREZENTACJA.md)
- [Architektura i model](laboratoria/12-finalizacja/ARCHITEKTURA.md)
- [Pytania do obrony](laboratoria/12-finalizacja/OBRONA.md)
- [Wynik końcowego sprawdzenia](laboratoria/12-finalizacja/WYNIK.md)
- [Rejestr sprawdzenia rozwiązań](laboratoria/12-finalizacja/WERYFIKACJA.md)
- [Plan awaryjny i osobne screeny](laboratoria/12-finalizacja/plan-b/README.md)

## Znane ograniczenia

Obecna aplikacja ma API i Swagger, bez osobnego frontendu. Tokeny są deweloperskie, zadania wspólne, a kalendarz demonstracyjny. Pełny HTTP CRUD dotyczy zadań. Nie ma paginacji, ochrony przed nadpisaniem równoległej edycji ani produkcyjnego wdrożenia. Szczegóły z wpływem, obejściem i planem rozwoju są w [OGRANICZENIA.md](laboratoria/12-finalizacja/OGRANICZENIA.md).

## Wkład i przygotowanie do omówienia

Projekt jest indywidualny. [WKŁAD.md](laboratoria/12-finalizacja/WKŁAD.md) wskazuje jego obszary i rzeczy do wyjaśnienia. Przed obroną trzeba samodzielnie przećwiczyć pokaz i odpowiedzi. Wynik automatycznych kontroli nie potwierdza jeszcze umiejętności ustnego omówienia. Termin i forma w ramach ITS wymagają uzgodnienia z prowadzącym. Sprawdznie krok po kroku jest opisane w DEMO.md.
