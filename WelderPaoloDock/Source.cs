// ------- CONFIG -------
// SEAI SPAWARKA 1.1 / pa0l0s Welder + dokowanie wielu statkow PaoloDock
// Komendy: dock = wolny port / stop = recznie / wylot = odlec obok bazy
// start = buduj / reset = reset zgloszonych blokow STACJI BUDOWY (nie portu)
// Wklej ten sam skrypt do obu spawarek. Ich ID sa odczytywane z blokow.
const string Channel = "SpeedyWelder"; // kanal STACJI BUDOWY (.job/.weld); osobny dla osobnych stanowisk
const string DockChannel = "PaoloDock"; // taki sam jak DockChannel matki i Minerka
const float AntennaRange = 2000;       // m, set on every start and recompile
const float BeaconRange = 1000;        // m, set on every start and recompile; 0 = beacon off
const double Cruise = 20;              // m/s, relative to the mother ship
const double CorridorSpeed = 6;        // m/s, in front of the port
const double DockSpeed = 0.3;          // m/s at contact
const double StandOff = 30;            // m in front of the port, at least; always outside the sphere around the ship
const double Clearance = 8;            // m kept from the sphere around the mother ship
const double HomeCharge = 0.35;        // battery level that sends it home
const double SosCharge = 0.12;         // battery level at which it stops looking for the port and calls for help
const int MaxTries = 5;                // failed approaches before it calls for help
const double ReadyCharge = 0.50;       // battery level needed to leave the port
const double MaxPush = 0.9;            // share of the thrust and of the battery power it uses
const double AttitudeSign = -1;        // SE gyro override polarity; 1 if the drone turns away
const double ConnectorFace = 0.5;      // m from the centre of the drone's connector to its face
const double MaxCargoKg = 10000;       // kg of components taken along
static readonly bool OrderParts = true; // orders missing components from the assemblers of the mother ship
const double WorkCharge = 0.60;        // battery level needed to go to work
const double WeldGap = 0.5;            // m between the tip of the welder and the block
const double WeldSettle = 2.5, PlateTime = 0.1;   // s without a component used until armour is finished: at least, and more for each plate
// ----------------------
enum St { Idle, Docked, Undock, Wait, Home, Dock, Dead, Build }
static readonly string[] Names = { "STOI", "W PORCIE", "ODLATUJE", "CZEKA OBOK", "WRACA", "DOKUJE", "AWARIA", "BUDUJE" };
const double WattPerNewton = 13.9;
const double Kick = 0.3;
const double LaneTau = 0.4;
const double Tau = 0.8;
readonly List<IMyTerminalBlock> _a3 = new List<IMyTerminalBlock>();
readonly List<IMyThrust> _p = new List<IMyThrust>();
readonly List<IMyGyro> _y = new List<IMyGyro>();
readonly List<IMyBatteryBlock> _g = new List<IMyBatteryBlock>();
readonly List<IMyRadioAntenna> _D = new List<IMyRadioAntenna>();
readonly List<IMyBeacon> _as = new List<IMyBeacon>();
readonly List<IMyInteriorLight> _Z = new List<IMyInteriorLight>();
readonly List<IMyShipWelder> _k = new List<IMyShipWelder>();
IMyRemoteControl _e;
IMyShipConnector _d;
readonly IMyUnicastListener _a4;
St _b = St.Idle, _bx = St.Dead;
bool _w;
string _c = "", _aa = "", _by = "";
double _E, _a, _ab, _bz = -99, _bA = -99, _bB = -99;
int _at, _ac;
Vector3D _l, _j, _h, _t;
double _K = 6000, _au = 6000;
double _L, _z, _av, _aJ;
readonly Vector3D[] _O = new Vector3D[6];
readonly double[] _ad = new double[6], _aK = new double[6];
int _ae, _U;
bool _aL;
MatrixD _i;
Vector3D _aM, _af, _H, _P, _aN;
double _aw, _ag = -99;
bool _V, _a5, _a6, _a7;
long _W;
readonly Dictionary<long, Vector3D> _x = new Dictionary<long, Vector3D>();
double dockHalf = 1.25, dockLength = 2.5;
double _X = -1, _a8;
bool _a9 = true;
bool _ax, _A;
double _bC = 1e9, _ba = -1e9;
long _m, _bb, _Q;
string _bc = "";
double _aO = -99;
bool _aP;
double _bD = -99, _ay = -1, _aQ, _bE, _az, _ah;
bool _bd, _n;
bool _F, _be, _aR;
public Program()
{
_a4 = IGC.UnicastListener;
Scan();
var a = OwnStorage(Storage, Me.EntityId, _d == null ? 0 : _d.EntityId).Split('|');
_bf = IGC.RegisterBroadcastListener(Channel + ".job");
_bg = (int)(DateTime.Now.Ticks % 1000000007);
_q = false; // Compile/blueprint never resumes a flight or a construction job.
Setup(false);
if (a.Length > 1) long.TryParse(a[1], out _Q);
double kg;
if (a.Length > 2 && double.TryParse(a[2], out kg) && kg > 1000) _K = _au = kg;
for (int i = 3; i + 3 < a.Length; i += i == 3 ? 5 : 4)
{
long id; double x, y, z;
if (!long.TryParse(a[i], out id) || id == 0 || !double.TryParse(a[i + 1], out x) || !double.TryParse(a[i + 2], out y) || !double.TryParse(a[i + 3], out z)) continue;
var up = new Vector3D(x, y, z) / 1e4;
if (up.LengthSquared() < 0.5) continue;
_x[id] = up;
if (i == 3) _W = id;
}
if (a.Length > 7) long.TryParse(a[7], out _m);
_c = "gotowy / dock = wolny port";
Enter(Attached ? St.Docked : St.Idle);
_bd = Attached;
OpenLog();
Log("--- SEAI 1.1 / PB " + Me.EntityId + " / connector " + (_d == null ? 0 : _d.EntityId) + " / dok " + DockChannel);
Runtime.UpdateFrequency = UpdateFrequency.Update10;
}
// A projected copy must not inherit another drone's mother, port or roll memory.
static string OwnStorage(string value, long pb, long con)
{
string prefix = "SEAIW1|" + pb + "|" + con + "|";
return pb != 0 && con != 0 && (value ?? "").StartsWith(prefix) ? value.Substring(prefix.Length) : "";
}
public void Save()
{
Storage = "SEAIW1|" + Me.EntityId + "|" + (_d == null ? 0 : _d.EntityId) + "|" + ((int)(_A ? St.Dock : _b) + (_q ? 100 : 0) + (_b == St.Build && _r == Ph.Go ? 200 : 0)) + "|" + _Q + "|" + Math.Round(_au) + "|" + Seat(_W) + "|" + _m;
foreach (var k in _x.Keys) if (k != _W) Storage += "|" + Seat(k);
}
long SeatNo(int n)
{
foreach (var k in _x.Keys) if (n-- == 0) return k;
return 0;
}
string Seat(long id)
{
Vector3D u;
_x.TryGetValue(id, out u);
return id + "|" + Math.Round(u.X * 1e4) + "|" + Math.Round(u.Y * 1e4) + "|" + Math.Round(u.Z * 1e4);
}
void Setup(bool lane)
{
for (int i = 0; i < _D.Count; i++) { _D[i].Enabled = true; _D[i].EnableBroadcasting = true; _D[i].Radius = AntennaRange; }
for (int i = 0; i < _as.Count; i++)
{
_as[i].Enabled = BeaconRange > 0;
if (BeaconRange > 0) _as[i].Radius = BeaconRange;
}
_G = Me.SurfaceCount > 0 ? Me.GetSurface(0) : null;
if (_G != null) { _G.ContentType = ContentType.SCRIPT; _G.Script = ""; _G.ScriptBackgroundColor = Color.Black; }
for (int i = 0; i < _y.Count; i++) _y[i].GyroPower = 1;
for (int i = 0; i < _k.Count; i++) _k[i].Enabled = false;
if (_d != null) { _d.Enabled = !lane; _d.ThrowOut = false; _d.CollectAll = false; }
}
public void Main(string argument, UpdateType updateSource)
{
try { Run(argument); }
catch (Exception e) { Release(true); Light(Mood.Broken); Log("BLAD SKRYPTU: " + e); WriteLog(); throw; }
}
void Run(string argument)
{
_E = Runtime.TimeSinceLastRun.TotalSeconds;
_a += _E;
Listen();
ListenJob();
Remind();
if (_a - _bz > 10) Scan();
bool held = Attached;
if (_bd && !held) { _K = _au; _ah = _a + 0.2; }
_bd = held;
bool weigh = _ah > 0 && _a >= _ah;
if (weigh) _ah = 0;
bool sec = weigh || _a - _bA >= 1;
if (sec) { _bA = _a; Slow(); }
Measure();
Seat(held);
if (!string.IsNullOrWhiteSpace(argument)) Command(argument.Trim().ToLower());
if (Flying) Watch();
Step();
Magnet();
Note(argument);
bool way = _b == St.Undock || _b == St.Dock || _A, ask = _w || way || _b == St.Home;
if (_d != null && (_b != _bx || _a - _bB >= (ask ? 1 : 4)))
{
_bB = _a; _bx = _b;
long here = Mate(), port = here != 0 ? here : _m != 0 ? _m : _W;
IGC.SendBroadcastMessage(DockChannel + ".ask", new MyTuple<long, long, long, int, double, double>(_d.EntityId,
here != 0 && here != _m ? -1 : Lone ? 0 : _Q, port, (ask ? 1 : 0) + (way ? 2 : 0) + (here == 0 && port != 0 && _x.ContainsKey(port) ? 4 : 0), dockHalf, dockLength));
}
if (sec) { Tell(); Light(Feel()); }
Echo(_by);
Runtime.UpdateFrequency = _b == St.Docked && !_w && !_q ? UpdateFrequency.Update100
: _b == St.Dock || _b == St.Undock ? UpdateFrequency.Update1 : UpdateFrequency.Update10;
}
bool Flying { get { return _b == St.Undock || _b == St.Wait || _b == St.Home || _b == St.Dock || _b == St.Build; } }
static bool Ok(IMyTerminalBlock b) { return b != null && !b.Closed && b.IsFunctional; }
void Enter(St s)
{
if (!Flying) _bE = _a;
_ax = s == St.Home;
_A = _ax && (_A || _b == St.Undock || _b == St.Dock);
_X = -1;
_b = s; _ab = _a; _F = false; _aQ = 0; _ay = -1; _az = 0; _aR = _aP = false;
if (s != St.Docked) _w = false;
Release(s != St.Docked);
if (s == St.Build) { _r = Ph.Go; _ai = _aA = _a; _u = -1; _I = 0; _aS = false; _aT = 0; }
if (s == St.Docked) { _aU = _a; _aB = -99; }
if (Flying && Ok(_e)) { _e.SetAutoPilotEnabled(false); _e.DampenersOverride = false; }
if (s == St.Docked) _at = 0;
Save();
}
void Release(bool on)
{
for (int i = 0; i < _p.Count; i++) if (!_p[i].Closed) { _p[i].ThrustOverridePercentage = 0; _p[i].Enabled = on; }
for (int i = 0; i < _y.Count; i++)
if (!_y[i].Closed)
{
var g = _y[i];
g.Pitch = g.Yaw = g.Roll = 0; g.GyroOverride = false; g.Enabled = on;
}
for (int i = 0; i < _k.Count; i++) if (Ok(_k[i])) _k[i].Enabled = false;
if (on) for (int i = 0; i < _g.Count; i++) if (Ok(_g[i])) _g[i].ChargeMode = ChargeMode.Auto;
if (Ok(_e)) _e.DampenersOverride = true;
}
void Command(string c)
{
if (c == "start")
{
if (_b != St.Docked && _b != St.Wait && _b != St.Build) { _c = "start dziala z portu albo obok bazy"; return; }
_q = true; _f = ""; _c = ""; _aA = _a; Save();
}
else if (c == "reset") { Report(-1, 9); _c = "stacja zapomniala zgloszone bloki"; }
else if (c == "wylot")
{
_q = false;
if (_b != St.Docked) { _c = "wylot dziala tylko z portu"; return; }
string no = NotReady();
if (no != null) { _c = no; return; }
_w = true;
}
else if (c == "dock")
{
_w = _q = false;
if (_b == St.Build) { _f = "rozkaz"; Save(); return; }
if (Attached) { if (_b != St.Docked) { _c = ""; Enter(St.Docked); } return; }
_c = "rozkaz"; _at = 0; _bD = _a;
Enter(St.Home);
}
else if (c == "stop")
{
_w = _q = false; _c = "stop";
if (Attached) { if (_b != St.Docked) Enter(St.Docked); }
else if (Ok(_e)) Enter(St.Idle);
else { _c = "hamuje bez Remote Control, zabierz mnie"; if (_b != St.Dead) Enter(St.Dead); }
}
else _c = "nie znam: " + c;
}
string NotReady()
{
return _aa.Length > 0 ? "brakuje: " + _aa : !Ok(_e) ? "Remote Control uszkodzony" : _av <= 0 ? "baterie wylaczone" : _U == 0 ? "gyro uszkodzone" : _ae < _ac || _aL ? "uszkodzony silnik"
: _z < ReadyCharge ? "bateria sie laduje" : null;
}
bool Lone { get { return !Attached && (_Q == 0 && !_A && _b != St.Dock && _b != St.Undock || _b == St.Home && !_A && _a - _ag > 10 && _a - _bD > 10); } }
void Listen()
{
long here = Flying ? 0 : Mate();
int received = 0;
while (_a4.HasPendingMessage && received++ < 32)
{
var m = _a4.AcceptMessage();
if (m.Tag != DockChannel + ".port") continue;
if (!(m.Data is MyTuple<MatrixD, Vector3D, Vector3D, Vector3D, double, MyTuple<bool, bool, long, long, long, Vector3D>>)) { _bc = "odebrane dane sa w innym formacie, skrypt nadawcy jest z innej wersji"; _aO = _a; continue; }
var d = (MyTuple<MatrixD, Vector3D, Vector3D, Vector3D, double, MyTuple<bool, bool, long, long, long, Vector3D>>)m.Data;
if (m.Source == 0 || m.Source != d.Item6.Item5) continue;
long id = d.Item6.Item3;
if (here != 0 ? id != here : d.Item6.Item5 != _Q && !Lone)
{
_bc = here != 0 ? "slysze baze, czekam, az wybierze ten connector" : "slysze inna baze niz moja, dock poprosi ja o port";
_aO = _a;
continue;
}
if ((_b == St.Dock || _b == St.Undock || _A) && _m != 0 && id != _m)
{
if (_X < 0 || _a - _a8 > 3) _X = _a;
_a8 = _a;
_a5 = _a6 = false;
continue;
}
if (id == 0)
{
_a5 = _a6 = false; _ag = -1e9;
_bc = "MATKA: BRAK WOLNEGO PORTU / CZEKAM"; _aO = _a;
continue;
}
_X = -1;
bool changed = _Q != d.Item6.Item5 || _m != id;
_Q = d.Item6.Item5;
_i = d.Item1; _aM = d.Item2; _af = d.Item3; _H = d.Item4; _aw = d.Item5;
_a5 = d.Item6.Item1; _a6 = d.Item6.Item2; _m = id; _bb = d.Item6.Item4;
_bC = d.Item6.Item6.X; _ba = d.Item6.Item6.Y;
_ag = _a; _V = true; _a7 = true; _aO = -99;
if (changed) { Save(); Log("PRZYDZIAL PORTU " + _m + " / MATKA " + _Q); }
}
if (_X >= 0 && _a - _X > 15 && _a - _a8 < 3 && _a - _ag > LostAfter && !Attached && (_b == St.Dock || _b == St.Undock || _A)) { _X = -1; _c = "moj port zniknal, zabierz mnie"; Enter(St.Dead); }
if (_V && !_a7 && _E > 0)
{
if (!Fresh) _af = Vector3D.Zero;
Vector3D step = PointV(_H) * _E, p = _i.Translation;
double w = _af.Length();
if (w > 1e-6)
{
MatrixD r = MatrixD.CreateFromAxisAngle(_af / w, w * _E);
_i = MatrixD.CreateWorld(p, Vector3D.TransformNormal(_i.Forward, r), Vector3D.TransformNormal(_i.Up, r));
}
_i.Translation = p + _aM * _E;
_H += step;
}
_a7 = false;
}
void Seat(bool held)
{
if (!held) { _a9 = true; return; }
if (!_a9 || !Ok(_e) || !Fresh || _m == 0 || Mate() != _m) return;
_a9 = false;
MatrixD m = _d.OtherConnector.WorldMatrix;
_W = _m;
if (_x.Count > 9 && !_x.ContainsKey(_W)) _x.Remove(SeatNo(0));
_x[_W] = Vector3D.TransformNormal(Perp(_t, m.Forward), MatrixD.Transpose(m));
Save();
}
bool InLane()
{
double d = Out();
return d > 0 && d < StandDist() - 1 && (_l - _i.Translation - _i.Forward * d).Length() < 2.5;
}
long Mate()
{
return Ok(_d) && _d.Status == MyShipConnectorStatus.Connected ? Other() : 0;
}
bool Attached { get { return _d != null && !_d.Closed && _d.Status == MyShipConnectorStatus.Connected; } }
long Other() { var o = _d.OtherConnector; return o != null ? o.EntityId : 0; }
const double LostAfter = 30;
bool Fresh { get { return _V && _a - _ag < 3; } }
bool Steady { get { return Fresh && _a5 && _af.Length() < 0.005; } }
bool Open { get { return _a6 && (_bb == 0 || _d != null && _bb == _d.EntityId); } }
bool Barred { get { return _ba > 0; } }
double Out() { return Vector3D.Dot(_l - _i.Translation, _i.Forward); }
void Lost()
{
Drive((_V && _a - _ag < LostAfter ? _aM : Vector3D.Zero) - _j);
Aim(_h, Vector3D.Zero);
}
Vector3D PointV(Vector3D p) { return _aM + _af.Cross(p - _i.Translation); }
double StandDist()
{
Vector3D o = _i.Translation - _H;
double r = _aw + Clearance + 7, b = Vector3D.Dot(o, _i.Forward), s = b * b - o.LengthSquared() + r * r;
return Math.Max(StandOff, s > 0 ? -b + Math.Sqrt(s) : 0);
}
void Scan()
{
_bz = _a;
_p.Clear(); _y.Clear(); _g.Clear(); _D.Clear(); _as.Clear(); _k.Clear(); _Z.Clear();
_e = null; _d = null;
GridTerminalSystem.GetBlocks(_a3);
for (int i = 0; i < _a3.Count; i++)
{
var b = _a3[i];
if (!b.IsSameConstructAs(Me)) continue;
if (b is IMyThrust) _p.Add((IMyThrust)b);
else if (b is IMyGyro) _y.Add((IMyGyro)b);
else if (b is IMyBatteryBlock) _g.Add((IMyBatteryBlock)b);
else if (b is IMyRadioAntenna) _D.Add((IMyRadioAntenna)b);
else if (b is IMyBeacon) _as.Add((IMyBeacon)b);
else if (b is IMyShipWelder) _k.Add((IMyShipWelder)b);
else if (b is IMyInteriorLight) { if (!b.CustomName.Contains("Ignore")) _Z.Add((IMyInteriorLight)b); }
else if (b is IMyRemoteControl) _e = (IMyRemoteControl)b;
else if (b is IMyShipConnector) _d = (IMyShipConnector)b;
}
if (_p.Count > _ac) _ac = _p.Count;
_aa = (_e == null ? "Remote Control, " : "") + (_d == null ? "connector, " : "") + (_p.Count == 0 ? "silniki, " : "")
+ (_y.Count == 0 ? "gyro, " : "") + (_g.Count == 0 ? "bateria, " : "") + (_D.Count == 0 ? "antena, " : "")
+ (_k.Count == 0 ? "spawarka, " : "");
DockSize();
}
void DockSize()
{
dockHalf = 1.25; dockLength = 2.5;
if (_d == null) return;
var g = Me.CubeGrid;
Vector3D nose = _d.GetPosition() + _d.WorldMatrix.Forward * ConnectorFace;
for (int i = 0; i < 8; i++)
{
var cell = new Vector3I((i & 1) == 0 ? g.Min.X : g.Max.X, (i & 2) == 0 ? g.Min.Y : g.Max.Y, (i & 4) == 0 ? g.Min.Z : g.Max.Z);
var edge = new Vector3D((i & 1) == 0 ? -.5 : .5, (i & 2) == 0 ? -.5 : .5, (i & 4) == 0 ? -.5 : .5) * g.GridSize;
Vector3D p = g.GridIntegerToWorld(cell) + Vector3D.TransformNormal(edge, g.WorldMatrix) - nose;
double along = Vector3D.Dot(p, _d.WorldMatrix.Forward);
dockHalf = Math.Max(dockHalf, (p - _d.WorldMatrix.Forward * along).Length());
dockLength = Math.Max(dockLength, -along);
}
}
void Slow()
{
double max = 0, now = 0; _av = _aJ = 0;
for (int i = 0; i < _g.Count; i++)
if (Ok(_g[i]) && _g[i].Enabled) { now += _g[i].CurrentStoredPower; max += _g[i].MaxStoredPower; _av += _g[i].MaxOutput; double io = _g[i].CurrentInput - _g[i].CurrentOutput; _aJ += io > 0 ? io * 0.8 : io; }
_z = max > 0 ? now / max : 0;
if (Ok(_e) && _ah <= 0) _K = Math.Max(1, _e.CalculateShipMass().PhysicalMass);
if (Mate() == 0 && _ah <= 0) { if (Ok(_e)) _au = _K; else _K = _au; }
if (_b == St.Docked) Charge();
}
void Measure()
{
bool rc = Ok(_e);
MatrixD m = rc ? _e.WorldMatrix : Me.WorldMatrix;
_l = rc ? _e.CenterOfMass : Me.GetPosition();
_j = rc ? _e.GetShipVelocities().LinearVelocity : (Vector3D)Me.CubeGrid.LinearVelocity;
_h = Ok(_d) ? _d.WorldMatrix.Forward : m.Backward;
_t = Perp(m.Up, _h);
_O[0] = m.Right; _O[1] = m.Left; _O[2] = m.Up; _O[3] = m.Down; _O[4] = m.Backward; _O[5] = m.Forward;
for (int k = 0; k < 6; k++) _ad[k] = 0;
_ae = 0; _U = 0;
for (int i = 0; i < _p.Count; i++)
if (Usable(_p[i])) { _ae++; _ad[Side(_p[i])] += _p[i].MaxEffectiveThrust; }
for (int i = 0; i < _y.Count; i++) if (Usable(_y[i])) _U++;
double low = double.MaxValue;
for (int k = 0; k < 6; k++) low = Math.Min(low, _ad[k]);
_aL = low < 1;
_L = low * MaxPush / _K;
}
bool Usable(IMyTerminalBlock b) { return Ok(b) && (!Flying || _a - _bE < 1 || b.IsWorking); }
int Side(IMyThrust t)
{
Vector3D d = t.WorldMatrix.Backward;
for (int k = 0; k < 5; k++) if (Vector3D.Dot(d, _O[k]) > 0.7) return k;
return 5;
}
void Watch()
{
if (!Ok(_e) || _U == 0 || _aL)
{
if (Mate() != 0) { _c = "awaria przed odpieciem, zostaje"; Enter(St.Docked); return; }
_c = !Ok(_e) ? "brak Remote Control, zabierz mnie" : _U == 0 ? "gyro zniszczone, zabierz mnie" : "brak ciagu w jedna strone, zabierz mnie";
Enter(St.Dead);
return;
}
Vector2 r = _e.RotationIndicator;
if (_e.IsUnderControl && (_e.MoveIndicator.LengthSquared() > 0.01f || r.LengthSquared() > 0.01f || Math.Abs(_e.RollIndicator) > 0.01f))
{
_c = "przejales stery"; _q = false;
Enter(St.Idle);
return;
}
if ((_b == St.Home || _n) && _z < SosCharge) { _c = "malo pradu, zabierz mnie"; Enter(St.Dead); return; }
if (_b != St.Wait && _b != St.Build) return;
string home = _z < HomeCharge ? "malo pradu" : _ae < _ac ? "uszkodzony silnik" : null;
if (home == null && _b == St.Build) home = !Welder() ? "uszkodzona spawarka" : _a - Math.Max(_aj, 0) > 20 ? "nie slysze stacji budowy" : null;
if (home != null) { if (_b == St.Build) { if (_f.Length == 0) _f = home; } else { _c = home; Enter(St.Home); } }
}
void Step()
{
_n = _b == St.Wait; _ak = Tau;
switch (_b)
{
case St.Build:
if (Attached) { _c = ""; Enter(St.Docked); break; }
Build();
break;
case St.Idle:
if (Ok(_d) && _d.Status == MyShipConnectorStatus.Connected) { _c = ""; Enter(St.Docked); }
break;
case St.Docked:
if (!Ok(_d) || _d.Status != MyShipConnectorStatus.Connected) { _c = "odpiety recznie"; Enter(St.Idle); break; }
if (_q && !_w) Load();
if (!_w) break;
string no = NotReady();
if (no != null) { _c = no; _w = false; break; }
if (!Steady || _m != Mate()) { _n = true; _c = Fresh ? "czekam, az baza przestanie sie obracac" : "brak sygnalu bazy"; break; }
if (!Open || Barred) { _n = true; _c = Open ? "czekam: wylot z portu zasloniety" : "czekam: port bez pradu"; break; }
_c = "";
KeepRoll();
Enter(St.Undock);
break;
case St.Undock:
if (Attached)
{
if (!Steady || !Open || Barred) { Enter(St.Docked); _w = true; break; }
Slow(); Measure();
string bad = NotReady();
if (bad != null) { _c = bad; Enter(St.Docked); break; }
_d.Disconnect();
break;
}
if (Corridor(true)) { _aN = _l - _H; Enter(St.Wait); }
break;
case St.Wait:
if (Attached) { _c = ""; Enter(St.Docked); break; }
if (_q && _a - _ab > 0.1)
{
string bad2 = Blocked();
if (bad2 == null) { _c = _f = ""; Enter(St.Build); break; }
_c = bad2;
if (_a - _ab > 30) { Enter(St.Home); break; }
}
if (!Fresh) { Lost(); break; }
double min = _aw + Clearance + 7, now = _aN.Length();
if (now > 1 && now < min) _aN *= min / now;
GoTo(_H + _aN, PointV(_H));
Aim(_h, Vector3D.Zero);
break;
case St.Home:
if (Attached) { _c = ""; Enter(St.Docked); break; }
if (!Ok(_d)) { _c = "connector uszkodzony, nie zadokuje"; Enter(St.Idle); break; }
if (_at >= MaxTries) { _c = "nie moge zadokowac, zabierz mnie"; Enter(St.Dead); break; }
if (!Fresh) { Lost(); _n = true; _c = _a - _aO < 3 && _bc.Contains("BRAK WOLNEGO PORTU") ? "czekam: wszystkie porty zajete lub niedostepne" : "czekam na sygnal portu"; break; }
if (_ax)
{
_ax = _A = false;
Save();
if (InLane()) { KeepRoll(); Enter(St.Dock); _F = true; break; }
}
if (_c.StartsWith("czekam")) _c = "";
Vector3D f = _i.Forward, q = _i.Translation + f * StandDist(), qv = PointV(q);
GoTo(q, qv);
Aim(-f, Vector3D.Zero);
if (Vector3D.Distance(_l, q) > 1.5 || (_j - qv).Length() > 0.3 || Vector3D.Dot(_h, f) > -0.998) break;
if (!Open || Barred) { _n = true; _c = Open ? "czekam: wylot z portu zasloniety" : "czekam: port zajety albo bez pradu"; break; }
if (!Steady) { _n = true; _c = "czekam, az baza przestanie sie obracac"; break; }
KeepRoll();
if (_x.ContainsKey(_m)) _P = _x[_m];
else _P = Math.Abs(_P.X) > Math.Abs(_P.Y) ? new Vector3D(Math.Sign(_P.X), 0, 0) : new Vector3D(0, _P.Y < 0 ? -1 : 1, 0);
Enter(St.Dock);
break;
case St.Dead:
if (Mate() != 0) { _c = ""; Enter(St.Docked); break; }
if (!Ok(_e)) { Drive(-_j); _be = true; }
else if (_be) { _be = false; Release(true); }
break;
case St.Dock:
if (!Ok(_d)) GiveUp("connector uszkodzony, odlatuje");
else if (_d.Status == MyShipConnectorStatus.Connected)
{
if (Mate() == _m) { _c = ""; Enter(St.Docked); break; }
_d.Disconnect();
GiveUp("to nie moj port, odlatuje");
}
if (!Fresh) GiveUp("zgubiony sygnal portu, odlatuje");
else if (!Open) GiveUp("port zajety albo bez pradu, odlatuje");
else if (_bC < Out()) GiveUp("cos stoi przed portem, odlatuje");
else if (!Steady) GiveUp("baza sie rusza, odlatuje");
bool near = !_F && _d.Status == MyShipConnectorStatus.Connectable;
long o = near ? Other() : 0;
if (o != 0 && o != _m) { GiveUp("to nie moj port, odlatuje"); near = false; }
if (!near) _ay = -1; else if (_ay < 0) _ay = _a;
if (Corridor(_F) && _F) { Enter(St.Home); _ax = _A = false; Save(); break; }
if (near && !_F && (_aP || _a - _ay > 3)) _d.Connect();
break;
}
}
void Magnet()
{
if (!Ok(_d) || Attached) return;
bool on = !(_b == St.Undock || _b == St.Dock && _F || _A)
|| _V && Vector3D.Dot(_d.GetPosition() + _h * ConnectorFace - _i.Translation, _i.Forward) > 6;
if (_d.Enabled != on) _d.Enabled = on;
}
void GiveUp(string why)
{
if (_F) return;
_F = true; _ab = _a; _at++;
_c = why;
}
void KeepRoll()
{
_P = Vector3D.TransformNormal(Perp(_t, _i.Forward), MatrixD.Transpose(_i));
}
bool Corridor(bool leave)
{
Vector3D f = _i.Forward, up = Perp(Vector3D.TransformNormal(_P, _i), f);
Vector3D c = Ok(_d) ? _d.GetPosition() + _h * ConnectorFace - _l : _h * 2;
Vector3D goal = _i.Translation + f * Vector3D.Dot(c, _h) - up * Vector3D.Dot(c, _t) + f.Cross(up) * Vector3D.Dot(c, _h.Cross(_t));
Vector3D x = _l - goal, u = _j - PointV(goal);
double d = Vector3D.Dot(x, f);
bool near = !leave && d < 6;
if (near) _ak = LaneTau;
Vector3D lat = x - f * d, side = lat * (near ? -0.8 : -0.4);
double off = lat.Length(), l = side.Length(), lean = Vector3D.Dot(_h, -f), want;
if (l > 1) side /= l;
Aim(-f, up);
if (leave)
{
if (_a - _ag > LostAfter)
{
_n = true; _c = "czekam na sygnal portu";
Drive(-_j);
return false;
}
if (_ba > Out())
{
_n = true; _c = "czekam: droga od portu zaslonieta";
Drive(side - u);
return false;
}
if (_c.StartsWith("czekam")) _c = "";
want = d < 3 ? 1.5 : CorridorSpeed;
Drive(f * Math.Min(want, 0.6 + _L * (_a - _ab)) + side - u);
return Vector3D.Dot(_l - _i.Translation, f) > StandDist() - 1;
}
want = -Math.Min(CorridorSpeed, Math.Sqrt(DockSpeed * DockSpeed + 2 * Math.Min(0.15, 0.2 * _L) * Math.Max(0, Math.Min(d, 6) - 1.5) + 2 * Math.Min(0.4, 0.25 * _L) * Math.Max(0, d - 6)));
double tol = d > 2.5 ? 0.15 + 0.05 * d : d > 1.5 ? 0.04 : 0.1;
_aP = off < tol && lean > 0.998 && (d > 8 || Vector3D.Dot(_t, up) > 0.998);
if (!_aP) { want = d < 2 ? 0.2 : 0; _aR = false; }
else
{
want = Math.Max(want, -Math.Max(0, d + 0.1));
double inward = -Vector3D.Dot(u, f);
if (inward > 0.05) _aR = true;
if (d < 0.5 && inward < 0.03 && (_aR || d < 0.05)) { _az += _E; want = 0; }
else if (_az < 0.7) _az = 0;
if (_az >= 0.7) want = 0;
}
Drive(f * want + side - u);
_aQ = d < 1 ? _aQ + _E : 0;
if (_aQ > 10 || _a - _ab > 180)
GiveUp("poprawiam podejscie nr " + (_at + 2));
return false;
}
void GoTo(Vector3D q, Vector3D pv)
{
Vector3D e = q - _l;
double d = e.Length(), a = 0.55 * _L, lag = 1.5;
double sp = Math.Min(Cruise, Math.Sqrt(a * a * lag * lag + 2 * a * d) - a * lag);
Vector3D want = d > 0.01 ? e / d * sp : Vector3D.Zero;
Drive(AvoidSite(Avoid(want + pv, d), d) - _j);
}
Vector3D Avoid(Vector3D vel, double ahead) { return _V ? Round(vel, ahead, _H, _aw + Clearance, PointV(_H), false) : vel; }
Vector3D AvoidSite(Vector3D vel, double ahead) { return _Y ? Round(vel, ahead, _al, _am, Vector3D.Zero, true) : vel; }
Vector3D Round(Vector3D vel, double ahead, Vector3D c, double R, Vector3D bv, bool strict)
{
Vector3D w = vel - bv, q = _l - c;
double dist = q.Length(), s = w.Length();
if (dist < 1 || s < 0.01) return vel;
Vector3D qn = q / dist, wn = w / s;
if (dist < R - 4) return !strict && Vector3D.Dot(qn, wn) > 0.3 ? vel : bv + qn * 3;
double along = -Vector3D.Dot(q, wn);
if (along <= 0 || along > ahead) return vel;
Vector3D miss = q + wn * along;
if (miss.Length() >= R) return vel;
Vector3D m = miss.Length() > 0.5 ? miss : Vector3D.CalculatePerpendicularVector(qn);
m = Perp(m, qn);
double sin = Math.Min(1, R / dist), cos = Math.Sqrt(1 - sin * sin);
double slow = dist < 3 * R ? Math.Min(s, Math.Max(3, Math.Sqrt(0.55 * _L * R))) : s;
return bv + (m * sin - qn * cos) * slow;
}
void Drive(Vector3D dv)
{
_aC = dv + _j;
Vector3D a = dv / _ak;
if (_j.Length() < 0.01 && _aC.Length() > 0.01 && _a >= _bh) _bh = _a + 0.15;
if (_a < _bh && a.Length() < Kick && _aC.Length() > 0.01) a = Vector3D.Normalize(_aC) * Kick;
double mw = 0;
for (int k = 0; k < 6; k++)
{
double need = Vector3D.Dot(a, _O[k]) * _K;
_aK[k] = need > 0 && _ad[k] > 0 ? Math.Min(MaxPush, need / _ad[k]) : 0;
mw += _aK[k] * _ad[k] * WattPerNewton / 1e6;
}
double cut = mw > _av * MaxPush ? _av * MaxPush / mw : 1;
for (int i = 0; i < _p.Count; i++)
{
var t = _p[i];
if (!Ok(t)) continue;
float o = (float)(_aK[Side(t)] * cut);
if (o < 0.002f) o = 0;
if (Math.Abs(t.ThrustOverridePercentage - o) > 0.004f || (o == 0 && t.ThrustOverridePercentage != 0)) t.ThrustOverridePercentage = o;
}
}
void Aim(Vector3D dir, Vector3D up)
{
Vector3D x = _h.Cross(dir); double s = x.Length(), c = Vector3D.Dot(_h, dir), ang = Math.Atan2(s, c);
Vector3D w = s > 1e-6 ? x / s * Rate(ang) : c < 0 ? _t * Rate(Math.PI) : Vector3D.Zero;
if (up != Vector3D.Zero && ang < 0.8)
{
Vector3D p = Perp(up, _h);
w += _h * Rate(Math.Atan2(Vector3D.Dot(_t.Cross(p), _h), Vector3D.Dot(_t, p)));
}
if (w.Length() < 0.001) w = _h * ((long)_a % 2 == 0 ? 0.001 : -0.001);
w *= AttitudeSign;
for (int i = 0; i < _y.Count; i++)
{
var g = _y[i];
if (!Ok(g)) continue;
Vector3D l = Vector3D.TransformNormal(w, MatrixD.Transpose(g.WorldMatrix));
g.Pitch = (float)l.X; g.Yaw = (float)l.Y; g.Roll = (float)l.Z;
g.GyroOverride = true;
}
}
static double Rate(double ang) { return MathHelper.Clamp(ang * 1.5, -0.7, 0.7); }
static Vector3D Perp(Vector3D v, Vector3D unit)
{
Vector3D r = v - unit * Vector3D.Dot(v, unit);
return r.LengthSquared() > 1e-8 ? Vector3D.Normalize(r) : Vector3D.CalculatePerpendicularVector(unit);
}
enum Ph { Go, In, Work, Out }
const double BallIn = 0.171, BallR = 1.3;
const double WelderHalf = 1.5;
const double DeepIn = 2.1;
const double Lift = 3;
class Need { public string Part; public int Count; }
IMyBroadcastListener _bf;
bool _q, _Y;
bool _aS, _aV;
string _f = "", _aD = "", _bi = "";
double _aj = -99, _aA, _am;
MatrixD _R;
Vector3D _al;
Vector3I _bF, _bG, _aW, _aE;
int _bj, _an, _B = -1, _aF, _aX;
bool _bH, _aG;
bool _aY;
readonly List<Need> _o = new List<Need>(), _bk = new List<Need>();
Ph _r;
int _u = -1, _bg;
int _ao = -1, _bI;
Vector3I _bJ;
Vector3I _S, _J;
Vector3D _v;
double _ai, _bl, _ap, _bm, _I, _bK = -99, _aT;
int _bn, _bo, _bp;
bool HasJob { get { return _Y && _B >= 0 && !Left && _a - _aj < 5; } }
bool Left { get { return _B == _ao && _aE == _bJ; } }
void ListenJob()
{
while (_bf.HasPendingMessage)
{
var m = _bf.AcceptMessage();
if (!(m.Data is MyTuple<MatrixD, string>)) continue;
var d = (MyTuple<MatrixD, string>)m.Data;
var f = d.Item2.Split('|');
if (f.Length != 9 || f[0] != "W1") continue;
_R = d.Item1; _aj = _a; _Y = true;
_bj = int.Parse(f[1]); _an = int.Parse(f[2]); _aY = f[3] == "1"; _aD = f[4];
var b = f[5].Split(','); _bF = Cell(b, 0); _bG = Cell(b, 3);
b = f[6].Split(','); Vector3D lo = At(Cell(b, 0)), hi = At(Cell(b, 3));
_al = (lo + hi) / 2; _am = Vector3D.Distance(lo, hi) / 2 + 2.2 + Lift + 6;
b = f[7].Split(';');
int was = _B;
_o.Clear();
if (b.Length < 7) _B = -1;
else
{
_B = int.Parse(b[0]); _aW = Cell(b[1].Split(','), 0); _aE = Cell(b[2].Split(','), 0);
_aF = int.Parse(b[3]); _aX = int.Parse(b[4]); _bi = b[5];
Parts(b[6], _o); _bH = b.Length > 7;
}
if (_B != was) _ao = -1;
_bk.Clear();
b = f[8].Split(';');
for (int i = 0; i < b.Length; i++) Parts(b[i], _bk);
}
}
static Vector3I Cell(string[] f, int i) { return new Vector3I(int.Parse(f[i]), int.Parse(f[i + 1]), int.Parse(f[i + 2])); }
static void Parts(string s, List<Need> to)
{
var f = s.Split(',');
for (int i = 0; i < f.Length; i++) { int k = f[i].IndexOf('*'); if (k > 0) to.Add(new Need { Part = f[i].Substring(0, k), Count = int.Parse(f[i].Substring(k + 1)) }); }
}
Vector3D At(Vector3I c) { return Vector3D.Transform((Vector3D)c * 2.5, _R); }
bool Welder()
{
for (int i = 0; i < _k.Count; i++) if (Ok(_k[i])) return true;
return false;
}
string Blocked()
{
if (!_Y || _a - _aj > 10) return "nie slysze stacji budowy";
if (_aY) { _q = false; Save(); return "BUDOWA GOTOWA"; }
if (!HasJob) return "stacja nie daje bloku" + (_aD.Length > 0 ? ": " + _aD : "");
double d = Vector3D.Distance(_al, _H), min = _am + _aw + Clearance + 15;
if (d < min) return "stacja za blisko bazy: " + d.ToString("0") + " m, trzeba " + min.ToString("0") + " m";
return null;
}
void Phase(Ph p) { _r = p; _ai = _a; if (p != Ph.Work) Weld(false); Save(); }
void Weld(bool on) { for (int i = 0; i < _k.Count; i++) if (Ok(_k[i]) && _k[i].Enabled != on) _k[i].Enabled = on; }
void Report(int block, int what, bool again = false)
{
if (again && _a - _bK < 1) return;
if (!again) _bg++;
_bK = _a;
IGC.SendBroadcastMessage(Channel + ".weld", new MyTuple<int, int, int>(block, what, _bg));
}
Vector3D MassFor(Vector3D t, Vector3D f, Vector3D up)
{
Vector3D c = Vector3D.Zero;
for (int i = 0; i < _k.Count; i++) if (Ok(_k[i])) { c = _k[i].GetPosition() + _k[i].WorldMatrix.Forward * (WelderHalf - BallIn) - _l; break; }
return t - f * Vector3D.Dot(c, _h) - up * Vector3D.Dot(c, _t) - f.Cross(up) * Vector3D.Dot(c, _h.Cross(_t));
}
void Build()
{
if (_aS)
{
if (_aT == 0) { _v = _h; _aT = 1; _bL = _l; }
Aim(_v, Vector3D.Zero); _ak = LaneTau;
Vector3D gone = _l - _bL, drift = gone - _v * Vector3D.Dot(gone, _v);
Drive(_v * Math.Min(2, 0.3 + 0.2 * (_a - _ai)) - drift * 0.8 - _j);
if (gone.Length() > 60 || _Y && Vector3D.Distance(_l, _al) > _am) { _aS = false; _aT = 0; if (!_q && _f.Length == 0) _f = "po rekompilacji"; Phase(Ph.Go); }
return;
}
if (!_Y) { _n = true; Aim(_h, Vector3D.Zero); Drive(-_j); if (_f.Length > 0) { _c = _f; Enter(St.Home); } return; }
if (_M.Count == 0 || _a - _aB > 20) { _aB = _a; Inventories(); }
if (_r == Ph.Go)
{
if (_f.Length == 0 && _aY) _f = "BUDOWA GOTOWA";
if (_f.Length == 0 && !_q) _f = "po rekompilacji";
if (HasJob) _aA = _a;
else if (_f.Length == 0 && _a - _aA > 20) _f = "stacja nie daje bloku" + (_aD.Length > 0 ? ": " + _aD : "");
if (_f.Length == 0 && HasJob && !Enough()) _f = "po komponenty";
if (_f.Length > 0) { _c = _f; _f = ""; Enter(St.Home); return; }
if (!HasJob) { _n = true; Aim(_h, Vector3D.Zero); Drive(-_j); return; }
if (_B != _u || _aW != _S || _aE != _J)
{
_u = _B; _aG = _bH; _S = _aW; _J = _aE; _ai = _a;
Vector3D f0 = Vector3D.TransformNormal((Vector3D)_J, _R), best = Vector3D.Zero;
double most = -9;
for (int k = 0; k < 6; k++)
{
Vector3D a = k < 2 ? _R.Right : k < 4 ? _R.Up : _R.Forward;
if (k % 2 == 1) a = -a;
if (Math.Abs(Vector3D.Dot(a, f0)) > 0.5) continue;
double z = Vector3D.Dot(a, _t);
if (z > most) { most = z; best = a; }
}
_v = best;
}
}
Vector3D f = Vector3D.TransformNormal((Vector3D)_J, _R);
Vector3D face = At(_S) + f * 1.25;
Vector3D goal = MassFor(face + f * (WeldGap + BallIn - _I), f, _v);
Vector3D far = (Vector3D)_J;
Vector3I end = far.X + far.Y + far.Z > 0 ? _bG : _bF;
double top = Vector3D.Dot((Vector3D)(end - _S), far) * 2.5;
Vector3D x = _l - goal;
double d = Vector3D.Dot(x, f);
Vector3D lat = x - f * d, side = lat * -0.8;
double off = lat.Length(), l = side.Length();
if (l > 1.5) side *= 1.5 / l;
bool straight = Vector3D.Dot(_h, f) > 0.998 && Vector3D.Dot(_t, _v) > 0.998;
_aZ = Vector3D.TransformNormal(x, MatrixD.Transpose(_R)); _bM = d; _bN = off; _bO = f;
bool open = top <= 0 && !_aG;
if (_r != Ph.Go) _ak = LaneTau;
switch (_r)
{
case Ph.Go:
_I = 0;
if (Vector3D.Dot(_h, f) > 0.99 && d > top + 1.5 && Vector3D.Distance(_l, _al) < _am + 6)
{
_ak = LaneTau;
Aim(f, _v);
double h = top + Lift - d;
double v0 = Math.Min(6, Math.Sqrt(2 * 0.35 * _L * off));
if (off > 1) side = lat * (-v0 / off);
Drive(side + f * MathHelper.Clamp(h * 0.4, -3, 1.5) - _j);
if (off < 0.3 && straight && d < top + Lift + 40) Phase(Ph.In);
break;
}
Vector3D o = goal - _al;
double b = Vector3D.Dot(o, f), R = _am + 4, q = b * b - o.LengthSquared() + R * R;
Vector3D start = goal + f * Math.Max(top + Lift, q > 0 ? -b + Math.Sqrt(q) : 0);
GoTo(start, Vector3D.Zero);
Aim(f, _v);
if (Vector3D.Distance(_l, start) < 1.5 && _j.Length() < 0.5 && straight) Phase(Ph.In);
break;
case Ph.In:
if (_f.Length > 0 || HasJob && (_B != _u || _aE != _J || _aW != _S)) { Phase(Ph.Out); break; }
if (_a - _ai > 150) { _c = "nie moge podejsc do bloku"; Leave(3); break; }
Aim(f, _v);
bool lined = straight && off < (open ? 0.3 : 0.05 + 0.05 * Math.Max(0, d - 2));
double want = lined ? -Math.Min(CorridorSpeed, Math.Sqrt(2 * Math.Min(0.8, 0.3 * _L) * Math.Max(0, d - 0.5)) + Math.Max(0, Math.Min(0.25, d * 0.8))) : 0;
if (d < 0) want = -d * 0.5;
Drive(f * want + side - _j);
if (d > -0.08 && d < 0.12 && off < (open ? 0.1 : 0.05) && straight && _j.Length() < 0.15)
{
Phase(Ph.Work);
_bl = _ap = _a; _bm = -1; _bn = Stock(); _bo = _aX; _bp = Sum(_o);
Report(_u, 1);
Weld(true);
}
break;
case Ph.Work:
Aim(f, _v);
Drive(f * (_aG ? MathHelper.Clamp(-d, -0.4, 0.4) : MathHelper.Clamp(-d * 0.6, -0.15, 0.15)) + side - _j);
Weld(true);
Report(_u, 1, true);
if (_f.Length > 0) { Phase(Ph.Out); break; }
Work();
break;
case Ph.Out:
Aim(f, _v);
Drive(f * Math.Min(d < 4 ? 1.5 : CorridorSpeed, 0.3 + 0.7 * (_a - _ai)) + side - _j);
if (d - _I > top + Lift - 0.5) { _I = 0; _u = -1; _aA = _a; Phase(Ph.Go); }
break;
}
}
Vector3D _bL;
void Work()
{
int have = Stock(), need = Sum(_o);
bool same = HasJob && _B == _u;
if (have != _bn || same && (_aX != _bo || need != _bp)) { _bn = have; if (same) { _bo = _aX; _bp = need; } _ap = _a; }
if (!same)
{
if (_B >= 0 && _a - _bl > 5) Phase(Ph.Out);
return;
}
if (_aF == 3) { Leave(2); return; }
if (_aF == 0)
{
if (_a - _bl > 12) Leave(3);
return;
}
if (_bm < 0) { _bm = _a; if (_ap < _a) _ap = _a; }
if (_aG && _aF == 2 && _I < DeepIn) { _I = Math.Min(DeepIn, _I + 0.4 * _E); _ap = _a; }
double idle = _a - _ap;
if (_aF == 1)
{
if (idle < WeldSettle + PlateTime * need) return;
for (int i = 0; i < _o.Count; i++) if (Have(_o[i].Part) == 0) { _f = "po komponenty"; return; }
Leave(2);
return;
}
if (idle < 5) return;
bool some = _o.Count == 0;
for (int i = 0; i < _o.Count && !some; i++) some = Have(_o[i].Part) > 0;
if (!some) { _f = "po komponenty"; return; }
if (!_aG) _I = Math.Min(WeldGap - 0.05, _I + 0.1 * _E);
if (idle > 12) Leave(3);
}
void Remind()
{
if (_ao < 0 || !Left || _a - _aj > 3) { _bq = 0; return; }
Report(_ao, _bI, true);
_bq += _E;
if (_bq > 15) _ao = -1;
}
double _bq;
void Leave(int what) { Report(_u, what); _ao = _u; _bJ = _J; _bI = what; Phase(Ph.Out); }
readonly List<IMyInventory> _M = new List<IMyInventory>(), _C = new List<IMyInventory>();
readonly List<IMyTerminalBlock> _br = new List<IMyTerminalBlock>();
readonly List<MyInventoryItem> _N = new List<MyInventoryItem>();
readonly Dictionary<string, int> _T = new Dictionary<string, int>();
IMyInventory _s;
double _aB = -99, _aU, _bP = -99, _bQ;
string _a0 = "";
static MyItemType Item(string part) { return MyItemType.MakeComponent(part); }
int Have(string part)
{
int n = 0;
for (int i = 0; i < _M.Count; i++) n += (int)_M[i].GetItemAmount(Item(part));
return n;
}
int Stock()
{
int n = 0;
for (int i = 0; i < _M.Count; i++)
{
_N.Clear(); _M[i].GetItems(_N);
for (int j = 0; j < _N.Count; j++) if (_N[j].Type.TypeId.EndsWith("_Component")) n += (int)_N[j].Amount;
}
return n;
}
static int Sum(List<Need> a) { int n = 0; for (int i = 0; i < a.Count; i++) n += a[i].Count; return n; }
bool Enough()
{
if (_o.Count == 0) return true;
if (Have(_o[0].Part) == 0) return false;
double kg = 0, m3 = 0; bool all = true;
_T.Clear();
for (int i = 0; i < _o.Count; i++)
{
Add(_o[i], _o[i].Count, ref kg, ref m3);
if (Have(_o[i].Part) < _T[_o[i].Part]) all = false;
}
return all || Cargo() > 0.85 && (kg > MaxCargoKg || m3 > Room);
}
void Add(Need n, int count, ref double kg, ref double m3)
{
int w; _T.TryGetValue(n.Part, out w); _T[n.Part] = w + count;
var f = Item(n.Part).GetItemInfo();
kg += count * f.Mass; m3 += count * f.Volume;
}
double Room { get { return _s != null ? (double)_s.MaxVolume * 0.98 : 0; } }
double Cargo()
{
double kg = 0;
for (int i = 0; i < _M.Count; i++) kg += (double)_M[i].CurrentMass;
return Math.Max(kg / MaxCargoKg, _s != null && Room > 0 ? (double)_s.CurrentVolume / Room : 1);
}
void Inventories()
{
_M.Clear(); _C.Clear(); _a1.Clear(); _s = null;
var other = Attached ? _d.OtherConnector : null;
GridTerminalSystem.GetBlocks(_br);
for (int i = 0; i < _br.Count; i++)
{
var b = _br[i];
if (!Ok(b) || b.InventoryCount == 0) continue;
if (b.IsSameConstructAs(Me))
{
if (!(b is IMyCargoContainer || b is IMyShipWelder || b is IMyShipConnector)) continue;
var v = b.GetInventory(0);
_M.Add(v);
if (b is IMyCargoContainer && (_s == null || v.MaxVolume > _s.MaxVolume)) _s = v;
}
else if (other != null && b.IsSameConstructAs(other))
{
if (b is IMyCargoContainer || b is IMyShipConnector) _C.Insert(0, b.GetInventory(0));
else if (b is IMyAssembler) { _C.Add(((IMyAssembler)b).OutputInventory); _a1.Add((IMyAssembler)b); }
}
}
}
void Load()
{
if (_a - _aB > 20 || _s == null) { _aB = _a; Inventories(); }
if (_f.Length > 0) _f = "";
string no = Blocked();
if (no != null) { _c = no; _aU = _a; return; }
if (_s == null) { _c = "brak kontenera"; return; }
if (!Welder()) { _c = "uszkodzona spawarka"; return; }
double kg = 0, m3 = 0; _T.Clear(); _aV = false;
Fill(_o, ref kg, ref m3);
var must = new List<Need>();
foreach (var w in _T) must.Add(new Need { Part = w.Key, Count = w.Value });
if (!_aV) Fill(_bk, ref kg, ref m3);
_N.Clear(); _s.GetItems(_N);
for (int i = 0; i < _N.Count; i++)
{
var it = _N[i]; int w = 0;
bool part = it.Type.TypeId.EndsWith("_Component");
if (part) _T.TryGetValue(it.Type.SubtypeId, out w);
int more = part ? (int)it.Amount - w : (int)Math.Ceiling((double)it.Amount);
if (more <= 0) continue;
for (int j = 0; j < _C.Count; j++)
if (_C[j].CanItemsBeAdded(more, it.Type) && _s.CanTransferItemTo(_C[j], it.Type) && _s.TransferItemTo(_C[j], it, more)) return;
}
bool ok = true;
for (int i = 0; i < must.Count; i++) if (Have(must[i].Part) < must[i].Count) ok = false;
if (_a - _bP > 2) _bQ = _a;
_bP = _a;
bool path = true, late = ok && _a - _bQ > 12, order = OrderParts && _a - _bR > 3;
if (order) _aH = "";
_a0 = "";
foreach (var w in _T)
{
int lack = w.Value - Have(w.Key);
if (late || lack <= 0) continue;
var type = Item(w.Key);
int stock = 0;
for (int j = 0; j < _C.Count; j++)
{
int there = (int)_C[j].GetItemAmount(type);
if (there <= 0) continue;
stock += there;
if (!_C[j].CanTransferItemTo(_s, type)) { path = false; continue; }
var item = _C[j].FindItem(type);
if (item.HasValue && _C[j].TransferItemTo(_s, item.Value, Math.Min(lack, (int)item.Value.Amount))) { _aU = _a; _c = "laduje komponenty"; return; }
}
if (order && lack > stock) Order(w.Key, lack - stock);
}
if (order) _bR = _a;
for (int i = 0; i < must.Count; i++)
{
int lack = must[i].Count - Have(must[i].Part);
if (lack > 0) { _a0 += (_a0.Length > 0 ? ", " : "") + must[i].Part + " " + lack; }
}
if (!ok) { _bS = _a; _c = (path ? "baza nie ma: " : "przenosnik nie przepuszcza: ") + _a0 + (path ? _aH : ""); return; }
if (!late && _a - _aU < 2) { _c = "laduje komponenty"; return; }
string bad = NotReady();
if (bad == null && _z < WorkCharge) bad = "bateria sie laduje";
if (bad != null) { _c = bad; return; }
_c = ""; _w = true;
}
readonly List<IMyAssembler> _a1 = new List<IMyAssembler>();
readonly List<MyProductionItem> _aq = new List<MyProductionItem>();
double _bR = -99;
string _aH = "";
void Order(string part, int count)
{
IMyAssembler best = null; MyDefinitionId id = new MyDefinitionId(); int least = 0; bool busy = false;
for (int k = 0; k < 2 && best == null; k++)
{
if (!MyDefinitionId.TryParse("MyObjectBuilder_BlueprintDefinition/" + part + (k == 1 ? "Component" : ""), out id)) continue;
for (int i = 0; i < _a1.Count; i++)
{
var a = _a1[i];
if (!Ok(a) || a.Mode != MyAssemblerMode.Assembly || !a.CanUseBlueprint(id)) continue;
a.GetQueue(_aq);
for (int j = 0; j < _aq.Count; j++) if (_aq[j].BlueprintId == id) { count -= (int)Math.Ceiling((double)_aq[j].Amount); busy |= a.IsProducing; }
if (!a.IsWorking || a.Repeating || a.CooperativeMode || a.CustomName.Contains("Ignore")) continue;
if (best == null || _aq.Count < least) { best = a; least = _aq.Count; }
}
}
if (count > 0 && best != null)
{
best.AddQueueItem(id, (MyFixedPoint)count);
Log("ZLECAM " + part + " " + count + " w " + best.CustomName);
busy = true;
}
string s = count > 0 && best == null ? ", nie ma wolnej montowni do " + part : busy ? ", zlecone montowni" : ", montownia stoi (brak sztabek albo pradu?)";
if (_aH.Length == 0 || _aH == ", zlecone montowni") _aH = s;
}
void Fill(List<Need> list, ref double kg, ref double m3)
{
for (int i = 0; i < list.Count && !_aV; i++)
{
var f = Item(list[i].Part).GetItemInfo();
int n = list[i].Count;
int fit = (int)Math.Min(n, Math.Min((MaxCargoKg - kg) / f.Mass, (Room - m3) / f.Volume));
if (fit < n) _aV = true;
if (fit > 0) Add(list[i], fit, ref kg, ref m3);
}
}
void Charge()
{
int full = -1;
for (int i = 0; i < _g.Count; i++)
if (Ok(_g[i]) && _g[i].Enabled && (full < 0 || Level(_g[i]) > Level(_g[full]) + (_g[full].ChargeMode == ChargeMode.Auto ? 0.1 : 0))) full = i;
for (int i = 0; i < _g.Count; i++)
{
if (!Ok(_g[i])) continue;
var m = i != full && !_w && Level(_g[i]) < 0.99 ? ChargeMode.Recharge : ChargeMode.Auto;
if (_g[i].ChargeMode != m) _g[i].ChargeMode = m;
}
}
static double Level(IMyBatteryBlock b) { return b.MaxStoredPower > 0 ? b.CurrentStoredPower / b.MaxStoredPower : 0; }
const string LogHead = "=== DZIENNIK DRONA ===";
const int LogLines = 80;
readonly List<string> _ar = new List<string>();
string _bs = "", _a2 = "";
bool _bt;
double _bT = -99, _aI = -1, _bu;
Vector3D _aZ, _bO, _aC;
double _bM, _bN, _bh, _ak = Tau;
void OpenLog()
{
string t = Me.CustomData ?? "";
int i = t.IndexOf(LogHead);
_bs = (i < 0 ? t : t.Substring(0, i)).TrimEnd();
if (i < 0) return;
var f = t.Substring(i + LogHead.Length).Split('\n');
for (int k = 0; k < f.Length; k++) if (f[k].Trim().Length > 0) _ar.Add(f[k].TrimEnd());
}
void Log(string s)
{
_ar.Add(DateTime.Now.ToString("HH:mm:ss ") + s);
if (_ar.Count > LogLines) _ar.RemoveRange(0, _ar.Count - LogLines);
_bt = true;
}
void WriteLog()
{
_bT = _a; _bt = false;
Me.CustomData = (_bs.Length > 0 ? _bs + "\n\n" : "") + LogHead + "\n" + string.Join("\n", _ar);
}
void Note(string argument)
{
if (!string.IsNullOrWhiteSpace(argument)) Log("KOMENDA " + argument.Trim());
string key = _b + (_b == St.Build ? " " + _r + _u : "") + " ";
for (int i = 0; i < _c.Length; i++) if (!char.IsDigit(_c[i])) key += _c[i];
if (_b == St.Docked && _c == "laduje komponenty" && _a2.StartsWith("Docked")) key = _a2;
if (key != _a2) { _a2 = key; Log(Where()); _aI = -1; }
bool still = Flying && _b != St.Wait && !(_b == St.Build && _r == Ph.Work) && _j.Length() < 0.15;
if (!still) _aI = -1;
else if (_aI < 0) { _aI = _a; _bu = _a + 10; }
else if (_a > _bu) { _bu = _a + 30; Log("STOI od " + (_a - _aI).ToString("0") + " s: " + Where()); }
if (_bt && _a - _bT > 5) WriteLog();
}
string Where()
{
string s = _b + (_c.Length > 0 ? " (" + _c + ")" : "") + (_n ? " czeka" : "");
double push = 0;
for (int k = 0; k < 6; k++) push = Math.Max(push, _aK[k]);
if (_b == St.Build)
{
s += " " + _r + " blok " + _u + " " + (_u == _B ? _bi : "") + " komorka " + _S.X + "," + _S.Y + "," + _S.Z + " strona " + _J.X + "," + _J.Y + "," + _J.Z;
if (_u >= 0) s += " | do celu " + F(_bM) + " w bok " + F(_bN) + " m (osie stacji " + F(_aZ.X) + " " + F(_aZ.Y) + " " + F(_aZ.Z) + ") kat " + Deg(_h, _bO) + " obrot " + Deg(_t, _v);
s += " | sygnal stacji " + (_a - _aj).ToString("0") + " s temu";
}
if (Flying) s += " | v " + F(_j.Length()) + " chce " + F(_aC.Length()) + " m/s ciag " + (push * 100).ToString("0") + "% masa " + (_K / 1000).ToString("0.0") + " t acc " + F(_L) + " silniki " + _ae + "/" + _ac + " gyro " + _U;
return s;
}
static string F(double x) { return x.ToString("0.00"); }
static string Deg(Vector3D a, Vector3D b) { return (Math.Acos(MathHelper.Clamp(Vector3D.Dot(a, b), -1, 1)) * 180 / Math.PI).ToString("0.0"); }
void Tell()
{
string name = Names[(int)_b];
var sb = new StringBuilder("SEAI SPAWARKA 1.1\n");
sb.Append(name);
if (_c.Length > 0) sb.Append(" (").Append(_c).Append(')');
sb.Append("\nBateria ").Append((_z * 100).ToString("0")).Append("%  masa ").Append((_K / 1000).ToString("0.0")).Append(" t");
if (_V) sb.Append("\nDo portu ").Append(Vector3D.Distance(_l, _i.Translation).ToString("0")).Append(" m");
sb.Append(!Fresh ? "\nBRAK ZGODY PORTU: " + (_a - _aO < 15 ? _bc : "czekam na " + DockChannel + ". Sprawdz Port dla... na PB matki, anteny i wlasciciela PB") : !Open ? "\nPORT ZAJETY ALBO BEZ PRADU" : Barred ? "\nWYLOT Z PORTU ZASLONIETY" : "");
sb.Append("\nID: ").Append(_d == null ? "brak" : _d.EntityId.ToString()).Append(" / port: ").Append(_m);
sb.Append("\nDok: ").Append(DockChannel).Append(" / budowa: ").Append(Channel);
if (_b == St.Build && _n) sb.Append("\nczeka na blok od stacji");
if (_aa.Length > 0) sb.Append("\nBRAKUJE: ").Append(_aa);
if (_q || _b == St.Build)
{
if (_Y) sb.Append("\nBudowa: stoi ").Append(_an - _bj).Append(" z ").Append(_an);
if (_b == St.Build) sb.Append("\n").Append(_r == Ph.Go ? "leci do: " : _r == Ph.In ? "podchodzi do: " : _r == Ph.Work ? "spawa: " : "odsuwa sie, ").Append(_bi);
sb.Append("\nLadunek ").Append((Cargo() * 100).ToString("0")).Append('%');
}
sb.Append("\n\nKomendy: start wylot dock stop reset\nCzas ").Append(Runtime.LastRunTimeMs.ToString("0.00")).Append(" ms, instr. ").Append(Runtime.CurrentInstructionCount);
_by = sb.ToString();
try { Draw(); } catch (Exception) { _G = null; }
string hud = "Dron: " + name + (_b == St.Dead ? ": " + _c : "") + (_b != St.Docked && _z < 0.1 ? " SOS MALO PRADU" : "");
for (int i = 0; i < _D.Count; i++) if (Ok(_D[i]) && _D[i].HudText != hud) _D[i].HudText = hud;
}
enum Mood { None, Work, Ready, Rest, Wait, Broken }
Mood _bv;
int _bU;
double _bS = -99, _bV, _bW = -99;
bool Broken { get { return _aa.Length > 0 || !Ok(_e) || !Ok(_d) || _U == 0 || _aL || _ae < _ac; } }
Mood Feel()
{
if (_b == St.Dead || Broken || !Welder()) return Mood.Broken;
bool wait;
if (_b == St.Docked)
{
bool easy = _c.Length == 0 || _c == "laduje komponenty" || _c == "bateria sie laduje" && _aJ > 0.0005;
wait = _a - _bS < 4 || (_q || _w) && !easy;
}
else wait = Flying && (_b == St.Wait ? _c.Length > 0 : _n || _F || _z < HomeCharge);
if (wait) _bW = _a; else _bV = _a;
if (_a - _bV > 5 || _bv == Mood.Wait && _a - _bW < 4) return Mood.Wait;
return Flying ? Mood.Work : _b == St.Docked && _aY ? Mood.Ready : Mood.Rest;
}
void Light(Mood m)
{
if (m == _bv && _Z.Count == _bU) return;
_bv = m; _bU = _Z.Count;
for (int i = 0; i < _Z.Count; i++)
{
var l = _Z[i];
if (!Ok(l)) continue;
l.Enabled = true;
l.Color = m == Mood.Broken ? Red : m == Mood.Wait ? Yellow : m == Mood.Rest ? Blue : Green;
l.BlinkIntervalSeconds = m == Mood.Broken ? 0.5f : m == Mood.Wait ? 1.5f : m == Mood.Ready ? 3 : 0;
l.BlinkLength = 50;
}
}
IMyTextSurface _G;
string _bX = "";
double _bY = -99;
bool _bw;
static readonly Color Green = new Color(50, 220, 90), Blue = new Color(60, 160, 255), Yellow = new Color(255, 200, 30),
Red = new Color(255, 50, 40), Gray = new Color(130, 130, 130), Dark = new Color(45, 45, 45);
void Draw()
{
if (_G == null) return;
bool broken = Broken;
bool load = _b == St.Docked && _aJ > 0.0005, leave = _b == St.Undock || _b == St.Dock && _F;
int sig = !Fresh ? 0 : Open && !Barred ? 2 : 1;
float built = _b == St.Build && _an > 0 ? (_an - _bj) / (float)_an : 0;
string pct = (_z * 100).ToString("0") + "%", now = _b + pct + broken + _n + load + leave + sig + (_b == St.Build ? built.ToString("0.00") + (_r == Ph.Work) : "");
if (now == _bX && _a - _bY < 10) return;
_bX = now; _bY = _a; _bw = !_bw;
Vector2 size = _G.SurfaceSize, o = (_G.TextureSize - size) / 2;
float w = size.X, h = size.Y;
using (var f = _G.DrawFrame())
{
if (_bw) f.Add(new MySprite());
float cy = o.Y + h * 0.33f, u = Math.Min(h * 0.5f, w * 0.27f);
if (_b == St.Dead) Alarm(f, o.X + w * 0.38f, cy, h * 0.6f, Red);
else
{
Color c = broken ? Red : _b == St.Docked ? Green : _b == St.Idle ? Gray : _n ? Yellow : Blue;
float x = o.X + w * (_b == St.Docked ? 0.13f : 0.38f) + u / 2, mid = o.X + w * 0.25f;
Box(f, "SquareSimple", o.X + w * 0.05f, cy, w * 0.07f, h * 0.6f, Gray);
Box(f, "SquareSimple", o.X + w * 0.1f, cy, w * 0.04f, h * 0.2f, Gray);
Box(f, "SquareSimple", x, cy, u, u, c);
if (broken) Alarm(f, x, cy, u * 0.85f, Color.Black);
else if (_b == St.Docked)
{
Box(f, "SquareSimple", x - u * 0.17f, cy + u * 0.1f, u * 0.14f, u * 0.38f, Color.Black, -Math.PI / 4);
Box(f, "SquareSimple", x + u * 0.1f, cy, u * 0.14f, u * 0.68f, Color.Black, Math.PI / 4);
}
if (_b == St.Docked) { }
else if (_b == St.Idle) Box(f, "SquareSimple", mid, cy, u * 0.36f, u * 0.36f, c);
else if (_n)
{
Box(f, "SquareSimple", mid - u * 0.14f, cy, u * 0.15f, u * 0.6f, c);
Box(f, "SquareSimple", mid + u * 0.14f, cy, u * 0.15f, u * 0.6f, c);
}
else if (_b == St.Build)
{
float k = u * 0.6f, done = k * built;
Box(f, "SquareSimple", mid, cy, k, k, Gray);
if (done > 1) Box(f, "SquareSimple", mid, cy + (k - done) / 2, k, done, _r == Ph.Work ? Yellow : Green);
}
else Box(f, "Triangle", mid, cy, u * 0.8f, u * 0.55f, c, leave ? Math.PI / 2 : -Math.PI / 2);
}
float bx = o.X + w * 0.85f, by = o.Y + h * 0.6f, b = w * 0.065f;
for (int i = 0; i < 3; i++)
{
float bh = h * (0.18f + 0.16f * i);
Box(f, "SquareSimple", bx + (i - 1) * b * 1.4f, by - bh / 2, b, bh, sig == 0 ? Gray : sig == 1 ? Yellow : Green);
}
if (sig == 0)
{
Box(f, "SquareSimple", bx, by - h * 0.25f, b * 0.8f, h * 0.5f, Red, Math.PI / 4);
Box(f, "SquareSimple", bx, by - h * 0.25f, b * 0.8f, h * 0.5f, Red, -Math.PI / 4);
}
float ty = o.Y + h * 0.83f, th = h * 0.28f, tw = w * 0.45f, tx = o.X + w * 0.03f, e = h * 0.025f;
Color q = _z >= ReadyCharge ? Green : _z >= HomeCharge ? Yellow : Red;
Box(f, "SquareSimple", tx + tw / 2, ty, tw, th, Gray);
Box(f, "SquareSimple", tx + tw + w * 0.015f, ty, w * 0.03f, th * 0.45f, Gray);
Box(f, "SquareSimple", tx + tw / 2, ty, tw - 2 * e, th - 2 * e, Dark);
float fill = (tw - 4 * e) * (float)MathHelper.Clamp(_z, 0, 1);
if (fill > 1) Box(f, "SquareSimple", tx + 2 * e + fill / 2, ty, fill, th - 4 * e, q);
if (load) Box(f, "IconEnergy", tx + tw / 2, ty, th * 0.95f, th * 0.95f, Color.White);
Vector2 one = _G.MeasureStringInPixels(new StringBuilder(pct), "White", 1f);
if (one.X > 0 && one.Y > 0)
{
float sc = Math.Min(w * 0.42f / one.X, h * 0.38f / one.Y);
f.Add(new MySprite(SpriteType.TEXT, pct, new Vector2(o.X + w * 0.98f, ty - one.Y * sc / 2), null, q, "White", TextAlignment.RIGHT, sc));
}
}
}
void Alarm(MySpriteDrawFrame f, float x, float y, float size, Color c)
{
Color ink = c == Color.Black ? Yellow : Color.Black;
Box(f, "Triangle", x, y, size * 1.1f, size, c);
Box(f, "SquareSimple", x, y + size * 0.05f, size * 0.12f, size * 0.32f, ink);
Box(f, "SquareSimple", x, y + size * 0.37f, size * 0.12f, size * 0.12f, ink);
}
void Box(MySpriteDrawFrame f, string sprite, float x, float y, float w, float h, Color c, double rot = 0)
{
f.Add(new MySprite(SpriteType.TEXTURE, sprite, new Vector2(x, y), new Vector2(w, h), c, null, TextAlignment.CENTER, (float)rot));
}
