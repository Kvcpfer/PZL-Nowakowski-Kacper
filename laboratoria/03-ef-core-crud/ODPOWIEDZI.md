# Temat 3 - ćwiczenia utrwalające

Kacper Nowakowski
Programowanie zaawansowane, laboratorium

## 1. Model a tabela

Dla podanej encji `Project` wybieram tabelę `Projects`.

| Kolumna | Typ w SQLite | Wartość wymagana |
| --- | --- | --- |
| Id | INTEGER | Tak, klucz główny |
| Name | TEXT | Tak |
| Description | TEXT | Nie, może mieć null |
| CreatedAt | TEXT | Tak |

EF Core odwzorowuje `int` na liczbę całkowitą, a tekst i datę na kolumny obsługiwane przez SQLite. `Id` identyfikuje projekt. `Description` jest opcjonalne, bo projekt może zostać utworzony bez opisu.

W modelu TaskFlow jest jeszcze `IsArchived`, zapisywane jako `INTEGER`. Wynika to z dodatkowej właściwości encji z poprzedniego tematu.

## 2. Relacja Project 1:N TaskItem

- Tabela nadrzędna to `Projects`.
- Tabela podrzędna to `Tasks`.
- Klucz główny projektu to `Projects.Id`.
- Klucz główny zadania to `Tasks.Id`.
- Klucz obcy to `Tasks.ProjectId`, który wskazuje `Projects.Id`.

Projekt może mieć wiele zadań. Każde zadanie należy do jednego projektu. W tym modelu usunięcie projektu z zadaniami jest blokowane przez `RESTRICT`.

## 3. Pseudokod CRUD dla TaskItem

Create - dodanie zadania.

```text
pobierz projekt o podanym identyfikatorze
jeżeli projekt nie istnieje, zakończ operację
sprawdzenie danych zadania
utwórz TaskItem z tytułem, projektem i statusem Todo
dodaj zadanie do db.Tasks
zapisz zmiany asynchronicznie
```

Read - odczyt zadania.

```text
pobierz zadanie z db.Tasks po identyfikatorze
jeżeli zadanie nie istnieje, zwróć informację o braku rekordu
zwróć odczytane dane
```

Update - zmiana statusu.

```text
pobierz zadanie do edycji
jeżeli zadanie nie istnieje, zakończ operację
sprawdzenie nowego statusu
ustaw status zadania
zapisz zmiany asynchronicznie
```

Delete - usunięcie zadania.

```text
pobierz zadanie po identyfikatorze
jeżeli zadanie nie istnieje, zakończ operację
sprawdzenie zależności i reguły usuwania
usuń zadanie z db.Tasks
zapisz zmiany asynchronicznie
```

## 4. Zapytania LINQ

Przyjmuję, że `db` jest obiektem `AppDbContext`, a `projectId` wskazuje wybrany projekt. W poniższych przykładach `TaskStatus` oznacza enum z `TaskFlow.Api.Domain`.

Wszystkie zadania.

```csharp
var allTasks = await db.Tasks.AsNoTracking().ToListAsync();
```

Zadania o statusie Todo.

```csharp
var todoTasks = await db.Tasks.AsNoTracking()
    .Where(task => task.Status == TaskStatus.Todo)
    .ToListAsync();
```

Zadania wybranego projektu.

```csharp
var projectTasks = await db.Tasks.AsNoTracking()
    .Where(task => task.ProjectId == projectId)
    .ToListAsync();
```

Zadania posortowane po terminie. Zadania bez terminu są na końcu, a identyfikator rozstrzyga kolejność przy takim samym terminie.

```csharp
var byDueDate = await db.Tasks.AsNoTracking()
    .OrderBy(task => task.DueDate == null)
    .ThenBy(task => task.DueDate)
    .ThenBy(task => task.Id)
    .ToListAsync();
```

## 5. Tracking i AsNoTracking

Przy pobraniu encji do edycji kontekst śledzi jej stan. Po zmianie właściwości `SaveChangesAsync` zapisuje zmianę. Przykładem jest pobranie zadania przez `FindAsync` i ustawienie statusu `Done`.

Przy odczycie wyłącznie do prezentacji można użyć `AsNoTracking`. Kontekst nie zaczyna wtedy śledzić obiektów zwróconych przez zapytanie. Takie odczytanie ma sens na liście zadań, gdy potrzebne są tylko dane do wyświetlenia.

W demonstracji odczytane przez `AsNoTracking` zadanie ma stan `Detached`. Do zmiany statusu pobierana jest encja śledzona. To sprawdzenie pokazuje różnicę między odczytem i edycją.
