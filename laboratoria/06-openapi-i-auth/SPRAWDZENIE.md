# Temat 6. Sprawdzenie dostępu

Polecenia dotyczą katalogu z TaskFlow.sln.

## Tokeny i start

```bash
dotnet restore TaskFlow.sln
python3 scripts/przygotuj_tokeny.py
dotnet run --project TaskFlow.Api
```

Skrypt zapisuje profile User, Manager i Admin w `.local/tokens.json`. Tokeny są ważne 30 minut, a klucz znajduje się w user-secrets. Plik tokenów jest pomijany przez Git. Ponowne przygotowanie tokenów i restart API odnawiają dostęp.

Swagger UI: http://127.0.0.1:5182/swagger. W polu Authorize przyjmowany jest sam token z lokalnego pliku; Apply credentials zatwierdza dane.

## Próby HTTP

| Profil | Operacja | Wynik |
| --- | --- | --- |
| Bez tokenu | GET /api/health | 200 |
| Bez tokenu | GET /api/tasks | 401 |
| User | GET /api/me i GET /api/tasks | 200 |
| User | POST /api/tasks | 201 |
| User | PATCH statusu lub DELETE | 403 |
| Manager | PATCH statusu utworzonego zadania | 200 |
| Manager | DELETE utworzonego zadania | 204 |
| Manager | GET usuniętego zadania | 404 |

Przykład POST dla projektu 1 z danych migracji:

```json
{"title":"Sprawdzenie uprawnień","projectId":1}
```

Identyfikator z odpowiedzi służy do dalszych operacji na tym zadaniu. Przykład body PATCH:

```json
{"status":"InProgress"}
```

Zmiana profilu w Swaggerze odbywa się przez Authorize i zastąpienie tokenu. Admin ma również rolę do usuwania i claim do edycji. Rola i claim są osobnymi warunkami: Manager bez permission=tasks.write otrzymuje 403 przy edycji.

## Próba w terminalu

W drugim terminalu, z katalogu repozytorium:

```bash
TOKEN=$(python3 -c 'import json; print(json.load(open(".local/tokens.json"))["Manager"])')
curl -i http://127.0.0.1:5182/api/me -H "Authorization: Bearer $TOKEN"
curl -i http://127.0.0.1:5182/api/me
```

Pierwsza odpowiedź: 200. Druga: 401. Zmienna TOKEN jest odczytywana z pliku bez wypisywania jej wartości. Przykładowe żądania są też w TaskFlow.Api/TaskFlow.Api.http.

Control+C zatrzymuje API. Lokalna konfiguracja JWT i Swagger dotyczą Development.

[Dokumentacja Microsoft](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/jwt-authn?view=aspnetcore-10.0)
