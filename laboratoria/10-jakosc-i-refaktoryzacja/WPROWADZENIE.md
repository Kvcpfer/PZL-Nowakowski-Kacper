# Temat 10 - przygotowanie do refaktoryzacji

Kacper Nowakowski

Repozytorium: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper
Pull request: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/11
Branch: `feature/code-quality-refactoring`

## Uwaga do aktywności

2 grudnia 2026 aktywność wprowadzająca w sekcji Tematu 10 nadal ma na Moodle nazwę „Ćwiczenie wprowadzające - Temat 1” i pusty opis. Ten plik odpowiada na pytanie przygotowujące z sekcji oraz zapisuje wykonany baseline. Nie ma tam osobnej listy poleceń do odtworzenia.

## Czy działający kod zawsze ma wysoką jakość?

Nie. Testy mogą potwierdzać poprawny wynik, ale kod nadal może być trudny do zmiany. Przykładowo limit długości tytułu zapisany osobno w walidacji i modelu EF może się z czasem rozjechać. Długa metoda klienta kalendarza utrudnia natomiast znalezienie miejsca, które odpowiada za błędne dane dostawcy.

Refaktoryzacja zmienia strukturę kodu z zachowaniem oczekiwanego działania. Najpierw uruchamiam testy, następnie wykonuję małą zmianę i ponawiam sprawdznie.

## Stan wyjściowy

TaskFlow ma API, SQLite, usługi, autoryzację, wspólne błędy, integrację kalendarza i testy. Nie wymaga nowego projektu ani maszyny z Windows.

1. Sprawdziłem czysty stan repozytorium po Temacie 9.
2. Wykonałem czystą kompilację Release z --warnaserror: 0 błędów i 0 ostrzeżeń przy dotychczasowych ustawieniach.
3. Uruchomiłem dotychczasowe testy: 48/48.
4. Włączyłem do próby szerszy tryb Recommended. Wskazał 52 ostrzeżenia do analizy.
5. Dodałem 23 przypadki chroniące wybrany obszar. Przed zmianą kodu aplikacji przeszło 71/71.
6. Zapisałem raporty TRX i logi w ignorowanym katalogu .local/temat-10.
7. Spisałem problemy jakościowe, a dopiero później zmieniłem kod aplikacji.

Testy korzystają z baz w pamięci i kontrolowanych odpowiedzi kalendarza. Nie potrzebują Dockera, tokenów ani działającego API. Pliki zwykłej bazy aplikacji pozostały identyczne.
