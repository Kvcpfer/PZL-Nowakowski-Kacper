# Plan awaryjny pokazu

Pliki zapisałem 6 grudnia 2026 po rzeczywistym uruchomieniu wersji demo. To dokumentacja wyniku z tego dnia, nie bieżący widok aplikacji.

- [swagger.jpg](swagger.jpg) pokazuje operacje i schematy w Swagger UI.
- [api-401.jpg](api-401.jpg) pokazuje odpowiedź 401, Problem Details i X-Trace-Id.
- [openapi.json](openapi.json) zawiera eksport schematu Development, 9 ścieżek API.
- [WYNIK.md](../WYNIK.md) zachowuje wyniki testów, demo i odnośnik do logów CI.
- [ARCHITEKTURA.md](../ARCHITEKTURA.md) zawiera diagram aplikacji i bazy.

Na screenach nie ma aktywnego tokenu ani klucza. Nazwa schematu Bearer w OpenAPI opisuje sposób autoryzacji i nie jest sekretem. Logi i lokalny raport TRX pozostają poza Git. Raport CI można pobrać z Actions w czasie jego 7-dniowej retencji, a wynik liczbowy jest zachowany w Markdown.

Jeżeli internet nie działa, otwórz screeny i lokalne Markdown. Jeśli uruchomienie API nie wychodzi, pokaż zapisany przepływ i omów kod. Poinformuj o awarii zamiast przedstawiać zapis jako wynik aktualnej próby. Sprawdzenie startu można powtórzyć później według DEMO.md.
