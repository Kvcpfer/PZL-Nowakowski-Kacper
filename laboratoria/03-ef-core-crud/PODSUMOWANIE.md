# Temat 3 - Entity Framework Core i CRUD

Kacper Nowakowski
Programowanie zaawansowane, laboratorium

## Adresy

- Repozytorium - https://github.com/Kvcpfer/PZL-Nowakowski-Kacper
- Pull request - https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/4
- Branch - `feature/ef-core-crud`

## Wykonany zakres

Dodano EF Core 10.0.15 z providerem SQLite. `AppDbContext` jest zarejestrowany w `Program.cs` i udostępnia `Projects`, `Tasks` oraz `Comments`. Konfiguracja połączenia wskazuje lokalny plik `TaskFlow.Api/taskflow.db`.

Migracja `InitialCreate` odtwarza tabele, klucze i dane przykładowe. Connection string do SQLite jest zapisany bez hasła. Git pomija bazę, jej pliki robocze i lokalne sekrety.

## Tabele i relacje

```text
Projects
  Id - klucz główny
  Name, Description, CreatedAt, IsArchived

Tasks
  Id - klucz główny
  ProjectId - klucz obcy do Projects.Id
  Title, Description, Status, CreatedAt, DueDate

Comments
  Id - klucz główny
  TaskItemId - klucz obcy do Tasks.Id
  Content, CreatedAt
```

Relacje to `Projects 1:N Tasks` oraz `Tasks 1:N Comments`. Usunięcie projektu z zadaniami jest blokowane. Usunięcie zadania usuwa jego komentarze.

## CRUD i zapytania

`CrudDemo.RunAsync` wykonuje dodanie, odczyt, aktualizację i usunięcie danych. Operacje wykorzystują metody asynchroniczne. Demonstracja korzysta z transakcji i na końcu usuwa utworzone przez siebie rekordy.

Wykonywane są cztery zapytania LINQ - wszystkie zadania, zadania `Todo`, zadania jednego projektu i zadania posortowane po terminie. Odczyty korzystają z `AsNoTracking`. Zmiana statusu korzysta z encji śledzonej przez kontekst.

## Uruchomienie

```bash
dotnet restore TaskFlow.sln
dotnet tool restore
dotnet ef database update --project TaskFlow.Api --startup-project TaskFlow.Api
dotnet run --project TaskFlow.Api -- --DemoCrud=true
```

Zwykłe uruchomienie aplikacji odbywa się przez `dotnet run --project TaskFlow.Api` albo `Uruchom-TaskFlow.command` na Macu. Serwer odpowiada pod adresem `http://127.0.0.1:5182/`.

## Wyniki sprawdzenia

Sprawdzenie wykonano 26 listopada 2026. Kompilacja Release zakończyła się bez błędów i ostrzeżeń. Model jest zgodny z zapisaną migracją.

- Odtworzono bazę w osobnym, pustym pliku.
- Demonstracja dodała projekt, zadanie i komentarz.
- Odczyt zwrócił 3 zadania, w tym 2 o statusie `Todo`, oraz 1 zadanie nowego projektu.
- `AsNoTracking` zwróciło encję w stanie `Detached`.
- Zapisany status zadania zmienił się na `Done`.
- Usunięty komentarz przestał istnieć.
- Ponowne uruchomienie demonstracji również się powiodło.
- Po zakończeniu zostały dane przykładowe - 1 projekt, 2 zadania i 1 komentarz.
- Sprawdzono wymagane pole nazwy, klucze obce, blokadę usuwania projektu i kaskadowe usuwanie komentarzy.

Zebrane wyniki potwierdzają działanie zapisu i odczytu. Dalsza walidacjia danych będzie rozwijana razem z warstwą usług i API.
