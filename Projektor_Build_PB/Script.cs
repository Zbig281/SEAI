// SEAI STACJA DRUKOWANIA 1.3.3 / MAS_MobileBase v_1_0 / 2319 blokow / jedna spawarka
// Cala lista jest w tym kodzie. Wklej calosc do EDIT; Custom Data nie wymaga zmiany.
// Projektor: blueprint Workshop 3619923340. Argument reset: zapomnij zgloszenia blokow. Start/stop na PB SPAWARKI.
// ------- CONFIG -------
const string Channel = "SpeedyWelder";  // the same text as in the script of the drone
static readonly bool UseEmbeddedBlueprint = true; // true = MAS z kodu; false = lista WDL1/2/3 w Custom Data (limit 64000)
const float AntennaRange = 2000;       // m, set on every start and recompile
const float BeaconRange = 1000;        // m, if the station has one; 0 = beacon off
const int ListRowsPerRun = 100; // gorny limit wierszy listy na przebieg
const int BlocksPerRun = 60;           // blocks checked in one run
const int Clear = 0;                   // free cells on every side of the way of the drone, which is one cell wide
static readonly int BuildLayerAxis = -1; // -1 = dlugosc blueprintu; 0 = X, 1 = Y, 2 = Z (osie blueprintu)
static readonly int BuildLayerDirection = 0; // 0 = od konca blizszego poczatkowi budowy; 1 = min -> max, -1 = max -> min
// ----------------------
class Kind { public string Type, Sub; public int[] Part, Count; public int Critical; }
class Block
{
public Kind K;
public Vector3I P, Lo, Hi;
public Vector3I Pos, Min, Max;
public int[] Near;
public St S;
public Vector3I Look, Front;
public Vector3I Head, Up;
public bool Start;
public int Turn = -1;
public Vector3I PlanCell, PlanDir;
public Vector3I Cell, Dir;
}
enum St { Missing, There, Unfinished, Done, Wrong }
readonly List<Block> _a = new List<Block>();
readonly List<Kind> _Q = new List<Kind>();
string[] _x = new string[0];
string _q = "", _R = "";
bool _D;
int _E;
readonly Dictionary<Vector3I, int> _t = new Dictionary<Vector3I, int>();
readonly List<IMyProjector> _F = new List<IMyProjector>();
IMyProjector _d;
IMyCubeGrid _c;
Vector3I _S, _T;
Vector3I _G, _u, _H;
string _h = "";
int _i, _r;
int _b = -1, _U;
int _y, _s, _V, _W, _m;
bool _g;
bool _j, _I;
readonly List<int> _n = new List<int>();
readonly List<int> _o = new List<int>();
int _J;
int _p = -1, _v, _w, _K;
Vector3I _X, _L;
string _z = "", _M = "";
static readonly Vector3I[] Dirs = { new Vector3I(1, 0, 0), new Vector3I(-1, 0, 0), new Vector3I(0, 1, 0), new Vector3I(0, -1, 0), new Vector3I(0, 0, 1), new Vector3I(0, 0, -1) };
static readonly string[] DirNames = { "Right", "Left", "Up", "Down", "Backward", "Forward" };
readonly IMyBroadcastListener _N;
double _e, _A = -99, _O = -99, _Y = -99;
int _f = -1, _Z = -1;
int _B;
Vector3I _aa, _P;
string _ab = "";
readonly HashSet<int> _k = new HashSet<int>();
readonly HashSet<int> _l = new HashSet<int>();
readonly Dictionary<string, int> _C = new Dictionary<string, int>();
public Program()
{
Runtime.UpdateFrequency = UpdateFrequency.Update10;
_N = IGC.RegisterBroadcastListener(Channel + ".weld");
BeginList();
GridTerminalSystem.GetBlocksOfType(_F, b => b.CubeGrid == Me.CubeGrid);
}
void Marks(string s, HashSet<int> to, int per)
{
var f = s.Split(','); int k;
for (int i = 0; i < f.Length; i++) if (int.TryParse(f[i], out k) && k >= 0 && k < _a.Count * per) to.Add(k);
}
public void Save() { if (listLoading || _R.Length > 0) return; layerSavePending = false; Storage = _q + _a.Count + "|" + string.Join(",", _k) + "|" + string.Join(",", _l) + "|" + _B + LayerStorage(); }
public void Main(string argument, UpdateType updateSource)
{
_e += Runtime.TimeSinceLastRun.TotalSeconds;
if (listLoading)
{
ReadListStep();
string progress = "STACJA / WCZYTUJE LISTE " + listLine + "/" + listLines.Length + " / bloki " + _a.Count;
Echo(progress); Screen(progress);
Runtime.UpdateFrequency = UpdateFrequency.Update10;
return;
}
if (argument != null && argument.Trim().ToLower() == "reset") { _k.Clear(); _l.Clear(); LayerReset(); Save(); }
Listen();
_h = _R;
if (_h.Length == 0) _h = FindProjector();
if (_h.Length == 0)
{
PathListen();
if (_b >= 0 && _b < _a.Count) Scan();
else if (_b < 0) { _b = 0; _y = _s = _V = _W = 0; _U = _d.RemainingBlocks; }
else if (_b == _a.Count) { Compare(); _b++; }
else if (_b == _a.Count + 1) { if (_j || _s == 0) { if (Sort()) _b++; } else { _n.Clear(); _b++; } }
else Pick();
Send();
}
else { _b = -1; _g = _j = false; _m = 0; _p = -1; }
if (_e - _ac >= 1 || _h != _ad || !string.IsNullOrWhiteSpace(argument)) { _ac = _e; _ad = _h; Show(); }
if (layerSavePending) Save();
Echo(_ae);
Echo("\nCzas " + Runtime.LastRunTimeMs.ToString("0.00") + " ms, instr. " + Runtime.CurrentInstructionCount);
Runtime.UpdateFrequency = placeAt < 0 && _e - _A > 90 && (_h.Length > 0 || _g && totalThere == _a.Count && totalUnfinished == 0 && _k.Count == 0) ? UpdateFrequency.Update100 : UpdateFrequency.Update10;
}
double _ac = -99;
string _ae = "", _ad = "";
bool WorkBudget { get { return Runtime.CurrentInstructionCount < Runtime.MaxInstructionCount / 2; } }
bool listLoading;
string[] listLines;
int listLine, listCount, listEnd = -1, listCheck, linkCheck;
bool compactList, deltaList;
readonly List<List<int>> listLinks = new List<List<int>>();
void BeginList()
{
string data = UseEmbeddedBlueprint ? EmbeddedBlueprint : Me.CustomData;
if (string.IsNullOrWhiteSpace(data)) { _R = "BRAK LISTY: wlacz UseEmbeddedBlueprint lub wklej liste do Custom Data"; return; }
listLines = data.Split('\n'); listLoading = true;
}
void ReadListStep()
{
try
{
for (int n = 0; n < ListRowsPerRun && WorkBudget && listLine < listLines.Length; n++, listLine++)
{
var f = listLines[listLine].Trim().Split('|');
if (f[0].Length == 0) continue;
if (f[0] == "WDL1" || f[0] == "WDL2" || f[0] == "WDL3")
{
if (listCount != 0 || f.Length != 4) throw new Exception("naglowek");
deltaList = f[0] == "WDL3"; compactList = f[0] == "WDL2"; _q = f[1]; _D = f[2] == "Large"; listCount = int.Parse(f[3]);
if (listCount < 1 || listCount > 30000 || (f[2] != "Large" && f[2] != "Small")) throw new Exception("rozmiar");
}
else if (listCount == 0 || listEnd >= 0) throw new Exception("kolejnosc");
else if (f[0] == "C") _x = f[1].Split(',');
else if (f[0] == "T")
{
var k = new Kind(); int cut = f[1].IndexOf('/');
k.Type = f[1].Substring(0, cut); k.Sub = f[1].Substring(cut + 1); k.Critical = int.Parse(f[3]);
var r = f[2].Split(','); k.Part = new int[r.Length]; k.Count = new int[r.Length];
for (int j = 0; j < r.Length; j++)
{
var q = r[j].Split('*'); k.Part[j] = int.Parse(q[0]); k.Count[j] = int.Parse(q[1]);
if (k.Part[j] < 0 || k.Part[j] >= _x.Length || k.Count[j] <= 0) throw new Exception("komponent");
}
_Q.Add(k);
}
else if (f[0] == "B")
{
var q = f[1].Split(';');
if (q.Length != 6) throw new Exception("wiersz bloku");
if (deltaList)
{
Vector3I p = (_a.Count == 0 ? Vector3I.Zero : _a[_a.Count - 1].P) + ShortVec(q[1]);
if (q[4].Length != 1) throw new Exception("orientacja");
int orientation = ShortInt(q[4]);
if (orientation < 0 || orientation >= 36) throw new Exception("orientacja");
int[] links = ForwardLinks(q[5], _a.Count);
_a.Add(new Block { K = _Q[ShortInt(q[0])], P = p, Lo = p + ShortVec(q[2]), Hi = p + ShortVec(q[3]),
Near = links, Look = Dirs[orientation / 6], Head = Dirs[orientation % 6] });
listLinks.Add(new List<int>(links));
}
else
{
Vector3I p = Vec(q[1]);
_a.Add(new Block { K = _Q[int.Parse(q[0])], P = p,
Lo = compactList && q[2].Length == 0 ? p : Vec(q[2]), Hi = compactList && q[3].Length == 0 ? p : Vec(q[3]),
Near = Ints(q[5]), Look = Way(q[4], 0), Head = Way(q[4], 1) });
}
if (_a.Count > listCount) throw new Exception("za duzo blokow");
}
else if (f[0] == "O")
{
var q = f[1].Split(';'); var b = _a[int.Parse(q[0])];
if (b.Turn >= 0) throw new Exception("powtorzony plan");
b.Turn = _E++; b.PlanCell = Vec(q[1]); int d = Array.IndexOf(DirNames, q[2]);
if (d < 0) throw new Exception("kierunek planu"); b.PlanDir = Dirs[d];
}
else if (f[0] == "E") listEnd = int.Parse(f[1]);
else throw new Exception("nieznany wiersz");
}
if (listLine < listLines.Length) return;
if (listCount == 0 || listEnd != listCount || _a.Count != listCount) throw new Exception("lista ucieta: " + _a.Count + "/" + listCount);
if (_E != 0 && _E != listCount) throw new Exception("plan niepelny");
for (int n = 0; n < ListRowsPerRun && WorkBudget && listCheck < _a.Count; n++, listCheck++)
{
var b = _a[listCheck];
layerLo = Vector3I.Min(layerLo, b.Lo); layerHi = Vector3I.Max(layerHi, b.Hi);
if (Vector3I.Min(b.Lo, b.Hi) != b.Lo || Vector3I.Dot(b.Look, b.Head) != 0) throw new Exception("geometria");
for (int j = 0; j < b.Near.Length; j++)
{
int neighbour = b.Near[j];
if (neighbour < 0 || neighbour >= listCount || neighbour == listCheck) throw new Exception("sasiad");
if (deltaList)
{
if (neighbour <= listCheck) throw new Exception("kierunek polaczenia");
listLinks[neighbour].Add(listCheck);
}
}
}
if (listCheck < _a.Count) return;
if (deltaList)
{
for (int n = 0; n < ListRowsPerRun && WorkBudget && linkCheck < _a.Count; n++, linkCheck++)
{
var links = listLinks[linkCheck]; links.Sort(); _a[linkCheck].Near = links.ToArray();
}
if (linkCheck < _a.Count) return;
listLinks.Clear();
}
listLoading = false;
var a = (Storage ?? "").Split('|');
LayerInit();
if (a.Length >= 4 && a[0] == _q + _a.Count) { Marks(a[1], _k, 1); Marks(a[2], _l, 6); int.TryParse(a[3], out _B); LayerLoad(a); }
}
catch (Exception e) { listLoading = false; _R = "LISTA USZKODZONA: " + e.Message; }
}
int ShortInt(string text)
{
if (text.Length == 0) return 0;
bool negative = text[0] == '-'; int result = 0;
if (negative && text.Length == 1) throw new Exception("liczba");
for (int i = negative ? 1 : 0; i < text.Length; i++)
{
char c = text[i]; int digit = c >= '0' && c <= '9' ? c - '0' : c >= 'a' && c <= 'z' ? c - 'a' + 10 : -1;
if (digit < 0 || result > (int.MaxValue - digit) / 36) throw new Exception("liczba");
result = result * 36 + digit;
}
return negative ? -result : result;
}
Vector3I ShortVec(string text)
{
if (text.Length == 0) return Vector3I.Zero;
var parts = text.Split(','); if (parts.Length != 3) throw new Exception("wektor");
return new Vector3I(ShortInt(parts[0]), ShortInt(parts[1]), ShortInt(parts[2]));
}
int[] ForwardLinks(string text, int index)
{
if (text.Length == 0) return new int[0];
var parts = text.Split(','); var result = new int[parts.Length];
for (int i = 0; i < parts.Length; i++)
{
int delta = ShortInt(parts[i]); if (delta <= 0 || delta >= listCount - index) throw new Exception("polaczenie");
index += delta; result[i] = index;
}
return result;
}
Vector3I Way(string s, int i)
{
int d = compactList ? s[i] - '0' : Array.IndexOf(DirNames, s.Split(' ')[i]);
if (d < 0 || d >= Dirs.Length) throw new Exception("orientacja");
return Dirs[d];
}
Vector3I Vec(string s) { var a = Ints(s); return new Vector3I(a[0], a[1], a[2]); }
int[] Ints(string s)
{
if (s.Length == 0) return new int[0];
var f = s.Split(',');
var a = new int[f.Length];
for (int i = 0; i < a.Length; i++) a[i] = int.Parse(f[i]);
return a;
}
string FindProjector()
{
if ((Me.CubeGrid.GridSizeEnum == VRage.Game.MyCubeSize.Large) != _D) return "lista jest dla " + (_D ? "duzej" : "malej") + " siatki, a stacja jest inna";
IMyProjector p = null, any = null;
for (int i = 0; i < _F.Count; i++)
{
var q = _F[i];
if (q.Closed || !q.IsFunctional) continue;
any = q;
if (q.IsWorking && q.IsProjecting && q.TotalBlocks == _a.Count) { p = q; break; }
}
if (p == null)
{
_d = null;
return any == null ? "BRAK PROJEKTORA na tym gridzie (po dobudowaniu kliknij Recompile)" : !any.IsWorking ? "projektor wylaczony albo bez pradu" : !any.IsProjecting ? "projektor nic nie wyswietla, wczytaj " + _q
: "projektor ma " + any.TotalBlocks + " blokow, lista " + _a.Count + ": to nie ten sam blueprint";
}
if (p == _d && p.ProjectionOffset == _G && p.ProjectionRotation == _u && p.Position == _H) return PlaceStep();
_d = p; _c = p.CubeGrid; _G = p.ProjectionOffset; _u = p.ProjectionRotation; _H = p.Position;
LayerPlacement();
_b = -1; _g = _j = false; _m = 0; _p = -1;
Place();
return PlaceStep();
}
int placeAt = -1;
Vector3I placeLo, placeHi, placeX, placeY, placeZ, placeZero;
int totalThere, totalUnfinished, totalWrong;
void Place()
{
var q = Quaternion.CreateFromYawPitchRoll(_u.X * MathHelper.PiOver2, _u.Y * MathHelper.PiOver2, _u.Z * MathHelper.PiOver2);
Vector3I x = Turn(q, new Vector3I(1, 0, 0)), y = Turn(q, new Vector3I(0, 1, 0)), z = Turn(q, new Vector3I(0, 0, 1)), zero = _H - Axes(_G);
_t.Clear(); sortAt = -1; _f = _Z = -1; placeAt = 0; totalThere = totalUnfinished = totalWrong = 0;
placeLo = new Vector3I(int.MaxValue); placeHi = new Vector3I(int.MinValue);
placeX = x; placeY = y; placeZ = z; placeZero = zero;
}
string PlaceStep()
{
if (placeAt < 0) return "";
Vector3I x = placeX, y = placeY, z = placeZ, zero = placeZero, lo = placeLo, hi = placeHi;
for (int n = 0; n < BlocksPerRun && WorkBudget && placeAt < _a.Count; n++, placeAt++)
{
int i = placeAt; var b = _a[i];
b.Pos = zero + x * b.P.X + y * b.P.Y + z * b.P.Z;
Vector3I a = zero + x * b.Lo.X + y * b.Lo.Y + z * b.Lo.Z, c = zero + x * b.Hi.X + y * b.Hi.Y + z * b.Hi.Z;
b.Min = Vector3I.Min(a, c); b.Max = Vector3I.Max(a, c);
b.S = St.Missing; b.Start = false; b.Front = x * b.Look.X + y * b.Look.Y + z * b.Look.Z; b.Up = x * b.Head.X + y * b.Head.Y + z * b.Head.Z;
b.Cell = zero + x * b.PlanCell.X + y * b.PlanCell.Y + z * b.PlanCell.Z; b.Dir = x * b.PlanDir.X + y * b.PlanDir.Y + z * b.PlanDir.Z;
lo = Vector3I.Min(lo, b.Min); hi = Vector3I.Max(hi, b.Max);
Vector3I v;
for (v.X = b.Min.X; v.X <= b.Max.X; v.X++) for (v.Y = b.Min.Y; v.Y <= b.Max.Y; v.Y++) for (v.Z = b.Min.Z; v.Z <= b.Max.Z; v.Z++) _t[v] = i;
}
placeLo = lo; placeHi = hi;
if (placeAt < _a.Count) return "USTAWIAM PROJEKCJE " + placeAt + "/" + _a.Count;
placeAt = -1; Configure();
_S = lo; _T = hi;
Vector3I s = hi - lo;
_i = s.X >= s.Y && s.X >= s.Z ? 0 : s.Y >= s.Z ? 1 : 2;
_r = int.MinValue;
return "";
}
Vector3I Turn(Quaternion q, Vector3I v) { return Axes(Vector3I.Round(Vector3.Transform((Vector3)v, q))); }
Vector3I Axes(Vector3I v)
{
var o = _d.Orientation;
return -Base6Directions.GetIntVector(o.Left) * v.X + Base6Directions.GetIntVector(o.Up) * v.Y - Base6Directions.GetIntVector(o.Forward) * v.Z;
}
void Configure()
{
if (_d.GetProperty("KeepProjection") != null) Sandbox.ModAPI.Interfaces.TerminalPropertyExtensions.SetValueBool(_d, "KeepProjection", true);
var all = new List<IMyTerminalBlock>();
GridTerminalSystem.GetBlocksOfType(all, b => b.CubeGrid == _c && !_t.ContainsKey(b.Position));
for (int i = 0; i < all.Count; i++)
{
var a = all[i] as IMyRadioAntenna; var c = all[i] as IMyBeacon; var t = all[i] as IMyBatteryBlock;
if (a != null) { a.Enabled = true; a.EnableBroadcasting = true; a.Radius = AntennaRange; }
if (c != null) { c.Enabled = BeaconRange > 0; if (BeaconRange > 0) c.Radius = BeaconRange; }
if (t != null) { t.Enabled = true; t.ChargeMode = ChargeMode.Auto; }
}
}
void Scan()
{
for (int n = 0; n < BlocksPerRun && WorkBudget && _b < _a.Count; n++, _b++)
{
var b = _a[_b];
SetState(_b, Look(b));
if (!_g) b.Start = AtStation(b);
if (b.S == St.Missing) _y++;
else if (b.S == St.Wrong) { _y++; _W++; }
else { _s++; if (b.S == St.Unfinished) _V++; }
}
}
St Look(Block b)
{
if (!_c.CubeExists(b.Pos))
{
Vector3I v;
for (v.X = b.Min.X; v.X <= b.Max.X; v.X++) for (v.Y = b.Min.Y; v.Y <= b.Max.Y; v.Y++) for (v.Z = b.Min.Z; v.Z <= b.Max.Z; v.Z++) if (_c.CubeExists(v)) return St.Wrong;
return St.Missing;
}
var s = _c.GetCubeBlock(b.Pos);
if (s == null) return St.There;
var fat = s.FatBlock;
if (fat == null || fat.Min != b.Min || fat.Max != b.Max || s.BlockDefinition.TypeIdString != "MyObjectBuilder_" + b.K.Type || (s.BlockDefinition.SubtypeName ?? "") != b.K.Sub) return St.Wrong;
return s.IsFullIntegrity ? St.Done : St.Unfinished;
}
bool AtStation(Block b)
{
Vector3I v;
for (v.X = b.Min.X; v.X <= b.Max.X; v.X++) for (v.Y = b.Min.Y; v.Y <= b.Max.Y; v.Y++) for (v.Z = b.Min.Z; v.Z <= b.Max.Z; v.Z++)
for (int d = 0; d < 6; d++)
{
Vector3I c = v + Dirs[d];
if (!_t.ContainsKey(c) && _c.CubeExists(c) && _c.GetCubeBlock(c) == null) return true;
}
return false;
}
void Compare()
{
LayerDirection();
_g = true; _I = _s == 0;
if (_r == int.MinValue)
for (int i = 0; i < _a.Count; i++) if (_a[i].Start) { _r = _a[i].Min[_i]; break; }
int left = _d.RemainingBlocks;
if (left != _U) return;
if (left == _y) { _m = 0; _j = _s > 0; }
else if (++_m > 2) _j = false;
}
void Listen()
{
StockListen();
if (_c == null || placeAt >= 0) return;
for (int received = 0; received < 32 && _N.HasPendingMessage; received++)
{
var m = _N.AcceptMessage();
MyTuple<int, int, int> d;
if(m.Data is MyTuple<int,int,int,Vector3I,Vector3I>) {
var face=(MyTuple<int,int,int,Vector3I,Vector3I>)m.Data;
if(face.Item2!=3 || face.Item1!=_f || face.Item4!=_aa || face.Item5!=_P)continue;
d=new MyTuple<int,int,int>(face.Item1,face.Item2,face.Item3);
} else if(m.Data is MyTuple<int,int,int>) d=(MyTuple<int,int,int>)m.Data;
else continue;
_A = _e;
_Z = d.Item2 == 1 ? d.Item1 : -1;
if (d.Item2 == 1) _Y = _e;
if (d.Item3 == _B) continue;
_B = d.Item3;
if (d.Item2 == 9) { _k.Clear(); _l.Clear(); LayerReset(); }
if (d.Item1 >= 0 && d.Item1 < _a.Count)
{
if (d.Item2 == 1 && d.Item1 == _f && !layerVerified.Contains(d.Item1)) _k.Add(d.Item1);
else if (d.Item2 == 2) _k.Remove(d.Item1);
else if (d.Item2 == 3 && d.Item1 == _f) for (int n = 0; n < 6; n++) if (Dirs[n] == _P) _l.Add(d.Item1 * 6 + n);
}
LayerReport(d.Item1, d.Item2);
Save();
}
}
bool Busy { get { return _f >= 0 && _Z == _f && _e - _A < 10; } }
void Send()
{
if (!Busy)
{
_f = _g && (_j || _I) && AssignedWayClear() ? _p : -1;
_aa = _X; _P = _L;
}
if (_e - _O < 0.3) return;
if (_f >= 0)
{
SetState(_f, Look(_a[_f]));
if (!Busy && !LayerPending(_f)) { if (layerJob == _f) { layerJob = -1; Save(); } _p = _f = -1; }
}
StockForecastTick(); if(!stockForecastReady)return;
var sb = new StringBuilder("W1|");
int left = _a.Count - totalThere; bool rest = totalUnfinished > 0 || _k.Count > 0;
sb.Append(left).Append('|').Append(_a.Count).Append('|').Append(_g && _j && left == 0 && !rest ? 1 : 0).Append('|');
sb.Append(_m > 2 ? "lista nie pasuje do projektora" : !_g || !_j && !_I ? "stacja sprawdza bloki" : _f >= 0 ? "" : layerNoJob ? "brak dostepnego podejscia: " + _z : "planuje kolejne zlecenie").Append('|');
Vector3I lo = _c.Min, hi = _c.Max;
Put(sb, lo).Append(','); Put(sb, hi).Append('|');
Put(sb, Vector3I.Min(lo, _S)).Append(','); Put(sb, Vector3I.Max(hi, _T)).Append('|');
if (_f >= 0)
{
var b = _a[_f];
var slim = b.S == St.Unfinished ? _c.GetCubeBlock(b.Pos) : null;
sb.Append(_f).Append(';'); Put(sb, _aa).Append(';'); Put(sb, _P).Append(';').Append((int)b.S).Append(';');
sb.Append(slim != null ? (int)(slim.BuildLevelRatio * 1000) : 0).Append(';').Append(Name(b)).Append(';');
if (slim == null) Recipe(sb, b);
else
{
_C.Clear(); slim.GetMissingComponents(_C);
bool first = true;
for (int i = 0; i < b.K.Part.Length; i++)
{
int n; string c = _x[b.K.Part[i]];
if (!_C.TryGetValue(c, out n) || n <= 0) continue;
sb.Append(first ? "" : ",").Append(c).Append('*').Append(n); first = false; _C.Remove(c);
}
}
if (Deep(b) > 0) sb.Append(';').Append(Deep(b));
}
sb.Append('|');
sb.Append(stockForecast);
string t = sb.ToString();
if (t == _ab && _e - _O < 1) return;
_ab = t; _O = _e;
IGC.SendBroadcastMessage(Channel + ".job", new MyTuple<MatrixD, string>(_c.WorldMatrix, t));
}
static StringBuilder Put(StringBuilder sb, Vector3I v) { return sb.Append(v.X).Append(',').Append(v.Y).Append(',').Append(v.Z); }
void Recipe(StringBuilder sb, Block b)
{
for (int i = 0; i < b.K.Part.Length; i++) sb.Append(i == 0 ? "" : ",").Append(_x[b.K.Part[i]]).Append('*').Append(b.K.Count[i]);
}
bool Undone(int i) { var s = _a[i].S; return s == St.Unfinished || s == St.There && _k.Contains(i); }
int sortAt = -1, sortCopy;
bool sortDirty;
readonly SortedList<double, int> sortedWork = new SortedList<double, int>(), sortedMissing = new SortedList<double, int>();
readonly List<int> nextWork = new List<int>(), nextMaterials = new List<int>();
bool Sort()
{
if (sortAt < 0)
{
nextWork.Clear(); nextMaterials.Clear(); sortedWork.Clear(); sortedMissing.Clear();
LayerDirection(); layerIndex = int.MaxValue; layerSupport = layerNoJob = false; layerFallbackAt = 0; layerNote = "";
supportQueue.Clear(); Array.Clear(supportSeen, 0, supportSeen.Length);
_J = _w = _K = sortCopy = 0; _M = ""; sortAt = 0; sortDirty = false;
}
for (int n = 0; n < ListRowsPerRun && WorkBudget && sortAt < _a.Count; n++, sortAt++)
{
int i = sortAt; var b = _a[i];
if (LayerPending(i)) layerIndex = Math.Min(layerIndex, LayerOf(i));
if (b.S == St.Done && _k.Remove(i)) sortDirty = true;
if (Undone(i)) { sortedWork.Add(Rank(i), i); sortedMissing.Add(Rank(i), i); continue; }
if (b.S != St.Missing) continue;
double rank = Rank(i); sortedMissing.Add(rank, i);
if (b.Start || Hangs(b)) { sortedWork.Add(rank, i); _K++; }
}
if (sortAt < _a.Count) return false;
for (int n = 0; n < ListRowsPerRun && WorkBudget && sortCopy < Math.Max(sortedWork.Count, sortedMissing.Count); n++, sortCopy++)
{
if (sortCopy < sortedWork.Count && LayerOf(sortedWork.Values[sortCopy]) == layerIndex) nextWork.Add(sortedWork.Values[sortCopy]);
if (sortCopy < sortedMissing.Count)
{
int id = sortedMissing.Values[sortCopy]; nextMaterials.Add(id);
if (LayerOf(id) == layerIndex) SupportSeed(id);
}
}
if (sortCopy < Math.Max(sortedWork.Count, sortedMissing.Count)) return false;
_n.Clear(); _n.AddRange(nextWork); _o.Clear(); _o.AddRange(nextMaterials);
sortAt = -1; if (sortDirty) Save(); return true;
}
void SetState(int i, St state)
{
St old = _a[i].S;
bool marksChanged = false;
if (state == St.Missing || state == St.Wrong) marksChanged = layerVerified.Remove(i);
if (state == St.There)
{
if (!_k.Contains(i)) marksChanged |= layerVerified.Add(i);
}
if (state == St.Done) marksChanged |= _k.Remove(i);
if (marksChanged) layerSavePending = true;
if (old == state) return;
if (old != St.Missing && old != St.Wrong) totalThere--;
if (old == St.Unfinished) totalUnfinished--;
if (old == St.Wrong) totalWrong--;
_a[i].S = state;
if (state != St.Missing && state != St.Wrong) totalThere++;
if (state == St.Unfinished) totalUnfinished++;
if (state == St.Wrong) totalWrong++;
}
bool Way(int i, out Vector3I cell, out Vector3I dir) { return Way(i, 2, false, out cell, out dir) || Way(i, 1, false, out cell, out dir) || Way(i, 0, false, out cell, out dir) || Way(i, 2, true, out cell, out dir) || Way(i, 0, true, out cell, out dir); }
bool Way(int i, int calm, bool hole, out Vector3I cell, out Vector3I dir)
{
var b = _a[i];
if (Deep(b) > 0)
{
dir = Flat(b) ? b.Front : b.Up; cell = Flat(b) ? b.Pos : (b.Min + b.Max) / 2 + dir;
int n = Array.IndexOf(Dirs, dir);
return !_l.Contains(i * 6 + n) && Free(cell, n, hole);
}
if (b.Turn >= 0)
for (int n = 0; n < 6; n++) if (Dirs[n] == b.Dir && !Hollow(b, b.Dir) && !_l.Contains(i * 6 + n) && Free(b.Cell, n, hole) && (calm == 0 || Calm(b.Cell, n, calm))) { cell = b.Cell; dir = b.Dir; return true; }
int sign = (b.Min[_i] + b.Max[_i]) / 2.0 >= _r ? 0 : 1;
for (int n = 0; n < 6; n++)
{
int d = n == 0 ? _i * 2 + sign : n == 5 ? _i * 2 + 1 - sign : (_i * 2 + 1 + n) % 6;
dir = Dirs[d];
if (_l.Contains(i * 6 + d) || Hollow(b, dir)) continue;
Vector3I v;
for (v.X = b.Min.X; v.X <= b.Max.X; v.X++) for (v.Y = b.Min.Y; v.Y <= b.Max.Y; v.Y++) for (v.Z = b.Min.Z; v.Z <= b.Max.Z; v.Z++)
{
if (v[d / 2] != (d % 2 == 0 ? b.Max : b.Min)[d / 2]) continue;
if (Free(v, d, hole) && (calm == 0 || Calm(v, d, calm))) { cell = v; return true; }
}
}
cell = dir = Vector3I.Zero;
return false;
}
static bool Hollow(Block b, Vector3I d) { return b.K.Type == "Drill" && d == b.Front; }
static bool Flat(Block b) { return b.K.Type == "CameraBlock"; }
static int Deep(Block b)
{
if (Flat(b)) return 21;
if (b.Max - b.Min != new Vector3I(2)) return 0;
return b.K.Type == "LargeGatlingTurret" ? b.K.Sub == "" ? 31 : 23 : b.K.Type == "LargeMissileTurret" && b.K.Sub == "" ? 23 : 0;
}
bool Calm(Vector3I c, int d, int calm)
{
int k;
for (int n = 0; n < 6; n++)
if (n / 2 != d / 2 && _t.TryGetValue(c + Dirs[d] + Dirs[n], out k) && _a[k].S == St.Missing && (calm == 2 ? Hangs(_a[k]) : _a[k].Max[d / 2] > _a[k].Min[d / 2])) return false;
return true;
}
bool Hangs(Block b)
{
if(b.K.Type=="UpgradeModule")
{
bool machine=false;
foreach(int id in b.Near)
{
var n=_a[id];if(n.K.Sub!="LargeRefinery")continue;
machine=true;if(n.S!=St.Missing&&n.S!=St.Wrong)return true;
}
if(machine)return false;
foreach(int id in b.Near)
{
var n=_a[id];
if(n.K.Type!="Refinery"&&n.K.Type!="Assembler")continue;
machine=true;
if(n.S!=St.Missing&&n.S!=St.Wrong)return true;
}
if(machine)return false;
}
for (int j = 0; j < b.Near.Length; j++) { var s = _a[b.Near[j]].S; if (s != St.Missing && s != St.Wrong) return true; }
return false;
}
bool Free(Vector3I c, int d, bool hole)
{
Vector3I f = Dirs[d], r = Dirs[(d + 2) % 6], u = Dirs[(d + 4) % 6], lo = _c.Min - 1, hi = _c.Max + 1;
if (virtualBlock >= 0) { lo = Vector3I.Min(lo, _a[virtualBlock].Min - 1); hi = Vector3I.Max(hi, _a[virtualBlock].Max + 1); }
if (hole) { c += f; if (SiteCubeExists(c)) return false; }
int axis = d / 2;
for (c += f; d % 2 == 0 ? c[axis] <= hi[axis] : c[axis] >= lo[axis]; c += f)
{
if (!WorkBudget) { accessBudgetYield = true; return false; }
for (int i = -Clear; i <= Clear; i++)
for (int j = -Clear; j <= Clear; j++) if (SiteCubeExists(c + r * i + u * j)) return false;
}
return true;
}
string Name(Block b) { return b.K.Sub.Length > 0 ? b.K.Sub : b.K.Type; }
void Show()
{
var sb = new StringBuilder(UseEmbeddedBlueprint ? "STACJA 1.3.3 / LISTA WBUDOWANA" : "STACJA 1.3.3 / CUSTOM DATA");
if (_q.Length > 0) sb.Append(": ").Append(_q);
sb.Append('\n');
if (_h.Length > 0) sb.Append(_h);
else if (!_g) sb.Append("sprawdzam bloki...");
else
{
int there = totalThere, un = totalUnfinished, wrong = totalWrong;
sb.Append(_m > 2 ? "LISTA NIE PASUJE, nie buduj" : there == 0 ? "lista wczytana, postaw pierwszy blok" : !_j ? "sprawdzam liste..." : there == _a.Count ? (un > 0 || _k.Count > 0 ? "WSZYSTKO STOI, sa niedospawane" : "GOTOWE") : "LISTA OK");
sb.Append("\nStoi ").Append(there).Append(" z ").Append(_a.Count).Append(", projektor: brakuje ").Append(_d.RemainingBlocks);
if (layerIndex != int.MaxValue) sb.Append("\nWARSTWA ").Append(layerIndex + 1).Append('/').Append(layerHi[layerAxis] - layerLo[layerAxis] + 1).Append(" / os ").Append("XYZ"[layerAxis]).Append(layerSign > 0 ? " +" : " -");
if (layerNote.Length > 0) sb.Append('\n').Append(layerNote);
if (un > 0) sb.Append("\nNiedospawane: ").Append(un);
if (wrong > 0) sb.Append("\nINNY BLOK W TYM MIEJSCU: ").Append(wrong);
if (_p >= 0 && _m < 3)
{
var b = _a[_p];
sb.Append("\nNastepny: ").Append(Name(b)).Append(", dojscie od ").Append(Side(_L));
for (int i = 0; i < b.K.Part.Length; i++) sb.Append(i == 0 ? "\n  " : ", ").Append(_x[b.K.Part[i]]).Append(' ').Append(b.K.Count[i]);
}
sb.Append("\nDron: ").Append(_e - _A > 10 ? "nie melduje pracy" : Busy ? "spawa " + Name(_a[_f]) : "leci");
if (_v > 0) sb.Append("\nBEZ DOJSCIA DLA DRONA: ").Append(_v).Append(" (").Append(_z).Append(')');
if (there < _a.Count) sb.Append("\nDo postawienia teraz: ").Append(_K).Append(" (projektor: ").Append(_d.BuildableBlocksCount).Append(')');
}
string t = sb.ToString();
_ae = t;
Screen(t);
}
string Side(Vector3I d)
{
var o = _d.Orientation;
return d == Base6Directions.GetIntVector(o.Forward) ? "przodu projektora" : d == -Base6Directions.GetIntVector(o.Forward) ? "tylu projektora" : d == Base6Directions.GetIntVector(o.Up) ? "gory projektora"
: d == -Base6Directions.GetIntVector(o.Up) ? "dolu projektora" : d == Base6Directions.GetIntVector(o.Left) ? "lewej projektora" : "prawej projektora";
}
string _af = "";
void Screen(string t)
{
if (t == _af || Me.SurfaceCount == 0) return;
_af = t;
var s = Me.GetSurface(0);
s.ContentType = ContentType.TEXT_AND_IMAGE;
s.Font = "Debug"; s.Alignment = TextAlignment.LEFT; s.TextPadding = 2;
var sb = new StringBuilder(); int len = 0;
var words = t.Replace("\n", " \n ").Split(' ');
for (int i = 0; i < words.Length; i++)
{
if (words[i] == "\n") { sb.Append('\n'); len = 0; continue; }
if (len > 0 && len + words[i].Length > 34) { sb.Append("\n  "); len = 2; }
sb.Append(words[i]).Append(' '); len += words[i].Length + 1;
}
Vector2 m = s.MeasureStringInPixels(sb, "Debug", 1), v = s.SurfaceSize * 0.94f;
s.FontSize = Math.Max(0.3f, Math.Min(2, Math.Min(v.X / Math.Max(1, m.X), v.Y / Math.Max(1, m.Y))));
s.WriteText(sb);
}
int layerAxis, layerSign, layerIndex = int.MaxValue, layerJob = -1;
Vector3I layerLo = new Vector3I(int.MaxValue), layerHi = new Vector3I(int.MinValue);
bool layerSupport;
int layerFallbackAt;
bool layerNoJob;
string layerNote = "";
readonly Queue<int> supportQueue = new Queue<int>();
bool[] supportSeen;
readonly HashSet<int> layerVerified = new HashSet<int>();
int accessCandidate = -1, accessAt, virtualBlock = -1;
Vector3I accessCell, accessDir;
bool accessSupport;
bool accessBudgetYield;
bool layerSavePending;
string layerLayout = "";
readonly HashSet<int> accessChain = new HashSet<int>();
void LayerRecipe(StringBuilder sb, Block b)
{
if (b.S != St.Unfinished) { Recipe(sb, b); return; }
var slim = _c.GetCubeBlock(b.Pos);
if (slim == null) { Recipe(sb, b); return; }
_C.Clear(); slim.GetMissingComponents(_C);
bool first = true;
foreach (var part in _C)
if (part.Value > 0) { sb.Append(first ? "" : ",").Append(part.Key).Append('*').Append(part.Value); first = false; }
}
void LayerInit()
{
Vector3I size = layerHi - layerLo;
layerAxis = BuildLayerAxis >= 0 && BuildLayerAxis <= 2 ? BuildLayerAxis : size.X >= size.Y && size.X >= size.Z ? 0 : size.Y >= size.Z ? 1 : 2;
if (BuildLayerDirection != 0) layerSign = BuildLayerDirection > 0 ? 1 : -1;
supportSeen = new bool[_a.Count];
}
void LayerDirection()
{
if (layerSign != 0) return;
int anchor = _a[0].P[layerAxis];
for (int i = 0; i < _a.Count; i++)
if (_a[i].Start || _a[i].S != St.Missing && _a[i].S != St.Wrong) { anchor = _a[i].P[layerAxis]; break; }
layerSign = anchor - layerLo[layerAxis] <= layerHi[layerAxis] - anchor ? 1 : -1;
Save();
}
int LayerOf(int id)
{
return layerSign >= 0 ? _a[id].Lo[layerAxis] - layerLo[layerAxis] : layerHi[layerAxis] - _a[id].Hi[layerAxis];
}
bool LayerPending(int id)
{
return id >= 0 && id < _a.Count && (_a[id].S == St.Missing || _a[id].S == St.Wrong || Undone(id));
}
void LayerReset()
{
layerJob = -1; layerSign = BuildLayerDirection == 0 ? 0 : BuildLayerDirection > 0 ? 1 : -1;
layerVerified.Clear();
accessCandidate = virtualBlock = -1; accessChain.Clear();
layerNote = ""; layerSupport = layerNoJob = false; layerFallbackAt = 0; sortAt = -1; _b = -1; _p = _f = _Z = -1;
}
void LayerReport(int id, int what)
{
if (id >= 0 && id < _a.Count && (id == layerJob || id == _f) && what == 2)
{
SetState(id, Look(_a[id]));
if (_a[id].S == St.There || _a[id].S == St.Done) { layerVerified.Add(id); _k.Remove(id); }
}
if (id == layerJob && (what == 2 || what == 3))
{
if (what == 3)
{
_p = _f = _Z = -1; accessCandidate = -1; _b = _a.Count + 2;
layerNote = "SZUKAM INNEJ STRONY BLOKU";
return;
}
layerJob = -1; _p = -1; layerSupport = false;
accessCandidate = -1;
sortAt = -1; _b = -1;
}
}
bool AssignedWayClear()
{
if (_p < 0) return true;
int d = Array.IndexOf(Dirs, _L);
accessBudgetYield = false;
bool clear = d >= 0 && !_l.Contains(_p * 6 + d) && Free(_X, d, false);
if (accessBudgetYield) return false;
if (clear) return true;
_p = _f = -1; accessCandidate = -1; _b = _a.Count + 2;
layerNote = "DOJSCIE ZASLONIETE / SZUKAM INNEJ STRONY";
return false;
}
string LayerStorage()
{
return "|L2," + layerAxis + "," + layerSign + "," + layerJob + "|" + string.Join(",", layerVerified) + "|" + layerLayout + "|C0";
}
void LayerLoad(string[] fields)
{
if(fields.Length<8||fields[7]!="C0")_l.Clear();
bool current = fields.Length >= 5 && fields[4].StartsWith("L2,");
if (!current) { _k.Clear(); layerJob = -1; }
if (fields.Length < 5) return;
var f = fields[4].Split(','); int axis, sign, job;
if (f.Length != 4 || (f[0] != "L1" && f[0] != "L2") || !int.TryParse(f[1], out axis) || axis != layerAxis ||
!int.TryParse(f[2], out sign) || (sign != 1 && sign != -1) || !int.TryParse(f[3], out job)) return;
if (BuildLayerDirection != 0 && Math.Sign(BuildLayerDirection) != sign) return;
layerSign = sign;
if (current && job >= 0 && job < _a.Count) layerJob = job;
if (fields.Length >= 6) Marks(fields[5], layerVerified, 1);
if (fields.Length >= 7) layerLayout = fields[6];
}
void LayerPlacement()
{
string key = _d.EntityId + ":" + _G + ":" + _u + ":" + _H;
if (layerLayout.Length > 0 && layerLayout != key)
{
layerVerified.Clear(); _k.Clear(); _l.Clear(); layerJob = -1; accessCandidate = -1;
}
layerLayout = key; layerSavePending = true;
}
void LayerAssign(int id, Vector3I cell, Vector3I dir, bool support)
{
bool changed = layerJob != id;
layerJob = _p = id; _X = cell; _L = dir; _v = 0; _z = ""; _b = -1;
layerSupport = support; layerNoJob = false; layerNote = LayerJobNote();
if (changed) Save();
}
string LayerJobNote()
{
if (layerJob >= 0 && LayerOf(layerJob) > layerIndex)
return "PRACA W WARSTWIE " + (LayerOf(layerJob) + 1) + " / WCZESNIEJSZE NADAL W KOLEJCE";
return layerSupport ? "PODPORA / DOJSCIE DO WNETRZA" : "";
}
string LayerBlockDetail(int id)
{
var b = _a[id];
int failed = 0; for (int d = 0; d < 6; d++) if (_l.Contains(id * 6 + d)) failed++;
return "#" + id + " " + Name(b) + " " + b.S + " @ " + b.Pos + (failed > 0 ? " / odrzucone strony " + failed + "/6" : " / korytarz zajety");
}
void LayerChoose(int id, Vector3I cell, Vector3I dir, bool support)
{
accessChain.Clear(); AccessBegin(id, cell, dir, support);
}
void AccessBegin(int id, Vector3I cell, Vector3I dir, bool support)
{
accessCandidate = id; accessAt = 0; accessCell = cell; accessDir = dir; accessSupport = support;
accessChain.Add(id); layerNote = "SPRAWDZAM DOJSCIE DO WNETRZA";
}
bool SiteCubeExists(Vector3I cell)
{
return virtualBlock >= 0 && cell.IsInsideInclusiveEnd(_a[virtualBlock].Min, _a[virtualBlock].Max) || _c.CubeExists(cell);
}
bool AccessShadow(Block obstacle, Block target)
{
for (int axis = 0; axis < 3; axis++)
{
int u = (axis + 1) % 3, v = (axis + 2) % 3;
if (obstacle.Min[u] <= target.Max[u] + Clear && obstacle.Max[u] >= target.Min[u] - Clear &&
obstacle.Min[v] <= target.Max[v] + Clear && obstacle.Max[v] >= target.Min[v] - Clear) return true;
}
return false;
}
void AccessStep()
{
int id = accessCandidate; var b = _a[id];
SetState(id, Look(b));
if (!LayerPending(id) || b.S == St.Wrong) { accessCandidate = -1; _b = -1; return; }
if (b.S == St.Missing)
{
for (int rows = 0, rays = 0; rows < ListRowsPerRun && rays < 4 && WorkBudget && accessAt < _a.Count; rows++, accessAt++)
{
int other = accessAt; var t = _a[other]; Vector3I cell, dir, testCell, testDir;
if (other == id || !LayerPending(other) || t.S == St.Wrong || !AccessShadow(b, t)) continue;
rays++; accessBudgetYield = false;
bool before = Way(other, out cell, out dir);
if (accessBudgetYield) return;
if (!before) continue;
bool after;
virtualBlock = id;
try { after = Free(cell, Array.IndexOf(Dirs, dir), false); }
finally { virtualBlock = -1; }
if (accessBudgetYield) return;
if (after) continue;
if (!accessChain.Contains(other) && (t.S != St.Missing || t.Start || Hangs(t)))
{ AccessBegin(other, cell, dir, true); layerNote = "NAJPIERW WNETRZE / POTEM OBUDOWA"; return; }
virtualBlock = id;
try { after = Way(other, out testCell, out testDir); }
finally { virtualBlock = -1; }
if (accessBudgetYield) return;
if (after) continue;
accessCandidate = -1; _w++; _M = "kolizja kolejnosci: " + Name(b) + " / " + Name(t);
layerNote = "NIE ZAMYKAM DOJSCIA DO WNETRZA";
return;
}
if (accessAt < _a.Count) return;
}
SetState(id, Look(b)); accessCandidate = -1;
if (LayerPending(id) && b.S != St.Wrong)
{
Vector3I cell, dir; accessBudgetYield = false;
if (Way(id, out cell, out dir)) LayerAssign(id, cell, dir, accessSupport);
else if (accessBudgetYield) accessCandidate = id;
else { _b = _a.Count + 2; layerNote = "DOJSCIE ZMIENIONE / SZUKAM DALEJ"; }
}
else _b = -1;
}
void SupportSeed(int id)
{
if (supportSeen[id]) return;
supportSeen[id] = true; supportQueue.Enqueue(id);
}
bool LayerSupportStep()
{
for (int n = 0; n < ListRowsPerRun && WorkBudget && supportQueue.Count > 0; n++)
{
int id = supportQueue.Peek(); var b = _a[id];
if (b.S != St.Missing) { supportQueue.Dequeue(); continue; }
Vector3I cell, dir;
if (b.Start || Hangs(b))
{
accessBudgetYield = false;
bool found = Way(id, out cell, out dir);
if (accessBudgetYield) return true;
if (found) { supportQueue.Dequeue(); LayerChoose(id, cell, dir, true); return true; }
}
supportQueue.Dequeue();
for (int j = 0; j < b.Near.Length; j++)
if (_a[b.Near[j]].S == St.Missing) SupportSeed(b.Near[j]);
}
if (supportQueue.Count > 0) { layerNote = "SZUKAM PODPORY DO WARSTWY"; return true; }
return false;
}
bool LayerFallbackStep()
{
for (int n = 0; n < ListRowsPerRun && WorkBudget && layerFallbackAt < _o.Count; n++)
{
int id = _o[layerFallbackAt]; var b = _a[id];
if (LayerOf(id) <= layerIndex || !LayerPending(id) || b.S == St.Wrong)
{ layerFallbackAt++; continue; }
SetState(id, Look(b));
if (!LayerPending(id) || b.S == St.Wrong || b.S == St.Missing && !b.Start && !Hangs(b))
{ layerFallbackAt++; continue; }
Vector3I cell, dir; accessBudgetYield = false;
bool found = Way(id, out cell, out dir);
if (accessBudgetYield) return true;
layerFallbackAt++;
if (found) { LayerChoose(id, cell, dir, false); return true; }
return true;
}
if (layerFallbackAt < _o.Count) { layerNote = "SZUKAM NASTEPNEGO DOSTEPNEGO BLOKU"; return true; }
return false;
}
double Rank(int i)
{
return (double)LayerOf(i) * (_a.Count + 1) + i;
}
void Pick()
{
if (!WorkBudget) return;
if (accessCandidate >= 0) { AccessStep(); return; }
Vector3I cell, dir;
if (layerJob >= 0)
{
SetState(layerJob, Look(_a[layerJob]));
if (LayerPending(layerJob) && _a[layerJob].S != St.Wrong &&
(_a[layerJob].S != St.Missing || _a[layerJob].Start || Hangs(_a[layerJob])))
{
if (_p == layerJob) { _v = 0; _b = -1; layerNote = LayerJobNote(); return; }
accessBudgetYield = false;
bool found = Way(layerJob, out cell, out dir);
if (accessBudgetYield) return;
if (found) { LayerChoose(layerJob, cell, dir, LayerOf(layerJob) != layerIndex); return; }
}
layerJob = _p = -1; Save();
}
if (_J < _n.Count)
{
int i = _n[_J];
SetState(i, Look(_a[i]));
if (!LayerPending(i) || LayerOf(i) != layerIndex || _a[i].S == St.Wrong) { _J++; return; }
accessBudgetYield = false;
bool found = Way(i, out cell, out dir);
if (accessBudgetYield) return;
_J++;
if (found) { LayerChoose(i, cell, dir, false); return; }
_w++; if (_w < 4) _M += (_w > 1 ? "; " : "") + LayerBlockDetail(i);
return;
}
if (_n.Count == 0 && layerIndex != int.MaxValue && LayerSupportStep()) return;
if (layerIndex != int.MaxValue && LayerFallbackStep()) return;
_p = -1; _v = _w; _z = _M; _b = -1;
layerNoJob = true;
layerNote = layerIndex == int.MaxValue ? "" : "BRAK DOSTEPNEGO ZADANIA / BRAKUJACE BLOKI NADAL W KOLEJCE";
}
const string EmbeddedBlueprint = @"WDL3|MAS_MobileBase v_1_0|Large|2319
C|InteriorPlate,Construction,SmallTube,Motor,SteelPlate,LargeTube,MetalGrid,Display,Computer,Thrust,Superconductor,PowerCell,Reactor,Girder,BulletproofGlass,GravityGenerator,Detector,Medical,RadioCommunication
T|Conveyor/LargeBlockConveyor|0*10,1*20,2*20,3*6,1*10,0*10|3
T|CubeBlock/LargeBlockArmorSlope|4*10,4*3|0
T|Thrust/LargeBlockSmallAtmosphericThrust|4*15,1*30,5*8,6*10,3*110,1*20,4*20|4
T|CubeBlock/LargeBlockArmorBlock|4*20,4*5|0
T|CargoContainer/LargeBlockLargeContainer|0*300,1*60,6*24,2*60,3*20,7*1,8*8,1*20,0*60|6
T|Thrust/LargeBlockLargeThrustSciFi|4*100,1*70,5*40,9*960,1*30,4*50|3
T|Thrust/LargeBlockLargeHydrogenThrust|4*100,1*150,6*250,5*40,1*30,4*50|3
T|Gyro/LargeBlockGyro|4*500,1*40,5*4,6*50,3*4,8*5,4*100|5
T|OxygenTank/LargeHydrogenTank|4*160,5*80,2*60,8*8,1*40,4*120|3
T|Refinery/LargeRefinery|4*1100,1*40,5*20,3*16,6*20,8*20,4*100|5
T|UpgradeModule/LargeEffectivenessModule|4*80,1*50,2*15,10*20,3*4,4*20|4
T|UpgradeModule/LargeProductivityModule|4*80,1*40,2*20,8*60,3*4,4*20|4
T|Refinery/Blast Furnace|4*100,1*20,3*10,8*10,4*20|3
T|OxygenGenerator/|4*110,1*5,5*2,3*4,8*5,4*10|4
T|Assembler/LargeAssembler|4*120,1*80,3*20,7*10,6*10,8*160,4*20|5
T|BatteryBlock/LargeBlockBatteryBlock|4*20,1*10,11*80,8*25,1*20,4*60|2
T|Thrust/LargeBlockSmallHydrogenThrust|4*15,1*40,6*40,5*8,1*20,4*10|3
T|CubeBlock/LargeBlockArmorCornerInv|4*16,4*5|0
T|CubeBlock/LargeBlockArmorCorner|4*3,4*1|0
T|Thrust/LargeBlockSmallThrustSciFi|4*15,1*40,5*8,9*80,1*20,4*10|3
T|LargeGatlingTurret/|4*10,1*30,6*15,2*6,3*8,8*10,1*10,4*30|5
T|Reactor/LargeBlockLargeGenerator|4*800,1*70,6*40,5*40,10*100,12*2000,3*20,8*75,4*200|7
T|ConveyorConnector/ConveyorTubeCurved|0*10,1*20,2*12,3*6,0*4|3
T|CubeBlock/ArmorSide|4*115,4*15|0
T|CargoContainer/LargeBlockSmallContainer|0*30,1*35,6*4,2*20,3*4,7*1,8*2,1*5,0*10|6
T|Thrust/LargeBlockLargeAtmosphericThrustSciFi|4*100,1*40,5*50,6*40,3*1100,1*20,4*130|4
T|OxygenTank/|4*60,5*40,2*60,8*8,1*40,4*20|3
T|MyProgrammableBlock/LargeProgrammableBlock|4*11,1*4,5*2,3*1,7*1,8*2,4*10|5
T|CubeBlock/Window1x2Flat|13*15,14*40,14*10|1
T|ShipConnector/Connector|4*130,1*40,2*12,3*8,8*20,4*20|4
T|GravityGenerator/|4*54,15*6,1*60,4*56,5*4,3*6,8*40,4*40|6
T|CubeBlock/GratedHalfStairs|1*10,2*6,0*8,1*10|2
T|JumpDrive/LargeJumpDrive|4*40,6*50,15*20,16*20,11*120,10*1000,8*300,1*40,4*20|6
T|Cockpit/OpenCockpitLarge|0*10,1*20,3*2,8*100,7*6,1*10,0*20|4
T|Door/|0*4,1*15,2*4,3*2,7*1,8*2,0*6,1*25,4*8|5
T|CubeBlock/Window1x2FlatInv|13*15,14*35,14*15|1
T|CubeBlock/Window1x1FlatInv|13*10,14*15,14*10|1
T|MedicalRoom/LargeMedicalRoom|0*220,1*80,6*60,2*20,5*5,7*10,8*10,17*15,0*20|7
T|TextPanel/TransparentLCDLarge|1*8,8*6,7*10,14*10|2
T|Projector/LargeProjector|4*11,1*4,5*2,3*1,8*2,4*10|4
T|CubeBlock/Window1x1Flat|13*10,14*15,14*10|1
T|LandingGear/LargeBlockLandingGear|4*100,1*20,3*6,4*50|2
T|ReflectorLight/LargeBlockFrontLight|4*8,5*2,0*20,1*15,14*4|3
T|RadioAntenna/LargeBlockRadioAntenna|4*60,5*40,2*60,1*30,8*8,18*40,4*20|5
T|CubeBlock/WindowWall|4*8,1*5,14*10,1*5|2
T|CubeBlock/WindowWallLeft|4*10,1*5,14*8,1*5|2
T|CubeBlock/WindowWallRight|4*10,1*5,14*8,1*5|2
B|0;;;;w;1,o,67,33,gl,vm
B|0;,,1;;;w;6w,2u,8e,16a
B|1;a,1,2;;;i;1,i1,4o
B|1;,,-1;;;i;hs,4y
B|2;-1,-1,;-1,,;1,,;5;ie,2,49,10e
B|0;-9,,3;;;w;1,4,a9,7b,14h
B|0;1,,;;;w;1,6t,2q,1d3
B|0;1,,;;;w;1,6s,2u,1de
B|0;1,,;;;w;1,7p,2g,9,1d0
B|0;1,,;;;w;m,9k,8,1cz,g
B|0;-4,-1,;;;w;1,95,a,b1,b
B|0;,-1,;;;w;1,6u,2i,d,al
B|0;,-1,;;;w;1,92,e,al,3
B|0;,-1,;;;w;1,ae,7f,wp
B|0;1,,;;;w;1,7w,1i,15g
B|0;1,,;;;w;s,7j,z,15u
B|3;-2,1,2;;;w;8z,bb,pt,k,6,v
B|3;-1,3,-x;;;w;3v,d6,1,a2,21
B|2;a,-4,s;-1,,;1,,;2;1,is,4x,6u
B|2;,,1;-1,,;1,,;2;1,np,6r
B|2;,,1;-1,,;1,,;2;j4,4m,6r
B|0;-9,,-3;;;w;1,4l,51,83,wp
B|0;,,-1;;;w;1,9f,h6,nt
B|0;,,-1;;;w;1,m,ed,bm,nt
B|0;,,-1;;;w;2d,cn,bm,nt
B|0;,4,1;;;w;1,3t,5d,gp,vk
B|0;,,-1;;;w;2z,6g,gh,h9,gz
B|3;2,-4,-3;;;w;e,3,4,4f,5,19u
B|0;6,,a;;;w;7,5,9g,94,t6
B|4;-2,2,-6;-1,-1,-1;1,1,1;b;k,31,25,9u,17u
B|0;1,2,6;;;w;2,1,65,2j,1fg
B|0;-2,,;;;w;1,73,2h,7,1f8
B|0;1,,;;;w;66,2i,1fw
B|0;2,,;;;w;1,9d,83,165
B|0;,-1,;;;w;2,8c,9,92,1s
B|0;,-2,;;;w;1,8e,5,a7,1h
B|0;,1,;;;w;8d,9,6m,3d
B|2;-9,-2,-3;-1,,;1,,;8;1,h9,57,7m
B|2;,,1;-1,,;1,,;8;1,mg,7m
B|2;,,1;-1,,;1,,;8;h4,5d,7j
B|0;8,,1;;;w;2,7m,r,146
B|3;-4,,-a;;;w;3f,j,s,1a5
B|0;3,,a;;;w;1,77,14,14h
B|5;-2,1,1;-1,-1,-1;1,,2;r;5y,5,4,13,3,3,v,7,y,11u,1,1,1q,a,1a
B|3;-3,-1,-b;;;w;3,1s,2u,19j
B|4;1,2,4;-1,-1,-1;1,1,1;5;1,38,22,92,q9
B|6;,-2,;-1,-2,-1;1,,1;n;3y,5,9
B|3;-1,,-3;;;w;1,1q,2l,19s
B|3;1,,;;;w;3r,j,5,19y
B|6;4,,3;-1,-2,-1;1,,1;n;3,3x,3,3
B|0;2,,2;;;w;1,42,ai,3c,u5
B|0;,,-1;;;w;1,ek,ae,n3
B|0;,,-1;;;w;w,dp,ae,n3
B|2;-9,4,3;-1,,;1,,;b;go,2k,1e,13c
B|1;-1,1,;;;j;1,gw,3o
B|1;,,1;;;j;gy,3l
B|0;a,-1,-2;;;w;1,59,9t,1v,13p
B|0;,,-1;;;w;1,57,91,u,17q
B|0;,,-1;;;w;1,2q,cc,8,17g
B|0;,,-1;;;w;1,e7,v,q5,fr
B|0;,,-1;;;w;1,f2,5,qy,gh
B|0;,,-1;;;w;1,f2,8x,6t,rs
B|0;,,-1;;;w;1,f2,8v,i4,gh
B|0;,,-1;;;w;1,f2,82,iv,gh
B|0;,,-1;;;w;1,dm,9l,7l,pw
B|0;,,-1;;;w;1,6z,2,5h,38
B|0;,,-1;;;w;ui,4,2l,52,k3
B|7;-1,,-9;;;2;zb
B|0;-7,,3;;;n;1,1,wv,21,4s
B|0;,,-1;;;4;26,ws,47
B|0;,,2;;;j;1,wv,14,v,50
B|0;,,1;;;j;ww,v,12,35,1x
B|0;,,2;;;j;wp,1s,3g,1,2u,f4
B|3;-1,,1;;;w;l4,9f,25,1b,3y
B|0;9,,-7;;;w;1,1v,uz,1q,4c
B|0;,,-1;;;w;1,wi,22,4c
B|0;,,-1;;;w;1,w8,8,6g
B|0;,,-1;;;w;1,s9,9b,11
B|0;,,-1;;;w;1,8p,u,6,5p
B|0;,,-1;;;w;1,ad,4q,b2,fq
B|0;,,-1;;;w;1,ad,4q,b0,g0
B|0;,,-1;;;w;1,ad,4q,ay,ga
B|0;,,-1;;;w;1,ah,4m,aw,gr
B|0;,,-1;;;w;al,1z,2k,au,gu
B|0;,-4,o;;;w;1,dp,ae,n3
B|0;,,-1;;;w;1,36,aj,ae,n3
B|0;,,-1;;;w;1,2k,b5,ae,n3
B|0;,,-1;;;w;1,27,bi,ae,n3
B|0;,,-1;;;w;1,27,bi,8s,op
B|0;,,-1;;;w;1,3y,9d,99,om
B|0;,,-1;;;w;1,3y,2m,4z,yz
B|1;,,-1;;;r;3z,p4,o
B|3;-1,1,-4;;;w;4,k,2,ux,50
B|3;-4,,;;;w;1,8d,2a,l1,4h
B|3;-1,,;;;w;1,8b,na,4l
B|3;-1,,;;;w;m,7o,n9,52
B|3;5,,;;;w;1,m,uy,4l
B|3;-1,,;;;w;n,9x,l2,4h
B|0;3,-1,-3;;;w;1,sz,1z,im,2,1l
B|0;,,-1;;;w;1,sx,1y,ir,1l
B|0;,,-1;;;w;1,sv,1l,j6,1l
B|0;,,-1;;;w;1,st,1j,ja,1l
B|0;,,-1;;;w;1,rs,nf
B|0;,,-1;;;w;1,8c,m,ih,ns
B|0;,,-1;;;w;1,e1,c3,p3
B|0;,,-1;;;w;1,8b,5q,c1,p5
B|0;,,-1;;;w;1,e1,bz,ni,1p
B|0;,,-1;;;w;1,e1,bx,nk,1p
B|0;,,-1;;;w;ao,3e,bv,nm,1p
B|0;-8,,n;;;w;1,2l,a2,bm,nt
B|0;,,-1;;;w;1,cn,bm,nt
B|0;,,-1;;;w;1,cn,bm,nt
B|0;,,-1;;;w;1,2s,9v,97,q8
B|0;,,-1;;;w;1,2s,a9,8w,q5
B|0;,,-1;;;w;1,2s,38,1o,121
B|1;,,-1;;;r;2t,px,g
B|3;8,1,-4;;;w;fl,cp,2n,4t
B|3;-8,,;;;w;4,sg,2b,4t
B|1;7,-1,;;;g;1,fi,xc
B|1;-1,,;;;g;1,1cv
B|1;-1,,;;;g;7p,158
B|1;-5,,;;;g;7k,dr,rg
B|0;,,-3;;;w;1,s0,29,jg,2,2d
B|0;,,-1;;;w;1,ry,28,jl,2d
B|0;,,-1;;;w;1,r3,2o,k0,2d
B|0;,,-1;;;w;1,r3,2m,k2,2d
B|0;,,-1;;;w;1,r3,p1
B|0;,,-1;;;w;1,7u,d,ij,pe
B|0;,,-1;;;w;1,78,he,ri
B|0;,,-1;;;w;1,5n,24,gt,rk
B|0;,,-1;;;w;1,5l,ix,p5,2h
B|0;,,-1;;;w;1,ba,d6,p7,2h
B|0;,,-1;;;w;a8,d,du,p9,2h
B|0;,4,n;;;w;1,6g,gh,g7,f9
B|0;,,-1;;;w;1,6g,gh,h5,e9
B|0;,,-1;;;w;1,6c,gl,5x,pf
B|0;,,-1;;;w;1,6a,eu,7k,pj
B|0;,,-1;;;w;1,d1,86,ip,gz
B|0;,,-1;;;w;1,56,4q,c,3k
B|0;,,-1;;;w;sk,5,2n,4r,i0
B|7;1,,-9;;;8;xj
B|0;7,,3;;;n;1,1,ux,1p,63
B|0;,,-1;;;a;v0,1o,4c
B|0;,,2;;;i;1,uz,u,r,65
B|0;,,1;;;i;v0,m,x,3j,2o
B|0;,,2;;;i;un,22,3c,1,2q,hb
B|3;1,,1;;;w;id,a1,28,1l,3u
B|0;-9,,-7;;;w;1,uo,24,47
B|0;,,-1;;;w;1,ui,2a,47
B|0;,,-1;;;w;1,u6,8,6l
B|0;,,-1;;;w;1,q7,9i,u
B|0;,,-1;;;w;1,4m,2q,9,5t
B|0;,,-1;;;w;1,4v,3l,eu,gq
B|0;,,-1;;;w;1,50,3g,es,gz
B|0;,,-1;;;w;1,8g,12,d,ul
B|0;,,-1;;;w;1,97,b,3o,rc
B|0;,,-1;;;w;98,d,3,v9
B|0;7,,p;;;w;1,2f,102,i0
B|0;-1,,;;;w;1,2e,10w,hl
B|0;-1,,;;;w;1,3n,zg,i6
B|0;-1,,;;;w;1,3l,zb,gj
B|0;-1,,;;;w;1,3b,ze,ga
B|0;-1,,;;;w;1,2d,105,g1
B|0;-1,,;;;w;2d,10z,es
B|3;3,-4,-4;;;w;1,a,7,s,18z
B|3;1,,;;;w;1,4,b,19f
B|3;1,,;;;w;1,2,b,q,18g
B|3;1,,;;;w;1,b,18x
B|3;,,-1;;;w;1,1r,17h
B|3;-1,,;;;w;1,10,n,17u
B|3;-1,,;;;w;14,g,187
B|3;-1,1,3;;;w;1,e,5,t5,nj
B|3;,,1;;;w;1,j
B|3;,,1;;;w;b,9
B|3;,,-5;;;w;1,1,y
B|3;,,1;;;w;b
B|3;,,-2;;;w;1,1a
B|3;,,-1;;;w;1,1a
B|3;,,-1;;;w;1b,75,pb
B|3;3,-1,5;;;w;1,k,18b
B|3;-1,,;;;w;1,i,7,18f
B|3;-1,,;;;w;1,g,18x
B|3;-1,,;;;w;1,3,5,19h
B|3;-1,,;;;w;i,1ae
B|3;1,1,4;;;w;1,9
B|3;,,1;;;w;5,1t,4,4
B|3;,,-5;;;w;
B|3;-3,-1,5;;;w;1,1c,1o,175
B|3;1,,;;;w;1,1b,24,16z
B|3;1,,;;;w;1,21,1a,17c
B|3;1,,;;;w;4,1,33,165
B|3;,,-4;;;w;1,6,3,196
B|3;,,1;;;w;1,19d
B|3;,,1;;;w;1,19b
B|3;,,1;;;w;19a
B|3;1,,1;;;w;1,1r,18,15y
B|3;1,,;;;w;1,12,1t,15r
B|3;1,,;;;w;12,1q,15k
B|3;-2,,-4;;;w;1,18v,7l
B|3;1,,;;;w;1,117,7d
B|3;1,,;;;w;qh,ht
B|3;-4,,;;;w;1,su,hi
B|3;-1,,;;;w;1,13s,69
B|3;-1,,;;;w;qd,je
B|3;1,3,;;;w;3,iv,h9,15,2c
B|3;4,,;;;w;1,g1,cq,97,gj
B|8;,-1,-2;-1,-1,-1;1,1,1;g;3,an,1,1,59,ay,a2,u,1,1,gk
B|8;-4,,;-1,-1,-1;1,1,1;g;1,4,9l,1,1,gf,9x,12,1,1,2d,3
B|8;,,-3;-1,-1,-1;1,1,1;g;9,1,1,2x,6,6a,gy,2s,39,a,47
B|8;4,,;-1,-1,-1;1,1,1;g;k,1,1,2h,58,2f,fs,2r,2m,11,4v
B|3;-2,-2,2;;;w;1,c,18n
B|3;-1,,;;;w;1,8,19x
B|3;-1,,;;;w;1,4,19q
B|3;-1,,;;;w;1,19j
B|3;,,-1;;;w;1,2,19h
B|3;,,-1;;;w;1,2,16v
B|1;,,-1;;;r;3
B|3;1,,2;;;w;1,2,19o
B|3;,,-1;;;w;1,2,16t
B|1;,,-1;;;r;3
B|3;1,,2;;;w;1,2,19v
B|3;,,-1;;;w;1,2,16r
B|1;,,-1;;;r;3
B|3;1,,2;;;w;1,2,18l
B|3;,,-1;;;w;1,2,16p
B|1;,,-1;;;r;3
B|3;1,,2;;;w;1,2,185
B|3;,,-1;;;w;1,2,16q
B|1;,,-1;;;r;3
B|3;1,,2;;;w;1,2,17s
B|3;,,-1;;;w;1,2,16m
B|1;,,-1;;;r;3
B|3;1,,2;;;w;1,17h
B|3;,,-1;;;w;1,16k
B|1;,,-1;;;r;
B|9;-1,2,a;,-1,;1,,3;m;4,1,1,3,o,1,2,1,p,3,2,e,p,1,1,3,6m,1,1,1
B|9;-5,,;,-1,;1,,3;m;1,1,4,1,o,8,4,1,g,3,d,2,x,1,1,3,1,2,5,1
B|a;,1,;;1,,;b;1,b,i,2c
B|a;,,1;;1,,;b;4,8,q,bt
B|b;6,,;-1,,;;4;1,1,6,n,8f
B|b;,,-1;-1,,;;4;6,m,97
B|b;,,2;-1,,;;4;3,9,l,dh
B|a;-6,,;;1,,;b;1,8,q,2l
B|a;,,1;;1,,;b;9,q,20,4,b8
B|a;5,,;;1,,;b;a,j,1z,1,au
B|c;1,1,-4;-1,,;;v;1,19,1gt,f
B|c;,,1;-1,,;;v;1,1fu,f
B|c;,,1;-1,,;;v;6,1hx,f
B|c;-6,,-2;;1,,;u;1,w,1ev,f
B|c;,,1;;1,,;u;1,1hz,f
B|c;,,1;;1,,;u;1,1fr,f
B|d;,,1;;1,,;o;1,w,9,1em
B|d;,,1;;1,,;o;u,4,1eu
B|d;6,,-1;-1,,;;p;1,t,b,1gt
B|d;,,1;-1,,;;p;x,5,1gw
B|3;-3,-3,-2;;;w;1,4,4,16
B|3;,,1;;;w;1,4,4,16
B|3;,,1;;;w;5,4,16
B|0;-4,1,2;;;m;29,1,b7,3
B|3;5,-1,-5;;;w;1,8
B|3;,,1;;;w;1,8,y
B|3;,,1;;;w;1,9,x
B|3;,,1;;;w;a,x
B|3;-2,,-3;;;w;1,3
B|3;,,1;;;w;1,a,y
B|3;,,1;;;w;1,e,u
B|3;,,1;;;w;d,w
B|e;,1,-3;;,1,;j;8,1
B|e;2,,;;,1,;j;1,1
B|f;,,1;;;w;1,1
B|f;,1,;;;w;4
B|f;,-1,1;;;w;1,2
B|f;,,1;;;w;1,32
B|f;,1,;;;w;1,d,2o
B|f;,,-1;;;w;k
B|f;-2,-1,-1;;;w;1,4
B|f;,1,;;;w;1
B|f;,,1;;;w;1,2,4
B|f;,,1;;;w;1,7,2p
B|f;,-1,;;;w;1,2v
B|f;,,-1;;;w;
B|3;,2,-3;;;w;9,1fg
B|3;-1,1,4;;;w;3,8,1en,g
B|3;4,,-1;;;w;9,1fx,y,e
B|3;-3,-1,;;;w;2,1g2,1u
B|3;,1,1;;;w;1,1fn,2,d
B|3;,-1,;;;w;1fo
B|3;2,,;;;w;7,1,1ff
B|3;-1,,-2;;;w;1,1fy,1v
B|3;,,-1;;;w;1,1fw
B|3;,,-1;;;w;1,1fu
B|3;1,,;;;w;1hn
B|3;1,1,4;;;w;3,1gt,g
B|3;-4,,-1;;;w;1em,e,v
B|3;3,-1,;;;w;1fv,1t
B|3;,1,1;;;w;1fe,g,1u
B|3;-4,-5,-2;;;w;g,3,16l
B|3;6,,;;;w;1,2,15g
B|3;,,1;;;w;3,f,16j
B|3;-6,,1;;;w;f,1,14z
B|3;5,,-2;;;w;1,2,15n
B|3;,,1;;;w;1,2,15l
B|3;,,1;;;w;3,b,158
B|3;-1,,-2;;;w;1,2,15u
B|3;,,1;;;w;1,2,15s
B|3;,,1;;;w;3,15q
B|3;-1,,-2;;;w;1,2,161
B|3;,,1;;;w;1,2,15z
B|3;,,1;;;w;3,15x
B|3;-1,,-2;;;w;1,2,178
B|3;,,1;;;w;1,2,176
B|3;,,1;;;w;3,174
B|3;-1,,-2;;;w;1,16x
B|3;,,1;;;w;1,1,16u
B|3;,,1;;;w;16u
B|3;-1,,-1;;;w;150
B|3;6,,1;;;w;16i
B|g;2,4,-c;;;3;dk,2n,74,c
B|h;-a,,-d;;;w;b1,7o,1n,w,c
B|0;8,,d;;;w;1,np,2g,pj
B|0;-1,,;;;w;1,q5,8i,hj
B|0;-1,,;;;w;1,q5,7c,z
B|0;-1,,;;;w;1,q5,84,gh
B|0;-1,,;;;w;1,q5,7x,ig
B|0;-1,,;;;w;1,q5,7q,fz
B|0;-1,,;;;w;q6,8j,em
B|3;-3,-3,-d;;;w;av,12,99,5
B|g;b,-1,d;;;3;fg,j,6k,k
B|3;-9,3,-e;;;w;1,5,2j,fw
B|3;,-1,;;;w;6,1i,z,g3
B|0;,,e;;;w;1,4w,1d,gs,6
B|0;,-1,;;;w;70,g2,4
B|3;,,-g;;;w;1,4m,13,d1
B|3;,,1;;;w;2,1i,h7
B|3;,2,;;;w;1,2z,1j,dv
B|3;,-1,;;;w;2y,1m,dz
B|3;8,1,t;;;w;1,y,9j,qs
B|0;,-1,;;;m;1,a6,sf
B|3;,-1,;;;w;16,60,35
B|3;-8,,;;;w;1d,9q
B|3;,2,;;;w;13,a9,pv
B|3;6,-1,-1;;;w;1,2,2,11
B|3;,-1,;;;w;1
B|3;1,,;;;w;3
B|3;-1,2,;;;w;1,12
B|3;1,,;;;w;1
B|3;,-1,;;;w;
B|3;-5,,;;;w;1,1,5,t
B|3;-1,,;;;w;2,3
B|3;1,-1,;;;w;4
B|3;-1,2,;;;w;4
B|3;-1,,-4;;;w;8,1,7w,1l
B|3;,-1,1;;;w;3,5,9,98,12
B|3;1,-1,3;;;w;
B|3;1,2,;;;w;t
B|3;-2,-1,-2;;;w;6,9,5o,4m
B|3;,1,-4;;;w;3,6,5h,b5
B|3;,-1,1;;;w;2,1,2,5k,ba
B|i;a,-3,1;;;o;q,b1,2i
B|3;-a,4,-1;;;w;gr
B|3;,-1,1;;;w;8,7q
B|3;,,3;;;w;ad,7,h
B|3;,-1,-4;;;w;6,5f,bf
B|3;,2,-6;;;w;1,1z,3e,1e
B|3;,,1;;;w;3,5b,bd
B|3;,,3;;;w;1,5f,b7
B|3;,,-1;;;w;1,5d,92,27
B|3;,,-1;;;w;5c,bb
B|3;,-2,5;;;w;1,7o
B|3;,,1;;;w;5p,f6
B|3;,2,1;;;w;97,1l,2
B|j;8,1,3;;,1,;c;81,si
B|2;-2,,1;,,-1;,,1;r;1,10b,19,e3
B|2;1,,;,,-1;,,1;r;10h,z,e5
B|3;-4,,-1;;;w;1,8,102,cz
B|0;1,,;;;m;1,7,zy,di
B|3;1,,;;;w;7,101,f8
B|2;-4,,1;,,-1;,,1;r;1,10d,18,du
B|2;1,,;,,-1;,,1;r;107,16,e4
B|j;-2,,-1;;,1,;c;7h,sv
B|3;8,-4,;;;w;97,qr,22
B|k;-8,7,-5;-1,-1,-1;1,1,1;8;1du
B|3;5,-2,-b;;;w;oo,8,1,6s,8
B|5;-1,-2,g;-1,-1,-1;1,,2;r;
B|1;6,-4,-4;;;c;1,dj
B|1;,,1;;;c;8c,58
B|k;-2,8,-2;-1,-1,-1;1,1,1;2;1bh
B|k;,,-q;-1,-1,-1;1,1,1;2;ya
B|3;-8,-7,v;;;w;7e,sd,1v
B|3;,1,-s;;;w;y,ga
B|3;a,,1;;;w;94,10,9b,3
B|g;-b,-1,d;;;8;cy,1a,6u,c
B|h;a,4,-d;;;u;90,8h,u,w,c
B|1;-8,-4,8;;;g;1,158
B|1;1,,;;;g;1,159
B|1;1,,;;;g;2,159
B|3;1,,-2;;;w;2,1,28,13l,t,1h
B|1;,,2;;;g;1,27
B|3;,,-1;;;w;28,zz,30,1
B|3;,,-2;;;w;1,24,13p,t,1h
B|3;,,-1;;;w;1,22,13r,t,1h
B|3;,,-1;;;w;1,20,13t,t,1h
B|3;,,-1;;;w;1,1y,13v,t,1h
B|3;,,-1;;;w;3,1u,167
B|6;2,,-1;-1,-2,-1;1,,1;i;2,1,12,14d
B|3;1,,-2;;;w;2,17,13z,1z
B|0;-3,,2;;;w;4,1,1o,169
B|3;2,,-2;;;w;1,16,149,20
B|3;-1,,;;;w;4,1z,13m,21
B|3;-4,,;;;w;m,a,151,2r
B|6;1,,2;-1,-2,-1;1,,1;i;j,2,15k
B|3;2,,-1;;;w;1,1m,16b
B|3;,,-1;;;w;1,j,11,16d
B|3;,,-1;;;w;1,1i,141,t,1l
B|3;,,-1;;;w;1,1g,143,t,1l
B|3;,,-1;;;w;1f,2c,11t,t,1l
B|0;-3,4,5;;;w;1,14,r7,45
B|0;1,,;;;w;1,b,s,r6,47
B|0;1,,;;;w;1,1y,q9,46
B|0;1,,;;;w;1,1z,q6,46
B|0;1,,;;;w;1,1x,q6,46
B|0;1,,;;;w;1,n,8,r6,46
B|0;1,,;;;w;v,r5,46
B|0;-7,-3,;;;w;1,85
B|0;,1,;;;w;1,4,82
B|0;,1,;;;w;82
B|0;8,-2,;;;w;1,53,30
B|0;,1,;;;w;1,h,4s,31
B|0;,1,;;;w;5f,2l
B|4;-6,-1,;-1,-1,-1;1,1,1;w;c,18
B|b;-1,1,-3;;1,,;b;b,1,1,g,12
B|3;1,-3,1;;;w;1,9,15b,2s
B|3;1,,;;;w;1g,14e,2t
B|3;6,3,h;;;w;3,4q,15,6x,14
B|3;-a,-1,;;;w;1,2,3,39,bk,51
B|3;,1,;;;w;6a,6k,1y
B|3;a,-1,;;;w;2,1,4b,9p,5s
B|3;-a,-1,;;;w;3n,29,6y,28
B|3;a,,;;;w;40,1w,6w,1f
B|3;1,1,;;;w;5s,3,7e
B|3;-c,,;;;w;5t,c,74
B|9;4,,-h;-1,-1,-3;;n;1,1,1,8,1b,16,1,128,2,8,2
B|b;-1,1,;;1,,;b;a,6
B|b;,,-2;;1,,;b;1,c,v,b
B|a;,,-1;;1,,;b;18,d
B|4;5,-1,5;-1,-1,-1;1,1,1;w;5,10
B|a;,1,-5;;1,,;b;1,3,e,4j
B|b;,,1;;1,,;b;1,2,6,4,4m
B|b;,,1;;1,,;b;1,1,5,4q
B|b;,,1;;1,,;b;1,1,3,4q
B|9;1,-1,;-1,-1,-3;;n;1,4n,1,1,1,z8,2,8,2
B|e;-2,,;;,1,;i;a,m
B|e;-2,,;;,1,;j;b,l
B|e;4,2,1;-1,,;;3;1,10,uj,5
B|e;,,-1;-1,,;;3;1,6,vk,1
B|e;,,-1;-1,,;;3;5,vu,1
B|l;-3,-1,-1;-1,-1,-1;1,1,1;q;9,2,1m,ud
B|e;-2,1,3;-1,,;;3;1,v,uj,7
B|e;,,-1;-1,,;;3;1,4,vn,1
B|e;,,-1;-1,,;;3;s,v9,1
B|d;5,,-1;-1,,;;p;4,w0,6
B|0;-2,,2;;;w;1,s,ut
B|0;-1,,;;;w;1,2,q,ut
B|0;-1,,;;;w;q,uz
B|d;4,,-3;-1,,;;p;w9,5,6
B|m;-3,-1,3;;;a;
B|3;,-2,-3;;;w;1,64,12k
B|3;,,1;;;w;1,6c,1w
B|3;,,1;;;w;1,58,du
B|3;,,1;;;w;1,d,1
B|3;,,1;;;w;1
B|3;,,1;;;w;1
B|3;,,1;;;w;1
B|3;,,1;;;w;1,ju,1
B|3;,,1;;;w;1,k7,1
B|3;,,1;;;w;1,k8,1,4i
B|3;,,1;;;w;3,kj,1
B|3;,,3;;;w;1,2,pe
B|3;,,-1;;;w;1,kz,1
B|3;,,-1;;;w;kl,1
B|n;,,3;;;3;1
B|n;,,1;;;3;1
B|n;,,1;;;3;
B|f;1,,-d;;;w;io
B|f;-2,,;;;w;4t
B|o;-1,1,4;;;w;j9,2,b
B|o;4,,;;;w;j9,2,9,8,6d
B|d;-5,2,-6;;1,,;u;1,vb,5
B|d;,,-1;;1,,;u;vk,7,2
B|3;2,,4;;;w;2,ul
B|3;2,,;;;w;1,uj
B|3;-1,,;;;w;uk
B|0;4,-4,-5;;;w;15,2a,bt,no,1p
B|3;-8,3,;;;w;1,7,2,1,dk
B|3;,-1,;;;w;b,11,7,ch
B|g;-1,2,j;;;8;9c,1y,76,d
B|0;9,-1,-l;;;w;m,a,2t,2s,px
B|3;-8,,5;;;w;1,1,ds
B|3;,,-1;;;w;3,14,cl
B|3;,-1,1;;;w;16,cs
B|0;,-2,-3;;;w;v,i,ct,pb,2h
B|3;,3,1;;;w;15,cj
B|3;4,,-2;;;w;l,2,1,b
B|3;-4,,;;;w;2,o,i,3i
B|0;,1,1;;;w;p,2u,ru,ez
B|3;,-2,-1;;;w;g,f,a,52
B|0;8,-1,k;;;w;2,1p,gd,4
B|0;-8,2,;;;w;2s,fc,8
B|0;8,-1,;;;w;8,27,fm,6
B|g;,,-m;;;u;9,vs,2,b1
B|3;-9,2,6;;;w;3c,a0,5,1x
B|g;5,-3,-6;;;u;3,13
B|g;-4,1,;;;u;y,v1,2,b1
B|3;,-1,4;;;w;p,4,7,co
B|g;4,1,-4;;;u;1,9
B|g;,1,;;;u;b
B|0;4,,m;;;w;13,gp,8
B|0;-4,-1,-j;;;w;6,2
B|0;4,,-2;;;w;1,3,w,2b
B|3;,,1;;;w;3,2m,6,7,7
B|0;-1,-2,-1;;;w;e,e,v3,6a,47
B|p;-5,2,;-1,-1,-2;1,1,2;w;2,1,j,3,5,12d
B|p;4,,;-1,-1,-2;1,1,2;w;1,1,g,8,11n
B|0;-2,,1;;;w;1
B|0;,,-1;;;w;2,r
B|0;,1,2;;;w;c
B|0;,,-2;;;w;
B|0;4,1,1;;;w;1,7,2m,9,rs
B|0;,,-1;;;w;b,58,ph,c
B|0;-8,,1;;;w;1,41,qu
B|0;,,-1;;;w;e,3,3l,qz,c
B|0;,-4,1;;;w;1,4,5g,x2,2h
B|0;,,-1;;;w;d,7,4z,q2,ah
B|0;8,,1;;;w;1,2a,o,yt,1p
B|0;,,-1;;;w;k,2d,sj,aj
B|0;,4,2;;;w;2l,as,h8,co
B|3;-8,-3,-1;;;w;9,4,2k
B|5;4,3,;-1,,-2;1,1,1;w;u9,1,1,6,3,3,3
B|3;-4,-3,3;;;w;3,cx
B|0;7,3,-4;;;w;1,up,c
B|0;-1,,;;;w;uq,c
B|3;-6,-2,4;;;w;1,cq
B|3;,,-1;;;w;cp
B|0;2,2,-3;;;w;1,up,c
B|0;-1,,;;;w;uo,c
B|0;-1,-3,;;;w;1,57,pw
B|0;,1,;;;w;1,3j
B|0;,1,;;;w;3h,rj
B|0;6,-3,;;;w;v4,6j,3w
B|3;-6,1,2;;;w;cn
B|5;4,-1,-1;-1,-1,-2;1,,1;x;11k,1,8,k,1,8,z,1,9,c,z,1,9
B|0;-2,,-1;;;w;1,42,r1,79
B|0;-1,,;;;w;41,r1,70
B|0;3,1,;;;w;
B|0;4,,;;;w;1q,1q,re
B|j;,2,m;;1,,;4;14,b
B|3;-8,-1,;;;w;1,q,o,f7
B|3;,,1;;;w;1,a
B|3;,,1;;;w;1,8,ba
B|3;,,1;;;w;1,6,ba
B|3;,,1;;;w;1,4,ba,4z
B|3;,,1;;;w;1,2,ba
B|3;,,1;;;w;1,ba
B|3;,-1,;;;w;1,bf
B|3;,,-1;;;w;1,bf
B|3;,,-1;;;w;1,bf,4v
B|3;,,-1;;;w;1,bf
B|3;,,-1;;;w;1,bf
B|3;,,-1;;;w;f
B|j;8,,-1;;1,,;4;d,d
B|3;1,3,7;;;w;13,1l,3n,3o
B|3;,,-2;;;w;11,1,5d,3n
B|i;-b,-5,3;;;r;p,53,1t
B|3;a,4,1;;;w;d,d,1x,2j
B|3;-8,-2,1;;;w;4g,ar
B|3;8,,-2;;;w;1,b,37,1
B|3;,,-1;;;w;1,b,9w
B|3;,,-1;;;w;1,b,9w
B|3;,,-1;;;w;1,b,9w
B|3;,,-1;;;w;1,b,9w,5q
B|3;,,-1;;;w;1,b,9w
B|3;,,-1;;;w;1,b,9w
B|3;,,-1;;;w;c
B|j;-8,,-1;-1,,;;a;
B|3;8,1,b;;;w;1,3d,t,s
B|3;,,-1;;;w;1,3d,1g,3
B|3;,,-1;;;w;1,37,a
B|3;,,-1;;;w;1,b,36
B|3;,,-1;;;w;1,b,8x
B|3;,,-1;;;w;1,b,8v
B|3;,,-1;;;w;1,b,9f
B|3;,,-1;;;w;1,b,9d,6l
B|3;,,-1;;;w;1,b,9e
B|3;,,-1;;;w;1,b,9e
B|3;,,-1;;;w;1,b
B|3;,,-1;;;w;fg
B|3;,-1,e;;;w;ty,k,6,r,1
B|1;-a,-2,-5;;;d;1,6w
B|1;,,1;;;d;2e,4j
B|3;a,4,-2;;;w;1,1v
B|3;,,-1;;;w;1,94
B|3;,,-1;;;w;1,92
B|3;,,-1;;;w;1,96
B|3;,,-1;;;w;1,94,8l
B|3;,,-1;;;w;1,98
B|3;,,-1;;;w;1,96
B|3;,,-1;;;w;
B|j;-8,,-1;-1,,;;a;
B|3;9,1,4;;;w;64,2p,7
B|3;,,2;;;w;7i,1d
B|3;-1,-3,-l;;;w;1,6,bq
B|3;,,-1;;;w;1,6,bo
B|3;,,-1;;;w;1,6,bm
B|3;,,-1;;;w;1,6,bk
B|3;,,-1;;;w;1,6,bi
B|3;,,-1;;;w;1,6,bg
B|3;,,-1;;;w;1r
B|3;,1,6;;;w;1,5,be
B|3;,,-1;;;w;1,5,bc
B|3;,,-1;;;w;1,5,ba
B|3;,,-1;;;w;1,5,b8
B|3;,,-1;;;w;1,5,b6
B|3;,,-1;;;w;6,b4
B|3;,1,5;;;w;1,b7
B|3;,,-1;;;w;1,b5
B|3;,,-1;;;w;1,b3
B|3;,,-1;;;w;1,b1
B|3;,,-1;;;w;1,az
B|3;,,-1;;;w;1,ax
B|3;,,-1;;;w;2t
B|3;-9,1,3;;;w;a4,1z
B|3;,,-2;;;w;18,8t,2g
B|g;9,1,j;;;c;4t,104,1p,e
B|g;,,-d;;;c;bm,bk,35,7
B|g;-8,,;;;c;bk,bk,3b,8
B|g;,,d;;;c;5g,yv,e,2d
B|3;9,-3,-k;;;w;1,16,17,8,8a
B|3;,,-1;;;w;15,1f,110,8
B|3;,2,1;;;w;2h,3,q,78,1f
B|3;,-4,-1;;;w;1,t,9,121,a
B|3;,,1;;;w;13,a1,1n,u
B|3;-a,1,;;;w;15,1a,4,1,7j
B|3;,3,x;;;w;6,g,2b,11,13m
B|i;b,1,-4;;;i;3s,17
B|3;-b,-2,;;;w;2,7,2k,p,5c
B|3;,-2,;;;w;1,d,31,5q,42
B|3;,1,;;;w;18,1d,6d
B|3;b,1,-7;;;w;75,8
B|3;-b,1,c;;;w;2s,15,p0
B|3;-1,-3,-c;;;w;76,8
B|3;c,,;;;w;74,8
B|h;-1,4,b;;;r;b,3i,u,1,11s
B|1;1,,-1;;;i;4m,1
B|3;-b,-1,-3;;;w;3h,i,4g
B|3;,-4,5;;;w;1,2b,1h,p6
B|3;,,-1;;;w;2a,1d,1m
B|i;-1,,-y;;;r;23,b1,q8
B|3;5,1,5;;;w;2z,wm
B|3;-5,2,r;;;w;2u,f
B|3;1,-3,-2;;;w;3d,1t,3r
B|3;a,4,5;;;w;2,1g,22,p0
B|3;-b,-1,-c;;;w;6s,8
B|3;b,1,b;;;w;9,36,11d
B|i;-b,1,-4;;;n;37,i
B|h;1,,4;;;o;3h,3,1,10a
B|1;-1,,-1;;;j;3j,1
B|3;b,-1,-3;;;w;1,34,17
B|3;,-1,;;;w;1,19,1m,4e
B|j;,,1;;1,,;4;18,1h
B|i;1,-3,-v;;;o;cs,q6
B|3;,1,w;;;w;2w,9i
B|3;-1,2,2;;;w;m,c,9,1b
B|3;-a,,-y;;;w;1,1,2,12k,4
B|3;,,1;;;w;2,5,1c,7c
B|3;,-1,-1;;;w;1i,5,10x,8
B|3;,2,1;;;w;1,29,8d
B|3;,,-1;;;w;an,rz
B|1;9,-4,g;;;g;55,s5
B|3;1,1,-g;;;w;1,12c,c
B|3;,,1;;;w;15,8q
B|3;-b,2,;;;w;15,3,x,10f
B|3;c,,;;;w;15,1,7,q,10f
B|3;-c,-2,;;;w;13,4,b7,q8
B|1;-1,1,t;;;v;7,63,2,24
B|1;1,-3,3;;;d;g,44
B|1;c,,;;;c;1f,3u
B|1;1,3,-3;;;u;3,63,2,24
B|3;-6,-1,-r;;;w;9,xr
B|j;-6,2,u;-1,,;;b;1h,6,b,2,14a
B|3;b,-1,-3;;;w;o,1k,2,5
B|3;-c,,;;;w;26,2,7
B|1;c,-1,4;;;u;j,1k,l
B|1;-c,,;;;v;19,u,j
B|1;c,2,;;;u;21,j
B|1;-c,,;;;v;1h,k,h
B|3;b,-3,-4;;;w;8,26,2i,27
B|3;-4,1,-q;;;w;cr,kz
B|3;-4,-2,-4;;;w;1,10s,o,8
B|3;1,,;;;w;113,n
B|3;8,4,w;;;w;1u,9
B|i;-c,-4,2;;;g;2e,1m
B|3;2,4,-3;;;w;18
B|3;8,-2,;;;w;1o,9w
B|3;1,,-1;;;w;a,1k,4v,4u
B|3;,1,5;;;w;1,4,5,r6
B|3;,,-1;;;w;1,4,1k
B|3;,,-1;;;w;1,1i,c,9k
B|3;,,-1;;;w;5,1h,9,9i
B|3;,-2,2;;;w;2,1,24,2b
B|3;,1,1;;;w;1,1,rb
B|3;,,-1;;;w;bb
B|3;,-1,1;;;w;27,p6
B|3;,2,-4;;;w;1,1r,9i
B|3;,,-1;;;w;5s
B|3;,1,5;;;w;r4
B|3;-a,,-r;;;w;4,y,6s,3h
B|3;a,,;;;w;a,q,7n,2q
B|3;-a,-2,;;;w;2,82,29,y
B|3;a,,;;;w;8,8p,1g,10
B|3;-a,1,;;;w;10,6w,3c
B|3;b,-1,-7;;;w;2,r,ak,q6
B|3;-c,1,;;;w;7,m,10o
B|3;c,,;;;w;t,10m
B|1;1,1,;;;o;s,88
B|1;-e,,;;;p;q,88
B|1;,-2,;;;p;p
B|3;c,1,7;;;w;s,7r,2l
B|3;,2,-8;;;w;2,9f,rp
B|3;-a,-2,1;;;w;7i
B|3;a,1,-1;;;w;1,111,4
B|3;,,1;;;w;84
B|3;-a,-3,-1;;;w;1,1,10j,a
B|3;,,1;;;w;7q,2g,u
B|3;,1,-1;;;w;10v,c
B|3;1,,x;;;w;ap
B|3;8,2,;;;w;o,2
B|i;2,-4,1;;;c;1f,2b
B|3;-b,2,;;;w;1,4,ah
B|3;,,1;;;w;5,qg
B|3;,1,-4;;;w;1,5,w,9j
B|3;,,1;;;w;1,j,f,9m
B|3;,,1;;;w;1,u,9n
B|3;,,1;;;w;1,4,k
B|3;,,1;;;w;5,q9
B|3;-1,-1,-3;;;w;v,9m
B|j;1,2,-1;-1,,;;a;f
B|g;1,-1,5;;;q;px,e,t
B|3;-1,1,-2;;;w;1
B|3;,,1;;;w;q7
B|1;c,-2,-y;;;o;2
B|1;-e,1,;;;p;88
B|1;e,,;;;o;88
B|3;-1,1,7;;;w;2,95,2
B|3;-c,,;;;w;2,93,2
B|3;c,-1,;;;w;99
B|3;-c,,;;;w;97
B|1;c,2,-7;;;i;
B|1;-c,,;;;j;
B|3;2,-1,w;;;w;
B|3;8,,-1;;;w;6
B|3;-9,,;;;w;14b
B|j;a,,1;;1,,;5;4,11x
B|3;-1,-2,-1;;;w;1,9t
B|3;,,1;;;w;9u
B|3;-5,,-t;;;w;wn,3s
B|3;6,2,s;;;w;11y
B|1;1,-1,2;;;u;7
B|1;-c,,;;;v;5
B|3;,-1,-4;;;w;c,3n
B|3;c,,;;;w;c,3l
B|3;-c,2,;;;w;8,3n
B|3;c,,;;;w;8,3l
B|h;-c,-1,3;;;g;3
B|h;c,,;;;c;1
B|h;,,-1;;;c;2
B|h;-c,,;;;g;2
B|3;c,,-1;;;w;
B|3;-c,,;;;w;
B|1;,2,-1;;;p;
B|1;c,,;;;o;
B|3;-c,-4,;;;w;
B|3;c,,;;;w;
B|3;-6,3,-a;;;w;de,32,j
B|q;1,-1,6;;,1,;8;lr,eh,28
B|1;-7,2,8;;;v;8
B|1;c,,;;;u;x
B|1;-c,-4,;;;v;
B|1;c,,;;;u;
B|1;-1,5,1;;;i;pk
B|1;-a,,;;;j;pk
B|1;a,-6,;;;c;28,ne,10
B|1;-a,,;;;d;1h,o5,t
B|i;-1,6,-1;;;w;
B|3;1,,-1;;;w;1,12g,w
B|3;,,-1;;;w;1,12e,y
B|3;,,-1;;;w;1,104
B|h;,,-1;;;c;1i,10t
B|h;a,,-1;;;r;p,1l,13,yw
B|3;-a,-6,-4;;;w;25,5,2w,nt
B|3;a,,2;;;w;q,1f,24,n3
B|h;,,2;;;n;1z,5,22,n3
B|3;-a,6,-4;;;w;24,1,1d,x,ve
B|3;a,,2;;;w;q,1f,1j,wo
B|1;,,-4;;;i;1,k,20,zc
B|1;,,-1;;;i;1,2n,xh
B|1;,,-1;;;i;1
B|1;,,-1;;;i;1,a1,rq
B|1;,,-1;;;i;1,11p
B|1;,,-1;;;i;1,c7,pg
B|1;,,-1;;;i;1,c8,nq
B|1;,,-1;;;i;1,ch,7q
B|1;,,-1;;;i;1,cf,7q
B|1;,,-1;;;i;1,cb,7s
B|1;,,-1;;;i;1,cc,60
B|1;,,-1;;;i;1,ca,62
B|1;,,-1;;;i;1,by,6e
B|1;,,-1;;;i;1,bw,6g
B|1;,,-1;;;i;6i,18,ac
B|i;1,,p;;;u;
B|3;-1,,-1;;;w;1,zi,w
B|3;,,-1;;;w;1,zg,y
B|3;,,-1;;;w;1,11m
B|h;,,-1;;;g;zd
B|3;-a,-6,-2;;;w;q,4,3k,nt
B|h;a,6,-4;;;g;u,1w,2,yl
B|3;,-6,2;;;w;q,2u,n3
B|3;-a,6,2;;;w;o,2,2f,i,vk
B|h;a,-6,-4;;;w;o,4,2s,n3
B|3;,6,2;;;w;q,24,yh
B|1;-a,,-3;;;j;1,1b,k,x3
B|1;,,-1;;;j;1,1y,zo
B|1;,,-1;;;j;1
B|1;,,-1;;;j;1,9f,pe
B|1;,,-1;;;j;1,yr
B|1;,,-1;;;j;1,bi,n7
B|1;,,-1;;;j;1,bj,px
B|1;,,-1;;;j;1,bm,6z
B|1;,,-1;;;j;1,bk,6z
B|1;,,-1;;;j;1,bi,6t
B|1;,,-1;;;j;1,hq
B|1;,,-1;;;j;1,bf,6b
B|1;,,-1;;;j;1,b9,6h
B|1;,,-1;;;j;1,b5,6l
B|1;,,-1;;;j;5r,18,ac
B|h;,-6,p;;;i;4,rc
B|h;,,-4;;;u;1,7,rb
B|3;,,1;;;w;1,rg
B|3;,,1;;;w;1,pu
B|3;,,1;;;w;pb
B|3;,,-6;;;w;q,2z,nt
B|h;,6,2;;;o;1x,11,vm
B|3;a,-6,-4;;;w;2v,n3
B|3;-a,6,2;;;w;q,1l,n,y8
B|h;,-6,2;;;i;3j,nt
B|3;a,6,-4;;;w;1z,1,yk
B|1;,-6,-2;;;c;1,16,op
B|1;,,-1;;;c;r,j,om
B|i;-a,,-1;;;r;p,oe
B|1;,3,-1;;;p;8e,6,5,2w
B|3;,-1,-6;;;w;q,6v,5,2h,51,6
B|1;a,1,2;;;u;7m,4p,2r,1
B|3;,-1,-1;;;w;7k,1,1,2m,4u,f
B|i;,-1,1;;;c;7j,1
B|i;-a,-1,-1;;;g;r,72,hd
B|1;a,,-1;;;c;1,o,72,m6
B|1;,,-1;;;c;1,7o,m8
B|1;,,-1;;;c;1,7m,ma
B|1;,,-1;;;c;1,7k,mc
B|1;,,-1;;;c;1,7i,me
B|1;,,-1;;;c;6c,6,nf
B|h;,,p;;;n;4,ok
B|h;,,-4;;;w;1,p8
B|3;,,1;;;w;1,p6
B|3;,,1;;;w;1,qo
B|3;,,1;;;w;qn
B|3;-a,,-7;;;w;30,nt
B|3;a,,2;;;w;23,n3
B|h;-a,6,-4;;;c;1a,12,vc
B|3;,,2;;;w;1h,s,vg
B|3;a,,2;;;w;1n,yb
B|h;-a,-6,-4;;;u;1,2w,nt
B|1;,,-1;;;d;1,h,q8
B|1;,,-1;;;d;l,q5
B|i;a,,-1;;;o;oi
B|1;,3,-1;;;o;7l,6,c,3l
B|3;-a,-1,-5;;;w;77,1,2b,4w,d
B|3;2,2,b;;;w;7c,aw
B|1;-2,-1,-a;;;v;76,3n,3h,3
B|i;,-2,;;;g;74,1
B|i;a,-1,-1;;;c;6s,ht
B|1;-a,,-1;;;d;1,6p,o2
B|1;,,-1;;;d;1,6n,o4
B|1;,,-1;;;d;1,6l,o6
B|1;,,-1;;;d;1,5q,p1
B|1;,,-1;;;d;1,5q,p1
B|1;,,-1;;;d;5l,6,p1
B|3;a,5,e;;;w;4,4,k
B|3;-a,,;;;w;4,4,1k
B|3;a,-4,;;;w;4,4,1d
B|3;-a,,;;;w;4,4,26
B|3;a,4,-1;;;w;
B|3;-a,,;;;w;
B|3;a,-4,;;;w;
B|3;-a,,;;;w;
B|1;b,4,1;;;i;
B|1;-c,,;;;j;
B|1;c,-4,;;;c;
B|1;-c,,;;;d;
B|1;d,3,7;;;u;26
B|1;-e,,;;;v;26
B|1;e,-2,;;;u;
B|1;-e,,;;;v;
B|1;e,2,-7;;;o;4,20
B|1;-e,,;;;p;4,20
B|1;e,-2,;;;o;2
B|1;-e,,;;;p;2
B|1;e,1,;;;o;20
B|1;-e,,;;;p;20
B|i;d,3,6;;;u;k
B|i;-c,,;;;w;k
B|3;b,-3,-1;;;w;1,7,d,4,15
B|3;,,1;;;w;8,f
B|i;1,3,-5;;;i;4
B|i;-c,,;;;n;4
B|3;b,-1,;;;w;1,b
B|3;,,1;;;w;c
B|1;1,1,;;;i;4
B|1;-c,,;;;j;4
B|3;b,-2,3;;;w;1,4,1h
B|3;,,1;;;w;
B|1;1,2,-3;;;i;4
B|1;-c,,;;;j;4
B|3;b,-2,;;;w;1,4,3
B|3;,,1;;;w;8
B|1;1,2,;;;i;4
B|1;-c,,;;;j;4
B|3;b,-2,-3;;;w;1,6
B|3;,,1;;;w;5,1a
B|1;1,2,3;;;i;
B|1;-c,,;;;j;
B|3;b,-3,-2;;;w;1,1,5
B|3;,,1;;;w;5
B|3;,,-2;;;w;1,5,14
B|3;,,-1;;;w;6
B|3;,-1,5;;;w;1,5
B|3;,,-1;;;w;1,5
B|3;,,-1;;;w;1,5
B|3;,,-1;;;w;1,5
B|3;,,-1;;;w;1,5
B|3;,,-1;;;w;6
B|3;,-1,5;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;
B|3;-a,4,5;;;w;1,5
B|3;,,-1;;;w;1,5
B|3;,,-1;;;w;1,5
B|3;,,-1;;;w;1,5
B|3;,,-1;;;w;1,5
B|3;,,-1;;;w;6
B|3;,-1,5;;;w;1,5
B|3;,,-1;;;w;1,5,i
B|3;,,-1;;;w;1,5
B|3;,,-1;;;w;1,5
B|3;,,-1;;;w;1,5,h
B|3;,,-1;;;w;6
B|3;,-1,5;;;w;1,5
B|3;,,-1;;;w;1,5,c
B|3;,,-1;;;w;1,5
B|3;,,-1;;;w;1,5
B|3;,,-1;;;w;1,5,b
B|3;,,-1;;;w;6
B|3;,-1,5;;;w;1,5
B|3;,,-1;;;w;1,5
B|3;,,-1;;;w;1,5
B|3;,,-1;;;w;1,5
B|3;,,-1;;;w;1,5
B|3;,,-1;;;w;6
B|3;,-1,5;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;
B|p;c,2,4;-1,-2,-1;1,2,1;j;2
B|p;-e,,;-1,-2,-1;1,2,1;j;2
B|p;e,,-3;-1,-2,-1;1,2,1;j;
B|p;-e,,;-1,-2,-1;1,2,1;j;
B|3;2,2,-j;;;w;1,5,1v
B|3;,,1;;;w;6,29
B|3;,-1,-5;;;w;1,5
B|3;,,1;;;w;1,5,1b
B|3;,,1;;;w;1,5
B|3;,,1;;;w;1,5
B|3;,,1;;;w;1,5,1a
B|3;,,1;;;w;6
B|3;,-1,-5;;;w;1,5
B|3;,,1;;;w;1,5,15
B|3;,,1;;;w;1,5
B|3;,,1;;;w;1,5
B|3;,,1;;;w;1,5,14
B|3;,,1;;;w;6
B|3;,-1,-5;;;w;1,5
B|3;,,1;;;w;1,5
B|3;,,1;;;w;1,5
B|3;,,1;;;w;1,5
B|3;,,1;;;w;1,5
B|3;,,1;;;w;6
B|3;,-1,-5;;;w;1,2q
B|3;,,1;;;w;1,2o
B|3;,,1;;;w;1,2m
B|3;,,1;;;w;1,2k
B|3;,,1;;;w;1,2i
B|3;,,1;;;w;23,e
B|3;a,4,-5;;;w;1,5,1n
B|3;,,1;;;w;1,5,y
B|3;,,1;;;w;1,5,w
B|3;,,1;;;w;1,5,u
B|3;,,1;;;w;1,5,s
B|3;,,1;;;w;6,1g
B|3;,-1,-5;;;w;1,5
B|3;,,1;;;w;1,5,i
B|3;,,1;;;w;1,5
B|3;,,1;;;w;1,5
B|3;,,1;;;w;1,5,h
B|3;,,1;;;w;6
B|3;,-1,-5;;;w;1,5
B|3;,,1;;;w;1,5,c
B|3;,,1;;;w;1,5
B|3;,,1;;;w;1,5
B|3;,,1;;;w;1,5,b
B|3;,,1;;;w;6
B|3;,-1,-5;;;w;1,5
B|3;,,1;;;w;1,5
B|3;,,1;;;w;1,5
B|3;,,1;;;w;1,5
B|3;,,1;;;w;1,5
B|3;,,1;;;w;6
B|3;,-1,-5;;;w;1,22
B|3;,,1;;;w;1,20
B|3;,,1;;;w;1,1y
B|3;,,1;;;w;1,1w
B|3;,,1;;;w;1,1u
B|3;,,1;;;w;1a,j
B|p;-c,2,-4;-1,-2,-1;1,2,1;i;2
B|p;e,,;-1,-2,-1;1,2,1;i;2
B|p;-e,,3;-1,-2,-1;1,2,1;i;10,2
B|p;e,,;-1,-2,-1;1,2,1;i;10,2
B|1;-c,3,2;;;j;s
B|1;a,,;;;i;s
B|1;-b,,-5;;;j;a,4,b
B|1;c,,1;;;i;3,5,a
B|3;-1,,2;;;w;1,i,6,ed
B|3;,,-1;;;w;1,f,eu
B|3;,,-1;;;w;1,fo
B|3;,,-1;;;w;4,k,f2
B|1;-a,,-2;;;j;1,l,fl
B|1;,,-1;;;j;a,g2
B|i;a,,-1;;;i;8,g9,bg
B|1;1,,4;;;i;f
B|1;-c,,1;;;j;3,5
B|3;1,,2;;;w;1,8,6,ej
B|3;,,-1;;;w;1,5,f1
B|3;,,-1;;;w;1,f8
B|3;,,-1;;;w;e,f9
B|1;a,,-2;;;i;1,d,fh
B|1;,,-1;;;i;g0
B|i;-a,,-1;;;n;g5,bk
B|1;-1,,6;;;j;2
B|1;c,,;;;i;2
B|1;-c,,1;;;j;3
B|1;c,,;;;i;1
B|i;,,1;;;u;5
B|i;-c,,;;;w;3
B|i;c,,-5;;;i;5
B|i;-c,,;;;n;3
B|h;1,,5;;;o;eb
B|h;a,,;;;r;e4
B|h;-a,,-5;;;c;uc
B|h;a,,;;;g;s3
B|1;-b,-1,6;;;j;
B|1;c,,;;;i;
B|1;-d,-1,;;;v;2
B|1;e,,;;;u;2
B|1;-e,-1,;;;v;2
B|1;e,,;;;u;2
B|1;-e,-1,;;;v;
B|1;e,,;;;u;
B|3;-c,-1,;;;w;3,3,6
B|3;a,,;;;w;1,5,6
B|1;1,,;;;c;
B|1;-c,,;;;d;
B|g;1,4,1;;;9;s,3e
B|g;a,,;;;3;u,3c
B|h;-a,-5,-1;;;i;8,p0
B|h;a,,;;;n;d,n9
B|h;-a,,-7;;;u;b,p2,11
B|h;a,,;;;w;g,nb,2l
B|3;-a,1,a;;;w;1,t,1a
B|3;,,-1;;;w;1
B|g;,,-1;;;a;m
B|g;a,,;;;4;o,c
B|3;-a,-1,-2;;;w;1,p0
B|3;,,-1;;;w;1,p0
B|3;,,-1;;;w;1,p0
B|3;,,-1;;;w;1,p0
B|3;,,-1;;;w;1,p0
B|3;,,-1;;;w;p1
B|3;a,,5;;;w;1,n9
B|3;,,-1;;;w;1,n9
B|3;,,-1;;;w;1,n9
B|3;,,-1;;;w;1,n9
B|3;,,-1;;;w;1,n9
B|3;,,-1;;;w;na
B|3;,2,u;;;w;1,1
B|j;,,1;;1,,;5;
B|j;,,-2;;1,,;4;
B|j;-a,,2;-1,,;;b;2
B|j;,,-2;-1,,;;a;1
B|3;,,1;;;w;
B|2;,2,-n;-1,,;1,,;b;1
B|2;,-1,;-1,,;1,,;b;1,3a
B|2;,-1,;-1,,;1,,;b;
B|2;a,2,;-1,,;1,,;5;1
B|2;,-1,;-1,,;1,,;5;1,34
B|2;,-1,;-1,,;1,,;5;
B|1;-b,-1,-8;;;d;
B|1;c,,;;;c;
B|3;-b,,b;;;w;1,h
B|3;,,1;;;w;1,5
B|3;,,1;;;w;c,lc
B|h;a,,1;;;n;a,kc
B|1;,1,1;;;u;
B|3;,,-2;;;w;8,3,29,51,6
B|3;,,-2;;;w;5,5,1,1s,5e
B|3;-a,,1;;;w;b,1s,5h,6
B|i;a,-1,7;;;o;11
B|3;,,-a;;;w;1
B|3;,,1;;;w;1,6
B|3;,,1;;;w;1
B|3;,,1;;;w;1,3
B|3;,,1;;;w;kk
B|h;-a,,1;;;i;kc
B|1;,1,1;;;v;
B|3;a,,-3;;;w;1v,5h,6
B|3;,,-2;;;w;1e,5s
B|3;-a,,1;;;w;s,y,5g
B|i;,-1,8;;;r;m
B|3;2,2,6;;;w;2,9v
B|3;8,,-4;;;w;6
B|3;-8,-1,4;;;w;df
B|3;6,,;;;w;o,a2
B|3;-8,1,-4;;;w;6
B|3;6,-1,-h;;;w;ky
B|3;4,2,g;;;w;1,43
B|3;,-1,;;;w;1
B|3;,-1,;;;w;h
B|3;-a,2,;;;w;1,37
B|3;,-1,;;;w;1
B|3;,-1,;;;w;a
B|3;9,,-1;;;w;1,c
B|3;,1,;;;w;1
B|3;,1,;;;w;3w,8
B|3;-8,-2,;;;w;1,5
B|3;,1,;;;w;1
B|3;,1,;;;w;30,1a
B|3;9,1,;;;w;3s
B|3;-8,,3;;;w;5,ab,t,es
B|0;6,,2;;;2;b5,5,2,eq
B|1;-8,-3,-5;;;p;
B|3;,3,;;;w;2v
B|j;8,,2;;,1,;c;az,7
B|3;-6,,2;;;w;ac,v,eq
B|1;8,-3,-4;;;o;
B|3;-a,,-9;;;w;k,5u
B|3;8,1,f;;;w;1s,pq
B|3;-4,,-g;;;w;4,6
B|3;2,,;;;w;4,6
B|3;-3,1,;;;w;2,2,5b,1y
B|3;4,,;;;w;2,2,4j,2k
B|3;-3,,;;;w;5m,18,g
B|3;2,,;;;w;4u,1z,b
B|3;-4,,;;;w;1g,33,2r
B|3;6,,;;;w;d,13,2t,2v
B|0;,-2,1;;;a;6,5,4,8,60,cu
B|3;-6,,;;;w;6,3,4,8,jo
B|3;2,,-1;;;w;3,b,kf
B|3;2,,;;;w;1,d,jl
B|0;1,,;;;a;2,9,jd
B|0;-4,,;;;4;2,7,k7
B|0;5,,;;;i;2,4,j6
B|3;-6,,;;;w;2,17,iv
B|j;7,,;;1,,;4;3,2
B|j;-8,,;-1,,;;a;1,1b
B|3;,,1;;;w;e
B|3;8,,;;;w;e,5y
B|3;-1,1,-1;;;w;1
B|3;1,,;;;w;12,2
B|3;-6,-1,1;;;w;2,4,k0
B|3;4,,;;;w;2,4,64,d2
B|3;-3,,;;;w;2,kc
B|3;2,,;;;w;2,ji
B|3;-2,,1;;;w;2,c,jx
B|3;2,,;;;w;2,c,j3
B|3;-3,,;;;w;2,8,jp
B|3;4,,;;;w;2,8,5w,cz
B|3;-5,,;;;w;2,4,jh
B|3;6,,;;;w;2,4,5u,ct
B|3;-7,,;;;w;2
B|3;8,,;;;w;2
B|3;-8,,1;;;w;2,c
B|3;8,,;;;w;2,c
B|3;-7,,;;;w;2,8,j6
B|3;6,,;;;w;2,8,ic
B|3;-5,,;;;w;2,4,ji
B|3;4,,;;;w;2,4,io
B|3;-3,,;;;w;2,ju
B|3;2,,;;;w;2,j0
B|3;-2,,1;;;w;2,c,jf
B|3;2,,;;;w;2,c,il
B|3;-3,,;;;w;2,8,j7
B|3;4,,;;;w;2,8,id
B|3;-5,,;;;w;2,4,iz
B|3;6,,;;;w;2,4,i5
B|3;-7,,;;;w;2,j0
B|3;8,,;;;w;2,i6
B|3;-8,,1;;;w;2,hy
B|3;8,,;;;w;2,hw
B|3;-7,,;;;w;2,hy
B|3;6,,;;;w;2,hw
B|3;-5,,;;;w;2,hy
B|3;4,,;;;w;2,hw
B|3;-3,,;;;w;i0
B|3;2,,;;;w;hy
B|j;-5,2,-5;-1,,;;a;2l
B|j;8,,;;1,,;4;2b
B|r;-7,-1,;;;w;
B|3;8,,;;;w;4m
B|0;-6,-1,g;;;u;aw,3
B|3;4,2,;;;w;9d
B|3;-8,-1,-g;;;w;4k
B|r;1,,;;;w;
B|3;-1,2,;;;w;3
B|3;a,,;;;w;1
B|3;,,1;;;w;b,19
B|3;-a,,;;;w;5,1n
B|3;a,,7;;;w;2,1k
B|3;-a,,;;;w;2,1a
B|3;a,,-1;;;w;a,3v,17
B|3;-a,,;;;w;4,41,11
B|3;,,-5;;;w;1m
B|3;,,2;;;w;1,1i
B|3;,,1;;;w;1,1g
B|3;,,1;;;w;l
B|3;a,,-2;;;w;2,1,14
B|3;,,-2;;;w;1,17
B|3;,,1;;;w;16
B|3;,,2;;;w;1,12
B|3;,,1;;;w;17
B|3;-2,,4;;;w;1,6,pf
B|3;-1,,;;;w;1,6,6u
B|3;-1,,;;;w;1,6,9
B|3;-1,,;;;w;1,6,rj
B|3;-1,,;;;w;1,8,7
B|3;-1,,;;;w;1,6,6t
B|3;-1,,;;;w;5,n3
B|3;6,,-1;;;w;1,1p,35,2q,ht
B|3;-1,,;;;w;1,2e,4p,6
B|3;-1,,;;;w;1,2m,4d
B|3;-1,,;;;w;3,b,2h,45
B|3;-3,,;;;w;1,1u,2r,2u,fm
B|3;1,,;;;w;1,a,9,2i
B|3;1,,;;;w;3a,3h,ko
B|h;-4,-1,1;;;u;l
B|h;,,-4;;;i;v,h,24
B|3;8,1,1;;;w;5,9,15,32,2l,6
B|3;-2,1,1;;;w;6p,3,8,k6
B|3;,,2;;;w;6k,c,kf
B|3;-4,-1,-3;;;w;6,1,1i,2o,22,t
B|3;2,1,3;;;w;6l,jc,1b,1
B|3;4,-1,-4;;;w;1,6,18,5l
B|3;-1,,;;;w;7,1,1p,1,f
B|3;-4,1,3;;;w;4,6e,g8,4f
B|3;2,-1,-1;;;w;2b,5,40,5,ke
B|3;-3,,-2;;;w;8,1,1b,4o
B|3;1,,1;;;w;6,2,1v,6,d
B|3;,1,1;;;w;5,1x,4k,fz
B|3;5,-1,-3;;;w;1,18,5j
B|3;-1,,;;;w;1z,7
B|3;,,2;;;w;1r,e,41,c
B|s;,2,;-1,,;;3;65,8,9
B|3;-4,-2,1;;;w;2h,3r,n
B|3;-1,,-3;;;w;1d,4m,5
B|3;1,,1;;;w;21,4,8,3q
B|1;-3,-1,3;;;d;1,o
B|1;,,-1;;;d;g,2f
B|3;a,,-3;;;w;1,4,d,2f,j
B|3;,,-1;;;w;1,h,2j,b
B|3;,,-1;;;w;1,h,2k,e
B|3;,,-1;;;w;1,h,2e
B|3;,,-1;;;w;i,2d
B|h;,,5;;;n;c,2c
B|h;,,4;;;w;1
B|1;,,-1;;;c;1,6
B|1;,,-1;;;c;g,25
B|3;-a,,-3;;;w;1,h,27,h
B|3;,,-1;;;w;1,h,29,d
B|3;,,-1;;;w;1,h,2a,e
B|3;,,-1;;;w;1,h,26
B|3;,,-1;;;w;i,25
B|3;9,,8;;;w;a,8,35
B|3;-8,,-1;;;w;8,2
B|3;8,,-1;;;w;1,7,a,1v,17
B|3;,,-1;;;w;1,h,1x
B|3;,,-1;;;w;1,h
B|3;,,-1;;;w;1,h
B|3;,,-1;;;w;1,h
B|3;,,-1;;;w;1,h
B|3;,,-1;;;w;i,2f
B|3;-8,,8;;;w;i,2r
B|3;8,,-1;;;w;
B|3;-8,,-1;;;w;1,h,1n,11
B|3;,,-1;;;w;1,h,1n
B|3;,,-1;;;w;1,h
B|3;,,-1;;;w;1,h
B|3;,,-1;;;w;1,h
B|3;,,-1;;;w;1,h
B|3;,,-1;;;w;i
B|3;7,,8;;;w;a,g
B|t;-6,,-1;;;n;8,2,5j
B|3;6,,-1;;;w;1,7,e
B|3;,,-1;;;w;1,j,1m
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1,f,2q
B|3;,,-1;;;w;1,d,2s
B|3;,,-1;;;w;1,b,24,q
B|3;,,-1;;;w;a,25
B|3;-6,,8;;;w;18
B|t;6,,-1;;;n;5l
B|3;-6,,-1;;;w;1,13
B|3;,,-1;;;w;1,11,w
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1,x,22
B|3;,,-1;;;w;1,v,24
B|3;,,-1;;;w;1,t,26
B|3;,,-1;;;w;s
B|3;5,,;;;w;1,8,1y,t
B|3;,,1;;;w;1,8,1z
B|3;,,1;;;w;1,8
B|3;,,1;;;w;k5
B|3;,2,2;;;w;9,i,3q,l
B|3;,-2,;;;w;1,e,u
B|3;,,1;;;w;1,d
B|3;,,1;;;w;1,8,4h
B|3;,,1;;;w;9
B|3;-1,,-8;;;w;1,2p,2
B|3;,,1;;;w;1
B|3;,,1;;;w;2s,h5
B|3;-3,2,2;;;w;c,f,3e,3,2
B|3;4,,;;;w;9,4e,5
B|3;-4,,2;;;w;a,h,3e,md
B|3;2,,-1;;;w;8,8,b,3v
B|3;1,-2,2;;;w;1,3,5,45
B|3;,,1;;;w;9
B|u;-1,1,-8;;;q;2j
B|v;,-2,1;;;q;
B|w;,1,4;-1,,-1;1,1,1;n;2,1,2,6,1,1,6,2,1,1,4,1,3a,3,5,7,1,f3,1,2
B|v;,,-3;;;q;h,j4
B|3;1,2,2;;;w;1,8,3t
B|3;-1,,;;;w;g,1,3o
B|3;-2,,1;;;w;i,3c
B|3;2,-2,2;;;w;1,h
B|3;,,1;;;w;i
B|3;-2,,-8;;;w;1,8,1r
B|3;,,1;;;w;1,8
B|3;,,1;;;w;1,8
B|3;,,1;;;w;jb
B|3;3,2,2;;;w;47
B|3;-3,-2,;;;w;1,g
B|3;,,1;;;w;1
B|3;,,1;;;w;1,8
B|3;,,1;;;w;9
B|3;1,,-8;;;w;1,1r,9
B|3;,,1;;;w;1
B|3;,,1;;;w;j3
B|3;,2,2;;;w;3,3q
B|x;1,1,;;;q;
B|3;-1,-1,2;;;w;1,3s,3,lv
B|3;,,-1;;;w;
B|3;,-2,2;;;w;1,3h
B|3;,,1;;;w;
B|y;1,-1,1;;;w;
B|y;,,-4;;;w;1,1
B|3;-1,,;;;w;2
B|3;2,,;;;w;2
B|1;-3,,;;;p;
B|1;4,,;;;o;
B|1;3,1,1;;;c;
B|1;-a,,;;;d;
B|1;1,-1,-1;;;o;
B|1;8,,;;;p;
B|3;1,,-1;;;w;5
B|3;-a,,;;;w;3
B|z;a,,-3;,,-1;;r;5
B|z;-a,,;,,-1;;q;3
B|y;,,2;;;2;2
B|y;a,,;;;8;2
B|3;-a,,-1;;;w;
B|3;a,,;;;w;
B|10;-2,,3;;;2;
B|10;-6,,;;;2;
B|3;-3,-1,-2;;;w;2,2
B|3;c,,;;;w;2,2
B|1;-c,,-1;;;r;
B|1;c,,;;;r;
B|1;-c,,2;;;g;
B|1;c,,;;;g;
B|1;,2,-1;;;i;3,2
B|1;-c,,;;;j;1,2
B|i;,,1;;;w;
B|i;c,,;;;u;
B|i;-c,,-2;;;n;
B|i;c,,;;;i;
B|11;-3,-1,-2;;1,,1;2;
B|3;-3,1,-2;;;w;2,5
B|12;2,-1,2;;;2;2
B|3;-2,1,-1;;;w;t,1
B|12;2,-1,2;;;2;
B|3;1,2,-3;;;w;1,11
B|3;-1,,;;;w;1,s
B|3;-1,,;;;w;1,s
B|3;-1,,;;;w;1,o,4
B|3;-1,,;;;w;1,s
B|3;-1,,;;;w;1,s
B|3;-1,,;;;w;t
B|0;-1,,8;;;j;kr
B|0;,,2;;;n;hz
B|7;5,,-9;;;2;
B|7;1,,;;;2;
B|7;1,,;;;2;
B|0;1,,7;;;i;ie
B|0;,,2;;;n;k2
B|7;-5,,-9;;;8;
B|7;-1,,;;;8;
B|7;-1,,;;;8;
B|7;1,,1;;;8;
B|7;1,,;;;8;
B|7;4,,3;;;w;
B|7;,,-1;;;8;
B|7;,,-1;;;8;
B|7;-6,,2;;;w;
B|7;,,-1;;;2;
B|7;,,-1;;;2;
B|7;4,,-1;;;2;
B|7;1,,;;;2;
B|1;-2,-1,;;;g;
B|13;,1,-1;;;q;f
B|v;1,,3;;;w;
B|3;1,1,-4;;;w;1,7,p,2g,kg
B|3;-1,,;;;w;1,7,35,i9
B|3;-1,,;;;w;1,a,32,iq
B|3;-1,,;;;w;1,14,28,i6
B|3;-1,,;;;w;1,w,2h,kc
B|3;-1,,;;;w;1,n,2o,i9
B|3;-1,,;;;w;f
B|3;8,,;;;w;1,9
B|3;-1,,;;;w;h,2n,if
B|3;-2,,1;;;w;1,3,k
B|3;,,1;;;w;1,1,k
B|v;,,1;;;w;k
B|3;-1,,-1;;;w;1,s,2
B|3;,,-1;;;w;v
B|3;4,,3;;;w;1,7,1i
B|3;,,-1;;;w;1,7
B|3;,,-1;;;w;1,7
B|3;,,-1;;;w;8
B|3;-8,,3;;;w;1,7,c
B|3;,,-1;;;w;1,7
B|3;,,-1;;;w;1,7
B|3;,,-1;;;w;8
B|3;7,,3;;;w;1,7,16,k1
B|3;,,-1;;;w;1,7,l4
B|3;,,-1;;;w;1,7,l6
B|3;,,-1;;;w;8,mt
B|3;-6,,3;;;w;1,7,e,ku
B|3;,,-1;;;w;1,7,l1
B|3;,,-1;;;w;1,7,l7
B|3;,,-1;;;w;8,mq
B|3;5,,3;;;w;1,11
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;
B|3;-4,,3;;;w;1,4,d
B|3;,,-1;;;w;1,6
B|3;,,-1;;;w;1,6
B|3;,,-1;;;w;7
B|3;-2,,4;;;w;7,3
B|3;3,,-1;;;w;1,2
B|3;1,,;;;w;1,j
B|3;,,-1;;;w;1
B|3;-1,,;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;
B|3;-3,,5;;;w;1,3
B|3;,,1;;;w;4,iq
B|0;2,-3,a;;;i;3h,3
B|3;-1,3,-c;;;w;1,3,ks
B|3;,,1;;;w;1,ky
B|3;,,1;;;w;1,ka
B|3;,,1;;;w;ge,2b
B|3;1,,-3;;;w;c
B|3;4,,3;;;w;6,b,5
B|3;-4,-1,-2;;;w;
B|3;4,1,5;;;w;g,i4,g
B|1;-1,,-6;;;r;4,8
B|3;-2,-1,4;;;w;9
B|3;-1,1,2;;;w;g9,g
B|3;4,,-2;;;w;6,6,i2
B|3;-2,,-4;;;w;4
B|14;,1,3;;;8;8,lv
B|3;1,-2,1;;;w;3
B|3;-1,1,1;;;w;kd,5,1
B|1;-1,,-5;;;r;
B|3;3,-1,4;;;w;g
B|3;-3,1,;;;w;ka,5
B|3;2,,3;;;w;gw,e,1e
B|3;1,,-7;;;w;4
B|3;-2,,3;;;w;1,k6
B|3;1,,;;;w;
B|3;1,,2;;;w;i3
B|3;1,,-5;;;w;1,3,jz
B|3;,,1;;;w;1,3,k6
B|3;,,1;;;w;1,3,ji
B|3;,,1;;;w;ft,25
B|3;1,,-3;;;w;1
B|3;,,1;;;w;1
B|3;,,1;;;w;fq
B|0;-2,-4,a;;;w;f8,28
B|0;-5,3,-8;;;j;fl
B|0;6,,;;;i;hs
B|3;-6,,8;;;w;6,t,2,eq
B|j;6,,1;;,1,;c;u,5
B|3;-5,,-5;;;w;1,5,o,f6
B|3;,,1;;;w;1,5,fu
B|3;,,1;;;w;1,5,fu
B|3;,,1;;;w;1,5,o,f6
B|3;,,1;;;w;1,5,fu
B|3;,,1;;;w;6,o,f6
B|3;1,,-5;;;w;1,5,g2
B|3;,,1;;;w;1,5,ib
B|3;,,1;;;w;1,5,g2
B|3;,,1;;;w;1,5,g3
B|3;,,1;;;w;1,5,20,e3
B|3;,,1;;;w;6,g3
B|3;1,,-5;;;w;1,5,i5
B|3;,,1;;;w;1,5,gc
B|3;,,1;;;w;1,5,gc
B|3;,,1;;;w;1,5,gc
B|3;,,1;;;w;1,5,gc
B|3;,,1;;;w;6,gc
B|3;1,,-5;;;w;1,5,fr
B|3;,,1;;;w;1,5,g5
B|3;,,1;;;w;1,5,hz
B|3;,,1;;;w;1,5,hz
B|3;,,1;;;w;1,5,hz
B|3;,,1;;;w;6,hz
B|3;1,,-5;;;w;1,hj
B|3;,,1;;;w;1,5,he
B|3;,,1;;;w;1,5,he
B|3;,,1;;;w;1,hj
B|3;,,1;;;w;1,5,he
B|3;,,1;;;w;hk
B|j;-5,,-5;;,1,;c;
B|3;6,,1;;;w;1,gy
B|3;,,1;;;w;gz
B|0;-6,,1;;;8;gz
B|3;6,,1;;;w;gz
B|j;-6,,1;;,1,;c;
B|3;6,1,-j;;;w;1,d
B|3;-1,,;;;w;1,7
B|3;-1,,;;;w;1,7
B|3;-1,,;;;w;1,7
B|3;-1,,;;;w;2,6
B|3;-2,,;;;w;1,2
B|3;1,,;;;w;9
B|3;6,,-1;;;w;7,2
B|3;-7,,;;;w;5,2,7
B|3;5,,;;;w;1,4,4
B|3;-1,,;;;w;1,8
B|3;-1,,;;;w;1,8
B|3;-1,,;;;w;3,9
B|3;-3,,;;;w;8
B|3;7,,;;;w;3
B|3;-5,,;;;w;8
B|3;6,,-1;;;w;1,8
B|3;-1,,;;;w;1,8
B|3;-1,,;;;w;1,8
B|3;-1,,;;;w;1,8
B|3;-1,,;;;w;4,5
B|3;-4,,;;;w;1,9
B|3;1,,;;;w;1,9
B|3;1,,;;;w;1,9
B|3;1,,;;;w;6
B|3;5,,-1;;;w;1,f
B|3;-1,,;;;w;1,f
B|3;-1,,;;;w;1,8
B|3;-1,,;;;w;1,8
B|3;-1,,;;;w;1,8
B|3;-1,,;;;w;3,6
B|3;-3,,;;;w;1,2
B|3;1,,;;;w;1,2
B|3;1,,;;;w;7
B|0;-2,,-1;;;a;1,e,2g
B|3;1,,;;;w;5,4
B|3;5,,;;;w;1,5,3
B|3;-1,,;;;w;1,8
B|3;-1,,;;;w;1,8
B|3;-1,,;;;w;1,8
B|3;-1,,;;;w;b
B|0;6,,;;;4;1,1
B|3;-1,,;;;w;8
B|3;1,,-1;;;w;7,cu
B|3;-7,,;;;w;5,2
B|3;5,,;;;w;1,4,4
B|3;-1,,;;;w;1
B|3;-1,,;;;w;1
B|3;-1,,;;;w;3
B|3;-3,,;;;w;f3
B|3;7,,;;;w;
B|3;-5,,;;;w;6
B|q;1,-3,n;;,1,;2;
B|j;-2,2,-o;;,1,;c;
B|3;5,1,;;;w;6
B|0;-4,-4,o;;;w;
B|j;5,3,-o;;,1,;c;
B|3;-5,1,;;;w;6
B|3;6,,-1;;;w;1,5,cg
B|3;-1,,;;;w;1,5
B|3;-1,,;;;w;6
B|3;-6,,;;;w;1,5,el
B|3;1,,;;;w;1,5
B|3;1,,;;;w;6
B|3;6,,-1;;;w;1,8
B|3;-1,,;;;w;1,8
B|3;-1,,;;;w;9
B|3;-6,,;;;w;1,2
B|3;1,,;;;w;1,2
B|3;1,,;;;w;3
B|1;-2,,-1;;;n;1,8
B|1;1,,;;;n;1,8
B|1;1,,;;;n;9
B|1;6,,;;;n;1,2
B|1;-1,,;;;n;1,2
B|1;-1,,;;;n;3
B|3;2,-1,;;;w;1,5,b7
B|3;-1,,;;;w;1
B|3;-1,,;;;w;
B|3;-6,,;;;w;1,3,b7
B|3;1,,;;;w;1
B|3;1,,;;;w;
B|3;6,-1,;;;w;b5
B|3;-8,,;;;w;b5
B|3;8,-2,;;;w;2,ax
B|3;-8,,;;;w;4,av
B|3;8,-1,;;;w;1,ao,6
B|3;-1,,;;;w;1,ap
B|3;-1,,;;;w;ar
B|3;-6,,;;;w;1,am,6
B|3;1,,;;;w;1,an
B|3;1,,;;;w;ap
B|15;2,-3,w;,,-1;,1,1;q;46
B|15;,,-q;,,-1;,1,1;q;8y
B|3;4,3,v;;;w;b,b,2,17
B|3;-8,,;;;w;9,d,2,15
B|g;4,4,1;;;q;1,15,1,a1
B|0;,,-1;;;m;3,1,fe
B|3;4,-1,;;;w;8,4,c,j,6
B|3;-8,,;;;w;8,4,c,s
B|3;5,1,;;;w;12,ec
B|3;-2,,;;;w;12,ea
B|2;-1,-4,;,,-1;,,1;r;2,19,r
B|2;4,,;,,-1;,,1;r;2,19,m
B|2;-5,,;,,-1;,,1;r;1c,p
B|2;6,,;,,-1;,,1;r;17,n
B|3;1,4,;;;w;2,g,es
B|3;-8,,;;;w;2,g,es
B|1;9,,;;;u;2,i
B|1;-a,,;;;v;2,i
B|1;a,-1,;;;u;2
B|1;-a,,;;;v;2
B|1;a,-1,;;;u;2,x
B|1;-a,,;;;v;2
B|1;a,-1,;;;u;2
B|1;-a,,;;;v;2
B|1;a,-1,;;;u;g
B|1;-a,,;;;v;g
B|1;9,,1;;;u;2,a
B|1;-8,,;;;v;2,a
B|1;8,1,;;;u;
B|1;-8,,;;;v;
B|1;8,2,;;;u;2
B|1;-8,,;;;v;2
B|1;8,1,;;;u;2
B|1;-8,,;;;v;2
B|i;8,1,;;;u;ab,4f
B|i;-8,,;;;w;ae,4c
B|i;9,,-1;;;u;eo
B|i;-a,,;;;w;eo
B|i;9,-6,1;;;c;r,4
B|i;-8,,;;;g;m,7
B|i;9,,-1;;;c;t
B|i;-a,,;;;g;r
B|k;8,8,-b;-1,-1,-1;1,1,1;2;ay
B|k;-6,,;-1,-1,-1;1,1,1;8;d5
B|k;3,,a;-1,-1,-1;1,1,1;q;cf
B|k;-4,,-v;-1,-1,-1;1,1,1;8;
B|16;5,-3,x;;;r;a1
B|16;-2,,;;;r;a4
B|2;-1,-2,-1;,,-1;,,1;p;2,1,6
B|2;5,1,;,,-1;,,1;o;3,1
B|2;-6,-1,;,,-1;,,1;p;9,1
B|2;1,1,;,,-1;,,1;p;8
B|2;5,-1,;,,-1;,,1;o;2,1,1
B|2;-1,1,;,,-1;,,1;o;1
B|2;,-1,;,,-1;,,1;o;4
B|g;2,,;;;q;
B|2;-1,-1,;,,-1;,,1;r;2
B|2;-5,,;,,-1;,,1;r;3
B|2;4,,;,,-1;,,1;r;
B|2;-5,2,;,,-1;,,1;p;
B|2;,-2,;,,-1;,,1;r;
B|1;,-2,1;;;g;1,n
B|1;1,,;;;g;1,l
B|1;1,,;;;g;1,j
B|1;1,,;;;g;3,f
B|1;3,,;;;g;1,d
B|1;-1,,;;;g;1,d
B|1;-1,,;;;g;e
B|h;-5,,-1;;;i;2,f
B|h;8,,;;;n;7,3
B|3;-8,,-1;;;w;1,2h
B|3;1,,;;;w;1,d,2g
B|3;1,,;;;w;1,b,2r
B|3;1,,;;;w;1,9,32
B|3;1,,;;;w;1,7,1t
B|3;1,,;;;w;3,3,1k
B|3;3,,;;;w;1,9
B|3;-1,,;;;w;1,1,12
B|3;-1,,;;;w;2,1b
B|3;1,,1;;;w;1
B|3;-1,,;;;w;1
B|3;-1,,;;;w;1
B|3;-1,,;;;w;1
B|3;-1,,;;;w;1
B|3;-1,,;;;w;1
B|3;-1,,;;;w;
B|3;7,,-2;;;w;v,18
B|3;-8,,-1;;;w;j,c,16
B|1;,,-c;;;r;1,2b
B|1;1,,;;;r;1,2k
B|1;1,,;;;r;1,2t
B|1;1,,;;;r;1,32
B|1;1,,;;;r;4,1r
B|1;4,,;;;r;1,m
B|1;-1,,;;;r;1,v
B|1;-1,,;;;r;1,14
B|1;-1,,;;;r;1e
B|1;-5,,-6;;;g;1,2y,3e
B|1;1,,;;;g;1,2z,3q
B|1;1,,;;;g;1,30,3z
B|1;1,,;;;g;1,31,48
B|1;1,,;;;g;4,5t
B|1;4,,;;;g;1,2s,1u
B|1;-1,,;;;g;1,2t,26
B|1;-1,,;;;g;1,2u,2f
B|1;-1,,;;;g;2w,2o
B|3;-5,,h;;;w;d,18
B|3;8,,-1;;;w;1,c,16
B|3;,,-1;;;w;1,c
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1,9
B|3;,,-1;;;w;1,9
B|3;,,-1;;;w;1,9
B|3;,,-1;;;w;1,9
B|3;,,-1;;;w;a
B|3;-1,,c;;;w;a,1b
B|3;-6,,-1;;;w;1,1i,b
B|3;,,-1;;;w;1l,9
B|3;6,,-1;;;w;1,9,19
B|3;,,-1;;;w;a
B|3;,,-4;;;w;1,9
B|3;,,-1;;;w;1,9
B|3;,,-1;;;w;1,9
B|3;,,-1;;;w;1,9
B|3;,,-1;;;w;a
B|3;-1,,c;;;w;1,9
B|3;,,-1;;;w;1,9,10
B|3;,,-1;;;w;1,9,10
B|3;,,-1;;;w;1,9
B|3;,,-1;;;w;a
B|3;,,-4;;;w;1,9
B|3;,,-1;;;w;1,9
B|3;,,-1;;;w;1,9
B|3;,,-1;;;w;1,9
B|3;,,-1;;;w;a
B|3;-1,,c;;;w;1,9
B|3;,,-1;;;w;1,9
B|3;,,-1;;;w;1,9
B|3;,,-1;;;w;1,9
B|3;,,-1;;;w;a
B|3;,,-4;;;w;1,c
B|3;,,-1;;;w;1,c
B|3;,,-1;;;w;1,c
B|3;,,-1;;;w;1,c
B|3;,,-1;;;w;d
B|3;-1,,c;;;w;1,19
B|3;,,-1;;;w;1,19
B|3;,,-1;;;w;1,19
B|3;,,-1;;;w;1,19
B|3;,,-1;;;w;1,19
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1,16
B|3;,,-1;;;w;1,16
B|3;,,-1;;;w;1,16
B|3;,,-1;;;w;1,16
B|3;,,-1;;;w;17
B|3;-4,,c;;;w;d
B|3;8,,-1;;;w;1,c
B|3;,,-1;;;w;d
B|3;-8,,-1;;;w;1,c
B|3;,,-1;;;w;1,c
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1,9
B|3;,,-1;;;w;1,9
B|3;,,-1;;;w;1,9
B|3;,,-1;;;w;1,9
B|3;,,-1;;;w;a
B|3;1,,c;;;w;a
B|3;6,,-1;;;w;1
B|3;,,-1;;;w;
B|3;-6,,-1;;;w;1,9
B|3;,,-1;;;w;a
B|3;,,-4;;;w;1,9
B|3;,,-1;;;w;1,9
B|3;,,-1;;;w;1,9
B|3;,,-1;;;w;1,9
B|3;,,-1;;;w;a
B|3;1,,c;;;w;1,9
B|3;,,-1;;;w;1,9
B|3;,,-1;;;w;1,9
B|3;,,-1;;;w;1,9
B|3;,,-1;;;w;a
B|3;,,-4;;;w;1,9
B|3;,,-1;;;w;1,9
B|3;,,-1;;;w;1,9
B|3;,,-1;;;w;1,9
B|3;,,-1;;;w;a
B|3;1,,c;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;
B|3;,,-4;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;
B|3;5,1,-7;;;w;2,6
B|3;-8,,;;;w;2,y
B|3;7,,;;;w;2,5
B|3;-6,,;;;w;2,x
B|3;5,,;;;w;2,d
B|3;-4,,;;;w;2,15
B|3;3,,;;;w;n
B|3;-2,,;;;w;1f
B|3;5,,-1;;;w;1,1l
B|3;-1,,;;;w;1,9,1p
B|3;,,-1;;;w;1,9,1p
B|3;,,-1;;;w;1,9,1p
B|3;,,-1;;;w;1,9,1p
B|3;,,-1;;;w;a,1p
B|3;,,-5;;;w;1,9,1q
B|3;,,-1;;;w;1,9,1q
B|3;,,-1;;;w;1,9,1q
B|3;,,-1;;;w;1,9,1q
B|3;,,-1;;;w;a,1q
B|3;-1,,d;;;w;1,9,1q
B|3;,,-1;;;w;1,9,1q
B|3;,,-1;;;w;1,9,1q
B|3;,,-1;;;w;1,9,1q
B|3;,,-1;;;w;a,1q
B|3;,,-5;;;w;1,9,1r
B|3;,,-1;;;w;1,9,1r
B|3;,,-1;;;w;1,9,1r
B|3;,,-1;;;w;1,20
B|3;,,-1;;;w;21
B|3;-1,,d;;;w;1,20
B|3;,,-1;;;w;1,20
B|3;,,-1;;;w;1,20
B|3;,,-1;;;w;1,20
B|3;,,-1;;;w;21
B|3;,,-5;;;w;1,21
B|3;,,-1;;;w;1,21
B|3;,,-1;;;w;22
B|3;-5,,b;;;w;1,2d
B|3;1,,;;;w;1,9,2h
B|3;,,-1;;;w;1,9,2h
B|3;,,-1;;;w;1,9,2h
B|3;,,-1;;;w;1,9,2h
B|3;,,-1;;;w;a,2h
B|3;,,-5;;;w;1,9,2i
B|3;,,-1;;;w;1,9,2i
B|3;,,-1;;;w;1,9,2i
B|3;,,-1;;;w;1,9,2i
B|3;,,-1;;;w;a,2i
B|3;1,,d;;;w;1,9,2i
B|3;,,-1;;;w;1,9,2i
B|3;,,-1;;;w;1,9,2i
B|3;,,-1;;;w;1,9,2i
B|3;,,-1;;;w;a,2i
B|3;,,-5;;;w;1,9,2j
B|3;,,-1;;;w;1,9,2j
B|3;,,-1;;;w;1,9,2j
B|3;,,-1;;;w;1,2s
B|3;,,-1;;;w;2t
B|3;1,,d;;;w;1,2s
B|3;,,-1;;;w;1,2s
B|3;,,-1;;;w;1,2s
B|3;,,-1;;;w;1,2s
B|3;,,-1;;;w;2t
B|3;,,-5;;;w;1,2t
B|3;,,-1;;;w;1,2t
B|3;,,-1;;;w;2u,x
B|3;5,-1,b;;;w;1,d
B|3;,,-1;;;w;1,d
B|3;,,-1;;;w;1,d
B|3;,,-1;;;w;1,d
B|3;,,-1;;;w;1,d
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;b,28
B|3;-1,,d;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;b
B|3;,,-4;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;b,1w
B|3;-1,,d;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;b
B|3;,,-4;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1v
B|3;-1,,d;;;w;1,8
B|3;,,-1;;;w;1,8
B|3;,,-1;;;w;1,8
B|3;,,-1;;;w;1,8
B|3;,,-1;;;w;9
B|3;,,-4;;;w;1,b
B|3;,,-1;;;w;1,b
B|3;,,-1;;;w;1,b
B|3;,,-1;;;w;c
B|3;-1,,b;;;w;1,1b
B|3;,,-1;;;w;1,1b
B|3;,,-1;;;w;1,1b
B|3;,,-1;;;w;1,1b
B|3;,,-1;;;w;1,1b
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1,18
B|3;,,-1;;;w;1,18
B|3;,,-1;;;w;1,18
B|3;,,-1;;;w;19
B|3;-4,,b;;;w;1,d
B|3;,,-1;;;w;1,d
B|3;,,-1;;;w;1,d
B|3;,,-1;;;w;1,d
B|3;,,-1;;;w;1,d
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;b,o
B|3;1,,d;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;b
B|3;,,-4;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;b
B|3;1,,d;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;b
B|3;,,-4;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;1,a
B|3;,,-1;;;w;1
B|3;,,-1;;;w;
B|3;1,,d;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;
B|3;,,-4;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;1
B|3;,,-1;;;w;
B|3;3,,-3;;;w;1,b
B|3;1,,;;;w;1,8
B|3;1,,;;;w;2,4
B|3;-8,,;;;w;2,4
B|1;9,,;;;c;2
B|1;-a,,;;;d;2
B|i;a,,-1;;;o;2,6
B|i;-a,,;;;r;2,6
B|1;9,,;;;r;2
B|1;-8,,;;;r;2
B|1;7,,;;;r;2
B|1;-6,,;;;r;2
B|1;5,,;;;r;
B|1;-4,,;;;r;
B|1;7,1,;;;o;2
B|1;-a,,;;;p;2
B|1;a,1,;;;o;2
B|1;-a,,;;;p;2
B|1;a,1,;;;o;2
B|1;-a,,;;;p;2
B|1;a,1,;;;o;2
B|1;-a,,;;;p;2
B|1;a,1,;;;o;
B|1;-a,,;;;p;
B|1;b,-1,1;;;o;2
B|1;-c,,;;;p;2
B|1;c,-1,;;;o;2
B|1;-c,,;;;p;2
B|1;c,-1,;;;o;
B|1;-c,,;;;p;
B|3;5,2,e;;;w;1
B|3;1,,;;;w;2
B|3;-1,-2,-b;;;w;
B|3;2,2,b;;;w;
B|1;2,2,n;;;w;1,48
B|1;-1,,;;;w;1,49
B|1;-1,,;;;w;1,4a
B|1;-1,,;;;w;3,48
B|1;-3,,;;;w;1,43
B|1;1,,;;;w;1,44
B|1;1,,;;;w;46
B|3;-3,,-j;;;w;1,g,2b
B|3;,,1;;;w;1,g
B|3;,,1;;;w;h
B|0;5,-4,6;;;v;
B|3;-5,4,-3;;;w;1,h,27
B|3;,,1;;;w;1,h
B|3;,,1;;;w;1,2p
B|3;,,1;;;w;i,29
B|3;8,,-o;;;w;
B|3;-8,,q;;;w;1,h,27
B|3;,,1;;;w;i,1r
B|0;8,,1;;;u;i,1p,2
B|3;-8,,1;;;w;i,1p,2
B|3;8,,1;;;w;1,26,j
B|3;,,1;;;w;29,h
B|3;-8,,1;;;w;i,1p
B|3;1,,-d;;;w;3,g
B|3;,,-3;;;w;1
B|3;,,1;;;w;1
B|3;,,1;;;w;
B|3;7,,-3;;;w;1o
B|3;,,5;;;w;1r
B|3;-7,,1;;;w;1,e
B|3;,,1;;;w;f,1u
B|0;6,,1;;;j;1q,h,2,e
B|3;-6,,1;;;w;f,1s
B|3;7,,1;;;w;1p,2
B|3;-7,,1;;;w;1,e
B|3;,,1;;;w;f,1u
B|3;6,,1;;;w;f,1s,2
B|3;-6,,1;;;w;1,e,1s
B|3;,,1;;;w;1,1p
B|3;,,1;;;w;1,1p
B|3;,,1;;;w;1,e
B|3;,,1;;;w;f,2o
B|3;1,,-e;;;w;1,2m
B|3;,,1;;;w;1,d
B|3;,,1;;;w;1,2m
B|3;,,1;;;w;1,d
B|3;,,1;;;w;1,e,1e
B|3;,,1;;;w;1,e
B|3;,,1;;;w;1,e
B|3;,,1;;;w;1,e
B|3;,,1;;;w;f,1u
B|3;4,,1;;;w;27,2,e
B|3;-4,,1;;;w;f,1s
B|2;7,-1,2;-1,,;1,,;5;1
B|2;,,-1;-1,,;1,,;5;
B|3;-7,1,2;;;w;1,e
B|3;,,1;;;w;f,2b
B|3;1,,-d;;;w;28,1,1
B|3;2,,;;;w;f,1e,f
B|3;-2,,2;;;w;2,e,1s
B|17;1,5,-d;,-2,;,3,1;w;4a,1
B|3;-1,-5,e;;;w;1,e
B|3;,,1;;;w;1,e
B|3;,,1;;;w;1,e
B|3;,,1;;;w;1,e
B|3;,,1;;;w;1,e
B|3;,,1;;;w;1,e,1e
B|3;,,1;;;w;f,1
B|3;1,,2;;;w;1,g,1r
B|3;,-1,;;;w;28
B|3;-1,1,1;;;w;1,e
B|3;,,1;;;w;f,1y
B|3;1,,-e;;;w;1t,1,1b
B|3;1,,2;;;w;1,1e,g
B|3;-1,,;;;w;1,1r,1
B|3;,,1;;;w;1,1s
B|3;,,1;;;w;1,1s
B|3;,,1;;;w;1,1s
B|3;,,1;;;w;1,1s
B|3;,,1;;;w;1,1s
B|3;,,1;;;w;1,1s
B|3;,,1;;;w;1,1s
B|3;,,1;;;w;1t,1
B|3;-1,,1;;;w;1t
B|3;2,,;;;w;1r,1
B|3;-1,,2;;;w;1,1s
B|0;,,1;;;u;1t,7
B|3;4,,-h;;;w;1,g
B|3;,,1;;;w;1,g
B|3;,,1;;;w;h
B|0;-2,-3,6;;;j;
B|3;2,3,-3;;;w;1,h
B|3;,,1;;;w;1,h
B|3;,,1;;;w;1
B|3;,,1;;;w;i
B|3;-8,,-o;;;w;
B|3;8,,q;;;w;1,h
B|3;,,1;;;w;i
B|0;-8,,1;;;v;i
B|3;8,,1;;;w;i
B|3;-8,,1;;;w;1
B|3;,,1;;;w;
B|3;8,,1;;;w;i
B|3;-1,,-d;;;w;3,g
B|3;,,-3;;;w;1
B|3;,,1;;;w;1
B|3;,,1;;;w;
B|3;-7,,-3;;;w;
B|3;,,5;;;w;
B|3;7,,1;;;w;1,e
B|3;,,1;;;w;f
B|0;-6,,1;;;i;
B|3;6,,1;;;w;f
B|3;-7,,1;;;w;
B|3;7,,1;;;w;1,e
B|3;,,1;;;w;f
B|3;-6,,1;;;w;f
B|3;6,,1;;;w;1,e
B|3;,,1;;;w;1
B|3;,,1;;;w;1
B|3;,,1;;;w;1,e
B|3;,,1;;;w;f,h
B|3;-1,,-e;;;w;1
B|3;,,1;;;w;1
B|3;,,1;;;w;1
B|3;,,1;;;w;1,e
B|3;,,1;;;w;1,e
B|3;,,1;;;w;1,e
B|3;,,1;;;w;1,e
B|3;,,1;;;w;1,e
B|3;,,1;;;w;f
B|3;-4,,1;;;w;
B|3;4,,1;;;w;f
B|2;-7,-1,2;-1,,;1,,;b;1
B|2;,,-1;-1,,;1,,;b;
B|3;7,1,2;;;w;1,e
B|3;,,1;;;w;f,4
B|3;-3,,-e;;;w;
B|3;1,,1;;;w;
B|3;-1,,1;;;w;
B|3;2,,1;;;w;1
B|3;,,1;;;w;1
B|3;,,1;;;w;1
B|3;,,1;;;w;1
B|3;,,1;;;w;1
B|3;,,1;;;w;1
B|3;,,1;;;w;1
B|3;,,1;;;w;
B|3;-1,,1;;;w;1
B|3;,-1,;;;w;
B|3;1,1,2;;;w;1
B|3;,,1;;;w;6
B|3;-4,,1;;;w;2,6
B|3;6,,;;;w;2,4
B|3;-5,,;;;w;2
B|3;4,,;;;w;2
B|3;-3,,;;;w;2
B|3;2,,;;;w;1
B|3;-1,,;;;w;
B|h;4,,;;;r;
B|h;-8,,;;;o;
B|3;3,1,-r;;;w;7,c,1p
B|3;2,,;;;w;5,d,1o
B|1;2,,7;;;u;6,h
B|1;-6,,;;;v;8,f
B|1;,,-7;;;p;1u,7,3
B|1;6,,;;;o;t,16,3
B|1;-2,1,;;;n;4,2,1a
B|1;-2,,;;;n;2,1,10
B|i;4,,7;;;u;o,4
B|1;-5,,-7;;;n;v,u,a
B|1;2,,;;;n;9,x
B|i;-3,,7;;;w;h,18
B|1;5,,-7;;;n;m,u,f
B|18;1,-1,3;;;2;2,1,n
B|18;-6,,;;;8;6,1,1i
B|18;6,,1;;;2;2,l
B|18;,,-2;;;2;b,1d
B|18;,,3;;;2;8,c
B|3;-3,-1,4;;;w;
B|y;,1,-9;;;q;
B|18;-3,,4;;;8;2,1g
B|18;,,-2;;;8;a,1a
B|18;,,3;;;8;4,1b
B|3;2,-1,5;;;w;
B|3;1,,1;;;w;
B|19;3,1,-5;;;3;b
B|1a;-6,,;;;9;1a
B|1;6,1,-4;;;i;8,4,q
B|1;-5,,5;;;w;1,g
B|1;1,,;;;w;1,l
B|1;1,,;;;w;3,o
B|1;-3,,-5;;;j;a,u,4
B|1;5,,5;;;w;1,10
B|1;-1,,;;;w;u
B|i;2,,-7;;;i;1
B|1;,,1;;;i;t,c
B|1;,,5;;;i;1,w
B|1;,,-1;;;i;1,u
B|1;,,-1;;;i;1,s
B|1;,,-1;;;i;r
B|3;-5,,-2;;;w;1,5,p
B|3;,,1;;;w;1,5
B|3;,,1;;;w;1,5,r
B|3;,,1;;;w;1,5,p
B|3;,,1;;;w;1,5,n
B|3;,,1;;;w;6,l
B|3;1,,-5;;;w;1,5
B|3;,,1;;;w;1,5
B|3;,,1;;;w;1,5
B|3;,,1;;;w;1,5
B|3;,,1;;;w;1,5
B|3;,,1;;;w;6
B|3;1,,-5;;;w;1,5
B|3;,,1;;;w;1,5
B|3;,,1;;;w;1,5
B|3;,,1;;;w;1,5
B|3;,,1;;;w;1,5
B|3;,,1;;;w;6
B|3;1,,-5;;;w;1,5
B|3;,,1;;;w;1,5
B|3;,,1;;;w;1,5
B|3;,,1;;;w;1,5
B|3;,,1;;;w;1,5
B|3;,,1;;;w;6
B|3;1,,-5;;;w;1
B|3;,,1;;;w;1
B|3;,,1;;;w;1
B|3;,,1;;;w;1
B|3;,,1;;;w;1
B|3;,,1;;;w;
B|i;-5,,-6;;;n;1
B|1;,,1;;;j;6
B|1;,,5;;;j;1
B|1;,,-1;;;j;1
B|1;,,-1;;;j;1
B|1;,,-1;;;j;
B|1a;6,-1,-2;;;3;
B|19;-6,,;;;9;
B|s;1,,7;;1,,;8;
B|18;4,,-8;;;w;
B|18;-4,,;;;w;
E|2319";
string stockForecast = "";
StringBuilder stockForecastNext = new StringBuilder();
int[] stockForecastJobs;
int stockForecastAt, stockForecastJob = -2;
double stockForecastTime = -99;
bool stockForecastReady;
void StockForecastTick()
{
if(stockForecastJobs == null) {
if(stockForecastReady && stockForecastJob == _f && _e-stockForecastTime < 3) return;
stockForecastJobs = _o.ToArray(); stockForecastAt = 0; stockForecastJob = _f;
stockForecastNext.Clear();
}
while(stockForecastAt < stockForecastJobs.Length && stockForecastNext.Length < 50000 && WorkBudget) {
int id = stockForecastJobs[stockForecastAt++];
if(id == stockForecastJob || !LayerPending(id) || _a[id].S == St.Wrong) continue;
if(stockForecastNext.Length > 0) stockForecastNext.Append(';');
LayerRecipe(stockForecastNext,_a[id]);
}
if(stockForecastAt < stockForecastJobs.Length && stockForecastNext.Length < 50000) return;
stockForecast = stockForecastNext.ToString(); stockForecastReady = true;
stockForecastJobs = null; stockForecastTime = _e;
}
IMyBroadcastListener supplyRequests;
void StockListen()
{
if(supplyRequests==null)supplyRequests=IGC.RegisterBroadcastListener(Channel+".cargo");
for(int n=0;n<16 && supplyRequests.HasPendingMessage;n++) {
var m=supplyRequests.AcceptMessage();
if(!(m.Data is MyTuple<long,long,int,int,string>))continue;
var d=(MyTuple<long,long,int,int,string>)m.Data;
if(d.Item1!=Me.EntityId || d.Item4<0 || d.Item4>=_a.Count ||
d.Item4!=_f && d.Item4!=layerJob || d.Item5==null || !d.Item5.StartsWith("1;"))continue;
IGC.SendBroadcastMessage(Channel+".cargo.reply",new MyTuple<long,long,int,int,int>(m.Source,d.Item2,d.Item3,0,d.Item4));
}
}
void PathListen()
{
var input=IGC.UnicastListener;
for(int count=0;count<4 && input.HasPendingMessage;count++)
{
var m=input.AcceptMessage();
if(m.Tag!=Channel+".path" || !(m.Data is MyTuple<long,int,Vector3D,Vector3D,Vector3D>))continue;
var p=(MyTuple<long,int,Vector3D,Vector3D,Vector3D>)m.Data;
int answer=0;
if(_c!=null && _h.Length==0 && p.Item2==_f && _f>=0)answer=PathCells(p.Item3,p.Item4,p.Item5);
IGC.SendUnicastMessage(m.Source,Channel+".pathok",new MyTuple<long,int,int>(p.Item1,p.Item2,answer));
}
}
int PathCells(Vector3D from, Vector3D to, Vector3D half)
{
if(!PathFinite(from)||!PathFinite(to)||!PathFinite(half)||half.X<=0||half.Y<=0||half.Z<=0||half.AbsMax()>20||Vector3D.Distance(from,to)>60)return 0;
Vector3D lo=(Vector3D.Min(from,to)-half)/2.5-new Vector3D(0.5), hi=(Vector3D.Max(from,to)+half)/2.5+new Vector3D(0.5);
Vector3I min=Vector3I.Max(_c.Min,new Vector3I((int)Math.Ceiling(lo.X),(int)Math.Ceiling(lo.Y),(int)Math.Ceiling(lo.Z)));
Vector3I max=Vector3I.Min(_c.Max,new Vector3I((int)Math.Floor(hi.X),(int)Math.Floor(hi.Y),(int)Math.Floor(hi.Z)));
if(min.X>max.X||min.Y>max.Y||min.Z>max.Z)return 1;
Vector3I size=max-min+Vector3I.One;
if((double)size.X*size.Y*size.Z>512)return 0;
Vector3D delta=to-from, radius=half+new Vector3D(1.25);
for(int x=min.X;x<=max.X;x++)for(int y=min.Y;y<=max.Y;y++)for(int z=min.Z;z<=max.Z;z++)
{
if(!WorkBudget)return 0;
var cell=new Vector3I(x,y,z); if(!_c.CubeExists(cell))continue;
Vector3D center=(Vector3D)cell*2.5;
double enter=0,exit=1;bool overlap=true;
for(int axis=0;axis<3;axis++)
{
double a=from.GetDim(axis)-center.GetDim(axis),v=delta.GetDim(axis),r=radius.GetDim(axis);
if(Math.Abs(v)<1e-8) { if(Math.Abs(a)>=r-1e-6) { overlap=false;break; } continue; }
double t0=(-r-a)/v,t1=(r-a)/v;if(t0>t1){double swap=t0;t0=t1;t1=swap;}
enter=Math.Max(enter,t0);exit=Math.Min(exit,t1);if(enter>=exit-1e-8){overlap=false;break;}
}
if(overlap)return -1;
}
return 1;
}
bool PathFinite(Vector3D p) { return !double.IsNaN(p.X+p.Y+p.Z)&&!double.IsInfinity(p.X+p.Y+p.Z)&&p.AbsMax()<1e7; }
