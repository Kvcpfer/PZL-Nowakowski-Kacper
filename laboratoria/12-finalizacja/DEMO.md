# TaskFlow. Uruchomienie i demo

Wymagania: .NET SDK 10.0.404 i Python 3. Polecenia dotyczą katalogu z TaskFlow.sln.

## Kompilacja i testy

```bash
dotnet restore TaskFlow.sln
dotnet build TaskFlow.sln -c Release --warnaserror
dotnet test TaskFlow.sln -c Release --no-build
```

Oczekiwany wynik: 0 błędów i ostrzeżeń oraz 71 poprawnych testów.

## Start API

```bash
./Demo-TaskFlow.command
```

Skrypt uruchamia Development na http://127.0.0.1:5182. Tworzy lokalne tokeny ważne 30 minut i korzysta z osobnej bazy `.local/demo/taskflow.db`. Kalendarz działa w trybie Stub z dwiema datami testowymi. Swagger UI jest pod adresem http://127.0.0.1:5182/swagger.

Proces zajmuje terminal do zatrzymania przez Control+C. Ponowny start wymaga wolnego portu 5182. Po wygaśnięciu tokenów potrzebny jest restart skryptu.

## Przebieg demo

W drugim terminalu, z katalogu repozytorium:

```bash
python3 scripts/demo_final.py
```

| Operacja | Oczekiwany wynik |
| --- | --- |
| Health | 200 |
| Lista bez tokenu | 401 |
| Tożsamość Manager | 200, rola Manager |
| Lista przed zmianami | 200 |
| Utworzenie zadania przez User | 201 |
| Odczyt zadania | 200 |
| Edycja przez Manager | 200 |
| Usunięcie przez User | 403 |
| Kalendarz dla 25 grudnia | 200, isHoliday=true, source=Stub |
| Zmiana statusu na Done | 200 |
| Cofnięcie Done zwykłą edycją | 409 |
| Ponowne otwarcie | 200 |
| Usunięcie przez Manager | 204 |
| Odczyt usuniętego zadania | 404 |
| Lista po zmianach | 200, pozostałe dane zachowane |

Wynik: 15 odpowiedzi zgodnych z oczekiwaniem. Skrypt usuwa utworzone zadanie i zapisuje raport w `.local/temat-12/demo-wynik.json`. Porównanie list pomija obliczany priorytet, który zależy od czasu.

## Problem Details w Swagger UI

GET /api/tasks wywołane przez Try it out i Execute bez tokenu zwraca 401. Odpowiedź zawiera errorCode i traceId. Nagłówek X-Trace-Id ma tę samą wartość co identyfikator żądania w logach.

Próby z JWT i odpowiedź 403 obejmuje skrypt demo. Opis kontrolowanego wyjątku 500 jest w [Temacie 7](https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/blob/main/laboratoria/07-bledy-i-logowanie/SPRAWDZENIE.md).

## Kontener

Wymagany jest działający Docker z Compose.

```bash
docker build -t taskflow:local .
docker compose -p taskflow-demo up -d --no-build
python3 scripts/sprawdz_kontener.py
docker compose -p taskflow-demo down
```

Oczekiwany wynik: 4/4 na porcie 5184. W Production health zwraca 200, zadania bez tokenu 401, a Swagger i OpenAPI 404. Polecenie down zachowuje wolumen danych.

## Plan pokazu

| Czas | Zakres |
| --- | --- |
| 0:00-0:30 | Cel aplikacji |
| 0:30-1:15 | Start i Swagger |
| 1:15-1:45 | JWT, User i Manager |
| 1:45-3:00 | CRUD |
| 3:00-3:40 | Odmowy 401 i 403 |
| 3:40-4:30 | Done, konflikt 409, reopen i traceId |
| 4:30-5:15 | Testy |
| 5:15-6:15 | CI i kontener |
| 6:15-7:00 | Ograniczenia |

[Wyniki](WYNIK.md) · [CI finalizacji](https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/actions/runs/47645198196) · [Zrzuty i OpenAPI](plan-b/README.md)
