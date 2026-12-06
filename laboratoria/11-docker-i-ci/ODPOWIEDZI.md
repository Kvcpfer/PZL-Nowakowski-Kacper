# Temat 11 - ćwiczenia utrwalające

Kacper Nowakowski
Repozytorium: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper
Pull request: https://github.com/Kvcpfer/PZL-Nowakowski-Kacper/pull/12
Branch: `feature/docker-ci`

## 1. Obraz czy kontener?

| Opis | Pojęcie |
| --- | --- |
| Zapisany szablon TaskFlow | Image, czyli obraz |
| Uruchomiona aplikacja TaskFlow | Container, czyli kontener |
| Plik opisujący budowanie | Dockerfile |
| Miejsce przechowywania obrazów | Registry |

## 2. Kolejność Dockerfile

Etap build: wybór obrazu SDK, skopiowanie potrzebnych plików, restore, build i publish.

Etap runtime: wybór obrazu ASP.NET Runtime, skopiowanie wyniku publish, ustawienie uruchomienia aplikacji. Polecenie ENTRYPOINT wykona się przy starcie kontenera.

W TaskFlow SDK ma wersję 10.0.404, runtime 10.0.15, a uruchamiany plik to TaskFlow.Api.dll. Wersje 8.0 i nazwa TaskFlow.dll w materiałach są przykładowym szkieletem.

## 3. Build context i .dockerignore

| Element | Decyzja |
| --- | --- |
| src lub katalog aplikacji | Tak, potrzebne źródła |
| .git | Nie, historia nie jest potrzebna do builda |
| bin i obj | Nie, odtworzymy je w środowisku kontenera |
| Dockerfile | Tak, opisuje build |
| Solution | Gdy budujemy solution; tutaj Docker buduje jeden wskazany projekt API |
| Lokalny plik z hasłem | Nie |
| Plik projektu | Tak, określa framework i pakiety |
| README | Nie jest potrzebny do budowy obrazu aplikacji |

Moja .dockerignore najpierw wyklucza wszystko, a następnie dopuszcza katalog API, Dockerfile, global.json, Directory.Build.props i .editorconfig. Na końcu ponownie wyklucza bin, obj, lokalne bazy, logi, IDE oraz pliki z sekretami z katalogu API. Testy i dokumentacja pozostają w repozytorium, ale nie są wysyłane do build context.

## 4. Sekret w obrazie

1. ENV z rzeczywistym kluczem zapisuje go w konfiguracji obrazu. Obraz i historia Git mogą ujawnić wartość.
2. Usunięcie linii w nowym commicie nie usuwa starego obrazu, warstw, kopii ani historii.
3. Wartość należy dostarczyć w czasie uruchomienia przez odpowiedni magazyn sekretów lub zabezpieczoną konfigurację środowiska. Nie przez Dockerfile ani build argument z trwałym zapisem w obrazie.
4. Ujawniony rzeczywisty sekret należy unieważnić lub obrócić, sprawdzić użycie, usunąć dostępne kopie artefaktu i zbudować poprawiony obraz. Samo ukrycie ostatniej wersji pliku nie wystarcza.

W tym zadaniu obraz nie zawiera klucza JWT. CI nie potrzebuje produkcyjnych sekretów.

## 5. Multi-stage build

Obraz B, z runtime i wynikiem publish, jest zwykle lepszy do uruchamiania. Ma mniej zbędnych plików i narzędzi, więc jest mniejszy i łatwiejszy do przekazania. Ogranicza też liczbę narzędzi dostępnych wewnątrz kontenera. Nie oznacza to automatycznie szybszego wykonywania samego kodu API.

SDK i źródła pozostają w etapie build. Nie są kopiowane do finalnego obrazu TaskFlow.

## 6. Porty

Mapowanie dla adresu z ćwiczenia to -p 127.0.0.1:5000:8080. Pierwszy port należy do komputera, drugi do kontenera. W przeglądarce otwieram http://localhost:5000.

W projekcie używam 127.0.0.1:5184:8080. Ogranicza to publikację do komputera lokalnego. EXPOSE 8080 w Dockerfile opisuje port, ale samo go nie publikuje.

## 7. Localhost

Localhost w kontenerze TaskFlow oznacza ten sam kontener. Nie wskazuje drugiej usługi ani komputera hosta. Dla bazy działającej jako inna usługa Compose używa się jej nazwy, np. db, i wewnętrznego portu serwera bazy.

TaskFlow korzysta z SQLite, czyli pliku /data/taskflow.db w wolumenie. Nie potrzebuje drugiego serwera bazy. Dla prawdziwego kalendarza trzeba ustawić dostępny adres usługi, np. nazwę jej kontenera. Localhost w kontenerze nie odnosi się do mocka uruchomionego na Macu.

## 8. Kolejność pipeline

Checkout, setup SDK, restore, build, test, analiza jakości i Docker build. Build używa --no-restore, a test --no-build, bo wcześniejsze etapy wykonały te działania.

Najpierw potrzebuję kodu i właściwych narzędzi. Po kompilacji można uruchomić testy. Obraz buduję dopiero po przejściu wymaganych kontroli. U mnie po Docker build dochodzi start kontenera i sprawdzenie API.

## 9. Quality gate

| Sytuacja | Czy blokuje? | Dlaczego |
| --- | --- | --- |
| Błąd build | Tak | Kod nie jest gotowy do uruchomienia |
| Failing unit test | Tak | Nie spełnia sprawdzonej reguły |
| Failing integration test | Tak | Nie działa wymagane połączenie elementów |
| Ostrzeżenie stylistyczne | Zależnie od ustalonej reguły | W moim CI wymagane formatowanie jest blokujące |
| Krytyczny problem analizy | Tak | Wymaga wyjaśnienia przed scaleniem |
| Brak README | Przegląd blokuje oddanie, jeśli brakuje wymaganej instrukcji | Sam workflow nie sprawdza kompletności opisu |
| Nieudany Docker build | Tak | Nie powstaje wymagany obraz |

W projekcie build --warnaserror egzekwuje analizatory z Tematu 10. Dwa opisane wyjątki reguł pozostają. Sprawdzanie whitespace oraz sprawdzenie kontenera również blokuje pozytywny wynik. Nie ustawiałem ochrony gałęzi w ustawieniach GitHub. Wynik workflow to warunek mojego przeglądu przed merge, nie deklaracja wymuszenia przez branch protection.

## 10. Testy działają lokalnie, a zawodzą w CI

Możliwe przyczyny:

- Inna wersja SDK, runtime lub zależności.
- Plik istnieje lokalnie, ale nie został dodany do Git.
- Test używa lokalnej bazy, user-secrets albo działającego serwera.
- Inna strefa czasu, kultura lub system operacyjny.
- Różna wielkość liter w ścieżkach, istotna na Linuxie.
- Testy współdzielą dane i zależą od kolejności albo równoległego wykonania.
- Brak uprawnień do katalogu albo różnica separatorów ścieżek.
- Zależność od prawdziwej sieci lub niestabilnego czasu.

Najpierw odczytuję log kroku Testy i raport TRX. Następnie odtwarzam wskazany przypadek dla tego samego commitu i SDK. Nie wyłączam testu bez wyjaśnienia.

## 11. Sekrety CI

| Praktyka | Ocena |
| --- | --- |
| Hasło wpisane w YAML | Niepoprawna |
| Sekret w magazynie platformy CI | Poprawny kierunek, z ograniczeniem dostępu i użycia |
| Token wydrukowany w logu | Niepoprawna |
| Token z minimalnymi uprawnieniami | Poprawna |
| Token administratora tylko do builda | Nadmiarowe uprawnienia |

Workflow TaskFlow ma contents: read, a checkout nie zachowuje poświadczeń w konfiguracji Git. Nie korzysta z user-secrets ani produkcyjnego JWT. Obraz jest budowany lokalnie na runnerze, bez logowania do registry i publikacji.

## 12. CI, Delivery i Deployment

| Scenariusz | Pojęcie |
| --- | --- |
| A: każdy PR ma automatyczny build i test | Continuous Integration |
| B: po kontroli jest artefakt, wdrożenie wymaga decyzji | Continuous Delivery |
| C: po kontroli automatyczne wdrożenie | Continuous Deployment |

Mój workflow realizuje CI i zapisuje raport testów. Buduje oraz sprawdza obraz na runnerze. Nie publikuje obrazu do registry i nie wdraża usługi na zewnętrzny serwer.

## 13. Fail fast

Podana kolejność jest niekorzystna. Najpierw wykonuję build trwający minutę. Potem krótsze testy jednostkowe, jeśli wydzielono je z reszty, następnie wymagane testy integracyjne, a na końcu budowę obrazu. Błąd kompilacji powinien zatrzymać proces przed długimi etapami.

W TaskFlow wszystkie 71 testów trwają kilka sekund, więc nie potrzebowałem osobnych jobów dla ich grup.

## 14. Artefakty

Skompilowana aplikacja, raport testów, obraz i zapisany log mogą być artefaktami. Muszą zostać świadomie zachowane poza krótkotrwałym katalogiem runnera. Obraz może być przekazany przez registry lub archiwum.

Sam source code checkout to zwykle wejście procesu i kopia robocza. Można go zapakować, jeśli istnieje konkretny cel, ale nie jest wynikiem kompilacji.

U mnie zapisywany artefakt wyniki-testow zawiera TRX i jest przechowywany 7 dni. Obraz istnieje na runnerze podczas joba. Nie deklaruję, że został zachowany w registry.

## 15. Mini-audyt mojego pipeline

- Uruchamia go push do dowolnej gałęzi, również main po scaleniu.
- SDK jest wskazane w global.json: 10.0.404 z dopuszczeniem nowszego patcha tej samej wersji feature band. Setup korzysta z tego pliku.
- Restore jest osobnym krokiem, przed buildem.
- Build, wymagane testy, formatowanie, Docker build lub sprawdzenie kontenera mogą zatrzymać sukces.
- Uruchamiane są wszystkie grupy testów: Unit, Service i Api.
- Obraz jest budowany, uruchamiany i sprawdzany przez endpointy.
- Nie potrzeba produkcyjnych sekretów ani rzeczywistej bazy użytkownika.
- Uprawnienia repozytorium to contents: read. Poświadczenia checkout nie są utrwalane.
- Raport TRX jest wysyłany jako artefakt również po nieudanym teście.
- Dalsze rozszerzenia mogłyby objąć zatwierdzoną publikację obrazu i ochronę gałęzi. Nie są częścią tego oddania.

Sprawdzenie quality gate obejmuje rzeczywisty failed run po celowym błędzie jednej asercji oraz poprawny run po jej przywróceniu. Wyniki i linki są w WYNIK.md.
