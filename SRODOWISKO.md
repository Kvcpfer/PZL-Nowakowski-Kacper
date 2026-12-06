# Środowisko projektu

Sprawdzenie wykonałem 25 listopada 2026 na macOS z procesorem Apple ARM64.

| Narzędzie | Wersja lub informacja |
| --- | --- |
| Git | 2.55.0 |
| .NET SDK | 10.0.404 |
| Edytor | Visual Studio Code z C# Dev Kit |
| Docker Engine | 29.4.1 |
| Docker Compose | 5.1.3 |

## Sprawdzenie narzędzi

W terminalu wykonujemy polecenia poniżej.

```bash
git --version
dotnet --version
docker compose version
```

Na tym Macu .NET jest zainstalowany w `~/.dotnet`. Jego ścieżka jest dodana do konfiguracji Zsh. W nowym terminalu polecenie `dotnet` działa bez dodatkowych ustawień.

Jeżeli w innym oknie terminala .NET nie jest rozpoznawany, można dodać ścieżkę na czas tej sesji.

```bash
export PATH="$HOME/.dotnet:$PATH"
dotnet --version
```

## Stan projektu

Ten etap zawiera przygotowanie repozytorium i środowiska. Szkielet ASP.NET Core zostanie dodany w Temacie 2. Instrukcja uruchomienia aplikacji będzie uzupełniona razem z kodem.
