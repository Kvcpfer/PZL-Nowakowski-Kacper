# Temat 4. Sprawdzenie usługi

## 1. Start aplikacji

Polecenia dotyczą katalogu z TaskFlow.sln. Wersja końcowa wymaga JWT także na trasie /tasks.

```bash
dotnet restore TaskFlow.sln
python3 scripts/przygotuj_tokeny.py
dotnet run --project TaskFlow.Api
```

Po komunikacie `Now listening on` API działa na porcie 5182. Dalsze polecenia dotyczą drugiego terminala. Token Manager z lokalnego pliku pozwala wykonać cały scenariusz:

```bash
TOKEN=$(python3 -c 'import json; print(json.load(open(".local/tokens.json"))["Manager"])')
```

## 2. Odczyt zadań

```bash
curl -i http://127.0.0.1:5182/tasks -H "Authorization: Bearer $TOKEN"
```

Odpowiedź: 200 i lista zadań. Pola status i priority mają tekstowe wartości enum.

## 3. Utworzenie zadania

Projekt 1 pochodzi z migracji. Żądanie wymaga istniejącego, aktywnego projektu.

```bash
curl -i -X POST http://127.0.0.1:5182/tasks -H "Authorization: Bearer $TOKEN" \
  -H 'Content-Type: application/json' \
  -d '{"title":"Moje sprawdzenie","projectId":1}'
```

Odpowiedź: 201. NUMER oznacza id zadania z odpowiedzi:

```bash
TASK_ID=NUMER
```

## 4. Zakończenie zadania

```bash
curl -i -X PATCH "http://127.0.0.1:5182/tasks/$TASK_ID/status" -H "Authorization: Bearer $TOKEN" \
  -H 'Content-Type: application/json' \
  -d '{"status":"Done"}'
```

Odpowiedź: 200, status Done.

## 5. Próba cofnięcia statusu

```bash
curl -i -X PATCH "http://127.0.0.1:5182/tasks/$TASK_ID/status" -H "Authorization: Bearer $TOKEN" \
  -H 'Content-Type: application/json' \
  -d '{"status":"Todo"}'
```

Odpowiedź: 409. Reguła Done wymaga osobnego ponownego otwarcia.

## 6. Ponowne otwarcie

```bash
curl -i -X POST "http://127.0.0.1:5182/tasks/$TASK_ID/reopen" -H "Authorization: Bearer $TOKEN"
```

Odpowiedź: 200, status Todo. Ponowienie operacji dla otwartego zadania zwraca 409.

## 7. Usunięcie zadania

```bash
curl -i -X DELETE "http://127.0.0.1:5182/tasks/$TASK_ID" -H "Authorization: Bearer $TOKEN"
```

Odpowiedź: 204 bez treści. Usuwany jest rekord z kroku 3. Control+C w pierwszym terminalu zatrzymuje API.

## Pozostałe demonstracje

CRUD z Tematu 3 korzysta z usługi. Osobne uruchomienie przy zatrzymanym serwerze:

```bash
dotnet run --project TaskFlow.Api -- --DemoCrud=true
```

Osobny przykład trzech strategii:

```bash
dotnet run --project laboratoria/04-uslugi-i-di/StrategyDemo
```
