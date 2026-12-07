# Temat 5. Sprawdzenie API

## 1. Start aplikacji

Polecenia dotyczą katalogu z TaskFlow.sln. Wersja końcowa wymaga JWT dla obu wariantów API.

```bash
dotnet restore TaskFlow.sln
python3 scripts/przygotuj_tokeny.py
dotnet run --project TaskFlow.Api
```

Po komunikacie `Now listening on` API działa na porcie 5182. Dalsze polecenia dotyczą drugiego terminala z tokenem Manager:

```bash
TOKEN=$(python3 -c 'import json; print(json.load(open(".local/tokens.json"))["Manager"])')
```

## 2. Porównanie odczytów

```bash
curl -i http://127.0.0.1:5182/api/tasks -H "Authorization: Bearer $TOKEN"
curl -i http://127.0.0.1:5182/api/controller/tasks -H "Authorization: Bearer $TOKEN"
curl -i http://127.0.0.1:5182/api/tasks/1 -H "Authorization: Bearer $TOKEN"
curl -i http://127.0.0.1:5182/api/controller/tasks/1 -H "Authorization: Bearer $TOKEN"
```

W świeżej bazie pierwsze dwa odczyty zwracają tę samą listę, a kolejne to samo zadanie. Lista przyjmuje filtry `?status=Todo` oraz `?status=Todo&projectId=1&orderByDueDate=true`. Nieistniejący identyfikator daje 404.

## 3. Utworzenie zadania

Projekt 1 pochodzi z migracji. Żądanie wymaga istniejącego, aktywnego projektu.

```bash
curl -i -X POST http://127.0.0.1:5182/api/tasks -H "Authorization: Bearer $TOKEN" \
  -H 'Content-Type: application/json' \
  -d '{"title":"Moje zadanie HTTP","description":"Przed zmianą","projectId":1,"dueDate":"2026-12-05T12:00:00Z"}'
```

Odpowiedź: 201, id oraz nagłówek Location. NUMER oznacza identyfikator z odpowiedzi:

```bash
TASK_ID=NUMER
```

## 4. Pełna aktualizacja przez PUT

```bash
curl -i -X PUT "http://127.0.0.1:5182/api/tasks/$TASK_ID" -H "Authorization: Bearer $TOKEN" \
  -H 'Content-Type: application/json' \
  -d '{"title":"Zmienione zadanie HTTP","description":null,"status":"InProgress","projectId":1,"dueDate":null}'
```

Odpowiedź: 200, nowe dane, opis i termin null. Ponowienie tego samego PUT zachowuje Id i CreatedAt oraz liczbę rekordów.

## 5. Odczyt i filtry

```bash
curl -i "http://127.0.0.1:5182/api/tasks/$TASK_ID" -H "Authorization: Bearer $TOKEN"
curl -i 'http://127.0.0.1:5182/api/tasks?status=InProgress&projectId=1' -H "Authorization: Bearer $TOKEN"
curl -i 'http://127.0.0.1:5182/api/controller/tasks?status=InProgress&projectId=1' -H "Authorization: Bearer $TOKEN"
```

Wszystkie odpowiedzi mają status 200. Listy z ostatnich dwóch poleceń powinny być takie same.

## 6. Błędne dane

```bash
curl -i 'http://127.0.0.1:5182/api/tasks?status=Nieznany' -H "Authorization: Bearer $TOKEN"
curl -i -X PUT "http://127.0.0.1:5182/api/tasks/$TASK_ID" -H "Authorization: Bearer $TOKEN" \
  -H 'Content-Type: application/json' \
  -d '{"title":"","status":"InProgress","projectId":1}'
```

Odpowiedź: 400. Błędny tytuł nie zmienia zapisanego zadania.

## 7. Usunięcie zadania

```bash
curl -i -X DELETE "http://127.0.0.1:5182/api/tasks/$TASK_ID" -H "Authorization: Bearer $TOKEN"
curl -i "http://127.0.0.1:5182/api/tasks/$TASK_ID" -H "Authorization: Bearer $TOKEN"
```

Odpowiedzi: 204 bez treści, potem 404. Usuwany jest rekord z kroku 3. Control+C w pierwszym terminalu zatrzymuje API.

## Dodatkowe materiały

TaskFlow.Api/TaskFlow.Api.http zawiera też zmianę statusu i ponowne otwarcie. Zmienna taskId wskazuje utworzone zadanie.

Próba cofnięcia Done przez PATCH albo PUT daje 409. Jawne ponowne otwarcie jest dostępne pod `POST /api/tasks/{id}/reopen`.
