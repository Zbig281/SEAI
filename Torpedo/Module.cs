// TP 2.9. Same PB and Track objects as the radar. No IGC or second PB.
// mode: 0 offline, 1 read only, 2 print and wait. launch is a local pulse, never latched.
const double Channel=30,Loss=3;
readonly List<IMyMotorStator> tpMotors=new List<IMyMotorStator>();
readonly List<IMyProjector> projectors=new List<IMyProjector>();
readonly List<IMyShipMergeBlock> merges=new List<IMyShipMergeBlock>();
readonly List<IMyShipWelder> welders=new List<IMyShipWelder>();
IMyMotorStator rotor;
IMyProjector printer;
IMyShipMergeBlock pad;
class Round {
    public IMyShipMergeBlock plug,rail;
    public IMyRemoteControl rc;
    public IMyWarhead head;
    public bool near,armTried,armed;
    public IMyThrust[] jet=new IMyThrust[2];
    public IMyGyro[] gyro=new IMyGyro[2];
    public IMyBatteryBlock[] cell=new IMyBatteryBlock[3];
    public Track target;
    public Vector3D offset,axis,position;
    public long gridId;
    public double birth,meters;
    public bool split,clear,returning,approached,confirmed;
    public int passes;
    public double powerFault=-1;
}
readonly List<Round> flying=new List<Round>(),probes=new List<Round>();
readonly HashSet<long> flightIds=new HashSet<long>();
Round built;
int mode,scan,starts;
double nextCheck,waitUntil,inspectAt,noticeUntil,projectorSince=-1,reprintUntil=-1;
bool welding,printing,tpShowError,soloPrint;
string state="STOP",eventText="",missing="";
bool Tagged(IMyTerminalBlock b){return b!=null&&b.CustomName.IndexOf("[TP]",StringComparison.OrdinalIgnoreCase)>=0;}
bool Same(IMyCubeGrid a,IMyCubeGrid b){return a!=null&&b!=null&&a.EntityId==b.EntityId;}
bool OnHead(IMyTerminalBlock b){
    for(int i=0;i<tpMotors.Count;i++)if(Same(b.CubeGrid,tpMotors[i].TopGrid))return true;
    return false;
}
void Discover(){
    // Only stators on this hull may introduce a small rail. No connector traversal.
    switch(scan++){
        case 1:
            GridTerminalSystem.GetBlocksOfType(tpMotors,b=>Same(b.CubeGrid,Me.CubeGrid)&&b.TopGrid!=null&&b.TopGrid.GridSizeEnum==MyCubeSize.Small);
            if(tpMotors.Count==0)Fail("[TP] Brak malej glowicy rotora szyny");
            return;
        case 2:
            GridTerminalSystem.GetBlocksOfType(projectors,b=>OnHead(b)&&Tagged(b));
            if(projectors.Count!=1){Fail("Maly projektor [TP] na glowicy: "+projectors.Count+" / 1");return;}
            printer=projectors[0];
            foreach(var m in tpMotors)if(Same(m.TopGrid,printer.CubeGrid)){
                if(rotor!=null){Fail("Dwa rotory jednej szyny");return;}
                rotor=m;
            }
            if(rotor==null)Fail("[TP] Odlaczona glowica szyny");
            return;
        case 3:
            GridTerminalSystem.GetBlocksOfType(merges,b=>Same(b.CubeGrid,printer.CubeGrid)&&Tagged(b));
            foreach(var b in merges){
                // If both faces are tagged, the permanent one points away from the head.
                if(merges.Count>1&&Vector3D.Dot(b.GetPosition()-rotor.GetPosition(),b.WorldMatrix.Up)<=0)continue;
                if(pad!=null){Fail("Wiele stalych merge [TP]");return;}
                pad=b;
            }
            if(pad==null||merges.Count>2){Fail("[TP] Sprawdz staly merge na szynie");return;}
            if(merges.Count==2){
                var other=merges[0].EntityId==pad.EntityId?merges[1]:merges[0];
                if(other.Position!=Socket()||!pad.IsConnected){Fail("Obcy drugi merge [TP]");return;}
            }
            return;
        default:
            GridTerminalSystem.GetBlocksOfType(welders,b=>(Same(b.CubeGrid,Me.CubeGrid)||Same(b.CubeGrid,printer.CubeGrid))&&Tagged(b));
            if(welders.Count==0){Fail("Brak spawarek [TP]");return;}
            scan=0;
            if(mode==2)Weld(false);
            return;
    }
}
bool BaseOK(){
    if(rotor==null||pad==null||printer==null||rotor.Closed||pad.Closed||printer.Closed||!Same(rotor.CubeGrid,Me.CubeGrid)||!Same(rotor.TopGrid,pad.CubeGrid)||
       !Same(pad.CubeGrid,printer.CubeGrid)||!Tagged(pad)||!Tagged(printer)||!rotor.IsFunctional||!pad.IsFunctional||!printer.IsFunctional)return false;
    foreach(var w in welders)if(!WelderHere(w)||!w.IsFunctional)return false;
    return true;
}
bool WelderHere(IMyShipWelder w){
    return w!=null&&!w.Closed&&Tagged(w)&&(Same(w.CubeGrid,Me.CubeGrid)||(rotor!=null&&Same(rotor.CubeGrid,Me.CubeGrid)&&Same(w.CubeGrid,rotor.TopGrid)));
}
void Weld(bool on){
    
    if(welding!=on)Log(on?"DRUK | spawarki ON":"DRUK | spawarki OFF");
    welding=on;
    foreach(var w in welders)if(WelderHere(w)&&w.Enabled!=on)w.Enabled=on;
}
Vector3I Up(){return Base6Directions.GetIntVector(pad.Orientation.Up);}
Vector3I Socket(){return pad.Position+Up();}
Vector3I origin,up,right,back;
IMySlimBlock At(int x,int y,int z,string name){
    var b=pad.CubeGrid.GetCubeBlock(origin+x*right+y*up+z*back);
    if(b==null||!b.IsFullIntegrity){
        if(missing=="")missing=(b==null?"BRAK ":"DOSPAWAJ ")+name+" "+x+","+y+","+z;
        return null;
    }
    return b;
}
T Part<T>(int x,int y,int z,string name) where T:class,IMyTerminalBlock{
    var b=At(x,y,z,name);
    if(b==null)return null;
    var f=b.FatBlock as T;
    if(f!=null&&f.IsFunctional&&Same(f.CubeGrid,pad.CubeGrid)){
        if(Me.OwnerId==0||f.HasPlayerAccess(Me.OwnerId))return f;
        if(missing=="")missing="DOSTEP "+name;
    }
    if(missing=="")missing="SPRAWDZ "+name+" "+x+","+y+","+z;
    return null;
}
bool Armor(int z){
    // PB GetCubeBlock hides armor. CubeExists reads occupancy without the terminal filter.
    int y=z==0?1:2;
    if(pad.CubeGrid.CubeExists(origin+y*up+z*back))return true;
    if(missing=="")missing="BRAK PANCERZA 0,"+y+","+z;
    return false;
}
IMyShipMergeBlock Mate(){
    // Single-cell merge faces. Use the actual pair instead of assuming roll alignment.
    if(!pad.IsConnected){
        // RemainingBlocks counts occupied cells, not weld integrity or merge engagement.
        missing="STALY MERGE ROZLACZONY";
        var cell=pad.CubeGrid.GetCubeBlock(Socket());
        var mate=cell==null?null:cell.FatBlock as IMyShipMergeBlock;
        if(mate!=null&&Same(mate.CubeGrid,pad.CubeGrid)&&Vector3D.Dot(mate.WorldMatrix.Up,pad.WorldMatrix.Up)<-.99){
            if(!cell.IsFullIntegrity)missing="DOSPAWAJ MERGE";
            else if(!mate.Enabled)missing="WLACZ MERGE TORPEDY";
        }
        return null;
    }
    for(int i=-1;i<6;i++){
        var step=i<0?Up():Base6Directions.GetIntVector((Base6Directions.Direction)i);
        var b=pad.CubeGrid.GetCubeBlock(pad.Position+step);
        var m=b==null?null:b.FatBlock as IMyShipMergeBlock;
        if(m==null||!m.IsConnected||!Same(m.CubeGrid,pad.CubeGrid))continue;
        if(Vector3D.Dot(m.WorldMatrix.Up,pad.WorldMatrix.Up)>-.99)continue;
        if(Vector3D.Dot(m.GetPosition()-pad.GetPosition(),pad.WorldMatrix.Up)<=0)continue;
        up=step;origin=pad.Position+step;
        return Part<IMyShipMergeBlock>(0,0,0,"MERGE");
    }
    missing="BRAK PARY MERGE";return null;
}
bool JetAt(Vector3I side){
    var b=pad.CubeGrid.GetCubeBlock(origin+up+side);
    return b!=null&&b.FatBlock is IMyThrust;
}
Round ReadRound(){
    missing="";
    var plug=Mate();
    if(plug==null)return null;
    right=-Base6Directions.GetIntVector(plug.Orientation.Forward);
    Vector3I.Cross(ref right,ref up,out back);
    if(!JetAt(right)&&!JetAt(-right)&&(JetAt(back)||JetAt(-back))){
        right=back;Vector3I.Cross(ref right,ref up,out back);
    }
    var r=new Round();r.plug=plug;r.rail=pad;
    if(!Armor(0))return null;
    // The 17-block design has a SmallWarhead above the centre battery. Keep its exact reference.
    if(profile==17||pad.CubeGrid.CubeExists(origin+4*up)){
        profile=17;
        r.head=Part<IMyWarhead>(0,4,0,"BLOK 17");
        if(r.head==null)return null;
    }
    r.rc=Part<IMyRemoteControl>(0,2,0,"RC");
    r.cell[2]=Part<IMyBatteryBlock>(0,3,0,"BATERIA");
    for(int i=0;i<2;i++){
        int d=i*2-1;
        r.jet[i]=Part<IMyThrust>(d,1,0,"SILNIK");r.gyro[i]=Part<IMyGyro>(0,3,d,"GYRO");
        r.cell[i]=Part<IMyBatteryBlock>(0,2,d,"BATERIA");
        if(!Armor(2*d)||!Armor(3*d)||Part<IMyDecoy>(0,2,4*d,"WABIK")==null)return null;
    }
    if(missing!="")return null;
    for(int i=0;i<2;i++)if(Vector3D.Dot(r.jet[i].WorldMatrix.Backward,pad.WorldMatrix.Up)<.999){
        missing="ODWROCONY SILNIK";return null;
    }
    return r;
}
bool Valid(Round r,bool attached){
    if(r==null||r.rc==null||r.rc.Closed||!r.rc.IsFunctional)return false;
    var g=r.rc.CubeGrid;
    if(g==null||Same(g,Me.CubeGrid)||r.plug.Closed||!Same(r.plug.CubeGrid,g)||
       (r.rail!=null&&!r.rail.Closed&&Same(g,r.rail.CubeGrid))!=attached||
       (rotor!=null&&!rotor.Closed&&Same(g,rotor.TopGrid))!=attached)return false;
    for(int i=0;i<2;i++)if(r.jet[i].Closed||r.gyro[i].Closed||!r.jet[i].IsFunctional||!r.gyro[i].IsFunctional||
        !Same(g,r.jet[i].CubeGrid)||!Same(g,r.gyro[i].CubeGrid))return false;
    return true;
}
bool Power(Round r){
    if(!r.rc.IsWorking||r.rc.IsUnderControl||r.rc.IsAutoPilotEnabled)return false;
    foreach(var b in r.cell)if(!b.IsFunctional||
        b.MaxStoredPower<=0||b.CurrentStoredPower<b.MaxStoredPower*.10)return false;
    return true;
}

// Use the same non-friendly grid classes as the LCD. Prefer enemies, then neutrals,
// then NoOwnership. Never substitute a character, expired trace or our own hardware.
bool TargetGrid(Track c){
    if(c.Relation<1||c.Relation>3)return false;
    if(c.Kind!=MyDetectedEntityType.LargeGrid&&c.Kind!=MyDetectedEntityType.SmallGrid)return false;
    if(c.Id==host||c.Id==middleId||c.Id==plateId||pad!=null&&!pad.Closed&&c.Id==pad.CubeGrid.EntityId)return false;
    return !flightIds.Contains(c.Id);
}
Track Pick(){
    var from=Origin();Track best=null;double nearest=double.MaxValue;
    foreach(var q in tracks){
        if(Old(q)||q.Seen<tpSince||!TargetGrid(q))continue;
        double dist=Vector3D.DistanceSquared(q.Position,from);
        if(best==null||q.Relation>best.Relation||q.Relation==best.Relation&&dist<nearest){nearest=dist;best=q;}
    }
    return best;
}
string TpKind(Track c){return c.Relation==3?"WROG":c.Relation==2?"NEUTR.":"BEZ WL.";}
// Distinguish an expired track from an object which the scanner only displays.
string NoTarget(){
    bool old=false;
    foreach(var q in tracks){
        if(Old(q)||q.Seen<tpSince){old=true;continue;}
        if(q.Relation==4)continue;
        if(q.Kind==MyDetectedEntityType.LargeGrid||q.Kind==MyDetectedEntityType.SmallGrid)return "BLOKADA | WLASNY GRID";
        return "CEL NIE JEST GRIDEM";
    }
    return old?"SLAD | BRAK SWIEZEGO POMIARU":"BRAK CELU | CZEKAJ NA GRID";
}
double tpSince;
void Note(string text){
    Log("TP "+text);eventText=text;noticeUntil=now+4;nextFrame=nextReport=now;
}
// World rotations -> local rates of each differently mounted SE gyro.
void Gyros(Round r,Vector3D turn){
    foreach(var g in r.gyro){
        var a=-Vector3D.TransformNormal(turn,MatrixD.Transpose(g.WorldMatrix));
        g.Pitch=(float)a.X;g.Yaw=(float)a.Y;g.Roll=(float)a.Z;
        if(!g.GyroOverride)g.GyroOverride=true;
    }
}
// Only undo arming on this flight's cached head. The replacement on the rail is unrelated.
string SafeHead(Round r){
    if(!r.armTried)return "";
    if(!r.head.Closed){
        r.head.IsArmed=false;
        if(r.head.IsArmed)return "WARHEAD | NIE ROZBROJONO";
        if(r.armed)Log("TP ROZBROJONO | "+r.target.Id);
    }
    r.armTried=false;
    r.armed=false;
    return "";
}
void Cut(Round r){
    if(r.split)flightIds.Remove(r.gridId);
    try{if(SafeHead(r)!="")Log("TP WARHEAD | NIE ROZBROJONO");}
    catch{Log("TP WARHEAD | BLAD ROZBROJENIA");}
    // Touch only the original, individually cached blocks, never a GTS search in flight.
    foreach(var t in r.jet)try{if(!t.Closed&&!Same(t.CubeGrid,Me.CubeGrid)){t.ThrustOverridePercentage=0;t.Enabled=false;}}catch{}
    foreach(var g in r.gyro)try{if(!g.Closed&&!Same(g.CubeGrid,Me.CubeGrid)){g.GyroOverride=false;g.Pitch=0;g.Yaw=0;g.Roll=0;}}catch{}
}
void Release(Round r,Track c){
    mode=2;
    if(printer.GetProperty("KeepProjection")!=null&&!printer.GetValueBool("KeepProjection"))
        printer.SetValueBool("KeepProjection",true);
    printing=true;EndPrint();
    foreach(var w in welders)if(w.Enabled){Note("Blokada spawarek");return;}
    foreach(var b in r.cell){b.Enabled=true;b.ChargeMode=ChargeMode.Discharge;}
    foreach(var t in r.jet){t.ThrustOverridePercentage=0;t.Enabled=true;}
    foreach(var g in r.gyro)g.Enabled=true;
    Gyros(r,Vector3D.Zero);
    r.target=c;r.birth=now;r.axis=pad.WorldMatrix.Up;
    r.offset=r.plug.GetPosition()-pad.GetPosition();
    flying.Add(r);built=null;
    r.plug.Enabled=false; // Moving merge only. No thrust until the two grids are distinct.
    Note("START | "+TpKind(c)+" "+c.Id);state="KANAL ZAJETY";
}
bool ChannelBusy(){
    foreach(var r in flying)if(!r.clear)return true;
    return false;
}
// Only the detached head gets fast checks near its selected radar contact.
// Use a current radar point, never a segment from a past or future pass.
const double BurstM=4,ArmM=20,ProbeM=60;
string Proximity(Round r){
    r.near=false;
    var h=r.head;
    if(h==null||!r.split||!r.clear)return "";
    if(h.Closed||!h.IsFunctional)return "UTRATA WARHEAD";
    var c=r.target;
    double gap=now-c.Seen;
    if(gap<0||gap>1||now-r.birth>180)return SafeHead(r);
    var p=h.GetPosition();
    var shift=c.Velocity*gap-p;
    var diff=c.Position+shift;
    var surface=c.Impact+shift;
    if(surface.LengthSquared()<diff.LengthSquared())diff=surface;
    double d2=diff.LengthSquared();
    r.near=d2<=ProbeM*ProbeM;
    if(!(d2<=ArmM*ArmM))return SafeHead(r);
    if(!tracks.Contains(c)||!TargetGrid(c))return "UTRATA CELU";
    if(!Valid(r,false)||r.plug.IsConnected||!Same(h.CubeGrid,r.rc.CubeGrid)||h.IsSameConstructAs(Me))
        return "BLOKADA WARHEAD | GRID";
    if(r.rail.Closed||Vector3D.DistanceSquared(p,r.rail.GetPosition())<Channel*Channel)return SafeHead(r);
    var box=Me.CubeGrid.WorldAABB;
    if(Vector3D.DistanceSquared(p,Vector3D.Clamp(p,box.Min,box.Max))<64)return SafeHead(r);
    var relative=r.rc.GetShipVelocities().LinearVelocity-c.Velocity;
    bool closing=Vector3D.Dot(diff,relative)>0;
    // Collision arming on the inbound leg only. No timer, no repeated terminal writes.
    if(closing&&!r.armTried){
        r.armTried=true;
        h.IsArmed=true;
        r.armed=h.IsArmed;
        Log((r.armed?"TP UZBROJONO ":"TP BRAK UZBROJENIA ")+Math.Sqrt(d2).ToString("0.00")+" m | "+c.Id);
    }
    if(d2>BurstM*BurstM)return closing?"":SafeHead(r);
    // Keep the 4 m proximity fallback independent of collision arming.
    if(d2>4&&(diff-relative/60).LengthSquared()<d2)return "";
    h.Detonate();
    return "DETONUJ "+Math.Sqrt(d2).ToString("0.00")+" m | "+c.Id;
}
void ProbeRate(){
    if(!running)return;
    probes.Clear();
    foreach(var r in flying)if(r.near)probes.Add(r);
    var rate=UpdateFrequency.Update10;
    if(probes.Count!=0)rate|=UpdateFrequency.Update1;
    if(Runtime.UpdateFrequency!=rate)Runtime.UpdateFrequency=rate;
}
void ProbeOnly(){
    // Update1 only visits the short list of rounds close to their own contacts.
    for(int i=probes.Count-1;i>=0;i--){
        var r=probes[i];
        string end;
        try{end=Proximity(r);}catch{end="BLAD WARHEAD";}
        if(end!=""){Cut(r);flying.Remove(r);Note(end);}
        if(end!=""||!r.near)probes.RemoveAt(i);
    }
    if(probes.Count==0&&Runtime.UpdateFrequency!=UpdateFrequency.Update10)
        Runtime.UpdateFrequency=UpdateFrequency.Update10;
}
string Flight(Round r){
    double age=now-r.birth;
    if(!r.split){
        // The merge flag, TopGrid and individual blocks can change on separate updates.
        if(age>2.5)return r.plug.IsConnected?"MERGE NADAL POLACZONY":rotor==null||rotor.TopGrid==null?"[TP] BRAK GLOWICY SZYNY":"NIEPELNY PODZIAL GRIDA 2.5 s";
        if(r.rail.Closed||rotor==null||rotor.Closed||!Same(rotor.TopGrid,r.rail.CubeGrid)||r.rail.IsConnected||r.plug.IsConnected||
           !Valid(r,false)||r.rc.IsSameConstructAs(Me))return "";
        r.split=true;
        r.rc.DampenersOverride=false;
        Gyros(r,Vector3D.Zero);
        starts++;Note("START #"+starts+" | PROSTO 30 m");
    }
    if(!Valid(r,false)||r.plug.IsConnected)return "Utrata blokow lub polaczenie";
    if(age>180)return "Limit lotu 180 s";
    long id=r.rc.CubeGrid.EntityId;
    if(id!=r.gridId){
        flightIds.Remove(r.gridId);
        r.gridId=id;flightIds.Add(id);
        for(int i=tracks.Count-1;i>=0;i--)if(tracks[i].Id==id)tracks.RemoveAt(i);
    }
    r.position=r.rc.GetPosition();
    if(!Finite(r.position.LengthSquared()))return "BLAD POZYCJI TP";
    // A projector may build the jets disabled. Retry a delayed terminal write on Update10.
    bool ready=true;
    foreach(var t in r.jet){
        if(!t.Enabled){t.Enabled=true;if(!t.Enabled)ready=false;}
        if(t.ThrustOverridePercentage<1f){
            t.ThrustOverridePercentage=1f;
            if(t.ThrustOverridePercentage<.999f)ready=false;
        }
    }
    if(ready&&r.jet[0].IsWorking&&r.jet[1].IsWorking){
        r.powerFault=-1;
        if(!r.confirmed){Log("TP "+id+" | SILNIKI 2/2 ON | OVERRIDE 100%");r.confirmed=true;}
    }
    else if(r.powerFault<0)r.powerFault=now;
    else if(now-r.powerFault>.75)return ready?"SILNIKI | BRAK ZASILANIA":"Brak 100% ciagu silnikow";
    var nose=r.jet[0].WorldMatrix.Backward;
    if(!r.clear){
        // Reference point on both merge faces, relative to the moving launcher.
        if(r.rail.Closed)return "UTRATA SZYNY W KANALE";
        var delta=r.plug.GetPosition()-r.rail.GetPosition()-r.offset;
        r.meters=Vector3D.Dot(delta,r.axis);
        if(age>6||Vector3D.Dot(r.axis,nose)<.985)return "Sprawdz kanal / brak wyjscia";
        if(r.meters<Channel)return ""; // Zero rate, no turn command inside the channel.
        r.clear=true;reprintUntil=now+2.5;Note("WYLOT | DRUK NASTEPNEJ");
        nextCheck=0;
    }
    var c=r.target;
    double gap=now-c.Seen;
    if(gap>Loss||!tracks.Contains(c)||!TargetGrid(c))return "Utrata celu "+c.Id;
    if(r.head!=null){
        try{var end=Proximity(r);if(end!="")return end;}
        catch{return "BLAD WARHEAD";}
    }
    Vector3D to=c.Position+c.Velocity*gap-r.position;
    double d=to.Length();
    if(!(d<60000))return "Nieprawidlowa odleglosc";
    // Close range is not evidence of an impact. At zero separation there is no bearing.
    if(d<.01){Gyros(r,Vector3D.Zero);return "";}
    var dir=to/d;
    var rel=c.Velocity-r.rc.GetShipVelocities().LinearVelocity;
    double closing=-Vector3D.Dot(rel,dir),ahead=Vector3D.Dot(nose,dir);
    if(!r.returning&&(ahead<-.1||r.approached&&closing<-.5)){
        r.returning=true;r.approached=false;
        Note("NAWROT "+(++r.passes)+" | "+c.Id);
    }
    if(ahead>.6&&closing>.5){r.returning=false;r.approached=true;}
    // Cancel transverse drift at full power, with stronger correction near a crossing.
    var side=rel+dir*closing;
    var wish=Vector3D.Normalize(dir*Math.Max(1.5,Math.Min(45,d*.065))+side);
    var turn=Vector3D.Cross(nose,wish);
    double sine=turn.Length(),cosine=Vector3D.Dot(nose,wish);
    // Opposite vectors have a zero cross product. Pick a perpendicular local axis.
    if(sine<1e-5)turn=cosine<0?r.jet[0].WorldMatrix.Up*1.8:Vector3D.Zero;
    else turn*=Math.Min(1.8,Math.Atan2(sine,cosine)*3.2)/sine;
    Gyros(r,turn);
    return "";
}

void EndPrint(){
    Weld(false);
    if(printing&&printer!=null&&!printer.Closed&&rotor!=null&&!rotor.Closed&&Same(rotor.CubeGrid,Me.CubeGrid)&&
       Same(printer.CubeGrid,rotor.TopGrid)&&Tagged(printer)&&printer.Enabled)printer.Enabled=false;
    printing=false;projectorSince=blockedSince=-1;
}
void TpInit(int next){
    if(mode==2)EndPrint();
    soloPrint=false;printError="";profile=0;mode=next;scan=1;rotor=null;printer=null;pad=null;built=null;lastRail="";
    welders.Clear();state="SKAN [TP]";eventText="";noticeUntil=0;
    nextCheck=waitUntil=inspectAt=0;projectorSince=reprintUntil=-1;
}
void Fail(string why){
    // A rail failure cannot invalidate independent references to separated rounds.
    soloPrint=false;built=null;
    if(mode==2)EndPrint();
    mode=scan=0;state=why;
    Note(why);
}
int profile;
string printProgress="",printError="";
double blockedSince=-1;
bool BlockedFor(double seconds){
    if(blockedSince<0)blockedSince=now;
    return now-blockedSince>seconds;
}
string ReadyCount(){return profile==17?"17/17":"16/16";}
bool KnownSize(int n){return n==16||n==17;}
void PrintFault(string text){
    // A projector fault must not interrupt control of a round already outside the rail.
    EndPrint();soloPrint=false;mode=1;state=printError=text;Note(text);
}
void PrintRound(){
    if(!printing){
        printing=true;projectorSince=now;Log("DRUK | projektor ON");
        if(printer.GetProperty("KeepProjection")!=null&&!printer.GetValueBool("KeepProjection"))
            printer.SetValueBool("KeepProjection",true);
        if(!printer.Enabled)printer.Enabled=true;
    }
    if(now-projectorSince>90){PrintFault("Druk >90 s | zasieg / surowce");return;}
    int total=printer.TotalBlocks;
    if(!printer.Enabled||!printer.IsWorking||!printer.IsProjecting||!KnownSize(total)){
        if(welding)Weld(false);
        state=!printer.Enabled||!printer.IsWorking?"PROJEKTOR [TP] OFF":!printer.IsProjecting?"BRAK PROJEKCJI [TP]":"BP "+total+" | WYMAGANE 16 LUB 17";
        if(BlockedFor(5))PrintFault(state);
        return;
    }
    if(printer.RemainingBlocks==0&&!missing.StartsWith("DOSPAWAJ ")){
        Weld(false);state="BP | "+missing;
        if(BlockedFor(6))PrintFault("Pozycja BP / "+missing);
        return;
    }
    blockedSince=-1;
    Weld(true);
    printProgress="DRUK "+(total-printer.RemainingBlocks)+"/"+total;
    state=printProgress+" | "+missing;
    if(missing.StartsWith("DOSPAWAJ "))printProgress=missing;
}
void Rail(bool launch){
    if(!launch&&now<nextCheck)return;
    nextCheck=now+(averageMs>.22?.85:.45);
    if(!rotor.RotorLock||!pad.IsWorking){
        state=!rotor.RotorLock?"Wlacz Rotor Lock":"Wlacz staly merge [TP]";
        if(mode==2)EndPrint();
        if(launch)Note(state);
        return;
    }
    // Cache the loaded profile when the projector is live. Its counters can go to zero when off.
    int n=printer.TotalBlocks;
    if(KnownSize(n)&&profile!=n){profile=n;built=null;}
    // A real, welded round is independent of projection power and stale RemainingBlocks.
    if(launch||built==null||now>=inspectAt||!pad.IsConnected||!Valid(built,true)){
        built=ReadRound();
        inspectAt=now+4;
    }
    if(built==null){
        if(mode==1&&printError!=""){state=printError;if(launch)Note(state);return;}
        state="BP | "+missing;
        if(launch)Note(missing);
        else if(lastRail!=missing&&!printing)Log("TP "+missing);
        lastRail=missing;
        if(mode==2)PrintRound();
        return;
    }
    soloPrint=false;printError="";
    if(lastRail!="OK"){Log("TP "+ReadyCount()+" | MERGE OK");lastRail="OK";}
    bool finished=mode==2&&(printing||welding);
    if(mode==2&&!finished&&printer.Enabled&&printer.IsProjecting&&KnownSize(n)&&printer.RemainingBlocks==0){
        if(printer.GetProperty("KeepProjection")!=null&&!printer.GetValueBool("KeepProjection"))
            printer.SetValueBool("KeepProjection",true);
        printing=true;EndPrint();
    }
    if(finished)EndPrint();
    if(built.head!=null&&(built.head.IsArmed||built.head.IsCountingDown)){
        state="WARHEAD | ROZBROJ I WYLACZ TIMER";if(launch||finished)Note(state);return;
    }
    if(!Power(built)){state="Sprawdz RC / baterie min. 10%";if(launch||finished)Note(state);return;}
    if(finished)Note("GOTOWA "+ReadyCount()+" | RUN LAUNCH");
    Track c=running?Pick():null;
    state="GOTOWA "+ReadyCount()+" | "+(c==null?"brak celu":TpKind(c)+" "+c.Id);
    if(!launch)return;
    if(c==null){Note(NoTarget());return;}
    if(now<waitUntil){Note("ODSTEP STARTOWY");return;}
    if(!BaseOK()||!pad.IsConnected||!built.plug.IsConnected||!Valid(built,true)){Note("SPRAWDZ MERGE");return;}
    Release(built,c);waitUntil=now+1;
}
void AdvanceFlights(){
    for(int i=flying.Count-1;i>=0;i--){
        var f=flying[i];string reason;
        try{reason=Flight(f);}catch{reason="BLAD ODCZYTU LOTU";}
        if(reason=="")continue;
        Cut(f);flying.RemoveAt(i);
        if(!f.clear)Fail(reason);else Note(reason);
    }
}
void TpStep(bool launch){
    try{
        AdvanceFlights();
        if(mode==0){if(launch)Note(state+" | Run druk");return;}
        if(scan!=0){if(launch)Note("TRWA SKAN [TP]");Discover();return;}
        if(ChannelBusy()){state="KANAL ZAJETY";if(launch)Note(state);return;}
        if(!BaseOK()){
            // A merge split may briefly invalidate TopGrid. All printing hardware is OFF here.
            if(now<reprintUntil&&!printing&&!welding){
                state="[TP] CZEKAM NA SZYNE";
                if(launch)Note(state);
                return;
            }
            Fail(rotor.Closed||rotor.TopGrid==null?"[TP] BRAK GLOWICY SZYNY":"[TP] SPRAWDZ MERGE / PROJEKTOR / SPAWARKI");return;
        }
        reprintUntil=-1;
        if(launch){
            var chosen=Pick();
            Log("LAUNCH "+(chosen==null?"brak celu":TpKind(chosen)+" "+chosen.Id)+
                " | merge="+pad.IsConnected+" | BP="+printer.RemainingBlocks+"/"+printer.TotalBlocks+
                " | spaw="+welders.Count);
        }
        Rail(launch);
    }catch(Exception e){Fail("TP | "+e.Message);}
}
void TpReport(){
    report.Append("\nTP 2.9 | ").Append(state);
    if(now<noticeUntil&&eventText!=state)report.Append("\n").Append(eventText);
    if(printing&&printer!=null&&!printer.Closed){
        report.Append("\nBP ").Append(printer.TotalBlocks-printer.RemainingBlocks).Append("/").Append(printer.TotalBlocks)
            .Append(" | DO BUDOWY ").Append(printer.BuildableBlocksCount)
            .Append("\nMERGE ").Append(pad.IsConnected?"OK":"OFF").Append(" | SPAWARKI ").Append(welding?"ON":"OFF");
    }
    if(flightIds.Count>0)report.Append("\nTP W LOCIE ").Append(flightIds.Count);
    foreach(var f in flying)report.Append("\n").Append(f.returning?"NAWROT ":f.clear?"SLEDZE ":f.split?"PROSTO ":"MERGE ").Append(f.clear?f.target.Id.ToString():((int)f.meters+" / 30 m")).Append(f.armed?" | UZBROJONA":"");
}

// A bounded, comment-only log. Never serialize the user's settings through MyIni.
const string LogBegin="; [SEAI TP LOG]",LogEnd="; [/SEAI TP LOG]";
string pending="",lastRail="";
bool logBusy;
void Log(string message){
    string row=message.Replace('\n',' ').Replace('\r',' ');
    if(row.Length>132)row=row.Substring(0,132);
    pending+="; "+DateTime.UtcNow.ToString("HH:mm:ss")+" UTC  "+row+"\n";
}
void Flush(){
    if(pending==""||logBusy)return;
    logBusy=true;
    try{
        string data=Me.CustomData??"",rows="",tail="";
        int p=data.IndexOf(LogBegin,StringComparison.Ordinal);
        if(p>=0){
            int end=data.IndexOf(LogEnd,p+LogBegin.Length,StringComparison.Ordinal);
            if(end<0||p>0&&data[p-1]!='\n')return;
            rows=data.Substring(p+LogBegin.Length,end-p-LogBegin.Length);
            foreach(var ln in rows.Split('\n'))if(ln.Trim().Length!=0&&!ln.StartsWith("; ",StringComparison.Ordinal))return;
            tail=data.Substring(end+LogEnd.Length);
            data=data.Substring(0,p);
        }
        var a=(rows+pending).Split('\n');
        var b=new StringBuilder(data);
        if(data.Length>0&&!data.EndsWith("\n",StringComparison.Ordinal))b.Append('\n');
        b.Append(LogBegin).Append('\n');
        for(int i=Math.Max(0,a.Length-17);i<a.Length;i++)if(a[i].StartsWith("; ",StringComparison.Ordinal))b.Append(a[i]).Append('\n');
        b.Append(LogEnd).Append(tail);
        if(b.Length<98000)Me.CustomData=b.ToString();
    }catch{Echo("TP | blad zapisu logu");}
    finally{pending="";logBusy=false;}
}
public void Main(string argument,UpdateType source){
    try{RunScan(argument,source);}
    finally{Flush();}
}
