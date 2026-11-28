# Temat 5 - jak sprawdzić API

## 1. Uruchom aplikację

Otwórz terminal w katalogu `03-repozytorium-github` albo w katalogu repozytorium pobranego z GitHub.

```bash
dotnet restore TaskFlow.sln
dotnet run --project TaskFlow.Api
```

Możesz też uruchomić `Uruchom-TaskFlow.command` na Macu. Poczekaj na `Now listening on`. To okno terminala zostaw otwarte. Kolejne polecenia wpisuj w drugim oknie.

## 2. Porównaj odczyty

Otwórz w przeglądarce kolejno te adresy.

- `http://127.0.0.1:5182/api/tasks`
- `http://127.0.0.1:5182/api/controller/tasks`
- `http://127.0.0.1:5182/api/tasks/1`
- `http://127.0.0.1:5182/api/controller/tasks/1`

W świeżej bazie pierwsze dwie strony pokażą tę samą listę, a kolejne to samo zadanie. Możesz dodać do adresu listy `?status=Todo` albo `?status=Todo&projectId=1&orderByDueDate=true`. Nieistniejący numer zadania da 404.

## 3. Utwórz własne zadanie

Projekt o numerze 1 jest w danych przykładowych. Jeżeli później go zmieniono lub usunięto, użyj numeru istniejącego aktywnego projektu.

```bash
curl -i -X POST http://127.0.0.1:5182/api/tasks \
  -H 'Content-Type: application/json' \
  -d '{"title":"Moje zadanie HTTP","description":"Przed zmianą","projectId":1,"dueDate":"2026-12-05T12:00:00Z"}'
```

Oczekuj HTTP 201, pola id i nagłówka Location. W poniższym poleceniu zastąp NUMER otrzymanym identyfikatorem. Zmienna będzie używana w tym samym oknie terminala.

```bash
TASK_ID=NUMER
```

## 4. Zmień całe zadanie przez PUT

```bash
curl -i -X PUT "http://127.0.0.1:5182/api/tasks/$TASK_ID" \
  -H 'Content-Type: application/json' \
  -d '{"title":"Zmienione zadanie HTTP","description":null,"status":"InProgress","projectId":1,"dueDate":null}'
```

Oczekuj 200 i nowych danych. Opis i termin będą null. Wykonaj polecenie drugi raz. Id oraz CreatedAt powinny pozostać takie same. Lista nadal ma tylko jeden rekord utworzony w kroku 3.

## 5. Sprawdź odczyt i filtr

```bash
curl -i "http://127.0.0.1:5182/api/tasks/$TASK_ID"
curl -i 'http://127.0.0.1:5182/api/tasks?status=InProgress&projectId=1'
curl -i 'http://127.0.0.1:5182/api/controller/tasks?status=InProgress&projectId=1'
```

Wszystkie odpowiedzi mają status 200. Listy z ostatnich dwóch poleceń powinny być takie same.

## 6. Sprawdź błędne dane

```bash
curl -i 'http://127.0.0.1:5182/api/tasks?status=Nieznany'
curl -i -X PUT "http://127.0.0.1:5182/api/tasks/$TASK_ID" \
  -H 'Content-Type: application/json' \
  -d '{"title":"","status":"InProgress","projectId":1}'
```

Oczekuj 400. Pusty tytuł nie powinien nadpisać zapisanego zadania.

## 7. Usuń własny rekord

```bash
curl -i -X DELETE "http://127.0.0.1:5182/api/tasks/$TASK_ID"
curl -i "http://127.0.0.1:5182/api/tasks/$TASK_ID"
```

Pierwsza odpowiedź to 204 bez treści, druga 404. Usuwaj zadanie utworzone w kroku 3. Zatrzymaj serwer przez Control+C w pierwszym terminalu.

## Dodatkowe materiały

W `TaskFlow.Api/TaskFlow.Api.http` są też requesty do zmiany statusu i ponownego otwarcia. Po utworzeniu zadania trzeba wpisać jego identyfikator w zmiennej taskId na początku pliku.

Próba cofnięcia Done przez PATCH albo PUT daje 409. Jawne ponowne otwarcie jest dostępne pod `POST /api/tasks/{id}/reopen`.

Ta instrukjca działa na obecnym środowisku macOS. Windows i maszyna wirtualna nie są potrzebne.
