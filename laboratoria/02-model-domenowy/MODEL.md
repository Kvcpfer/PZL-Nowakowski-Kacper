# Model domenowy TaskFlow

Model służy do organizowania projektów, zadań i komentarzy. Klasy znajdują się w `TaskFlow.Api/Domain`, a DTO w `TaskFlow.Api/Dtos`.

## Encje

`Project` ma `Id`, wymaganą nazwę `Name`, opcjonalny opis `Description`, datę utworzenia `CreatedAt`, znacznik `IsArchived` i kolekcję `Tasks`. Nowy projekt może mieć pustą listę zadań.

`TaskItem` ma `Id`, wymagany tytuł `Title`, opcjonalny opis `Description`, status `Status`, datę utworzenia `CreatedAt`, opcjonalny termin `DueDate`, klucz `ProjectId`, referencję `Project` i kolekcję `Comments`.

`Comment` ma `Id`, wymaganą treść `Content`, datę utworzenia `CreatedAt`, klucz `TaskItemId` i referencję `TaskItem`.

Daty utworzenia otrzymują domyślnie `DateTime.UtcNow`. Identyfikatory są typu `int`. Generowanie identyfikatorów podczas zapisu będzie obsługiwane w etapie bazy danych.

## Relacje i diagram

Jeden projekt może mieć wiele zadań. Każde zadanie należy do jednego projektu. Jedno zadanie może mieć wiele komentarzy. Każdy komentarz należy do jednego zadania.

```mermaid
classDiagram
    class Project {
        int Id
        string Name
        string? Description
        DateTime CreatedAt
        bool IsArchived
    }
    class TaskItem {
        int Id
        string Title
        string? Description
        TaskStatus Status
        DateTime CreatedAt
        DateTime? DueDate
        int ProjectId
    }
    class Comment {
        int Id
        string Content
        DateTime CreatedAt
        int TaskItemId
    }
    Project "1" --> "0..*" TaskItem : Tasks
    TaskItem "1" --> "0..*" Comment : Comments
```

Zapis `0..*` oznacza pustą lub dowolnie liczną kolekcję. Odpowiada relacji jeden-do-wielu. `ProjectId` łączy zadanie z projektem, a `TaskItemId` łączy komentarz z zadaniem. Właściwości `Project`, `TaskItem`, `Tasks` i `Comments` pozwalają przechodzić między powiązanymi obiektami w kodzie C#.

## Właściwości wymagane i opcjonalne

`required` oznacza obowiązek podania właściwości przy tworzeniu obiektu w C#. Dotyczy `Project.Name`, `TaskItem.Title`, `Comment.Content` i referencji do obiektów nadrzędnych. Sprawdzenie, czy podany tekst jest pusty, będzie elementem walidacji danych.

`string?` pozwala pominąć opis. `DateTime?` pozwala utworzyć zadanie bez terminu. Wymagane referencje do projektu i zadania odpowiadają wymaganym relacjom nadrzędnym. Kolekcje są od razu inicjalizowane pustymi listami.

## Status zadania

Enum `TaskStatus` zawiera `Todo`, `InProgress` i `Done`. Nowe zadanie otrzymuje domyślnie `Todo`. Enum porządkuje zamknięty zbiór statusów.

## DTO

`CreateTaskRequest` opisuje dane potrzebne od klienta przy tworzeniu zadania.

- `Title` jest wymaganym tytułem.
- `Description` jest opcjonalnym opisem.
- `DueDate` jest opcjonalnym terminem.
- `ProjectId` wskazuje projekt.

Identyfikator nowego zadania, czas utworzenia i początkowy status ustala aplikacja lub baza. Kolekcja komentarzy i referencja do całego projektu należą do modelu. DTO ma własny zestaw czterech pól.
