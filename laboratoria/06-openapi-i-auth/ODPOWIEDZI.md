# Temat 6 - ćwiczenia utrwalające

Kacper Nowakowski
Programowanie zaawansowane, laboratorium

## 1. Authentication czy Authorization

| Sytuacja | Rodzaj problemu | Powód |
| --- | --- | --- |
| Złe hasło | Authentication | Nie potwierdziłem tożsamości |
| Token wygasł | Authentication | Token nie jest już ważnym potwierdzeniem tożsamości |
| Brak roli Admin | Authorization | Użytkownik jest rozpoznany, ale nie ma wymaganej roli |
| Token nie został przesłany | Authentication | Żądanie nie dostarczyło potwierdzenia tożsamości |
| Manager wykonuje operację tylko dla Admin | Authorization | Rola Manager nie spełnia wymagań operacji |

Uwierzytelnianie ustala, kim jest użytkownik. Autoryzacja sprawdza, czy może wykonać konkretną operację. Poprawne zalogowanie nie daje automatycznie wszystkich uprawnień.

## 2. 401 czy 403

| Sytuacja na chronionym endpoincie | Status |
| --- | --- |
| Brak tokenu | 401 Unauthorized |
| Nieprawidłowy token | 401 Unauthorized |
| Poprawny token bez wymaganej roli | 403 Forbidden |
| Poprawny token bez wymaganego claim | 403 Forbidden |

401 oznacza brak poprawnego uwierzytelnienia. 403 oznacza odmowę mimo rozpoznanej tożsamości. W TaskFlow potwierdziłem oba przypadki.

## 3. Role

Proponowany podział dla rozwijanego TaskFlow wygląda następująco.

| Rola | Przykładowe operacje |
| --- | --- |
| User | Odczyt, tworzenie i praca nad przydzielonymi zadaniami |
| Manager | Organizacja projektów zespołu, przydzielanie zadań i ich usuwanie |
| Admin | Administracja użytkownikami, rolami i konfiguracją |

W obecnym etapie aplikacji działa wspólny zbiór zadań. Profil User może czytać i tworzyć zadania. Edycję określa claim, a usuwanie rola Manager lub Admin. Zarządzanie kontami, przydziałem i własnością zadań w tabeli to propozycja rozwoju, a nie gotowe funkcje tego etapu.

## 4. CanManageProjects

Proponuję warunki, które muszą być spełnione razem.

1. Użytkownik jest uwierzytelniony.
2. Ma rolę Manager albo Admin.
3. Ma claim permission o wartości projects.manage.

```csharp
options.AddPolicy("CanManageProjects", policy => policy
    .RequireAuthenticatedUser()
    .RequireRole("Manager", "Admin")
    .RequireClaim("permission", "projects.manage"));
```

Rola określa ogólną funkcję użytkownika, a claim potwierdza konkretny zakres. Taka polityka może chronić operacje zmiany projektu zespołu. Przy obsłudze wielu zespołów potrzebne byłoby też sprawdzenie, czy użytkownik ma dostęp do danego projektu.

W działającym API zadań zastosowałem analogiczną politykę CanWriteTasks, wymagającą uwierzytelnienia i `permission=tasks.write`. CanManageProjects powyżej jest odpowiedzią projektową do ćwiczenia.

## 5. Ochrona tokenu

| Błąd | Skutek i poprawa |
| --- | --- |
| Token zapisany w Git | Dostęp mają osoby czytające repozytorium i jego historię. Tokeny trzymać lokalnie i reagować na ujawnienie |
| Token w logu | Osoba z dostępem do logów może go użyć. Nie logować nagłówka Authorization ani tokenów |
| Bardzo długa ważność | Przejęty token długo daje dostęp. Używać krótkiej ważności i właściwego mechanizmu odnowienia |
| Sekret JWT w kodzie | Pozwala wystawiać poprawnie podpisane tokeny. Sekret przenieść do konfiguracji poza Git |
| Każdy użytkownik ma Admin | Brak ograniczenia uprawnień. Nadawać role zgodnie z rzeczywistą potrzebą |

Samo usunięcie ujawnionego sekretu z pliku nie usuwa go z historii Git. Trzeba traktować go jako ujawniony i zmienić odpowiednie dane dostępowe. JWT jest podpisany, ale jego payload nie jest automatycznie zaszyfrowany, więc nie należy umieszczać w nim haseł.

W ćwiczeniu TaskFlow tokeny są ważne 30 minut. Klucz jest w user-secrets, a `.local/tokens.json` jest poza śledzonymi plikami. Takie sprawdzenie ogranicza ryzyko przypadkowego dodania tokenu do oddawanych materiałów.
