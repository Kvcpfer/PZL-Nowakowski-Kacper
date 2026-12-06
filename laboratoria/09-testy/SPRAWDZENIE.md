# Jak uruchomić testy

Otwórz terminal w katalogu repozytorium `03-repozytorium-github`.

## 1. Uruchom cały zestaw

```bash
dotnet test TaskFlow.sln -c Release
```

Polecenie pobierze brakujące pakiety NuGet, skompiluje projekty i wykona testy. Do tego potrzebujesz .NET SDK 10. Po pobraniu pakietów testy nie wymagają połączenia z zewnętrznym API.

Nie trzeba uruchamiać TaskFlow, Dockera, mocka kalendarza ani przygotowywać tokenów. TestServer uruchamia aplikację w pamięci bez zajmowania portu 5182.

Oczekiwany wynik:

```text
Łącznie: 48, poprawne: 48, błędne: 0, pominięte: 0
```

## 2. Uruchom wybraną grupę

```bash
dotnet test TaskFlow.sln -c Release --filter "Category=Unit"
dotnet test TaskFlow.sln -c Release --filter "Category=Service"
dotnet test TaskFlow.sln -c Release --filter "Category=Api"
```

Unit ma 14 przypadków, Service 13, a Api 21. Unit sprawdza logikę z prostymi zależnościami testowymi. Service sprawdza usługę i relacyjny SQLite. Api przechodzi przez routing, bindowanie, middleware, DI, usługę, bazę oraz autoryzację.

## 3. Zapisz wynik do pliku

```bash
dotnet test TaskFlow.sln -c Release --logger "trx;LogFileName=temat-9.trx" --results-directory .local/test-results
```

TRX jest raportem testowym. Trafia do ignorowanego katalogu .local. Do oddania przygotowałem podsumowanie Markdown i czytelny WYNIK.md.

## 4. Zrozum prosty przykład

Otwórz TaskFlow.Tests/Unit/PriorityStrategyTests.cs. W pierwszym teście:

1. Arrange tworzy zadanie z terminem względem stałej daty.
2. Act wylicza priorytet.
3. Assert porównuje wynik z oczekiwanym.

Theory wykonuje ten sam scenariusz dla kilku granic. Nie korzysta z aktualnego zegara. Dlatego wynik nie zmienia się wraz z datą uruchomienia.

Następnie zobacz TaskFlow.Tests/Services/TaskServiceTests.cs. Test zmiany Todo na Done sprawdza zarówno wynik usługi, jak i ponowny odczyt stanu z bazy. Test cofnięcia Done potwierdza błąd i zachowanie danych.

## 5. Jak działa testowy host

TaskFlowFactory wybiera środowisko Testing. Przed uruchomieniem programu podmienia rejestrację bazy na własne SQLite :memory: i zastępuje kalendarz przez FakeExternalCalendarClient. Testowe role trafiają do TestAuthHandler. Ten handler istnieje w projekcie testowym.

Fabryka jest tworzona osobno w każdym teście i zamykana na końcu. Jej baza znika po zamknięciu połączenia. Zwykły plik taskflow.db pozostaje poza tym przepływem. Osobny test uruchamia dwa hosty i potwierdza niezależność ich danych.

Sprawdzenie błędnego scenariusza powinno skończyć się czerwonym wynikiem z nazwą konkretnego testu i oczekiwaną wartością. Do poprawienia jest przyczyna różnicy, a nie samo ukrycie nieudanego testu.
