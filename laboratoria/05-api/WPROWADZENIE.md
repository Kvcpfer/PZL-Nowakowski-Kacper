# Temat 5 - ćwiczenie wprowadzające

Kacper Nowakowski
Programowanie zaawansowane, laboratorium

## Przygotowanie i DTO

Pracę wykonałem na branchu `feature/tasks-api`. Wykorzystano usługę z Tematu 4 i istniejące `CreateTaskRequest` oraz `TaskResponse`. Dodałem `UpdateTaskRequest`.

Tworzenie wymaga tytułu i identyfikatora projektu. Status nowego zadania to Todo. Pełna aktualizacja wymaga tytułu, statusu i identyfikatora projektu. Opis i termin są opcjonalne. Identyfikator zadania pochodzi z trasy, a nie z body.

## Minimal API

Endpointy są pogrupowane przez `MapGroup("/api/tasks")` w `TaskEndpoints.cs`.

| Metoda | Adres | Poprawny wynik |
| --- | --- | --- |
| GET | /api/tasks | 200 i lista |
| GET | /api/tasks/{id} | 200 i zadanie albo 404 |
| POST | /api/tasks | 201, zadanie i Location |
| PUT | /api/tasks/{id} | 200 i zmienione zadanie |
| DELETE | /api/tasks/{id} | 204 bez treści |

Brak rekordu przy PUT i DELETE również daje 404. Błędne dane dają 400. Konflikt reguły biznesowej daje 409.

GET listy obsługuje query string.

```http
GET /api/tasks?status=Todo&projectId=1&orderByDueDate=true
```

Filtry są przekazywane do `ITaskService.GetAllAsync`. Logika zapytań i zapis pozostają w `TaskService`. `PUT` wywołuje nowe `UpdateAsync` i przestrzega reguły ponownego otwarcia z Tematu 4.

## Kontroler

Dodałem `TasksController` z `[ApiController]` i trasą `/api/controller/tasks`. Implementuje GET listy z filtrami oraz GET po ID. Korzysta z `ITaskService` przekazanego przez konstruktor.

```csharp
builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));
app.MapControllers();
```

Konfiguracja JSON zachowuje tekstowe statusy także w kontrolerze. Osobny prefiks pozwala uruchomić oba podejścia jednocześnie bez konfliktu tras.

## Porównanie

Każde podejście ma jeden plik HTTP. Wspólne DTO, serwis i rejestracja jego zależności są używane przez oba. Minimal API ma mapowania metod, a kontroler metody klasy oznaczone atrybutami. Minimal API otrzymuje usługę przez parametr endpointu, a kontroler przez konstruktor.

W tym projekcie Minimal API realizuje pełny CRUD. Kontroler ma porównawcze dwa odczyty. Dla małej aplikacji mapowania w jednym pliku są czytelne. Przy większej liczbie zasobów kontrolery mogą ułatwić utrzymanie wspólnych konwencji.

## Wynik

28 listopada 2026 kompilacja Release z `--warnaserror` przeszła bez błędów i ostrzeżeń. Sprawdziłem 63 przypadki usług oraz 91 odpowiedzi HTTP. Oba odczyty zwróciły takie same dane. Potwierdziłem filtrowanie, PUT, DELETE, obsługę błędów i zachowanie reguły Done. Wcześniejsza demonstracja CRUD i trasa `/tasks` nadal działają.

- Repozytorium - https://github.com/Kvcpfer/PZL-Nowakowski-Kacper
- Pull request - https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/6
