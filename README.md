# SEAI — Space Engineers

Skrypty do **Programmable Block** w Space Engineers 1: automatyczne kopanie, dokowanie radiowe, radar na LCD oraz zarządzanie i wyświetlanie stanu statku.

Główny projekt to **Minerek** — dronka górnicza współpracująca ze statkiem matką przez protokół **PaoloDock**. Gotowy kod do wklejenia znajdziesz zawsze w pliku `Script.cs` wybranego skryptu.

## Dostępne skrypty

| Skrypt | Zastosowanie |
|---|---|
| **[Minerek / CargoBatteryDashboard](CargoBatteryDashboard/Script.cs)** | Automatyczne kopanie, powrót z urobkiem, dokowanie, rozładunek, ładowanie, radar 3D i logi lotu. |
| [StartShipPaoloDock](StartShipPaoloDock/Script.cs) | Obsługa statku matki z radiowym udostępnianiem portów PaoloDock i panelem kontroli doków `[SEAI] DOK`. |
| [WelderPaoloDock](WelderPaoloDock/Script.cs) | Spawarka 1.7.1: odblokowanie zachowuje zadanie, dokładne powody powrotu po części, automatyczna pojemność i wycofanie do 30 m. |
| [WelderPrintStation](WelderPrintStation/Script.cs) | Stacja 1.2.2: niedostępny blok nie zatrzymuje innych dostępnych prac; warstwy, mocowania i lista MAS 2319 bloków w kodzie. |
| [StartShip](StartShip/Script.cs) | Automatyka statku: ustawianie do słońca, energia, gazy, kabina i ekrany. |
| [StartShipSurvivalKit](StartShipSurvivalKit/Script.cs) | Wariant StartShip z dodatkowym wyświetlaniem zapasów na Survival Kit. |
| [SpaceShipDashboard](SpaceShipDashboard/Script.cs) | Ekrany dużego fotela sterowania i Survival Kit: lot, energia, gazy, zapasy oraz opcjonalne ustawianie do słońca. |
| [RoverDashboard](RoverDashboard/Script.cs) | Trzy ekrany pojazdu: prędkość, baterie i moc. |
| [EnergyDashboard](EnergyDashboard/Script.cs) | Panel informacji o energii na ekranie kokpitu. |

## Instalacja

1. Wybierz skrypt z tabeli, otwórz jego `Script.cs` i na GitHub kliknij **Raw**. Skopiuj cały kod.
2. W grze otwórz **Programmable Block → Edit / Edytuj** i zastąp zawartość kodem.
3. Dopasuj ustawienia na początku pliku do swojego statku, a następnie sprawdź i zatwierdź kod.
4. Komendy wpisuj w polu **Argument** i uruchamiaj przez **Run / Uruchom**. Można je również przypisać do paska kokpitu.

W świecie lub na serwerze musi być dostępne wykonywanie skryptów PB. Komendy i wymagania różnią się między skryptami — poniższa instrukcja dotyczy **Minerka**.

## Kilka statków przy jednej matce — matka 1.2

Zatrzymaj spawarki argumentem `stop`. Wklej pełny **[kod matki](StartShipPaoloDock/Script.cs)** do PB matki, a pełny **[kod spawarki](WelderPaoloDock/Script.cs)** do PB **każdej** spawarki. Samo zaktualizowanie matki nie zmienia odbiornika w starym skrypcie drona. Po kompilacji spawarka pozostaje zatrzymana lub podłączona; lot wymaga polecenia. Nie trzeba zmieniać nazw statków ani ręcznie nadawać ID.

**Kanały dokowania:** Minerek używa `DockChannel="PaoloDock"`. Spawarka **1.7** korzysta z natywnego protokołu Pabla `.dron/.port`: ma `DockChannel="PaoloWelder"`, zgodny z `DroneChannel` matki 1.2. Nie ustawiaj wszystkich nazw jednakowo. Matka obsługuje oba protokoły jednocześnie, rozpoznaje rzeczywiste ID konektora i odpowiada do właściwego PB. Nowa kopia blueprintu odrzuca odziedziczoną matkę i port; rekompilacja tej samej spawarki zachowuje powiązanie, ale zatrzymuje automat. Przy przejściu ze starszej spawarki SEAI 1.1 zapis portów jest pomijany; podłącz ją do matki lub wydaj `dock`.

Wersja **1.2** bazuje na nowym kodzie Pabla z 28.12.2026 i przywraca dodatek LCD. Argument **`dock`** prosi o wolny, działający konektor. Zajęty poprzedni port jest zastępowany innym; przy braku dostępnych portów dron czeka i ponawia zgłoszenia. Zachowano nową tabelę Pabla: maksymalnie 12 klientów, rezerwacje spawarek i kolejkę zgód na manewr. Faktycznie podłączony statek nadal zajmuje swój port. Pierwsze ręczne podłączenie pozwala wskazać konkretną matkę, gdy w zasięgu jest ich kilka.

**`DockCheckClearance = false`** wyłącza odmowę portu na podstawie uproszczonego obrysu korytarza, zgłaszaną wcześniej jako „zasłonięty wylot 0 m”. To ustawienie dla konstrukcji, której prześwit sprawdził gracz. Nie wyłącza sprawdzania zajętości, sprawności portu ani zgody matki. `true` przywraca oryginalną kontrolę geometryczną Pabla.

Komendy spawarki: `dock` — powrót, `stop` — sterowanie ręczne, `wylot` — odlot obok bazy, `start` / `kontynuuj` — budowanie również poza portem, `odblokuj` — skanowanie dróg wyjścia i wznowienie przerwanego zadania, `reset` — reset zgłoszonych bloków **stacji budowy**, nie pamięci portów. Po `stop` lub rekompilacji samo `odblokuj` kończy się postojem; do budowy służy `kontynuuj`. Zachowano obsługę pobierania komponentów i ładowania baterii.

**Kanał budowy jest oddzielny:** `Channel = "SpeedyWelder"` obsługuje `.job`/`.weld`. Dwa osobne stanowiska budowy potrzebują różnych `Channel` w dronie i odpowiadających mu skryptach stanowiska, ale mogą korzystać z jednej matki i wspólnego `DockChannel`. Wariant stacji w tym repo przeznaczony jest dla jednej aktywnej spawarki na projekcję; nie rozdziela bloków między dwóch spawaczy. Nowa matka przyjmuje również zgłoszenia `.dron` na `DroneChannel = "PaoloWelder"`, a odpowiedzi dla obu protokołów wysyła unicastem. Spawarka musi obsługiwać odbiór skierowany do własnego PB.

Sprawdzenia offline: kompilacja C# 5 względem bibliotek gry, przypadki jednoczesnych próśb, zajętych portów, wygaśnięcia rezerwacji, kopii blueprintu oraz odbioru osobnych odpowiedzi. Dokowanie fizyczne na serwerze wymaga sprawdzenia w grze.

## Drukowanie MAS_MobileBase v_1_0 — jedna spawarka

**Spawarka 1.7.1:** poprawiono `odblokuj`, które wcześniej zawsze kierowało drona do matki i wyłączało dalszą budowę, niezależnie od ładunku. Teraz po awarii lotu zachowuje poprzednie zadanie: budowa wraca do budowy, powrót do portu pozostaje powrotem. Przy automatycznym uzupełnianiu zachowuje zamiar kontynuowania po załadunku. `start` podczas odblokowywania powrotu również przełącza na budowę po wyhamowaniu. `stop` przerywa; rekompilacja nadal nie uruchamia lotu. Powrót po części opisuje konkretne braki w formacie `mam/potrzeba`, ID bloku i rzeczywiste litry ładunku. Zmiany ID zleceń mają osobne wpisy w dzienniku. Pełny kontener może nadal nie zawierać części potrzebnych do bieżącego bloku — ta wersja nie dobiera innych bloków według zawartości ładunku i nie zmienia tras omijania.

Instalacja 1.7.1: `stop`, pełny **[kod spawarki](WelderPaoloDock/Script.cs)** do **Edit PB drona**, następnie `kontynuuj`. Stacja projektora 1.2.2 i matka nie wymagają podmiany; nie używaj `reset`. Kompilacja C# 5 i 117428 asercji offline przeszły; fizyczny manewr na serwerze pozostaje do sprawdzenia.

Zestaw przygotowany dla [blueprintu 3619923340](https://steamcommunity.com/sharedfiles/filedetails/?id=3619923340): **2319 bloków, jeden duży grid**.

1. Na osobnej stacji budowy: PB, Projector, antena i zasilanie na jednym dużym gridzie. Do **Edit / Edytora kodu PB stacji** wklej cały [WelderPrintStation/Script.cs](WelderPrintStation/Script.cs) **1.2.2**. Lista wszystkich 2319 bloków jest już w kodzie; **Custom Data można zostawić bez zmian**, stara ucięta lista jest pomijana. Wczytaj ten sam statek w projektorze, ustaw połączenie ze stacją i postaw pierwszy blok ręcznie. Poczekaj na `LISTA OK`.
2. Na dronie: cały [WelderPaoloDock/Script.cs](WelderPaoloDock/Script.cs). Wydaj `start` lub `kontynuuj`; działa również poza portem. W porcie pobiera części i odlatuje, a w przestrzeni wznawia pracę według aktualnego zlecenia stacji. Przy tej projekcji uruchamiaj jedną spawarkę. `stop` przerywa, `dock` wraca do portu, `reset` zeruje zgłoszenia o blokach stacji.
3. Kanał budowy stacji i drona to `SpeedyWelder`. Kanał dokowania spawarki to `PaoloWelder`, zgodny z `DroneChannel` matki. Obecnego kodu matki nie trzeba zastępować skryptem stacji.

**Aktualizacja istniejącej budowy:** wydaj `stop` spawarce i wklej stację **1.2.2** do jej dotychczasowego PB. Spawarka **1.7** pozostaje zgodna i nie wymaga kolejnej podmiany. Następnie `start` lub `kontynuuj` na dronie. Nie trzeba używać `reset`, przesuwać projekcji ani zaczynać budowy od początku. Matka i Minerek nie wymagają tej aktualizacji.

**Kolejka 1.2.2:** stacja najpierw próbuje dostępnych bloków najwcześniejszej niedokończonej warstwy. Jeśli żaden nie ma dojścia, szuka kolejnych w porządku warstw, z istniejącym mocowaniem i sprawdzonym korytarzem. Jeden niedostępny blok nie zatrzymuje całej budowy. Odłożone bloki pozostają brakujące; automat ponownie je rozpatruje po kolejnych zadaniach i nie zgłasza `GOTOWE`, dopóki pozostały braki. Zamknięty korytarz nadal wymaga uzyskania dostępu — ta zmiana nie pozwala przelatywać przez konstrukcję. Pole `WARSTWA` wskazuje najwcześniejszą zaległość, a `PRACA W WARSTWIE` bieżące zlecenie. Gdy nie ma żadnego dostępnego zadania, diagnostyka zawiera ID, stan i komórkę bloku. Utrzymano pomijanie istniejącego armora bez lotów kontrolnych. Planowanie nie przechodzi na wolniejszy rytm tylko dlatego, że dron długo czeka w porcie. Wyczerpanie budżetu obliczeń odkłada sprawdzenie, zamiast uznawać drogę za zajętą.

Regresja 1.2.2 odtwarza zatrzymanie starej kolejki na jednym bloku. Sprawdzono późniejsze dostępne zlecenie, zachowanie brakującego bloku, otwarcie korytarza bez resetu, brak fałszywego ukończenia, stałość zadania podczas lotu, limit obliczeń oraz pełny obieg Main → IGC → obecna spawarka. Pełny zestaw testów i kompilacja C# 5 przechodzą offline; fizyczna budowa na serwerze pozostaje do sprawdzenia.

**Ładunek 1.7:** spawarka odczytuje rzeczywiste `MaxVolume` własnego kontenera i ilości posiadanych komponentów. Plan uzupełnia zapasy do około **98% jego pojemności**, z części na bieżący blok i do **512 kolejnych zleceń**. Nie wpisuje się pojemności ani mnożnika serwera. Dla kontenera 33 750 L pułap wynosi 33 075 L; komponenty są niepodzielne, więc faktyczny wynik może być nieco mniejszy. Krótka lista pozostałych prac również może nie wypełnić kontenera. Przy kilku kontenerach do planowania wybierany jest największy własny kontener.

Domyślne `MaxCargoKg=0` usuwa poprzedni limit 10 t komponentów; dodatnia wartość przywraca dodatkowy limit masy. Spawarka czeka na **całą zaplanowaną partię**, zamiast po 12 s odlatywać z częściami tylko na bieżący blok. Braki zleca montowni matki; brak surowców, zasilania lub drożnego przenośnika oznacza oczekiwanie z opisem. PB podaje `Partia: ... blokow / ... L` — jest to plan, ostatni blok może zmieścić się częściowo. Zużycie na sąsiednie bloki i zmiany kolejności zależne od dostępu nadal mogą zmienić liczbę ukończonych bloków na kurs.

**Warstwy 1.2:** stacja porządkuje pracę wzdłuż najdłuższej osi blueprintu, od końca bliższego początkowi budowy. `BuildLayerAxis` i `BuildLayerDirection` pozwalają wybrać oś/kierunek ręcznie. Długi blok ma jeden identyfikator i pełny obrys wszystkich zajętych komórek; nie jest czterema lub pięcioma oddzielnymi zleceniami. Moduły zachowują własne warstwy i rzeczywiste połączenia montażowe. Przed nimi stacja może zlecić konieczną podporę. Przypadkowo rozpoczęty blok z późniejszej warstwy nie dostaje globalnego pierwszeństwa. Zlecenie pozostaje przypisane także podczas powrotu po części.

Przed nowym blokiem stacja sprawdza, czy jego obrys nie zamknie ostatniego obecnie dostępnego korytarza do niedokończonego wnętrza; jeśli trzeba, zleca najpierw dostępny blok wewnętrzny. Niedostępna lub błędna warstwa pozostaje w planie i ma komunikat oczekiwania. To analiza siatki i korytarzy, nie pełna symulacja kolizji ani gwarancja zbudowania każdego zamkniętego wnętrza bez ingerencji gracza.

**Bez kontroli istniejącego armora — 1.2.1:** zgodnie z wyborem użytkownika obecność pancerza wystarcza do pominięcia go w kolejce. Dotyczy również pancerza postawionego przypadkiem obok celu. Brak starego potwierdzenia nie zleca już lotu kontrolnego. Aktualizacja automatycznie odrzuca kolejkę takich kontroli zapisaną przez 1.2. `start`, `kontynuuj` i rekompilacja tego samego PB nie uruchamiają oblatywania gotowego pancerza.

Spawarka nadal kończy aktualnie spawany nowy blok i zapisuje potwierdzenie, a rzeczywista przerwana praca pozostaje w planie. Terminalowe bloki z odczytywalną integralnością nadal są dokańczane, jeśli są niedospawane. **Istniejący niedospawany pancerz, którego stanu PB nie odczyta, sprawdza i kończy gracz.** Jest to świadomy wybór użytkownika; licznik projektora stwierdza obecność zgodnego bloku, również szkieletu. `reset` kasuje zgłoszenia i nie zmienia fizycznej budowy.

Sprawdzenia offline 1.2.1: odtworzono na 1.2 niepożądane zlecenie do istniejącego pancerza. Nowa wersja przechodzi ten przypadek, pomijanie przypadkowo postawionych sąsiadów, migrację zapisanej kolejki kontroli, trzy rekompilacje, zachowanie przerwanej pracy, odrzucenie spóźnionego zgłoszenia starego zadania oraz `start`/`kontynuuj` bez resetowania postępu. Pełny zestaw regresji i kompilacja Source/Script C# 5 przechodzą. Zmiana kolejki wymaga jeszcze obserwacji w grze.

Wyjazd od 60% baterii, powrót przy 35%. W porcie ładuje baterie, zostawiając jedną w Auto. Po zakończeniu wraca do matki. Stacja musi być nieruchoma, oddzielona od matki przestrzenią do manewru; wymagany odstęp podaje dron. Domyślne anteny stacji/drona: 2 km.

**Spawarka 1.6.1 — powrót po części i zmiana strony:** wycofanie ma jeden limit **30 m od miejsca rozpoczęcia manewru**, wspólny dla `Out`, `Exit` i odklinowania. Punkt hamowania jest wyznaczany do 29,5 m. Fazy i ponowne planowanie nie dodają kolejnych odcinków po 30 m. Poprzednia wersja 1.6 ograniczała tylko jeden etap; wcześniejsze cofanie i podejście z drugiej strony nadal mogły prowadzić 100–120 m od miejsca pracy.

Punkt podejścia do nowego miejsca spawania leży maksymalnie 30 m od niego. Dalsza trasa korzysta z obrysu istniejących bloków, preferuje krótsze obejście przy ścianie i sprawdza drogę kamerami/sensorem. Gdy szeroki obrys obejmuje pustą przestrzeń, wybiera obserwowany krok w stronę celu; nie przedłuża automatycznie wycofania. Po braku potwierdzonej drogi hamuje. W pobliżu budowy leci do 6 m/s z hamowaniem zależnym od ciągu i masy. Ekran rozróżnia `wycofanie ... / 30 m razem` i `OMIJAM BUDOWE`. Lot do matki lub innego miejsca spawania może być dłuższy niż 30 m; ten limit dotyczy odsunięcia przed dalszym lotem. Podejście do portu matki zachowuje osobne `StandOff=30` i jej obrys.

**Odklinowanie:** po 8 s braku postępu wyłącza spawanie, hamuje i utrzymuje orientację. Sprawdza sześć osi, następnie osiem kierunków ukośnych w polu kamer przedniej/tylnej. Ruch rozpoczyna po potwierdzeniu próbek korytarza: **1 m/s próba, do 2 m/s dalszy wyjazd**. Gdy prosta droga daje obraz wolnej przestrzeni, ale kadłub nie rusza, próbuje sprawdzonych skosów bez obracania statku. Kamery swojego grida włącza wraz z raycastem, ustawia sensor wokół kadłuba; pozostawia zoom i limity kamer. Front/back nie widzą wszystkich bocznych kierunków. Sensor rozpoznaje obrys encji, a promienie próbkują przestrzeń — nie jest to pełny model kolizji. Log podaje liczbę kamer/sensorów oraz brak zasięgu, ładowanie, kąt, własny kadłub lub trafiony obiekt. Naprawa przy matce zachowuje swój oddzielny sterownik.

**Wznowienie:** `start` / `kontynuuj` działają także poza portem i nie kasują postępu stacji. Po `stop` w tym samym korytarzu najpierw kończy wycofanie i hamowanie. Po ręcznym przestawieniu w obrębie budowy sprawdza drogę wyjścia. `odblokuj` służy do wydostania się i powrotu do matki; `start` podczas tej procedury zmienia cel na kontynuowanie budowy. `stop` przerywa każdy z tych manewrów. Rekompilacja sama nie uruchamia lotu. Wersja 1.7 zachowuje sterowanie lotem z 1.6.1; zmienia planowanie załadunku. Kod matki pozostaje bez zmian.

Sprawdzenia offline zestawu **1.7 / 1.2**: oba pełne pliki Source/Script kompilują się w C# 5 względem bibliotek zainstalowanej gry, z ostrzeżeniami traktowanymi jako błędy. Testy obejmują pojemności 1 250 / 3 375 / 12 500 / 33 750 L, części już obecne, oczekiwanie na całą partię, opcjonalny limit masy, kolejność warstw, długi blok z czterema modułami, połączenia montażowe wszystkich 2319 wpisów MAS, ochronę dostępu do wnętrza, zapis i odczyt potwierdzeń oraz dotychczasowe regresje lotu. **Nie wykonano pełnej budowy ani testu fizyki na serwerze**; testy używają atrap API i uproszczonych modeli.

Sprawdzenia offline 1.6.1: kompilacja pełnego kodu C# 5, regresja odlotu 120 m (nie przechodzi na 1.6), 24 pełne przebiegi Out/Go/Exit z dwoma poziomami ciągu i obróconym statkiem, wspólny limit przy zmianie faz, powtarzane planowanie wewnątrz szerokiego obrysu, podejście z drugiej strony oraz cztery modele powrotu/dolotu z kamerami i hamowaniem. Dotychczasowe sprawdzenia stacji, odklinowania, urządzeń i wznowienia również przechodzą. **1.6.1 wymaga potwierdzenia w grze**; modele nie odtwarzają silnika kolizji. Protokół napraw SWFNet z najnowszej matki Pabla pozostaje osobnym zadaniem.

**Poprawka 1.1:** Custom Data ma limit **64000 znaków**, osobny od limitu 100000 znaków kodu PB. Poprzedni WDL2 miał 93882 znaki i był ucinany do **1555/2319 bloków**. Nowy WDL3 ma **48546 LF / 50914 CRLF**, zachowuje wszystkie bloki, orientacje, granice, połączenia i receptury. Wbudowano go w skrypt — jeden plik do wklejenia. `UseEmbeddedBlueprint=true` wybiera MAS z kodu; opcjonalne `false` czyta WDL1/WDL2/WDL3 z Custom Data do 64000 znaków. Ładowanie i układanie kandydatów nadal odbywa się w porcjach. Repo zawiera skrypt z listą, README i licencje; osobny blueprint, eksport `.blocks.txt`, logi i narzędzia pozostają lokalne.

Lista zawiera obrysy i połączenia montażowe blueprintu; stacja 1.2 dobiera z niej kolejność warstw i wymagane wyjątki dla podpór oraz dostępu. Status pancerza opiera się na zgłoszeniach spawarki, z ograniczeniami opisanymi wyżej. Po rekompilacji dron pozostaje zatrzymany/zadokowany; start wymaga komendy. Log ostatnich 80 zdarzeń znajduje się w Custom Data **drona**, a lista MAS — domyślnie w kodzie **stacji**.

Sprawdzone offline: kompilacja pełnego kodu w C# 5 względem bibliotek gry, zgodność 2319 rekordów WDL1/WDL2/WDL3, odtworzenie błędu 1555/2319 przy limicie 64000, wbudowana lista przy pustym/starym/uciętym Custom Data, błędne listy, porcjowane mapowanie/sortowanie, przekazanie zlecenia i części do nowego drona, potwierdzenie spawania i zakończenia, zapis/kopia PB, radio matki, NoPort, STOP i tryby ładowania. Użyto pełnego kodu z atrapami interfejsów gry. Lot, fizyka i pełna budowa na serwerze wymagają sprawdzenia w grze.

## Panel kontroli doków matki

Wgraj pełny [StartShipPaoloDock/Script.cs](StartShipPaoloDock/Script.cs) do PB matki. Na **tym samym gridzie** nazwij osobny LCD **`[SEAI] DOK`**. Zostanie wykryty automatycznie w ciągu 10 sekund; nie wymaga nowej komendy.

Panel pokazuje ikony i liczbę połączonych statków, zgody na podejście, oczekujących, nazwy przydzielonych portów, ostatnie zgłoszenia RX i odpowiedzi TX oraz połączenia/odłączenia. Trzy statki na stronę; kolejne strony co 8 sekund. Nazwę obcego statku poznaje po fizycznym podłączeniu — wcześniej używa numeru jego konektora. Brak świeżego zgłoszenia przez 5 sekund oznacza brak sygnału, nawet gdy matka nadal nadaje odpowiedzi. Samo TX nie potwierdza odebrania wiadomości; „zadokowany” oznacza rzeczywisty stan Connected konektora.

Sam panel jest informacyjny: włącza wyłącznie oznaczony LCD (także podczas ECO) i rysuje raz na sekundę. Respektuje `Ignore` w nazwie panelu. Historia i liczniki dotyczą sesji PB. Wersja 1.2 zachowuje sterowanie słońcem, energią, produkcją i lotem z nowego kodu Pabla. Podgląd i 108 kontroli LCD sprawdzono offline; wyświetlanie na serwerze wymaga potwierdzenia w grze.

## Minerek

### Co potrafi

- Skanuje asteroidę przednimi kamerami, zapisuje wykryte obiekty i prowadzi radar 3D.
- Sam szuka asteroidy, podlatuje i wykonuje serię równoległych otworów, zaczynając od środka.
- Liczy głębokość od pozycji rozpoczęcia serii. Otwory mają wspólną płaszczyznę końca.
- Przy limicie ładunku wycofuje się i wraca do matki. Dopasowuje prędkość i hamowanie do masy oraz dostępnego ciągu.
- Korzysta z radiowej pozycji i zgody na dokowanie. Po utracie sygnału leci do ostatniej znanej pozycji i czeka na ponowną łączność.
- Rozładowuje urobek i ładuje baterie. Po serwisie wraca do przerwanego zadania; po ukończeniu całej serii pozostaje u matki. Brak miejsca na rozładunek oznacza oczekiwanie.
- Zapisuje historię lotu do diagnozowania problemów.

### Wymagane bloki

Na gridzie Minerka: **Programmable Block, kokpit, wiertła skierowane do przodu, kontenery, zasilanie, żyroskopy, silniki we wszystkich sześciu kierunkach, czujnik, kamery w sześciu kierunkach, tylny konektor i antena radiowa**. Z przodu może być kilka kamer — automat wykorzystuje je do skanowania.

Matka musi obsługiwać **PaoloDock**; odpowiedni wariant w tym repo to [StartShipPaoloDock](StartShipPaoloDock/Script.cs). Kanał `DockChannel` musi być zgodny po obu stronach, a łączność antenowa dostępna. Sam beacon nie zastępuje wymiany danych o porcie.

Minerek steruje blokami wyłącznie na swoim gridzie. Po podłączeniu przekazuje urobek do magazynów przez konektor. **Sam włącza wszystkie sprawne kamery swojego grida i ich raycast**, również kamery nazwane **`[ZOOM]`**. Do każdego pomiaru wybiera gotową kamerę skierowaną w odpowiednią stronę. Zoom obrazu, limity zasięgu kamer i ustawienia anten pozostają zachowane; ręczny widok kamery nadal jest dostępny.

### Komendy Minerka

| Argument | Działanie |
|---|---|
| `start` | Uruchom wyprawę: odlot, szukanie asteroidy, kopanie i powrót. |
| `kop` | Rozpocznij serię z bieżącej pozycji i w bieżącym kierunku. Nie szukaj innej asteroidy. |
| `stop` | Zatrzymaj automat, włącz tłumiki i oddaj sterowanie graczowi. |
| `kontynuuj` | Wznów przerwane zadanie w bieżącej sesji skryptu. |
| `dock` | Wycofaj się z kopania, zadokuj u matki i pozostań przy niej. |
| `reset` | Zapomnij bieżące zadanie. Zachowaj mapę, złoża, dok i logi. |
| `log` | Zapisz historię lotu w **Custom Data / Danych własnych PB**, bez zmiany sterowania. |
| `kop uran` / `start uran` | Leć do wcześniej zapisanego miejsca wydobycia danego surowca. |

Rodzaj rudy jest zapamiętywany na podstawie urobku. Kamera wykrywa asteroidę i powierzchnię, ale nie rozpoznaje złoża przez skałę. Komenda z nazwą surowca wymaga wcześniejszego zapisania miejsca jego wydobycia.

### Ustawienia kopania

Parametry znajdują się na samej górze kodu. Wartości w wersji **3.5.9**, zachowane z ostatniego skryptu użytkownika:

| Parametr | Wartość | Znaczenie |
|---|---:|---|
| `MinerDepth` | `30` | Głębokość w metrach od pozycji rozpoczęcia. |
| `MinerHoles` | `9` | Liczba otworów, dozwolone 1–100. |
| `MinerSpacing` | `0` | Automatyczny odstęp na podstawie obrysu statku; większa wartość ustawia metry ręcznie. |
| `MinerCargoLimit` | `0.90` | Powrót przy 90% zapełnienia kontenerów lub wierteł. |
| `NavSearchRadius` | `10000` | Promień poszukiwania od ostatniej znanej matki lub początku wyprawy. |
| `NavApproachSpeed` | `5` | Maksymalna prędkość końcowego dolotu do asteroidy, w m/s. |

Układ otworów rozwija się spiralnie: **4 → 2×2, 9 → 3×3, 25 → 5×5**. Liczba nie musi być kwadratem.

### LCD i radar

- **Kokpit:** bateria, stan zadania lub cargo oraz lista surowców.
- **LCD cargo/statusu:** oznaczenie **`[SEAI] CARGO`**; informacje o kopaniu, ładunku, dolocie i dokowaniu.
- **Osobny radar:** oznaczenie **`[SEAI] MAP`**.
- **Radar na dziewięciu przezroczystych LCD:** ustaw panele w siatkę 3×3 przed kabiną, ze zgodną orientacją. Ręczna kolejność: **`[SEAI] RADAR 1`** do **`[SEAI] RADAR 9`**, od lewego górnego rogu, rzędami.

Na radarze **A** oznacza asteroidę, **M** matkę, a pionowe kreski pokazują wysokość względem Minerka. Bliskie znaczniki mogą być grupowane. Ikona kresek pokazuje stan łączności z matką.

### Logi i aktualizacja kodu

Gdy dronka utknie albo wybierze nieprawidłowy ruch, użyj **`stop`**, następnie **`log`**. Otwórz **Dane własne / Custom Data jej bloku programowalnego** i skopiuj sekcję **`[SEAI FLIGHT LOG]`**. Log zawiera ostatnie 96 wpisów: fazę, cel, pozycję, ruch, masę oraz odczyty czujnika i kamer. Zatrzymanie automatu eksportuje go również automatycznie.

**3.5.8 — oczekiwanie po rozładunku:** podczas przerwy na serwis log w Custom Data odświeża się co około 10 s, również przy wyłączonym sterowaniu lotem. Zapisuje poziom baterii, najmniej naładowaną baterię (`low`), moc ładowania (`inMW`), liczbę niepracujących baterii (`off`) oraz pozostałe litry i stosy ładunku (`cargoL`, `stacks`). LCD pokazuje otwór do wznowienia oraz przyczynę oczekiwania: rozładunek, ładowanie, niesprawną baterię lub zgodę matki. W takim oczekiwaniu wystarczy skopiować aktualny log bez `stop` — to polecenie anuluje automatyczny odlot.

**3.5.9 — cofanie między otworami:** po każdym otworze Minerek wraca do jego wejścia na płaszczyźnie zapamiętanej przy rozpoczęciu serii i przesuwa się do następnego. Usunięto stały dodatkowy odjazd oraz wydłużanie cofania na podstawie samej obecności asteroidy w czujniku. Krótkie promienie kamer sprawdzają kierunek przesunięcia; lokalna przeszkoda albo 3 s bez postępu mogą nadal wywołać cofnięcie i ponowną próbę. Dodatkowy odstęp nie przechodzi na następne otwory. Płaszczyzna dna pozostaje wspólna. Te same zasady dotyczą ręcznego `kop` i serii rozpoczętej przez `start`; dokowanie i jego wyjście ze skały zachowują osobną trasę. Promienie są próbkami, nie pełnym modelem kolizji; przy braku gotowej kamery pozostaje reakcja na brak postępu. Zasięg i zoom kamer bez zmian.

Walidacja 3.5.9: kompilacja Source/Script oraz **252 kontrole kopania i 319 radia/nawigacji/serwisu/logów** PASS. Nowa regresja nie przechodzi na 3.5.8: stara komenda dodaje odjazd już przy tworzeniu trasy. Sprawdzono serię 9 × 30 m z czujnikiem stale widzącym asteroidę i wolnymi promieniami bocznymi, reset dodatkowego odstępu, STOP/wznowienie przy wejściu, kamerę przy obróconym statku, przeszkodę za następnym otworem oraz modele występów skały i obciążenia. To testy offline; wersja wymaga potwierdzenia w grze.

Warunki odlotu pozostają: puste kontenery, wiertła i konektor, każda bateria sprawna i naładowana do co najmniej 99,9%, zgoda matki i sprawny sprzęt. `M=Done` razem z `C=1` oznacza zakończone wycofanie i zaplanowany powrót do kopania, nie zakończenie całej serii. Poprzedni log urywał się przy podłączeniu; sam taki zapis nie ustala przyczyny późniejszego oczekiwania. Wersja 3.5.8 poprawia widoczność i rejestrację serwisu, nie zmienia tych warunków.

Aktualizując kod, zachowaj dotychczasowy PB: mapa, port i logi są zapisane w jego **Storage**. Kompilacja nie uruchamia lotu i nie zachowuje aktywnej serii kopania — nową serię rozpocznij przez `start` lub `kop`.

**Stan 3.5.7:** samo `kop` uruchamia sterownik kopania z aktualnej pozycji i orientacji. Wcześniej nietrafiony promień przed dziobem przełączał tę komendę na autonomiczne szukanie. Teraz kamera wykonuje lokalny pomiar przed wiertłami; puste trafienie nie zmienia zadania ani kierunku. `start` nadal uruchamia pełną wyprawę, a `kop uran` / `start uran` lot do zapisanego złoża. Przed `kop` zatrzymaj statek; po `stop` bieżącą serię wznawia `kontynuuj`. Zakończenie serii nadal zleca powrót do matki. Zachowano mapę, port, ustawienia kamer, anten i obsługę nowej matki z 3.5.5/3.5.6, w tym „RADIO OK / BRAK PRZYDZIALU” po NoPort.

Kompilacja Source/Script Minerka przeszła offline. **216 kontroli kopania** oraz **307 kontroli radia, nawigacji, serwisu i logów** z matką SEAI 1.2 przeszły. Pełny porządek wywołań lotu z Main sprawdzono od startu w doku, przez dwa powroty z pełnym cargo i wznowienia tej samej trasy, do ukończenia 9 × 30 m i końcowego dokowania. Ten podstawowy cykl przechodził także przed 3.5.8; test nie odtworzył zgłoszonego utknięcia po rozładunku. Dodatkowe kontrole obejmują nowy zapis serwisu, brak ładowania, niesprawną baterię, obce gridy, oczekiwanie na zgodę oraz STOP. Bloki, zasoby i fizyka są atrapami; wymagane jest potwierdzenie w grze. Pełny Script.cs mieści się w limicie PB także przy CRLF.

## Źródła i licencje

[CargoBatteryDashboard/Source.cs](CargoBatteryDashboard/Source.cs) to źródło Minerka, a [StartShipPaoloDock/Source.cs](StartShipPaoloDock/Source.cs) — nowy kod Pabla z dodatkiem panelu doków. Do edytora PB wklejaj gotowy **`Script.cs`** — źródło Minerka przekracza limit rozmiaru kodu PB.

Licencja projektu: **GNU GPLv3**, pełny tekst w [LICENSE.txt](LICENSE.txt).

Warianty StartShip i spawarka zachowują licencję MIT autora **pa0l0s**. Warunki znajdują się przy poszczególnych skryptach: [StartShip/LICENSE](StartShip/LICENSE), [StartShipSurvivalKit/LICENSE](StartShipSurvivalKit/LICENSE), [StartShipPaoloDock/LICENSE](StartShipPaoloDock/LICENSE), [WelderPaoloDock/LICENSE](WelderPaoloDock/LICENSE), [WelderPrintStation/LICENSE](WelderPrintStation/LICENSE).
