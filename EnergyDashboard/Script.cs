// SEAI Energy Dashboard 1.0 - paste this body into a Programmable Block.
// SmallBlockCockpit surface 0 is the central screen. No flight/power controls.
// Commands: refresh, start, restore. Optional CustomData [SEAI.Display]: CockpitName, Surface.
readonly List<IMyBatteryBlock> batteries = new List<IMyBatteryBlock>();
readonly List<IMyGasTank> tanks = new List<IMyGasTank>();
readonly List<IMyReactor> reactors = new List<IMyReactor>();
readonly MyIni saved = new MyIni();
IMyCockpit cockpit;
IMyTextSurface screen;
int surfaceIndex;
int updates;
bool paused;
readonly Color background = new Color(5, 16, 29);
readonly Color white = new Color(221, 241, 252);
readonly Color muted = new Color(115, 156, 179);
readonly Color cyan = new Color(52, 209, 235);

public Program()
{
    saved.TryParse(Storage);
    paused = !saved.Get("Dashboard", "Enabled").ToBoolean(true);
    Runtime.UpdateFrequency = paused ? UpdateFrequency.None : UpdateFrequency.Update100;
}

public void Save() { Storage = saved.ToString(); }

public void Main(string argument, UpdateType updateSource)
{
    string command = (argument ?? "").Trim().ToLowerInvariant();
    if (command == "restore") { Restore(); return; }
    if (command == "start") {
        paused = false; Runtime.UpdateFrequency = UpdateFrequency.Update100;
        saved.Set("Dashboard", "Enabled", true); Storage = saved.ToString();
    }
    if (paused) return;
    if (cockpit == null || cockpit.CubeGrid != Me.CubeGrid || !cockpit.IsFunctional)
    {
        screen = null;
        if (!BindScreen()) return;
    }
    if (screen == null) return;

    // Exact grid: a connector must not add another ship or the station to totals.
    GridTerminalSystem.GetBlocksOfType(batteries, b => b.CubeGrid == Me.CubeGrid);
    GridTerminalSystem.GetBlocksOfType(tanks, b => b.CubeGrid == Me.CubeGrid &&
        b.BlockDefinition.SubtypeId.IndexOf("Hydrogen", StringComparison.OrdinalIgnoreCase) >= 0);
    GridTerminalSystem.GetBlocksOfType(reactors, b => b.CubeGrid == Me.CubeGrid);
    double charge = 0, capacity = 0, input = 0, output = 0;
    foreach (var b in batteries) {
        charge += b.CurrentStoredPower; capacity += b.MaxStoredPower;
        input += b.CurrentInput; output += b.CurrentOutput;
    }
    double fuel = 0, fuelCapacity = 0;
    int stockpile = 0;
    foreach (var tank in tanks) {
        fuel += tank.Capacity * tank.FilledRatio; fuelCapacity += tank.Capacity;
        if (tank.Stockpile) stockpile++;
    }
    double uranium = 0;
    foreach (var reactor in reactors)
        uranium += (double)reactor.GetInventory().GetItemAmount(MyItemType.MakeIngot("Uranium"));
    double batteryRatio = capacity > 0 ? MathHelper.Clamp(charge / capacity, 0, 1) : 0;
    double fuelRatio = fuelCapacity > 0 ? MathHelper.Clamp(fuel / fuelCapacity, 0, 1) : 0;
    updates++;
    string report = "SEAI ENERGY v1.0 | update=" + updates + "\n" +
        "Grid=" + Me.CubeGrid.EntityId + " | cockpit=" + cockpit.EntityId + " | surface=" + surfaceIndex + "\n" +
        "Battery=" + (capacity > 0 ? (batteryRatio * 100).ToString("F1") + "%" : "none") +
        " | " + charge.ToString("F6") + "/" + capacity.ToString("F6") + " MWh | count=" + batteries.Count + "\n" +
        "H2=" + (fuelCapacity > 0 ? (fuelRatio * 100).ToString("F1") + "%" : "no tanks") +
        " | " + fuel.ToString("F0") + "/" + fuelCapacity.ToString("F0") + " L | tanks=" + tanks.Count + "\n" +
        "Uranium=" + uranium.ToString("F3") + " kg in reactors | stockpile=" + stockpile + "\n" +
        "Scope=PB grid only; H2 tanks only; no flight or energy settings changed.";
    screen.ContentType = ContentType.SCRIPT;
    screen.Script = "";
    screen.ScriptBackgroundColor = background;
    // Text buffer is an audit copy; visible output is the sprite frame below.
    screen.WriteText(report, false);
    using (var frame = screen.DrawFrame())
    {
        Box(frame, 256, 256, 512, 512, background);
        Text(frame, "SEAI  /  ENERGIA", 32, 24, 0.85f, white);
        Box(frame, 471, 40, 8, 8, updates % 2 == 0 ? cyan : muted);
        Box(frame, 256, 66, 448, 2, new Color(30, 65, 85));
        Meter(frame, "BATERIE", capacity > 0 ? (batteryRatio * 100).ToString("F0") + "%" : "BRAK",
            batteryRatio, 88, capacity > 0 ? (charge * 1000).ToString("F1") + " / " +
            (capacity * 1000).ToString("F1") + " kWh" : "Brak baterii na tym gridzie");
        Meter(frame, "PALIWO / WODOR", fuelCapacity > 0 ? (fuelRatio * 100).ToString("F0") + "%" : "BRAK",
            fuelRatio, 275, fuelCapacity > 0 ? (fuel / 1000).ToString("F1") + " / " +
            (fuelCapacity / 1000).ToString("F1") + " kL" : "Brak zbiornikow H2");
        string footer = reactors.Count > 0 ? "URAN  " + uranium.ToString("F2") + " kg" : "TYLKO TEN STATEK";
        Text(frame, footer, 32, 461, 0.66f, muted);
        string mode = stockpile > 0 ? "H2: STOCKPILE" : input - output > 0.0001 ? "LADOWANIE" : "AKTYWNY";
        Text(frame, mode, 480, 461, 0.59f, stockpile > 0 ? new Color(255, 190, 65) : cyan, TextAlignment.RIGHT);
    }
    Echo(report);
}

bool BindScreen()
{
    long existingId = saved.Get("Original", "CockpitId").ToInt64(0);
    if (existingId != 0) {
        cockpit = GridTerminalSystem.GetBlockWithId(existingId) as IMyCockpit;
        surfaceIndex = saved.Get("Original", "Surface").ToInt32(0);
        if (cockpit == null || cockpit.CubeGrid != Me.CubeGrid || !cockpit.IsFunctional) {
            Echo("SEAI: saved cockpit missing/damaged. No other screen was changed."); return false;
        }
    } else {
        var config = new MyIni();
        config.TryParse(Me.CustomData);
        string name = config.Get("SEAI.Display", "CockpitName").ToString("");
        surfaceIndex = config.Get("SEAI.Display", "Surface").ToInt32(0);
        var candidates = new List<IMyCockpit>();
        GridTerminalSystem.GetBlocksOfType(candidates, c => c.CubeGrid == Me.CubeGrid && c.IsFunctional &&
            c.SurfaceCount > surfaceIndex && surfaceIndex >= 0 && (name == "" || c.CustomName == name));
        cockpit = candidates.Find(c => c.IsUnderControl) ?? candidates.Find(c => c.IsMainCockpit);
        if (cockpit == null && candidates.Count == 1) cockpit = candidates[0];
        if (cockpit == null) { Echo("SEAI: choose CockpitName in PB CustomData; no unambiguous cockpit."); return false; }
    }
    if (surfaceIndex < 0 || surfaceIndex >= cockpit.SurfaceCount) { Echo("SEAI: invalid screen index."); return false; }
    screen = cockpit.GetSurface(surfaceIndex);
    if (existingId == 0) {
        saved.Set("Original", "CockpitId", cockpit.EntityId);
        saved.Set("Original", "Surface", surfaceIndex);
        saved.Set("Original", "ContentType", (int)screen.ContentType);
        saved.Set("Original", "Script", screen.Script);
        saved.Set("Original", "ScriptBackground", screen.ScriptBackgroundColor.PackedValue.ToString());
        saved.Set("Original", "ScriptForeground", screen.ScriptForegroundColor.PackedValue.ToString());
        saved.Set("Original", "Text", screen.GetText());
        Storage = saved.ToString();
    }
    return true;
}

void Restore()
{
    long id = saved.Get("Original", "CockpitId").ToInt64(0);
    var originalCockpit = GridTerminalSystem.GetBlockWithId(id) as IMyCockpit;
    int index = saved.Get("Original", "Surface").ToInt32(0);
    if (originalCockpit == null || originalCockpit.CubeGrid != Me.CubeGrid || index < 0 || index >= originalCockpit.SurfaceCount) {
        Echo("SEAI: cannot find saved screen to restore."); return;
    }
    var target = originalCockpit.GetSurface(index);
    target.WriteText(saved.Get("Original", "Text").ToString(""), false);
    uint packed;
    if (UInt32.TryParse(saved.Get("Original", "ScriptBackground").ToString(), out packed))
        target.ScriptBackgroundColor = new Color(packed);
    if (UInt32.TryParse(saved.Get("Original", "ScriptForeground").ToString(), out packed))
        target.ScriptForegroundColor = new Color(packed);
    target.ContentType = (ContentType)saved.Get("Original", "ContentType").ToInt32(0);
    target.Script = saved.Get("Original", "Script").ToString("");
    paused = true;
    saved.Set("Dashboard", "Enabled", false);
    Storage = saved.ToString();
    Runtime.UpdateFrequency = UpdateFrequency.None;
    Echo("SEAI: original central screen restored. Run start to enable dashboard.");
}

void Meter(MySpriteDrawFrame frame, string label, string value, double ratio, float y, string detail)
{
    Color color = ratio < 0.15 ? new Color(255, 95, 95) : ratio < 0.3 ? new Color(255, 190, 65) : cyan;
    Text(frame, label, 32, y, 0.78f, muted);
    Text(frame, value, 30, y + 28, 2.45f, white);
    Box(frame, 256, y + 114, 448, 14, new Color(23, 48, 65));
    if (ratio > 0) Box(frame, 32 + (float)ratio * 224, y + 114, (float)ratio * 448, 14, color);
    Text(frame, detail, 32, y + 133, 0.69f, muted);
}

void Box(MySpriteDrawFrame frame, float x, float y, float width, float height, Color color)
{
    float scale = Math.Min(screen.SurfaceSize.X, screen.SurfaceSize.Y) / 512f;
    Vector2 origin = (screen.TextureSize - new Vector2(512 * scale)) * 0.5f;
    frame.Add(new MySprite(SpriteType.TEXTURE, "SquareSimple", origin + new Vector2(x, y) * scale,
        new Vector2(width, height) * scale, color));
}

void Text(MySpriteDrawFrame frame, string text, float x, float y, float fontSize, Color color, TextAlignment alignment = TextAlignment.LEFT)
{
    float scale = Math.Min(screen.SurfaceSize.X, screen.SurfaceSize.Y) / 512f;
    Vector2 origin = (screen.TextureSize - new Vector2(512 * scale)) * 0.5f;
    var sprite = MySprite.CreateText(text, "Debug", color, fontSize * scale, alignment);
    sprite.Position = origin + new Vector2(x, y) * scale;
    frame.Add(sprite);
}
