# SEAI — Space Engineers

> **Aktualny zestaw: spawarka 1.8.4 + stacja projektora 1.3.1.** Poprawiono ponawianie zasłoniętego podejścia, dolot po krótkich odcinkach i ustawianie kamer. Sprawdzone offline; pełny cykl na serwerze pozostaje do potwierdzenia. Przyczyna wcześniejszego zniszczenia drona nie została ustalona.

Skrypty do **Programmable Block** w Space Engineers 1: automatyczne kopanie, dokowanie radiowe, radar na LCD oraz zarządzanie i wyświetlanie stanu statku.

Główny projekt to **Minerek** — dronka górnicza współpracująca ze statkiem matką przez protokół **PaoloDock**. Gotowy kod do wklejenia znajdziesz zawsze w pliku `Script.cs` wybranego skryptu.

## Dostępne skrypty

| Skrypt | Zastosowanie |
|---|---|
| **[Minerek / CargoBatteryDashboard](CargoBatteryDashboard/Script.cs)** | Automatyczne kopanie, powrót z urobkiem, dokowanie, rozładunek, ładowanie, radar 3D i logi lotu. |
| [StartShipPaoloDock](StartShipPaoloDock/Script.cs) | Obsługa statku matki z radiowym udostępnianiem portów PaoloDock i panelem kontroli doków `[SEAI] DOK`. |
| [Spawarka_PB](Spawarka_PB/Script.cs) | Spawarka 1.8.4: pełna partia komponentów, dobór zadań do cargo, poprawiony lot i odklinowanie. |
| [Projektor_Build_PB](Projektor_Build_PB/Script.cs) | Stacja 1.3.1: przejście jednej komórki, zadania do materiałów drona, warstwy i wbudowany MAS 2319 bloków. |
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

Zatrzymaj spawarki argumentem `stop`. Wklej pełny **[kod matki](StartShipPaoloDock/Script.cs)** do PB matki, a pełny **[kod spawarki](Spawarka_PB/Script.cs)** do PB **każdej** spawarki. Samo zaktualizowanie matki nie zmienia odbiornika w starym skrypcie drona. Po kompilacji spawarka pozostaje zatrzymana lub podłączona; lot wymaga polecenia. Nie trzeba zmieniać nazw statków ani ręcznie nadawać ID.

**Kanały dokowania:** Minerek używa `DockChannel="PaoloDock"`. Spawarka **1.8.4** korzysta z natywnego protokołu Pabla `.dron/.port`: ma `DockChannel="PaoloWelder"`, zgodny z `DroneChannel` matki 1.2. Nie ustawiaj wszystkich nazw jednakowo. Matka obsługuje oba protokoły jednocześnie, rozpoznaje rzeczywiste ID konektora i odpowiada do właściwego PB. Nowa kopia blueprintu odrzuca odziedziczoną matkę i port; rekompilacja tej samej spawarki zachowuje powiązanie, ale zatrzymuje automat. Przy przejściu ze starszej spawarki SEAI 1.1 zapis portów jest pomijany; podłącz ją do matki lub wydaj `dock`.

Wersja **1.2** bazuje na nowym kodzie Pabla z 28.12.2026 i przywraca dodatek LCD. Argument **`dock`** prosi o wolny, działający konektor. Zajęty poprzedni port jest zastępowany innym; przy braku dostępnych portów dron czeka i ponawia zgłoszenia. Zachowano nową tabelę Pabla: maksymalnie 12 klientów, rezerwacje spawarek i kolejkę zgód na manewr. Faktycznie podłączony statek nadal zajmuje swój port. Pierwsze ręczne podłączenie pozwala wskazać konkretną matkę, gdy w zasięgu jest ich kilka.

**`DockCheckClearance = false`** wyłącza odmowę portu na podstawie uproszczonego obrysu korytarza, zgłaszaną wcześniej jako „zasłonięty wylot 0 m”. To ustawienie dla konstrukcji, której prześwit sprawdził gracz. Nie wyłącza sprawdzania zajętości, sprawności portu ani zgody matki. `true` przywraca oryginalną kontrolę geometryczną Pabla.

Komendy spawarki: `dock` — powrót, `stop` — sterowanie ręczne, `wylot` — odlot obok bazy, `start` / `kontynuuj` — budowanie również poza portem, `odblokuj` — skanowanie dróg wyjścia i wznowienie przerwanego zadania, `reset` — reset zgłoszonych bloków **stacji budowy**, nie pamięci portów. Po `stop` lub rekompilacji samo `odblokuj` kończy się postojem; do budowy służy `kontynuuj`. Zachowano obsługę pobierania komponentów i ładowania baterii.

**Kanał budowy jest oddzielny:** `Channel = "SpeedyWelder"` obsługuje `.job`/`.weld`. Dwa osobne stanowiska budowy potrzebują różnych `Channel` w dronie i odpowiadających mu skryptach stanowiska, ale mogą korzystać z jednej matki i wspólnego `DockChannel`. Wariant stacji w tym repo przeznaczony jest dla jednej aktywnej spawarki na projekcję; nie rozdziela bloków między dwóch spawaczy. Nowa matka przyjmuje również zgłoszenia `.dron` na `DroneChannel = "PaoloWelder"`, a odpowiedzi dla obu protokołów wysyła unicastem. Spawarka musi obsługiwać odbiór skierowany do własnego PB.

Sprawdzenia offline: kompilacja C# 5 względem bibliotek gry, przypadki jednoczesnych próśb, zajętych portów, wygaśnięcia rezerwacji, kopii blueprintu oraz odbioru osobnych odpowiedzi. Dokowanie fizyczne na serwerze wymaga sprawdzenia w grze.

## Drukowanie MAS_MobileBase v_1_0 — jedna spawarka

**Poprawka 1.8.4 / stacja 1.3.1:** po 10 sekundach braku postępu w zasłoniętym dolocie dron zgłasza dokładny blok, komórkę i stronę podejścia. Stacja odrzuca tę stronę i próbuje innej, zamiast kierować go stale pod tę samą ścianę. Opóźnione i powtórzone zgłoszenia nie odrzucają nowego podejścia. Przed wysłaniem zlecenia ponownie sprawdza drogę względem faktycznie zbudowanych komórek. Odrzucenie strony nie oznacza ukończenia bloku.

Przy widocznym bezpośrednim korytarzu dolot jest jednym odcinkiem z ciągłym skanowaniem i hamowaniem według masy/ciągu, zamiast hamowania co 6 m. Krótkie kroki pozostają przy szukaniu lokalnego objazdu. Sprawdzany jest kąt całego przekroju próbek kamery; promienie poza kątem wywołują ustawienie kamery, a nie nieskończone oczekiwanie na jej ładowanie. Przy znanej pobliskiej budowie duży obrót wymaga miejsca na kadłub; jeśli go brak, najpierw wybiera zaobserwowany prosty wylot bez zmiany orientacji. Obrys trasy jest aktualizowany po obrocie. Nie jest to pełna rekonstrukcja otoczenia ani dowód braku kolizji w grze.

Zestaw przeszedł kompilację C#5 i testy offline. Model 16,3 t pokonał widoczny odcinek 180 m w 32,2 s (szczyt 11,3 m/s); to wynik uproszczonej symulacji sterowania, nie pomiar z serwera. Zachowano CONFIG, załadunek, blueprint i postęp.

**Poprawka 1.8.3:** usunięto pętlę `POWROT / CZEKAM NA SKAN / w kierunku=0`. Po bocznej korekcie trasy lub przesunięciu punktu dron hamuje i ustawia działającą kamerę na aktualny kierunek ruchu. Podczas obrotu utrzymuje wybrane ustawienie, a po skanie kontynuuje do tego samego punktu. Obsługuje także kamerę zamontowaną poprzecznie do konektora. Nie zmienia zoomu, zasięgu kamer, konfiguracji ani projektu. Nowa regresja odtwarza błąd na 1.8.2; 16 modeli ze sztywno zamontowanymi kamerami i obrotem wynikającym z poleceń żyroskopów przechodzi na 1.8.3. Pełne testy offline: 118411 asercji i kompilacja C#5 Source/Script PASS. Nie jest to potwierdzenie fizyki serwera.

**Poprawka 1.8.2:** kamera z wynikiem 6/9, gdzie pozostałe promienie zasłania wyłącznie własny kadłub, nie zatrzymuje już drona bez końca. Przy wolnym promieniu środkowym i co najmniej 5/9 wolnych próbek dopuszcza `WIDOK CZESCIOWY` z prędkością zadaną do 1 m/s i dalszym skanowaniem. Dotyczy objazdu, wycofania i odklinowania. Nie oznacza pełnej widoczności zasłoniętych miejsc. Trafienia w obce obiekty blokują ruch; brak zasięgu/naładowania nie jest wolnym skanem. Zasłonięty środek wywołuje próbę innego kierunku po 10 s. Projektor 1.3 pozostaje bez zmian. Kompilacja i regresja offline 118090 asercji PASS; fizyka serwera niezweryfikowana.

**Poprawka 1.8.1:** usunięto pętlę `OMIJAM BUDOWE / 1/3 / 0.03 m`. Dron kończy przekroczenie płaszczyzny narożnika, hamuje przed zmianą odcinka i monitoruje także zastój przy bardzo małym zadanym ruchu. Nie trzeba resetować projektu; stacja 1.3 bez zmian. Test odtworzył brak reakcji starej wersji po 10 sekundach; 18 przebiegów Build/Home sprawdzono z wartościami faktycznie zapisanymi do atrap silników, a cała regresja dała 118018 asercji. To test offline, nie potwierdzenie fizyki serwera.

Aktualny zestaw: **spawarka 1.8.4 + stacja projektora 1.3.1**. Zaktualizuj oba PB: nowy komunikat o odrzuceniu konkretnej strony wymaga nowej stacji.

1. Na spawarce uruchom `stop`.
2. Do **Edit PB STACJI PRZY PROJEKTORZE** wklej cały [kod stacji 1.3.1](Projektor_Build_PB/Script.cs). Lista MAS, 2319 bloków, jest w kodzie; Custom Data zostaw bez zmian.
3. Do **Edit PB SPAWARKI** wklej cały [kod spawarki 1.8.4](Spawarka_PB/Script.cs).
4. Gdy stacja pokaże `LISTA OK`, na spawarce uruchom `kontynuuj` albo `start`, także poza portem. Nie używaj `reset` i nie przesuwaj istniejącej projekcji.

Kanał budowy obu PB: `SpeedyWelder`. Kanał dokowania spawarki: `PaoloWelder`, zgodny z `DroneChannel` matki. `.cargo` i `.cargo.reply` wymagają obu nowych wersji. Jedna aktywna spawarka na projekcję.

**Ładunek:** cel 100% rzeczywistego `MaxVolume` największego własnego kontenera, z zaokrągleniem do całych komponentów i zakresem pozostałych prac. `MaxCargoKg=0` usuwa limit 10 t. Dron trzyma stały plan jednego załadunku, oddaje zbędne rzeczy z własnych inwentarzy do bazy i uzupełnia braki. Brak miejsca w bazie albo materiałów daje konkretny komunikat; `OrderParts=true` zleca brakujące komponenty istniejącym montowniom.

Przed powrotem po części stacja szuka dostępnej pracy pasującej do materiałów na dronie. Odpowiedź jest przypisana do PB, uruchomienia i numeru zapytania. Samo czekanie na plan lub sygnał nie wysyła do portu. Po pięciu kursach materiałowych bez zmiany postępu i ładunku czeka w porcie zamiast wykonywać szósty identyczny kurs. Nowe części lub postęp wznawiają pracę. Prognoza materiałów i plan załadunku powstają z kontrolą budżetu PB, bez publikacji urwanej listy.

**Przejście jednej komórki:** `Clear=0`, bez dodatkowych pustych komórek po bokach. Skan i obrys trasy używają rzeczywistych wymiarów kadłuba bez dodatkowego zapasu. Lokalny blueprint [S.Spawarka](https://steamcommunity.com/sharedfiles/filedetails/?id=3865275885) ma przekrój 2,5 × 2,5 m, długość 5,5 m, kamery przód/tył i sensor. Obrys LargeGrid z sensora nie jest traktowany jak pełna ściana; przejście mogą potwierdzić kamery. Trafienie poza końcem krótkiego manewru nie blokuje tego manewru.

**Lot:** `Cruise=0` i `CorridorSpeed=0` oznaczają brak stałego pułapu przelotu. Prędkość wynika z ciągu, masy i hamowania. Precyzyjne spawanie, dokowanie i odklinowanie mają osobne sterowanie. Przed zmianą kierunku przy narożniku kończy poprzedni odcinek. Wycofanie przygotowawcze ma wspólny limit 30 m; właściwy lot do bazy lub kolejnego bloku może być dłuższy.

**Odklinowanie:** po 10 s braku postępu przy żądanym ruchu. Powtórne utknięcie w tym samym rejonie nie jest samodzielnym powodem AWARII. Próba 1 m/s, dalszy wyjazd do 2 m/s; przy braku obserwowanej drogi ponawia skan. Zachowuje cel budowy lub powrotu. `stop` oddaje sterowanie, `dock` nakazuje powrót. Kamery swojego grida i raycast włącza automatycznie; zoom i limit zasięgu kamer pozostają bez zmian.

Aktualizacja zachowuje postęp. Jednorazowo usuwa stare odrzucenia stron podejścia sprzed `Clear=0`, zachowując potwierdzenia ukończenia i rzeczywistą przerwaną pracę. Istniejący armor nie dostaje lotów kontrolnych po starcie/rekompilacji — jego ewentualne niedospawanie użytkownik sprawdza ręcznie. Moduły wymagają podpory; długi blok to jedno zadanie na kilku warstwach. Niedostępne bloki pozostają w planie, podczas gdy stacja wybiera inne dostępne prace.

Bateria: powrót przy 35%, wylot do pracy od 60%. W porcie ładuje baterie, zostawiając jedną w Auto. Po ukończeniu wraca do matki. Budowa zakłada nieruchomą stację w kosmosie. Rekompilacja nie rozpoczyna lotu. Log: Custom Data drona, `=== DZIENNIK DRONA ===`.

**Sprawdzenia:** C# 5 względem bibliotek gry, Source i Script bez ostrzeżeń; 118544 asercji offline, w tym zgłoszenie strony bloku 848, nowa ściana po przydziale, opóźnione wiadomości, dolot 180 m i obrót z wymiarami blueprintu 2,5 × 2,5 × 5,5 m. Kolejka wszystkich 2319 bloków MAS, mocowania/moduły, migracja, transfery komponentów w modelu czterech pojemności kontenera, dobór pracy do materiałów, komunikacja, wycofanie, kamery i manewry z różną masą/ciągiem. Oba kody mieszczą się w 100000 znaków także z CRLF. To atrapy PB i uproszczone modele ruchu, nie potwierdzenie pełnej budowy ani kolizji na serwerze.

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

Warianty StartShip i spawarka zachowują licencję MIT autora **pa0l0s**. Warunki znajdują się przy poszczególnych skryptach: [StartShip/LICENSE](StartShip/LICENSE), [StartShipSurvivalKit/LICENSE](StartShipSurvivalKit/LICENSE), [StartShipPaoloDock/LICENSE](StartShipPaoloDock/LICENSE), [Spawarka_PB/LICENSE](Spawarka_PB/LICENSE), [Projektor_Build_PB/LICENSE](Projektor_Build_PB/LICENSE).
