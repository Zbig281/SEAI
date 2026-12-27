// ------- CONFIG -------
const double SunDelay = 5;             // s after the pilot's last input before the ship turns to the sun
const double TurnRate = 0.25;          // rad/s, fastest turn to the sun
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
// Cockpit screen for each view, -1 = none (OpenCockpitLarge: 0 middle, 1 top left, 2 top right, 3 bottom left, 4 bottom right)
const int ScrFlight = 0, ScrEnergy = 1, ScrSun = 2, ScrGas = 3, ScrFarm = 4;
const string IgnoreTag = "Ignore";     // generators, gyros, doors and air vents with this in the name are left alone
// ----------------------
enum Sm { Resume, Probe, Go, Hold, Wait }
IMyShipController _b;
readonly List<IMyShipController> _Z = new List<IMyShipController>();
readonly List<IMySolarPanel> _d = new List<IMySolarPanel>();
readonly List<IMyGyro> _c = new List<IMyGyro>();
readonly List<IMyThrust> _aa = new List<IMyThrust>();
readonly List<IMyBatteryBlock> _ab = new List<IMyBatteryBlock>();
readonly List<IMyPowerProducer> _O = new List<IMyPowerProducer>();
readonly List<IMyGasTank> _ac = new List<IMyGasTank>();
readonly List<IMyGasGenerator> _k = new List<IMyGasGenerator>();
readonly List<IMyLandingGear> _P = new List<IMyLandingGear>();
readonly List<IMyShipConnector> _Q = new List<IMyShipConnector>();
readonly List<IMyDoor> _n = new List<IMyDoor>();
readonly List<IMyAirVent> _E = new List<IMyAirVent>();
readonly List<IMyOxygenFarm> _F = new List<IMyOxygenFarm>();
readonly List<IMySolarFoodGenerator> _G = new List<IMySolarFoodGenerator>();
readonly List<IMyTerminalBlock> _ad = new List<IMyTerminalBlock>();
readonly List<IMyTerminalBlock> _ae = new List<IMyTerminalBlock>();
readonly List<IMyTerminalBlock> _af = new List<IMyTerminalBlock>();
readonly List<MyInventoryItem> _H = new List<MyInventoryItem>();
readonly List<string> _i = new List<string>();
readonly StringBuilder _j = new StringBuilder(), _as = new StringBuilder();
string _z = "", _at = "";
int _ag;
double _a, _aF;
public Program()
{
Runtime.UpdateFrequency = UpdateFrequency.Update10;
Refresh();
_R = true; FreeGyros();
var p = (Storage ?? "").Split(';');
double x, y, z, a;
if (p.Length >= 5 && double.TryParse(p[1], out x) && double.TryParse(p[2], out y) && double.TryParse(p[3], out z) && double.TryParse(p[4], out a))
{
_l = p[0] == "1";
Vector3D s = new Vector3D(x, y, z);
if (s.LengthSquared() > 0.5 && a > 0) { _f = Vector3D.Normalize(s); _o = a; _ah = true; }
if (p.Length >= 6 && double.TryParse(p[5], out a) && a > 0) _ai = a;
}
}
public void Save()
{
Storage = (_l ? "1" : "0") + ";" + _f.X + ";" + _f.Y + ";" + _f.Z + ";" + _o + ";" + _ai;
}
public void Main(string arg, UpdateType u)
{
try { Run(arg); }
catch (Exception) { FreeGyros(); throw; }
}
void Run(string arg)
{
_ag++;
_a += Runtime.TimeSinceLastRun.TotalSeconds;
arg = (arg ?? "").Trim().ToLowerInvariant();
if (arg.Length > 0) Command(arg);
if (_z.Length == 0 && (_ag % 12 == 0) && KeyBlockGone()) { FreeGyros(); Refresh(); }
else if (_z.Length > 0 && _a - _aF > 30) Refresh();
if (_l) AimTick();
if (CabinControl) CabinTick();
if (_ag % 6 == 0 || _at.Length == 0) { Measure(); GenTick(); Alarms(); Draw(); BuildText(); }
Echo(_at);
Echo("Runtime " + Runtime.LastRunTimeMs.ToString("0.000") + " ms, instr " + Runtime.CurrentInstructionCount);
}
void Command(string arg)
{
if (arg == "slonce" && !_l) { _l = true; _au = -1e9; NewSearch(); }
else if (arg == "slonce" || arg == "stop") { _l = false; _R = true; FreeGyros(); _t = ""; }
else if (arg == "refresh") { FreeGyros(); Refresh(); NewSearch(); }
}
bool KeyBlockGone()
{
if (_b == null || _b.Closed) return true;
for (int i = 0; i < _d.Count; i++) if (_d[i].Closed) return true;
for (int i = 0; i < _c.Count; i++) if (_c[i].Closed) return true;
return false;
}
void Refresh()
{
_aF = _a; _z = ""; _b = null; _av = -1e9;
_Z.Clear(); _d.Clear(); _c.Clear(); _aa.Clear(); _ab.Clear(); _O.Clear(); _ac.Clear(); _k.Clear();
_P.Clear(); _Q.Clear(); _n.Clear(); _E.Clear(); _F.Clear(); _G.Clear(); _ad.Clear(); _ae.Clear(); _af.Clear();
GridTerminalSystem.GetBlocksOfType(_af, b => b.IsSameConstructAs(Me));
int best = -1;
for (int i = 0; i < _af.Count; i++)
{
var b = _af[i];
bool mine = !b.CustomName.Contains(IgnoreTag);
if (b.HasInventory) _ae.Add(b);
var c = b as IMyShipController;
if (c != null)
{
_Z.Add(c);
var sp = b as IMyTextSurfaceProvider;
int n = (sp != null ? sp.SurfaceCount : 0) + (c.IsMainCockpit ? 100 : 0);
if (n > best) { best = n; _b = c; }
continue;
}
var pn = b as IMySolarPanel; if (pn != null) _d.Add(pn);
var bat = b as IMyBatteryBlock; if (bat != null) { _ab.Add(bat); continue; }
var pr = b as IMyPowerProducer; if (pr != null) { _O.Add(pr); continue; }
var gy = b as IMyGyro; if (gy != null) { if (mine) _c.Add(gy); continue; }
var th = b as IMyThrust; if (th != null) { _aa.Add(th); continue; }
var tk = b as IMyGasTank; if (tk != null) { _ac.Add(tk); continue; }
var gn = b as IMyGasGenerator; if (gn != null) { if (mine) _k.Add(gn); continue; }
var lg = b as IMyLandingGear; if (lg != null) { _P.Add(lg); continue; }
var cn = b as IMyShipConnector; if (cn != null) { _Q.Add(cn); continue; }
var dr = b as IMyDoor; if (dr != null) { if (mine) _n.Add(dr); continue; }
var av = b as IMyAirVent; if (av != null) { if (mine) _E.Add(av); continue; }
var of = b as IMyOxygenFarm; if (of != null) { _F.Add(of); continue; }
IMySolarFoodGenerator fg;
if (b is IMyFunctionalBlock && b.Components != null && b.Components.TryGet<IMySolarFoodGenerator>(out fg) && fg != null) { _G.Add(fg); _ad.Add(b); }
}
if (_b == null) _z += "brak kokpitu\n";
if (_d.Count == 0) _z += "brak paneli\n";
if (_c.Count == 0) _z += "brak zyroskopu\n";
}
bool _l, _R, _ah;
Sm _A;
Vector3D _f, _aj, _aw;
double _o = 1;
double _au = -1e9, _ax, _ak, _ay, _S = SunRetrySec, _T = -1;
double _ai = 1, _p;
Vector3D _aG;
bool _U;
int _I, _B, _J;
string _t = "";
readonly Vector3D[] _u = new Vector3D[4];
readonly double[] _C = new double[4];
IMySolarPanel Panel()
{
for (int i = 0; i < _d.Count; i++) if (!_d[i].Closed && _d[i].IsFunctional) return _d[i];
return null;
}
double Light(Vector3D n)
{
double r = 0;
for (int i = 0; i < _d.Count; i++)
{
var p = _d[i];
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
if (_b == null || _b.Closed) return "brak kokpitu";
if (Panel() == null) return "brak paneli";
bool gyro = false;
for (int i = 0; i < _c.Count; i++) if (!_c[i].Closed && _c[i].IsWorking) gyro = true;
if (!gyro) return "brak zyroskopu";
if (_b.GetNaturalGravity().Length() > GravityLimit) return "grawitacja";
for (int i = 0; i < _P.Count; i++) if (!_P[i].Closed && _P[i].IsLocked) return "podwozie trzyma";
for (int i = 0; i < _Q.Count; i++) if (!_Q[i].Closed && _Q[i].Status == MyShipConnectorStatus.Connected) return "zadokowany";
return "";
}
bool PilotInput()
{
for (int i = 0; i < _Z.Count; i++)
{
var c = _Z[i];
if (c.Closed || !c.IsUnderControl) continue;
if (c.RotationIndicator.LengthSquared() > 1e-4 || Math.Abs(c.RollIndicator) > 0.01 || c.MoveIndicator.LengthSquared() > 1e-4) return true;
}
return false;
}
void NewSearch()
{
_A = Sm.Resume; _B = _J = 0; _p = 0; _U = false; _S = SunRetrySec; _ax = _a;
}
void AimTick()
{
string why = Blocked();
bool input = why.Length == 0 && PilotInput();
if (why.Length > 0 || input) { _au = _a; NewSearch(); }
if (why.Length > 0 || input || _a - _au < SunDelay)
{
FreeGyros();
_t = why.Length > 0 ? why : "sterujesz Ty";
return;
}
Vector3D n = Panel().WorldMatrix.Forward;
if (_aw == Vector3D.Zero || Angle(n, _aw) > 0.01) { _aw = n; _ax = _a; }
bool still = _a - _ax > 2.5;
switch (_A)
{
case Sm.Resume:
if (_ah) Go(_f, n); else StartProbe(n);
break;
case Sm.Probe:
_t = "szukam " + (_I + 1) + "/4";
if (TooLong()) break;
if (Turn(n, _u[_I]) > 0.03 || !still) break;
_u[_I] = n; _C[_I] = Light(n);
_ak = _a;
if (++_I >= 4) Solve(n);
break;
case Sm.Go:
_t = "obracam";
if (TooLong()) break;
if (Turn(n, _aj) > 0.03 || !still) break;
Arrived(n);
break;
case Sm.Hold:
_t = "na sloncu";
if (Angle(n, _aj) > 0.05) { Go(_aj, n); break; }
if (Light(n) >= _o * 0.92) _T = -1;
else if (_T < 0) _T = _a;
else if (_a - _T > 5) StartProbe(n);
break;
case Sm.Wait:
_t = _aH + ", proba za " + Math.Max(0, _ay - _a).ToString("0") + " s";
if (_a >= _ay) { _B = _J = 0; _p = 0; _U = false; _A = Sm.Resume; }
break;
}
}
void Arrived(Vector3D n)
{
double r = Light(n);
if (_U) { Settle(n, r); return; }
bool exact = Math.Abs(r - _o) <= _o * 0.015;
if (!exact && (_B < 2 || r < _o * 0.9)) { Retry(n); return; }
if (r > _p) { _p = r; _aG = n; }
if (_p < _ai * 0.8 && _J < 2)
{
_J++; _B = 0;
Vector3D a = Vector3D.CalculatePerpendicularVector(n);
StartProbe(_J == 1 ? a : Vector3D.Cross(n, a));
return;
}
if (r < _p * 0.95 ) { _U = true; _f = _aG; _o = _p; _B = 2; Go(_f, n); return; }
Settle(n, r);
}
void Settle(Vector3D n, double r)
{
if (r < 0.02) { WaitFor("cien"); return; }
_ai = Math.Max(_p, r); _o = r; _f = n; _p = 0; _J = 0; _U = false;
_A = Sm.Hold; _B = 0; _S = SunRetrySec; _T = -1; FreeGyros();
}
void Go(Vector3D s, Vector3D n)
{
_aj = Vector3D.Dot(s, n) < 0 ? -s : s;
_ak = _a; _A = Sm.Go;
}
void StartProbe(Vector3D n)
{
Vector3D a = Vector3D.CalculatePerpendicularVector(n), b = Vector3D.Cross(n, a);
double c = Math.Cos(MathHelper.ToRadians(ProbeDeg)), s = Math.Sin(MathHelper.ToRadians(ProbeDeg));
_u[0] = n;
for (int i = 0; i < 3; i++)
{
double w = Math.PI * 2 / 3 * i;
_u[i + 1] = n * c + (a * Math.Cos(w) + b * Math.Sin(w)) * s;
}
_I = 0; _ak = _a; _A = Sm.Probe;
}
bool TooLong()
{
if (_a - _ak < 60) return false;
WaitFor("statek sie nie obraca");
return true;
}
void WaitFor(string why)
{
FreeGyros();
_aH = why; _A = Sm.Wait; _ay = _a + _S;
_S = Math.Min(600, _S * 2);
}
string _aH = "";
void Retry(Vector3D n)
{
if (++_B >= 3) WaitFor("cien"); else StartProbe(n);
}
void Solve(Vector3D n)
{
double top = 0, xx = 1e-9, xy = 0, xz = 0, yy = 1e-9, yz = 0, zz = 1e-9;
for (int i = 0; i < 4; i++)
{
var p = _u[i]; top = Math.Max(top, _C[i]);
xx += p.X * p.X; xy += p.X * p.Y; xz += p.X * p.Z; yy += p.Y * p.Y; yz += p.Y * p.Z; zz += p.Z * p.Z;
}
if (top < 0.02) { WaitFor("cien"); return; }
double c0 = yy * zz - yz * yz, c1 = xz * yz - xy * zz, c2 = xy * yz - xz * yy;
double e1 = xx * zz - xz * xz, e2 = xy * xz - xx * yz, g2 = xx * yy - xy * xy;
double det = xx * c0 + xy * c1 + xz * c2, best = double.MaxValue;
Vector3D sun = Vector3D.Zero;
for (int m = 0; m < 8 && det > 1e-6; m++)
{
Vector3D q = Vector3D.Zero;
for (int i = 0; i < 4; i++) q += _u[i] * (i > 0 && (m >> (i - 1) & 1) == 1 ? -_C[i] : _C[i]);
Vector3D s = new Vector3D(c0 * q.X + c1 * q.Y + c2 * q.Z, c1 * q.X + e1 * q.Y + e2 * q.Z, c2 * q.X + e2 * q.Y + g2 * q.Z) / det;
double err = 0;
for (int i = 0; i < 4; i++) { double d = Math.Abs(Vector3D.Dot(_u[i], s)) - _C[i]; err += d * d; }
if (err < best) { best = err; sun = s; }
}
double len = sun.Length();
if (len < top * 0.97 || Math.Sqrt(best / 4) > 0.02 * len)
{
int k = 0;
for (int i = 1; i < 4; i++) if (_C[i] > _C[k]) k = i;
Retry(_u[k]);
return;
}
_f = sun / len; _o = len; _ah = true;
Go(_f, n);
}
static double Angle(Vector3D a, Vector3D b) { return Math.Atan2(Vector3D.Cross(a, b).Length(), Vector3D.Dot(a, b)); }
double Turn(Vector3D n, Vector3D t)
{
Vector3D ax = Vector3D.Cross(n, t);
double ang = Angle(n, t), l = ax.Length();
Vector3D w = l > 1e-6 ? ax / l * (Math.Min(TurnRate, ang) * AttitudeSign) : Vector3D.Zero;
_R = true;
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
void FreeGyros()
{
if (!_R) return;
_R = false;
for (int i = 0; i < _c.Count; i++)
if (!_c[i].Closed) { _c[i].GyroOverride = false; _c[i].Pitch = _c[i].Yaw = _c[i].Roll = 0; }
}
double _q = -1, _az, _K, _r, _D, _s, _aA;
double _e = -1, _g = -1, _v  , _w, _aB, _av = -1e9;
double _al, _aC;
double _V, _L, _am, _W, _X, _an = -1;
bool _M, _ao;
readonly Queue<double> _N = new Queue<double>(), _aD = new Queue<double>();
readonly double[] _x = new double[6], _ap = new double[6];
static double H2Flow(IMyThrust t)
{
string s = t.BlockDefinition.SubtypeId;
if (!s.Contains("Hydrogen")) return 0;
bool big = s.Contains("LargeHydrogen");
return (t.CubeGrid.GridSizeEnum == MyCubeSize.Large ? (big ? 7.5 : 1.25) : (big ? 0.6 : 0.125)) / 0.001556;
}
void Measure()
{
double stored = 0, bin = 0, bout = 0; _K = 0;
for (int i = 0; i < _ab.Count; i++)
{
var b = _ab[i];
if (b.Closed || !b.IsFunctional) continue;
stored += b.CurrentStoredPower; _K += b.MaxStoredPower; bin += b.CurrentInput; bout += b.CurrentOutput;
}
_r = bin * 0.8 - bout;
_N.Enqueue(_a); _aD.Enqueue(stored);
while (_N.Count > 31) { _N.Dequeue(); _aD.Dequeue(); }
if (_N.Count >= 6 && _a - _N.Peek() > 4) _r = (stored - _aD.Peek()) * 3600 / (_a - _N.Peek());
_az = stored; _q = _K > 0 ? stored / _K : -1;
_s = bout - bin;
for (int i = 0; i < _O.Count; i++) if (!_O[i].Closed) _s += _O[i].CurrentOutput;
_s = Math.Max(0, _s);
_D = 0;
for (int i = 0; i < _d.Count; i++) if (!_d[i].Closed) _D += _d[i].MaxOutput;
var pn = Panel();
_aA = pn != null ? Light(pn.WorldMatrix.Forward) : 0;
double co = 0, fo = 0, ch = 0, fh = 0; _v = _al = _aC = 0;
for (int i = 0; i < _ac.Count; i++)
{
var t = _ac[i];
if (t.Closed || !t.IsFunctional) continue;
if (t.BlockDefinition.SubtypeId.Contains("Hydrogen")) { ch += t.Capacity; fh += t.Capacity * t.FilledRatio; if (!t.Stockpile && t.IsWorking) _v += t.Capacity * t.FilledRatio; }
else { co += t.Capacity; fo += t.Capacity * t.FilledRatio; if (t.IsWorking) { _al += t.Capacity; _aC += t.Capacity * (1 - t.FilledRatio); } }
}
_e = co > 0 ? fo / co : -1; _g = ch > 0 ? fh / ch : -1;
if (_a - _av >= 10) { _av = _a; CountItems(); }
StopTick();
}
void CountItems()
{
_w = _aB = 0;
for (int i = 0; i < _ae.Count; i++)
{
var b = _ae[i];
if (b.Closed) continue;
for (int k = 0; k < b.InventoryCount; k++)
{
_H.Clear();
b.GetInventory(k).GetItems(_H);
for (int j = 0; j < _H.Count; j++)
{
string s = _H[j].Type.SubtypeId;
if (s == "Ice") _w += (double)_H[j].Amount;
else if (s == "Algae") _aB += (double)_H[j].Amount;
}
}
}
}
void StopTick()
{
_am = _W = _X = 0; _M = false; _L = 0; _an = -1; _ao = true;
if (_b == null || _b.Closed) return;
_V = _b.CalculateShipMass().PhysicalMass;
_ao = _b.DampenersOverride;
MatrixD inv = MatrixD.Transpose(_b.WorldMatrix);
Vector3D vw = _b.GetShipVelocities().LinearVelocity;
Vector3D v = Vector3D.TransformNormal(vw, inv), g = Vector3D.TransformNormal(_b.GetNaturalGravity(), inv);
_L = vw.Length();
for (int i = 0; i < 6; i++) _x[i] = _ap[i] = 0;
for (int i = 0; i < _aa.Count; i++)
{
var t = _aa[i];
if (t.Closed || !t.IsWorking) continue;
double fl = H2Flow(t);
Vector3D d = Vector3D.TransformNormal(t.WorldMatrix.Backward, inv);
for (int k = 0; k < 3; k++)
{
double c = d.GetDim(k);
if (Math.Abs(c) < 0.9) continue;
int q = k * 2 + (c > 0 ? 0 : 1);
_x[q] += t.MaxEffectiveThrust; _ap[q] += fl;
}
}
if (_V <= 0) return;
double m2 = 0;
for (int k = 0; k < 3; k++)
{
double s = v.GetDim(k), a = Math.Abs(s);
if (a < 0.3) continue;
int q = k * 2 + (s > 0 ? 1 : 0);
double dec = _x[q] / _V - g.GetDim(k) * Math.Sign(s);
if (_x[q] <= 0 || dec < 0.05) { _M = true; continue; }
double sec = a / dec, m = a * sec / 2;
m2 += m * m; _W = Math.Max(_W, sec); _X += sec * _ap[q];
}
_am = Math.Sqrt(m2);
double need = 0;
for (int q = 4; q < 6; q++) if (_x[q] > 0) need += 100 * _V / _x[q] * _ap[q];
if (_g >= 0 && _x[4] > 0 && _x[5] > 0 && need > 0) _an = _v / need;
}
bool _h, _aI, _aq;
string _m = "";
void GenTick()
{
bool any = false, lit = false;
for (int i = 0; i < _k.Count; i++)
if (!_k[i].Closed && _k[i].IsFunctional) { any = true; if (_k[i].Enabled) lit = true; }
if (!any) { _h = false; _m = "brak"; return; }
if (!GenControl) { _h = lit; _m = lit ? "wl" : "wyl"; return; }
if (_e < 0 && _g < 0) { _h = lit; _m = "brak zbiornikow"; return; }
if (!_aI) { _aI = true; _h = lit; }
bool low = _e >= 0 && _e < GenOnPct || _g >= 0 && _g < GenOnPct;
bool full = (_e < 0 || _e >= GenOffPct) && (_g < 0 || _g >= GenOffPct);
_aq = _q >= 0 && _q < GenMinBat + (_aq ? 0.05 : 0) && !(_e >= 0 && _e < O2Alarm);
if (_w <= 0) { _h = false; _m = "brak lodu"; }
else if (_aq) { _h = false; _m = "slaba bateria"; }
else if (full) { _h = false; _m = "pelne"; }
else if (low) _h = true;
if (_h) _m = "pracuje";
else if (_w > 0 && !_aq && !full) _m = "czeka <" + (GenOnPct * 100).ToString("0") + "%";
for (int i = 0; i < _k.Count; i++)
if (!_k[i].Closed && _k[i].Enabled != _h) _k[i].Enabled = _h;
}
bool _aE, _ar;
readonly List<IMyDoor> _y = new List<IMyDoor>();
double _Y = -1;
void CabinTick()
{
if (_b == null || _b.Closed) return;
bool sits = _b.IsUnderControl;
if (sits && !_aE)
{
_Y = -1; _ar = true; _y.Clear();
for (int i = 0; i < _n.Count; i++) if (!_n[i].Closed && _n[i].Status != DoorStatus.Closed) _y.Add(_n[i]);
if (_y.Count > 0) Vents(true);
}
else if (!sits && _aE) { _Y = _a + CabinDelay; _ar = false; _y.Clear(); }
_aE = sits;
for (int i = _y.Count - 1; i >= 0; i--)
{
var d = _y[i];
if (d.Closed || d.Status == DoorStatus.Closed) _y.RemoveAt(i);
else if (d.Status != DoorStatus.Closing) d.CloseDoor();
}
if (_ar && DoorsShut()) { _ar = false; Vents(false); }
if (_Y >= 0 && _a >= _Y) { _Y = -1; Vents(true); }
}
void Vents(bool empty)
{
for (int i = 0; i < _E.Count; i++)
{
var a = _E[i];
if (a.Closed) continue;
a.Enabled = true; a.Depressurize = empty;
}
}
bool DoorsShut()
{
for (int i = 0; i < _n.Count; i++) if (!_n[i].Closed && _n[i].Status != DoorStatus.Closed) return false;
return true;
}
string Cabin(out Color c)
{
c = CGray;
for (int i = 0; i < _E.Count; i++)
{
var a = _E[i];
if (a.Closed || !a.IsWorking) continue;
double o = a.GetOxygenLevel();
if (!DoorsShut()) { c = CYellow; return _y.Count > 0 ? "zamyka drzwi" : "drzwi otwarte"; }
if (!a.CanPressurize) { c = CRed; return "nieszczelna"; }
if (!a.Depressurize) { c = Level(o, 0.3); return "tlen " + Pct(o); }
if (o < 0.01) return "bez tlenu";
c = CYellow;
return _al <= 0 ? "brak zbiornika" : _aC < _al * 0.001 ? "zbiornik pelny" : "odsysa " + Pct(o);
}
return "brak went.";
}
bool StopUnsure { get { return _v <= 0 && _X > 0; } }
bool StopShort { get { return _v > 0 && _L > 2 && _X * StopReserve > _v; } }
void Alarms()
{
_i.Clear();
if (_M && _L > 2) _i.Add("NIE WYHAMUJE");
if (StopUnsure && _L > 2) _i.Add("HAMOWANIE NIEPEWNE");
if (StopShort) _i.Add("MALO H2 NA STOP");
if (_e >= 0 && _e < O2Alarm) _i.Add("MALO O2");
if (_q >= 0 && _q < BatAlarm) _i.Add("SLABA BATERIA");
if (_g >= 0 && _g < H2Alarm) _i.Add("MALO H2");
}
void BuildText()
{
_j.Clear();
_j.Append("StartShip\n").Append(_z);
for (int i = 0; i < _i.Count; i++) _j.Append("! ").Append(_i[i]).Append('\n');
_j.Append("Slonce: ").Append(_l ? _t : "wyl (argument slonce)").Append(", moc ").Append(Pct(_aA)).Append('\n');
_j.Append("Bateria ").Append(Pct(_q)).Append("  ").Append(Pw(_r, true)).Append("  ").Append(BatTime()).Append('\n');
_j.Append("Panele ").Append(Pw(_D)).Append(", pobor ").Append(Pw(_s)).Append('\n');
_j.Append("O2 ").Append(Pct(_e)).Append(", H2 ").Append(Pct(_g)).Append(", lod ").Append(Kg(_w)).Append('\n');
_j.Append("Generator: ").Append(_h ? "wl, " : "wyl, ").Append(_m).Append('\n');
Color cc;
_j.Append("Kabina: ").Append(Cabin(out cc)).Append('\n');
_j.Append("Stop: ").Append(_M ? "nie wyhamuje" : (StopUnsure ? "niepewne, " : "") + Dist(_am) + ", " + _W.ToString("0.0") + " s").Append(", masa ").Append(Kg(_V)).Append('\n');
_at = _j.ToString();
}
string BatTime()
{
if (_K <= 0 || Math.Abs(_r) < 0.0005) return "";
return _r > 0 ? "pelna " + Dur((_K - _az) / _r * 60) : "pusta " + Dur(_az / -_r * 60);
}
static readonly Color CGreen = new Color(60, 220, 90), CYellow = new Color(255, 200, 40), CRed = new Color(255, 60, 45),
CCyan = new Color(70, 190, 255), CWhite = new Color(220, 230, 235), CGray = new Color(110, 120, 125),
CBarBg = new Color(35, 40, 45), CSun = new Color(255, 180, 30);
IMyTextSurface Screen(int i)
{
var p = _b as IMyTextSurfaceProvider;
if (p == null || _b.Closed || i < 0 || i >= p.SurfaceCount) return null;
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
bool al = _i.Count > 0;
var f = Frame(s, al ? _i[(int)(_a / 2) % _i.Count] : "LOT", al ? CRed : CCyan, 4, out v, out h);
Line(f, s, v, h, 0, "", "predkosc", -1, CWhite, _L.ToString("0.0") + " m/s");
Color c = _M || StopShort ? CRed : StopUnsure ? CYellow : CGreen;
Line(f, s, v, h, 1, "", "hamowanie", -1, c, _M ? "BRAK CIAGU" : (StopUnsure ? "? " : "") + Dist(_am) + "  " + _W.ToString("0.0") + " s");
double use = _v > 0 ? _X / _v : 0;
Line(f, s, v, h, 2, "IconHydrogen", "na stop", StopUnsure ? -1 : use, c, StopUnsure ? "?" : (use * 100).ToString("0.0") + "%");
Line(f, s, v, h, 3, "", "tlumiki", -1, _ao ? CGreen : CYellow, _ao ? "wl" : "WYL - dryf");
f.Dispose();
}
void HudEnergy(IMyTextSurface s)
{
RectangleF v; float h;
var f = Frame(s, "ENERGIA", CGreen, 4, out v, out h);
Line(f, s, v, h, 0, "IconEnergy", "", _q, Level(_q, BatAlarm), Pct(_q));
double sc = Math.Max(Math.Max(_D, _s), 0.001);
Line(f, s, v, h, 1, "SUN", "", _D / sc, CSun, Pw(_D));
Line(f, s, v, h, 2, "", "pobor", _s / sc, _s > _D ? CYellow : CGreen, Pw(_s));
Line(f, s, v, h, 3, "", _r >= 0 ? "laduje" : "spada", -1, _r >= 0 ? CGreen : CYellow, BatTime());
f.Dispose();
}
void HudSun(IMyTextSurface s)
{
RectangleF v; float h;
var f = Frame(s, "SLONCE", _l ? CSun : CGray, 4, out v, out h);
float d = Math.Min(v.Height * 0.68f, v.Width * 0.44f), cx = v.X + v.Width * 0.25f, cy = v.Y + h * 1.5f;
Box(f, "CircleHollow", cx, cy, d, d, CGray);
Box(f, "SquareSimple", cx, cy, d * 0.1f, 2, CGray);
Box(f, "SquareSimple", cx, cy, 2, d * 0.1f, CGray);
var p = Panel();
double ang = -1;
if (_ah && p != null && _b != null && !_b.Closed)
{
Vector3D n = p.WorldMatrix.Forward, q = Vector3D.Dot(n, _f) < 0 ? -_f : _f;
ang = MathHelper.ToDegrees(Angle(n, q));
Vector3D fw = _b.WorldMatrix.Forward, rt = _b.WorldMatrix.Right;
SunIcon(f, cx + (float)Vector3D.Dot(q, rt) * d / 2, cy - (float)Vector3D.Dot(q, fw) * d / 2, d * 0.26f, CSun);
}
float x = v.X + v.Width * 0.52f, w = v.Width * 0.46f;
double r = _aA;
Txt(f, s, Pct(r), x, v.Y + h * 0.8f, w, h * 1.3f, r > 0.9 ? CGreen : r > 0.5 ? CYellow : CRed, TextAlignment.LEFT);
Txt(f, s, ang < 0 ? "kat ?" : "kat " + ang.ToString("0") + "\u00b0", x, v.Y + h * 2.1f, w, h * 0.8f, CWhite, TextAlignment.LEFT);
Txt(f, s, _l ? _t : "wylaczone", v.Center.X, v.Y + h * 3.5f, v.Width * 0.94f, h * 0.75f, _l ? CWhite : CGray, TextAlignment.CENTER);
f.Dispose();
}
void HudGas(IMyTextSurface s)
{
RectangleF v; float h;
var f = Frame(s, "ZAPASY", CCyan, 6, out v, out h);
Line(f, s, v, h, 0, "IconHydrogen", "", _g, Level(_g, H2Alarm), Pct(_g));
Line(f, s, v, h, 1, "IconOxygen", "", _e, Level(_e, O2Alarm), Pct(_e));
Line(f, s, v, h, 2, "MyObjectBuilder_Ore/Ice", "", -1, _w > 0 ? CWhite : CRed, _w > 0 ? Kg(_w) : "brak");
Line(f, s, v, h, 3, "", "gener.", -1, _h ? CGreen : CGray, _m);
Line(f, s, v, h, 4, "", "rozpedy", -1, CWhite, _an < 0 ? "-" : "x" + Math.Floor(_an).ToString("0"));
Color c;
string cab = Cabin(out c);
Line(f, s, v, h, 5, "", "kabina", -1, c, cab);
f.Dispose();
}
void HudFarm(IMyTextSurface s)
{
RectangleF v; float h;
var f = Frame(s, "FARMY", CGreen, 4, out v, out h);
double o = -1;
for (int i = 0; i < _F.Count; i++) if (!_F[i].Closed) o = Math.Max(o, _F[i].IsWorking ? _F[i].GetOutput() : 0);
Line(f, s, v, h, 0, "IconOxygen", "", o, Level(o, 0.3), o < 0 ? "brak" : Pct(o));
double rate = 0, next = -1; int n = 0;
for (int i = 0; i < _G.Count; i++)
{
if (_ad[i].Closed || !_ad[i].IsWorking) continue;
n++; rate += _G[i].ItemsPerMinute;
double t = _G[i].TimeRemainingUntilNextBatch;
if (_G[i].ItemsPerMinute > 0 && (next < 0 || t < next)) next = t;
}
Line(f, s, v, h, 1, "", "algi", -1, n == 0 ? CGray : rate > 0 ? CGreen : CRed, n == 0 ? "brak" : rate > 0 ? (rate * 60).ToString("0.0") + "/h" : "stoi");
Line(f, s, v, h, 2, "", "nastepne", -1, CWhite, next < 0 ? "-" : next < 120 ? next.ToString("0") + " s" : Dur(next / 60));
Line(f, s, v, h, 3, "", "zapas alg", -1, CWhite, _aB.ToString("0"));
f.Dispose();
}
static Color Level(double r, double alarm) { return r < alarm ? CRed : r < alarm * 2 ? CYellow : CGreen; }
MySpriteDrawFrame Frame(IMyTextSurface s, string title, Color bg, int rows, out RectangleF view, out float rowH)
{
view = new RectangleF((s.TextureSize - s.SurfaceSize) / 2f, s.SurfaceSize);
var f = s.DrawFrame();
if (_ag / 30 % 2 == 1) f.Add(new MySprite());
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
_as.Clear(); _as.Append(t);
Vector2 one = s.MeasureStringInPixels(_as, "White", 1f);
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
