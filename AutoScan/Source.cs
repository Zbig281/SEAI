// SEAI AutoScan TP 2.6.11 | auto, druk, kat 1, launch | awaryjnie stop
const string LcdName="[SCAN] RADAR", AxisTag="[SCAN] PRZOD";
const int MaxContacts=24,MaxLenses=40;
const double Expire=1.8, history=600, keep=22;
int cell, sample, shots, online, cursor;
long host, middleId, plateId;
double now, nextReport, nextFrame, cellAt, range=10000, pitchStep=.1, averageMs;
bool running, sweep, trackingShot, taggedCams;
string panelError="", reference="PB";
IMyShipController seat;
IMyCubeGrid middle,plate;
class Drive
{
    public IMyMotorStator Block;
    public long Id;
    public double angle, hardLow, hardHigh, low, high, half, goal, settledAt, progressAt, lastError;
    public int sign=1;
    public int polarity;
    public double probeAngle,probeError;
    public bool probing;
    public bool ready, autoSector;
    public float written;
}
Drive az=new Drive(),el=new Drive();
readonly List<IMyMotorStator> motors=new List<IMyMotorStator>();
readonly List<IMyCameraBlock> cameras=new List<IMyCameraBlock>();
readonly List<IMyCameraBlock> changed=new List<IMyCameraBlock>();
readonly List<IMyShipController> pilots=new List<IMyShipController>();
readonly List<IMyTextPanel> panels = new List<IMyTextPanel>();
readonly IMyTextPanel[] wall = new IMyTextPanel[9];
const int MaxCopies = 12;
readonly List<IMyTextPanel> copies = new List<IMyTextPanel>();
IMyTextPanel cameraLCD;
double cameraFrame;
readonly string[] cameraResult=new string[MaxLenses];
readonly double[] cameraAt=new double[MaxLenses], cameraDist=new double[MaxLenses];
bool tiled, autoWall;

class Track {
    public long Id;
    public Vector3D Position, Velocity, Impact;
    public int misses,hits;
    public double radius;
    public int Relation;
    public MyDetectedEntityType Kind;
    public double Seen, Tried = -100;
}
readonly List<Track> tracks = new List<Track>();
readonly StringBuilder report = new StringBuilder();


bool bootAuto,automatic,stream,continuous;
double nextLift,spinRPM;
bool sectors,aligned,parkOnly,precise;
int viewIndex=-1,nearStep;
bool Viewed(){return viewIndex>=0&&viewIndex<cameras.Count&&CameraHere(cameras[viewIndex]);}
int magnify=1,lastRegion;
readonly int[] phase=new int[MaxLenses];
bool fan;
int healthAt,fanViewer;
double referenceX,referenceY,referenceZ,weight;
readonly bool[] upLens=new bool[MaxLenses],fullLens=new bool[MaxLenses];
readonly double[] capacity=new double[MaxLenses],speed=new double[MaxLenses],due=new double[MaxLenses];
int missedField,trackRun,attempts,confirms,shortLenses;
readonly double[] moments=new double[80],restUntil=new double[MaxLenses];
double trackAt;
int trackCursor;
const int HealthSlice=5;
double aimAz,aimEl;
readonly bool[] followup=new bool[MaxLenses];
double aimSince,steadySince,rpmAt,rpmAngle,measuredRPM;
int bowSample;
double wakeUntil;
readonly List<IMyCameraBlock> powered=new List<IMyCameraBlock>();
public Program()
{
    host=Me.CubeGrid.EntityId;
    bool stopped=Storage=="AS_STOP";
    bool previous=(Storage??"").StartsWith("AS2|",StringComparison.Ordinal);
    Restore();
    bootAuto=!stopped&&(!previous||PlateHere());
    if(!bootAuto){Storage="AS_STOP";PbPanel(0);PbPanel(1);}
    Runtime.UpdateFrequency=bootAuto?UpdateFrequency.Once:UpdateFrequency.None;
    Echo("AUTOSCAN 2.6.11 TP | 1 PB\n"+(bootAuto?"auto / druk / kat 1 / launch":"STOP | Run auto"));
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
    // Compatibility with old block names only. No turret controller is queried.
    return s.Replace("[CTC]", "[SCAN]");
}
int Tile(IMyTextPanel p)
{
    if (!Own(p)) return -1;
    var n = Name(p);
    if(n.Equals(LcdName+" Kamera",StringComparison.OrdinalIgnoreCase))return 10;
    if (n == LcdName) return 0;
    if (n.Length == LcdName.Length + 2 && n.StartsWith(LcdName + " ", StringComparison.Ordinal)
        && n[n.Length-1] >= '1' && n[n.Length-1] <= '9') return n[n.Length-1] - '0';
    return -1;
}
bool Finite(double x) { return !double.IsNaN(x) && !double.IsInfinity(x); }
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
    if (tile > 0 && tile<=9 && autoWall) return tag == 0 && wall[tile-1] == p;
    return tag == tile;
}

void FindScreens()
{
    lcdSync.Clear();
    panelError=""; copies.Clear(); autoWall=tiled=false; Array.Clear(wall,0,9);cameraLCD=null;
    seat=null; reference="PB"; pilots.Clear(); panels.Clear();
    GridTerminalSystem.GetBlocksOfType(pilots, s => Own(s));
    GridTerminalSystem.GetBlocksOfType(panels, p => Tile(p) >= 0);
    int named = 0, main = 0;
    foreach (var s in pilots) if (Own(s) && s.IsFunctional)
    {
        if (Name(s).Contains(AxisTag)) { seat = s; named++; }
        else if (s.IsMainCockpit && named == 0) { seat = s; main++; }
    }
    if (named > 1 || (named == 0 && main > 1)) seat = null;
    if(named==0)
    {
        IMyShipController preferred=null;
        int matches=0;
        foreach(var s in pilots)if(Local(s)&&s.IsFunctional)
        {
            string label=s.CustomName.Trim();
            if(label.StartsWith("M.",StringComparison.OrdinalIgnoreCase)&&
                label.Substring(2).Trim().Replace(" ","").Equals("*ControlSeat",StringComparison.OrdinalIgnoreCase))
            {preferred=s;matches++;}
        }
        if(matches==1)seat=preferred;
    }
    if (seat==null && named == 0 && main == 0)
    {
        int occupied=0;
        foreach(var s in pilots)if(Local(s)&&s.IsFunctional&&s.IsUnderControl){seat=s;occupied++;}
        if(occupied!=1)seat=null;
    }
    if (seat == null && pilots.Count == 1 && Own(pilots[0]) && pilots[0].IsFunctional) seat = pilots[0];
    if (Own(seat)) reference = seat.CustomName;
    int n = 0;
    foreach (var p in panels)
    {
        int ix = Tile(p);
        if (ix < 0) continue;
        if(ix==10){if(cameraLCD==null)cameraLCD=p;else panelError="Powtorzony LCD Kamera";continue;}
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
    if (!tiled && copies.Count == 0 && panelError == "" && cameraLCD==null) panelError = "Brak " + LcdName;
    if (panels.Count-n-(cameraLCD==null?0:1) > MaxCopies) panelError = "Limit kopii: " + MaxCopies;
}

// Only these two explicit TopGrid links may extend the PB's hull boundary.
// Every actuator, raycast and restoration checks its live path and exact block.
bool OnGrid(IMyTerminalBlock b,IMyCubeGrid grid)
{
    if(grid==null||b==null||b.Closed||b.CubeGrid!=grid||Me.CubeGrid.EntityId!=host)return false;
    var at=grid.GetCubeBlock(b.Position);
    return at!=null && at.FatBlock==b;
}
bool AzHere()
{
    return Local(az.Block)&&az.Block.EntityId==az.Id;
}
bool MidHere()
{
    return AzHere()&&az.Block.IsAttached&&middle!=null&&middle!=Me.CubeGrid&&middleId!=host&&
        az.Block.TopGrid==middle&&middle.EntityId==middleId;
}
bool ElHere()
{
    return MidHere()&&OnGrid(el.Block,middle)&&el.Block.EntityId==el.Id;
}
bool PlateHere()
{
    return ElHere()&&el.Block.IsAttached&&plate!=null&&plate!=middle&&plate!=Me.CubeGrid&&
        plateId!=host&&plateId!=middleId&&el.Block.TopGrid==plate&&plate.EntityId==plateId;
}
bool CameraHere(IMyCameraBlock c){return PlateHere()&&OnGrid(c,plate);}
bool CameraName(IMyCameraBlock c)
{
    if(!OnGrid(c,plate))return false;
    string s=Name(c);
    return s.IndexOf("[SCAN] CAM",StringComparison.OrdinalIgnoreCase)>=0 ||
        s.IndexOf("[SCAN] SCAN",StringComparison.OrdinalIgnoreCase)>=0;
}
bool ActiveCamera(IMyCameraBlock c)
{
    return CameraHere(c)&&(!taggedCams||CameraName(c));
}
bool RotorTag(IMyMotorStator m){return Own(m)&&Name(m)=="[SCAN] ROTOR";}
bool HingeTag(IMyMotorStator m)
{
    if(m==null||m.Closed||m.CubeGrid!=middle||!MidHere()||!OnGrid(m,middle))return false;
    string n=Name(m);return n=="[SCAN] HINGE"||n=="[SCAN] ZAWIAS";
}
bool autoHinge;
bool StandardHinge(IMyMotorStator m)
{
    if(m==null||m.Closed||m.CubeGrid!=middle||!MidHere()||!OnGrid(m,middle))return false;
    string type=m.BlockDefinition.SubtypeId;
    return type=="SmallHinge"||type=="MediumHinge"||type=="LargeHinge";
}
bool DriveHere(Drive d){return d==az?AzHere():ElHere();}
bool DriveNamed(Drive d){return d==az?RotorTag(d.Block):autoHinge?StandardHinge(d.Block):HingeTag(d.Block);}
string Bind(string command)
{
    motors.Clear();GridTerminalSystem.GetBlocksOfType(motors,m=>RotorTag(m));
    if(motors.Count!=1)return "Kadlub: [SCAN] ROTOR x1";
    az.Block=motors[0];
    if(!Local(az.Block))return "Rotor poza kadlubem";
    az.Id=az.Block.EntityId;
    if(!az.Block.IsAttached||az.Block.TopGrid==null)return "Brak glowicy rotora";
    middle=az.Block.TopGrid;middleId=middle.EntityId;
    if(!MidHere())return "RADAR | Sprawdz glowice rotora kamer";
    motors.Clear();GridTerminalSystem.GetBlocksOfType(motors,m=>HingeTag(m));
    autoHinge=motors.Count==0;
    if(autoHinge)GridTerminalSystem.GetBlocksOfType(motors,m=>StandardHinge(m));
    if(motors.Count!=1)return "[SCAN] HINGE x1\nna glowicy rotora";
    el.Block=motors[0];
    if(!DriveNamed(el))return "Zawias poza glowica";
    el.Id=el.Block.EntityId;
    if(!el.Block.IsAttached||el.Block.TopGrid==null)return "Brak glowicy zawiasu";
    plate=el.Block.TopGrid;plateId=plate.EntityId;
    if(!PlateHere())return "Sprawdz plyte kamer";
    cameras.Clear();
    if(parkOnly){foundCams=0;taggedCams=false;return "";}
    GridTerminalSystem.GetBlocksOfType(cameras,c=>c!=null&&!c.Closed&&c.CubeGrid==plate&&OnGrid(c,plate));
    foundCams=cameras.Count;
    taggedCams=false;foreach(var c in cameras)if(CameraName(c)){taggedCams=true;break;}
    if(taggedCams)for(int i=cameras.Count-1;i>=0;i--)if(!CameraName(cameras[i]))cameras.RemoveAt(i);
    if(cameras.Count<1||cameras.Count>MaxLenses)return "Za zawiasem: 1-40 kamer\nWidoczne: "+cameras.Count;
    if(cameras.Count>20&&(command=="auto"||command=="sektory"||command=="start"))
    {
        fan=true;stream=sectors=sweep=burst=false;ahead=true;
        cameras.Sort((a,b)=>a.EntityId.CompareTo(b.EntityId));
        InitFan();
    }
    if(sectors)
    {
        if(!ForceSeat())return "Oznacz fotel [SCAN] PRZOD";
        if(cameras.Count<9)return "Sektory: wymagane 9-40 kamer";
        cameras.Sort((a,b)=>a.EntityId.CompareTo(b.EntityId));
    }
    return "";
}
void SaveState()
{
    var s=new StringBuilder("AS2|").Append(host).Append("|").Append(az.Id).Append("|").Append(middleId)
        .Append("|").Append(el.Id).Append("|").Append(plateId)
        .Append("|").Append((int)Math.Round(az.written*100000)).Append("|").Append((int)Math.Round(el.written*100000));
    // Only read blocks still on this plate. Restore checks the full path again.
    if(PlateHere())
    {
        foreach(var c in changed)if(!c.Closed&&c.CubeGrid==plate)s.Append("|").Append(c.EntityId);
        foreach(var c in powered)if(!c.Closed&&c.CubeGrid==plate)s.Append("|P").Append(c.EntityId);
    }
    Storage=s.ToString();
}
void Release(Drive d)
{
    if(d.written!=0&&DriveHere(d)&&Math.Abs(d.Block.TargetVelocityRPM-d.written)<.0005&&DriveHere(d))
        d.Block.TargetVelocityRPM=0;
    d.written=0;
}
void Restore()
{
    var p=(Storage??"").Split('|');Storage="";
    long g,id;int ar,er;
    if(p.Length<8||p[0]!="AS2"||!long.TryParse(p[1],out g)||g!=host||
        !long.TryParse(p[2],out az.Id)||!long.TryParse(p[3],out middleId)||
        !long.TryParse(p[4],out el.Id)||!long.TryParse(p[5],out plateId)||
        !int.TryParse(p[6],out ar)||!int.TryParse(p[7],out er))return;
    az.Block=GridTerminalSystem.GetBlockWithId(az.Id) as IMyMotorStator;
    if(!AzHere()||!RotorTag(az.Block))return;
    az.written=ar*.00001f;Release(az);
    middle=az.Block.TopGrid;if(!MidHere())return;
    el.Block=GridTerminalSystem.GetBlockWithId(el.Id) as IMyMotorStator;
    if(!ElHere()||(!HingeTag(el.Block)&&!StandardHinge(el.Block)))return;
    el.written=er*.00001f;Release(el);
    plate=el.Block.TopGrid;if(!PlateHere())return;
    for(int i=8;i<p.Length && i<8+2*MaxLenses;i++)
    {
        bool power=p[i].StartsWith("P",StringComparison.Ordinal);
        if(!long.TryParse(power?p[i].Substring(1):p[i],out id))continue;
        var c=GridTerminalSystem.GetBlockWithId(id) as IMyCameraBlock;
        if(!CameraHere(c)||c.EntityId!=id)continue;
        if(power){if(c.Enabled&&CameraHere(c))c.Enabled=false;}
        else if(c.EnableRaycast&&CameraHere(c))c.EnableRaycast=false;
    }
}
void Halt(string reason)
{
    foreach(var f in flying)Cut(f);
    flying.Clear();probes.Clear();flightIds.Clear();soloPrint=false;headLost=-1;
    if(mode!=0)Fail("TP STOP");
    Release(az);Release(el);
    foreach(var c in changed)if(CameraHere(c)&&c.EnableRaycast&&CameraHere(c))c.EnableRaycast=false;
    foreach(var c in powered)if(CameraHere(c)&&c.Enabled&&CameraHere(c))c.Enabled=false;
    powered.Clear();changed.Clear();Storage=reason=="Recznie"?"AS_STOP":"";
    if(reason!="Zmiana trybu")Log("RADAR STOP | "+reason);
    stopReason=reason;
    if(running||copies.Count>0||tiled)Blank();
    running=sweep=ahead=automatic=stream=sectors=bootAuto=false;Runtime.UpdateFrequency=UpdateFrequency.None;
    PbPanel(0);PbPanel(1);
    Echo("AUTOSCAN 2.6.11 TP | 1 PB | STOP\n"+reason+"\nRun auto");
}
// Keep a continuous angle across the rotor's +/-180 and 0/360 transitions.
// Hardware limits are read-only. For open travel use a finite local search sector.
string ReadAxis(Drive d,bool setup)
{
    double lo=d.Block.LowerLimitDeg,hi=d.Block.UpperLimitDeg,a=d.Block.Angle*180.0/Math.PI;
    if(double.IsNaN(lo)||double.IsNaN(hi)||!Finite(a))return "Blad odczytu osi";
    bool openLo=lo<=-360.5,openHi=hi>=360.5;
    if(openLo)lo=-1e9;
    if(openHi)hi=1e9;
    if(!Finite(lo)||!Finite(hi)||hi-lo<.08)return "Sprawdz granice osi\nZakres za waski";
    if(setup)
    {
        if(openLo&&openHi)a=DisplayAngle(a);
        d.hardLow=lo;d.hardHigh=hi;
        if(a<lo-.15)a+=360*Math.Ceiling((lo-a-.15)/360);
        if(a>hi+.15)a-=360*Math.Ceiling((a-hi-.15)/360);
    }
    else
    {
        if(Math.Abs(d.hardLow-lo)>.005||Math.Abs(d.hardHigh-hi)>.005)return "Zmiana limitow";
        a+=360*Math.Round((d.angle-a)/360);
    }
    if(a<lo-.15||a>hi+.15)return "Kat poza limitami osi";
    d.angle=a;
    if(setup)
    {
        bool fullHinge=d==el && lo<=-89.99 && hi>=89.99;
        d.autoSector=d.half>0||openLo||openHi||fullHinge||hi-lo>=359.99;
        double span=d.half>0?d.half:(d==az?3:1);
        d.low=d.autoSector?Math.Max(lo,a-span):lo;
        d.high=d.autoSector?Math.Min(hi,a+span):hi;
        if(sectors&&d.half==0){d.low=lo;d.high=hi;}
        if(stream&&d==az)
        {
            continuous=openLo&&openHi&&d.half==0;
            if(continuous){d.low=lo;d.high=hi;}
            else if(d.half==0&&(openLo||openHi||hi-lo>=359.99))
            {d.low=Math.Max(lo,a-60);d.high=Math.Min(hi,a+60);}
        }
        if(d.high-d.low<.08)return "Za waski sektor osi";
    }
    if(a<d.low-.15||a>d.high+.15)return "Poza sektorem skanu";
    return "";
}
string CheckAxis(Drive d,bool setup)
{
    if(!DriveHere(d)||!DriveNamed(d))return "Brak osi";
    var m=d.Block;
    if(!sweep)
    {
        d.angle=DisplayAngle(m.Angle*180.0/Math.PI);
        return Finite(d.angle)?"":"Blad odczytu osi";
    }
    return CheckDrive(d,setup);
}
string motionBlocked="";
string CheckDrive(Drive d,bool setup)
{
    var m=d.Block;
    if(!m.IsWorking||m.RotorLock)return "Zasilanie / Rotor Lock";
    if(!Finite(m.Torque)||m.Torque<=0)return "Ustaw Torque > 0";
    if(!Finite(m.BrakingTorque)||m.BrakingTorque<0)return "Bledne Braking Torque";
    if(!Finite(m.TargetVelocityRPM)||Math.Abs(m.TargetVelocityRPM-d.written)>.0005)
        return "Przejecie reczne / RPM";
    return ReadAxis(d,setup);
}
bool ScanAllowed(IMyCameraBlock c){return ActiveCamera(c)&&Available(c);}
bool Available(IMyCameraBlock c)
{
    if(!c.IsWorking)return false;
    double cap=c.RaycastDistanceLimit;
    return Finite(cap)&&(cap==-1||cap>=(fan?100:range))&&c.RaycastConeLimit>=pitchStep;
}
double requested,rate,passAt,lensLimit;
int focusSetting;
double spacingDeg=2,fanCone=45;
int foundCams,readyCount;
bool flyby,burst;
// Only a positive hardware limit can reduce the requested scan distance.
void FitRange()
{
    // Sectors require a common distance for the whole array.
    bool common=sectors;
    shortLenses=0;
    double usableLimit=common?double.MaxValue:0;
    bool any=false;
    foreach(var c in cameras)
    {
        if(!(fan?OnGrid(c,plate):ActiveCamera(c))||(!c.IsWorking&&(!fan||!c.IsFunctional))||c.RaycastConeLimit<pitchStep)continue;
        double cap=c.RaycastDistanceLimit;
        if(!Finite(cap)||cap!=-1&&cap<100)continue;
        if(fan)
        {
            fanCone=Math.Min(fanCone,c.RaycastConeLimit);
            if(cap>=0&&cap<requested)shortLenses++;
        }
        if(cap==-1)cap=double.MaxValue;
        usableLimit=common?Math.Min(usableLimit,cap):Math.Max(usableLimit,cap);
        any=true;
    }
    lensLimit=!any?0:usableLimit==double.MaxValue?-1:usableLimit;
    range=any?Math.Min(requested,usableLimit):requested;
}
string CameraFault()
{
    int off=0,broken=0,power=0,limited=0,cone=0,denied=0;
    double cap=0;
    foreach(var c in cameras)
    {
        if(!CameraHere(c))continue;
        if(!c.IsFunctional)broken++;
        else if(!c.IsWorking){if(!c.Enabled)off++;else power++;}
        else if(c.RaycastDistanceLimit!=-1&&c.RaycastDistanceLimit<range)
        {limited++;cap=Math.Max(cap,c.RaycastDistanceLimit);}
        else if(c.RaycastConeLimit<pitchStep)cone++;
        else denied++;
    }
    string title=off>0?"Wlacz kamery":broken>0?"Napraw kamery":power>0?"Kamery bez zasilania":
        limited>0?"Limit kamer "+Metres(cap):cone>0?"Stozek za waski":"Raycast niedostepny";
    return title+"\nWybrane "+cameras.Count+"/"+foundCams+(taggedCams?" [SCAN] CAM":"")+
        "\nOFF "+off+"  Uszk. "+broken+"  Prad "+power+
        "\nLimit "+limited+"  Kat "+cone+"  Ray "+denied;
}
readonly bool[] armedLens=new bool[MaxLenses];
double charge;
Vector3D scanAxis,scanUp;
string CheckCameras()
{
    online=readyCount=0;charge=rate=0;
    int viewer=-1;
    // CheckHead already confirmed both mechanical links for this read pass.
    for(int i=0;i<cameras.Count;i++)
    {
        var c=cameras[i];
        if(!OnGrid(c,plate)||(taggedCams&&!CameraName(c)))return "Zmiana plyty / kamer";
        if(!Available(c))continue;
        if(!c.EnableRaycast)
        {
            if(armedLens[i])return "Raycast wylaczony recznie";
            if(!ActiveCamera(c))return "Utrata kamery";
            c.EnableRaycast=true;
            if(!ActiveCamera(c)||!c.EnableRaycast)continue;
            changed.Add(c);
        }
        armedLens[i]=true;
        if((precise||automatic&&ahead)&&c.IsActive)viewer=viewer==-1?i:-2;
        if(online==0){scanAxis=c.WorldMatrix.Forward;scanUp=c.WorldMatrix.Up;}
        if(Vector3D.Dot(scanAxis,c.WorldMatrix.Forward)<.99999)return "Ustaw kamery rownolegle";
        if(c.CanScan(range))readyCount++;
        rate+=Math.Max(0,c.RaycastTimeMultiplier)*1000.0/range;
        charge+=Math.Min(1,c.AvailableScanRange/range);online++;
    }
    if(viewer!=viewIndex){viewIndex=viewer;nearStep=0;nextReport=nextFrame=now;}
    if(online==0)
    {
        if(automatic&&now<wakeUntil&&az.written==0&&el.written==0)return "";
        return CameraFault();
    }
    charge/=online;
    return "";
}
string CheckHead(bool setup)
{
    if(!MidHere())return "RADAR | Odlaczona glowica rotora kamer";
    if(!ElHere()||!PlateHere())return "Zawias / plyta odlaczona";
    if(sectors&&!parkOnly&&!ForceSeat())return "Brak fotela [SCAN] PRZOD";
    if(fixedSeat&&ahead&&!ForceSeat())
    {
        if(!automatic)return "Brak wybranego kokpitu";
        fixedSeat=false;seat=null;
    }
    string err=CheckAxis(az,setup);
    if(err!="")return "Rotor: "+err;
    err=CheckAxis(el,setup);
    if(err!="")return "Hinge: "+err;
    motionBlocked="";
    if(parkOnly)return "";
    if(!ahead&&!sweep)
    {
        err=CheckDrive(az,true);
        if(err!="")motionBlocked="Rotor: "+err;
        else
        {
            err=CheckDrive(el,true);
            if(err!="")motionBlocked="Hinge: "+err;
        }
    }
    return fan?CheckFan():CheckCameras();
}
// 21-40 parallel lenses. Divide azimuth/elevation on a shared reference sphere.
bool fanReady,series;
int spareCount,spareCursor,bonusShots;
readonly bool[] spare=new bool[MaxLenses];
void InitFan()
{
    healthAt=missedField=readyCount=trackRun=attempts=confirms=0;fanViewer=-1;
    series=false;spareCount=bonusShots=0;spareCursor=0;Array.Clear(spare,0,MaxLenses);
    trackAt=now;trackCursor=13;Array.Clear(restUntil,0,MaxLenses);
    charge=weight=rate=0;fanReady=false;cursor=12;fanCone=45;spacingDeg=1.0/FanUnits();
    Array.Clear(upLens,0,MaxLenses);Array.Clear(fullLens,0,MaxLenses);
    Array.Clear(capacity,0,MaxLenses);Array.Clear(speed,0,MaxLenses);Array.Clear(due,0,MaxLenses);
    var b=cameras[0].WorldMatrix;
    Vector3D sum=Vector3D.Zero;
    foreach(var c in cameras)sum+=c.GetPosition()-b.Translation;
    sum/=cameras.Count;
    referenceX=Vector3D.Dot(sum,b.Right);referenceY=Vector3D.Dot(sum,b.Up);referenceZ=Vector3D.Dot(sum,b.Forward);
}
double Reach(IMyCameraBlock c)
{
    double cap=c.RaycastDistanceLimit;
    return cap<0?range:Math.Min(cap,range);
}
void LensState(int i,bool usable,double metres,double perSecond)
{
    if(usable!=upLens[i]){online+=usable?1:-1;upLens[i]=usable;}
    double limit=usable?Reach(cameras[i]):range;
    bool extra=usable&&metres>=2*limit;
    if(extra!=spare[i]){spareCount+=extra?1:-1;spare[i]=extra;}
    bool full=usable&&metres>=limit;
    if(full!=fullLens[i]){readyCount+=full?1:-1;fullLens[i]=full;}
    weight-=capacity[i];rate-=speed[i];
    capacity[i]=usable?Math.Min(1,metres/limit):0;
    speed[i]=usable?Math.Max(0,perSecond)/range:0;
    weight+=capacity[i];rate+=speed[i];
    charge=online==0?0:Math.Min(1,Math.Max(0,weight/online));
    due[i]=now+(!usable?1:full?0:perSecond>0?(limit-metres)/perSecond:.5);
}
string CheckFan()
{
    if(!OnGrid(cameras[0],plate))return "Zmiana plyty / kamer";
    var frame=cameras[0].WorldMatrix;
    scanAxis=frame.Forward;scanUp=frame.Up;
    // Amortize arming, charge and health checks across updates.
    for(int k=0;k<HealthSlice;k++)
    {
        // Charge the centre lens and the first handoff group together.
        int i=(12+healthAt++)%cameras.Count;
        var c=cameras[i];
        if(!OnGrid(c,plate)||(taggedCams&&!CameraName(c)))return "Zmiana plyty / kamer";
        if(Vector3D.Dot(scanAxis,c.WorldMatrix.Forward)<.99999)return "Ustaw kamery rownolegle";
        if(!fanReady&&!armedLens[i]&&!c.Enabled&&c.IsFunctional&&ActiveCamera(c))
        {c.Enabled=true;powered.Add(c);}
        if(!Available(c))LensState(i,false,0,0);
        else
        {
            if(!c.EnableRaycast)
            {
                if(armedLens[i])return "Raycast wylaczony recznie";
                if(!ActiveCamera(c))return "Utrata kamery";
                c.EnableRaycast=true;
                if(!ActiveCamera(c)||!c.EnableRaycast)return "Brak Raycast K"+(i+1);
                changed.Add(c);
            }
            armedLens[i]=true;
            LensState(i,true,c.AvailableScanRange,c.RaycastTimeMultiplier*1000.0);
            if(c.IsActive)fanViewer=fanViewer==-1?i:-2;
        }
        if(healthAt==cameras.Count)
        {
            if(!fanReady||viewIndex!=fanViewer)
            {
                nextReport=nextFrame=cameraFrame=passAt=now;cursor=12;
                Array.Clear(phase,0,MaxLenses);
            }
            viewIndex=fanViewer;fanViewer=-1;healthAt=0;fanReady=true;
            break;
        }
    }
    return "";
}
double FanUnits(){return cameras.Count>25?15:5;}
double FanWidth()
{
    double room=fanCone-Math.Max(Math.Abs(aimAz),Math.Abs(aimEl));
    return Math.Min(spacingDeg*FanUnits()/magnify,2*Math.Max(0,room));
}
double FanStep(){return FanWidth()/FanUnits();}
string FanLabel(){return "KAT "+FanWidth().ToString("0.###")+"°";}
void FanOffset(int i,out double x,out double y)
{
    int n=phase[i];
    // K13 periodically returns to the centre. All ordinary samples stay
    // strictly inside the owning cell, including the 15 outer sectors.
    double u=n==0||i==12&&n%2==0?.5:.03+.94*((n*.618033989)%1);
    double v=n==0||i==12&&n%2==0?.5:.03+.94*((n*.414213562)%1);
    if(i<25){x=i%5-2+u-.5;y=2-i/5+v-.5;return;}
    // Stagger outer depths. Sample the full perimeter early, instead of
    // concentrating every outer lens on the same ring for a whole pass.
    int rim=i-25;
    u=n==0?.5:.015+.97*((n*.618033989+rim*.3571)%1);
    v=n==0&&rim%4==0?.985:.015+.97*((n*.414213562+rim*.618033989)%1);
    double a=2*Math.PI*(rim+u)/(cameras.Count-25);
    x=Math.Cos(a);y=Math.Sin(a);
    double r=(2.5+5*v)/Math.Max(Math.Abs(x),Math.Abs(y));
    x*=r;y*=r;
}
// A search field belongs to one camera. A contact belongs to the whole array.
Track PickTrack()
{
    Track best=null;
    double score=0;
    foreach(var t in tracks)
    {
        if(t.Relation==4)continue;
        double age=now-t.Seen,wait=now-Math.Max(t.Seen,t.Tried);
        double gap=age>30?4:age>4?1:t.hits==1||t.misses>0?.14:t.Velocity.LengthSquared()>=1?.14:.45;
        if(wait<gap)continue;
        double rank=wait/gap*(t.Relation==3?1.25:1);
        if(rank>score){best=t;score=rank;}
    }
    return best;
}
Vector3D Predict(Track t,MatrixD b)
{
    double age=now-t.Seen;
    int n=t.misses,k=n%8;
    var aim=(k==1?t.Position:t.Impact)+t.Velocity*age;
    if(k==3)aim=t.Impact;
    else if(k==2||k==5||k==6||k==7)
    {
        double a=n*2.39996323;
        double r=Math.Min(240,t.radius*.45+age*(1+n%5));
        aim+=(b.Right*Math.Cos(a)+b.Up*Math.Sin(a))*r;
    }
    return aim;
}
void FanRay(int i,IMyCameraBlock c,Vector3D point,Track retry)
{
    var ray=point-c.GetPosition();
    var hit=c.Raycast(point);RecordRay(ray);RememberRay(i,c,hit);
    double regen=c.RaycastTimeMultiplier*1000.0;
    LensState(i,true,c.AvailableScanRange,regen);
    double spent=ray.Length()/range/Math.Max(.00001,rate);
    if(retry==null){phase[i]++;trackRun=0;}
    else
    {
        followup[i]=true;retry.Tried=now;retry.misses++;trackRun++;attempts++;
        // Leave charging time for long sweeps even with multiple targets.
        restUntil[i]=now+ray.Length()*1.85/Math.Max(1,regen);
        trackAt=now+spent*1.85;
    }
    moments[shots%moments.Length]=now;shots++;
    var contact=Accept(hit);
    if(retry!=null&&contact==retry)confirms++;
    if(contact!=null&&contact.hits==1||shots==1)nextFrame=nextReport=now;
    passAt=Math.Max(now-.167,passAt)+spent;
}
// Charge for a close confirmation need not cover the full search radius.
bool Follow(MatrixD b)
{
    var t=PickTrack();
    if(t==null)return false;
    var aim=Predict(t,b);
    double margin=Math.Max(35,t.radius*1.5+10+t.Velocity.Length()*.15)+Math.Min(t.misses,10)*20;
    int checkedLenses=0;
    for(int k=0;k<cameras.Count&&checkedLenses<4&&Budget();k++)
    {
        int i=trackCursor;trackCursor=(trackCursor+1)%cameras.Count;
        if(!upLens[i]||now<restUntil[i])continue;
        checkedLenses++;
        var c=cameras[i];
        if(!ActiveCamera(c)){Halt("Zmiana plyty / kamer");return false;}
        if(!c.EnableRaycast){Halt("Raycast wylaczony recznie");return false;}
        if(!Available(c))continue;
        var origin=c.GetPosition();
        var delta=aim-origin;
        double d=delta.Length(),reach=Reach(c);
        if(!Finite(d)||d<1||d>range||Vector3D.Dot(delta,b.Forward)<=0)
        {t.Tried=now;t.misses++;return false;}
        if(d>reach)continue;
        var ray=delta/d;
        if(Math.Abs(Bearing(ray,b))>c.RaycastConeLimit||Math.Abs(Elevation(ray,b))>c.RaycastConeLimit)
        {t.Tried=now;t.misses++;return false;}
        double cost=Math.Min(reach-.01,d+margin);
        var point=origin+ray*cost;
        if(!c.CanScan(cost)||!c.CanScan(point))continue;
        FanRay(i,c,point,t);return true;
    }
    // A group of short or uncharged lenses should not monopolize the queue.
    if(checkedLenses>0)t.Tried=now;
    return false;
}
string ScanRate()
{
    int n=0;
    while(n<shots&&n<moments.Length&&now-moments[(shots-1-n)%moments.Length]<4.99999)n++;
    return (n*.2).ToString("0.0")+" /s";
}
string FanStatus()
{
    int live=0,lost=0;
    foreach(var t in tracks)if(t.Relation!=4)
    {
        if(Old(t)||t.misses>0)lost++;
        else live++;
    }
    if(live+lost==0)return lastRegion==0?"LADOWANIE":"K"+lastRegion+"  "+lastRay;
    return live==0?"SZUKAM "+lost:"SLEDZE "+live+(lost>0?" SZUKAM "+lost:"");
}
void FanScan()
{
    if(!fanReady||online==0||rate<.00001||!Budget())return;
    bool follow=tracks.Count>0&&now+.001>=trackAt;
    bool extra=series&&spareCount>0&&averageMs<.18;
    if(!follow&&!extra&&now+.001<passAt)return;
    if(!CameraHere(cameras[0])){Halt("Zmiana plyty / kamer");return;}
    var b=cameras[0].WorldMatrix;
    var eye=Viewed()?cameras[viewIndex].GetPosition():
        b.Translation+b.Right*referenceX+b.Up*referenceY+b.Forward*referenceZ;
    double step=FanStep();
    if(step<=0){Halt("Cel poza katem kamer");return;}
    // Update10 allows 6 callbacks/s. At 10 km 40 standard lenses supply
    // 8 rays/s, so sometimes two are due. Never dump a warm array at once.
    int limit=averageMs>.22?1:2,used=0,tries=0;
    if(follow&&(limit>1||trackRun==0||now+.001<passAt)&&Follow(b))used++;
    if(!running)return;
    for(int k=0;k<cameras.Count&&used<limit&&Budget();k++)
    {
        bool bonus=now+.001<passAt;
        int i;
        if(bonus)
        {
            if(!extra||spareCount==0)break;
            i=spareCursor;spareCursor=(i+1)%cameras.Count;
            if(!spare[i])continue;
        }
        else{i=cursor;cursor=(cursor+1)%cameras.Count;}
        if(!upLens[i]||now+.00001<due[i])continue;
        var c=cameras[i];
        if(!ActiveCamera(c)){Halt("Zmiana plyty / kamer");return;}
        if(!c.EnableRaycast){Halt("Raycast wylaczony recznie");return;}
        double reach=Reach(c);
        if(!Available(c)||!c.CanScan(reach)||bonus&&c.AvailableScanRange<2*reach)
        {if(++tries>=3)break;continue;}
        var origin=c.GetPosition();
        double x,y;FanOffset(i,out x,out y);
        double yaw=(aimAz+step*x)*Math.PI/180,pitch=(aimEl+step*y)*Math.PI/180;
        var axis=(b.Forward*Math.Cos(yaw)+b.Right*Math.Sin(yaw))*Math.Cos(pitch)+b.Up*Math.Sin(pitch);
        var delta=eye-origin+axis*aimDistance;
        if(delta.LengthSquared()<1){Halt("Bledny dystans");return;}
        var point=origin+Vector3D.Normalize(delta)*(reach-.01);
        if(!c.CanScan(point))
        {
            cameraResult[i]="KAT";cameraAt[i]=now;cameraDist[i]=0;missedField++;
            phase[i]++;due[i]=now+.5;
            if(++tries>=3)break;
            continue;
        }
        if(!ActiveCamera(c)||!c.EnableRaycast)return;
        double next=passAt;
        FanRay(i,c,point,null);used++;
        if(bonus){passAt=next;bonusShots++;}
    }
}
bool tileDone,fixedSeat;
void UpdateCharge(IMyCameraBlock c,double before)
{
    if(!CameraHere(c)||online==0)return;
    double change=Math.Min(1,c.AvailableScanRange/range)-Math.Min(1,before/range);
    if(before>=range&&c.AvailableScanRange<range)readyCount=Math.Max(0,readyCount-1);
    charge=Math.Max(0,Math.Min(1,charge+change/online));
}
// Continuous radar. Sample the live camera bearing without waiting for either axis to settle.
void SetSpeed(Drive d,float rpm)
{
    if(Math.Abs(d.written-rpm)<.0001)return;
    if(!DriveNamed(d)||!PlateHere()||!DriveHere(d)){Halt("Zmiana glowicy");return;}
    if(Math.Abs(d.Block.TargetVelocityRPM-d.written)>.0005){Halt("Przejecie reczne");return;}
    d.Block.TargetVelocityRPM=rpm;d.written=rpm;SaveState();
}
bool Progress(Drive d)
{
    if(d.written==0||Math.Abs(d.angle-d.lastError)>.01)
    {d.progressAt=now;d.lastError=d.angle;return true;}
    if(now-d.progressAt<=2.5)return true;
    Halt(d==az?"Rotor zablokowany":"Zawias zablokowany");return false;
}
void ChangeBand()
{
    if(Endpoint(el))el.sign=-el.sign;
    el.goal=Math.Max(el.low,Math.Min(el.high,el.goal+el.sign*6));
    cell++;
}
void Spin()
{
    if(!Progress(az)||!Progress(el))return;
    if(now-rpmAt>=.49)
    {
        measuredRPM=Math.Abs(az.angle-rpmAngle)/(6*(now-rpmAt));
        rpmAt=now;rpmAngle=az.angle;
    }
    if(continuous)
    {
        if(Math.Abs(az.angle-(nextLift-90))>=90){nextLift=az.angle+90;ChangeBand();}
    }
    else
    {
        if((az.sign>0?az.high-az.angle:az.angle-az.low)<=Math.Min(.12,(az.high-az.low)*.20))
        {az.sign=-az.sign;ChangeBand();nextLift=az.angle+90*az.sign;}
        else if((az.angle-nextLift)*az.sign>=0){nextLift=az.angle+90*az.sign;ChangeBand();}
    }
    double room=az.sign>0?az.high-az.angle:az.angle-az.low;
    double rpm=continuous?spinRPM:Math.Min(spinRPM,Math.Max(.007,room*.38));
    SetSpeed(az,(float)(az.sign*rpm));if(!running)return;
    double dist=el.goal-el.angle;
    SetSpeed(el,Math.Abs(dist)<.035?0f:(float)(Math.Sign(dist)*Math.Min(1,Math.Abs(dist)*.38)));
}
void BeginCell()
{
    cell++;cellAt=now;sample=0;trackingShot=tileDone=false;
    az.settledAt=el.settledAt=-1;az.ready=el.ready=false;
    az.lastError=el.lastError=999;az.progressAt=el.progressAt=now;
}
bool Endpoint(Drive d){return d.sign>0?d.high-d.goal<.025:d.goal-d.low<.025;}
void StepGoal(Drive d)
{
    d.goal=Math.Max(d.low,Math.Min(d.high,d.goal+3*pitchStep*d.sign));
}
void NextField()
{
    if(Endpoint(az))
    {
        az.sign=-az.sign;
        if(Endpoint(el))el.sign=-el.sign;
        StepGoal(el);
    }
    else StepGoal(az);
    BeginCell();
}
void Move(Drive d)
{
    double delta=d.goal-d.angle,abs=Math.Abs(delta);
    if(abs<=.018||(d.ready&&abs<=.04))
    {
        if(d.written!=0){Release(d);SaveState();}
        if(d.settledAt<0)d.settledAt=now;
        if(now-d.settledAt>=.32)d.ready=true;
        return;
    }
    if(d.ready){Halt("Os zmienila pozycje");return;}
    d.settledAt=-1;
    if(abs<d.lastError-.005){d.progressAt=now;d.lastError=abs;}
    if(now-d.progressAt>2.5||now-cellAt>12){Halt("Os zablokowana");return;}
    float rpm=(float)(Math.Sign(delta)*Math.Min(.14,Math.Max(.007,abs*.48)));
    if(Math.Abs(d.written-rpm)<.0001)return;
    if(!DriveNamed(d)||!PlateHere()||!DriveHere(d)){Halt("Zmiana glowicy");return;}
    d.Block.TargetVelocityRPM=rpm;d.written=rpm;SaveState();
}


readonly int[] rayX={0,-1,1,0,0,-1,1,-1,1};
readonly int[] rayY={0,0,0,1,-1,1,-1,-1,1};
Track Measure()
{
    if(!az.ready||!el.ready||tileDone)return null;
    // One point per run. Each complete field contains all nine offsets, even with fewer cameras.
    int count=cameras.Count;
    for(int k=0;k<count;k++)
    {
        int i=(cursor+k)%count;var c=cameras[i];
        if(!OnGrid(c,plate)||!Available(c)||!c.EnableRaycast||!c.CanScan(range))continue;
        bool extra=sample==9;float x=extra?.5f:rayX[sample],y=extra?.5f:rayY[sample];
        Track t=null;Vector3D point=Vector3D.Zero;
        if(!trackingShot && (extra || online<10))
        {
            t=RetryTarget(c,ref point);
        }
        cursor=(i+1)%count;
        double before=c.AvailableScanRange;
        MyDetectedEntityInfo info;
        if(t!=null)
        {
            if(!c.CanScan(point)||!ScanAllowed(c))return null;
            trackingShot=true;t.Tried=now;t.misses++;info=c.Raycast(point);
            RecordRay(point-c.GetPosition());
            if(extra)sample++;
        }
        else
        {
            // Roll may differ between the four corner cameras and the central cross.
            var offset=scanUp*y+Vector3D.Cross(scanAxis,scanUp)*x;
            float pitch=(float)(pitchStep*Vector3D.Dot(offset,c.WorldMatrix.Up));
            float yaw=(float)(pitchStep*Vector3D.Dot(offset,c.WorldMatrix.Right));
            if(!c.CanScan(range)||!ScanAllowed(c))return null;
            info=c.Raycast(range,pitch,yaw);sample++;
            double p=pitch*Math.PI/180,yw=yaw*Math.PI/180;
            var view=c.WorldMatrix;
            RecordRay((view.Forward*Math.Cos(yw)+view.Right*Math.Sin(yw))*Math.Cos(p)+view.Up*Math.Sin(p));
        }
        UpdateCharge(c,before);
        shots++;RememberRay(i,c,info);
        if(sample>=9 && (sample>=10||online<10))tileDone=true;
        return Accept(info);
    }
    return null;
}


// Electronic search around the ship's forward axis. No motor commands in this mode.
int spiral;
double aimDistance;
string lastRay="-";
bool outside;
Vector3D sightAxis;
double shotAt=-100;
void RecordRay(Vector3D ray)
{
    if(ray.LengthSquared()<1e-10)return;
    sightAxis=Vector3D.Normalize(ray);shotAt=now;
}
double Bearing(Vector3D v,MatrixD b){return Math.Atan2(Vector3D.Dot(v,b.Right),Vector3D.Dot(v,b.Forward))*180/Math.PI;}
double Elevation(Vector3D v,MatrixD b){return Math.Asin(Math.Max(-1,Math.Min(1,Vector3D.Dot(v,b.Up))))*180/Math.PI;}
string Signed(double v){return (v>=.05?"+":"")+(Math.Abs(v)<.05?0:v).ToString("0.0")+"°";}
bool RecentRay(){return shots>0&&now-shotAt<6;}
string DirectionText(Vector3D dir,MatrixD b)
{
    return (Math.Abs(Vector3D.Dot(dir,b.Up))>.999999?"--":Signed(Bearing(dir,b)))+" / "+Signed(Elevation(dir,b));
}
void NextPoint(out double x, out double y)
{
    x=y=0;
    if(stream)return;
    if(automatic&&spiral>=9&&spiral%2==1)
    {
        // Interleave the near lane with a wider electronic search, without moving the head.
        int n=(spiral-9)/2;
        x=Math.Tan(Math.PI/180*3*(2*((n*.618033989)%1)-1));
        y=Math.Tan(Math.PI/180*(2*((n*.414213562)%1)-1));
        return;
    }
    if(flyby)
    {
        // At the selected distance the first nine lines span 64 m across the sight.
        // On watch alternate the central lane with lanes slightly above and below.
        int j=automatic&&spiral>=9?9+(spiral-10)/2:spiral;
        int n=j%9, row=(j/9)%4;
        double step=8.0/aimDistance;
        x=(n%2==0?1:-1)*((n+1)/2)*step;
        y=(n==0?0:row==1?1:row==3?-1:0)*step;
        return;
    }
    int k=spiral%153;
    if(k%9==0)return;
    int i=k-k/9;
    double phi=2.39996323*i+(spiral/153)*1.48325885;
    double r=Math.Tan(Math.PI/180*.055*Math.Sqrt(i));
    x=Math.Cos(phi)*r;
    y=Math.Sin(phi)*r;
}
Vector3D SightPoint(IMyCameraBlock c,double x,double y)
{
    bool fromSeat=!automatic&&Own(seat)&&seat.IsFunctional;
    MatrixD basis=fromSeat?seat.WorldMatrix:c.WorldMatrix;
    Vector3D sight=fromSeat?seat.GetPosition():c.GetPosition();
    var off=basis.Forward+basis.Right*x+basis.Up*y;
    var origin=c.GetPosition();
    var delta=sight+off*aimDistance-origin;
    if(delta.LengthSquared()<1)return origin;
    return origin+Vector3D.Normalize(delta)*(range-.01);
}
string RayResult(MyDetectedEntityInfo info)
{
    if(info.IsEmpty())return "PUSTO";
    if(info.EntityId==host||info.EntityId==middleId||info.EntityId==plateId)return "KADLUB";
    if(flightIds.Contains(info.EntityId))return "SWOJ";
    if(info.Type==MyDetectedEntityType.Asteroid)return "ASTEROIDA";
    if(info.Type==MyDetectedEntityType.Planet)return "PLANETA";
    if(!TargetType(info.Type))return "INNY";
    if(Relation(info.Relationship)==0)return "SWOJ";
    return info.Relationship==MyRelationsBetweenPlayerAndBlock.Enemies?"WROG":"NEUTRALNY";
}

void RememberRay(int i,IMyCameraBlock c,MyDetectedEntityInfo info)
{
    lastRay=RayResult(info);
    followup[i]=false;
    cameraResult[i]=lastRay;cameraAt[i]=now;lastRegion=i+1;
    cameraDist[i]=info.IsEmpty()?0:Vector3D.Distance(c.GetPosition(),info.HitPosition??info.Position);
}
bool ahead;
bool ForceSeat(){return Local(seat)&&seat.IsFunctional;}
double DisplayAngle(double a){return a-360*Math.Floor((a+180)/360);}
bool BowPoint(IMyCameraBlock c,out Vector3D target)
{
    target=Vector3D.Zero;
    if(!stream||spiral%3!=0||!ForceSeat())return false;
    var b=seat.WorldMatrix;
    double d=Math.Min(range,8000);
    int ix=bowSample%9;
    Vector3D point=seat.GetPosition()+b.Forward*d+(b.Right*rayX[ix]+b.Up*rayY[ix])*8;
    var origin=c.GetPosition();
    var delta=point-origin;
    if(delta.LengthSquared()<1||Vector3D.Dot(delta,c.WorldMatrix.Forward)<=0)return false;
    target=origin+Vector3D.Normalize(delta)*(range-.01);
    return c.CanScan(target);
}
// A bounding-box centre can be empty. Alternate motion prediction with
// the last surface that actually returned a hit, then try nearby lines.
Track RetryTarget(IMyCameraBlock c,ref Vector3D target)
{
    Track best=null;
    var eye=c.GetPosition();
    var view=c.WorldMatrix;
    foreach(var q in tracks)
    {
        double age=now-q.Seen;
        if(q.Kind==MyDetectedEntityType.Asteroid||age<.28||now-q.Tried<.7)continue;
        if(age>=keep&&(q.Relation!=3||age>=history))continue;
        if(best!=null&&(best.Relation>q.Relation||best.Relation==q.Relation&&best.Tried<=q.Tried))continue;
        int n=q.misses,step=n%6;
        bool prior=step==2||step==4;
        Vector3D anchor=step==0?q.Position:q.Impact;
        var aim=anchor+(prior?Vector3D.Zero:q.Velocity*age);
        if((aim-eye).LengthSquared()>range*range||!c.CanScan(aim))aim=q.Impact;
        if(step>=3)
        {
            int j=n/6*3+step-3;
            double radius=4*(1<<((j/8)%7));
            double theta=j*2.39996323;
            aim+=(view.Right*Math.Cos(theta)+view.Up*Math.Sin(theta))*radius;
        }
        var delta=aim-eye;
        double d=delta.LengthSquared();
        if(!Finite(d)||d<1||d>range*range||Vector3D.Dot(delta,view.Forward)<=0)continue;
        // Continue through the expected surface to allow for distance error.
        if(n>0||age>=keep)aim=eye+Vector3D.Normalize(delta)*(range-.01);
        if(!c.CanScan(aim))continue;
        best=q;target=aim;
    }
    return best;
}
// Sample the crosshair, then the eight neighbours and expanding square rings.
// Every ninth ordinary ray returns to the centre. The next sweep fills gaps.
double FineStep(){return Math.Min(6,aimDistance*.01)/magnify;}
Vector3D NearOffset(MatrixD b)
{
    int n=nearStep%189,pass=(nearStep/189)%4;
    if(n%9==0)return Vector3D.Zero;
    int k=n-n/9;
    int ring=(int)Math.Ceiling((Math.Sqrt(k+1)-1)/2);
    int side=2*ring,pos=k-(side-1)*(side-1),j=pos%side;
    int edge=pos/side;
    double x=edge==0?-ring+j:edge==1?ring:edge==2?ring-j:-ring;
    double y=edge==0?ring:edge==1?ring-j:edge==2?-ring:-ring+j;
    return (b.Right*(x+.5*(pass%2))+b.Up*(y+.5*(pass/2)))*FineStep();
}
Vector3D Crosshair(IMyCameraBlock c,IMyTerminalBlock source)
{
    var b=source.WorldMatrix;
    var eye=c.GetPosition();
    // As in BowPoint, converge near 8 km in AUTO. The full ray still reaches range.
    double plane=precise?aimDistance:Math.Min(8000,range);
    var delta=source.GetPosition()-eye+b.Forward*plane+NearOffset(b);
    return delta.LengthSquared()<1?eye:eye+Vector3D.Normalize(delta)*(range-.01);
}
void SearchForward()
{
    double x,y;
    NextPoint(out x,out y);
    bool charged=false;
    outside=false;
    for(int k=0;k<cameras.Count;k++)
    {
        int i=(cursor+k)%cameras.Count;
        var c=cameras[i];
        if(!OnGrid(c,plate)||!Available(c)||!c.EnableRaycast||!c.CanScan(range))continue;
        charged=true;
        Vector3D target;
        bool bow=BowPoint(c,out target);
        bool optical=automatic&&ahead&&Viewed();
        if(optical)target=Crosshair(c,cameras[viewIndex]);
        else if(!bow)target=SightPoint(c,x,y);
        Track best=null;
        if(optical?nearStep>0&&shots%4==1:spiral%3==2||(flyby&&spiral%3==1))best=RetryTarget(c,ref target);
        if(!c.CanScan(target))
        {
            target=SightPoint(c,0,0);
            if(!c.CanScan(target))continue;
        }
        if(best!=null){best.Tried=now;best.misses++;}
        double before=c.AvailableScanRange;
        if(!c.EnableRaycast||!ScanAllowed(c))return;
        var result=c.Raycast(target);
        if(bow)bowSample++;
        if(optical&&best==null)nearStep++;
        RecordRay(target-c.GetPosition());
        UpdateCharge(c,before);
        cursor=(i+1)%cameras.Count;
        spiral++;shots++;
        RememberRay(i,c,result);
        var hit=Accept(result);
        if(hit!=null || shots==1)nextFrame=nextReport=now;
        return;
    }
    outside=charged;
}
bool Budget(){return Runtime.CurrentInstructionCount<Runtime.MaxInstructionCount*.52;}
void Watch()
{
    if(!flyby){SearchForward();return;}
    // Warm command: use at most one full salvo. A cold start goes straight to
    // metered watch so that nine drained cameras do not all wait five seconds.
    bool warm=burst&&readyCount>0;
    burst=false;
    if(!warm&&now+.001<passAt)return;
    int count=warm?Math.Min(9,readyCount):1;
    int first=shots;
    for(int k=0;k<count&&Budget();k++)
    {
        int prior=shots;
        SearchForward();
        if(prior==shots)break;
    }
    if(shots==first)return;
    if(warm)nextReport=nextFrame=now;
    double spacing=rate>0?Math.Min(5,1.0/rate):0;
    passAt=Math.Max(now-.166,passAt)+spacing;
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
           t == MyDetectedEntityType.Missile || t == MyDetectedEntityType.Meteor || t == MyDetectedEntityType.Asteroid;
}
Track Accept(MyDetectedEntityInfo info)
{
    long id=info.EntityId;
    if(info.IsEmpty()||id==host||id==middleId||id==plateId||flightIds.Contains(id)||!TargetType(info.Type))return null;
    bool rock=info.Type==MyDetectedEntityType.Asteroid;
    var pos=rock&&info.HitPosition.HasValue?info.HitPosition.Value:info.Position;
    var speed=rock?Vector3D.Zero:(Vector3D)info.Velocity;
    if(!Finite(pos.LengthSquared())||!Finite(speed.LengthSquared()))return null;
    int relation=rock?4:Relation(info.Relationship);
    Track found=null;
    for(int i=0;i<tracks.Count;i++)
    {
        if(tracks[i].Id!=id)continue;
        if(relation==0){tracks.RemoveAt(i);return null;}
        found=tracks[i];break;
    }
    if(relation==0)return null;
    if(found==null)
    {
        if(tracks.Count>=MaxContacts)
        {
            int worst=0;
            for(int i=1;i<tracks.Count;i++)if(tracks[i].Seen<tracks[worst].Seen)worst=i;
            tracks.RemoveAt(worst);
        }
        found=new Track{Id=id};tracks.Add(found);
    }
    found.hits++;
    found.radius=Math.Min(70,Math.Max(2,Vector3D.Distance(info.BoundingBox.Min,info.BoundingBox.Max)*.25));
    found.Seen=now;found.Relation=relation;
    found.Position=pos;found.Velocity=speed;found.Kind=info.Type;
    found.Impact=info.HitPosition??pos;found.misses=0;
    return found;
}


bool ValidSpan(double v){return Finite(v)&&(v==0||(v>=.1&&v<=180));}
// Mechanical zero is independent of the orientation of the seat and lenses.
// Validate both goals before the first motor command. Respect hard and user limits.
bool ZeroGoal(Drive d)
{
    double lo=Math.Ceiling(d.low/360),hi=Math.Floor(d.high/360);
    if(lo>hi)return false;
    d.goal=360*Math.Max(lo,Math.Min(hi,Math.Round(d.angle/360)));
    return true;
}
string AxisReadout()
{
    return "ROTOR "+Ang(az.angle)+"   HINGE "+Ang(el.angle);
}
void ParkAxes()
{
    if(!Progress(az)||!Progress(el))return;
    if(now-aimSince>50+62/spinRPM){Halt("Timeout zerowania");return;}
    // Straighten the hinge before rotating its base. Never drive both at once.
    double pitch=el.goal-el.angle,yaw=az.goal-az.angle;
    if(Math.Abs(pitch)>=.005)
    {
        steadySince=-1;SetSpeed(az,0);
        if(running)SetSpeed(el,(float)(Math.Sign(pitch)*Math.Min(1,Math.Abs(pitch)*.36)));
        return;
    }
    SetSpeed(el,0);if(!running)return;
    if(Math.Abs(yaw)>=.005)
    {
        steadySince=-1;
        SetSpeed(az,(float)(Math.Sign(yaw)*Math.Min(spinRPM,Math.Abs(yaw)*.36)));
        return;
    }
    SetSpeed(az,0);if(!running)return;
    if(steadySince<0)steadySince=now;
    if(now-steadySince<.5)return;
    Halt(AxisReadout());Storage="AS_STOP";
}
// Find positive motor direction from actual camera movement, including
// reversed mounts. Both errors are measured in the ship frame.
bool AimMotor(Drive d,double error)
{
    if(!Finite(error)||!ForceSeat()){Halt("Brak odniesienia");return false;}
    if(Math.Abs(error)<.035){SetSpeed(d,0);d.probing=false;return running;}
    if(d.polarity==0)
    {
        if(!d.probing){d.probeAngle=d.angle;d.probeError=error;d.probing=true;}
        double moved=d.angle-d.probeAngle;
        double diff=DisplayAngle(error-d.probeError);
        if(Math.Abs(moved)>.04&&Math.Abs(diff)>.025)
            d.polarity=-Math.Sign(moved*diff);
        else if(Math.Abs(moved)>.7){Halt("Sprawdz ustawienie osi kamer");return false;}
    }
    int direction=d.polarity==0?(d.high-d.angle>=d.angle-d.low?1:-1):Math.Sign(error)*d.polarity;
    double room=direction>0?d.high-d.angle:d.angle-d.low;
    if(room<.025){Halt(d==az?"Przod poza limitem rotora":"Przod poza limitem zawiasu");return false;}
    double cap=d.polarity==0?.14:d==az?spinRPM:1;
    SetSpeed(d,(float)(direction*Math.Min(cap,.34*Math.Min(room,Math.Abs(error)))));
    return false;
}
bool FaceBow()
{
    if(!ForceSeat()||!PlateHere()){Halt("Utrata fotela lub glowicy");return false;}
    if(!Progress(az)||!Progress(el))return false;
    var front=seat.WorldMatrix.Forward;
    var up=az.Block.WorldMatrix.Up;
    double h=Vector3D.Dot(front,up),v=Vector3D.Dot(scanAxis,up);
    if(!Finite(h)||!Finite(v)||Math.Abs(h)>.9999||Math.Abs(v)>.9999)
    {Halt("Os rotora / kamery w pionie");return false;}
    double yaw=Math.Atan2(Vector3D.Dot(up,Vector3D.Cross(scanAxis,front)),Vector3D.Dot(scanAxis,front)-h*v)*180/Math.PI;
    double pitch=(Math.Asin(v)-Math.Asin(h))*180/Math.PI;
    if(aligned&&Math.Abs(yaw)<.10&&Math.Abs(pitch)<.10)return true;
    if(aligned){aligned=false;aimSince=now;steadySince=-1;}
    if(now-aimSince>35+32/spinRPM){Halt("Brak zbieznosci osi");return false;}
    if(Math.Abs(yaw)>=.035)
    {
        steadySince=-1;SetSpeed(el,0);
        if(running)AimMotor(az,yaw);
        return false;
    }
    SetSpeed(az,0);if(!running)return false;
    if(!AimMotor(el,pitch)){steadySince=-1;return false;}
    if(steadySince<0)steadySince=now;
    if(now-steadySince<.32)return false;
    aligned=true;passAt=nextFrame=nextReport=cameraFrame=now;
    return true;
}
// Stable lens assignment. The nine points inside each cell stay within its
// own boundaries. Zoom narrows angles without shortening the scan.
void SectorScan()
{
    if(!FaceBow())return;
    if(now+.001<passAt||readyCount==0||!Budget())return;
    for(int k=0;k<cameras.Count;k++)
    {
        int i=(cursor+k)%cameras.Count,region=i%9;
        var c=cameras[i];
        if(!ScanAllowed(c)||!c.EnableRaycast||!c.CanScan(range))continue;
        Vector3D point;
        if(precise)
        {
            if(!ForceSeat()){Halt("Brak fotela");return;}
            point=Crosshair(c,Viewed()?(IMyTerminalBlock)cameras[viewIndex]:seat);
        }
        else point=RegionPoint(c,region);
        if(!running)return;
        Track retry=(precise?nearStep>0:region!=0)&&shots%4==1?RetryTarget(c,ref point):null;
        if(!c.CanScan(point)){Halt("Pole "+(i+1)+" poza stozkiem");return;}
        double before=c.AvailableScanRange;
        if(!ScanAllowed(c)||!c.EnableRaycast||!ForceSeat())return;
        var result=c.Raycast(point);
        RecordRay(point-c.GetPosition());UpdateCharge(c,before);RememberRay(i,c,result);
        if(retry!=null){retry.Tried=now;retry.misses++;followup[i]=true;}
        else if(precise)nearStep++;
        else phase[region]++;
        cursor=(i+1)%cameras.Count;shots++;
        if(Accept(result)!=null||shots==1)nextFrame=nextReport=now;
        passAt=Math.Max(now-.166,passAt)+(rate>0?Math.Min(5,1.0/rate):0);
        return;
    }
}
Vector3D RegionPoint(IMyCameraBlock c,int i)
{
    int n=phase[i],j=n%9;
    double size=aimDistance*Math.Tan(Math.PI*spacingDeg/(180*magnify));
    if(!ForceSeat()){Halt("Brak fotela");return Vector3D.Zero;}
    var b=seat.WorldMatrix;
    var origin=c.GetPosition();
    double yaw=aimAz*Math.PI/180,pitch=aimEl*Math.PI/180;
    var straight=b.Forward*Math.Cos(yaw)+b.Right*Math.Sin(yaw);
    var right=b.Right*Math.Cos(yaw)-b.Forward*Math.Sin(yaw);
    var forward=straight*Math.Cos(pitch)+b.Up*Math.Sin(pitch);
    var up=b.Up*Math.Cos(pitch)-straight*Math.Sin(pitch);
    // After the first pass, fill gaps rather than probing the same nine
    // dots forever. Keep returning to the centre of each region.
    double dx=n<9||j==0?.33*rayX[j]:.94*((n*.618033989)%1-.5);
    double dy=n<9||j==0?.33*rayY[j]:.94*((n*.414213562)%1-.5);
    // Keep K1 close to the sight line even when the outside search is wide.
    // Return to the exact centre every other K1 sample.
    if(i==0)
    {
        int lane=n%2==0?0:1+(n/2)%8;
        double near=Math.Min(.33,8.0/size);
        dx=near*rayX[lane];dy=near*rayY[lane];
    }
    var v=seat.GetPosition()-origin+forward*aimDistance+
        right*((rayX[i]+dx)*size)+up*((rayY[i]+dy)*size);
    if(v.LengthSquared()<1){Halt("Bledny dystans");return Vector3D.Zero;}
    return origin+Vector3D.Normalize(v)*(range-.01);
}
void Begin(string command,int focusMetres)
{
    if(running)Halt("Zmiana trybu");
    if(host!=Me.CubeGrid.EntityId){Halt("Zmiana grida PB");return;}
    long oldAz=az.Id,oldEl=el.Id,oldPlate=plateId;
    az=new Drive();el=new Drive();middle=plate=null;
    middleId=plateId=0;bowSample=spiral=cell=sample=shots=cursor=online=0;
    outside=tileDone=trackingShot=false;lastRay="-";
    fan=false;parkOnly=command=="wyrownaj";precise=command=="prosto";
    nearStep=0;viewIndex=-1;
    sectors=command=="sektory"||parkOnly||precise;aligned=false;steadySince=-1;aimSince=now;aimAz=aimEl=0;
    Array.Clear(followup,0,followup.Length);
    Array.Clear(cameraResult,0,cameraResult.Length);Array.Clear(phase,0,phase.Length);
    lastRegion=0;cameraFrame=now;magnify=1;
    Array.Clear(armedLens,0,armedLens.Length);
    pbIndex=0;pbAt=0;nextReport=nextFrame=now;tileNext=-1;
    var ini=new MyIni();MyIniParseResult result;
    if(!ini.TryParse(Me.CustomData??"",out result)){Halt("Custom Data: "+result);return;}
    range=ini.Get("AutoScan","RangeM").ToDouble(10000);
    if(range==9000)range=10000; // old 9 km preset, leave Custom Data intact
    focusSetting=focusMetres;
    spacingDeg=2;
    az.half=ini.Get("AutoScan","AzHalfDeg").ToDouble(ini.Get("AutoScan","HalfSweepDeg").ToDouble(0));
    el.half=ini.Get("AutoScan","ElHalfDeg").ToDouble(0);
    if(!Finite(range)||range<100||range>50000){Halt("Sprawdz RangeM 100..50000");return;}
    if(!ValidSpan(az.half)||!ValidSpan(el.half)){Halt("Polowa sektora 0 lub 0.1..180");return;}
    if(focusMetres<0||focusMetres>50000){Halt("Odleglosc 1..50000 m");return;}
    stream=command=="start"||command=="start szybki"||command=="radar";continuous=false;
    spinRPM=ini.Get("AutoScan","RadarRPM").ToDouble(command=="start szybki"?5:4);
    if(!Finite(spinRPM)||spinRPM<.1||spinRPM>5){Halt("RadarRPM 0.1..5");return;}
    if(stream&&el.half==0)el.half=12;
    automatic=command=="auto"||stream||sectors&&!parkOnly;wakeUntil=now;
    requested=range;passAt=now;flyby=automatic||command=="przelot";burst=flyby;
    ahead=!sectors&&!stream&&(flyby||command=="przod");sweep=stream||sectors||command=="pole"||command=="pole szybkie";
    if(stream)burst=false;
    pitchStep=command=="pole szybkie"?.5:.1;
    FindScreens();fixedSeat=ForceSeat();
    string err=Bind(command);
    if(err==""&&fan&&(ini.Get("AutoScan","RangeM").IsEmpty||ini.Get("AutoScan","RangeM").ToDouble(0)==9000))
        requested=range=15000;
    if(focusMetres>requested){Halt("Odleglosc 1.."+requested+" m");return;}
    if(err==""&&automatic&&!fan)
    {
        foreach(var c in cameras)
        {
            if(!ActiveCamera(c)||!c.IsFunctional||c.Enabled)continue;
            if(!ActiveCamera(c))continue;
            c.Enabled=true;powered.Add(c);
        }
        // Some worlds report IsWorking only on the next simulation update.
        if(powered.Count>0)wakeUntil=now+2;
    }
    if(err==""&&!parkOnly)FitRange();
    if(focusMetres>range){Halt("Limit kamer "+Metres(range)+"\nRun auto");return;}
    aimDistance=focusMetres==0?(fan?Math.Min(8000,range):range):focusMetres;
    if(err=="")err=CheckHead(true);
    if(err!=""){Halt(err);return;}
    if(oldAz!=az.Id||oldEl!=el.Id||oldPlate!=plateId)tracks.Clear();
    az.goal=Math.Max(az.low,Math.Min(az.high,az.angle));
    el.goal=Math.Max(el.low,Math.Min(el.high,el.angle));
    if(parkOnly)
    {
        if(!ZeroGoal(az)){Halt("Rotor: 0 poza limitami");return;}
        if(!ZeroGoal(el)){Halt("Hinge: 0 poza limitami");return;}
    }
    if(sweep)BeginCell();
    if(stream||sectors){nextLift=az.angle+90;az.lastError=az.angle;el.lastError=el.angle;}
    rpmAngle=az.angle;rpmAt=now;measuredRPM=-1;
    Log("RADAR "+(fan?"AUTO":command)+" | kamery "+cameras.Count+" | "+Metres(range));
    tpShowError=false;tpSince=now;TpInit(1);
    running=true;SaveState();
    Runtime.UpdateFrequency=UpdateFrequency.Update10;
}
void Prune()
{
    for(int i=tracks.Count-1;i>=0;i--)
    {
        var t=tracks[i];bool grid=t.Kind==MyDetectedEntityType.LargeGrid||t.Kind==MyDetectedEntityType.SmallGrid;
        if(now-t.Seen>=(grid||t.Kind==MyDetectedEntityType.Asteroid?history:keep))tracks.RemoveAt(i);
    }
}
string State()
{
    if(parkOnly)return "ZEROWANIE";
    if(fan)return fanReady&&online==0?"BRAK KAM":shots==0?"LAD. "+(int)(100*charge)+"%":(series?"SERIA ":"AUTO ")+cameras.Count;
    if(automatic&&online==0)return "ZASILANIE";
    if(sectors)return aligned?(precise?"NA WPROST":"PRZOD 3x3"):"USTAWIAM";
    if(stream)return continuous?"RADAR 360":"RADAR";
    if(ahead)return outside?"POZA STOZ.":shots==0?"LADOWANIE":automatic?"AUTO":flyby?"PRZELOT":"PRZOD";
    if(!sweep)return motionBlocked==""?"GOTOWY":"TYLKO PRZOD";
    if(!az.ready||!el.ready)return "USTAWIANIE";
    return shots==0?"LADOWANIE":"POMIAR";
}
string Ang(double a){return DisplayAngle(a).ToString("0.00")+"°";}
string Sector(Drive d){return d.low.ToString("0.0")+" .. "+d.high.ToString("0.0");}
void Status()
{
    report.Clear();
    report.Append("AUTOSCAN 2.6.11 TP | 1 PB\n").Append(State()).Append("  LCD ").Append(panels.Count);
    TpReport();
    if(parkOnly){report.Append("\n").Append(AxisReadout()).Append("\nCel 0 / 0 | Run stop");Echo(report.ToString());return;}
    report.Append("\nR OK  H OK  K ").Append(online).Append("/").Append(cameras.Count);
    report.Append("\nOsie AZ ").Append(Ang(az.angle)).Append(" EL ").Append(Ang(el.angle));
    if(online>0)report.Append("\nKAM ").Append(DirectionText(scanAxis,Basis()));
    if(RecentRay())report.Append("\nSKAN ").Append(DirectionText(sightAxis,Basis()));
    report.Append("\nZADANE ").Append(Metres(requested)).Append(" | LIMIT KAM ").Append(lensLimit<0?"BRAK":lensLimit==0?"--":Metres(lensLimit));
    report.Append("\nDo ").Append(Metres(range)).Append(" | Lad. ").Append((int)(100*charge)).Append("%");
    report.Append("\nGotowe ").Append(readyCount).Append("/").Append(online);
    if(requested>range)report.Append(" LIMIT ").Append(Metres(range));
    report.Append("\nSkany ").Append(shots).Append(" | ").Append(lastRay);
    if(fan)
    {
        report.Append(series?"\nSERIA":"\nCIAGLY").Append(" | zapas x2 ").Append(spareCount).Append(" | ekstra ").Append(bonusShots);
        report.Append("\nPomiary ").Append(ScanRate()).Append(" | krotsze kam. ").Append(shortLenses);
        report.Append("\n").Append(FanStatus()).Append(" | trafienia ").Append(confirms).Append("/").Append(attempts);
        report.Append("\nPola ").Append(Math.Min(25,cameras.Count)).Append(" + ").Append(Math.Max(0,cameras.Count-25)).Append(" | K").Append(lastRegion);
        report.Append("\n").Append(FanLabel()).Append(" / +/-").Append((FanWidth()/2).ToString("0.####")).Append(" deg");
        report.Append("\nKrok ").Append(FanStep().ToString("0.####")).Append(" deg | ").Append(Metres(aimDistance));
        report.Append("\nSrodek AZ ").Append(Signed(aimAz)).Append(" EL ").Append(Signed(aimEl));
        report.Append("\nBez napedu | poza stozkiem ").Append(missedField);
    }
    else if(sectors)
    {
        report.Append("\nFotel ").Append(reference).Append(" | x").Append(magnify);
        if(precise)report.Append("\nKrok ").Append(FineStep().ToString("0.##")).Append(" m");
        else report.Append("\nRozstaw ").Append((spacingDeg/magnify).ToString("0.####")).Append(" deg");
        report.Append("\nSrodek AZ ").Append(Signed(aimAz)).Append(" EL ").Append(Signed(aimEl));
        report.Append(precise?"\nCelownik / ":"\nPola 3x3 / ").Append(aimDistance.ToString("0")).Append(" m | K").Append(lastRegion);
    }
    else if(ahead)
    {
        if(automatic)report.Append("\nauto / druk / kat 1 / launch");
        if(!automatic)report.Append("\nCeluj ").Append(aimDistance.ToString("0")).Append(" m");
        report.Append("\nOs: ").Append(ForceSeat()&&!automatic?reference:"KAMERY");
        if(outside)report.Append("\nSkieruj kamery na wprost");
    }
    else if(motionBlocked!="")report.Append("\n").Append(motionBlocked).Append("\nRun przod");
    else
    {
        if(stream)report.Append("\nRotor RPM pomiar ").Append(Measured()).Append(" / zadane ").Append(Math.Abs(az.written).ToString("0.0")).Append("\nPrzod pomiary ").Append(bowSample);
        if(stream&&continuous)report.Append("\nAZ 360");
        else report.Append("\nAZ ").Append(Sector(az));
        report.Append("\nEL ").Append(Sector(el));
        if(!sweep)report.Append("\nTEST | Run auto");
    }
    if(Viewed())report.Append("\nWidok K").Append(viewIndex+1).Append(" / ").Append(Metres(precise||fan?aimDistance:Math.Min(8000,range)));
    if(taggedCams&&foundCams>cameras.Count)report.Append("\nFiltr CAM ").Append(cameras.Count).Append("/").Append(foundCams);
    if(panelError!="")report.Append("\n").Append(panelError);
    report.Append("\nCPU ").Append(averageMs.ToString("0.000")).Append(" ms");
    Echo(report.ToString());
}
bool AimNumber(string text,out double value)
{
    return double.TryParse(text.Replace(',','.'),System.Globalization.NumberStyles.Float,
        System.Globalization.CultureInfo.InvariantCulture,out value)&&Finite(value)&&Math.Abs(value)<=25;
}
double headLost=-1;
void StartPrintOnly(string cmd){
    if(cmd!="druk"||host!=Me.CubeGrid.EntityId||stopReason.StartsWith("Custom Data"))return;
    TpInit(2);soloPrint=true;PrintOnly();
}
void PrintOnly(){
    // A missing camera head is not a printing interlock. No targeting or start in this state.
    TpStep(false);
    if(!soloPrint||now>=pbAt){PbPanel(1);pbAt=now+1;}
    report.Clear();report.Append("RADAR STOP | ").Append(stopReason);TpReport();Echo(report.ToString());
    Runtime.UpdateFrequency=soloPrint?UpdateFrequency.Update10:UpdateFrequency.None;
}
void RunScan(string argument,UpdateType source)
{
    double dt=Runtime.TimeSinceLastRun.TotalSeconds;
    if(Finite(dt)&&dt>0)now+=dt;
    if(source==UpdateType.Update1&&string.IsNullOrEmpty(argument)){
        if(running)ProbeOnly();
        return;
    }
    averageMs=.9*averageMs+.1*Runtime.LastRunTimeMs;
    string cmd=(argument??"").Trim().ToLowerInvariant();
    bool direct=(source&(UpdateType.Terminal|UpdateType.Trigger|UpdateType.Script))!=0;
    bool initial=bootAuto&&!direct&&cmd=="";
    bootAuto=false;
    if(initial||cmd==""&&direct)cmd="auto";
    if(cmd=="stop"){Halt("Recznie");return;}
    if(cmd.StartsWith("kąt ",StringComparison.Ordinal))cmd="kat "+cmd.Substring(4);
    bool angle=cmd=="kat"||cmd.StartsWith("kat ",StringComparison.Ordinal);
    if(cmd!=""&&cmd!="auto"&&cmd!="druk"&&cmd!="launch"&&!angle){
        Echo("AUTOSCAN TP | auto / druk / kat 1 / launch\nAwaryjnie stop");return;
    }
    if(cmd!="")Log("2.6.11 RUN "+cmd);
    bool launch=cmd=="launch";
    bool begin=cmd=="auto"||cmd=="druk";
    if(!running&&soloPrint&&cmd==""){PrintOnly();return;}
    if(!running&&!begin){
        if(cmd!=""){Log("STOP | najpierw auto");Echo("STOP | Run auto");}
        return;
    }
    if(begin&&!running){
        Begin("auto",0);
        if(!running){StartPrintOnly(cmd);return;}
    }else{
        int previous=changed.Count+powered.Count;
        if(!fan&&(online==0||now<=wakeUntil)&&PlateHere())FitRange();
        string err=CheckHead(false);
        if(err!=""&&flying.Count>0&&host==Me.CubeGrid.EntityId&&!PlateHere()){
            // Permit a short interruption of the camera subgrid. No new launch on stale data.
            if(headLost<0)headLost=now;
            if(now-headLost<1){
                AdvanceFlights();ProbeRate();Echo("RADAR | "+err+" | TP "+flying.Count);return;
            }
        }
        headLost=-1;
        if(err!=""){Halt(err);StartPrintOnly(cmd);return;}
        if(changed.Count+powered.Count!=previous)SaveState();
    }
    if(begin&&!initial&&(!printing||cmd=="druk")&&!ChannelBusy()){
        // Only a deliberate auto or druk starts a first print. A cold boot scans and inspects.
        tpShowError=true;printError="";
        if(mode==0||scan==0&&now>=reprintUntil&&!BaseOK())TpInit(2);
        else {mode=2;nextCheck=inspectAt=0;}
        if(cmd=="druk"){
            if(printing&&!printer.Enabled){printer.Enabled=true;blockedSince=-1;projectorSince=now;}
            noticeUntil=0;nextFrame=nextReport=now;
        }
    }
    if(cmd=="druk"&&ChannelBusy())Note("DRUK PO WYLOCIE");
    if(angle){
        double degrees;
        if(!fan||cmd.Length<=4||!double.TryParse(cmd.Substring(4).Trim().Replace(',','.'),
            System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out degrees)||
            !Finite(degrees)||degrees<.1||degrees>90){
            Echo("AUTO | kat 0.1 .. 90");return;
        }
        spacingDeg=degrees/FanUnits();magnify=1;
        Array.Clear(phase,0,phase.Length);
        lastRegion=0;cursor=12;missedField=0;
        cameraFrame=nextFrame=nextReport=passAt=now;
    }
    if(launch){tpShowError=true;nextReport=nextFrame=now;}
    Prune();
    bool tpBusy=scan>0||launch;
    TpStep(launch);ProbeRate();
    if(launch){Status();nextReport=now+.65;return;}
    if(fan){FanScan();if(!running)return;}
    else if(ahead&&online>0)Watch();
    if(now>=nextReport){nextReport=now+.65;Status();}
    if((!tpBusy||mode==0||!fan)&&Runtime.CurrentInstructionCount<Runtime.MaxInstructionCount*.62)DisplayStep();
}
string Measured(){return measuredRPM<0?"--":measuredRPM.ToString("0.0");}
string Metres(double n) { return n < 1000 ? n.ToString("0") + " m" : (n / 1000).ToString("0.##") + " km"; }
string Kind(Track t)
{
    if (t.Kind == MyDetectedEntityType.Asteroid) return "ASTEROIDA";
    if (t.Kind == MyDetectedEntityType.SmallGrid) return "MALY GRID";
    if (t.Kind == MyDetectedEntityType.LargeGrid) return "DUZY GRID";
    if (t.Kind == MyDetectedEntityType.Missile) return "RAKIETA";
    if (t.Kind == MyDetectedEntityType.Meteor) return "METEOR";
    return "POSTAC";
}
// LCD. A single measured frame is shared by the nine tiles. No other LCD is claimed.
readonly Color dark = new Color(5,12,19), cyan = new Color(87,226,250), white = new Color(255,255,255),
    tpGreen = new Color(65,255,110), red = new Color(255,56,60), muted = new Color(154,182,196), gold = new Color(255,190,75);
readonly List<MySprite> scene = new List<MySprite>(340), rings = new List<MySprite>(150);
readonly StringBuilder measure = new StringBuilder();
readonly Vector2 center = new Vector2(256,234);
const float Radius = 221, Depth = .46f, Lift = .64f;
double zoom;
int tileNext = -1;
IMyTextSurface metric;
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
    if (size.X <= 0 || size.Y <= 0) { if(!string.IsNullOrEmpty(text)) lcdReady=false; return; }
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
    // The thin crosshair and ship icon provide a fixed frame. No fake beam at the bow.
    rings.AddRange(scene);
}
Vector2 Project(Vector3D offset, MatrixD basis, double scale, out Vector2 foot)
{
    float k = (float)(Radius / scale);
    foot = center + new Vector2((float)Vector3D.Dot(offset,basis.Right)*k,
        -(float)Vector3D.Dot(offset,basis.Forward)*k*Depth);
    return foot - new Vector2(0,(float)Vector3D.Dot(offset,basis.Up)*k*Lift);
}
Color Ink(Track t) { return t.Relation == 4 ? gold : t.Relation == 3 ? red : white; }
bool Old(Track t) { return now-t.Seen>3; }
void Blip(Track t, Vector3D offset, MatrixD basis, bool focus)
{
    Vector2 foot;
    var at = Project(offset,basis,zoom,out foot);
    Color color = Ink(t);
    bool old = Old(t);
    if (old) color = t.Relation == 4 ? new Color(192,134,52) : t.Relation == 3 ? new Color(215,60,62) : new Color(182,194,204);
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
    if (focus)
    {
        for (int j = -1; j <= 1; j += 2)
        {
            var edge = at + new Vector2(13*j,0);
            Line(edge-new Vector2(0,7),edge+new Vector2(0,7),Color.Black,4);
            Line(edge-new Vector2(0,7),edge+new Vector2(0,7),cyan,2);
        }
    }
}

void RangeMark(float f)
{
    float y = center.Y + Radius*Depth*f;
    Label(Metres(zoom*f),256,y+(f == 1 ? 24 : 10),79,15,gold);
}
void Directions(MatrixD axes)
{
    // Camera direction follows the live lens even between measurements.
    // The last measured direction stays in world space while the ship turns.
    if(online>0)
    {
        Vector2 foot;
        var tip=Project(scanAxis*(zoom*.78),axes,zoom,out foot);
        Line(center,foot,new Color(30,114,127),2);
        if((tip-foot).LengthSquared()>9)
        {
            Line(foot,tip,new Color(40,161,182),1.7f);
            Shape("Circle",foot,7,4,cyan);
        }
        Line(center,tip,cyan,2.4f);
        Shape("Circle",tip,10,10,dark);
        Shape("Circle",tip,7,7,cyan);
        string azText=Math.Abs(Vector3D.Dot(scanAxis,axes.Up))>.999999?"--":Signed(Bearing(scanAxis,axes));
        Label("KAM AZ "+azText,84,72,148,19,cyan);
        Label("KAM EL "+Signed(Elevation(scanAxis,axes)),256,72,148,19,cyan);
    }
    if(RecentRay())
    {
        Vector2 foot;
        var end=Project(sightAxis*(zoom*.93),axes,zoom,out foot);
        var d=end-center;
        if(d.LengthSquared()>1)
        {
            for(int j=2;j<=9;j++)Line(center+d*(j*.1f),center+d*(j*.1f+.045f),gold,1.8f);
            Shape("SquareSimple",end,7,7,gold,.7853982f);
        }
        if(!printing&&(printError==""||mode!=1)&&(now>=noticeUntil||(mode==0&&!tpShowError)))Label("SKAN "+DirectionText(sightAxis,axes),256,98,220,16,gold);
    }
}
void Compose()
{
    scene.Clear();lcdReady=true;
    if(parkOnly)
    {
        Label("ZEROWANIE",256,132,410,40,gold);
        Label("ROTOR  "+Ang(az.angle),256,222,445,38,white);
        Label("HINGE  "+Ang(el.angle),256,288,445,38,white);
        Label("CEL  0° / 0°",256,380,410,27,cyan);
        return;
    }
    Geometry();
    var origin=Origin();var axes=Basis();
    zoom=range;
    int enemies=0,neutrals=0,past=0,rocks=0,score=-1;
    double nearest=0;
    Track focus=null;
    foreach(var t in tracks)
    {
        bool old=Old(t);
        if(t.Relation==4)rocks++;else if(old)past++;else if(t.Relation==3)enemies++;else neutrals++;
        double d=Vector3D.Distance(t.Position,origin);
        while(zoom<d && zoom<1000000)zoom*=2;
        int rank=(old?0:4)+(t.Relation==4?0:t.Relation==3?2:1);
        if(rank>score || (rank==score && d<nearest)){score=rank;nearest=d;focus=t;}
    }
    // Positions come from the same world-space RC sample that Flight uses for guidance.
    // Include detached rounds in the shared scale before projecting any contacts.
    int airborne=0;
    foreach(var f in flying)if(f.split){
        airborne++;
        double d2=Vector3D.DistanceSquared(f.position,origin);
        while(zoom*zoom<d2&&zoom<1000000)zoom*=2;
    }
    Track selected=mode!=0&&pad!=null&&!pad.Closed?Pick():null;
    if(selected!=null){focus=selected;nearest=Vector3D.Distance(focus.Position,origin);}
    RangeMark(.2f);RangeMark(.5f);RangeMark(1);
    Directions(axes);
    if(now<noticeUntil&&(mode!=0||tpShowError))Label("TP  "+eventText,256,98,466,18,gold);
    else if(mode!=0&&state.StartsWith("GOTOWA",StringComparison.Ordinal)){
        Label("TP "+ReadyCount(),426,98,126,16,cyan);
        if(selected!=null)Label("CEL "+TpKind(selected),84,98,147,16,Ink(selected));
    }
    else if(printing)Label(welding?printProgress:state,256,98,466,18,gold);
    else if(mode==1&&printError!="")Label(printError,256,98,466,18,gold);
    Shape("Triangle",center,22,18,Color.Black);Shape("Triangle",center,17,14,cyan);
    foreach(var t in tracks)if(t!=focus)Blip(t,t.Position-origin,axes,false);
    if(focus!=null)Blip(focus,focus.Position-origin,axes,true);
    if(airborne>0){
        foreach(var f in flying)if(f.split){
            Vector2 foot;
            var at=Project(f.position-origin,axes,zoom,out foot);
            Shape("Circle",at,10,10,Color.Black);
            Shape("Circle",at,7,7,tpGreen);
        }
        Label("TP "+airborne,63,355,95,18,tpGreen);
    }
    Label("AUTO SCAN",84,26,145,25,cyan);
    Label(State(),256,26,153,23,outside||shots==0?gold:cyan);
    Label(fan&&range<requested?"CEL "+Metres(requested):"KAM "+online+"  "+Metres(range),426,26,150,22,online<cameras.Count||range<requested?gold:cyan);
    Line(new Vector2(16,49),new Vector2(496,49),new Color(44,94,105),1.4f);
    if(charge>0)Shape("SquareSimple",new Vector2(355+(float)charge*70,49),(float)charge*140,3,cyan);
    Label("SKANY "+shots,426,72,150,19,white);
    Label(fan&&range<requested?"LIMIT "+Metres(range):fan&&enemies+neutrals+past>0?FanStatus():fan?"POLA "+Math.Min(25,cameras.Count)+"+"+Math.Max(0,cameras.Count-25):sectors?"ZOOM x"+magnify:stream?Measured()+" RPM":ahead?(automatic?(online>=9&&ForceSeat()?"RUN PROSTO":"RUN START"):fixedSeat?"KOKPIT":"KAMERY"):sweep?(pitchStep==.5?"SZYBKI":"DOKLADNY"):"BEZ RUCHU",84,389,150,19,cyan);
    if(focus!=null&&!Old(focus))Label(focus.Velocity.Length().ToString("0.0")+" m/s",256,389,150,20,Ink(focus));
    else if(past>0)Label("SLADY "+past,256,389,150,19,gold);
    else Label(fan?FanLabel():"LAD. "+(int)(100*charge)+"%",256,389,150,19,cyan);
    Label(fan?ScanRate():sectors?"KAM "+lastRegion+"/"+cameras.Count:rocks>0?"AST. "+rocks:stream?"PAS "+cell:sweep?"POLE "+cell+"  "+sample+"/"+(online>=10?10:9):ahead?aimDistance.ToString("0")+" m":"GOT. "+readyCount+"/"+online,426,389,150,19,rocks>0?gold:cyan);
    Line(new Vector2(16,415),new Vector2(496,415),new Color(44,94,105),1.4f);
    if(focus==null)
    {
        Label(outside?"SKIERUJ KAMERY NA WPROST":shots>0?"OSTATNI POMIAR  "+lastRay:ahead||sweep?"CZEKAM NA POMIAR":"TEST  |  RUN AUTO",256,437,418,22,outside?gold:muted);
    }
    else
    {
        var color=Ink(focus);double altitude=Vector3D.Dot(focus.Position-origin,axes.Up);
        Label(Old(focus)?"SLAD":Kind(focus),85,437,150,22,color);
        Label(nearest.ToString("0")+" m",256,437,151,27,color);
        Label(Old(focus)?((int)(now-focus.Seen))+" s TEMU":(altitude>=0?"+":"")+altitude.ToString("0")+" m",426,437,150,21,Old(focus)?gold:color);
    }
    Shape("SquareSimple",new Vector2(28,480),12,12,red,.7853982f);
    Label("WROG  " + enemies,97,480,118,24,red);
    Label("SKALA " + Metres(zoom),256,480,150,26,gold);
    Shape("Circle",new Vector2(363,480),13,13,white);
    Label("NEUTR.  " + neutrals,434,480,119,24,white);
}
// Multiplayer sends only changed sprite indices. Shift the list by one
// invisible entry per panel at startup, again after 2 s and every 10 s
// after that. A late client gets the static grid without a blank frame.
class LcdPhase { public double Next; public bool Pad; }
readonly Dictionary<long,LcdPhase> lcdSync=new Dictionary<long,LcdPhase>();
bool lcdReady;
bool Usable(IMyTextPanel p, int tile)
{
    if (!PanelAt(p,tile) || !Local(p)) return false;
    if (p.IsWorking && p.SurfaceSize.X>0 && p.SurfaceSize.Y>0 && p.TextureSize.X>0 && p.TextureSize.Y>0) return true;
    lcdSync.Remove(p.EntityId);
    return false;
}
bool Setup(IMyTextPanel p, int tile)
{
    if (!Usable(p,tile)) return false;
    if (p.ContentType != ContentType.SCRIPT && Own(p)) p.ContentType = ContentType.SCRIPT;
    if (p.Script != "" && Own(p)) p.Script = "";
    Color bg = tile > 0 && tile<=9 || (p.BlockDefinition.SubtypeId ?? "").Contains("TransparentLCD") ? new Color(0,0,0,0) : dark;
    if (p.ScriptBackgroundColor != bg && Own(p)) p.ScriptBackgroundColor = bg;
    return Own(p);
}
void Paint(IMyTextPanel p, int tile)
{
    if (!Setup(p,tile)) return;
    if(!lcdReady){lcdSync.Remove(p.EntityId);return;}
    if(tile==10)tile=0;
    float side = Math.Min(p.SurfaceSize.X,p.SurfaceSize.Y);
    float k = side / 512 * (tile == 0 ? 1 : 3);
    var offset = (p.TextureSize-new Vector2(side))*.5f;
    if (tile != 0) offset -= new Vector2((tile-1)%3,(tile-1)/3)*side;
    if (Local(p)) Emit(p,p.EntityId,k,offset,tile);
}
void Emit(IMyTextSurface p,long id,float k,Vector2 offset,int tile)
{
    var texture=p.TextureSize;
    LcdPhase phase;
    if(!lcdSync.TryGetValue(id,out phase))lcdSync[id]=phase=new LcdPhase();
    if(now>=phase.Next)
    {
        phase.Pad=!phase.Pad;
        phase.Next=now+(phase.Next==0?2:10);
    }
    using (var frame = p.DrawFrame())
    {
        if(phase.Pad)frame.Add(new MySprite(SpriteType.TEXTURE,"SquareSimple",new Vector2(-4),new Vector2(1),new Color(0,0,0,0)));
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
// Own programmable block only. Reuse the sprite buffer exclusively between
// completed wall frames. A missed display update must not stop the controller.
double pbAt;
int pbIndex;
void PbPanel(int i)
{
    if(Me.SurfaceCount<=i)return;
    try
    {
        var p=Me.GetSurface(i);
        var s=p.SurfaceSize;
        if(s.X<=0||s.Y<=0||p.TextureSize.X<=0||p.TextureSize.Y<=0)return;
        if(p.ContentType!=ContentType.SCRIPT)p.ContentType=ContentType.SCRIPT;
        if(p.Script!="")p.Script="";
        if(p.ScriptBackgroundColor!=dark)p.ScriptBackgroundColor=dark;
        metric=p;scene.Clear();lcdReady=true;
        bool wide=s.X>s.Y;
        float h=i>0?200:wide?320:500,k=s.Y/h,w=s.X/k;
        if(i==0)PbRadar(w,h,wide);
        else PbRail(w);
        if(lcdReady)Emit(p,-1-i,k,(p.TextureSize-s)*.5f,0);
    }
    catch{Echo("PB LCD "+i);}
}
void PbRail(float w)
{
    bool ok=state.StartsWith("GOTOWA "),off=!running&&!soloPrint&&!ok&&printError=="";
    string title=off?"STOP":ok?"GOTOWA":welding?printProgress:scan!=0?"SKAN TP":state=="KANAL ZAJETY"?"KANAL":mode==0||printError!=""?"BLAD TP":"CZEKA";
    var c=off?muted:ok?tpGreen:welding?cyan:gold;
    float x=(w+88)/2;
    Shape("Triangle",new Vector2(51,64),39,67,c);
    Shape("Triangle",new Vector2(51,116),74,62,c);
    Shape("SquareSimple",new Vector2(51,113),39,76,c);
    Shape("Circle",new Vector2(51,91),19,19,dark);
    Shape("SquareSimple",new Vector2(51,163),26,8,c);
    Label(title,x,57,w-126,59,c);
    Line(new Vector2(106,100),new Vector2(w-18,100),c,3);
    Label("W LOCIE  "+flightIds.Count,x,144,w-124,48,white);
}
void PbRadar(float w,float h,bool wide)
{
    if(!running){
        Label("RADAR STOP",w/2,h*.4f,w-32,54,gold);
        Label(stopReason==""?"RUN AUTO":stopReason,w/2,h*.6f,w-30,31,white);return;
    }
    var grid=new Color(34,110,132);
    float r=wide?Math.Min(86,.204f*w):111;
    var o=new Vector2(w*(wide?.25f:.5f),wide?155:190);
    Label("AUTO SCAN",w*.28f,29,w*.5f,34,cyan);
    Label(Metres(range),w*.78f,29,w*.36f,34,gold);
    Line(new Vector2(14,53),new Vector2(w-14,53),grid,3);
    for(int j=3;j>0;j--){
        float d=r*j*2/3;
        Shape("Circle",o,d,d,j==3?cyan:grid);
        Shape("Circle",o,d-5,d-5,dark);
    }
    for(int j=0;j<12;j++){
        float a0=j*.523599f;
        var d=new Vector2((float)Math.Sin(a0),-(float)Math.Cos(a0));
        Line(o+d*(r+4),o+d*(r+(j%3==0?13:9)),j%3==0?white:cyan,3);
    }
    Shape("SquareSimple",o,2,2*r+12,grid);
    Shape("SquareSimple",o,2*r+12,2,grid);
    var b=Basis();
    if(RecentRay()){
        var hit=o+Plot(sightAxis,b,r);
        Line(o,hit,cyan,4);
        Shape("Circle",hit,12,12,gold);
    }
    Shape("Triangle",o,23,26,white);
    var origin=Origin();
    Track near=null;double dist=0;int hostile=0,other=0;
    foreach(var t in tracks){
        if(t.Relation==4||Old(t)||t.misses>0)continue;
        var v=t.Position-origin;
        double d=v.Length();
        if(d>range)continue;
        if(t.Relation==3)hostile++;else other++;
        Shape(t.Relation==3?"SquareSimple":"Circle",o+Plot(v/range,b,r),15,15,Ink(t),.7854f);
        if(near==null||t.Relation>near.Relation||t.Relation==near.Relation&&d<dist){near=t;dist=d;}
    }
    if(!wide){
        Shape("SquareSimple",new Vector2(42,163),18,18,red,.7854f);
        Shape("Circle",new Vector2(w-42,163),21,21,white);
        Label(hostile.ToString(),42,210,61,44,hostile>0?red:muted);
        Label(other.ToString(),w-42,210,61,44,other>0?white:muted);
    }
    float y=wide?283:357;
    Shape("SquareSimple",new Vector2(w/2,y),w-28,57,new Color(13,40,55));
    Label(online==0?"BRAK KAMER":near==null?(RecentRay()?"SZUKAM":"LAD. "+(int)(100*charge)+"%"):TpKind(near)+"  "+Metres(dist),w/2,y,w-52,37,online==0?gold:near==null?cyan:Ink(near));
    float a=wide?w*.75f:w/4;
    Label("KAMERY",a,wide?85:412,w*.43f,26,muted);
    Label(online+"/"+cameras.Count,a,wide?128:459,w*.43f,47,online==cameras.Count?tpGreen:gold);
    Label("SKANY",w*.75f,wide?178:412,w*.43f,26,muted);
    Label(fan?ScanRate():shots.ToString(),w*.75f,wide?221:459,w*.43f,47,white);
}
Vector2 Plot(Vector3D v,MatrixD b,float r)
{
    return new Vector2((float)Vector3D.Dot(v,b.Right),-(float)Vector3D.Dot(v,b.Forward))*r;
}
// One compact LCD for the whole array. Rows 1-5 match the central
// cells. The last three rows list the rim counterclockwise from the right.
void FanPanel()
{
    Label("KAM "+online+"/"+cameras.Count,92,25,156,23,cyan);
    Label(ScanRate(),257,25,152,21,white);
    Label(range<requested?"CEL "+Metres(requested):Metres(range),427,25,139,22,gold);
    Line(new Vector2(16,47),new Vector2(496,47),cyan,2);
    Label(range<requested?"LIMIT "+Metres(range):shortLenses>0?"KROTSZE KAM "+shortLenses:"SRODEK  5 x 5",256,65,278,18,range<requested?gold:muted);
    // One size measurement for all fields and one text sprite per lens.
    measure.Clear();measure.Append("88  OFF");
    var box=metric.MeasureStringInPixels(measure,"Debug",1);
    if(box.X<=0||box.Y<=0){lcdReady=false;return;}
    float font=Math.Min(80/Math.Max(1f,box.X),20/Math.Max(1f,box.Y));
    for(int i=0;i<cameras.Count;i++)
    {
        bool inner=i<25;
        float x=66+95*(i%5),y=105+43*(i/5)+(inner?0:36);
        string r=cameraResult[i];
        bool stale=r!=null&&now-cameraAt[i]>Math.Max(6,cameras.Count/Math.Max(1,rate)+1);
        Color ink=!upLens[i]||r=="KAT"?gold:r==null||stale?muted:r=="WROG"?red:r=="PUSTO"?cyan:white;
        string state=!upLens[i]?"OFF":r==null?"--":r=="PUSTO"?"·":r=="WROG"?"W":r=="NEUTRALNY"?"N":r=="KADLUB"?"K":r=="ASTEROIDA"?"A":r=="KAT"?"!":"?";
        if(followup[i]&&upLens[i])state="T"+state;
        Shape("SquareSimple",new Vector2(x,y),89,37,r!=null&&now-cameraAt[i]<.55?new Color(22,79,91):new Color(15,35,46));
        var txt=MySprite.CreateText((i+1).ToString("00")+"  "+state,"Debug",ink,font,TextAlignment.CENTER);
        txt.Position=new Vector2(x,y-box.Y*font*.5f);scene.Add(txt);
    }
    if(cameras.Count>25)Label("OBWOD  "+(cameras.Count-25),256,318,262,18,gold);
    Label(FanLabel(),115,484,202,18,cyan);
    Label(FanStatus(),363,484,257,19,lastRay=="WROG"?red:white);
}
// The optional 3x3 LCD displays real ray results, never a camera image.
void CameraPanel()
{
    metric=cameraLCD;scene.Clear();lcdReady=true;
    if(parkOnly){Compose();Paint(cameraLCD,10);return;}
    if(fan){FanPanel();Paint(cameraLCD,10);return;}
    int pages=(cameras.Count+8)/9,page=(int)(now/5)%pages;
    Label(pages==1?"KAMERY":"KAM "+(page+1)+"/"+pages,88,27,141,25,cyan);
    Label(State(),255,27,165,23,white);
    Label(sectors?"ZOOM x"+magnify:Metres(range),427,27,143,22,gold);
    Line(new Vector2(16,51),new Vector2(496,51),cyan,2);
    for(int slot=0;slot<9;slot++)
    {
        int i=page*9+slot;
        if(i>=MaxLenses||pages>1&&i>=cameras.Count)break;
        int col=sectors&&!precise?rayX[slot]+1:slot%3,row=sectors&&!precise?1-rayY[slot]:slot/3;
        float x=96+col*160,y=124+row*134;
        string answer=cameraResult[i];
        double age=now-cameraAt[i];
        bool fresh=answer!=null&&age<3;
        var color=!fresh?muted:answer=="WROG"?red:answer=="PUSTO"?cyan:gold;
        bool latest=lastRegion==i+1;
        Shape("SquareSimple",new Vector2(x,y),152,125,latest?cyan:new Color(36,64,78));
        Shape("SquareSimple",new Vector2(x,y),148,121,new Color(10,24,34));
        Label("KAM "+(i+1)+(followup[i]?"  CEL":""),x,y-41,130,17,latest?cyan:muted);
        Label(answer??(i>=cameras.Count?"BRAK":"--"),x,y-9,137,24,color);
        if(answer!=null)
        {
            if(cameraDist[i]>0)Label(cameraDist[i].ToString("0")+" m",x,y+17,137,19,color);
            Label(((int)age)+" s temu",x,y+42,135,15,muted);
        }
    }
    Label("SKANY "+shots,124,486,210,21,white);
    Label(!ahead&&!sweep?"RUN AUTO":!sectors?(Viewed()?"WIDOK K"+(viewIndex+1):"RUN PROSTO"):precise?(Viewed()?"WIDOK K"+(viewIndex+1):"FOTEL")+"  "+FineStep().ToString("0.##")+" m":aimAz==0&&aimEl==0?"ODSTEP "+(spacingDeg/magnify).ToString("0.####")+"°":Signed(aimAz)+" / "+Signed(aimEl),377,486,222,20,cyan);
    Paint(cameraLCD,10);
}
// One complete panel or one wall tile per update. Skip detached/retagged panels.
void DisplayStep()
{
    if (tileNext < 0)
    {
        if(cameraLCD!=null&&now>=cameraFrame&&Usable(cameraLCD,10))
        {
            cameraFrame=now+(averageMs>.22?2:fan&&averageMs<.18?.49:1);
            CameraPanel();return;
        }
        if(now>=pbAt&&(now<nextFrame||now>pbAt+1)&&Me.SurfaceCount>0){
            pbAt=now+(averageMs>.20?1.6:.65);
            PbPanel(pbIndex);pbIndex=Me.SurfaceCount>1?1-pbIndex:0;return;
        }
        if (now < nextFrame) return;
        nextFrame = now + (averageMs > .22 ? 2 : sweep || ahead || tracks.Count > 0 ? .33 : 1.0);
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
string stopReason="";
void StopPanel(IMyTextPanel p, int tile, bool blankOnly = false)
{
    if (!Setup(p,tile) || !Local(p)) return;
    using (var frame = p.DrawFrame())
    {
        if (blankOnly || (tile != 0 && tile != 5 && tile != 10)) return;
        bool parked=parkOnly&&stopReason.StartsWith("ROTOR ",StringComparison.Ordinal);
        var s = MySprite.CreateText(parked?"OSIE ZERO":"SKAN STOP","Debug",parked?cyan:gold,Math.Min(p.SurfaceSize.X,p.SurfaceSize.Y)/430f,TextAlignment.CENTER);
        s.Position = p.TextureSize*.5f - new Vector2(0,39*s.RotationOrScale);
        frame.Add(s);
        if(stopReason!=""&&stopReason!="Recznie"&&stopReason!="Zmiana trybu")
        {
            string first=stopReason.Split('\n')[0];
            float width=p.MeasureStringInPixels(new StringBuilder(first),"Debug",1).X;
            if(width<=0)return;
            var err=MySprite.CreateText(first,"Debug",white,Math.Min(s.RotationOrScale*.69f,p.SurfaceSize.X*.90f/width),TextAlignment.CENTER);
            err.Position=p.TextureSize*.5f+new Vector2(0,8*s.RotationOrScale);
            frame.Add(err);
        }
    }
}
void Blank()
{
    if(cameraLCD!=null)StopPanel(cameraLCD,10);
    foreach (var p in copies) StopPanel(p,0);
    if (tiled) for (int i = 0; i < 9; i++) StopPanel(wall[i],i+1);
}
