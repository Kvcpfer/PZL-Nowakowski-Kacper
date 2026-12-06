# TaskFlow. Wynik sprawdzenia końcowego

Data: 6 grudnia 2026. Środowisko lokalne: macOS ARM64, .NET SDK 10.0.404, Python 3 i Docker Desktop. Stan aplikacji odpowiada Tematom 1-11. Temat 12 dodaje demo i dokumentację.

## Kontrole lokalne

| Kontrola | Wynik |
| --- | --- |
| dotnet build TaskFlow.sln -c Release --no-incremental --warnaserror | 0 błędów, 0 ostrzeżeń |
| dotnet test TaskFlow.sln -c Release --no-build | 71/71, 0 błędnych i 0 pominiętych |
| Grupy testów | Unit 35, Service 15, Api 21 |
| dotnet format whitespace z --verify-no-changes | Kod zakończenia 0 |
| migrations has-pending-model-changes | Brak zmian modelu od migracji |
| SHA-256 zwykłej bazy | Zgodne ze stanem sprzed pracy |
| docker build -t taskflow:local . | Sukces |
| Sprawdzenie kontenera Production na 5184 | 4/4 |

Analizatory Recommended działają. Nadal obowiązują dwa ograniczone wyjątki: CA1707 dla konwencji nazw testów i CA1861 dla tablic wygenerowanej migracji. Nie wyłączono globalnie ostrzeżeń ani nullable.

Lokalny raport TRX jest w ignorowanym `.local/temat-12/final.trx`, build w `build.log`, a budowa obrazu w `docker-build.log`. Plik bazy, logi i tokeny nie są publikowane.

## Rzeczywiste demo HTTP

Uruchomiono Demo-TaskFlow.command z osobną bazą i jawnym Stub. Następnie scripts/demo_final.py wykonał 15 odpowiedzi zgodnych z oczekiwaniem:

| Status | Liczba | Przykład |
| --- | --- | --- |
| 200 | 9 | Health, tożsamość, odczyt, edycja, kalendarz i reopen |
| 201 | 1 | Utworzenie własnego zadania |
| 204 | 1 | Usunięcie własnego zadania |
| 401 | 1 | Lista bez tokenu |
| 403 | 1 | Próba usunięcia przez User |
| 404 | 1 | Odczyt usuniętego zadania |
| 409 | 1 | Zwykła próba cofnięcia Done |

Dla błędów skrypt sprawdził application/problem+json i zgodność traceId z X-Trace-Id. Dla 409 sprawdził TASK_ALREADY_COMPLETED. Dla kalendarza sprawdził isHoliday=true i source=Stub. Porównanie list przed i po potwierdziło zachowanie pozostałych danych, z pominięciem wyliczanego priorytetu. Własne zadanie usunięto.

Wynik bez tokenów zapisano w `.local/temat-12/demo-wynik.json`. Przegląd logu demo nie wykazał wartości użytych tokenów. Nie jest to deklaracja pełnego audytu bezpieczeństwa.

## Kontener

Projekt Compose taskflow-temat12 używał osobnego wolumenu i portu 5184. Health zwrócił 200, chronione zadania 401, a Swagger oraz OpenAPI 404 w Production. Kontener i jego sieć zatrzymano przez down bez usuwania wolumenu. Starsza aplikacja na porcie 5072 nie była zmieniana.

## GitHub Actions

Pierwszy zweryfikowany przebieg Tematu 12 to [run nr 6](https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/actions/runs/47643885804), commit `ed2e8d246c087f48536fc43ef4ae36005a9e2769`. Status: completed, conclusion: success. Job [Build, test i Docker](https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/actions/runs/47643885804/job/146064255008) zakończył wszystkie wymagane kroki poprawnie.

Z rzeczywistych logów:

```text
0 Warning(s)
0 Error(s)
Passed! - Failed: 0, Passed: 71, Skipped: 0, Total: 71
Kontener: health 200, chronione API 401, dokumentacja w Production 404. Poprawne 4/4.
```

To zapis konkretnego przebiegu, wykonany przed późniejszymi zmianami dokumentacji. Bieżący wynik końcowej gałęzi można sprawdzić w [PR #13](https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/13), a wynik main po scaleniu w [Actions](https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/actions). Przed scaleniem wymagany jest poprawny przebieg bieżącego commitu.

## Zakres potwierdzenia

Sprawdznie potwierdza opisane scenariusze i wyniki narzędzi. Nie potwierdza odbycia obrony, wysłania pracy do Moodle ani samodzielnego opanowania wyjaśnień. To pozostaje do wykonania przed końcowym zaliczeniem.
