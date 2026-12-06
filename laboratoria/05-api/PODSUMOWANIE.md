# Temat 5 - API TaskFlow

Kacper Nowakowski
Programowanie zaawansowane, laboratorium

## Adresy

- Repozytorium - https://github.com/Kvcpfer/PZL-Nowakowski-Kacper
- Pull request - https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/6
- Branch - `feature/tasks-api`

## Zasób i kontrakt

Pełny interfejs HTTP zadań jest w Minimal API pod bazowym adresem `http://127.0.0.1:5182/api/tasks`.

| Metoda | Adres | Wynik |
| --- | --- | --- |
| GET | /api/tasks | 200 i lista |
| GET | /api/tasks/{id} | 200 lub 404 |
| POST | /api/tasks | 201, DTO i Location |
| PUT | /api/tasks/{id} | 200, 400, 404 lub 409 |
| DELETE | /api/tasks/{id} | 204 lub 404 |

GET listy obsługuje `status`, `projectId` i `orderByDueDate`. Parametry można łączyć, np. `/api/tasks?status=Todo&projectId=1&orderByDueDate=true`. Błędny filtr daje 400, a poprawny filtr bez wyników pustą listę z 200.

`CreateTaskRequest` przyjmuje tytuł, opis, termin i identyfikator projektu. Status nowego zadania to Todo. `UpdateTaskRequest` przyjmuje te pola oraz wymagany status. `TaskResponse` zwraca Id, Title, Description, Status, CreatedAt, DueDate, ProjectId i Priority.

PUT zastępuje edytowalne dane. Brak opisu albo terminu ustawia null. Powtórzenie żądania nie tworzy nowego rekordu i zachowuje Id oraz CreatedAt. Daty w odpowiedzi są w UTC. Pola nadawane przez serwer i nawigacje encji nie należą do DTO wejściowych.

## Warstwa usług i walidacja

Endpointy korzystają z `ITaskService`. Nowe `UpdateAsync` sprawdza dane, pobiera zadanie i projekt oraz zapisuje zmianę. Warstwa HTTP nie wykonuje zapytań do DbContext.

Nieprawidłowe dane dają 400. Nieistniejące zadanie lub wskazany projekt dają 404. Archiwalny projekt i próba cofnięcia Done bez jawnego ponownego otwarcia dają 409. Zachowałem PATCH statusu oraz POST ponownego otwarcia z poprzedniego tematu.

## Minimal API i kontroler

Porównawcze `TasksController` obsługuje GET listy i GET po ID pod `/api/controller/tasks`. Odczyt listy ma te same filtry. Osobny prefiks zapobiega konfliktom tras. Oba podejścia używają tej samej usługi oraz DTO.

| Cecha | Minimal API | Controller |
| --- | --- | --- |
| Plik HTTP w projekcie | TaskEndpoints.cs | TasksController.cs |
| Routing | MapGroup i MapGet, MapPost, MapPut, MapDelete | Atrybuty Route i HttpGet |
| DI | Parametr endpointu | Konstruktor |
| Odpowiedzi | Results | ActionResult i metody ControllerBase |
| Parametry | Wiązanie parametrów endpointu | FromQuery i atrybuty walidacji |
| Zakres | Pełny CRUD oraz operacje statusu | Dwa odczyty porównawcze |

Każdy wariant ma tutaj jeden plik HTTP i wspólne pozostałe warstwy. Minimal API wybrałem jako główne podejście dla małej aplikacji. Kontrolery mogą być wygodniejsze przy większej liczbie zasobów i wspólnych konwencji zespołu.

## Sprawdzenie

28 listopada 2026 kompilacja Release z `--warnaserror` przeszła z 0 błędów i 0 ostrzeżeń.

- Poprawnie przeszły 63 sprawdzenia usług na osobnej bazie SQLite w pamięci.
- Potwierdziłem 91 odpowiedzi HTTP na osobnym pliku bazy.
- Oba odczyty zwróciły takie same dane w Minimal API i kontrolerze.
- Sprawdziłem filtry, brak wyników, brak zasobu i błędne requesty.
- Location z POST wskazało działający GET nowego zadania.
- PUT zmienił pola i projekt. Powtórzenie dało ten sam rezultat.
- Odrzucony PUT nie zmienił danych i nie ominął reguły Done.
- Sprawdziłem zapis i odczyt dat UTC, także z przesunięciem strefy.
- DELETE usunął zadanie, a kolejny odczyt dał 404.
- Wcześniejsza trasa `/tasks` oraz demonstracja CRUD nadal działają.

Dokumentacja README zawiera sekcję API. Przykładowe żądania są w `TaskFlow.Api/TaskFlow.Api.http`. Nie było potrzeby nowej migracji.
