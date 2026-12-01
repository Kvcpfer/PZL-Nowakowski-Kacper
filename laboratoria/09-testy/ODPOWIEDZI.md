# Temat 9 - ćwiczenia utrwalające

Kacper Nowakowski

Repozytorium: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper
Pull request: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/10
Branch: `feature/unit-integration-tests`

## 1. Arrange, Act, Assert

Dla scenariusza Todo -> Done:

- Arrange: tworzę osobną bazę SQLite w pamięci i TaskService. Zadanie o ID 1 ma stan Todo.
- Act: wywołuję ChangeStatusAsync(1, TaskStatus.Done).
- Assert: wynik ma Outcome=Success, a odczyt z bazy po wyczyszczeniu śledzenia potwierdza Done.

To test współpracy usługi z EF Core. Testy bez bazy są osobno, np. reguły priorytetu i CalendarService z fake.

## 2. Przypadek negatywny

Przygotowuję zadanie w stanie Done. Wywołuję ChangeStatusAsync z Todo.

Oczekuję Outcome=Conflict, kodu TASK_ALREADY_COMPLETED i zachowania Done w bazie. Sprawdzam także próbę zmiany na InProgress. Osobny test UpdateTask_FromDone_DoesNotChangeTitleOrStatus potwierdza, że PUT nie omija reguły i nie zmienia przy okazji tytułu.

## 3. Test double

| Sytuacja | Wybór | Uzasadnienie |
| --- | --- | --- |
| Kalendarz zawsze zwraca dzień wolny | Stub | Zwraca przygotowane dane |
| Prosty magazyn w pamięci | Fake | Działa jak uproszczona implementacja magazynu |
| Sprawdzenie, czy wysłano powiadomienie | Mock | Weryfikuje interakcję i liczbę wywołań |

W projekcie FakeExternalCalendarClient kontroluje odpowiedzi i błędy oraz zapisuje liczbę wywołań i token anulowania. FakeTaskService dostarcza jedno przygotowane zadanie do testów CalendarService. Pozostałe operacje tego fake nie są potrzebne w tych testach.

## 4. API

| Przygotowanie | Żądanie | Oczekiwanie |
| --- | --- | --- |
| Testowy użytkownik, zadanie ID 1 | GET /api/tasks/1 | 200, poprawne ID, tytuł, tekstowy status i data UTC |
| Testowy użytkownik, brak ID 999 | GET /api/tasks/999 | 404, application/problem+json, TASK_NOT_FOUND, traceId zgodne z nagłówkiem |

Host korzysta z osobnej bazy w pamięci. Dane przykładowe powstają przez migrację. Kolejny test dostaje nową bazę.

## 5. Autoryzacja

Dla przykładowego endpointu dostępnego wyłącznie dla Admin:

| Użytkownik | Oczekiwanie |
| --- | --- |
| Brak użytkownika | 401 |
| User | 403 |
| Admin | Wykonanie dozwolone, np. 200 dla odczytu |

W działającym TaskFlow DELETE zadania dopuszcza Manager oraz Admin i zwraca 204. Test DeleteTask_EnforcesRole sprawdza brak użytkownika, User, Manager i Admin. Test polityki potwierdza, że sama rola Admin bez claim tasks.write nie wystarcza do zmiany statusu, a User z tym claim może wykonać operację.

W testowym hoście używam TestAuthHandler. Zwykła aplikacja korzysta z JWT. Dodatkowy test bez tego handlera odrzuca nagłówki testowe połączone z błędnym tokenem. Odpowiedz pozostaje 401.
