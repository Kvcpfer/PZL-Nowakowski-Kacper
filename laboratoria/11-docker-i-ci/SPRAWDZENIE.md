# Temat 11 - uruchomienie i sprawdzenie

Wymagania: Docker z Compose, Python 3 i .NET SDK 10.0.404 lub zgodny nowszy patch do kontroli kodu. Lokalny obraz powstaje dla ARM64, a runner GitHub używa Linuxa x64.

## 1. Przygotowanie

Polecenia dotyczą katalogu z Dockerfile, compose.yaml i TaskFlow.sln. Budowa wymaga działającego silnika Docker.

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

GET http://127.0.0.1:5184/api/health zwraca application=TaskFlow i status=ok. Port 5184 hosta jest przekierowany do 8080 kontenera i dostępny tylko lokalnie.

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

Operacje chronione wymagają oddzielnej konfiguracji JWT kontenera. Próby health i 401 działają bez kluczy. Lokalny user-secrets i tokeny nie są kopiowane do obrazu.

## 6. Logi i zatrzymanie

```bash
docker compose -p taskflow-temat11 logs --tail 50 api
docker compose -p taskflow-temat11 down
```

Down usuwa kontener i sieć, zachowując wolumen danych. Opcja -v usuwa również wolumen. Ponowne up wykorzystuje zapisane dane. Zmiana portu hosta wymaga zgodnego adresu w skrypcie sprawdzającym.

## 7. Sprawdzenie CI

Workflow TaskFlow CI ma job Build, test i Docker. Obejmuje restore, build z analizatorami, testy, formatowanie, budowę i sprawdzenie kontenera 4/4. Raport ci.trx jest w artefakcie wyniki-testow, z retencją 7 dni.

[WYNIK.md](WYNIK.md) zawiera linki do kontrolowanego błędnego przebiegu i poprawnego wyniku po naprawie. Błędny test zatrzymuje późniejszą budowę obrazu.

W błędnym przebiegu test dla hours=24 miał Expected=Low i Actual=High. Naprawa przywróciła oczekiwanie High bez zmiany reguły aplikacji.

Przyczynę niepowodzenia wskazują log pierwszego błędnego kroku i raport TRX. Wymagane kontrole nie mają continue-on-error.
