// SEAI / PROJEKTOR SMALL 1.3.0 / MAS.Koparka / pa0l0s, MIT
// ------- CONFIG -------
        const string Channel = "SpeedyWelder";  // the same text as in the script of the drone


        static readonly bool SkipMissingAssemblers = false; // limit serwera: pomin brakujace/zastapione assemblery; istniejace dokonczy
        const int BlocksPerRun = 40;           // blocks checked in one run
        const int Clear = 2;                   // 2 cells each side + centre = 2.5 m, measured S.Spawarka hull; NO extra margin
        static readonly bool UseEmbeddedBlueprint = true; // MAS.Koparka: 291 blocks on main Small grid
const int ListRowsPerRun = 32;
const int CorridorCellsPerRun = 240; // praca rozlozona na ticki PB
// ----------------------

        class Kind { public string Type, Sub; public int[] Part, Count; public int Critical; }
        class Block
        {
            public Kind K;
            public Vector3I P, Lo, Hi;         // as in the list
            public Vector3I Pos, Min, Max;     // in the grid of the station
            public int[] Near;                 // blocks it can hang on
            public St S; public bool Skipped;
            public Vector3I Look, Front;       // where its front points: in the list, in the grid
            public Vector3I Head, Up;          // the same for its top
            public bool Start;                 // it stands at the station itself
            public int Turn = -1;              // its number in the plan of building, -1 = no plan
            public Vector3I PlanCell, PlanDir; // as in the list: where to weld it and from which side
            public Vector3I Cell, Dir;         // the same in the grid of the station
        }
        enum St { Missing, There, Unfinished, Done, Wrong }     // There = armour and conveyors: the game does not say whether they are welded up

        readonly List<Block> _blocks = new List<Block>();
        readonly List<Kind> _kinds = new List<Kind>();
        string[] _parts = new string[0];
        string _name = "", _listErr = "";
        bool _large;
        int _planned;                          // blocks in the plan of building

        readonly Dictionary<Vector3I, int> _cells = new Dictionary<Vector3I, int>();   // cell of the grid -> block of the list
        readonly List<IMyProjector> _projs = new List<IMyProjector>();
        IMyProjector _proj;
        IMyCubeGrid _grid;
        Vector3I _shipLo, _shipHi;             // the whole ship
        Vector3I _off, _rot, _at;              // the projector as it was when the cells were counted
        string _err = "";
        int _axis, _startLayer;                // built in layers along the longest side of the ship, away from the station

        int _scan = -1, _left0;                // next block to check, -1 = start again
        int _missing, _there, _unfinished, _wrong, _bad;
        bool _full;                            // the whole ship has been checked once
        bool _match, _none;                    // the list agrees with the projector; nothing of the ship stands yet
        readonly List<int> _todo = new List<int>();   // blocks that can be placed or finished now, best first
        readonly List<int> _soon = new List<int>();   // all missing blocks in the order of building: what the drone should take along
        int _try;                              // next one to look for a way to
        int _next = -1, _noWay, _nextNoWay, _canPlace;
        Vector3I _nextCell, _nextDir;
        string _noWayText = "", _noWayNew = "";

        static readonly Vector3I[] Dirs = { new Vector3I(1, 0, 0), new Vector3I(-1, 0, 0), new Vector3I(0, 1, 0), new Vector3I(0, -1, 0), new Vector3I(0, 0, 1), new Vector3I(0, 0, -1) };
        static readonly string[] DirNames = { "Right", "Left", "Up", "Down", "Backward", "Forward" };     // of Dirs, in the list

        // The drone and what it works on
        readonly IMyBroadcastListener _in;
        double _t, _heardT = -99, _sentT = -99, _weldT = -99;
        int _job = -1, _busy = -1;             // block given to the drone; the one it is at now
        int _serial;                           // last report of the drone that was counted
        long _who;                             // programmable block of the drone that builds, 0 = none: one at a time, the others wait in their ports
        double _whoT, _workT = -99;            // when it was heard; when it said that it is at work
        const double WhoKeeps = 60;            // s of silence after which another drone may take over
        Vector3I _jobCell, _jobDir;
        string _sent = "";
        readonly HashSet<int> _open = new HashSet<int>();     // armour begun by the drone and not reported as finished: the game does not tell
        readonly HashSet<int> _ban = new HashSet<int>();      // block * 6 + side: the drone failed there
        readonly Dictionary<string, int> _need = new Dictionary<string, int>();

        public Program()
        {
            Runtime.UpdateFrequency = UpdateFrequency.Update10;
            _in = IGC.RegisterBroadcastListener(Channel + ".weld");
            _poseIn = IGC.RegisterBroadcastListener(Channel + ".pose2");
_listLines = (UseEmbeddedBlueprint ? EmbeddedBlueprint : WithoutGps(Me.CustomData)).Split('\n');


            
        }

        void Marks(string s, HashSet<int> to, int per)
        {
            var f = s.Split(','); int k;
            for (int i = 0; i < f.Length; i++) if (int.TryParse(f[i], out k) && k >= 0 && k < _blocks.Count * per) to.Add(k);
        }

        public void Save() { if (_loading) return; Storage = "SEAI2R|" + _name + _blocks.Count + "|" + string.Join(",", _open) + "|" + string.Join(",", _ban) + "|" + _serial + "|" + _who + "|" + _session; }

        public void Main(string argument, UpdateType updateSource)
        {
            _t += Runtime.TimeSinceLastRun.TotalSeconds;
            if ((argument ?? "").Trim().Equals("gps", StringComparison.OrdinalIgnoreCase)) _gpsRequested=true;
            if (argument != null && argument.Trim().ToLower() == "reset") { ClearDeferred(); _open.Clear(); _ban.Clear(); _job = _next = -1; CancelSelection(); _retry = -1; _selectBlock = _supportFocus = -1; _supportRejected.Clear(); _scan = -1; Save(); }
            if (_loading) { LoadStep(); DisplayTick();  Echo("STACJA KOPARKA 1.3.0 / WCZYTUJE MAS.Koparka " + _blocks.Count + "/291"); return; }
            ListenPose();
            _err = _listErr;
            if (_err.Length == 0) _err = FindProjector();
            Listen();
            if (_err.Length == 0)
            {
                if (_placeIndex >= 0) { PlaceStep(); DisplayTick();  Echo("STACJA KOPARKA 1.3.0 / USTAWIAM LISTE " + Math.Max(0, _placeIndex) + "/" + _blocks.Count); return; }
                if (_scan >= 0 && _scan < _blocks.Count) Scan();
                else if (_scan < 0) { _laneCache.Clear(); _scan = 0; _missing = _there = _unfinished = _wrong = _skipCount = _skipMissing = 0; _left0 = _proj.RemainingBlocks; }
                else if (_scan == _blocks.Count) { Compare(); _scan++; }
                else if (_scan == _blocks.Count + 1) { if (_match || _there == 0) Sort(); else _todo.Clear(); _scan = -1; }
                if (_sortIndex >= 0) SortStep();
                NeighboursStep();
                StationMotion();
                if (_nearAt >= _nearBlocks.Count && !_stationMoving && _full && (_match || _none)) Pick();
                Send();
                GpsTick();
            }
            else { _scan = -1; _full = _match = false; _bad = 0; _next = -1; }
            // The text once a second; in between the same again, the game clears the panel before each run.
            if (_t - _showT >= 1 || _err != _shownErr || !string.IsNullOrWhiteSpace(argument)) { _showT = _t; _shownErr = _err; Show(); }
            
            DisplayTick();
            Echo(_panel);

            Echo("\nCzas " + Runtime.LastRunTimeMs.ToString("0.00") + " ms, instr. " + Runtime.CurrentInstructionCount);
            // Nobody works here: slowly. The drone says so once a second when it welds.
            Runtime.UpdateFrequency = _t - _heardT > 90 && (_full || _err.Length > 0) ? UpdateFrequency.Update100 : UpdateFrequency.Update10;
        }
        double _showT = -99;
        string _panel = "", _shownErr = "";

        // ---------- list ----------



        // "Forward Up": front and top of a block.
        Vector3I Way(string s, int i) { int d = compactList ? s[i] - '0' : Array.IndexOf(DirNames, s.Split(' ')[i]); if (d < 0 || d > 5) throw new Exception("orientacja"); return Dirs[d]; }

        Vector3I Vec(string s) { var a = Ints(s); return new Vector3I(a[0], a[1], a[2]); }

        int[] Ints(string s)
        {
            if (s.Length == 0) return new int[0];
            var f = s.Split(',');
            var a = new int[f.Length];
            for (int i = 0; i < a.Length; i++) a[i] = int.Parse(f[i]);
            return a;
        }

        // ---------- projector ----------

        // The printer frame is the projector grid. Never follow a connector or
        // a second mechanical joint. Check the live attachment even on a cache hit.
        readonly List<IMyMotorStator> _heads = new List<IMyMotorStator>();
        double _retryFind;

        bool PrinterGrid(IMyCubeGrid grid)
        {
            if (grid == null || grid.GridSizeEnum != VRage.Game.MyCubeSize.Small) return false;
            var home = Me.CubeGrid;
            if (grid == home) return true;
            if (home.GridSizeEnum != VRage.Game.MyCubeSize.Large) return false;
            for (int i = 0; i < _heads.Count; i++)
            {
                var r = _heads[i];
                if (r != null && !r.Closed && r.CubeGrid == home && r.IsAttached && r.TopGrid == grid) return true;
            }
            return false;
        }

        // Stop the previous task without reading a detached head. Only a fresh
        // placement and motion check can supply a new work order.
        void HoldProjection()
        {
            if (_sent.Length != 0)
            {
                string[] f = _sent.Split('|');
                f[3] = "0"; f[4] = "ZMIANA PROJEKCJI"; f[7] = f[8] = ""; f[11] = "1";
                IGC.SendBroadcastMessage(Channel + ".job", new MyTuple<MatrixD, string>(_lastStation, string.Join("|", f)));
                _sent = ""; _sentT = -99;
            }
            _stationMoving = true; _motionKnown = false;
            _proj = null; _grid = null; _configureAfterPlace = false;
            _job = _next = _busy = _placeIndex = _scan = _sortIndex = -1;
            _full = _match = false; _bad = 0; CancelSelection();
        }

        string FindProjector()
        {
            if (_large) return "WYMAGANY PLAN SMALL";
            bool viaRotor = Me.CubeGrid.GridSizeEnum == VRage.Game.MyCubeSize.Large;
            if (_proj == null && _t >= _retryFind)
            {
                _retryFind = _t + 3;
                _heads.Clear();
                if (viaRotor) GridTerminalSystem.GetBlocksOfType(_heads, r => r != null && !r.Closed && r.CubeGrid == Me.CubeGrid);
                GridTerminalSystem.GetBlocksOfType(_projs, b => b != null && !b.Closed && PrinterGrid(b.CubeGrid));
            }
            IMyProjector p = null, any = null;
            for (int i = 0; i < _projs.Count; i++)
            {
                var q = _projs[i];
                if (q == null || q.Closed || !PrinterGrid(q.CubeGrid)) continue;
                if (!q.CustomName.Contains("[SEAI] KOPARKA") && !q.CustomName.Contains("[SEAI] PEGASUS")) continue;
                any = q;
                if (!q.IsFunctional || !q.IsWorking || !q.IsProjecting || q.TotalBlocks != _blocks.Count) continue;
                if (p != null && p != q)
                {
                    if (_proj != null) HoldProjection();
                    return "DWA PROJEKTORY KOPARKI / ZOSTAW JEDEN";
                }
                p = q;
            }
            if (p == null)
            {
                if (_proj != null) HoldProjection();
                if (any == null) return viaRotor ? "BRAK [SEAI] KOPARKA NA MALEJ GLOWICY ROTORA" : "BRAK [SEAI] KOPARKA NA TYM GRIDZIE";
                if (!any.IsFunctional || !any.IsWorking) return "projektor uszkodzony, wylaczony albo bez pradu";
                if (!any.IsProjecting) return "wczytaj " + _name + " do malego projektora";
                return "projektor ma " + any.TotalBlocks + " blokow, lista " + _blocks.Count + ": to nie ten sam blueprint";
            }
            if (p == _proj && p.CubeGrid == _grid && p.ProjectionOffset == _off && p.ProjectionRotation == _rot && p.Position == _at) return "";
            if (_proj != null) HoldProjection();
            _proj = p; _grid = p.CubeGrid; _off = p.ProjectionOffset; _rot = p.ProjectionRotation; _at = p.Position;
            _scan = -1; _full = _match = false; _bad = 0;
            Place();
            _configureAfterPlace = true;
            return "";
        }


        // Where the blocks of the list belong in the grid: turned by the projector, then moved by its offset, all in the axes of the projector.
        void Place()
        {
            _nearBlocks.Clear(); _nearAt = 0; _laneCache.Clear();
            _parent=null; _motionKnown = false; _stationMoving = true; _busy = -1;
            var q = Quaternion.CreateFromYawPitchRoll(_rot.X * MathHelper.PiOver2, _rot.Y * MathHelper.PiOver2, _rot.Z * MathHelper.PiOver2);
            _placeX = Turn(q, new Vector3I(1,0,0)); _placeY = Turn(q, new Vector3I(0,1,0)); _placeZ = Turn(q, new Vector3I(0,0,1));
            _placeZero = _at - Axes(_off); _placeLO = new Vector3I(int.MaxValue); _placeHI = new Vector3I(int.MinValue);
            _cells.Clear(); _placeIndex = 0; _job = _next = -1; CancelSelection(); _retry = _selectBlock = -1;
            _sortIndex=-1; _todo.Clear(); _soon.Clear();
            _layerSign=0; _frontLayer=-1; _supportFocus=-1; _sortAgain=false; _supportRejected.Clear();
            _ranks=null;
            AccessReset();
        }
        void PlaceStep()
        {
            for (int n=0; n<24 && Budget && _placeIndex<_blocks.Count; n++, _placeIndex++) {
                int i = _placeIndex;
                var b = _blocks[i];
                b.Pos = _placeZero + _placeX * b.P.X + _placeY * b.P.Y + _placeZ * b.P.Z;
                Vector3I a = _placeZero + _placeX * b.Lo.X + _placeY * b.Lo.Y + _placeZ * b.Lo.Z, c = _placeZero + _placeX * b.Hi.X + _placeY * b.Hi.Y + _placeZ * b.Hi.Z;
                b.Min = Vector3I.Min(a, c); b.Max = Vector3I.Max(a, c);
                b.S = St.Missing; b.Start = false; b.Front = _placeX * b.Look.X + _placeY * b.Look.Y + _placeZ * b.Look.Z; b.Up = _placeX * b.Head.X + _placeY * b.Head.Y + _placeZ * b.Head.Z;
                b.Cell = _placeZero + _placeX * b.PlanCell.X + _placeY * b.PlanCell.Y + _placeZ * b.PlanCell.Z; b.Dir = _placeX * b.PlanDir.X + _placeY * b.PlanDir.Y + _placeZ * b.PlanDir.Z;
                _placeLO = Vector3I.Min(_placeLO, b.Min); _placeHI = Vector3I.Max(_placeHI, b.Max);
                Vector3I v;
                for (v.X = b.Min.X; v.X <= b.Max.X; v.X++) for (v.Y = b.Min.Y; v.Y <= b.Max.Y; v.Y++) for (v.Z = b.Min.Z; v.Z <= b.Max.Z; v.Z++) { _cells[v] = i; AccessColumn(v,i); }

            }
            if (_placeIndex < _blocks.Count) return;
            _shipLo = _placeLO; _shipHi = _placeHI;
            Vector3I s = _shipHi - _shipLo;
            _axis = s.X >= s.Y && s.X >= s.Z ? 0 : s.Y >= s.Z ? 1 : 2;
            _startLayer = int.MinValue; _placeIndex = -1;
            if (_configureAfterPlace) { _configureAfterPlace=false; Configure(); }
        }
        Vector3I Turn(Quaternion q, Vector3I v) { return Axes(Vector3I.Round(Vector3.Transform((Vector3)v, q))); }

        // From the axes of the projector block to those of the grid.
        Vector3I Axes(Vector3I v)
        {
            var o = _proj.Orientation;
            return -Base6Directions.GetIntVector(o.Left) * v.X + Base6Directions.GetIntVector(o.Up) * v.Y - Base6Directions.GetIntVector(o.Forward) * v.Z;
        }

        // Only the blocks of the station: the ship that grows on the same grid has antennas and batteries of its own.
        void Configure()
        {
            if (_proj.GetProperty("KeepProjection") != null) _proj.SetValueBool("KeepProjection", true);
        }

        // ---------- what is there ----------

        void Scan()
        {
            for (int n = 0; n < BlocksPerRun && Budget && _scan < _blocks.Count; n++, _scan++)
            {
                var b = _blocks[_scan];
                St was = b.S;
                b.S = Look(b);
                if (b.S != was) AccessChanged(_scan);
                ForgetInspection(_scan);
                // The welder reaches the neighbours too: armour that turned up while the drone welded may be a bare frame.
                if (_full && !Armour(b) && was == St.Missing && b.S == St.There && _t - _weldT < 10 && _open.Add(_scan)) Save();
                if (!_full) b.Start = AtStation(b);
                if(b.Skipped) { _skipCount++; if(b.S==St.Missing || b.S==St.Wrong) _skipMissing++; }
                if (b.S == St.Missing) _missing++;
                else if (b.S == St.Wrong) { _missing++; if(!b.Skipped) _wrong++; }
                else { _there++; if (b.S == St.Unfinished) _unfinished++; }
            }
        }

        St InspectBlock(Block b)
        {
            if (!_grid.CubeExists(b.Pos))
            {
                Vector3I v;
                for (v.X = b.Min.X; v.X <= b.Max.X; v.X++) for (v.Y = b.Min.Y; v.Y <= b.Max.Y; v.Y++) for (v.Z = b.Min.Z; v.Z <= b.Max.Z; v.Z++) if (_grid.CubeExists(v)) return St.Wrong;
                return St.Missing;
            }
            var s = _grid.GetCubeBlock(b.Pos);         // only blocks with a terminal
            if (s == null) return b.K.Type == "Assembler" ? St.Wrong : St.There;
            // The same cells and the same kind. Not Position: which cell of a block of two is its centre, the list may see differently than the game.
            var fat = s.FatBlock;
            if (fat == null || fat.Min != b.Min || fat.Max != b.Max || s.BlockDefinition.TypeIdString != "MyObjectBuilder_" + b.K.Type || (s.BlockDefinition.SubtypeName ?? "") != b.K.Sub) return St.Wrong;
            return s.IsFullIntegrity ? St.Done : St.Unfinished;
        }

        // Next to a block of the station that is no machine: machines rarely have a mount point on every side.
        bool AtStation(Block b)
        {
            Vector3I v;
            for (v.X = b.Min.X; v.X <= b.Max.X; v.X++) for (v.Y = b.Min.Y; v.Y <= b.Max.Y; v.Y++) for (v.Z = b.Min.Z; v.Z <= b.Max.Z; v.Z++)
                for (int d = 0; d < 6; d++)
                {
                    Vector3I c = v + Dirs[d];
                    if (!_cells.ContainsKey(c) && _grid.CubeExists(c) && _grid.GetCubeBlock(c) == null) return true;
                }
            return false;
        }

        // The projector counts every now and then, not at once: only a number that stood still during the check counts, and an error only when it comes twice.
        void Compare()
        {
            _completeMissing = _missing - _skipMissing; _completeSkipped = _skipCount; _completeUnfinished = _unfinished;
            _full = true; _none = _there == 0;
            if (_startLayer == int.MinValue)
                for (int i = 0; i < _blocks.Count; i++) if (_blocks[i].Start) { _startLayer = _blocks[i].Min[_axis]; break; }
            int left = _proj.RemainingBlocks;
            if (left != _left0) return;
            if (left == _missing) { _bad = 0; _match = _there > 0; }
            else if (++_bad > 2) _match = false;
        }

        // ---------- radio ----------

        // From the drone: block, what, number of the report. 1 = at work there, 2 = armour finished, 3 = cannot do it from this side, 9 = forget the marks, 10 = wants to build.
// New station link. The existing mother-ship docking protocol is unchanged.
IMyBroadcastListener _poseIn;
Vector3D _dronePosition;
double _poseT = -99;
int _posePhase = -1, _poseSequence = -1;
long _session;
bool PoseFresh { get { return _who != 0 && _posePhase >= 0 && _t - _poseT < 3; } }

void ListenPose()
{
    for (int n=0; n<24 && _poseIn.HasPendingMessage; n++) {
        var m = _poseIn.AcceptMessage();
        if (!(m.Data is MyTuple<long,long,int,int,Vector3D>)) continue;
        var d = (MyTuple<long,long,int,int,Vector3D>)m.Data;
        if (d.Item1 != 0 && d.Item1 != Me.EntityId || d.Item2 <= 0 || !d.Item5.IsValid()) continue;
        if (d.Item4 < 0 && m.Source != _who) continue;
        if (m.Source != _who) {
            if (_who != 0 && _t - _whoT < WhoKeeps) continue;
            _who = m.Source; _session = 0; _job = _next = -1; CancelSelection(); _selectBlock = -1;
        }
        if (d.Item2 < _session || d.Item2 == _session && d.Item3 <= _poseSequence) continue;
        if (d.Item2 != _session) {
            _session = d.Item2; _serial = -1; _poseSequence = -1;
            // Recompile drops flight state, but retains completed/failed-side marks.
            _job = _next = -1; CancelSelection(); _selectBlock = _supportFocus = -1; _retry = -1;
            if (_full) Sort();
        }
        _poseSequence = d.Item3; _posePhase = d.Item4; _dronePosition = d.Item5;
        _poseT = _whoT = _heardT = _t;
    }
}

void Listen()
{
    for (int n=0; n<24 && _in.HasPendingMessage; n++) {
        var m = _in.AcceptMessage();
        if (!(m.Data is MyTuple<long,long,int,int,int,MyTuple<Vector3I,Vector3I>>)) continue;
        var d = (MyTuple<long,long,int,int,int,MyTuple<Vector3I,Vector3I>>)m.Data;
        if (m.Source != _who || d.Item1 != Me.EntityId || d.Item2 != _session || _t - _poseT > 5) continue;
        int block = d.Item4, what = d.Item5;
        if (what == 1 && block == _job && block >= 0 && d.Item6.Item1 == _jobCell && d.Item6.Item2 == _jobDir && d.Item3 == _serial)
            _weldT = _workT = _heardT = _t;
        if (d.Item3 <= _serial) continue;
        if (what == 9) { ClearDeferred();
            _serial = d.Item3; _open.Clear(); _ban.Clear(); _job = _next = -1; CancelSelection();
            _retry = _selectBlock = _supportFocus = -1; _supportRejected.Clear(); _scan = -1; Save(); continue;
        }
        if (what == 10) continue;
        if (what < 1 || what > 3 || block != _job || block < 0 ||
            d.Item6.Item1 != _jobCell || d.Item6.Item2 != _jobDir) continue;
        _serial = d.Item3; _whoT = _heardT = _t;
        if (what == 1) {
            _busy = block; _weldT = _workT = _t; _open.Add(block);
        } else {
            _busy = -1;
            QueueNeighbours(_jobCell);
            _blocks[block].S = Look(_blocks[block]);
            AccessChanged(block);
            if (what == 2) { _open.Remove(block); _retry = -1; }
            else {
                int side = Array.IndexOf(Dirs, _jobDir);
                if (side >= 0) _ban.Add(block * 6 + side);
                _retry = block;
            }
            _job = _next = -1; CancelSelection(); _selectBlock = -1;
            Sort();
        }
        Save();
    }
}


        bool Busy { get { return _job >= 0 && _busy == _job && _t - _heardT < 10; } }

        // World matrix of the grid and a text:
        // W1 | blocks missing | all | 1 = finished | why there is no job | cells taken now: min, max | the same with the whole ship
        // | block;cell;side;state;progress;name;components, and ;n = go n * 10 cm deeper once it stands | components of the next blocks, one after another
        // | the drone that may build
        void Send()
        {
            if (!_stationMoving && _nearAt >= _nearBlocks.Count && _job < 0 && _next >= 0 && PoseFresh && (_posePhase == 0 || _posePhase == 4)) {
                _jobReach=_nextReach; _job = _next; _jobCell = _nextCell; _jobDir = _nextDir; _next = -1;
            }


            if (_t - _sentT < 0.3) return;
            if (_job >= 0 && (!Allowed(_job) || !RefreshGap())) {
                _retry=_job; _job=_next=_busy=-1; CancelSelection(); _laneCache.Clear();
                _scan=-1;
            }
            if (_job >= 0) { _blocks[_job].S = Look(_blocks[_job]); if(_blocks[_job].Skipped) ForgetOmitted(_job); }
            var sb = new StringBuilder("W2S|");
            int left = _completeMissing; bool rest = _completeUnfinished > 0 || _open.Count > 0;

            sb.Append(left).Append('|').Append(_blocks.Count-_completeSkipped).Append('|').Append(_full && _match && left == 0 && !rest ? 1 : 0).Append('|');
            sb.Append(_bad > 2 ? "lista nie pasuje do projektora" : !_full || !_match && !_none ? "stacja sprawdza bloki" : _noWay > 0 ? QueueStatus() + ": " + _noWayText : "").Append('|');
            Vector3I lo = _grid.Min, hi = _grid.Max;
            Put(sb, lo).Append(','); Put(sb, hi).Append('|');
            Put(sb, Vector3I.Min(lo, _shipLo)).Append(','); Put(sb, Vector3I.Max(hi, _shipHi)).Append('|');
            if (_job >= 0)
            {
                var b = _blocks[_job];
                var slim = b.S == St.Unfinished ? _grid.GetCubeBlock(b.Pos) : null;
                sb.Append(_job).Append(';'); Put(sb, _jobCell).Append(';'); Put(sb, _jobDir).Append(';').Append((int)b.S).Append(';');
                sb.Append(slim != null ? (int)(slim.BuildLevelRatio * 1000) : 0).Append(';').Append(Name(b)).Append(';');
                if (slim == null) Recipe(sb, b);
                else
                {
                    _need.Clear(); slim.GetMissingComponents(_need);
                    bool first = true;
                    // In the order of the recipe: the drone may have room for a part of them only.
                    for (int i = 0; i < b.K.Part.Length; i++)
                    {
                        int n; string c = _parts[b.K.Part[i]];
                        if (!_need.TryGetValue(c, out n) || n <= 0) continue;
                        sb.Append(first ? "" : ",").Append(c).Append('*').Append(n); first = false; _need.Remove(c);
                    }
                }
                if (Deep(b) > 0) sb.Append(';').Append(Deep(b));
            }
            sb.Append('|');
            for (int i = 0, n = 0; i < _soon.Count && n < 48; i++)
                if (_soon[i] != _job && Eligible(_soon[i]) && _blocks[_soon[i]].S == St.Missing && !_blocks[_soon[i]].Skipped) { if (n++ > 0) sb.Append(';'); Recipe(sb, _blocks[_soon[i]]); }
            sb.Append('|').Append(_who).Append('|').Append(_session).Append('|').Append(_stationMoving ? 1 : 0); SendHull(sb);
            string t = sb.ToString();
            if (t == _sent && _t - _sentT < 1) return;
            _sent = t; _sentT = _t;
            IGC.SendBroadcastMessage(Channel + ".job", new MyTuple<MatrixD, string>(_grid.WorldMatrix, t));
        }

        static StringBuilder Put(StringBuilder sb, Vector3I v) { return sb.Append(v.X).Append(',').Append(v.Y).Append(',').Append(v.Z); }

        void Recipe(StringBuilder sb, Block b)
        {
            for (int i = 0; i < b.K.Part.Length; i++) sb.Append(i == 0 ? "" : ",").Append(_parts[b.K.Part[i]]).Append('*').Append(b.K.Count[i]);
        }

        // It stands, but there is still something to weld.
        bool Undone(int i) { if(_blocks[i].Skipped) return false; var s = _blocks[i].S; return s == St.Unfinished || s == St.There && !Armour(_blocks[i]) && _open.Contains(i); }

        // ---------- what comes next ----------

        // All the blocks that can be placed now, the layers next to the station first.
// Layer queue owns the work order; inventory never chooses a target.
int _sortIndex = -1, _layerSign;
int _frontLayer = -1, _frontStage;
int _sortCanPlace, _sortCore, _coreLeft, _firstCore=-1, _sortFirst=-1;
double[] _ranks;
int _rankCount;
bool _sortAgain;
string _queueNote = "";
readonly List<int> _sortTodo = new List<int>(), _sortSoon = new List<int>();
readonly HashSet<int> _supportRejected = new HashSet<int>();
readonly Queue<int> _supportQueue = new Queue<int>();
int[] _supportSeen;
int _supportStamp, _supportFocus = -1;
// In a partially built ship, an enclosed old layer cannot hold every later job.
// Deferred is a retry list, never a completion mark; inventory does not select work.
readonly Dictionary<int,string> _deferred = new Dictionary<int,string>();
readonly Dictionary<int,Vector3I> _deferredObstacle = new Dictionary<int,Vector3I>();
int _deferredRevision, _queueRevision=-1, _blockedId=-1;
bool _passDone;
double _deferredRetryAt;

void ClearDeferred()
{
    _deferred.Clear(); _deferredObstacle.Clear(); _deferredRevision=_accessRevision;
    _passDone=false; _blockedId=-1; _try=0; _noWay=0; _noWayText=""; _queueNote="";
}
void RefreshDeferred()
{
    if(_deferredRevision!=_accessRevision || _passDone && _t>=_deferredRetryAt) {
        ClearDeferred(); _supportRejected.Clear();
    }
}
void Defer(int i,string why)
{
    if(!Pending(i)) return;
    if(_deferred.Count==0) { _deferredRevision=_accessRevision; _blockedId=i; }
    _deferred[i]=why;
    if(_selectBlock==i && _firstObstacleFound && _virtualBlock<0) _deferredObstacle[i]=_firstObstacle;
}
void DeferFocus(string why)
{
    Defer(_supportFocus,why);
    foreach(int i in _accessChain) Defer(i,"zalezne dojscie");
    _supportFocus=-1;
}
string DeferredText()
{
    var sb=new StringBuilder(); int n=0;
    foreach(var item in _deferred) {
        if(!Pending(item.Key)) continue;
        var b=_blocks[item.Key];
        if(n++>=3) { sb.Append(" ..."); break; }
        if(sb.Length>0) sb.Append("; ");
        sb.Append('#').Append(item.Key).Append(" L").Append(LayerOf(item.Key)+1).Append(' ')
            .Append(Name(b)).Append(" [").Append(b.Pos.X).Append(',').Append(b.Pos.Y).Append(',').Append(b.Pos.Z)
            .Append("] ").Append(item.Value);
    }
    return sb.ToString();
}

bool Pending(int i)
{
    return i >= 0 && i < _blocks.Count && !_blocks[i].Skipped && (_blocks[i].S == St.Missing || Undone(i));
}
bool Placed(int i)
{
    var s = _blocks[i].S;
    return !_blocks[i].Skipped && s != St.Missing && s != St.Wrong;
}
bool Armour(Block b)
{
    return b.K.Type == "CubeBlock" && b.K.Sub.IndexOf("Armor", StringComparison.OrdinalIgnoreCase) >= 0;
}
void ForgetInspection(int i)
{
    // The installed PB API exposes occupancy, not integrity, for armour.
    // User policy: existing armour is accepted; no inspection flights for old
    // speculative neighbour marks. This is NOT proof that a frame is at 100%.
    var b=_blocks[i];
    if(b.Skipped) { ForgetOmitted(i); return; }
    if(b.S!=St.Done && !(b.S==St.There && Armour(b))) return;
    _deferred.Remove(i); _deferredObstacle.Remove(i);
    // Let an already assigned welding cycle finish and report normally.
    // Its _open mark also prevents an early whole-build completion packet.
    if(i!=_job && _open.Remove(i)) Save();
}
void QueueDirection()
{
    if (_layerSign != 0) return;
    int origin = _startLayer;
    if (origin == int.MinValue) {
        origin = _shipLo[_axis];
        for (int i=0;i<_blocks.Count;i++) if (Placed(i)) { origin=_blocks[i].Min[_axis]; break; }
    }
    _layerSign = origin - _shipLo[_axis] <= _shipHi[_axis] - origin ? 1 : -1;
}
int LayerOf(int i)
{
    // A multicell machine is one task starting at its FIRST occupied slice.
    var b=_blocks[i];
    return _layerSign >= 0 ? b.Min[_axis]-_shipLo[_axis] : _shipHi[_axis]-b.Max[_axis];
}
bool NeedsMount(int i)
{
    return Pending(i) && _blocks[i].S==St.Missing && !_blocks[i].Start && !Hangs(_blocks[i]);
}
bool Brace(int i)
{
    if(!UseEmbeddedBlueprint) return false;
    switch(i) {
    case 117: return NeedsMount(17) || NeedsMount(60);
    case 267: return NeedsMount(58) || NeedsMount(290);
    case 275: return NeedsMount(288);
    case 276: return NeedsMount(287);
    case 277: return NeedsMount(289);
    }
    return false;
}
bool Allowed(int i)
{
    return _coreLeft==0 || !Armour(_blocks[i]) || Brace(i) || i==_job && Placed(i);
}
bool Eligible(int i) { return Pending(i) && Allowed(i); }
int StageOf(int i) { return !Armour(_blocks[i]) ? 0 : _coreLeft>0 ? 2 : 1; }
double Rank(int i)
{
    var b=_blocks[i];
    int a=(_axis+1)%3, c=(_axis+2)%3;
    double x=((double)b.Min[a]+b.Max[a]-_shipLo[a]-_shipHi[a])/Math.Max(1,_shipHi[a]-_shipLo[a]+1);
    double y=((double)b.Min[c]+b.Max[c]-_shipLo[c]-_shipHi[c])/Math.Max(1,_shipHi[c]-_shipLo[c]+1);
    double z=((double)b.Min[_axis]+b.Max[_axis]-_shipLo[_axis]-_shipHi[_axis])/Math.Max(1,_shipHi[_axis]-_shipLo[_axis]+1);
    string type=b.K.Type;
    // Shell work has a hard gate, in addition to the radial ordering.
    int stage=Armour(b)?3:type=="Conveyor" || type=="ConveyorConnector" || type=="ConveyorSorter" ||
        type=="Reactor" || type=="CargoContainer" || type=="Cockpit" ? 0 :
        type=="Thrust" || type=="Drill" || type=="ReflectorLight" || type=="TextPanel" || type=="CameraBlock" ? 2 : 1;
    return stage*10.0+x*x+y*y+z*z*.25+LayerOf(i)*.0001;
}
void Sort()
{
    if (_sortIndex >= 0) { _sortAgain=true; return; }
    QueueDirection();
    if(_ranks==null || _ranks.Length!=_blocks.Count) { _ranks=new double[_blocks.Count]; _rankCount=0; }
    _sortIndex=0; _sortCanPlace=_sortCore=0; _sortFirst=-1; _sortTodo.Clear(); _sortSoon.Clear();
}
void SortedAdd(List<int> list,int i)
{
    double rank=_ranks[i]; int lo=0, hi=list.Count;
    while(lo<hi) { int mid=(lo+hi)/2, other=list[mid]; double r=_ranks[other];
        if(r<rank || r==rank && other<i) lo=mid+1; else hi=mid; }
    list.Insert(lo,i);
}
void SortStep()
{
    for(int n=0;n<96 && Budget && _sortIndex<_blocks.Count;n++,_sortIndex++) {
        int i=_sortIndex;
        if(i>=_rankCount) { _ranks[i]=Rank(i); _rankCount=i+1; }
        ForgetInspection(i);
        if(!Pending(i)) continue;
        if(!Armour(_blocks[i])) { _sortCore++; if(_sortFirst<0) _sortFirst=i; }
        if(_blocks[i].S==St.Missing) SortedAdd(_sortSoon,i);
        // A missing support is itself in the plan. Try every mountable block
        // once before doing another pass, instead of asking the same support
        // to serve every floating block behind it. Keep the full cargo list.
        if(_blocks[i].Start || Hangs(_blocks[i]) || Undone(i)) {
            SortedAdd(_sortTodo,i); _sortCanPlace++;
        }
    }
    if(_sortIndex<_blocks.Count) return;
    bool changed=_queueRevision!=_accessRevision || _coreLeft!=_sortCore;
    _coreLeft=_sortCore; _firstCore=_sortFirst;
    if(_coreLeft>0) {
        int kept=0;
        for(int j=0;j<_sortTodo.Count;j++) if(Allowed(_sortTodo[j])) _sortTodo[kept++]=_sortTodo[j];
        if(kept<_sortTodo.Count) _sortTodo.RemoveRange(kept,_sortTodo.Count-kept);
        _sortCanPlace=kept;
    }
    changed=changed || _todo.Count!=_sortTodo.Count;
    for(int j=0;!changed && j<_todo.Count;j++) if(_todo[j]!=_sortTodo[j]) changed=true;
    if(changed) {
        _queueRevision=_accessRevision;
        _todo.Clear(); _todo.AddRange(_sortTodo);
        ClearDeferred(); _nextNoWay=0; _noWayNew="";
        if(_job<0 && _next<0) {
            _frontLayer=_todo.Count>0?LayerOf(_todo[0]):-1;
            if(_todo.Count>0) _frontStage=StageOf(_todo[0]);
        }
    }
    _soon.Clear(); _soon.AddRange(_sortSoon);
    _canPlace=_sortCanPlace; _sortIndex=-1;
    // Never disturb a flight, a refill assignment or an incremental approach search.
    if(_supportFocus<0 && _selectBlock<0) _supportRejected.Clear();
    if(_sortAgain) { _sortAgain=false; Sort(); }
}
void BeginSupport(int focus)
{
    _supportFocus=focus; _supportQueue.Clear();
    if(_supportSeen==null || _supportSeen.Length!=_blocks.Count) _supportSeen=new int[_blocks.Count];
    if(++_supportStamp==int.MaxValue) { Array.Clear(_supportSeen,0,_supportSeen.Length); _supportStamp=1; }
    _supportSeen[focus]=_supportStamp; _supportQueue.Enqueue(focus);
}
// First build just the missing support chain needed by the selected inner block.
// BFS follows the exported mount-point graph, not merely touching bounding boxes.
int SupportStep()
{
    for(int n=0;n<96 && Budget && _supportQueue.Count>0;n++) {
        int i=_supportQueue.Dequeue(); var b=_blocks[i];
        if(!Eligible(i) || _supportRejected.Contains(i) || _deferred.ContainsKey(i)) continue;
        if(Undone(i) || b.Start || Hangs(b)) return i;
        for(int j=0;j<b.Near.Length;j++) {
            int k=b.Near[j];
            if(_supportSeen[k]==_supportStamp || _blocks[k].Skipped || _blocks[k].S==St.Wrong || _supportRejected.Contains(k)) continue;
            _supportSeen[k]=_supportStamp; _supportQueue.Enqueue(k);
        }
    }
    return _supportQueue.Count>0 ? -2 : -1;
}
string QueueStatus()
{
    if(_frontLayer<0) return _sortIndex>=0 ? "UKLADAM KOLEJKE WARSTW" : "";
    return "WARSTWA "+(_frontLayer+1)+"/"+(_shipHi[_axis]-_shipLo[_axis]+1)+" / "+(_frontStage==2?"PODPORA WNETRZA":_coreLeft>0?"WNETRZE / ZOSTALO "+_coreLeft:"PANCERZ OD SRODKA")
        +(_queueNote.Length>0?" / "+_queueNote:"");
}
int Checking { get { return _guardBlock>=0?_guardBlock:_selectBlock>=0?_selectBlock:_supportFocus; } }
string WaitLabel()
{
    if(!PoseFresh) return _posePhase<0 && _t-_poseT<3 ? "DRON STOP" : "CZEKAM NA DRONA";
    if(_posePhase!=0 && _posePhase!=4) return "DRON W MANEWRZE";
    if(_nearAt<_nearBlocks.Count) return "SKAN PO SPAWANIU";
    if(_passDone && _noWay>0) return _blockedId<0 ? "BRAK PODPORY" : "BRAK DOJŚCIA #"+_blockedId;
    int i=Checking;
    if(i>=0) return "SPRAWDZAM #"+i+" "+UiBlock(_blocks[i].K);
    if(_todo.Count>0) return "DOJŚCIA "+Math.Min(_try,_todo.Count)+" / "+_todo.Count;
    return "SKAN PODPÓR";
}
string QueueDetail()
{
    var s=WaitLabel();
    if(_guardBlock>=0) s+=" / "+_guardAt+" z "+_accessTargets.Count;
    if(_passDone && _noWay>0) s+=" / "+_noWayText+" / ponowie za "+Math.Max(0,(int)Math.Ceiling(_deferredRetryAt-_t))+" s";
    return s;
}
void EndPass()
{
    _passDone=true; _deferredRetryAt=_t+15;
    _noWay=_deferred.Count;
    if(_noWay==0 && _completeMissing>0 && !_none) {
        _noWay=1; _blockedId=-1; _noWayText=_firstCore>=0?"wnetrze #"+_firstCore+" "+Name(_blocks[_firstCore])+" bez podpory":"brak bloku z podpora";
    } else _noWayText=DeferredText();
    if(_noWay>0) _queueNote="SPRAWDZONO DOJSCIA "+_try+"/"+_todo.Count;
}

void Pick()
{
    if(_job>=0 || _next>=0 || !PoseFresh || _posePhase!=0 && _posePhase!=4) return;
    if(_guardBlock>=0 && _guardRevision!=_accessRevision) {
        int focus=_supportFocus; CancelSelection();
        if(Pending(focus)) BeginSupport(focus);
        return;
    }
    if(_guardBlock>=0) {
        int blocked=GuardStep();
        if(blocked==-2) return;
        int candidate=_guardBlock; _guardBlock=_guardTarget=_virtualBlock=_selectBlock=-1; _ignoreBans=false;
        if(blocked>=0) {
            _supportRejected.Add(candidate); _accessChain.Add(candidate);
            _queueNote="NAJPIERW DOJSCIE DO "+Name(_blocks[blocked]);
            if(_accessChain.Contains(blocked)) { DeferFocus("zalezne dojscia"); _nextNoWay++; _noWayNew="zalezne dojscia"; return; }
            BeginSupport(blocked); return;
        }
        Assign(candidate,_guardCell,_guardDir); return;
    }
    if(_selectBlock<0) {
        if(_supportFocus<0) {
            if(_sortIndex>=0 && (_queueRevision!=_accessRevision || _todo.Count==0)) return;
            RefreshDeferred();
            if(_passDone) return;
            _accessChain.Clear();
            _supportRejected.Clear();
            int focus=_retry; _retry=-1;
            if(!Eligible(focus) || _deferred.ContainsKey(focus)) {
                // Keep layer/interior ordering among reachable work. Do not retry the
                // same sealed layer every scan or drop it from the unfinished list.
                int n=0;
                while(_try<_todo.Count && (!Eligible(_todo[_try]) || _deferred.ContainsKey(_todo[_try])) && n++<96 && Budget) _try++;
                if(_try>=_todo.Count) {
                    EndPass();
                    return;
                }
                if(n>=96 || !Budget) return;
                focus=_todo[_try++];
            }
            _blocks[focus].S=Look(_blocks[focus]);
            if(!Eligible(focus)) { Sort(); return; }
            BeginSupport(focus);
        }
        int i=SupportStep();
        if(i==-2) return;
        if(i<0) { _nextNoWay++; _noWayNew=Name(_blocks[_supportFocus])+" / brak polaczenia"; DeferFocus("brak dostepnej podpory"); return; }
        _blocks[i].S=Look(_blocks[i]);
        if(!Eligible(i)) { _supportFocus=-1; Sort(); return; }
        BeginApproaches(i);
    }
    Vector3I c,d;
    int result=ApproachStep(out c,out d);
    if(result==0) return;
    if(result>0) {
        _candidateReach=_reachPass;
        if(_blocks[_selectBlock].S==St.Missing) BeginGuard(_selectBlock,c,d);
        else Assign(_selectBlock,c,d);
    } else {
        _nextNoWay++;
        if(_nextNoWay<4) _noWayNew+=(_nextNoWay>1?", ":"")+Name(_blocks[_selectBlock]);
        _supportRejected.Add(_selectBlock);
        string why=_approaches.Count==0?"brak pozostalych stron":_parent!=null && !_firstObstacleFound?"obrys stacji przy rotorze":"brak dojscia z 6 stron";
        if(_selectBlock!=_supportFocus) { Defer(_selectBlock,why); BeginSupport(_supportFocus); }
        else DeferFocus(why);
        _selectBlock=-1;
    }
}
void Assign(int candidate,Vector3I cell,Vector3I dir)
{
    if(!Eligible(candidate)) { CancelSelection(); Sort(); return; }
    _nextReach=_candidateReach; _next=candidate; _nextCell=cell; _nextDir=dir; _selectBlock=-1;
    _frontLayer=LayerOf(candidate); _frontStage=StageOf(candidate);
    _deferred.Remove(candidate);
    _deferredObstacle.Remove(candidate);
    _queueNote=_next!=_supportFocus?"PODPORA DLA "+Name(_blocks[_supportFocus]):_accessChain.Count>0?"ZACHOWUJE DOJSCIE DO WNETRZA":"";
    _supportFocus=-1; _noWay=0; _noWayText="";
}

        static double AxisValue(Vector3D p,int k) { return k==0?p.X:k==1?p.Y:p.Z; }
        class PrinterHull
        {
            public Vector3D Center, Half;
            public MatrixD Axes;
            public Vector3D Local(Vector3D p) { return Vector3D.TransformNormal(p-Center,MatrixD.Transpose(Axes)); }
            public Vector3D World(Vector3D p) { return Center+Vector3D.TransformNormal(p,Axes); }
            public int Face(Vector3D p) {
                int k=0;
                for(int i=1;i<3;i++) if(Math.Abs(AxisValue(p,i))-AxisValue(Half,i)>Math.Abs(AxisValue(p,k))-AxisValue(Half,k)) k=i;
                return k;
            }
            // Slab intersection in the parent grid's frame. Includes the full outside cells.
            public bool Cuts(Vector3D p,Vector3D q,double pad) {
                double lo=0,hi=1;
                for(int i=0;i<3;i++) {
                    double h=AxisValue(Half,i)+pad, x=AxisValue(p,i),d=AxisValue(q,i)-x;
                    if(Math.Abs(d)<1e-8) { if(Math.Abs(x)>h) return false; continue; }
                    double a=(-h-x)/d,b=(h-x)/d;
                    lo=Math.Max(lo,Math.Min(a,b)); hi=Math.Min(hi,Math.Max(a,b));
                    if(hi<lo) return false;
                }
                return true;
            }
        }
        
// The parent is the large grid of this PB, only when printing on its direct rotor head.
PrinterHull _parent;
int _reachPass, _candidateReach, _nextReach, _jobReach;
void UpdateParent()
{
    var g=Me.CubeGrid;
    if(g==_grid) { _parent=null; return; }
    MatrixD m=g.WorldMatrix;
    Vector3D half=((Vector3D)g.Max-(Vector3D)g.Min+Vector3D.One)*(g.GridSize*.5);
    Vector3D center=Vector3D.Transform(((Vector3D)g.Max+(Vector3D)g.Min)*(g.GridSize*.5),m);
    if(_parent!=null && (Vector3D.DistanceSquared(center,_parent.Center)>.0025 || half!=_parent.Half ||
        Vector3D.DistanceSquared(m.Up,_parent.Axes.Up)>.000004 || Vector3D.DistanceSquared(m.Forward,_parent.Axes.Forward)>.000004)) {
        _motionKnown=false; CancelSelection(); _next=_job=_busy=-1;
        _accessRevision++; ClearDeferred();
        Array.Clear(_accessValid,0,_accessValid.Length); _laneCache.Clear();
    }
    if(_parent==null) _parent=new PrinterHull();
    _parent.Center=center; _parent.Half=half; _parent.Axes=m;
}
void PutHull(StringBuilder sb,Vector3D v)
{
    var c=System.Globalization.CultureInfo.InvariantCulture;
    sb.Append(',').Append(v.X.ToString("R",c)).Append(',').Append(v.Y.ToString("R",c)).Append(',').Append(v.Z.ToString("R",c));
}
void SendHull(StringBuilder sb)
{
    sb.Append('|').Append(_job<0?0:_jobReach);
    if(_parent==null) return;
    PutHull(sb,_parent.Center); PutHull(sb,_parent.Half); PutHull(sb,_parent.Axes.Forward); PutHull(sb,_parent.Axes.Up);
}
// All six directions are in the small grid's frame. Evaluate the ray in the
// large grid's own frame even when the head has been rotated around its axis.
bool ParentClear(Vector3I cell,Vector3I dir)
{
    return ParentClear(cell,dir,0);
}
bool ParentClear(Vector3I cell,Vector3I dir,int standOff)
{
    if(_parent==null) return true;
    var frame=_grid.WorldMatrix;
    Vector3D v=Vector3D.TransformNormal((Vector3D)dir,frame);
    Vector3D face=Vector3D.Transform(((Vector3D)cell+(Vector3D)dir*.5)*.5,frame);
    Vector3D p=_parent.Local(face),n=Vector3D.TransformNormal(v,MatrixD.Transpose(_parent.Axes));
    int a=_parent.Face(p);
    double sign=AxisValue(p,a)>=0?1:-1;
    double distance=Math.Abs(AxisValue(p,a))-AxisValue(_parent.Half,a);
    double outward=AxisValue(n,a)*sign;
    if(distance<45 && outward<-.35) return false;
    // At the approach gate the drone turns outside the larger transit envelope,
    // then slides onto this axis while aligned. A 2.5 m square has radius 1.77 m.
    if(!_parent.Cuts(p+n*.5,p+n*65,2.0)) return true;
    // At a shallow recess only a straight approach from OUTSIDE is admissible.
    // Stand-off mode disables pressing. No sideways entry or turn in the recess.
    if(standOff==0 || outward<.99999 || distance< -4) return false;
    if(distance>.30) return true;
    // Check the whole shaft to the outside edge, in the large PB's own grid.
    // The 2.1 m transverse pad covers the rotated 2.5 m square and tracking
    // error. The far end is open space by construction. At most 3x3x3 cells.
    var g=Me.CubeGrid;
    Vector3I lo=g.Min,hi=g.Max;
    for(int k=0;k<3;k++) {
        double center=(lo[k]+hi[k])*.5+AxisValue(p,k)/g.GridSize;
        double pad=(k==a?.30:2.1)/g.GridSize+.5;
        if(k!=a || sign>0) lo[k]=Math.Max(lo[k],(int)Math.Ceiling(center-pad));
        if(k!=a || sign<0) hi[k]=Math.Min(hi[k],(int)Math.Floor(center+pad));
    }
    Vector3I c;
    for(c.X=lo.X;c.X<=hi.X;c.X++)
    for(c.Y=lo.Y;c.Y<=hi.Y;c.Y++)
    for(c.Z=lo.Z;c.Z<=hi.Z;c.Z++)
        if(g.CubeExists(c)) return false;
    return true;
}
// Recheck near cells before each order update. Incidental welding can close a
// previously empty layer. Increase the gap, never decrease it during the same job.
bool RefreshGap()
{
    int k=Array.IndexOf(Dirs,_jobDir);
    if(k<0 || !ParentClear(_jobCell,_jobDir,_jobReach)) return false;
    Vector3I r=Dirs[(k+2)%6],u=Dirs[(k+4)%6];
    for(int z=3;z>_jobReach;z--) {
        Vector3I c=_jobCell+_jobDir*z;
        for(int i=-Clear;i<=Clear;i++) for(int j=-Clear;j<=Clear;j++)
            if(_grid.CubeExists(c+r*i+u*j)) {
                if(z>2) return false;
                _jobReach=z; return true;
            }
    }
    return true;
}
class Approach { public Vector3I Cell; public int Side, Shell; public double Distance; }
readonly List<Approach> _approaches = new List<Approach>();
int _selectBlock = -1, _approachIndex, _retry = -1;
Vector3I _ray, _rayR, _rayU;
int _rayI, _rayJ, _approachReads;
bool _rayStarted;
bool _firstObstacleFound;
Vector3I _firstObstacle;
readonly Dictionary<Vector3I,byte> _laneCache=new Dictionary<Vector3I,byte>();
bool Budget { get { return Runtime.CurrentInstructionCount < Runtime.MaxInstructionCount * 0.65; } }

void BeginApproaches(int i)
{
    _reachPass=0;
    _selectBlock = i; _approachIndex = 0; _rayStarted = false; _approaches.Clear(); _firstObstacleFound=false;
    var b = _blocks[i];
    for (int d=0; d<6; d++) {
        if (!_ignoreBans && _ban.Contains(i*6+d) || Hollow(b,Dirs[d])) continue;
        if (Deep(b)>0) {
            Vector3I only = Flat(b) ? b.Front : b.Up;
            if (Dirs[d] == only) AddApproach(Flat(b) ? b.Pos : (b.Min+b.Max)/2+only,d);
            continue;
        }
        Vector3I v;
        for(v.X=b.Min.X;v.X<=b.Max.X;v.X++)
        for(v.Y=b.Min.Y;v.Y<=b.Max.Y;v.Y++)
        for(v.Z=b.Min.Z;v.Z<=b.Max.Z;v.Z++)
            if(v[d/2] == (d%2==0?b.Max:b.Min)[d/2]) AddApproach(v,d);
    }
    _approaches.Sort((a,b2) => {
        if(a.Shell!=b2.Shell) return a.Shell.CompareTo(b2.Shell);
        int cmp=a.Distance.CompareTo(b2.Distance);
        return cmp!=0?cmp:a.Side.CompareTo(b2.Side);
    });
}

void AddApproach(Vector3I c,int d)
{
    Vector3D face = Vector3D.Transform(((Vector3D)c+(Vector3D)Dirs[d]*0.5)*_grid.GridSize, _grid.WorldMatrix);
    // The game can weld nearby projections too. Prefer an open side without
    // pending armour in front of this face. This only inspects the cached plan.
    int risk=0;
    if(_coreLeft>0 && !_ignoreBans) {
        for(int z=1;z<=4;z++) {
            int i;
            if(_cells.TryGetValue(c+Dirs[d]*z,out i) && Armour(_blocks[i]) && Pending(i)) risk+=5-z;
        }
    }
    _approaches.Add(new Approach { Cell=c, Side=d, Shell=risk, Distance=Vector3D.DistanceSquared(_dronePosition,face) });
}

// 0 = yielded, 1 = selected, -1 = no side. At most CorridorCellsPerRun cube probes.
int ApproachStep(out Vector3I cell,out Vector3I dir)
{
    return ApproachStep(out cell,out dir,CorridorCellsPerRun);
}
int ApproachStep(out Vector3I cell,out Vector3I dir,int limit)
{
    cell=dir=Vector3I.Zero;
    _approachReads=0;
    for(int steps=0;steps<4096 && _approachReads<limit && Budget;steps++) {
        if(_approachIndex>=_approaches.Count) {
            // Both the hypothetical build and its baseline use the same head
            // radius. Losing a direct lane is safe only if a real reach remains.
            if(_reachPass>=2 || _approaches.Count==0) return -1;
            _reachPass++; _approachIndex=0; _rayStarted=false;
        }
        var a=_approaches[_approachIndex];
        Vector3I f=Dirs[a.Side];
        // Virtual construction is checked separately: never cache it as real geometry.
        if(_virtualBlock>=0 && Crosses(_blocks[_virtualBlock],a.Cell+f*_reachPass,f)) {
            _approachIndex++; _rayStarted=false; continue;
        }
        if(!_rayStarted) {
            if(!ParentClear(a.Cell,f,_reachPass)) { _approachIndex++; continue; }
            _ray=a.Cell+f*(1+_reachPass); _rayR=Dirs[(a.Side+2)%6]; _rayU=Dirs[(a.Side+4)%6];
            _rayI=_rayJ=-Clear; _rayStarted=true;
        }
        byte bits; int bit=1<<a.Side;
        int axis=a.Side/2;
        if((a.Side%2==0 ? _ray[axis]>_grid.Max[axis] : _ray[axis]<_grid.Min[axis]) || _laneCache.TryGetValue(_ray,out bits) && (bits&bit)!=0) {
            for(Vector3I c=a.Cell+f*(1+_reachPass);c!=_ray;c+=f) {
                _laneCache.TryGetValue(c,out bits); _laneCache[c]=(byte)(bits|bit);
            }
            cell=a.Cell; dir=f; return 1;
        }
        _approachReads++;
        if(_grid.CubeExists(_ray+_rayR*_rayI+_rayU*_rayJ)) {
            if(!_firstObstacleFound && _virtualBlock<0) { _firstObstacle=_ray+_rayR*_rayI+_rayU*_rayJ; _firstObstacleFound=true; }
            _approachIndex++; _rayStarted=false; continue;
        }
        if(++_rayJ>Clear) { _rayJ=-Clear; if(++_rayI>Clear) { _rayI=-Clear; _ray+=f; } }
    }
    return 0;
}


        static bool Hollow(Block b, Vector3I d) { return b.K.Type == "Drill" && d == b.Front; }

        static bool Flat(Block b) { return b.K.Type == "CameraBlock"; }

        // How much deeper the drone has to go, in 10 cm, by the models of the game. It starts with the tip 0.5 m outside (WeldGap of the
        // drone), so 31 puts the tip 2.6 m into the block. While it is built, the gatling turret ends 3.5 m
        // below the top of its 3 x 3 x 3 cells, the missile turret 2.6 m, a camera 2.3 m from the front of its cell.
        static int Deep(Block b)
        {
            return 0;
        }

        // The welder also places what it touches beside the block. calm 2: nothing there that is missing and has something to hang on;
        // 1: no missing block that is two cells or more along the drone.
        



        // Nothing in the way of the drone, from the block to the end of everything that stands here.
        

        // ---------- screen ----------

        string Name(Block b) { return b.K.Sub.Length > 0 ? b.K.Sub : b.K.Type; }

        void Show()
        {
            var sb = new StringBuilder("PROJEKTOR KOPARKA 1.3.0 / OD SRODKA");
            if (_name.Length > 0) sb.Append(": ").Append(_name);
            sb.Append('\n');
            if (_err.Length == 0)
                sb.Append(_grid == Me.CubeGrid ? "SMALL / LOKALNIE" : "SMALL / ROTOR").Append(_stationMoving ? " / CZEKAM NA BEZRUCH" : " / OK").Append('\n');
            if (_err.Length > 0) sb.Append(_err);
            else if (!_full) sb.Append("sprawdzam bloki...");
            else
            {
                int there = _blocks.Count - _completeSkipped - _completeMissing, un = _completeUnfinished, wrong = _wrong;
                string unText = "terminal", wrongText = "sprawdz projekcje";

                sb.Append(_bad > 2 ? "LISTA NIE PASUJE, nie buduj" : there == 0 ? "lista wczytana, postaw pierwszy blok" : !_match ? "sprawdzam liste..." : there == _blocks.Count-_completeSkipped ? (un > 0 ? "WSZYSTKO STOI, sa niedospawane" : "GOTOWE") : "LISTA OK");
                sb.Append("\nStoi ").Append(there).Append(" z ").Append(_blocks.Count-_completeSkipped).Append(", projektor: brakuje ").Append(_proj.RemainingBlocks);
                if(_completeSkipped>0) sb.Append("\nPOMINIETE ASSEMBLERY: ").Append(_completeSkipped);
                sb.Append("\n").Append(QueueStatus());
                if (un > 0) sb.Append("\nNiedospawane: ").Append(un).Append(" (").Append(unText).Append(')');
                if (wrong > 0) sb.Append("\nINNY BLOK W TYM MIEJSCU: ").Append(wrong).Append(" (").Append(wrongText).Append(')');
                if (_job < 0 && _match && (_completeMissing > 0 || un > 0 || _open.Count > 0))
                    sb.Append("\n").Append(QueueDetail());
                if (_job >= 0 && _bad < 3)
                {
                    var b = _blocks[_job];
                    sb.Append("\nNastepny: #").Append(_job).Append(" ").Append(Name(b)).Append(", dojscie od ").Append(Side(_jobDir)).Append(_jobReach==2 ? " / DYSTANS 1.06 m" : _jobReach==1 ? " / DYSTANS 0.68 m" : "");
                    for (int i = 0; i < b.K.Part.Length; i++) sb.Append(i == 0 ? "\n  " : ", ").Append(_parts[b.K.Part[i]]).Append(' ').Append(b.K.Count[i]);
                }
                sb.Append("\nDron: ").Append(_t - _heardT > 10 ? "nie melduje pracy" : Busy ? "spawa " + Name(_blocks[_job]) : _posePhase == 4 ? "w doku" : _posePhase == 0 ? (_job < 0 ? "czeka na zlecenie" : "ma zlecenie") : "leci");
                if (_deferred.Count > 0) sb.Append("\nZALEGLE / PONOWIE: ").Append(_deferred.Count).Append("\n").Append(DeferredText());
                if (there < _blocks.Count) sb.Append("\nDo postawienia teraz: ").Append(_canPlace).Append(" (projektor: ").Append(_proj.BuildableBlocksCount).Append(')');
            }
            if (_gpsNote.Length>0) sb.Append("\n").Append(_gpsNote);
            string t = sb.ToString();
            _panel = t;

        }

        // Seen from the projector block.
        string Side(Vector3I d)
        {
            var o = _proj.Orientation;
            return d == Base6Directions.GetIntVector(o.Forward) ? "przodu projektora" : d == -Base6Directions.GetIntVector(o.Forward) ? "tylu projektora" : d == Base6Directions.GetIntVector(o.Up) ? "gory projektora"
                : d == -Base6Directions.GetIntVector(o.Up) ? "dolu projektora" : d == Base6Directions.GetIntVector(o.Left) ? "lewej projektora" : "prawej projektora";
        }

// Read-only view of the latest station scan. No block, inventory or radio scans.
readonly Color uiBg = new Color(5,16,27), uiCard = new Color(13,40,59), uiLine = new Color(38,79,99),
    uiText = new Color(239,249,255), uiSoft = new Color(157,194,213), uiBlue = new Color(78,225,249),
    uiOk = new Color(82,246,170), uiWarn = new Color(255,201,84), uiBad = new Color(255,104,101);
readonly List<MySprite> uiFrame = new List<MySprite>(64);
readonly Dictionary<string,Vector2> uiSizes = new Dictionary<string,Vector2>();
readonly StringBuilder uiMeasure = new StringBuilder(32);
readonly string[] uiLast = new string[2];
readonly double[] uiRefresh = new double[2];
readonly bool[] uiPad = new bool[2];
IMyTextSurface uiLcd;
Vector2 uiOrigin;
float uiScale, uiHeight;
int uiSurface;
double uiAt;
int uiJob = -1, uiPages = 1;
double uiRecipeAt;

void DisplayTick()
{
    if (_t < uiAt || Runtime.CurrentInstructionCount > Runtime.MaxInstructionCount * 0.48) return;
    int i = uiSurface;
    uiSurface = 0; uiAt = _t + 0.82;
    try
    {
        int n = Me.SurfaceCount;
        if (n <= i) return;
        if (i == 0 && n > 1) { uiSurface = 1; uiAt = _t + 0.12; }
        uiLcd = Me.GetSurface(i);
        Vector2 v = uiLcd.SurfaceSize, tex = uiLcd.TextureSize;
        if (v.X < 1 || v.Y < 1 || tex.X < 1 || tex.Y < 1) return;
        uiScale = v.X / 400f; uiHeight = v.Y / uiScale;
        uiOrigin = (tex - v) * 0.5f;
        bool setup = uiLcd.ContentType != ContentType.SCRIPT || uiLcd.Script != "";
        if (setup) { uiLcd.ContentType = ContentType.SCRIPT; uiLcd.Script = ""; }
        if (uiLcd.ScriptBackgroundColor != uiBg) uiLcd.ScriptBackgroundColor = uiBg;
        bool error = _err.Length > 0;
        bool known = !error && !_loading && _placeIndex < 0 && _grid != null && _full;
        bool rotor = !error && _grid != null && _grid != Me.CubeGrid;
        int total = _blocks.Count - _completeSkipped;
        int placed = known ? Math.Max(0,total - _completeMissing) : -1;
        bool finished = known && total > 0 && _match && placed == total && _completeUnfinished == 0 && _open.Count == 0;
        int job = !known || _bad > 2 || finished ? -1 : _job >= 0 ? _job : _next;
        bool active = job >= 0 && Busy && !_stationMoving;
        int layer = !known ? -1 : finished ? _shipHi[_axis]-_shipLo[_axis] : job >= 0 ? LayerOf(job) : _frontLayer;
        bool blink = active && ((int)_t & 1) != 0;
        string drone = _t - _heardT > 10 ? "BRAK SYGNAŁU" : _posePhase < 0 ? "STOP" :
            _posePhase == 4 ? "W DOKU" : active ? "SPAWA" : _stationMoving || error ? "PAUZA" :
            _posePhase == 0 ? (_job >= 0 ? "MA ZLECENIE" : "CZEKA") : "W LOCIE";
        string info = error ? UiError() : _loading ? "WCZYTUJĘ PLAN" : _placeIndex >= 0 ? "USTAWIAM PLAN" :
            _stationMoving ? "CZEKAM NA BEZRUCH" : !known ? "SKANUJĘ BLOKI" :
            _bad > 2 ? "PLAN NIE PASUJE" : finished ? "BUDOWA GOTOWA" :
            job >= 0 ? (_coreLeft>0 && Armour(_blocks[job]) ? "PODPORA #"+job : UiBlock(_blocks[job].K)) :
            placed == 0 ? "POSTAW PIERWSZY BLOK" : placed == total ? "DOKOŃCZ SPAWANIE" :
            !_match ? "SPRAWDZAM PLAN" : WaitLabel();
        bool alarm = error || _bad > 2 || (known && !finished && _noWay > 0 && job < 0);
        if (i == 1 && job != uiJob) { uiJob=job; uiRecipeAt=_t; uiPages=1; }
        int page = i == 1 && job >= 0 ? (int)((_t-uiRecipeAt)/3) % uiPages : 0;
        string key = i == 0 ? drone + info + "|" + layer + "|" + blink + "|" + rotor + "|" + alarm + "|" + placed + "|" + total + "|" + _coreLeft :
            job >= 0 ? "R"+job+"|"+page : _completeUnfinished + "|" + _open.Count + "|" + finished + "|" + error + "|" + known;
        bool resend = _t >= uiRefresh[i];
        if (!setup && !resend && uiLast[i] == key) return;
        uiFrame.Clear();
        if (i == 0) UiMain(info,drone,rotor,placed,total,layer,finished,alarm,blink,job);
        else UiParts(job,known,finished,error,page);
        if (resend)
        {
            // Alternating sprite indices resend static layers to rejoining clients.
            uiPad[i] = !uiPad[i]; uiRefresh[i] = _t + (uiLast[i] == null ? 3 : 15);
        }
        using (var frame = uiLcd.DrawFrame())
        {
            if (uiPad[i]) frame.Add(new MySprite(SpriteType.TEXTURE,"SquareSimple",new Vector2(-4),new Vector2(1),new Color(0,0,0,0)));
            frame.AddRange(uiFrame);
        }
        uiLast[i] = key;
    }
    catch (Exception) { uiLast[i] = null; Echo("LCD PB " + i + " / PONOWIĘ"); }
}

void UiLabel(string s, float x, float y, float w, float h, Color c, TextAlignment a = TextAlignment.CENTER)
{
    Vector2 d;
    if (!uiSizes.TryGetValue(s,out d))
    {
        uiMeasure.Clear(); uiMeasure.Append(s);
        d = uiLcd.MeasureStringInPixels(uiMeasure,"White",1);
        if (d.X <= 0 || d.Y <= 0) throw new Exception();
        if (uiSizes.Count > 128) uiSizes.Clear();
        uiSizes[s] = d;
    }
    float k = Math.Min(w / d.X, h / d.Y);
    var t = MySprite.CreateText(s,"White",c,k * uiScale,a);
    t.Position = uiOrigin + new Vector2(x,y - d.Y * k * .5f) * uiScale;
    uiFrame.Add(t);
}
void UiShape(string id, float x, float y, float w, float h, Color c, float angle = 0)
{
    uiFrame.Add(new MySprite(SpriteType.TEXTURE,id,uiOrigin + new Vector2(x,y)*uiScale,
        new Vector2(w,h)*uiScale,c,null,TextAlignment.CENTER,angle));
}
void UiBox(float x, float y, float w, float h, Color c)
{
    if (w > 0 && h > 0) UiShape("SquareSimple",x,y,w,h,c);
}
// Three floating isometric plates. Only actual weld activity lights the head.
void UiPrint(float x, float y, float r, bool done, bool alarm, bool flash)
{
    Color light = alarm ? uiBad : done ? uiOk : uiBlue;
    float z = .43f*r;
    for (int j=1; j>=-1; j--)
    {
        float mid = y+j*z;
        Color edge = j == -1 ? light : j == 0 ? new Color(44,158,195) : new Color(29,102,144);
        UiShape("Triangle",x,mid-z/2,2*r,z+1,edge);
        UiShape("Triangle",x,mid+z/2,2*r,z+1,edge,MathHelper.Pi);
        if (j == -1)
        {
            UiShape("Triangle",x,mid-z*.39f,1.56f*r,.78f*z+1,uiCard);
            UiShape("Triangle",x,mid+z*.39f,1.56f*r,.78f*z+1,uiCard,MathHelper.Pi);
        }
    }
    UiShape("Triangle",x,y-z*1.14f,.57f*r,.27f*z+1,flash ? uiWarn : light);
    UiShape("Triangle",x,y-z*.86f,.57f*r,.27f*z+1,flash ? uiWarn : light,MathHelper.Pi);
    if (flash) { UiBox(x,y-1.6f*z,3,.94f*z,uiWarn); UiShape("Circle",x,y-z,10,10,uiText); }
}

void UiMain(string info,string drone,bool rotor,int placed,int total,int layer,bool done,bool alarm,bool flash,int job)
{
    float h=uiHeight;
    bool wide = h < 335;
    float top=wide?.145f:.115f, end=wide?.466f:.462f;
    float mid=(top+end)*h*.5f;
    bool pending=placed>0 && placed==total && !done;
    Color accent=alarm?uiBad:done?uiOk:pending?uiWarn:uiBlue;
    UiLabel("MAS.Koparka",14,h*top*.49f,235,h*top*.74f,uiBlue,TextAlignment.LEFT);
    UiLabel(alarm?"UWAGA":_grid==null ? "SMALL" : rotor ? "ROTOR" : "LOKALNIE",386,h*top*.49f,117,h*top*.57f,alarm?uiWarn:uiSoft,TextAlignment.RIGHT);
    UiBox(200,h*top,374,2,uiBlue);
    UiBox(200,mid,374,(end-top)*h-12,uiCard);
    UiPrint(wide?64:95,mid,Math.Min(66,(end-top)*h*.44f),done,alarm,flash);
    int pct=placed<0||total<=0 ? -1 : 100*placed/total;
    string count=placed<0?(wide?"--":"BLOKI"):placed+" / "+total;
    if (wide)
    {
        UiLabel(pct<0?"--":pct+"%",194,mid,150,h*.225f,uiText);
        UiLabel("BLOKI",322,mid-h*.058f,104,h*.085f,uiSoft);
        UiLabel(count,322,mid+h*.048f,118,h*.123f,accent);
    }
    else
    {
        UiLabel(pct<0?"--":pct+"%",275,mid-h*.049f,195,h*.185f,uiText);
        UiLabel(count,275,mid+h*.095f,192,h*.089f,accent);
    }
    float bar=h*.506f, bh=h*.049f;
    UiBox(200,bar,374,bh,uiLine);
    float fill=total>0&&placed>0 ? 374f*placed/total : 0;
    UiBox(13+fill*.5f,bar,fill,bh,alarm?uiBad:pending?uiWarn:uiOk);
    for(int i=1;i<10;i++) UiBox(13+37.4f*i,bar,2,bh+1,uiBg);
    UiBox(200,h*.649f,2,h*.151f,uiLine);
    UiLabel("BRAKUJE",103,h*.596f,162,h*.069f,uiSoft);
    bool core=UseEmbeddedBlueprint && _coreLeft>0 && !done && placed>0;
    UiLabel(core?"WNĘTRZE":"WARSTWA",297,h*.596f,162,h*.069f,uiSoft);
    UiLabel(placed<0?"--":(total-placed).ToString(),103,h*.69f,169,h*.115f,placed>0&&placed==total?uiOk:uiWarn);
    UiLabel(core?(DeviceCount-_coreLeft)+" / "+DeviceCount:layer<0?"--":(layer+1)+" / "+(_shipHi[_axis]-_shipLo[_axis]+1),297,h*.69f,172,h*.106f,uiText);
    UiBox(200,h*.77f,374,2,uiLine);
    UiLabel("DRON",14,h*.826f,104,h*.075f,uiSoft,TextAlignment.LEFT);
    Color run = drone=="SPAWA" ? uiOk : drone=="BRAK SYGNAŁU"||drone=="PAUZA"||drone=="STOP" ? uiWarn : uiBlue;
    UiLabel(drone,386,h*.826f,245,h*.086f,run,TextAlignment.RIGHT);
    Color band=alarm?new Color(69,29,39):done?new Color(9,65,56):new Color(14,50,68);
    UiBox(200,h*.929f,374,h*.108f,band);
    UiBox(16,h*.929f,6,h*.108f,accent);
    UiLabel(info,204,h*.929f,348,h*.077f,alarm?uiBad:done?uiOk:job>=0?uiText:uiWarn);
}

readonly int[] uiPart = new int[24], uiQty = new int[24];
void UiParts(int job,bool known,bool done,bool error,int page)
{
    float h=uiHeight;
    if (job<0)
    {
        if (!known || done)
        {
            UiPrint(72,h*.5f,Math.Min(53,h*.42f),done,error,false);
            UiLabel(done?"GOTOWE":error?"PROJEKTOR":"KOPARKA",261,h*.5f,240,h*.47f,error?uiBad:done?uiOk:uiBlue);
            return;
        }
        UiLabel("DO SPAWANIA",101,h*.26f,173,h*.29f,uiSoft);
        UiLabel("DO KONTROLI",299,h*.26f,173,h*.29f,uiSoft);
        UiBox(200,h*.5f,2,h*.77f,uiLine);
        UiLabel(_completeUnfinished.ToString(),101,h*.68f,160,h*.48f,_completeUnfinished>0?uiWarn:uiOk);
        UiLabel(_open.Count.ToString(),299,h*.68f,160,h*.48f,_open.Count>0?uiWarn:uiOk);
        return;
    }
    // Sum repeated construction stages, e.g. the two steel plate entries on a drill.
    Kind b=_blocks[job].K;
    int n=0;
    for(int i=0;i<b.Part.Length && i<uiPart.Length;i++)
    {
        int j=0;
        while(j<n && uiPart[j]!=b.Part[i]) j++;
        if(j==n) { uiPart[n]=b.Part[i]; uiQty[n++]=0; }
        uiQty[j]+=b.Count[i];
    }
    uiPages=Math.Max(1,(n+2)/3);
    int start=3*page, visible=Math.Min(3,n-start);
    UiLabel("NA BLOK #"+job,13,h*.175f,220,h*.29f,uiBlue,TextAlignment.LEFT);
    if(uiPages>1) UiLabel((page+1)+" / "+uiPages,387,h*.175f,135,h*.27f,uiWarn,TextAlignment.RIGHT);
    UiBox(200,h*.35f,374,2,uiLine);
    for(int i=0;i<start+visible;i++)
    {
        int best=i;
        for(int j=i+1;j<n;j++)if(uiQty[j]>uiQty[best])best=j;
        int id=uiPart[best], qty=uiQty[best];
        uiPart[best]=uiPart[i];uiQty[best]=uiQty[i];
        if(i<start)continue;
        float w=378f/visible,x=11+w*(i-start)+w*.5f,z=Math.Min(w*.45f,h*.52f);
        UiShape("MyObjectBuilder_Component/"+_parts[id],x-z*.56f,h*.665f,z,z,Color.White);
        UiLabel(qty.ToString(),x+z*.54f,h*.665f,Math.Min(w*.45f,115),Math.Min(w*.46f,h*.40f),uiText);
    }
}

string UiError()
{
    if (_err.StartsWith("BRAK [SEAI]")) return "BRAK PROJEKTORA";
    if (_err.StartsWith("DWA PROJEKTORY")) return "DWA PROJEKTORY";
    if (_err.StartsWith("wczytaj")) return "WCZYTAJ KOPARKĘ";
    if (_err.StartsWith("projektor ma ")) return "INNY BLUEPRINT";
    if (_err.StartsWith("projektor uszkodzony")) return "SPRAWDŹ PROJEKTOR";
    return "BŁĄD PLANU";
}
string UiBlock(Kind b)
{
    switch(b.Type)
    {
        case "CubeBlock": return b.Sub.Contains("Slope")?"SKOS PANCERZA":"PANCERZ";
        case "Thrust": return "SILNIK JONOWY";
        case "Drill": return "WIERTŁO";
        case "ConveyorConnector": return b.Sub.Contains("Curved")?"KOLANKO":"RURA TRANSPORTOWA";
        case "Conveyor": return "WĘZEŁ TRANSPORTOWY";
        case "ConveyorSorter": return "SORTER";
        case "CargoContainer": return "KONTENER";
        case "Reactor": return "REAKTOR";
        case "Cockpit": return "KOKPIT";
        case "Beacon": return "NADAJNIK";
        case "Gyro": return "ŻYROSKOP";
        case "OreDetector": return "DETEKTOR RUD";
        case "BatteryBlock": return "BATERIA";
        case "ShipConnector": return "KONEKTOR";
        case "SensorBlock": return "CZUJNIK";
        case "ReflectorLight": return "REFLEKTOR";
        case "RadioAntenna": return "ANTENA";
        case "MyProgrammableBlock": return "BLOK PROGRAMOWALNY";
        case "TextPanel": return "PANEL LCD";
        case "CameraBlock": return "KAMERA";
    }
    return b.Sub;
}

bool _loading = true;
string[] _listLines;
int listLine, listCount, listEnd = -1, listCheck, linkCheck;
bool compactList, deltaList;
readonly List<List<int>> listLinks = new List<List<int>>();
void LoadStep()
{
try
{
for (int n = 0; n < ListRowsPerRun && Budget && listLine < _listLines.Length; n++, listLine++)
{
var f = _listLines[listLine].Trim().Split('|');
if (f[0].Length == 0) continue;
if (f[0] == "WDL1" || f[0] == "WDL2" || f[0] == "WDL3")
{
if (listCount != 0 || f.Length != 4) throw new Exception("naglowek");
deltaList = f[0] == "WDL3"; compactList = f[0] == "WDL2"; _name = f[1]; _large = f[2] == "Large"; listCount = int.Parse(f[3]);
if (listCount < 1 || listCount > 30000 || (f[2] != "Large" && f[2] != "Small")) throw new Exception("rozmiar");
}
else if (listCount == 0 || listEnd >= 0) throw new Exception("kolejnosc");
else if (f[0] == "C") _parts = f[1].Split(',');
else if (f[0] == "T")
{
var k = new Kind(); int cut = f[1].IndexOf('/');
k.Type = f[1].Substring(0, cut); k.Sub = f[1].Substring(cut + 1); k.Critical = int.Parse(f[3]);
var r = f[2].Split(','); k.Part = new int[r.Length]; k.Count = new int[r.Length];
for (int j = 0; j < r.Length; j++)
{
var q = r[j].Split('*'); k.Part[j] = int.Parse(q[0]); k.Count[j] = int.Parse(q[1]);
if (k.Part[j] < 0 || k.Part[j] >= _parts.Length || k.Count[j] <= 0) throw new Exception("komponent");
}
_kinds.Add(k);
}
else if (f[0] == "B")
{
var q = f[1].Split(';');
if (q.Length != 6) throw new Exception("wiersz bloku");
if (deltaList)
{
Vector3I p = (_blocks.Count == 0 ? Vector3I.Zero : _blocks[_blocks.Count - 1].P) + ShortVec(q[1]);
if (q[4].Length != 1) throw new Exception("orientacja");
int orientation = ShortInt(q[4]);
if (orientation < 0 || orientation >= 36) throw new Exception("orientacja");
int[] links = ForwardLinks(q[5], _blocks.Count);
_blocks.Add(new Block { K = _kinds[ShortInt(q[0])], P = p, Lo = p + ShortVec(q[2]), Hi = p + ShortVec(q[3]),
Near = links, Look = Dirs[orientation / 6], Head = Dirs[orientation % 6] });
listLinks.Add(new List<int>(links));
}
else
{
Vector3I p = Vec(q[1]);
_blocks.Add(new Block { K = _kinds[int.Parse(q[0])], P = p,
Lo = compactList && q[2].Length == 0 ? p : Vec(q[2]), Hi = compactList && q[3].Length == 0 ? p : Vec(q[3]),
Near = Ints(q[5]), Look = Way(q[4], 0), Head = Way(q[4], 1) });
}
if (_blocks.Count > listCount) throw new Exception("za duzo blokow");
}
else if (f[0] == "O")
{
var q = f[1].Split(';'); var b = _blocks[int.Parse(q[0])];
if (b.Turn >= 0) throw new Exception("powtorzony plan");
b.Turn = _planned++; b.PlanCell = Vec(q[1]); int d = Array.IndexOf(DirNames, q[2]);
if (d < 0) throw new Exception("kierunek planu"); b.PlanDir = Dirs[d];
}
else if (f[0] == "E") listEnd = int.Parse(f[1]);
else throw new Exception("nieznany wiersz");
}
if (listLine < _listLines.Length) return;
if (listCount == 0 || listEnd != listCount || _blocks.Count != listCount) throw new Exception("lista ucieta: " + _blocks.Count + "/" + listCount);
if (_planned != 0 && _planned != listCount) throw new Exception("plan niepelny");
for (int n = 0; n < ListRowsPerRun && Budget && listCheck < _blocks.Count; n++, listCheck++)
{
var b = _blocks[listCheck];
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
if (listCheck < _blocks.Count) return;
if (deltaList)
{
for (int n = 0; n < ListRowsPerRun && Budget && linkCheck < _blocks.Count; n++, linkCheck++)
{
var links = listLinks[linkCheck]; links.Sort(); _blocks[linkCheck].Near = links.ToArray();
}
if (linkCheck < _blocks.Count) return;
listLinks.Clear();
}
_loading = false; _completeMissing = _blocks.Count;
var a = (Storage ?? "").Split('|');

if (a.Length == 7 && (a[0] == "SEAI2S" || a[0] == "SEAI2R") && a[1] == _name + _blocks.Count) {
Marks(a[2], _open, 1); if(a[0]=="SEAI2R") Marks(a[3], _ban, 6); int.TryParse(a[4], out _serial);
long.TryParse(a[5],out _who); long.TryParse(a[6],out _session);
}
}
catch (Exception e) { _loading = false; _listErr = "LISTA USZKODZONA: " + e.Message; }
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

int _placeIndex = -1;
int _completeMissing, _completeUnfinished;
bool _configureAfterPlace;
Vector3I _placeX, _placeY, _placeZ, _placeZero, _placeLO, _placeHI;

// Cached witnesses of a straight approach. Check only columns a new block can close.
readonly Dictionary<Vector3I,List<int>> _accessColumns=new Dictionary<Vector3I,List<int>>();
Vector3I[] _accessCell, _accessDir;
bool[] _accessValid;
readonly HashSet<int> _accessSet=new HashSet<int>(), _accessChain=new HashSet<int>();
readonly List<int> _accessTargets=new List<int>();
int _guardBlock=-1, _guardAt, _guardTarget=-1, _virtualBlock=-1, _accessRevision, _guardRevision;
bool _guardBaseline, _ignoreBans;
Vector3I _guardCell, _guardDir;

Vector3I ColumnKey(Vector3I c,int axis) { c[axis]=int.MinValue; return c; }
void AccessColumn(Vector3I c,int i)
{
    for(int a=0;a<3;a++) {
        Vector3I key=ColumnKey(c,a); List<int> list;
        if(!_accessColumns.TryGetValue(key,out list)) { list=new List<int>(); _accessColumns.Add(key,list); }
        if(list.Count==0 || list[list.Count-1]!=i) list.Add(i);
    }
}
void AccessReset()
{
    ClearDeferred();
    _accessColumns.Clear(); _accessCell=new Vector3I[_blocks.Count]; _accessDir=new Vector3I[_blocks.Count]; _accessValid=new bool[_blocks.Count];
    CancelSelection();
}
void CancelSelection()
{
    _guardBlock=_guardTarget=_virtualBlock=_selectBlock=_supportFocus=-1; _ignoreBans=false;
    _accessChain.Clear(); _supportRejected.Clear();
}
bool Crosses(Block b,Vector3I cell,Vector3I dir)
{
    int a=dir.X!=0?0:dir.Y!=0?1:2, r=(a+1)%3, u=(a+2)%3;
    return cell[r]>=b.Min[r]-Clear && cell[r]<=b.Max[r]+Clear && cell[u]>=b.Min[u]-Clear && cell[u]<=b.Max[u]+Clear
        && (dir[a]>0 ? b.Max[a]>cell[a] : b.Min[a]<cell[a]);
}
void AccessChanged(int i)
{
    if(_accessValid==null) return;
    _laneCache.Clear(); _accessRevision++; _accessValid[i]=false; var b=_blocks[i];
    for(int a=0;a<3;a++) {
        int r=(a+1)%3,u=(a+2)%3; Vector3I v=Vector3I.Zero; v[a]=int.MinValue;
        for(v[r]=b.Min[r]-Clear;v[r]<=b.Max[r]+Clear;v[r]++)
        for(v[u]=b.Min[u]-Clear;v[u]<=b.Max[u]+Clear;v[u]++) {
            List<int> list; if(!_accessColumns.TryGetValue(v,out list)) continue;
            for(int j=0;j<list.Count;j++) {
                int k=list[j]; if(_accessValid[k] && Crosses(b,_accessCell[k],_accessDir[k])) _accessValid[k]=false;
                // Grinding opens a route: do not keep an old failure against that route.
                if(b.S==St.Missing) for(int d=0;d<6;d++) _ban.Remove(k*6+d);
            }
        }
    }
}
void BeginGuard(int candidate,Vector3I cell,Vector3I dir)
{
    _guardBlock=candidate; _guardCell=cell; _guardDir=dir; _guardAt=0; _guardTarget=-1; _guardRevision=_accessRevision;
    _accessSet.Clear(); _accessTargets.Clear();
    var b=_blocks[candidate];
    for(int a=0;a<3;a++) {
        int r=(a+1)%3,u=(a+2)%3; Vector3I v=Vector3I.Zero; v[a]=int.MinValue;
        for(v[r]=b.Min[r]-Clear;v[r]<=b.Max[r]+Clear;v[r]++)
        for(v[u]=b.Min[u]-Clear;v[u]<=b.Max[u]+Clear;v[u]++) {
            List<int> list; if(!_accessColumns.TryGetValue(v,out list)) continue;
            for(int j=0;j<list.Count;j++) { int k=list[j]; if(k!=candidate && Pending(k) && _accessSet.Add(k)) _accessTargets.Add(k); }
        }
    }
}
bool Occupied(Vector3I c)
{
    if(_virtualBlock>=0 && c.IsInsideInclusiveEnd(_blocks[_virtualBlock].Min,_blocks[_virtualBlock].Max)) return true;
    return _grid.CubeExists(c);
}
// -2 yields; -1 safe; otherwise the pending block that would lose its last approach.
int GuardStep()
{
    int reads=0;
    while(_guardAt<_accessTargets.Count && Budget && reads<CorridorCellsPerRun) {
        int i=_accessTargets[_guardAt];
        if(!Eligible(i)) { _guardAt++; continue; }
        if(_guardTarget<0) {
            if(_accessValid[i] && !Crosses(_blocks[_guardBlock],_accessCell[i],_accessDir[i])) { _guardAt++; continue; }
            _guardTarget=i; _guardBaseline=false; _virtualBlock=_guardBlock; _ignoreBans=true;
            BeginApproaches(i);
        }
        Vector3I cell,dir;
        int result=ApproachStep(out cell,out dir,CorridorCellsPerRun-reads); reads+=_approachReads;
        if(result==0) return -2;
        if(result>0) {
            _accessValid[i]=true; _accessCell[i]=cell; _accessDir[i]=dir;
            if(_guardBaseline) { _virtualBlock=-1; _ignoreBans=false; return i; }
            _guardAt++; _guardTarget=-1;
        } else if(!_guardBaseline) {
            // Already inaccessible blocks must not deadlock unrelated construction.
            _guardBaseline=true; _virtualBlock=-1; BeginApproaches(i);
        } else { _guardAt++; _guardTarget=-1; }
    }
    _virtualBlock=-1; _ignoreBans=false;
    return _guardAt<_accessTargets.Count ? -2 : -1;
}

// PB exports world coordinates; the player imports them in Terminal > GPS.
const string GpsBegin="[SEAI GPS BEGIN]", GpsEnd="[SEAI GPS END]";
bool _gpsRequested;
double _gpsNextExport;
string _gpsNote="";
void GpsTick()
{
    // An empty list is an update too: otherwise old GPS lines survive forever.
    if(_gpsRequested || _t>=_gpsNextExport) ExportGps();
}
string WithoutGps(string text)
{
    text=text??"";
    int a=text.IndexOf(GpsBegin,StringComparison.Ordinal);
    if(a<0) return text;
    int b=text.IndexOf(GpsEnd,a+GpsBegin.Length,StringComparison.Ordinal);
    if(b<0) return text;
    return text.Remove(a,b+GpsEnd.Length-a);
}
void AppendGps(StringBuilder sb,string name,Vector3D cell)
{
    Vector3D p=Vector3D.Transform(cell*_grid.GridSize,_grid.WorldMatrix);
    var culture=System.Globalization.CultureInfo.InvariantCulture;
    sb.Append("GPS:SEAI ").Append(name).Append(':')
        .Append(p.X.ToString("0.00",culture)).Append(':')
        .Append(p.Y.ToString("0.00",culture)).Append(':')
        .Append(p.Z.ToString("0.00",culture)).Append(":\n");
}
void ExportGps()
{
    // Read already-known entries without waiting for the unrelated queue/approach
    // search to become idle. Positions are stable while placement is complete.
    if(_grid==null || !_full || _placeIndex>=0) return;
    _gpsNextExport=_t+5;
    var sb=new StringBuilder(GpsBegin+"\nGPS zaleglych blokow / pozycja w chwili eksportu.\nCEL = brakujacy/niedokonczony blok. PRZESZKODA = zajeta komorka na najblizszym sprawdzonym podejsciu.\nTo wskazanie miejsca, nie lista wszystkich blokow do usuniecia.\nSkopiuj linie GPS do Terminal > GPS > Nowy ze schowka; Pokaz na HUD.\n");
    int n=0;
    bool recheck=_deferred.Count>0 && _deferredRevision!=_accessRevision;
    foreach(var item in _deferred) {
        // A ground/welded block changes approach geometry. Do not present an old
        // failure as current while the scheduler is busy with its assigned job.
        if(_deferredRevision!=_accessRevision) break;
        int i=item.Key; if(!Pending(i)) continue;
        Vector3I obstacle;
        bool hasObstacle=_deferredObstacle.TryGetValue(i,out obstacle);
        // Also catches removed station blocks that are outside the blueprint scan.
        if(hasObstacle && !_grid.CubeExists(obstacle)) { recheck=true; continue; }
        if(n++>=8) { n=8; sb.Append("Pierwsze 8 zaleglych. Po odslonieciu powtorz gps.\n"); break; }
        var b=_blocks[i];
        sb.Append('#').Append(i).Append(" WARSTWA ").Append(LayerOf(i)+1).Append(' ').Append(Name(b)).Append(" / ").Append(item.Value).Append('\n');
        AppendGps(sb,"B"+i+" CEL",((Vector3D)b.Min+(Vector3D)b.Max)*0.5);
        if(hasObstacle)
            AppendGps(sb,"B"+i+" PRZESZKODA",obstacle);
    }
    if(recheck) sb.Append("Geometria zmieniona: nieaktualne wskazania usuniete, trwa ponowna ocena dojscia.\n");
    else if(n==0) sb.Append("Brak aktualnych zablokowanych celow. Stare wspolrzedne wyczyszczone.\n");
    sb.Append(GpsEnd);
    string original=Me.CustomData??"";
    int a=original.IndexOf(GpsBegin,StringComparison.Ordinal), z=a<0?-1:original.IndexOf(GpsEnd,a+GpsBegin.Length,StringComparison.Ordinal);
    if(a>=0 && z<0) { _gpsNote="GPS: napraw niezamknieta sekcje GPS w Custom Data"; _gpsRequested=false; return; }
    string updated=a>=0 ? original.Substring(0,a)+sb+original.Substring(z+GpsEnd.Length) : original+(original.EndsWith("\n")||original.Length==0?"":"\n")+sb;
    if(updated!=original) Me.CustomData=updated;
    _gpsNote="GPS AUTO: "+n+" celow w Custom Data tego PB / gps = odswiez teraz";
    _gpsRequested=false;
}

// Explicit user policy for the server assembler limit. Keep the original plan
// and physical occupancy: a skipped machine is not a built support or free air.
int _skipCount, _skipMissing, _completeSkipped;

St Look(Block b)
{
    St state=InspectBlock(b);
    b.Skipped=SkipMissingAssemblers && b.K.Type=="Assembler"
        && state!=St.Done && state!=St.Unfinished;
    return state;
}

void ForgetOmitted(int i)
{
    _deferred.Remove(i); _deferredObstacle.Remove(i);
    bool changed=_open.Remove(i);
    for(int d=0;d<6;d++) changed|=_ban.Remove(i*6+d);
    if(_job==i) { _job=-1; _busy=-1; }
    if(_next==i) _next=-1;
    if(_retry==i) _retry=-1;
    if(_selectBlock==i || _supportFocus==i || _guardBlock==i) CancelSelection();
    if(changed) Save();
}

bool ReplacementSupport(Block child,Block skipped)
{
    // The exported machine's mount graph does not describe replacement armour.
    // Accept only an actually occupied adjacent nonterminal cell in that volume.
    int a;
    for(int d=0;d<6;d++) {
        a=d/2; int r=(a+1)%3,u=(a+2)%3;
        Vector3I lo=Vector3I.Max(child.Min,skipped.Min), hi=Vector3I.Min(child.Max,skipped.Max);
        int face=(d%2==0?child.Max[a]+1:child.Min[a]-1);
        if(face<skipped.Min[a] || face>skipped.Max[a]) continue;
        Vector3I v=Vector3I.Zero; v[a]=face;
        for(v[r]=lo[r];v[r]<=hi[r];v[r]++) for(v[u]=lo[u];v[u]<=hi[u];v[u]++)
            if(_grid.CubeExists(v) && _grid.GetCubeBlock(v)==null) return true;
    }
    return false;
}

bool Hangs(Block b)
{
    for(int j=0;j<b.Near.Length;j++) {
        var near=_blocks[b.Near[j]];
        if(near.Skipped) { if(ReplacementSupport(b,near)) return true; }
        else if(near.S!=St.Missing && near.S!=St.Wrong) return true;
    }
    return false;
}

// Miner remains under its original controller. This PB only observes its motion.
bool _stationMoving=true, _motionKnown;
MatrixD _lastStation;
double _motionTime, _stillSince=-1;
void StationMotion()
{
    UpdateParent();
    var m=_grid.WorldMatrix;
    double dt=_t-_motionTime;
    if(!_motionKnown) { _motionKnown=true; _stillSince=_t; }
    else if(dt>0.01) {
        double speed=Vector3D.Distance(m.Translation,_lastStation.Translation)/dt;
        double rotation=Math.Max((m.Forward-_lastStation.Forward).Length(),(m.Up-_lastStation.Up).Length())/dt;
        if(speed>0.05 || rotation>0.002) _stillSince=_t;
    }
    _stationMoving=_t-_stillSince<2;
    _lastStation=m; _motionTime=_t;
}

// A 1.3 m tool sphere reaches several 0.5 m cells. Refresh the neighbourhood
// before selecting the next job, including partially welded terminal blocks.
readonly List<int> _nearBlocks=new List<int>();
int _nearAt;
void QueueNeighbours(Vector3I centre)
{
    _nearBlocks.Clear(); _nearAt=0;
    var seen=new HashSet<int>();
    for(int x=-5;x<=5;x++) for(int y=-5;y<=5;y++) for(int z=-5;z<=5;z++) {
        int index;
        if(_cells.TryGetValue(centre+new Vector3I(x,y,z),out index) && seen.Add(index)) _nearBlocks.Add(index);
    }
}
void NeighboursStep()
{
    bool ran=false;
    for(int n=0;n<12 && Budget && _nearAt<_nearBlocks.Count;n++, _nearAt++) {
        int i=_nearBlocks[_nearAt]; var b=_blocks[i]; St was=b.S;
        b.S=Look(b);
        if(b.S!=was) AccessChanged(i);
        if(b.S==St.Unfinished) _open.Add(i);
        ForgetInspection(i); ran=true;
    }
    if(ran && _nearAt==_nearBlocks.Count) Sort();
}

const int DeviceCount = 112;
const string EmbeddedBlueprint = @"WDL2|MAS.Koparka|Small|291
C|InteriorPlate,Motor,Construction,SteelPlate,LargeTube,Thrust,Computer,Display,MetalGrid,Reactor,BulletproofGlass,SmallTube,RadioCommunication,Detector,PowerCell
T|ConveyorConnector/ConveyorTubeSmallCurved|0*1,1*1,2*1|2
T|Thrust/SmallBlockLargeThrustSciFi|3*1,2*1,4*5,5*12,2*1,3*4|3
T|CargoContainer/SmallBlockLargeContainer|0*55,2*25,6*6,1*8,7*1,0*20|2
T|Reactor/SmallBlockLargeGenerator|3*40,2*9,8*9,4*3,9*95,1*5,6*25,3*20|6
T|Cockpit/SmallBlockCockpit|3*5,2*10,1*1,7*5,6*15,3*5,10*30|4
T|Drill/SmallBlockDrill|3*20,2*30,4*4,1*1,6*1,3*12|4
T|Conveyor/SmallBlockConveyor|0*2,2*4,1*1,0*2|2
T|ConveyorConnector/ConveyorTubeSmall|0*1,1*1,2*1|2
T|Beacon/SmallBlockBeacon|3*1,2*1,11*1,6*1,12*4,3*1|4
T|Gyro/SmallBlockGyro|3*15,2*5,4*1,1*2,6*3,3*10|4
T|OreDetector/SmallBlockOreDetector|3*1,2*2,1*1,6*1,13*1,3*2|4
T|BatteryBlock/SmallBlockBatteryBlock|3*5,2*2,14*20,6*2,2*3,3*20|2
T|ShipConnector/ConnectorMedium|3*15,2*12,11*6,1*6,6*6,3*6|4
T|SensorBlock/SmallBlockSensor|0*5,2*5,6*6,12*1,13*6,3*2|4
T|CubeBlock/SmallBlockArmorBlock|3*1|0
T|ConveyorSorter/SmallBlockConveyorSorter|0*4,2*10,11*5,6*5,1*2,2*2,0*1|4
T|ShipConnector/ConnectorSmall|3*5,2*4,11*2,1*1,6*4,3*2|4
T|CubeBlock/SmallBlockArmorSlope|3*1|0
T|ReflectorLight/SmallBlockFrontLight|3*1,4*1,0*1,2*1,10*2|3
T|RadioAntenna/SmallBlockRadioAntenna|3*1,11*1,2*1,6*1,12*4,3*1|4
T|MyProgrammableBlock/SmallProgrammableBlockReskin|3*1,2*2,4*2,1*1,7*1,6*2,3*1|5
T|TextPanel/TransparentLCDSmall|2*4,6*4,7*3,10*1|2
T|CameraBlock/SmallCameraBlock|3*1,6*3,3*1|1
T|CameraBlock/SmallCameraTopMounted|3*1,6*3,3*1|1
B|0;0,0,0;;;35;57,193
B|1;2,-6,-1;1,-7,-2;4,-6,0;03;5,22,54,55,79,90,274
B|1;-2,-7,-1;-4,-7,-2;-1,-6,0;12;5,22,54,55,61,70,171,274
B|2;0,-3,5;-2,-5,3;2,-1,7;03;4,5,6,7,8,9,10,11,12,13,14,15,16,17,55,56,57,59,60,63,64,65,66,67,81,82,83,84,85,86,99,100,101,102,103,104,105,106,107,108,109,110,133,134,135,183,195,196,197,198,199,208,209,210,211,212,221,271
B|1;-3,-5,2;-4,-7,1;-3,-4,3;31;3,5,6,167,170,176,177,178
B|2;0,-3,0;-2,-5,-2;2,-1,2;30;1,2,3,4,7,9,15,18,19,20,23,35,37,42,48,49,50,51,52,53,54,55,57,61,62,79,80,167,168,169,170,172,173,174,175,202,207,236,237,238,239,240,241,242,243,274
B|1;-3,-5,5;-4,-7,4;-3,-4,6;31;3,4,13,179,180,181,183,190
B|1;4,-5,2;3,-7,1;4,-4,3;31;3,5,8,233,234,235,236,239
B|1;4,-5,5;3,-7,4;4,-4,6;31;3,7,12,221,226,230,231,232
B|1;3,-1,2;3,-2,1;4,1,3;20;3,5,10,233,234,235,240,243
B|1;3,-1,5;3,-2,4;4,1,6;20;3,9,11,230,231,232
B|1;4,-1,8;3,-2,7;4,0,10;41;3,10,107,108,147,199,200,228,229
B|1;4,-6,8;3,-7,7;4,-5,10;41;3,8,85,86,87,96,97,221,222,225,226
B|1;-3,-6,8;-4,-7,7;-3,-5,10;41;3,6,67,68,76,77,99,182,183,189,190
B|1;-4,-1,5;-4,-2,4;-3,1,6;20;3,15,16,179,180,181
B|1;-4,-1,2;-4,-2,1;-3,1,3;20;3,5,14,173,174,176,177,178
B|1;-3,-1,8;-4,-2,7;-3,0,10;41;3,14,102,103,159,185,186,212,213
B|3;0,-3,9;-1,-4,8;1,-2,10;52;3,113,117,121,137
B|4;0,-3,-4;-1,-4,-5;1,-2,-3;53;5,19,20,23,275,276,277
B|1;-3,-3,-4;-3,-4,-6;-2,-2,-3;50;5,18,21,26,35
B|1;2,-3,-4;2,-4,-6;3,-2,-3;50;5,18,24,25,42
B|5;-3,-6,-4;-4,-7,-9;-2,-5,-4;51;19,30
B|1;0,-6,-4;-1,-7,-6;1,-6,-3;53;1,2,171
B|1;0,0,-4;-1,-1,-6;1,0,-3;53;5,18,49,50,51,259,266,267,268
B|5;3,-6,-4;2,-7,-9;4,-5,-4;51;20,44
B|5;3,0,-4;2,-1,-9;4,1,-4;51;20,38
B|5;-3,0,-4;-4,-1,-9;-2,1,-4;51;19,27
B|6;-3,0,-3;;;02;26,28,263
B|0;-3,-1,-3;;;53;27,29
B|0;-3,-1,-2;;;42;28,34
B|0;-3,-6,-3;;;43;21,31
B|0;-3,-5,-3;;;52;30,32
B|0;-3,-5,-2;;;43;31,33
B|7;-3,-4,-2;;;24;32,35
B|7;-3,-2,-2;;;24;29,35
B|6;-3,-3,-2;;;34;5,19,33,34,36
B|7;-3,-3,-1;;;52;35,37
B|6;-3,-3,0;;;41;5,36,166,170,174,270
B|6;3,0,-3;;;02;25,39,260
B|0;3,-1,-3;;;53;38,40
B|0;3,-1,-2;;;42;39,41
B|7;3,-2,-2;;;24;40,42
B|6;3,-3,-2;;;40;5,20,41,43,47
B|7;3,-4,-2;;;30;42,46
B|0;3,-6,-3;;;34;24,45
B|0;3,-5,-3;;;25;44,46
B|0;3,-5,-2;;;34;43,45
B|7;3,-3,-1;;;40;42,48
B|6;3,-3,0;;;30;5,47,151,239,243,269
B|8;0,0,-1;0,0,-2;;41;5,23,50,51
B|1;-2,0,-1;-4,0,-2;-1,1,0;12;5,23,49,57,215
B|1;2,1,-1;1,0,-2;4,1,0;03;5,23,49,57,194
B|9;-2,0,1;;;52;5
B|9;2,0,1;;;52;5
B|10;0,-6,-1;0,-6,-2;;52;1,2,5,274
B|11;0,-6,2;-1,-7,1;1,-6,3;13;1,2,3,5,56,61,62,63,70,71,72,79,80,81,90,91,92,274
B|11;0,-6,5;-1,-7,4;1,-6,6;13;3,55,59,64,65,66,73,74,75,82,83,84,93,94,95
B|12;0,0,2;-1,0,1;1,1,3;21;0,3,5,50,51,195,202,207,208,271
B|13;0,1,-5;;;52;267
B|11;0,-7,8;-1,-7,7;1,-6,9;42;3,56,67,68,69,76,77,78,85,87,89,96,97,98,133,134,135,136,137,138,244,245,246,248,249,250
B|11;0,0,8;-1,0,7;1,1,9;02;3,104,105,106,116,117,118,199,200,201,212,213,214,252,255,256,257
B|14;-2,-6,1;;;52;2,5,55,62,70
B|14;-2,-6,2;;;52;5,55,61,63,71
B|14;-2,-6,3;;;52;3,55,62,64,72
B|14;-2,-6,4;;;52;3,56,63,65,73
B|14;-2,-6,5;;;52;3,56,64,66,74
B|14;-2,-6,6;;;52;3,56,65,67,75
B|14;-2,-6,7;;;52;3,13,59,66,68,76
B|14;-2,-6,8;;;52;13,59,67,69,77,99
B|14;-2,-6,9;;;52;59,68,78,111,132
B|14;-2,-7,1;;;52;2,55,61,71
B|14;-2,-7,2;;;52;55,62,70,72
B|14;-2,-7,3;;;52;55,63,71,73
B|14;-2,-7,4;;;52;56,64,72,74
B|14;-2,-7,5;;;52;56,65,73,75
B|14;-2,-7,6;;;52;56,66,74,76
B|14;-2,-7,7;;;52;13,59,67,75,77
B|14;-2,-7,8;;;52;13,59,68,76,78
B|14;-2,-7,9;;;52;59,69,77,247
B|14;2,-6,1;;;52;1,5,55,80,90
B|14;2,-6,2;;;52;5,55,79,81,91
B|14;2,-6,3;;;52;3,55,80,82,92
B|14;2,-6,4;;;52;3,56,81,83,93
B|14;2,-6,5;;;52;3,56,82,84,94
B|14;2,-6,6;;;52;3,56,83,85,95
B|14;2,-6,7;;;52;3,12,59,84,87,96
B|14;2,-5,8;;;52;3,12,87,88,110,134
B|14;2,-6,8;;;52;12,59,85,86,89,97
B|14;2,-5,9;;;52;86,89,122,138,145
B|14;2,-6,9;;;52;59,87,88,98,146
B|14;2,-7,1;;;52;1,55,79,91
B|14;2,-7,2;;;52;55,80,90,92
B|14;2,-7,3;;;52;55,81,91,93
B|14;2,-7,4;;;52;56,82,92,94
B|14;2,-7,5;;;52;56,83,93,95
B|14;2,-7,6;;;52;56,84,94,96
B|14;2,-7,7;;;52;12,59,85,95,97
B|14;2,-7,8;;;52;12,59,87,96,98
B|14;2,-7,9;;;52;59,89,97,251
B|14;-2,-5,8;;;52;3,13,68,100,111,133
B|14;-2,-4,8;;;52;3,99,101,112,182
B|14;-2,-3,8;;;52;3,100,102,113,159
B|14;-2,-2,8;;;52;3,16,101,103,114
B|14;-2,-1,8;;;52;3,16,102,104,115,213
B|14;-1,-1,8;;;52;3,60,103,105,116
B|14;0,-1,8;;;52;3,60,104,106,117
B|14;1,-1,8;;;52;3,60,105,107,118
B|14;2,-1,8;;;52;3,11,106,108,119,200
B|14;2,-2,8;;;52;3,11,107,109,120
B|14;2,-3,8;;;52;3,108,110,121,147
B|14;2,-4,8;;;52;3,86,109,122,222
B|14;-2,-5,9;;;52;69,99,112,131,136
B|14;-2,-4,9;;;52;100,111,113,130
B|14;-2,-3,9;;;52;17,101,112,114,129,150
B|14;-2,-2,9;;;52;102,113,115,128
B|14;-2,-1,9;;;52;103,114,116,127,214
B|14;-1,-1,9;;;52;60,104,115,117,126
B|14;0,-1,9;;;52;17,60,105,116,118,125
B|14;1,-1,9;;;52;60,106,117,119,124
B|14;2,-1,9;;;52;107,118,120,123,201
B|14;2,-2,9;;;52;108,119,121,142
B|14;2,-3,9;;;52;17,109,120,122,143,158
B|14;2,-4,9;;;52;88,110,121,144
B|14;2,-1,10;;;52;119,124,142,254
B|14;1,-1,10;;;52;118,123,125,255
B|14;0,-1,10;;;52;117,124,126,256
B|14;-1,-1,10;;;52;116,125,127,257
B|14;-2,-1,10;;;52;115,126,128,258
B|14;-2,-2,10;;;52;114,127,129
B|14;-2,-3,10;;;52;113,128,130,149
B|14;-2,-4,10;;;52;112,129,131,272
B|14;-2,-5,10;;;52;111,130,132,139
B|14;-2,-6,10;;;52;69,131,244,247
B|14;-1,-5,8;;;52;3,59,99,135,136
B|14;1,-5,8;;;52;3,59,86,135,138
B|14;0,-5,8;;;52;3,59,133,134,137
B|14;-1,-5,9;;;52;59,111,133,137,139
B|14;0,-5,9;;;52;17,59,135,136,138,140
B|14;1,-5,9;;;52;59,88,134,137,141
B|14;-1,-5,10;;;52;131,136,140,244
B|14;0,-5,10;;;52;137,139,141,245
B|14;1,-5,10;;;52;138,140,145,246
B|14;2,-2,10;;;52;120,123,143
B|14;2,-3,10;;;52;121,142,144,148
B|14;2,-4,10;;;52;122,143,145,273
B|14;2,-5,10;;;52;88,141,144,146
B|14;2,-6,10;;;52;89,145,246,251
B|15;3,-3,8;;;40;11,109,157,158,222,228
B|16;3,-3,10;;;40;143,158,273
B|16;-3,-3,10;;;40;129,150,272
B|6;-3,-3,9;;;24;113,149,159,184,187
B|7;3,-3,1;;;51;48,152
B|7;3,-3,2;;;51;151,153
B|7;3,-3,3;;;51;152,154
B|7;3,-3,4;;;51;153,155
B|7;3,-3,5;;;51;154,156
B|7;3,-3,6;;;51;155,157
B|7;3,-3,7;;;51;147,156
B|6;3,-3,9;;;14;121,147,148,223,227
B|15;-3,-3,8;;;40;16,101,150,160,182,186
B|7;-3,-3,7;;;40;159,161
B|7;-3,-3,6;;;40;160,162
B|7;-3,-3,5;;;40;161,163
B|7;-3,-3,4;;;40;162,164
B|7;-3,-3,3;;;40;163,165
B|7;-3,-3,2;;;40;164,166
B|7;-3,-3,1;;;40;37,165
B|14;-3,-5,0;;;52;4,5,168,170
B|14;-3,-5,-1;;;52;5,167,169
B|14;-3,-4,-1;;;52;5,168,170
B|14;-3,-4,0;;;52;4,5,37,167,169
B|14;-2,-7,-3;;;52;2,22
B|14;-3,-1,-1;;;52;5,173,175
B|14;-3,-1,0;;;52;5,15,172,174
B|14;-3,-2,0;;;52;5,15,37,173,175
B|14;-3,-2,-1;;;52;5,172,174
B|14;-4,-3,1;;;52;4,15,177,270
B|14;-4,-3,2;;;52;4,15,176,178
B|14;-4,-3,3;;;52;4,15,177,179
B|14;-4,-3,4;;;52;6,14,178,180
B|14;-4,-3,5;;;52;6,14,179,181
B|14;-4,-3,6;;;52;6,14,180,185
B|14;-3,-4,8;;;52;13,100,159,183,189
B|14;-3,-4,7;;;52;3,6,13,182,190
B|0;-3,-4,9;;;53;150,272
B|14;-4,-3,7;;;52;16,181,186,190
B|14;-4,-3,8;;;52;16,159,185,187,189
B|14;-4,-3,9;;;52;150,186,188
B|14;-4,-4,9;;;52;187,189
B|14;-4,-4,8;;;52;13,182,186,188,190
B|14;-4,-4,7;;;52;6,13,183,185,189
B|7;0,1,-2;;;51;192,259
B|7;0,1,-1;;;51;191,193
B|0;0,1,0;;;42;0,192
B|14;2,1,1;;;52;51,203
B|14;2,0,3;;;52;3,57,196,202,204
B|14;2,0,4;;;52;3,195,197,205
B|14;2,0,5;;;52;3,196,198,206
B|14;2,0,6;;;52;3,197,199,253
B|14;2,0,7;;;52;3,11,60,198,200
B|14;2,0,8;;;52;11,60,107,199,201
B|14;2,0,9;;;52;60,119,200,254
B|14;2,0,2;;;52;5,57,195,203
B|14;2,1,2;;;52;194,202,204
B|14;2,1,3;;;52;195,203,205
B|14;2,1,4;;;52;196,204,206
B|14;2,1,5;;;52;197,205,253
B|14;-2,0,2;;;52;5,57,208,216
B|14;-2,0,3;;;52;3,57,207,209,217
B|14;-2,0,4;;;52;3,208,210,218
B|14;-2,0,5;;;52;3,209,211,219
B|14;-2,0,6;;;52;3,210,212,220
B|14;-2,0,7;;;52;3,16,60,211,213,252
B|14;-2,0,8;;;52;16,60,103,212,214
B|14;-2,0,9;;;52;60,115,213,258
B|14;-2,1,1;;;52;50,216
B|14;-2,1,2;;;52;207,215,217
B|14;-2,1,3;;;52;208,216,218
B|14;-2,1,4;;;52;209,217,219
B|14;-2,1,5;;;52;210,218,220
B|14;-2,1,6;;;52;211,219,252
B|14;3,-4,7;;;52;3,8,12,222,226
B|14;3,-4,8;;;52;12,110,147,221,225
B|0;3,-4,9;;;53;158,273
B|14;4,-4,9;;;52;225,227
B|14;4,-4,8;;;52;12,222,224,226,228
B|14;4,-4,7;;;52;8,12,221,225,229
B|14;4,-3,9;;;52;158,224,228
B|14;4,-3,8;;;52;11,147,225,227,229
B|14;4,-3,7;;;52;11,226,228,230
B|14;4,-3,6;;;52;8,10,229,231
B|14;4,-3,5;;;52;8,10,230,232
B|14;4,-3,4;;;52;8,10,231,233
B|14;4,-3,3;;;52;7,9,232,234
B|14;4,-3,2;;;52;7,9,233,235
B|14;4,-3,1;;;52;7,9,234,269
B|14;3,-5,0;;;52;5,7,237,239
B|14;3,-5,-1;;;52;5,236,238
B|14;3,-4,-1;;;52;5,237,239
B|14;3,-4,0;;;52;5,7,48,236,238
B|14;3,-1,0;;;52;5,9,241,243
B|14;3,-1,-1;;;52;5,240,242
B|14;3,-2,-1;;;52;5,241,243
B|14;3,-2,0;;;52;5,9,48,240,242
B|14;-1,-6,10;;;52;59,132,139,245,248
B|14;0,-6,10;;;52;59,140,244,246,249
B|14;1,-6,10;;;52;59,141,146,245,250
B|17;-2,-7,10;;;24;78,132,248
B|17;-1,-7,10;;;24;59,244,247,249
B|17;0,-7,10;;;24;59,245,248,250
B|17;1,-7,10;;;24;59,246,249,251
B|17;2,-7,10;;;24;98,146,250
B|17;-2,1,7;;;52;60,212,220
B|17;2,1,6;;;52;198,206
B|17;2,0,10;;;52;123,201,255
B|17;1,0,10;;;52;60,124,254,256
B|17;0,0,10;;;52;60,125,255,257
B|17;-1,0,10;;;52;60,126,256,258
B|17;-2,0,10;;;52;127,214,257
B|6;0,1,-3;;;05;23,191,262,265,267
B|0;2,0,-3;;;13;38,261
B|0;2,1,-3;;;20;260,262
B|7;1,1,-3;;;13;259,261
B|0;-2,0,-3;;;30;27,264
B|0;-2,1,-3;;;21;263,265
B|7;-1,1,-3;;;05;259,264
B|17;1,1,-4;;;35;23,267
B|14;0,1,-4;;;52;23,58,259,266,268,290
B|17;-1,1,-4;;;35;23,267
B|18;4,-3,0;;;50;48,235
B|18;-4,-3,0;;;52;37,176
B|19;0,0,4;;0,0,5;42;3,57
B|16;-3,-4,10;;;40;130,149,184
B|16;3,-4,10;;;40;144,148,223
B|20;0,-6,0;;;24;1,2,5,54,55
B|14;0,-2,-6;;;52;18,276,277,279,288
B|14;-1,-2,-6;;;52;18,275,281,287
B|14;1,-2,-6;;;52;18,275,278,289
B|21;1,-3,-6;;;53;277,279,282
B|21;0,-3,-6;;;53;275,278,280,281
B|21;0,-4,-6;;;53;279,282,283,285
B|21;-1,-3,-6;;;53;276,279,283
B|21;1,-4,-6;;;53;278,280,284
B|21;-1,-4,-6;;;53;280,281,286
B|21;1,-5,-6;;;53;282,285
B|21;0,-5,-6;;;53;280,284,286
B|21;-1,-5,-6;;;53;283,285
B|22;-1,-2,-7;;;53;276
B|22;0,-2,-7;;;53;275
B|22;1,-2,-7;;;53;277
B|23;0,2,-4;;;52;267
E|291";
