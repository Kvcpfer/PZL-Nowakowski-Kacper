# Temat 10 - wynik kontroli

Data: 2 grudnia 2026
Repozytorium: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper
Pull request: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/11

Wyniki testów odczytano z rzeczywistych raportów TRX.

| Etap | Poprawne | Błędne | Pominięte | Plik lokalny w .local/temat-10 |
| --- | --- | --- | --- | --- |
| Baseline Tematu 9 | 48 | 0 | 0 | przed.trx |
| Po dodaniu testów, przed refaktoryzacją aplikacji | 71 | 0 | 0 | przed-rozszerzony.trx |
| Po wydzieleniu walidacji i kroków klienta | 71 | 0 | 0 | po-refaktoryzacji.trx |
| Po poprawkach analizatorów i nullable | 71 | 0 | 0 | po.trx |

| Grupa | Przed dodaniem przypadków | Końcowo |
| --- | --- | --- |
| Unit | 14 | 35 |
| Service | 13 | 15 |
| Api | 21 | 21 |
| Razem | 48 | 71 |

21 nowych przypadków klienta obejmuje poprawne mapowanie i trim, 7 statusów HTTP, 10 błędnych treści, granice nazwy 200/201 i pustą listę. Dwa nowe przypadki usługi sprawdzają opis długości 1000/1001 zarówno dla tworzenia, jak i edycji. Błędne dane nie zmieniają istniejącego zadania ani liczby rekordów.

| Kontrola | Wynik |
| --- | --- |
| Baseline build przy dawnych ustawieniach | 0 błędów i 0 ostrzeżeń |
| Pierwszy próbny build Recommended | 52 ostrzeżenia, analiza w PODSUMOWANIE.md |
| Końcowy build Recommended --warnaserror | 0 błędów i 0 ostrzeżeń, dwa ograniczone wyjątki reguł |
| Nullable aplikacji przed i po | 0 ostrzeżeń |
| Oddzielny przykład nullable | CS8602 przed, 0 po walidacji null |
| dotnet format whitespace --verify-no-changes | Kod zakończenia 0 |
| Zgodność modelu i migracji | Brak zmian |
| Pliki bazy aplikacji | SHA-256 identyczne |
| 11 szablonów logów | Zachowane |
| Izolowana próba logowania | 7 Information, 2 Warning, 1 Error; wymagane pola i traceId obecne |
| Testowe znaczniki treści zadania i wiadomości wyjątku w logach | Nieobecne |

Przy sprawdzaniu użyto SQLite w pamięci, testowego hosta i odpowiedzi HTTP w pamięci. Nie był potrzebny serwer kalendarza, ważny JWT ani Docker. Testy nie zmieniały zwykłej bazy.

Surowe logi to baseline-build.log, baseline-tests.log, analysis-przed.log, baseline-rozszerzony-build.log, baseline-rozszerzony-tests.log, analysis-po.log, final-build.log, final-tests.log, model.log, logi.jsonl oraz nullable-przed.log i nullable-po.log. Wszystkie są lokalnie w .local/temat-10. Raport formatowania to format.json. Sprawdzenie można odtworzyć poleceniami z SPRAWDZENIE.md.
