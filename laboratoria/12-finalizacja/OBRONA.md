# TaskFlow. Przygotowanie do omówienia

Najpierw uruchom DEMO.md. Potem otwórz wskazane klasy i spróbuj odpowiedzieć bez czytania. Poniższe odpowiedzi są pomocą do nauki. Nie potwierdzają jeszcze samodzielnego opanowania materiału.

## 1. Co robi aplikacja?

Obsługuje zadania przypisane do projektów. Można je utworzyć, odczytać, zmienić i usunąć przez HTTP. Ma regułę zakończonego zadania oraz sprawdzenie terminu w demonstracyjnym kalendarzu. Nie ma osobnej strony z formularzami.

## 2. Czym jest API, endpoint i DTO?

API to sposób komunikacji z programem. Endpoint to konkretna operacja, np. GET /api/tasks/1. DTO to kształt danych wysyłanych lub odbieranych przez tę operację. CreateTaskRequest nie pozwala ustawić Id i CreatedAt, bo te pola ustala aplikacja.

## 3. Dlaczego nie zwracać encji EF?

Encja zawiera relacje i szczegóły zapisu. Bezpośrednie zwracanie jej mocno wiązałoby API z bazą. TaskResponse zawiera tylko potrzebne dane, w tym obliczony priorytet. Zmiana encji nie musi wtedy automatycznie zmieniać kontraktu.

## 4. Co robi TaskService?

Sprawdza dane i reguły, wykonuje zapytania oraz zapis przez AppDbContext. Endpoint wywołuje usługę i mapuje wynik na HTTP. TaskServiceResult nie zna kodów HTTP, dlatego usługa może być wywołana także z terminalowej demonstracji.

## 5. Co to DI i lifetime?

DI tworzy obiekty i przekazuje im zależności, np. AppDbContext w konstruktorze TaskService. Scoped daje jedną instancję w obrębie żądania, a Singleton jedną dla całej aplikacji. Baza i usługa mają Scoped. Bezstanowa strategia priorytetu ma Singleton. Nie wolno trzymać krócej żyjącego DbContext w takim Singletonie.

## 6. Gdzie jest Strategy i dlaczego nie ma Repository?

ITaskPriorityStrategy oddziela algorytm priorytetu od usługi. DueDatePriorityStrategy wylicza wynik na podstawie terminu i otrzymanego czasu. Repository nie dodano, bo proste zapytania są już skupione w TaskService, a EF ma DbContext i DbSet. Dodatkowa warstwa obecnie powtarzałaby operacje.

## 7. Jak działa model bazy?

Project ma wiele TaskItem, a TaskItem wiele Comment. TaskItem.ProjectId i Comment.TaskItemId są kluczami obcymi. Restrict blokuje usunięcie projektu z zadaniami. Cascade usuwa komentarze razem z ich zadaniem. Migracja zapisuje sposób utworzenia i zmiany schematu.

## 8. Dlaczego SQLite?

Pozwala uruchomić projekt natywnie na Macu i trzyma dane w jednym pliku. Nie wymaga osobnego serwera ani Windows. Ma ograniczenia, np. HasMaxLength nie wymusza długości tekstu w samej bazie. Długości sprawdza usługa, a wersja z SQL Server wymagałaby innego providera i właściwych migracji.

## 9. Po co async i CancellationToken?

Podczas oczekiwania na bazę lub odpowiedź HTTP nie trzeba blokować wątku. Używane są np. ToListAsync, SaveChangesAsync i SendAsync. CancellationToken przekazuje informację o anulowaniu przez warstwy. Async nie oznacza automatycznie nowego wątku ani szybszego liczenia.

## 10. Czym różni się POST, PUT i PATCH?

POST tworzy zadanie i zwraca 201 z Location. PUT zastępuje edytowalne pola istniejącego zadania; pominięty opis i termin stają się null. PATCH w tym API zmienia tylko status. Ponowienie poprawnego PUT nie tworzy drugiego zadania.

## 11. Dlaczego 400, 404 i 409?

400 to niepoprawne żądanie, np. pusty tytuł. 404 oznacza brak zadania albo innego wskazanego zasobu. 409 oznacza, że operacja koliduje z obecnym stanem, np. próba cofnięcia Done zwykłą edycją. Reopen jest osobną, dozwoloną operacją.

## 12. Czym różnią się 401 i 403?

401 oznacza brak poprawnego uwierzytelnienia. 403 oznacza poprawną tożsamość bez potrzebnego uprawnienia. User nie może usuwać, więc dostaje 403. Manager lub Admin może usunąć i dostaje 204. Do edycji potrzebny jest jeszcze claim permission=tasks.write.

## 13. Jak sprawdzany jest JWT?

Bearer sprawdza podpis, wystawcę, odbiorcę i ważność tokenu. Token zawiera m.in. nazwę, role i claims. Samo odczytanie tekstu tokenu nie potwierdza jego wiarygodności. W Development tokeny tworzy dotnet user-jwts. W Production trzeba skonfigurować właściwego dostawcę i nie przenosić lokalnego klucza.

## 14. Czy użytkownik widzi tylko swoje zadania?

Nie. Obecna wersja ma wspólne zadania i uprawnienia do rodzajów operacji. Brakuje właściciela rekordu oraz sprawdzenia dostępu do konkretnego zadania. To ważne ograniczenie przed użyciem przez niezależne konta.

## 15. Co daje Problem Details i traceId?

Błędy mają jeden czytelny format. Status i errorCode mówią o rodzaju błędu, a detail opisuje bezpieczny powód. traceId z odpowiedzi i X-Trace-Id wskazują log tego samego żądania. Dla 500 nie ujawniamy SQL ani prywatnej wiadomości wyjątku.

## 16. Jak działa integracja kalendarza?

CalendarService pobiera zadanie i wywołuje IExternalCalendarClient, jeśli jest termin. Klient HTTP pobiera kontrakt dostawcy i mapuje go na własny HolidayInfo. Ma timeout, limit odpowiedzi i kontrolę danych. Stub implementuje ten sam interfejs bez sieci. Pole source pokazuje, którego wariantu użyto.

## 17. Co sprawdzają testy i czym są fake oraz stub?

Unit sprawdzają małe fragmenty bez bazy i sieci. Service sprawdzają usługę z rzeczywistym SQLite w pamięci. Api używają testowego hosta i sprawdzają HTTP, dane, reguły i uprawnienia. Fake jest prostym zastępstwem zależności, a stub podaje przygotowane odpowiedzi. Każdy test ma osobny stan.

Nie wszystkie 71 przypadków sprawdzają prawdziwy podpis JWT. Większość testów uprawnień ma testowy schemat wyłącznie w projekcie testowym. Osobny przypadek zachowuje Bearer i odrzuca zły token. Rzeczywiste dodatnie scenariusze JWT sprawdzano przez HTTP, także w demo końcowym.

## 18. Co zmieniła refaktoryzacja?

Wspólna walidacja trafiła do TaskRequestValidator i TaskLimits. Klient kalendarza ma osobne sprawdzanie statusu i mapping. LoggerMessage zachował pola logów. Przed zmianami dodano testy ochronne, a po nich zestaw nadal ma 71 poprawnych przypadków. Refaktoryzacja ma uprościć kod bez zmiany zachowania.

## 19. Co daje quality gate?

Pipeline wymaga przejścia build, analizatorów, testów, formatowania i kontroli kontenera. Błąd testu zatrzymuje dalsze wymagane kroki. W Temacie 11 celowo zmieniono jeden oczekiwany priorytet, uzyskano 70/71 i czerwony CI, a potem przywrócono poprawne oczekiwanie. Branch protection nie jest skonfigurowane, więc techniczny gate nie jest blokadą administracyjną każdego merge.

## 20. Czym różni się obraz, kontener i wolumen?

Obraz to przygotowane pliki aplikacji i runtime. Kontener to uruchomiona instancja obrazu. Wolumen przechowuje bazę poza warstwą kontenera. Multi-stage zostawia SDK w etapie build. Lokalnie 5184 jest przekierowane do 8080 kontenera, który działa jako użytkownik 1654.

## 21. Co jeszcze trzeba zrobić przed prawdziwym wdrożeniem?

Skonfigurować produkcyjną tożsamość, uprawnienia do konkretnych rekordów, HTTPS i sposób przechowywania sekretów. Potem ocenić kopie bazy, stronicowanie i współbieżną edycję. Aktualny CI sprawdza obraz, ale go nie publikuje i niczego nie wdraża.

## 22. Jak samemu sprawdzić wynik?

Build potwierdza kompilację, testy wybrane zachowania, a demo rzeczywisty przepływ HTTP. Czytam też kod, konfigurację i diff, bo sam zielony wynik nie potwierdza wszystkiego. Sprawdznie ograniczeń i własna próba wyjaśnienia klas uzupełniają automatyczne kontrole.
