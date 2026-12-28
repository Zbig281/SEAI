# SEAI — Space Engineers

> **Aktualny zestaw: spawarka 1.8.9 + stacja projektora 1.3.3.** Cofnięcie 10 m, krótki przelot do sąsiedniego bloku sprawdzany przez stację i kolejka chroniąca dojście do wnętrza. Zaktualizuj oba PB. Sprawdzone offline; test fizycznego cyklu w grze pozostaje do wykonania.

Skrypty do **Programmable Block** w Space Engineers 1: automatyczne kopanie, dokowanie radiowe, radar na LCD oraz zarządzanie i wyświetlanie stanu statku.

Główny projekt to **Minerek** — dronka górnicza współpracująca ze statkiem matką przez protokół **PaoloDock**. Gotowy kod do wklejenia znajdziesz zawsze w pliku `Script.cs` wybranego skryptu.

## Dostępne skrypty

| Skrypt | Zastosowanie |
|---|---|
| **[Minerek / CargoBatteryDashboard](CargoBatteryDashboard/Script.cs)** | Automatyczne kopanie, powrót z urobkiem, dokowanie, rozładunek, ładowanie, radar 3D i logi lotu. |
| [StartShipPaoloDock](StartShipPaoloDock/Script.cs) | Obsługa statku matki z radiowym udostępnianiem portów PaoloDock i panelem kontroli doków `[SEAI] DOK`. |
| [Spawarka_PB](Spawarka_PB/Script.cs) | Spawarka 1.8.9: cofnięcie 10 m i krótkie przejścia sprawdzane na istniejących blokach przez stację. |
| [Projektor_Build_PB](Projektor_Build_PB/Script.cs) | Stacja 1.3.3: wnętrze przed zamknięciem wejścia, rafinerie przed modułami i wbudowany MAS 2319 bloków. |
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

Aktualny zestaw: **spawarka 1.8.9 + stacja projektora 1.3.3**. Podmień oba PB. Zachowano blueprint, projekcję i zapis postępu.

1. Na spawarce uruchom `stop`.
2. Do **Edit PB STACJI PRZY PROJEKTORZE** wklej cały [kod stacji 1.3.3](Projektor_Build_PB/Script.cs). Lista MAS, 2319 bloków, jest w kodzie; Custom Data zostaw bez zmian.
3. Do **Edit PB SPAWARKI** wklej cały [kod spawarki 1.8.9](Spawarka_PB/Script.cs).
4. Gdy stacja pokaże `LISTA OK`, na spawarce uruchom `kontynuuj` albo `start`, również poza portem. Nie używaj `reset` i nie przesuwaj projekcji.

**Wnętrze przed obudową — 1.3.3:** przed postawieniem bloku stacja sprawdza, czy zabrałby wybrane dojście do innego dostępnego zadania. Jeśli tak, najpierw kończy tamto wnętrze; nie czeka na zamknięcie ostatniej strony. Moduły przy LargeRefinery czekają na tę rafinerię. Model całego MAS przeszedł 2319/2319 zadań, w tym 16 modułów po swoich czterech rafineriach, od początkowego #43 w kierunku Z−. Test nie obejmuje przypadkowego spawania sąsiadów ani fizyki lotu. Już zamknięte wnętrze może wymagać odsłonięcia wejścia.

**Przejście do sąsiedniego bloku — 1.8.9:** po cofnięciu 10 m stacja sprawdza krótki boczny odcinek na rzeczywistych komórkach budowy, zamiast odrzucać go na podstawie obrysu całego grida. Obrys drona jest uwzględniony bez dodatkowego zapasu. Zapytania `.path`/`.pathok` mają korelację PB/zadania/numeru i wygasającą odpowiedź. Brak odpowiedzi wymaga również aktualizacji stacji. Inne obiekty nadal rozpoznają kamery i sensory.

**Kolejka i materiały:** stacja nie szuka już innego bloku pasującego do resztek w cargo. Gdy dronowi zabraknie komponentów na przydzielony blok, wycofuje się i wraca je uzupełnić, zachowując zamiar kontynuowania budowy. Raportuje konkretne braki. Warstwy, podpory i dostęp do bloku nadal decydują o kolejności; brak materiałów nie zmienia zadania. Stacja odpowiada starszemu dronowi na zapytanie `.cargo` zgodą na uzupełnienie, bez przestawiania kolejki.

**Załadunek:** cel 100% rzeczywistego `MaxVolume` największego własnego kontenera, z zaokrągleniem do całych komponentów i zakresem pozostałych prac. `MaxCargoKg=0` usuwa limit 10 t. Dron zachowuje plan jednego załadunku, oddaje zbędne rzeczy z własnych inwentarzy i pobiera części na aktualny blok oraz następne z kolejki. Brak materiałów lub miejsca w bazie ma osobny komunikat. `OrderParts=true` zleca brakujące komponenty istniejącym montowniom. Po pięciu kursach materiałowych bez zmiany postępu i ładunku czeka na zmianę w porcie.

**Wycofanie po spawaniu — 1.8.8:** jeden powrót tyłem, bez obracania, do punktu 10 m od miejsca zakończenia spawania. Skrypt zapisuje faktycznie przebyty wlot i odtwarza go w odwrotnym kierunku. Wycofanie utrzymuje orientację z końca spawania, zamiast przywracać przechył zapisany przed dolotem. Nie zadaje też naprzemiennego obrotu przy zerowym błędzie orientacji. Wskazanie odległości do punktu trasy (np. 0,54 m) nie oznacza szerokości przejścia. W punkcie końcowym hamuje; przejście do następnego bloku lub lotu po komponenty nie dolicza drugiego wycofania. Rekompilacja zachowuje zapis drogi i punkt początkowy cofnięcia, ale sama nie uruchamia lotu. Ręczne odlecenie poza tę drogę unieważnia możliwość jej odtwarzania.

Brak widoku bocznej kamery nie odrzuca zlecenia co 10 sekund. Hologram nie jest traktowany jak zbudowany kadłub: obrys oblotu korzysta z rzeczywistych granic budowy przekazanych przez stację. Na zapamiętanym wlocie brak nowego skanu nie zatrzymuje wycofania; rzeczywiste nowe trafienie kamerą/sensorem hamuje ruch. Chwilowe wykrycie gracza nie odrzuca strony spawania.

10 m dotyczy cofnięcia po spawaniu. Kolejny dolot wokół konstrukcji lub do matki może być dłuższy. Gdy po 10 m dron nadal jest wewnątrz obrysu używanego do planowania, szuka potwierdzonego geometrią wyjścia inną stroną, bez dodatkowego prostego odlotu do odległej ściany. Brak takiej trasy jest sygnalizowany postojem; sam zapis wlotu nie jest pełną mapą innych statków ani nowych przeszkód.

Prędkość przelotu wynika z ciągu, masy i hamowania (`Cruise=0`, `CorridorSpeed=0`). Precyzyjne spawanie, dokowanie i odklinowanie mają osobne sterowanie. Odklinowanie reaguje po 10 s braku postępu. Kamery swojego grida i raycast włącza automatycznie; zoom i limit zasięgu pozostają bez zmian. Na zewnętrznej trasie brak bocznej kamery nie zatrzymuje lotu wyznaczonego z geometrii projektu; wykryte trafienie zatrzymuje ruch. Ten model nie jest pełną mapą innych statków i asteroid.

Kanał budowy obu PB: `SpeedyWelder`. Kanał dokowania spawarki: `PaoloWelder`, zgodny z matką. Jedna aktywna spawarka na projekcję. Bateria: powrót przy 35%, wylot od 60%. W porcie ładuje baterie, zostawiając jedną w Auto. Budowa zakłada nieruchomą stację w kosmosie. Rekompilacja nie rozpoczyna lotu. Log: Custom Data drona, `=== DZIENNIK DRONA ===`.

Aktualizacja zachowuje postęp i blueprint. Istniejący armor nie dostaje lotów kontrolnych po starcie/rekompilacji. Moduły wymagają podpory; długi blok jest jednym zadaniem zajmującym kilka warstw. Bloki bez dostępnego dojścia pozostają w planie.

**Walidacja:** Source/Script obu PB kompilują się jako C#5 względem lokalnych bibliotek gry, bez ostrzeżeń. Test uzupełnienia wykazuje poprzednie dobieranie pracy na 1.8.5 i przechodzi na nowej wersji. Sprawdzono warstwy i wszystkie 2319 pozycji MAS, transfery komponentów, zachowanie zlecenia po uzupełnieniu, 60 par stron w obróconych układach oraz sześć modeli lotu z poleceniami silników/żyroskopu i wymiarami kadłuba 2,5 × 2,5 × 5,5 m. Sprawdzono także nowe regresje przejść i zamykania wejścia; liczba asercji nie stanowi dowodu działania w grze. Dodano regresję logu 21:46, zapis/wznowienie wlotu, cofnięcie 10 m z hamowaniem oraz brak drugiego odlotu. Regresja przechyłu wejściowego ±3,2° zawodzi na 1.8.7 i przechodzi po poprawce; sprawdzono cofnięcie 10 m, zapis końcowej orientacji i restart bez samoczynnego lotu. To testy offline, bez fizyki Havok i potwierdzenia pełnego cyklu na serwerze.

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
