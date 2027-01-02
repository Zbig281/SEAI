# SEAI — Space Engineers

> **Minerek 3.5.32 · MAS 1.2.34 · Spawarka 2.2.0 · Projektor Small 1.3.0 · Projektor Large 2.2.2**
>
> Do druku [Koparki](Projektor_Small_PB/Script.cs) i [dużego MAS](Projektor_Build_PB/Script.cs) służy ta sama [spawarka](Spawarka_PB/Script.cs). Wybierz kod stacji odpowiedni dla rozmiaru projektu. [Minerek](#minerek) ma osobny sterownik.

Skrypty do **Programmable Block** w Space Engineers 1: automatyczne kopanie, dokowanie radiowe, radar na LCD oraz zarządzanie i wyświetlanie stanu statku.

Główny projekt to **Minerek** — dronka górnicza współpracująca ze statkiem matką przez protokół **PaoloDock**. Gotowy kod do wklejenia znajdziesz zawsze w pliku `Script.cs` wybranego skryptu.

## Dostępne skrypty

| Skrypt | Zastosowanie |
|---|---|
| **[Minerek / CargoBatteryDashboard](CargoBatteryDashboard/Script.cs)** | Automatyczne kopanie, powrót z urobkiem, dokowanie, rozładunek, ładowanie, radar 3D i logi lotu. |
| [StartShipPaoloDock](StartShipPaoloDock/Script.cs) | Obsługa statku matki z radiowym udostępnianiem portów PaoloDock i panelem kontroli doków `[SEAI] DOK`. |
| [MAS — gospodarka](MAS_Base/Script.cs) | Magazyny, produkcja i ekrany matki. |
| [MAS — kontrola lotów](MAS_FlightControl_Performance/Script.cs) | Przydzielanie portów i sprawdzanie korytarzy lotu. Wgraj do osobnego PB matki. |
| [Spawarka](Spawarka_PB/Script.cs) | Jeden dron do obu rozmiarów grida. Dokowanie do matki i podejścia do stacji z rotorem. |
| [Projektor Small](Projektor_Small_PB/Script.cs) | MAS.Koparka, 291 bloków. Stacja buduje wnętrze przed poszyciem. |
| [Projektor_Build_PB](Projektor_Build_PB/Script.cs) | Stacja 2.2.2: pomijanie brakujących/zastąpionych assemblerów, kokpit, warstwy od środka, zaległe zadania i GPS; wbudowany MAS 2319 bloków. |
| [AutoScan TP](AutoScan/Script.cs) | Skanowanie, radar i moduł TP w jednym PB matki. Poprzedni osobny PB wyrzutni pozostaw wyłączony. |
| [Radar CTC](RadarCTC/Script.cs) | Śledzenie kontaktów na ekranach LCD. |
| Eskadra 0.3.7 | Wybierz skrypt dla danej roli. [Dowódca](Eskadra/Dowodca/Script.cs) · [Dron 1](Eskadra/Dron_1/Script.cs) · [Dron 2](Eskadra/Dron_2/Script.cs) |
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

**Kanały dokowania:** Minerek używa `DockChannel="PaoloDock"`. Spawarka **2.2.0** korzysta z natywnego protokołu Pabla `.dron/.port`: ma `DockChannel="PaoloWelder"`, zgodny z `DroneChannel` matki 1.2. Nie ustawiaj wszystkich nazw jednakowo. Matka obsługuje oba protokoły jednocześnie, rozpoznaje rzeczywiste ID konektora i odpowiada do właściwego PB. Nowa kopia blueprintu odrzuca odziedziczoną matkę i port; rekompilacja tej samej spawarki zachowuje powiązanie, ale zatrzymuje automat. Przy przejściu ze starszej spawarki SEAI 1.1 zapis portów jest pomijany; podłącz ją do matki lub wydaj `dock`.

Wersja **1.2** bazuje na nowym kodzie Pabla z 28.12.2026 i przywraca dodatek LCD. Argument **`dock`** prosi o wolny, działający konektor. Zajęty poprzedni port jest zastępowany innym; przy braku dostępnych portów dron czeka i ponawia zgłoszenia. Zachowano nową tabelę Pabla: maksymalnie 12 klientów, rezerwacje spawarek i kolejkę zgód na manewr. Faktycznie podłączony statek nadal zajmuje swój port. Pierwsze ręczne podłączenie pozwala wskazać konkretną matkę, gdy w zasięgu jest ich kilka.

**`DockCheckClearance = false`** wyłącza odmowę portu na podstawie uproszczonego obrysu korytarza, zgłaszaną wcześniej jako „zasłonięty wylot 0 m”. To ustawienie dla konstrukcji, której prześwit sprawdził gracz. Nie wyłącza sprawdzania zajętości, sprawności portu ani zgody matki. `true` przywraca oryginalną kontrolę geometryczną Pabla.

Spawarka 2.2.0 obsługuje komendy `start`, `kontynuuj`, `dock`, `stop`, `wylot`, `reset`. Szczegóły i instalacja obu PB poniżej. Dawne `odblokuj` i moduły lotu SEAI 1.8.x nie należą do nowej pary.

**Kanał budowy jest oddzielny:** `Channel = "SpeedyWelder"` obsługuje `.job`/`.weld`. Dwa osobne stanowiska budowy potrzebują różnych `Channel` w dronie i odpowiadających mu skryptach stanowiska, ale mogą korzystać z jednej matki i wspólnego `DockChannel`. Wariant stacji w tym repo przeznaczony jest dla jednej aktywnej spawarki na projekcję; nie rozdziela bloków między dwóch spawaczy. Nowa matka przyjmuje również zgłoszenia `.dron` na `DroneChannel = "PaoloWelder"`, a odpowiedzi dla obu protokołów wysyła unicastem. Spawarka musi obsługiwać odbiór skierowany do własnego PB.

Sprawdzenia offline: kompilacja C# 5 względem bibliotek gry, przypadki jednoczesnych próśb, zajętych portów, wygaśnięcia rezerwacji, kopii blueprintu oraz odbioru osobnych odpowiedzi. Dokowanie fizyczne na serwerze wymaga sprawdzenia w grze.

## Drukowanie MAS.Koparka na małym gridzie

1. Zatrzymaj drona poleceniem `stop`. Na stacji wgraj [Projektor Small 1.3.0](Projektor_Small_PB/Script.cs). W PB drona użyj [Spawarki 2.2.0](Spawarka_PB/Script.cs). Jeśli masz już tę wersję drona, wystarczy zmienić skrypt stacji.
2. Na małej głowicy zablokowanego rotora umieść projektor o nazwie `[SEAI] KOPARKA`. PB stacji może pozostać na dużym gridzie u podstawy rotora. Możesz też umieścić oba bloki na tym samym małym gridzie.
3. Wczytaj własny blueprint MAS.Koparka zgodny z wbudowanym planem. Przy nowej budowie połącz kostkę #125 nad tylnym reaktorem z podporą i dospawaj ją ręcznie. Przy wznowieniu zachowaj projekcję i pomiń `reset`.
4. Sprawdź anteny, odstęp minimum 100 m między środkiem grida budowy a środkiem matki oraz wolny dolot. Przy rotorze poczekaj na `SMALL / ROTOR / OK` na stacji i `SMALL 0.5 m` w dronie. Wydaj `start` w PB drona.

Stacja zleca najpierw 112 urządzeń. W tym czasie może dobrać pięć kostek mocujących oznaczonych jako **PODPORA**. Pozostałe 173 bloki poszycia czekają, również gdy nie ma dostępu do urządzenia. Numer celu sprawdzisz w Echo i nad recepturą na klawiaturze PB. Polecenie `gps` odświeża listę zablokowanych celów w Custom Data.

Kolejność sprawdzono w symulacji. W grze spawarka może jednocześnie postawić sąsiednie bloki objęte zasięgiem głowicy.

## Drukowanie dużego MAS — spawarka 2.2.0 i projektor 2.2.2

Nowa para oparta na kodzie Pabla ([pa0l0s/SpaceEngineersScripts](https://github.com/pa0l0s/SpaceEngineersScripts/tree/5356059feae4bdd23710d235b963ca26e01b0fd6), MIT). Wcześniejsze moduły lotu SEAI 1.8.x nie są częścią tej wersji.

1. Na spawarce uruchom `stop`.
2. Do **Edit PB STACJI PRZY PROJEKTORZE** wklej cały [Projektor_Build_PB/Script.cs](Projektor_Build_PB/Script.cs).
3. Do **Edit PB SPAWARKI** wklej cały [Spawarka_PB/Script.cs](Spawarka_PB/Script.cs).
4. Gdy stacja zakończy wczytywanie i pokaże `LISTA OK`, na spawarce daj `start` lub `kontynuuj`.

Lista MAS_MobileBase v_1_0 (2319 bloków) jest wbudowana. Nie wklejaj jej ponownie do kodu ani Custom Data. Zachowaj istniejące ustawienie projekcji. Fizycznie istniejące bloki są odczytywane od nowa; odrzucenia podejść z wersji 1.8.x nie są importowane. Rekompilacja zatrzymuje automat.

**Kokpit obserwatora** dodatek wyłącznie graficzny. Nazwij kokpit stanowiska **`[SEAI] BUDOWA`**, na tym samym gridzie co PB projektora. Jeden dostępny kokpit zostaje wykryty automatycznie; przy kilku użyj tagu. Znaleziony kokpit pozostaje wybrany podczas budowania kolejnych kokpitów. Bloki zadokowanego drona nie są wybierane.

| Ekran Flight Seat (`LargeBlockCockpitSeat`, sześć ekranów) | Informacja |
|---|---|
| 0 — środek | Duży procent **obecności bloków**, liczba stojących / plan, warstwa i zadanie. To nie procent dospawania szkieletów. |
| 1 — lewy górny | Symbol narzędzia, faza spawarki, odległość od PB, wiek sygnału, przydzielony blok. |
| 2 — prawy górny | Ikona celu GPS, duży identyfikator `B...`, licznik zaległych. Cele zmieniają się co 8 sekund. Pełne współrzędne są w Custom Data PB. |
| 3 — mały nad klawiaturą | Duży numer bloku i krótki stan pracy z ikoną narzędzia. |
| 4 — lewy dolny | Bateria jak w telefonie: jasny zaokrąglony obrys, kolorowe wypełnienie, procent w środku, moc netto i stan projektora. |
| 5 — prawy dolny | Aktualny blok, prawdziwa ikona komponentu z gry, duża ilość i nazwa. Jeden rodzaj materiału na stronę, zmiana co 4 sekundy. |

Bateria stanowiska: zielona powyżej 50%, żółta powyżej 25% do 50%, czerwona przy 25% i mniej. Ruchomy akcent tylko podczas ładowania, wewnątrz rzeczywistego wypełnienia; nie symuluje przyrostu energii. Wartość jest sumą baterii własnego grida. Materiały pokazują pełną recepturę aktualnego bloku, nie brakujące sztuki ani stan magazynu drona. Powtórzone składniki są sumowane do wyświetlenia (np. SteelPlate 20 + 5 = 25), bez zmiany receptury budowy.

`AutoCockpitLayout=true` rozpoznaje konkretnie Flight Seat i przenosi materiały na ekran 5; ekran 3 jest wtedy krótkim statusem. Kokpity pięcioekranowe, np. OpenCockpitLarge, zachowują mapowanie materiałów na 3 i energii na 4. Dla całkowicie ręcznego przypisania ustaw `AutoCockpitLayout=false` i numery `Screen...`.

Trzy kreski oznaczają świeżą telemetrię spawarki, `X` brak świeżego sygnału — nie pomiar siły anteny. Stan „LOT / OBSŁUGA DOKU” jest zbiorczy, bo dotychczasowy pakiet nie rozróżnia dokładniej tych etapów. Współrzędne nie są rozsyłane; ekran używa tych samych identyfikatorów co prywatny eksport GPS. Nieaktualny cel jest ukrywany podczas ponownej oceny geometrii. Ekrany odświeżane maksymalnie raz na sekundę; dobór kokpitu i baterii co 10 sekund. `CockpitDisplays=false` wyłącza dodatek, `ScreenBuild/Drone/Gps/Parts/Power` pozwalają zmienić numery ekranów (`-1` pomija ekran).

Przy wznawianiu druku zachowaj ustawienie projekcji. W przypadku starych szkieletów przenośników sprawdź ręcznie poziom spawania.

**Istniejący pancerz (2.1.4):** bez ponownych lotów kontrolnych po starym wpisie „może niedospawany”. Skan usuwa takie wpisy z kolejki, zapisanych oznaczeń i GPS. PB gry 1.211.019 udostępnia obecność pancerza, ale nie jego integralność; obecny pancerz jest więc akceptowany bez potwierdzania 100%. Dotyczy to również pozostawionych ram pancerza — ich dokończenie ocenia gracz. Brakujący blok nadal jest budowany, rozpoczęty przez drona bieżący cykl trwa do normalnego zakończenia, a dostępna integralność urządzeń nadal jest sprawdzana. Usunięty pancerz automatycznie wraca jako brakujący.

**Wybór podejścia:** stacja dostaje bieżącą pozycję spawarki. Dla wybranego bloku porządkuje punkty jego ścian według odległości od drona i sprawdza korytarz na rzeczywiście istniejących komórkach grida. Najbliższe drożne podejście zostaje przydzielone na cały dolot i spawanie. Przemieszczenie drona i ponowny skan stacji nie zmieniają tego przydziału. Kamery i wieżyczki zachowują specjalne kierunki spawania Pabla wynikające z ich modeli.

**Nieudana próba:** raport zawiera konkretny blok, komórkę i stronę. Ta strona jest odkładana, a ten sam blok ma pierwszeństwo do próby od następnej najbliższej strony. Po wejściu w korytarz dron najpierw wycofuje się tym samym kierunkiem; stacja czeka z nowym przydziałem do końca wycofania. Brak ruchu przez 10 sekund przy zadanym locie odrzuca podejście. Postój celowy i samo spawanie nie są taką blokadą. Jeśli nie ma żadnego dostępnego podejścia, stacja pokazuje brak dojścia i wybiera inne możliwe zadanie. `reset` czyści zapamiętane odrzucenia; nie zmienia projekcji ani istniejących bloków.

**Lot:** sterowanie, oblot stacji/matki, precyzyjne podejście, wycofanie i dokowanie pochodzą z bazy Pabla. Wycofanie kończy się za granicą zbudowanych bloków w danym kierunku; nie ma dawnej osobnej trasy SEAI ograniczonej do 10 m. Nie ma też starego oczekiwania na 9/9 promieni ani losowych prób odklinowania. Brak ruchu podczas samego wycofania kończy się postojem z komunikatem.

Przy aktualizacji dużej stacji zachowaj ustawienie projekcji. Na postoju wgraj [projektor 2.2.2](Projektor_Build_PB/Script.cs), poczekaj na `LISTA OK` oraz `LARGE 2.5 m` w spawarce 2.2.0 i wydaj `kontynuuj`. Pomiń `reset`.

**Zaległe zadania 2.1.4:** po wyczerpaniu podejść albo potrzebnych podpór blok pozostaje niedokończony, z numerem, warstwą i komórką na panelu. Kolejka sprawdza następne zadania w porządku warstw, nadal chroniąc ostatnie dojście do wnętrza. Nie dobiera celu do posiadanych materiałów. Zmiana zaobserwowanej geometrii uruchamia ponowną próbę; przy braku dostępnych zadań ponawia co 15 sekund. Sam upływ czasu nie cofa trwającego przeglądu kolejki. Zaległe bloki nie są oznaczane jako ukończone. Już zlecony blok pozostaje przypisany na czas lotu i uzupełniania.

**GPS miejsc do odsłonięcia:** znane zaległe zadania zapisują się automatycznie w **Custom Data PB projektora**, maksymalnie co 5 sekund, także podczas sortowania i wyboru podejścia. `gps` wymusza natychmiastowe odświeżenie. Pusta lista też odświeża sekcję i usuwa stare linie GPS. Wskazania oparte na poprzedniej geometrii lub usuniętej przeszkodzie znikają do czasu ponownej oceny; nie oznacza to ukończenia zadania budowy. Zaimportowane znaczniki na osobistej liście GPS trzeba usunąć ręcznie — PB aktualizuje tylko tekst Custom Data. Otwórz ponownie Custom Data i skopiuj wybraną linię `GPS:...`. W **K → GPS → Nowy ze schowka** dodaj ją do swojej listy i zaznacz **Pokaż na HUD**. `SEAI B... CEL` wskazuje środek niedostępnego bloku. `SEAI B... PRZESZKODA` wskazuje rzeczywiście zajętą komórkę na najbliższym sprawdzonym podejściu, jeśli taka została zmierzona. To nie jest komplet wszystkich przeszkód ani polecenie rozebrania celu. Eksport obejmuje pierwszych 8 zaległych zadań; ponowne `gps` zastępuje poprzednią sekcję, zachowując pozostałe Custom Data. Po przesunięciu/obrocie konstrukcji wyeksportuj aktualne pozycje i zastąp stare znaczniki. Samo PB nie dopisuje GPS do HUD i nie wysyła tych znaczników na czat ani przez IGC. Dostęp do Custom Data podlega uprawnieniom PB; frakcji udostępnij je ręcznie. Protokół pracy stacja–spawarka pozostaje bez zmian.

**Kolejka 2.1 — warstwa po warstwie:** najdłuższa oś projektu, od końca bliższego mocowaniu. W każdej warstwie najpierw conveyory i urządzenia, od środka przekroju ku bokom, potem pancerz. Przypadkowo rozpoczęty pancerz nie ma już globalnego pierwszeństwa. Blok wielokomórkowy należy do pierwszej zajmowanej warstwy i pozostaje jednym zadaniem. W tym trybie warstwowym dawna kolejność `O` z listy nie steruje wyborem.

**Mocowania i dostęp:** jeśli element wnętrza nie ma jeszcze mocowania, stacja dobiera potrzebny łańcuch podpór z grafu blueprintu. Przed postawieniem nowego bloku sprawdza, czy nie zamknie on ostatniego prostego podejścia do innego niedokończonego elementu. Jeśli zamknie, tamten element lub jego podpora powstaje wcześniej. To uzasadnione wyjątki od kolejności warstw, widoczne na panelu; nie dobór bloku do materiałów w cargo. Brak dojścia do wnętrza nie uruchamia zastępczej budowy zamykającego je pancerza. Najbliższa drożna strona nadal określa podejście do wybranego zadania.

Po ręcznym usunięciu bloku należącego do projektu kolejny skan odświeża powiązane przejścia i odrzucenia podejść, bez resetu planu. Już zamkniętego wnętrza automat sam nie rozbiera. Kontrola modeluje zajęte komórki i proste podejścia, nie fizykę kadłuba ani przypadkowe spawanie sąsiadów przez obszar działania głowicy.

**Materiały:** następny blok jest stały również podczas uzupełniania. Dron bierze materiały na niego i kolejne pozycje, korzystając z rzeczywistego `MaxVolume` własnych kontenerów i konektorów. `MaxCargoKg=0` wyłącza dawny limit masy 10 t. Oddaje zbędne komponenty; bazowa procedura Pabla może odlecieć z niepełnym zapasem kolejnych bloków, jeśli na bieżący blok wystarcza, a reszta nie jest dostępna. Powrót baterii 35%, gotowość do pracy od 60%. Własne urządzenia sterowane są tylko na gridzie spawarki; przeładunek korzysta z magazynów podłączonej matki.

| Ustawienie / komenda | Zastosowanie |
|---|---|
| `Channel = "SpeedyWelder"` | Taki sam w spawarce i stacji. Protokół W2 wymaga aktualizacji obu PB. |
| `DockChannel = "PaoloWelder"` | Kanał doków matki, osobny od budowy. Matki nie trzeba podmieniać. |
| `start`, `kontynuuj` | Uruchomienie budowy, również poza portem. |
| `dock` | Powrót do matki; po rozpoczętym podejściu najpierw wycofanie. |
| `stop` | Zatrzymanie automatu i zwrot sterowania. |
| `wylot` | Ręcznie zlecony odlot z portu bez rozpoczynania budowy. |
| `reset` | Zapomnij zgłoszenia ukończenia/nieudanych podejść; ponownie oceń konstrukcję. |
| `Clear = 0` (stacja) | Korytarz jednej komórki large grid, bez dodatkowych komórek po bokach. |

Jedna aktywna spawarka na stację. Log w Custom Data spawarki: `=== DZIENNIK DRONA ===`. Wczytywanie listy, umieszczanie bloków, kolejka i sprawdzanie korytarzy są podzielone na wywołania PB. Pozycja, właściciel sesji i raporty mają identyfikatory oraz kontrolę powtórzeń; stare raporty nie odrzucają nowego podejścia.

Sprawdzenia offline 2.1: Source/Script projektora kompilują się jako C# 5 przeciw lokalnym DLL bez ostrzeżeń; kod spawarki jest identyczny bajtowo z 2.0. Testy pary obejmują geometrię/graf mocowań MAS, obrócone podejścia, trwały przydział podczas uzupełniania, brak Motorów przy zapasie płyt stalowych, usuwanie blokad i kolejność wnętrze/pancerz. Model budowy doszedł do 2319/2319 bloków od obu końców MAS; wyjątki kolejki dotyczyły wyłącznie podpór lub zachowania dostępu. To model komórek/API, bez fizyki Havok. Lot i pełny cykl fizyczny na serwerze pozostają niepotwierdzone.

## Panel kontroli doków matki

Wgraj pełny [StartShipPaoloDock/Script.cs](StartShipPaoloDock/Script.cs) do PB matki. Na **tym samym gridzie** nazwij osobny LCD **`[SEAI] DOK`**. Zostanie wykryty automatycznie w ciągu 10 sekund; nie wymaga nowej komendy.

Panel pokazuje ikony i liczbę połączonych statków, zgody na podejście, oczekujących, nazwy przydzielonych portów, ostatnie zgłoszenia RX i odpowiedzi TX oraz połączenia/odłączenia. Trzy statki na stronę; kolejne strony co 8 sekund. Nazwę obcego statku poznaje po fizycznym podłączeniu — wcześniej używa numeru jego konektora. Brak świeżego zgłoszenia przez 5 sekund oznacza brak sygnału, nawet gdy matka nadal nadaje odpowiedzi. Samo TX nie potwierdza odebrania wiadomości; „zadokowany” oznacza rzeczywisty stan Connected konektora.

Sam panel jest informacyjny: włącza wyłącznie oznaczony LCD (także podczas ECO) i rysuje raz na sekundę. Respektuje `Ignore` w nazwie panelu. Historia i liczniki dotyczą sesji PB. Wersja 1.2 zachowuje sterowanie słońcem, energią, produkcją i lotem z nowego kodu Pabla. Podgląd i 108 kontroli LCD sprawdzono offline; wyświetlanie na serwerze wymaga potwierdzenia w grze.

## Minerek

**Minerek 3.5.32** przechowuje wejście i kierunek serii kopania. Przed aktualizacją zatrzymaj drona poza tunelem lub w doku. Wklej cały [kod do PB](CargoBatteryDashboard/Script.cs) i sprawdź stan przed wznowieniem.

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

Aktualizując kod, zachowaj dotychczasowy PB. Minerek zapisuje mapę, port i logi w **Storage**, a trasę serii także w Custom Data własnej kabiny. Po restarcie w locie sprawdź stan i użyj `kontynuuj`, aby wznowić zapisaną serię. Nową serię rozpocznij przez `start` lub `kop`.

**Stan 3.5.7:** samo `kop` uruchamia sterownik kopania z aktualnej pozycji i orientacji. Wcześniej nietrafiony promień przed dziobem przełączał tę komendę na autonomiczne szukanie. Teraz kamera wykonuje lokalny pomiar przed wiertłami; puste trafienie nie zmienia zadania ani kierunku. `start` nadal uruchamia pełną wyprawę, a `kop uran` / `start uran` lot do zapisanego złoża. Przed `kop` zatrzymaj statek; po `stop` bieżącą serię wznawia `kontynuuj`. Zakończenie serii nadal zleca powrót do matki. Zachowano mapę, port, ustawienia kamer, anten i obsługę nowej matki z 3.5.5/3.5.6, w tym „RADIO OK / BRAK PRZYDZIALU” po NoPort.

Kompilacja Source/Script Minerka przeszła offline. **216 kontroli kopania** oraz **307 kontroli radia, nawigacji, serwisu i logów** z matką SEAI 1.2 przeszły. Pełny porządek wywołań lotu z Main sprawdzono od startu w doku, przez dwa powroty z pełnym cargo i wznowienia tej samej trasy, do ukończenia 9 × 30 m i końcowego dokowania. Ten podstawowy cykl przechodził także przed 3.5.8; test nie odtworzył zgłoszonego utknięcia po rozładunku. Dodatkowe kontrole obejmują nowy zapis serwisu, brak ładowania, niesprawną baterię, obce gridy, oczekiwanie na zgodę oraz STOP. Bloki, zasoby i fizyka są atrapami; wymagane jest potwierdzenie w grze. Pełny Script.cs mieści się w limicie PB także przy CRLF.

## Źródła i licencje

[CargoBatteryDashboard/Source.cs](CargoBatteryDashboard/Source.cs) to źródło Minerka, a [StartShipPaoloDock/Source.cs](StartShipPaoloDock/Source.cs) — nowy kod Pabla z dodatkiem panelu doków. Do edytora PB wklejaj gotowy **`Script.cs`** — źródło Minerka przekracza limit rozmiaru kodu PB.

Licencja projektu: **GNU GPLv3**, pełny tekst w [LICENSE.txt](LICENSE.txt).

Kod **pa0l0s** zachowuje licencję MIT. Warunki znajdziesz przy skryptach [StartShip](StartShip/LICENSE), [StartShipSurvivalKit](StartShipSurvivalKit/LICENSE), [StartShipPaoloDock](StartShipPaoloDock/LICENSE), [kontroli lotów MAS](MAS_FlightControl_Performance/LICENSE), [spawarki](Spawarka_PB/LICENSE), [projektora Large](Projektor_Build_PB/LICENSE) i [projektora Small](Projektor_Small_PB/LICENSE).
