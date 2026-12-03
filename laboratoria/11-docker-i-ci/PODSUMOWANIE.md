# Zadanie - Temat 11: Docker i CI/CD

Kacper Nowakowski
Data sprawdzenia: 3 grudnia 2026

Repozytorium: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper
Pull request: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/12
Branch: `feature/docker-ci`

## Zakres

Dodałem kontener i automatyczną weryfikację istniejącego TaskFlow. Kod aplikacji i jej reguły biznesowe pozostały bez zmian. Testy po kontrolowanym eksperymencie mają ponownie dokładnie tę samą treść co przed nim.

Baseline lokalny: build Release z analizatorami Recommended, 0 błędów i ostrzeżeń oraz 71/71 testów. Wynik zapisano w .local/temat-11/baseline-build.log i baseline.trx. Zostały zachowane dwa ograniczone wyjątki analizatora z Tematu 10.

## Dockerfile i kontekst

Dockerfile ma dwa etapy. Build używa mcr.microsoft.com/dotnet/sdk:10.0.404, wykonuje restore, build --warnaserror oraz publish. Final używa mcr.microsoft.com/dotnet/aspnet:10.0.15 i kopiuje tylko wynik publish. ENTRYPOINT uruchamia TaskFlow.Api.dll.

Najpierw kopiowany jest plik projektu i wspólna konfiguracja, więc cache restore może zostać wykorzystany po zmianie samych źródeł. global.json określa SDK 10.0.404 z rollForward=latestPatch i bez prerelease.

.dockerignore wyklucza wszystko poza wymaganym katalogiem API, Dockerfile i trzema plikami konfiguracji budowania. Dodatkowe reguły odrzucają bin, obj, Git, IDE, bazy, logi, lokalne ustawienia oraz pliki z sekretami z katalogu API. Testy, wyniki, dokumentacja i .local nie trafiają do build context. Sprawdzono także osobny obraz etapu build, a nie tylko finalny obraz.

Lokalny kontekst źródeł miał około 81 kB. Finalny obraz ARM64 miał około 117 MB. W runtime nie ma SDK, źródeł C#, lokalnej bazy ani appsettings.Development.json. Nie zapisano sekretów w Dockerfile.

Kontener działa z UID 1654. Katalog /data jest przygotowany dla tego użytkownika. Nie uruchamiam aplikacji jako root i nie dodaję specjalnych uprawnień kontenera.

## Uruchomienie i konfiguracja

```bash
docker build -t taskflow:local .
docker compose -p taskflow-temat11 up -d --no-build
python3 scripts/sprawdz_kontener.py
```

Port hosta 127.0.0.1:5184 jest mapowany na 8080 kontenera. Zmienna ASPNETCORE_HTTP_PORTS=8080 wskazuje port aplikacji, a EXPOSE opisuje go w obrazie. Mapowanie tworzy Compose.

| Konfiguracja przekazywana z zewnątrz | Wartość |
| --- | --- |
| ASPNETCORE_ENVIRONMENT | Production |
| ConnectionStrings__TaskFlow | Data Source=/data/taskflow.db;Foreign Keys=True |
| ExternalServices__Calendar__UseStub | true |

SQLite pozostaje bazą aplikacji. Nazwany wolumen przechowuje /data poza warstwą kontenera. Migracja przy starcie tworzy strukturę i dane przykładowe. Zwykła lokalna baza z TaskFlow.Api nie jest używana przez kontener ani CI.

Test trwałości zapisał własny plik w /data, odtworzył kontener przez --force-recreate i odczytał ten sam plik. Potem usunięto wyłącznie ten testowy plik. Kontener i sieć testu zatrzymano przez down bez -v. Wolumen pozostał.

Kalendarz Stub jest jawnym wyborem konfiguracji demo. Do prawdziwego dostawcy trzeba podać dostępny adres usługi oraz wyłączyć UseStub. Nie podmieniam danych automatycznie po awarii.

Wariant Production nie udostępnia Swaggera i demonstracji błędu. Tokeny oraz user-secrets z Maca nie są kopiowane. Do autoryzowanych operacji należy dostarczyć właściwą konfigurację JWT w środowisku kontenera. Sprawdzenie tego zadania używa publicznego health i odrzucenia żądań bez tokenu.

## Pipeline

Plik .github/workflows/ci.yml, nazwa TaskFlow CI, trigger push. Job Build, test i Docker działa na ubuntu-24.04 i ma limit 15 minut.

| Krok | Działanie |
| --- | --- |
| Checkout | Pobranie kodu, persist-credentials=false |
| Setup | SDK według global.json |
| Restore | Odtworzenie pakietów solution |
| Build i analizatory | Release, --no-restore --no-incremental --warnaserror |
| Testy | Pełny zestaw 71, --no-build, zapis ci.trx |
| Kontrola jakości | dotnet format whitespace --verify-no-changes |
| Docker build | Obraz taskflow:ci |
| Run i sprawdzenie | Production, osobna SQLite i 4 odpowiedzi HTTP |
| Artefakt | Raport TRX jako wyniki-testow na 7 dni |
| Sprzątanie | Usunięcie własnego kontenera runnera |

Raport i sprzątanie mają if: always(). Wymagane kontrole nie mają continue-on-error. Przejście builda, testów, analizy, formatowania, budowania obrazu oraz sprawdzenia kontenera jest warunkiem sukcesu joba. Nieudany test pomija późniejszy Docker build.

Workflow ma contents: read. Nie używa klucza JWT, produkcyjnej bazy ani tokenu administratora. Nie loguje się do registry. Obraz jest budowany i sprawdzany na runnerze, bez publikacji i automatycznego wdrożenia. Sprawdzenie kompletności dokumentacji i konfiguracji bez sekretów obejmuje także przegląd zmian. Workflow nie jest pełnym skanerem sekretów. Nie ustawiono branch protection.

## Wymagana próba niepowodzenia

[Kontrolowany failed run nr 1](https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/actions/runs/47088381067), commit 31b0f96663f91b5973a4394a4f35876dc502d42f.

W jednym zestawie danych PriorityStrategyTests zmieniłem oczekiwany priorytet dla 24 godzin z High na Low. Poprawna aplikacja nadal zwracała High. Log pokazał Expected: Low, Actual: High, 70 testów poprawnych, 1 błędny, 0 pominiętych i kod zakończenia 1.

Restore i build przeszły. Krok Testy zakończył się failure. Formatowanie, Docker build, start oraz sprawdzenie kontenera zostały pominięte. Raport TRX mimo błędu zapisano jako artefakt. To potwierdza działanie quality gate, a nie tylko czerwony status wywołany dowolnym błędem konfiguracji.

Naprawa polegała na przywróceniu oczekiwania High w osobnym commicie. Nie zmieniano algorytmu priorytetu ani nie wyłączano testu.

[Poprawny run nr 2 po naprawie](https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/actions/runs/47088812519), commit 0aa0ff908983840170f45f6d2fc706187e5a069d.

Wynik: success. Wszystkie 71 testów przeszło, build i analizatory zgłosiły 0 błędów i ostrzeżeń, formatowanie było poprawne, obraz został zbudowany, kontener wystartował i przeszedł sprawdzenie 4/4. Raport testów został zapisany. Są to dwa rzeczywiste przebiegi GitHub Actions.

## Wyniki lokalne

| Kontrola | Wynik |
| --- | --- |
| Baseline | Build i analizatory bez ostrzeżeń, 71/71 testów |
| Kontrolowany błąd testu | 70 poprawnych, 1 błędny, kod 1 |
| Po przywróceniu oczekiwania | 71/71 |
| Docker build | Sukces, także etap build sprawdzony osobno |
| Użytkownik runtime | UID 1654 |
| health | 200 z application=TaskFlow i status=ok |
| API bez tokenu | 401 z Problem Details |
| Swagger i OpenAPI w Production | Dwie odpowiedzi 404 z Problem Details |
| Odtworzenie kontenera | Te same dane wolumenu |
| Formatowanie | Poprawne |
| Lokalna baza | SHA-256 bez zmian |

Pierwsza próba uruchomienia wykazała, że skrypt kontrolny musi ponawiać także krótkie zerwanie połączenia podczas startu. Dodano obsługę ConnectionError w oczekiwaniu na health. Kolejne uruchomienia przeszły. Nie ukrywa to błędu odpowiedzi, bo po starcie treść i statusy są nadal sprawdzane.

Zachowano logiczną historię Git: Docker, pipeline z jawną próbą błędu, naprawa oczekiwania oraz dokumentacja. Przegląd własnego PR w projekcie indywidualnym obejmuje konfigurację, zakres kontekstu, uprawnienia, brak zmian aplikacji, wyniki CI i brak sekretów. Nie przypisuję review drugiemu autorowi.

Do oddania są repozytorium, PR oraz wyniki powyżej. Osobny WYNIK.md zawiera zestawienie dowodów, a SPRAWDZENIE.md prowadzi przez polecenia. Nie wymagano zrzutów, jeśli przekazano wynik. Nie tworzono PDF-ów. Sprawdznie starszej aplikacji na 5072 nie było częścią tego zadania.
