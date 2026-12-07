# Weryfikacja rozwiązań

Sprawdzenie z 6 grudnia 2026.

| Obszar | Rozwiązanie | Sprawdzenie |
| --- | --- | --- |
| Walidacja | Wspólne TaskRequestValidator i TaskLimits | Testy granic tytułu i opisu |
| Reguła Done | Konflikt 409 i osobne reopen | Testy usług, API i demo HTTP |
| Kalendarz | Osobne sprawdzanie HTTP i mapowanie danych | 21 testów kontraktu, mock i demo Stub |
| Logi | LoggerMessage, nazwane pola i traceId | Analizatory oraz przegląd logów |
| Docker | Osobny runtime, UID 1654 i katalog /data | Budowa obrazu i kontrola 4/4 |
| Start kontenera | Ponawianie przy ConnectionError | Poprawka po pierwszej próbie i ponowne uruchomienie |
| Demo | Osobna baza i 15 żądań | Porównanie danych przed i po |
| Dostęp do bazy | EF Core bez dodatkowego Repository | Przegląd zapytań w TaskService |

[Polecenia](DEMO.md) · [Wyniki](WYNIK.md)
