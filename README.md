# TaskFlow

Projekt na laboratoria z programowania zaawansowanego.

TaskFlow służy do organizowania projektów, zadań i komentarzy. Aktualny etap obejmuje zapis w SQLite i prostą demonstracje CRUD uruchamianą w terminalu.

## Planowane technologie

- C# i ASP.NET Core
- Entity Framework Core i SQLite
- Git i GitHub
- Testy automatyczne
- Docker

## Autor

Kacper Nowakowski. Projekt indywidualny.

## Status

Temat 3 - Entity Framework Core i operacje CRUD. Aplikacja korzysta z trwałej bazy. `GET /` potwierdza uruchomienie serwera.

## Uruchomienie

Potrzebujesz .NET SDK 10. Otwórz terminal w katalogu repozytorium i wykonaj polecenia poniżej.

```bash
dotnet restore TaskFlow.sln
dotnet build TaskFlow.sln
dotnet run --project TaskFlow.Api
```

Otwórz `http://127.0.0.1:5182/`. Oczekiwana odpowiedź ma status HTTP 200 i treść poniżej.

```json
{"application":"TaskFlow","status":"ok"}
```

Na Macu możesz też kliknąć dwukrotnie `Uruchom-TaskFlow.command`. Zatrzymasz aplikację przez Control+C w oknie terminala.

## Struktura

```text
TaskFlow.sln
TaskFlow.Api/
  Program.cs
  appsettings.json
  Domain/
    Project.cs
    TaskItem.cs
    Comment.cs
    TaskStatus.cs
  Dtos/
    CreateTaskRequest.cs
  Data/
    AppDbContext.cs
    CrudDemo.cs
    Migrations/
laboratoria/
```

`TaskFlow.sln` grupuje projekty. `TaskFlow.Api.csproj` określa ustawienia aplikacji. `Program.cs` tworzy aplikację i udostępnia jej pierwszy adres HTTP.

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

Ograniczenia tego etapu dotyczą lokalnej bazy plikowej i demonstracji danych w terminalu. SQLite przechowuje daty jako tekst. `HasMaxLength` opisuje długości w modelu EF Core, a sprawdzenie długości tekstu wymaga walidacji w aplikacji. Plik bazy i jej pliki robocze są pomijane przez Git.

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
