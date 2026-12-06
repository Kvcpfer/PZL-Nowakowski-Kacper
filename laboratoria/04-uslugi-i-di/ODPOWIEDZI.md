# Temat 4 - ćwiczenia utrwalające

Kacper Nowakowski
Programowanie zaawansowane, laboratorium

## 1. Fat controller

Kontroler powinien odebrać żądanie, wywołać usługę i zwrócić odpowiedź HTTP. Pozostałe obowiązki rozdzielam w następujący sposób.

| Obowiązek | Miejsce |
| --- | --- |
| Format danych wejściowych | DTO i obsługa żądania |
| Walidacja biznesowa | TaskService |
| Zapis w bazie | AppDbContext wywoływany przez usługę |
| Wysyłka e-mail | INotificationService i jego implementacja |
| Obliczenie priorytetu | ITaskPriorityStrategy |
| Generowanie raportu | IReportService |
| Status i treść HTTP | Endpoint albo kontroler |

Usługa zadania koordynuje konkretną operację. Nie musi sama znać sposobu wysłania maila ani generowania raportu. Powiadomienia i raporty są tu propozycją podziału z treści ćwiczenia, a nie gotowymi funkcjami TaskFlow.

## 2. Lifetime

| Komponent | Lifetime | Uzasadnienie |
| --- | --- | --- |
| TaskService | Scoped | Korzysta z kontekstu w zakresie jednego żądania |
| AppDbContext | Scoped | Jedna jednostka pracy, tracking i zapis w ramach żądania |
| Generator identyfikatorów bez stanu | Transient | Jest lekki i może być tworzony przy każdym pobraniu |
| Globalny cache konfiguracji | Singleton | Ma współdzielić dane przez cały czas działania aplikacji |

Generator bez stanu mógłby też działać jako Singleton, jeżeli jest bezpieczny przy równoległych wywołaniach. Dla cache trzeba zapewnić bezpieczny dostęp z wielu wątków. Singleton nie powinien przechowywać zależności Scoped, takiej jak `AppDbContext`.

## 3. SOLID i TaskManager

`TaskManager` zapisujący zadania, wysyłający e-maile, generujący PDF, eksportujący CSV i ustalający priorytety narusza SRP. Ma kilka niezależnych powodów do zmiany.

Rozdzielam go na usługę zadań, usługę powiadomień, generator raportów PDF, eksporter CSV i strategię priorytetu. Logi zapisuję przez `ILogger<T>`, bez tworzenia własnego systemu logowania w `TaskManager`. Samo użycie loggera nie jest automatycznie naruszeniem SRP. Problemem byłoby także zarządzanie plikami i konfiguracją całego logowania w tej klasie.

W TaskFlow przykład SRP to oddzielenie `TaskEndpoints`, `TaskService` i `DueDatePriorityStrategy`. Przykład DIP to zależność endpointów od `ITaskService`, a usługi od `ITaskPriorityStrategy`.

## 4. Trzy strategie priorytetu

Przygotowałem osobny, uruchamialny przykład `StrategyDemo`. To ćwiczenie korzysta z własnego `PriorityData`, które zawiera termin, informację o ważnym kliencie i typ zadania. Model bazy TaskFlow nie ma jeszcze klienta ani typu zadania, dlatego te dane są wyraźnie oddzielone od encji aplikacji.

Wspólny kontrakt przykładu jest następujący.

```csharp
public interface ITaskPriorityStrategy
{
    TaskPriority Calculate(PriorityData task, DateTime utcNow);
}
```

| Strategia | Przyjęta reguła |
| --- | --- |
| DueDatePriorityStrategy | Do jednego dnia High, do trzech dni Normal, później lub bez terminu Low |
| ClientPriorityStrategy | Ważny klient High, pozostały Normal |
| TaskTypePriorityStrategy | Bug High, Feature Normal, inny typ Low |

Są to własne reguły przykładu, bo polecenie nie podaje konkretnych progów. Każda klasa implementuje ten sam interfejs. Zmiana strategii nie zmienia kodu, który ją wywołuje.

Uruchomienie z katalogu repozytorium.

```bash
dotnet run --project laboratoria/04-uslugi-i-di/StrategyDemo -c Release
```

Dla zadania z terminem za dwa dni, ważnym klientem i typem `Bug` otrzymano wynik poniżej.

```text
DueDatePriorityStrategy - Normal
ClientPriorityStrategy - High
TaskTypePriorityStrategy - High
```

W samej aplikacji działa strategia według terminu. Dodatkowo zwraca Low dla zakończonych zadań. Pełny kod trzech strategii ćwiczenia jest w repozytorium pod adresem https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/tree/feature/service-layer-di/laboratoria/04-uslugi-i-di/StrategyDemo.

## 5. Repository

| Przypadek | Decyzja | Uzasadnienie |
| --- | --- | --- |
| Proste FindAsync(id) | Nie dodaję osobnego Repository | Samo opakowanie jednej metody nie daje obecnie korzyści |
| Złożone zapytanie raportowe | Może być osobna usługa zapytań lub repozytorium | Warto ukryć szczegóły i wykorzystać to samo zapytanie w wielu miejscach |
| Opóźnione zadania z zestawem filtrów | Warto rozważyć metodę GetOverdueTasksAsync | Jedno miejsce definiuje filtry i znaczenie opóźnienia |
| Zwykłe Add() | Nie dodaję osobnej warstwy | EF Core już udostępnia tę operację |

Decyzja zależy od powtarzalności i złożoności zapytań, a nie od samej nazwy wzorca. W bieżącym TaskFlow pozostawiono bezpośrednie użycie `AppDbContext` w usłudze. To uproszczenie ogranicza liczbę klas i ułatwia sprawdzenie kodu.
