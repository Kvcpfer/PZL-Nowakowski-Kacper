# Temat 9 - testy TaskFlow

Kacper Nowakowski
Programowanie zaawansowane, laboratorium

Repozytorium: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper
Pull request: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/10
Branch: `feature/unit-integration-tests`

## Zestaw testów

Dodałem projekt TaskFlow.Tests do solution. Używa xUnit 2.9.3 i Microsoft.NET.Test.Sdk 17.14.1. Testowy host pochodzi z Microsoft.AspNetCore.Mvc.Testing 10.0.15. Testy mają układ AAA, czytelne nazwy i mogą działać bez uruchomionego serwera.

| Grupa | Liczba przypadków | Zakres |
| --- | --- | --- |
| Unit | 14 | Priorytety i CalendarService z fake, bez bazy i sieci |
| Service | 13 | TaskService i prawdziwy SQLite w pamięci |
| Api | 21 | Pełny potok HTTP aplikacji w testowym hoście |
| Razem | 48 | 48 poprawnych, 0 błędnych, 0 pominiętych |

Tabela pokazuje stan po Temacie 9. W Temacie 10 dodałem 23 przypadki, więc końcowy main ma 71 testów. Przypadki z Theory są liczone osobno dla każdego zestawu danych. Testy Service korzystają z relacyjnej bazy, dlatego są oddzielone od testów jednostkowych.

## Najważniejsze scenariusze

- Priorytet dokładnie na granicy 24 i 72 godzin oraz po przekroczeniu granicy.
- Zadanie bez terminu i zadanie Done mają niski priorytet.
- Święto i zwykła data z kontrolowanego kalendarza.
- Brak zadania lub terminu nie powoduje wywołania kalendarza.
- Błąd kalendarza jest przekazywany dalej, a CancellationToken trafia do klienta.
- Poprawne tworzenie zadania, przycięcie tytułu i zapis w bazie.
- Granice tytułu: 0, 1, 120 i 121 znaków.
- Brak projektu i projekt archiwalny odrzucają zapis.
- Todo -> Done działa; cofnięcie Done na Todo lub InProgress daje konflikt.
- Aktualizacja nie omija reguły Done i nie zmienia innych pól po odrzuceniu.
- Reopen zapisuje Todo, a usunięcie zadania usuwa jego komentarze.
- GET daje 200 z DTO, brak rekordu daje 404, POST daje 201 i Location.
- Błędne dane i JSON dają 400, konflikt daje 409.
- Brak użytkownika daje 401, brak roli daje 403, Manager i Admin mogą usuwać.
- Polityka tasks.write jest sprawdzana niezależnie od roli.
- Błędy kalendarza dają 502/503/504, a nieoczekiwany wyjątek bezpieczne 500.
- Problem Details zawiera status, errorCode i zgodne traceId w treści oraz nagłówku.
- Dwie fabryki aplikacji mają niezależne dane.

Sprawdzenie święta jest osobnym odczytem w CalendarService z Tematu 8.

## Izolacja

Każdy test usługi otwiera własne połączenie SQLite :memory:. Każda fabryka API ma osobne takie połączenie. Migracja tworzy tabele i stałe dane. Po zakończeniu testu zamykam kontekst, host i połączenie. Testy nie współdzielą zmienianego stanu.

FakeExternalCalendarClient zastępuje dostawcę kalendarza. TestAuthHandler dostarcza kontrolowane role i claims tylko w projekcie testowym. Pozwala sprawdzić polityki bez aktywnych JWT. Zwykły program zachowuje dotychczasowe uwierzytelnianie. Test z prawdziwym Bearer sprawdza odrzucenie błędnego tokenu; poprawny podpis JWT był sprawdzany w Temacie 6.

Nie dodałem nowych reguł ani tabel. W kodzie aplikacji udostępniono klasę Program przez public partial class, żeby WebApplicationFactory mogła uruchomić istniejący program.

## Wynik

1 grudnia 2026 kompilacja Release z --warnaserror zakończyła się z 0 błędów i 0 ostrzeżeń. Dwa pełne uruchomienia dały po 48/48 poprawnych przypadków. Porównanie SHA-256 plików zwykłej bazy przed i po testach potwierdziło, że nie zostały zmienione.

Wyniki TRX zapisałem lokalnie w .local/test-results. Czytelny raport jest w `laboratoria/09-testy/WYNIK.md`. Instrukcja uruchomienia jest w SPRAWDZENIE.md, a README ma sekcję Testy.
