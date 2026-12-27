// ------- CONFIG -------
const double SunDelay = 5;             // s after the pilot's last input before the ship turns to the sun
const double TurnRate = 0.25;          // rad/s, fastest turn to the sun
static readonly double GyroAccel = 0.6; // rad/s2: gyro power follows the mass so that the ship speeds up its turns this hard, by hand too; more = sharper, 0 = the power is left alone
const double ProbeDeg = 25;            // tilt of the test turns that find the sun
const double SunRetrySec = 120;        // in a shadow: try again after this long (then 2x, up to 10 min)
const double AttitudeSign = -1;        // SE gyro override polarity; 1 if the ship turns away
const double GravityLimit = 0.05;      // m/s2: in more natural gravity than this the ship is never turned
static readonly bool GenControl = true; // O2/H2 generator: on when a tank type is below GenOnPct and there is ice, off when full
const double GenOnPct = 0.30, GenOffPct = 0.98;
const double GenMinBat = 0.15;         // battery below this: generator off, unless O2 is below O2Alarm
const double H2Alarm = 0.15, O2Alarm = 0.15, BatAlarm = 0.20;
const double StopReserve = 1.5;        // alarm when H2 is below the need for a full stop x this
static readonly bool CabinControl = true; // pilot sits down: doors close, then air vents fill the cabin; stands up: vents pump the oxygen out
const double CabinDelay = 2;           // s after standing up before the oxygen is pumped out
static readonly bool BottleControl = true; // H2 / O2 bottles from the containers go to the tanks and wait there full; Recompile and refresh turn on Auto-Refill in the tanks
static readonly bool AwayControl = true; // nobody in the seats and in the sensor: assemblers, refineries, lights, ore detectors, LCD panels off, top to the sun; undone when somebody comes back
const double AwayDelay = 30;           // s without anybody before that
const double SensorMargin = 2.5;       // m: Recompile and refresh set the range of the sensor to the whole ship plus this
// Cockpit screen for each view, -1 = none (OpenCockpitLarge: 0 middle, 1 top left, 2 top right, 3 bottom left, 4 bottom right)
const int ScrFlight = 0, ScrEnergy = 1, ScrSun = 2, ScrGas = 4, ScrFarm = 3;
const string IgnoreTag = "Ignore";     // generators, gyros, doors, air vents, tanks, sensors, machines, lights and the bottles of containers with this in the name are left alone
// ----------------------
enum Sm { Resume, Probe, Go, Hold, Wait }
IMyShipController _a;
readonly List<IMyShipController> _K = new List<IMyShipController>();
readonly List<IMySolarPanel> _f = new List<IMySolarPanel>();
readonly List<IMyGyro> _c = new List<IMyGyro>();
readonly List<IMyThrust> _at = new List<IMyThrust>();
readonly List<IMyBatteryBlock> _au = new List<IMyBatteryBlock>();
readonly List<IMyPowerProducer> _ag = new List<IMyPowerProducer>();
readonly List<IMyGasTank> _q = new List<IMyGasTank>();
readonly List<IMyGasGenerator> _r = new List<IMyGasGenerator>();
readonly List<IMyLandingGear> _ah = new List<IMyLandingGear>();
readonly List<IMyShipConnector> _v = new List<IMyShipConnector>();
readonly List<IMyDoor> _s = new List<IMyDoor>();
readonly List<IMyAirVent> _V = new List<IMyAirVent>();
readonly List<IMyOxygenFarm> _W = new List<IMyOxygenFarm>();
readonly List<IMySolarFoodGenerator> _w = new List<IMySolarFoodGenerator>();
readonly List<IMyTerminalBlock> _X = new List<IMyTerminalBlock>();
readonly List<IMySensorBlock> _L = new List<IMySensorBlock>();
readonly List<IMyFunctionalBlock> _C = new List<IMyFunctionalBlock>();
readonly List<IMyTerminalBlock> _av = new List<IMyTerminalBlock>();
readonly List<IMyTerminalBlock> _aw = new List<IMyTerminalBlock>();
readonly List<MyInventoryItem> _l = new List<MyInventoryItem>();
readonly List<string> _j = new List<string>();
readonly StringBuilder _d = new StringBuilder(), _aQ = new StringBuilder();
string _M = "", _aR = "";
int _ax;
double _b, _a5;
public Program()
{
Runtime.UpdateFrequency = UpdateFrequency.Update10;
Refresh(); AutoRefill(); SensorSetup();
_Y = true; FreeGyros();
var p = (Storage ?? "").Split(';');
double x, y, z, a;
if (p.Length >= 5 && double.TryParse(p[1], out x) && double.TryParse(p[2], out y) && double.TryParse(p[3], out z) && double.TryParse(p[4], out a))
{
_e = p[0] == "1";
Vector3D s = new Vector3D(x, y, z);
if (s.LengthSquared() > 0.5 && a > 0) { _m = Vector3D.Normalize(s); _x = a; _ay = true; }
if (p.Length >= 6 && double.TryParse(p[5], out a) && a > 0) _ai = a;
if (p.Length >= 10 && double.TryParse(p[7], out x) && double.TryParse(p[8], out y) && double.TryParse(p[9], out z)) { _k = p[6] == "1"; _n = new Vector3D(x, y, z); }
}
if (p.Length >= 13)
{
_D = p[10] == "1"; _E = p[11];
foreach (var s in p[12].Split(',')) { long id; if (long.TryParse(s, out id)) _N.Add(id); }
}
}
public void Save()
{
Storage = (_e ? "1" : "0") + ";" + _m.X + ";" + _m.Y + ";" + _m.Z + ";" + _x + ";" + _ai
+ ";" + (_k ? "1" : "0") + ";" + _n.X + ";" + _n.Y + ";" + _n.Z
+ ";" + (_D ? "1" : "0") + ";" + _E + ";" + string.Join(",", _N);
}
public void Main(string arg, UpdateType u)
{
try { Run(arg); }
catch (Exception) { FreeGyros(); throw; }
}
void Run(string arg)
{
_ax++;
_b += Runtime.TimeSinceLastRun.TotalSeconds;
arg = (arg ?? "").Trim().ToLowerInvariant();
if (arg.Length > 0) Command(arg);
if (_M.Length == 0 && (_ax % 12 == 0) && KeyBlockGone()) { FreeGyros(); Refresh(); }
else if (_M.Length > 0 && _b - _a5 > 30) Refresh();
bool slow = _ax % 6 == 0 || _aR.Length == 0;
if (slow) AwayTick();
if (_e) AimTick();
if (CabinControl) CabinTick();
if (slow) { Measure(); GyroTick(); GenTick(); Alarms(); Draw(); BuildText(); }
else if (arg.Length > 0) BuildText();
if (slow) _seaiSurvivalKitInfo.Update(GridTerminalSystem, Me, _b);
Echo(_aR);
Echo("Runtime " + Runtime.LastRunTimeMs.ToString("0.000") + " ms, instr " + Runtime.CurrentInstructionCount);
}
string _az = "";
void Command(string arg)
{
arg = arg.Replace('\u00f3', 'o').Replace('\u0142', 'l').Replace('\u0144', 'n').Replace('\u00f1', 'n').Replace('\u0107', 'c');
_az = arg;
bool top = arg == "gora", flip = arg == "odwroc";
if (top || flip || arg == "slonce" || arg == "stop") _E = "";
if (flip && _a != null && !_a.Closed) _n = -_a.WorldMatrix.Up;
if (flip || (top || arg == "slonce") && !(_e && _k == top)) { _e = true; _k = top || flip; _aA = -1e9; NewSearch(); }
else if (top || arg == "slonce" || arg == "stop") { _e = false; _Y = true; FreeGyros(); _t = ""; }
else if (arg == "refresh") { FreeGyros(); Refresh(); AutoRefill(); SensorSetup(); NewSearch(); }
else _az += " - nie znam";
}
bool KeyBlockGone()
{
if (_a == null || _a.Closed) return true;
for (int i = 0; i < _f.Count; i++) if (_f[i].Closed) return true;
for (int i = 0; i < _c.Count; i++) if (_c[i].Closed) return true;
return false;
}
void Refresh()
{
_a5 = _b; _aB = -1e9; _M = ""; _a = null; _aS = -1e9;
_K.Clear(); _f.Clear(); _c.Clear(); _at.Clear(); _au.Clear(); _ag.Clear(); _q.Clear(); _r.Clear();
_ah.Clear(); _v.Clear(); _s.Clear(); _V.Clear(); _W.Clear(); _w.Clear(); _X.Clear(); _o.Clear(); _O.Clear(); _L.Clear(); _C.Clear(); _av.Clear(); _aw.Clear();
GridTerminalSystem.GetBlocksOfType(_aw, b => b.IsSameConstructAs(Me));
int best = -1;
for (int i = 0; i < _aw.Count; i++)
{
var b = _aw[i];
bool mine = !b.CustomName.Contains(IgnoreTag);
if (b.HasInventory) _av.Add(b);
var se = b as IMySensorBlock; if (se != null) { if (mine) _L.Add(se); continue; }
if ((b is IMyAssembler || b is IMyRefinery || b is IMyLightingBlock || b is IMyOreDetector || b is IMyTextPanel)
&& !(b.BlockDefinition.TypeIdString + b.BlockDefinition.SubtypeId).Contains("SurvivalKit")) { _C.Add((IMyFunctionalBlock)b); continue; }
var c = b as IMyShipController;
if (c != null)
{
_K.Add(c);
var sp = b as IMyTextSurfaceProvider;
int n = (sp != null ? sp.SurfaceCount : 0) + (c.IsMainCockpit ? 100 : 0);
if (n > best) { best = n; _a = c; }
continue;
}
var pn = b as IMySolarPanel; if (pn != null) _f.Add(pn);
var bat = b as IMyBatteryBlock; if (bat != null) { _au.Add(bat); continue; }
var pr = b as IMyPowerProducer; if (pr != null) { _ag.Add(pr); continue; }
var gy = b as IMyGyro; if (gy != null) { if (mine) _c.Add(gy); continue; }
var th = b as IMyThrust; if (th != null) { _at.Add(th); continue; }
var tk = b as IMyGasTank; if (tk != null) { _q.Add(tk); continue; }
var gn = b as IMyGasGenerator; if (gn != null) { if (mine) _r.Add(gn); continue; }
var lg = b as IMyLandingGear; if (lg != null) { _ah.Add(lg); continue; }
var cn = b as IMyShipConnector; if (cn != null) { _v.Add(cn); continue; }
var dr = b as IMyDoor; if (dr != null) { if (mine) _s.Add(dr); continue; }
var av = b as IMyAirVent; if (av != null) { if (mine) _V.Add(av); continue; }
var of = b as IMyOxygenFarm; if (of != null) { _W.Add(of); continue; }
IMySolarFoodGenerator fg;
if (b is IMyFunctionalBlock && b.Components != null && b.Components.TryGet<IMySolarFoodGenerator>(out fg) && fg != null) { _w.Add(fg); _X.Add(b); }
}
_y.RemoveAll(d => !_s.Contains(d));
if (_a == null) _M += "brak kokpitu\n";
if (_f.Count == 0) _M += "brak paneli\n";
if (_c.Count == 0) _M += "brak zyroskopu\n";
}
bool _e, _Y, _ay;
bool _k;
Vector3D _n;
Sm _P;
Vector3D _m, _aC, _aT;
double _x = 1;
double _aA = -1e9, _aU, _aD, _aV, _aj = SunRetrySec, _ak = -1;
double _ai = 1, _u;
Vector3D _a6;
bool _Z;
int _aa, _Q, _ab;
string _t = "";
readonly Vector3D[] _F = new Vector3D[4];
readonly double[] _R = new double[4];
IMySolarPanel Panel()
{
for (int i = 0; i < _f.Count; i++) if (!_f[i].Closed && _f[i].IsFunctional) return _f[i];
return null;
}
double Light(Vector3D n)
{
double r = 0;
for (int i = 0; i < _f.Count; i++)
{
var p = _f[i];
if (p.Closed || !p.IsFunctional || Math.Abs(Vector3D.Dot(p.WorldMatrix.Forward, n)) < 0.99) continue;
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
if (_a == null || _a.Closed) return "brak kokpitu";
if (Panel() == null) return "brak paneli";
bool gyro = false;
for (int i = 0; i < _c.Count; i++) if (!_c[i].Closed && _c[i].IsWorking) gyro = true;
if (!gyro) return "brak zyroskopu";
if (_a.GetNaturalGravity().Length() > GravityLimit) return "grawitacja";
for (int i = 0; i < _ah.Count; i++) if (!_ah[i].Closed && _ah[i].IsLocked) return "podwozie trzyma";
return Docked();
}
readonly List<IMyShipConnector> _aE = new List<IMyShipConnector>();
readonly List<IMyLandingGear> _aF = new List<IMyLandingGear>();
double _aB = -1e9;
string Docked()
{
bool any = false;
for (int i = 0; i < _v.Count; i++) if (!_v[i].Closed && _v[i].Status == MyShipConnectorStatus.Connected) any = true;
if (!any) { _aB = -1e9; return ""; }
if (_b - _aB > 5)
{
_aB = _b;
GridTerminalSystem.GetBlocksOfType(_aE, b => !b.IsSameConstructAs(Me));
GridTerminalSystem.GetBlocksOfType(_aF, b => !b.IsSameConstructAs(Me));
}
for (int i = 0; i < _v.Count; i++)
{
if (_v[i].Closed || _v[i].Status != MyShipConnectorStatus.Connected) continue;
var o = _v[i].OtherConnector;
if (!Small(o) || !_aE.Contains(o)) return "zadokowany";
}
for (int i = 0; i < _aE.Count; i++)
{
var c = _aE[i];
if (c.Closed || c.Status != MyShipConnectorStatus.Connected) continue;
var o = c.OtherConnector;
if (!Small(c) || o == null || !o.IsSameConstructAs(Me)) return "maly statek tez zadokowany";
}
for (int i = 0; i < _aF.Count; i++) if (!_aF[i].Closed && _aF[i].IsLocked) return "podwozie malego statku trzyma";
return "";
}
bool Small(IMyShipConnector o)
{
return o != null && !o.CubeGrid.IsStatic && o.CubeGrid.GridSizeEnum == MyCubeSize.Small && Me.CubeGrid.GridSizeEnum == MyCubeSize.Large;
}
bool PilotInput()
{
for (int i = 0; i < _K.Count; i++)
{
var c = _K[i];
if (c.Closed || !c.IsUnderControl) continue;
if (c.RotationIndicator.LengthSquared() > 1e-4 || Math.Abs(c.RollIndicator) > 0.01 || c.MoveIndicator.LengthSquared() > 1e-4) return true;
}
return false;
}
void NewSearch()
{
_P = Sm.Resume; _Q = _ab = 0; _u = 0; _Z = false; _aj = SunRetrySec; _aU = _b;
}
void AimTick()
{
string why = Blocked();
bool input = why.Length == 0 && PilotInput();
if (why.Length > 0 || input) { _aA = _b; NewSearch(); }
if (why.Length > 0 || input || _b - _aA < SunDelay)
{
FreeGyros();
_t = why.Length > 0 ? why : "sterujesz Ty";
return;
}
Vector3D n = Panel().WorldMatrix.Forward;
if (_aT == Vector3D.Zero || Angle(n, _aT) > 0.01) { _aT = n; _aU = _b; }
bool still = _b - _aU > 2.5;
switch (_P)
{
case Sm.Resume:
_t = "start";
if (_ay) Go(_m, n); else StartProbe(n);
break;
case Sm.Probe:
_t = "szukam " + (_aa + 1) + "/4";
if (TooLong()) break;
if (Turn(n, _F[_aa]) > 0.03 || !still) break;
_F[_aa] = n; _R[_aa] = Light(n);
_aD = _b;
if (++_aa >= 4) Solve(n);
break;
case Sm.Go:
_t = "obracam";
if (TooLong()) break;
if (Turn(n, _aC) > 0.03 || !still) break;
Arrived(n);
break;
case Sm.Hold:
_t = _k ? "gora do slonca" : "na sloncu";
if (Angle(n, _aC) > 0.05) { Go(_aC, n); break; }
if (Light(n) >= _x * 0.92) _ak = -1;
else if (_ak < 0) _ak = _b;
else if (_b - _ak > 5) StartProbe(n);
break;
case Sm.Wait:
_t = _a7 + ", proba za " + Math.Max(0, _aV - _b).ToString("0") + " s";
if (_b >= _aV) { _Q = _ab = 0; _u = 0; _Z = false; _P = Sm.Resume; }
break;
}
}
void Arrived(Vector3D n)
{
double r = Light(n);
if (_Z) { Settle(n, r); return; }
bool exact = Math.Abs(r - _x) <= _x * 0.015;
if (!exact && (_Q < 2 || r < _x * 0.9)) { Retry(n, n); return; }
if (r > _u) { _u = r; _a6 = n; }
if (_u < _ai * 0.8 && _ab < 2)
{
_ab++; _Q = 0;
Vector3D a = Vector3D.CalculatePerpendicularVector(n);
StartProbe(_ab == 1 ? a : Vector3D.Cross(n, a));
return;
}
if (r < _u * 0.95) { Back(n); return; }
Settle(n, r);
}
void Back(Vector3D n) { _Z = true; _m = _a6; _x = _u; _Q = 2; Go(_m, n); }
void Dark(Vector3D n) { if (_u > 0 && !_Z) Back(n); else WaitFor("cien"); }
void Settle(Vector3D n, double r)
{
if (r < 0.02) { WaitFor("cien"); return; }
Vector3D up = _a.WorldMatrix.Up;
if (_n == Vector3D.Zero) { if (_k) _n = Vector3D.Dot(n, up) < 0 ? -n : n; }
else if (r >= _ai * 0.8) _n = Vector3D.Dot(n, _n) < 0 ? -n : n;
_ai = Math.Max(_u, r); _x = r; _m = n; _u = 0; _ab = 0; _Z = false;
_P = Sm.Hold; _Q = 0; _aj = SunRetrySec; _ak = -1; FreeGyros();
}
Vector3D Want(Vector3D s, Vector3D n)
{
double d = _k && _n != Vector3D.Zero ? Vector3D.Dot(s, _n) * Vector3D.Dot(n, _a.WorldMatrix.Up) : Vector3D.Dot(s, n);
return d < 0 ? -s : s;
}
void Go(Vector3D s, Vector3D n)
{
_aC = Want(s, n);
_aD = _b; _P = Sm.Go;
}
void StartProbe(Vector3D n)
{
Vector3D a = Vector3D.CalculatePerpendicularVector(n), b = Vector3D.Cross(n, a);
double c = Math.Cos(MathHelper.ToRadians(ProbeDeg)), s = Math.Sin(MathHelper.ToRadians(ProbeDeg));
_F[0] = n;
for (int i = 0; i < 3; i++)
{
double w = Math.PI * 2 / 3 * i;
_F[i + 1] = n * c + (a * Math.Cos(w) + b * Math.Sin(w)) * s;
}
_aa = 0; _aD = _b; _P = Sm.Probe;
}
bool TooLong()
{
if (_b - _aD < 60) return false;
WaitFor("statek sie nie obraca");
return true;
}
void WaitFor(string why)
{
FreeGyros();
_a7 = why; _P = Sm.Wait; _aV = _b + _aj;
_aj = Math.Min(600, _aj * 2);
}
string _a7 = "";
void Retry(Vector3D n, Vector3D from)
{
if (++_Q >= 3) Dark(n); else StartProbe(from);
}
void Solve(Vector3D n)
{
double top = 0, xx = 1e-9, xy = 0, xz = 0, yy = 1e-9, yz = 0, zz = 1e-9;
for (int i = 0; i < 4; i++)
{
var p = _F[i]; top = Math.Max(top, _R[i]);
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
for (int i = 0; i < 4; i++) q += _F[i] * (i > 0 && (m >> (i - 1) & 1) == 1 ? -_R[i] : _R[i]);
Vector3D s = new Vector3D(c0 * q.X + c1 * q.Y + c2 * q.Z, c1 * q.X + e1 * q.Y + e2 * q.Z, c2 * q.X + e2 * q.Y + g2 * q.Z) / det;
double err = 0;
for (int i = 0; i < 4; i++) { double d = Math.Abs(Vector3D.Dot(_F[i], s)) - _R[i]; err += d * d; }
if (err < best) { best = err; sun = s; }
}
double len = sun.Length();
if (len < top * 0.97 || Math.Sqrt(best / 4) > 0.02 * len)
{
int k = 0;
for (int i = 1; i < 4; i++) if (_R[i] > _R[k]) k = i;
Retry(n, _F[k]);
return;
}
_m = sun / len; _x = len; _ay = true;
Go(_m, n);
}
static double Angle(Vector3D a, Vector3D b) { return Math.Atan2(Vector3D.Cross(a, b).Length(), Vector3D.Dot(a, b)); }
double Turn(Vector3D n, Vector3D t)
{
Vector3D ax = Vector3D.Cross(n, t);
double ang = Angle(n, t), l = ax.Length();
if (l < 0.05 && ang > 1)
{
Vector3D f = _a.WorldMatrix.Forward;
if (Math.Abs(Vector3D.Dot(f, n)) > 0.9) f = _a.WorldMatrix.Right;
ax = f - n * Vector3D.Dot(f, n); l = ax.Length();
}
Vector3D w = l > 1e-6 ? ax / l * (Math.Min(TurnRate, ang) * AttitudeSign) : Vector3D.Zero;
_Y = true;
for (int i = 0; i < _c.Count; i++)
{
var g = _c[i];
if (g.Closed) continue;
Vector3D v = Vector3D.TransformNormal(w, MatrixD.Transpose(g.WorldMatrix));
g.Pitch = (float)v.X; g.Yaw = (float)v.Y; g.Roll = (float)v.Z;
if (!g.GyroOverride) g.GyroOverride = true;
}
return ang;
}
double _aG = -1;
void GyroTick()
{
_aG = -1;
if (GyroAccel <= 0 || _S <= 0 || _a == null || _a.Closed) return;
double nm = 0;
for (int i = 0; i < _c.Count; i++)
{
var g = _c[i];
if (g.Closed || !g.IsWorking) continue;
bool pro = g.BlockDefinition.SubtypeId.Contains("Prototech");
nm += g.CubeGrid.GridSizeEnum == MyCubeSize.Large ? (pro ? 201.6e6 : 33.6e6) : (pro ? 4.48e6 : 0.448e6);
}
if (nm <= 0) return;
var cg = Me.CubeGrid;
double len = ((cg.Max - cg.Min).AbsMax() + 1) * cg.GridSize;
double want = MathHelper.Clamp(GyroAccel * _S * len * len / 28 / nm, 0.01, 1);
for (int i = 0; i < _c.Count; i++)
{
var g = _c[i];
if (g.Closed) continue;
if (Math.Abs(g.GyroPower - want) > want * 0.05) g.GyroPower = (float)want;
if (g.IsWorking) _aG = g.GyroPower;
}
}
void FreeGyros()
{
if (!_Y) return;
_Y = false;
for (int i = 0; i < _c.Count; i++)
if (!_c[i].Closed) { _c[i].GyroOverride = false; _c[i].Pitch = _c[i].Yaw = _c[i].Roll = 0; }
}
double _z = -1, _aW, _ac, _A, _T, _B, _aX;
double _g = -1, _i = -1, _G  , _H, _aH, _aS = -1e9;
double _aI, _al;
double _aJ, _aY;
double _S, _ad, _aK, _am, _an, _U = -1;
bool _I, _aL;
readonly Queue<double> _ae = new Queue<double>(), _aZ = new Queue<double>();
readonly double[] _J = new double[6], _aM = new double[6];
static double H2Flow(IMyThrust t)
{
string s = t.BlockDefinition.SubtypeId;
if (!s.Contains("Hydrogen")) return 0;
bool big = s.Contains("LargeHydrogen");
return (t.CubeGrid.GridSizeEnum == MyCubeSize.Large ? (big ? 7.5 : 1.25) : (big ? 0.6 : 0.125)) / 0.001556;
}
void Measure()
{
double stored = 0, bin = 0, bout = 0; _ac = 0;
for (int i = 0; i < _au.Count; i++)
{
var b = _au[i];
if (b.Closed || !b.IsFunctional) continue;
stored += b.CurrentStoredPower; _ac += b.MaxStoredPower; bin += b.CurrentInput; bout += b.CurrentOutput;
}
_A = bin * 0.8 - bout;
_ae.Enqueue(_b); _aZ.Enqueue(stored);
while (_ae.Count > 31) { _ae.Dequeue(); _aZ.Dequeue(); }
if (_ae.Count >= 6 && _b - _ae.Peek() > 4) _A = (stored - _aZ.Peek()) * 3600 / (_b - _ae.Peek());
_aW = stored; _z = _ac > 0 ? stored / _ac : -1;
_B = bout - bin;
for (int i = 0; i < _ag.Count; i++) if (!_ag[i].Closed) _B += _ag[i].CurrentOutput;
_B = Math.Max(0, _B);
_T = 0;
for (int i = 0; i < _f.Count; i++) if (!_f[i].Closed) _T += _f[i].MaxOutput;
var pn = Panel();
_aX = pn != null ? Light(pn.WorldMatrix.Forward) : 0;
double co = 0, fo = 0, ch = 0, fh = 0; _G = _aJ = _aY = 0;
for (int i = 0; i < _q.Count; i++)
{
var t = _q[i];
if (t.Closed || !t.IsFunctional) continue;
if (t.BlockDefinition.SubtypeId.Contains("Hydrogen")) { ch += t.Capacity; fh += t.Capacity * t.FilledRatio; if (!t.Stockpile && t.IsWorking) _G += t.Capacity * t.FilledRatio; }
else { co += t.Capacity; fo += t.Capacity * t.FilledRatio; if (t.IsWorking) { _aJ += t.Capacity; _aY += t.Capacity * (1 - t.FilledRatio); } }
}
_g = co > 0 ? fo / co : -1; _i = ch > 0 ? fh / ch : -1;
if (_b - _aS >= 10) { _aS = _b; CountItems(true); }
else if (_a0) CountItems(false);
_a0 = false;
StopTick();
}
void CountItems(bool moveBottles)
{
_H = _aH = _aI = _al = _ao = _ap = 0;
for (int i = 0; i < _av.Count; i++)
{
var b = _av[i];
if (b.Closed) continue;
for (int k = 0; k < b.InventoryCount; k++)
{
_l.Clear();
b.GetInventory(k).GetItems(_l);
for (int j = 0; j < _l.Count; j++)
{
string s = _l[j].Type.SubtypeId;
if (s == "Ice") _H += (double)_l[j].Amount;
else if (s == "Algae") _aH += (double)_l[j].Amount;
else if (s == "HydrogenBottle" || s == "OxygenBottle")
{
double n = (double)_l[j].Amount;
if (b is IMyGasTank) { _ao += n; continue; }
_ap += n;
if (moveBottles && BottleControl && b is IMyCargoContainer && !b.CustomName.Contains(IgnoreTag)) { _a1.Add(b.GetInventory(k)); _aq.Add(_l[j]); }
}
else if (_l[j].Type.TypeId.EndsWith("ConsumableItem"))
{
double fd = Food(s);
if (fd > 0) { _aI += (double)_l[j].Amount; _al += fd * (double)_l[j].Amount; }
}
}
}
}
for (int i = 0; i < _aq.Count; i++)
if (ToTank(_a1[i], _aq[i])) { double n = (double)_aq[i].Amount; _ap -= n; _ao += n; }
_aq.Clear(); _a1.Clear();
}
double _ao, _ap;
readonly List<IMyInventory> _a1 = new List<IMyInventory>();
readonly List<MyInventoryItem> _aq = new List<MyInventoryItem>();
void AutoRefill()
{
for (int i = 0; BottleControl && i < _q.Count; i++)
if (!_q[i].Closed && !_q[i].CustomName.Contains(IgnoreTag)) _q[i].AutoRefillBottles = true;
}
bool ToTank(IMyInventory from, MyInventoryItem it)
{
bool h = it.Type.SubtypeId == "HydrogenBottle";
IMyInventory to = null; double most = 0;
for (int i = 0; i < _q.Count; i++)
{
var t = _q[i];
if (t.Closed || !t.IsWorking || !t.AutoRefillBottles || t.FilledRatio <= most || t.CustomName.Contains(IgnoreTag) || t.BlockDefinition.SubtypeId.Contains("Hydrogen") != h) continue;
var v = t.GetInventory(0);
if (v == null || !v.CanItemsBeAdded(it.Amount, it.Type) || !from.CanTransferItemTo(v, it.Type)) continue;
to = v; most = t.FilledRatio;
}
return to != null && from.TransferItemTo(to, it);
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
_aK = _am = _an = 0; _I = false; _ad = 0; _U = -1; _aL = true;
if (_a == null || _a.Closed) return;
_S = _a.CalculateShipMass().PhysicalMass;
_aL = _a.DampenersOverride;
MatrixD inv = MatrixD.Transpose(_a.WorldMatrix);
Vector3D vw = _a.GetShipVelocities().LinearVelocity;
Vector3D v = Vector3D.TransformNormal(vw, inv), g = Vector3D.TransformNormal(_a.GetNaturalGravity(), inv);
_ad = vw.Length();
for (int i = 0; i < 6; i++) _J[i] = _aM[i] = 0;
for (int i = 0; i < _at.Count; i++)
{
var t = _at[i];
if (t.Closed || !t.IsWorking) continue;
double fl = H2Flow(t);
Vector3D d = Vector3D.TransformNormal(t.WorldMatrix.Backward, inv);
for (int k = 0; k < 3; k++)
{
double c = d.GetDim(k);
if (Math.Abs(c) < 0.9) continue;
int q = k * 2 + (c > 0 ? 0 : 1);
_J[q] += t.MaxEffectiveThrust; _aM[q] += fl;
}
}
if (_S <= 0) return;
double m2 = 0;
for (int k = 0; k < 3; k++)
{
double s = v.GetDim(k), a = Math.Abs(s);
if (a < 0.3) continue;
int q = k * 2 + (s > 0 ? 1 : 0);
double dec = _J[q] / _S - g.GetDim(k) * Math.Sign(s);
if (_J[q] <= 0 || dec < 0.05) { _I = true; continue; }
double sec = a / dec, m = a * sec / 2;
m2 += m * m; _am = Math.Max(_am, sec); _an += sec * _aM[q];
}
_aK = Math.Sqrt(m2);
double need = 0;
for (int q = 4; q < 6; q++) if (_J[q] > 0) need += 100 * _S / _J[q] * _aM[q];
if (_i >= 0 && _J[4] > 0 && _J[5] > 0 && need > 0) _U = _G / need;
}
bool _h, _a8, _aN;
string _p = "";
void GenTick()
{
bool any = false, lit = false;
for (int i = 0; i < _r.Count; i++)
if (!_r[i].Closed && _r[i].IsFunctional) { any = true; if (_r[i].Enabled) lit = true; }
if (!any) { _h = false; _p = "brak"; return; }
if (!GenControl) { _h = lit; _p = lit ? "wl" : "wyl"; return; }
if (_g < 0 && _i < 0) { _h = lit; _p = "brak zbiornikow"; return; }
if (!_a8) { _a8 = true; _h = lit; }
bool low = _g >= 0 && _g < GenOnPct || _i >= 0 && _i < GenOnPct;
bool full = (_g < 0 || _g >= GenOffPct) && (_i < 0 || _i >= GenOffPct);
_aN = _z >= 0 && _z < GenMinBat + (_aN ? 0.05 : 0) && !(_g >= 0 && _g < O2Alarm);
if (_H <= 0) { _h = false; _p = "brak lodu"; }
else if (_aN) { _h = false; _p = "slaba bateria"; }
else if (full) { _h = false; _p = "pelne"; }
else if (low) _h = true;
if (_h) _p = "pracuje";
else if (_H > 0 && !_aN && !full) _p = "czeka <" + (GenOnPct * 100).ToString("0") + "%";
for (int i = 0; i < _r.Count; i++)
if (!_r[i].Closed && _r[i].Enabled != _h) _r[i].Enabled = _h;
}
bool _D;
double _a9;
string _E = "";
int _a2, _aO;
readonly List<long> _N = new List<long>();
readonly HashSet<long> _a3 = new HashSet<long>();
readonly List<MyDetectedEntityInfo> _af = new List<MyDetectedEntityInfo>();
void SensorSetup()
{
for (int i = 0; AwayControl && i < _L.Count; i++)
{
var s = _L[i]; var m = s.WorldMatrix;
s.DetectPlayers = s.DetectOwner = s.DetectFriendly = true;
s.LeftExtend = Reach(s, m.Left); s.RightExtend = Reach(s, m.Right);
s.TopExtend = Reach(s, m.Up); s.BottomExtend = Reach(s, m.Down);
s.FrontExtend = Reach(s, m.Forward); s.BackExtend = Reach(s, m.Backward);
}
}
float Reach(IMySensorBlock s, Vector3D d)
{
var g = Me.CubeGrid; double far = 0;
for (int k = 0; k < 8; k++)
{
var c = new Vector3I((k & 1) == 0 ? g.Min.X : g.Max.X, (k & 2) == 0 ? g.Min.Y : g.Max.Y, (k & 4) == 0 ? g.Min.Z : g.Max.Z);
far = Math.Max(far, Vector3D.Dot(g.GridIntegerToWorld(c) - s.GetPosition(), d));
}
return (float)MathHelper.Clamp(far + g.GridSize / 2 + SensorMargin, 1, s.MaxRange);
}
void AwayTick()
{
_aO = 0; _a3.Clear();
bool eye = false, dark = false;
for (int i = 0; i < _K.Count; i++) if (!_K[i].Closed && _K[i].IsUnderControl) _aO++;
for (int i = 0; i < _L.Count; i++)
{
var s = _L[i];
if (s.Closed || !s.IsFunctional || !s.Enabled || !s.DetectPlayers) continue;
if (!s.IsWorking) { dark = true; continue; }
eye = true; _af.Clear();
s.DetectedEntities(_af);
for (int j = 0; j < _af.Count; j++) if (_af[j].Type == MyDetectedEntityType.CharacterHuman && _af[j].Relationship != MyRelationsBetweenPlayerAndBlock.Enemies) _a3.Add(_af[j].EntityId);
}
_a2 = _a3.Count;
if (!AwayControl || _a2 + _aO > 0 || !eye && !(dark && _D)) { _a9 = _b; if (_D) Wake(); }
else if (eye && !_D && _b - _a9 >= AwayDelay) Sleep();
}
void Sleep()
{
_D = true; _N.Clear();
for (int i = 0; i < _C.Count; i++)
{
var b = _C[i];
if (b.Closed || !b.Enabled || b.CustomName.Contains(IgnoreTag)) continue;
b.Enabled = false; _N.Add(b.EntityId);
}
_E = "";
if (_e && _k) return;
_E = _e ? "1" : "0";
FreeGyros(); _e = _k = true; _aA = -1e9; NewSearch();
}
void Wake()
{
_D = false;
for (int i = 0; i < _C.Count; i++) if (!_C[i].Closed && _N.Contains(_C[i].EntityId)) _C[i].Enabled = true;
_N.Clear();
if (_E == "0") { _e = false; _Y = true; FreeGyros(); _t = ""; }
else if (_E == "1") { FreeGyros(); _k = false; NewSearch(); }
_E = "";
}
bool _a4, _aP;
readonly List<IMyDoor> _y = new List<IMyDoor>();
double _ar = -1;
void CabinTick()
{
if (_a == null || _a.Closed) return;
bool sits = _a.IsUnderControl;
if (sits && !_a4)
{
_ar = -1; _aP = true; _y.Clear();
for (int i = 0; i < _s.Count; i++) if (!_s[i].Closed && _s[i].Status != DoorStatus.Closed) _y.Add(_s[i]);
if (_y.Count > 0) Vents(false, false);
}
else if (!sits && _a4) { _ar = _b + CabinDelay; _aP = false; _y.Clear(); }
_a4 = sits;
for (int i = _y.Count - 1; i >= 0; i--)
{
var d = _y[i];
if (d.Closed || d.Status == DoorStatus.Closed) _y.RemoveAt(i);
else if (d.Status != DoorStatus.Closing) d.CloseDoor();
}
if (_aP && DoorsShut()) { _aP = false; Vents(false); }
if (_ar >= 0 && _b >= _ar) { _ar = -1; Vents(true); }
}
void Vents(bool empty, bool on = true)
{
for (int i = 0; i < _V.Count; i++)
{
var a = _V[i];
if (a.Closed) continue;
if (on) a.Depressurize = empty;
a.Enabled = on;
}
}
bool DoorsShut()
{
for (int i = 0; i < _s.Count; i++) if (!_s[i].Closed && _s[i].Status != DoorStatus.Closed) return false;
return true;
}
string Cabin(out Color c, out string few, out double o)
{
c = CGray; o = -1;
for (int i = 0; i < _V.Count; i++)
{
var a = _V[i];
if (a.Closed) continue;
if (!DoorsShut()) { c = CYellow; few = "drzwi"; return _y.Count > 0 ? "zamyka drzwi" : "drzwi otwarte"; }
if (!a.IsWorking) continue;
if (!a.CanPressurize) { c = CRed; few = "dziura"; return "nieszczelna"; }
o = a.GetOxygenLevel(); few = Pct(o);
if (!a.Depressurize) { c = Level(o, 0.3); return "tlen " + few; }
if (o < 0.01) return "bez tlenu";
c = CYellow;
if (_aJ <= 0) { few = "brak zb."; return "brak zbiornika"; }
if (_aY < _aJ * 0.001) { few = "pelny zb."; return "zbiornik pelny"; }
return "odsysa " + few;
}
few = "brak";
return "brak went.";
}
bool StopUnsure { get { return _G <= 0 && _an > 0; } }
bool StopShort { get { return _G > 0 && _ad > 2 && _an * StopReserve > _G; } }
void Alarms()
{
_j.Clear();
if (_I && _ad > 2) _j.Add("NIE WYHAMUJE");
if (StopUnsure && _ad > 2) _j.Add("HAMOWANIE NIEPEWNE");
if (StopShort) _j.Add("MALO H2 NA STOP");
if (_g >= 0 && _g < O2Alarm) _j.Add("MALO O2");
if (_z >= 0 && _z < BatAlarm) _j.Add("SLABA BATERIA");
if (_i >= 0 && _i < H2Alarm) _j.Add("MALO H2");
}
void BuildText()
{
_d.Clear();
_d.Append("StartShip\n").Append(_M);
for (int i = 0; i < _j.Count; i++) _d.Append("! ").Append(_j[i]).Append('\n');
_d.Append("Slonce: ").Append(_e ? _t : "wyl (argument slonce albo gora)").Append(", moc ").Append(Pct(_aX)).Append('\n');
if (_az.Length > 0) _d.Append("Polecenie: ").Append(_az).Append('\n');
_d.Append("Bateria ").Append(Pct(_z)).Append("  ").Append(Pw(_A, true)).Append("  ").Append(BatTime()).Append('\n');
_d.Append("Panele ").Append(Pw(_T)).Append(", pobor ").Append(Pw(_B)).Append('\n');
_d.Append("O2 ").Append(Pct(_g)).Append(", H2 ").Append(Pct(_i)).Append(", lod ").Append(Kg(_H)).Append('\n');
_d.Append("Jedzenie ").Append(_aI.ToString("0")).Append(" szt., sytosc ").Append(Pct(_al)).Append(", algi ").Append(_aH.ToString("0")).Append('\n');
if (_ao + _ap > 0) _d.Append("Butle: ").Append(_ao.ToString("0")).Append(" w zbiornikach, ").Append(_ap.ToString("0")).Append(" poza\n");
if (_L.Count > 0) _d.Append("Ludzie: sensor ").Append(_a2).Append(", fotele ").Append(_aO).Append(_D ? ", oszczedzanie, wylaczone " + _N.Count : "").Append('\n');
_d.Append("Generator: ").Append(_h ? "wl, " : "wyl, ").Append(_p).Append('\n');
if (_aG > 0) _d.Append("Zyroskop: moc ").Append(Pct(_aG)).Append('\n');
Color cc; string few; double lv;
_d.Append("Kabina: ").Append(Cabin(out cc, out few, out lv)).Append('\n');
_d.Append("Stop: ").Append(_I ? "nie wyhamuje" : (StopUnsure ? "niepewne, " : "") + Dist(_aK) + ", " + _am.ToString("0.0") + " s").Append(", masa ").Append(Kg(_S)).Append('\n');
_aR = _d.ToString();
}
string BatTime()
{
if (_ac <= 0 || Math.Abs(_A) < 0.0005) return "";
return _A > 0 ? "pelna " + Dur((_ac - _aW) / _A * 60) : "pusta " + Dur(_aW / -_A * 60);
}
static readonly Color CGreen = new Color(60, 220, 90), CYellow = new Color(255, 200, 40), CRed = new Color(255, 60, 45),
CCyan = new Color(70, 190, 255), CWhite = new Color(220, 230, 235), CGray = new Color(110, 120, 125),
CBarBg = new Color(35, 40, 45), CSun = new Color(255, 180, 30);
IMyTextSurface Screen(int i)
{
var p = _a as IMyTextSurfaceProvider;
if (p == null || _a.Closed || i < 0 || i >= p.SurfaceCount) return null;
var s = p.GetSurface(i);
if (s.ContentType != ContentType.SCRIPT) s.ContentType = ContentType.SCRIPT;
if (!string.IsNullOrEmpty(s.Script)) s.Script = "";
if (s.ScriptBackgroundColor != Color.Black) s.ScriptBackgroundColor = Color.Black;
return s;
}
void Draw()
{
var s = Screen(ScrFlight); if (s != null) HudFlight(s);
s = Screen(ScrEnergy); if (s != null) HudEnergy(s);
s = Screen(ScrSun); if (s != null) HudSun(s);
s = Screen(ScrGas); if (s != null) HudGas(s);
s = Screen(ScrFarm); if (s != null) HudFarm(s);
}
void HudFlight(IMyTextSurface s)
{
RectangleF v; float h;
bool al = _j.Count > 0;
var f = Frame(s, al ? _j[(int)(_b / 2) % _j.Count] : "LOT", al ? CRed : CCyan, 4, out v, out h);
Line(f, s, v, h, 0, "", "predkosc", -1, CWhite, _ad.ToString("0.0") + " m/s");
Color c = _I || StopShort ? CRed : StopUnsure ? CYellow : CGreen;
Line(f, s, v, h, 1, "", "hamowanie", -1, c, _I ? "BRAK CIAGU" : (StopUnsure ? "? " : "") + Dist(_aK) + "  " + _am.ToString("0.0") + " s");
double use = _G > 0 ? _an / _G : 0;
Line(f, s, v, h, 2, "IconHydrogen", "na stop", _I || StopUnsure ? -1 : use, c, _I || StopUnsure ? "?" : (use * 100).ToString("0.0") + "%");
Line(f, s, v, h, 3, "", "tlumiki", -1, _aL ? CGreen : CYellow, _aL ? "wl" : "WYL - dryf");
f.Dispose();
}
void HudEnergy(IMyTextSurface s)
{
RectangleF v; float h;
var f = Frame(s, "ENERGIA", CGreen, 4, out v, out h);
Line(f, s, v, h, 0, "IconEnergy", "", _z, Level(_z, BatAlarm), Pct(_z));
double sc = Math.Max(Math.Max(_T, _B), 0.001);
Line(f, s, v, h, 1, "SUN", "", _T / sc, CSun, Pw(_T));
Line(f, s, v, h, 2, "", "pobor", _B / sc, _B > _T ? CYellow : CGreen, Pw(_B));
Line(f, s, v, h, 3, "", _A >= 0 ? "laduje" : "spada", -1, _A >= 0 ? CGreen : CYellow, BatTime());
f.Dispose();
}
void HudSun(IMyTextSurface s)
{
RectangleF v; float h;
var f = Frame(s, _e && _k ? "SLONCE: GORA" : "SLONCE", _e ? CSun : CGray, 4, out v, out h);
float d = Math.Min(v.Height * 0.68f, v.Width * 0.44f), cx = v.X + v.Width * 0.25f, cy = v.Y + h * 1.5f;
Box(f, "CircleHollow", cx, cy, d, d, CGray);
Box(f, "SquareSimple", cx, cy, d * 0.1f, 2, CGray);
Box(f, "SquareSimple", cx, cy, 2, d * 0.1f, CGray);
var p = Panel();
double ang = -1;
if (_ay && p != null && _a != null && !_a.Closed)
{
Vector3D n = p.WorldMatrix.Forward, q = Want(_m, n);
ang = MathHelper.ToDegrees(Angle(n, q));
if (_k && Vector3D.Dot(n, _a.WorldMatrix.Up) < 0) q = -q;
Vector3D fw = _a.WorldMatrix.Forward, rt = _a.WorldMatrix.Right;
SunIcon(f, cx + (float)Vector3D.Dot(q, rt) * d / 2, cy - (float)Vector3D.Dot(q, fw) * d / 2, d * 0.26f, ang > 90 ? CGray : CSun);
}
float x = v.X + v.Width * 0.52f, w = v.Width * 0.46f;
double r = _aX;
Txt(f, s, Pct(r), x, v.Y + h * 0.8f, w, h * 1.3f, r > 0.9 ? CGreen : r > 0.5 ? CYellow : CRed, TextAlignment.LEFT);
Txt(f, s, ang < 0 ? "kat ?" : "kat " + ang.ToString("0") + "\u00b0", x, v.Y + h * 2.1f, w, h * 0.8f, CWhite, TextAlignment.LEFT);
Txt(f, s, _e ? _t : "wylaczone", v.Center.X, v.Y + h * 3.5f, v.Width * 0.94f, h * 0.75f, _e ? CWhite : CGray, TextAlignment.CENTER);
f.Dispose();
}
void HudGas(IMyTextSurface s)
{
RectangleF v;
var f = Open(s, out v);
bool low = _p == "slaba bateria";
Tile(f, s, v, 6, 0, "IconHydrogen", _i, Level(_i, H2Alarm), Pct(_i));
Tile(f, s, v, 6, 1, "IconOxygen", _g, Level(_g, O2Alarm), Pct(_g));
Tile(f, s, v, 6, 2, "MyObjectBuilder_Ore/Ice", -1, _H > 0 ? CWhite : CRed, _H > 0 ? Kg(_H) : "brak");
Tile(f, s, v, 6, 3, "GEN", -1, _h ? CGreen : low ? CYellow : CGray, _h ? "wl" : low ? "bateria" : _p == "brak" ? "brak" : "wyl");
Tile(f, s, v, 6, 4, "MyObjectBuilder_Component/Thrust", -1, _U < 0 ? CGray : _U < 1 ? CRed : _U < 3 ? CYellow : CWhite, _U < 0 ? "-" : "x" + Math.Floor(_U).ToString("0"));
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
readonly List<double> _o = new List<double>();
readonly List<double> _O = new List<double>();
double _as = -1;
bool _a0;
void AlgaeTick()
{
while (_o.Count < _w.Count) { _o.Add(-1); _O.Add(1); }
double next = -1; int near = -1; bool any = false, ready = false;
for (int i = 0; i < _w.Count; i++)
{
if (_X[i].Closed || !_X[i].IsWorking) { _o[i] = -1; _O[i] = 1; continue; }
any = true;
double rate = _w[i].ItemsPerMinute, t = _w[i].TimeRemainingUntilNextBatch;
if (rate <= 0) continue;
double l = MathHelper.Clamp(t * rate / 60, 0, 1);
if (_o[i] >= 0 && l > _o[i] + 0.5) ready = true;
_o[i] = l;
if (next < 0 || t < next) { next = t; near = i; }
}
if (!any) { _as = -1; return; }
for (int i = 0; i < _w.Count; i++) if (_o[i] >= 0 && (ready || _o[i] > _O[i])) _O[i] = _o[i];
if (ready) _a0 = true;
if (near >= 0) _as = _O[near] > 0 ? 1 - _o[near] / _O[near] : 0;
else if (_as < 0) _as = 0;
}
void HudFarm(IMyTextSurface s)
{
RectangleF v;
var f = Open(s, out v);
AlgaeTick();
double o = -1, rate = 0; int n = 0;
for (int i = 0; i < _W.Count; i++) if (!_W[i].Closed) o = Math.Max(o, _W[i].IsWorking ? _W[i].GetOutput() : 0);
for (int i = 0; i < _w.Count; i++) if (!_X[i].Closed && _X[i].IsWorking) { n++; rate += _w[i].ItemsPerMinute * 60; }
Tile(f, s, v, 4, 0, "*IconOxygen", o, o < 0 ? CGray : Level(o, 0.3), o < 0 ? "brak" : Pct(o));
Tile(f, s, v, 4, 1, "*MyObjectBuilder_PhysicalObject/Algae", -1, n == 0 ? CGray : rate > 0 ? CGreen : CRed, n == 0 ? "brak" : rate > 0 ? rate.ToString(rate < 10 ? "0.0" : "0") + "/h" : "stoi");
Tile(f, s, v, 4, 2, "MyObjectBuilder_PhysicalObject/Algae", _as, CWhite, _aH.ToString("0"), true);
Tile(f, s, v, 4, 3, "MyObjectBuilder_ConsumableItem/MealPack_SteakDinner", -1, _al < 0.5 ? CRed : _al < 1.5 ? CYellow : CGreen, _aI.ToString("0"));
f.Dispose();
}
static Color Level(double r, double alarm) { return r < alarm ? CRed : r < alarm * 2 ? CYellow : CGreen; }
MySpriteDrawFrame Open(IMyTextSurface s, out RectangleF view)
{
view = new RectangleF((s.TextureSize - s.SurfaceSize) / 2f, s.SurfaceSize);
var f = s.DrawFrame();
if (_ax / 30 % 2 == 1) f.Add(new MySprite());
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
_aQ.Clear(); _aQ.Append(t);
Vector2 one = s.MeasureStringInPixels(_aQ, "White", 1f);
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
static string Dist(double m) { return m >= 1000 ? (m / 1000).ToString("0.0") + " km" : m.ToString("0") + " m"; }
static string Dur(double min) { return min >= 6000 ? ">99 h" : min >= 120 ? (min / 60).ToString("0.0") + " h" : Math.Max(0, min).ToString("0") + " min"; }
static string Pw(double mw, bool sign = false)
{
return Math.Abs(mw) >= 0.9995 ? mw.ToString(sign ? "+0.0;-0.0" : "0.0") + " MW" : (mw * 1000).ToString(sign ? "+0;-0;0" : "0") + " kW";
}

// SEAI ADDITION: Survival Kit supply display only.
// Survival Kit display only; independent of the original flight/control state.
readonly SEAISurvivalKitInfo _seaiSurvivalKitInfo = new SEAISurvivalKitInfo();
class SEAISurvivalKitInfo
{
const string SurvivalKitName = ""; // Empty = all kits on the PB grid.
const string HydrogenTag = "[H2]", OxygenTag = "[O2]";
IMyProgrammableBlock Me;
readonly List<IMyTerminalBlock> ownBlocks = new List<IMyTerminalBlock>();
readonly List<IMyTerminalBlock> survivalKits = new List<IMyTerminalBlock>();
readonly List<MyInventoryItem> foodItems = new List<MyInventoryItem>();
readonly MyItemType algaeType = new MyItemType("MyObjectBuilder_PhysicalObject", "Algae");
readonly StringBuilder measure = new StringBuilder();
readonly Color black = new Color(0, 0, 0);
readonly Color white = new Color(225, 241, 252);
readonly Color dim = new Color(160, 186, 202);
readonly Color green = new Color(100, 245, 164);
readonly Color amber = new Color(255, 195, 70);
readonly Color red = new Color(255, 100, 100);
IMyTextSurface screen;
Vector2 origin;
float scale, height;
double stored, capacity, hydrogen, hydrogenCapacity, oxygen, oxygenCapacity;
double foodCount, algaeCount, lastScan = -1e9;
int disabledBatteries, h2Stockpile, h2Off, o2Stockpile, o2Off;
long scannedGrid;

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

public void Update(IMyGridTerminalSystem terminal, IMyProgrammableBlock pb, double now)
{
    Me = pb;
    if (now - lastScan >= 5 || scannedGrid != Me.CubeGrid.EntityId)
    {
        terminal.GetBlocksOfType(ownBlocks, b => b.CubeGrid == Me.CubeGrid);
        survivalKits.Clear();
        foreach (var b in ownBlocks)
            if (b.BlockDefinition.TypeIdString == "MyObjectBuilder_SurvivalKit" &&
                (SurvivalKitName.Length == 0 || b.CustomName == SurvivalKitName)) survivalKits.Add(b);
        lastScan = now;
        scannedGrid = Me.CubeGrid.EntityId;
    }
    if (survivalKits.Count == 0) return;
    ReadSupplies();
    DrawSurvivalKits();
}

bool Own(IMyTerminalBlock block)
{
    return block != null && !block.Closed && block.CubeGrid == Me.CubeGrid;
}

void ReadSupplies()
{
    stored = capacity = hydrogen = hydrogenCapacity = oxygen = oxygenCapacity = 0;
    foodCount = algaeCount = 0;
    disabledBatteries = h2Stockpile = h2Off = o2Stockpile = o2Off = 0;
    foreach (var b in ownBlocks)
    {
        if (!Own(b)) continue;
        var battery = b as IMyBatteryBlock;
        if (battery != null)
        {
            stored += battery.CurrentStoredPower;
            capacity += battery.MaxStoredPower;
            if (!battery.IsWorking) disabledBatteries++;
        }
        var tank = b as IMyGasTank;
        if (tank != null)
        {
            int gas = TankKind(tank);
            if (gas == 1)
            {
                hydrogenCapacity += tank.Capacity;
                hydrogen += tank.Capacity * tank.FilledRatio;
                if (tank.Stockpile) h2Stockpile++;
                if (!tank.IsWorking) h2Off++;
            }
            else if (gas == 2)
            {
                oxygenCapacity += tank.Capacity;
                oxygen += tank.Capacity * tank.FilledRatio;
                if (tank.Stockpile) o2Stockpile++;
                if (!tank.IsWorking) o2Off++;
            }
        }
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

string CompactLitres(double litres)
{
    if (litres >= 1000000) return (litres / 1000000).ToString("0.00") + " ML";
    if (litres >= 10000) return (litres / 1000).ToString("0.0") + " kL";
    return litres.ToString("0") + " L";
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

void Rect(MySpriteDrawFrame frame, float x, float y, float width, float h, Color color)
{
    frame.Add(new MySprite(SpriteType.TEXTURE, "SquareSimple", origin + new Vector2(x + width / 2, y + h / 2) * scale,
        new Vector2(width, h) * scale, color));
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
}
