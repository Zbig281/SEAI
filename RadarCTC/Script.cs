// SEAI RADAR CTC 1.2.0 | calosc do NOWEGO PB | RADAR_CTC_INSTRUKCJA.md
// LCD: [CTC] RADAR (kopie lub automatyczne 3x3) albo [CTC] RADAR 1..9.
// Kamera: Scaner / Skaner / Scanner / [CTC] SCAN.
// Mapa i skan domyslnie 10 km. skala auto / skala 10000 (metry).
// Start: CTC podaje kierunek lokalnym kamerom, nie sterujemy wieza.
// ctc = wroc do osi CTC. auto / szeroko / prosto = wlasna os kamery.
// CTC i wieze, slady gridow 10 min. Na radarze: sygnal 9760 (os CTC),
// GPS:... lub [CTC] SYGNAL na wlasnym bloku AI Defensive. Bez czytania HUD.
// clear usuwa pamiec i reczny punkt. Zmiana blokow: refresh.
// Run start na kadlubie. Gdy kamera jest za zawiasem: ten sam kod
// w PB na gridzie kamery, Run skaner. Stop wykonaj lokalnie na kazdym PB.
// Tylko odczyt CTC. Zadnych komend dla wiezy, broni lub innych gridow.

const int MaxContacts = 24, MaxCameras = 12, MaxControllers = 16;
const string LcdName = "[CTC] RADAR", AxisTag = "[CTC] PRZOD";
const string Signal = "SEAI.CTC.v1", Reply = "SEAI.CTC.ack.v1";
const double LinkTimeout = 3.5;
enum Mode { Off, Radar, Head }
Mode mode;
long host;
double now, nextReport, nextFrame, nextPulse, range = 10000, halfAngle = 1, keep = 22, history = 600;
string channel = "1", error = "", panelError = "", reference = "PB";
long peerFilter;
bool straight, wide, pinned, firstPin, useBearing, bearingValid, bearingInCone, headElsewhere;
Vector3D bearing;
double mapRange;
Vector3D anchor;
readonly int[] steps = new int[6], passes = new int[6];
readonly Vector3D[] lastAxes = new Vector3D[6];
readonly bool[] searchDue = new bool[6];
int cameraIndex, shots, controllersOnline, locks, lastController;
long started;
double lastMs, averageMs;
IMyShipController seat;
readonly List<IMyTurretControlBlock> turrets = new List<IMyTurretControlBlock>();
readonly List<IMyLargeTurretBase> guns = new List<IMyLargeTurretBase>();
readonly List<IMyDefensiveCombatBlock> receivers = new List<IMyDefensiveCombatBlock>();
readonly List<IMyShipController> pilots = new List<IMyShipController>();
readonly List<IMyCameraBlock> cameras = new List<IMyCameraBlock>();
readonly List<IMyTextPanel> panels = new List<IMyTextPanel>();
readonly IMyTextPanel[] wall = new IMyTextPanel[9];
const int MaxCopies = 12;
readonly List<IMyTextPanel> copies = new List<IMyTextPanel>();
bool tiled, autoWall;

class Lens {
    public IMyCameraBlock Block;
    public bool Changed;
}
readonly List<Lens> lenses = new List<Lens>();
class Track {
    public long Id;
    public Vector3D Position, Velocity;
    public int Relation;
    public MyDetectedEntityType Kind;
    public double Seen, Tried = -100, ControllerAt = -100;
    public bool Locked, FromGun;
}
readonly List<Track> tracks = new List<Track>();
readonly StringBuilder report = new StringBuilder();

public Program()
{
    host = Me.CubeGrid.EntityId;
    Runtime.UpdateFrequency = UpdateFrequency.None;
    RestoreAfterReload();
    Echo("RADAR CTC 1.2.0 | STOP\nRun start = radar\nRun skaner = PB przy kamerze\nID " + Me.EntityId);
}

bool Own(IMyTerminalBlock b)
{
    return b != null && !b.Closed && b.CubeGrid == Me.CubeGrid && Me.CubeGrid.EntityId == host;
}
bool Local(IMyTerminalBlock b)
{
    if (!Own(b)) return false;
    var cell = Me.CubeGrid.GetCubeBlock(b.Position);
    return cell != null && cell.FatBlock == b;
}
string Name(IMyTerminalBlock b)
{
    string s = b.CustomName.Trim();
    if (s.StartsWith("M.", StringComparison.OrdinalIgnoreCase) || s.StartsWith("S.", StringComparison.OrdinalIgnoreCase))
        s = s.Substring(2).Trim();
    return s;
}
bool Scanner(IMyCameraBlock c)
{
    if (!Own(c)) return false;
    string s = Name(c);
    return s.Equals("Scaner", StringComparison.OrdinalIgnoreCase) ||
        s.Equals("Skaner", StringComparison.OrdinalIgnoreCase) ||
        s.Equals("Scanner", StringComparison.OrdinalIgnoreCase) ||
        s.IndexOf("[CTC] SCAN", StringComparison.OrdinalIgnoreCase) >= 0;
}
int Tile(IMyTextPanel p)
{
    if (!Own(p)) return -1;
    var n = Name(p);
    if (n == LcdName) return 0;
    if (n.Length == LcdName.Length + 2 && n.StartsWith(LcdName + " ", StringComparison.Ordinal)
        && n[n.Length-1] >= '1' && n[n.Length-1] <= '9') return n[n.Length-1] - '0';
    return -1;
}
bool Finite(double x) { return !double.IsNaN(x) && !double.IsInfinity(x); }
bool Configure()
{
    var ini = new MyIni();
    MyIniParseResult result;
    if (!ini.TryParse(Me.CustomData ?? "", out result)) { error = "Custom Data: " + result; return false; }
    range = ini.Get("Radar", "RangeM").ToDouble(10000);
    mapRange = ini.Get("Radar", "MapRangeM").ToDouble(range);
    halfAngle = ini.Get("Radar", "HalfAngleDeg").ToDouble(1);
    keep = ini.Get("Radar", "KeepSeconds").ToDouble(22);
    history = ini.Get("Radar", "HistorySeconds").ToDouble(600);
    channel = ini.Get("Radar", "Channel").ToString("1").Trim();
    var pin = ini.Get("Radar", "PeerId").ToString("0");
    if (!Finite(range) || range < 100 || range > 20000 || !Finite(halfAngle) ||
        !Finite(mapRange) || (mapRange != 0 && (mapRange < 100 || mapRange > 100000)) ||
        halfAngle < 0 || halfAngle > 45 || !Finite(keep) || keep < 2 || keep > 60 ||
        !Finite(history) || history < 0 || history > 3600 || channel.Length < 1 || channel.Length > 24 || !long.TryParse(pin, out peerFilter) || peerFilter < 0)
    { error = "Sprawdz [Radar] w Custom Data"; return false; }
    return true;
}
// Auto-layout uses the LCD mounting plane and axes, even when there is no cockpit.
bool ArrangeWall()
{
    if (copies.Count != 9 || !Own(copies[0])) return false;
    var first = copies[0];
    var bearing = first.Orientation;
    Vector3D up = new Vector3D(Base6Directions.GetIntVector(bearing.Up));
    Vector3D forward = new Vector3D(Base6Directions.GetIntVector(bearing.Forward));
    Vector3D right = Vector3D.Cross(forward,up);
    Vector3D origin = new Vector3D(first.Position);
    double left=0, top=0, bottom=0, end=0;
    foreach (var p in copies)
    {
        if (!Own(p) || p.Orientation.Up != bearing.Up || p.Orientation.Forward != bearing.Forward ||
            p.BlockDefinition.SubtypeId != first.BlockDefinition.SubtypeId || p.SurfaceSize.X < 1 ||
            Math.Abs(p.SurfaceSize.X - p.SurfaceSize.Y) > 1) return false;
        Vector3D pos = new Vector3D(p.Position)-origin;
        if (Math.Abs(Vector3D.Dot(pos,forward)) > .01) return false;
        double x = Vector3D.Dot(pos,right), y = Vector3D.Dot(pos,up);
        left=Math.Min(left,x); end=Math.Max(end,x);
        bottom=Math.Min(bottom,y); top=Math.Max(top,y);
    }
    if (end-left < 2 || Math.Abs((end-left)-(top-bottom)) > .01) return false;
    var order = new IMyTextPanel[9];
    foreach (var p in copies)
    {
        if (!Own(p)) return false;
        Vector3D pos = new Vector3D(p.Position)-origin;
        double x = (Vector3D.Dot(pos,right)-left)*2/(end-left);
        double y = (top-Vector3D.Dot(pos,up))*2/(top-bottom);
        int column = (int)Math.Round(x), row = (int)Math.Round(y);
        if (column < 0 || column > 2 || row < 0 || row > 2 || Math.Abs(x-column) > .01 ||
            Math.Abs(y-row) > .01 || order[row*3+column] != null) return false;
        order[row*3+column] = p;
    }
    for (int i=0; i<9; i++) wall[i] = order[i];
    copies.Clear();
    return true;
}
bool PanelAt(IMyTextPanel p, int tile)
{
    int tag = Tile(p);
    if (tile > 0 && autoWall) return tag == 0 && wall[tile-1] == p;
    return tag == tile;
}
void Discover()
{
    panelError = "";
    copies.Clear(); autoWall = tiled = false; Array.Clear(wall, 0, 9);
    seat = null; reference = "PB"; turrets.Clear(); panels.Clear(); pilots.Clear(); guns.Clear(); receivers.Clear();
    if (mode == Mode.Radar)
    {
        GridTerminalSystem.GetBlocksOfType(turrets, t => Own(t));
        GridTerminalSystem.GetBlocksOfType(guns, g => Own(g));
        GridTerminalSystem.GetBlocksOfType(receivers, r => Own(r) && Name(r).Contains("[CTC] SYGNAL"));
        GridTerminalSystem.GetBlocksOfType(pilots, s => Own(s));
        GridTerminalSystem.GetBlocksOfType(panels, p => Tile(p) >= 0);
        int named = 0, main = 0;
        foreach (var s in pilots) if (Own(s) && s.IsFunctional)
        {
            if (Name(s).Contains(AxisTag)) { seat = s; named++; }
            else if (s.IsMainCockpit && named == 0) { seat = s; main++; }
        }
        if (named > 1 || (named == 0 && main > 1)) seat = null;
        if (seat == null && pilots.Count == 1 && Own(pilots[0]) && pilots[0].IsFunctional) seat = pilots[0];
        if (Own(seat)) reference = seat.CustomName;
        int n = 0;
        foreach (var p in panels)
        {
            int ix = Tile(p);
            if (ix < 0) continue;
            if (ix == 0)
            {
                if (copies.Count < MaxCopies) copies.Add(p);
            }
            else
            {
                if (wall[ix-1] != null) panelError = "Powtorzony LCD " + ix;
                wall[ix-1] = p; n++;
            }
        }
        if (n == 0 && copies.Count == 9) autoWall = ArrangeWall();
        tiled = autoWall || (n == 9 && panelError == "");
        if (!tiled && n > 0 && panelError == "") panelError = "Sciana LCD " + n + "/9";
        if (!tiled && copies.Count == 0 && panelError == "") panelError = "Brak " + LcdName;
        if (panels.Count-n > MaxCopies) panelError = "Limit kopii: " + MaxCopies;
    }
    GridTerminalSystem.GetBlocksOfType(cameras, c => Scanner(c));
    foreach (var c in cameras)
    {
        if (lenses.Count >= MaxCameras) break;
        if (Local(c) && Scanner(c)) lenses.Add(new Lens { Block = c });
    }
}
void RecordBlocks()
{
    var ids = new StringBuilder();
    foreach (var lens in lenses) if (lens.Changed && Own(lens.Block))
        ids.Append("|").Append(lens.Block.EntityId);
    if (mode == Mode.Radar)
    {
        foreach (var p in copies) if (Tile(p) == 0) ids.Append("|P").Append(p.EntityId);
        if (tiled) for (int i = 0; i < 9; i++)
            if (PanelAt(wall[i],i+1)) ids.Append(autoWall && i != 4 ? "|W" : "|P").Append(wall[i].EntityId);
    }
    Storage = ids.Length == 0 ? "" : "CTC1|" + host + ids.ToString();
}
void RestoreAfterReload()
{
    string[] p = (Storage ?? "").Split('|');
    long grid, id;
    if (p.Length >= 3 && p[0] == "CTC1" && long.TryParse(p[1], out grid) && grid == host)
        for (int i = 2; i < p.Length && i < MaxCameras + MaxCopies + 11; i++)
        {
            if (p[i].Length > 1 && (p[i][0] == 'P' || p[i][0] == 'W') && long.TryParse(p[i].Substring(1),out id))
            {
                var lcd = GridTerminalSystem.GetBlockWithId(id) as IMyTextPanel;
                int tile = Tile(lcd);
                if (tile >= 0 && lcd.EntityId == id && lcd.ContentType == ContentType.SCRIPT &&
                    string.IsNullOrEmpty(lcd.Script) && Local(lcd)) StopPanel(lcd,tile,p[i][0] == 'W');
            }
            else if (long.TryParse(p[i], out id))
            {
                var c = GridTerminalSystem.GetBlockWithId(id) as IMyCameraBlock;
                if (Scanner(c) && c.EntityId == id && c.EnableRaycast && Local(c)) c.EnableRaycast = false;
            }
        }
    Storage = "";
}
void Release()
{
    foreach (var lens in lenses)
    {
        var c = lens.Block;
        if (lens.Changed && Own(c) && c.EnableRaycast && Local(c)) c.EnableRaycast = false;
    }
    lenses.Clear(); Storage = "";
}
void Stop(bool paint)
{
    if (paint && mode == Mode.Radar) Blank();
    Release();
    mode = Mode.Off; Runtime.UpdateFrequency = UpdateFrequency.None;
    tracks.Clear(); signals.Clear(); manual = null; nextSignal = now; gunIndex = 0;
    tileNext = -1; peer = 0; lastStamp = 0; lastSerial = 0;
    peerAt = ackAt = -100; remoteRange = 0; straight = wide = pinned = false;
    ResetPattern();
    if (listener != null) { IGC.DisableBroadcastListener(listener); listener = null; }
}
void Begin(Mode next)
{
    Stop(true);
    host = Me.CubeGrid.EntityId;
    if (!Configure()) return;
    mode = next;
    useBearing = mode == Mode.Radar;
    bearingValid = bearingInCone = headElsewhere = false;
    zoom = 0;
    started = DateTime.UtcNow.Ticks;
    acknowledged = serial;
    Discover(); RecordBlocks();
    shots = cameraIndex = controllersOnline = locks = lastController = 0;
    nextReport = nextFrame = nextPulse = now;
    if (mode == Mode.Radar) listener = IGC.RegisterBroadcastListener(Signal);
    Runtime.UpdateFrequency = UpdateFrequency.Update10;
}
public void Main(string argument, UpdateType updateSource)
{
    double dt = Runtime.TimeSinceLastRun.TotalSeconds;
    if (dt > 0 && Finite(dt)) now += dt;
    lastMs = Runtime.LastRunTimeMs;
    averageMs = averageMs * .9 + lastMs * .1;
    string cmd = (argument ?? "").Trim().ToLowerInvariant();
    if (cmd != "") { error = ""; nextReport = now; }
    if (Me.CubeGrid.EntityId != host && mode != Mode.Off)
    { Stop(false); Echo("STOP | zmiana grida PB"); return; }
    if (cmd == "stop") Stop(true);
    else if (cmd == "start") Begin(Mode.Radar);
    else if (cmd == "skaner") Begin(Mode.Head);
    else if (cmd == "refresh" && mode != Mode.Off)
    {
        var old = new List<Track>(tracks);
        var mark = manual;
        string priorChannel = channel; long priorFilter = peerFilter;
        Begin(mode);
        if (mode != Mode.Off)
        {
            if (channel == priorChannel && peerFilter == priorFilter) tracks.AddRange(old);
            manual = mark;
        }
    }
    else if (cmd.StartsWith("skala ",StringComparison.Ordinal) && mode == Mode.Radar)
    {
        int metres;
        string value = cmd.Substring(6).Trim();
        if (value == "auto") mapRange = 0;
        else if (int.TryParse(value,out metres) && metres >= 100 && metres <= 100000) mapRange = metres;
        else error = "skala 10000 lub skala auto";
        zoom = 0; nextFrame = now; tileNext = -1;
    }
    else if (cmd == "prosto" || cmd == "auto" || cmd == "szeroko" || (cmd == "ctc" && mode == Mode.Radar))
    {
        useBearing = cmd == "ctc"; nextFrame = now; tileNext = -1;
        straight = cmd == "prosto"; wide = cmd == "szeroko"; pinned = false; ResetPattern();
    }
    else if (cmd.StartsWith("sygnal ", StringComparison.Ordinal) && mode == Mode.Radar)
        MarkFromTurret(cmd.Substring(7));
    else if (cmd.StartsWith("gps:", StringComparison.Ordinal))
    {
        MyWaypointInfo waypoint;
        if (MyWaypointInfo.TryParse(argument.Trim(), out waypoint) && Finite(waypoint.Coords.LengthSquared()))
        { AimAt(waypoint.Coords, "GPS"); }
        else error = "Wklej pelny GPS:nazwa:X:Y:Z:";
    }
    else if (cmd == "clear")
    {
        tracks.Clear(); manual = null; pinned = false; ResetPattern(); tileNext = -1; nextSignal = nextFrame = now;
    }
    else if (cmd != "" && cmd != "status" && cmd != "refresh") error = "Nieznana komenda: " + cmd;
    if (mode == Mode.Off) { Echo("STOP | Run start / skaner\n" + error); return; }
    for (int i = tracks.Count - 1; i >= 0; i--)
    {
        var t = tracks[i];
        double limit = mode == Mode.Radar && GridTrack(t) ? Math.Max(keep,history) : keep;
        if (now - t.Seen >= limit) tracks.RemoveAt(i);
        else tracks[i].Locked = false;
    }
    if (mode == Mode.Radar)
    {
        ReadControllers(); Receive(); ReadGuns();
        if (now >= nextSignal) ReadSignals();
    }
    else ReadAck();
    Track hit = Scan();
    if (mode == Mode.Head && (hit != null || now >= nextPulse)) SendPulse(hit);
    if (now >= nextReport) { Status(); nextReport = now + 1.0; }
    if (mode == Mode.Radar && Runtime.CurrentInstructionCount < Runtime.MaxInstructionCount * .45)
        DisplayStep();
}

// HUD symbols are not exposed by the PB API. Keep waypoints separate from detections.
class MapSignal
{
    public Vector3D Position;
    public string Source;
    public double SetAt;
    public long Beacon;
}
readonly List<MapSignal> signals = new List<MapSignal>();
MapSignal manual;
double nextSignal;
int gunIndex;
bool GridTrack(Track t)
{
    return t.Kind == MyDetectedEntityType.LargeGrid || t.Kind == MyDetectedEntityType.SmallGrid;
}
string Elapsed(double age)
{
    return age < 60 ? ((int)age).ToString() + " s" :
        ((int)age/60).ToString() + "m " + ((int)age%60).ToString("00") + "s";
}
void AimAt(Vector3D pos, string label)
{
    if (!Finite(pos.LengthSquared())) { error = "Bledna pozycja"; return; }
    anchor = pos; pinned = firstPin = true; straight = wide = false; ResetPattern();
    if (mode == Mode.Radar)
    {
        manual = new MapSignal { Position = pos, Source = label, SetAt = now };
        nextSignal = nextFrame = now; tileNext = -1;
    }
}
void MarkFromTurret(string metres)
{
    int distance;
    if (!int.TryParse(metres.Trim(),out distance) || distance < 1 || distance > 100000)
    { error = "sygnal 9760 (metry)"; return; }
    IMyTurretControlBlock chosen = null;
    int count = 0;
    foreach (var t in turrets)
    {
        if (!Own(t) || !t.IsWorking) continue;
        count++; chosen = t;
        if (t.IsUnderControl) { count = 1; break; }
    }
    if (count != 1 || !Own(chosen) || chosen.Camera == null)
    { error = "Wybierz jeden CTC z kamera"; return; }
    // Only the controller on our grid is queried. The camera may be on another grid.
    Vector3D axis = chosen.GetShootDirection();
    if (!Finite(axis.LengthSquared()) || axis.LengthSquared() < .5)
    { error = "Brak kierunku CTC"; return; }
    AimAt(chosen.GetPosition()+Vector3D.Normalize(axis)*distance,"~ CTC");
}
void ReadSignals()
{
    nextSignal = now + .5;
    signals.Clear();
    if (manual != null)
    {
        if (manual.Source == "~ CTC" && now-manual.SetAt >= Math.Max(keep,history))
        { manual = null; pinned = false; }
        else signals.Add(manual);
    }
    int checkedBlocks = 0;
    foreach (var b in receivers)
    {
        if (++checkedBlocks > 6) break;
        if (!Own(b) || !b.IsFunctional || !Name(b).Contains("[CTC] SYGNAL") || b.CustomFleeCoordinates.HasValue) continue;
        var pos = b.FleeCoordinates;
        if (!pos.HasValue || !Finite(pos.Value.LengthSquared())) continue;
        long id = b.FleeBeaconEntityId ?? 0;
        bool duplicate = false;
        foreach (var s in signals)
            if ((id != 0 && id == s.Beacon) || Vector3D.DistanceSquared(pos.Value,s.Position) < .01) duplicate = true;
        if (!duplicate) signals.Add(new MapSignal { Position = pos.Value, Source = id == 0 ? "GPS AI" : "BEACON", Beacon = id, SetAt = now });
    }
}
void ReadGuns()
{
    int n = Math.Min(4,guns.Count);
    for (int i=0; i<n; i++)
    {
        if (gunIndex >= guns.Count) gunIndex = 0;
        var gun = guns[gunIndex++];
        if (!Own(gun) || !gun.IsWorking || !gun.HasTarget) continue;
        var t = Accept(gun.GetTargetedEntity(),false);
        if (t != null) t.FromGun = true;
    }
}
void ReadControllers()
{
    controllersOnline = locks = 0; lastController = 0;
    bearingValid = false;
    IMyTurretControlBlock single = null, pilot = null;
    int count = 0;
    foreach (var t in turrets)
    {
        if (count++ >= MaxControllers) break;
        if (!Own(t) || !t.IsWorking) continue;
        controllersOnline++;
        if (useBearing && !pinned && lenses.Count > 0)
        {
            single = t;
            if (t.IsUnderControl) pilot = t;
        }
        lastController = Math.Max(lastController, (int)t.Range);
        if (!t.HasTarget) continue;
        var info = t.GetTargetedEntity();
        if (Accept(info, true) != null) locks++;
    }
    // Query only the local controller. Never dereference a weapon or camera on its head.
    var chosen = pilot ?? (controllersOnline == 1 ? single : null);
    if (!Own(chosen) || chosen.GetDirectionSource() == null) return;
    var dir = (Vector3D)chosen.GetShootDirection();
    if (!Finite(dir.LengthSquared()) || dir.LengthSquared() < .5) return;
    bearing = Vector3D.Normalize(dir); bearingValid = true;
}
int Relation(MyRelationsBetweenPlayerAndBlock r)
{
    if (r == MyRelationsBetweenPlayerAndBlock.Enemies) return 3;
    if (r == MyRelationsBetweenPlayerAndBlock.Neutral) return 2;
    if (r == MyRelationsBetweenPlayerAndBlock.NoOwnership) return 1;
    return 0;
}
bool TargetType(MyDetectedEntityType t)
{
    return t == MyDetectedEntityType.SmallGrid || t == MyDetectedEntityType.LargeGrid ||
           t == MyDetectedEntityType.CharacterHuman || t == MyDetectedEntityType.CharacterOther ||
           t == MyDetectedEntityType.Missile || t == MyDetectedEntityType.Meteor;
}
Track Accept(MyDetectedEntityInfo info, bool locked)
{
    if (info.IsEmpty() || !TargetType(info.Type)) return null;
    return Remember(info.EntityId, info.Position, info.Velocity, Relation(info.Relationship), info.Type, locked, 0);
}
Track Remember(long id, Vector3D pos, Vector3D speed, int relation, MyDetectedEntityType kind, bool locked, double age)
{
    if (id == 0 || id == host || !TargetType(kind) || !Finite(pos.LengthSquared()) ||
        !Finite(speed.LengthSquared()) || age >= keep || age < 0 || relation < 0 || relation > 3) return null;
    Track found = null;
    for (int i = 0; i < tracks.Count; i++)
        if (tracks[i].Id == id)
        {
            found = tracks[i];
            if ((found.Locked && !locked) || found.Seen > now - age) return null;
            if (relation == 0) { tracks.RemoveAt(i); return null; }
            break;
        }
    if (relation == 0) return null;
    if (found == null)
    {
        if (tracks.Count >= MaxContacts)
        {
            int worst = -1;
            for (int i = 0; i < tracks.Count; i++)
            {
                var a = tracks[i];
                if (a.Locked) continue;
                if (worst < 0 || a.Seen < tracks[worst].Seen) worst = i;
            }
            if (worst < 0) return null;
            tracks.RemoveAt(worst);
        }
        found = new Track { Id = id }; tracks.Add(found);
    }
    found.Seen = now - age; found.Locked = locked; found.Relation = relation;
    found.FromGun = false;
    if (locked) found.ControllerAt = now;
    found.Position = pos; found.Velocity = speed; found.Kind = kind;
    return found;
}

// One ray per update at most. Range is a charge budget, never a sphere of detection.
double Reach(IMyCameraBlock c)
{
    double cap = c.RaycastDistanceLimit;
    return cap < 0 ? range : Math.Min(range, cap);
}
int online;
double localRange, charge;
Track AfterRay(IMyCameraBlock eye, MyDetectedEntityInfo info)
{
    // Refresh the gauge after the game has deducted this ray.
    if (Own(eye)) charge = Math.Min(1,eye.AvailableScanRange / Math.Max(1,Reach(eye)));
    return Accept(info,false);
}
Vector3D scanAxis;
bool outside;
void ResetPattern()
{
    Array.Clear(passes,0,6); Array.Clear(steps,0,6); Array.Clear(lastAxes,0,6); Array.Clear(searchDue,0,6);
    outside = false;
}
string ScanMode() { return pinned ? "GPS" : straight ? "PROSTO" : wide ? "SZEROKO" :
    bearingValid && bearingInCone ? "OS CTC" : "AUTO"; }
bool CoversBearing(IMyCameraBlock cam)
{
    return bearingValid && Vector3D.Dot(bearing, cam.WorldMatrix.Forward) >=
        Math.Cos(Math.Min(89.9, Math.Max(0,cam.RaycastConeLimit))*Math.PI/180);
}
double Sector() { return wide ? 12 : straight ? 0 : halfAngle; }
Track Follow(IMyCameraBlock eye, double distance, out Vector3D point)
{
    Track best = null; point = Vector3D.Zero;
    Vector3D origin = eye.GetPosition();
    foreach (var t in tracks)
    {
        double age = now-t.Seen;
        if (t.Locked || age < .35 || now-t.Tried < .5 || (mode == Mode.Head && now-t.ControllerAt < 1.4)) continue;
        // Do not chase an old moving contact with minutes of extrapolation.
        // Stationary grids get occasional checks at their measured location.
        bool archived = age >= keep;
        if (archived && (t.Velocity.LengthSquared() > .25 || now-t.Tried < 15)) continue;
        var target = archived ? t.Position : t.Position + t.Velocity * age;
        double length = Vector3D.Distance(target,origin);
        if (length < 1 || length > distance || !eye.CanScan(target)) continue;
        if (best == null || t.Tried < best.Tried || (t.Tried == best.Tried && t.Relation > best.Relation))
        { best = t; point = target; }
    }
    return best;
}
// Parallel cameras share successive offsets instead of retracing each other's spiral.
void Spiral(int dir, double limit, out float pitch, out float yaw)
{
    pitch = yaw = 0;
    if (straight || limit <= 0) return;
    int step = steps[dir];
    int pass = passes[dir];
    steps[dir] = (step + 1) % 272;
    if (steps[dir] == 0) passes[dir]++;
    if (step % 17 == 0) return;
    int k = step - step / 17;
    double angle = k * 2.39996323 + pass * 1.48325885;
    double fraction = wide ? ((k*73)%257)/257.0 : Math.Sqrt(k/256.0);
    double r = Math.Min(Sector(),limit)*fraction;
    pitch = (float)(Math.Sin(angle)*r);
    yaw = (float)(Math.Cos(angle)*r);
}
Track Scan()
{
    online = 0; localRange = charge = 0; scanAxis = Vector3D.Zero; bearingInCone = false;
    Lens ready = null; Track follow = null;
    Vector3D point = Vector3D.Zero;
    bool inCone = false, changed = false;
    int tried = 0;
    for (int i = 0; i < lenses.Count; i++)
    {
        int at = (cameraIndex + i) % lenses.Count;
        var lens = lenses[at]; var c = lens.Block;
        if (!Scanner(c) || !c.IsWorking) continue;
        if (!c.EnableRaycast)
        {
            if (!Local(c)) continue;
            c.EnableRaycast = true;
            if (!Own(c) || !c.EnableRaycast) continue;
            lens.Changed = true; changed = true;
        }
        double reach = Reach(c);
        if (!Finite(reach) || reach < 1) continue;
        online++; localRange = Math.Max(localRange, reach);
        if (!bearingInCone && CoversBearing(c)) bearingInCone = true;
        double available = c.AvailableScanRange;
        double fraction = Math.Min(1, available / reach);
        if (fraction > charge || online == 1) { charge = fraction; scanAxis = c.WorldMatrix.Forward; }
        if (ready != null) continue;
        int dir = (int)c.Orientation.Forward;
        // A short reacquisition can be made before the 10 km charge is full.
        if (!straight && !(pinned && firstPin) && !searchDue[dir] && tracks.Count > 0 && available > 1 && (tried & (1 << dir)) == 0
            && Runtime.CurrentInstructionCount < Runtime.MaxInstructionCount * .40)
        {
            follow = Follow(c, Math.Min(reach,available), out point);
            if (available >= reach) tried |= 1 << dir;
            if (follow != null) { ready = lens; continue; }
        }
        if (!c.CanScan(reach)) continue;
        if (pinned)
        {
            Vector3D v = anchor-c.GetPosition();
            if (v.LengthSquared() < 1 || !c.CanScan(c.GetPosition()+Vector3D.Normalize(v)*(reach-.01))) continue;
        }
        inCone = true; ready = lens;
    }
    if (changed) RecordBlocks();
    if (bearingInCone) scanAxis = bearing;
    outside = pinned && online > 0 && !inCone && ready == null && charge >= .999999;
    if (ready == null) return null;
    cameraIndex = (lenses.IndexOf(ready) + 1) % lenses.Count;
    var eye = ready.Block;
    if (!Scanner(eye) || !eye.IsWorking) return null;
    int face = (int)eye.Orientation.Forward;
    double distance = Reach(eye);
    scanAxis = eye.WorldMatrix.Forward;
    if (follow != null)
    {
        if (!Local(eye) || !eye.CanScan(point) || !Own(eye)) return null;
        follow.Tried = now; searchDue[face] = true; shots++;
        return AfterRay(eye,eye.Raycast(point));
    }
    // The local camera keeps its own search when the controller turns out of view.
    bool guide = CoversBearing(eye) && eye.CanScan(eye.GetPosition()+bearing*(distance-.01));
    if (guide) scanAxis = bearing;
    double threshold = guide ? .05 : Math.Max(.5,Sector());
    if (!pinned && Vector3D.Dot(lastAxes[face],scanAxis) < Math.Cos(threshold*Math.PI/180))
    { steps[face] = 0; lastAxes[face] = scanAxis; }
    float pitch,yaw;
    Spiral(face,eye.RaycastConeLimit,out pitch,out yaw);
    searchDue[face] = false;
    if (pinned || guide)
    {
        var origin = eye.GetPosition();
        var axis = guide ? bearing : Vector3D.Normalize(anchor-origin);
        var right = Vector3D.Normalize(Vector3D.Cross(axis,eye.WorldMatrix.Up));
        var up = Vector3D.Cross(right,axis);
        var ray = axis + (right*yaw + up*pitch)*(Math.PI/180);
        point = origin + Vector3D.Normalize(ray)*(distance-.01);
        scanAxis = axis;
        if (!eye.CanScan(point)) point = origin + axis*(distance-.01);
        if (!Local(eye) || !eye.CanScan(point) || !Own(eye)) return null;
        shots++; firstPin = false; return AfterRay(eye,eye.Raycast(point));
    }
    if (!Local(eye) || !eye.CanScan(distance) || !Own(eye)) return null;
    shots++;
    return AfterRay(eye,eye.Raycast(distance,pitch,yaw));
}

// Detection telemetry only. No incoming command can activate a PB or move a block.
// The sender must be on the same mechanical construct. Connectors are insufficient.
IMyBroadcastListener listener;
long peer, lastStamp, serial, lastSerial, acknowledged;
readonly long[] sentAt = new long[16];
double peerAt = -100, ackAt = -100, remoteRange, remoteCharge;
int remoteMode;
Vector3D remoteAxis;
bool Allowed(long sender)
{
    return sender > 0 && sender != Me.EntityId && (peerFilter == 0 || peerFilter == sender) &&
        IGC.IsEndpointReachable(sender, TransmissionDistance.CurrentConstruct);
}
bool Fresh(long stamp, long clock)
{
    return stamp > 0 && stamp <= clock && clock - stamp <= 25000000L;
}
MyTuple<long,int,int,Vector3D,Vector3D> Sample(Track t)
{
    return new MyTuple<long,int,int,Vector3D,Vector3D>(t == null ? 0 : t.Id, t == null ? 0 : t.Relation,
        t == null ? 0 : (int)t.Kind, t == null ? Vector3D.Zero : t.Position, t == null ? Vector3D.Zero : t.Velocity);
}
void SendPulse(Track t)
{
    long stamp = DateTime.UtcNow.Ticks;
    serial++; sentAt[serial % 16] = stamp;
    var state = new MyTuple<double,double,Vector3D,int>(localRange,charge,scanAxis,outside ? 4 : pinned ? 3 : straight ? 2 : wide ? 1 : 0);
    var packet = new MyTuple<string,long,long,long,MyTuple<double,double,Vector3D,int>,MyTuple<long,int,int,Vector3D,Vector3D>>(
        channel,Me.EntityId,serial,stamp,state,Sample(t));
    IGC.SendBroadcastMessage(Signal, packet, TransmissionDistance.CurrentConstruct);
    nextPulse = now + 1;
}
void Receive()
{
    if (peer != 0 && (now - peerAt > LinkTimeout || !Allowed(peer))) { remoteRange = 0; peer = 0; }
    for (int i = 0; i < 6 && listener.HasPendingMessage; i++)
    {
        var m = listener.AcceptMessage();
        if (m.Tag != Signal || (peer != 0 && m.Source != peer) || !Allowed(m.Source) ||
            !(m.Data is MyTuple<string,long,long,long,MyTuple<double,double,Vector3D,int>,MyTuple<long,int,int,Vector3D,Vector3D>>)) continue;
        var p = (MyTuple<string,long,long,long,MyTuple<double,double,Vector3D,int>,MyTuple<long,int,int,Vector3D,Vector3D>>)m.Data;
        long clock = DateTime.UtcNow.Ticks;
        var state = p.Item5;
        if (p.Item1 != channel || p.Item2 != m.Source || p.Item3 <= 0 || !Fresh(p.Item4, clock) ||
            p.Item4 < started || p.Item4 <= lastStamp || (peer == m.Source && p.Item3 <= lastSerial && p.Item3 != 1) ||
            !Finite(state.Item1) || state.Item1 < 0 || state.Item1 > 20000 ||
            !Finite(state.Item2) || state.Item2 < 0 || state.Item2 > 1 ||
            !Finite(state.Item3.LengthSquared()) || state.Item3.LengthSquared() > 1.01) continue;
        peer = m.Source; peerAt = now; lastStamp = p.Item4; lastSerial = p.Item3;
        remoteRange = state.Item1; remoteCharge = state.Item2; remoteAxis = state.Item3; remoteMode = state.Item4;
        var d = p.Item6;
        if (d.Item1 != 0 && d.Item2 >= 1 && d.Item2 <= 3 && remoteRange > 0 &&
            Vector3D.DistanceSquared(d.Item4,Me.GetPosition()) < (remoteRange+2000)*(remoteRange+2000))
            Remember(d.Item1,d.Item4,d.Item5,d.Item2,(MyDetectedEntityType)d.Item3,false,(clock-p.Item4)/10000000.0);
        // Share a measured CTC position, never a command. The head decides locally if a ray is possible.
        Track best = null;
        foreach (var t in tracks) if (t.Locked && (best == null || t.Relation > best.Relation)) best = t;
        if (Allowed(peer)) IGC.SendUnicastMessage(peer, Reply,
            new MyTuple<string,long,long,long,long,MyTuple<long,int,int,Vector3D,Vector3D>>(
                channel,Me.EntityId,lastSerial,lastStamp,clock,Sample(best)));
    }
}
void ReadAck()
{
    var u = IGC.UnicastListener;
    for (int i = 0; i < 6 && u.HasPendingMessage; i++)
    {
        var m = u.AcceptMessage();
        if (m.Tag != Reply || !Allowed(m.Source) ||
            !(m.Data is MyTuple<string,long,long,long,long,MyTuple<long,int,int,Vector3D,Vector3D>>)) continue;
        var a = (MyTuple<string,long,long,long,long,MyTuple<long,int,int,Vector3D,Vector3D>>)m.Data;
        long stamp = DateTime.UtcNow.Ticks;
        if (a.Item1 != channel || a.Item2 != m.Source || a.Item3 <= acknowledged || a.Item3 > serial ||
            sentAt[a.Item3 % 16] != a.Item4 || !Fresh(a.Item4,stamp) || !Fresh(a.Item5,stamp)) continue;
        ackAt = now; acknowledged = a.Item3;
        var d = a.Item6;
        if (d.Item1 == 0 || d.Item2 < 1 || d.Item2 > 3 || Vector3D.DistanceSquared(d.Item4,Me.GetPosition()) > 400000000) continue;
        var t = Remember(d.Item1,d.Item4,d.Item5,d.Item2,(MyDetectedEntityType)d.Item3,false,(stamp-a.Item5)/10000000.0);
        if (t != null) t.ControllerAt = now;
    }
}

string Metres(double n) { return n < 1000 ? n.ToString("0") + " m" : (n / 1000).ToString("0.##") + " km"; }
string Kind(Track t)
{
    if (t.Kind == MyDetectedEntityType.SmallGrid) return "MALY GRID";
    if (t.Kind == MyDetectedEntityType.LargeGrid) return "DUZY GRID";
    if (t.Kind == MyDetectedEntityType.Missile) return "RAKIETA";
    if (t.Kind == MyDetectedEntityType.Meteor) return "METEOR";
    return "POSTAC";
}
// Read only the binding on our own controller. A non-local reference is
// used solely to decide that this PB must not operate that camera.
void CameraHint()
{
    bool other = false, local = false, closed = false;
    int count = 0;
    foreach (var t in turrets)
    {
        if (count++ >= MaxControllers) break;
        if (!Own(t)) continue;
        var camera = t.Camera;
        if (camera == null) continue;
        if (camera.Closed) { closed = true; continue; }
        if (Own(camera)) local = true;
        else other = true;
    }
    headElsewhere = other;
    if (other) report.Append("\nKAM CTC: INNY GRID\nPB tam: skaner");
    if (local) report.Append("\nKAM CTC: LOKALNA\nScaner + refresh");
    if (!local && !other) report.Append(closed ? "\nKAM CTC: usunieta" : "\nBrak kamery CTC");
}
void Status()
{
    report.Clear();
    report.Append("CTC 1.2.0 | ").Append(mode == Mode.Radar ? "RADAR" : "SKANER");
    if (mode == Mode.Radar)
    {
        int ok = 0;
        foreach (var p in copies) if (PanelAt(p,0) && p.IsWorking) ok++;
        report.Append("\nLCD ");
        if (copies.Count > 0) report.Append(ok).Append("/").Append(copies.Count).Append(" ");
        if (tiled) report.Append(autoWall ? "3x3 AUTO" : "3x3");
        if (panelError != "") report.Append(panelError);
        report.Append("\nCTC ").Append(controllersOnline).Append("/").Append(turrets.Count).Append(" | cel ").Append(locks)
            .Append("\nZasieg CTC ").Append(lastController).Append(" m");
        if (peer != 0)
        {
            report.Append("\nIGC ").Append(peer).Append("\nSkan z glowicy ").Append(Metres(remoteRange));
            if (remoteRange <= 0) report.Append("\nSprawdz Scaner");
        }
        headElsewhere = false;
        if (peer == 0 && lenses.Count == 0)
        {
            report.Append("\nTylko CTC");
            CameraHint();
        }
        report.Append("\nMapa ").Append(mapRange > 0 ? Metres(mapRange) + "+" : "AUTO");
        report.Append("\nPrzod: ").Append(Own(seat) ? reference : "PB");
    }
    else report.Append(now - ackAt <= LinkTimeout ? "\nRADAR OK" : "\nCzekam na radar");
    if (lenses.Count > 0 || mode == Mode.Head)
    {
        report.Append("\nScaner ").Append(online).Append("/").Append(cameras.Count).Append(" | ").Append(ScanMode())
            .Append("\n").Append(Metres(localRange)).Append(" | ").Append((int)(charge*100)).Append("% | skany ").Append(shots);
        if (online > 0 && bearingValid && !bearingInCone) report.Append("\nOs CTC poza stozkiem\nSkan osi kamery");
        if (outside) report.Append("\nGPS poza stozkiem kamery");
        if (online > 0 && !straight) report.Append("\nSektor +/-").Append(Sector().ToString("0.##")).Append(" deg");
        if (online == 0) report.Append(lenses.Count == 0 ? "\nNazwij: Scaner\nRun refresh" : "\nSprawdz zasilanie\nlub limit kamery");
    }
    if (averageMs > 0) report.Append("\nCPU ~").Append(averageMs.ToString("0.000")).Append(" ms");
    report.Append("\nID ").Append(Me.EntityId);
    if (error != "") report.Append("\n").Append(error);
    Vector3D origin = Origin();
    foreach (var s in signals)
        report.Append("\n").Append(s.Source).Append(" ").Append(Vector3D.Distance(origin,s.Position).ToString("0")).Append(" m");
    if (receivers.Count > 0) report.Append("\nAI SYGNAL ").Append(receivers.Count).Append(" / odczyt do 6");
    foreach (var t in tracks)
    {
        report.Append("\n").Append(t.Locked ? "CTC " : Old(t) ? "SLAD " : t.FromGun ? "WIEZA " : "KAM ").Append(t.Relation == 3 ? "WROG " : t.Relation == 2 ? "NEUT " : "BEZ WL. ")
            .Append(Kind(t)).Append(" ").Append(Vector3D.Distance(origin,t.Position).ToString("0")).Append(" m  ")
            .Append(Elapsed(now-t.Seen)).Append("  #").Append(t.Id);
    }
    Echo(report.ToString());
}

// LCD. A single measured frame is shared by the nine tiles. No other LCD is claimed.
readonly Color dark = new Color(5,12,19), cyan = new Color(87,226,250), white = new Color(255,255,255),
    red = new Color(255,56,60), muted = new Color(154,182,196), gold = new Color(255,190,75);
readonly List<MySprite> scene = new List<MySprite>(340), rings = new List<MySprite>(150);
readonly StringBuilder measure = new StringBuilder();
readonly Vector2 center = new Vector2(256,234);
const float Radius = 221, Depth = .46f, Lift = .64f;
double zoom;
int tileNext = -1;
IMyTextPanel metric;
Vector3D Origin() { return Own(seat) && seat.IsFunctional ? seat.GetPosition() : Me.GetPosition(); }
MatrixD Basis() { return Own(seat) && seat.IsFunctional ? seat.WorldMatrix : Me.WorldMatrix; }
void Shape(string name, Vector2 at, float width, float height, Color col, float angle = 0)
{
    scene.Add(new MySprite(SpriteType.TEXTURE, name, at, new Vector2(width,height), col, null, TextAlignment.CENTER, angle));
}
void Line(Vector2 a, Vector2 b, Color col, float width)
{
    Vector2 d = b - a;
    if (d.LengthSquared() > .001f)
        Shape("SquareSimple", (a+b)*.5f, d.Length()+.35f, width, col, (float)Math.Atan2(d.Y,d.X));
}
void Label(string text, float x, float y, float width, float height, Color col)
{
    measure.Clear(); measure.Append(text);
    Vector2 size = metric.MeasureStringInPixels(measure,"Debug",1);
    if (size.X <= 0 || size.Y <= 0) return;
    float scale = Math.Min(width/size.X, height/size.Y);
    var s = MySprite.CreateText(text, "Debug", Color.Black, scale, TextAlignment.CENTER);
    Vector2 p = new Vector2(x, y - size.Y * scale / 2);
    s.Position = p + new Vector2(1.2f,1.4f); scene.Add(s);
    s.Position = p; s.Color = col; scene.Add(s);
}
void Geometry()
{
    if (rings.Count != 0) { scene.AddRange(rings); return; }
    var axis = new Color(58,78,87);
    Line(center - new Vector2(Radius,0),center + new Vector2(Radius,0),axis,1);
    Line(center - new Vector2(0,Radius*Depth),center + new Vector2(0,Radius*Depth),axis,1);
    for (int j = 0; j < 3; j++)
    {
        float r = Radius * (j == 0 ? .2f : j == 1 ? .5f : 1);
        int pieces = j == 0 ? 24 : j == 1 ? 36 : 52;
        Vector2 a = center + new Vector2(r,0);
        for (int i = 1; i <= pieces; i++)
        {
            double theta = 2 * Math.PI * i / pieces;
            var b = center + new Vector2((float)Math.Cos(theta)*r,(float)Math.Sin(theta)*r*Depth);
            Line(a,b,j == 2 ? new Color(223,141,46) : new Color(165,98,36), j == 2 ? 1.65f : 1.1f);
            a = b;
        }
    }
    for (int i = 0; i < 24; i++)
    {
        double theta = Math.PI * i / 12;
        var v = new Vector2((float)Math.Cos(theta),(float)Math.Sin(theta)*Depth);
        Line(center+v*Radius,center+v*(Radius+(i%6 == 0 ? 12 : 6)),gold,i%6 == 0 ? 2 : 1);
    }
    Shape("Triangle",new Vector2(256,118),12,8,cyan);
    rings.AddRange(scene);
}
Vector2 Project(Vector3D offset, MatrixD basis, double scale, out Vector2 foot)
{
    float k = (float)(Radius / scale);
    foot = center + new Vector2((float)Vector3D.Dot(offset,basis.Right)*k,
        -(float)Vector3D.Dot(offset,basis.Forward)*k*Depth);
    return foot - new Vector2(0,(float)Vector3D.Dot(offset,basis.Up)*k*Lift);
}
Color Ink(Track t) { return t.Relation == 3 ? red : white; }
bool Old(Track t) { return !t.Locked && now - t.Seen > Math.Min(3,keep*.5); }
void Blip(Track t, Vector3D offset, MatrixD basis, bool focus)
{
    Vector2 foot;
    var at = Project(offset,basis,zoom,out foot);
    Color color = Ink(t);
    bool old = Old(t);
    if (old) color = t.Relation == 3 ? new Color(215,60,62) : new Color(182,194,204);
    if ((foot-at).LengthSquared() > 5)
    {
        Line(foot,at,Color.Black,3.8f); Line(foot,at,color,1.6f);
        Shape("Circle",foot,7,4,color);
    }
    // Short direction arrow for the selected fresh contact. No extrapolated blip.
    if (focus && !old && t.Velocity.LengthSquared() >= 1)
    {
        var motion = new Vector2((float)Vector3D.Dot(t.Velocity,basis.Right),
            -(float)Vector3D.Dot(t.Velocity,basis.Forward)*Depth-(float)Vector3D.Dot(t.Velocity,basis.Up)*Lift);
        if (motion.LengthSquared() > .25f)
        {
            motion.Normalize();
            var side = new Vector2(-motion.Y,motion.X);
            var tip = at + motion*32;
            Line(at+motion*16,tip,Color.Black,4);
            Line(at+motion*16,tip,color,2);
            Line(tip,tip-motion*7+side*4,color,2);
            Line(tip,tip-motion*7-side*4,color,2);
        }
    }
    bool enemy = t.Relation == 3;
    float a = enemy ? .7853982f : 0;
    string symbol = enemy ? "SquareSimple" : "Circle";
    float size = enemy ? 11 : 12;
    Shape(symbol,at,size+3,size+3,Color.Black,a); Shape(symbol,at,size,size,color,a);
    if (old) Shape(symbol,at,size-4,size-4,Color.Black,a);
    if (focus && t.Locked) Shape("Triangle",at-new Vector2(0,15),9,6,cyan,(float)Math.PI);
    if (t.Locked || focus)
    {
        for (int j = -1; j <= 1; j += 2)
        {
            var edge = at + new Vector2(13*j,0);
            Line(edge-new Vector2(0,7),edge+new Vector2(0,7),Color.Black,4);
            Line(edge-new Vector2(0,7),edge+new Vector2(0,7),t.Locked ? color : cyan,2);
            if (t.Locked) for (int k = -1; k <= 1; k+=2)
                Line(edge+new Vector2(0,k*7),edge+new Vector2(-5*j,k*7),color,2);
        }
    }
}
readonly Color signalColor = new Color(154,246,93);
void SignalDot(MapSignal point, Vector3D origin, MatrixD basis)
{
    Vector2 foot;
    var at = Project(point.Position-origin,basis,zoom,out foot);
    Line(foot,at,Color.Black,3.8f); Line(foot,at,signalColor,1.4f);
    Shape("Circle",foot,5,3,signalColor);
    Shape("SquareSimple",at,18,18,Color.Black);
    Shape("SquareSimple",at,15,15,signalColor);
    Shape("SquareSimple",at,10,10,dark);
    if (point.Source != "~ CTC") Shape("Circle",at,4,4,signalColor);
}
void RangeMark(float f)
{
    float y = center.Y + Radius*Depth*f;
    Label(Metres(zoom*f),256,y+(f == 1 ? 24 : 10),79,15,gold);
}
void Compose()
{
    scene.Clear(); Geometry();
    var origin = Origin(); var axes = Basis();
    Track focus = null;
    int score = -1, enemies = 0, neutrals = 0, past = 0;
    double far = 0, nearest = 0, closest = double.MaxValue;
    MapSignal marker = null;
    foreach (var m in signals)
    {
        double d = Vector3D.Distance(m.Position,origin);
        far = Math.Max(far,d);
        if (d < closest) { closest = d; marker = m; }
    }
    foreach (var t in tracks)
    {
        if (Old(t)) past++;
        else if (t.Relation == 3) enemies++; else neutrals++;
        double d = Vector3D.Distance(t.Position,origin);
        far = Math.Max(far,d);
        int priority = (t.Locked ? 8 : 0) + (Old(t) ? 0 : 4) + (t.Relation == 3 ? 2 : 0);
        if (priority > score || (priority == score && (Old(t) ? t.Seen > focus.Seen : d < nearest)))
        { score = priority; focus = t; nearest = d; }
    }
    double scanRange = Math.Max(localRange,remoteRange);
    double want = far > 0 ? far*1.07 : Math.Max(250,Math.Max(lastController,scanRange));
    if (far <= 10000 && far > 0) want = Math.Min(want,10000);
    // Preserve all distant tracks. Map extent never turns into invented sensor range.
    if (mapRange > 0 && far <= mapRange) zoom = mapRange;
    else if (zoom < want || zoom > want*2.35 || far == 0 || (zoom > 10000 && want <= 10000))
    {
        zoom = 250;
        while (zoom < want && zoom < 1000000) zoom = zoom == 2000 ? 3000 : zoom == 3000 ? 5000 : zoom * 2;
        zoom = Math.Max(zoom,want);
    }
    bool remote = remoteRange > 0 && remoteRange >= localRange;
    if (scanRange > 0)
    {
        Vector3D axis = remote ? remoteAxis : scanAxis;
        var v = new Vector2((float)Vector3D.Dot(axis,axes.Right),-(float)Vector3D.Dot(axis,axes.Forward));
        if (v.LengthSquared() > .001f)
        {
            v.Normalize(); v.Y *= Depth;
            Line(center+v*(Radius-24),center+v*(Radius+5),Color.Black,5);
            Line(center+v*(Radius-24),center+v*(Radius+5),cyan,2.4f);
        }
    }
    RangeMark(.2f); RangeMark(.5f); RangeMark(1);
    Shape("Triangle",center,22,18,Color.Black);
    Shape("Triangle",center,17,14,cyan);
    foreach (var m in signals) SignalDot(m,origin,axes);
    for (int layer = 0; layer < 5; layer++)
        foreach (var t in tracks)
        {
            int rank = t == focus ? 4 : t.Locked ? 3 : Old(t) ? 0 : t.Relation == 3 ? 2 : 1;
            if (rank == layer) Blip(t,t.Position-origin,axes,t == focus);
        }
    // Static text stays inside individual tiles even on a 3x3 wall.
    Shape("Circle",new Vector2(26,27),16,16,cyan);
    Shape("Circle",new Vector2(26,27),11,11,dark);
    Shape("Circle",new Vector2(26,27),5,5,cyan);
    Label("RADAR 3D",97,27,118,26,cyan);
    Label("CTC " + controllersOnline + "  CEL " + locks,256,27,150,24,controllersOnline > 0 ? white : gold);
    Label(scanRange > 0 ? "SKAN  " + Metres(scanRange) : "BRAK KAM.",425,27,148,23,scanRange > 0 ? cyan : gold);
    Line(new Vector2(16,49),new Vector2(496,49),new Color(44,94,105),1.4f);
    Line(new Vector2(16,415),new Vector2(496,415),new Color(44,94,105),1.4f);
    string pattern = remote ? (remoteMode == 4 ? "POZA GPS" : remoteMode == 3 ? "GPS" : remoteMode == 2 ? "PROSTO" : remoteMode == 1 ? "SZEROKO" : "AUTO") : outside ? "POZA GPS" : ScanMode();
    if (scanRange > 0)
    {
        float fill = 140*(float)(remote ? remoteCharge : charge);
        if (fill > 0) Shape("SquareSimple",new Vector2(355+fill*.5f,49),fill,3,cyan);
    }
    if (scanRange <= 0 && controllersOnline > 0 && past == 0 &&
        !(marker != null && focus != null && focus.Velocity.LengthSquared() >= 1))
        Label("CTC " + Metres(lastController),84,71,143,20,gold);
    if (marker == null && scanRange <= 0 && headElsewhere) Label("INNY GRID",425,71,148,20,gold);
    if (marker == null && !remote && scanRange > 0 && bearingValid)
        Label(bearingInCone ? "OS CTC" : "POZA CTC",425,71,148,20,bearingInCone ? cyan : gold);
    if (past > 0) Label("SLADY  " + past,84,71,143,20,gold);
    if (focus != null && !Old(focus) && focus.Velocity.LengthSquared() >= 1)
    {
        float speedX = marker != null ? 84 : 256;
        if (marker == null || past == 0) Label(focus.Velocity.Length().ToString("0.0") + " m/s",speedX,71,143,20,Ink(focus));
    }
    if (marker != null)
    {
        Label("SYGNAL  " + signals.Count,425,71,148,20,signalColor);
        if (focus != null) Label(marker.Source + "  " + Metres(closest),256,71,150,20,signalColor);
    }
    if (focus == null && marker != null)
    {
        double h = Vector3D.Dot(marker.Position-origin,axes.Up);
        Label(marker.Source,85,437,151,23,signalColor);
        Label((marker.Source == "~ CTC" ? "~" : "")+closest.ToString("0")+" m",256,437,151,27,signalColor);
        Label(marker.Source == "~ CTC" ? Elapsed(now-marker.SetAt) : (h>=0 ? "+" : "")+h.ToString("0")+" m",426,437,150,22,signalColor);
    }
    else if (focus == null)
    {
        Label("BRAK CELU",256,437,148,23,muted);
        if (scanRange > 0 && pattern != "OS CTC") Label(pattern,426,437,148,20,cyan);
        if (scanRange <= 0 && headElsewhere) Label("PB skaner",426,437,148,20,gold);
    }
    else
    {
        Color color = Ink(focus);
        double h = Vector3D.Dot(focus.Position-origin,axes.Up);
        bool old = Old(focus);
        string source = focus.Locked ? "CTC" : focus.FromGun ? "WIEZA" : (now - focus.Seen).ToString("0.0") + " s";
        Label(old ? (focus.Relation == 3 ? "SLAD WROG" : "SLAD NEUTR.") : Kind(focus),85,437,150,22,color);
        Label(nearest.ToString("0") + " m",256,437,151,27,color);
        Label(old ? Elapsed(now-focus.Seen) + " TEMU" : (h >= 0 ? "+" : "") + h.ToString("0") + " m  " + source,
            426,437,150,21,old ? gold : color);
    }
    Shape("SquareSimple",new Vector2(28,480),12,12,red,.7853982f);
    Label("WROG  " + enemies,97,480,118,24,red);
    Label("SKALA " + Metres(zoom),256,480,150,26,gold);
    Shape("Circle",new Vector2(363,480),13,13,white);
    Label("NEUTR.  " + neutrals,434,480,119,24,white);
}
bool Usable(IMyTextPanel p, int tile)
{
    return PanelAt(p,tile) && p.IsWorking && p.SurfaceSize.X > 0 && p.SurfaceSize.Y > 0 && Local(p);
}
bool Setup(IMyTextPanel p, int tile)
{
    if (!Usable(p,tile)) return false;
    if (p.ContentType != ContentType.SCRIPT && Own(p)) p.ContentType = ContentType.SCRIPT;
    if (p.Script != "" && Own(p)) p.Script = "";
    Color bg = tile > 0 || (p.BlockDefinition.SubtypeId ?? "").Contains("TransparentLCD") ? new Color(0,0,0,0) : dark;
    if (p.ScriptBackgroundColor != bg && Own(p)) p.ScriptBackgroundColor = bg;
    return Own(p);
}
void Paint(IMyTextPanel p, int tile)
{
    if (!Setup(p,tile)) return;
    var texture = p.TextureSize;
    float side = Math.Min(p.SurfaceSize.X,p.SurfaceSize.Y);
    float k = side / 512 * (tile == 0 ? 1 : 3);
    var offset = (texture-new Vector2(side))*.5f;
    if (tile != 0) offset -= new Vector2((tile-1)%3,(tile-1)/3)*side;
    if (!Local(p)) return;
    using (var frame = p.DrawFrame())
    {
        foreach (var item in scene)
        {
            var s = item;
            Vector2 at = offset + s.Position.Value*k;
            if (tile != 0)
            {
                float pad = s.Type == SpriteType.TEXT ? 82*k : s.Size.Value.Length()*k*.5f;
                if (at.X+pad < 0 || at.Y+pad < 0 || at.X-pad > texture.X || at.Y-pad > texture.Y) continue;
            }
            s.Position = at;
            if (s.Type == SpriteType.TEXT) s.RotationOrScale *= k;
            else s.Size = s.Size.Value*k;
            frame.Add(s);
        }
    }
}
// One complete panel or one wall tile per update. Skip detached/retagged panels.
void DisplayStep()
{
    if (tileNext < 0)
    {
        if (now < nextFrame) return;
        nextFrame = now + (averageMs > .22 ? 2 : tracks.Count > 0 ? .50 : 1.0);
        metric = null;
        foreach (var p in copies) if (Usable(p,0)) { metric = p; break; }
        if (tiled)
        {
            if (panelError.StartsWith("Kafel ",StringComparison.Ordinal)) panelError = "";
            for (int i=0; i<9; i++)
            {
                if (Usable(wall[i],i+1)) { if (metric == null) metric = wall[i]; }
                else panelError = "Kafel " + (i+1) + " niedostepny";
            }
        }
        if (metric == null) return;
        Compose();
        tileNext = 0;
        if (copies.Count == 0 || Runtime.CurrentInstructionCount >= Runtime.MaxInstructionCount*.74) return;
    }
    int index = tileNext++;
    if (index < copies.Count) Paint(copies[index],0);
    else if (tiled) Paint(wall[index-copies.Count],index-copies.Count+1);
    if (tileNext >= copies.Count + (tiled ? 9 : 0)) tileNext = -1;
}
void StopPanel(IMyTextPanel p, int tile, bool blankOnly = false)
{
    if (!Setup(p,tile) || !Local(p)) return;
    using (var frame = p.DrawFrame())
    {
        if (blankOnly || (tile != 0 && tile != 5)) return;
        var s = MySprite.CreateText("RADAR STOP","Debug",gold,Math.Min(p.SurfaceSize.X,p.SurfaceSize.Y)/430f,TextAlignment.CENTER);
        s.Position = p.TextureSize*.5f - new Vector2(0,16*s.RotationOrScale);
        frame.Add(s);
    }
}
void Blank()
{
    foreach (var p in copies) StopPanel(p,0);
    if (tiled) for (int i = 0; i < 9; i++) StopPanel(wall[i],i+1);
}
