# Ćwiczenia utrwalające - Temat 1

**Kacper Nowakowski**

Programowanie zaawansowane, laboratorium

## 1. Co umieścić w repozytorium?

| Element | Decyzja | Uzasadnienie |
| --- | --- | --- |
| Kod źródłowy | Tak | Jest podstawą projektu i pozwala odtworzyć aplikację. |
| README | Tak | Opisuje projekt, wymagania i sposób uruchomienia. |
| .gitignore | Tak | Pozwala wszystkim korzystać z tych samych reguł pomijania plików. |
| Plik z prawdziwym hasłem | Nie | Hasło ujawnia dostęp i pozostaje w historii repozytorium. |
| Katalog bin | Nie | Zawiera wyniki kompilacji, które można odtworzyć. |
| Katalog obj | Nie | Zawiera pliki pośrednie tworzone podczas budowania. |
| Migracje | Tak | Opisują kolejne zmiany schematu bazy i pozwalają go odtworzyć. |
| Dokumentacja | Tak | Pomaga zrozumieć projekt i przygotować środowisko. |
| Token API | Nie | Może umożliwić dostęp do usługi osobie nieuprawnionej. |
| Testy | Tak | Pozwalają sprawdzić działanie i wykryć regresje. |
| Konfiguracja CI/CD | Tak | Opisuje powtarzalne budowanie i testowanie. Sekrety konfigurujemy osobno. |

## 2. Poprawione komunikaty commit

Poniższe komunikaty odpowiadają zmianom podanym w poleceniu w tej samej kolejności.

| Było | Po poprawie | Zmiana |
| --- | --- | --- |
| `zmiana` | `Add project README` | Utworzenie README |
| `aaa` | `Fix login validation` | Poprawienie walidacji logowania |
| `projekt` | `Add users endpoint` | Dodanie endpointu użytkowników |
| `final` | `Create initial database migration` | Utworzenie migracji |
| `poprawka` | `Fix task status test` | Poprawienie testu |
| `działa` | `Add .gitignore for .NET` | Dodanie .gitignore |
| `kolejny` | `Clarify application setup instructions` | Poprawienie instrukcji uruchomienia |
| `commit` | `Add API error handling` | Dodanie obsługi błędów |

Doprecyzowanie nazwy poprawianego testu jest przykładem. W rzeczywistej pracy komunikat powinien odpowiadać temu, co faktycznie zmieniono.

## 3. Kolejność pracy z Git

1. Pobranie aktualnych zmian.
2. Utworzenie brancha.
3. Implementacja.
4. Commit.
5. Push.
6. Przygotowanie pull requestu.
7. Code review.
8. Merge.

Najpierw aktualizujemy główną gałąź, aby zacząć od bieżącego stanu. Branch oddziela przygotowywaną zmianę. Po implementacji i sprawdzeniu różnic zapisujemy ją w commicie, a push udostępnia ją w repozytorium zdalnym. Pull request umożliwia przegląd zmian. Po uwagach i ewentualnych poprawkach można wykonać merge.

## 4. Analiza przykładowej historii

W poleceniu Moodle ani w materiałach Tematu 1 nie wskazano konkretnej historii do przeanalizowania. Poniżej podano własny przykład. Identyfikatory, autorzy i zmiany w tej tabeli są fikcyjne i służą tylko do ćwiczenia.

| Kolejność | Skrót | Autor | Komunikat | Zmodyfikowane obszary |
| --- | --- | --- | --- | --- |
| 1 | a1b2c3d | Anna Kowalska | `Add initial README` | README |
| 2 | b2c3d4e | Piotr Nowak | `Add task model` | Model zadania |
| 3 | c3d4e5f | Anna Kowalska | `poprawka` | Walidacja tytułu zadania |
| 4 | d4e5f6a | Piotr Nowak | `Add tasks API and tests` | Endpointy zadań oraz testy |

Historia pokazuje rozwój obsługi zadań. Najpierw powstał opis projektu, następnie model, poprawka walidacji i API z testami. Autor każdej zmiany oraz jej kolejność są wskazane w tabeli.

Komunikat `poprawka` jest nieczytelny. Bardziej konkretny byłby `Validate task title`. W zmianie `Add tasks API and tests` warto dopisać w opisie zakres endpointów i sposób uruchomienia testów. Tę ostatnią zmianę można rozbić na osobny commit dodający API i kolejny dodający testy, jeżeli każdy z nich będzie stanowił spójną zmianę.

## 5. Token przypadkowo zapisany w commicie

Najpierw należy unieważnić ujawniony token w usłudze, która go wydała, i w razie potrzeby wygenerować nowy. Trzeba sprawdzić, czy commit został wypchnięty lub udostępniony, oraz poinformować odpowiednie osoby, gdy dostęp do tokenu mogły uzyskać inne osoby. Warto przejrzeć dostępne logi użycia.

Następnie usuwa się token z plików i umieszcza sekrety w bezpiecznej konfiguracji lokalnej lub w magazynie sekretów. Jeżeli token trafił do historii, należy rozważyć usunięcie go z historii po uzgodnieniu tego ze współpracownikami. Po takiej operacji trzeba uwzględnić kopie repozytorium i miejsca, w których historia została już pobrana.

Kolejny commit usuwający token zmienia bieżące pliki, ale wcześniejszy commit nadal może zawierać sekret. Dlatego samo usunięcie go z najnowszej wersji nie zastępuje unieważnienia tokenu.
