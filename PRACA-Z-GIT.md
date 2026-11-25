# Praca z Git

Repozytorium będzie rozwijane przez kolejne tematy laboratorium.

## Codzienna praca

1. Sprawdzam bieżącą gałąź i zmienione pliki przez `git status`.
2. Przygotowuję jedną konkretną zmianę na gałęzi roboczej.
3. Sprawdzam różnice przez `git diff`.
4. Dodaję wybrane pliki przez `git add nazwa-pliku`.
5. Zapisuję commit z opisem zmiany.
6. Wysyłam gałąź do GitHub i tworzę pull request.
7. Przeglądam zmiany, poprawiam uwagi i wykonuję merge.

## Sprawdzenie historii

```bash
git branch
git log --all --graph --oneline
git diff --check
```

`git branch` pokazuje gałęzie. `git log` pokazuje historię zmian i scalenia. `git diff --check` sprawdza m.in. zbędne spacje w zmienionych liniach.

## Gałęzie z Tematu 1

- `main` - główna wersja projektu.
- `feature/opis-projektu` - opis aplikacji i przygotowanego środowiska. Gałąź została scalona lokalnie.
- `feature/temat-1-git` - odpowiedzi do ćwiczeń i opis pracy z Git. Zmiany są przedstawiane w pull requeście.

Przed wysłaniem zmian trzeba sprawdzić, czy Git pomija lokalne hasła, tokeny, bazę i wyniki kompilacji. Służy do tego `.gitignore` oraz kontrola listy zmienionych plików.
