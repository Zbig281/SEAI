// SEAI STACJA DRUKOWANIA 1.0 / jedna spawarka / WDL1 i kompaktowe WDL2
// Custom Data: cala lista MAS_MobileBase.blocks.txt. Wczytaj ten sam blueprint w projektorze.
// Argument reset: zapomnij zgloszenia niedospawanych blokow. Start/stop na PB SPAWARKI.
// ------- CONFIG -------
const string Channel = "SpeedyWelder";  // the same text as in the script of the drone
const float AntennaRange = 2000;       // m, set on every start and recompile
const float BeaconRange = 1000;        // m, if the station has one; 0 = beacon off
const int ListRowsPerRun = 100; // gorny limit wierszy listy na przebieg
const int BlocksPerRun = 60;           // blocks checked in one run
const int Clear = 1;                   // free cells on every side of the way of the drone, which is one cell wide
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
public void Save() { if (listLoading || _R.Length > 0) return; Storage = _q + _a.Count + "|" + string.Join(",", _k) + "|" + string.Join(",", _l) + "|" + _B; }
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
if (argument != null && argument.Trim().ToLower() == "reset") { _k.Clear(); _l.Clear(); Save(); }
Listen();
_h = _R;
if (_h.Length == 0) _h = FindProjector();
if (_h.Length == 0)
{
if (_b >= 0 && _b < _a.Count) Scan();
else if (_b < 0) { _b = 0; _y = _s = _V = _W = 0; _U = _d.RemainingBlocks; }
else if (_b == _a.Count) { Compare(); _b++; }
else if (_b == _a.Count + 1) { if (_j || _s == 0) { if (Sort()) _b++; } else { _n.Clear(); _b++; } }
else Pick();
Send();
}
else { _b = -1; _g = _j = false; _m = 0; _p = -1; }
if (_e - _ac >= 1 || _h != _ad || !string.IsNullOrWhiteSpace(argument)) { _ac = _e; _ad = _h; Show(); }
Echo(_ae);
Echo("\nCzas " + Runtime.LastRunTimeMs.ToString("0.00") + " ms, instr. " + Runtime.CurrentInstructionCount);
Runtime.UpdateFrequency = placeAt < 0 && _e - _A > 90 && (_g || _h.Length > 0) ? UpdateFrequency.Update100 : UpdateFrequency.Update10;
}
double _ac = -99;
string _ae = "", _ad = "";
bool WorkBudget { get { return Runtime.CurrentInstructionCount < Runtime.MaxInstructionCount / 2; } }
bool listLoading;
string[] listLines;
int listLine, listCount, listEnd = -1, listCheck;
bool compactList;
void BeginList()
{
if (string.IsNullOrWhiteSpace(Me.CustomData)) { _R = "BRAK LISTY: wklej liste blokow do Custom Data i kliknij Recompile"; return; }
listLines = Me.CustomData.Split('\n'); listLoading = true;
}
void ReadListStep()
{
try
{
for (int n = 0; n < ListRowsPerRun && WorkBudget && listLine < listLines.Length; n++, listLine++)
{
var f = listLines[listLine].Trim().Split('|');
if (f[0].Length == 0) continue;
if (f[0] == "WDL1" || f[0] == "WDL2")
{
if (listCount != 0 || f.Length != 4) throw new Exception("naglowek");
compactList = f[0] == "WDL2"; _q = f[1]; _D = f[2] == "Large"; listCount = int.Parse(f[3]);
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
var q = f[1].Split(';'); Vector3I p = Vec(q[1]);
_a.Add(new Block { K = _Q[int.Parse(q[0])], P = p,
Lo = compactList && q[2].Length == 0 ? p : Vec(q[2]), Hi = compactList && q[3].Length == 0 ? p : Vec(q[3]),
Near = Ints(q[5]), Look = Way(q[4], 0), Head = Way(q[4], 1) });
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
if (Vector3I.Min(b.Lo, b.Hi) != b.Lo || Vector3I.Dot(b.Look, b.Head) != 0) throw new Exception("geometria");
for (int j = 0; j < b.Near.Length; j++) if (b.Near[j] < 0 || b.Near[j] >= listCount) throw new Exception("sasiad");
}
if (listCheck < _a.Count) return;
listLoading = false;
var a = (Storage ?? "").Split('|');
if (a.Length == 4 && a[0] == _q + _a.Count) { Marks(a[1], _k, 1); Marks(a[2], _l, 6); int.TryParse(a[3], out _B); }
}
catch (Exception e) { listLoading = false; _R = "LISTA USZKODZONA: " + e.Message; }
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
St was = b.S;
SetState(_b, Look(b));
if (_g && was == St.Missing && b.S == St.There && _e - _Y < 10 && _k.Add(_b)) Save();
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
for (int received = 0; received < 32 && _N.HasPendingMessage; received++)
{
var m = _N.AcceptMessage();
if (!(m.Data is MyTuple<int, int, int>)) continue;
var d = (MyTuple<int, int, int>)m.Data;
_A = _e;
_Z = d.Item2 == 1 ? d.Item1 : -1;
if (d.Item2 == 1) _Y = _e;
if (d.Item3 == _B) continue;
_B = d.Item3;
if (d.Item2 == 9) { _k.Clear(); _l.Clear(); }
if (d.Item1 >= 0 && d.Item1 < _a.Count)
{
if (d.Item2 == 1) _k.Add(d.Item1);
else if (d.Item2 == 2) _k.Remove(d.Item1);
else if (d.Item2 == 3 && d.Item1 == _f) for (int n = 0; n < 6; n++) if (Dirs[n] == _P) _l.Add(d.Item1 * 6 + n);
}
Save();
}
}
bool Busy { get { return _f >= 0 && _Z == _f && _e - _A < 10; } }
void Send()
{
if (!Busy)
{
_f = _g && (_j || _I) ? _p : -1;
_aa = _X; _P = _L;
}
if (_e - _O < 0.3) return;
if (_f >= 0) SetState(_f, Look(_a[_f]));
var sb = new StringBuilder("W1|");
int left = _a.Count - totalThere; bool rest = totalUnfinished > 0 || _k.Count > 0;
sb.Append(left).Append('|').Append(_a.Count).Append('|').Append(_g && _j && left == 0 && !rest ? 1 : 0).Append('|');
sb.Append(_m > 2 ? "lista nie pasuje do projektora" : !_g || !_j && !_I ? "stacja sprawdza bloki" : _v > 0 ? "do zespawania recznie: " + _z : "").Append('|');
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
for (int i = 0, n = 0; i < _o.Count && n < 40; i++)
if (_o[i] != _f && _a[_o[i]].S == St.Missing) { if (n++ > 0) sb.Append(';'); Recipe(sb, _a[_o[i]]); }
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
bool Sort()
{
if (sortAt < 0)
{
_n.Clear(); _o.Clear(); sortedWork.Clear(); sortedMissing.Clear();
_J = _w = _K = sortCopy = 0; _M = ""; sortAt = 0; sortDirty = false;
}
for (int n = 0; n < ListRowsPerRun && WorkBudget && sortAt < _a.Count; n++, sortAt++)
{
int i = sortAt; var b = _a[i];
if (b.S == St.Done && _k.Remove(i)) sortDirty = true;
if (Undone(i)) { sortedWork.Add(Rank(i), i); continue; }
if (b.S != St.Missing) continue;
double rank = Rank(i); sortedMissing.Add(rank, i);
if (_s == 0 && b.Start || Hangs(b)) { sortedWork.Add(rank, i); _K++; }
}
if (sortAt < _a.Count) return false;
for (int n = 0; n < ListRowsPerRun && WorkBudget && sortCopy < Math.Max(sortedWork.Count, sortedMissing.Count); n++, sortCopy++)
{
if (sortCopy < sortedWork.Count) _n.Add(sortedWork.Values[sortCopy]);
if (sortCopy < sortedMissing.Count) _o.Add(sortedMissing.Values[sortCopy]);
}
if (sortCopy < Math.Max(sortedWork.Count, sortedMissing.Count)) return false;
sortAt = -1; if (sortDirty) Save(); return true;
}
void SetState(int i, St state)
{
St old = _a[i].S;
if (old == state) return;
if (old != St.Missing && old != St.Wrong) totalThere--;
if (old == St.Unfinished) totalUnfinished--;
if (old == St.Wrong) totalWrong--;
_a[i].S = state;
if (state != St.Missing && state != St.Wrong) totalThere++;
if (state == St.Unfinished) totalUnfinished++;
if (state == St.Wrong) totalWrong++;
}

double Rank(int i)
{
var b = _a[i];
if (b.S != St.Missing) return i - 1e6;
if (b.Turn >= 0) return b.Turn;
if (_r == int.MinValue) return i;
int l = Math.Max(Math.Abs(b.Min[_i] - _r), Math.Abs(b.Max[_i] - _r));
return l * 1000 + i * 0.001;
}
void Pick()
{
if (_J >= _n.Count) { _p = -1; _v = _w; _z = _M; _b = -1; return; }
int i = _n[_J++];
Vector3I cell, dir;
if (Way(i, out cell, out dir)) { _p = i; _X = cell; _L = dir; _v = 0; _z = ""; _b = -1; return; }
_w++;
if (_w < 4) _M += (_w > 1 ? ", " : "") + Name(_a[i]);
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
for (int j = 0; j < b.Near.Length; j++) { var s = _a[b.Near[j]].S; if (s != St.Missing && s != St.Wrong) return true; }
return false;
}
bool Free(Vector3I c, int d, bool hole)
{
Vector3I f = Dirs[d], r = Dirs[(d + 2) % 6], u = Dirs[(d + 4) % 6], lo = _c.Min - 1, hi = _c.Max + 1;
if (hole) { c += f; if (_c.CubeExists(c)) return false; }
for (c += f; c.IsInsideInclusiveEnd(lo, hi); c += f)
for (int i = -Clear; i <= Clear; i++)
for (int j = -Clear; j <= Clear; j++) if (_c.CubeExists(c + r * i + u * j)) return false;
return true;
}
string Name(Block b) { return b.K.Sub.Length > 0 ? b.K.Sub : b.K.Type; }
void Show()
{
var sb = new StringBuilder("STACJA BUDOWY");
if (_q.Length > 0) sb.Append(": ").Append(_q);
sb.Append('\n');
if (_h.Length > 0) sb.Append(_h);
else if (!_g) sb.Append("sprawdzam bloki...");
else
{
int there = totalThere, un = totalUnfinished, wrong = totalWrong;
sb.Append(_m > 2 ? "LISTA NIE PASUJE, nie buduj" : there == 0 ? "lista wczytana, postaw pierwszy blok" : !_j ? "sprawdzam liste..." : there == _a.Count ? (un > 0 ? "WSZYSTKO STOI, sa niedospawane" : "GOTOWE") : "LISTA OK");
sb.Append("\nStoi ").Append(there).Append(" z ").Append(_a.Count).Append(", projektor: brakuje ").Append(_d.RemainingBlocks);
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
