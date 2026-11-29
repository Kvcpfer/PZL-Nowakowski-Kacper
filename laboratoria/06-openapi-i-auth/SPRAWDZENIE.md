# Temat 6 - tokeny i sprawdzanie dostępu

## 1. Przygotuj lokalne tokeny

Otwórz terminal w katalogu repozytorium `03-repozytorium-github`.

```bash
dotnet restore TaskFlow.sln
python3 scripts/przygotuj_tokeny.py
```

Na Macu możesz zamiast drugiego polecenia kliknąć `Przygotuj-tokeny.command`. Skrypt korzysta z narzędzia SDK dotnet user-jwts. Tworzy tokeny User, Manager i Admin na 30 minut, zapisane w `.local/tokens.json`. Klucz jest w user-secrets poza repozytorium.

To tokeny do lokalnych ćwiczeń. Profil wybiera deweloper przez narzędzie SDK. Po upływie 30 minut uruchom przygotowanie ponownie. Nie dodawaj pliku tokenów do Git ani do materiałów oddawanych na Moodle.

## 2. Uruchom aplikację

```bash
dotnet run --project TaskFlow.Api
```

Możesz też użyć `Uruchom-TaskFlow.command`. Zostaw okno z działającym serwerem otwarte. Dokumentacja jest pod `http://127.0.0.1:5182/swagger`.

## 3. Sprawdź dostęp anonimowy

W Swaggerze rozwiń GET /api/health, kliknij Try it out i Execute. Oczekuj 200 oraz statusu ok.

Bez użycia Authorize wykonaj GET /api/tasks. Oczekuj 401. To prawidłowa odmowa bez tokenu.

## 4. Użyj profilu User

Otwórz `.local/tokens.json` w edytorze. Skopiuj wartość User, bez cudzysłowów. Kliknij Authorize w Swaggerze, wklej sam token, wybierz Apply credentials, a następnie Close.

Wykonaj GET /api/me i GET /api/tasks. Oba powinny dać 200. Pierwszy pokaże nazwę, userId, role i uprawnienia z tokenu.

Przez POST /api/tasks utwórz własny rekord. Body przykładu jest poniżej. Projekt 1 pochodzi z migracji.

```json
{
  "title": "Sprawdzenie uprawnień",
  "projectId": 1
}
```

Oczekuj 201 i zapisz id nowego zadania. Spróbuj zmienić jego status przez PATCH /api/tasks/{id}/status z body poniżej.

```json
{"status":"InProgress"}
```

Oczekuj 403. Profil User nie ma claim wymaganego przez politykę CanWriteTasks. DELETE tego samego zadania również da 403, bo wymaga Manager lub Admin.

## 5. Użyj profilu Manager

Otwórz Authorize. Usuń poprzednie dane przyciskiem Logout, jeżeli jest widoczny, i wklej wartość Manager z lokalnego pliku. Zatwierdź dane i zamknij okno.

Ponów PATCH statusu własnego zadania. Oczekuj 200. Następnie DELETE własnego zadania powinno dać 204. Odczyt usuniętego numeru da 404. Usuwaj rekord utworzony w kroku 4.

Profil Admin z lokalnego pliku ma również rolę do usuwania i claim do edycji. Role i claim są odrębnymi warunkami. W sprawdzeniu technicznym token Manager bez permission został odrzucony przez politykę z 403.

## 6. Przykład w terminalu

W drugim oknie terminala, nadal z katalogu repozytorium, pobierz token do zmiennej. Polecenie nie wypisuje jego wartości.

```bash
TOKEN=$(python3 -c 'import json; print(json.load(open(".local/tokens.json"))["Manager"])')
curl -i http://127.0.0.1:5182/api/me -H "Authorization: Bearer $TOKEN"
```

Oczekuj 200. Polecenie bez nagłówka da 401.

```bash
curl -i http://127.0.0.1:5182/api/me
```

W pliku `TaskFlow.Api/TaskFlow.Api.http` również trzeba zastąpić pole token wartością z lokalnego pliku. Przykładowy napis TOKEN_Z_LOKALNEGO_PLIKU nie jest działającym JWT.

## 7. Zakończ pracę

Zatrzymaj serwer przez Control+C. Tokeny wygasają po 30 minutach. Swagger nie jest włączony w Production, a lokalny klucz user-secrets jest przeznaczony do Development.

Opis użytego narzędzia znajduje się w [dokumentacji Microsoft](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/jwt-authn?view=aspnetcore-10.0).

Ta instrukjca działa w przygotowanym środowisku macOS i nie wymaga maszyny wirtualnej z Windows.
