# Temat 10 - ćwiczenia utrwalające

Kacper Nowakowski
Repozytorium: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper
Pull request: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/11

## 1. Code smells w przykładowym TaskManager

W poleceniu podano listę odpowiedzialności, bez pełnego kodu klasy. Dlatego część problemów jest potencjalna i wymaga potwierdzenia w implementacji.

| Problem | Fragment odpowiedzialności | Ryzyko | Propozycja |
| --- | --- | --- | --- |
| God Object / Large Class | CRUD, e-mail, PDF, CSV, kalendarz i priorytet w jednym miejscu | Wiele powodów do zmiany i trudne testy | Podział na usługi o określonym celu |
| Long Method | Tworzenie zadania połączone z raportem i powiadomieniem | Trudna kolejność operacji i obsługa błędów | Osobne nazwane kroki i usługi |
| High Coupling | Baza, poczta, pliki i API kalendarza | Test jednej operacji wymaga wielu zależności | Zależności przez małe interfejsy |
| Low Cohesion | Generowanie PDF obok aktualizacji zadania | Klasa zawiera luźno powiązane działania | Osobna usługa raportowania |
| Potencjalna duplikacja | Walidacja przy tworzeniu i edycji | Rozbieżne reguły | Jeden walidator wspólnych danych |
| Zbyt ogólna nazwa | TaskManager | Nazwa nie ujawnia zakresu pracy | TaskService, TaskReportService, TaskNotificationService |

## 2. Podział długiej metody tworzenia

TaskService powinien koordynować przypadek użycia:

1. ValidateRequest sprawdza dane wejściowe.
2. GetProjectAsync pobiera projekt i sprawdza, czy jest aktywny.
3. CheckDeadlineAsync analizuje termin, korzystając z osobnej integracji kalendarza.
4. CalculatePriority wywołuje strategię priorytetu.
5. CreateEntity buduje zadanie.
6. SaveChangesAsync zapisuje zmiany.
7. NotifyTaskCreatedAsync zleca powiadomienie po poprawnym zapisie.
8. LogTaskCreated zapisuje bezpieczne informacje diagnostyczne.

Małe kroki dotyczące tylko tego przypadku mogą pozostać metodami prywatnymi. Walidator, klient kalendarza, algorytm priorytetu i powiadomienia mają osobne powody do zmiany, więc pasują do osobnych klas. Nie tworzę osobnej usługi tylko po to, aby opakować pojedyncze SaveChangesAsync.

W rzeczywistym TaskFlow tworzenie nie wysyła e-maila i nie generuje raportu. Kalendarz jest opcjonalnym odczytem terminu. Nie dodawałem tych funkcji do aplikacji w ramach tego ćwiczenia.

## 3. Extract Method dla przeterminowania

Przykład poniżej dotyczy modelu z polecenia, który ma zapisywalny Priority. Przekazuję bieżący czas jako argument, aby nie ukrywać zależności od zegara.

```csharp
private void RaisePriorityIfOverdue(TaskWithPriority task, DateTime utcNow)
{
    if (task.DueDate < utcNow)
    {
        task.Priority = TaskPriority.High;
        _logger.LogWarning("Task {TaskId} is overdue", task.Id);
    }
}
```

TaskWithPriority oznacza tutaj przykładową klasę z polami Id, DueDate i Priority z ćwiczenia. Nazwa wywołania ujawnia intencję. Metoda realizuje jedną regułę, ale łączy zmianę priorytetu z efektem ubocznym logowania. Jeżeli reguła się rozrośnie, obliczenie można wydzielić do czystej strategii, a log zapisać w wywołującej usłudze.

W działającym TaskFlow encja nie przechowuje Priority. Priorytet jest obliczany do odpowiedzi przez DueDatePriorityStrategy. Nie dodawałem kolumny ani takiej przykładowej klasy do aplikacji.

## 4. Extract Class

| Klasa | Odpowiedzialność |
| --- | --- |
| TaskRequestValidator | Walidacja tytułu, opisu i ProjectId |
| DueDatePriorityStrategy | Wyliczenie priorytetu na podstawie statusu i terminu |
| ExternalCalendarClient | Komunikacja HTTP i kontrola odpowiedzi kalendarza |
| TaskNotificationService | Wysłanie powiadomienia o zdarzeniu |
| TaskReportService | Przygotowanie danych raportu i zlecenie eksportu |

Pierwsze trzy są częścią TaskFlow. Powiadomienia i raporty są propozycją podziału hipotetycznej rozbudowanej klasy z polecenia.

## 5. Nazewnictwo

Bez kontekstu nazwy są propozycjami, a nie automatycznym zamiennikiem każdego wystąpienia.

| Stara nazwa | Przykładowa nowa nazwa |
| --- | --- |
| x | task |
| tmp | normalizedTitle |
| DoStuff() | ReopenTaskAsync() |
| Manager | TaskNotificationService |
| ProcessData() | CalculateTaskPriority() |
| Check() | ValidateTaskDetails() |
| Obj | project |
| Helper | TaskRequestValidator |

W swoim kodzie zmieniłem m.in. Failure na CreateFailureException oraz status na upstreamStatus. Pierwsza zmiana określa wynik metody, druga wskazuje pochodzenie statusu.

## 6. Magic numbers

Pierwsza możliwość to nazwana stała CriticalPriorityThreshold = 7. Warunek priority > CriticalPriorityThreshold wyjaśnia znaczenie granicy i zachowuje dotychczasowe zachowanie.

Druga to konfiguracja PriorityOptions.CriticalThreshold. Umożliwia zmianę bez przebudowy aplikacji, ale wymaga sprawdzenia zakresu i obsługi konfiguracji.

Trzecia możliwość to enum, jeżeli domena rzeczywiście operuje poziomami Low, Normal, High. Wtedy można sprawdzać konkretną wartość. Nie zamieniam skali liczbowej na enum bez ustalenia znaczenia poziomów.

W swoim projekcie nazwałem istniejące okna 1 i 3 dni. Nie zmieniałem ich wartości ani warunków granicznych.

## 7. Duplikacja walidacji

Powtarzające się sprawdzenie tytułu przenoszę do jednej metody walidatora. CreateAsync i UpdateAsync wywołują ten sam kod. W TaskFlow jest to TaskRequestValidator.ValidateDetails.

Nie każdą podobną instrukcję trzeba usuwać. Dwa warunki mogą wyglądać tak samo, ale reprezentować inne reguły. Wspólna abstrakcja z wieloma przełącznikami może być trudniejsza od kilku jasnych instrukcji. Walidacja po stronie HTTP i walidacja usługi mogą też chronić różne granice.

## 8. Coupling i cohesion

| Obszar | Klasa A - duży TaskService | Klasa B - TaskPriorityCalculator |
| --- | --- | --- |
| Coupling | Wiele zależności do infrastruktury i innych funkcji | Jedna zależność do IPriorityRule |
| Cohesion | Niska, jeśli zadania obejmują pocztę, raporty i pliki | Wysoka, jeśli całość dotyczy obliczenia priorytetu |
| Testowalność | Trzeba przygotować wiele zależności | Można kontrolować regułę i dane wejściowe |
| Odpowiedzialność | Kilka niezależnych powodów do zmiany | Jeden główny powód do zmiany |

Sama liczba zależności nie wystarcza do oceny. Sprawdzam także, co klasa robi i czy te działania należą do jednego przypadku użycia.

## 9. Nullable warning

Jeśli brak zadania jest dozwolonym wynikiem odczytu, metoda może zwrócić string?.

```csharp
public async Task<string?> GetTitleAsync(int id, CancellationToken cancellationToken)
{
    var task = await _context.Tasks.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
    if (task is null)
        return null;
    return task.Title;
}
```

Wywołujący sprawdza null i w API zwraca 404. Inną poprawną decyzją może być jawny wyjątek domenowy, jeżeli kontrakt wymaga rekordu.

return task!.Title tylko wyłącza komunikat kompilatora. Nie zmienia wartości task. Przy braku rekordu nadal możliwy jest NullReferenceException.

## 10. Decyzje o ostrzeżeniach

| Ostrzeżenie | Decyzja |
| --- | --- |
| Możliwy null reference | Sprawdzić przepływ i naprawić walidacją lub jawnym wynikiem dla braku danych |
| Nieużywana zmienna | Usunąć, po sprawdzeniu czy inicjalizacja ma istotny efekt uboczny |
| Nieużywana metoda prywatna | Sprawdzić odwołania, refleksję i generator, potem usunąć zbędny kod |
| Nieosiągalny kod | Przeanalizować przyczynę, usunąć martwy fragment albo poprawić warunek |
| Naming violation | Zwykle poprawić; w nazwach testów uzasadniony może być ograniczony wyjątek |
| Niepotrzebne async | Sprawdzić semantykę wyjątków i using, potem uprościć, jeśli jest równoważne |
| Nieużywany parametr | Usunąć w prywatnej metodzie; w wymaganym kontrakcie interfejsu może być potrzebny |

Suppression wymaga konkretnej reguły, miejsca i uzasadnienia. Nie wyłączam wszystkich ostrzeżeń projektu.

## 11. Dead code

Zakomentowaną starą implementację usuwam po sprawdzeniu, że nie jest używana. Poprzednią wersję można znaleźć w historii Git, np. w konkretnym commicie albo przez git log i git show.

Git przechowuje różnice, autorstwo i kontekst zmiany. Duży komentarz ze starą funkcją utrudnia czytanie aktualnego kodu i nie daje takiej historii.

## 12. Analiza statyczna a testy

| Problem | Najbardziej przydatna kontrola |
| --- | --- |
| Null reference | Oba: analiza przepływu nullable i test brakującego rekordu |
| Nieużywana zmienna | Analiza statyczna |
| Błędna reguła Done -> Todo | Testy reguły biznesowej |
| Niepoprawny status HTTP | Test API |
| Martwy kod | Analiza statyczna i przegląd |
| Brakujący przypadek biznesowy | Analiza wymagań i testy tego przypadku |
| Naming | Analiza statyczna i przegląd znaczenia nazwy |
| Błędny warunek biznesowy | Testy przypadków pozytywnych, negatywnych i granic |

Analyzer nie zna całej treści zadania i ustaleń domenowych. Test również wykryje tylko scenariusz, który ktoś przygotował.

## 13. Regresja po refaktoryzacji

Przy wyniku 23/25 praca nie jest zakończona. Odczytuję niepowodzenia, porównuję je ze zmianą i odtwarzam przypadki. Poprawiam przyczynę i ponawiam cały zestaw.

Nie zawsze oznacza to błąd nowej logiki. Test mógł zależeć od prywatnej struktury klasy albo być niestabilny. Zmiana testu wymaga jednak uzasadnienia na podstawie kontraktu. Nie usuwam poprawnej asercji tylko dlatego, że zaczęła się wywracać.

## 14. Code review

Sprawdzam nazwy, długość metod, duplikację, podział odpowiedzialności, testy, warnings, nullable, zachowanie biznesowe, sekrety i historię commitów.

Przykładowe komentarze do ćwiczenia:

- Must fix: Mapowanie używa Name.Trim() bez sprawdzenia Name. Dostawca może zwrócić null. Dodaj walidację i test błędnej odpowiedzi.
- Suggestion: Nazwij zmienną status jako upstreamStatus, żeby wskazać, że pochodzi z kalendarza.
- Question: Czy nowa metoda zachowuje rozróżnienie anulowania przez klienta i timeoutu zależności?

To przykłady komentarzy, a nie zarzuty do końcowego kodu. W projekcie indywidualnym wykonałem przegląd własnego PR. Nie przypisuję go drugiej osobie.

## 15. Przed i po

| Element | Przed | Po | Korzyść |
| --- | --- | --- | --- |
| Ciało GetHolidaysAsync | 57 linii | 38 linii | Osobne nazwane kroki |
| Walidacja | Szczegóły w TaskService | TaskRequestValidator | Lepsze SRP |
| Limity | Liczby w walidacji i EF | TaskLimits | Wspólne definicje |
| Nazwa metody | Failure | CreateFailureException | Czytelny wynik |
| Recommended | 52 warnings w pierwszej próbie | 0 z dwoma opisanymi wyjątkami | Stała kontrola w repo |
| Rozszerzony zestaw testów | 71/71 przed zmianą aplikacji | 71/71 po | Ochrona przed regresją |

Pełna karta z decyzjami i sposobem pomiaru jest w PODSUMOWANIE.md w repozytorium. Krótsza metoda nie oznacza usunięcia sprawdzeń.

## 16. SOLID

1. CRUD, e-mail i raport w jednej klasie: ryzyko naruszenia SRP.
2. Duży switch zmieniany przy każdym nowym priorytecie: ryzyko naruszenia OCP. Może pomóc strategia.
3. Interfejs z 15 metodami, z których implementacja używa 3: ISP.
4. Bezpośrednie new ExternalCalendarClient w TaskService: DIP, ponieważ usługa zna konkretną integrację.
5. Implementacja nie spełnia zachowania oczekiwanego od interfejsu: LSP.

## 17. Uzasadniony wyjątek analyzera

Reguła: CA1707. Ostrzeżenie dotyczy podkreśleń w nazwach metod testowych.

Analiza: nazwa GetHolidays_InvalidPayload_RejectsResponse opisuje operację, przypadek i oczekiwanie. Testy są czytelniejsze przy tej uzgodnionej konwencji. Nie jest to publiczne API aplikacji.

Decyzja: severity=none tylko dla TaskFlow.Tests/**/*.cs w .editorconfig. Reguła pozostaje aktywna dla pozostałego kodu. To świadomy, ograniczony wyjątek. Drugą decyzję, CA1861 dla migracji EF, opisano w raporcie.

## 18. Minimalny quality gate

Merge blokuje nieudany build, nieudany test, nowe nieprzeanalizowane ostrzeżenie, sekret, regresja reguły biznesowej albo niewyjaśniona zmiana kontraktu. Wymagam też przeglądu zmian i aktualnego raportu.

Lokalne polecenia to build --warnaserror, dotnet test i dotnet format whitespace --verify-no-changes. Dwa wyjątki reguł mają konkretny zakres. Nie dodawałem zdalnego pipeline ani ochrony branch, to zakres następnego tematu. Jest to obecnie sprawdzana lokalnie zasada scalania, a nie deklaracja wymuszenia przez GitHub.

## 19. Dług techniczny

| Sytuacja | Koszt i ryzyko | Kiedy wrócić |
| --- | --- | --- |
| Tymczasowy duży if | Droższe zmiany i trudniejsze pokrycie ścieżek | Przed kolejną rozbudową tej reguły |
| Brak testu mało istotnej funkcji | Ryzyko pominiętej regresji; decyzja zależy od skutków | Przed zmianą funkcji albo gdy wzrośnie jej znaczenie |
| Stała konfiguracja demo | Ograniczona możliwość uruchomienia gdzie indziej | Przed wdrożeniem poza demo |
| Duplikacja zostawiona przed prezentacją | Ryzyko rozbieżnych zmian | Przy najbliższej zmianie obu fragmentów |
| Wyłączony analyzer | Mniejsza widoczność problemów | Od razu, jeśli wyłączono go bez analizy; inaczej przegląd uzasadnienia |
| Brak refaktoryzacji przed terminem | Trudniejsza przyszła rozbudowa | Zaplanować po terminie i przed większym rozszerzeniem |

To świadomy dług tylko wtedy, gdy decyzja, ryzyko i termin powrotu są znane. Ograniczona konfiguracja przeznaczona wyłącznie do demo może być też wystarczającym rozwiązaniem.

## 20. Mini-audyt mojego TaskFlow

- Trzy code smells przed zmianą: kilka odpowiedzialności TaskService, rozbudowana metoda klienta kalendarza i powtórzone limity.
- Dwa problemy nazw: Failure i ogólne status w kliencie kalendarza. Zmieniłem je na CreateFailureException i upstreamStatus.
- Duplikacja: długości 120 i 1000 w walidacji i konfiguracji EF. Teraz wspólne TaskLimits.
- SOLID: SRP w TaskService poprawione przez TaskRequestValidator.
- Rzeczywisty warning: CA1725 dla nazwy context. Poprawiony na httpContext.
- Nullable warning: w aplikacji było 0. Osobny przykład dydaktyczny return title.Trim() dla string? dał CS8602. Jawne sprawdzenie null usunęło warning. Ten przykład sprawdziłem poza projektem aplikacji.
- Ryzyko ukryte operatorem !: result.Task! w POST. Teraz sprawdzenie null przed użyciem Id.
- Extract Method: kontrola HTTP i mapowanie świąt w ExternalCalendarClient.
- Extract Class: TaskRequestValidator.
- Element pozostawiony: mała metoda ToResponse i proste zapytania EF. Obecne rozwiązanie nie potrzebuje kolejnej warstwy Repository.

Wynik końcowy to 71/71 testów oraz build Recommended bez ostrzeżeń, z dwoma ograniczonymi wyjątkami reguł. Sprawdznie objęło też zgodność modelu i formatowanie.
