# Zadanie - Temat 10

Kacper Nowakowski
Data sprawdzenia: 2 grudnia 2026

Repozytorium: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper
Pull request: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/11
Branch: `feature/code-quality-refactoring`

## Cel i baseline

Poprawiłem strukturę istniejącego TaskFlow. Reguła Done, jawne ponowne otwarcie, uprawnienia, statusy HTTP i kontrakt kalendarza pozostały zachowane. Nie dodawałem funkcji biznesowych ani nowej migracji.

Przed refaktoryzacją czysta kompilacja Release przy dotychczasowej konfiguracji miała 0 błędów i ostrzeżeń. Wszystkie dotychczasowe 48 testów przeszło. Dodatkowy build w trybie Recommended ujawnił 52 ostrzeżenia. Nullable warnings było 0.

Następnie dodałem 23 przypadki dla wybranych obszarów. Przed zmianą kodu aplikacji rozszerzony zestaw przeszedł 71/71. Testy obejmują odpowiedzi kalendarza, wartości null w odpowiedzi zewnętrznej, statusy dostawcy, granice długości nazwy święta i opisu zadania. Zostały zapisane w osobnym pierwszym commicie.

## Zidentyfikowane problemy

| Problem i miejsce | Ryzyko | Wykonana poprawa |
| --- | --- | --- |
| TaskService łączy zapis i odczyt danych ze szczegółami walidacji tekstów | Zmiana reguł wejścia wymaga edycji usługi bazodanowej | Extract Class: TaskRequestValidator |
| Limity 120 i 1000 są powtórzone w ValidateDetails oraz AppDbContext | Inny limit walidacji i inny model EF po przyszłej zmianie | Wspólne TaskLimits, używane w obu miejscach |
| GetHolidaysAsync sprawdza HTTP, mapuje i waliduje rekordy oraz obsługuje wyjątki | Trudniej prześledzić jeden krok i warunki odrzucenia danych | Extract Method: EnsureSuccessfulStatus i MapHolidays |
| Nazwa Failure nie mówi, że metoda tworzy wyjątek | Niejasny wynik wywołania przy czytaniu catch | Rename na CreateFailureException |
| Zmienne start, status i data są ogólne | Trudniej odróżnić czas pomiaru, status dostawcy i DTO | startedAt, upstreamStatus i responseItems |
| Liczby 1 i 3 w strategii priorytetu nie mają nazw reguł | Zmiana okna priorytetu wymaga interpretowania warunków | HighPriorityWindowDays i NormalPriorityWindowDays |
| Zwykłe wywołania LogInformation/Warning/Error zgłaszają CA1848 i CA1873 | Zbędne alokacje i ocena argumentów logowania | Metody generowane przez LoggerMessage |
| Parametr context w implementacji IExceptionHandler ma inną nazwę niż w interfejsie | Niespójność nazewnictwa, CA1725 | Nazwa httpContext |
| POST korzysta z result.Task! | Założenie o obecności zadania jest ukryte przed kompilatorem | Jawne sprawdzenie null i bezpieczna obsługa przez istniejący handler 500 |

Każda z tych zmian ma ograniczony zakres. Nie rozbijałem CRUD na wiele małych usług i nie dodawałem Repository do prostych zapytań EF.

## Porównanie przed i po

| Obszar | Przed | Po | Korzyść |
| --- | --- | --- | --- |
| Odpowiedzialność TaskService | Koordynacja, zapis, mapowanie i reguły walidacji tekstów | Koordynacja, zapis i mapowanie, walidacja w TaskRequestValidator | Osobny powód zmiany walidatora, SRP |
| Ciało GetHolidaysAsync | 57 linii od otwierającego do zamykającego nawiasu | 38 linii mierzone tak samo | Nazwane kroki kontroli HTTP i danych |
| Limity tytułu i opisu | Te same wartości w walidatorze i konfiguracji EF | Jedna definicja każdego limitu | Mniej ryzyka rozbieżności |
| Progi priorytetu | AddDays(1), AddDays(3) | Nazwane stałe przy tych samych wartościach | Wiadomo, co zmienia liczba |
| Nazwy w kliencie | Failure, start, status, data | CreateFailureException, startedAt, upstreamStatus, responseItems | Intencja bez dodatkowych komentarzy |
| Analiza statyczna | Domyślny build: 0 warnings; próbny Recommended: 52 | Recommended zapisany w repo, 0 warnings z opisanymi wyjątkami | Powtarzalna kontrola |
| Nullable warnings | 0 | 0 | Jawne sprawdzenie zamiast operatora ! w POST |
| Testy | 48 istniejących, następnie 71 przed zmianą aplikacji | 71 po refaktoryzacji i po poprawkach analizatorów | Ten sam rozszerzony zestaw przechodzi przed i po |

Liczba linii dotyczy tylko ciała wskazanej metody, wraz z pustymi liniami i nawiasami. Kod kontroli nie zniknął. Został przeniesiony do metod opisujących osobne kroki.

## Duplikacja i nazewnictwo

CreateAsync i UpdateAsync nadal wywołują tę samą walidację, więc reguła tytułu, opisu i ProjectId ma jedno miejsce. Limity z walidacji i modelu EF także korzystają ze wspólnych definicji. Wygenerowane migracje zachowują historyczne wartości modelu.

Pozostawiłem podobne sprawdzanie projektu w CreateAsync i UpdateAsync. Są tam różne komunikaty, a kolejność sprawdzeń ma znaczenie. Nie wprowadzałem ogólnego mechanizmu z parametrami tylko po to, żeby usunąć kilka prostych instrukcji.

ToResponse pozostaje małą prywatną metodą usługi. Strategia priorytetu była już osobną klasą i zależnością przez interfejs. Oba rozwiązania są wystarczająco proste.

## Analiza ostrzeżeń

Użyłem analizatorów dostarczonych z SDK .NET 10. Konfiguracja w Directory.Build.props ustawia EnableNETAnalyzers=true, AnalysisLevel=10.0 i AnalysisMode=Recommended. Nie dodawałem kolejnego pakietu analizatorów.

| Reguła | Liczba w pierwszym próbnym Recommended | Decyzja |
| --- | --- | --- |
| CA1848 | 11 | Naprawiono: LoggerMessage zamiast ogólnych metod rozszerzających logowanie |
| CA1873 | 6 | Po zmianie logowania i sprawdzeniu generatora warningi ustąpiły |
| CA1725 | 1 | Naprawiono nazwę parametru implementacji interfejsu |
| CA1707 | 31 | Wyjątek tylko dla TaskFlow.Tests/**/*.cs. Podkreślenia rozdzielają operację, przypadek i wynik testu |
| CA1861 | 3 | Wyjątek tylko dla TaskFlow.Api/Data/Migrations/*.cs. To tablice w wygenerowanej migracji wykonywanej raz dla danej bazy |
| Razem | 52 | 18 ostrzeżeń poprawiono w kodzie; 34 pierwotne wystąpienia objęto dwoma ograniczonymi wyjątkami |

Pierwsza analiza dotyczyła dotychczasowych 48 testów. Nowe nazwy testów także korzystają z tej samej konwencji i ograniczonego wyjątku CA1707. Wynik 0 nie oznacza poprawienia wszystkich nazw i tablic. Wyjątki są jawnie zapisane w .editorconfig i dotyczą tylko wskazanych obszarów.

LoggerMessage generuje implementację na podstawie krótkiej deklaracji metody. Klasy logujące są z tego powodu partial. Zostały zachowane wszystkie 11 szablonów, poziomy oraz nazwy pól. Wpisy otrzymały dodatkowo stałe EventId od 1 do 11. Sprawdziłem rzeczywiste logi Information, Warning i Error, pola zmiany statusu, wpisy kalendarza i traceId. Treść zadania oraz prywatny komunikat wyjątku nie trafiły do logów.

## Nullable

W obu projektach Nullable=enable. Build przed i po zmianie zgłosił 0 nullable warnings. Nie było istotnego ostrzeżenia nullable w aplikacji do usunięcia.

Przejrzałem jednak użycie operatora !. W POST zastąpiłem result.Task! sprawdzeniem null. Usługa poprawnie zwraca zadanie przy sukcesie. Jeżeli naruszono by ten kontrakt, istniejący globalny handler zwróci bezpieczne 500. W teście reopen zastosowałem Assert.NotNull przed odczytem Status.

W kliencie kalendarza brak listy, brak elementu lub wymaganych pól jest jawnie odrzucany. Typ List<HolidayApiResponse?>? opisuje rzeczywiste ryzyko niepoprawnego JSON z zewnętrznego źródła. Nie dodawałem ! do mapowania.

Do ćwiczeń zweryfikowałem osobny przykład CS8602 poza aplikacją. Kod return title.Trim() dla string? dawał warning. Po dodaniu sprawdzenia null build miał 0 ostrzeżeń. To przykład dydaktyczny, a nie znalezione ostrzeżenie TaskFlow.

## Sprawdzenie i review

- Czysty build Release z --no-incremental --warnaserror: sukces, 0 błędów i ostrzeżeń.
- Rozszerzony zestaw przed zmianą: 71/71. Po refaktoryzacji: 71/71. Po poprawkach analizatorów: 71/71.
- Formatowanie whitespace: wynik poprawny, bez zmian, z pominięciem wygenerowanych migracji.
- Model EF: brak zmian od ostatniej migracji.
- SHA-256 plików zwykłej bazy: identyczne przed i po kontroli.
- Weryfikacja logów: zachowane poziomy, pola i bezpieczne komunikaty.

Projekt wykonuję indywidualnie. Code review jest przeglądem własnego PR: porównaniem zmian, reguł, wyników testów, nullable i zakresu wyjątków analizatora. Nie jest to akceptacja drugiego autora. W przeglądzie sprawdzam też brak sekretów i niezamierzonych zmian kontraktu.

Pozostaje ograniczenie testów: obejmują wybrane scenariusze i nie dowodzą poprawności każdej możliwej odpowiedzi dostawcy. Nie dodawałem retry, cache ani zmiany integracji. Kolejny temat zacznie się osobno.

Surowe wyniki są w ignorowanym .local/temat-10, a ich zestawienie w WYNIK.md. Nie wymagano zrzutów ekranu. Do oddania przygotowano Markdown. Sprawdznie nie wymaga uruchamiania zwykłej bazy aplikacji.
