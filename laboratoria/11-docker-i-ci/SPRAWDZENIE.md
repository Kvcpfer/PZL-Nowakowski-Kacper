# Temat 11 - uruchomienie i sprawdzenie

Potrzebujesz Docker Desktop. Weryfikacja kodu poza Dockerem wymaga .NET SDK 10.0.404 lub nowszego patcha tej samej wersji feature band. Nie potrzebujesz maszyny z Windows. Na Macu obraz buduje się dla ARM64, a runner GitHub używa Linuxa x64.

## 1. Przygotowanie

Uruchom Docker Desktop i zaczekaj, aż silnik będzie gotowy. Otwórz terminal w katalogu repozytorium PZL-Nowakowski-Kacper, gdzie są Dockerfile, compose.yaml i TaskFlow.sln.

```bash
docker version
docker compose version
```

Pierwsze pobranie obrazów i pakietów wymaga internetu. Kolejne budowania mogą korzystać z cache.

## 2. Kontrola kodu lokalnie

```bash
dotnet restore TaskFlow.sln
dotnet build TaskFlow.sln -c Release --no-restore --no-incremental --warnaserror
dotnet test TaskFlow.sln -c Release --no-build
```

Build włącza analizatory z Tematu 10. Oczekiwany wynik końcowej wersji to 0 błędów i ostrzeżeń oraz 71 poprawnych testów.

## 3. Zbudowanie obrazu

```bash
docker build -t taskflow:local .
```

Kropka oznacza bieżący katalog jako kontekst. .dockerignore ogranicza przekazywane pliki. Etap SDK wykonuje restore, build i publish. Finalny etap zawiera runtime i wynik publikacji.

## 4. Uruchomienie

```bash
docker compose -p taskflow-temat11 up -d --no-build
docker compose -p taskflow-temat11 ps
python3 scripts/sprawdz_kontener.py
```

Up -d uruchamia aplikację w tle, ps pokazuje jej stan. --no-build korzysta z obrazu z poprzedniego kroku. Skrypt czeka na start i sprawdza cztery odpowiedzi.

Otwórz http://127.0.0.1:5184/api/health. Oczekiwane JSON to application=TaskFlow i status=ok. Kontener słucha na 8080, a komputer udostępnia go na 5184 tylko lokalnie. Dotychczasowy port 5072 nie jest zmieniany.

/api/tasks bez tokenu daje 401. /swagger/index.html i /openapi/v1.json dają 404, ponieważ kontener pracuje w Production. To prawidłowy wynik tej konfiguracji.

## 5. Konfiguracja

Compose przekazuje:

| Zmienna | Znaczenie |
| --- | --- |
| ASPNETCORE_ENVIRONMENT=Production | Wyłączenie deweloperskiej dokumentacji i demonstracji błędu |
| ConnectionStrings__TaskFlow | Plik SQLite /data/taskflow.db, z kluczami obcymi |
| ExternalServices__Calendar__UseStub=true | Jawny wybór testowej implementacji kalendarza |

Dwa znaki podkreślenia rozdzielają sekcje konfiguracji .NET. Zmiana tych wartości nie wymaga zmiany kodu ani przebudowania obrazu, ale wymaga odtworzenia kontenera.

Wolumen taskflow-temat11_taskflow-data przechowuje /data. Pierwszy start stosuje migrację i tworzy dane przykładowe. Lokalny taskflow.db z katalogu API nie jest kopiowany do obrazu.

Ten wariant nie kopiuje lokalnych user-secrets ani tokenów. Do operacji chronionych trzeba dostarczyć właściwą konfigurację JWT dla kontenera. Zwykła próba health oraz 401 nie wymaga kluczy. Nie zmieniaj autoryzacji po to, aby ominąć 401.

## 6. Logi i zatrzymanie

```bash
docker compose -p taskflow-temat11 logs --tail 50 api
docker compose -p taskflow-temat11 down
```

Down usuwa kontener i sieć, zachowując wolumen danych. Nie dodawaj -v, jeśli chcesz zachować bazę. Ponowne up wykorzysta ten sam wolumen. Przy zajętym 5184 sprawdź proces albo zmień port hosta w compose.yaml i adres przekazany do skryptu.

## 7. Sprawdzenie CI

1. Otwórz zakładkę Actions repozytorium lub link do konkretnego run w WYNIK.md.
2. Wybierz TaskFlow CI i job Build, test i Docker.
3. Rozwiń Restore, Build i analizatory, Testy, Kontrola formatowania oraz Zbuduj obraz.
4. Zobacz Sprawdz kontener i wynik 4/4.
5. W sekcji Artifacts można pobrać wyniki-testow z raportem ci.trx przez 7 dni od wykonania.
6. Otwórz kontrolowany failed run. Testy są czerwone, a późniejsza budowa obrazu jest pominięta.
7. Otwórz poprawny run po naprawie. Wszystkie wymagane kroki powinny być zielone.

W błędnym przebiegu porównaj nazwę testu, hours=24, Expected=Low i Actual=High. Po naprawie oczekiwanie znów wynosi High. Nie zmieniano reguły aplikacji.

W razie niepowodzenia najpierw sprawdź pierwszy błędny krok i jego log, następnie raport TRX. Nie zaznaczaj continue-on-error dla wymaganych kontroli. Sprawdzenie należy odtwarzać dla tego samego commitu.
