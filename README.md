# SEAI — Space Engineers

Skrypty do **Programmable Block** w Space Engineers 1: automatyczne kopanie, dokowanie radiowe, radar na LCD oraz zarządzanie i wyświetlanie stanu statku.

Główny projekt to **Minerek** — dronka górnicza współpracująca ze statkiem matką przez protokół **PaoloDock**. Gotowy kod do wklejenia znajdziesz zawsze w pliku `Script.cs` wybranego skryptu.

## Dostępne skrypty

| Skrypt | Zastosowanie |
|---|---|
| **[Minerek / CargoBatteryDashboard](CargoBatteryDashboard/Script.cs)** | Automatyczne kopanie, powrót z urobkiem, dokowanie, rozładunek, ładowanie, radar 3D i logi lotu. |
| [StartShipPaoloDock](StartShipPaoloDock/Script.cs) | Obsługa statku matki z radiowym udostępnianiem portów PaoloDock i panelem kontroli doków `[SEAI] DOK`. |
| [WelderPaoloDock](WelderPaoloDock/Script.cs) | Spawarka pa0l0s z osobnym przydziałem wolnego portu, także dla kilku kopii tego samego blueprintu. |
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

## Kilka spawarek przy jednej matce — dokowanie 1.1

Zatrzymaj spawarki argumentem `stop`. Wklej pełny **[kod matki](StartShipPaoloDock/Script.cs)** do PB matki, a pełny **[kod spawarki](WelderPaoloDock/Script.cs)** do PB **każdej** spawarki. Samo zaktualizowanie matki nie zmienia odbiornika w starym skrypcie drona. Po kompilacji spawarka pozostaje zatrzymana lub podłączona; lot wymaga polecenia. Nie trzeba zmieniać nazw statków ani ręcznie nadawać ID.

We wszystkich tych skryptach pozostaw `DockChannel = "PaoloDock"` (także w Minerku). Wspólny kanał służy zgłoszeniom; odpowiedzi matka wysyła osobno do właściwego PB. Rozróżnia statki po rzeczywistym ID konektora, a LCD pokazuje także końcówkę ID przy nazwie. Nowa kopia blueprintu odrzuca odziedziczony port i matkę. Własny zapis tej samej spawarki zachowuje powiązanie po rekompilacji.

Argument **`dock`** prosi o wolny, działający konektor matki z dostępnym wylotem. Zajęty poprzedni port jest zastępowany innym; przy braku dostępnych portów dron czeka i ponawia zgłoszenia. Matka rezerwuje port dla konkretnego drona, a zgody na manewr wydaje kolejno. Obsługuje maksymalnie `DockClients = 16` klientów; porzucone rezerwacje wygasają. Faktycznie podłączony statek nadal zajmuje swój port. Pierwsze ręczne podłączenie pozwala wskazać konkretną matkę, gdy w zasięgu jest ich kilka.

Komendy spawarki: `dock` — powrót, `stop` — sterowanie ręczne, `wylot` — odlot obok bazy, `start` — budowanie, `reset` — reset zgłoszonych bloków **stacji budowy**, nie pamięci portów. Zachowano oryginalną obsługę pobierania komponentów i ładowania baterii.

**Kanał budowy jest oddzielny:** `Channel = "SpeedyWelder"` obsługuje `.job`/`.weld`. Dwa osobne stanowiska budowy potrzebują różnych `Channel` w dronie i odpowiadających mu skryptach stanowiska, ale mogą korzystać z jednej matki i wspólnego `DockChannel`. Ten wariant rozdziela dokowanie; nie dodaje podziału bloków między dwóch spawaczy tego samego zlecenia. Stary `DroneChannel` matki pozostaje obsługą pojedynczego drona starszego protokołu i nie jest używany przez nowe spawarki.

Sprawdzenia offline: kompilacja C# 5 względem bibliotek gry, przypadki jednoczesnych próśb, zajętych portów, wygaśnięcia rezerwacji, kopii blueprintu oraz odbioru osobnych odpowiedzi. Dokowanie fizyczne na serwerze wymaga sprawdzenia w grze.

## Panel kontroli doków matki

Wgraj pełny [StartShipPaoloDock/Script.cs](StartShipPaoloDock/Script.cs) do PB matki. Na **tym samym gridzie** nazwij osobny LCD **`[SEAI] DOK`**. Zostanie wykryty automatycznie w ciągu 10 sekund; nie wymaga nowej komendy.

Panel pokazuje ikony i liczbę połączonych statków, zgody na podejście, oczekujących, nazwy przydzielonych portów, ostatnie zgłoszenia RX i odpowiedzi TX oraz połączenia/odłączenia. Trzy statki na stronę; kolejne strony co 8 sekund. Nazwę obcego statku poznaje po fizycznym podłączeniu — wcześniej używa numeru jego konektora. Brak świeżego zgłoszenia przez 5 sekund oznacza brak sygnału, nawet gdy matka nadal nadaje odpowiedzi. Samo TX nie potwierdza odebrania wiadomości; „zadokowany” oznacza rzeczywisty stan Connected konektora.

Sam panel jest informacyjny: włącza wyłącznie oznaczony LCD (także podczas ECO) i rysuje raz na sekundę. Respektuje `Ignore` w nazwie panelu. Historia i liczniki dotyczą sesji PB. Wersja 1.1 sterownika dodatkowo poprawia rezerwacje portów opisane wyżej; zachowuje dotychczasowe sterowanie słońcem, energią, produkcją i lotem matki. Wygląd i działanie na serwerze wymagają sprawdzenia w grze.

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
| `kop` | Zacznij przy asteroidzie przed dziobem; jeśli jej nie ma, rozpocznij szukanie. |
| `stop` | Zatrzymaj automat, włącz tłumiki i oddaj sterowanie graczowi. |
| `kontynuuj` | Wznów przerwane zadanie w bieżącej sesji skryptu. |
| `dock` | Wycofaj się z kopania, zadokuj u matki i pozostań przy niej. |
| `reset` | Zapomnij bieżące zadanie. Zachowaj mapę, złoża, dok i logi. |
| `log` | Zapisz historię lotu w **Custom Data / Danych własnych PB**, bez zmiany sterowania. |
| `kop uran` / `start uran` | Leć do wcześniej zapisanego miejsca wydobycia danego surowca. |

Rodzaj rudy jest zapamiętywany na podstawie urobku. Kamera wykrywa asteroidę i powierzchnię, ale nie rozpoznaje złoża przez skałę. Komenda z nazwą surowca wymaga wcześniejszego zapisania miejsca jego wydobycia.

### Ustawienia kopania

Parametry znajdują się na samej górze kodu. Domyślne wartości w wersji **3.5.4**:

| Parametr | Wartość | Znaczenie |
|---|---:|---|
| `MinerDepth` | `20` | Głębokość w metrach od pozycji rozpoczęcia. |
| `MinerHoles` | `50` | Liczba otworów, dozwolone 1–100. |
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

Aktualizując kod, zachowaj dotychczasowy PB: mapa, port i logi są zapisane w jego **Storage**. Kompilacja nie uruchamia lotu i nie zachowuje aktywnej serii kopania — nową serię rozpocznij przez `start` lub `kop`.

**Stan 3.5.5:** obsługa nowej matki Pabla przesłanej 28.12.2026, ze wspólną tabelą klientów i rezerwacjami portów spawarek. Kanał koparki nadal `PaoloDock`, format wiadomości bez zmian. Brak wolnego portu od razu unieważnia zgodę; ostatnia pozycja pozostaje wskazówką powrotu. Przy zmianie przydziału w korytarzu koparka cofa się po poprzedniej osi, ale zgłasza już nowy port bez wymuszania starego przydziału na matce. Niedokończone ręczne `dock bind` po odłączeniu nie blokuje wyboru innego wolnego portu. Kopanie, mapa, ustawienia kamer i anten pozostają zachowane.

Kompilacja Source/Script oraz **212 sprawdzeń kopania i 269 radia, nawigacji, kamer, serwisu i logów** przeszły offline. Testy obejmują rzeczywiste metody przydziału i formowania wiadomości z przesłanego kodu Pabla, współpracę ze spawarką, pełne doki, późniejsze zwolnienie portu oraz symulowany lot. Fizyka, bloki i geometria korytarzy są atrapami; wymagane jest potwierdzenie w grze. Pełny Script.cs mieści się w limicie PB również po zamianie końców linii na CRLF. Zachowano automatyczne włączanie wszystkich kamer (także `[ZOOM]`), zoom i limity serwera, wycofanie ze skały i logi.

## Źródła i licencje

[CargoBatteryDashboard/Source.cs](CargoBatteryDashboard/Source.cs) to czytelne źródło Minerka, a [StartShipPaoloDock/Source.cs](StartShipPaoloDock/Source.cs) — matki z panelem doków. Do edytora PB wklejaj gotowy **`Script.cs`** — czytelne wersje przekraczają limit rozmiaru kodu PB.

Licencja projektu: **GNU GPLv3**, pełny tekst w [LICENSE.txt](LICENSE.txt).

Warianty StartShip i spawarka zachowują licencję MIT autora **pa0l0s**. Warunki znajdują się przy poszczególnych skryptach: [StartShip/LICENSE](StartShip/LICENSE), [StartShipSurvivalKit/LICENSE](StartShipSurvivalKit/LICENSE), [StartShipPaoloDock/LICENSE](StartShipPaoloDock/LICENSE), [WelderPaoloDock/LICENSE](WelderPaoloDock/LICENSE).
