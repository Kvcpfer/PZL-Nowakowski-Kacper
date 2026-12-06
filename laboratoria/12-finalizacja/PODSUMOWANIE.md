# Temat 12. Finalizacja projektu TaskFlow

Kacper Nowakowski. Projekt indywidualny, stan przygotowania z 6 grudnia 2026.

Repozytorium: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper

PR końcowy: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/13

Gałąź przygotowania: `feature/finalizacja-projektu`. Wersja po scaleniu jest na main.

## Cel i zakres

TaskFlow jest API do obsługi zadań w projektach. Wspólny projekt rozwijany w Tematach 1-11 łączy model, bazę, usługi, API, zabezpieczenia, diagnostykę, integrację, testy, jakość, kontener i CI. Zadania tematyczne stanowią kolejne etapy tej samej aplikacji. Osobne odpowiedzi do ćwiczeń nie są dodatkowymi aplikacjami.

Temat 12 porządkuje końcowe materiały i sprawdza cały wynik. Dodaje niewielki skrypt pokazu i osobny start demo. Nie przebudowuje warstw aplikacji ani bazy.

## Powiązanie tematów z projektem

| Temat | Wynik w repozytorium |
| --- | --- |
| 1. Git i środowisko | Historia zmian, gałęzie i PR |
| 2. Model | Domain, DTO i TaskFlow.sln |
| 3. EF Core | AppDbContext, SQLite, migracja i CrudDemo |
| 4. Usługi i DI | TaskService, interfejsy i strategia priorytetu |
| 5. API | TaskEndpoints, TasksController i pełny CRUD zadań |
| 6. OpenAPI i auth | Swagger, JWT, role i CanWriteTasks |
| 7. Diagnostyka | Problem Details, ApiExceptionHandler i logi JSON |
| 8. Integracja | CalendarService, klient HTTP, mock oraz Stub |
| 9. Testy | TaskFlow.Tests, testowy host i osobne bazy |
| 10. Jakość | Wspólna walidacja, testy kontraktu i analizatory |
| 11. Docker i CI | Dockerfile, Compose, workflow i kontrolowana próba błędu |
| 12. Finalizacja | Demo, prezentacja, ograniczenia i instrukcja omówienia |

Szczegóły zadań i odpowiedzi pozostają w katalogach laboratoria/01-12. W tej wersji CRUD HTTP dotyczy zadań. Projekty i komentarze są w modelu oraz bazie, ale nie mają pełnego osobnego API.

## Wynik końcowego sprawdzenia

- Release z analizatorami Recommended: 0 błędów i 0 ostrzeżeń przy dwóch jawnych, ograniczonych wyjątkach.
- Testy: 71/71, w tym Unit 35, Service 15 i Api 21.
- Formatowanie zgodne, model zgodny z migracją.
- Demo: 15 spodziewanych odpowiedzi HTTP, w tym CRUD, JWT, 401, 403, 409 i reopen.
- Kontener Production: build poprawny i 4/4 odpowiedzi kontrolnych.
- Pierwszy CI Tematu 12 zakończony success. Link i szczegóły są w WYNIK.md; bieżący wynik końcowej gałęzi jest w PR.

Demo ma osobną bazę i usuwa tylko własne zadanie. Zwykła baza aplikacji została zachowana. Tokeny, lokalne bazy i logi pozostają poza Git.

## Materiały do przeglądu

| Plik | Do czego służy |
| --- | --- |
| [DEMO.md](DEMO.md) | Uruchomienie, 15 operacji i pokaz w 7 minut |
| [PREZENTACJA.md](PREZENTACJA.md) | Prezentacja w prostym Markdown |
| [ARCHITEKTURA.md](ARCHITEKTURA.md) | Przepływ żądania i relacje encji |
| [OBRONA.md](OBRONA.md) | Proste odpowiedzi i pojęcia do samodzielnej nauki |
| [OGRANICZENIA.md](OGRANICZENIA.md) | Znane braki, ich wpływ i dalsze kroki |
| [WKŁAD.md](WKŁAD.md) | Zakres projektu indywidualnego |
| [WERYFIKACJA.md](WERYFIKACJA.md) | Decyzje i sposób sprawdzenia rozwiązań |
| [WYNIK.md](WYNIK.md) | Zapis rzeczywistych kontroli i wynik CI |
| [plan-b/README.md](plan-b/README.md) | Osobne screeny, schemat OpenAPI i plan awaryjny |

Główne README repozytorium opisuje wymagania, konfigurację, bazę, API, testy, Docker, CI, bezpieczeństwo i autora. Nie ma potrzeby instalowania Windows.

## Stan gotowości

Przygotowano kod, instrukcje, dokumentację, prezentację Markdown i zapis sprawdzenia. Przed oddaniem trzeba samodzielnie przećwiczyć pokaz i wyjaśnienie najważniejszych klas. Sprawdznie techniczne nie jest potwierdzeniem odbycia obrony.

Materiały nie zostały przesłane do Moodle. Dostęp prowadzącego do prywatnego repozytorium wymaga ustalenia jego konta. Forma i termin indywidualnego omówienia w ramach ITS pozostają do potwierdzenia. Obowiązuje uzgodnienie z prowadzącym, a sam plik prezentacji nie zastępuje wymaganego omówienia.
