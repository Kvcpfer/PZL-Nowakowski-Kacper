# Temat 2 - ćwiczenie wprowadzające

Kacper Nowakowski
Programowanie zaawansowane, laboratorium

## Szkielet aplikacji

Utworzyłem `TaskFlow.sln`, projekt ASP.NET Core `TaskFlow.Api` i dodałem projekt do solution.

```bash
dotnet new sln --name TaskFlow --format sln
dotnet new webapi --name TaskFlow.Api --framework net10.0 --no-openapi --no-https
dotnet sln TaskFlow.sln add TaskFlow.Api/TaskFlow.Api.csproj
```

## Model

W katalogu `TaskFlow.Api/Domain` przygotowałem `Project`, `TaskItem`, `Comment` oraz enum `TaskStatus` z wartościami `Todo`, `InProgress`, `Done`.

Relacje to `Project 1:N TaskItem` i `TaskItem 1:N Comment`. Encje mają identyfikatory, klucze obce, referencje i kolekcje. Model opisano w [MODEL.md](https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/blob/feature/domain-model/laboratoria/02-model-domenowy/MODEL.md).

## Uruchomienie i wynik

Sprawdzenie wykonałem 25 listopada 2026 na macOS ARM64 z .NET SDK 10.0.404.

```bash
dotnet restore TaskFlow.sln
dotnet build TaskFlow.sln -c Release --no-restore --warnaserror
dotnet run --project TaskFlow.Api
```

Kompilacja zakończyła się bez błędów i ostrzeżeń. `GET http://127.0.0.1:5182/` zwróciło HTTP 200 oraz odpowiedź poniżej.

```json
{"application":"TaskFlow","status":"ok"}
```

Sprawdziłem też utworzenie powiązanych obiektów projektu, zadania i komentarza. Referencje w obu kierunkach wskazywały właściwe obiekty, domyślny status wynosił `Todo`, opcjonalny opis i termin miały wartość `null`, a daty utworzenia były zapisane w UTC.

## Git

- Repozytorium - https://github.com/Kvcpfer/PZL-Nowakowski-Kacper
- Branch - `feature/domain-model`
- Pull request - https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/3
