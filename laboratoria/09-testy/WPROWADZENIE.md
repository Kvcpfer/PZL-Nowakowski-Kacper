# Temat 9 - ćwiczenie wprowadzające

Kacper Nowakowski

Repozytorium: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper
Pull request: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/10
Branch: `feature/unit-integration-tests`

## Wykonanie

1. Utworzyłem branch dla testów.
2. Dodałem projekt xUnit TaskFlow.Tests do TaskFlow.sln i referencję do TaskFlow.Api.
3. Testy PriorityStrategyTests sprawdzają reguły priorytetu. CalendarServiceTests sprawdzają usługę z kontrolowanymi zależnościami.
4. Testy mają układ Arrange, Act, Assert. Sekcje są oddzielone pustymi liniami. Pierwszy test priorytetu ma też krótkie komentarze oznaczające AAA.
5. ChangeStatus_TodoToDone_PersistsStatus potwierdza poprawną zmianę i zapis.
6. ChangeStatus_FromDone_ReturnsConflictWithoutChange odrzuca cofnięcie Done zarówno na Todo, jak i InProgress.
7. FakeExternalCalendarClient implementuje IExternalCalendarClient. Może zwrócić święto albo kontrolowany błąd bez HTTP.
8. TaskFlowFactory uruchamia testowy host aplikacji przez WebApplicationFactory w środowisku Testing.
9. Testy GET sprawdzają istniejące zadanie, DTO i status 200 dla Minimal API, kontrolera i aliasu.
10. Brak zadania daje 404 i Problem Details z TASK_NOT_FOUND.
11. Próba cofnięcia Done przez API daje 409 i TASK_ALREADY_COMPLETED. Dane pozostają niezmienione.
12. Testy autoryzacji sprawdzają 401, 403, dozwolone usunięcie oraz wymaganą politykę niezależnie od roli.

## Uruchomienie

```bash
dotnet test TaskFlow.sln -c Release
```

Na gałęzi Tematu 9 zestaw miał 48 przypadków. Dwa uruchomienia dały po 48/48. Testy same uruchamiają host i bazy SQLite w pamięci, bez serwera kalendarza ani aktywnych tokenów. Na końcowym main, po rozszerzeniu w Temacie 10, to samo polecenie wykonuje 71 przypadków.
