# Jak sprawdzić błędy i logi

Wszystkie polecenia wykonuj w katalogu repozytorium `03-repozytorium-github`.

## 1. Przygotuj tokeny

```bash
python3 scripts/przygotuj_tokeny.py
```

Tokeny User, Manager i Admin trafią do `.local/tokens.json`. Są ważne 30 minut. Skrypt testowy czyta je sam. Nie trzeba wklejać ich do poleceń ani publikować na GitHub.

## 2. Uruchom API i zapisz log

```bash
dotnet run --project TaskFlow.Api -- --ErrorDemo=true 2>&1 | tee .local/taskflow.log
```

`ErrorDemo=true` włącza kontrolowany wyjątek do sprawdzenia 500. Działa wyłącznie w Development i wymaga roli Admin. Zwykły start `dotnet run --project TaskFlow.Api` nie udostępnia tej trasy.

Polecenie `tee` pokazuje log w terminalu i zapisuje kopię do `.local/taskflow.log`. Pozostaw terminal otwarty. Adres aplikacji to `http://127.0.0.1:5182`.

## 3. Wykonaj sprawdzenie

Otwórz drugi terminal w katalogu repozytorium:

```bash
python3 laboratoria/07-bledy-i-logowanie/sprawdz_bledy.py
```

Oczekiwany wynik to 34 poprawne odpowiedzi HTTP. Skrypt sprawdza walidację, brak zadania, konflikt Done, reopen, odmowę dostępu i 500. Porównuje traceId z nagłówkiem, sprawdza errorCode i format Problem Details. Tworzy jedno własne zadanie, a potem je usuwa.

Jeśli pojawi się 401 zamiast oczekiwanego wyniku, przygotuj świeże tokeny i ponownie uruchom aplikację. Jeśli przy teście 500 otrzymasz 404, sprawdź, czy uruchomiłem Development z opcją ErrorDemo.

## 4. Powiąż odpowiedź z logiem

Otwórz `.local/problem-500.json`. To odpowiedź zapisana przez skrypt. Skopiuj wartość traceId i wyszukaj ją w `.local/taskflow.log`. Możesz użyć wyszukiwania w edytorze lub polecenia:

```bash
rg --fixed-strings 'WSTAW_TRACE_ID' .local/taskflow.log
```

Zastąp `WSTAW_TRACE_ID` wartością z odpowiedzi. Zobaczysz Error z typem wyjątku i stosem oraz wpis o zakończonym żądaniu. Information oznacza zwykłe zdarzenie, Warning próbę naruszenia reguły albo błędne żądanie, a Error nieoczekiwany wyjątek.

Wpis zmiany statusu ma osobne pola TaskId, PreviousStatus i Status. Dla żądań HTTP scope logu zawiera TraceId. Demonstracja terminalowa CRUD nie ma żądania HTTP, więc nie otrzymuje tego identyfikatora.

## 5. Sprawdź ręcznie w Swaggerze

1. Otwórz `http://127.0.0.1:5182/swagger`.
2. W Authorize wklej sam token Manager z lokalnego pliku i zatwierdź przez Apply credentials.
3. Wywołaj GET `/api/tasks/2147483647`. Powinno być 404, TASK_NOT_FOUND i traceId.
4. Utwórz własne zadanie przez POST, zapisując jego ID.
5. Zmień status tego zadania na Done przez PATCH. Potem spróbuj Todo. Powinno być 409 i TASK_ALREADY_COMPLETED.
6. Dla testu 500 podmień token na Admin i wywołaj GET `/api/diagnostics/error`.
7. Usuń własne zadanie przez DELETE. Nie zmieniaj zadań przykładowych.

W sekcji Responses widać też schemat ProblemDetails. Odpowiedź 500 nie pokazuje treści wyjątku ani stosu wywołań, także w Development.

## 6. Zatrzymaj aplikację

W pierwszym terminalu naciśnij Control+C. Przy kolejnym zwykłym starcie pomiń ErrorDemo. Logi i tokeny z `.local` pozostają wyłącznie lokalne. Do oddania służą pliki Markdown z katalogów `do-wyslania`.

Sprawdzenie na osobnej bazie potwierdziło również bezpieczne 500 w Production przy błędzie odczytu z bazy.
