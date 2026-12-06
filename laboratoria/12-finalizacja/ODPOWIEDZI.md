# Temat 12. Ćwiczenia utrwalające

Repozytorium: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper

PR: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/13

## 1. Pomoc narzędzia i kontrola człowieka

| Fragment | Możliwa pomoc | Co trzeba samemu sprawdzić |
| --- | --- | --- |
| DTO | Propozycja pól i walidacji | Kontrakt API, wymagane pola, brak pól wewnętrznych |
| Test | Szkic Arrange, Act, Assert | Czy asercja wykrywa zły wynik i dane są osobne |
| Dockerfile | Etapy build i runtime | Obrazy, port, użytkownik, kopiowane pliki i sekrety |
| Dokumentacja | Uporządkowanie opisu | Uruchomienie każdej komendy i zgodność z kodem |
| Wzorzec | Porównanie rozwiązań | Czy mały projekt rzeczywiście go potrzebuje |
| LINQ | Szkic zapytania | Wynik, filtry, sortowanie i wykonanie po stronie bazy |
| Refaktoryzacja | Podział dużej metody | Testy przed i po oraz brak zmiany zachowania |

## 2. Nieznana metoda AddSuperJwtSecurity

Najpierw szukam definicji w rozwiązaniu i w używanych zależnościach. Sprawdzam oficjalną dokumentację odpowiedniej wersji .NET oraz pakiet, który miałby ją udostępniać. Sama poprawnie wyglądająca nazwa nie dowodzi istnienia metody. Nie dodaję przypadkowego pakietu tylko po to, aby skompilować propozycję. TaskFlow używa istniejącego AddAuthentication i AddJwtBearer.

## 3. Wklejony sekret

Usuwam wartość z dalszych przykładów i zastępuję ją nazwą ustawienia. Ujawniony klucz trzeba unieważnić lub obrócić u dostawcy, bo usunięcie tekstu nie cofa ujawnienia. Potem aktualizuję user-secrets albo konfigurację środowiska. Do repozytorium trafia tylko informacja, jakie ustawienie jest potrzebne, bez wartości.

## 4. Samo uwierzytelnienie zamiast roli Admin

RequireAuthorization potwierdza zalogowanie, ale bez dodatkowego warunku nie ogranicza roli. Dla operacji wymagającej Admin dodaję rolę lub politykę i sprawdzam: brak tokenu 401, User 403, Admin 200 dla operacji odczytu. W TaskFlow DELETE dopuszcza Manager lub Admin i ma sukces 204. Polityka edycji dodatkowo sprawdza claim tasks.write, więc sama rola Admin nie wystarcza do PATCH.

## 5. Nieznany pakiet

Sprawdzam istnienie i dokładną nazwę pakietu, jego autora, oficjalne repozytorium, dokumentację wersji, datę wydania, licencję i znane podatności. Porównuję, czy ta sama funkcja nie jest już w .NET lub obecnych zależnościach. Restore i build w osobnej gałęzi są dopiero kolejnym sprawdzeniem, nie dowodem bezpieczeństwa pakietu.

## 6. Assert.True(true)

Taka asercja zawsze przechodzi i nic nie mówi o aplikacji. Test reguły Done powinien zakończyć zadanie, spróbować zwykłego cofnięcia, sprawdzić konflikt oraz odczytać z bazy nadal Done. Test HTTP powinien sprawdzić 409, errorCode TASK_ALREADY_COMPLETED i traceId. Takie przypadki są w testach TaskFlow.

## 7. Trzy przykładowe wpisy w rejestrze

To przykłady formy oceny propozycji, a nie deklaracja, kto przygotował dany fragment.

| Obszar | Propozycja | Kontrola | Decyzja |
| --- | --- | --- | --- |
| Testy | Test cofnięcia Done | Asercja konfliktu i stanu w bazie, test przechodzi | accepted |
| Docker | Kopiowanie całego katalogu do runtime | Odrzucono bazy i lokalną konfigurację, runtime zawiera publish | modified |
| Dokumentacja | Opis formularza logowania | W projekcie takiego formularza nie ma | rejected |

Rzeczywiste techniczne decyzje i ich wyniki są w WERYFIKACJA.md.

## 8. Konflikt Git: walidacja i logowanie

Czytam obie wersje i cel zmian. Zachowuję potrzebną walidację oraz bezpieczne logowanie, usuwam znaczniki konfliktu i sprawdzam kolejność wykonywania. Log sukcesu nie może pojawiać się przed zapisem ani po odrzuconej walidacji. Uruchamiam build, testy poprawnych i błędnych danych oraz oglądam wynik diff. Wybranie całego ours lub theirs mogłoby zgubić jedną zmianę.

## 9. Opis końcowego PR

PR #13 dodaje osobne demo oraz końcową dokumentację. Zakres obejmuje prezentację Markdown, instrukcję uruchomienia, znane ograniczenia, wkład i dowody sprawdzenia. Weryfikacja obejmuje Release bez ostrzeżeń, 71 testów, 15 odpowiedzi HTTP i 4 odpowiedzi kontenera. Konfiguracja demo używa Development, osobnej bazy i jawnego Stub. Ograniczenia: brak interfejsu użytkownika, lokalne tokeny i wspólne zadania. Przed scaleniem wymagany jest poprawny CI bieżącego commitu oraz przegląd zmian.

## 10. Czerwony CI pomimo lokalnego build

Projekt nie jest gotowy do oddania, jeśli test integracyjny nie przechodzi, README jest nieaktualny i CI jest czerwony. Build potwierdza kompilację, a Docker build budowę obrazu. Nie zastępują poprawnego zachowania API. Sprawdzam raport błędnego testu, poprawiam przyczynę, aktualizuję README i czekam na poprawny przebieg CI po zmianie.

## 11. Trzy rzeczywiste ograniczenia

| Ograniczenie | Wpływ | Obecne obejście | Dalszy rozwój |
| --- | --- | --- | --- |
| Brak frontendu | Obsługa wymaga klienta API | Swagger i skrypt demo | Prosty widok zadań |
| Tokeny deweloperskie | Brak produkcyjnego logowania | Krótkie tokeny user-jwts do ćwiczeń | Dostawca tożsamości |
| Zadania wspólne | Rola nie daje izolacji użytkowników | Użycie na wspólnych danych demonstracyjnych | Właściciel i kontrola dostępu do rekordu |

Pozostałe ograniczenia są w OGRANICZENIA.md.

## 12. Pokaz w 7 minut

0:00 cel, 0:30 start API, 1:15 tożsamość z tokenu, 1:45 CRUD, 3:00 odmowa 403, 3:40 reguła 409 i reopen, 4:30 testy, 5:15 CI i kontener, 6:15 ograniczenia. Dokładna instrukcja i polecenia są w DEMO.md. W projekcie nie ma formularza logowania, więc pokazuję GET /api/me z poprawnie sprawdzonym tokenem.

## 13. Plan B

Folder plan-b zawiera osobne zrzuty Swaggera i odpowiedzi 401 oraz zapis OpenAPI. WYNIK.md zachowuje liczbę testów i wynik kontroli, a ARCHITEKTURA.md diagram. Link do zakończonego CI pozwala obejrzeć logi bez uruchamiania lokalnej aplikacji. Te pliki pokazują zapisany wynik z podanej daty. Nie udają bieżącego uruchomienia.

## 14. Pytania do obrony

DTO oddziela kontrakt od encji bazy. DI przekazuje zależności przez konstruktor. Async zwalnia wątek podczas oczekiwania na I/O. 409 oznacza konflikt operacji ze stanem zadania. Test integracyjny sprawdza współpracę części, np. HTTP i SQLite. Docker daje wspólny sposób uruchomienia. Quality gate zatrzymuje dalsze kroki po błędzie. Weryfikacja obejmuje odczyt, build, testy i próby działania. Rozwinięcie tych odpowiedzi jest w OBRONA.md.

## 15. Audyt końcowy

Sprawdznie: build Release 0 błędów i ostrzeżeń, 71/71 testów, formatowanie i model migracji zgodne. Osobne demo daje 15 spodziewanych odpowiedzi, kontener 4/4. README, dokumentacja API, ograniczenia i prezentacja są przygotowane. Bieżący wynik CI oraz odnośniki są w WYNIK.md. Kontrola zmian obejmuje brak aktywnych tokenów i kluczy w publikowanych plikach. Osobno pozostają własna próba omówienia, wysłanie materiałów i ustalenie terminu obrony.
