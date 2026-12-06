# Rejestr sprawdzenia rozwiązań

Data: 6 grudnia 2026. Rejestr dotyczy technicznego wyniku i sposobu jego sprawdzenia.

| Obszar | Cel | Rezultat | Weryfikacja | Decyzja |
| --- | --- | --- | --- | --- |
| Walidacja | Jeden zestaw reguł przy create i update | TaskRequestValidator i TaskLimits | Build, granice tytułu i opisu w testach, odczyt kolejności sprawdzeń | accepted |
| Reguła Done | Zapobiec cofnięciu statusu zwykłą edycją | Konflikt 409, osobny reopen | Testy usług i API oraz rzeczywiste demo HTTP | accepted |
| Klient kalendarza | Oddzielić HTTP od kontroli danych | EnsureSuccessfulStatus i MapHolidays | 21 testów kontraktu, wcześniejsze próby mocka i obecne demo Stub | accepted |
| Logowanie | Zachować diagnostykę bez treści żądań i tokenów | LoggerMessage, pola i traceId | Build Recommended, przegląd szablonów i logów | accepted |
| Docker | Powtarzalny build oraz osobny runtime | Obraz .NET 10, UID 1654 i osobne /data | Docker build i 4/4 odpowiedzi kontenera | accepted |
| Skrypt sprawdzenia kontenera | Poczekać na uruchomienie API | Ponawianie także przy ConnectionError | Poprawa po pierwszym starcie i ponowna próba | modified |
| Demo końcowe | Jeden stabilny przepływ CRUD, uprawnień i błędów | Osobna baza i 15 żądań, sprzątnięcie własnego zadania | Rzeczywiste uruchomienie, porównanie danych przed i po | accepted |
| Nowa warstwa Repository | Uprościć dostęp do danych | Nie dodano dodatkowego pośrednika | Odczyt prostych zapytań i istniejącego podziału | rejected |

accepted oznacza przyjęcie rozwiązania po kontroli. modified oznacza poprawę przed użyciem. rejected oznacza odrzucenie zbędnego rozszerzenia. Nie deklaruję przeprowadzenia niezależnego review przez drugą osobę.

Sprawdznie automatyczne nie potwierdza jeszcze, że student umie omówić wszystkie decyzje. Przed obroną należy samodzielnie przejść DEMO.md i OBRONA.md.
