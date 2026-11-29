# Temat 6 - ćwiczenie wprowadzające

Kacper Nowakowski
Programowanie zaawansowane, laboratorium

## Branch i dokumentacja

Pracę rozpoczęto na `feature/openapi-swagger`, przygotowanie tokenów zapisano na `feature/jwt-auth`, a końcowe materiały na `feature/api-auth`.

Dodano generowanie OpenAPI i Swagger UI w Development. Dokument jest pod `/openapi/v1.json`, a UI pod `/swagger`. Widać główne operacje, schematy DTO, filtry i statusy. Wymaganie Bearer jest dodawane do opisu operacji chronionych.

## Statusy

| Status | Znaczenie w aplikacji |
| --- | --- |
| 200 | Poprawny odczyt lub aktualizacja z DTO |
| 201 | Utworzenie zadania i nagłówek Location |
| 400 | Błędny request lub filtr |
| 404 | Brak zadania lub projektu |
| 401 | Brak poprawnego tokenu |
| 403 | Poprawny token, ale brak wymaganych uprawnień |

Swagger pokazuje też 204 przy usunięciu i 409 przy konflikcie reguły biznesowej.

## Uwierzytelnianie

Skonfigurowano JWT Bearer przez `AddAuthentication` i `AddJwtBearer`. Dodano jawne `UseAuthentication` oraz `UseAuthorization`.

Do ćwiczeń użyto narzędzia SDK `dotnet user-jwts`. Przygotowany skrypt tworzy tokeny User, Manager i Admin na 30 minut. Klucz trafia do user-secrets, a tokeny do ignorowanego katalogu `.local`. Konfiugracja w Git nie zawiera klucza ani aktywnych tokenów.

## Dostęp

- `GET /api/health` i `GET /` pozostają anonimowe.
- GET zadań i POST nowego zadania wymagają JWT.
- Odczyty kontrolera również wymagają JWT.
- DELETE zadania wymaga roli Manager lub Admin.
- PUT, PATCH statusu i POST reopen wymagają polityki CanWriteTasks.

Polityka sprawdza uwierzytelnienie oraz claim `permission=tasks.write`. `/api/me` odczytuje nazwę, `userId`, role i uprawnienia z poprawnie zweryfikowanego tokenu. Alias `/tasks` ma te same zabezpieczenia co `/api/tasks`.

## Wynik

29 listopada 2026 kompilacja Release przeszła bez błędów i ostrzeżeń. Potwierdzono 91 wcześniejszych prób HTTP z tokenem Manager, 61 prób uprawnień i dokumentacji oraz 7 odpowiedzi w Production.

Bez tokenu chronione trasy dają 401. Token User pozwala odczytać i utworzyć zadanie, ale nie spełnia polityki edycji ani roli do usuwania, więc te operacje dają 403. Manager i Admin uzyskali poprawny dostęp. Test z rolą Manager bez wymaganego claim potwierdził działanie polityki.

W wewnętrznej przeglądarce sprawdzono Swagger UI, publiczne 200, chronione 401 i pole Bearer. Demonstracja CRUD nadal działa. Nie zmieniano migracji.

- Repozytorium - https://github.com/Kvcpfer/PZL-Nowakowski-Kacper
- Pull request - https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/7
