# Temat 5 - ćwiczenia utrwalające

Kacper Nowakowski
Programowanie zaawansowane, laboratorium

## 1. Metody HTTP

| Operacja | Metoda i przykładowa trasa |
| --- | --- |
| Lista projektów | GET /api/projects |
| Jeden projekt | GET /api/projects/{id} |
| Utworzenie projektu | POST /api/projects |
| Pełna zmiana edytowalnych danych projektu | PUT /api/projects/{id} |
| Usunięcie projektu | DELETE /api/projects/{id} |

GET odczytuje dane. POST dodaje nowy zasób. PUT zastępuje edytowalne dane wskazanego zasobu, a DELETE go usuwa. Częściową zmianę można osobno udostępnić przez PATCH. Trasy projektów w tej tabeli są odpowiedzią do ćwiczenia. Zaimplementowanym zasobem aplikacji w tym temacie są zadania.

## 2. Statusy HTTP

| Sytuacja | Status |
| --- | --- |
| Poprawne pobranie danych | 200 OK |
| Utworzenie rekordu | 201 Created |
| Zasób nie istnieje | 404 Not Found |
| Błędne dane wejściowe | 400 Bad Request |
| Poprawne usunięcie bez treści odpowiedzi | 204 No Content |
| Konflikt biznesowy | 409 Conflict |

Przy POST warto zwrócić DTO nowego zasobu oraz Location prowadzące do jego odczytu. Przy GET listy brak wyników oznacza pustą listę i 200. Nie jest to brak zasobu pod konkretnym ID.

## 3. Routing

| Pierwotna trasa | Propozycja |
| --- | --- |
| /api/getAllTasks | GET /api/tasks |
| /api/createTask | POST /api/tasks |
| /api/deleteTask/5 | DELETE /api/tasks/5 |

Adres nazywa zasób. Rodzaj operacji określa metoda HTTP, więc nie trzeba powtarzać czasownika w trasie.

## 4. DTO

Dla pól encji podanych w ćwiczeniu proponuję poniższy kontrakt.

```csharp
using TaskStatus = TaskFlow.Api.Domain.TaskStatus;

public class CreateTaskRequest
{
    public required string Title { get; set; }
    public string? Description { get; set; }
    public required int ProjectId { get; set; }
}

public class UpdateTaskRequest
{
    public required string Title { get; set; }
    public string? Description { get; set; }
    public required TaskStatus Status { get; set; }
    public required int ProjectId { get; set; }
}

public record TaskResponse(int Id, string Title, string? Description,
    TaskStatus Status, DateTime CreatedAt, int ProjectId);
```

Id i CreatedAt nadaje serwer. Nowe zadanie zaczyna od Todo. Przy PUT identyfikator jest w trasie. Klient nie ustala Id ani daty utworzenia przez body.

W rzeczywistym TaskFlow requesty zawierają też opcjonalne DueDate, a odpowiedź DueDate oraz obliczony Priority. Te pola pochodzą z poprzednich etapów projektu. API zwraca DTO bez właściwości nawigacyjnych Project i Comments. Sprawdzana jest długość tekstu, poprawność statusu i istnienie projektu.

PUT zastępuje edytowalne pola. Pominięte Description oraz DueDate są ustawiane na null. Odrzucony PUT nie zmienia pozostałych danych zadania.

## 5. Minimal API czy Controller

| Przypadek | Mój wybór | Uzasadnienie |
| --- | --- | --- |
| Mikroserwis z czterema endpointami | Minimal API | Mały zakres i mało kodu konfiguracji |
| Rozbudowane API z 40 kontrolerami | Controller | Istniejący podział zasobów i wspólne konwencje |
| Szybki prototyp | Minimal API | Szybko można połączyć trasę, DTO i usługę |
| Duży zespół | Controller | Łatwiej ustalić wspólną strukturę klas i atrybutów |

Duży zespół może też poprawnie korzystać z Minimal API, jeżeli ustali moduły, grupy tras i wspólne zasady. Wybór zależy od projektu i doświadczenia zespołu.

W TaskFlow pozostawiłem Minimal API jako główny wariant. Kontroler porównawczy ma GET listy i GET po ID. Obydwa podejścia wywołują tę samą usługę i zwracają te same DTO. Porównanie nie wymaga kopiowania reguł biznesowych do kontrolera.
