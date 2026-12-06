# TaskFlow. Prezentacja projektu

Kacper Nowakowski, projekt indywidualny. Wersja przygotowana 6 grudnia 2026.

Repozytorium: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper

Końcowy PR: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/13

## 1. Problem i cel

Zadanie ma tytuł, opis, termin i status. Należy do projektu i może mieć komentarze. TaskFlow pozwala obsłużyć zadania przez API i kontroluje poprawność zmian.

Celem projektu jest połączenie kolejnych tematów kursu w działającą aplikację. Obecna wersja jest demonstracyjnym backendem.

## 2. Technologie i uruchomienie

C# i ASP.NET Core, EF Core, SQLite, xUnit, Docker oraz GitHub Actions. Projekt uruchamia się natywnie na Macu. Nie potrzebuje Windows ani maszyny wirtualnej.

Do pokazu służy Demo-TaskFlow.command, a do przeglądania operacji Swagger UI. Szczegóły uruchomienia są w DEMO.md.

## 3. Podział aplikacji

Endpoint przyjmuje żądanie i dobiera odpowiedź HTTP. TaskService pilnuje reguł i korzysta z AppDbContext. Osobna strategia oblicza priorytet, a klient kalendarza obsługuje zależność HTTP.

Zależności są przekazywane przez konstruktor. Diagram przepływu jest w ARCHITEKTURA.md. Nie dodano Repository, bo obecne zapytania są proste.

## 4. Model i baza

Project ma wiele TaskItem. TaskItem ma wiele Comment. Status zadania to Todo, InProgress albo Done. Opis i termin mogą być puste.

SQLite zapisuje dane lokalnie. Migracja tworzy tabele i dane początkowe. Usunięcie projektu z zadaniami jest blokowane, a usunięcie zadania usuwa jego komentarze.

## 5. API i DTO

Główne trasy są pod /api/tasks. Są odczyt, tworzenie, pełna aktualizacja, zmiana statusu, reopen i usunięcie. Lista przyjmuje filtry. Dwie operacje odczytu pokazano też w kontrolerze.

DTO oddzielają pola żądania i odpowiedzi od encji bazy. OpenAPI opisuje trasy, modele, statusy i Bearer. Dokumentacja jest dostępna w Development.

## 6. Reguła biznesowa

Zakończonego zadania nie można zwykłą edycją cofnąć do Todo lub InProgress. API zwraca konflikt 409. Osobna operacja reopen świadomie otwiera je ponownie.

Ta sama reguła działa przy PATCH i PUT. Testy sprawdzają również, że odrzucona edycja nie zmienia danych.

## 7. Bezpieczeństwo

Health jest publiczny. Operacje zadań wymagają JWT. Edycja wymaga claim permission=tasks.write, a usunięcie roli Manager albo Admin.

Bez tokenu jest 401. Poprawny token bez uprawnienia daje 403. Lokalny pokaz korzysta z krótkich tokenów user-jwts. Własny formularz logowania i produkcyjna tożsamość nie są częścią tej wersji.

## 8. Błędy i logowanie

Problem Details ma status, errorCode i traceId. Nagłówek X-Trace-Id wiąże odpowiedź z logiem. Globalny handler ukrywa wewnętrzny komunikat nieoczekiwanego wyjątku.

Logi JSON zawierają nazwane pola. Własne wpisy nie zapisują tokenów, tytułów, opisów ani treści żądań. Przykład 401 jest w osobnym zrzucie plan-b.

## 9. Integracja i async

Klient kalendarza pyta o dni testowe przez HTTP. Ma interfejs, DTO dostawcy, mapping, timeout i obsługę błędów. CancellationToken przechodzi przez kolejne warstwy.

Do stabilnego pokazu włączony jest Stub z dwiema datami. Odpowiedź jawnie podaje source=Stub. To nie jest pełna baza polskich świąt. Awaria kalendarza nie blokuje zwykłego CRUD.

## 10. Testy i jakość

Zestaw ma 71 przypadków: Unit 35, Service 15, Api 21. Testy używają stałych danych, SQLite w pamięci, testowego hosta i kontrolowanych zależności. Nie wymagają aktywnych tokenów ani zewnętrznej sieci.

Końcowy Release ma 0 błędów i ostrzeżeń przy Recommended oraz dwóch jawnie opisanych wyjątkach analizatorów. Osobno sprawdzane są formatowanie i zgodność migracji.

## 11. Docker i CI

Dockerfile rozdziela SDK i runtime. Kontener działa jako użytkownik 1654 i zapisuje bazę w osobnym /data. Lokalny Compose publikuje port tylko na 127.0.0.1:5184.

Pipeline wykonuje restore, build, 71 testów, formatowanie, budowę i sprawdzenie kontenera. Błąd zatrzymuje dalsze wymagane kroki. W Temacie 11 przeprowadzono rzeczywistą próbę błędnego testu i naprawę. Wyniki są zachowane w dokumentacji.

## 12. Weryfikacja i pokaz

WERYFIKACJA.md opisuje decyzje oraz sposób sprawdzenia rozwiązania. WYNIK.md zawiera rzeczywiste wyniki. Demo wykonuje 15 żądań: CRUD, tożsamość, 401, 403, 409, reopen, kalendarz i 404 po usunięciu.

Plan B obejmuje zrzuty, OpenAPI, diagram i zapis wyników. Instrukcja siedmiominutowego pokazu jest w DEMO.md. Sprawdznie automatyczne nie zastępuje odpowiedzi na pytania prowadzącego.

## 13. Ograniczenia i dalszy rozwój

Brakuje frontendu, produkcyjnego logowania, właściciela zadania i stronicowania. Kalendarz jest demonstracyjny, a CI nie publikuje obrazu ani nie wdraża usługi.

Najpierw można dodać właściciela i kontrolę dostępu do rekordu, potem prosty interfejs. Pełny wykaz z wpływem i obejściami jest w OGRANICZENIA.md.

## 14. Zakres indywidualny

Przedmiot jest realizowany indywidualnie. WKŁAD.md wskazuje obszary projektu i to, co trzeba umieć wyjaśnić. OBRONA.md pomaga przygotować odpowiedzi własnymi słowami.

Materiały są gotowe do przejrzenia. Termin i forma omówienia w ramach ITS pozostają do ustalenia z prowadzącym. Ten dokument nie potwierdza odbycia obrony.
