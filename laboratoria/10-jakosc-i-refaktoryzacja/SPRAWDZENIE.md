# Temat 10 - sprawdzenie krok po kroku

Potrzebujesz .NET SDK 10. Otwórz terminal w katalogu repozytorium PZL-Nowakowski-Kacper, gdzie znajduje się TaskFlow.sln. Te kroki nie wymagają Windows, Dockera, logowania ani uruchamiania serwera.

## 1. Pobranie zależności

```bash
dotnet restore TaskFlow.sln
```

Polecenie pobiera pakiety wskazane w projektach. Przy pierwszym uruchomieniu potrzebny jest internet.

## 2. Czysta kompilacja i analizatory

```bash
dotnet clean TaskFlow.sln -c Release
dotnet build TaskFlow.sln -c Release --no-incremental --warnaserror
```

Kompilacja sprawdza, czy kod da się zbudować. Analizatory badają go bez uruchamiania API. --warnaserror powoduje niepowodzenie polecenia przy ostrzeżeniu. Oczekiwany wynik: sukces, 0 błędów, 0 ostrzeżeń.

Tryb Recommended jest zapisany w Directory.Build.props. Dwa lokalne wyjątki opisano w .editorconfig i raporcie zadania. Nie dopisuj operatora ! ani wyłączenia reguły tylko po to, żeby usunąć komunikat.

## 3. Testy i zapis wyniku

```bash
dotnet test TaskFlow.sln -c Release --no-build --logger "trx;LogFileName=sprawdzenie.trx" --results-directory .local/temat-10
```

Oczekiwany wynik: 71 poprawnych testów, 0 błędnych i 0 pominiętych. Raport będzie w .local/temat-10/sprawdzenie.trx. --no-build korzysta z kompilacji wykonanej w poprzednim kroku.

Same nowe testy klienta kalendarza można uruchomić tak:

```bash
dotnet test TaskFlow.sln -c Release --no-build --filter "FullyQualifiedName~ExternalCalendarClientTests"
```

Powinno przejść 21 przypadków. Handler zwraca dane w pamięci, więc nie łączy się z adresem calendar.test.

## 4. Formatowanie

```bash
dotnet format whitespace TaskFlow.sln --no-restore --verify-no-changes --exclude TaskFlow.Api/Data/Migrations
```

Polecenie tylko sprawdza odstępy. Nie zmienia plików. Kod zakończenia 0 oznacza poprawny wynik. Wygenerowane migracje są pomijane, żeby nie zmieniać ich mechanicznie.

## 5. Zgodność modelu bazy

```bash
dotnet tool restore
dotnet ef migrations has-pending-model-changes --project TaskFlow.Api --configuration Release --no-build
```

Oczekiwana informacja: brak zmian modelu od ostatniej migracji. Przeniesienie limitów do TaskLimits zachowało wartości 120 i 1000.

## 6. Porównanie zmian

Otwórz [PR nr 11](https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/11) i zakładkę Files changed. Sprawdź TaskRequestValidator, TaskLimits, EnsureSuccessfulStatus i MapHolidays. W PODSUMOWANIE.md jest tabela przed i po, a WYNIK.md zawiera wynik wykonanych kontroli.

Najważniejsze jest wyjaśnienie celu każdej zmiany. Sprawdzenie nie kończy się na samym komunikacie o poprawnej kompilacji.
