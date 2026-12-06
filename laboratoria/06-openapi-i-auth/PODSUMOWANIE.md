# Temat 6 - dokumentacja i zabezpieczenie API

Kacper Nowakowski
Programowanie zaawansowane, laboratorium

## Adresy

- Repozytorium - https://github.com/Kvcpfer/PZL-Nowakowski-Kacper
- Pull request - https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/7
- Branch - `feature/api-auth`

## OpenAPI i Swagger

Dodałem dokument OpenAPI pod `/openapi/v1.json` oraz Swagger UI pod `/swagger`. Działają w Development. Dokumentacja zawiera główne endpointy, schematy request i response, filtry, statusy i wymaganie Bearer. 401 i 403 mają opisy wyjaśniające powód odmowy.

Wykorzystano `Microsoft.AspNetCore.OpenApi` 10.0.15 oraz `Swashbuckle.AspNetCore.SwaggerUI` 10.0.1. Chronione operacje są rozpoznawane na podstawie metadanych autoryzacji. Alias `/tasks` zachowałem, ale w dokumentacji pokazano główne `/api/tasks`.

## Model uwierzytelniania

JWT Bearer weryfikuje podpis, issuer, audience i ważność. Tokeny do lokalnych ćwiczeń wystawia narzędzie SDK `dotnet user-jwts`. Skrypt tworzy osobne profile User, Manager i Admin na 30 minut. Przesłanie odbywa się przez nagłówek Authorization w schemacie Bearer.

Klucz podpisujący trafia do user-secrets poza repozytorium. Tokeny są w ignorowanym `.local/tokens.json`, z uprawnieniami pliku 600. Konfiguracja w Git zawiera publiczny issuer i audience. W oddawanych dokumentach nie ma aktywnych tokenów ani klucza.

Jest to lokalny model do testowania dostępu. Wdrożenie wymaga docelowego dostawcy tożsamości i konfiguracji środowiska. Tokeny deweloperskie nie są przyjmowane w sprawdzonym wariancie Production.

## Model autoryzacji

| Endpoint | Wymaganie |
| --- | --- |
| GET /api/health | Dostęp anonimowy |
| GET /api/tasks i GET po ID | Uwierzytelnienie |
| POST /api/tasks | Uwierzytelnienie |
| GET /api/controller/tasks i GET po ID | Uwierzytelnienie |
| GET /api/me | Uwierzytelnienie, odczyt wybranych claims |
| PUT, PATCH statusu i POST reopen | Polityka CanWriteTasks |
| DELETE zadania | Rola Manager lub Admin |

CanWriteTasks wymaga uwierzytelnienia i claim `permission=tasks.write`. Brak claim daje 403 także dla roli Manager. Claim `userId` jest użyty do identyfikacji w `/api/me`. Nazwa pochodzi z unique_name, a rola z role. Alias `/tasks` ma te same wymagania.

Profile Manager i Admin mają w lokalnym przykładzie claim do edycji. User go nie ma. Zbiór zadań jest wspólny. W tym etapie nie wprowadzano powiązania zadania z właścicielem konta.

## Wyniki sprawdzenia

29 listopada 2026 kompilacja Release z `--warnaserror` przeszła z 0 błędów i 0 ostrzeżeń.

- 91 wcześniejszych prób HTTP przeszło z tokenem Manager.
- 61 prób dostępu i dokumentacji potwierdziło 200, 201, 204, 401 oraz 403.
- Bez tokenu chronione trasy, alias i kontroler zwróciły 401.
- Błędny podpis, issuer, audience, wygaśnięcie, brak exp i niewłaściwy algorytm dały 401.
- Poprawny token User pozwolił odczytać i utworzyć zadanie. Edycja i usuwanie dały 403.
- Sprawdziłem politykę niezależnie od roli oraz dodatni dostęp Manager i Admin.
- Schemat OpenAPI zawiera wymagane pola DTO, statusy i oznaczenia Bearer.
- W przeglądarce Swagger UI wykonałem publiczne 200, chronione 401 i sprawdziłem pole autoryzacji.
- 7 prób w Production potwierdziło wyłączenie dokumentacji i odrzucenie lokalnego tokenu.
- Demonstracja CRUD nadal działa, a migracja pozostała zgodna z modelem.

README ma sekcję Uwierzytelnianie i autoryzacja. Dokumentacja opisuje uzyskanie tokenu, role, claims i politykę. Nie było potrzeby zmiany bazy danych.
