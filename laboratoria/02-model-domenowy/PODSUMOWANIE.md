# Temat 2 - szkielet aplikacji i model domenowy

Kacper Nowakowski
Programowanie zaawansowane, laboratorium

## Adresy

- Repozytorium - https://github.com/Kvcpfer/PZL-Nowakowski-Kacper
- Pull request - https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/3
- Branch - `feature/domain-model`
- Diagram i opis - https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/blob/feature/domain-model/laboratoria/02-model-domenowy/MODEL.md

## Wykonany zakres

- Utworzyłem `TaskFlow.sln` i projekt ASP.NET Core `TaskFlow.Api`.
- Aplikacja uruchamia się i odpowiada przez HTTP.
- Dodałem encje `Project`, `TaskItem` i `Comment` z identyfikatorami.
- Dodałem relacje `Project 1:N TaskItem` i `TaskItem 1:N Comment`.
- Wprowadzono właściwości wymagane i opcjonalne oraz domyślne daty utworzenia.
- Dodałem enum `TaskStatus` z trzema wartościami.
- Dodałem osobne DTO `CreateTaskRequest` z czterema polami.
- Uzupełniono README o uruchomienie i sekcję Model domenowy.
- Przygotowałem diagram Mermaid zgodny z klasami.
- Zmiany wykonałem na osobnym branchu, w logicznych commitach.

## Diagram modelu

```mermaid
classDiagram
    Project "1" --> "0..*" TaskItem : Tasks
    TaskItem "1" --> "0..*" Comment : Comments
```

Klucze obce to `TaskItem.ProjectId` i `Comment.TaskItemId`. Zapis `0..*` oznacza pustą lub dowolnie liczną kolekcję w relacji jeden-do-wielu.

## Weryfikacja

Kompilacja Release z traktowaniem ostrzeżeń jako błędów przeszła bez błędów i ostrzeżeń. Projekt jest widoczny w solution. Uruchomienie według profilu `TaskFlow.Api` zwraca HTTP 200 i `{"application":"TaskFlow","status":"ok"}` pod adresem `http://127.0.0.1:5182/`.

Sprawdziłem połączenia obiektów przez referencje i kolekcje, status początkowy `Todo`, opcjonalne wartości `null` i daty UTC. Serializacja DTO zawiera pola `Title`, `Description`, `DueDate` i `ProjectId`.

## Uruchomienie

```bash
dotnet restore TaskFlow.sln
dotnet build TaskFlow.sln
dotnet run --project TaskFlow.Api
```

Na macOS można również uruchomić `Uruchom-TaskFlow.command`. Control+C zatrzymuje aplikację.
