# Temat 9. Uruchomienie testów

Wymagany jest .NET SDK 10. Polecenia dotyczą katalogu z TaskFlow.sln.

## Cały zestaw

```bash
dotnet test TaskFlow.sln -c Release
```

Polecenie pobiera brakujące pakiety, kompiluje projekty i wykonuje testy. TestServer uruchamia aplikację w pamięci. Osobne API, Docker, mock kalendarza i tokeny nie są potrzebne.

W Temacie 9 zestaw miał 48 przypadków: Unit 14, Service 13 i Api 21. Wynik z 1 grudnia 2026 jest w [WYNIK.md](WYNIK.md). Końcowa wersja po Temacie 10 ma 71 przypadków: Unit 35, Service 15 i Api 21.

## Grupy testów

```bash
dotnet test TaskFlow.sln -c Release --filter "Category=Unit"
dotnet test TaskFlow.sln -c Release --filter "Category=Service"
dotnet test TaskFlow.sln -c Release --filter "Category=Api"
```

Unit sprawdza logikę, Service usługi z SQLite, a Api przepływ HTTP wraz z autoryzacją i zapisem.

## Raport TRX

```bash
dotnet test TaskFlow.sln -c Release --logger "trx;LogFileName=temat-9.trx" --results-directory .local/test-results
```

Raport trafia do ignorowanego katalogu .local/test-results.

## Budowa testu

W TaskFlow.Tests/Unit/PriorityStrategyTests.cs:

1. Arrange tworzy zadanie z terminem względem stałej daty.
2. Act wylicza priorytet.
3. Assert porównuje wynik z oczekiwaniem.

Theory sprawdza kilka granic bez użycia bieżącego zegara. W TaskFlow.Tests/Services/TaskServiceTests.cs próby zmiany statusu sprawdzają wynik usługi i ponowny odczyt danych z bazy.

## Izolacja

TaskFlowFactory wybiera środowisko Testing, osobną SQLite w pamięci, FakeExternalCalendarClient i TestAuthHandler. Każdy test zamyka własny host i połączenie. Baza aplikacji pozostaje poza tym przepływem. Osobny test potwierdza niezależność danych dwóch hostów.
