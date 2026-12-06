# TaskFlow. Pokaz krok po kroku

Demo przygotowałem na macOS z .NET SDK 10.0.404. Windows ani maszyna wirtualna nie są potrzebne. Aplikacja ma API i Swagger, bez osobnego frontendu.

## 1. Przygotowanie przed pokazem

Otwórz terminal w katalogu repozytorium, czyli tam, gdzie jest TaskFlow.sln. W VS Code można wybrać Terminal, potem New Terminal.

```bash
dotnet restore TaskFlow.sln
dotnet build TaskFlow.sln -c Release --warnaserror
dotnet test TaskFlow.sln -c Release --no-build
```

Oczekiwany wynik: kompilacja bez błędów i ostrzeżeń oraz 71 poprawnych testów. Pierwsze pobranie pakietów wymaga internetu. Kolejne uruchomienia korzystają z lokalnych pakietów.

Przed spotkaniem otwórz też [PR #13](https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/13), [Actions](https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/actions) i PREZENTACJA.md. WYNIK.md zawiera zapis sprawdzenia. Warto mieć obraz Docker już zbudowany, aby nie czekać na pobieranie w czasie krótkiego pokazu.

## 2. Uruchom API

Na Macu otwórz Demo-TaskFlow.command albo wykonaj:

```bash
./Demo-TaskFlow.command
```

Skrypt tworzy świeże tokeny ważne 30 minut i uruchamia API. Pozostaw to okno terminala otwarte. Otwórz adres http://127.0.0.1:5182/swagger w przeglądarce. Powinna pojawić się lista endpointów i schematów.

Demo korzysta z osobnej bazy `.local/demo/taskflow.db`. Zwykła baza aplikacji nie jest używana w tym pokazie. W bazie demo istnieje projekt 1 oraz dane początkowe. Kalendarz działa jako Stub, co jest jawnie widoczne w polu source. Nie trzeba uruchamiać dodatkowego serwera na porcie 5190.

Gdy skrypt zgłosi zajęty port 5182, wróć do poprzedniego okna API i zatrzymaj je przez Control+C. Nie zamykaj przypadkowych procesów. Następnie uruchom skrypt ponownie.

## 3. Wykonaj przepływ

Otwórz drugi terminal w tym samym katalogu. Pierwszy nadal obsługuje API.

```bash
python3 scripts/demo_final.py
```

Skrypt odczytuje tokeny z lokalnego pliku i nie wypisuje ich. W terminalu pokazuje metodę, ścieżkę i status. Wykonuje te operacje:

| Etap | Co powinno się wydarzyć |
| --- | --- |
| Health | Publiczne 200 potwierdza działanie API |
| Brak tokenu | GET zadań daje 401 |
| Tożsamość | GET /api/me z tokenem Manager daje 200 i rolę Manager |
| Lista | Zapamiętanie zadań sprzed pokazu |
| Create | User tworzy jedno zadanie, odpowiedź 201 |
| Read | Odczyt tego zadania, 200 |
| Update | Manager zmienia tytuł i status, 200 |
| Odmowa | User nie może usunąć zadania, 403 |
| Kalendarz | Dla 25 grudnia Stub zwraca isHoliday=true |
| Zakończenie | Manager ustawia Done, 200 |
| Konflikt | Zwykłe cofnięcie Done do Todo daje 409 |
| Reopen | Jawne ponowne otwarcie daje 200 |
| Delete | Manager usuwa zadanie, 204 |
| Brak rekordu | Odczyt usuniętego zadania daje 404 |
| Lista po pokazie | Pozostałe zadania są zgodne ze stanem sprzed pokazu |

Na końcu powinien pojawić się tekst `Pokaz zakończony: 15 odpowiedzi zgodnych z oczekiwaniem. Własne zadanie usunięto.` Wynik bez tokenów jest w `.local/temat-12/demo-wynik.json`. Sprawdzenie pomija wyłącznie priorytet w porównaniu list, bo zależy on od bieżącego czasu. Skrypt nie usuwa cudzych zadań.

Tożsamość jest potwierdzana podpisanym tokenem JWT. Nie ma ekranu z loginem i hasłem ani produkcyjnego dostawcy tożsamości. Tokeny służą do lokalnych ćwiczeń. Gdy wygasną, zatrzymaj demo przez Control+C i uruchom Demo-TaskFlow.command ponownie.

## 4. Pokaż błąd w Swaggerze

Rozwiń GET /api/tasks, wybierz Try it out, a potem Execute bez ustawiania tokenu. Odpowiedź powinna mieć 401 i treść Problem Details. Wskaż errorCode, traceId oraz zgodny nagłówek X-Trace-Id. Ten sam identyfikator pozwala znaleźć żądanie w logu pierwszego terminala.

Nie trzeba pokazywać ani kopiować tokenu na ekran. Dodatnie scenariusze i odmowę 403 wykonuje skrypt. Dla próby 500 istnieje oddzielna instrukcja Tematu 7; zwykłe demo nie udostępnia endpointu rzucającego wyjątek.

## 5. Testy, CI i Docker

W drugim terminalu można ponownie uruchomić testy z punktu 1. Następnie w Actions otwórz ostatni poprawny przebieg bieżącej wersji. Pokaż kroki build, testy, formatowanie, budowę i sprawdzenie kontenera. Poprawny wynik jest wymagany dla całego przebiegu, nie tylko jednego kroku.

Jeżeli ma być pokazany kontener lokalnie, uruchom Docker Desktop i wykonaj:

```bash
docker build -t taskflow:local .
docker compose -p taskflow-demo up -d --no-build
python3 scripts/sprawdz_kontener.py
docker compose -p taskflow-demo down
```

Skrypt sprawdza adres 127.0.0.1:5184 i powinien potwierdzić 4/4. Kontener działa w Production. Health daje 200, zadania bez tokenu 401, a Swagger i OpenAPI 404. Osobny wolumen zachowuje bazę po down. Nie dodawaj `-v`, jeżeli chcesz zachować dane. Ten wariant pokazuje start i odmowę dostępu; pełny CRUD z tokenami jest w natywnym demo Development.

## 6. Plan siedmiu minut

| Czas | Co pokazać i powiedzieć |
| --- | --- |
| 0:00-0:30 | Cel: API do zadań przypisanych do projektów |
| 0:30-1:15 | Start i Swagger, osobna baza demo |
| 1:15-1:45 | Tożsamość JWT, różnica User i Manager |
| 1:45-3:00 | Przepływ create, read, update i delete ze skryptu |
| 3:00-3:40 | 401 bez tokenu i 403 dla User |
| 3:40-4:30 | Done, konflikt 409, reopen i traceId |
| 4:30-5:15 | Wynik 71 testów i przykład sprawdzanej reguły |
| 5:15-6:15 | Zielony pipeline oraz wynik 4/4 kontenera |
| 6:15-7:00 | Ograniczenia i jeden kierunek rozwoju |

W krótkim pokazie można omówić kolejne linie jednego wykonanego skryptu. Budowę obrazu przygotuj wcześniej. Prowadzący może poprosić o dodatkową operację lub wyjaśnienie kodu.

## 7. Plan B i zakończenie

Jeśli sieć lub lokalny proces przeszkodzi w pokazie, użyj plików z plan-b, WYNIK.md i diagramów ARCHITEKTURA.md. Jest tam zapis rzeczywistych odpowiedzi i schematu API. Powiedz, że pokazujesz zapis z 6 grudnia, a nie działający proces. Awarię startu sprawdź później na podstawie komunikatu, bez wyłączania autoryzacji.

Po pokazie zatrzymaj natywne API przez Control+C w pierwszym terminalu. Samodzielna próba opowiedzenia tego przepływu pozostaje do wykonania przed obroną.
