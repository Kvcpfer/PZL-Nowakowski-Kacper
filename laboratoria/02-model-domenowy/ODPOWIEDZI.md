# Temat 2 - ćwiczenia utrwalające

Kacper Nowakowski
Programowanie zaawansowane, laboratorium

## 1. Encje w systemie bibliotecznym

Encja ma własną tożsamość i można śledzić jej stan w czasie. Przyjmuję bibliotekę prowadzącą katalog, wypożyczenia i naliczane opłaty.

| Element | Klasyfikacja i uzasadnienie |
| --- | --- |
| Książka | Encja opisująca pozycję katalogową. Ma identyfikator, tytuł i autora. Fizyczny egzemplarz może stanowić osobną encję. |
| Tytuł książki | Właściwość książki. Sam tytuł nie identyfikuje jednoznacznie pozycji. |
| Czytelnik | Encja z identyfikatorem, danymi i historią wypożyczeń. |
| Wypożyczenie | Encja łącząca czytelnika z egzemplarzem i przechowująca daty wypożyczenia oraz zwrotu. |
| Kolor przycisku | Ustawienie wyglądu interfejsu. |
| Bibliotekarz | Encja lub rola użytkownika systemu. W tym modelu jest identyfikowanym pracownikiem obsługującym wypożyczenia. |
| Raport | W przyjętym zakresie jest wynikiem zestawienia danych. Jeśli system przechowuje zamawiane raporty z własnym identyfikatorem i stanem, można wydzielić encję raportu. |
| Hasło | Dane związane z uwierzytelnianiem użytkownika. Samo hasło nie stanowi encji bibliotecznej. |
| Kara | Encja przechowująca naliczoną kwotę, powód, czytelnika i stan rozliczenia. |

Wybrane encje to książka, czytelnik, wypożyczenie, bibliotekarz i kara. Ostateczny podział wynika z zakresu systemu.

## 2. Relacje

| Para | Typ | Uzasadnienie |
| --- | --- | --- |
| Student - Course | N:M | Student uczestniczy w wielu kursach, a kurs ma wielu studentów. Relację może opisywać encja zapisu, np. Enrollment. |
| Order - OrderItem | 1:N | Zamówienie ma wiele pozycji. Każda pozycja należy do jednego zamówienia. |
| User - Profile | 1:1 | Profil opisuje jednego użytkownika. Użytkownik ma jeden profil. |
| Project - Task | 1:N | Projekt grupuje zadania. Zadanie należy do jednego projektu. |
| Task - Comment | 1:N | Zadanie ma wiele komentarzy. Komentarz dotyczy jednego zadania. |

W TaskFlow kolekcje projektu i zadania mogą być puste. Klucze obce znajdują się po stronie zadania i komentarza.

## 3. Nullable

Przyjmuję, że użytkownik loguje się adresem e-mail, a zadanie może zostać utworzone bez opisu i terminu.

| Właściwość | Typ | Uzasadnienie |
| --- | --- | --- |
| User.Email | string | Adres jest wymagany do przyjętego sposobu logowania. |
| User.MiddleName | string? | Użytkownik może nie mieć drugiego imienia. |
| Task.Title | string | Zadanie musi mieć tytuł. |
| Task.Description | string? | Sam tytuł może wystarczyć do utworzenia zadania. |
| Task.CreatedAt | DateTime | Każde zadanie otrzymuje datę utworzenia. |
| Task.DueDate | DateTime? | Termin może zostać określony później. |

Znak `?` oznacza możliwość wartości `null`. `DateTime?` pozwala odróżnić brak terminu od konkretnej daty.

## 4. CreateTaskRequest

W DTO umieszczam cztery pola.

```csharp
public class CreateTaskRequest
{
    public required string Title { get; set; }
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public int ProjectId { get; set; }
}
```

Klient podaje tytuł, opcjonalny opis i termin oraz projekt, do którego należy zadanie. `Id` powstaje podczas zapisu, `CreatedAt` ustala aplikacja, a `Status` otrzymuje początkową wartość `Todo`. Dzięki temu klient przekazuje dane potrzebne do wykonania operacji, a aplikacja kontroluje pola systemowe.

Encja `TaskItem` zawiera również referencję do projektu i kolekcję komentarzy. Te powiązania służą modelowi domenowemu. DTO opisuje wejście pojedynczej operacji.

## 5. Analiza złego modelu

Polecenie mówi o klasie z 25 właściwościami, ale nie udostępnia konkretnej definicji. Do analizy przyjmuję własny przykład zawierający dokładnie 25 właściwości.

```csharp
public class ZlyModel
{
    public int UserId { get; set; }
    public string? UserEmail { get; set; }
    public string? UserName { get; set; }
    public int ProjectId { get; set; }
    public string? ProjectName { get; set; }
    public string? ProjectDescription { get; set; }
    public int TaskId { get; set; }
    public string? TaskTitle { get; set; }
    public string? TaskDescription { get; set; }
    public string? Status { get; set; }
    public DateTime? TaskCreatedAt { get; set; }
    public DateTime? TaskDueDate { get; set; }
    public int CommentId { get; set; }
    public string? CommentContent { get; set; }
    public DateTime? CommentCreatedAt { get; set; }
    public string? ClientIp { get; set; }
    public string? BrowserName { get; set; }
    public string? RequestId { get; set; }
    public string? DatabaseConnectionString { get; set; }
    public string? ApiToken { get; set; }
    public string? ButtonColor { get; set; }
    public int FontSize { get; set; }
    public int WindowWidth { get; set; }
    public string? ReportFilePath { get; set; }
    public DateTime? ReportGeneratedAt { get; set; }
}
```

Wydzielam encje `User`, `Project`, `TaskItem` i `Comment`. Dane użytkownika trafiają do `User`, dane projektu do `Project`, pola zadania do `TaskItem`, a dane komentarza do `Comment`.

Relacje obejmują `Project 1:N TaskItem` i `TaskItem 1:N Comment`. Użytkownik może być powiązany z wieloma projektami przez uczestnictwo. Autor komentarza może wskazywać jednego użytkownika.

`ClientIp`, `BrowserName` i `RequestId` opisują obsługę żądania i diagnostykę. `DatabaseConnectionString` oraz `ApiToken` należą do konfiguracji i mechanizmu przechowywania sekretów. `ButtonColor`, `FontSize` i `WindowWidth` są ustawieniami interfejsu.

`ReportFilePath` i `ReportGeneratedAt` mogą należeć do wyniku eksportu albo osobnego modelu raportu, zależnie od wymagań. W projekcie zadań wymagane są tytuł i data utworzenia, dlatego `TaskTitle` i `TaskCreatedAt` powinny otrzymać typy wymagane. Status powinien korzystać z enumu. Podział porządkuje odpowiedzialności i pozwala opisać właściwe relacje.
