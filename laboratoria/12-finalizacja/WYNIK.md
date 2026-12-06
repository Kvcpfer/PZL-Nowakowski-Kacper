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

Uruchomiłem Demo-TaskFlow.command z osobną bazą i jawnym Stub. Następnie scripts/demo_final.py wykonał 15 odpowiedzi zgodnych z oczekiwaniem:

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

Wynik bez tokenów zapisałem w `.local/temat-12/demo-wynik.json`. Przegląd logu demo nie wykazał wartości użytych tokenów. Nie jest to deklaracja pełnego audytu bezpieczeństwa.

## Kontener

Projekt Compose taskflow-temat12 używał osobnego wolumenu i portu 5184. Health zwrócił 200, chronione zadania 401, a Swagger oraz OpenAPI 404 w Production. Kontener i jego sieć zatrzymano przez down bez usuwania wolumenu. Starsza aplikacja na porcie 5072 nie była zmieniana.

## GitHub Actions

[Run nr 8](https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/actions/runs/47645198196) dla main `9abd74a62a68a78a9af0ebcb1709bea99de305df` zakończył się success 6 grudnia 2026. Przeszły build, analizatory, 71 testów, formatowanie, budowa obrazu, start i kontrola kontenera.

Wyciąg z logu:

```text
0 Warning(s)
0 Error(s)
Passed! - Failed: 0, Passed: 71, Skipped: 0, Total: 71
Kontener: health 200, chronione API 401, dokumentacja w Production 404. Poprawne 4/4.
```

Szczegóły zmian finalizacji są w [PR #13](https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/13). Wynik dotyczy opisanych scenariuszy i wersji aplikacji.
