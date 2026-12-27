// SEAI / STATEK KOSMICZNY 2.4 - duzy Fotel kontroli + Survival Kit.
// Wklej CALOSC do PB. Piec ekranow fotela i glowny ekran Survival Kit; tylko grid PB.
// 0 srodek: lot; 1 lewy: baterie; 2 prawy gorny: H2 / uran;
// 3 lewy dolny: O2; 4 prawy dolny: zapas i produkcja alg.
// Baterie: %, zapas, ladowanie, pobor i czas razem, bez przewijania.
// SOLAR OFF: lot, H2 (bilans netto z 5 s), prognoza pelnego hamowania w kosmosie.
// Run: sollar = WLACZ/WYLACZ ustawianie GORY fotela do slonca.
// sollar on / sollar off / stop; refresh = ponowny wybor blokow.
// Po kompilacji/restarcie SOLAR OFF. Pierwsze wlaczenie: gora mniej wiecej do slonca.
// Radar: srodek = dach do slonca, gora kola = przod statku. Znacznik po pomiarze kierunku.
// Sterowanie oddaje zyroskopy pilotowi, podczas dokowania, blokady podwozia i grawitacji.

const string CockpitName = ""; // Przy kilku fotelach: dokladna nazwa wybranego.
const string CockpitSubtype = "OpenCockpitLarge";
const string SurvivalKitName = ""; // Puste = wszystkie Survival Kity na wlasnym gridzie.
readonly int FlightScreen = 0;
readonly int BatteryScreen = 1;
readonly int FuelScreen = 2;
readonly int OxygenScreen = 3;
readonly int AlgaeScreen = 4;
const double ScanSeconds = 5;
const double InventorySeconds = 1;
const double BatterySampleSeconds = 5; // Pierwsza prognoza po 5 s rzeczywistej zmiany energii.
const double SolarThreshold = 0.95;
const double SolarTurnRate = 0.12; // rad/s, maks. okolo 7 stopni/s.
const double PilotDelaySeconds = 5;
const double SolarGravityLimit = 0.05; // m/s2; ten regulator jest do kosmosu.
const string SolarIgnoreTag = "[NO SOLAR]";
// Zbiorniki modowane o nierozpoznanym subtype: dodaj [H2] lub [O2] do ich nazwy.
const string HydrogenTag = "[H2]";
const string OxygenTag = "[O2]";

readonly List<IMyCockpit> cockpits = new List<IMyCockpit>();
readonly List<IMyBatteryBlock> batteries = new List<IMyBatteryBlock>();
readonly List<IMyGasTank> tanks = new List<IMyGasTank>();
readonly List<IMyThrust> thrusters = new List<IMyThrust>();
readonly List<IMyShipConnector> connectors = new List<IMyShipConnector>();
readonly List<IMyReactor> reactors = new List<IMyReactor>();
readonly List<IMyTerminalBlock> ownBlocks = new List<IMyTerminalBlock>();
readonly List<IMyTerminalBlock> survivalKits = new List<IMyTerminalBlock>();
readonly List<MyInventoryItem> foodItems = new List<MyInventoryItem>();
// Positive Food stat in installed PhysicalItems_Food.sbc. Excludes raw meat/spoiled food,
// algae/grain ingredients, seeds, medicines and power kits. Drinks also restore Food.
readonly HashSet<string> edibleSubtypes = new HashSet<string>
{
    "ClangCola", "CosmicCoffee", "Fruit", "Mushrooms", "Vegetables",
    "MammalMeatCooked", "InsectMeatCooked",
    "MealPack_KelpCrisp", "MealPack_FruitBar", "MealPack_GardenSlaw", "MealPack_RedPellets",
    "MealPack_Chili", "MealPack_Ramen", "MealPack_Flatbread", "MealPack_FruitPastry",
    "MealPack_VeggieBurger", "MealPack_GreenPellets", "MealPack_Curry", "MealPack_Dumplings",
    "MealPack_Spaghetti", "MealPack_Lasagna", "MealPack_Burrito", "MealPack_FrontierStew",
    "MealPack_SearedSabiroid", "MealPack_SteakDinner", "MealPack_Unknown", "MealPack_FoodPaste",
    "MealPack_SynthLoaf", "MealPack_ClangCrunchies", "MealPack_BananaBeef", "MealPack_Hardtack"
};
readonly List<IMySolarPanel> solarPanels = new List<IMySolarPanel>();
readonly List<IMyGyro> solarGyros = new List<IMyGyro>();
readonly List<IMyGyro> claimedGyros = new List<IMyGyro>();
readonly List<IMyLandingGear> landingGears = new List<IMyLandingGear>();
readonly List<IMyShipMergeBlock> mergeBlocks = new List<IMyShipMergeBlock>();
readonly List<IMyShipController> shipControllers = new List<IMyShipController>();
readonly List<IMyRemoteControl> remoteControls = new List<IMyRemoteControl>();
readonly List<AlgaeFarm> farms = new List<AlgaeFarm>();
readonly MyItemType algaeType = new MyItemType("MyObjectBuilder_PhysicalObject", "Algae");
readonly SunTracker sun = new SunTracker();
readonly FuelTrend fuelTrend = new FuelTrend();
readonly double[] brakeForces = new double[6];
double clock, pilotUntil, solarLight = -1, algaeCount, algaePerHour, farmNext = -1, cycleMin, cycleMax;
double foodCount;
int activeFarms;
long solarSensorId;

class AlgaeFarm
{
    public IMyFunctionalBlock Block;
    public IMySolarFoodGenerator Api;
}
readonly StringBuilder measure = new StringBuilder();
readonly Color black = new Color(0, 0, 0);
readonly Color white = new Color(225, 241, 252);
readonly Color dim = new Color(160, 186, 202);
readonly Color cyan = new Color(75, 220, 255);
readonly Color green = new Color(100, 245, 164);
readonly Color amber = new Color(255, 195, 70);
readonly Color red = new Color(255, 100, 100);

IMyCockpit cockpit;
IMyTextSurface screen;
Vector2 origin;
float scale, height;
double scanAge = 999, inventoryAge = 999;
double stored, capacity, input, output, hydrogen, hydrogenCapacity, oxygen, oxygenCapacity;
double uranium, speed, brakeSeconds, brakeMetres;
string fuelKey = "", brakeStatus = "POMIAR";
int batteryCount, disabledBatteries, h2Count, h2Stockpile, h2Off;
int o2Count, o2Stockpile, o2Off, unknownTanks, reactorCount;
bool docked, connectable, dampeners;
long scannedGrid;
double batterySampleAge, batterySampleStored, batteryRateMW;
bool batterySampleStarted, batteryEstimateReady;
string batteryKey = "", batterySampleKey = "";

public Program()
{
    Runtime.UpdateFrequency = UpdateFrequency.Update10;
    RecoverSolarGyros();
}

public void Main(string argument, UpdateType updateSource)
{
    try { RunDashboard(argument); }
    catch (Exception) { sun.SetEnabled(false); ReleaseSolarGyros(); throw; }
}

void RunDashboard(string argument)
{
    double dt = Math.Max(0, Runtime.TimeSinceLastRun.TotalSeconds);
    clock += dt;
    scanAge += dt;
    inventoryAge += dt;
    string command = (argument ?? "").Trim().ToLowerInvariant();
    bool refresh = command == "refresh";
    if (refresh) { batterySampleStarted = false; batteryEstimateReady = false; fuelTrend.Reset(); }
    if (command == "sollar" || command == "solar")
    {
        sun.SetEnabled(!sun.Enabled);
        ReleaseSolarGyros();
        refresh = true;
    }
    else if (command == "sollar on" || command == "solar on")
    { sun.SetEnabled(true); refresh = true; }
    else if (command == "sollar off" || command == "solar off" || command == "stop")
    { sun.SetEnabled(false); ReleaseSolarGyros(); }
    if (refresh || scanAge >= ScanSeconds || scannedGrid != Me.CubeGrid.EntityId ||
        (cockpit != null && (!Own(cockpit) || !cockpit.IsFunctional))) Scan();
    ReadShip();
    UpdateBatteryEstimate(dt);
    fuelTrend.Tick(hydrogen, fuelKey, dt, hydrogenCapacity > 0);
    ReadBraking();
    if (inventoryAge >= InventorySeconds) ReadInventories();
    SolarTick(dt);

    Echo("SEAI / STATEK KOSMICZNY 2.4\nTylko grid PB: " + Me.CubeGrid.EntityId +
        "\nBaterie: " + batteryCount + " | " + Percent(stored, capacity, true) +
        " | " + (stored * 1000).ToString("0.0") + "/" + (capacity * 1000).ToString("0.0") + " kWh" +
        "\nMoc z/do baterii: " + Power(output) + " / " + Power(input) +
        "\n" + BatteryTimeLabel() + ": " + BatteryTimeValue() +
        "\nH2: " + h2Count + " | " + Percent(hydrogen, hydrogenCapacity, true) +
        " | " + Litres(hydrogen) + "/" + Litres(hydrogenCapacity) + " | Stockpile: " + h2Stockpile +
        "\nO2: " + o2Count + " | " + Percent(oxygen, oxygenCapacity, true) +
        " | " + Litres(oxygen) + "/" + Litres(oxygenCapacity) +
        "\nH2 bilans: " + FuelFlowText() + " | czas: " + FuelTimeText() +
        "\nHamowanie: " + BrakeDistanceText() + " | " + BrakeTimeText() + " | " + brakeStatus +
        "\nReaktory: " + reactorCount + " | uran: " + uranium.ToString("0.00") + " kg" +
        "\nNierozpoznane zbiorniki: " + unknownTanks +
        "\nSOLAR " + (sun.Enabled ? "ON" : "OFF") + " | " + sun.Status +
        " | dach: " + (solarLight < 0 ? "brak czujnika" : (solarLight * 100).ToString("0.0") + "%") +
        "\nAlgi na gridzie: " + algaeCount.ToString("0.##") + " szt." +
        "\nJedzenie/napoje na gridzie: " + foodCount.ToString("0.##") + " szt." +
        "\nSurvival Kit: " + survivalKits.Count + " | ekran 0: H2, O2, prad, jedzenie" +
        "\nFarmy aktywne: " + activeFarms + "/" + farms.Count + " | tempo API: " + algaePerHour.ToString("0.0") + " szt./h" +
        "\nNajblizsza partia: " + SecondsText(farmNext) + " | cykl farmy (1 szt.): " + FarmCycles());

    DrawSurvivalKits(); // Works independently of the cockpit, including while SOLAR is on.
    if (!ValidScreens()) return;
    if (SelectSurface(FlightScreen)) DrawFlight();
    if (SelectSurface(BatteryScreen)) DrawBattery();
    if (SelectSurface(FuelScreen)) DrawFuel();
    if (SelectSurface(OxygenScreen)) DrawOxygen();
    if (SelectSurface(AlgaeScreen)) DrawAlgae();
}

void Scan()
{
    ReleaseSolarGyros();
    scanAge = 0;
    inventoryAge = 999;
    scannedGrid = Me.CubeGrid.EntityId;
    GridTerminalSystem.GetBlocksOfType(batteries, b => b.CubeGrid == Me.CubeGrid);
    batteries.Sort((a, b) => a.EntityId.CompareTo(b.EntityId));
    GridTerminalSystem.GetBlocksOfType(tanks, b => b.CubeGrid == Me.CubeGrid);
    tanks.Sort((a, b) => a.EntityId.CompareTo(b.EntityId));
    GridTerminalSystem.GetBlocksOfType(thrusters, b => b.CubeGrid == Me.CubeGrid);
    GridTerminalSystem.GetBlocksOfType(connectors, b => b.CubeGrid == Me.CubeGrid);
    GridTerminalSystem.GetBlocksOfType(reactors, b => b.CubeGrid == Me.CubeGrid);
    GridTerminalSystem.GetBlocksOfType(cockpits, c => c.CubeGrid == Me.CubeGrid && c.IsFunctional &&
        c.BlockDefinition.SubtypeId == CockpitSubtype &&
        (CockpitName.Length == 0 || c.CustomName == CockpitName));
    cockpit = cockpits.Find(c => c.IsMainCockpit) ?? cockpits.Find(c => c.IsUnderControl);
    if (cockpit == null && cockpits.Count == 1) cockpit = cockpits[0];
    GridTerminalSystem.GetBlocksOfType(ownBlocks, b => b.CubeGrid == Me.CubeGrid);
    solarPanels.Clear(); solarGyros.Clear(); farms.Clear(); survivalKits.Clear();
    landingGears.Clear(); mergeBlocks.Clear(); shipControllers.Clear(); remoteControls.Clear();
    foreach (var b in ownBlocks)
    {
        if (b.BlockDefinition.TypeIdString == "MyObjectBuilder_SurvivalKit" &&
            (SurvivalKitName.Length == 0 || b.CustomName == SurvivalKitName)) survivalKits.Add(b);
        var panel = b as IMySolarPanel;
        if (panel != null && !b.CustomName.Contains(SolarIgnoreTag)) solarPanels.Add(panel);
        var gyro = b as IMyGyro;
        if (gyro != null && !b.CustomName.Contains(SolarIgnoreTag)) solarGyros.Add(gyro);
        var gear = b as IMyLandingGear; if (gear != null) landingGears.Add(gear);
        var merge = b as IMyShipMergeBlock; if (merge != null) mergeBlocks.Add(merge);
        var controller = b as IMyShipController; if (controller != null) shipControllers.Add(controller);
        var remote = b as IMyRemoteControl; if (remote != null) remoteControls.Add(remote);
        var functional = b as IMyFunctionalBlock;
        IMySolarFoodGenerator food;
        if (functional != null && b.BlockDefinition.SubtypeId.IndexOf("AlgaeFarm", StringComparison.OrdinalIgnoreCase) >= 0 &&
            b.Components != null && b.Components.TryGet<IMySolarFoodGenerator>(out food) && food != null)
            farms.Add(new AlgaeFarm { Block = functional, Api = food });
    }
}

bool Own(IMyTerminalBlock block)
{
    return block != null && !block.Closed && block.CubeGrid == Me.CubeGrid;
}

void ReadShip()
{
    stored = capacity = input = output = hydrogen = hydrogenCapacity = oxygen = oxygenCapacity = speed = 0;
    batteryCount = disabledBatteries = h2Count = h2Stockpile = h2Off = 0;
    o2Count = o2Stockpile = o2Off = unknownTanks = 0;
    docked = connectable = dampeners = false;
    measure.Clear();
    measure.Append(Me.CubeGrid.EntityId).Append('/');
    foreach (var b in batteries)
    {
        if (!Own(b)) continue;
        batteryCount++;
        stored += b.CurrentStoredPower;
        capacity += b.MaxStoredPower;
        input += b.CurrentInput;
        output += b.CurrentOutput;
        if (!b.IsWorking) disabledBatteries++;
        measure.Append(b.EntityId).Append(':').Append(b.IsWorking).Append(':')
            .Append((int)b.ChargeMode).Append(':').Append(b.MaxStoredPower).Append(';');
    }
    batteryKey = measure.ToString();
    measure.Clear();
    measure.Append(Me.CubeGrid.EntityId).Append('/');
    foreach (var t in tanks)
    {
        if (!Own(t)) continue;
        int gas = TankKind(t);
        if (gas == 1)
        {
            h2Count++;
            hydrogenCapacity += t.Capacity;
            hydrogen += t.Capacity * t.FilledRatio;
            measure.Append(t.EntityId).Append(':').Append(t.IsWorking).Append(':')
                .Append(t.Stockpile).Append(':').Append(t.Capacity).Append(';');
            if (t.Stockpile) h2Stockpile++;
            if (!t.IsWorking) h2Off++;
        }
        else if (gas == 2)
        {
            o2Count++;
            oxygenCapacity += t.Capacity;
            oxygen += t.Capacity * t.FilledRatio;
            if (t.Stockpile) o2Stockpile++;
            if (!t.IsWorking) o2Off++;
        }
        else unknownTanks++;
    }
    foreach (var c in connectors)
    {
        if (!Own(c)) continue;
        docked |= c.Status == MyShipConnectorStatus.Connected;
        connectable |= c.Status == MyShipConnectorStatus.Connectable;
    }
    measure.Append(docked);
    fuelKey = measure.ToString();
    batteryKey += docked.ToString();
    if (Own(cockpit))
    {
        speed = Math.Max(0, cockpit.GetShipSpeed());
        dampeners = cockpit.DampenersOverride;
    }
}

int TankKind(IMyGasTank tank)
{
    bool h = tank.CustomName.IndexOf(HydrogenTag, StringComparison.OrdinalIgnoreCase) >= 0;
    bool o = tank.CustomName.IndexOf(OxygenTag, StringComparison.OrdinalIgnoreCase) >= 0;
    if (h && o) return 0;
    if (h) return 1;
    if (o) return 2;
    string subtype = tank.BlockDefinition.SubtypeId;
    if (subtype.IndexOf("Hydrogen", StringComparison.OrdinalIgnoreCase) >= 0) return 1;
    // The original large vanilla oxygen tank has an empty subtype ID.
    if (subtype.Length == 0 || subtype.IndexOf("Oxygen", StringComparison.OrdinalIgnoreCase) >= 0) return 2;
    return 0; // Do not silently count unknown modded gases as oxygen.
}

void ReadInventories()
{
    inventoryAge = 0;
    uranium = 0;
    reactorCount = 0;
    foreach (var r in reactors)
    {
        if (!Own(r)) continue;
        reactorCount++;
        var inv = r.GetInventory();
        if (inv != null) uranium += (double)inv.GetItemAmount(MyItemType.MakeIngot("Uranium"));
    }
    ReadAlgae();
}

bool ValidScreens()
{
    int[] indices = { FlightScreen, BatteryScreen, FuelScreen, OxygenScreen, AlgaeScreen };
    for (int i = 0; i < indices.Length; i++)
    {
        if (indices[i] < 0) { Echo("BLAD: ujemny indeks ekranu."); return false; }
        for (int j = 0; j < i; j++)
            if (indices[i] == indices[j]) { Echo("BLAD: indeksy ekranow musza byc rozne."); return false; }
    }
    if (!Own(cockpit) || !cockpit.IsFunctional)
    {
        Echo("BRAK FOTELA OpenCockpitLarge na gridzie PB.\nPrzy kilku fotelach ustaw CockpitName w kodzie.");
        return false;
    }
    foreach (int i in indices)
        if (i >= cockpit.SurfaceCount) { Echo("BLAD: fotel nie ma ekranu nr " + i); return false; }
    Echo("Fotel: " + cockpit.CustomName + "\nEkrany 0 lot/solar, 1 bateria, 2 paliwo, 3 O2, 4 algi.");
    return true;
}

bool SelectSurface(int index)
{
    if (!Own(cockpit) || index < 0 || index >= cockpit.SurfaceCount) return false;
    return PrepareSurface(cockpit.GetSurface(index));
}

bool PrepareSurface(IMyTextSurface target)
{
    if (target == null) return false;
    screen = target;
    screen.ContentType = ContentType.SCRIPT;
    screen.Script = "";
    screen.ScriptBackgroundColor = black;
    scale = screen.SurfaceSize.X / 512f;
    if (scale <= 0) return false;
    height = screen.SurfaceSize.Y / scale;
    origin = (screen.TextureSize - screen.SurfaceSize) / 2f;
    return true;
}

void DrawSurvivalKits()
{
    foreach (var kit in survivalKits)
    {
        if (!Own(kit) || !kit.IsFunctional) continue;
        var provider = kit as IMyTextSurfaceProvider;
        if (provider == null || provider.SurfaceCount < 1) continue;
        if (!PrepareSurface(provider.GetSurface(0))) continue; // Main LCD; leave keyboard alone.
        using (var frame = screen.DrawFrame())
        {
            Clear(frame);
            Label(frame, "ZAPASY STATKU", .065f, .075f, white);
            Color line = new Color(40, 78, 93);
            Rect(frame, 20, height * .13f, 472, 1, line);
            Rect(frame, 255, height * .16f, 2, height * .76f, line);
            Rect(frame, 20, height * .52f, 472, 2, line);
            DrawSupplyCell(frame, 132, .20f,
                h2Off > 0 ? "H2 / NIEAKTYWNE" : h2Stockpile > 0 ? "H2 / STOCKPILE" : "H2 / WODOR",
                Percent(hydrogen, hydrogenCapacity, false),
                hydrogenCapacity > 0 ? CompactLitres(hydrogen) : "BRAK ZBIORNIKOW",
                h2Off > 0 || h2Stockpile > 0 ? amber : ReserveColor(hydrogen, hydrogenCapacity));
            DrawSupplyCell(frame, 380, .20f,
                o2Off > 0 ? "O2 / NIEAKTYWNE" : o2Stockpile > 0 ? "O2 / STOCKPILE" : "O2 / TLEN",
                Percent(oxygen, oxygenCapacity, false),
                oxygenCapacity > 0 ? CompactLitres(oxygen) : "BRAK ZBIORNIKOW",
                o2Off > 0 || o2Stockpile > 0 ? amber : ReserveColor(oxygen, oxygenCapacity));
            DrawSupplyCell(frame, 132, .59f, disabledBatteries > 0 ? "PRAD / NIEAKTYWNE" : "PRAD / BATERIE",
                Percent(stored, capacity, false), capacity <= 0 ? "BRAK BATERII" :
                stored >= 1 ? stored.ToString("0.00") + " MWh" : (stored * 1000).ToString("0.#") + " kWh",
                disabledBatteries > 0 ? amber : ReserveColor(stored, capacity));
            DrawSupplyCell(frame, 380, .59f, "JEDZENIE", foodCount.ToString("0.##") + " szt.",
                "ALGI: " + algaeCount.ToString("0.##"), foodCount > 0 ? green : amber);
            Label(frame, "ZAPAS GRIDA / JEDZENIE + NAPOJE", .975f, .045f, dim);
        }
    }
}

void DrawSupplyCell(MySpriteDrawFrame frame, float x, float rowY, string title,
    string value, string note, Color color)
{
    LabelAt(frame, title, x, 224, rowY, .068f, white);
    LabelAt(frame, value, x, 224, rowY + .13f, .18f, color);
    LabelAt(frame, note, x, 224, rowY + .26f, .073f, dim);
}

void DrawFlight()
{
    using (var frame = screen.DrawFrame())
    {
        Clear(frame);
        if (sun.Enabled)
        {
            Color sunLevelColor = solarLight >= SolarThreshold ? green : amber;
            Label(frame, "SLONCE / SOLAR ON", .07f, .07f, white);
            DrawSunRadar(frame, 117, .415f, Math.Min(164, height * .50f));
            LabelAt(frame, solarLight < 0 ? "--" : (solarLight * 100).ToString("0.0") + "%",
                355, 278, .35f, .28f, sunLevelColor);
            string direction = sun.HasSun ? "KAT ~" +
                (SunTracker.Angle(cockpit.WorldMatrix.Up, sun.SunDirection) * 180 / Math.PI).ToString("0.0") + " deg" :
                "BRAK KIERUNKU";
            bool belowRoof = sun.HasSun && Vector3D.Dot(cockpit.WorldMatrix.Up, sun.SunDirection) < 0;
            LabelAt(frame, direction, 355, 266, .54f, .09f, belowRoof ? red : dim);
            Label(frame, sun.Status, .79f, .10f, cyan);
            Label(frame, speed.ToString("0.0") + " m/s", .895f, .075f, white);
            Label(frame, "sollar = WYLACZ | PROG 95%", .97f, .06f, dim);
            return;
        }
        Label(frame, "LOT / " + speed.ToString("0.0") + " m/s", .075f, .105f, cyan);
        Rect(frame, 20, height * .145f, 472, 1, dim);
        LabelAt(frame, "H2 " + Percent(hydrogen, hydrogenCapacity, true), 132, 224, .21f, .08f, white);
        LabelAt(frame, hydrogenCapacity > 0 ? CompactLitres(hydrogen) : "BRAK", 132, 224, .34f, .16f,
            ReserveColor(hydrogen, hydrogenCapacity));
        LabelAt(frame, "H2 STARCZY NA", 380, 224, .21f, .075f, white);
        LabelAt(frame, FuelTimeText(), 380, 224, .34f, .145f, cyan);
        Label(frame, FuelFlowText(), .50f, .085f, dim);
        Rect(frame, 20, height * .565f, 472, 1, dim);
        LabelAt(frame, "HAMOWANIE", 132, 224, .635f, .08f, white);
        LabelAt(frame, "CZAS DO ZERA", 380, 224, .635f, .08f, white);
        LabelAt(frame, BrakeDistanceText(), 132, 224, .77f, .16f, brakeMetres >= 0 ? green : amber);
        LabelAt(frame, BrakeTimeText(), 380, 224, .77f, .16f, brakeSeconds >= 0 ? green : amber);
        Label(frame, brakeStatus + " | TLUMIKI " + (dampeners ? "ON" : "OFF"), .94f, .07f,
            brakeMetres < 0 || !dampeners ? amber : dim);
    }
}

void DrawBattery()
{
    double fraction = Ratio(stored, capacity);
    Color color = ReserveColor(stored, capacity);
    using (var frame = screen.DrawFrame())
    {
        Clear(frame);
        Label(frame, BatteryStatusText(), .065f, .07f,
            disabledBatteries > 0 ? amber : batteryEstimateReady && batteryRateMW > .000001 ? green : white);
        Label(frame, Percent(stored, capacity, true), .215f, .215f, color);
        Label(frame, capacity > 0 ? (stored * 1000).ToString("0.#") + " / " +
            (capacity * 1000).ToString("0.#") + " kWh" : "--", .355f, .07f, dim);
        Meter(frame, .405f, fraction, color);
        // Separate gross flows: a bank can receive and supply power simultaneously.
        LabelAt(frame, "LADOWANIE", 132, 224, .50f, .065f, white);
        LabelAt(frame, "POBOR Z BATERII", 380, 224, .50f, .065f, white);
        LabelAt(frame, Power(input), 132, 224, .62f, .125f, input > .000001 ? green : dim);
        LabelAt(frame, Power(output), 380, 224, .62f, .125f, output > .000001 ? amber : dim);
        Rect(frame, 20, height * .71f, 472, 1, new Color(40, 78, 93));
        Label(frame, BatteryTimeLabel(), .775f, .065f, white);
        Label(frame, BatteryTimeValue(), .91f, .155f,
            disabledBatteries > 0 ? amber : batteryRateMW > .000001 ? green : cyan);
    }
}

string BatteryStatusText()
{
    if (capacity <= 0) return "BRAK BATERII";
    if (disabledBatteries > 0) return "BATERIE / NIEAKTYWNE: " + disabledBatteries;
    if (!batteryEstimateReady) return "BATERIE / POMIAR";
    if (batteryRateMW > .000001) return "BATERIE / LADOWANIE";
    if (batteryRateMW < -.000001) return "BATERIE / ROZLADOWANIE";
    return "BATERIE / STABILNIE";
}

void UpdateBatteryEstimate(double dt)
{
    // MWh measured over time: includes charging losses and simultaneous solar input.
    // Stable block scans do not reset this window; changing the bank/modes/dock does.
    if (!batterySampleStarted || batterySampleKey != batteryKey || dt > 30 || capacity <= 0)
    {
        batterySampleStored = stored;
        batterySampleKey = batteryKey;
        batterySampleAge = batteryRateMW = 0;
        batterySampleStarted = true;
        batteryEstimateReady = false;
        return;
    }
    batterySampleAge += dt;
    if (batterySampleAge < BatterySampleSeconds) return;
    batteryRateMW = (stored - batterySampleStored) * 3600 / batterySampleAge;
    batterySampleStored = stored;
    batterySampleAge = 0;
    batteryEstimateReady = true;
}

string BatteryTimeLabel()
{
    if (capacity <= 0) return "BRAK BATERII";
    if (disabledBatteries > 0) return "NIEAKTYWNE: " + disabledBatteries;
    if (!batteryEstimateReady) return "CZAS BATERII";
    if (batteryRateMW > .000001) return "DO PELNA";
    if (batteryRateMW < -.000001) return "CZAS PRACY";
    return "BILANS MOCY ~0";
}

string BatteryTimeValue()
{
    if (capacity <= 0 || disabledBatteries > 0) return "--";
    if (!batteryEstimateReady) return "POMIAR 5 s";
    if (batteryRateMW < -.000001) return BatteryDuration(stored / -batteryRateMW);
    if (batteryRateMW > .000001) return BatteryDuration(Math.Max(0, capacity - stored) / batteryRateMW);
    if (Ratio(stored, capacity) >= .9999) return "PELNA";
    if (stored <= .000001) return "PUSTA";
    return "STABILNIE";
}

string BatteryDuration(double hours)
{
    if (double.IsNaN(hours) || double.IsInfinity(hours) || hours < 0) return "--";
    if (hours >= 100) return ">99 h";
    int minutes = (int)Math.Ceiling(hours * 60);
    if (minutes >= 6000) return ">99 h";
    if (minutes == 0) return "<1 min";
    return "~" + (minutes / 60).ToString("0") + "h " + (minutes % 60).ToString("00") + "m";
}

string CompactLitres(double litres)
{
    if (litres >= 1000000) return (litres / 1000000).ToString("0.00") + " ML";
    if (litres >= 10000) return (litres / 1000).ToString("0.0") + " kL";
    return litres.ToString("0") + " L";
}

string FuelTimeText()
{
    if (hydrogenCapacity <= 0) return "BRAK H2";
    if (docked) return "DOK";
    if (h2Stockpile > 0 || h2Off > 0) return "BLOKADA H2";
    if (hydrogen <= .1) return "PUSTO";
    if (!fuelTrend.Ready) return "POMIAR 5 s";
    if (fuelTrend.LitresPerSecond < -.1) return "NAPELNIANIE";
    if (fuelTrend.LitresPerSecond <= .1) return "STABILNIE";
    double seconds = hydrogen / fuelTrend.LitresPerSecond;
    if (seconds >= 3600) return BatteryDuration(seconds / 3600);
    int total = (int)Math.Ceiling(seconds);
    return "~" + (total / 60) + "m " + (total % 60).ToString("00") + "s";
}

string FuelFlowText()
{
    if (hydrogenCapacity <= 0) return "BRAK ZBIORNIKOW H2";
    if (!fuelTrend.Ready) return "ZUZYCIE H2: POMIAR 5 s";
    if (fuelTrend.LitresPerSecond < -.1)
        return "PRZYROST H2: +" + (-fuelTrend.LitresPerSecond).ToString("0.0") + " L/s";
    return "ZUZYCIE H2 NETTO: " + Math.Max(0, fuelTrend.LitresPerSecond).ToString("0.0") + " L/s";
}

void ReadBraking()
{
    brakeSeconds = brakeMetres = -1;
    brakeStatus = "BRAK FOTELA";
    if (!Own(cockpit) || !cockpit.IsWorking) return;
    if (docked) { brakeStatus = "DOK: POLACZONY"; return; }
    if (Me.CubeGrid.IsStatic) { brakeStatus = "GRID STATYCZNY"; return; }
    foreach (var gear in landingGears)
        if (Own(gear) && gear.IsLocked) { brakeStatus = "PODWOZIE ZABLOKOWANE"; return; }
    foreach (var merge in mergeBlocks)
        if (Own(merge) && merge.IsConnected) { brakeStatus = "MERGE POLACZONY"; return; }
    if (cockpit.GetNaturalGravity().Length() > SolarGravityLimit)
    { brakeStatus = "POMIAR TYLKO W KOSMOSIE"; return; }
    var motion = cockpit.GetShipVelocities();
    if (motion.AngularVelocity.Length() > .03)
    { brakeStatus = "STATEK SIE OBRACA"; return; }
    if (!cockpit.ControlThrusters) { brakeStatus = "FOTEL NIE STERUJE CIAGIEM"; return; }
    MatrixD inverse = MatrixD.Transpose(cockpit.WorldMatrix);
    Vector3D velocity = Vector3D.TransformNormal(motion.LinearVelocity, inverse);
    for (int i = 0; i < brakeForces.Length; i++) brakeForces[i] = 0;
    foreach (var t in thrusters)
    {
        if (!Own(t) || !t.IsWorking || !t.Enabled) continue;
        if (t.ThrustOverridePercentage > .001)
        { brakeStatus = "AKTYWNY OVERRIDE CIAGU"; return; }
        Vector3D direction = Vector3D.TransformNormal(t.WorldMatrix.Backward, inverse);
        for (int axis = 0; axis < 3; axis++)
        {
            double component = direction.GetDim(axis);
            if (Math.Abs(component) < .99) continue;
            brakeForces[axis * 2 + (component > 0 ? 0 : 1)] += Math.Max(0, t.MaxEffectiveThrust);
        }
    }
    Vector3D opposing = new Vector3D(
        brakeForces[velocity.X > 0 ? 1 : 0],
        brakeForces[velocity.Y > 0 ? 3 : 2],
        brakeForces[velocity.Z > 0 ? 5 : 4]);
    double mass = cockpit.CalculateShipMass().PhysicalMass;
    if (!FlightMath.Braking(velocity, opposing, mass, out brakeSeconds, out brakeMetres))
    { brakeStatus = "BRAK CIAGU HAMUJACEGO"; return; }
    brakeStatus = speed < .1 ? "POSTOJ" : "SZACUNEK / MAX CIAG";
}

string BrakeDistanceText()
{
    if (brakeMetres < 0) return "--";
    return "~" + brakeMetres.ToString("N0") + " m";
}

string BrakeTimeText()
{
    if (brakeSeconds < 0) return "--";
    return "~" + brakeSeconds.ToString("0.0") + " s";
}

void DrawFuel()
{
    // This physical display is tiny: keep just a label, a large value and one status line.
    bool useUranium = hydrogenCapacity <= 0 && reactorCount > 0;
    using (var frame = screen.DrawFrame())
    {
        Clear(frame);
        if (useUranium)
        {
            Label(frame, "URAN / kg", .13f, .14f, white);
            Label(frame, uranium.ToString("0.#"), .50f, .44f, uranium > 0 ? green : red);
            Label(frame, "W REAKTORACH", .88f, .12f, dim);
        }
        else
        {
            Color color = ReserveColor(hydrogen, hydrogenCapacity);
            Label(frame, "H2 / WODOR", .13f, .14f, white);
            Label(frame, Percent(hydrogen, hydrogenCapacity, false), .50f, .44f, color);
            string note = hydrogenCapacity <= 0 ? "BRAK ZBIORNIKOW" : h2Off > 0 ? "NIEAKTYWNE: " + h2Off :
                h2Stockpile > 0 ? "STOCKPILE: " + h2Stockpile : "ZBIORNIKI H2";
            Label(frame, note, .88f, .12f, h2Stockpile > 0 || h2Off > 0 ? amber : dim);
        }
    }
}

void DrawOxygen()
{
    Color color = ReserveColor(oxygen, oxygenCapacity);
    using (var frame = screen.DrawFrame())
    {
        Clear(frame);
        Label(frame, "O2", .16f, .17f, white);
        Label(frame, Percent(oxygen, oxygenCapacity, false), .46f, .30f, color);
        Meter(frame, .68f, Ratio(oxygen, oxygenCapacity), color);
        Label(frame, "TLEN", .82f, .10f, white);
        Label(frame, oxygenCapacity <= 0 ? "BRAK" : o2Off > 0 ? "WYLACZONY" :
            o2Stockpile > 0 ? "STOCKPILE" : "ZBIORNIKI", .94f, .07f, o2Off > 0 || o2Stockpile > 0 ? amber : dim);
    }
}

void Clear(MySpriteDrawFrame frame) { Rect(frame, 0, 0, 512, height, black); }

void Label(MySpriteDrawFrame frame, string value, float relativeY, float relativeHeight, Color color)
{
    LabelAt(frame, value, 256, 476, relativeY, relativeHeight, color);
}

void LabelAt(MySpriteDrawFrame frame, string value, float centerX, float width, float relativeY, float relativeHeight, Color color)
{
    measure.Clear();
    measure.Append(value);
    Vector2 one = screen.MeasureStringInPixels(measure, "Debug", 1f);
    if (one.X <= 0 || one.Y <= 0) return;
    float fontSize = Math.Min(width * scale / one.X, height * relativeHeight * scale / one.Y);
    var sprite = MySprite.CreateText(value, "Debug", color, fontSize, TextAlignment.CENTER);
    sprite.Position = origin + new Vector2(centerX * scale, height * relativeY * scale - one.Y * fontSize / 2);
    frame.Add(sprite);
}

void DrawSunRadar(MySpriteDrawFrame frame, float x, float relativeY, float diameter)
{
    Vector2 center = origin + new Vector2(x, height * relativeY) * scale;
    Color gridColor = new Color(40, 78, 93);
    float radius = diameter / 2;
    bool belowRoof = sun.HasSun && Vector3D.Dot(cockpit.WorldMatrix.Up, sun.SunDirection) < 0;
    Color ringColor = belowRoof ? red : cyan;
    frame.Add(new MySprite(SpriteType.TEXTURE, "CircleHollow", center,
        new Vector2(diameter, diameter) * scale, ringColor));
    frame.Add(new MySprite(SpriteType.TEXTURE, "CircleHollow", center,
        new Vector2(diameter * .50f, diameter * .50f) * scale, gridColor));
    frame.Add(new MySprite(SpriteType.TEXTURE, "SquareSimple", center,
        new Vector2(diameter - 4, 1) * scale, gridColor));
    frame.Add(new MySprite(SpriteType.TEXTURE, "SquareSimple", center,
        new Vector2(1, diameter - 4) * scale, gridColor));
    frame.Add(new MySprite(SpriteType.TEXTURE, "CircleHollow", center,
        new Vector2(15, 15) * scale, green));
    LabelAt(frame, "PRZOD", x, diameter, relativeY - (radius + 9) / height, .045f, dim);
    LabelAt(frame, "L", x - radius - 10, 15, relativeY, .055f, dim);
    LabelAt(frame, "P", x + radius + 10, 15, relativeY, .055f, dim);
    LabelAt(frame, belowRoof ? "POD STATKIEM" : "TYL", x, diameter + 18,
        relativeY + (radius + 10) / height, .045f, belowRoof ? red : dim);

    if (!sun.HasSun)
    {
        // A single power reading has no left/right information. Do not invent a bearing.
        LabelAt(frame, "?", x, diameter * .45f, relativeY, .16f, amber);
        return;
    }
    Vector2 offset;
    if (!ProjectSunRadar(sun.SunDirection, cockpit.WorldMatrix, radius - 17, out offset))
    {
        // Exactly opposite the roof: azimuth is undefined, never draw a false centred sun.
        LabelAt(frame, "180", x, diameter * .70f, relativeY, .12f, red);
        return;
    }
    DrawSunMarker(frame, center + offset * scale, belowRoof ? red : new Color(255, 218, 72));
}

// Azimuthal projection around the cockpit roof. The rim means 90 degrees or more.
// World-space sun is projected every frame, including while the pilot steers.
static bool ProjectSunRadar(Vector3D direction, MatrixD ship, float radius, out Vector2 offset)
{
    offset = Vector2.Zero;
    double length = direction.Length();
    if (length < 1e-9) return false;
    direction /= length;
    double right = Vector3D.Dot(direction, ship.Right);
    double forward = Vector3D.Dot(direction, ship.Forward);
    double up = Math.Max(-1, Math.Min(1, Vector3D.Dot(direction, ship.Up)));
    double tangent = Math.Sqrt(right * right + forward * forward);
    if (tangent < 1e-9) return up >= 0;
    double distance = radius * Math.Min(1, Math.Acos(up) / (Math.PI / 2));
    offset = new Vector2((float)(right / tangent * distance), (float)(-forward / tangent * distance));
    return true;
}

void DrawSunMarker(MySpriteDrawFrame frame, Vector2 center, Color sunlight)
{
    // Opaque disc keeps the small moving sun legible over the target and grid lines.
    frame.Add(new MySprite(SpriteType.TEXTURE, "Circle", center,
        new Vector2(30, 30) * scale, black));
    frame.Add(new MySprite(SpriteType.TEXTURE, "Circle", center,
        new Vector2(13, 13) * scale, sunlight));
    for (int i = 0; i < 8; i++)
    {
        float angle = (float)(i * Math.PI / 4);
        Vector2 direction = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));
        var ray = new MySprite(SpriteType.TEXTURE, "SquareSimple", center + direction * 11.5f * scale,
            new Vector2(5, 2.5f) * scale, sunlight);
        ray.RotationOrScale = angle;
        frame.Add(ray);
    }
}

void Rect(MySpriteDrawFrame frame, float x, float y, float width, float h, Color color)
{
    frame.Add(new MySprite(SpriteType.TEXTURE, "SquareSimple", origin + new Vector2(x + width / 2, y + h / 2) * scale,
        new Vector2(width, h) * scale, color));
}

void Meter(MySpriteDrawFrame frame, float relativeY, double fraction, Color color)
{
    Rect(frame, 20, height * relativeY, 472, 8, new Color(42, 63, 76));
    if (fraction > 0) Rect(frame, 20, height * relativeY, 472 * (float)fraction, 8, color);
}

Color ReserveColor(double value, double maximum)
{
    double fraction = Ratio(value, maximum);
    return maximum <= 0 ? dim : fraction < .15 ? red : fraction < .30 ? amber : green;
}

string Percent(double value, double maximum, bool precise)
{
    return maximum > 0 ? (Ratio(value, maximum) * 100).ToString(precise ? "0.0" : "0") + "%" : "--";
}

double Ratio(double value, double maximum) { return maximum > 0 ? Math.Max(0, Math.Min(1, value / maximum)) : 0; }
string Power(double mw) { return mw >= 1 ? mw.ToString("0.00") + " MW" : (mw * 1000).ToString("0.0") + " kW"; }
string Litres(double litres) { return litres.ToString("N0") + " L"; }

void ReadAlgae()
{
    algaeCount = algaePerHour = foodCount = 0;
    farmNext = -1; cycleMin = double.PositiveInfinity; cycleMax = 0; activeFarms = 0;
    foreach (var b in ownBlocks)
    {
        if (!Own(b)) continue;
        for (int i = 0; i < b.InventoryCount; i++)
        {
            var inv = b.GetInventory(i);
            if (inv == null) continue;
            algaeCount += (double)inv.GetItemAmount(algaeType);
            foodItems.Clear();
            inv.GetItems(foodItems, item => item.Type.TypeId == "MyObjectBuilder_ConsumableItem" &&
                edibleSubtypes.Contains(item.Type.SubtypeId));
            foreach (var item in foodItems) foodCount += (double)item.Amount;
        }
    }
    foreach (var f in farms)
    {
        if (!Own(f.Block) || !f.Block.IsWorking) continue;
        double rate = f.Api.ItemsPerMinute;
        if (double.IsNaN(rate) || double.IsInfinity(rate) || rate <= 0) continue;
        activeFarms++;
        algaePerHour += rate * 60;
        // Vanilla produces ONE item per batch. These are individual farm cycle times.
        double cycle = 60 / rate;
        cycleMin = Math.Min(cycleMin, cycle); cycleMax = Math.Max(cycleMax, cycle);
        double next = f.Api.TimeRemainingUntilNextBatch;
        if (!double.IsNaN(next) && !double.IsInfinity(next) && next >= 0 && (farmNext < 0 || next < farmNext)) farmNext = next;
    }
}

void DrawAlgae()
{
    using (var frame = screen.DrawFrame())
    {
        Clear(frame);
        Label(frame, "ALGI / ZAPAS", .10f, .09f, white);
        Label(frame, algaeCount.ToString("0.##") + " szt.", .31f, .25f, green);
        Label(frame, "PRODUKCJA", .52f, .09f, white);
        Label(frame, algaePerHour.ToString("0.0") + " /h", .70f, .23f, cyan);
        Label(frame, farms.Count == 0 ? "BRAK FARM" : (int)(clock / 8) % 2 == 0 ?
            "PARTIA ZA " + SecondsText(farmNext) : "CYKL " + FarmCycles(), .92f, .085f, dim);
    }
}

string FarmCycles()
{
    if (activeFarms == 0) return "POSTOJ";
    return cycleMax - cycleMin < 2 ? SecondsText(cycleMin) : SecondsText(cycleMin) + " - " + SecondsText(cycleMax);
}

string SecondsText(double seconds)
{
    if (seconds < 0 || double.IsInfinity(seconds) || double.IsNaN(seconds)) return "--";
    if (seconds >= 3600) return (seconds / 3600).ToString("0.0") + " h";
    int total = (int)Math.Ceiling(seconds);
    return (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
}

double RatedSolarMW(IMySolarPanel p)
{
    string s = p.BlockDefinition.SubtypeId;
    if (s == "LargeBlockSolarPanel" || s == "LargeBlockColorableSolarPanel") return .16;
    if (s == "SmallBlockSolarPanel" || s == "SmallBlockColorableSolarPanel") return .04;
    if (s == "LargeBlockColorableSolarPanelCorner" || s == "LargeBlockColorableSolarPanelCornerInverted") return .08;
    if (s == "SmallBlockColorableSolarPanelCorner" || s == "SmallBlockColorableSolarPanelCornerInverted") return .02;
    return 0; // Unknown modded panel rating: do not invent a percentage.
}

double ReadSolarLight()
{
    if (!Own(cockpit)) return -1;
    Vector3D up = cockpit.WorldMatrix.Up;
    double best = -1; long bestId = 0;
    foreach (var p in solarPanels)
    {
        if (!Own(p) || !p.IsWorking || Math.Abs(Vector3D.Dot(p.WorldMatrix.Forward, up)) < .985) continue;
        double rated = RatedSolarMW(p);
        if (rated <= 0) continue;
        double value = Math.Max(0, p.MaxOutput / rated); // Available solar output, NOT current electrical demand.
        if (p.EntityId == solarSensorId) return value;
        if (value > best) { best = value; bestId = p.EntityId; }
    }
    if (bestId == 0)
    {
        foreach (var f in farms)
        {
            if (!Own(f.Block) || !f.Block.IsWorking || f.Block.CustomName.Contains(SolarIgnoreTag) ||
                Math.Abs(Vector3D.Dot(f.Block.WorldMatrix.Forward, up)) < .985) continue;
            double value = f.Api.ItemsPerMinute * 3; // Vanilla: 1 algae / 180 seconds at full sun.
            if (double.IsNaN(value) || double.IsInfinity(value) || value < 0) continue;
            if (f.Block.EntityId == solarSensorId) return value;
            if (value > best) { best = value; bestId = f.Block.EntityId; }
        }
    }
    if (solarSensorId != bestId) { solarSensorId = bestId; sun.InvalidateSamples(); }
    return best;
}

readonly List<IMyTerminalBlock> safetyBlocks = new List<IMyTerminalBlock>();

string SolarBlockReason()
{
    if (!Own(cockpit) || !cockpit.IsWorking) return "BRAK FOTELA";
    if (cockpit.CubeGrid.IsStatic) return "GRID STATYCZNY";
    if (cockpit.GetNaturalGravity().Length() > SolarGravityLimit) return "PAUZA: GRAWITACJA";
    // Refresh locks/controllers every enabled tick: docking must stop rotation immediately.
    GridTerminalSystem.GetBlocksOfType(safetyBlocks, b => b.CubeGrid == Me.CubeGrid);
    foreach (var b in safetyBlocks)
    {
        if (!Own(b)) continue;
        var connector = b as IMyShipConnector;
        if (connector != null && connector.Status == MyShipConnectorStatus.Connected) return "PAUZA: DOK";
        var gear = b as IMyLandingGear;
        if (gear != null && gear.IsLocked) return "PAUZA: PODWOZIE";
        var merge = b as IMyShipMergeBlock;
        if (merge != null && merge.IsConnected) return "PAUZA: MERGE";
        var remote = b as IMyRemoteControl;
        if (remote != null && remote.IsAutoPilotEnabled) return "PAUZA: AUTOPILOT";
        var c = b as IMyShipController;
        if (c != null && c.IsUnderControl && (c.MoveIndicator.LengthSquared() > .0001 ||
            c.RotationIndicator.LengthSquared() > .0001 || Math.Abs(c.RollIndicator) > .01))
            pilotUntil = clock + PilotDelaySeconds;
    }
    if (clock < pilotUntil) return "STERUJESZ TY";
    if (solarLight < 0) return "BRAK PANELU NA DACHU";
    int available = 0;
    foreach (var g in solarGyros)
    {
        if (!Own(g) || !g.IsWorking) continue;
        if (g.GyroOverride && !claimedGyros.Contains(g)) return "INNY REGULATOR GYRO";
        available++;
    }
    return available == 0 ? "BRAK ZYROSKOPU" : "";
}

void SolarTick(double dt)
{
    solarLight = ReadSolarLight();
    if (dt > 2) pilotUntil = clock + PilotDelaySeconds;
    string reason = sun.Enabled ? SolarBlockReason() : "";
    Vector3D up = Own(cockpit) ? cockpit.WorldMatrix.Up : Vector3D.Up;
    double spin = Own(cockpit) ? cockpit.GetShipVelocities().AngularVelocity.Length() : 0;
    sun.Tick(clock, up, spin, Math.Max(0, solarLight), reason, SolarThreshold);
    if (!sun.Drive || reason.Length > 0) { ReleaseSolarGyros(); return; }
    Vector3D omega = SunTracker.AngularCommand(up, sun.Target, SolarTurnRate);
    foreach (var g in solarGyros)
        if (Own(g) && g.IsWorking && !claimedGyros.Contains(g)) claimedGyros.Add(g);
    SaveSolarOwnership(); // Record ownership before applying overrides; allows recovery after recompilation.
    foreach (var g in claimedGyros)
    {
        if (!Own(g) || !g.IsWorking) continue;
        Vector3D local = Vector3D.TransformNormal(-omega, MatrixD.Transpose(g.WorldMatrix));
        g.Pitch = (float)local.X; g.Yaw = (float)local.Y; g.Roll = (float)local.Z;
        g.GyroOverride = true;
    }
}

public void Save() { SaveSolarOwnership(); }

void SaveSolarOwnership()
{
    var text = new StringBuilder("SEAI_SUN_GYROS|");
    foreach (var g in claimedGyros) if (Own(g)) text.Append(g.EntityId).Append(',');
    Storage = text.ToString();
}

void RecoverSolarGyros()
{
    const string prefix = "SEAI_SUN_GYROS|";
    if ((Storage ?? "").StartsWith(prefix, StringComparison.Ordinal))
    {
        foreach (var token in Storage.Substring(prefix.Length).Split(','))
        {
            long id;
            if (!long.TryParse(token, out id)) continue;
            var g = GridTerminalSystem.GetBlockWithId(id) as IMyGyro;
            if (!Own(g)) continue;
            g.Pitch = g.Yaw = g.Roll = 0; g.GyroOverride = false;
        }
    }
    Storage = prefix;
}

void ReleaseSolarGyros()
{
    if (claimedGyros.Count == 0) return;
    foreach (var g in claimedGyros)
    {
        if (!Own(g)) continue;
        g.Pitch = g.Yaw = g.Roll = 0; g.GyroOverride = false;
    }
    claimedGyros.Clear();
    SaveSolarOwnership();
}

// FLIGHT METRICS CORE - no block writes; exercised with known offline cases.
class FuelTrend
{
    public bool Ready;
    public double LitresPerSecond;
    double lastAmount, elapsed;
    string lastKey;
    bool started;

    public void Reset() { started = Ready = false; LitresPerSecond = elapsed = 0; }

    public void Tick(double amount, string key, double dt, bool valid)
    {
        if (!valid || !started || key != lastKey || dt < 0 || dt > 30 ||
            double.IsNaN(dt) || double.IsInfinity(dt))
        {
            Ready = false; LitresPerSecond = elapsed = 0;
            lastAmount = amount; lastKey = key; started = valid;
            return;
        }
        elapsed += dt;
        if (elapsed < 5) return;
        LitresPerSecond = (lastAmount - amount) / elapsed;
        lastAmount = amount; elapsed = 0; Ready = true;
    }
}

static class FlightMath
{
    // Constant orientation, zero gravity, enough resources, full opposing thrust.
    // The slowest axis limits straight-line braking. Never sum diagonal forces as
    // if every engine could supply arbitrary-direction force.
    public static bool Braking(Vector3D velocity, Vector3D opposingForce, double mass,
        out double seconds, out double metres)
    {
        seconds = metres = -1;
        if (mass <= 0 || double.IsNaN(mass) || double.IsInfinity(mass)) return false;
        double speed = velocity.Length();
        if (speed < .1) { seconds = metres = 0; return true; }
        double time = 0;
        for (int axis = 0; axis < 3; axis++)
        {
            double component = Math.Abs(velocity.GetDim(axis));
            if (component < .001) continue;
            double force = opposingForce.GetDim(axis);
            if (force <= 0 || double.IsNaN(force) || double.IsInfinity(force)) return false;
            time = Math.Max(time, component * mass / force);
        }
        seconds = time;
        metres = speed * time / 2;
        return true;
    }
}

// SOLAR TRACKER CORE - also exercised directly by the offline simulation.
class SunTracker
{
    enum Phase { Hold, Probe, Align, Wait }
    Phase phase;
    public bool Enabled, Drive, HasSun;
    public Vector3D Target, SunDirection;
    public string Status = "WYLACZONY";
    readonly Vector3D[] normals = new Vector3D[4], targets = new Vector3D[4];
    readonly double[] light = new double[4];
    Vector3D hemisphere, hemisphereReference;
    bool referenceSet;
    double lowSince = -1, settledSince = -1, stepStarted, waitUntil;
    int sample, retries;

    public void SetEnabled(bool value)
    {
        if (Enabled == value) return;
        Enabled = value; Drive = false; phase = Phase.Hold;
        lowSince = settledSince = -1; retries = 0;
        if (value) { HasSun = false; referenceSet = false; }
        Status = value ? "POMIAR" : "WYLACZONY";
    }

    public void InvalidateSamples()
    {
        Drive = false; phase = Phase.Hold; lowSince = settledSince = -1; retries = 0;
    }

    public void Tick(double now, Vector3D up, double spin, double efficiency, string blocked, double threshold)
    {
        Drive = false;
        if (!Enabled) { Status = "WYLACZONY"; return; }
        if (blocked.Length > 0)
        {
            InvalidateSamples(); Status = blocked; return;
        }
        if (!referenceSet) { hemisphereReference = up; referenceSet = true; }
        if (phase == Phase.Wait)
        {
            Status = "CZEKAM " + Math.Max(0, waitUntil - now).ToString("0") + " s";
            if (now < waitUntil) return;
            phase = Phase.Hold; lowSince = -1; retries = 0;
        }
        if (phase == Phase.Hold)
        {
            Status = "NA SLONCU";
            // Once the sun hemisphere is learned, never silently accept the ship upside-down.
            Vector3D reference = HasSun ? SunDirection : hemisphereReference;
            if (Vector3D.Dot(up, reference) < 0)
            { StartAlign(now, reference); }
            else if (efficiency >= threshold) { lowSince = -1; return; }
            else
            {
                Status = "PONIZEJ 95%";
                if (lowSince < 0) lowSince = now;
                if (now - lowSince < 5) return;
                retries = 0; StartProbe(now, up);
            }
        }
        if (phase == Phase.Probe || phase == Phase.Align)
        {
            if (now - stepStarted > 60) { Cooldown(now, "BRAK KOREKTY"); return; }
            Drive = true;
            Status = phase == Phase.Probe ? "SZUKAM " + (sample + 1) + "/4" : "USTAWIAM GORE";
            if (Angle(up, Target) > .012 || spin > .02) { settledSince = -1; return; }
            if (settledSince < 0) settledSince = now;
            if (now - settledSince < 4) return; // Give the game's solar measurements time to update.
            if (phase == Phase.Probe)
            {
                normals[sample] = up; light[sample] = efficiency;
                sample++;
                if (sample < 4) { Target = targets[sample]; stepStarted = now; settledSince = -1; return; }
                double peak = 0; int best = 0;
                for (int i = 0; i < 4; i++) if (light[i] > peak) { peak = light[i]; best = i; }
                if (peak < .02) { Cooldown(now, "CIEN"); return; }
                Vector3D result;
                if (FitSun(normals, light, hemisphere, out result))
                { SunDirection = result; HasSun = true; StartAlign(now, result); }
                else StartAlign(now, normals[best]);
                return;
            }
            Drive = false;
            if (efficiency >= threshold)
            {
                phase = Phase.Hold; lowSince = -1; retries = 0; Status = "NA SLONCU";
            }
            else if (retries++ < 1) StartProbe(now, up);
            else Cooldown(now, "CIEN / PRZESZKODA");
        }
    }

    void StartProbe(double now, Vector3D up)
    {
        hemisphere = HasSun ? SunDirection : hemisphereReference;
        Vector3D a = Vector3D.CalculatePerpendicularVector(up), b = Vector3D.Cross(up, a);
        double c = Math.Cos(25 * Math.PI / 180), s = Math.Sin(25 * Math.PI / 180);
        targets[0] = up;
        for (int i = 0; i < 3; i++)
        {
            double w = 2 * Math.PI * i / 3;
            targets[i + 1] = up * c + (a * Math.Cos(w) + b * Math.Sin(w)) * s;
        }
        phase = Phase.Probe; sample = 0; stepStarted = now; settledSince = -1; Target = targets[0];
    }

    void StartAlign(double now, Vector3D target)
    {
        phase = Phase.Align; Target = target; stepStarted = now; settledSince = -1;
    }

    void Cooldown(double now, string reason)
    {
        phase = Phase.Wait; waitUntil = now + 120; Drive = false; Status = reason;
    }

    public static double Angle(Vector3D a, Vector3D b)
    { return Math.Atan2(Vector3D.Cross(a, b).Length(), Vector3D.Dot(a, b)); }

    public static Vector3D AngularCommand(Vector3D up, Vector3D target, double maxRate)
    {
        double angle = Angle(up, target);
        if (angle < .003) return Vector3D.Zero;
        Vector3D axis = Vector3D.Cross(up, target);
        if (axis.LengthSquared() < 1e-10) axis = Vector3D.CalculatePerpendicularVector(up);
        return Vector3D.Normalize(axis) * Math.Min(maxRate, angle * 1.2);
    }

    // Solar panels/farms are two-sided. Measurements determine an axis, not its sign.
    // The first approximate roof-facing orientation (or previously learned sun) chooses the hemisphere.
    public static bool FitSun(Vector3D[] n, double[] values, Vector3D reference, out Vector3D result)
    {
        result = reference;
        double xx = 1e-9, xy = 0, xz = 0, yy = 1e-9, yz = 0, zz = 1e-9, top = 0;
        for (int i = 0; i < 4; i++)
        {
            var p = n[i]; top = Math.Max(top, values[i]);
            xx += p.X * p.X; xy += p.X * p.Y; xz += p.X * p.Z;
            yy += p.Y * p.Y; yz += p.Y * p.Z; zz += p.Z * p.Z;
        }
        double c0 = yy * zz - yz * yz, c1 = xz * yz - xy * zz, c2 = xy * yz - xz * yy;
        double e1 = xx * zz - xz * xz, e2 = xy * xz - xx * yz, g2 = xx * yy - xy * xy;
        double det = xx * c0 + xy * c1 + xz * c2, error = double.MaxValue;
        if (det <= 1e-6 || top < .02) return false;
        Vector3D solution = Vector3D.Zero;
        for (int mask = 0; mask < 8; mask++)
        {
            Vector3D q = Vector3D.Zero;
            for (int i = 0; i < 4; i++) q += n[i] * (i > 0 && ((mask >> (i - 1)) & 1) != 0 ? -values[i] : values[i]);
            var s = new Vector3D(c0 * q.X + c1 * q.Y + c2 * q.Z,
                c1 * q.X + e1 * q.Y + e2 * q.Z, c2 * q.X + e2 * q.Y + g2 * q.Z) / det;
            double e = 0;
            for (int i = 0; i < 4; i++) { double d = Math.Abs(Vector3D.Dot(n[i], s)) - values[i]; e += d * d; }
            if (e < error) { error = e; solution = s; }
        }
        double length = solution.Length();
        if (length < top * .95 || Math.Sqrt(error / 4) > length * .03) return false;
        result = solution / length;
        if (Vector3D.Dot(result, reference) < 0) result = -result;
        return true;
    }
}
