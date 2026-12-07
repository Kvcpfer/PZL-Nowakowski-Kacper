# Ograniczenia TaskFlow

Stan: 6 grudnia 2026.

| Ograniczenie | Wpływ | Możliwa zmiana |
| --- | --- | --- |
| Brak frontendu | Obsługa przez Swagger, HTTP lub skrypt | Interfejs z listą i edycją zadań |
| Tokeny dotnet user-jwts | Lokalne uwierzytelnianie, ważność 30 minut | Produkcyjny dostawca tożsamości |
| Wspólne zadania | Role kontrolują operacje, bez podziału danych na właścicieli | Właściciel rekordu i kontrola dostępu |
| CRUD HTTP tylko zadań | Projekty i komentarze mają model i zapis w bazie | Osobne usługi, DTO i endpointy |
| Brak paginacji | Cała lista jest zwracana w jednej odpowiedzi | Stronicowanie i limit rozmiaru strony |
| Brak kontroli wersji rekordu | Równoległe edycje mogą nadpisać zmiany | Kontrola współbieżności |
| SQLite i HasMaxLength | Długości tekstu sprawdza TaskRequestValidator | Dodatkowe ograniczenia bazy |
| Demonstracyjny kalendarz | Mock i Stub zawierają tylko dwie daty | Integracja z wybranym dostawcą |
| Brak retry i cache | Awaria kalendarza daje 502, 503 lub 504 | Polityka ponowień i aktualności danych |
| Swagger tylko w Development | Dokumentacja w Production zwraca 404 | Kontrolowany dostęp do dokumentacji |
| Oddzielna konfiguracja JWT kontenera | Autoryzowany CRUD wymaga ustawień tożsamości | Konfiguracja docelowego środowiska |
| CI bez publikacji i wdrożenia | Obraz jest budowany i sprawdzany na runnerze | Proces wydania |
| Brak branch protection | CI nie blokuje administracyjnie scalenia | Ochrona gałęzi main |
| Retencja artefaktów CI: 7 dni | Raport TRX wygasa | Dłuższa retencja; wyniki zapisane w Markdown |
