# Temat 3 - ćwiczenie wprowadzające

Kacper Nowakowski
Programowanie zaawansowane, laboratorium

## Przygotowanie

Pracę rozpocząłem na branchu `feature/ef-core`. Dodałem pakiety `Microsoft.EntityFrameworkCore.Sqlite` i `Microsoft.EntityFrameworkCore.Design` w wersji 10.0.15 oraz lokalne narzędzie `dotnet-ef` w tej samej wersji. Ta konfiguracja korzysta z lokalnego pliku SQLite.

## Kontekst i połączenie

Utworzyłem `AppDbContext` z trzema zbiorami.

```csharp
public DbSet<Project> Projects => Set<Project>();
public DbSet<TaskItem> Tasks => Set<TaskItem>();
public DbSet<Comment> Comments => Set<Comment>();
```

W `Program.cs` zarejestrowano kontekst przez `AddDbContext` i `UseSqlite`. Connection string znajduje się w konfiguracji aplikacji.

```text
Data Source=taskflow.db;Foreign Keys=True
```

## Migracja i baza

Utworzyłem migrację `InitialCreate` i zastosowałem ją do bazy.

```bash
dotnet tool restore
dotnet ef migrations add InitialCreate --project TaskFlow.Api --startup-project TaskFlow.Api --output-dir Data/Migrations
dotnet ef database update --project TaskFlow.Api --startup-project TaskFlow.Api
```

Migracja jest już zapisana w repozytorium. Przy odtwarzaniu bazy wystarczy `dotnet ef database update` z parametrami projektu pokazanymi wyżej.

Powstały tabele `Projects`, `Tasks` i `Comments`. Każda ma klucz główny `Id`. `Tasks.ProjectId` wskazuje projekt, a `Comments.TaskItemId` wskazuje zadanie.

## CRUD

```bash
dotnet run --project TaskFlow.Api -- --DemoCrud=true
```

Demonstracja dodaje projekt i zadanie, pobiera dane, zmienia status zadania na `Done` oraz usuwa wybrany komentarz testowy. Na końcu usuwa pozostałe własne rekordy. Dane z migracji zostają w bazie.

## Wynik sprawdzenia

Sprawdzenie wykonałem 26 listopada 2026 na macOS ARM64 z .NET SDK 10.0.404.

- Kompilacja Release przeszła bez błędów i ostrzeżeń.
- Migracja utworzyła bazę i dane przykładowe.
- Demonstracja CRUD przeszła dwa razy.
- Po obu przebiegach w bazie zostały 1 projekt, 2 zadania i 1 komentarz.
- Odtworzenie w osobnym, pustym pliku bazy również się powiodło.

## Adresy

- Repozytorium - https://github.com/Kvcpfer/PZL-Nowakowski-Kacper
- Pull request - https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/4
- Końcowy branch zadania - `feature/ef-core-crud`
