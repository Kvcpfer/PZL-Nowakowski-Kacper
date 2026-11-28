# Temat 4 - warstwa usług i dependency injection

Kacper Nowakowski
Programowanie zaawansowane, laboratorium

## Adresy

- Repozytorium - https://github.com/Kvcpfer/PZL-Nowakowski-Kacper
- Pull request - https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/5
- Branch - `feature/service-layer-di`

## Wykonany zakres

Dodano `ITaskService` i `TaskService`. Usługa otrzymuje `AppDbContext` oraz `ITaskPriorityStrategy` przez konstruktor. Jest zarejestrowana jako Scoped. Kontekst również ma Scoped. Bezstanowa strategia `DueDatePriorityStrategy` ma Singleton.

Z demonstracji CRUD z Tematu 3 przeniesiono tworzenie, odczyt, zmianę statusu, zapis i usunięcie zadania. Demonstracja wywołuje teraz usługę. Dodano cienkie endpointy, które obsługują HTTP i korzystają z tego samego interfejsu.

```text
Żądanie HTTP
  TaskEndpoints
    ITaskService -> TaskService
      AppDbContext -> SQLite
      ITaskPriorityStrategy -> DueDatePriorityStrategy
```

## Reguły biznesowe

Zakończone zadanie nie może wrócić do Todo ani InProgress przez zwykłą zmianę statusu. Jawne `ReopenAsync` pozwala otworzyć je ponownie i ustawia Todo. Ponowne otwarcie zadania, które nie ma Done, jest odrzucane.

Sprawdzany jest też tytuł, długość opisu, istnienie projektu i jego stan archiwalny. Usługa zwraca wynik operacji bez szczegółów HTTP. Endpoint mapuje go na odpowiedź 200, 201, 204, 400, 404 albo 409, zależnie od operacji.

## Podział odpowiedzialności

SRP jest widoczne w rozdzieleniu obsługi HTTP, operacji zadań i algorytmu priorytetu. DIP jest widoczne w użyciu `ITaskService` przez API oraz `ITaskPriorityStrategy` przez usługę. DTO odpowiedzi nie ujawnia powiązań nawigacyjnych encji.

Strategy wydziela priorytet według terminu. Nie dodano Repository, ponieważ zapytania są proste i skupione w jednej usłudze. Przy powtarzających się raportach lub złożonych filtrach warto ponownie ocenić tę decyzję. Factory i Adapter nie były potrzebne w obecnym zakresie.

## API

| Metoda | Adres |
| --- | --- |
| GET | /tasks |
| GET | /tasks/{id} |
| POST | /tasks |
| PATCH | /tasks/{id}/status |
| POST | /tasks/{id}/reopen |
| DELETE | /tasks/{id} |

## Sprawdzenie

28 listopada 2026 kompilacja Release z `--warnaserror` przeszła z 0 błędów i 0 ostrzeżeń. Model pozostał zgodny z migracją. Demonstracja CRUD zadziałała po refaktoryzacji i pozostawiła dane przykładowe.

- Sprawdzono 39 przypadków usług, DI i strategii na osobnej bazie SQLite w pamięci.
- Potwierdzono wspólną usługę w jednym zakresie DI i nowe obiekty Scoped w drugim zakresie.
- Potwierdzono blokadę cofnięcia Done i jawne ponowne otwarcie.
- Sprawdzono brak rekordu, błędne dane, archiwalny projekt oraz usunięcie komentarzy wraz z zadaniem.
- Podmieniono strategię w sprawdzeniu usługi bez zmiany jej kodu.
- Sprawdzono granice priorytetu po jednym i trzech dniach.
- Potwierdzono 21 odpowiedzi HTTP na osobnym pliku bazy.
- Uruchomiono trzy strategie z ćwiczenia utrwalającego.

Wyniki potwierdzają działanie po zmianie podziału odpowiedzialności. Dokumentacjia w README opisuje lifetime, wzorce i decyzję dotyczącą Repository.

Uruchomienie aplikacji z katalogu repozytorium.

```bash
dotnet run --project TaskFlow.Api
```

Demonstracja CRUD jest nadal dostępna przez `dotnet run --project TaskFlow.Api -- --DemoCrud=true`.
