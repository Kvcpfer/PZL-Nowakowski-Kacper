# Temat 12. Sprawdzenie fragmentu rozwiązania

Repozytorium: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper

PR końcowy: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/13

## Wybrany fragment

Przykładem do oceny jest `TaskRequestValidator.ValidateDetails`. To mała metoda, której propozycję można przygotować z pomocą narzędzia. Poniżej oceniam konkretne rozwiązanie znajdujące się w projekcie. Nie opisuję hipotetycznej odpowiedzi jako rzeczywistej historii pracy.

Oczekiwany wynik to wspólne sprawdzenie tytułu, opisu i ProjectId podczas tworzenia oraz aktualizacji zadania. Tytuł po Trim musi mieć 1-120 znaków, opis najwyżej 1000 znaków, a identyfikator projektu musi być dodatni. Istnienie i archiwizacja projektu są sprawdzane osobno w usłudze, ponieważ wymagają bazy.

## Kontrola

| Pytanie | Wynik |
| --- | --- |
| Czy metoda pasuje do C# i projektu? | Tak. Statyczna metoda, bez dodatkowego pakietu |
| Czy wskazane API istnieje? | Używa zwykłych operacji string i zwraca komunikat albo null |
| Czy zależy od HTTP? | Nie. Usługa zwraca wynik, a endpoint dobiera odpowiedź HTTP |
| Czy zawiera sekrety? | Nie. Przyjmuje tylko dane zadania |
| Czy zachowuje reguły biznesowe? | Tak. Reguła Done pozostaje w TaskService i działa również przy PUT |
| Czy działa dla null i wartości granicznych? | Sprawdzają to testy usług, w tym długości tytułu 0/1/120/121 i opisu 1000/1001 |
| Czy utrzymano model bazy? | Tak. Sprawdzenie migracji nie wykazało zmian |

Sprawdznie objęło odczyt kodu, build Release z analizatorami Recommended, 71 testów i przegląd różnic. Wynik kompilacji to 0 błędów i 0 ostrzeżeń przy dwóch opisanych w README, ograniczonych wyjątkach analizatorów.

## Decyzja

accepted. Przyjęty podział usuwa powtórzenie walidacji create i update, a metoda nadal jest krótka. Nie przenoszę do niej zapytań bazy ani reguły zmiany statusu, bo te operacje należą do usługi.
