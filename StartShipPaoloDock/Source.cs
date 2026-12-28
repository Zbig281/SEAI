// ------- CONFIG -------
// SEAI DOK 1.1 / osobne rezerwacje dla Minerka i spawarek WelderPaoloDock
static readonly bool DockLcd = true;
const string DockLcdTag = "[SEAI] DOK"; // LCD na gridzie matki; bez dodatkowych komend
const double SunDelay = 5;             // s after the pilot's last input before the ship turns to the sun
const double TurnRate = 0.25;          // rad/s, fastest turn to the sun
static readonly double GyroAccel = 0.6; // rad/s2: gyro power follows the mass so that the ship speeds up its turns this hard, by hand too; more = sharper, 0 = the power is left alone
const double ProbeDeg = 25;            // tilt of the test turns that find the sun
const double SunRetrySec = 120;        // in a shadow: try again after this long (then 2x, up to 10 min)
static readonly bool GyroControl = true; // switches the gyros on when the ship is free or somebody sits at the controls, and takes off Override set by hand; Ignore in the name keeps a gyro out
const double AttitudeSign = -1;        // SE gyro override polarity; 1 if the ship turns away
const double GravityLimit = 0.05;      // m/s2: in more natural gravity than this the ship is never turned
static readonly bool GenControl = true; // O2/H2 generator: on when a tank type is below GenOnPct and there is ice, off when full
const double GenOnPct = 0.30, GenOffPct = 0.98;
const double GenMinBat = 0.15;         // battery below this: generator off, unless O2 is below O2Alarm
static readonly bool ReactorControl = true; // reactors: on when the solar panels give less than the ship uses and the batteries are below ReactorOn, off at ReactorOff or when the panels are enough again
const double ReactorOn = 0.40, ReactorOff = 0.70;
const double H2Alarm = 0.15, O2Alarm = 0.15, BatAlarm = 0.20;
const double StopReserve = 1.5;        // alarm when H2 is below the need for a full stop x this
static readonly bool CabinControl = true; // pilot sits down: doors close, then air vents fill the cabin; stands up: vents pump the oxygen out
const double CabinDelay = 2;           // s after standing up before the oxygen is pumped out
static readonly bool BottleControl = true; // H2 / O2 bottles from the containers go to the tanks and wait there full; Recompile and refresh turn on Auto-Refill in the tanks
static readonly bool AwayControl = true; // nobody in the seats and in the sensor: lights, ore detectors, LCD panels and the kitchen off, top to the sun; undone when somebody comes back
const double AwayDelay = 30;           // s without anybody before that
const double EcoOff = 0.20, EcoOn = 0.40; // nobody aboard: refineries and assemblers work on; without uranium in the reactor they stop at this battery level and start again at EcoOn
static readonly bool AwayFlee = true;  // nobody aboard: AI Move blocks on, so that the AI Defensive block can fly the ship away from enemies; off when somebody comes back
const double SensorMargin = 2.5;       // m: people this close to the ship count as aboard
static readonly bool NearControl = true; // no turning to the sun while a small ship flies near (a miner that wants to dock)
const double NearMargin = 20;          // m around the ship; Recompile and refresh set the range of the sensor to this
const double NearSec = 120;            // s without a move: that ship is parked, turn again
static readonly bool DronePort = true; // welder drone: gives it a free connector by itself and does not turn the ship while it docks; Ignore in the name keeps a connector out
const string DroneChannel = "PaoloWelder";   // the same text as Channel in the script of the drone
static readonly bool DockPort = true;  // other ships: each one that asks on DockChannel gets a free connector too (docs/dock-protocol.md)
const string DockChannel = "PaoloDock";
const int DockClients = 16; // wspolny kanal; statki rozrozniane po ID konektora i PB
const float DroneRange = 2000;         // m, the antenna gets at least this range when there is a port for the drone
static readonly bool StockControl = true; // assemblers with an empty queue make the components that are missing most, as far as the ingots go
// One set of components. The ship keeps as many sets as fit into StockShare of its cargo containers, StockSets at most (one set = 2.4 m3, 4.5 t, so 22 t at most). 0 or removed = not made.
const string StockList = "SteelPlate=100, InteriorPlate=40, Construction=60, SmallTube=20, LargeTube=10, MetalGrid=20, Motor=15, Computer=30, Display=5, BulletproofGlass=10, Girder=10, PowerCell=10, SolarCell=8, Detector=2, RadioCommunication=2, Thrust=0, Medical=0, Superconductor=0, Reactor=20, GravityGenerator=0, Explosives=0";
static readonly bool UnloadControl = true; // products of refineries and assemblers, and ingots made by survival kits, go to the containers, so that they never fill up: once a minute, from half full every 10 s
const double StockSets = 5, StockShare = 0.10;
// Cockpit screen for each view, -1 = none (OpenCockpitLarge: 0 middle, 1 top left, 2 top right, 3 bottom left, 4 bottom right)
const int ScrFlight = 0, ScrEnergy = 1, ScrSun = 2, ScrGas = 4, ScrFarm = 3;
// Slow screens, drawn once per SlowSec to spare the server; a new alarm shows at once. The cockpit is slow too while nobody sits in it.
static readonly bool PbScreen = true;      // big screen of this programmable block: state of the ship and its damaged blocks
static readonly bool KitchenScreen = true; // food processor: the pantry
static readonly bool KitScreen = true;     // survival kit: supplies of the ship
const int SlowSec = 30;
const string IgnoreTag = "Ignore";     // generators, reactors, gyros, doors, air vents, tanks, sensors, machines, lights, AI Move blocks, survival kit screens and the bottles of containers with this in the name are left alone
// ----------------------
enum Sm { Resume, Probe, Go, Hold, Wait }
IMyShipController _b;
readonly List<IMyShipController> _af = new List<IMyShipController>();
readonly List<IMySolarPanel> _q = new List<IMySolarPanel>();
readonly List<IMyGyro> _g = new List<IMyGyro>();
readonly List<IMyThrust> _bn = new List<IMyThrust>();
readonly List<IMyBatteryBlock> _F = new List<IMyBatteryBlock>();
readonly List<IMyPowerProducer> _aV = new List<IMyPowerProducer>();
readonly List<IMyReactor> _P = new List<IMyReactor>();
readonly List<IMyGasTank> _G = new List<IMyGasTank>();
readonly List<IMyGasGenerator> _H = new List<IMyGasGenerator>();
readonly List<IMyLandingGear> _aW = new List<IMyLandingGear>();
readonly List<IMyShipConnector> _c = new List<IMyShipConnector>();
readonly List<IMyDoor> _I = new List<IMyDoor>();
readonly List<IMyAirVent> _aD = new List<IMyAirVent>();
readonly List<IMyOxygenFarm> _aE = new List<IMyOxygenFarm>();
readonly List<IMySolarFoodGenerator> _Q = new List<IMySolarFoodGenerator>();
readonly List<IMyTerminalBlock> _aF = new List<IMyTerminalBlock>();
readonly HashSet<IMyCubeGrid> _aX = new HashSet<IMyCubeGrid>();
readonly List<IMySensorBlock> _ag = new List<IMySensorBlock>();
readonly List<IMyFunctionalBlock> _J = new List<IMyFunctionalBlock>();
readonly List<IMyAssembler> _m = new List<IMyAssembler>();
readonly List<IMyRefinery> _aG = new List<IMyRefinery>();
readonly List<IMyFlightMovementBlock> _K = new List<IMyFlightMovementBlock>();
readonly List<IMyDefensiveCombatBlock> _L = new List<IMyDefensiveCombatBlock>();
readonly List<IMyTerminalBlock> _aY = new List<IMyTerminalBlock>();
readonly List<IMyTerminalBlock> _ah = new List<IMyTerminalBlock>();
readonly List<IMyTerminalBlock> _V = new List<IMyTerminalBlock>();
readonly List<IMyTerminalBlock> _aH = new List<IMyTerminalBlock>();
readonly List<MyInventoryItem> _e = new List<MyInventoryItem>();
readonly List<string> _h = new List<string>();
readonly StringBuilder _i = new StringBuilder(), _bP = new StringBuilder();
string _ai = "", _bQ = "";
int _aI;
double _a, _ce;
public Program()
{
Runtime.UpdateFrequency = UpdateFrequency.Update10;
Refresh(); AutoRefill(); SensorSetup();
_aj = true; FreeGyros();
var p = (Storage ?? "").Split(';');
double x, y, z, a;
if (p.Length >= 5 && double.TryParse(p[1], out x) && double.TryParse(p[2], out y) && double.TryParse(p[3], out z) && double.TryParse(p[4], out a))
{
_k = p[0] == "1";
Vector3D s = new Vector3D(x, y, z);
if (s.LengthSquared() > 0.5 && a > 0) { _x = Vector3D.Normalize(s); _R = a; _bo = true; }
if (p.Length >= 6 && double.TryParse(p[5], out a) && a > 0) _aZ = a;
if (p.Length >= 10 && double.TryParse(p[7], out x) && double.TryParse(p[8], out y) && double.TryParse(p[9], out z)) { _u = p[6] == "1"; _y = new Vector3D(x, y, z); }
}
if (p.Length >= 13)
{
_r = p[10] == "1"; _W = p[11];
foreach (var s in p[12].Split(',')) { long id; if (long.TryParse(s, out id)) _M.Add(id); }
}
if (p.Length >= 14) foreach (var s in p[13].Split(',')) { long id; if (long.TryParse(s, out id)) _ak.Add(id); }
_al = p.Length >= 15 && p[14] == "1";
}
public void Save()
{
Storage = (_k ? "1" : "0") + ";" + _x.X + ";" + _x.Y + ";" + _x.Z + ";" + _R + ";" + _aZ
+ ";" + (_u ? "1" : "0") + ";" + _y.X + ";" + _y.Y + ";" + _y.Z
+ ";" + (_r ? "1" : "0") + ";" + _W + ";" + string.Join(",", _M) + ";" + string.Join(",", _ak) + ";" + (_al ? "1" : "0");
}
public void Main(string arg, UpdateType u)
{
try { Run(arg); }
catch (Exception) { FreeGyros(); throw; }
}
void Run(string arg)
{
_aI++;
_a += Runtime.TimeSinceLastRun.TotalSeconds;
arg = (arg ?? "").Trim().ToLowerInvariant();
if (arg.Length > 0) Command(arg);
if (_ai.Length == 0 && (_aI % 12 == 0) && KeyBlockGone()) { FreeGyros(); Refresh(); }
else if (_ai.Length > 0 && _a - _ce > 30) Refresh();
bool slow = _aI % 6 == 0 || _bQ.Length == 0;
if (slow) { AwayTick(); FleeTick(); }
DroneTick();
if (_k) AimTick();
if (CabinControl) CabinTick();
if (slow) { AlgaeTick(); Measure(); ReactorTick(); EcoTick(); GyroCheck(); GyroTick(); GenTick(); Alarms(); Draw(); BuildText(); }
else if (arg.Length > 0) BuildText();
Echo(_bQ);
AtcTick();
if (DronePort && _j != 0 && _a - _aT <= 60) Echo("Stary protokol spawarki: " + DroneText());
if (DockPort && _f.Count > 0) Echo(DockText());
Echo("Runtime " + Runtime.LastRunTimeMs.ToString("0.000") + " ms, instr " + Runtime.CurrentInstructionCount);
}
string _bp = "";
void Command(string arg)
{
arg = arg.Replace('\u00f3', 'o').Replace('\u0142', 'l').Replace('\u0144', 'n').Replace('\u00f1', 'n').Replace('\u0107', 'c');
_bp = arg;
bool top = arg == "gora", flip = arg == "odwroc";
if (top || flip || arg == "slonce" || arg == "stop") _W = "";
if (flip && _b != null && !_b.Closed) _y = -_b.WorldMatrix.Up;
if (flip || (top || arg == "slonce") && !(_k && _u == top)) { _k = true; _u = top || flip; _bq = -1e9; FreeGyros(); NewSearch(); }
else if (top || arg == "slonce" || arg == "stop") { _k = false; _aj = true; FreeGyros(); _z = ""; }
else if (arg == "refresh") { FreeGyros(); Refresh(); AutoRefill(); SensorSetup(); NewSearch(); }
else _bp += " - nie znam";
}
bool KeyBlockGone()
{
if (_b == null || _b.Closed) return true;
for (int i = 0; i < _q.Count; i++) if (_q[i].Closed) return true;
for (int i = 0; i < _g.Count; i++) if (_g[i].Closed) return true;
return false;
}
void Refresh()
{
_ce = _a; _br = -1e9; _ai = ""; _b = null; _bR = -1e9;
_af.Clear(); _q.Clear(); _g.Clear(); _bn.Clear(); _F.Clear(); _aV.Clear(); _P.Clear(); _G.Clear(); _H.Clear();
_aW.Clear(); _c.Clear(); _I.Clear(); _aD.Clear(); _aE.Clear(); _Q.Clear(); _aF.Clear(); _A.Clear(); _am.Clear(); _ag.Clear(); _J.Clear(); _ah.Clear(); _aY.Clear(); _bS = true; _K.Clear(); _L.Clear(); _m.Clear(); _aG.Clear(); _aX.Clear(); _an.Clear(); _aX.Add(Me.CubeGrid); _V.Clear(); _aH.Clear();
GridTerminalSystem.GetBlocksOfType(_aH, b => b.IsSameConstructAs(Me));
int best = -1;
for (int i = 0; i < _aH.Count; i++)
{
var b = _aH[i];
bool mine = !b.CustomName.Contains(IgnoreTag);
if (b.CubeGrid != null) _aX.Add(b.CubeGrid);
var mb = b as IMyMechanicalConnectionBlock; if (mb != null) _an.Add(mb); if (mb != null && mb.TopGrid != null) _aX.Add(mb.TopGrid);
if (b.HasInventory) _V.Add(b);
var se = b as IMySensorBlock; if (se != null) { if (mine) _ag.Add(se); continue; }
if ((b.BlockDefinition.TypeIdString + b.BlockDefinition.SubtypeId).Contains("SurvivalKit")) { if (mine) _ah.Add(b); continue; }
if (b is IMyAssembler || b is IMyRefinery || b is IMyLightingBlock || b is IMyOreDetector || b is IMyTextPanel)
{
_J.Add((IMyFunctionalBlock)b);
var rf = b as IMyRefinery; if (rf != null) _aG.Add(rf);
var am = b as IMyAssembler;
if (b.BlockDefinition.SubtypeId.Contains("FoodProcessor")) _aY.Add(b); else if (am != null) _m.Add(am);
continue;
}
var mv = b as IMyFlightMovementBlock; if (mv != null) { _K.Add(mv); continue; }
var df = b as IMyDefensiveCombatBlock; if (df != null) { _L.Add(df); continue; }
var c = b as IMyShipController;
if (c != null)
{
_af.Add(c);
var sp = b as IMyTextSurfaceProvider;
int n = (sp != null ? sp.SurfaceCount : 0) + (c.IsMainCockpit ? 100 : 0);
if (n > best) { best = n; _b = c; }
continue;
}
var pn = b as IMySolarPanel; if (pn != null) _q.Add(pn);
var bat = b as IMyBatteryBlock; if (bat != null) { _F.Add(bat); continue; }
var pr = b as IMyPowerProducer; if (pr != null) { _aV.Add(pr); var re = b as IMyReactor; if (re != null) _P.Add(re); continue; }
var gy = b as IMyGyro; if (gy != null) { if (mine) _g.Add(gy); continue; }
var th = b as IMyThrust; if (th != null) { _bn.Add(th); continue; }
var tk = b as IMyGasTank; if (tk != null) { _G.Add(tk); continue; }
var gn = b as IMyGasGenerator; if (gn != null) { if (mine) _H.Add(gn); continue; }
var lg = b as IMyLandingGear; if (lg != null) { _aW.Add(lg); continue; }
var cn = b as IMyShipConnector; if (cn != null) { _c.Add(cn); continue; }
var dr = b as IMyDoor; if (dr != null) { if (mine) _I.Add(dr); continue; }
var av = b as IMyAirVent; if (av != null) { if (mine) _aD.Add(av); continue; }
var of = b as IMyOxygenFarm; if (of != null) { _aE.Add(of); continue; }
IMySolarFoodGenerator fg;
if (b is IMyFunctionalBlock && b.Components != null && b.Components.TryGet<IMySolarFoodGenerator>(out fg) && fg != null) { _Q.Add(fg); _aF.Add(b); }
}
_S.RemoveAll(d => !_I.Contains(d));
if (DronePort || DockPort) DroneRadio();
if (_b == null) _ai += "brak kokpitu\n";
if (_q.Count == 0) _ai += "brak paneli\n";
if (_g.Count == 0) _ai += "brak zyroskopu\n";
}
bool _k, _aj, _bo;
bool _u;
Vector3D _y;
Sm _ao;
Vector3D _x, _bs, _bT;
double _R = 1;
double _bq = -1e9, _bU, _bt, _bV, _a0 = SunRetrySec, _a1 = -1;
double _aZ = 1, _N;
Vector3D _cf;
bool _aJ;
int _aK, _ap, _aL;
string _z = "";
readonly Vector3D[] _X = new Vector3D[4];
readonly double[] _aq = new double[4];
IMySolarPanel Panel()
{
for (int i = 0; i < _q.Count; i++) if (Ours(_q[i]) && _q[i].IsFunctional) return _q[i];
return null;
}
double Light(Vector3D n)
{
double r = 0;
for (int i = 0; i < _q.Count; i++)
{
var p = _q[i];
if (!Ours(p) || !p.IsFunctional || Math.Abs(Vector3D.Dot(p.WorldMatrix.Forward, n)) < 0.99) continue;
r = Math.Max(r, p.MaxOutput / RatedMW(p));
}
return r;
}
static double RatedMW(IMySolarPanel p)
{
double mw = p.CubeGrid.GridSizeEnum == MyCubeSize.Large ? 0.16 : 0.04;
return p.BlockDefinition.SubtypeId.Contains("Corner") ? mw / 2 : mw;
}
string Blocked()
{
if (_b == null || _b.Closed) return "brak kokpitu";
if (Panel() == null) return "brak paneli";
bool gyro = false;
for (int i = 0; i < _g.Count; i++) if (Ours(_g[i]) && _g[i].IsWorking) gyro = true;
if (!gyro) return "brak zyroskopu";
if (_b.GetNaturalGravity().Length() > GravityLimit) return "grawitacja";
if (Fleeing()) return "leci blok AI";
string h = Held();
return h.Length > 0 || !_bW && !DroneStays() ? h : "podlatuje maly statek";
}
string Held()
{
for (int i = 0; i < _aW.Count; i++) if (Ours(_aW[i]) && _aW[i].IsLocked) return "podwozie trzyma";
return Docked();
}
readonly List<IMyShipConnector> _bu = new List<IMyShipConnector>();
readonly List<IMyLandingGear> _bv = new List<IMyLandingGear>();
double _br = -1e9;
string Docked()
{
bool any = false;
for (int i = 0; i < _c.Count; i++) if (Ours(_c[i]) && _c[i].Status == MyShipConnectorStatus.Connected) any = true;
if (!any) { _br = -1e9; return ""; }
if (_a - _br > 5)
{
_br = _a;
GridTerminalSystem.GetBlocksOfType(_bu, b => !b.IsSameConstructAs(Me));
GridTerminalSystem.GetBlocksOfType(_bv, b => !b.IsSameConstructAs(Me));
}
for (int i = 0; i < _c.Count; i++)
{
if (!Ours(_c[i]) || _c[i].Status != MyShipConnectorStatus.Connected) continue;
var o = _c[i].OtherConnector;
if (!Small(o) || !_bu.Contains(o)) return "zadokowany";
}
for (int i = 0; i < _bu.Count; i++)
{
var c = _bu[i];
if (c.Closed || c.Status != MyShipConnectorStatus.Connected) continue;
var o = c.OtherConnector;
if (!Small(c) || o == null || !o.IsSameConstructAs(Me)) return "maly statek tez zadokowany";
}
for (int i = 0; i < _bv.Count; i++) if (!_bv[i].Closed && _bv[i].IsLocked) return "podwozie malego statku trzyma";
return "";
}
bool Small(IMyShipConnector o)
{
return o != null && !o.CubeGrid.IsStatic && o.CubeGrid.GridSizeEnum == MyCubeSize.Small && Me.CubeGrid.GridSizeEnum == MyCubeSize.Large;
}
bool PilotInput()
{
for (int i = 0; i < _af.Count; i++)
{
var c = _af[i];
if (c.Closed || !c.IsUnderControl) continue;
if (c.RotationIndicator.LengthSquared() > 1e-4 || Math.Abs(c.RollIndicator) > 0.01 || c.MoveIndicator.LengthSquared() > 1e-4) return true;
}
return false;
}
void NewSearch()
{
_ao = Sm.Resume; _ap = _aL = 0; _N = 0; _aJ = false; _a0 = SunRetrySec; _bU = _a;
}
void AimTick()
{
string why = Blocked();
bool input = why.Length == 0 && PilotInput();
if (why.Length > 0 || input) { _bq = _a; NewSearch(); }
if (why.Length > 0 || input || _a - _bq < SunDelay)
{
FreeGyros();
_z = why.Length > 0 ? why : "sterujesz Ty";
return;
}
Vector3D n = Panel().WorldMatrix.Forward;
if (_bT == Vector3D.Zero || Angle(n, _bT) > 0.01) { _bT = n; _bU = _a; }
bool still = _a - _bU > 2.5;
switch (_ao)
{
case Sm.Resume:
_z = "start";
if (_bo) Go(_x, n); else StartProbe(n);
break;
case Sm.Probe:
_z = "szukam " + (_aK + 1) + "/4";
if (TooLong()) break;
if (Turn(n, _X[_aK]) > 0.03 || !still) break;
_X[_aK] = n; _aq[_aK] = Light(n);
_bt = _a;
if (++_aK >= 4) Solve(n);
break;
case Sm.Go:
_z = "obracam";
if (TooLong()) break;
if (Turn(n, _bs) > 0.03 || !still) break;
Arrived(n);
break;
case Sm.Hold:
_z = _u ? "gora do slonca" : "na sloncu";
if (Angle(n, _bs) > 0.05) { Go(_bs, n); break; }
if (Light(n) >= _R * 0.92) _a1 = -1;
else if (_a1 < 0) _a1 = _a;
else if (_a - _a1 > 5) StartProbe(n);
break;
case Sm.Wait:
_z = _cg + ", proba za " + Math.Max(0, _bV - _a).ToString("0") + " s";
if (_a >= _bV) { _ap = _aL = 0; _N = 0; _aJ = false; _ao = Sm.Resume; }
break;
}
}
void Arrived(Vector3D n)
{
double r = Light(n);
if (_aJ) { Settle(n, r); return; }
bool exact = Math.Abs(r - _R) <= _R * 0.015;
if (!exact && (_ap < 2 || r < _R * 0.9)) { Retry(n, n); return; }
if (r > _N) { _N = r; _cf = n; }
if (_N < _aZ * 0.8 && _aL < 2)
{
_aL++; _ap = 0;
Vector3D a = Vector3D.CalculatePerpendicularVector(n);
StartProbe(_aL == 1 ? a : Vector3D.Cross(n, a));
return;
}
if (r < _N * 0.95) { Back(n); return; }
Settle(n, r);
}
void Back(Vector3D n) { _aJ = true; _x = _cf; _R = _N; _ap = 2; Go(_x, n); }
void Dark(Vector3D n) { if (_N > 0 && !_aJ) Back(n); else WaitFor("cien"); }
void Settle(Vector3D n, double r)
{
if (r < 0.02) { WaitFor("cien"); return; }
Vector3D up = _b.WorldMatrix.Up;
if (_y == Vector3D.Zero) { if (_u) _y = Vector3D.Dot(n, up) < 0 ? -n : n; }
else if (r >= _aZ * 0.8) _y = Vector3D.Dot(n, _y) < 0 ? -n : n;
_aZ = Math.Max(_N, r); _R = r; _x = n; _N = 0; _aL = 0; _aJ = false;
_ao = Sm.Hold; _ap = 0; _a0 = SunRetrySec; _a1 = -1; FreeGyros();
}
Vector3D Want(Vector3D s, Vector3D n)
{
double d = _u && _y != Vector3D.Zero ? Vector3D.Dot(s, _y) * Vector3D.Dot(n, _b.WorldMatrix.Up) : Vector3D.Dot(s, n);
return d < 0 ? -s : s;
}
void Go(Vector3D s, Vector3D n)
{
_bs = Want(s, n);
_bt = _a; _ao = Sm.Go;
}
void StartProbe(Vector3D n)
{
Vector3D a = Vector3D.CalculatePerpendicularVector(n), b = Vector3D.Cross(n, a);
double c = Math.Cos(MathHelper.ToRadians(ProbeDeg)), s = Math.Sin(MathHelper.ToRadians(ProbeDeg));
_X[0] = n;
for (int i = 0; i < 3; i++)
{
double w = Math.PI * 2 / 3 * i;
_X[i + 1] = n * c + (a * Math.Cos(w) + b * Math.Sin(w)) * s;
}
_aK = 0; _bt = _a; _ao = Sm.Probe;
}
bool TooLong()
{
if (_a - _bt < 60) return false;
WaitFor("statek sie nie obraca");
return true;
}
void WaitFor(string why)
{
FreeGyros();
_cg = why; _ao = Sm.Wait; _bV = _a + _a0;
_a0 = Math.Min(600, _a0 * 2);
}
string _cg = "";
void Retry(Vector3D n, Vector3D from)
{
if (++_ap >= 3) Dark(n); else StartProbe(from);
}
void Solve(Vector3D n)
{
double top = 0, xx = 1e-9, xy = 0, xz = 0, yy = 1e-9, yz = 0, zz = 1e-9;
for (int i = 0; i < 4; i++)
{
var p = _X[i]; top = Math.Max(top, _aq[i]);
xx += p.X * p.X; xy += p.X * p.Y; xz += p.X * p.Z; yy += p.Y * p.Y; yz += p.Y * p.Z; zz += p.Z * p.Z;
}
if (top < 0.02) { Dark(n); return; }
double c0 = yy * zz - yz * yz, c1 = xz * yz - xy * zz, c2 = xy * yz - xz * yy;
double e1 = xx * zz - xz * xz, e2 = xy * xz - xx * yz, g2 = xx * yy - xy * xy;
double det = xx * c0 + xy * c1 + xz * c2, best = double.MaxValue;
Vector3D sun = Vector3D.Zero;
for (int m = 0; m < 8 && det > 1e-6; m++)
{
Vector3D q = Vector3D.Zero;
for (int i = 0; i < 4; i++) q += _X[i] * (i > 0 && (m >> (i - 1) & 1) == 1 ? -_aq[i] : _aq[i]);
Vector3D s = new Vector3D(c0 * q.X + c1 * q.Y + c2 * q.Z, c1 * q.X + e1 * q.Y + e2 * q.Z, c2 * q.X + e2 * q.Y + g2 * q.Z) / det;
double err = 0;
for (int i = 0; i < 4; i++) { double d = Math.Abs(Vector3D.Dot(_X[i], s)) - _aq[i]; err += d * d; }
if (err < best) { best = err; sun = s; }
}
double len = sun.Length();
if (len < top * 0.97 || Math.Sqrt(best / 4) > 0.02 * len)
{
int k = 0;
for (int i = 1; i < 4; i++) if (_aq[i] > _aq[k]) k = i;
Retry(n, _X[k]);
return;
}
_x = sun / len; _R = len; _bo = true;
Go(_x, n);
}
static double Angle(Vector3D a, Vector3D b) { return Math.Atan2(Vector3D.Cross(a, b).Length(), Vector3D.Dot(a, b)); }
double Turn(Vector3D n, Vector3D t)
{
Vector3D ax = Vector3D.Cross(n, t);
double ang = Angle(n, t), l = ax.Length();
if (l < 0.05 && ang > 1)
{
Vector3D f = _b.WorldMatrix.Forward;
if (Math.Abs(Vector3D.Dot(f, n)) > 0.9) f = _b.WorldMatrix.Right;
ax = f - n * Vector3D.Dot(f, n); l = ax.Length();
}
Vector3D w = l > 1e-6 ? ax / l * (Math.Min(TurnRate, ang) * AttitudeSign) : Vector3D.Zero;
_aj = true;
for (int i = 0; i < _g.Count; i++)
{
var g = _g[i];
if (!Ours(g)) { if (_bw.Remove(g) && !g.Closed) Free(g); continue; }
_bw.Add(g);
Vector3D v = Vector3D.TransformNormal(w, MatrixD.Transpose(g.WorldMatrix));
if (!g.GyroOverride) g.GyroOverride = true;
g.Pitch = (float)v.X; g.Yaw = (float)v.Y; g.Roll = (float)v.Z;
}
return ang;
}
double _bx = -1;
void GyroTick()
{
_bx = -1;
if (GyroAccel <= 0 || _ar <= 0 || _b == null || _b.Closed) return;
double nm = 0;
for (int i = 0; i < _g.Count; i++)
{
var g = _g[i];
if (!Ours(g) || !g.IsWorking) continue;
bool pro = g.BlockDefinition.SubtypeId.Contains("Prototech");
nm += g.CubeGrid.GridSizeEnum == MyCubeSize.Large ? (pro ? 201.6e6 : 33.6e6) : (pro ? 4.48e6 : 0.448e6);
}
if (nm <= 0) return;
var cg = Me.CubeGrid;
double len = ((cg.Max - cg.Min).AbsMax() + 1) * cg.GridSize;
double want = MathHelper.Clamp(GyroAccel * _ar * len * len / 28 / nm, 0.01, 1);
for (int i = 0; i < _g.Count; i++)
{
var g = _g[i];
if (!Ours(g)) continue;
if (Math.Abs(g.GyroPower - want) > want * 0.05) g.GyroPower = (float)want;
if (g.IsWorking) _bx = g.GyroPower;
}
}
readonly HashSet<IMyGyro> _bw = new HashSet<IMyGyro>();
void FreeGyros()
{
if (!_aj) return;
_aj = false;
for (int i = 0; i < _g.Count; i++)
if (Ours(_g[i]) || _bw.Contains(_g[i]) && !_g[i].Closed) Free(_g[i]);
_bw.Clear();
}
void Free(IMyGyro g) { g.Pitch = g.Yaw = g.Roll = 0; g.GyroOverride = false; }
void GyroCheck()
{
if (!GyroControl) return;
bool need = _as > 0 || Held().Length == 0;
for (int i = 0; i < _g.Count; i++)
{
var g = _g[i];
if (!Ours(g) || g.CustomName.Contains(IgnoreTag)) continue;
if (need && !g.Enabled) g.Enabled = true;
if (!_aj && g.GyroOverride) Free(g);
}
}
double _s = -1, _aM, _aN, _T, _Y, _B, _bX;
double _l = -1, _n = -1, _Z  , _C, _aO, _bR = -1e9;
double _aP, _D;
double _by, _bY;
double _ar, _aQ, _bz, _a2, _a3, _at = -1;
bool _aa, _bA;
double _ch, _ci;
int _bB, _a4, _a5;
long _cj;
readonly Queue<double> _au = new Queue<double>(), _bC = new Queue<double>();
readonly double[] _ab = new double[6], _bD = new double[6];
static double H2Flow(IMyThrust t)
{
string s = t.BlockDefinition.SubtypeId;
if (!s.Contains("Hydrogen")) return 0;
bool big = s.Contains("LargeHydrogen");
return (t.CubeGrid.GridSizeEnum == MyCubeSize.Large ? (big ? 7.5 : 1.25) : (big ? 0.6 : 0.125)) / 0.001556;
}
void Measure()
{
double stored = 0, bin = 0, bout = 0; long set = 0; _aN = 0; _bB = _a4 = _a5 = 0;
for (int i = 0; i < _F.Count; i++)
{
var b = _F[i];
if (!Ours(b)) continue;
if (!b.IsWorking) _bB = 2;
if (!b.IsFunctional) continue;
set = set * 31 + b.EntityId;
stored += b.CurrentStoredPower; _aN += b.MaxStoredPower; bin += b.CurrentInput; bout += b.CurrentOutput;
}
_T = bin * 0.8 - bout;
if (set != _cj) { _cj = set; _au.Clear(); _bC.Clear(); }
_au.Enqueue(_a); _bC.Enqueue(stored);
while (_au.Count > 31) { _au.Dequeue(); _bC.Dequeue(); }
if (_au.Count >= 6 && _a - _au.Peek() > 4) _T = (stored - _bC.Peek()) * 3600 / (_a - _au.Peek());
_aM = stored; _s = _aN > 0 ? stored / _aN : -1;
_B = bout - bin;
for (int i = 0; i < _aV.Count; i++) if (Ours(_aV[i])) _B += _aV[i].CurrentOutput;
_B = Math.Max(0, _B);
_Y = 0;
for (int i = 0; i < _q.Count; i++) if (Ours(_q[i])) _Y += _q[i].MaxOutput;
var pn = Panel();
_bX = pn != null ? Light(pn.WorldMatrix.Forward) : 0;
double co = 0, fo = 0, ch = 0, fh = 0; _Z = _by = _bY = 0;
for (int i = 0; i < _G.Count; i++)
{
var t = _G[i];
if (t.Closed) continue;
bool hy = t.BlockDefinition.SubtypeId.Contains("Hydrogen");
int st = !t.IsWorking ? 2 : t.Stockpile ? 1 : 0;
if (hy) _a4 = Math.Max(_a4, st); else _a5 = Math.Max(_a5, st);
if (!t.IsFunctional) continue;
if (hy) { ch += t.Capacity; fh += t.Capacity * t.FilledRatio; if (!t.Stockpile && t.IsWorking) _Z += t.Capacity * t.FilledRatio; }
else { co += t.Capacity; fo += t.Capacity * t.FilledRatio; if (t.IsWorking) { _by += t.Capacity; _bY += t.Capacity * (1 - t.FilledRatio); } }
}
_l = co > 0 ? fo / co : -1; _n = ch > 0 ? fh / ch : -1; _ci = fo; _ch = fh;
if (_a - _bR >= 10) { _bR = _a; UnloadTick(); CountItems(true); CargoTick(); StockTick(); }
else if (_bZ) CountItems(false);
_bZ = false;
StopTick();
}
void CountItems(bool moveBottles)
{
_C = _aO = _aP = _D = _a6 = _a7 = 0;
_aR.Clear(); _a8.Clear();
for (int i = 0; i < _V.Count; i++)
{
var b = _V[i];
if (!Ours(b)) continue;
bool asm = b is IMyAssembler, feeds = !asm || _m.Contains((IMyAssembler)b);
for (int k = 0; k < b.InventoryCount; k++)
{
_e.Clear();
b.GetInventory(k).GetItems(_e);
for (int j = 0; j < _e.Count; j++)
{
string s = _e[j].Type.SubtypeId;
if (s == "Ice") _C += (double)_e[j].Amount;
else if (s == "Algae") _aO += (double)_e[j].Amount;
else if (s == "HydrogenBottle" || s == "OxygenBottle")
{
double n = (double)_e[j].Amount;
if (b is IMyGasTank) { _a6 += n; continue; }
_a7 += n;
if (moveBottles && BottleControl && b is IMyCargoContainer && !b.CustomName.Contains(IgnoreTag)) { _b0.Add(b.GetInventory(k)); _a9.Add(_e[j]); }
}
else if (_e[j].Type.TypeId.EndsWith("_Component")) Add(_aR, s, (double)_e[j].Amount);
else if (_e[j].Type.TypeId.EndsWith("_Ingot")) { if (feeds) Add(_a8, s, (double)_e[j].Amount); }
else if (_e[j].Type.TypeId.EndsWith("ConsumableItem"))
{
double fd = Food(s);
if (fd > 0) { _aP += (double)_e[j].Amount; _D += fd * (double)_e[j].Amount; }
}
}
}
}
for (int i = 0; i < _a9.Count; i++)
if (ToTank(_b0[i], _a9[i])) { double n = (double)_a9[i].Amount; _a7 -= n; _a6 += n; }
_a9.Clear(); _b0.Clear();
}
double _a6, _a7;
readonly List<IMyInventory> _b0 = new List<IMyInventory>();
readonly List<MyInventoryItem> _a9 = new List<MyInventoryItem>();
void AutoRefill()
{
for (int i = 0; BottleControl && i < _G.Count; i++)
if (!_G[i].Closed && !_G[i].CustomName.Contains(IgnoreTag)) _G[i].AutoRefillBottles = true;
}
bool ToTank(IMyInventory from, MyInventoryItem it)
{
bool h = it.Type.SubtypeId == "HydrogenBottle";
IMyInventory to = null; double most = 0;
for (int i = 0; i < _G.Count; i++)
{
var t = _G[i];
if (t.Closed || !t.IsWorking || !t.AutoRefillBottles || t.FilledRatio <= most || t.CustomName.Contains(IgnoreTag) || t.BlockDefinition.SubtypeId.Contains("Hydrogen") != h) continue;
var v = t.GetInventory(0);
if (v == null || !v.CanItemsBeAdded(it.Amount, it.Type) || !from.CanTransferItemTo(v, it.Type)) continue;
to = v; most = t.FilledRatio;
}
return to != null && from.TransferItemTo(to, it);
}
class Recipe { public string Name; public MyDefinitionId Bp; public double Set; public string[] Ing; public double[] Kg; public bool Tried; }
const string Recipes = "SteelPlate SteelPlate 3 Iron 21|InteriorPlate InteriorPlate 5 Iron 3|Construction ConstructionComponent 2 Iron 8|SmallTube SmallTube 2 Iron 5|LargeTube LargeTube 38 Iron 30"
+ "|MetalGrid MetalGrid 15 Iron 12 Nickel 5 Cobalt 3|Motor MotorComponent 8 Iron 20 Nickel 5|Computer ComputerComponent 1 Iron 0.5 Silicon 0.2|Display Display 6 Iron 1 Silicon 5|BulletproofGlass BulletproofGlass 8 Silicon 15"
+ "|Girder GirderComponent 2 Iron 6|PowerCell PowerCell 40 Iron 10 Silicon 1 Nickel 2|SolarCell SolarCell 12 Nickel 3 Silicon 6|Detector DetectorComponent 6 Iron 5 Nickel 15|RadioCommunication RadioCommunicationComponent 70 Iron 8 Silicon 1"
+ "|Thrust ThrustComponent 10 Iron 30 Cobalt 10 Gold 1 Platinum 0.4|Medical MedicalComponent 160 Iron 60 Nickel 70 Silver 20|Superconductor Superconductor 8 Iron 10 Gold 2|Reactor ReactorComponent 8 Stone 20 Iron 15 Silver 5"
+ "|GravityGenerator GravityGeneratorComponent 200 Iron 600 Cobalt 220 Silver 5 Gold 10|Explosives ExplosivesComponent 1 Silicon 0.5 Magnesium 2";
readonly List<Recipe> _v = new List<Recipe>();
double _b1;
double _bE, _b2;
readonly Dictionary<string, double> _aR = new Dictionary<string, double>(), _a8 = new Dictionary<string, double>();
readonly List<MyProductionItem> _o = new List<MyProductionItem>();
readonly Dictionary<long, string> _ba = new Dictionary<long, string>();
readonly Dictionary<long, double> _ck = new Dictionary<long, double>();
string _E = "", _O = "";
static void Add(Dictionary<string, double> d, string k, double v) { double o; d.TryGetValue(k, out o); d[k] = o + v; }
static double Get(Dictionary<string, double> d, string k) { double o; d.TryGetValue(k, out o); return o; }
static double Num(string s) { double v; double.TryParse(s, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out v); return v; }
void ReadRecipes()
{
var want = new Dictionary<string, double>();
foreach (var e in StockList.Split(',')) { var q = e.Split('='); if (q.Length == 2) want[q[0].Trim()] = Num(q[1]); }
foreach (var line in Recipes.Split('|'))
{
var q = line.Split(' ');
MyDefinitionId id;
if (!MyDefinitionId.TryParse("MyObjectBuilder_BlueprintDefinition/" + q[1], out id)) continue;
int n = (q.Length - 3) / 2;
var c = new Recipe { Name = q[0], Bp = id, Set = Math.Max(0, Get(want, q[0])), Ing = new string[n], Kg = new double[n] };
for (int i = 0; i < n; i++) { c.Ing[i] = q[3 + i * 2]; c.Kg[i] = Num(q[4 + i * 2]); }
_v.Add(c);
_b1 += c.Set * Num(q[2]) / 1000;
}
}
void StockTick()
{
_E = _O = "";
if (!StockControl || _m.Count == 0) return;
if (_v.Count == 0) ReadRecipes();
if (_b1 <= 0) return;
double sets = Math.Min(StockSets, _bE * StockShare / _b1);
string why = _b2 >= _bE * 0.9 ? "ladownie pelne" : _s >= 0 && _s < BatAlarm ? "slaba bateria" : "";
for (int i = 0; i < _v.Count; i++) _v[i].Tried = false;
for (int i = 0; i < _m.Count; i++)
{
if (!Ours(_m[i])) continue;
_o.Clear(); _m[i].GetQueue(_o);
for (int q = 0; q < _o.Count && _m[i].Mode == MyAssemblerMode.Assembly; q++)
{
var c = Find(_o[q].BlueprintId);
if (c == null) continue;
Add(_aR, c.Name, (double)_o[q].Amount);
for (int k = 0; k < c.Ing.Length; k++) Add(_a8, c.Ing[k], -c.Kg[k] * (double)_o[q].Amount);
}
}
bool idle = false, works = false;
for (int i = 0; i < _m.Count; i++)
{
var a = _m[i];
bool on = Ours(a) && a.IsWorking && !a.CustomName.Contains(IgnoreTag) && a.Mode == MyAssemblerMode.Assembly;
if (!on || a.Repeating || a.CooperativeMode) { _ba.Remove(a.EntityId); continue; }
works = true;
_o.Clear(); a.GetQueue(_o);
if (_o.Count == 0)
{
_ba.Remove(a.EntityId);
if (why.Length > 0) { idle = true; continue; }
Plan(a, sets);
a.GetQueue(_o);
}
if (_o.Count > 0) Stuck(a);
if (_o.Count == 0) idle = true;
else if (_E.Length == 0) { var c = Find(_o[0].BlueprintId); _E = (c != null ? c.Name : _o[0].BlueprintId.SubtypeName) + " x" + ((double)_o[0].Amount).ToString("0"); }
}
double low = 1; string first = "";
for (int i = 0; i < _v.Count; i++)
{
double f = Fill(_v[i], sets);
if (f < low) { low = f; first = _v[i].Name; }
}
if (_E.Length == 0) _E = !works ? "assembler nie pracuje" : why.Length > 0 ? "stoi, " + why : idle && _O.Length > 0 ? "stoi, brak surowca" : low >= Enough ? "zapas pelny" : "stoi, assembler nie umie zrobic reszty";
if (first.Length > 0) _E += ", najmniej: " + first + " " + Pct(low);
}
const double Enough = 0.95;
Recipe Find(MyDefinitionId id)
{
for (int i = 0; i < _v.Count; i++) if (_v[i].Bp == id) return _v[i];
return null;
}
double Fill(Recipe c, double sets) { double t = Math.Floor(c.Set * sets); return t < 1 ? 1 : Get(_aR, c.Name) / t; }
void Plan(IMyAssembler a, double sets)
{
for (int k = 0; k < 3; )
{
Recipe c = null; double low = Enough;
for (int i = 0; i < _v.Count; i++)
{
var q = _v[i];
if (q.Tried) continue;
double f = Fill(q, sets);
if (f < low && a.CanUseBlueprint(q.Bp)) { low = f; c = q; }
}
if (c == null) return;
c.Tried = true;
double t = Math.Floor(c.Set * sets), n = Math.Min(Math.Ceiling(t / 4), Math.Ceiling(t - Get(_aR, c.Name)));
string lack = "";
for (int i = 0; i < c.Ing.Length; i++)
{
double can = Math.Floor(Get(_a8, c.Ing[i]) / 2 / c.Kg[i]);
if (can < 1) lack = c.Ing[i];
n = Math.Min(n, can);
}
if (n < 1) { if (!_O.Contains(lack)) _O += (_O.Length > 0 ? ", " : "") + lack + " (" + c.Name + ")"; continue; }
a.AddQueueItem(c.Bp, n);
Add(_aR, c.Name, n);
for (int i = 0; i < c.Ing.Length; i++) Add(_a8, c.Ing[i], -c.Kg[i] * n);
k++;
}
}
void Stuck(IMyAssembler a)
{
var q = _o[0];
string now = q.ItemId + " " + q.Amount + " " + a.CurrentProgress, was;
if (!_ba.TryGetValue(a.EntityId, out was) || was != now) { _ba[a.EntityId] = now; _ck[a.EntityId] = _a; return; }
if (_a - _ck[a.EntityId] < 120) return;
var c = Find(q.BlueprintId);
_E = "assembler stoi na " + (c != null ? c.Name : q.BlueprintId.SubtypeName) + ", sprawdz sztabki i kolejke";
}
void CargoTick()
{
_bE = _b2 = 0;
for (int i = 0; i < _V.Count; i++)
{
var b = _V[i] as IMyCargoContainer;
if (b == null || !Ours(b)) continue;
_bE += (double)b.GetInventory(0).MaxVolume; _b2 += (double)b.GetInventory(0).CurrentVolume;
}
}
readonly HashSet<long> _bF = new HashSet<long>();
readonly HashSet<IMyInventory> _b3 = new HashSet<IMyInventory>();
int _cy;
string _av = "";
void UnloadTick()
{
_av = "";
if (!UnloadControl) return;
bool minute = _cy++ % 6 == 0;
for (int i = 0; i < _aG.Count; i++) if (Ours(_aG[i])) Unload(_aG[i], _aG[i].OutputInventory, minute);
for (int i = 0; i < _ah.Count; i++)
{
var a = _ah[i] as IMyAssembler;
if (a != null && Ours(a) && a.Mode == MyAssemblerMode.Assembly) Unload(a, a.OutputInventory, minute, true);
}
for (int i = 0; i < _m.Count; i++)
if (Ours(_m[i]) && _m[i].Mode == MyAssemblerMode.Assembly) Unload(_m[i], _m[i].OutputInventory, minute);
}
void Unload(IMyTerminalBlock from, IMyInventory o, bool minute, bool ingots = false)
{
if (o == null || from.CustomName.Contains(IgnoreTag)) return;
_e.Clear(); o.GetItems(_e);
if (ingots) for (int j = _e.Count - 1; j >= 0; j--) if (!_e[j].Type.TypeId.EndsWith("_Ingot")) _e.RemoveAt(j);
if (_e.Count == 0) { _bF.Remove(from.EntityId); return; }
if (minute || (double)o.CurrentVolume >= (double)o.MaxVolume * 0.5)
{
bool left = false;
for (int j = _e.Count - 1; j >= 0; j--) if (!Move(o, _e[j])) left = true;
if (left) _bF.Add(from.EntityId); else _bF.Remove(from.EntityId);
}
if (_bF.Contains(from.EntityId)) _av += (_av.Length > 0 ? ", " : "") + from.CustomName;
}
bool Move(IMyInventory o, MyInventoryItem it)
{
string kind = it.Type.TypeId.EndsWith("_Ingot") ? "Ingot" : "Component";
_b3.Clear();
while (true)
{
VRage.MyFixedPoint bit = (VRage.MyFixedPoint)Math.Min(kind == "Ingot" ? 0.01 : 1, (double)it.Amount);
IMyInventory to = null; double most = 0;
for (int i = 0; i < _V.Count; i++)
{
var b = _V[i] as IMyCargoContainer;
if (b == null || !Ours(b) || b.CustomName.Contains(IgnoreTag)) continue;
var v = b.GetInventory(0);
double free = (double)(v.MaxVolume - v.CurrentVolume) + (b.CustomName.Contains(kind) ? 1e6 : 0);
if (free <= most || _b3.Contains(v) || !v.CanItemsBeAdded(bit, it.Type) || !o.CanTransferItemTo(v, it.Type)) continue;
to = v; most = free;
}
if (to == null) return false;
_b3.Add(to);
o.TransferItemTo(to, it);
var rest = o.GetItemByID(it.ItemId);
if (rest == null) return true;
it = rest.Value;
}
}
static double Food(string s)
{
switch (s)
{
case "Fruit": case "Mushrooms": return 0.06;
case "Vegetables": return 0.051;
case "MammalMeatCooked": return 0.18;
case "InsectMeatCooked": return 0.141;
case "MealPack_ExpiredSlop": return 0;
case "MealPack_KelpCrisp": return 0.0801;
case "MealPack_Hardtack": return 0.15;
case "MealPack_FruitBar": return 0.18;
case "MealPack_GardenSlaw": return 0.219;
case "MealPack_RedPellets": return 0.231;
case "MealPack_Chili": case "MealPack_FoodPaste": return 0.3;
case "MealPack_Flatbread": return 0.339;
case "MealPack_Ramen": return 0.36;
case "MealPack_FruitPastry": return 0.399;
case "MealPack_VeggieBurger": return 0.459;
case "MealPack_GreenPellets": case "MealPack_Curry": return 0.48;
case "MealPack_Dumplings": return 0.51;
case "MealPack_SynthLoaf": return 0.54;
case "MealPack_Spaghetti": return 0.711;
case "MealPack_Lasagna": return 0.75;
case "MealPack_Burrito": return 0.891;
case "MealPack_FrontierStew": return 0.939;
case "MealPack_SearedSabiroid": case "MealPack_SteakDinner": return 0.999;
}
return s.StartsWith("MealPack_") ? 1.005 : 0;
}
void StopTick()
{
_bz = _a2 = _a3 = 0; _aa = false; _aQ = 0; _at = -1; _bA = true;
if (_b == null || _b.Closed) return;
_ar = _b.CalculateShipMass().PhysicalMass;
_bA = _b.DampenersOverride;
MatrixD inv = MatrixD.Transpose(_b.WorldMatrix);
Vector3D vw = _b.GetShipVelocities().LinearVelocity;
Vector3D v = Vector3D.TransformNormal(vw, inv), g = Vector3D.TransformNormal(_b.GetNaturalGravity(), inv);
_aQ = vw.Length();
for (int i = 0; i < 6; i++) _ab[i] = _bD[i] = 0;
for (int i = 0; i < _bn.Count; i++)
{
var t = _bn[i];
if (t.Closed || !t.IsWorking) continue;
double fl = H2Flow(t);
Vector3D d = Vector3D.TransformNormal(t.WorldMatrix.Backward, inv);
for (int k = 0; k < 3; k++)
{
double c = d.GetDim(k);
if (Math.Abs(c) < 0.9) continue;
int q = k * 2 + (c > 0 ? 0 : 1);
_ab[q] += t.MaxEffectiveThrust; _bD[q] += fl;
}
}
if (_ar <= 0) return;
double m2 = 0;
for (int k = 0; k < 3; k++)
{
double s = v.GetDim(k), a = Math.Abs(s);
if (a < 0.3) continue;
int q = k * 2 + (s > 0 ? 1 : 0);
double dec = _ab[q] / _ar - g.GetDim(k) * Math.Sign(s);
if (_ab[q] <= 0 || dec < 0.05) { _aa = true; continue; }
double sec = a / dec, m = a * sec / 2;
m2 += m * m; _a2 = Math.Max(_a2, sec); _a3 += sec * _bD[q];
}
_bz = Math.Sqrt(m2);
double need = 0;
for (int q = 4; q < 6; q++) if (_ab[q] > 0) need += 100 * _ar / _ab[q] * _bD[q];
if (_n >= 0 && _ab[4] > 0 && _ab[5] > 0 && need > 0) _at = _Z / need;
}
bool _p, _cl, _bG;
string _w = "";
bool _t, _b4;
bool _b5;
double _b6;
double _bH, _ac, _aw, _bb;
string _ax = "";
string Uran() { return _ac > 0 && _ac < 0.1 ? "<0.1 kg" : _ac.ToString("0.0") + " kg"; }
void ReactorTick()
{
bool any = false, lit = false;
_bH = _ac = 0; _b5 = false;
double st = 0, mx = 0;
for (int i = 0; i < _F.Count; i++)
if (Ours(_F[i]) && _F[i].IsWorking && _F[i].ChargeMode != ChargeMode.Recharge) { st += _F[i].CurrentStoredPower; mx += _F[i].MaxStoredPower; }
_b6 = mx > 0 ? st / mx : 0;
for (int i = 0; i < _P.Count; i++)
{
var r = _P[i];
if (!Ours(r) || !r.IsFunctional || r.CustomName.Contains(IgnoreTag)) continue;
any = true; if (r.Enabled) lit = true;
_bH += r.CurrentOutput;
_e.Clear(); r.GetInventory(0).GetItems(_e);
for (int j = 0; j < _e.Count; j++) if (_e[j].Type.SubtypeId == "Uranium") { _ac += (double)_e[j].Amount; if (ReactorControl || r.Enabled) _b5 = true; }
}
if (!any) { _b4 = false; _ax = ""; return; }
if (!ReactorControl) { _t = lit; _ax = "sterowanie reczne"; return; }
if (!_b4) { _b4 = true; _t = lit; _aw = _bb = _a; }
double lvl = _b6;
bool few = _B > _Y;
if (few) _bb = _a;
if (_t ? lvl < ReactorOff : !few || lvl >= ReactorOn) _aw = _a;
bool thin = st * 3600 <= _B * 15;
if (thin) { if (!_t) _aw = _bb = _a; _t = true; }
else if (_t) { if (_a - _aw >= 5 || _a - _bb >= 60) { _t = false; _aw = _a; } }
else if (_a - _aw >= 5) { _t = true; _aw = _bb = _a; }
_ax = _ac <= 0 ? "brak uranu" : lvl <= 0 ? "brak baterii" : thin ? "bateria prawie pusta" : _t ? "pracuje" : !few ? "panele starcza" : "czeka, bateria <" + Pct(ReactorOn);
for (int i = 0; i < _P.Count; i++)
if (Ours(_P[i]) && !_P[i].CustomName.Contains(IgnoreTag) && _P[i].Enabled != _t) _P[i].Enabled = _t;
}
void GenTick()
{
bool any = false, lit = false;
for (int i = 0; i < _H.Count; i++)
if (!_H[i].Closed && _H[i].IsFunctional) { any = true; if (_H[i].Enabled) lit = true; }
if (!any) { _p = false; _w = "brak"; return; }
if (!GenControl) { _p = lit; _w = lit ? "wl" : "wyl"; return; }
if (_l < 0 && _n < 0) { _p = lit; _w = "brak zbiornikow"; return; }
if (!_cl) { _cl = true; _p = lit; }
bool low = _l >= 0 && _l < GenOnPct || _n >= 0 && _n < GenOnPct;
bool full = (_l < 0 || _l >= GenOffPct) && (_n < 0 || _n >= GenOffPct);
_bG = _s >= 0 && _s < GenMinBat + (_bG ? 0.05 : 0) && !(_l >= 0 && _l < O2Alarm);
if (_C <= 0) { _p = false; _w = "brak lodu"; }
else if (_bG) { _p = false; _w = "slaba bateria"; }
else if (full) { _p = false; _w = "pelne"; }
else if (low) _p = true;
if (_p) _w = "pracuje";
else if (_C > 0 && !_bG && !full) _w = "czeka <" + (GenOnPct * 100).ToString("0") + "%";
for (int i = 0; i < _H.Count; i++)
if (!_H[i].Closed && _H[i].Enabled != _p) _H[i].Enabled = _p;
}
bool _r;
double _cm;
string _W = "";
int _bc, _as;
readonly List<long> _M = new List<long>();
readonly HashSet<long> _b7 = new HashSet<long>();
readonly List<MyDetectedEntityInfo> _bI = new List<MyDetectedEntityInfo>();
void SensorSetup()
{
_b8.Clear();
for (int i = 0; (AwayControl || NearControl) && i < _ag.Count; i++)
{
var s = _ag[i]; var m = s.WorldMatrix;
s.DetectPlayers = s.DetectOwner = s.DetectFriendly = true;
if (NearControl) { s.DetectSmallShips = true; s.DetectSubgrids = false; }
_b8[s.EntityId] = new BoundingBoxD(-new Vector3D(Reach(s, m.Left), Reach(s, m.Down), Reach(s, m.Forward)), new Vector3D(Reach(s, m.Right), Reach(s, m.Up), Reach(s, m.Backward)));
double w = NearControl ? Math.Max(NearMargin, SensorMargin) : SensorMargin;
s.LeftExtend = Reach(s, m.Left, w); s.RightExtend = Reach(s, m.Right, w);
s.TopExtend = Reach(s, m.Up, w); s.BottomExtend = Reach(s, m.Down, w);
s.FrontExtend = Reach(s, m.Forward, w); s.BackExtend = Reach(s, m.Backward, w);
}
}
float Reach(IMySensorBlock s, Vector3D d, double margin = SensorMargin)
{
double far = 0;
foreach (var g in _aX)
{
var m = g.WorldMatrix;
double half = (Math.Abs(Vector3D.Dot(m.Right, d)) + Math.Abs(Vector3D.Dot(m.Up, d)) + Math.Abs(Vector3D.Dot(m.Forward, d))) * g.GridSize / 2;
for (int k = 0; k < 8; k++)
{
var c = new Vector3I((k & 1) == 0 ? g.Min.X : g.Max.X, (k & 2) == 0 ? g.Min.Y : g.Max.Y, (k & 4) == 0 ? g.Min.Z : g.Max.Z);
far = Math.Max(far, Vector3D.Dot(g.GridIntegerToWorld(c) - s.GetPosition(), d) + half);
}
}
return (float)MathHelper.Clamp(far + margin, 1, s.MaxRange);
}
bool _bd;
readonly Dictionary<long, BoundingBoxD> _b8 = new Dictionary<long, BoundingBoxD>();
bool _bW;
bool Aboard(IMySensorBlock s, Vector3D p)
{
BoundingBoxD b;
return !_b8.TryGetValue(s.EntityId, out b) || b.Contains(Vector3D.TransformNormal(p - s.GetPosition(), MatrixD.Transpose(s.WorldMatrix))) != ContainmentType.Disjoint;
}
class Guest { public Vector3D Sky, Hull, Com; public double T; public int Run; }
readonly Dictionary<long, Guest> _bJ = new Dictionary<long, Guest>();
readonly List<long> _bK = new List<long>();
void Guests(MyDetectedEntityInfo e)
{
if (_b == null || _b.Closed) return;
MatrixD m = _b.WorldMatrix, inv = MatrixD.Transpose(m);
Vector3D at = _b.GetPosition(), sky = e.Position - _b.CenterOfMass, hull = Vector3D.TransformNormal(e.Position - at, inv), com = Vector3D.TransformNormal(_b.CenterOfMass - at, inv);
Guest g;
bool known = _bJ.TryGetValue(e.EntityId, out g);
if (!known) _bJ[e.EntityId] = g = new Guest();
else g.Sky -= Vector3D.TransformNormal(com - g.Com, m);
g.Com = com;
if (!known || Vector3D.Distance(sky, g.Sky) > 1 && Vector3D.Distance(hull, g.Hull) > 1) { g.Sky = sky; g.Hull = hull; g.T = _a; }
g.Run = _aI;
}
bool Flying()
{
bool fly = false; _bK.Clear();
foreach (var g in _bJ) if (g.Value.Run != _aI) _bK.Add(g.Key); else if (_a - g.Value.T < NearSec) fly = true;
for (int i = 0; i < _bK.Count; i++) _bJ.Remove(_bK[i]);
return fly;
}
void AwayTick()
{
_as = 0; _b7.Clear();
bool dark = false; _bd = false;
for (int i = 0; i < _af.Count; i++) if (Ours(_af[i]) && _af[i].IsUnderControl) _as++;
for (int i = 0; i < _ag.Count; i++)
{
var s = _ag[i];
if (!Ours(s) || !s.IsFunctional || !s.Enabled || s.CustomName.Contains(IgnoreTag)) continue;
if (!s.IsWorking) { if (s.DetectPlayers) dark = true; continue; }
if (s.DetectPlayers) _bd = true;
_bI.Clear(); s.DetectedEntities(_bI);
for (int j = 0; j < _bI.Count; j++)
{
var e = _bI[j];
if (e.Type == MyDetectedEntityType.CharacterHuman && e.Relationship != MyRelationsBetweenPlayerAndBlock.Enemies && Aboard(s, e.Position)) _b7.Add(e.EntityId);
else if (e.Type == MyDetectedEntityType.SmallGrid) Guests(e);
}
}
_bW = Flying() && NearControl || DroneStays();
_bc = _b7.Count;
if (!AwayControl || _bc + _as > 0 || !_bd && !(_r && (dark || Fleeing()))) { _cm = _a; if (_r) Wake(); }
else if (_bd && !_r && _a - _cm >= AwayDelay) Sleep();
}
void Sleep()
{
_r = true; _M.Clear();
for (int i = 0; i < _J.Count; i++)
{
var b = _J[i];
if (!Ours(b) || !b.Enabled || b.CustomName.Contains(IgnoreTag) || Machine(b)) continue;
b.Enabled = false; _M.Add(b.EntityId);
}
_W = "";
if (_k && _u) return;
_W = _k ? "1" : "0";
FreeGyros(); _k = _u = true; _bq = -1e9; NewSearch();
}
bool _al;
bool Machine(IMyFunctionalBlock b) { return b is IMyRefinery || b is IMyAssembler && _m.Contains((IMyAssembler)b); }
void EcoTick()
{
if (!_r) { _al = false; return; }
_al = !_b5 && _b6 < (_al ? EcoOn : EcoOff);
for (int i = 0; i < _J.Count; i++)
{
var b = _J[i];
if (!Ours(b) || !Machine(b)) continue;
if (!_al) { if (_M.Remove(b.EntityId)) b.Enabled = true; }
else if (b.Enabled && !b.CustomName.Contains(IgnoreTag)) { b.Enabled = false; _ba.Remove(b.EntityId); if (!_M.Contains(b.EntityId)) _M.Add(b.EntityId); }
}
}
void Wake()
{
_r = false;
for (int i = 0; i < _J.Count; i++) if (!_J[i].Closed && _M.Contains(_J[i].EntityId)) _J[i].Enabled = true;
_M.Clear();
if (_W == "0") { _k = false; _aj = true; FreeGyros(); _z = ""; }
else if (_W == "1") { FreeGyros(); _u = false; NewSearch(); }
_W = "";
}
readonly List<long> _ak = new List<long>();
void FleeTick()
{
bool want = AwayFlee && _r && Held().Length == 0;
for (int i = 0; i < _K.Count; i++)
{
var m = _K[i];
if (!Ours(m)) continue;
if (m.CustomName.Contains(IgnoreTag)) { _ak.Remove(m.EntityId); continue; }
if (!want) { if (_ak.Contains(m.EntityId)) m.Enabled = false; }
else if (!m.Enabled)
{
m.Enabled = true;
if (!_ak.Contains(m.EntityId)) _ak.Add(m.EntityId);
}
}
if (!want) _ak.Clear();
}
IMyBroadcastListener _bL;
IMyShipConnector _d;
readonly List<IMyMechanicalConnectionBlock> _an = new List<IMyMechanicalConnectionBlock>();
readonly HashSet<IMyCubeGrid> _be = new HashSet<IMyCubeGrid>();
readonly HashSet<long> _aS = new HashSet<long>();
string _ay, _bf = "";
long _cn;
long _j;
double _aT = -1e9, _b9 = -1e9, _ad = -1e9, _bg = -1e9, _az = -1e9, _co = -1e9;
int _aA = -1;
bool _ca;
bool _aB;
double _cp, _cq;
readonly HashSet<IMyCubeGrid> _ae = new HashSet<IMyCubeGrid>();
readonly List<IMyShipConnector> _cr = new List<IMyShipConnector>();
readonly List<IMyMechanicalConnectionBlock> _bh = new List<IMyMechanicalConnectionBlock>();
string _bi = "";
bool DroneAsks() { return DronePort && _d != null && _a - _b9 < 5; }
bool DroneStays()
{
for (int i = 0; i < _f.Count; i++) if (DockAsks(_f[i]) || DockWay(_f[i])) return true;
return DroneAsks() || DronePort && _a - _ad < 5;
}
void DroneTick()
{
if (DockPort) DockTick();
if (!DronePort) return;
if (_bL == null) _bL = IGC.RegisterBroadcastListener(DroneChannel + ".dron");
while (_bL.HasPendingMessage)
{
var q = _bL.AcceptMessage();
if (!(q.Data is MyTuple<long, long, long, int>)) continue;
var d = (MyTuple<long, long, long, int>)q.Data;
bool upgraded = false;
for (int i = 0; i < _f.Count; i++) if (_f[i].Con == d.Item1 && _a - _f[i].Heard < 60) upgraded = true;
if (upgraded) continue;
bool mine = d.Item2 == Me.EntityId;
if (d.Item4 == 8) { if (mine && d.Item1 == _j) _aS.Add(d.Item3); continue; }
if (!mine && d.Item2 != 0 && DroneHost(d.Item1) == null) continue;
if (d.Item1 != _j && _j != 0 && _a - _aT < 30) continue;
if (d.Item1 != _j) _aS.Clear();
_j = d.Item1; _aT = _a;
if (_d == null)
for (int i = 0; i < _c.Count; i++) if (_c[i].EntityId == d.Item3 && DroneFits(_c[i])) DroneGive(_c[i]);
if ((d.Item4 & 4) != 0) _aS.Add(d.Item3);
else if ((d.Item4 & 3) == 1 && DroneHost(d.Item1) == null && _aS.Remove(d.Item3)) _az = -1e9;
_ad = mine && (d.Item4 & 2) != 0 ? _a : -1e9;
_ca = mine && (d.Item4 & 3) != 0;
if (mine && (d.Item4 & 2) != 0)
for (int i = 0; i < _c.Count; i++) if (_c[i].EntityId == d.Item3 && !_c[i].Closed && Ours(_c[i])) DroneGive(_c[i]);
if (mine && (d.Item4 & 1) != 0 && _d != null && _d.EntityId == d.Item3) _b9 = _a;
AtcReceive(d.Item1, d.Item4, mine);
}
if (_j == 0 || _a - _aT > 60) return;
DronePick();
if (_d == null || _d.Closed)
{
if (_a - _ad > 5 && !_ca || _a - _bg < 0.2) return;
_bg = _a;
IGC.SendBroadcastMessage(DroneChannel + ".port", NoPort());
AtcTransmit(_j, true, null, false, false, "brak portu");
return;
}
if (!DroneAsks() && _a - _bg < 1) return;
_bg = _a;
_bi = BaseNo(_d);
bool works = _d.IsWorking && (DroneFits(_d) || DroneHost(_j) != null), ok = DroneAsks() && _bi.Length == 0;
if (ok && works && !DockTurn(_j, _a - _ad < 5)) { ok = false; _bi = "inny statek dokuje"; }
DroneGuests();
IGC.SendBroadcastMessage(DroneChannel + ".port", PortMsg(_d, DroneHull(_d.CubeGrid), ok, works, _aB, _cp, _cq));
AtcTransmit(_j, true, _d, ok, works, _bi);
}
MyTuple<MatrixD, Vector3D, Vector3D, Vector3D, double, MyTuple<bool, bool, long, long, long, Vector3D>> NoPort()
{
return new MyTuple<MatrixD, Vector3D, Vector3D, Vector3D, double, MyTuple<bool, bool, long, long, long, Vector3D>>(MatrixD.Identity, Vector3D.Zero, Vector3D.Zero, Vector3D.Zero, 0,
new MyTuple<bool, bool, long, long, long, Vector3D>(false, false, 0, 0, Me.EntityId, new Vector3D(1e9, -1e9, 0)));
}
string BaseNo(IMyShipConnector port)
{
bool pit = _b != null && !_b.Closed && _b.IsFunctional;
return !pit ? "brak sprawnego kokpitu" : port.CubeGrid != _b.CubeGrid ? "connector i kokpit musza byc na tym samym gridzie" : PilotInput() ? "sterujesz statkiem"
: Fleeing() ? "leci blok AI" : !_bW ? "czekam na prosbe statku" : "";
}
MyTuple<MatrixD, Vector3D, Vector3D, Vector3D, double, MyTuple<bool, bool, long, long, long, Vector3D>> PortMsg(IMyShipConnector port, BoundingSphereD hull, bool held, bool works, bool shut, double b0, double b1)
{
MatrixD m = DroneFace(port);
Vector3D w = Vector3D.Zero, v = port.CubeGrid.LinearVelocity;
if (_b != null && !_b.Closed && _b.IsFunctional && port.CubeGrid == _b.CubeGrid)
{
var sv = _b.GetShipVelocities();
w = sv.AngularVelocity;
v = sv.LinearVelocity + w.Cross(m.Translation - _b.CenterOfMass);
}
var oc = port.Status == MyShipConnectorStatus.Connected ? port.OtherConnector : null;
return new MyTuple<MatrixD, Vector3D, Vector3D, Vector3D, double, MyTuple<bool, bool, long, long, long, Vector3D>>(m, v, w, hull.Center, hull.Radius,
new MyTuple<bool, bool, long, long, long, Vector3D>(held, works, port.EntityId, oc != null ? oc.EntityId : 0, Me.EntityId, shut ? new Vector3D(b0, b1, 0) : new Vector3D(1e9, -1e9, 0)));
}
void DronePick()
{
var host = DroneHost(_j);
if (host != null) { DroneGive(host); _aS.Add(host.EntityId); }
bool bad = _d == null || host == null && (!DroneFits(_d) || DroneTaken(_d));
if (_d != null && !_d.Closed && (DroneGuests() || _az < 0 || _ca && _a - _az > 3))
{
_az = _a; _aB = !DroneClear(_d, out _cp, out _cq);
}
if (host != null || _d != null && !_d.Closed && _a - _ad < 20 || !bad && !(_aB && DroneAsks())) { _aA = -1; _ay = null; return; }
if (_aA < 0) { if (_a - _co < 5) return; _aA = 0; _bf = ""; }
if (_aA >= _c.Count) { _aA = -1; _co = _a; _ay = _bf; return; }
var c = _c[_aA++];
double b0, b1;
string no = DroneBad(c);
if (no == null || c == _d && (no.Length > 0 || DroneTaken(c))) return;
if (no.Length > 0) _bf += ", " + c.CustomName + no;
else if (DroneTaken(c)) _bf += ", " + c.CustomName + " zajety";
else if (!DroneClear(c, out b0, out b1)) _bf += ", " + c.CustomName + " ma zasloniety wylot " + Math.Max(0, b0).ToString("0") + " m od portu";
else { DroneGive(c); _aB = false; _aA = -1; _az = _a; }
}
void DroneGive(IMyShipConnector c)
{
if (c == _d) return;
_aB = false;
_ay = null;
_d = c; _b9 = _bg = _az = -1e9;
}
IMyShipConnector DroneHost(long con)
{
for (int i = 0; i < _c.Count; i++)
{
var c = _c[i];
if (c.Closed || c.Status != MyShipConnectorStatus.Connected) continue;
var o = c.OtherConnector;
if (o != null && o.EntityId == con && Ours(c)) return c;
}
return null;
}
bool DroneTaken(IMyShipConnector c)
{
for (int i = 0; i < _f.Count; i++) if (_f[i].P == c && (DockWants(_f[i]) || DockWay(_f[i]))) return true;
if (c.Status != MyShipConnectorStatus.Connected) return false;
var o = c.OtherConnector;
return o == null || o.EntityId != _j;
}
bool DroneFits(IMyShipConnector c) { return DroneBad(c) == ""; }
string DroneBad(IMyShipConnector c)
{
if (c.Closed || !Ours(c) || c.CustomName.Contains(IgnoreTag)) return null;
if (c.CubeGrid.GridSizeEnum != MyCubeSize.Large || c.BlockDefinition.SubtypeId.EndsWith("Small")) return null;
if (c.CubeGrid != (_b != null && !_b.Closed ? _b.CubeGrid : Me.CubeGrid)) return " jest na innym gridzie niz kokpit";
return !c.IsFunctional ? " uszkodzony" : !c.IsWorking ? " wylaczony albo bez pradu" : c.ThrowOut ? " wyrzuca przedmioty" : "";
}
MatrixD DroneFace(IMyShipConnector c)
{
MatrixD m = c.WorldMatrix;
Vector3I f = Base6Directions.GetIntVector(c.Orientation.Forward), size = c.Max - c.Min + Vector3I.One;
m.Translation += m.Forward * (Math.Abs(f.X * size.X + f.Y * size.Y + f.Z * size.Z) * c.CubeGrid.GridSize * 0.5);
return m;
}
BoundingSphereD DroneHull(IMyCubeGrid g, IMyCubeGrid self = null, IMyCubeGrid more = null)
{
DroneParts();
var hull = g.WorldVolume;
foreach (var o in _be) if (o.IsSameConstructAs(g)) { var b = o.WorldVolume; hull.Radius = Math.Max(hull.Radius, Vector3D.Distance(hull.Center, b.Center) + b.Radius); }
if (more != null) { var b = more.WorldVolume; hull.Radius = Math.Max(hull.Radius, Vector3D.Distance(hull.Center, b.Center) + b.Radius); }
foreach (var o in _ae) { if (IsPart(o, self)) continue; var b = o.WorldVolume; hull.Radius = Math.Max(hull.Radius, Vector3D.Distance(hull.Center, b.Center) + b.Radius); }
return hull;
}
bool IsPart(IMyCubeGrid o, IMyCubeGrid ship) { return ship != null && (o == ship || o.IsSameConstructAs(ship)); }
void DroneParts()
{
_be.Clear();
for (int i = 0; i < _an.Count; i++)
{
if (_an[i].Closed) continue;
_be.Add(_an[i].CubeGrid);
if (_an[i].TopGrid != null) _be.Add(_an[i].TopGrid);
}
}
long DroneSig()
{
long sig = _j;
for (int k = 0; k < 2; k++)
{
var l = k == 0 ? _c : _cr;
for (int i = 0; i < l.Count; i++)
{
if (l[i].Closed || l[i].Status != MyShipConnectorStatus.Connected) continue;
var o = l[i].OtherConnector;
sig = sig * 31 + i + (o != null ? o.EntityId : 1);
}
sig = sig * 31 + 7;
}
for (int i = 0; i < _bh.Count; i++)
sig = sig * 31 + (_bh[i].Closed || _bh[i].TopGrid == null ? 1 : _bh[i].TopGrid.EntityId);
return sig;
}
bool DroneGuests()
{
if (DroneSig() == _cn) return false;
_ae.Clear();
for (int i = 0; i < _c.Count; i++)
{
if (_c[i].Closed || _c[i].Status != MyShipConnectorStatus.Connected) continue;
var o = _c[i].OtherConnector;
if (o != null && o.EntityId != _j && !o.IsSameConstructAs(Me)) _ae.Add(o.CubeGrid);
}
var con = _cr;
var mech = _bh;
GridTerminalSystem.GetBlocksOfType(con, b => !b.IsSameConstructAs(Me));
GridTerminalSystem.GetBlocksOfType(mech, b => !b.IsSameConstructAs(Me));
IMyShipConnector drone = null;
for (int i = 0; i < con.Count; i++) if (con[i].EntityId == _j) drone = con[i];
for (int i = 0; i < con.Count; i++)
{
if (drone != null && con[i].IsSameConstructAs(drone)) continue;
_ae.Add(con[i].CubeGrid);
var o = con[i].Status == MyShipConnectorStatus.Connected ? con[i].OtherConnector : null;
if (o != null && o.EntityId != _j && !o.IsSameConstructAs(Me) && (drone == null || !o.IsSameConstructAs(drone))) _ae.Add(o.CubeGrid);
}
for (int i = 0; i < mech.Count; i++)
if (drone == null || !mech[i].IsSameConstructAs(drone)) { _ae.Add(mech[i].CubeGrid); if (mech[i].TopGrid != null) _ae.Add(mech[i].TopGrid); }
_cn = DroneSig();
_az = -1e9;
for (int i = 0; i < _f.Count; i++) _f[i].Check = -1e9;
return true;
}
bool DroneClear(IMyShipConnector c, out double b0, out double b1, Dock s = null)
{
IMyCubeGrid self = s != null ? DockGrid(s.Con) : null, drone = s != null ? DockGrid(_j) : null;
double half = s != null ? s.Half : 1.25, len = s != null ? s.Len : 5;
MatrixD m = DroneFace(c);
DroneGuests();
var hull = DroneHull(c.CubeGrid, self, drone);
Vector3D x = m.Translation - hull.Center;
double b = x.Dot(m.Forward), q = b * b - x.LengthSquared() + Math.Pow(hull.Radius + 15, 2);
double end = Math.Max(30, q > 0 ? Math.Sqrt(q) - b : 0) + len;
b0 = 1e9; b1 = -1e9;
DroneLane(c.CubeGrid, m, end, false, (s != null ? s.Been : _aS).Contains(c.EntityId), ref b0, ref b1, half < 1.3, half, len + 0.5);
foreach (var g in _be) if (g != c.CubeGrid) DroneLane(g, m, end, g.GridSizeEnum == MyCubeSize.Small, false, ref b0, ref b1, false, half);
foreach (var g in _ae) if (!IsPart(g, self)) DroneLane(g, m, end, true, false, ref b0, ref b1, false, half);
if (drone != null) DroneLane(drone, m, end, true, false, ref b0, ref b1, false, half);
return b1 < 0;
}
void DroneLane(IMyCubeGrid g, MatrixD m, double end, bool box, bool been, ref double b0, ref double b1, bool own = false, double half = 1.25, double len = 5.5)
{
MatrixD inv = MatrixD.Transpose(g.WorldMatrix.GetOrientation());
Vector3D a = Vector3D.TransformNormal(m.Translation - g.WorldMatrix.Translation, inv), d = Vector3D.TransformNormal(m.Forward, inv);
Vector3D r = Vector3D.TransformNormal(m.Right, inv), w = Vector3D.TransformNormal(m.Up, inv);
double s = g.GridSize, t0 = 0.2, t1 = end;
Vector3D lo = ((Vector3D)g.Min - 0.5) * s - half - 0.75, hi = ((Vector3D)g.Max + 0.5) * s + half + 0.75;
for (int k = 0; k < 3; k++)
{
double ak = a.GetDim(k), dk = d.GetDim(k), l = lo.GetDim(k), h = hi.GetDim(k);
if (Math.Abs(dk) < 1e-6) { if (ak < l || ak > h) return; continue; }
double u = (l - ak) / dk, v = (h - ak) / dk;
t0 = Math.Max(t0, Math.Min(u, v)); t1 = Math.Min(t1, Math.Max(u, v));
}
if (t0 > t1) return;
if (box || d.AbsMax() < 0.9999 || r.AbsMax() < 0.9999) { b0 = Math.Min(b0, t0); b1 = Math.Max(b1, t1); return; }
int n = (int)Math.Ceiling((half + 0.45) / 1.7 - 1e-6);
r *= (half + 0.45) / n; w *= (half + 0.45) / n;
for (double t = t0; ; t = Math.Min(t + 1.2, t1))
{
for (int i = -n; i <= n; i++)
for (int j = -n; j <= n; j++)
if (!(been && t < len && (i != 0 || j != 0)) && !(own && t < 2.4 && i != 0 && j != 0) && g.CubeExists(Vector3I.Round((a + d * t + r * i + w * j) / s)))
{
b0 = Math.Min(b0, t - 1.2); b1 = Math.Max(b1, t + 1.2);
}
if (t >= t1) return;
}
}
string DroneText()
{
if (_j == 0) return "nie slysze drona na " + DroneChannel + ": sprawdz, czy skrypt drona dziala, czy ma antene i tego samego wlasciciela";
if (_d == null) return _ay == null ? "sprawdzam porty" : "brak wolnego connectora z wolnym wylotem" + _ay;
string others = _ay == null ? ", sprawdzam inne" : ", nie ma innego wolnego" + _ay;
if (_d.Closed) return "connector zniknal" + others;
if (!_d.IsFunctional) return _d.CustomName + (_a - _ad < 20 ? ", USZKODZONY, dron sie cofa" : ", USZKODZONY" + others);
string t = _d.CustomName;
if (_a - _aT > 60) return t + ", dron milczy od " + ((_a - _aT) / 60).ToString("0") + " min";
if (DroneHost(_j) != null) t += _aB && DroneAsks() ? ", dron w porcie, WYLOT ZASLONIETY" : ", dron w porcie";
else if (DroneTaken(_d)) t += _a - _ad < 20 ? ", ZAJETY, dron sie cofa" : ", ZAJETY" + others;
else if (_aB) t += ", WYLOT ZASLONIETY" + (DroneAsks() && _a - _ad > 20 ? others : "");
else if (!DroneFits(_d)) t += ", nie nadaje sie (wylaczony, Ignore, wyrzuca przedmioty albo inny grid)" + others;
else t += ", wolny";
return !DroneAsks() ? t : t + (_bi.Length > 0 ? ", dron czeka: " + _bi : ", statek stoi dla drona");
}
class Dock
{
public long Con, Src;
public string Name = "statek";
public double Half, Len;
public IMyShipConnector P;
public double Heard, Since, Want = -1e9, Ask = -1e9, Way = -1e9, Sent = -1e9, Check = -1e9, ScanT = -1e9;
public int Scan = -1;
public bool Shut;
public double B0, B1;
public string No = "", Why = "", WhyNew = "";
public HashSet<long> Been = new HashSet<long>();
}
IMyBroadcastListener _bM;
readonly List<Dock> _f = new List<Dock>();
long _aC, _cs;
double _ct = -1e9, _cu, _cv = -1e9;
bool _bj;
bool DockAsks(Dock s) { return s.P != null && _a - s.Ask < 5; }
bool DockWants(Dock s) { return _a - s.Want < 5; }
bool DockWay(Dock s) { return _a - s.Way < 5; }
void DockTick()
{
if (_bM == null) _bM = IGC.RegisterBroadcastListener(DockChannel + ".ask");
int received = 0;
while (_bM.HasPendingMessage && received++ < 32)
{
var q = _bM.AcceptMessage();
if (!(q.Data is MyTuple<long, long, long, int, double, double>)) continue;
var d = (MyTuple<long, long, long, int, double, double>)q.Data;
bool mine = d.Item2 == Me.EntityId;
var host = DroneHost(d.Item1);
if (d.Item1 == 0 || q.Source == 0 || !mine && d.Item2 != 0 && host == null) continue;
// A welder upgraded from the old broadcast protocol keeps its physical connector ID.
if (d.Item1 == _j) { _j = 0; _aT = _b9 = _ad = -1e9; _ca = false; _aS.Clear(); DroneGive(null); }
Dock s = null;
for (int i = 0; i < _f.Count; i++) if (_f[i].Con == d.Item1) s = _f[i];
if (s == null)
{
for (int i = _f.Count - 1; i >= 0; i--) if (_a - _f[i].Heard > 600) _f.RemoveAt(i);
if (_f.Count >= DockClients) { IGC.SendUnicastMessage(q.Source, DockChannel + ".port", NoPort()); continue; }
s = new Dock { Con = d.Item1 };
_f.Add(s);
}
if (s.Src != 0 && s.Src != q.Source && _a - s.Heard < 60) continue;
double half = d.Item5 > 1.25 ? Math.Min(d.Item5, 20) : 1.25, len = d.Item6 > 2.5 ? Math.Min(d.Item6, 100) : 2.5;
if (half != s.Half || len != s.Len) { s.Half = half; s.Len = len; s.Check = -1e9; }
s.Src = q.Source; s.Heard = _a;
int f = d.Item4;
if ((f & 1) != 0) { if (!DockWants(s)) s.Since = _a; s.Want = _a; }
else s.Want = -1e9;
if (s.P == null || mine && (f & 2) != 0)
for (int i = 0; i < _c.Count; i++)
if (_c[i].EntityId == d.Item3 && Ours(_c[i]) && (host == _c[i] || DroneFits(_c[i]) && !DockTaken(_c[i], s))) DockGive(s, _c[i]);
if ((f & 4) != 0) s.Been.Add(d.Item3);
else if ((f & 1) != 0 && host == null && s.Been.Remove(d.Item3)) s.Check = -1e9;
s.Way = mine && (f & 2) != 0 && s.P != null && s.P.EntityId == d.Item3 ? _a : -1e9;
if (mine && (f & 1) != 0 && s.P != null && s.P.EntityId == d.Item3) s.Ask = _a;
else s.Ask = -1e9;
AtcReceive(s.Con, f, mine);
}
_bj = false;
for (int i = 0; i < _f.Count; i++)
{
var s = _f[i];
if (_a - s.Heard > 60) continue;
DockPick(s);
if (_a - s.Sent < (DockAsks(s) || DockWay(s) ? 0.1 : 1)) continue;
s.Sent = _a;
if (s.P == null || s.P.Closed) { bool atcNoPortSent = IGC.SendUnicastMessage(s.Src, DockChannel + ".port", NoPort()); AtcTransmit(s.Con, atcNoPortSent, null, false, false, "brak portu"); continue; }
bool docked = DroneHost(s.Con) != null, works = s.P.IsWorking && (docked || DroneFits(s.P) && !DockTaken(s.P, s)), ok = false;
s.No = !DockAsks(s) ? "" : BaseNo(s.P);
if (DockAsks(s) && s.No.Length == 0)
{
if (!works) s.No = "port nie nadaje sie";
else if (!DockWay(s) && (s.Shut || s.Check < 0)) s.No = s.Shut ? "wylot zasloniety" : "sprawdzam wylot";
else if (!DockTurn(s.Con, DockWay(s))) s.No = "inny statek dokuje";
else ok = true;
}
bool atcPortSent = IGC.SendUnicastMessage(s.Src, DockChannel + ".port", PortMsg(s.P, DroneHull(s.P.CubeGrid, DockGrid(s.Con), DockGrid(_j)), ok, works, s.Shut, s.B0, s.B1));
AtcTransmit(s.Con, atcPortSent, s.P, ok, works, s.No);
}
}
void DockPick(Dock s)
{
var host = DroneHost(s.Con);
if (host != null) { DockGive(s, host); s.Been.Add(host.EntityId); var g = DockGrid(s.Con); if (g != null) s.Name = g.CustomName; }
bool alive = s.P != null && !s.P.Closed, fly = DockAsks(s) || DockWay(s);
bool bad = !alive || host == null && (!DroneFits(s.P) || DockTaken(s.P, s));
if (alive && !_bj && _a - s.Check > (fly ? 3 : 15)) { _bj = true; s.Shut = !DroneClear(s.P, out s.B0, out s.B1, s); s.Check = _a; }
if (host != null || alive && _a - s.Way < 20 || !bad && !s.Shut) { s.Scan = -1; s.Why = ""; return; }
if (_bj) return;
if (s.Scan < 0) { if (_a - s.ScanT < 5) return; s.Scan = 0; s.WhyNew = ""; }
if (s.Scan >= _c.Count) { s.Scan = -1; s.ScanT = _a; s.Why = s.WhyNew; if (bad) s.P = null; return; }
var c = _c[s.Scan++];
string no = DroneBad(c);
if (no == null) return;
double b0 = 0, b1;
if (no.Length == 0 && DockTaken(c, s)) no = " zajety";
if (no.Length == 0) { _bj = true; if (!DroneClear(c, out b0, out b1, s)) no = " ma zasloniety wylot " + Math.Max(0, b0).ToString("0") + " m od portu"; }
if (no.Length > 0) { s.WhyNew += ", " + c.CustomName + no; return; }
DockGive(s, c); s.Shut = false; s.Check = _a; s.Scan = -1; s.Why = "";
}
void DockGive(Dock s, IMyShipConnector c)
{
if (c == s.P) return;
s.P = c; s.Ask = s.Sent = s.Check = -1e9; s.Shut = false;
}
bool DockTaken(IMyShipConnector c, Dock s)
{
if (c.Status == MyShipConnectorStatus.Connected) { var o = c.OtherConnector; return o == null || o.EntityId != s.Con; }
bool asks = DockWants(s);
if (c == _d && DronePort && _j != 0 && _a - _aT < 60 && !(asks && s.P == c)) return true;
for (int i = 0; i < _f.Count; i++)
{
var o = _f[i];
if (o == s || o.P != c) continue;
if (DockWay(o) || DockWants(o) && (!asks || s.P != c || o.Since < s.Since || o.Since == s.Since && i < _f.IndexOf(s))) return true;
}
return false;
}
IMyCubeGrid DockGrid(long con)
{
var h = con != 0 ? DroneHost(con) : null;
return h != null ? h.OtherConnector.CubeGrid : null;
}
bool DockTurn(long con, bool way)
{
if (_a - _ct > 5) _aC = 0;
if (_aC == con && !way && _a - _cu > 120) { _aC = 0; _cs = con; _cv = _a; }
if (_aC == 0 && !(con == _cs && _a - _cv < 5)) { _aC = con; _cu = _a; }
if (_aC == con) _ct = _a;
return _aC == con || way;
}
string DockText()
{
string t = "";
for (int i = 0; i < _f.Count; i++)
{
var s = _f[i];
t += (i > 0 ? "\n" : "") + "Port dla " + s.Name + " #" + (s.Con % 1000000).ToString("000000") + ": ";
if (_a - s.Heard > 60) t += "milczy od " + ((_a - s.Heard) / 60).ToString("0") + " min";
else if (s.P == null || s.P.Closed) t += "brak wolnego" + s.Why;
else t += s.P.CustomName + (DroneHost(s.Con) != null ? ", w porcie" : s.Shut ? ", WYLOT ZASLONIETY" + s.Why : "") + (!DockAsks(s) ? "" : s.No.Length > 0 ? ", czeka: " + s.No : ", ma zgode");
}
return t;
}
void DroneRadio()
{
var ants = new List<IMyRadioAntenna>();
GridTerminalSystem.GetBlocksOfType(ants, a => a.IsSameConstructAs(Me) && !a.CustomName.Contains(IgnoreTag));
for (int i = 0; i < ants.Count; i++)
{
ants[i].Enabled = true; ants[i].EnableBroadcasting = true;
if (ants[i].Radius < DroneRange) ants[i].Radius = DroneRange;
}
}
bool Ours(IMyTerminalBlock b) { return !b.Closed && b.IsSameConstructAs(Me); }
bool Fleeing()
{
bool mover = false;
for (int i = 0; i < _K.Count; i++)
{
var m = _K[i];
if (!Ours(m) || !m.IsWorking) continue;
mover = true;
if (m.IsAutoPilotEnabled && m.CurrentWaypoint != null) return true;
}
for (int i = 0; mover && i < _L.Count; i++) if (Ours(_L[i]) && _L[i].IsWorking && _L[i].IsFleeing) return true;
return false;
}
string FleeState()
{
if (Fleeing()) return "LECI";
bool move = false, def = false, never = true;
for (int i = 0; i < _K.Count; i++)
{
var m = _K[i];
if (Ours(m) && (m.IsWorking || !_r && !m.Enabled && m.IsFunctional && !m.CustomName.Contains(IgnoreTag))) move = true;
}
for (int i = 0; i < _L.Count; i++) if (Ours(_L[i]) && _L[i].IsWorking) { def = true; if (_L[i].FleeTrigger != FleeTrigger.Never) never = false; }
if (!AwayControl) return "nie, AwayControl = false";
if (!_r && !_bd) return "nie, brak dzialajacego sensora";
string h = Held();
if (h.Length > 0) return "nie, " + h;
if (!def) return "nie, blok Defensive nie dziala";
if (never) return "nie, Flee trigger = Never";
if (!move) return "nie, blok Move nie dziala";
return _r ? "gotowa" : "czeka, az nikogo nie bedzie";
}
bool _cb, _bN;
readonly List<IMyDoor> _S = new List<IMyDoor>();
double _bk = -1;
void CabinTick()
{
if (_b == null || _b.Closed) return;
bool sits = _b.IsUnderControl;
if (sits && !_cb)
{
_bk = -1; _bN = true; _S.Clear();
for (int i = 0; i < _I.Count; i++) if (!_I[i].Closed && _I[i].Status != DoorStatus.Closed) _S.Add(_I[i]);
if (_S.Count > 0) Vents(false, false);
}
else if (!sits && _cb) { _bk = _a + CabinDelay; _bN = false; _S.Clear(); }
_cb = sits;
for (int i = _S.Count - 1; i >= 0; i--)
{
var d = _S[i];
if (d.Closed || d.Status == DoorStatus.Closed) _S.RemoveAt(i);
else if (d.Status != DoorStatus.Closing) d.CloseDoor();
}
if (_bN && DoorsShut()) { _bN = false; Vents(false); }
if (_bk >= 0 && _a >= _bk) { _bk = -1; Vents(true); }
}
void Vents(bool empty, bool on = true)
{
for (int i = 0; i < _aD.Count; i++)
{
var a = _aD[i];
if (a.Closed) continue;
if (on) a.Depressurize = empty;
a.Enabled = on;
}
}
bool DoorsShut()
{
for (int i = 0; i < _I.Count; i++) if (!_I[i].Closed && _I[i].Status != DoorStatus.Closed) return false;
return true;
}
string Cabin(out Color c, out string few, out double o)
{
c = CGray; o = -1;
for (int i = 0; i < _aD.Count; i++)
{
var a = _aD[i];
if (a.Closed) continue;
if (!DoorsShut()) { c = CYellow; few = "drzwi"; return _S.Count > 0 ? "zamyka drzwi" : "drzwi otwarte"; }
if (!a.IsWorking) continue;
if (!a.CanPressurize) { c = CRed; few = "dziura"; return "nieszczelna"; }
o = a.GetOxygenLevel(); few = Pct(o);
if (!a.Depressurize) { c = Level(o, 0.3); return "tlen " + few; }
if (o < 0.01) return "bez tlenu";
c = CYellow;
if (_by <= 0) { few = "brak zb."; return "brak zbiornika"; }
if (_bY < _by * 0.001) { few = "pelny zb."; return "zbiornik pelny"; }
return "odsysa " + few;
}
few = "brak";
return "brak went.";
}
bool StopUnsure { get { return _Z <= 0 && _a3 > 0; } }
bool StopShort { get { return _Z > 0 && _aQ > 2 && _a3 * StopReserve > _Z; } }
void Alarms()
{
_h.Clear();
if (_aa && _aQ > 2) _h.Add("NIE WYHAMUJE");
if (StopUnsure && _aQ > 2) _h.Add("HAMOWANIE NIEPEWNE");
if (StopShort) _h.Add("MALO H2 NA STOP");
if (_l >= 0 && _l < O2Alarm) _h.Add("MALO O2");
if (_s >= 0 && _s < BatAlarm) _h.Add("SLABA BATERIA");
if (_n >= 0 && _n < H2Alarm) _h.Add("MALO H2");
}
void BuildText()
{
_i.Clear();
_i.Append("StartShip\n").Append(_ai);
for (int i = 0; i < _h.Count; i++) _i.Append("! ").Append(_h[i]).Append('\n');
_i.Append("Slonce: ").Append(_k ? _z : "wyl (argument slonce albo gora)").Append(", moc ").Append(Pct(_bX)).Append('\n');
if (_bp.Length > 0) _i.Append("Polecenie: ").Append(_bp).Append('\n');
_i.Append("Bateria ").Append(Pct(_s)).Append("  ").Append(Pw(_T, true)).Append("  ").Append(BatTime()).Append('\n');
_i.Append("Panele ").Append(Pw(_Y)).Append(", pobor ").Append(Pw(_B)).Append('\n');
if (_ax.Length > 0) _i.Append("Reaktor: ").Append(_t ? "wl, " : "wyl, ").Append(_ax).Append(", ").Append(Pw(_bH)).Append(", uran ").Append(Uran()).Append('\n');
_i.Append("O2 ").Append(Pct(_l)).Append(", H2 ").Append(Pct(_n)).Append(", lod ").Append(Kg(_C)).Append('\n');
_i.Append("Jedzenie ").Append(_aP.ToString("0")).Append(" szt., sytosc ").Append(Pct(_D)).Append(", algi ").Append(_aO.ToString("0")).Append('\n');
if (_E.Length > 0) _i.Append("Produkcja: ").Append(_E).Append('\n');
if (_av.Length > 0) _i.Append("Zapchane: ").Append(_av).Append('\n');
if (_O.Length > 0) _i.Append("Brakuje: ").Append(_O).Append('\n');
if (_a6 + _a7 > 0) _i.Append("Butle: ").Append(_a6.ToString("0")).Append(" w zbiornikach, ").Append(_a7.ToString("0")).Append(" poza\n");
if (_ag.Count > 0) _i.Append("Ludzie: sensor ").Append(_bc).Append(", fotele ").Append(_as).Append(_r ? ", oszczedzanie, wylaczone " + _M.Count + (_al ? ", brak energii na rafinerie" : "") : "").Append('\n');
if (AwayFlee && _K.Count > 0) _i.Append("Ucieczka: ").Append(FleeState()).Append('\n');
_i.Append("Generator: ").Append(_p ? "wl, " : "wyl, ").Append(_w).Append('\n');
if (_bx > 0) _i.Append("Zyroskop: moc ").Append(Pct(_bx)).Append('\n');
Color cc; string few; double lv;
_i.Append("Kabina: ").Append(Cabin(out cc, out few, out lv)).Append('\n');
_i.Append("Stop: ").Append(_aa ? "nie wyhamuje" : (StopUnsure ? "niepewne, " : "") + Dist(_bz) + ", " + _a2.ToString("0.0") + " s").Append(", masa ").Append(Kg(_ar)).Append('\n');
_bQ = _i.ToString();
}
string BatTime()
{
if (_aN <= 0 || Math.Abs(_T) < 0.0005) return "";
return _T > 0 ? "pelna " + Dur((_aN - _aM) / _T * 60) : "pusta " + Dur(_aM / -_T * 60);
}
static readonly Color CGreen = new Color(60, 220, 90), CYellow = new Color(255, 200, 40), CRed = new Color(255, 60, 45),
CCyan = new Color(70, 190, 255), CWhite = new Color(220, 230, 235), CGray = new Color(110, 120, 125),
CBarBg = new Color(35, 40, 45), CSun = new Color(255, 180, 30);
IMyTextSurface Screen(IMyTerminalBlock b, int i)
{
var p = b as IMyTextSurfaceProvider;
if (p == null || b.Closed || i < 0 || i >= p.SurfaceCount) return null;
var s = p.GetSurface(i);
if (s.ContentType != ContentType.SCRIPT) s.ContentType = ContentType.SCRIPT;
if (!string.IsNullOrEmpty(s.Script)) s.Script = "";
if (s.ScriptBackgroundColor != Color.Black) s.ScriptBackgroundColor = Color.Black;
return s;
}
int _cz;
int _bl;
readonly int[] _bO = new int[4];
bool _bS = true;
string _cc = "";
readonly Dictionary<string, double> _cw = new Dictionary<string, double>();
string _bm = "";
double _cx;
bool _cd;
string Alarm()
{
if (_cd || !_b.IsUnderControl) return string.Join(", ", _h);
string next = ""; double seen = double.MaxValue;
for (int i = 0; i < _h.Count; i++)
{
double t;
if (!_cw.TryGetValue(_h[i], out t)) t = -1e9;
if (_h[i] != _bm && t < seen) { seen = t; next = _h[i]; }
}
if (next.Length > 0 && (!_h.Contains(_bm) || _a - _cx > 1.9)) { _bm = next; _cx = _a; }
_cw[_bm] = _a;
return _bm;
}
void Draw()
{
string al = string.Join(",", _h);
bool all = _bS, news = all || al != _cc, sits = _b != null && !_b.Closed && _b.IsUnderControl;
_cd = false;
for (int i = 0; i < _h.Count; i++) if (!("," + _cc + ",").Contains("," + _h[i] + ",")) _cd = true;
_bS = false; _cc = al;
int turn = _cz++ % SlowSec;
IMyTextSurface s;
if (sits || news || turn == 0)
{
_bl = sits ? _aI / 30 : ++_bO[0];
s = Screen(_b, ScrFlight); if (s != null) HudFlight(s);
s = Screen(_b, ScrEnergy); if (s != null) HudEnergy(s);
s = Screen(_b, ScrSun); if (s != null) HudSun(s);
s = Screen(_b, ScrGas); if (s != null) HudGas(s);
s = Screen(_b, ScrFarm); if (s != null) HudFarm(s);
}
if (PbScreen && (news || turn == 1) && !Me.CustomName.Contains(IgnoreTag)) { _bl = ++_bO[1]; s = Screen(Me, 0); if (s != null) HudPb(s); }
if (KitchenScreen && (all || turn == 2))
{
_bl = ++_bO[2];
for (int i = 0; i < _aY.Count; i++) if (MayDraw(_aY[i])) { s = Screen(_aY[i], 0); if (s != null) HudKitchen(s); }
}
if (KitScreen && (all || turn == 3))
{
_bl = ++_bO[3];
for (int i = 0; i < _ah.Count; i++) if (MayDraw(_ah[i])) { s = Screen(_ah[i], 0); if (s != null) HudKit(s); }
}
}
bool MayDraw(IMyTerminalBlock b) { return Ours(b) && b.IsFunctional && !b.CustomName.Contains(IgnoreTag); }
void HudKitchen(IMyTextSurface s)
{
RectangleF v;
var f = Open(s, out v);
Color c = _D < 0.5 ? CRed : _D < 1.5 ? CYellow : CGreen;
Tile(f, s, v, 4, 0, "MyObjectBuilder_ConsumableItem/MealPack_SteakDinner", -1, c, _aP.ToString("0") + " szt.");
Tile(f, s, v, 4, 1, "MyObjectBuilder_ConsumableItem/MealPack_Burrito", _D / 3, c, Pct(_D));
Tile(f, s, v, 4, 2, "MyObjectBuilder_PhysicalObject/Algae", _aU, CWhite, _aO.ToString("0"), true);
Tile(f, s, v, 4, 3, "MyObjectBuilder_Ore/Ice", -1, _C > 0 ? CWhite : CRed, _C > 0 ? Kg(_C) : "brak");
f.Dispose();
}
readonly List<KeyValuePair<double, IMyTerminalBlock>> _U = new List<KeyValuePair<double, IMyTerminalBlock>>();
void Damage()
{
_U.Clear();
for (int i = 0; i < _aH.Count; i++)
{
var b = _aH[i];
if (!Ours(b) || b.CubeGrid == null) continue;
var sl = b.CubeGrid.GetCubeBlock(b.Position);
if (sl == null || sl.MaxIntegrity <= 0) continue;
double left = (sl.BuildIntegrity - sl.CurrentDamage) / sl.MaxIntegrity;
if (left < 0.99) _U.Add(new KeyValuePair<double, IMyTerminalBlock>(left, b));
}
_U.Sort((x, y) => x.Key.CompareTo(y.Key));
}
void HudPb(IMyTextSurface s)
{
RectangleF v; float h;
Damage();
bool al = _h.Count > 0;
var f = Frame(s, al ? string.Join(", ", _h) : "STAN STATKU", al ? CRed : CCyan, 12, out v, out h);
string fl = _K.Count > 0 && AwayFlee ? FleeState() : "brak AI Move", pr = _E.Length > 0 ? _E : "wyl";
int cut = pr.IndexOf(", ");
Line(f, s, v, h, 0, "SUN", "", -1, _k ? CWhite : CGray, _k ? _z : "wyl");
Line(f, s, v, h, 1, "IconHydrogen", "generator", -1, _p ? CGreen : CWhite, _w);
Line(f, s, v, h, 2, "", "ludzie", -1, CWhite, (_bc + _as > 0 ? "sensor " + _bc + ", fotel " + _as : "nikogo") + (_r ? " / ECO" : ""));
Line(f, s, v, h, 3, "", "ucieczka", -1, fl.StartsWith("nie") ? CYellow : fl == "LECI" ? CRed : CGreen, fl.StartsWith("czeka") ? "w eco" : fl);
Line(f, s, v, h, 4, "", "produkcja", -1, CWhite, cut > 0 && !pr.StartsWith("stoi") ? pr.Substring(0, cut) : pr);
if (_av.Length > 0) Line(f, s, v, h, 5, "", "zapchane", -1, CRed, _av);
else Line(f, s, v, h, 5, "", "brakuje", -1, _O.Length > 0 ? CYellow : CGray, _O.Length > 0 ? _O : "-");
Box(f, "SquareSimple", v.Center.X, v.Y + h * 6, v.Width * 0.94f, 2, CGray);
Line(f, s, v, h, 6, "", "uszkodzone", -1, _U.Count > 0 ? CYellow : CGreen, _U.Count > 0 ? _U.Count.ToString() : "nic");
for (int i = 0; i < 5 && i < _U.Count; i++)
{
var b = _U[i].Value;
Color c = b.IsFunctional ? CYellow : CRed;
float cy = v.Y + h * (7.5f + i);
Txt(f, s, b.CustomName, v.X + v.Width * 0.03f, cy, v.Width * 0.72f, h * 0.62f, c, TextAlignment.LEFT);
Txt(f, s, Pct(_U[i].Key), v.Right - v.Width * 0.03f, cy, v.Width * 0.18f, h * 0.62f, c, TextAlignment.RIGHT);
}
f.Dispose();
}
void HudKit(IMyTextSurface s)
{
RectangleF v;
var f = Open(s, out v);
Color line = new Color(40, 78, 93);
Txt(f, s, "ZAPASY STATKU", v.Center.X, v.Y + v.Height * 0.065f, v.Width * 0.93f, v.Height * 0.075f, CWhite, TextAlignment.CENTER);
Box(f, "SquareSimple", v.Center.X, v.Y + v.Height * 0.13f, v.Width * 0.92f, 2, line);
Box(f, "SquareSimple", v.Center.X, v.Y + v.Height * 0.55f, v.Width * 0.92f, 2, line);
Box(f, "SquareSimple", v.Center.X, v.Y + v.Height * 0.56f, 2, v.Height * 0.8f, line);
KitCell(f, s, v, 0, "H2 / WODOR", _a4, Pct(_n), _n < 0 ? (_a4 == 2 ? "uszkodzony" : "brak zbiornika") : Litres(_ch), Level(_n, H2Alarm));
KitCell(f, s, v, 1, "O2 / TLEN", _a5, Pct(_l), _l < 0 ? (_a5 == 2 ? "uszkodzony" : "brak zbiornika") : Litres(_ci), Level(_l, O2Alarm));
KitCell(f, s, v, 2, "PRAD / BATERIE", _bB, Pct(_s), _s < 0 ? (_bB == 2 ? "uszkodzona" : "brak baterii") : _aM >= 1 ? _aM.ToString("0.00") + " MWh" : (_aM * 1000).ToString("0") + " kWh", Level(_s, BatAlarm));
KitCell(f, s, v, 3, "JEDZENIE", 0, _aP.ToString("0") + " szt.", "algi: " + _aO.ToString("0"), _D < 0.5 ? CRed : _D < 1.5 ? CYellow : CGreen);
f.Dispose();
}
void KitCell(MySpriteDrawFrame f, IMyTextSurface s, RectangleF v, int n, string name, int state, string value, string note, Color c)
{
float x = v.X + v.Width * (n % 2 == 0 ? 0.26f : 0.74f), y = v.Y + v.Height * (n < 2 ? 0.2f : 0.62f), w = v.Width * 0.43f, h = v.Height;
if (state > 0) { name = name.Substring(0, name.IndexOf(' ')) + (state == 2 ? " / NIE DZIALA" : " / STOCKPILE"); if (c != CRed) c = CYellow; }
if (value == "-") c = CGray;
Txt(f, s, name, x, y, w, h * 0.068f, state > 0 ? CYellow : CWhite, TextAlignment.CENTER);
Txt(f, s, value, x, y + h * 0.13f, w, h * 0.18f, c, TextAlignment.CENTER);
Txt(f, s, note, x, y + h * 0.265f, w, h * 0.073f, CGray, TextAlignment.CENTER);
}
void HudFlight(IMyTextSurface s)
{
RectangleF v; float h;
bool al = _h.Count > 0;
var f = Frame(s, al ? Alarm() : "LOT", al ? CRed : CCyan, 4, out v, out h);
Line(f, s, v, h, 0, "", "predkosc", -1, CWhite, _aQ.ToString("0.0") + " m/s");
Color c = _aa || StopShort ? CRed : StopUnsure ? CYellow : CGreen;
Line(f, s, v, h, 1, "", "hamowanie", -1, c, _aa ? "BRAK CIAGU" : (StopUnsure ? "? " : "") + Dist(_bz) + "  " + _a2.ToString("0.0") + " s");
double use = _Z > 0 ? _a3 / _Z : 0;
Line(f, s, v, h, 2, "IconHydrogen", "na stop", _aa || StopUnsure ? -1 : use, c, _aa || StopUnsure ? "?" : (use * 100).ToString("0.0") + "%");
Line(f, s, v, h, 3, "", "tlumiki", -1, _bA ? CGreen : CYellow, _bA ? "wl" : "WYL - dryf");
f.Dispose();
}
void HudEnergy(IMyTextSurface s)
{
RectangleF v; float h;
var f = Frame(s, "ENERGIA", CGreen, _ax.Length > 0 ? 5 : 4, out v, out h);
Line(f, s, v, h, 0, "IconEnergy", "", _s, Level(_s, BatAlarm), Pct(_s));
double sc = Math.Max(Math.Max(_Y, _B), 0.001);
Line(f, s, v, h, 1, "SUN", "", _Y / sc, CSun, Pw(_Y));
Line(f, s, v, h, 2, "", "pobor", _B / sc, _B > _Y ? CYellow : CGreen, Pw(_B));
Line(f, s, v, h, 3, "", _T >= 0 ? "laduje" : "spada", -1, _T >= 0 ? CGreen : CYellow, BatTime());
if (_ax.Length > 0) Line(f, s, v, h, 4, "", "reaktor", -1, _ac <= 0 ? CRed : _t ? CYellow : CGray, _ac <= 0 ? "brak uranu" : _t ? Pw(_bH) : "wyl, " + Uran());
f.Dispose();
}
void HudSun(IMyTextSurface s)
{
RectangleF v; float h;
var f = Frame(s, _k && _u ? "SLONCE: GORA" : "SLONCE", _k ? CSun : CGray, 4, out v, out h);
float d = Math.Min(v.Height * 0.68f, v.Width * 0.44f), cx = v.X + v.Width * 0.25f, cy = v.Y + h * 1.5f;
Box(f, "CircleHollow", cx, cy, d, d, CGray);
Box(f, "SquareSimple", cx, cy, d * 0.1f, 2, CGray);
Box(f, "SquareSimple", cx, cy, 2, d * 0.1f, CGray);
var p = Panel();
double ang = -1;
if (_bo && p != null && _b != null && !_b.Closed)
{
Vector3D n = p.WorldMatrix.Forward, q = Want(_x, n);
ang = MathHelper.ToDegrees(Angle(n, q));
if (_u && Vector3D.Dot(n, _b.WorldMatrix.Up) < 0) q = -q;
Vector3D fw = _b.WorldMatrix.Forward, rt = _b.WorldMatrix.Right;
SunIcon(f, cx + (float)Vector3D.Dot(q, rt) * d / 2, cy - (float)Vector3D.Dot(q, fw) * d / 2, d * 0.26f, ang > 90 ? CGray : CSun);
}
float x = v.X + v.Width * 0.52f, w = v.Width * 0.46f;
double r = _bX;
Txt(f, s, Pct(r), x, v.Y + h * 0.8f, w, h * 1.3f, r > 0.9 ? CGreen : r > 0.5 ? CYellow : CRed, TextAlignment.LEFT);
Txt(f, s, ang < 0 ? "kat ?" : "kat " + ang.ToString("0") + "\u00b0", x, v.Y + h * 2.1f, w, h * 0.8f, CWhite, TextAlignment.LEFT);
Txt(f, s, _k ? _z : "wylaczone", v.Center.X, v.Y + h * 3.5f, v.Width * 0.94f, h * 0.75f, _k ? CWhite : CGray, TextAlignment.CENTER);
f.Dispose();
}
void HudGas(IMyTextSurface s)
{
RectangleF v;
var f = Open(s, out v);
bool low = _w == "slaba bateria";
Tile(f, s, v, 6, 0, "IconHydrogen", _n, Level(_n, H2Alarm), Pct(_n));
Tile(f, s, v, 6, 1, "IconOxygen", _l, Level(_l, O2Alarm), Pct(_l));
Tile(f, s, v, 6, 2, "MyObjectBuilder_Ore/Ice", -1, _C > 0 ? CWhite : CRed, _C > 0 ? Kg(_C) : "brak");
Tile(f, s, v, 6, 3, "GEN", -1, _p ? CGreen : low ? CYellow : CGray, _p ? "wl" : low ? "bateria" : _w == "brak" ? "brak" : "wyl");
Tile(f, s, v, 6, 4, "MyObjectBuilder_Component/Thrust", -1, _at < 0 ? CGray : _at < 1 ? CRed : _at < 3 ? CYellow : CWhite, _at < 0 ? "-" : "x" + Math.Floor(_at).ToString("0"));
Color c; string few; double o;
Cabin(out c, out few, out o);
Tile(f, s, v, 6, 5, "CABIN", o, c, few);
f.Dispose();
}
void Tile(MySpriteDrawFrame f, IMyTextSurface s, RectangleF v, int all, int n, string icon, double ratio, Color c, string text, bool green = false)
{
int cols = all == 4 || v.Height > v.Width ? 2 : 3;
float w = v.Width / cols, h = v.Height / (all / cols), cx = v.X + w * (n % cols + 0.5f), y = v.Y + h * (n / cols);
float iw = w * 0.95f, ih = h * 0.95f, bot = y + h / 2 + ih / 2, ic = Math.Min(h * 0.48f, w * 0.6f), cy = y + h * 0.31f;
Box(f, "SquareSimple", cx, y + h / 2, iw, ih, CBarBg);
float fill = (float)MathHelper.Clamp(ratio, 0, 1) * ih;
if (fill > 0.5f) Box(f, "SquareSimple", cx, bot - fill / 2, iw, fill, green ? new Color(CGreen.R / 3, CGreen.G / 3, CGreen.B / 3) : new Color(c.R / 3, c.G / 3, c.B / 3));
if (icon == "CABIN")
{
Box(f, "Triangle", cx, cy - ic * 0.25f, ic, ic * 0.42f, c);
Box(f, "SquareSimple", cx, cy + ic * 0.2f, ic * 0.74f, ic * 0.5f, c);
Box(f, "SquareSimple", cx, cy + ic * 0.27f, ic * 0.2f, ic * 0.36f, CBarBg);
}
else if (icon == "GEN")
{
Box(f, "MyObjectBuilder_Ore/Ice", cx - ic * 0.42f, cy, ic * 0.7f, ic * 0.7f, CWhite);
Box(f, "Triangle", cx + ic * 0.02f, cy, ic * 0.24f, ic * 0.2f, c, Math.PI / 2);
Box(f, "IconHydrogen", cx + ic * 0.45f, cy, ic * 0.66f, ic * 0.66f, CWhite);
}
else if (icon[0] == '*')
{
Box(f, icon.Substring(1), cx + ic * 0.12f, cy + ic * 0.08f, ic * 0.84f, ic * 0.84f, CWhite);
SunIcon(f, cx - ic * 0.45f, cy - ic * 0.27f, ic * 0.46f, CSun);
}
else Box(f, icon, cx, cy, ic, ic, CWhite);
Txt(f, s, text, cx, y + h * 0.75f, iw * 0.94f, h * 0.42f, c, TextAlignment.CENTER);
}
readonly List<double> _A = new List<double>();
readonly List<double> _am = new List<double>();
double _aU = -1;
bool _bZ;
void AlgaeTick()
{
while (_A.Count < _Q.Count) { _A.Add(-1); _am.Add(1); }
double next = -1; int near = -1; bool any = false, ready = false;
for (int i = 0; i < _Q.Count; i++)
{
if (_aF[i].Closed || !_aF[i].IsWorking) { _A[i] = -1; _am[i] = 1; continue; }
any = true;
double rate = _Q[i].ItemsPerMinute, t = _Q[i].TimeRemainingUntilNextBatch;
if (rate <= 0) continue;
double l = MathHelper.Clamp(t * rate / 60, 0, 1);
if (_A[i] >= 0 && l > _A[i] + 0.5) ready = true;
_A[i] = l;
if (next < 0 || t < next) { next = t; near = i; }
}
if (!any) { _aU = -1; return; }
for (int i = 0; i < _Q.Count; i++) if (_A[i] >= 0 && (ready || _A[i] > _am[i])) _am[i] = _A[i];
if (ready) _bZ = true;
if (near >= 0) _aU = _am[near] > 0 ? 1 - _A[near] / _am[near] : 0;
else if (_aU < 0) _aU = 0;
}
void HudFarm(IMyTextSurface s)
{
RectangleF v;
var f = Open(s, out v);
double o = -1, rate = 0; int n = 0;
for (int i = 0; i < _aE.Count; i++) if (!_aE[i].Closed) o = Math.Max(o, _aE[i].IsWorking ? _aE[i].GetOutput() : 0);
for (int i = 0; i < _Q.Count; i++) if (!_aF[i].Closed && _aF[i].IsWorking) { n++; rate += _Q[i].ItemsPerMinute * 60; }
Tile(f, s, v, 4, 0, "*IconOxygen", o, o < 0 ? CGray : Level(o, 0.3), o < 0 ? "brak" : Pct(o));
Tile(f, s, v, 4, 1, "*MyObjectBuilder_PhysicalObject/Algae", -1, n == 0 ? CGray : rate > 0 ? CGreen : CRed, n == 0 ? "brak" : rate > 0 ? rate.ToString(rate < 10 ? "0.0" : "0") + "/h" : "stoi");
Tile(f, s, v, 4, 2, "MyObjectBuilder_PhysicalObject/Algae", _aU, CWhite, _aO.ToString("0"), true);
Tile(f, s, v, 4, 3, "MyObjectBuilder_ConsumableItem/MealPack_SteakDinner", -1, _D < 0.5 ? CRed : _D < 1.5 ? CYellow : CGreen, _aP.ToString("0"));
f.Dispose();
}
static Color Level(double r, double alarm) { return r < alarm ? CRed : r < alarm * 2 ? CYellow : CGreen; }
MySpriteDrawFrame Open(IMyTextSurface s, out RectangleF view)
{
view = new RectangleF((s.TextureSize - s.SurfaceSize) / 2f, s.SurfaceSize);
var f = s.DrawFrame();
if (_bl % 2 == 1) f.Add(new MySprite());
return f;
}
MySpriteDrawFrame Frame(IMyTextSurface s, string title, Color bg, int rows, out RectangleF view, out float rowH)
{
var f = Open(s, out view);
float hh = view.Height * 0.18f;
Box(f, "SquareSimple", view.Center.X, view.Y + hh / 2, view.Width * 0.98f, hh * 0.9f, bg);
Txt(f, s, title, view.X + view.Width * 0.04f, view.Y + hh / 2, view.Width * 0.92f, hh * 0.8f, Color.Black, TextAlignment.LEFT);
view = new RectangleF(view.X, view.Y + hh, view.Width, view.Height - hh);
rowH = view.Height / rows;
return f;
}
void Line(MySpriteDrawFrame f, IMyTextSurface s, RectangleF v, float h, int row, string icon, string label, double ratio, Color c, string text)
{
float cy = v.Y + h * (row + 0.5f), pad = v.Width * 0.03f, x = v.X + pad, ic = Math.Min(h * 0.75f, v.Width * 0.16f), end = v.Right - pad;
if (icon == "SUN") SunIcon(f, x + ic / 2, cy, ic, CSun);
else if (icon.Length > 0) Box(f, icon, x + ic / 2, cy, ic, ic, CWhite);
if (icon.Length > 0) x += ic + pad;
if (label.Length > 0) x += Txt(f, s, label, x, cy, v.Width * 0.33f, h * 0.5f, CGray, TextAlignment.LEFT) + pad;
float vw = ratio >= 0 ? v.Width * 0.32f : end - x;
Txt(f, s, text, end, cy, vw, h * 0.68f, c, TextAlignment.RIGHT);
float bw = end - vw - pad - x;
if (ratio < 0 || bw < 8) return;
Box(f, "SquareSimple", x + bw / 2, cy, bw, h * 0.42f, CBarBg);
float fill = (float)MathHelper.Clamp(ratio, 0, 1) * bw;
if (fill > 0.5f) Box(f, "SquareSimple", x + fill / 2, cy, fill, h * 0.42f, c);
}
float Txt(MySpriteDrawFrame f, IMyTextSurface s, string t, float x, float cy, float maxW, float maxH, Color c, TextAlignment a)
{
_bP.Clear(); _bP.Append(t);
Vector2 one = s.MeasureStringInPixels(_bP, "White", 1f);
if (one.X <= 0 || one.Y <= 0 || maxW <= 0) return 0;
float sc = Math.Min(maxW / one.X, maxH / one.Y);
f.Add(new MySprite(SpriteType.TEXT, t, new Vector2(x, cy - one.Y * sc / 2), null, c, "White", a, sc));
return one.X * sc;
}
void Box(MySpriteDrawFrame f, string sprite, float cx, float cy, float w, float h, Color c, double rot = 0)
{
f.Add(new MySprite(SpriteType.TEXTURE, sprite, new Vector2(cx, cy), new Vector2(w, h), c, null, TextAlignment.CENTER, (float)rot));
}
void SunIcon(MySpriteDrawFrame f, float cx, float cy, float size, Color c)
{
for (int i = 0; i < 4; i++) Box(f, "SquareSimple", cx, cy, size * 0.1f, size, c, Math.PI / 4 * i);
Box(f, "Circle", cx, cy, size * 0.72f, size * 0.72f, Color.Black);
Box(f, "Circle", cx, cy, size * 0.56f, size * 0.56f, c);
}
static string Pct(double r) { return r < 0 ? "-" : (r * 100).ToString("0") + "%"; }
static string Kg(double kg) { return kg >= 1000 ? (kg / 1000).ToString("0.0") + " t" : kg.ToString("0") + " kg"; }
static string Litres(double l) { return l >= 1e6 ? (l / 1e6).ToString("0.00") + " ML" : l >= 1e4 ? (l / 1000).ToString("0.0") + " kL" : l.ToString("0") + " L"; }
static string Dist(double m) { return m >= 1000 ? (m / 1000).ToString("0.0") + " km" : m.ToString("0") + " m"; }
static string Dur(double min) { return min >= 6000 ? ">99 h" : min >= 120 ? (min / 60).ToString("0.0") + " h" : Math.Max(0, min).ToString("0") + " min"; }
static string Pw(double mw, bool sign = false)
{
return Math.Abs(mw) >= 0.9995 ? mw.ToString(sign ? "+0.0;-0.0" : "0.0") + " MW" : (mw * 1000).ToString(sign ? "+0;-0;0" : "0") + " kW";
}

// ---- SEAI: informational dock LCD; no flight or radio commands ----
class AtcShip
{
    public long Id;
    public string Name = "", Reason = "";
    public IMyShipConnector Port;
    public double Rx = -1e9, Tx = -1e9;
    public bool Ask, Way, Grant, Works, Connected, Seen, TxOk = true;
}
readonly List<AtcShip> atcShips = new List<AtcShip>();
readonly List<IMyTextPanel> atcPanels = new List<IMyTextPanel>();
readonly List<string> atcEvents = new List<string>();
readonly List<double> atcEventTimes = new List<double>();
double atcDraw = -1e9, atcFind = -1e9, atcRx = -1e9, atcTx = -1e9;
long atcReceived, atcSent, atcFailed;
int atcConnected, atcApproach, atcWaiting, atcOpen;
bool atcFirst = true;
AtcShip AtcGet(long id)
{
    for (int i = 0; i < atcShips.Count; i++) if (atcShips[i].Id == id) return atcShips[i];
    if (atcShips.Count >= 24)
    {
        int oldest = -1;
        for (int i = 0; i < atcShips.Count; i++)
            if (!atcShips[i].Connected && (oldest < 0 || atcShips[i].Rx < atcShips[oldest].Rx)) oldest = i;
        if (oldest < 0) return null;
        atcShips.RemoveAt(oldest);
    }
    var ship = new AtcShip { Id = id };
    atcShips.Add(ship);
    return ship;
}
string AtcName(AtcShip s)
{
    if (s.Name.Length > 0) return AtcShort(s.Name, 19) + " #" + (s.Id % 1000000).ToString("000000");
    string id = s.Id.ToString();
    return "STATEK #" + id.Substring(Math.Max(0, id.Length - 6));
}
static string AtcShort(string text, int max)
{
    text = (text ?? "").Replace('\n', ' ').Replace('\r', ' ').Trim();
    return text.Length <= max ? text : text.Substring(0, max - 2) + "..";
}
void AtcEvent(string text)
{
    if (atcEvents.Count > 0 && atcEvents[0] == text && _a - atcEventTimes[0] < 5) return;
    atcEvents.Insert(0, text); atcEventTimes.Insert(0, _a);
    if (atcEvents.Count > 8) { atcEvents.RemoveAt(8); atcEventTimes.RemoveAt(8); }
}
void AtcReceive(long id, int flags, bool mine)
{
    if (!DockLcd || id == 0) return;
    try
    {
        var s = AtcGet(id); if (s == null) return;
        bool newSignal = _a - s.Rx >= 5, ask = mine && (flags & 1) != 0;
        if (ask && !s.Ask) AtcEvent("RX: PROSBA O PORT / " + AtcName(s));
        else if (newSignal) AtcEvent("RX: ZGLOSIL SIE / " + AtcName(s));
        s.Rx = atcRx = _a; s.Ask = ask; s.Way = mine && (flags & 2) != 0;
        atcReceived++;
    }
    catch (Exception) { }
}
void AtcTransmit(long id, bool sent, IMyShipConnector port, bool grant, bool works, string reason)
{
    if (!DockLcd || id == 0) return;
    try
    {
        var s = AtcGet(id); if (s == null) return;
        s.Port = port; s.Works = works; s.Reason = reason ?? "";
        if (!sent)
        {
            if (s.TxOk) AtcEvent("TX: BRAK ZASIEGU / " + AtcName(s));
            s.TxOk = false; s.Grant = false; atcFailed++; return;
        }
        if (grant && !s.Grant) AtcEvent("TX: ZGODA NA MANEWR / " + AtcName(s));
        else if (s.Tx < -1e8 || _a - s.Tx > 5)
            AtcEvent(port == null ? "TX: BRAK PORTU / " + AtcName(s) : "TX: POZYCJA PORTU / " + AtcName(s));
        s.TxOk = true; s.Grant = grant && works; s.Tx = atcTx = _a; atcSent++;
    }
    catch (Exception) { }
}
void AtcSnapshot()
{
    atcConnected = atcApproach = atcWaiting = atcOpen = 0;
    for (int i = 0; i < atcShips.Count; i++) atcShips[i].Seen = false;
    for (int i = 0; i < _c.Count; i++)
    {
        var p = _c[i]; if (p == null || !Ours(p)) continue;
        if (p.Status != MyShipConnectorStatus.Connected)
        {
            atcOpen++;
            continue;
        }
        atcConnected++;
        var other = p.OtherConnector; if (other == null) continue;
        var s = AtcGet(other.EntityId); if (s == null) continue;
        s.Seen = true; s.Port = p;
        if (other.CubeGrid != null) s.Name = other.CubeGrid.CustomName;
        if (!s.Connected && !atcFirst) AtcEvent("POLACZONY / " + AtcName(s));
    }
    for (int i = 0; i < atcShips.Count; i++)
    {
        var s = atcShips[i];
        if (s.Connected && !s.Seen) AtcEvent("ODLACZONY / " + AtcName(s));
        s.Connected = s.Seen;
        if (s.Connected || _a - s.Rx >= 5) continue;
        if (s.Grant && _a - s.Tx < 5 && s.TxOk && (s.Ask || s.Way)) atcApproach++;
        else if (s.Ask || s.Way) atcWaiting++;
    }
    atcFirst = false;
}
string AtcState(AtcShip s, out Color color)
{
    color = CGray;
    if (s.Connected) { color = CGreen; return "ZADOKOWANY"; }
    if (_a - s.Rx >= 5) return "BRAK SYGNALU";
    color = CYellow;
    if (!s.TxOk) return "TX: BRAK ZASIEGU";
    if (s.Tx < -1e8) return "ODEBRANO ZGLOSZENIE";
    if (s.Port == null || s.Port.Closed) return "BRAK PORTU";
    if (!s.Works) return "PORT NIEDOSTEPNY";
    if (s.Grant && _a - s.Tx < 5)
    {
        color = CCyan;
        if (s.Port.Status == MyShipConnectorStatus.Connectable) return "KONEKTOR GOTOWY";
        return s.Way ? "MANEWR W KORYTARZU" : "ZGODA NA PODEJSCIE";
    }
    if (s.Ask || s.Way) return "CZEKA NA ZGODE";
    color = CCyan; return "LACZNOSC / POZYCJA";
}
string AtcAge(double time)
{
    if (time < -1e8) return "--";
    double age = Math.Max(0, _a - time);
    return age < 1 ? "TERAZ" : age < 60 ? age.ToString("0") + " s" : (age / 60).ToString("0") + " min";
}
void AtcTick()
{
    if (!DockLcd || _a - atcDraw < 1) return;
    atcDraw = _a;
    try
    {
        if (_a - atcFind >= 10)
        {
            atcFind = _a;
            GridTerminalSystem.GetBlocksOfType(atcPanels, p => p.CubeGrid == Me.CubeGrid && p.CustomName.IndexOf(DockLcdTag, StringComparison.OrdinalIgnoreCase) >= 0 && !p.CustomName.Contains(IgnoreTag));
        }
        AtcSnapshot();
        for (int i = 0; i < atcPanels.Count; i++)
        {
            var p = atcPanels[i];
            if (p.Closed || p.CubeGrid != Me.CubeGrid || !p.IsFunctional || p.CustomName.Contains(IgnoreTag) || p.CustomName.IndexOf(DockLcdTag, StringComparison.OrdinalIgnoreCase) < 0) continue;
            try
            {
                if (!p.Enabled) p.Enabled = true;
                IMyTextSurface screen = p;
                screen.ContentType = ContentType.SCRIPT; screen.Script = ""; screen.ScriptBackgroundColor = new Color(3, 8, 14);
                AtcDraw(screen);
            }
            catch (Exception) { Echo("LCD DOK: nie mozna rysowac " + p.CustomName); }
        }
    }
    catch (Exception) { Echo("LCD DOK: blad odczytu panelu"); }
}
// Rendering uses only the display snapshot. It never requests or grants a port.
void AtcDraw(IMyTextSurface screen)
{
    RectangleF v; var frame = Open(screen, out v);
    try
    {
        float w = v.Width, h = v.Height, x = v.X, y = v.Y;
        Color dim = new Color(135, 161, 181), line = new Color(30, 65, 85), card = new Color(10, 23, 35);
        Txt(frame, screen, "KONTROLA DOKOW", x + w * .04f, y + h * .055f, w * .76f, h * .055f, CCyan, TextAlignment.LEFT);
        AtcIcon(frame, 2, x + w * .92f, y + h * .055f, Math.Min(w * .065f, h * .06f), _a - atcRx < 5 ? CGreen : CGray);
        Txt(frame, screen, "MATKA / " + (DockPort ? DockChannel : "DOK RADIO WYL"), x + w * .04f, y + h * .105f, w * .9f, h * .027f, dim, TextAlignment.LEFT);
        string[] labels = { "POLACZONE", "PODEJSCIE", "CZEKAJA" };
        int[] counts = { atcConnected, atcApproach, atcWaiting };
        Color[] colors = { CGreen, CCyan, CYellow };
        for (int i = 0; i < 3; i++)
        {
            float cx = x + w * (.19f + i * .31f);
            Box(frame, "SquareSimple", cx, y + h * .205f, w * .285f, h * .14f, card);
            AtcIcon(frame, i == 0 ? 1 : 0, cx - w * .077f, y + h * .185f, Math.Min(w * .047f, h * .055f), colors[i]);
            Txt(frame, screen, counts[i].ToString(), cx + w * .015f, y + h * .185f, w * .13f, h * .071f, colors[i], TextAlignment.CENTER);
            Txt(frame, screen, labels[i], cx, y + h * .245f, w * .26f, h * .027f, dim, TextAlignment.CENTER);
        }
        int pages = Math.Max(1, (atcShips.Count + 2) / 3), page = (int)(_a / 8) % pages;
        Txt(frame, screen, "STATKI / " + (page + 1) + "/" + pages, x + w * .04f, y + h * .307f, w * .53f, h * .028f, dim, TextAlignment.LEFT);
        Txt(frame, screen, "NIEPOLACZONE: " + atcOpen, x + w * .96f, y + h * .307f, w * .4f, h * .025f, dim, TextAlignment.RIGHT);
        for (int row = 0; row < 3; row++)
        {
            int index = page * 3 + row; float cy = y + h * (.39f + row * .123f);
            if (index >= atcShips.Count)
            {
                if (atcShips.Count == 0 && row == 1)
                {
                    AtcIcon(frame, 2, x + w * .5f, cy - h * .04f, h * .05f, CGray);
                    Txt(frame, screen, "OCZEKIWANIE NA STATKI", x + w * .5f, cy + h * .02f, w * .83f, h * .044f, dim, TextAlignment.CENTER);
                }
                continue;
            }
            var ship = atcShips[index]; Color c; string state = AtcState(ship, out c);
            Box(frame, "SquareSimple", x + w * .5f, cy, w * .92f, h * .11f, card);
            Box(frame, "SquareSimple", x + w * .044f, cy, w * .007f, h * .11f, c);
            AtcIcon(frame, ship.Connected ? 1 : 0, x + w * .09f, cy - h * .006f, Math.Min(w * .055f, h * .05f), c);
            Txt(frame, screen, AtcName(ship), x + w * .145f, cy - h * .029f, w * .53f, h * .033f, CWhite, TextAlignment.LEFT);
            Txt(frame, screen, "RX " + AtcAge(ship.Rx), x + w * .935f, cy - h * .029f, w * .24f, h * .025f, dim, TextAlignment.RIGHT);
            Txt(frame, screen, state, x + w * .145f, cy + h * .003f, w * .77f, h * .032f, c, TextAlignment.LEFT);
            string note = ship.Port == null || ship.Port.Closed ? "PORT: --" : AtcShort(ship.Port.CustomName, 34);
            if (!ship.Connected && _a - ship.Rx < 5 && !ship.Grant && ship.Reason.Length > 0) note = AtcShort(ship.Reason, 45);
            Txt(frame, screen, note, x + w * .145f, cy + h * .035f, w * .77f, h * .025f, dim, TextAlignment.LEFT);
        }
        Box(frame, "SquareSimple", x + w * .5f, y + h * .704f, w * .92f, 1, line);
        Txt(frame, screen, "RX " + atcReceived + " / " + AtcAge(atcRx), x + w * .04f, y + h * .737f, w * .43f, h * .032f, _a - atcRx < 5 ? CGreen : dim, TextAlignment.LEFT);
        Txt(frame, screen, "TX " + atcSent + " / " + AtcAge(atcTx), x + w * .96f, y + h * .737f, w * .43f, h * .032f, _a - atcTx < 5 ? CCyan : dim, TextAlignment.RIGHT);
        Txt(frame, screen, "RX: ZGLOSZENIA   TX: ODPOWIEDZI / BLAD " + atcFailed, x + w * .5f, y + h * .778f, w * .91f, h * .023f, dim, TextAlignment.CENTER);
        for (int i = 0; i < 2; i++)
        {
            string e = i < atcEvents.Count ? AtcAge(atcEventTimes[i]) + " / " + AtcShort(atcEvents[i], 57) : i == 0 ? "BRAK ZDARZEN W TEJ SESJI" : "";
            Txt(frame, screen, e, x + w * .04f, y + h * (.834f + i * .051f), w * .92f, h * .031f, i == 0 ? CWhite : dim, TextAlignment.LEFT);
        }
        Txt(frame, screen, "TX = NADANO / POLACZENIE = KONEKTOR", x + w * .5f, y + h * .954f, w * .92f, h * .024f, dim, TextAlignment.CENTER);
    }
    finally { frame.Dispose(); }
}
void AtcIcon(MySpriteDrawFrame f, int kind, float x, float y, float size, Color c)
{
    if (kind == 2)
    {
        for (int i = 0; i < 3; i++) Box(f, "SquareSimple", x + size * (i - 1) * .32f, y + size * (.25f - i * .13f), size * .21f, size * (.3f + i * .26f), c);
    }
    else if (kind == 1)
    {
        Box(f, "SquareSimple", x - size * .32f, y, size * .18f, size * .8f, c);
        Box(f, "SquareSimple", x + size * .32f, y, size * .18f, size * .8f, c);
        Box(f, "SquareSimple", x, y, size * .75f, size * .24f, c);
    }
    else
    {
        Box(f, "Triangle", x, y - size * .16f, size * .6f, size * .64f, c);
        Box(f, "SquareSimple", x, y + size * .25f, size * .27f, size * .42f, c);
        Box(f, "SquareSimple", x, y + size * .21f, size, size * .16f, c);
    }
}
