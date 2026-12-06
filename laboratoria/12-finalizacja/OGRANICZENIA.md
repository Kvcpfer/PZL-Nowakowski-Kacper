# Znane ograniczenia TaskFlow

Stan: 6 grudnia 2026. Projekt służy do demonstracji materiału laboratoryjnego.

| Ograniczenie | Wpływ | Jak pracować teraz | Dalszy rozwój |
| --- | --- | --- | --- |
| Brak osobnego frontendu i formularza logowania | Obsługa odbywa się przez Swagger, HTTP albo skrypt | Użyć Demo-TaskFlow.command i scripts/demo_final.py | Dodać interfejs po ustaleniu potrzeb |
| Tokeny tworzy deweloperskie dotnet user-jwts | Nie jest to produkcyjny serwer tożsamości, tokeny wygasają po 30 minutach | Przed pokazem przygotować świeże tokeny, nie kopiować ich do Git | Integracja z właściwym dostawcą tożsamości |
| Zadania są wspólne | Rola i permission kontrolują operacje, ale nie wydzielają danych właściciela | Pokazywać na danych demonstracyjnych | Dodać właścicieli i reguły dostępu do pojedynczego zasobu |
| HTTP CRUD dotyczy zadań | Projekty i komentarze są w modelu i bazie, bez pełnego własnego API | Korzystać z projektu przykładowego o ID 1 | Osobne usługi, DTO i endpointy tych encji |
| GET listy nie ma paginacji | Duża liczba rekordów zwiększy koszt odpowiedzi | Używać małego zbioru laboratoryjnego | Dodać stronicowanie i limit rozmiaru strony |
| Brak kontroli wersji rekordu | Dwie równoległe edycje mogą nadpisać wynik | Pokaz wykonywać bez równoległej edycji | Wprowadzić jawny mechanizm współbieżności |
| SQLite i HasMaxLength | SQLite sam nie wymusza długości tekstu na podstawie tej metadanej | Walidacja tytułu i opisu jest w TaskRequestValidator | Utrzymać walidację, ewentualnie dodać ograniczenia bazy |
| Kalendarz korzysta z lokalnego kontraktu lub jawnego Stub | Nie jest to kompletna lista świąt od prawdziwego dostawcy | W demo UseStub=true, Source=Stub; do prób HTTP użyć mock_calendar.py | Dostosować klienta i testy do wybranego dostawcy |
| Brak retry i cache kalendarza | Awaria daje kontrolowany błąd zależności | Wyjaśnić 502/503/504 i używać jawnego Stub do pokazu | Ustalić politykę ponowień i aktualności danych |
| Swagger działa tylko w Development | Kontener Production ma 404 dla dokumentacji | Dokumentację pokazać natywnie na 5182, kontener sprawdzić przez health | Ustalić bezpieczny sposób dostępu do dokumentacji wdrożenia |
| Kontener Production nie otrzymuje lokalnych sekretów | Operacje chronione wymagają oddzielnej konfiguracji JWT | W kontenerze pokazać health i 401, autoryzowany CRUD w lokalnym demo | Zapewnić konfigurację tożsamości w docelowym środowisku |
| CI nie publikuje obrazu i nie wdraża usługi | Obraz istnieje na runnerze w trakcie joba | Pokazać zielony build i uruchomienie lokalne | Dodać zatwierdzony proces wydania |
| Brak branch protection | Zielony check nie jest administracyjnie wymagany do merge | Sprawdzać CI i review przed scaleniem | Ustawić ochronę gałęzi po uzgodnieniu |
| Retencja artefaktów CI wynosi 7 dni | TRX może wygasnąć przed omówieniem | Zachować wynik w Markdown i link do run | Dostosować retencję do terminu oddania |

Nie stwierdzono blokującego błędu w przećwiczonym przepływie. Lista nie oznacza produkcyjnej gotowości ani gwarancji braku innych błędów. Sprawdzenie objęło opisane testy i scenariusze.
