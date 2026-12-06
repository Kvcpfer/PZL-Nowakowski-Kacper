# Temat 4 - ćwiczenie wprowadzające

Kacper Nowakowski
Programowanie zaawansowane, laboratorium

## Branch i analiza

Pracę rozpocząłem na branchu `feature/service-layer`. Końcowe materiały są na `feature/service-layer-di`.

W Temacie 3 CRUD był uruchamiany w `CrudDemo`. Podział kodu przed zmianą wyglądał następująco.

| Rodzaj kodu | Przykład |
| --- | --- |
| Operacje bazodanowe | Odczyty LINQ, FindAsync, Add, Remove i SaveChangesAsync |
| Reguły biznesowe | Statusy zadań. Brakowało kontroli ponownego otwarcia |
| Kod techniczny | Transakcja demonstracji, migracja i komunikaty w terminalu |
| Kod API | Program.cs miał tylko GET / potwierdzające start |

Dlatego przeniosłem operacje zadania z demonstracji do usługi. Następnie dodałem cienkie endpointy wywołujące tę samą usługę.

## Interfejs i implementacja

`ITaskService` opisuje odczyt, utworzenie, zmianę statusu, ponowne otwarcie i usunięcie zadania. `TaskService` wykonuje te operacje przez `AppDbContext`. Odczyty korzystają z `AsNoTracking` i zwracają `TaskResponse`.

Konstruktor z tego etapu przyjmował dwie zależności. W Temacie 7 doszedł ILogger<TaskService>.

```csharp
public TaskService(AppDbContext context, ITaskPriorityStrategy priorityStrategy)
{
    _context = context;
    _priorityStrategy = priorityStrategy;
}
```

## Rejestracja DI

```csharp
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddSingleton<ITaskPriorityStrategy, DueDatePriorityStrategy>();
```

Usługa korzysta z kontekstu Scoped, dlatego również ma Scoped. Strategia nie przechowuje zmiennego stanu ani kontekstu bazy, więc może mieć Singleton. Konfiguracja jest zapisana w `Program.cs`.

## Reguła biznesowa i endpoint

Zadania zakończonego nie można cofnąć przez zwykłą zmianę statusu. `ChangeStatusAsync` zwraca konflikt. Osobne `ReopenAsync` ustawia `Todo` i działa tylko dla `Done`.

```csharp
tasks.MapPatch("/{id:int}/status", async (int id, ChangeTaskStatusRequest request,
    ITaskService service, CancellationToken cancellationToken) =>
    ToHttpResult(await service.ChangeStatusAsync(id, request.Status, cancellationToken)));
```

Endpoint przekazuje dane do usługi i tłumaczy wynik na HTTP. Reguła oraz zapis są w usłudze. `TaskServiceResult` nie zależy od kodów HTTP.

## Review i wynik

Sprawdziłem odpowiedzialność klas, konstruktor, nazwy oraz lifetime. API korzysta z `ITaskService`, a logika priorytetu z `ITaskPriorityStrategy`. Dodatkowe Repository pominięto, bo obecne zapytania są proste i skupione w jednej usłudze.

28 listopada 2026 kompilacja Release przeszła bez błędów i ostrzeżeń. CRUD po zmianach zadziałał. Sprawdziłem również 39 przypadków usług, DI i strategii oraz 21 odpowiedzi HTTP. Nie było potrzeby zmiany migracji.

- Repozytorium - https://github.com/Kvcpfer/PZL-Nowakowski-Kacper
- Pull request - https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/5
