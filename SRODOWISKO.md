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

Wersje narzędzi sprawdziłem poleceniami:

```bash
git --version
dotnet --version
docker compose version
```

.NET jest zainstalowany w `~/.dotnet`. Ścieżka została dodana do konfiguracji Zsh.

Ustawienie ścieżki w bieżącej sesji:

```bash
export PATH="$HOME/.dotnet:$PATH"
dotnet --version
```

## Stan projektu

W Temacie 1 przygotowałem repozytorium i środowisko. Szkielet ASP.NET Core dodałem w Temacie 2. Uruchomienie końcowej wersji opisuje [README](README.md).
