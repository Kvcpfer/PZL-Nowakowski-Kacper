# TaskFlow

Projekt na laboratoria z programowania zaawansowanego.

TaskFlow będzie prostym API do organizowania pracy zespołu. Model opisuje projekty, zadania i komentarze. Aktualny etap obejmuje działający szkielet ASP.NET Core i klasy domenowe.

## Planowane technologie

- C# i ASP.NET Core
- Entity Framework Core i SQLite
- Git i GitHub
- Testy automatyczne
- Docker

## Autor

Kacper Nowakowski. Projekt indywidualny.

## Status

Temat 2 - szkielet aplikacji i model domenowy. Aplikacja odpowiada na żądanie `GET /`. Model jest przygotowany do podłączenia bazy danych w kolejnym temacie.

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
