# Temat 7. Sprawdzenie błędów i logów

Polecenia dotyczą katalogu z TaskFlow.sln.

## Start z demonstracją wyjątku

```bash
python3 scripts/przygotuj_tokeny.py
dotnet run --project TaskFlow.Api -- --ErrorDemo=true 2>&1 | tee .local/taskflow.log
```

API działa na http://127.0.0.1:5182. Flaga ErrorDemo włącza kontrolowany wyjątek tylko w Development, dla roli Admin. Polecenie tee zapisuje log i wyświetla go w terminalu. Tokeny są ważne 30 minut.

## Sprawdzenie HTTP

W drugim terminalu:

```bash
python3 laboratoria/07-bledy-i-logowanie/sprawdz_bledy.py
```

Oczekiwany wynik: 34 poprawne odpowiedzi. Skrypt sprawdza walidację, 404, konflikt Done, reopen, odmowę dostępu i 500. Porównuje traceId z nagłówkiem X-Trace-Id oraz sprawdza errorCode i Problem Details. Tworzy jedno zadanie i usuwa je na końcu.

401 przy wygasłych tokenach wymaga ich odnowienia i restartu API. 404 dla demonstracji wyjątku oznacza brak Development lub flagi ErrorDemo.

## Powiązanie odpowiedzi z logiem

Skrypt zapisuje odpowiedź 500 w `.local/problem-500.json`. Wyszukanie jej traceId w `.local/taskflow.log` wskazuje wpis żądania i błąd:

```bash
rg --fixed-strings 'WSTAW_TRACE_ID' .local/taskflow.log
```

WSTAW_TRACE_ID oznacza identyfikator z zapisanej odpowiedzi.

- Information: wykonana operacja.
- Warning: odrzucona operacja lub błędne żądanie.
- Error: nieoczekiwany wyjątek.

Zmiana statusu ma pola TaskId, PreviousStatus i Status. Scope żądania zawiera TraceId. Odpowiedź 500 pomija treść wyjątku i stos wywołań.

## Próby w Swagger UI

Adres: http://127.0.0.1:5182/swagger. Authorize przyjmuje token z lokalnego pliku.

| Profil i operacja | Wynik |
| --- | --- |
| Manager, GET /api/tasks/2147483647 | 404, TASK_NOT_FOUND |
| Manager, utworzenie zadania i zmiana na Done | 201, potem 200 |
| Manager, cofnięcie tego zadania do Todo | 409, TASK_ALREADY_COMPLETED |
| Admin, GET /api/diagnostics/error | 500, INTERNAL_ERROR |
| Manager, usunięcie utworzonego zadania | 204 |

Control+C zatrzymuje API. Zwykły start bez ErrorDemo nie rejestruje trasy demonstracyjnego wyjątku. Próba na osobnej bazie potwierdziła również bezpieczną odpowiedź 500 w Production.
