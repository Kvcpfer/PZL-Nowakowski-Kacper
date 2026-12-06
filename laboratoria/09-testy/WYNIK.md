# Wynik testów Tematu 9

Data: 1 grudnia 2026

Repozytorium: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper
Pull request: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/10

Raport przygotowałem z wyników TRX dwóch rzeczywistych uruchomień.

| Grupa | Uruchomione | Poprawne | Błędne | Pominięte |
| --- | --- | --- | --- | --- |
| Unit | 14 | 14 | 0 | 0 |
| Service | 13 | 13 | 0 | 0 |
| Api | 21 | 21 | 0 | 0 |
| Razem | 48 | 48 | 0 | 0 |

| Uruchomienie | Wynik |
| --- | --- |
| Pierwsze, Release | 48/48, około 2 sekund |
| Powtórzenie, Release | 48/48, około 2 sekund |

Kompilacja Release z --warnaserror: 0 błędów i 0 ostrzeżeń. SHA-256 plików bazy aplikacji przed i po testach było identyczne. Testy używały SQLite w pamięci i fake kalendarza.

Polecenie odtwarzające wynik:

```bash
dotnet test TaskFlow.sln -c Release --logger "trx;LogFileName=temat-9.trx" --results-directory .local/test-results
```

Lokalne raporty to .local/test-results/temat-9.trx i temat-9-powtorzenie.trx. Sprawdzenie nie wymagało działającego serwera ani aktywnego tokenu.
