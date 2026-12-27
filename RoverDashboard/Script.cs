// SEAI / SAMOCHODZIK 1.0 - trzy duze ekrany malego kokpitu.
// Wklej CALOSC do PB zamiast poprzedniego panelu.
// Tylko grid PB. Odczyty + ekrany; bez sterowania pojazdem i bez transferu przedmiotow.
// Run: refresh = ponowny wybor blokow i pomiar czasu baterii.

const string CockpitName = ""; // Przy kilku kokpitach wpisz dokladna nazwe.
readonly int SpeedScreen = 0;   // Srodek.
readonly int BatteryScreen = 1; // Lewy.
readonly int PowerScreen = 2;   // Prawy.
const double ScanSeconds = 5;
const double SampleSeconds = 5;

readonly List<IMyBatteryBlock> batteries = new List<IMyBatteryBlock>();
readonly List<IMyCockpit> cockpits = new List<IMyCockpit>();
readonly List<IMyMotorSuspension> wheels = new List<IMyMotorSuspension>();
readonly List<IMyShipConnector> connectors = new List<IMyShipConnector>();
readonly StringBuilder measure = new StringBuilder();
readonly Color black = new Color(0, 0, 0);
readonly Color white = new Color(225, 241, 252);
readonly Color dim = new Color(160, 186, 202);
readonly Color green = new Color(100, 245, 164);
readonly Color cyan = new Color(75, 220, 255);
readonly Color amber = new Color(255, 195, 70);
readonly Color red = new Color(255, 100, 100);

IMyCockpit cockpit;
IMyTextSurface screen;
Vector2 origin;
float scale, height;
double scanAge = 999, stored, capacity, input, output, speed;
double sampleAge, sampleStored, sampledRate;
int batteryCount, wheelCount, wheelReady, disabledBatteries;
bool handbrake, docked, connectable, sampleStarted, estimateReady;
long scannedGrid;
string batteryKey = "", sampleKey = "";

public Program()
{
    Runtime.UpdateFrequency = UpdateFrequency.Update10;
}

public void Main(string argument, UpdateType updateSource)
{
    double dt = Math.Max(0, Runtime.TimeSinceLastRun.TotalSeconds);
    scanAge += dt;
    bool refresh = string.Equals((argument ?? "").Trim(), "refresh", StringComparison.OrdinalIgnoreCase);
    if (refresh) { sampleStarted = false; estimateReady = false; }
    if (refresh || scanAge >= ScanSeconds || scannedGrid != Me.CubeGrid.EntityId ||
        cockpit == null || cockpit.Closed || cockpit.CubeGrid != Me.CubeGrid)
        Scan();

    ReadVehicle();
    UpdateEstimate(dt);
    Echo("SEAI / SAMOCHODZIK 1.0\nTylko grid PB; panel odczytowy.\n" +
        "Baterie: " + batteryCount + " | " + BatteryText() +
        "\nPredkosc: " + speed.ToString("0.0") + " m/s | " + (speed * 3.6).ToString("0.0") + " km/h" +
        "\nKola z zawieszeniem: " + wheelReady + "/" + wheelCount +
        "\nMoc z baterii: " + Power(output) + " | do baterii: " + Power(input) +
        "\nEkrany: srodek=" + SpeedScreen + ", lewy=" + BatteryScreen + ", prawy=" + PowerScreen);

    if (!ValidScreens()) return;
    if (SelectSurface(BatteryScreen)) DrawBattery();
    if (SelectSurface(SpeedScreen)) DrawSpeed();
    if (SelectSurface(PowerScreen)) DrawPower();
}

void Scan()
{
    scanAge = 0;
    scannedGrid = Me.CubeGrid.EntityId;
    GridTerminalSystem.GetBlocksOfType(batteries, b => b.CubeGrid == Me.CubeGrid);
    GridTerminalSystem.GetBlocksOfType(wheels, b => b.CubeGrid == Me.CubeGrid);
    GridTerminalSystem.GetBlocksOfType(connectors, b => b.CubeGrid == Me.CubeGrid);
    int lastScreen = Math.Max(SpeedScreen, Math.Max(BatteryScreen, PowerScreen));
    GridTerminalSystem.GetBlocksOfType(cockpits, c => c.CubeGrid == Me.CubeGrid && c.IsFunctional &&
        c.SurfaceCount > lastScreen && (CockpitName.Length == 0 || c.CustomName == CockpitName));
    cockpit = cockpits.Find(c => c.IsMainCockpit) ?? cockpits.Find(c => c.IsUnderControl);
    if (cockpit == null && cockpits.Count == 1) cockpit = cockpits[0];
    batteries.Sort((a, b) => a.EntityId.CompareTo(b.EntityId));
}

bool Own(IMyTerminalBlock block)
{
    return block != null && !block.Closed && block.CubeGrid == Me.CubeGrid;
}

void ReadVehicle()
{
    stored = capacity = input = output = speed = 0;
    batteryCount = wheelCount = wheelReady = disabledBatteries = 0;
    handbrake = docked = connectable = false;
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
        // Reset the estimate when batteries, their modes or available capacity change.
        measure.Append(b.EntityId).Append(':').Append(b.IsWorking).Append(':')
            .Append((int)b.ChargeMode).Append(':').Append(b.MaxStoredPower).Append(';');
    }
    foreach (var w in wheels)
    {
        if (!Own(w)) continue;
        wheelCount++;
        // The suspension is on this grid; its wheel is a normal mechanical subgrid.
        if (w.IsFunctional && w.IsAttached && w.Top != null && w.Top.IsFunctional) wheelReady++;
    }
    foreach (var c in connectors)
    {
        if (!Own(c)) continue;
        docked |= c.Status == MyShipConnectorStatus.Connected;
        connectable |= c.Status == MyShipConnectorStatus.Connectable;
    }
    measure.Append(docked);
    batteryKey = measure.ToString();
    if (Own(cockpit))
    {
        speed = Math.Max(0, cockpit.GetShipSpeed());
        handbrake = cockpit.HandBrake;
    }
}

void UpdateEstimate(double dt)
{
    // Measure real changes in stored energy, including charging losses.
    // Do not assume input power equals energy actually stored in the battery.
    if (!sampleStarted || sampleKey != batteryKey || dt > 30 || capacity <= 0)
    {
        sampleStored = stored;
        sampleKey = batteryKey;
        sampleAge = 0;
        sampledRate = 0;
        estimateReady = false;
        sampleStarted = true;
        return;
    }
    sampleAge += dt;
    if (sampleAge < SampleSeconds) return;
    sampledRate = (stored - sampleStored) * 3600.0 / sampleAge; // MWh / h = MW.
    sampleStored = stored;
    sampleAge = 0;
    estimateReady = true;
}

bool ValidScreens()
{
    if (SpeedScreen < 0 || BatteryScreen < 0 || PowerScreen < 0 ||
        SpeedScreen == BatteryScreen || SpeedScreen == PowerScreen || BatteryScreen == PowerScreen)
    {
        Echo("BLAD: ustaw trzy rozne, nieujemne indeksy ekranow.");
        return false;
    }
    if (!Own(cockpit) || !cockpit.IsFunctional)
    {
        Echo("BRAK KOKPITU z trzema ekranami na gridzie PB.\nPrzy kilku kokpitach ustaw CockpitName.");
        return false;
    }
    Echo("Kokpit: " + cockpit.CustomName);
    return true;
}

bool SelectSurface(int index)
{
    if (!Own(cockpit) || index < 0 || index >= cockpit.SurfaceCount) return false;
    screen = cockpit.GetSurface(index);
    screen.ContentType = ContentType.SCRIPT;
    screen.Script = "";
    screen.ScriptBackgroundColor = black;
    scale = screen.SurfaceSize.X / 512f;
    if (scale <= 0) return false;
    height = screen.SurfaceSize.Y / scale;
    origin = (screen.TextureSize - screen.SurfaceSize) / 2f;
    return true;
}

void DrawBattery()
{
    double fraction = Ratio(stored, capacity);
    Color color = capacity <= 0 ? dim : fraction < 0.15 ? red : fraction < 0.30 ? amber : green;
    using (var frame = screen.DrawFrame())
    {
        Rect(frame, 0, 0, 512, height, black);
        frame.Add(new MySprite(SpriteType.TEXTURE, "IconEnergy", origin + new Vector2(48, height * .10f) * scale,
            new Vector2(44, 44) * scale, color));
        Label(frame, "BATERIA", 86, .10f, 398, .09f, white);
        Label(frame, BatteryText(), 256, .37f, 476, .32f, color, TextAlignment.CENTER);
        Meter(frame, .59f, fraction, color);
        string state = capacity <= 0 ? "BRAK BATERII" : disabledBatteries == batteryCount ? "BATERIE WYLACZONE" :
            estimateReady && sampledRate > .000001 ? "LADOWANIE" :
            estimateReady && sampledRate < -.000001 ? "ROZLADOWANIE" :
            input - output > .0001 ? "LADOWANIE" : output - input > .0001 ? "ROZLADOWANIE" : "BILANS MOCY ~0";
        Label(frame, state, 256, .76f, 472, .11f, white, TextAlignment.CENTER);
        string energy = capacity > 0 ? (stored * 1000).ToString("0.#") + " / " +
            (capacity * 1000).ToString("0.#") + " kWh" : "--";
        Label(frame, energy, 256, .92f, 472, .085f, dim, TextAlignment.CENTER);
    }
}

void DrawSpeed()
{
    using (var frame = screen.DrawFrame())
    {
        Rect(frame, 0, 0, 512, height, black);
        // Simple wheel icon; no custom textures, font or DLC needed.
        frame.Add(new MySprite(SpriteType.TEXTURE, "CircleHollow", origin + new Vector2(48, height * .10f) * scale,
            new Vector2(36, 36) * scale, cyan));
        Rect(frame, 45, height * .10f - 18, 6, 36, cyan);
        Rect(frame, 30, height * .10f - 3, 36, 6, cyan);
        Label(frame, "SEAI / LAZIK", 86, .10f, 398, .075f, white);
        Label(frame, (speed * 3.6).ToString("0"), 256, .34f, 476, .29f, cyan, TextAlignment.CENTER);
        Label(frame, "km/h", 256, .52f, 472, .085f, white, TextAlignment.CENTER);
        Label(frame, speed.ToString("0.0") + " m/s", 256, .65f, 472, .075f, dim, TextAlignment.CENTER);
        Label(frame, handbrake ? "RECZNY: WLACZONY" : "RECZNY: ZWOLNIONY", 256, .81f,
            472, .09f, handbrake ? amber : green, TextAlignment.CENTER);
        string dock = docked ? "DOK: TAK" : connectable ? "DOK: BLISKO" : "DOK: NIE";
        string wheel = wheelCount > 0 ? "KOLA " + wheelReady + "/" + wheelCount : "BRAK ZAWIESZEN";
        Label(frame, wheel + " | " + dock, 256, .95f, 476, .065f,
            wheelReady < wheelCount ? red : dim, TextAlignment.CENTER);
    }
}

void DrawPower()
{
    string title = "CZAS BATERII", value = "--:--", note = "POMIAR 5 S";
    Color color = dim;
    if (capacity <= 0) { value = "BRAK"; note = "BRAK BATERII"; }
    else if (disabledBatteries > 0) { note = "NIEAKTYWNE: " + disabledBatteries; color = amber; }
    else if (estimateReady)
    {
        if (sampledRate < -.000001)
        {
            value = Duration(stored / -sampledRate);
            note = "~ GODZINY : MINUTY";
            color = Ratio(stored, capacity) < .15 ? red : cyan;
        }
        else if (sampledRate > .000001)
        {
            title = "DO PELNA";
            value = Duration(Math.Max(0, capacity - stored) / sampledRate);
            note = "~ GODZINY : MINUTY";
            color = green;
        }
        else
        {
            value = stored <= .000001 ? "PUSTA" : Ratio(stored, capacity) >= .9999 ? "PELNA" : "--:--";
            note = "ENERGIA BEZ ZMIAN";
        }
    }
    using (var frame = screen.DrawFrame())
    {
        Rect(frame, 0, 0, 512, height, black);
        Label(frame, title, 256, .10f, 472, .09f, white, TextAlignment.CENTER);
        Label(frame, value, 256, .35f, 476, .28f, color, TextAlignment.CENTER);
        Label(frame, note, 256, .56f, 476, .075f, dim, TextAlignment.CENTER);
        Label(frame, "POBOR " + Power(output), 256, .76f, 476, .105f, amber, TextAlignment.CENTER);
        Label(frame, "DOPLYW " + Power(input), 256, .92f, 476, .105f, green, TextAlignment.CENTER);
    }
}

void Label(MySpriteDrawFrame frame, string value, float x, float relativeY, float width, float relativeHeight,
    Color color, TextAlignment alignment = TextAlignment.LEFT)
{
    measure.Clear();
    measure.Append(value);
    Vector2 one = screen.MeasureStringInPixels(measure, "Debug", 1f);
    if (one.X <= 0 || one.Y <= 0) return;
    float fontSize = Math.Min(width * scale / one.X, height * relativeHeight * scale / one.Y);
    var sprite = MySprite.CreateText(value, "Debug", color, fontSize, alignment);
    sprite.Position = origin + new Vector2(x * scale, height * relativeY * scale - one.Y * fontSize / 2);
    frame.Add(sprite);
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

string BatteryText() { return capacity > 0 ? (Ratio(stored, capacity) * 100).ToString("0.0") + "%" : "BRAK"; }
double Ratio(double value, double maximum) { return maximum > 0 ? Math.Max(0, Math.Min(1, value / maximum)) : 0; }
string Power(double mw) { return mw >= 1 ? mw.ToString("0.00") + " MW" : (mw * 1000).ToString("0.0") + " kW"; }

string Duration(double hours)
{
    if (double.IsNaN(hours) || double.IsInfinity(hours) || hours < 0) return "--:--";
    if (hours >= 100) return ">99 h";
    int minutes = (int)Math.Ceiling(hours * 60);
    if (minutes >= 6000) return ">99 h";
    return (minutes / 60).ToString("00") + ":" + (minutes % 60).ToString("00");
}
