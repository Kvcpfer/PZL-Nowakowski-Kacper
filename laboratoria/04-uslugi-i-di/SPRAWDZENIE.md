# Temat 4 - jak sprawdzić działanie

## 1. Uruchom aplikację

Otwórz terminal w katalogu `03-repozytorium-github`. Jeśli pobierasz projekt z GitHub, będzie to katalog sklonowanego repozytorium.

```bash
dotnet restore TaskFlow.sln
dotnet run --project TaskFlow.Api
```

Poczekaj na komunikat `Now listening on`. Zostaw ten terminal otwarty. Polecenia z kolejnych kroków wpisuj w drugim oknie terminala.

## 2. Odczytaj zadania

Otwórz w przeglądarce `http://127.0.0.1:5182/tasks`. Zobaczysz JSON z zadaniami. Pola `status` i `priority` zawierają nazwy wartości enum.

## 3. Utwórz własne zadanie

Projekt o numerze 1 pochodzi z migracji i jest dostępny w świeżej bazie. Jeżeli został później usunięty albo zarchiwizowany, użyj identyfikatora istniejącego, aktywnego projektu.

```bash
curl -i -X POST http://127.0.0.1:5182/tasks \
  -H 'Content-Type: application/json' \
  -d '{"title":"Moje sprawdzenie","projectId":1}'
```

Oczekuj HTTP 201. Z odpowiedzi przepisz liczbę z pola `id` do zmiennej w drugim terminalu. W poniższym poleceniu zastąp tekst NUMER rzeczywistą liczbą.

```bash
TASK_ID=NUMER
```

## 4. Zakończ zadanie

```bash
curl -i -X PATCH "http://127.0.0.1:5182/tasks/$TASK_ID/status" \
  -H 'Content-Type: application/json' \
  -d '{"status":"Done"}'
```

Oczekuj HTTP 200 i statusu Done.

## 5. Spróbuj cofnąć status

```bash
curl -i -X PATCH "http://127.0.0.1:5182/tasks/$TASK_ID/status" \
  -H 'Content-Type: application/json' \
  -d '{"status":"Todo"}'
```

Oczekuj HTTP 409 i informacji o osobnej operacji ponownego otwarcia. To działanie reguły biznesowej, a nie błąd uruchomienia.

## 6. Otwórz ponownie

```bash
curl -i -X POST "http://127.0.0.1:5182/tasks/$TASK_ID/reopen"
```

Oczekuj HTTP 200 i statusu Todo. Ponowne wywołanie tego samego polecenia od razu zwróci 409, bo zadanie jest już otwarte.

## 7. Usuń własne zadanie

```bash
curl -i -X DELETE "http://127.0.0.1:5182/tasks/$TASK_ID"
```

Oczekuj HTTP 204 bez treści. Usuwaj rekord utworzony w kroku 3. Na końcu zatrzymaj serwer przez Control+C w pierwszym terminalu.

## Pozostałe demonstracje

CRUD z Tematu 3 działa nadal i korzysta z usługi. Uruchom poniższe polecenie przy zatrzymanym serwerze.

```bash
dotnet run --project TaskFlow.Api -- --DemoCrud=true
```

Ćwiczenie z trzema strategiami uruchom osobnym poleceniem.

```bash
dotnet run --project laboratoria/04-uslugi-i-di/StrategyDemo
```

Ta instrukjca nie wymaga Windows ani maszyny wirtualnej.
