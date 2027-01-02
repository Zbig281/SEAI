// SEAI ESKADRA: DRON_2. CALOSC DO OSOBNEGO PB. Instrukcja: ESKADRA_INSTRUKCJA.md
static readonly bool Commander = false; const int DefaultSlot = 2;
// SEAI ESKADRA 0.3.7 - automatic pairing / connector-frame docking.
// DOWODCA: skan [metry] (default 20 km), atak, patrol/wylot (drony), dock (drony), mas, mas wylot, stop, refresh.
// DRON: stop, dock, patrol/wylot; task orders normally arrive from the commander.
// Same Channel + same owner; roles DRON 1 / DRON 2 pair automatically. paruj = forget pairing.
// Compile/restart NEVER resumes flight or attacks.
// Ordinary PB AI selects its own enemy; the camera point is a rally/attack area.

const double MaxRange = 10000, CruiseSpeed = 80, FormSpeed = 40;
const double CameraScanRange = 20000; // requested scan; camera charge/server cap still apply
const double RadioTimeout = 3, TargetTimeout = 20, DockStand = 30;
const double DockTunnelSpeed = 6, DockContactSpeed = 1; // m/s; braking still depends on mass/thrust/distance
const double LowBattery = .20, LowHydrogen = .15;
const string Version = "0.3.7";
readonly System.Globalization.CultureInfo Inv = System.Globalization.CultureInfo.InvariantCulture;
readonly List<IMyTerminalBlock> blocks = new List<IMyTerminalBlock>();
readonly List<IMyThrust> thrusters = new List<IMyThrust>();
readonly List<IMyGyro> gyros = new List<IMyGyro>();
readonly List<IMyBatteryBlock> batteries = new List<IMyBatteryBlock>();
readonly List<IMyGasTank> tanks = new List<IMyGasTank>();
readonly List<IMyCameraBlock> cameras = new List<IMyCameraBlock>();
readonly List<IMySensorBlock> sensors = new List<IMySensorBlock>();
readonly List<IMyFunctionalBlock> ais = new List<IMyFunctionalBlock>();
readonly List<IMyUserControllableGun> guns = new List<IMyUserControllableGun>();
readonly List<IMyRadioAntenna> antennas = new List<IMyRadioAntenna>();
readonly List<IMyTerminalBlock> inventories = new List<IMyTerminalBlock>();
readonly List<string> screenViews = new List<string>();
readonly Dictionary<string,double> ammo = new Dictionary<string,double>();
readonly List<string> ammoKeys = new List<string>();
readonly List<MyInventoryItem> inventoryItems = new List<MyInventoryItem>();
readonly List<IMyTextSurface> screens = new List<IMyTextSurface>();
readonly List<IMyTerminalBlock> screenOwners = new List<IMyTerminalBlock>();
readonly List<MyDetectedEntityInfo> detections = new List<MyDetectedEntityInfo>();
readonly Peer[] peers = { new Peer(), new Peer() };
readonly IMyShipConnector[] ports = new IMyShipConnector[2];
IMyRemoteControl rc;
IMyShipConnector connector;
IMyFlightMovementBlock flight;
IMyOffensiveCombatBlock offensive;
IMyBroadcastListener hello;
readonly MyIni cfg = new MyIni();
string channel = "SEAI.Squad", dockChannel = "PaoloDock", status = "STOP / KONFIGURACJA";
long commanderId, epoch, sequence, hostEpoch, hostSequence = -1;
long frameSerial, hostSerial = -1, frameOrder = -1, portSerial = -1, stateSerial;
long appliedOrder = -1;
long addressedOrder = -1;
string loadedConfig = "";
double nextDiscovery;
int slot;
bool autoPair = true;
double nextPair;
long pairRequest;
readonly Dictionary<long, PairCandidate> pairCandidates = new Dictionary<long, PairCandidate>();
class PairCandidate
{
    public long Epoch, Grid, Partner;
    public int Role;
    public double Seen, Since;
}
readonly List<Vector3D> dockRoute = new List<Vector3D>();
int dockRouteIndex;
long dockRoutePort;
MatrixD dockTransitAttitude;
Vector3D dockUpLocal;
double now, nextHello, nextRadio, nextScan, nextHud, nextAsk, nextRoute;
double hostHeard = -999, targetHeard = -999, portHeard = -999, modeSince;
MatrixD hostPose;
Vector3D hostVelocity, targetPosition, targetVelocity;
long targetId;
string targetName = "--", requested = "stop";
enum Mode { Stop, Docked, Launch, Follow, AttackTransit, Combat, Return, Align, Final, Mas, Hold }
Mode mode = Mode.Stop;
PortOffer offer = new PortOffer();
bool controls, weaponsOn, needFreshOrder = true, serviceReturn;
Vector3D lastRoute, launchForward, launchUp;
bool nativeNavigation, nativeArrived;
long approachTarget;
Vector3D attackApproach;
double aiSeenAt=-999, aiCandidateAt=-1;
long aiCandidate;
Vector3D lastProgress;
bool progressArmed;
double progressSample = -1;
double progressAt, commandSpeed, routeDistance, battery, hydrogen = -1, stored, capacity;
string problem = "", radioInfo = "BRAK";
int screenMain=0, screenAmmo=1, screenEnergy=2, hudFrame;
bool autoScan=true, scanNeutral=true, extendedRadio, radioLimited;
double radioStable=-1, antennaRange, wantedRange, nextInventory, powerIn, powerOut, h2Litres;
string cameraStatus="GOTOWA / skan", targetSource="KAMERA", observedName="--";
long observedId, contactSerial;
Vector3D observedPosition, observedVelocity;
double observedAt=-999;
readonly StringBuilder textBuffer = new StringBuilder();

class Peer
{
    public long Id, Epoch, Serial = -1, Connector;
    public double Heard = -999, Battery, Hydrogen = -1;
    public string State = "BRAK", Ack = "--";
    public Vector3D Position;
    public bool Docked;
    public long ContactSerial=-1, Observed, AiEnemy;
    public double ObservedAt=-999, ContactAt=-999, Radius;
}
class PortOffer
{
    public MatrixD Pose;
    public Vector3D Velocity, Angular, Center, Corridor;
    public double Radius;
    public long Host, Id, Occupant, Grid;
    public bool Granted, Free;
    public double BoundsAt = -999;
    public long BoundsSerial = -1;
}

public Program()
{
    Runtime.UpdateFrequency = UpdateFrequency.Update10;
    slot = DefaultSlot;
    ReadConfig();
    LoadState();
    Refresh();
    // Explicit, local-only handover from a previous instance. No automatic takeoff.
    StopSystems();
    Save();
    if (Connected()) { Service(); mode = Mode.Docked; }
    status = problem.Length > 0 ? problem : "STOP / GOTOWY";
}
void LoadState()
{
    var st = new MyIni(); st.TryParse(Storage ?? "");
    long old = st.Get("State", "Epoch").ToInt64(0);
    epoch = Math.Max(DateTime.UtcNow.Ticks, old + 1);
    if (st.Get("State", "Grid").ToInt64(0) != Me.CubeGrid.EntityId) return;
    if (autoPair && st.Get("Pair", "PB").ToInt64(0) == Me.EntityId &&
        st.Get("Pair", "Channel").ToString("") == channel && st.Get("Pair", "Role").ToInt32(-1) == (Commander?0:slot))
    {
        commanderId=st.Get("Pair","Leader").ToInt64(0);
        peers[0].Id=st.Get("Pair","D1").ToInt64(0); peers[1].Id=st.Get("Pair","D2").ToInt64(0);
    }
    var keys = new List<MyIniKey>(); st.GetKeys("Seats", keys);
    foreach (var k in keys)
    {
        long id; if (!long.TryParse(k.Name, out id)) continue;
        int f = st.Get(k).ToInt32(0);
        seatStates[id] = new MyTuple<bool,bool>((f & 1)!=0, (f & 2)!=0);
        if ((f & 4)!=0) gyroSeats[id]=(f & 8)!=0;
    }
}
public void Save()
{
    var st = new MyIni(); st.Set("State","Epoch",epoch); st.Set("State","Grid",Me.CubeGrid.EntityId);
    st.Set("Pair","PB",Me.EntityId); st.Set("Pair","Channel",channel); st.Set("Pair","Role",Commander?0:slot);
    st.Set("Pair","Leader",commanderId); st.Set("Pair","D1",peers[0].Id); st.Set("Pair","D2",peers[1].Id);
    foreach (var p in seatStates)
    {
        bool g; int f=(p.Value.Item1?1:0)+(p.Value.Item2?2:0);
        if(gyroSeats.TryGetValue(p.Key,out g)) f+=4+(g?8:0);
        st.Set("Seats",p.Key.ToString(Inv),f);
    }
    Storage=st.ToString();
}
public void Main(string argument, UpdateType source)
{
    double dt = Math.Max(0, Runtime.TimeSinceLastRun.TotalSeconds);
    now += dt;
    try
    {
        if (dt > 2 && mode != Mode.Stop && mode != Mode.Docked)
        { StopSystems(); mode = Mode.Hold; needFreshOrder = true; status = "PRZERWA SYMULACJI / NOWY ROZKAZ"; }
        SetupTick();
        Listen();
        PairTick();
        if (!string.IsNullOrWhiteSpace(argument)) Command(argument.Trim().ToLowerInvariant());
        Measure();
        AntennaTick(); // Raise range BEFORE handling a missing command link.
        if (now >= nextInventory) { nextInventory=now+2; MeasureAmmo(); }
        if (Commander) CommanderTick(); else DroneTick();
        if (!Commander && targetId!=0 && now-targetHeard<TargetTimeout && now-hostHeard<RadioTimeout && now>=nextScan)
        { nextScan=now+1; Scan(CameraScanRange,true); }
        if (now >= nextRadio) { nextRadio = now + .5; RadioTick(); }
        if (now >= nextHud) { nextHud = now + 1; Draw(); }
        Echo("SEAI ESKADRA " + Version + " / " + (Commander ? "DOWODCA" : "DRON " + slot));
        Echo("PB ID: " + Me.EntityId + "\n" + status + "\n" + problem);
        Echo("Radio: " + channel + " / " + radioInfo);
        Echo("Grid PB: " + Me.CubeGrid.EntityId + " / RC: " + (Live(rc) ? rc.CustomName : "BRAK"));
        if (Commander)
            for (int i=0;i<2;i++) Echo("D"+(i+1)+" / "+peerOrders[i]+" #"+sequence+" / "+(now-peers[i].Heard<RadioTimeout?peers[i].Ack+"\n"+peers[i].State:"BRAK MELDUNKU")+"\nPort: "+(Live(ports[i])?ports[i].CustomName:"BRAK"));
        else Echo("Lider PB: "+commanderId+" / "+(hostHeard<0?"NIE ODEBRANO POZYCJI":(now-hostHeard).ToString("0.0")+" s temu"));
        Echo("Antena: " + antennaRange.ToString("0") + " / " + wantedRange.ToString("0") + " m" + (radioLimited?" LIMIT / BRAK ANTENY":""));
        if(antennas.Count==0) Echo("BRAK ANTENY NA GRIDZIE TEGO PB / sprawdz miejsce PB i wlasciciela blokow");
        Echo("Kamery: " + cameras.Count + " / " + cameraStatus + "\nLCD: " + screens.Count);
        Echo("Komendy: " + (Commander ? "skan / atak / patrol / wylot / dock / mas / mas wylot / stop" : "stop / dock / patrol / wylot"));
        Echo("Runtime " + Runtime.LastRunTimeMs.ToString("0.000") + " ms");
    }
    catch (Exception e)
    { StopSystems(); mode = Mode.Hold; needFreshOrder = true; status = "BLAD / STOP: " + e.Message; Echo(status); }
}

bool Own(IMyTerminalBlock b)
{ return b != null && !b.Closed && b.CubeGrid == Me.CubeGrid && b.HasPlayerAccess(Me.OwnerId); }
bool Live(IMyTerminalBlock b) { return Own(b) && b.IsFunctional; }
bool Connected() { return Own(connector) && connector.Status == MyShipConnectorStatus.Connected; }
void ReadConfig()
{
    if (string.IsNullOrWhiteSpace(Me.CustomData))
    {
        cfg.Set("Eskadra", "Channel", channel);
        cfg.Set("Eskadra", "AutoPair", true);
        cfg.Set("Eskadra", "Slot", slot);
        cfg.Set("Eskadra", "DockChannel", dockChannel);
        Me.CustomData = cfg.ToString();
    }
    MyIniParseResult error;
    if (!cfg.TryParse(Me.CustomData, out error)) throw new Exception("Custom Data: " + error);
    channel = cfg.Get("Eskadra", "Channel").ToString(channel).Trim();
    dockChannel = cfg.Get("Eskadra", "DockChannel").ToString(dockChannel).Trim();
    autoPair=cfg.Get("Eskadra","AutoPair").ToBoolean(true);
    if (!autoPair)
    {
        commanderId = cfg.Get("Eskadra", "CommanderId").ToInt64(0);
        peers[0].Id = cfg.Get("Eskadra", "Drone1Id").ToInt64(0);
        peers[1].Id = cfg.Get("Eskadra", "Drone2Id").ToInt64(0);
    }
    slot = cfg.Get("Eskadra", "Slot").ToInt32(DefaultSlot);
    bool configAdded=false;
    if(autoPair)
    {
        cfg.Set("Eskadra","AutoPair",true);
        cfg.Delete("Eskadra","CommanderId"); cfg.Delete("Eskadra","Drone1Id"); cfg.Delete("Eskadra","Drone2Id");
        configAdded=true;
    }
    string[] sk={"Main","Ammo","Energy"}; int[] sv={0,1,2};
    for(int k=0;k<sk.Length;k++) if(!cfg.ContainsKey("Screens",sk[k])) { cfg.Set("Screens",sk[k],sv[k]); configAdded=true; }
    if(!cfg.ContainsKey("Targeting","AutoScan")) { cfg.Set("Targeting","AutoScan",true); configAdded=true; }
    if(!cfg.ContainsKey("Targeting","ScanNeutral")) { cfg.Set("Targeting","ScanNeutral",true); configAdded=true; }
    if(configAdded) Me.CustomData=cfg.ToString();
    screenMain=cfg.Get("Screens","Main").ToInt32(0); screenAmmo=cfg.Get("Screens","Ammo").ToInt32(1); screenEnergy=cfg.Get("Screens","Energy").ToInt32(2);
    autoScan=cfg.Get("Targeting","AutoScan").ToBoolean(true);
    scanNeutral=cfg.Get("Targeting","ScanNeutral").ToBoolean(true);
    if (channel.Length == 0 || slot < 1 || slot > 2) throw new Exception("Channel / Slot: 1 albo 2");
    if (hello != null) IGC.DisableBroadcastListener(hello);
    hello = IGC.RegisterBroadcastListener(channel + ".hello");
    loadedConfig = Me.CustomData;
}
void SetupTick()
{
    if (loadedConfig != Me.CustomData)
    {
        // Stop the previous pairing before accepting new addresses. Configuration
        // changes never replay an old movement/attack command.
        if (Commander) GiveOrder("stop");
        Halt("ZMIANA KONFIGURACJI / NOWY ROZKAZ");
        string previousChannel=channel; int previousSlot=slot; bool previousAuto=autoPair;
        ReadConfig();
        if(autoPair && (previousChannel!=channel || previousSlot!=slot || !previousAuto))
        { commanderId=0; peers[0].Id=peers[1].Id=0; }
        pairCandidates.Clear(); pairRequest=0;
        epoch++; sequence=0; hostEpoch=0; hostSequence=hostSerial=frameOrder=portSerial=-1;
        hostHeard=portHeard=-999; targetId=observedId=0; offer=new PortOffer();
        for(int i=0;i<2;i++) { long id=peers[i].Id; peers[i]=new Peer(); peers[i].Id=id; peerOrders[i]="stop"; orderUntil[i]=-1; }
        nextHello=nextRadio=now;
        Refresh(); Save();
    }
    else if (now >= nextDiscovery) Refresh();
}
void Refresh()
{
    nextDiscovery=now+5;
    blocks.Clear(); thrusters.Clear(); gyros.Clear(); batteries.Clear(); tanks.Clear(); cameras.Clear();
    sensors.Clear(); ais.Clear(); guns.Clear(); antennas.Clear(); inventories.Clear(); screens.Clear(); screenOwners.Clear(); screenViews.Clear(); rc = null; connector = null; flight = null; offensive = null;
    ports[0] = ports[1] = null;
    GridTerminalSystem.GetBlocksOfType(blocks, b => Own(b));
    foreach (var b in blocks)
    {
        var r = b as IMyRemoteControl; if (r != null && (rc == null || b.CustomName == "S.RC")) rc = r;
        var c = b as IMyShipConnector;
        if (c != null)
        {
            if (b.CustomName == "S.Dock") connector = c;
            if (b.CustomName == "S.Drone1") ports[0] = c;
            if (b.CustomName == "S.Drone2") ports[1] = c;
        }
        var t = b as IMyThrust; if (t != null) thrusters.Add(t);
        var g = b as IMyGyro; if (g != null) gyros.Add(g);
        var bat = b as IMyBatteryBlock; if (bat != null) batteries.Add(bat);
        var tank = b as IMyGasTank; if (tank != null) tanks.Add(tank);
        var cam = b as IMyCameraBlock;
        if (cam != null) { cameras.Add(cam); cam.EnableRaycast = true; }
        var sensor = b as IMySensorBlock; if (sensor != null) sensors.Add(sensor);
        var move = b as IMyFlightMovementBlock; if (move != null) flight = move;
        var attack = b as IMyOffensiveCombatBlock; if (attack != null) offensive = attack;
        if (b is IMyFlightMovementBlock || b is IMyOffensiveCombatBlock || b is IMyDefensiveCombatBlock ||
            b is IMyBasicMissionBlock || b is IMyPathRecorderBlock) ais.Add((IMyFunctionalBlock)b);
        var gun = b as IMyUserControllableGun; if (gun != null) guns.Add(gun);
        var antenna = b as IMyRadioAntenna; if(antenna!=null) antennas.Add(antenna);
        if(b.HasInventory) inventories.Add(b);
        var panel = b as IMyTextPanel;
        if (panel != null && b.CustomName.Contains("[ESKADRA]"))
        { string n=b.CustomName.ToUpperInvariant(); AddScreen(b,panel,n.Contains("AMMO")?"AMMO":n.Contains("ENERGIA")?"ENERGIA":"MAIN"); }
        var seat = b as IMyCockpit;
        if (seat != null && b.CustomName.Contains("[ESKADRA]"))
        { var sp = b as IMyTextSurfaceProvider; if(sp!=null) for(int j=0;j<sp.SurfaceCount;j++)
            if(j==screenMain || j==screenAmmo || j==screenEnergy) AddScreen(b,sp.GetSurface(j),j==screenMain?"MAIN":j==screenAmmo?"AMMO":"ENERGIA"); }
    }
    var pb = Me as IMyTextSurfaceProvider; if (pb != null && pb.SurfaceCount > 0) AddScreen(Me,pb.GetSurface(0),"PB");
    problem = !Live(rc) ? "BRAK REMOTE CONTROL" : !Live(connector) ? "BRAK S.Dock" :
        thrusters.Count == 0 || gyros.Count == 0 ? "BRAK SILNIKOW / GYRO" :
        !Commander && (!Live(flight) || !Live(offensive)) ? "BRAK AI FLIGHT / OFFENSIVE" : "";
    if (!autoPair && Commander && (peers[0].Id <= 0 || peers[1].Id <= 0 || peers[0].Id == peers[1].Id)) problem = "WPISZ ROZNE Drone1Id / Drone2Id";
    if (!autoPair && !Commander && commanderId <= 0) problem = "WPISZ CommanderId";
    if (Commander && (!Live(ports[0]) || !Live(ports[1]))) problem += (problem.Length>0?" / ":"")+"BRAK S.Drone1 / S.Drone2";
}
void Measure()
{
    stored = capacity = powerIn = powerOut = 0;
    foreach (var b in batteries) if (Live(b)) { stored += b.CurrentStoredPower; capacity += b.MaxStoredPower; powerIn+=b.CurrentInput; powerOut+=b.CurrentOutput; }
    battery = capacity > 0 ? stored / capacity : -1;
    double h = 0, max = 0;
    foreach (var t in tanks) if (Live(t) && t.BlockDefinition.SubtypeId.Contains("Hydrogen"))
    { h += t.Capacity * t.FilledRatio; max += t.Capacity; }
    hydrogen = max > 0 ? h / max : -1;
    h2Litres=h;
}
void MeasureAmmo()
{
    ammo.Clear(); ammoKeys.Clear();
    foreach(var b in inventories) if(Own(b)) for(int i=0;i<b.InventoryCount;i++)
    {
        var v=b.GetInventory(i); if(v==null) continue;
        inventoryItems.Clear(); v.GetItems(inventoryItems);
        foreach(var it in inventoryItems) if(it.Type.TypeId=="MyObjectBuilder_AmmoMagazine")
        { string key=it.Type.SubtypeId; double n; ammo.TryGetValue(key,out n); ammo[key]=n+(double)it.Amount; }
    }
    foreach(var key in ammo.Keys) ammoKeys.Add(key); ammoKeys.Sort();
}
void AddScreen(IMyTerminalBlock owner,IMyTextSurface s,string view)
{ if(s==null)return; screens.Add(s); screenOwners.Add(owner); screenViews.Add(view); }
void AntennaTick()
{
    bool lost=false; double normal=Connected()?1000:5000;
    if(Commander)
    {
        normal=5000;
        bool allDocked=true;
        for(int i=0;i<2;i++) if(peers[i].Id>0)
        {
            bool docked=Live(ports[i]) && ports[i].Status==MyShipConnectorStatus.Connected;
            if(!docked) { allDocked=false; if(now-peers[i].Heard>RadioTimeout) lost=true; }
            if(!docked && (peerOrders[i]=="atak" || peerOrders[i]=="dock")) normal=10000;
        }
        if(allDocked) normal=1000;
    }
    else if(!Connected())
    { lost=commanderId>0 && now-hostHeard>RadioTimeout; normal=requested=="atak" || requested=="dock" || mode==Mode.Combat?10000:5000; }
    if(lost) { extendedRadio=true; radioStable=-1; }
    else if(extendedRadio && radioStable<0) radioStable=now;
    wantedRange=normal;
    if(extendedRadio)
    {
        if(lost || now-radioStable<3) wantedRange=20000;
        else if(now-radioStable<5) wantedRange=Math.Max(normal,10000);
        else extendedRadio=false;
    }
    if(!Commander && Connected()) { wantedRange=1000; extendedRadio=false; radioStable=-1; }
    antennaRange=0;
    foreach(var a in antennas) if(Live(a))
    {
        a.Enabled=true; a.EnableBroadcasting=true;
        // The game clamps Radius to the actual block/server limit; never alter that limit.
        if(Math.Abs(a.Radius-wantedRange)>1) a.Radius=(float)wantedRange;
        if(a.IsWorking) antennaRange=Math.Max(antennaRange,a.Radius);
    }
    radioLimited=antennaRange+1<wantedRange;
    radioInfo=lost?"BRAK / SZUKAM 20 KM":extendedRadio?"ODZYSKANO / STABILIZACJA":"OK";
}
void SetAI(IMyFunctionalBlock b, bool value)
{
    if (!Live(b)) return;
    if (b.GetProperty("ActivateBehavior") == null)
    { if (value) throw new Exception("Brak ActivateBehavior: " + b.CustomName); b.Enabled = false; return; }
    if(b.GetValueBool("ActivateBehavior") != value) b.SetValueBool("ActivateBehavior", value);
    if (value) b.Enabled = true;
}
void ClearOverrides()
{
    foreach (var t in thrusters) if (Own(t)) t.ThrustOverridePercentage = 0;
    foreach (var g in gyros) if (Own(g)) { g.Pitch = g.Yaw = g.Roll = 0; g.GyroOverride = false; }
}
void Weapons(bool enable)
{
    if(Commander) return; // Piloted ship's guns remain under the player's control.
    if (enable == weaponsOn && enable) return;
    foreach (var gun in guns) if (Own(gun))
    { if (gun.GetProperty("Shoot") != null) gun.SetValueBool("Shoot", false); gun.Enabled = enable; }
    weaponsOn = enable;
}
void StopSystems()
{
    nativeNavigation=false; nativeArrived=false; aiCandidateAt=-1; aiCandidate=0;
    ResetProgress();
    foreach (var a in ais) SetAI(a, false);
    if (Own(rc)) { rc.SetAutoPilotEnabled(false); rc.ClearWaypoints(); rc.DampenersOverride = true; }
    ClearOverrides(); Weapons(false); ReleaseControls();
}
void TakeControls()
{
    if (controls) return;
    // Keep an exact saved snapshot, never change the other ships' controllers.
    foreach (var b in blocks)
    {
        var c = b as IMyShipController; if (!Own(c)) continue;
        seatStates[c.EntityId] = new MyTuple<bool, bool>(c.ControlThrusters, c.ControlWheels);
        // RC is the flight controller, not a pilot seat. Disabling its thrust
        // control can disable the native grid thrust component (including overrides).
        c.ControlThrusters = Own(rc) && c.EntityId == rc.EntityId; c.ControlWheels = false;
        if (c.GetProperty("ControlGyros") != null)
        { gyroSeats[c.EntityId] = c.GetValueBool("ControlGyros"); c.SetValueBool("ControlGyros", false); }
    }
    controls = true; Save();
}
readonly Dictionary<long, MyTuple<bool, bool>> seatStates = new Dictionary<long, MyTuple<bool, bool>>();
readonly Dictionary<long, bool> gyroSeats = new Dictionary<long, bool>();
void ReleaseControls()
{
    bool changed=seatStates.Count>0;
    foreach (var b in blocks)
    {
        var c = b as IMyShipController; if (!Own(c)) continue;
        MyTuple<bool, bool> saved; bool gyro;
        if (seatStates.TryGetValue(c.EntityId, out saved)) { c.ControlThrusters = saved.Item1; c.ControlWheels = saved.Item2; }
        if (gyroSeats.TryGetValue(c.EntityId, out gyro) && c.GetProperty("ControlGyros") != null) c.SetValueBool("ControlGyros", gyro);
    }
    seatStates.Clear(); gyroSeats.Clear(); controls = false;
    if(changed) Save();
}
void Service()
{
    if (!Connected()) return;
    StopSystems();
    foreach (var t in thrusters) if (Own(t)) t.Enabled = false;
    foreach (var b in batteries) if (Live(b)) b.ChargeMode = ChargeMode.Recharge;
    foreach (var t in tanks) if (Live(t)) t.Stockpile = true;
}
void PowerFlight()
{
    foreach (var b in batteries) if (Live(b)) { b.Enabled = true; b.ChargeMode = ChargeMode.Auto; }
    foreach (var t in tanks) if (Live(t)) { t.Enabled = true; t.Stockpile = false; }
    foreach (var t in thrusters) if (Live(t)) t.Enabled = true;
    foreach (var g in gyros) if (Live(g)) g.Enabled = true;
}
void Enter(Mode value, string note)
{
    if (mode != value) { mode = value; modeSince = now; ResetProgress(); }
    status = note;
}
void Halt(string note)
{
    dockRoutePort=0; dockRoute.Clear();
    StopSystems();
    if (Own(connector)) connector.Enabled=true;
    requested = "stop"; needFreshOrder = true; appliedOrder = -1; Enter(Mode.Hold, note);
}
bool FlightReady()
{
    if (problem.Length > 0 || !Live(rc) || !rc.IsWorking || !Live(connector))
    { Halt(problem.Length > 0 ? problem : "BLOK NIESPRAWNY"); return false; }
    if (rc.GetNaturalGravity().Length() > .1) { Halt("WERSJA KOSMICZNA / GRAWITACJA"); return false; }
    return true;
}

void Command(string arg)
{
    if (arg == "wylot") arg = "patrol"; // launch drones into escort; MAS departure is explicit
    if (arg=="paruj")
    {
        if(Commander) GiveOrder("stop"); Halt("PAROWANIE / CZEKAM NA SWOJA ESKADRE");
        commanderId=0; peers[0]=new Peer(); peers[1]=new Peer(); peerOrders[0]=peerOrders[1]="stop";
        orderUntil[0]=orderUntil[1]=-1;
        pairCandidates.Clear(); pairRequest=0; nextPair=now; hostEpoch=0; hostSerial=hostSequence=frameOrder=portSerial=-1;
        hostHeard=portHeard=-999; offer=new PortOffer(); epoch++; sequence=0; Save(); return;
    }
    if (arg == "refresh") { if(Commander) GiveOrder("stop"); Halt("ODSWIEZAM"); ReadConfig(); Refresh(); mode = Mode.Stop; status = "ODSWIEZONO / STOP"; return; }
    if (arg == "stop")
    { if (Commander) GiveOrder("stop"); Halt("STOP / STERUJ RECZNIE"); if (!Connected()) PowerFlight(); return; }
    if (Commander && (arg == "skan" || arg.StartsWith("skan ")))
    { double range = CameraScanRange; if (arg.Length > 5 && !double.TryParse(arg.Substring(5), System.Globalization.NumberStyles.Float, Inv, out range)) { status = "skan 1000 (metry)"; return; } Scan(Math.Max(1, Math.Min(CameraScanRange, range)), false); return; }
    if (Commander && (arg == "atak" || arg == "patrol" || arg == "dock"))
    {
        if (arg == "atak" && (targetId == 0 || now - targetHeard > TargetTimeout)) Scan(CameraScanRange, false);
        if (arg == "atak" && (targetId == 0 || now - targetHeard > TargetTimeout)) { status = "BRAK SWIEZEGO CELU / UZYJ skan"; return; }
        if (arg != "dock" && (mode == Mode.Mas || mode == Mode.Launch)) { status = "NAJPIERW stop / MANEWR MAS"; return; }
        GiveOrder(arg); return;
    }
    if (Commander && arg == "mas")
    { GiveOrder("dock"); requested = "mas"; needFreshOrder = false; serviceReturn = false; Enter(Mode.Mas, "MAS / CZEKAM NA DRONY I PORT"); return; }
    if (Commander && arg == "mas wylot")
    { if (!Connected()) { status = "NIE JESTES ZADOKOWANY"; return; } requested = "wylot"; needFreshOrder = false; Enter(Mode.Docked, "MAS / PROSZE O WYLOT"); return; }
    if (!Commander && (arg == "dock" || arg == "patrol"))
    { if (now - hostHeard > RadioTimeout) { status = "BRAK RADIA DOWODCY"; return; } ApplyOrder(arg); return; }
    status = "NIEZNANA KOMENDA: " + arg;
}
void GiveOrder(string command)
{
    if(command!="stop" && (!Live(rc) || !Live(ports[0]) || !Live(ports[1])))
    { status="ROZKAZ NIEWYSLANY / "+(!Live(rc)?"BRAK REMOTE CONTROL":"BRAK PORTOW S.Drone1/S.Drone2"); return; }
    sequence++;
    for (int i = 0; i < 2; i++)
    {
        peerOrders[i] = command; peers[i].Ack = "CZEKAM";
        orderPeer[i]=peers[i].Id; orderEpoch[i]=peers[i].Epoch; orderUntil[i]=now+15;
        SendFrame(i); SendOrder(i);
    }
    status = command == "dock" ? "PRZYWOLUJE 2 DRONY" : command == "atak" ? "ATAK / " + targetName : command.ToUpperInvariant();
}
readonly string[] peerOrders = { "stop", "stop" };
readonly long[] orderPeer = new long[2], orderEpoch = new long[2];
readonly double[] orderUntil = { -1, -1 };
void SendOrder(int i)
{
    if (now>orderUntil[i]) { if(peers[i].Ack=="CZEKAM") peers[i].Ack="BRAK POTWIERDZENIA / PONOW dock"; return; }
    if (peers[i].Id<=0 || peers[i].Epoch<=0 || peerOrders[i]!="stop" && now-peers[i].Heard>RadioTimeout) return;
    // Capture the recipient once. Retrying never redirects an old task to a replacement/restarted PB.
    if(orderPeer[i]==0) orderPeer[i]=peers[i].Id;
    if(orderPeer[i]!=peers[i].Id) return;
    if(orderEpoch[i]==0) orderEpoch[i]=peers[i].Epoch;
    if(orderEpoch[i]!=peers[i].Epoch) return;
    IGC.SendUnicastMessage(peers[i].Id, channel + ".order2",
        new MyTuple<long,long,long,long,string>(Me.EntityId,epoch,sequence,orderEpoch[i],peerOrders[i]));
}
void ApplyOrder(string command)
{
    dockRoutePort=0; dockRoute.Clear();
    if (command == "stop") { Halt("STOP OD DOWODCY"); return; }
    if (command != "dock" && command != "atak" && command != "patrol") return;
    approachTarget=0;
    requested = command; needFreshOrder = false; serviceReturn = false;
    if (Connected()) { Enter(Mode.Docked, command == "dock" ? "W DOKU" : "CZEKAM NA WYLOT"); return; }
    StopSystems(); PowerFlight();
    Enter(command == "dock" ? Mode.Return : command == "atak" ? Mode.AttackTransit : Mode.Follow, command.ToUpperInvariant());
}

void PairHello(MyIGCMessage m)
{
    var p=(MyTuple<long,int,long,long,long>)m.Data;
    if(m.Source<=0 || m.Source==Me.EntityId || p.Item1!=Me.OwnerId || p.Item3<=0 ||
        p.Item4==Me.CubeGrid.EntityId || p.Item4<=0 || p.Item2<0 || p.Item2>2) return;
    if(Commander ? p.Item2==0 || p.Item5!=0 && p.Item5!=Me.EntityId : p.Item2!=0) return;
    PairCandidate c;
    if(!pairCandidates.TryGetValue(m.Source,out c))
    {
        if(pairCandidates.Count>=16) return;
        c=new PairCandidate(); c.Since=now; pairCandidates[m.Source]=c;
    }
    if(c.Epoch!=p.Item3 || c.Role!=p.Item2) c.Since=now;
    c.Epoch=p.Item3; c.Role=p.Item2; c.Grid=p.Item4; c.Partner=p.Item5; c.Seen=now;
}
long PairChoice(int role)
{
    long found=0;
    foreach(var item in pairCandidates)
    {
        var c=item.Value;
        if(c.Role!=role || now-c.Seen>5) continue;
        if(found!=0) return -1;
        found=item.Key;
    }
    return found;
}
void PairTick()
{
    if(!autoPair || now<nextPair) return;
    nextPair=now+1;
    var expired=new List<long>();
    foreach(var item in pairCandidates) if(now-item.Value.Seen>60) expired.Add(item.Key);
    foreach(var id in expired) pairCandidates.Remove(id);
    IGC.SendBroadcastMessage(channel+".hello",new MyTuple<long,int,long,long,long>
        (Me.OwnerId,Commander?0:slot,epoch,Me.CubeGrid.EntityId,Commander?0:commanderId));
    if(Commander)
    {
        if((peers[0].Id==0 && PairChoice(1)<0) || (peers[1].Id==0 && PairChoice(2)<0)) status="PAROWANIE: DWA DRONY Z TYM SAMYM SLOTEM";
        return;
    }
    if(commanderId!=0) return; // A lost link never silently pairs to another commander.
    long candidate=PairChoice(0);
    if(candidate<=0) { status=candidate<0?"PAROWANIE: KILKU LIDEROW / ZMIEN Channel":"PAROWANIE: CZEKAM NA LIDERA"; return; }
    var c=pairCandidates[candidate];
    if(now-c.Since<2) return;
    pairRequest=candidate;
    IGC.SendUnicastMessage(candidate,channel+".pair",new MyTuple<long,long,int,long,long>(epoch,c.Epoch,slot,Me.OwnerId,Me.CubeGrid.EntityId));
}
void PairMessage(MyIGCMessage m)
{
    if(!(m.Data is MyTuple<long,long,int,long,long>)) return;
    var p=(MyTuple<long,long,int,long,long>)m.Data; PairCandidate c;
    if(p.Item4!=Me.OwnerId || !pairCandidates.TryGetValue(m.Source,out c) || now-c.Seen>5 || now-c.Since<2) return;
    if(Commander && m.Tag==channel+".pair")
    {
        if(p.Item2!=epoch || p.Item1!=c.Epoch || p.Item3<1 || p.Item3>2 || p.Item3!=c.Role || p.Item5!=c.Grid || PairChoice(p.Item3)!=m.Source) return;
        int i=p.Item3-1;
        if(peers[i].Id!=0 && peers[i].Id!=m.Source)
        {
            PairCandidate old;
            bool oldRadio=now-peers[i].Heard<30 || pairCandidates.TryGetValue(peers[i].Id,out old) && now-old.Seen<30;
            if(oldRadio || now<30 || Own(ports[i]) && ports[i].Status!=MyShipConnectorStatus.Unconnected) return;
            // Replacement in this role: invalidate all telemetry and old task acknowledgement.
            peers[i]=new Peer();
        }
        if(peers[1-i].Id==m.Source) return;
        if(peers[i].Id==0) { peers[i]=new Peer(); peers[i].Id=m.Source; Save(); status="POLACZONO DRON "+p.Item3+" / GOTOWY"; }
        IGC.SendUnicastMessage(m.Source,channel+".paired",new MyTuple<long,long,int,long,long>(epoch,p.Item1,p.Item3,Me.OwnerId,Me.CubeGrid.EntityId));
        SendFrame(i);
    }
    else if(!Commander && m.Tag==channel+".paired" && commanderId==0)
    {
        if(m.Source!=pairRequest || PairChoice(0)!=m.Source || p.Item1!=c.Epoch || p.Item2!=epoch || p.Item3!=slot || p.Item5!=c.Grid) return;
        commanderId=m.Source; Save(); status="POLACZONO Z LIDEREM / GOTOWY";
    }
}
void Listen()
{
    for (int n = 0; n < 8 && hello.HasPendingMessage; n++)
    {
        var m = hello.AcceptMessage();
        if(autoPair && m.Data is MyTuple<long,int,long,long,long>) { PairHello(m); continue; }
        if (!Commander || !(m.Data is MyTuple<long, int>)) continue;
        var h = (MyTuple<long, int>)m.Data;
        if (h.Item1 == Me.EntityId && h.Item2 >= 1 && h.Item2 <= 2 && peers[h.Item2-1].Id == m.Source) SendFrame(h.Item2-1);
    }
    for (int n = 0; n < 24 && IGC.UnicastListener.HasPendingMessage; n++)
    {
        var m = IGC.UnicastListener.AcceptMessage();
        if(autoPair && (m.Tag==channel+".pair" || m.Tag==channel+".paired")) { PairMessage(m); continue; }
        if (Commander) ReadPeer(m); else ReadCommander(m);
        if (Commander && m.Tag == dockChannel + ".port") ReadMas(m);
    }
}
void ReadPeer(MyIGCMessage m)
{
    int i = m.Source == peers[0].Id ? 0 : m.Source == peers[1].Id ? 1 : -1;
    if (i < 0 || m.Source <= 0) return;
    if (m.Tag == channel + ".state" && m.Data is MyTuple<long,long,long,long,MyTuple<long,long,string>,MyTuple<Vector3D,double,double,bool>>)
    {
        var p = (MyTuple<long,long,long,long,MyTuple<long,long,string>,MyTuple<Vector3D,double,double,bool>>)m.Data;
        if (p.Item1 != epoch || p.Item5.Item2 != Me.EntityId || !Finite(p.Item6.Item1)) return;
        if (p.Item2 < peers[i].Epoch || (p.Item2 == peers[i].Epoch && p.Item3 <= peers[i].Serial)) return;
        if(peers[i].Epoch!=p.Item2) { peers[i].ContactSerial=-1; peers[i].ContactAt=-999; peers[i].Observed=peers[i].AiEnemy=0; }
        peers[i].Epoch=p.Item2; peers[i].Serial=p.Item3;
        peers[i].Heard = now; peers[i].Connector = p.Item4; peers[i].State = p.Item5.Item3;
        peers[i].Battery = p.Item6.Item2; peers[i].Hydrogen = p.Item6.Item3; peers[i].Position = p.Item6.Item1; peers[i].Docked = p.Item6.Item4;
        peers[i].Ack = p.Item5.Item1 == sequence ? "OK" : p.Item5.Item1<0 ? "WYDAJ NOWY ROZKAZ" : "CZEKAM";
    }
    else if(m.Tag==channel+".contact" && m.Data is MyTuple<long,long,long,long,MyTuple<long,Vector3D,Vector3D,double,string>,MyTuple<long,double>>)
    {
        var p=(MyTuple<long,long,long,long,MyTuple<long,Vector3D,Vector3D,double,string>,MyTuple<long,double>>)m.Data;
        var o=p.Item5; var peer=peers[i];
        if(p.Item1!=epoch || p.Item2!=peer.Epoch || p.Item3<=peer.ContactSerial || p.Item4!=sequence || now-peer.Heard>RadioTimeout ||
            !Finite(o.Item2) || !Finite(o.Item3) || double.IsNaN(o.Item4) || double.IsInfinity(o.Item4) || o.Item4<0 ||
            double.IsNaN(p.Item6.Item2) || double.IsInfinity(p.Item6.Item2) || p.Item6.Item2<0) return;
        peer.ContactSerial=p.Item3; peer.ContactAt=now; peer.Observed=o.Item1; peer.ObservedAt=now-o.Item4;
        peer.AiEnemy=p.Item6.Item1; peer.Radius=p.Item6.Item2;
        // Only a real camera observation of the SAME ordered grid can refresh the shared target.
        // Radio echo and the AI's block ID must never make an old contact look fresh.
        if(targetId!=0 && o.Item1==targetId && o.Item4<=RadioTimeout && peer.ObservedAt>targetHeard &&
            Vector3D.Distance(o.Item2,Me.GetPosition())<=CameraScanRange)
        { targetPosition=o.Item2; targetVelocity=o.Item3; targetHeard=peer.ObservedAt; targetName=CleanName(o.Item5); targetSource="KAMERA D"+(i+1); }
    }
}
void ReadCommander(MyIGCMessage m)
{
    if (m.Source != commanderId || commanderId <= 0) return;
    if (m.Tag == channel + ".frame" && m.Data is MyTuple<long,long,long,MatrixD,Vector3D,MyTuple<long,Vector3D,Vector3D,double>>)
    {
        var p = (MyTuple<long,long,long,MatrixD,Vector3D,MyTuple<long,Vector3D,Vector3D,double>>)m.Data;
        if (p.Item1 < hostEpoch || (p.Item1 == hostEpoch && p.Item2 <= hostSerial) || !ValidPose(p.Item4) || !Finite(p.Item5) || !Finite(p.Item6.Item2) || !Finite(p.Item6.Item3) || double.IsNaN(p.Item6.Item4) || p.Item6.Item4<0) return;
        if (p.Item1 > hostEpoch)
        { hostEpoch = p.Item1; hostSequence = p.Item3; addressedOrder=-1; portSerial=-1; portHeard=-999; offer.BoundsSerial=-1; offer.BoundsAt=-999; offer.Radius=0; observedId=0; observedAt=-999; Halt("POLACZONO / WYDAJ NOWY ROZKAZ"); }
        hostSerial=p.Item2; frameOrder=p.Item3;
        hostPose = p.Item4; hostVelocity = p.Item5; hostHeard = now;
        targetId = p.Item6.Item1; targetPosition = p.Item6.Item2; targetVelocity = p.Item6.Item3; targetHeard = now - p.Item6.Item4;
        radioInfo = "OK";
    }
    else if (m.Tag == channel + ".order2" && m.Data is MyTuple<long,long,long,long,string>)
    {
        var p=(MyTuple<long,long,long,long,string>)m.Data;
        if(p.Item1!=commanderId || p.Item2!=hostEpoch || p.Item4!=epoch ||
            p.Item3<hostSequence || p.Item3<=addressedOrder) return;
        // STOP may arrive before its position frame or while telemetry is stale.
        // It still belongs to this leader session, this recipient boot and a new order.
        if(p.Item5=="stop") { if(p.Item3<frameOrder) return; }
        else if(now-hostHeard>RadioTimeout || p.Item3!=frameOrder) return;
        if(p.Item5!="stop" && p.Item5!="dock" && p.Item5!="patrol" && p.Item5!="atak") return;
        // A frame announces an order; it does not execute it. Addressing the current boot
        // permits its first explicit command while excluding packets from an earlier boot.
        hostSequence=addressedOrder=p.Item3; ApplyOrder(p.Item5); appliedOrder=p.Item3;
    }
    else if (m.Tag == channel + ".order" && m.Data is MyTuple<long,long,long,string>)
    {
        var p = (MyTuple<long,long,long,string>)m.Data;
        if (p.Item1 != commanderId || p.Item2 != hostEpoch || now - hostHeard > RadioTimeout || p.Item3 != frameOrder || p.Item3 < hostSequence) return;
        if (p.Item4!="stop" && p.Item4!="dock" && p.Item4!="patrol" && p.Item4!="atak") return;
        if (p.Item3 > hostSequence) { hostSequence = addressedOrder = p.Item3; ApplyOrder(p.Item4); appliedOrder=p.Item3; }
    }
    else if (m.Tag == channel + ".port" && m.Data is MyTuple<long,long,long,MatrixD,MyTuple<Vector3D,Vector3D>,MyTuple<long,bool,long>>)
    {
        var p = (MyTuple<long,long,long,MatrixD,MyTuple<Vector3D,Vector3D>,MyTuple<long,bool,long>>)m.Data;
        if (p.Item1 != hostEpoch || p.Item2 <= portSerial || now - hostHeard > RadioTimeout || !ValidPose(p.Item4) || !Finite(p.Item5.Item1) || !Finite(p.Item5.Item2)) return;
        if ((mode == Mode.Final || mode == Mode.Align || mode == Mode.Launch) && offer.Id != 0 && p.Item3 != offer.Id) { Halt("PORT ZMIENIONY / STOP"); return; }
        portSerial=p.Item2; offer.Pose = p.Item4; offer.Velocity = p.Item5.Item1; offer.Angular = p.Item5.Item2;
        offer.Id = p.Item3; offer.Host = m.Source; offer.Occupant = p.Item6.Item1; offer.Grid=p.Item6.Item3;
        offer.Free = offer.Occupant == 0 || Own(connector) && offer.Occupant == connector.EntityId;
        offer.Granted = p.Item6.Item2; portHeard = now;
        offer.Corridor = new Vector3D(1e9,-1e9,0);
    }
    else if(m.Tag==channel+".hull" && m.Data is MyTuple<long,long,Vector3D,double>)
    {
        var p=(MyTuple<long,long,Vector3D,double>)m.Data;
        if(p.Item1!=hostEpoch || p.Item2<=offer.BoundsSerial || now-hostHeard>RadioTimeout || !Finite(p.Item3) ||
            double.IsNaN(p.Item4) || double.IsInfinity(p.Item4) || p.Item4<=0 || p.Item4>10000) return;
        offer.Center=p.Item3; offer.Radius=p.Item4; offer.BoundsSerial=p.Item2; offer.BoundsAt=now;
    }
}
void RadioTick()
{
    if (Commander)
    { for (int i = 0; i < 2; i++) { SendFrame(i); if (peers[i].Ack != "OK") SendOrder(i); } }
    else
    {
        if (commanderId <= 0) return;
        if (now >= nextHello) { nextHello = now + 3; IGC.SendBroadcastMessage(channel + ".hello",new MyTuple<long,int>(commanderId,slot)); }
        if (hostEpoch <= 0) return;
        IGC.SendUnicastMessage(commanderId, channel + ".state", new MyTuple<long,long,long,long,MyTuple<long,long,string>,MyTuple<Vector3D,double,double,bool>>
            (hostEpoch,epoch,++stateSerial,Own(connector)?connector.EntityId:0,new MyTuple<long,long,string>(appliedOrder,commanderId,status),new MyTuple<Vector3D,double,double,bool>(Me.GetPosition(),battery,hydrogen,Connected())));
        long ai=EnemyFound()?offensive.SearchEnemyComponent.FoundEnemyId.Value:0;
        IGC.SendUnicastMessage(commanderId,channel+".contact",new MyTuple<long,long,long,long,MyTuple<long,Vector3D,Vector3D,double,string>,MyTuple<long,double>>
            (hostEpoch,epoch,++contactSerial,hostSequence,new MyTuple<long,Vector3D,Vector3D,double,string>(observedId,observedPosition,observedVelocity,Math.Max(0,now-observedAt),observedName),new MyTuple<long,double>(ai,antennaRange)));
    }
}
void SendFrame(int i)
{
    if (peers[i].Id <= 0 || !Own(rc)) return;
    var v = rc.GetShipVelocities();
    IGC.SendUnicastMessage(peers[i].Id, channel + ".frame",new MyTuple<long,long,long,MatrixD,Vector3D,MyTuple<long,Vector3D,Vector3D,double>>
        (epoch,++frameSerial,sequence,rc.WorldMatrix,v.LinearVelocity,new MyTuple<long,Vector3D,Vector3D,double>(targetId,targetPosition,targetVelocity,Math.Max(0,now-targetHeard))));
    var c = ports[i]; if (!Live(c)) return;
    MatrixD pose = Face(c);
    long occupant = c.Status == MyShipConnectorStatus.Connected && c.OtherConnector != null ? c.OtherConnector.EntityId : 0;
    bool grant = v.LinearVelocity.Length() < 5 && v.AngularVelocity.Length() < .03 && mode != Mode.Mas && mode != Mode.Launch;
    // During MAS recall the commander waits stationary for both drones before docking.
    if (mode == Mode.Mas && !BothDocked()) grant = v.LinearVelocity.Length() < 1 && v.AngularVelocity.Length() < .03;
    IGC.SendUnicastMessage(peers[i].Id,channel + ".port",new MyTuple<long,long,long,MatrixD,MyTuple<Vector3D,Vector3D>,MyTuple<long,bool,long>>
        (epoch,frameSerial,c.EntityId,pose,new MyTuple<Vector3D,Vector3D>(v.LinearVelocity+Vector3D.Cross(v.AngularVelocity,pose.Translation-rc.CenterOfMass),v.AngularVelocity),new MyTuple<long,bool,long>(occupant,grant && c.IsWorking,Me.CubeGrid.EntityId)));
    var bounds=Me.CubeGrid.WorldVolume;
    IGC.SendUnicastMessage(peers[i].Id,channel+".hull",new MyTuple<long,long,Vector3D,double>(epoch,frameSerial,bounds.Center,bounds.Radius));
}

void Scan(double range, bool tracking)
{
    if (!Own(rc)) { status = "BRAK S.RC"; return; }
    IMyCameraBlock chosen = null;
    double chosenRange=0;
    Vector3D point = targetPosition + targetVelocity * Math.Min(TargetTimeout,Math.Max(0,now-targetHeard));
    foreach (var c in cameras)
    {
        if (!Live(c) || !c.IsWorking) continue;
        double usable=Math.Min(range,c.AvailableScanRange);
        if(c.RaycastDistanceLimit>=0) usable=Math.Min(usable,c.RaycastDistanceLimit);
        bool ok = tracking ? Vector3D.Distance(c.GetPosition(),point)<=usable && c.CanScan(point) : (c.IsActive || Vector3D.Dot(c.WorldMatrix.Forward,rc.WorldMatrix.Forward)>.95) && usable>=1 && c.CanScan(usable);
        if (ok && (chosen == null || c.IsActive || usable>chosenRange)) { chosen=c; chosenRange=usable; }
        if (ok && c.IsActive) break;
    }
    if (chosen == null) { cameraStatus="KAMERY: LADUJE / POZA WIDOKIEM"; if (!tracking) status=cameraStatus; return; }
    var hit = tracking ? chosen.Raycast(point) : chosen.Raycast(chosenRange);
    cameraStatus=tracking?"SLEDZENIE CELU":"SKAN "+Distance(chosenRange);
    if (!hit.IsEmpty() && (hit.Type == MyDetectedEntityType.LargeGrid || hit.Type == MyDetectedEntityType.SmallGrid) &&
        (hit.Relationship == MyRelationsBetweenPlayerAndBlock.Enemies || (scanNeutral && hit.Relationship == MyRelationsBetweenPlayerAndBlock.Neutral)) && (!tracking || hit.EntityId == targetId) &&
        Vector3D.Distance(hit.Position,rc.GetPosition()) <= CameraScanRange)
    {
        observedId=hit.EntityId; observedPosition=hit.Position; observedVelocity=hit.Velocity; observedAt=now; observedName=CleanName(hit.Name);
        targetId = hit.EntityId; targetPosition = hit.Position; targetVelocity = hit.Velocity; targetHeard = now; targetName = observedName; targetSource=Commander?"KAMERA MAIN":"KAMERA DRONA";
        if(hit.Relationship == MyRelationsBetweenPlayerAndBlock.Neutral) targetSource += " / NEUTRALNY";
        cameraStatus="CEL POTWIERDZONY"; if (!tracking) status = "CEL: " + targetName;
    }
    else if (!tracking) { targetId = 0; status = scanNeutral ? "SKAN: BRAK WROGA / NEUTRALNEGO" : "SKAN: BRAK WROGIEGO STATKU"; }
    else cameraStatus="BRAK POTWIERDZENIA / PREDYKCJA";
}
static string CleanName(string name) { string n=(name??"CEL").Replace('\n',' ').Replace('\r',' '); return n.Length>24?n.Substring(0,23)+"~":n; }

void CommanderTick()
{
    if(now>=nextScan)
    {
        nextScan=now+1;
        if(targetId!=0 && now-targetHeard<TargetTimeout) Scan(CameraScanRange,true);
        else if(autoScan) { string keep=status; Scan(CameraScanRange,false); status=keep; }
    }
    if(mode==Mode.Launch) { AskMas(true); LaunchTick(); return; }
    if (Connected())
    {
        Service();
        if (requested == "wylot" && !needFreshOrder) { AskMas(true); if (PortGood() && RightConnection()) BeginLaunch(); else status = "MAS / CZEKAM NA ZGODE WYLOTU"; }
        else { mode = Mode.Docked; status = "MAS / ZADOKOWANY / LADUJE"; AskMas(false); }
        return;
    }
    if (mode == Mode.Mas || mode == Mode.Align || mode == Mode.Final)
    {
        if (!BothDocked()) { StopSystems(); status = "MAS / CZEKAM NA 2 DRONY W PORTACH"; return; }
        if (!FlightReady()) return;
        AskMas(true); DockTick();
    }
}
bool BothDocked()
{ return Live(ports[0]) && Live(ports[1]) && ports[0].Status == MyShipConnectorStatus.Connected && ports[1].Status == MyShipConnectorStatus.Connected &&
    ports[0].OtherConnector != null && ports[1].OtherConnector != null && ports[0].OtherConnector.EntityId == peers[0].Connector && ports[1].OtherConnector.EntityId == peers[1].Connector; }
void DroneTick()
{
    if(mode==Mode.Launch)
    { if(now-hostHeard>RadioTimeout) Halt("WYLOT / BRAK RADIA"); else LaunchTick(); return; }
    if (Connected())
    {
        Service();
        if (mode != Mode.Docked) Enter(Mode.Docked,"W DOKU / LADUJE");
        if (!needFreshOrder && !serviceReturn && (requested == "patrol" || requested == "atak"))
        {
            if (battery >= 0 && battery < .30 || hydrogen >= 0 && hydrogen < .25) { status = "LADUJE / ZA MALO ENERGII NA START"; return; }
            if (now-hostHeard < RadioTimeout && PortGood() && RightConnection()) BeginLaunch();
            else status = "CZEKAM NA ZGODE WYLOTU";
        }
        return;
    }
    if (mode == Mode.Stop || mode == Mode.Hold || needFreshOrder) return;
    if (!FlightReady()) return;
    if (now - hostHeard > RadioTimeout) { Halt("BRAK RADIA / HAMUJE / NOWY ROZKAZ"); radioInfo = "BRAK"; return; }
    if ((battery >= 0 && battery < LowBattery || hydrogen >= 0 && hydrogen < LowHydrogen) && !serviceReturn)
    { serviceReturn = true; requested = "dock"; StopSystems(); Enter(Mode.Return,"SERWIS / WRACAM"); }
    if (mode == Mode.Launch) { LaunchTick(); return; }
    if (mode == Mode.Return || mode == Mode.Align || mode == Mode.Final) { DockTick(); return; }
    if (Vector3D.Distance(rc.GetPosition(),hostPose.Translation) > MaxRange)
    { requested = "patrol"; Combat(false); Enter(Mode.Follow,"GRANICA 10 KM / WRACAM"); }
    if (requested == "atak")
    {
        if(mode==Mode.Combat && CombatContactStable()) { status=EnemyFound()?"ATAK / AI WALCZY":"ATAK / AI ODZYSKUJE CEL"; return; }
        if (targetId == 0 || now - targetHeard > TargetTimeout || Vector3D.Distance(targetPosition,hostPose.Translation)>MaxRange)
        { Combat(false); requested = "patrol"; Enter(Mode.Follow,"ZGUBIONY CEL / ESKORTA"); }
        else
        {
            Vector3D aim = targetPosition + targetVelocity * Math.Min(2,Math.Max(0,now-targetHeard));
            double distance = Vector3D.Distance(rc.GetPosition(),aim);
            if (distance < 2200 && CombatContactStable()) { Combat(true); Enter(Mode.Combat,"ATAK / AI WYBIERA WROGA"); return; }
            Combat(false);
            // Preserve the approach side for this target/order; crossing its centre must not flip the waypoint.
            if(approachTarget!=targetId)
            { approachTarget=targetId; attackApproach=Unit(rc.GetPosition()-aim,hostPose.Backward); }
            Navigate(aim + attackApproach * 800, targetVelocity, CruiseSpeed, 40);
            if(mode==Mode.Hold) return;
            Enter(Mode.AttackTransit,(nativeArrived?"PRZY CELU / CZEKAM NA WROGA AI":"DOLOT / RC "+rc.GetShipSpeed().ToString("0.0")+" / "+commandSpeed.ToString("0")+" m/s") + " / " + distance.ToString("0") + " m");
            return;
        }
    }
    if (requested == "patrol")
    {
        Vector3D formation = hostPose.Translation + hostPose.Right*(slot==1?-50:50) + hostPose.Backward*50;
        // Patrol is escort. Native combat may engage nearby enemies, with a 10km leash.
        if (CombatContactStable() && Vector3D.Distance(rc.GetPosition(),hostPose.Translation) < 2000)
        { Combat(true); Enter(Mode.Combat,"PATROL / OBRONA AI"); return; }
        Combat(false); Navigate(formation,hostVelocity,FormSpeed,10);
        if(mode!=Mode.Hold) Enter(Mode.Follow,"PATROL / ESKORTA " + (slot==1?"LEWA":"PRAWA"));
    }
}
bool EnemyFound()
{ return Live(offensive) && offensive.SearchEnemyComponent != null && offensive.SearchEnemyComponent.FoundEnemyId.HasValue; }
bool CombatContactStable()
{
    long found=EnemyFound()?offensive.SearchEnemyComponent.FoundEnemyId.Value:0;
    if(found!=0)
    {
        aiSeenAt=now;
        if(aiCandidate!=found || aiCandidateAt<0) { aiCandidate=found; aiCandidateAt=now; }
        return weaponsOn || now-aiCandidateAt>=.75;
    }
    aiCandidate=0; aiCandidateAt=-1;
    return weaponsOn && now-aiSeenAt<3;
}
void Combat(bool on)
{
    if (on)
    {
        if (weaponsOn) return;
        StopSystems(); PowerFlight(); TakeControls();
        flight.CollisionAvoidance = true; flight.PrecisionMode = false; flight.SpeedLimit = (float)CruiseSpeed;
        offensive.SearchEnemyComponent.TargetingLockOptions = MyGridTargetingRelationFiltering.Enemy;
        aiSeenAt=now; SetAI(flight,true); SetAI(offensive,true); Weapons(true);
    }
    else if (weaponsOn) StopSystems();
    // Search remains active while transit/escort but cannot issue flight commands or fire.
    if (!on && Live(offensive)) { offensive.Enabled = true; SetAI(offensive,false); }
}

void AskMas(bool want)
{
    if (now < nextAsk || !Live(connector)) return; nextAsk = now + 1;
    long host = offer.Host;
    if (now-portHeard > 10) host = 0;
    long id = Connected() && connector.OtherConnector != null ? connector.OtherConnector.EntityId : offer.Id;
    int flags = 64 + (want?1:0) + (mode == Mode.Final || mode == Mode.Launch ? 2 : 0);
    double radius = Me.CubeGrid.WorldVolume.Radius;
    IGC.SendBroadcastMessage(dockChannel+".ask",new MyTuple<long,long,long,int,double,double>(connector.EntityId,host,id,flags,radius,radius*2));
}
void ReadMas(MyIGCMessage m)
{
    if (!(m.Data is MyTuple<MatrixD,Vector3D,Vector3D,Vector3D,double,MyTuple<bool,bool,long,long,long,Vector3D>>)) return;
    var p = (MyTuple<MatrixD,Vector3D,Vector3D,Vector3D,double,MyTuple<bool,bool,long,long,long,Vector3D>>)m.Data;
    if (m.Source != p.Item6.Item5 || (offer.Host != 0 && now-portHeard < 10 && m.Source != offer.Host)) return;
    if (p.Item6.Item3 == 0) { if (mode == Mode.Final || mode == Mode.Launch) { Halt("MAS COFNAL PORT"); return; } offer.Id = 0; offer.Host = m.Source; portHeard = now; return; }
    if (!ValidPose(p.Item1) || !Finite(p.Item2) || !Finite(p.Item3) || !Finite(p.Item4) || !Finite(p.Item6.Item6) || double.IsNaN(p.Item5) || p.Item5 < 0 || p.Item5 > 10000) return;
    if ((mode == Mode.Final || mode == Mode.Align || mode == Mode.Launch) && offer.Id != 0 && offer.Id != p.Item6.Item3) { Halt("MAS ZMIENIL PORT / STOP"); return; }
    offer.Pose=p.Item1; offer.Velocity=p.Item2; offer.Angular=p.Item3; offer.Center=p.Item4; offer.Radius=p.Item5;
    offer.Granted=p.Item6.Item1; offer.Free=p.Item6.Item2; offer.Id=p.Item6.Item3; offer.Occupant=p.Item6.Item4; offer.Host=m.Source; offer.Corridor=p.Item6.Item6;
    portHeard=now;
}
bool PortGood()
{ return offer.Id != 0 && now-portHeard < RadioTimeout && offer.Free && offer.Granted && offer.Corridor.Y < 0 && offer.Angular.Length() < .03; }
bool RightConnection()
{ return Connected() && connector.OtherConnector != null && connector.OtherConnector.EntityId == offer.Id; }
MatrixD PredictedPort()
{ var m=offer.Pose; m.Translation+=offer.Velocity*Math.Min(.5,Math.Max(0,now-portHeard)); return m; }
static MatrixD Face(IMyShipConnector c)
{
    MatrixD m=c.WorldMatrix; Vector3I forward=Base6Directions.GetIntVector(c.Orientation.Forward), size=c.Max-c.Min+Vector3I.One;
    m.Translation+=m.Forward*(Math.Abs(forward.X*size.X+forward.Y*size.Y+forward.Z*size.Z)*c.CubeGrid.GridSize*.5);
    return m;
}
void BeginLaunch()
{
    if (!FlightReady() || !RightConnection() || !PortGood()) return;
    StopSystems(); PowerFlight();
    var p=PredictedPort(); launchForward=p.Forward; launchUp=connector.WorldMatrix.Up;
    connector.Disconnect(); connector.Enabled=false;
    Enter(Mode.Launch,"ODLACZAM / WYLOT PO OSI");
}
void LaunchTick()
{
    if (!FlightReady()) return;
    if (Connected()) { status="CZEKAM NA ODLACZENIE"; if(now-modeSince>5) Halt("KONEKTOR NIE ODLACZA"); return; }
    PowerFlight();
    if (now-portHeard > RadioTimeout) { Halt("WYLOT / UTRATA RADIA"); if (Own(connector)) connector.Enabled=true; return; }
    if(!PortGood()) { Halt("WYLOT / COFNIETA ZGODA PORTU"); return; }
    var p=PredictedPort();
    double stand=StandDistance();
    Vector3D face=Face(connector).Translation;
    double outward=Vector3D.Dot(face-p.Translation,p.Forward);
    if (outward>6) connector.Enabled=true;
    double angle=Orient(connector.WorldMatrix,-launchForward,launchUp);
    CloseMove(p.Translation+p.Forward*stand,offer.Velocity,face,Math.Min(6,Math.Max(.5,outward)),angle<.12);
    if(mode==Mode.Hold) return;
    WatchProgress(angle<.12 && commandSpeed>.1); if(mode==Mode.Hold) return;
    status="WYLOT " + outward.ToString("0.0") + " / " + stand.ToString("0") + " m";
    if (outward>=stand-1 && (rc.GetShipVelocities().LinearVelocity-offer.Velocity).Length()<1)
    {
        connector.Enabled=true; StopSystems();
        if (Commander) { requested="stop"; Enter(Mode.Stop,"POZA MAS / STERUJ RECZNIE"); AskMas(false); }
        else Enter(requested=="atak"?Mode.AttackTransit:Mode.Follow,"WYLOT ZAKONCZONY");
    }
}
double DockClearance()
{
    return Me.CubeGrid.WorldVolume.Radius+Vector3D.Distance(Face(connector).Translation,Me.CubeGrid.WorldVolume.Center)+1;
}
double StandDistance()
{
    if(offer.Radius<=0) return DockStand;
    Vector3D d=offer.Pose.Translation-offer.Center;
    double projection=Vector3D.Dot(d,offer.Pose.Forward);
    double perpendicular=Math.Max(0,d.LengthSquared()-projection*projection);
    double radius=offer.Radius+DockClearance();
    return Math.Max(DockStand,Math.Sqrt(Math.Max(0,radius*radius-perpendicular))-projection+2);
}
static bool DockSegmentClear(Vector3D a,Vector3D b,Vector3D center,double radius)
{
    Vector3D v=b-a; double t=v.LengthSquared()<1e-8?0:MathHelper.Clamp(Vector3D.Dot(center-a,v)/v.LengthSquared(),0,1);
    return Vector3D.DistanceSquared(a+v*t,center)>=radius*radius;
}
void DockNode(Vector3D point,MatrixD port)
{
    dockRoute.Add(Vector3D.TransformNormal(point-port.Translation,MatrixD.Transpose(port)));
}
void PlanDockRoute(MatrixD port,Vector3D face,Vector3D gate)
{
    dockRoute.Clear(); dockRouteIndex=0; dockRoutePort=offer.Id;
    dockTransitAttitude=connector.WorldMatrix;
    Vector3D desiredForward=-port.Forward;
    Vector3D up=connector.WorldMatrix.Up-desiredForward*Vector3D.Dot(connector.WorldMatrix.Up,desiredForward);
    if(up.LengthSquared()<.01) up=connector.WorldMatrix.Right-desiredForward*Vector3D.Dot(connector.WorldMatrix.Right,desiredForward);
    if(!Commander && ValidPose(hostPose))
    {
        // Map the connector's mounting orientation from our RC into the leader's RC.
        // For matching mounts this aligns both ship noses AND their tops, regardless
        // of the connector block's own Up or our orientation when dock was requested.
        MatrixD local=connector.WorldMatrix*MatrixD.Transpose(rc.WorldMatrix);
        Vector3D mountedUp=Vector3D.TransformNormal(local.Up,hostPose);
        up=mountedUp-desiredForward*Vector3D.Dot(mountedUp,desiredForward);
        if(up.LengthSquared()<.01)
        {
            Vector3D right=Vector3D.TransformNormal(local.Right,hostPose);
            up=Vector3D.Cross(right,desiredForward);
        }
    }
    dockUpLocal=Vector3D.TransformNormal(Unit(up,port.Up),MatrixD.Transpose(port));
    double radius=offer.Radius+DockClearance(); Vector3D center=offer.Center;
    if(offer.Radius<=0 || DockSegmentClear(face,gate,center,radius)) { DockNode(gate,port); return; }
    Vector3D start=Unit(face-center,port.Forward), finish=Unit(gate-center,port.Forward);
    double angle=Math.Acos(MathHelper.Clamp(Vector3D.Dot(start,finish),-1,1));
    Vector3D tangent=finish-start*Vector3D.Dot(start,finish);
    if(tangent.LengthSquared()<1e-8) tangent=Vector3D.CalculatePerpendicularVector(start);
    tangent=Vector3D.Normalize(tangent);
    int steps=Math.Max(1,(int)Math.Ceiling(angle/(Math.PI/12)));
    // Chords, not just vertices, stay outside the carrier bounding sphere.
    double shell=(radius+2)/Math.Cos(angle/steps*.5);
    DockNode(center+start*shell,port);
    for(int i=1;i<=steps;i++)
    {
        double t=angle*i/steps;
        DockNode(center+(start*Math.Cos(t)+tangent*Math.Sin(t))*shell,port);
    }
    DockNode(gate,port);
}
Vector3D DockPointVelocity(Vector3D point,MatrixD port)
{ return offer.Velocity+Vector3D.Cross(offer.Angular,point-port.Translation); }
void DockTick()
{
    if (!FlightReady()) return;
    if (offer.Id==0 || now-portHeard>RadioTimeout)
    { StopSystems(); status="DOK / CZEKAM NA AKTUALNY PORT"; return; }
    var p=PredictedPort(); Vector3D face=Face(connector).Translation;
    Vector3D gate=p.Translation+p.Forward*StandDistance();
    if (mode!=Mode.Align && mode!=Mode.Final)
    {
        if(!Commander && now-offer.BoundsAt>RadioTimeout)
        { StopSystems(); status="DOK / CZEKAM NA OBRYS LIDERA 0.3"; return; }
        if(dockRoutePort!=offer.Id || dockRoute.Count==0) PlanDockRoute(p,face,gate);
        PowerFlight(); Orient(connector.WorldMatrix,dockTransitAttitude.Forward,dockTransitAttitude.Up);
        Vector3D waypoint=p.Translation+Vector3D.TransformNormal(dockRoute[dockRouteIndex],p);
        Vector3D velocity=DockPointVelocity(waypoint,p);
        double distance=Vector3D.Distance(face,waypoint);
        if(distance<.65 && (rc.GetShipVelocities().LinearVelocity-velocity).Length()<.65)
        {
            ResetProgress();
            if(++dockRouteIndex>=dockRoute.Count) { StopSystems(); Enter(Mode.Align,"DOK / USTAWIAM KONEKTOR"); }
            else { status="DOK / NASTEPNY ODCINEK"; return; }
        }
        else
        {
            if(ObstacleAlong(waypoint-face,Math.Min(60,distance),offer.Id))
            { CloseMove(face,offer.Velocity,face,0,true); status="DOK / OBIEKT NA TRASIE"; return; }
            CloseMove(waypoint,velocity,face,Math.Min(20,CruiseSpeed),true);
            if(mode==Mode.Hold) return;
            status="DOK / DOLOT "+distance.ToString("0.0")+" m / "+commandSpeed.ToString("0.0")+" m/s";
            WatchProgress(commandSpeed>.1); return;
        }
    }
    PowerFlight();
    Vector3D desiredUp=dockUpLocal.LengthSquared()>.5?Vector3D.TransformNormal(dockUpLocal,p):p.Up;
    double angle=Orient(connector.WorldMatrix,-p.Forward,desiredUp);
    Vector3D error=face-p.Translation;
    double axial=Vector3D.Dot(error,p.Forward), lateral=(error-p.Forward*axial).Length();
    if (mode==Mode.Align)
    {
        CloseMove(gate,DockPointVelocity(gate,p),face,3,true);
        if(mode==Mode.Hold) return;
        status="DOK / USTAWIAM " + (angle*180/Math.PI).ToString("0") + " st / " + Vector3D.Distance(face,gate).ToString("0.0")+" m";
        if (Vector3D.Distance(face,gate)<1 && angle<.035 && (rc.GetShipVelocities().LinearVelocity-offer.Velocity).Length()<.5 && PortGood()) Enter(Mode.Final,"DOK / PODEJSCIE");
        else if(now-modeSince>60) Halt("DOK / BRAK USTAWIENIA LUB ZGODY");
        return;
    }
    if (!PortGood() || angle>.25 || lateral>2)
    { Enter(Mode.Align,"DOK / COFAM DO BRAMKI"); CloseMove(gate,DockPointVelocity(gate,p),face,2,true); return; }
    if (offer.Occupant!=0 && offer.Occupant!=connector.EntityId) { Halt("PORT ZAJETY"); return; }
    connector.Enabled=true; connector.ThrowOut=false; connector.CollectAll=false;
    if (connector.Status==MyShipConnectorStatus.Connectable && angle<.07 && lateral<.6)
    { connector.Connect(); if (Connected()) { if (!RightConnection()) { Halt("INNY PORT / SPRAWDZ POLACZENIE"); return; } Service(); Enter(Mode.Docked,"W DOKU / LADUJE"); return; } }
    Vector3D target=p.Translation+p.Forward*.05;
    if (ObstacleAlong(target-face,Math.Max(.5,axial),offer.Id)) { CloseMove(face,offer.Velocity,face,0,true); status="DOK / OBIEKT W KORYTARZU"; return; }
    double tunnelLimit=Math.Min(DockTunnelSpeed,DockContactSpeed+Math.Max(0,axial-1)*1.25);
    CloseMove(target,offer.Velocity,face,tunnelLimit,true);
    if(mode==Mode.Hold) return;
    status="DOK / " + axial.ToString("0.0") + " m / "+commandSpeed.ToString("0.0")+" m/s / " + connector.Status;
    WatchProgress(commandSpeed>.1);
}

void Navigate(Vector3D target, Vector3D velocity, double limit, double tolerance)
{
    if (!FlightReady()) return;
    PowerFlight(); TakeControls();
    if(!nativeNavigation)
    {
        foreach(var a in ais) SetAI(a,false);
        ClearOverrides(); Weapons(false);
        rc.SetAutoPilotEnabled(false); rc.ClearWaypoints();
        rc.SetCollisionAvoidance(true); rc.SetDockingMode(false); rc.FlightMode=FlightMode.OneWay;
        nativeNavigation=true; nativeArrived=false; nextRoute=now;
    }
    rc.ControlThrusters=true;
    if(rc.GetProperty("ControlGyros")!=null && !rc.GetValueBool("ControlGyros")) rc.SetValueBool("ControlGyros",true);
    var pos=rc.GetPosition(); routeDistance=Vector3D.Distance(pos,target);
    double relativeSpeed=(rc.GetShipVelocities().LinearVelocity-velocity).Length();
    if(nativeArrived && routeDistance<tolerance+10 && relativeSpeed<2) { commandSpeed=0; ResetProgress(); return; }
    nativeArrived=false;
    if(routeDistance<tolerance && relativeSpeed<1)
    { rc.SetAutoPilotEnabled(false); rc.ClearWaypoints(); rc.DampenersOverride=true; nativeArrived=true; commandSpeed=0; ResetProgress(); return; }
    Vector3D path=Unit(target-pos,rc.WorldMatrix.Forward);
    double decel=AvailableAcceleration(-path);
    if(decel<.02) { Halt("BRAK CIAGU HAMOWANIA"); return; }
    commandSpeed=Math.Max(.3,Math.Min(limit,Math.Sqrt(Math.Max(0,2*decel*Math.Max(0,routeDistance-tolerance)))));
    rc.SpeedLimit=(float)commandSpeed;
    double refreshDistance=Math.Max(10,velocity.Length()*2);
    if (!rc.IsAutoPilotEnabled || (now>=nextRoute && Vector3D.DistanceSquared(lastRoute,target)>refreshDistance*refreshDistance))
    { nextRoute=now+3; lastRoute=target; rc.ClearWaypoints(); rc.AddWaypoint(target,"ESKADRA"); rc.SetAutoPilotEnabled(true); }
    WatchProgress(commandSpeed>.5);
}
double AvailableAcceleration(Vector3D direction)
{
    double mass=Math.Max(1,rc.CalculateShipMass().PhysicalMass);
    MatrixD inverse=MatrixD.Transpose(rc.WorldMatrix);
    Vector3D local=Vector3D.TransformNormal(Unit(direction,rc.WorldMatrix.Forward),inverse);
    double[] forces=new double[6];
    foreach(var t in thrusters) if(Live(t)&&t.IsWorking)
    { int k=Axis(Vector3D.TransformNormal(t.WorldMatrix.Backward,inverse)); forces[k]+=t.MaxEffectiveThrust; }
    double acceleration=double.MaxValue;
    for(int i=0;i<3;i++)
    {
        double part=local.GetDim(i); if(Math.Abs(part)<1e-5) continue;
        acceleration=Math.Min(acceleration,forces[i*2+(part>=0?0:1)]/mass/Math.Abs(part));
    }
    return acceleration==double.MaxValue?0:acceleration*.70;
}

void CloseMove(Vector3D target,Vector3D velocity,Vector3D trackedPoint,double limit,bool move)
{
    nativeNavigation=false; nativeArrived=false;
    if(!move || limit<=.1) ResetProgress();
    // Keep native AI from owning the same thrust component during PB docking.
    foreach(var a in ais) SetAI(a,false);
    TakeControls();
    if(!rc.ControlThrusters) rc.ControlThrusters=true;
    if(rc.IsAutoPilotEnabled) rc.SetAutoPilotEnabled(false);
    rc.ClearWaypoints(); rc.DampenersOverride=false;
    Vector3D current=rc.GetShipVelocities().LinearVelocity + Vector3D.Cross(rc.GetShipVelocities().AngularVelocity,trackedPoint-rc.CenterOfMass);
    var error=target-trackedPoint; double distance=error.Length(); routeDistance=distance;
    Vector3D direction=Unit(error,rc.WorldMatrix.Forward);
    double decel=AvailableAcceleration(-direction);
    if (decel<.02) { Halt("BRAK CIAGU HAMOWANIA"); return; }
    commandSpeed=move?Math.Min(limit,Math.Min(distance*.7,Math.Sqrt(decel*decel*.64+2*decel*distance)-decel*.8)):0;
    Vector3D wanted=velocity+direction*commandSpeed;
    Vector3D accel=(wanted-current)*1.5-rc.GetNaturalGravity();
    Vector3D local=Vector3D.TransformNormal(accel,MatrixD.Transpose(rc.WorldMatrix));
    double mass=Math.Max(1,rc.CalculateShipMass().PhysicalMass);
    double[] forces=new double[6];
    foreach(var t in thrusters) if (Live(t) && t.IsWorking)
    { var d=Vector3D.TransformNormal(t.WorldMatrix.Backward,MatrixD.Transpose(rc.WorldMatrix)); int k=Axis(d); forces[k]+=t.MaxEffectiveThrust; }
    foreach(var t in thrusters) if(Own(t))
    {
        var d=Vector3D.TransformNormal(t.WorldMatrix.Backward,MatrixD.Transpose(rc.WorldMatrix)); int k=Axis(d);
        double demand=local.GetDim(k/2)*(k%2==0?1:-1)*mass;
        t.ThrustOverridePercentage=(float)(forces[k]>0?MathHelper.Clamp(demand/forces[k],0,.90):0);
    }
}
static int Axis(Vector3D d)
{ int a=Math.Abs(d.X)>Math.Abs(d.Y)?0:1; if(Math.Abs(d.Z)>Math.Abs(d.GetDim(a)))a=2; return a*2+(d.GetDim(a)>=0?0:1); }
double Orient(MatrixD current,Vector3D forward,Vector3D up)
{
    rc.SetAutoPilotEnabled(false);
    Vector3D rotation=RotationError(current,MatrixD.CreateWorld(Vector3D.Zero,forward,up));
    Vector3D angular=rc.GetShipVelocities().AngularVelocity;
    Vector3D wanted=Limit(rotation*1.3-angular*.55,.6);
    foreach(var g in gyros) if(Live(g))
    { Vector3D local=Vector3D.TransformNormal(-wanted,MatrixD.Transpose(g.WorldMatrix)); g.Enabled=true; g.Pitch=(float)local.X; g.Yaw=(float)local.Y; g.Roll=(float)local.Z; g.GyroOverride=true; }
    return rotation.Length();
}
public static Vector3D RotationError(MatrixD current,MatrixD desired)
{
    // Quaternion log: retains a usable axis at 180 degrees (cross-only does not).
    QuaternionD a=QuaternionD.CreateFromRotationMatrix(current), b=QuaternionD.CreateFromRotationMatrix(desired);
    QuaternionD q=b*QuaternionD.Conjugate(a); if(q.W<0) q=new QuaternionD(-q.X,-q.Y,-q.Z,-q.W);
    Vector3D axis=new Vector3D(q.X,q.Y,q.Z); double len=axis.Length();
    return len<1e-8?Vector3D.Zero:axis/len*(2*Math.Atan2(len,q.W));
}
public static Vector3D Unit(Vector3D v,Vector3D fallback) { double n=v.Length(); return n<1e-8?fallback:v/n; }
public static Vector3D Limit(Vector3D v,double max) { double n=v.Length(); return n>max?v*(max/n):v; }
public static bool Finite(Vector3D v) { return !double.IsNaN(v.X)&&!double.IsNaN(v.Y)&&!double.IsNaN(v.Z)&&!double.IsInfinity(v.X)&&!double.IsInfinity(v.Y)&&!double.IsInfinity(v.Z); }
public static bool ValidPose(MatrixD m)
{ return Finite(m.Translation)&&Finite(m.Forward)&&Finite(m.Up)&&Math.Abs(m.Forward.LengthSquared()-1)<.01&&Math.Abs(m.Up.LengthSquared()-1)<.01&&Math.Abs(Vector3D.Dot(m.Forward,m.Up))<.01; }
void WatchProgress(bool wanted)
{
    Vector3D p=rc.GetPosition();
    // Count only consecutive movement requests; radio/obstacle/attitude waits are not a jam.
    if(!wanted) { ResetProgress(); return; }
    if(!progressArmed || now-progressSample>1 || now<progressSample)
    { progressArmed=true; lastProgress=p; progressAt=now; }
    progressSample=now;
    if(Vector3D.Distance(p,lastProgress)>.5) { lastProgress=p; progressAt=now; }
    else if(now-progressAt>15)
    {
        double thrust=0, actual=0; int working=0, total=0;
        foreach(var t in thrusters) if(Live(t))
        { total++; if(t.IsWorking) working++; thrust=Math.Max(thrust,t.ThrustOverridePercentage); actual+=t.CurrentThrust; }
        string detail="BRAK RUCHU / "+mode+" / 15 s\nCEL "+routeDistance.ToString("0.0")+
            " m / V "+rc.GetShipVelocities().LinearVelocity.Length().ToString("0.00")+
            " / ZAD "+commandSpeed.ToString("0.00")+" m/s\nOVR "+(thrust*100).ToString("0")+
            "% / CIAG "+(actual/1000).ToString("0.0")+" kN\nSILNIKI "+working+"/"+total+" / RC "+(rc.ControlThrusters?"ON":"OFF")+" / dock = ponow";
        Halt(detail);
    }
}
void ResetProgress()
{
    progressArmed=false; progressSample=-1; progressAt=now;
    lastProgress=Own(rc)?rc.GetPosition():Me.GetPosition();
}
bool ObstacleAlong(Vector3D delta,double range,long port)
{
    if(delta.LengthSquared()<.01)return false;
    Vector3D direction=Vector3D.Normalize(delta);
    Vector3D origin=Face(connector).Translation;
    foreach(var s in sensors) if(Live(s)&&s.IsWorking)
    {
        detections.Clear(); s.DetectedEntities(detections);
        foreach(var hit in detections)
        {
            if(hit.EntityId==Me.CubeGrid.EntityId)continue;
            // The host bounding box includes the port; the camera checks its nearer hull separately.
            if(IsDockHost(hit)) continue;
            var box=hit.BoundingBox; box.Inflate(Me.CubeGrid.GridSize*.5);
            double? distance=box.Intersects(new RayD(origin,direction));
            if(distance.HasValue&&distance.Value<range) return true;
        }
    }
    Vector3D scanTo=origin+direction*Math.Min(60,range+2);
    foreach(var c in cameras) if(Live(c)&&c.IsWorking&&c.CanScan(scanTo))
    {
        var hit=c.Raycast(scanTo);
        if(hit.IsEmpty() || hit.EntityId==Me.CubeGrid.EntityId) continue;
        if(!hit.HitPosition.HasValue) return true;
        double along=Vector3D.Dot(hit.HitPosition.Value-origin,direction);
        if(along>=0 && along<range-(IsDockHost(hit)?1:.1)) return true;
        break;
    }
    return false;
}
bool IsDockHost(MyDetectedEntityInfo hit)
{
    if(hit.Type!=MyDetectedEntityType.SmallGrid && hit.Type!=MyDetectedEntityType.LargeGrid) return false;
    if(offer.Grid!=0) return hit.EntityId==offer.Grid;
    var box=hit.BoundingBox; box.Inflate(1);
    return box.Contains(offer.Pose.Translation)!=ContainmentType.Disjoint;
}

static readonly Color Cyan=new Color(45,220,245), Green=new Color(65,245,145), Amber=new Color(255,195,40), Red=new Color(255,75,70), Dim=new Color(145,163,174), Panel=new Color(13,20,25);
void Draw()
{
    hudFrame++;
    for(int si=0;si<screens.Count;si++)
    {
        if(!Own(screenOwners[si])) continue;
        var s=screens[si];
        s.ContentType=ContentType.SCRIPT; s.Script=""; s.ScriptBackgroundColor=Color.Black;
        RectangleF r=new RectangleF((s.TextureSize-s.SurfaceSize)/2,s.SurfaceSize);
        using(var f=s.DrawFrame())
        {
            if(hudFrame%2==1) f.Add(new MySprite());
            // Native sprites, genuine readings; no scrolling or simulated locks.
            if(screenViews[si]=="AMMO") HudAmmo(f,s,r);
            else if(screenViews[si]=="ENERGIA") HudEnergy(f,s,r);
            else if(screenViews[si]=="PB" || !Commander) HudCompact(f,s,r);
            else HudTarget(f,s,r);
        }
    }
}
void Header(MySpriteDrawFrame f,IMyTextSurface s,RectangleF r,string title,Color c)
{
    Box(f,r.Center.X,r.Y+r.Height*.015f,r.Width*.94f,Math.Max(2,r.Height*.006f),c);
    Label(f,s,r,title,.39f,.065f,.68f,.067f,c);
    bool linked=Commander ? now-peers[0].Heard<RadioTimeout || now-peers[1].Heard<RadioTimeout : now-hostHeard<RadioTimeout;
    for(int i=0;i<3;i++)
    { float h=r.Height*(.018f+i*.014f); Box(f,r.X+r.Width*(.85f+i*.035f),r.Y+r.Height*.09f-h/2,r.Width*.022f,h,linked?Green:Dim); }
    if(!linked) Label(f,s,r,"X",.89f,.06f,.12f,.07f,Red);
    Rule(f,r,.12f);
}
void Rule(MySpriteDrawFrame f,RectangleF r,float y)
{ Box(f,r.Center.X,r.Y+r.Height*y,r.Width*.92f,Math.Max(1,r.Height*.003f),new Color(40,66,76)); }
void HudTarget(MySpriteDrawFrame f,IMyTextSurface s,RectangleF r)
{
    bool contact=targetId!=0 && now-targetHeard<=TargetTimeout, fresh=contact && now-targetHeard<=RadioTimeout;
    Color c=fresh?Red:contact?Amber:Cyan;
    Header(f,s,r,"ESKADRA / NAMIERZANIE",Cyan);
    Label(f,s,r,contact?CleanName(targetName):"NAMIERZ CEL KAMERA",.5f,.185f,.91f,.07f,Color.White);
    float x=r.X+r.Width*.19f,y=r.Y+r.Height*.325f,w=r.Width*.18f,h=r.Height*.18f;
    for(int sign=-1;sign<=1;sign+=2)
    {
        Box(f,x+sign*w/2,y-h/2,w*.26f,2,c); Box(f,x+sign*w/2,y+h/2,w*.26f,2,c);
        Box(f,x+sign*w*.62f,y-h*.35f,2,h*.3f,c); Box(f,x+sign*w*.62f,y+h*.35f,2,h*.3f,c);
    }
    Box(f,x,y,w*.18f,2,c); Box(f,x,y,2,h*.18f,c);
    if(contact) Sprite(f,"Circle",x,y,w*.055f,w*.055f,c);
    double distance=contact?Vector3D.Distance(Me.GetPosition(),targetPosition+targetVelocity*Math.Min(TargetTimeout,now-targetHeard)):0;
    Label(f,s,r,contact?Distance(distance):"BRAK CELU",.65f,.30f,.58f,.115f,contact?Color.White:Dim);
    double relative=Own(rc)?(targetVelocity-rc.GetShipVelocities().LinearVelocity).Length():0;
    Label(f,s,r,contact?"V WZGL. "+relative.ToString("0.0")+" m/s":"skan / atak / patrol / dock",.65f,.40f,.60f,.046f,Dim);
    Label(f,s,r,contact?(fresh?"POTWIERDZONY":"PREDYKCJA")+" / "+Math.Max(0,now-targetHeard).ToString("0.0")+" s":cameraStatus,.5f,.49f,.92f,.055f,c);
    Label(f,s,r,contact?targetSource:(autoScan?"AUTO SKAN WL / BEZ AUTO ATAKU":"AUTO SKAN WYL"),.5f,.55f,.90f,.043f,Dim);
    Rule(f,r,.60f);
    for(int i=0;i<2;i++) DroneCard(f,s,new RectangleF(r.X+r.Width*(i==0?.035f:.515f),r.Y+r.Height*.625f,r.Width*.45f,r.Height*.29f),i);
    Label(f,s,r,"RADIO "+Distance(antennaRange)+(radioLimited?" / LIMIT":"")+"   "+FlightLabel(status),.5f,.96f,.93f,.038f,radioLimited?Amber:Dim);
}
void DroneCard(MySpriteDrawFrame f,IMyTextSurface s,RectangleF r,int i)
{
    var p=peers[i]; bool fresh=now-p.Heard<RadioTimeout, report=fresh && now-p.ContactAt<RadioTimeout;
    bool seen=report && targetId!=0 && p.Observed==targetId && now-p.ObservedAt<RadioTimeout;
    Color c=!fresh?Red:seen?Green:Cyan;
    Box(f,r.Center.X,r.Center.Y,r.Width,r.Height,Panel);
    Label(f,s,r,"D"+(i+1)+" / "+(!fresh?"BRAK RADIA":p.Docked?"W DOKU":FlightLabel(p.State)),.5f,.13f,.92f,.19f,c);
    Label(f,s,r,seen?"KAMERA: CEL OK":report && p.AiEnemy!=0?"AI: WROG / CEL WLASNY":fresh?"KAMERA: BRAK POTW.":"OSTATNI "+Age(now-p.Heard),.5f,.40f,.92f,.16f,seen?Green:Amber);
    Label(f,s,r,!fresh?"--":report?Distance(p.Radius)+" / "+Distance(Vector3D.Distance(Me.GetPosition(),p.Position)):"BRAK TELEMETRII 0.2",.5f,.64f,.9f,.16f,Dim);
    Label(f,s,r,fresh?"BAT "+Percent(p.Battery)+" / H2 "+Percent(p.Hydrogen):"OCZEKIWANIE",.5f,.86f,.91f,.16f,fresh?Level(p.Battery):Dim);
}
static string FlightLabel(string value)
{
    string v=(value??"").ToUpperInvariant();
    if(v.Contains("STOP")||v.Contains("ROZKAZ"))return "STOP";
    if(v.Contains("SERWIS")||v.Contains("LADUJE"))return "SERWIS";
    if(v.Contains("WYLOT"))return "WYLOT";
    if(v.Contains("DOLOT"))return "DOLOT";
    if(v.Contains("DOK")||v.Contains("PORT")||v.Contains("WRACAM"))return "DOK";
    if(v.Contains("ATAK")||v.Contains("AI"))return "ATAK";
    if(v.Contains("PATROL")||v.Contains("ESKORTA"))return "PATROL";
    return v.Length>17?v.Substring(0,17):v;
}
void HudAmmo(MySpriteDrawFrame f,IMyTextSurface s,RectangleF r)
{
    Header(f,s,r,"AMUNICJA",Amber);
    int working=0; foreach(var g in guns) if(Live(g) && g.IsWorking) working++;
    Label(f,s,r,"BRON SPRAWNA "+working+" / "+guns.Count,.5f,.18f,.91f,.063f,working>0?Green:Amber);
    int count=Math.Min(12,ammoKeys.Count), cols=count>6?2:1, rows=Math.Max(1,(count+cols-1)/cols);
    if(count==0)
    { Label(f,s,r,"BRAK",.5f,.43f,.9f,.17f,Red); Label(f,s,r,"MAGAZYNKOW W INVENTORY",.5f,.58f,.92f,.068f,Amber); }
    for(int i=0;i<count;i++)
    {
        int col=i/rows,row=i%rows;
        RectangleF cell=new RectangleF(r.X+r.Width*(.035f+col*.48f),r.Y+r.Height*(.24f+.60f*row/rows),r.Width*(cols==1?.93f:.45f),r.Height*.60f/rows);
        Box(f,cell.Center.X,cell.Center.Y,cell.Width,cell.Height*.92f,Panel);
        string key=ammoKeys[i]; float icon=Math.Min(cell.Height*.68f,cell.Width*.12f);
        Sprite(f,"MyObjectBuilder_AmmoMagazine/"+key,cell.X+cell.Width*.08f,cell.Center.Y,icon,icon,Color.White);
        Label(f,s,cell,AmmoName(key),.43f,.5f,.54f,.45f,Color.White);
        Label(f,s,cell,ammo[key].ToString("#,0",Inv),.86f,.5f,.24f,.56f,Amber);
    }
    Rule(f,r,.875f);
    Label(f,s,r,"ZAPAS MAGAZYNKOW / WLASNY GRID",.5f,.915f,.92f,.044f,Dim);
    Label(f,s,r,ammoKeys.Count>12?"+ "+(ammoKeys.Count-12)+" TYP. W INVENTORY":"NIE OBEJMUJE POCISKOW W KOMORZE",.5f,.96f,.92f,.038f,Dim);
}
static string AmmoName(string s)
{
    switch(s) {
        case "NATO_25x184mm":return "GATLING"; case "Missile200mm":return "RAKIETY";
        case "AutocannonClip":return "AUTOCANNON"; case "MediumCalibreAmmo":return "ASSAULT";
        case "LargeCalibreAmmo":return "ARTILLERY"; case "SmallRailgunAmmo":return "RAILGUN S"; case "LargeRailgunAmmo":return "RAILGUN L";
        case "NATO_5p56x45mm":return "5.56 mm";
    } return s.Length>17?s.Substring(0,16)+"~":s;
}
void HudEnergy(MySpriteDrawFrame f,IMyTextSurface s,RectangleF r)
{
    Header(f,s,r,"ENERGIA / H2",Cyan);
    Label(f,s,r,"BATERIE",.5f,.18f,.9f,.06f,Dim);
    BatteryIcon(f,s,new RectangleF(r.X+r.Width*.09f,r.Y+r.Height*.23f,r.Width*.79f,r.Height*.20f),battery,powerIn>powerOut+.0005);
    Label(f,s,r,stored.ToString("0.00")+" / "+capacity.ToString("0.00")+" MWh",.5f,.48f,.9f,.055f,Color.White);
    Label(f,s,r,"WEJSCIE",.25f,.565f,.44f,.045f,Dim); Label(f,s,r,"WYJSCIE",.75f,.565f,.44f,.045f,Dim);
    Label(f,s,r,Power(powerIn),.25f,.63f,.44f,.073f,Green); Label(f,s,r,Power(powerOut),.75f,.63f,.44f,.073f,Amber);
    Rule(f,r,.70f);
    Sprite(f,"IconHydrogen",r.X+r.Width*.13f,r.Y+r.Height*.79f,r.Width*.12f,r.Width*.12f,Cyan);
    Label(f,s,r,Percent(hydrogen),.44f,.79f,.40f,.115f,hydrogen<0?Dim:Level(hydrogen));
    Label(f,s,r,hydrogen<0?"BRAK H2":(h2Litres/1000).ToString("0.0")+" kL",.79f,.79f,.31f,.055f,Dim);
    float fill=(float)MathHelper.Clamp(hydrogen,0,1)*r.Width*.86f;
    Box(f,r.Center.X,r.Y+r.Height*.89f,r.Width*.86f,r.Height*.018f,Panel);
    if(fill>0)Box(f,r.X+r.Width*.07f+fill/2,r.Y+r.Height*.89f,fill,r.Height*.018f,Cyan);
    Label(f,s,r,Connected()?"W DOKU / RECHARGE":powerIn>powerOut+.0005?"LADOWANIE":powerOut>powerIn+.0005?"ROZLADOWANIE":"BILANS STABILNY",.5f,.96f,.92f,.044f,Connected()?Green:Dim);
}
void HudCompact(MySpriteDrawFrame f,IMyTextSurface s,RectangleF r)
{
    Header(f,s,r,Commander?"ESKADRA / MAIN":"ESKADRA / D"+slot,Cyan);
    Label(f,s,r,FlightLabel(status),.5f,.23f,.90f,.11f,mode==Mode.Hold?Amber:Green);
    BatteryIcon(f,s,new RectangleF(r.X+r.Width*.13f,r.Y+r.Height*.32f,r.Width*.70f,r.Height*.14f),battery,powerIn>powerOut+.0005);
    Label(f,s,r,"RADIO "+Distance(antennaRange),.5f,.55f,.90f,.08f,Cyan);
    Label(f,s,r,radioLimited?"ANTENA: BRAK / LIMIT ZASIEGU":radioInfo,.5f,.65f,.90f,.06f,extendedRadio||radioLimited?Amber:Green);
    Label(f,s,r,cameraStatus,.5f,.76f,.90f,.055f,Color.White);
    Label(f,s,r,"H2 "+Percent(hydrogen)+" / KAM "+cameras.Count,.5f,.86f,.90f,.06f,Dim);
    Label(f,s,r,problem.Length>0?problem:"PB ID "+Me.EntityId,.5f,.96f,.92f,.042f,problem.Length>0?Red:Dim);
}
void BatteryIcon(MySpriteDrawFrame f,IMyTextSurface s,RectangleF r,double ratio,bool charging)
{
    float edge=Math.Max(2,Math.Min(r.Width,r.Height)*.055f);
    RoundBox(f,r.Center.X,r.Center.Y,r.Width,r.Height,Color.White);
    Box(f,r.Right+edge*1.6f,r.Center.Y,edge*3.2f,r.Height*.42f,Color.White);
    RoundBox(f,r.Center.X,r.Center.Y,r.Width-edge*2,r.Height-edge*2,Color.Black);
    float width=(float)MathHelper.Clamp(ratio,0,1)*(r.Width-edge*4);
    if(width>0)Box(f,r.X+edge*2+width/2,r.Center.Y,width,r.Height-edge*4,Level(ratio));
    if(charging && width>edge*2)
    { float at=(float)(now%2/2)*(width-edge); Box(f,r.X+edge*2+at,r.Center.Y,edge,r.Height-edge*4,new Color(210,255,230)); }
    RoundBox(f,r.Center.X,r.Center.Y,r.Width*.42f,r.Height*.70f,Color.Black);
    Label(f,s,r,Percent(ratio),.5f,.5f,.39f,.58f,Color.White);
}
void RoundBox(MySpriteDrawFrame f,float x,float y,float w,float h,Color c)
{
    float d=Math.Min(h*.25f,w*.1f);
    Box(f,x,y,w-d,h,c); Box(f,x,y,w,h-d,c);
    for(int sx=-1;sx<=1;sx+=2)for(int sy=-1;sy<=1;sy+=2) Sprite(f,"Circle",x+sx*(w-d)/2,y+sy*(h-d)/2,d,d,c);
}
static Color Level(double value) { return value<0?Dim:value>.5?Green:value>.25?Amber:Red; }
static string Percent(double value) { return value<0?"--":(value*100).ToString("0")+"%"; }
static string Distance(double value) { return value>=1000?(value/1000).ToString("0.0")+" km":value.ToString("0")+" m"; }
static string Age(double seconds) { return seconds>=999?"--":seconds.ToString("0")+" s"; }
static string Power(double mw) { return mw>=1?mw.ToString("0.00")+" MW":(mw*1000).ToString("0")+" kW"; }
void Label(MySpriteDrawFrame f,IMyTextSurface s,RectangleF r,string value,float x,float y,float w,float h,Color color)
{
    textBuffer.Clear(); textBuffer.Append(value); Vector2 size=s.MeasureStringInPixels(textBuffer,"White",1);
    if(size.X<=0||size.Y<=0)return;
    float scale=Math.Min(r.Width*w/size.X,r.Height*h/size.Y);
    f.Add(new MySprite(SpriteType.TEXT,value,new Vector2(r.X+r.Width*x,r.Y+r.Height*y-size.Y*scale/2),null,color,"White",TextAlignment.CENTER,scale));
}
void Sprite(MySpriteDrawFrame f,string sprite,float x,float y,float w,float h,Color c)
{ f.Add(new MySprite(SpriteType.TEXTURE,sprite,new Vector2(x,y),new Vector2(w,h),c)); }
void Box(MySpriteDrawFrame f,float x,float y,float w,float h,Color c)
{ Sprite(f,"SquareSimple",x,y,w,h,c); }
