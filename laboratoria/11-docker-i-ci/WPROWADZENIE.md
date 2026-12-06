# Temat 11 - ćwiczenie wprowadzające

Kacper Nowakowski
Repozytorium: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper
Pull request: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/12
Branch: `feature/docker-ci`

## Ręczne czynności przed tym tematem

Po pobraniu TaskFlow trzeba było sprawdzić SDK, wykonać restore, build z analizatorami i testy. Do ręcznego używania chronionego API dochodziły tokeny, uruchomienie aplikacji oraz sprawdzenie odpowiedzi. Każdy autor musiał pamiętać o tych kontrolach samodzielnie.

CI automatyzuje powtarzalne sprawdzanie kodu. Docker opisuje środowisko budowania i uruchomienia. Nie zastępują one wyjaśnienia reguł i przeglądu zmian.

## Wykonane etapy

| Etap z polecenia | Realizacja |
| --- | --- |
| 1. Branch | feature/docker-ci |
| 2. Baseline | Build Recommended: 0 błędów i ostrzeżeń, testy 71/71 |
| 3. Dockerfile | Etap SDK i osobny etap runtime |
| 4. .dockerignore | Ograniczony zestaw plików, bez Git, bin, obj, baz, logów i sekretów |
| 5. Build obrazu | docker build -t taskflow:local . |
| 6. Run | Compose, osobny projekt taskflow-temat11 |
| 7. Endpoint | Health 200, chronione API 401, dokumentacja Production 404 |
| 8. Konfiguracja | Środowisko, ścieżka SQLite i wybór stub kalendarza z zewnątrz |
| 9. Pipeline | .github/workflows/ci.yml, trigger push |
| 10. Restore | Osobny krok dotnet restore TaskFlow.sln |
| 11. Build | Release --no-restore --no-incremental --warnaserror |
| 12. Test | Pełny zestaw, --no-build, zapis TRX |
| 13. Quality gate | Błąd wymaganej kontroli powoduje błąd joba |
| 14. Docker w CI | Budowa, uruchomienie i sprawdzenie kontenera |
| 15. Próba negatywna | Jawny błąd oczekiwania jednego testu i przywrócenie poprawnej wartości |

## Wybrane rozwiązanie

Pozostawiłem SQLite. Kontener zapisuje plik w /data, podłączonym do wolumenu. Nie trzeba instalować SQL Server ani systemu Windows. Kontener działa jako użytkownik 1654 i publikuje port tylko na 127.0.0.1:5184.

W obrazie nie ma lokalnej bazy, SDK w etapie runtime ani user-secrets. Kalendarz jest jawnie skonfigurowany jako Stub. Testy w CI mają bazy w pamięci i kontrolowane zależności.

Prawdziwe wyniki poprawnego i kontrolowanego błędnego przebiegu zapisałem w WYNIK.md. Sprawdzenie można powtórzyć według SPRAWDZENIE.md.
