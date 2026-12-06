# Temat 11 - wyniki Dockera i CI

Data: 3 grudnia 2026
Repozytorium: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper
Pull request: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/12

## Rzeczywiste przebiegi GitHub Actions

| Przebieg | Wynik | Testy | Budowa i próba obrazu |
| --- | --- | --- | --- |
| [Nr 1, kontrolowany błąd](https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/actions/runs/47088381067) | failure | 70 poprawnych, 1 błędny, 0 pominiętych | Pominięte po błędzie testu |
| [Nr 2, po naprawie](https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/actions/runs/47088812519) | success | 71 poprawnych, 0 błędnych i pominiętych | Sukces, sprawdzenie 4/4 |

Failed head: 31b0f96663f91b5973a4394a4f35876dc502d42f. Job: 144190466290.

Poprawiony head: 0aa0ff908983840170f45f6d2fc706187e5a069d. Job: 144191976611.

Nieudany test: Calculate_DueDateBoundary_ReturnsExpectedPriority, hours=24, expected=Low. Rzeczywista poprawna wartość była High. dotnet test zakończył się kodem 1. Krok Testy miał failure, a Zbuduj obraz miał skipped. Raport testów zapisałem mimo błędu.

Naprawa: przywrócono High w zestawie danych testu. W poprawnym przebiegu build i analizatory miały 0 Warning(s), 0 Error(s), testy 71/71, formatowanie success, Docker build success i sprawdzenie kontenera 4/4. Kontener został posprzątany przez workflow.

W obu przebiegach utworzyłem artefakt wyniki-testow z ci.trx. Ustawiona retencja to 7 dni. Wyniki liczbowe i przyczyna błędu pozostają zapisane w tym Markdown, także po wygaśnięciu artefaktu.

## Sprawdzenie lokalne

| Próba | Wynik / plik w .local/temat-11 |
| --- | --- |
| Baseline | 71/71, baseline.trx, baseline-build.log |
| Kontrolowany błąd | 70/71, kontrolowany-blad-lokalnie.trx i log |
| Naprawa | 71/71, po-naprawie.trx |
| Budowa obrazu | Sukces, docker-build.log |
| Ograniczony kontekst | Około 81 kB; osobno sprawdzony etap build |
| Finalny obraz | ARM64, 116990926 bajtów, UID 1654, bez SDK |
| Próba HTTP | 200, 401, 404, 404; 4/4 przed i po odtworzeniu kontenera |
| Trwałość | Własny plik w /data zachowany po --force-recreate, potem usunięty |
| Format | Kod 0, format.log |
| Dane lokalne | SHA-256 jak w bazy-przed.json |

Lokalny obraz ma identyfikator sha256:04e4ffccaac9f854733f269f2f8494e94bb16b40dd4a1d555176edf655160297. Obraz Linux x64 budowany przez GitHub ma inny identyfikator, bo dotyczy innej platformy i osobnego budowania. Nie porównuję ich jako tych samych bajtów.

Wyciągi z rzeczywistych logów CI zapisałem lokalnie jako ci-failed-wyciag.log i ci-success-wyciag.log. Nie zawierają tokenów. Lokalny taskflow.db pozostał niezmieniony. Kontener testowy zatrzymano, wolumen taskflow-temat11_taskflow-data zachowałem. Starszy kontener na 5072 pozostaje osobną aplikacją.

Sprawdzenie może odtworzyć użytkownik według SPRAWDZENIE.md. CI nie wymaga produkcyjnych sekretów, zwykłej bazy ani serwera kalendarza.
