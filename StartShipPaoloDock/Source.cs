// ------- CONFIG -------
// SEAI DOK 1.2 / aktualna matka Pabla + LCD kontroli ruchu
static readonly bool DockLcd = true;
const string DockLcdTag = "[SEAI] DOK"; // osobny LCD na gridzie matki
static readonly bool DockCheckClearance = false; // false: bez blokady obrysu wylotu; zajete porty nadal odrzucane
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
enum Sm{Resume,Probe,Go,Hold,Wait}IMyShipController _b;readonly List<IMyShipController>_ac=new List<IMyShipController>();readonly List<IMySolarPanel>_o=
new List<IMySolarPanel>();readonly List<IMyGyro>_f=new List<IMyGyro>();readonly List<IMyThrust>_bd=new List<IMyThrust>();readonly List<IMyBatteryBlock>_D
=new List<IMyBatteryBlock>();readonly List<IMyPowerProducer>_aM=new List<IMyPowerProducer>();readonly List<IMyReactor>_N=new List<IMyReactor>();readonly List<IMyGasTank>
_E=new List<IMyGasTank>();readonly List<IMyGasGenerator>_F=new List<IMyGasGenerator>();readonly List<IMyLandingGear>_aN=new List<IMyLandingGear>();readonly
List<IMyShipConnector>_e=new List<IMyShipConnector>();readonly List<IMyDoor>_G=new List<IMyDoor>();readonly List<IMyAirVent>_aw=new List<IMyAirVent>();
readonly List<IMyOxygenFarm>_ax=new List<IMyOxygenFarm>();readonly List<IMySolarFoodGenerator>_O=new List<IMySolarFoodGenerator>();readonly List<IMyTerminalBlock>
_ay=new List<IMyTerminalBlock>();readonly HashSet<IMyCubeGrid>_aO=new HashSet<IMyCubeGrid>();readonly List<IMySensorBlock>_ad=new List<IMySensorBlock>();
readonly List<IMyFunctionalBlock>_H=new List<IMyFunctionalBlock>();readonly List<IMyAssembler>_k=new List<IMyAssembler>();readonly List<IMyRefinery>_az=new
List<IMyRefinery>();readonly List<IMyFlightMovementBlock>_I=new List<IMyFlightMovementBlock>();readonly List<IMyDefensiveCombatBlock>_J=new List<IMyDefensiveCombatBlock>();
readonly List<IMyTerminalBlock>_aP=new List<IMyTerminalBlock>();readonly List<IMyTerminalBlock>_ae=new List<IMyTerminalBlock>();readonly List<IMyTerminalBlock>
_T=new List<IMyTerminalBlock>();readonly List<IMyTerminalBlock>_aA=new List<IMyTerminalBlock>();readonly List<MyInventoryItem>_c=new List<MyInventoryItem>();
readonly List<string>_g=new List<string>();readonly StringBuilder _h=new StringBuilder(),_bE=new StringBuilder();string _af="",_bF="";int _aB;double
_a,_b1;public Program(){Runtime.UpdateFrequency=UpdateFrequency.Update10;Refresh();AutoRefill();SensorSetup();_ag=true;FreeGyros();var p=(Storage??"").Split(';');
double x,y,z,a;if(p.Length>=5&&double.TryParse(p[1],out x)&&double.TryParse(p[2],out y)&&double.TryParse(p[3],out z)&&double.TryParse(p[4],out a)){_i=p[0]=="1";
Vector3D s=new Vector3D(x,y,z);if(s.LengthSquared()>0.5&&a>0){_v=Vector3D.Normalize(s);_P=a;_be=true;}if(p.Length>=6&&double.TryParse(p[5],out a)&&a>0)_aQ
=a;if(p.Length>=10&&double.TryParse(p[7],out x)&&double.TryParse(p[8],out y)&&double.TryParse(p[9],out z)){_s=p[6]=="1";_w=new Vector3D(x,y,z);}}if(p.Length
>=13){_p=p[10]=="1";_U=p[11];foreach(var s in p[12].Split(',')){long id;if(long.TryParse(s,out id))_K.Add(id);}}if(p.Length>=14)foreach(var s in p[13].Split(','))
{long id;if(long.TryParse(s,out id))_ah.Add(id);}_ai=p.Length>=15&&p[14]=="1";}public void Save(){Storage=(_i?"1":"0")+";"+_v.X+";"+_v.Y+";"+_v.Z+";"
+_P+";"+_aQ+";"+(_s?"1":"0")+";"+_w.X+";"+_w.Y+";"+_w.Z+";"+(_p?"1":"0")+";"+_U+";"+string.Join(",",_K)+";"+string.Join(",",_ah)
+";"+(_ai?"1":"0");}public void Main(string arg,UpdateType u){try{Run(arg);}catch(Exception){FreeGyros();throw;}}void Run(string arg){_aB++;_a+=Runtime.TimeSinceLastRun.TotalSeconds;
arg=(arg??"").Trim().ToLowerInvariant();if(arg.Length>0)Command(arg);if(_af.Length==0&&(_aB%12==0)&&KeyBlockGone()){FreeGyros();Refresh();}else if(_af.Length
>0&&_a-_b1>30)Refresh();bool slow=_aB%6==0||_bF.Length==0;if(slow){AwayTick();FleeTick();}if(DronePort||DockPort)DockTick();if(_i)AimTick();if(CabinControl)
CabinTick();if(slow){AlgaeTick();Measure();ReactorTick();EcoTick();GyroCheck();GyroTick();GenTick();Alarms();Draw();BuildText();}else if(arg.Length>0)BuildText();
Echo(_bF);if(DronePort||DockPort)Echo(DockText());AtcTick();Echo("Runtime "+Runtime.LastRunTimeMs.ToString("0.000")+" ms, instr "+Runtime.CurrentInstructionCount);}string
_bf="";void Command(string arg){arg=arg.Replace('\u00f3','o').Replace('\u0142','l').Replace('\u0144','n').Replace('\u00f1','n').Replace('\u0107','c');_bf=arg;bool
top=arg=="gora",flip=arg=="odwroc";if(top||flip||arg=="slonce"||arg=="stop")_U="";if(flip&&_b!=null&&!_b.Closed)_w=-_b.WorldMatrix.Up;if(flip||(top
||arg=="slonce")&&!(_i&&_s==top)){_i=true;_s=top||flip;_bg=-1e9;FreeGyros();NewSearch();}else if(top||arg=="slonce"||arg=="stop"){_i=false;_ag=true;FreeGyros();
_x="";}else if(arg=="refresh"){FreeGyros();Refresh();AutoRefill();SensorSetup();NewSearch();}else _bf+=" - nie znam";}bool KeyBlockGone(){if(_b==null||_b.Closed)
return true;for(int i=0;i<_o.Count;i++)if(_o[i].Closed)return true;for(int i=0;i<_f.Count;i++)if(_f[i].Closed)return true;return false;}void Refresh()
{_b1=_a;_bh=-1e9;_af="";_b=null;_bG=-1e9;_ac.Clear();_o.Clear();_f.Clear();_bd.Clear();_D.Clear();_aM.Clear();_N.Clear();_E.Clear();
_F.Clear();_aN.Clear();_e.Clear();_G.Clear();_aw.Clear();_ax.Clear();_O.Clear();_ay.Clear();_y.Clear();_aj.Clear();_ad.Clear();
_H.Clear();_ae.Clear();_aP.Clear();_bH=true;_I.Clear();_J.Clear();_k.Clear();_az.Clear();_aO.Clear();_ak.Clear();_aO.Add(Me.CubeGrid);
_T.Clear();_aA.Clear();GridTerminalSystem.GetBlocksOfType(_aA,b=>b.IsSameConstructAs(Me));int best=-1;for(int i=0;i<_aA.Count;i++){var b=_aA[i];bool mine=!b.CustomName.Contains(IgnoreTag);
if(b.CubeGrid!=null)_aO.Add(b.CubeGrid);var mb=b as IMyMechanicalConnectionBlock;if(mb!=null)_ak.Add(mb);if(mb!=null&&mb.TopGrid!=null)_aO.Add(mb.TopGrid);
if(b.HasInventory)_T.Add(b);var se=b as IMySensorBlock;if(se!=null){if(mine)_ad.Add(se);continue;}if((b.BlockDefinition.TypeIdString+b.BlockDefinition.SubtypeId).Contains("SurvivalKit"))
{if(mine)_ae.Add(b);continue;}if(b is IMyAssembler||b is IMyRefinery||b is IMyLightingBlock||b is IMyOreDetector||b is IMyTextPanel){_H.Add((IMyFunctionalBlock)b);
var rf=b as IMyRefinery;if(rf!=null)_az.Add(rf);var am=b as IMyAssembler;if(b.BlockDefinition.SubtypeId.Contains("FoodProcessor"))_aP.Add(b);else if(am!=
null)_k.Add(am);continue;}var mv=b as IMyFlightMovementBlock;if(mv!=null){_I.Add(mv);continue;}var df=b as IMyDefensiveCombatBlock;if(df!=null){_J.Add(df);
continue;}var c=b as IMyShipController;if(c!=null){_ac.Add(c);var sp=b as IMyTextSurfaceProvider;int n=(sp!=null?sp.SurfaceCount:0)+(c.IsMainCockpit?100:0);if(n
>best){best=n;_b=c;}continue;}var pn=b as IMySolarPanel;if(pn!=null)_o.Add(pn);var bat=b as IMyBatteryBlock;if(bat!=null){_D.Add(bat);continue;}var pr=
b as IMyPowerProducer;if(pr!=null){_aM.Add(pr);var re=b as IMyReactor;if(re!=null)_N.Add(re);continue;}var gy=b as IMyGyro;if(gy!=null){if(mine)_f.Add(gy);
continue;}var th=b as IMyThrust;if(th!=null){_bd.Add(th);continue;}var tk=b as IMyGasTank;if(tk!=null){_E.Add(tk);continue;}var gn=b as IMyGasGenerator;if(gn
!=null){if(mine)_F.Add(gn);continue;}var lg=b as IMyLandingGear;if(lg!=null){_aN.Add(lg);continue;}var cn=b as IMyShipConnector;if(cn!=null){_e.Add(cn);
continue;}var dr=b as IMyDoor;if(dr!=null){if(mine)_G.Add(dr);continue;}var av=b as IMyAirVent;if(av!=null){if(mine)_aw.Add(av);continue;}var of=b as IMyOxygenFarm;
if(of!=null){_ax.Add(of);continue;}IMySolarFoodGenerator fg;if(b is IMyFunctionalBlock&&b.Components!=null&&b.Components.TryGet<IMySolarFoodGenerator>(out fg)
&&fg!=null){_O.Add(fg);_ay.Add(b);}}_Q.RemoveAll(d=>!_G.Contains(d));if(DronePort||DockPort)DroneRadio();if(_b==null)_af+="brak kokpitu\n";
if(_o.Count==0)_af+="brak paneli\n";if(_f.Count==0)_af+="brak zyroskopu\n";}bool _i,_ag,_be;bool _s;Vector3D _w;Sm _al;Vector3D _v,
_bi,_bI;double _P=1;double _bg=-1e9,_bJ,_bj,_bK,_aR=SunRetrySec,_aS=-1;double _aQ=1,_L;Vector3D _b2;bool _aC;int _aD,_am,
_aE;string _x="";readonly Vector3D[]_V=new Vector3D[4];readonly double[]_an=new double[4];IMySolarPanel Panel(){for(int i=0;i<_o.Count;i++)if(Ours(_o[i])
&&_o[i].IsFunctional)return _o[i];return null;}double Light(Vector3D n){double r=0;for(int i=0;i<_o.Count;i++){var p=_o[i];if(!Ours(p)||!p.IsFunctional
||Math.Abs(Vector3D.Dot(p.WorldMatrix.Forward,n))<0.99)continue;r=Math.Max(r,p.MaxOutput/RatedMW(p));}return r;}static double RatedMW(IMySolarPanel p){double mw=
p.CubeGrid.GridSizeEnum==MyCubeSize.Large?0.16:0.04;return p.BlockDefinition.SubtypeId.Contains("Corner")?mw/2:mw;}string Blocked(){if(_b==null||_b.Closed)return
"brak kokpitu";if(Panel()==null)return"brak paneli";bool gyro=false;for(int i=0;i<_f.Count;i++)if(Ours(_f[i])&&_f[i].IsWorking)gyro=true;if(!gyro)return
"brak zyroskopu";if(_b.GetNaturalGravity().Length()>GravityLimit)return"grawitacja";if(Fleeing())return"leci blok AI";string h=Held();return h.Length>0||!_bL
&&!DroneStays()?h:"podlatuje maly statek";}string Held(){for(int i=0;i<_aN.Count;i++)if(Ours(_aN[i])&&_aN[i].IsLocked)return"podwozie trzyma";return Docked();
}readonly List<IMyShipConnector>_bk=new List<IMyShipConnector>();readonly List<IMyLandingGear>_bl=new List<IMyLandingGear>();double _bh=-1e9;string Docked()
{bool any=false;for(int i=0;i<_e.Count;i++)if(Ours(_e[i])&&_e[i].Status==MyShipConnectorStatus.Connected)any=true;if(!any){_bh=-1e9;return"";}if(_a
-_bh>5){_bh=_a;GridTerminalSystem.GetBlocksOfType(_bk,b=>!b.IsSameConstructAs(Me));GridTerminalSystem.GetBlocksOfType(_bl,b=>!b.IsSameConstructAs(Me));
}for(int i=0;i<_e.Count;i++){if(!Ours(_e[i])||_e[i].Status!=MyShipConnectorStatus.Connected)continue;var o=_e[i].OtherConnector;if(!Small(o)||!_bk.Contains(o))
return"zadokowany";}for(int i=0;i<_bk.Count;i++){var c=_bk[i];if(c.Closed||c.Status!=MyShipConnectorStatus.Connected)continue;var o=c.OtherConnector;if(!Small(c)
||o==null||!o.IsSameConstructAs(Me))return"maly statek tez zadokowany";}for(int i=0;i<_bl.Count;i++)if(!_bl[i].Closed&&_bl[i].IsLocked)return"podwozie malego statku trzyma";
return"";}bool Small(IMyShipConnector o){return o!=null&&!o.CubeGrid.IsStatic&&o.CubeGrid.GridSizeEnum==MyCubeSize.Small&&Me.CubeGrid.GridSizeEnum==MyCubeSize.Large;
}bool PilotInput(){for(int i=0;i<_ac.Count;i++){var c=_ac[i];if(c.Closed||!c.IsUnderControl)continue;if(c.RotationIndicator.LengthSquared()>1e-4||Math.Abs(c.RollIndicator)
>0.01||c.MoveIndicator.LengthSquared()>1e-4)return true;}return false;}void NewSearch(){_al=Sm.Resume;_am=_aE=0;_L=0;_aC=false;_aR=SunRetrySec;_bJ
=_a;}void AimTick(){string why=Blocked();bool input=why.Length==0&&PilotInput();if(why.Length>0||input){_bg=_a;NewSearch();}if(why.Length>0||input||_a
-_bg<SunDelay){FreeGyros();_x=why.Length>0?why:"sterujesz Ty";return;}Vector3D n=Panel().WorldMatrix.Forward;if(_bI==Vector3D.Zero||Angle(n,_bI)>
0.01){_bI=n;_bJ=_a;}bool still=_a-_bJ>2.5;switch(_al){case Sm.Resume:_x="start";if(_be)Go(_v,n);else StartProbe(n);break;case Sm.Probe:
_x="szukam "+(_aD+1)+"/4";if(TooLong())break;if(Turn(n,_V[_aD])>0.03||!still)break;_V[_aD]=n;_an[_aD]=Light(n);_bj=_a;if(++_aD>=4)Solve(n);break;
case Sm.Go:_x="obracam";if(TooLong())break;if(Turn(n,_bi)>0.03||!still)break;Arrived(n);break;case Sm.Hold:_x=_s?"gora do slonca":"na sloncu";if(Angle(n,
_bi)>0.05){Go(_bi,n);break;}if(Light(n)>=_P*0.92)_aS=-1;else if(_aS<0)_aS=_a;else if(_a-_aS>5)StartProbe(n);break;case Sm.Wait:_x=_b3
+", proba za "+Math.Max(0,_bK-_a).ToString("0")+" s";if(_a>=_bK){_am=_aE=0;_L=0;_aC=false;_al=Sm.Resume;}break;}}void Arrived(Vector3D n)
{double r=Light(n);if(_aC){Settle(n,r);return;}bool exact=Math.Abs(r-_P)<=_P*0.015;if(!exact&&(_am<2||r<_P*0.9)){Retry(n,n);return;}if(r>_L){_L
=r;_b2=n;}if(_L<_aQ*0.8&&_aE<2){_aE++;_am=0;Vector3D a=Vector3D.CalculatePerpendicularVector(n);StartProbe(_aE==1?a:Vector3D.Cross(n,a));return;
}if(r<_L*0.95){Back(n);return;}Settle(n,r);}void Back(Vector3D n){_aC=true;_v=_b2;_P=_L;_am=2;Go(_v,n);}void Dark(Vector3D n){if(_L>0&&
!_aC)Back(n);else WaitFor("cien");}void Settle(Vector3D n,double r){if(r<0.02){WaitFor("cien");return;}Vector3D up=_b.WorldMatrix.Up;if(_w==Vector3D.Zero)
{if(_s)_w=Vector3D.Dot(n,up)<0?-n:n;}else if(r>=_aQ*0.8)_w=Vector3D.Dot(n,_w)<0?-n:n;_aQ=Math.Max(_L,r);_P=r;_v=n;_L=0;_aE=0;_aC=false;
_al=Sm.Hold;_am=0;_aR=SunRetrySec;_aS=-1;FreeGyros();}Vector3D Want(Vector3D s,Vector3D n){double d=_s&&_w!=Vector3D.Zero?Vector3D.Dot(s,_w)*Vector3D.Dot(n,
_b.WorldMatrix.Up):Vector3D.Dot(s,n);return d<0?-s:s;}void Go(Vector3D s,Vector3D n){_bi=Want(s,n);_bj=_a;_al=Sm.Go;}void StartProbe(Vector3D n){Vector3D a
=Vector3D.CalculatePerpendicularVector(n),b=Vector3D.Cross(n,a);double c=Math.Cos(MathHelper.ToRadians(ProbeDeg)),s=Math.Sin(MathHelper.ToRadians(ProbeDeg));_V[0]
=n;for(int i=0;i<3;i++){double w=Math.PI*2/3*i;_V[i+1]=n*c+(a*Math.Cos(w)+b*Math.Sin(w))*s;}_aD=0;_bj=_a;_al=Sm.Probe;}bool TooLong(){if(_a-_bj<60)return
false;WaitFor("statek sie nie obraca");return true;}void WaitFor(string why){FreeGyros();_b3=why;_al=Sm.Wait;_bK=_a+_aR;_aR=Math.Min(600,_aR
*2);}string _b3="";void Retry(Vector3D n,Vector3D from){if(++_am>=3)Dark(n);else StartProbe(from);}void Solve(Vector3D n){double top=0,xx=1e-9,xy=0,xz=0,
yy=1e-9,yz=0,zz=1e-9;for(int i=0;i<4;i++){var p=_V[i];top=Math.Max(top,_an[i]);xx+=p.X*p.X;xy+=p.X*p.Y;xz+=p.X*p.Z;yy+=p.Y*p.Y;yz+=p.Y*p.Z;zz+=p.Z*p.Z;}if(top<0.02)
{Dark(n);return;}double c0=yy*zz-yz*yz,c1=xz*yz-xy*zz,c2=xy*yz-xz*yy;double e1=xx*zz-xz*xz,e2=xy*xz-xx*yz,g2=xx*yy-xy*xy;double det=xx*c0+xy*c1+xz*c2,best=double.MaxValue;
Vector3D sun=Vector3D.Zero;for(int m=0;m<8&&det>1e-6;m++){Vector3D q=Vector3D.Zero;for(int i=0;i<4;i++)q+=_V[i]*(i>0&&(m>>(i-1)&1)==1?-_an[i]:_an[i]);Vector3D s
=new Vector3D(c0*q.X+c1*q.Y+c2*q.Z,c1*q.X+e1*q.Y+e2*q.Z,c2*q.X+e2*q.Y+g2*q.Z)/det;double err=0;for(int i=0;i<4;i++){double d=Math.Abs(Vector3D.Dot(_V[i],s))-_an[i];
err+=d*d;}if(err<best){best=err;sun=s;}}double len=sun.Length();if(len<top*0.97||Math.Sqrt(best/4)>0.02*len){int k=0;for(int i=1;i<4;i++)if(_an[i]>_an[k])k=i;Retry(n,
_V[k]);return;}_v=sun/len;_P=len;_be=true;Go(_v,n);}static double Angle(Vector3D a,Vector3D b){return Math.Atan2(Vector3D.Cross(a,b).Length(),Vector3D.Dot(a,
b));}double Turn(Vector3D n,Vector3D t){Vector3D ax=Vector3D.Cross(n,t);double ang=Angle(n,t),l=ax.Length();if(l<0.05&&ang>1){Vector3D f=_b.WorldMatrix.Forward;
if(Math.Abs(Vector3D.Dot(f,n))>0.9)f=_b.WorldMatrix.Right;ax=f-n*Vector3D.Dot(f,n);l=ax.Length();}Vector3D w=l>1e-6?ax/l*(Math.Min(TurnRate,ang)*AttitudeSign):
Vector3D.Zero;_ag=true;for(int i=0;i<_f.Count;i++){var g=_f[i];if(!Ours(g)){if(_bm.Remove(g)&&!g.Closed)Free(g);continue;}_bm.Add(g);Vector3D v
=Vector3D.TransformNormal(w,MatrixD.Transpose(g.WorldMatrix));if(!g.GyroOverride)g.GyroOverride=true;g.Pitch=(float)v.X;g.Yaw=(float)v.Y;g.Roll=(float)v.Z;}return
ang;}double _bn=-1;void GyroTick(){_bn=-1;if(GyroAccel<=0||_ao<=0||_b==null||_b.Closed)return;double nm=0;for(int i=0;i<_f.Count;i++){var g=_f[i];
if(!Ours(g)||!g.IsWorking)continue;bool pro=g.BlockDefinition.SubtypeId.Contains("Prototech");nm+=g.CubeGrid.GridSizeEnum==MyCubeSize.Large?(pro?201.6e6:33.6e6):
(pro?4.48e6:0.448e6);}if(nm<=0)return;var cg=Me.CubeGrid;double len=((cg.Max-cg.Min).AbsMax()+1)*cg.GridSize;double want=MathHelper.Clamp(GyroAccel*_ao*len*len
/28/nm,0.01,1);for(int i=0;i<_f.Count;i++){var g=_f[i];if(!Ours(g))continue;if(Math.Abs(g.GyroPower-want)>want*0.05)g.GyroPower=(float)want;if(g.IsWorking)
_bn=g.GyroPower;}}readonly HashSet<IMyGyro>_bm=new HashSet<IMyGyro>();void FreeGyros(){if(!_ag)return;_ag=false;for(int i=0;i<_f.Count;i++)if(Ours(_f[i])
||_bm.Contains(_f[i])&&!_f[i].Closed)Free(_f[i]);_bm.Clear();}void Free(IMyGyro g){g.Pitch=g.Yaw=g.Roll=0;g.GyroOverride=false;}void GyroCheck()
{if(!GyroControl)return;bool need=_ap>0||Held().Length==0;for(int i=0;i<_f.Count;i++){var g=_f[i];if(!Ours(g)||g.CustomName.Contains(IgnoreTag))continue;
if(need&&!g.Enabled)g.Enabled=true;if(!_ag&&g.GyroOverride)Free(g);}}double _q=-1,_aF,_aG,_R,_W,_z,_bM;double _j=-1,_l=-1,_X
,_A,_aH,_bG=-1e9;double _aI,_B;double _bo,_bN;double _ao,_aJ,_bp,_aT,_aU,_aq=-1;bool _Y,_bq;double _b4,_b5;
int _br,_aV,_aW;long _b6;readonly Queue<double>_ar=new Queue<double>(),_bs=new Queue<double>();readonly double[]_Z=new double[6],_bt=new double[6];
static double H2Flow(IMyThrust t){string s=t.BlockDefinition.SubtypeId;if(!s.Contains("Hydrogen"))return 0;bool big=s.Contains("LargeHydrogen");return(t.CubeGrid.GridSizeEnum
==MyCubeSize.Large?(big?7.5:1.25):(big?0.6:0.125))/0.001556;}void Measure(){double stored=0,bin=0,bout=0;long set=0;_aG=0;_br=_aV=_aW=0;for(int i=0;i<
_D.Count;i++){var b=_D[i];if(!Ours(b))continue;if(!b.IsWorking)_br=2;if(!b.IsFunctional)continue;set=set*31+b.EntityId;stored+=b.CurrentStoredPower;_aG
+=b.MaxStoredPower;bin+=b.CurrentInput;bout+=b.CurrentOutput;}_R=bin*0.8-bout;if(set!=_b6){_b6=set;_ar.Clear();_bs.Clear();}_ar.Enqueue(_a);_bs.Enqueue(stored);
while(_ar.Count>31){_ar.Dequeue();_bs.Dequeue();}if(_ar.Count>=6&&_a-_ar.Peek()>4)_R=(stored-_bs.Peek())*3600/(_a-_ar.Peek());_aF=stored;_q=_aG
>0?stored/_aG:-1;_z=bout-bin;for(int i=0;i<_aM.Count;i++)if(Ours(_aM[i]))_z+=_aM[i].CurrentOutput;_z=Math.Max(0,_z);_W=0;for(int i
=0;i<_o.Count;i++)if(Ours(_o[i]))_W+=_o[i].MaxOutput;var pn=Panel();_bM=pn!=null?Light(pn.WorldMatrix.Forward):0;double co=0,fo=0,ch=0,fh
=0;_X=_bo=_bN=0;for(int i=0;i<_E.Count;i++){var t=_E[i];if(t.Closed)continue;bool hy=t.BlockDefinition.SubtypeId.Contains("Hydrogen");int st=!t.IsWorking
?2:t.Stockpile?1:0;if(hy)_aV=Math.Max(_aV,st);else _aW=Math.Max(_aW,st);if(!t.IsFunctional)continue;if(hy){ch+=t.Capacity;fh+=t.Capacity*t.FilledRatio;if
(!t.Stockpile&&t.IsWorking)_X+=t.Capacity*t.FilledRatio;}else{co+=t.Capacity;fo+=t.Capacity*t.FilledRatio;if(t.IsWorking){_bo+=t.Capacity;_bN+=t.Capacity
*(1-t.FilledRatio);}}}_j=co>0?fo/co:-1;_l=ch>0?fh/ch:-1;_b5=fo;_b4=fh;if(_a-_bG>=10){_bG=_a;UnloadTick();CountItems(true);CargoTick();StockTick();
}else if(_bO)CountItems(false);_bO=false;StopTick();}void CountItems(bool moveBottles){_A=_aH=_aI=_B=_aX=_aY=0;_aK.Clear();_aZ.Clear();
for(int i=0;i<_T.Count;i++){var b=_T[i];if(!Ours(b))continue;bool asm=b is IMyAssembler,feeds=!asm||_k.Contains((IMyAssembler)b);for(int k=0;k<b.InventoryCount;
k++){_c.Clear();b.GetInventory(k).GetItems(_c);for(int j=0;j<_c.Count;j++){string s=_c[j].Type.SubtypeId;if(s=="Ice")_A+=(double)_c[j].Amount;
else if(s=="Algae")_aH+=(double)_c[j].Amount;else if(s=="HydrogenBottle"||s=="OxygenBottle"){double n=(double)_c[j].Amount;if(b is IMyGasTank){_aX
+=n;continue;}_aY+=n;if(moveBottles&&BottleControl&&b is IMyCargoContainer&&!b.CustomName.Contains(IgnoreTag)){_bP.Add(b.GetInventory(k));_a0.Add(_c[j]);
}}else if(_c[j].Type.TypeId.EndsWith("_Component"))Add(_aK,s,(double)_c[j].Amount);else if(_c[j].Type.TypeId.EndsWith("_Ingot")){if(feeds)Add(_aZ,
s,(double)_c[j].Amount);}else if(_c[j].Type.TypeId.EndsWith("ConsumableItem")){double fd=Food(s);if(fd>0){_aI+=(double)_c[j].Amount;_B+=fd*(double)_c[j].Amount;
}}}}}for(int i=0;i<_a0.Count;i++)if(ToTank(_bP[i],_a0[i])){double n=(double)_a0[i].Amount;_aY-=n;_aX+=n;}_a0.Clear();_bP.Clear();}double _aX,
_aY;readonly List<IMyInventory>_bP=new List<IMyInventory>();readonly List<MyInventoryItem>_a0=new List<MyInventoryItem>();void AutoRefill(){for(int i=0;
BottleControl&&i<_E.Count;i++)if(!_E[i].Closed&&!_E[i].CustomName.Contains(IgnoreTag))_E[i].AutoRefillBottles=true;}bool ToTank(IMyInventory from,
MyInventoryItem it){bool h=it.Type.SubtypeId=="HydrogenBottle";IMyInventory to=null;double most=0;for(int i=0;i<_E.Count;i++){var t=_E[i];if(t.Closed||!t.IsWorking
||!t.AutoRefillBottles||t.FilledRatio<=most||t.CustomName.Contains(IgnoreTag)||t.BlockDefinition.SubtypeId.Contains("Hydrogen")!=h)continue;var v=t.GetInventory(0);
if(v==null||!v.CanItemsBeAdded(it.Amount,it.Type)||!from.CanTransferItemTo(v,it.Type))continue;to=v;most=t.FilledRatio;}return to!=null&&from.TransferItemTo(to,it);
}class Recipe{public string Name;public MyDefinitionId Bp;public double Set;public string[]Ing;public double[]Kg;public bool Tried;}const string Recipes="SteelPlate SteelPlate 3 Iron 21|InteriorPlate InteriorPlate 5 Iron 3|Construction ConstructionComponent 2 Iron 8|SmallTube SmallTube 2 Iron 5|LargeTube LargeTube 38 Iron 30"
+"|MetalGrid MetalGrid 15 Iron 12 Nickel 5 Cobalt 3|Motor MotorComponent 8 Iron 20 Nickel 5|Computer ComputerComponent 1 Iron 0.5 Silicon 0.2|Display Display 6 Iron 1 Silicon 5|BulletproofGlass BulletproofGlass 8 Silicon 15"
+"|Girder GirderComponent 2 Iron 6|PowerCell PowerCell 40 Iron 10 Silicon 1 Nickel 2|SolarCell SolarCell 12 Nickel 3 Silicon 6|Detector DetectorComponent 6 Iron 5 Nickel 15|RadioCommunication RadioCommunicationComponent 70 Iron 8 Silicon 1"
+"|Thrust ThrustComponent 10 Iron 30 Cobalt 10 Gold 1 Platinum 0.4|Medical MedicalComponent 160 Iron 60 Nickel 70 Silver 20|Superconductor Superconductor 8 Iron 10 Gold 2|Reactor ReactorComponent 8 Stone 20 Iron 15 Silver 5"
+"|GravityGenerator GravityGeneratorComponent 200 Iron 600 Cobalt 220 Silver 5 Gold 10|Explosives ExplosivesComponent 1 Silicon 0.5 Magnesium 2";readonly List<Recipe>
_t=new List<Recipe>();double _bQ;double _bu,_bR;readonly Dictionary<string,double>_aK=new Dictionary<string,double>(),_aZ=new Dictionary<string,
double>();readonly List<MyProductionItem>_m=new List<MyProductionItem>();readonly Dictionary<long,string>_a1=new Dictionary<long,string>();readonly Dictionary<long,
double>_b7=new Dictionary<long,double>();string _C="",_M="";static void Add(Dictionary<string,double>d,string k,double v){double o;d.TryGetValue(k,out
o);d[k]=o+v;}static double Get(Dictionary<string,double>d,string k){double o;d.TryGetValue(k,out o);return o;}static double Num(string s){double v;double.TryParse(s,
System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out v);return v;}void ReadRecipes(){var want=new Dictionary<string,double>();
foreach(var e in StockList.Split(',')){var q=e.Split('=');if(q.Length==2)want[q[0].Trim()]=Num(q[1]);}foreach(var line in Recipes.Split('|')){var q=line.Split(' ');
MyDefinitionId id;if(!MyDefinitionId.TryParse("MyObjectBuilder_BlueprintDefinition/"+q[1],out id))continue;int n=(q.Length-3)/2;var c=new Recipe{Name=q[0],Bp=id,
Set=Math.Max(0,Get(want,q[0])),Ing=new string[n],Kg=new double[n]};for(int i=0;i<n;i++){c.Ing[i]=q[3+i*2];c.Kg[i]=Num(q[4+i*2]);}_t.Add(c);_bQ+=c.Set*Num(q[2])
/1000;}}void StockTick(){_C=_M="";if(!StockControl||_k.Count==0)return;if(_t.Count==0)ReadRecipes();if(_bQ<=0)return;double sets=Math.Min(StockSets,
_bu*StockShare/_bQ);string why=_bR>=_bu*0.9?"ladownie pelne":_q>=0&&_q<BatAlarm?"slaba bateria":"";for(int i=0;i<_t.Count;i++)
_t[i].Tried=false;for(int i=0;i<_k.Count;i++){if(!Ours(_k[i]))continue;_m.Clear();_k[i].GetQueue(_m);for(int q=0;q<_m.Count&&_k[i].Mode
==MyAssemblerMode.Assembly;q++){var c=Find(_m[q].BlueprintId);if(c==null)continue;Add(_aK,c.Name,(double)_m[q].Amount);for(int k=0;k<c.Ing.Length;k++)Add(_aZ,
c.Ing[k],-c.Kg[k]*(double)_m[q].Amount);}}bool idle=false,works=false;for(int i=0;i<_k.Count;i++){var a=_k[i];bool on=Ours(a)&&a.IsWorking&&!a.CustomName.Contains(IgnoreTag)
&&a.Mode==MyAssemblerMode.Assembly;if(!on||a.Repeating||a.CooperativeMode){_a1.Remove(a.EntityId);continue;}works=true;_m.Clear();a.GetQueue(_m);if(_m.Count
==0){_a1.Remove(a.EntityId);if(why.Length>0){idle=true;continue;}Plan(a,sets);a.GetQueue(_m);}if(_m.Count>0)Stuck(a);if(_m.Count==0)idle=true;else
if(_C.Length==0){var c=Find(_m[0].BlueprintId);_C=(c!=null?c.Name:_m[0].BlueprintId.SubtypeName)+" x"+((double)_m[0].Amount).ToString("0");
}}double low=1;string first="";for(int i=0;i<_t.Count;i++){double f=Fill(_t[i],sets);if(f<low){low=f;first=_t[i].Name;}}if(_C.Length==0)
_C=!works?"assembler nie pracuje":why.Length>0?"stoi, "+why:idle&&_M.Length>0?"stoi, brak surowca":low>=Enough?"zapas pelny":"stoi, assembler nie umie zrobic reszty";
if(first.Length>0)_C+=", najmniej: "+first+" "+Pct(low);}const double Enough=0.95;Recipe Find(MyDefinitionId id){for(int i=0;i<_t.Count;i++)if(_t[i].Bp
==id)return _t[i];return null;}double Fill(Recipe c,double sets){double t=Math.Floor(c.Set*sets);return t<1?1:Get(_aK,c.Name)/t;}void Plan(IMyAssembler a,
double sets){for(int k=0;k<3;){Recipe c=null;double low=Enough;for(int i=0;i<_t.Count;i++){var q=_t[i];if(q.Tried)continue;double f=Fill(q,sets);if(f
<low&&a.CanUseBlueprint(q.Bp)){low=f;c=q;}}if(c==null)return;c.Tried=true;double t=Math.Floor(c.Set*sets),n=Math.Min(Math.Ceiling(t/4),Math.Ceiling(t-Get(_aK,c.Name)));
string lack="";for(int i=0;i<c.Ing.Length;i++){double can=Math.Floor(Get(_aZ,c.Ing[i])/2/c.Kg[i]);if(can<1)lack=c.Ing[i];n=Math.Min(n,can);}if(n<1){if(!_M.Contains(lack))
_M+=(_M.Length>0?", ":"")+lack+" ("+c.Name+")";continue;}a.AddQueueItem(c.Bp,n);Add(_aK,c.Name,n);for(int i=0;i<c.Ing.Length;i++)Add(_aZ,c.Ing[i],-c.Kg[i]
*n);k++;}}void Stuck(IMyAssembler a){var q=_m[0];string now=q.ItemId+" "+q.Amount+" "+a.CurrentProgress,was;if(!_a1.TryGetValue(a.EntityId,out was)||was!=
now){_a1[a.EntityId]=now;_b7[a.EntityId]=_a;return;}if(_a-_b7[a.EntityId]<120)return;var c=Find(q.BlueprintId);_C="assembler stoi na "+(c!=null
?c.Name:q.BlueprintId.SubtypeName)+", sprawdz sztabki i kolejke";}void CargoTick(){_bu=_bR=0;for(int i=0;i<_T.Count;i++){var b=_T[i]as IMyCargoContainer;
if(b==null||!Ours(b))continue;_bu+=(double)b.GetInventory(0).MaxVolume;_bR+=(double)b.GetInventory(0).CurrentVolume;}}readonly HashSet<long>_bv=
new HashSet<long>();readonly HashSet<IMyInventory>_bS=new HashSet<IMyInventory>();int _ci;string _as="";void UnloadTick(){_as="";if(!UnloadControl)return;
bool minute=_ci++ %6==0;for(int i=0;i<_az.Count;i++)if(Ours(_az[i]))Unload(_az[i],_az[i].OutputInventory,minute);for(int i=0;i<_ae.Count;i++){var a
=_ae[i]as IMyAssembler;if(a!=null&&Ours(a)&&a.Mode==MyAssemblerMode.Assembly)Unload(a,a.OutputInventory,minute,true);}for(int i=0;i<_k.Count;i++)if(Ours(_k[i])
&&_k[i].Mode==MyAssemblerMode.Assembly)Unload(_k[i],_k[i].OutputInventory,minute);}void Unload(IMyTerminalBlock from,IMyInventory o,bool minute,bool ingots
=false){if(o==null||from.CustomName.Contains(IgnoreTag))return;_c.Clear();o.GetItems(_c);if(ingots)for(int j=_c.Count-1;j>=0;j--)if(!_c[j].Type.TypeId.EndsWith("_Ingot"))
_c.RemoveAt(j);if(_c.Count==0){_bv.Remove(from.EntityId);return;}if(minute||(double)o.CurrentVolume>=(double)o.MaxVolume*0.5){bool left=false;for(int
j=_c.Count-1;j>=0;j--)if(!Move(o,_c[j]))left=true;if(left)_bv.Add(from.EntityId);else _bv.Remove(from.EntityId);}if(_bv.Contains(from.EntityId))
_as+=(_as.Length>0?", ":"")+from.CustomName;}bool Move(IMyInventory o,MyInventoryItem it){string kind=it.Type.TypeId.EndsWith("_Ingot")?"Ingot":"Component";_bS.Clear();
while(true){VRage.MyFixedPoint bit=(VRage.MyFixedPoint)Math.Min(kind=="Ingot"?0.01:1,(double)it.Amount);IMyInventory to=null;double most=0;for(int i=0;i<_T.Count;
i++){var b=_T[i]as IMyCargoContainer;if(b==null||!Ours(b)||b.CustomName.Contains(IgnoreTag))continue;var v=b.GetInventory(0);double free=(double)(v.MaxVolume-v.CurrentVolume)
+(b.CustomName.Contains(kind)?1e6:0);if(free<=most||_bS.Contains(v)||!v.CanItemsBeAdded(bit,it.Type)||!o.CanTransferItemTo(v,it.Type))continue;to=v;most=free;
}if(to==null)return false;_bS.Add(to);o.TransferItemTo(to,it);var rest=o.GetItemByID(it.ItemId);if(rest==null)return true;it=rest.Value;}}static double Food(string
s){switch(s){case"Fruit":case"Mushrooms":return 0.06;case"Vegetables":return 0.051;case"MammalMeatCooked":return 0.18;case"InsectMeatCooked":return 0.141;case"MealPack_ExpiredSlop":
return 0;case"MealPack_KelpCrisp":return 0.0801;case"MealPack_Hardtack":return 0.15;case"MealPack_FruitBar":return 0.18;case"MealPack_GardenSlaw":return 0.219;case
"MealPack_RedPellets":return 0.231;case"MealPack_Chili":case"MealPack_FoodPaste":return 0.3;case"MealPack_Flatbread":return 0.339;case"MealPack_Ramen":return 0.36;
case"MealPack_FruitPastry":return 0.399;case"MealPack_VeggieBurger":return 0.459;case"MealPack_GreenPellets":case"MealPack_Curry":return 0.48;case"MealPack_Dumplings":
return 0.51;case"MealPack_SynthLoaf":return 0.54;case"MealPack_Spaghetti":return 0.711;case"MealPack_Lasagna":return 0.75;case"MealPack_Burrito":return 0.891;case
"MealPack_FrontierStew":return 0.939;case"MealPack_SearedSabiroid":case"MealPack_SteakDinner":return 0.999;}return s.StartsWith("MealPack_")?1.005:0;}void StopTick()
{_bp=_aT=_aU=0;_Y=false;_aJ=0;_aq=-1;_bq=true;if(_b==null||_b.Closed)return;_ao=_b.CalculateShipMass().PhysicalMass;_bq=_b.DampenersOverride;
MatrixD inv=MatrixD.Transpose(_b.WorldMatrix);Vector3D vw=_b.GetShipVelocities().LinearVelocity;Vector3D v=Vector3D.TransformNormal(vw,inv),g=Vector3D.TransformNormal(_b.GetNaturalGravity(),
inv);_aJ=vw.Length();for(int i=0;i<6;i++)_Z[i]=_bt[i]=0;for(int i=0;i<_bd.Count;i++){var t=_bd[i];if(t.Closed||!t.IsWorking)continue;double fl=H2Flow(t);
Vector3D d=Vector3D.TransformNormal(t.WorldMatrix.Backward,inv);for(int k=0;k<3;k++){double c=d.GetDim(k);if(Math.Abs(c)<0.9)continue;int q=k*2+(c>0?0:1);_Z[q]
+=t.MaxEffectiveThrust;_bt[q]+=fl;}}if(_ao<=0)return;double m2=0;for(int k=0;k<3;k++){double s=v.GetDim(k),a=Math.Abs(s);if(a<0.3)continue;int q=k*2+(s>0?1:0);
double dec=_Z[q]/_ao-g.GetDim(k)*Math.Sign(s);if(_Z[q]<=0||dec<0.05){_Y=true;continue;}double sec=a/dec,m=a*sec/2;m2+=m*m;_aT=Math.Max(_aT,
sec);_aU+=sec*_bt[q];}_bp=Math.Sqrt(m2);double need=0;for(int q=4;q<6;q++)if(_Z[q]>0)need+=100*_ao/_Z[q]*_bt[q];if(_l>=0&&_Z[4]>0&&_Z[5]
>0&&need>0)_aq=_X/need;}bool _n,_b8,_bw;string _u="";bool _r,_bT;bool _bU;double _bV;double _bx,_aa,_at,_a2;string _au
="";string Uran(){return _aa>0&&_aa<0.1?"<0.1 kg":_aa.ToString("0.0")+" kg";}void ReactorTick(){bool any=false,lit=false;_bx=_aa=0;_bU=false;double st=0,
mx=0;for(int i=0;i<_D.Count;i++)if(Ours(_D[i])&&_D[i].IsWorking&&_D[i].ChargeMode!=ChargeMode.Recharge){st+=_D[i].CurrentStoredPower;mx+=_D[i].MaxStoredPower;
}_bV=mx>0?st/mx:0;for(int i=0;i<_N.Count;i++){var r=_N[i];if(!Ours(r)||!r.IsFunctional||r.CustomName.Contains(IgnoreTag))continue;any=true;if(r.Enabled)
lit=true;_bx+=r.CurrentOutput;_c.Clear();r.GetInventory(0).GetItems(_c);for(int j=0;j<_c.Count;j++)if(_c[j].Type.SubtypeId=="Uranium"){_aa+=(double)_c[j].Amount;
if(ReactorControl||r.Enabled)_bU=true;}}if(!any){_bT=false;_au="";return;}if(!ReactorControl){_r=lit;_au="sterowanie reczne";return;}if(!_bT)
{_bT=true;_r=lit;_at=_a2=_a;}double lvl=_bV;bool few=_z>_W;if(few)_a2=_a;if(_r?lvl<ReactorOff:!few||lvl>=ReactorOn)_at=_a;
bool thin=st*3600<=_z*15;if(thin){if(!_r)_at=_a2=_a;_r=true;}else if(_r){if(_a-_at>=5||_a-_a2>=60){_r=false;_at=_a;}}else if
(_a-_at>=5){_r=true;_at=_a2=_a;}_au=_aa<=0?"brak uranu":lvl<=0?"brak baterii":thin?"bateria prawie pusta":_r?"pracuje":!few?"panele starcza"
:"czeka, bateria <"+Pct(ReactorOn);for(int i=0;i<_N.Count;i++)if(Ours(_N[i])&&!_N[i].CustomName.Contains(IgnoreTag)&&_N[i].Enabled!=_r)_N[i].Enabled
=_r;}void GenTick(){bool any=false,lit=false;for(int i=0;i<_F.Count;i++)if(!_F[i].Closed&&_F[i].IsFunctional){any=true;if(_F[i].Enabled)lit=true;}
if(!any){_n=false;_u="brak";return;}if(!GenControl){_n=lit;_u=lit?"wl":"wyl";return;}if(_j<0&&_l<0){_n=lit;_u="brak zbiornikow";return;
}if(!_b8){_b8=true;_n=lit;}bool low=_j>=0&&_j<GenOnPct||_l>=0&&_l<GenOnPct;bool full=(_j<0||_j>=GenOffPct)&&(_l<0||_l>=GenOffPct);_bw
=_q>=0&&_q<GenMinBat+(_bw?0.05:0)&&!(_j>=0&&_j<O2Alarm);if(_A<=0){_n=false;_u="brak lodu";}else if(_bw){_n=false;_u="slaba bateria";
}else if(full){_n=false;_u="pelne";}else if(low)_n=true;if(_n)_u="pracuje";else if(_A>0&&!_bw&&!full)_u="czeka <"+(GenOnPct*100).ToString("0")
+"%";for(int i=0;i<_F.Count;i++)if(!_F[i].Closed&&_F[i].Enabled!=_n)_F[i].Enabled=_n;}bool _p;double _b9;string _U="";int _a3,_ap;
readonly List<long>_K=new List<long>();readonly HashSet<long>_bW=new HashSet<long>();readonly List<MyDetectedEntityInfo>_by=new List<MyDetectedEntityInfo>();
void SensorSetup(){_bX.Clear();for(int i=0;(AwayControl||NearControl)&&i<_ad.Count;i++){var s=_ad[i];var m=s.WorldMatrix;s.DetectPlayers=s.DetectOwner=s.DetectFriendly
=true;if(NearControl){s.DetectSmallShips=true;s.DetectSubgrids=false;}_bX[s.EntityId]=new BoundingBoxD(-new Vector3D(Reach(s,m.Left),Reach(s,m.Down),Reach(s,
m.Forward)),new Vector3D(Reach(s,m.Right),Reach(s,m.Up),Reach(s,m.Backward)));double w=NearControl?Math.Max(NearMargin,SensorMargin):SensorMargin;s.LeftExtend=Reach(s,
m.Left,w);s.RightExtend=Reach(s,m.Right,w);s.TopExtend=Reach(s,m.Up,w);s.BottomExtend=Reach(s,m.Down,w);s.FrontExtend=Reach(s,m.Forward,w);s.BackExtend=Reach(s,m.Backward,
w);}}float Reach(IMySensorBlock s,Vector3D d,double margin=SensorMargin){double far=0;foreach(var g in _aO){var m=g.WorldMatrix;double half=(Math.Abs(Vector3D.Dot(m.Right,
d))+Math.Abs(Vector3D.Dot(m.Up,d))+Math.Abs(Vector3D.Dot(m.Forward,d)))*g.GridSize/2;for(int k=0;k<8;k++){var c=new Vector3I((k&1)==0?g.Min.X:g.Max.X,(k&2)==0?g.Min.Y
:g.Max.Y,(k&4)==0?g.Min.Z:g.Max.Z);far=Math.Max(far,Vector3D.Dot(g.GridIntegerToWorld(c)-s.GetPosition(),d)+half);}}return(float)MathHelper.Clamp(far+margin,1,s.MaxRange);
}bool _a4;readonly Dictionary<long,BoundingBoxD>_bX=new Dictionary<long,BoundingBoxD>();bool _bL;bool Aboard(IMySensorBlock s,Vector3D p){BoundingBoxD b;return
!_bX.TryGetValue(s.EntityId,out b)||b.Contains(Vector3D.TransformNormal(p-s.GetPosition(),MatrixD.Transpose(s.WorldMatrix)))!=ContainmentType.Disjoint;}class
Guest{public Vector3D Sky,Hull,Com;public double T;public int Run;}readonly Dictionary<long,Guest>_bz=new Dictionary<long,Guest>();readonly List<long>_bA=new
List<long>();void Guests(MyDetectedEntityInfo e){if(_b==null||_b.Closed)return;MatrixD m=_b.WorldMatrix,inv=MatrixD.Transpose(m);Vector3D at=_b.GetPosition(),
sky=e.Position-_b.CenterOfMass,hull=Vector3D.TransformNormal(e.Position-at,inv),com=Vector3D.TransformNormal(_b.CenterOfMass-at,inv);Guest g;bool known=_bz.TryGetValue(e.EntityId,
out g);if(!known)_bz[e.EntityId]=g=new Guest();else g.Sky-=Vector3D.TransformNormal(com-g.Com,m);g.Com=com;if(!known||Vector3D.Distance(sky,g.Sky)>1&&Vector3D.Distance(hull,
g.Hull)>1){g.Sky=sky;g.Hull=hull;g.T=_a;}g.Run=_aB;}bool Flying(){bool fly=false;_bA.Clear();foreach(var g in _bz)if(g.Value.Run!=_aB)_bA.Add(g.Key);
else if(_a-g.Value.T<NearSec)fly=true;for(int i=0;i<_bA.Count;i++)_bz.Remove(_bA[i]);return fly;}void AwayTick(){_ap=0;_bW.Clear();bool dark=false;
_a4=false;for(int i=0;i<_ac.Count;i++)if(Ours(_ac[i])&&_ac[i].IsUnderControl)_ap++;for(int i=0;i<_ad.Count;i++){var s=_ad[i];if(!Ours(s)||!s.IsFunctional
||!s.Enabled||s.CustomName.Contains(IgnoreTag))continue;if(!s.IsWorking){if(s.DetectPlayers)dark=true;continue;}if(s.DetectPlayers)_a4=true;_by.Clear();s.DetectedEntities(_by);
for(int j=0;j<_by.Count;j++){var e=_by[j];if(e.Type==MyDetectedEntityType.CharacterHuman&&e.Relationship!=MyRelationsBetweenPlayerAndBlock.Enemies&&Aboard(s,
e.Position))_bW.Add(e.EntityId);else if(e.Type==MyDetectedEntityType.SmallGrid)Guests(e);}}_bL=Flying()&&NearControl||DroneStays();_a3=_bW.Count;if(!AwayControl
||_a3+_ap>0||!_a4&&!(_p&&(dark||Fleeing()))){_b9=_a;if(_p)Wake();}else if(_a4&&!_p&&_a-_b9>=AwayDelay)Sleep();}void Sleep(){_p=true;
_K.Clear();for(int i=0;i<_H.Count;i++){var b=_H[i];if(!Ours(b)||!b.Enabled||b.CustomName.Contains(IgnoreTag)||Machine(b))continue;b.Enabled=false;_K.Add(b.EntityId);
}_U="";if(_i&&_s)return;_U=_i?"1":"0";FreeGyros();_i=_s=true;_bg=-1e9;NewSearch();}bool _ai;bool Machine(IMyFunctionalBlock b){return b is IMyRefinery
||b is IMyAssembler&&_k.Contains((IMyAssembler)b);}void EcoTick(){if(!_p){_ai=false;return;}_ai=!_bU&&_bV<(_ai?EcoOn:EcoOff);for(int i=0;i<_H.Count;
i++){var b=_H[i];if(!Ours(b)||!Machine(b))continue;if(!_ai){if(_K.Remove(b.EntityId))b.Enabled=true;}else if(b.Enabled&&!b.CustomName.Contains(IgnoreTag))
{b.Enabled=false;_a1.Remove(b.EntityId);if(!_K.Contains(b.EntityId))_K.Add(b.EntityId);}}}void Wake(){_p=false;for(int i=0;i<_H.Count;i++)if(!_H[i].Closed
&&_K.Contains(_H[i].EntityId))_H[i].Enabled=true;_K.Clear();if(_U=="0"){_i=false;_ag=true;FreeGyros();_x="";}else if(_U=="1"){FreeGyros();
_s=false;NewSearch();}_U="";}readonly List<long>_ah=new List<long>();void FleeTick(){bool want=AwayFlee&&_p&&Held().Length==0;for(int i=0;i<_I.Count;
i++){var m=_I[i];if(!Ours(m))continue;if(m.CustomName.Contains(IgnoreTag)){_ah.Remove(m.EntityId);continue;}if(!want){if(_ah.Contains(m.EntityId))m.Enabled
=false;}else if(!m.Enabled){m.Enabled=true;if(!_ah.Contains(m.EntityId))_ah.Add(m.EntityId);}}if(!want)_ah.Clear();}readonly List<IMyMechanicalConnectionBlock>
_ak=new List<IMyMechanicalConnectionBlock>();readonly HashSet<IMyCubeGrid>_a5=new HashSet<IMyCubeGrid>();long _ca;readonly HashSet<IMyCubeGrid>_ab
=new HashSet<IMyCubeGrid>();readonly List<IMyShipConnector>_cb=new List<IMyShipConnector>();readonly List<IMyMechanicalConnectionBlock>_a6=new List<IMyMechanicalConnectionBlock>();
readonly List<IMyShipConnector>_bB=new List<IMyShipConnector>();bool DroneStays(){for(int i=0;i<_d.Count;i++)if(DockAsks(_d[i])||DockWay(_d[i]))return
true;return false;}MyTuple<MatrixD,Vector3D,Vector3D,Vector3D,double,MyTuple<bool,bool,long,long,long,Vector3D>>NoPort(){return new MyTuple<MatrixD,Vector3D,Vector3D,
Vector3D,double,MyTuple<bool,bool,long,long,long,Vector3D>>(MatrixD.Identity,Vector3D.Zero,Vector3D.Zero,Vector3D.Zero,0,new MyTuple<bool,bool,long,long,long,Vector3D>(false,
false,0,0,Me.EntityId,new Vector3D(1e9,-1e9,0)));}string BaseNo(IMyShipConnector port){bool pit=_b!=null&&!_b.Closed&&_b.IsFunctional;return!pit?"brak sprawnego kokpitu"
:port.CubeGrid!=_b.CubeGrid?"connector i kokpit musza byc na tym samym gridzie":PilotInput()?"sterujesz statkiem":Fleeing()?"leci blok AI":!_bL?"czekam na prosbe statku"
:"";}MyTuple<MatrixD,Vector3D,Vector3D,Vector3D,double,MyTuple<bool,bool,long,long,long,Vector3D>>PortMsg(IMyShipConnector port,BoundingSphereD hull,bool held,bool
works,bool shut,double b0,double b1){MatrixD m=DroneFace(port);Vector3D w=Vector3D.Zero,v=port.CubeGrid.LinearVelocity;if(_b!=null&&!_b.Closed&&_b.IsFunctional
&&port.CubeGrid==_b.CubeGrid){var sv=_b.GetShipVelocities();w=sv.AngularVelocity;v=sv.LinearVelocity+w.Cross(m.Translation-_b.CenterOfMass);}var oc=port.Status
==MyShipConnectorStatus.Connected?port.OtherConnector:null;return new MyTuple<MatrixD,Vector3D,Vector3D,Vector3D,double,MyTuple<bool,bool,long,long,long,Vector3D>>(m,
v,w,hull.Center,hull.Radius,new MyTuple<bool,bool,long,long,long,Vector3D>(held,works,port.EntityId,oc!=null?oc.EntityId:0,Me.EntityId,shut?new Vector3D(b0,b1,0)
:new Vector3D(1e9,-1e9,0)));}IMyShipConnector DroneHost(long con){for(int i=0;i<_e.Count;i++){var c=_e[i];if(c.Closed||c.Status!=MyShipConnectorStatus.Connected)
continue;var o=c.OtherConnector;if(o!=null&&o.EntityId==con&&Ours(c))return c;}return null;}bool DroneFits(IMyShipConnector c){return DroneBad(c)=="";}string DroneBad(IMyShipConnector
c){if(c.Closed||!Ours(c)||c.CustomName.Contains(IgnoreTag))return null;if(c.CubeGrid.GridSizeEnum!=MyCubeSize.Large||c.BlockDefinition.SubtypeId.EndsWith("Small"))
return null;if(c.CubeGrid!=(_b!=null&&!_b.Closed?_b.CubeGrid:Me.CubeGrid))return" jest na innym gridzie niz kokpit";return!c.IsFunctional?" uszkodzony":!c.IsWorking
?" wylaczony albo bez pradu":c.ThrowOut?" wyrzuca przedmioty":"";}MatrixD DroneFace(IMyShipConnector c){MatrixD m=c.WorldMatrix;Vector3I f=Base6Directions.GetIntVector(c.Orientation.Forward),
size=c.Max-c.Min+Vector3I.One;m.Translation+=m.Forward*(Math.Abs(f.X*size.X+f.Y*size.Y+f.Z*size.Z)*c.CubeGrid.GridSize*0.5);return m;}BoundingSphereD DroneHull(IMyCubeGrid
g,IMyCubeGrid self){DroneParts();var hull=g.WorldVolume;foreach(var o in _a5)if(o.IsSameConstructAs(g)){var b=o.WorldVolume;hull.Radius=Math.Max(hull.Radius,
Vector3D.Distance(hull.Center,b.Center)+b.Radius);}foreach(var o in _ab){if(IsPart(o,self))continue;var b=o.WorldVolume;hull.Radius=Math.Max(hull.Radius,Vector3D.Distance(hull.Center,
b.Center)+b.Radius);}return hull;}bool IsPart(IMyCubeGrid o,IMyCubeGrid ship){return ship!=null&&(o==ship||o.IsSameConstructAs(ship));}void DroneParts(){_a5.Clear();
for(int i=0;i<_ak.Count;i++){if(_ak[i].Closed)continue;_a5.Add(_ak[i].CubeGrid);if(_ak[i].TopGrid!=null)_a5.Add(_ak[i].TopGrid);}}long DroneSig()
{long sig=_d.Count;for(int k=0;k<2;k++){var l=k==0?_e:_cb;for(int i=0;i<l.Count;i++){if(l[i].Closed||l[i].Status!=MyShipConnectorStatus.Connected)continue;
var o=l[i].OtherConnector;sig=sig*31+i+(o!=null?o.EntityId:1);}sig=sig*31+7;}for(int i=0;i<_a6.Count;i++)sig=sig*31+(_a6[i].Closed||_a6[i].TopGrid
==null?1:_a6[i].TopGrid.EntityId);return sig;}bool DroneGuests(){if(DroneSig()==_ca)return false;_ab.Clear();for(int i=0;i<_e.Count;i++){if(_e[i].Closed
||_e[i].Status!=MyShipConnectorStatus.Connected)continue;var o=_e[i].OtherConnector;if(o!=null&&!o.IsSameConstructAs(Me))_ab.Add(o.CubeGrid);}var con
=_cb;var mech=_a6;GridTerminalSystem.GetBlocksOfType(con,b=>!b.IsSameConstructAs(Me));GridTerminalSystem.GetBlocksOfType(mech,b=>!b.IsSameConstructAs(Me));
_bB.Clear();for(int i=0;i<con.Count;i++)for(int k=0;k<_d.Count;k++)if(con[i].EntityId==_d[k].Con&&DroneHost(_d[k].Con)==null)_bB.Add(con[i]);
for(int i=0;i<con.Count;i++){if(DroneGone(con[i]))continue;_ab.Add(con[i].CubeGrid);var o=con[i].Status==MyShipConnectorStatus.Connected?con[i].OtherConnector
:null;if(o!=null&&!o.IsSameConstructAs(Me))_ab.Add(o.CubeGrid);}for(int i=0;i<mech.Count;i++)if(!DroneGone(mech[i])){_ab.Add(mech[i].CubeGrid);if(mech[i].TopGrid
!=null)_ab.Add(mech[i].TopGrid);}_ca=DroneSig();for(int i=0;i<_d.Count;i++)_d[i].Check=-1e9;return true;}bool DroneGone(IMyTerminalBlock b){for(int
i=0;i<_bB.Count;i++)if(b.IsSameConstructAs(_bB[i]))return true;return false;}bool DroneClear(IMyShipConnector c,out double b0,out double b1,Dock s){b0=1e9;b1=-1e9;if(!DockCheckClearance)return true;var self
=DockGrid(s.Con);double half=s.Half,len=s.Len;MatrixD m=DroneFace(c);DroneGuests();var hull=DroneHull(c.CubeGrid,self);Vector3D x=m.Translation-hull.Center;double
b=x.Dot(m.Forward),q=b*b-x.LengthSquared()+Math.Pow(hull.Radius+15,2);double end=Math.Max(30,q>0?Math.Sqrt(q)-b:0)+len;b0=1e9;b1=-1e9;DroneLane(c.CubeGrid,m,end,
false,s.Been.Contains(c.EntityId),ref b0,ref b1,half<1.3,half,len+0.5);foreach(var g in _a5)if(g!=c.CubeGrid)DroneLane(g,m,end,g.GridSizeEnum==MyCubeSize.Small,
false,ref b0,ref b1,false,half);foreach(var g in _ab)if(!IsPart(g,self))DroneLane(g,m,end,true,false,ref b0,ref b1,false,half);return b1<0;}void DroneLane(IMyCubeGrid
g,MatrixD m,double end,bool box,bool been,ref double b0,ref double b1,bool own=false,double half=1.25,double len=5.5){MatrixD inv=MatrixD.Transpose(g.WorldMatrix.GetOrientation());
Vector3D a=Vector3D.TransformNormal(m.Translation-g.WorldMatrix.Translation,inv),d=Vector3D.TransformNormal(m.Forward,inv);Vector3D r=Vector3D.TransformNormal(m.Right,
inv),w=Vector3D.TransformNormal(m.Up,inv);double s=g.GridSize,t0=0.2,t1=end;Vector3D lo=((Vector3D)g.Min-0.5)*s-half-0.75,hi=((Vector3D)g.Max+0.5)*s+half+0.75;for
(int k=0;k<3;k++){double ak=a.GetDim(k),dk=d.GetDim(k),l=lo.GetDim(k),h=hi.GetDim(k);if(Math.Abs(dk)<1e-6){if(ak<l||ak>h)return;continue;}double u=(l-ak)/dk,v=(h
-ak)/dk;t0=Math.Max(t0,Math.Min(u,v));t1=Math.Min(t1,Math.Max(u,v));}if(t0>t1)return;if(box||d.AbsMax()<0.9999||r.AbsMax()<0.9999){b0=Math.Min(b0,t0);b1=Math.Max(b1,
t1);return;}int n=(int)Math.Ceiling((half+0.45)/1.7-1e-6);r*=(half+0.45)/n;w*=(half+0.45)/n;for(double t=t0;;t=Math.Min(t+1.2,t1)){for(int i=-n;i<=n;i++)for(int j
=-n;j<=n;j++)if(!(been&&t<len&&(i!=0||j!=0))&&!(own&&t<2.4&&i!=0&&j!=0)&&g.CubeExists(Vector3I.Round((a+d*t+r*i+w*j)/s))){b0=Math.Min(b0,t-1.2);b1=Math.Max(b1,t+
1.2);}if(t>=t1)return;}}class Dock{public long Con,Src;public string Name="statek";public bool Drone;public double Half,Len;public IMyShipConnector P;public double
Heard,Since,Ask=-1e9,Way=-1e9,Sent=-1e9,Check=-1e9,ScanT=-1e9;public int Scan=-1;public bool Shut;public IMyShipConnector Spare;public double B0,B1;public string
No="",Why="",WhyNew="";public HashSet<long>Been=new HashSet<long>();}IMyBroadcastListener _a7,_a8;readonly List<Dock>_d=new List<Dock>();long _av,_cc;
double _cd=-1e9,_ce,_cf=-1e9;bool _a9;bool DockAsks(Dock s){return s.P!=null&&_a-s.Ask<5;}bool DockWay(Dock s){return _a-s.Way<5;}void DockTick()
{if(DockPort&&_a7==null)_a7=IGC.RegisterBroadcastListener(DockChannel+".ask");if(DronePort&&_a8==null)_a8=IGC.RegisterBroadcastListener(DroneChannel+".dron");
while(_a7!=null&&_a7.HasPendingMessage){var q=_a7.AcceptMessage();if(!(q.Data is MyTuple<long,long,long,int,double,double>))continue;var d=(MyTuple<long,long,
long,int,double,double>)q.Data;DockHear(false,q.Source,d.Item1,d.Item2,d.Item3,d.Item4,d.Item5>1.25?Math.Min(d.Item5,20):1.25,d.Item6>2.5?Math.Min(d.Item6,100):2.5);
}while(_a8!=null&&_a8.HasPendingMessage){var q=_a8.AcceptMessage();if(!(q.Data is MyTuple<long,long,long,int>))continue;var d=(MyTuple<long,long,long,int>)q.Data;
DockHear(true,q.Source,d.Item1,d.Item2,d.Item3,d.Item4,1.25,5);}if(_d.Count>0)DroneGuests();_a9=false;for(int i=0;i<_d.Count;i++){var s=_d[i];if(_a
-s.Heard>60)continue;DockPick(s);if(_a-s.Sent<(DockAsks(s)||DockWay(s)?0.1:1))continue;s.Sent=_a;if(s.P==null||s.P.Closed){bool atcNoPortSent=IGC.SendUnicastMessage(s.Src,(s.Drone?DroneChannel:DockChannel)+".port",NoPort());AtcTransmit(s.Con,atcNoPortSent,null,false,false,"brak portu"+s.Why);continue;}bool docked=DroneHost(s.Con)!=null,works=s.P.IsWorking&&(docked||DroneFits(s.P)&&!DockTaken(s.P,s)),ok=false;
s.No=!DockAsks(s)?"":BaseNo(s.P);if(DockAsks(s)&&s.No.Length==0){if(!works)s.No="port nie nadaje sie";else if(!DockWay(s)&&(s.Shut&&!s.Drone||s.Check<0))s.No=s.Shut
?"wylot zasloniety":"sprawdzam wylot";else if(!DockTurn(s.Con,DockWay(s)))s.No="inny statek dokuje";else ok=true;}bool atcPortSent=IGC.SendUnicastMessage(s.Src,(s.Drone?DroneChannel:DockChannel)+".port",PortMsg(s.P,DroneHull(s.P.CubeGrid,DockGrid(s.Con)),ok,works,s.Shut,s.B0,s.B1));AtcTransmit(s.Con,atcPortSent,s.P,ok,works,s.No);}}void DockHear(bool drone,long src,long con,long home,long
known,int f,double half,double len){bool mine=home==Me.EntityId;var host=DroneHost(con);if(con==0||!mine&&home!=0&&host==null)return;Dock s=null;for(int i=0;i<_d.Count;
i++)if(_d[i].Con==con)s=_d[i];if(f==8){if(mine&&s!=null)s.Been.Add(known);return;}if(s==null){for(int i=_d.Count-1;i>=0;i--)if(_a-_d[i].Heard>
600)_d.RemoveAt(i);if(_d.Count>11)return;s=new Dock{Con=con,Drone=drone};if(drone)s.Name="drona";_d.Add(s);}if(half!=s.Half||len!=s.Len){s.Half=half;
s.Len=len;s.Check=-1e9;}s.Src=src;s.Heard=_a;if(s.P==null||mine&&(f&2)!=0)for(int i=0;i<_e.Count;i++)if(_e[i].EntityId==known&&Ours(_e[i])&&((f&2)!=0
||DroneFits(_e[i])&&!DockTaken(_e[i],s)&&!DockKept(_e[i],s)))DockGive(s,_e[i]);if((f&4)!=0)s.Been.Add(known);else if((f&1)!=0&&host==null&&s.Been.Remove(known))
s.Check=-1e9;s.Way=mine&&(f&2)!=0?_a:-1e9;if(mine&&(f&1)!=0&&s.P!=null&&s.P.EntityId==known){if(_a-s.Ask>5)s.Since=_a;s.Ask=_a;}else s.Ask=-1e9;AtcReceive(s.Con,f,mine);}void
DockPick(Dock s){var host=DroneHost(s.Con);if(host!=null){DockGive(s,host);s.Been.Add(host.EntityId);var g=DockGrid(s.Con);if(g!=null)s.Name=g.CustomName;}bool alive
=s.P!=null&&!s.P.Closed,fly=DockAsks(s)||DockWay(s);bool bad=!alive||host==null&&(!DroneFits(s.P)||DockTaken(s.P,s)||!s.Drone&&!fly&&DockKept(s.P,s));if(alive&&!_a9
&&_a-s.Check>(fly?3:s.Drone?1e8:15)){_a9=true;s.Shut=!DroneClear(s.P,out s.B0,out s.B1,s);s.Check=_a;}if(host!=null||alive&&_a-s.Way<20||!bad&&!(s.Shut
&&(fly||!s.Drone))){s.Scan=-1;s.Why="";return;}if(_a9)return;if(s.Scan<0){if(_a-s.ScanT<5)return;s.Scan=0;s.WhyNew="";s.Spare=null;}if(s.Scan>=_e.Count)
{s.Scan=-1;s.ScanT=_a;if(s.Spare!=null&&!DockTaken(s.Spare,s)){DockGive(s,s.Spare);return;}s.Why=s.WhyNew;if(bad&&!s.Drone)s.P=null;return;}var c=_e[s.Scan++];
string no=DroneBad(c);if(no==null)return;double b0=0,b1;if(no.Length==0&&DockTaken(c,s))no=" zajety";if(no.Length==0){_a9=true;if(!DroneClear(c,out b0,out b1,
s))no=" ma zasloniety wylot "+Math.Max(0,b0).ToString("0")+" m od portu";}if(no.Length==0&&DockKept(c,s)){if(s.Drone)s.Spare=c;no=" trzymany dla innego drona";}if
(no.Length>0){s.WhyNew+=", "+c.CustomName+no;return;}DockGive(s,c);s.Shut=false;s.Check=_a;s.Scan=-1;s.Why="";}void DockGive(Dock s,IMyShipConnector c){if(c==
s.P)return;s.P=c;s.Ask=s.Sent=s.Check=-1e9;s.Shut=false;}bool DockTaken(IMyShipConnector c,Dock s){if(c.Status==MyShipConnectorStatus.Connected){var o=c.OtherConnector;
return o==null||o.EntityId!=s.Con;}bool asks=DockAsks(s);for(int i=0;i<_d.Count;i++){var o=_d[i];if(o==s||o.P!=c)continue;if(DockWay(o)||DockAsks(o)&&(!asks
||s.P!=c||o.Since<s.Since||o.Since==s.Since&&i<_d.IndexOf(s)))return true;}return false;}bool DockKept(IMyShipConnector c,Dock s){for(int i=0;i<_d.Count;
i++){var o=_d[i];if(o!=s&&o.Drone&&o.P==c&&_a-o.Heard<60&&c.Status!=MyShipConnectorStatus.Connected)return true;}return false;}IMyCubeGrid DockGrid(long con)
{var h=con!=0?DroneHost(con):null;return h!=null?h.OtherConnector.CubeGrid:null;}bool DockTurn(long con,bool way){if(_a-_cd>5)_av=0;if(_av==con&&!way&&
_a-_ce>120){_av=0;_cc=con;_cf=_a;}if(_av==0&&!(con==_cc&&_a-_cf<5)){_av=con;_ce=_a;}if(_av==con)_cd=_a;return
_av==con||way;}string DockText(){string t="";bool drone=false;for(int i=0;i<_d.Count;i++){var s=_d[i];drone|=s.Drone;t+=(i>0?"\n":"")+"Port dla "+s.Name
+": ";if(_a-s.Heard>60)t+="milczy od "+((_a-s.Heard)/60).ToString("0")+" min";else if(s.P==null||s.P.Closed)t+="brak wolnego"+s.Why;else t+=s.P.CustomName+
(DroneHost(s.Con)!=null?", w porcie":s.Shut?", WYLOT ZASLONIETY"+s.Why:"")+(!DockAsks(s)?"":s.No.Length>0?", czeka: "+s.No:", ma zgode");}if(DronePort&&!drone)t+=
(t.Length>0?"\n":"")+"Port drona: nie slysze drona na "+DroneChannel+": sprawdz, czy ma nowy skrypt, dziala, ma antene i tego samego wlasciciela";return t;}void DroneRadio()
{var ants=new List<IMyRadioAntenna>();GridTerminalSystem.GetBlocksOfType(ants,a=>a.IsSameConstructAs(Me)&&!a.CustomName.Contains(IgnoreTag));for(int i=0;i<ants.Count;
i++){ants[i].Enabled=true;ants[i].EnableBroadcasting=true;if(ants[i].Radius<DroneRange)ants[i].Radius=DroneRange;}}bool Ours(IMyTerminalBlock b){return!b.Closed&&
b.IsSameConstructAs(Me);}bool Fleeing(){bool mover=false;for(int i=0;i<_I.Count;i++){var m=_I[i];if(!Ours(m)||!m.IsWorking)continue;mover=true;if(m.IsAutoPilotEnabled
&&m.CurrentWaypoint!=null)return true;}for(int i=0;mover&&i<_J.Count;i++)if(Ours(_J[i])&&_J[i].IsWorking&&_J[i].IsFleeing)return true;return false;}string
FleeState(){if(Fleeing())return"LECI";bool move=false,def=false,never=true;for(int i=0;i<_I.Count;i++){var m=_I[i];if(Ours(m)&&(m.IsWorking||!_p&&!m.Enabled
&&m.IsFunctional&&!m.CustomName.Contains(IgnoreTag)))move=true;}for(int i=0;i<_J.Count;i++)if(Ours(_J[i])&&_J[i].IsWorking){def=true;if(_J[i].FleeTrigger
!=FleeTrigger.Never)never=false;}if(!AwayControl)return"nie, AwayControl = false";if(!_p&&!_a4)return"nie, brak dzialajacego sensora";string h=Held();if(h.Length
>0)return"nie, "+h;if(!def)return"nie, blok Defensive nie dziala";if(never)return"nie, Flee trigger = Never";if(!move)return"nie, blok Move nie dziala";return _p
?"gotowa":"czeka, az nikogo nie bedzie";}bool _bY,_bC;readonly List<IMyDoor>_Q=new List<IMyDoor>();double _ba=-1;void CabinTick(){if(_b==null||_b.Closed)
return;bool sits=_b.IsUnderControl;if(sits&&!_bY){_ba=-1;_bC=true;_Q.Clear();for(int i=0;i<_G.Count;i++)if(!_G[i].Closed&&_G[i].Status
!=DoorStatus.Closed)_Q.Add(_G[i]);if(_Q.Count>0)Vents(false,false);}else if(!sits&&_bY){_ba=_a+CabinDelay;_bC=false;_Q.Clear();}_bY
=sits;for(int i=_Q.Count-1;i>=0;i--){var d=_Q[i];if(d.Closed||d.Status==DoorStatus.Closed)_Q.RemoveAt(i);else if(d.Status!=DoorStatus.Closing)d.CloseDoor();
}if(_bC&&DoorsShut()){_bC=false;Vents(false);}if(_ba>=0&&_a>=_ba){_ba=-1;Vents(true);}}void Vents(bool empty,bool on=true){for(int i=0;i<_aw.Count;
i++){var a=_aw[i];if(a.Closed)continue;if(on)a.Depressurize=empty;a.Enabled=on;}}bool DoorsShut(){for(int i=0;i<_G.Count;i++)if(!_G[i].Closed&&_G[i].Status
!=DoorStatus.Closed)return false;return true;}string Cabin(out Color c,out string few,out double o){c=CGray;o=-1;for(int i=0;i<_aw.Count;i++){var a=_aw[i];
if(a.Closed)continue;if(!DoorsShut()){c=CYellow;few="drzwi";return _Q.Count>0?"zamyka drzwi":"drzwi otwarte";}if(!a.IsWorking)continue;if(!a.CanPressurize){
c=CRed;few="dziura";return"nieszczelna";}o=a.GetOxygenLevel();few=Pct(o);if(!a.Depressurize){c=Level(o,0.3);return"tlen "+few;}if(o<0.01)return"bez tlenu";c=CYellow;
if(_bo<=0){few="brak zb.";return"brak zbiornika";}if(_bN<_bo*0.001){few="pelny zb.";return"zbiornik pelny";}return"odsysa "+few;}few="brak";return"brak went.";
}bool StopUnsure{get{return _X<=0&&_aU>0;}}bool StopShort{get{return _X>0&&_aJ>2&&_aU*StopReserve>_X;}}void Alarms(){_g.Clear();if(_Y
&&_aJ>2)_g.Add("NIE WYHAMUJE");if(StopUnsure&&_aJ>2)_g.Add("HAMOWANIE NIEPEWNE");if(StopShort)_g.Add("MALO H2 NA STOP");if(_j>=0&&_j<O2Alarm)
_g.Add("MALO O2");if(_q>=0&&_q<BatAlarm)_g.Add("SLABA BATERIA");if(_l>=0&&_l<H2Alarm)_g.Add("MALO H2");}void BuildText(){_h.Clear();_h.Append("StartShip\n").Append(_af);
for(int i=0;i<_g.Count;i++)_h.Append("! ").Append(_g[i]).Append('\n');_h.Append("Slonce: ").Append(_i?_x:"wyl (argument slonce albo gora)").Append(", moc ").Append(Pct(_bM)).Append('\n');
if(_bf.Length>0)_h.Append("Polecenie: ").Append(_bf).Append('\n');_h.Append("Bateria ").Append(Pct(_q)).Append("  ").Append(Pw(_R,true)).Append("  ").Append(BatTime()).Append('\n');
_h.Append("Panele ").Append(Pw(_W)).Append(", pobor ").Append(Pw(_z)).Append('\n');if(_au.Length>0)_h.Append("Reaktor: ").Append(_r?"wl, ":"wyl, ").Append(_au).Append(", ").Append(Pw(_bx)).Append(", uran ").Append(Uran()).Append('\n');
_h.Append("O2 ").Append(Pct(_j)).Append(", H2 ").Append(Pct(_l)).Append(", lod ").Append(Kg(_A)).Append('\n');_h.Append("Jedzenie ").Append(_aI.ToString("0")).Append(" szt., sytosc ").Append(Pct(_B)).Append(", algi ").Append(_aH.ToString("0")).Append('\n');
if(_C.Length>0)_h.Append("Produkcja: ").Append(_C).Append('\n');if(_as.Length>0)_h.Append("Zapchane: ").Append(_as).Append('\n');if(_M.Length
>0)_h.Append("Brakuje: ").Append(_M).Append('\n');if(_aX+_aY>0)_h.Append("Butle: ").Append(_aX.ToString("0")).Append(" w zbiornikach, ").Append(_aY.ToString("0")).Append(" poza\n");
if(_ad.Count>0)_h.Append("Ludzie: sensor ").Append(_a3).Append(", fotele ").Append(_ap).Append(_p?", oszczedzanie, wylaczone "+_K.Count+(_ai?", brak energii na rafinerie"
:""):"").Append('\n');if(AwayFlee&&_I.Count>0)_h.Append("Ucieczka: ").Append(FleeState()).Append('\n');_h.Append("Generator: ").Append(_n?"wl, ":"wyl, ").Append(_u).Append('\n');
if(_bn>0)_h.Append("Zyroskop: moc ").Append(Pct(_bn)).Append('\n');Color cc;string few;double lv;_h.Append("Kabina: ").Append(Cabin(out cc,out few,out
lv)).Append('\n');_h.Append("Stop: ").Append(_Y?"nie wyhamuje":(StopUnsure?"niepewne, ":"")+Dist(_bp)+", "+_aT.ToString("0.0")+" s").Append(", masa ").Append(Kg(_ao)).Append('\n');
_bF=_h.ToString();}string BatTime(){if(_aG<=0||Math.Abs(_R)<0.0005)return"";return _R>0?"pelna "+Dur((_aG-_aF)/_R*60):"pusta "+Dur(_aF
/-_R*60);}static readonly Color CGreen=new Color(60,220,90),CYellow=new Color(255,200,40),CRed=new Color(255,60,45),CCyan=new Color(70,190,255),CWhite=new Color(220,
230,235),CGray=new Color(110,120,125),CBarBg=new Color(35,40,45),CSun=new Color(255,180,30);IMyTextSurface Screen(IMyTerminalBlock b,int i){var p=b as IMyTextSurfaceProvider;
if(p==null||b.Closed||i<0||i>=p.SurfaceCount)return null;var s=p.GetSurface(i);if(s.ContentType!=ContentType.SCRIPT)s.ContentType=ContentType.SCRIPT;if(!string.IsNullOrEmpty(s.Script))
s.Script="";if(s.ScriptBackgroundColor!=Color.Black)s.ScriptBackgroundColor=Color.Black;return s;}int _cj;int _bb;readonly int[]_bD=new int[4];bool _bH
=true;string _bZ="";readonly Dictionary<string,double>_cg=new Dictionary<string,double>();string _bc="";double _ch;bool _b0;string Alarm(){if(_b0
||!_b.IsUnderControl)return string.Join(", ",_g);string next="";double seen=double.MaxValue;for(int i=0;i<_g.Count;i++){double t;if(!_cg.TryGetValue(_g[i],
out t))t=-1e9;if(_g[i]!=_bc&&t<seen){seen=t;next=_g[i];}}if(next.Length>0&&(!_g.Contains(_bc)||_a-_ch>1.9)){_bc=next;_ch=_a;}_cg[_bc]
=_a;return _bc;}void Draw(){string al=string.Join(",",_g);bool all=_bH,news=all||al!=_bZ,sits=_b!=null&&!_b.Closed&&_b.IsUnderControl;_b0
=false;for(int i=0;i<_g.Count;i++)if(!(","+_bZ+",").Contains(","+_g[i]+","))_b0=true;_bH=false;_bZ=al;int turn=_cj++ %SlowSec;IMyTextSurface
s;if(sits||news||turn==0){_bb=sits?_aB/30:++_bD[0];s=Screen(_b,ScrFlight);if(s!=null)HudFlight(s);s=Screen(_b,ScrEnergy);if(s!=null)HudEnergy(s);s=Screen(_b,
ScrSun);if(s!=null)HudSun(s);s=Screen(_b,ScrGas);if(s!=null)HudGas(s);s=Screen(_b,ScrFarm);if(s!=null)HudFarm(s);}if(PbScreen&&(news||turn==1)&&!Me.CustomName.Contains(IgnoreTag))
{_bb=++_bD[1];s=Screen(Me,0);if(s!=null)HudPb(s);}if(KitchenScreen&&(all||turn==2)){_bb=++_bD[2];for(int i=0;i<_aP.Count;i++)if(MayDraw(_aP[i]))
{s=Screen(_aP[i],0);if(s!=null)HudKitchen(s);}}if(KitScreen&&(all||turn==3)){_bb=++_bD[3];for(int i=0;i<_ae.Count;i++)if(MayDraw(_ae[i])){s=Screen(_ae[i],
0);if(s!=null)HudKit(s);}}}bool MayDraw(IMyTerminalBlock b){return Ours(b)&&b.IsFunctional&&!b.CustomName.Contains(IgnoreTag);}void HudKitchen(IMyTextSurface s){
RectangleF v;var f=Open(s,out v);Color c=_B<0.5?CRed:_B<1.5?CYellow:CGreen;Tile(f,s,v,4,0,"MyObjectBuilder_ConsumableItem/MealPack_SteakDinner",-1,c,_aI.ToString("0")
+" szt.");Tile(f,s,v,4,1,"MyObjectBuilder_ConsumableItem/MealPack_Burrito",_B/3,c,Pct(_B));Tile(f,s,v,4,2,"MyObjectBuilder_PhysicalObject/Algae",_aL,CWhite,
_aH.ToString("0"),true);Tile(f,s,v,4,3,"MyObjectBuilder_Ore/Ice",-1,_A>0?CWhite:CRed,_A>0?Kg(_A):"brak");f.Dispose();}readonly List<KeyValuePair<double,
IMyTerminalBlock>>_S=new List<KeyValuePair<double,IMyTerminalBlock>>();void Damage(){_S.Clear();for(int i=0;i<_aA.Count;i++){var b=_aA[i];if(!Ours(b)||b.CubeGrid
==null)continue;var sl=b.CubeGrid.GetCubeBlock(b.Position);if(sl==null||sl.MaxIntegrity<=0)continue;double left=(sl.BuildIntegrity-sl.CurrentDamage)/sl.MaxIntegrity;
if(left<0.99)_S.Add(new KeyValuePair<double,IMyTerminalBlock>(left,b));}_S.Sort((x,y)=>x.Key.CompareTo(y.Key));}void HudPb(IMyTextSurface s){RectangleF v;float
h;Damage();bool al=_g.Count>0;var f=Frame(s,al?string.Join(", ",_g):"STAN STATKU",al?CRed:CCyan,12,out v,out h);string fl=_I.Count>0&&AwayFlee?FleeState()
:"brak AI Move",pr=_C.Length>0?_C:"wyl";int cut=pr.IndexOf(", ");Line(f,s,v,h,0,"SUN","",-1,_i?CWhite:CGray,_i?_x:"wyl");Line(f,s,v,h,1,"IconHydrogen",
"generator",-1,_n?CGreen:CWhite,_u);Line(f,s,v,h,2,"","ludzie",-1,CWhite,(_a3+_ap>0?"sensor "+_a3+", fotel "+_ap:"nikogo")+(_p?" / ECO":""));
Line(f,s,v,h,3,"","ucieczka",-1,fl.StartsWith("nie")?CYellow:fl=="LECI"?CRed:CGreen,fl.StartsWith("czeka")?"w eco":fl);Line(f,s,v,h,4,"","produkcja",-1,CWhite,cut
>0&&!pr.StartsWith("stoi")?pr.Substring(0,cut):pr);if(_as.Length>0)Line(f,s,v,h,5,"","zapchane",-1,CRed,_as);else Line(f,s,v,h,5,"","brakuje",-1,_M.Length>0
?CYellow:CGray,_M.Length>0?_M:"-");Box(f,"SquareSimple",v.Center.X,v.Y+h*6,v.Width*0.94f,2,CGray);Line(f,s,v,h,6,"","uszkodzone",-1,_S.Count>0?CYellow:CGreen,
_S.Count>0?_S.Count.ToString():"nic");for(int i=0;i<5&&i<_S.Count;i++){var b=_S[i].Value;Color c=b.IsFunctional?CYellow:CRed;float cy=v.Y+h*(7.5f+i);
Txt(f,s,b.CustomName,v.X+v.Width*0.03f,cy,v.Width*0.72f,h*0.62f,c,TextAlignment.LEFT);Txt(f,s,Pct(_S[i].Key),v.Right-v.Width*0.03f,cy,v.Width*0.18f,h*0.62f,c,
TextAlignment.RIGHT);}f.Dispose();}void HudKit(IMyTextSurface s){RectangleF v;var f=Open(s,out v);Color line=new Color(40,78,93);Txt(f,s,"ZAPASY STATKU",v.Center.X,
v.Y+v.Height*0.065f,v.Width*0.93f,v.Height*0.075f,CWhite,TextAlignment.CENTER);Box(f,"SquareSimple",v.Center.X,v.Y+v.Height*0.13f,v.Width*0.92f,2,line);Box(f,"SquareSimple",
v.Center.X,v.Y+v.Height*0.55f,v.Width*0.92f,2,line);Box(f,"SquareSimple",v.Center.X,v.Y+v.Height*0.56f,2,v.Height*0.8f,line);KitCell(f,s,v,0,"H2 / WODOR",_aV,Pct(_l),
_l<0?(_aV==2?"uszkodzony":"brak zbiornika"):Litres(_b4),Level(_l,H2Alarm));KitCell(f,s,v,1,"O2 / TLEN",_aW,Pct(_j),_j<0?(_aW==2?"uszkodzony":"brak zbiornika")
:Litres(_b5),Level(_j,O2Alarm));KitCell(f,s,v,2,"PRAD / BATERIE",_br,Pct(_q),_q<0?(_br==2?"uszkodzona":"brak baterii"):_aF>=1?_aF.ToString("0.00")
+" MWh":(_aF*1000).ToString("0")+" kWh",Level(_q,BatAlarm));KitCell(f,s,v,3,"JEDZENIE",0,_aI.ToString("0")+" szt.","algi: "+_aH.ToString("0"),_B
<0.5?CRed:_B<1.5?CYellow:CGreen);f.Dispose();}void KitCell(MySpriteDrawFrame f,IMyTextSurface s,RectangleF v,int n,string name,int state,string value,string note,
Color c){float x=v.X+v.Width*(n%2==0?0.26f:0.74f),y=v.Y+v.Height*(n<2?0.2f:0.62f),w=v.Width*0.43f,h=v.Height;if(state>0){name=name.Substring(0,name.IndexOf(' '))
+(state==2?" / NIE DZIALA":" / STOCKPILE");if(c!=CRed)c=CYellow;}if(value=="-")c=CGray;Txt(f,s,name,x,y,w,h*0.068f,state>0?CYellow:CWhite,TextAlignment.CENTER);Txt(f,
s,value,x,y+h*0.13f,w,h*0.18f,c,TextAlignment.CENTER);Txt(f,s,note,x,y+h*0.265f,w,h*0.073f,CGray,TextAlignment.CENTER);}void HudFlight(IMyTextSurface s){RectangleF
v;float h;bool al=_g.Count>0;var f=Frame(s,al?Alarm():"LOT",al?CRed:CCyan,4,out v,out h);Line(f,s,v,h,0,"","predkosc",-1,CWhite,_aJ.ToString("0.0")+" m/s");
Color c=_Y||StopShort?CRed:StopUnsure?CYellow:CGreen;Line(f,s,v,h,1,"","hamowanie",-1,c,_Y?"BRAK CIAGU":(StopUnsure?"? ":"")+Dist(_bp)+"  "+_aT.ToString("0.0")
+" s");double use=_X>0?_aU/_X:0;Line(f,s,v,h,2,"IconHydrogen","na stop",_Y||StopUnsure?-1:use,c,_Y||StopUnsure?"?":(use*100).ToString("0.0")+
"%");Line(f,s,v,h,3,"","tlumiki",-1,_bq?CGreen:CYellow,_bq?"wl":"WYL - dryf");f.Dispose();}void HudEnergy(IMyTextSurface s){RectangleF v;float h;var f=Frame(s,
"ENERGIA",CGreen,_au.Length>0?5:4,out v,out h);Line(f,s,v,h,0,"IconEnergy","",_q,Level(_q,BatAlarm),Pct(_q));double sc=Math.Max(Math.Max(_W,
_z),0.001);Line(f,s,v,h,1,"SUN","",_W/sc,CSun,Pw(_W));Line(f,s,v,h,2,"","pobor",_z/sc,_z>_W?CYellow:CGreen,Pw(_z));Line(f,s,v,h,
3,"",_R>=0?"laduje":"spada",-1,_R>=0?CGreen:CYellow,BatTime());if(_au.Length>0)Line(f,s,v,h,4,"","reaktor",-1,_aa<=0?CRed:_r?CYellow:CGray,_aa<=
0?"brak uranu":_r?Pw(_bx):"wyl, "+Uran());f.Dispose();}void HudSun(IMyTextSurface s){RectangleF v;float h;var f=Frame(s,_i&&_s?"SLONCE: GORA":"SLONCE",_i
?CSun:CGray,4,out v,out h);float d=Math.Min(v.Height*0.68f,v.Width*0.44f),cx=v.X+v.Width*0.25f,cy=v.Y+h*1.5f;Box(f,"CircleHollow",cx,cy,d,d,CGray);Box(f,"SquareSimple",
cx,cy,d*0.1f,2,CGray);Box(f,"SquareSimple",cx,cy,2,d*0.1f,CGray);var p=Panel();double ang=-1;if(_be&&p!=null&&_b!=null&&!_b.Closed){Vector3D n=p.WorldMatrix.Forward,
q=Want(_v,n);ang=MathHelper.ToDegrees(Angle(n,q));if(_s&&Vector3D.Dot(n,_b.WorldMatrix.Up)<0)q=-q;Vector3D fw=_b.WorldMatrix.Forward,rt=_b.WorldMatrix.Right;
SunIcon(f,cx+(float)Vector3D.Dot(q,rt)*d/2,cy-(float)Vector3D.Dot(q,fw)*d/2,d*0.26f,ang>90?CGray:CSun);}float x=v.X+v.Width*0.52f,w=v.Width*0.46f;double r=_bM;
Txt(f,s,Pct(r),x,v.Y+h*0.8f,w,h*1.3f,r>0.9?CGreen:r>0.5?CYellow:CRed,TextAlignment.LEFT);Txt(f,s,ang<0?"kat ?":"kat "+ang.ToString("0")+"\u00b0",x,v.Y+h*2.1f,w,h
*0.8f,CWhite,TextAlignment.LEFT);Txt(f,s,_i?_x:"wylaczone",v.Center.X,v.Y+h*3.5f,v.Width*0.94f,h*0.75f,_i?CWhite:CGray,TextAlignment.CENTER);f.Dispose();}
void HudGas(IMyTextSurface s){RectangleF v;var f=Open(s,out v);bool low=_u=="slaba bateria";Tile(f,s,v,6,0,"IconHydrogen",_l,Level(_l,H2Alarm),Pct(_l));Tile(f,
s,v,6,1,"IconOxygen",_j,Level(_j,O2Alarm),Pct(_j));Tile(f,s,v,6,2,"MyObjectBuilder_Ore/Ice",-1,_A>0?CWhite:CRed,_A>0?Kg(_A):"brak");Tile(f,s,v,6,3,
"GEN",-1,_n?CGreen:low?CYellow:CGray,_n?"wl":low?"bateria":_u=="brak"?"brak":"wyl");Tile(f,s,v,6,4,"MyObjectBuilder_Component/Thrust",-1,_aq<0?CGray
:_aq<1?CRed:_aq<3?CYellow:CWhite,_aq<0?"-":"x"+Math.Floor(_aq).ToString("0"));Color c;string few;double o;Cabin(out c,out few,out o);Tile(f,s,v,6,5,"CABIN",
o,c,few);f.Dispose();}void Tile(MySpriteDrawFrame f,IMyTextSurface s,RectangleF v,int all,int n,string icon,double ratio,Color c,string text,bool green=false){int
cols=all==4||v.Height>v.Width?2:3;float w=v.Width/cols,h=v.Height/(all/cols),cx=v.X+w*(n%cols+0.5f),y=v.Y+h*(n/cols);float iw=w*0.95f,ih=h*0.95f,bot=y+h/2+ih/2,ic
=Math.Min(h*0.48f,w*0.6f),cy=y+h*0.31f;Box(f,"SquareSimple",cx,y+h/2,iw,ih,CBarBg);float fill=(float)MathHelper.Clamp(ratio,0,1)*ih;if(fill>0.5f)Box(f,"SquareSimple",
cx,bot-fill/2,iw,fill,green?new Color(CGreen.R/3,CGreen.G/3,CGreen.B/3):new Color(c.R/3,c.G/3,c.B/3));if(icon=="CABIN"){Box(f,"Triangle",cx,cy-ic*0.25f,ic,ic*0.42f,
c);Box(f,"SquareSimple",cx,cy+ic*0.2f,ic*0.74f,ic*0.5f,c);Box(f,"SquareSimple",cx,cy+ic*0.27f,ic*0.2f,ic*0.36f,CBarBg);}else if(icon=="GEN"){Box(f,"MyObjectBuilder_Ore/Ice",
cx-ic*0.42f,cy,ic*0.7f,ic*0.7f,CWhite);Box(f,"Triangle",cx+ic*0.02f,cy,ic*0.24f,ic*0.2f,c,Math.PI/2);Box(f,"IconHydrogen",cx+ic*0.45f,cy,ic*0.66f,ic*0.66f,CWhite);
}else if(icon[0]=='*'){Box(f,icon.Substring(1),cx+ic*0.12f,cy+ic*0.08f,ic*0.84f,ic*0.84f,CWhite);SunIcon(f,cx-ic*0.45f,cy-ic*0.27f,ic*0.46f,CSun);}else Box(f,icon,
cx,cy,ic,ic,CWhite);Txt(f,s,text,cx,y+h*0.75f,iw*0.94f,h*0.42f,c,TextAlignment.CENTER);}readonly List<double>_y=new List<double>();readonly List<double>_aj
=new List<double>();double _aL=-1;bool _bO;void AlgaeTick(){while(_y.Count<_O.Count){_y.Add(-1);_aj.Add(1);}double next=-1;int near=
-1;bool any=false,ready=false;for(int i=0;i<_O.Count;i++){if(_ay[i].Closed||!_ay[i].IsWorking){_y[i]=-1;_aj[i]=1;continue;}any=true;double
rate=_O[i].ItemsPerMinute,t=_O[i].TimeRemainingUntilNextBatch;if(rate<=0)continue;double l=MathHelper.Clamp(t*rate/60,0,1);if(_y[i]>=0&&l>_y[i]
+0.5)ready=true;_y[i]=l;if(next<0||t<next){next=t;near=i;}}if(!any){_aL=-1;return;}for(int i=0;i<_O.Count;i++)if(_y[i]>=0&&(ready||_y[i]
>_aj[i]))_aj[i]=_y[i];if(ready)_bO=true;if(near>=0)_aL=_aj[near]>0?1-_y[near]/_aj[near]:0;else if(_aL<0)_aL=0;}void
HudFarm(IMyTextSurface s){RectangleF v;var f=Open(s,out v);double o=-1,rate=0;int n=0;for(int i=0;i<_ax.Count;i++)if(!_ax[i].Closed)o=Math.Max(o,_ax[i].IsWorking
?_ax[i].GetOutput():0);for(int i=0;i<_O.Count;i++)if(!_ay[i].Closed&&_ay[i].IsWorking){n++;rate+=_O[i].ItemsPerMinute*60;}Tile(f,s,v,4,0,"*IconOxygen",
o,o<0?CGray:Level(o,0.3),o<0?"brak":Pct(o));Tile(f,s,v,4,1,"*MyObjectBuilder_PhysicalObject/Algae",-1,n==0?CGray:rate>0?CGreen:CRed,n==0?"brak":rate>0?rate.ToString(rate
<10?"0.0":"0")+"/h":"stoi");Tile(f,s,v,4,2,"MyObjectBuilder_PhysicalObject/Algae",_aL,CWhite,_aH.ToString("0"),true);Tile(f,s,v,4,3,"MyObjectBuilder_ConsumableItem/MealPack_SteakDinner",
-1,_B<0.5?CRed:_B<1.5?CYellow:CGreen,_aI.ToString("0"));f.Dispose();}static Color Level(double r,double alarm){return r<alarm?CRed:r<alarm*2?CYellow:CGreen;
}MySpriteDrawFrame Open(IMyTextSurface s,out RectangleF view){view=new RectangleF((s.TextureSize-s.SurfaceSize)/2f,s.SurfaceSize);var f=s.DrawFrame();if(_bb%2
==1)f.Add(new MySprite());return f;}MySpriteDrawFrame Frame(IMyTextSurface s,string title,Color bg,int rows,out RectangleF view,out float rowH){var f=Open(s,out view);
float hh=view.Height*0.18f;Box(f,"SquareSimple",view.Center.X,view.Y+hh/2,view.Width*0.98f,hh*0.9f,bg);Txt(f,s,title,view.X+view.Width*0.04f,view.Y+hh/2,view.Width
*0.92f,hh*0.8f,Color.Black,TextAlignment.LEFT);view=new RectangleF(view.X,view.Y+hh,view.Width,view.Height-hh);rowH=view.Height/rows;return f;}void Line(MySpriteDrawFrame
f,IMyTextSurface s,RectangleF v,float h,int row,string icon,string label,double ratio,Color c,string text){float cy=v.Y+h*(row+0.5f),pad=v.Width*0.03f,x=v.X+pad,
ic=Math.Min(h*0.75f,v.Width*0.16f),end=v.Right-pad;if(icon=="SUN")SunIcon(f,x+ic/2,cy,ic,CSun);else if(icon.Length>0)Box(f,icon,x+ic/2,cy,ic,ic,CWhite);if(icon.Length
>0)x+=ic+pad;if(label.Length>0)x+=Txt(f,s,label,x,cy,v.Width*0.33f,h*0.5f,CGray,TextAlignment.LEFT)+pad;float vw=ratio>=0?v.Width*0.32f:end-x;Txt(f,s,text,end,cy,
vw,h*0.68f,c,TextAlignment.RIGHT);float bw=end-vw-pad-x;if(ratio<0||bw<8)return;Box(f,"SquareSimple",x+bw/2,cy,bw,h*0.42f,CBarBg);float fill=(float)MathHelper.Clamp(ratio,
0,1)*bw;if(fill>0.5f)Box(f,"SquareSimple",x+fill/2,cy,fill,h*0.42f,c);}float Txt(MySpriteDrawFrame f,IMyTextSurface s,string t,float x,float cy,float maxW,float maxH,
Color c,TextAlignment a){_bE.Clear();_bE.Append(t);Vector2 one=s.MeasureStringInPixels(_bE,"White",1f);if(one.X<=0||one.Y<=0||maxW<=0)return 0;float sc=Math.Min(maxW
/one.X,maxH/one.Y);f.Add(new MySprite(SpriteType.TEXT,t,new Vector2(x,cy-one.Y*sc/2),null,c,"White",a,sc));return one.X*sc;}void Box(MySpriteDrawFrame f,string sprite,
float cx,float cy,float w,float h,Color c,double rot=0){f.Add(new MySprite(SpriteType.TEXTURE,sprite,new Vector2(cx,cy),new Vector2(w,h),c,null,TextAlignment.CENTER,
(float)rot));}void SunIcon(MySpriteDrawFrame f,float cx,float cy,float size,Color c){for(int i=0;i<4;i++)Box(f,"SquareSimple",cx,cy,size*0.1f,size,c,Math.PI/4*i);
Box(f,"Circle",cx,cy,size*0.72f,size*0.72f,Color.Black);Box(f,"Circle",cx,cy,size*0.56f,size*0.56f,c);}static string Pct(double r){return r<0?"-":(r*100).ToString("0")
+"%";}static string Kg(double kg){return kg>=1000?(kg/1000).ToString("0.0")+" t":kg.ToString("0")+" kg";}static string Litres(double l){return l>=1e6?(l/1e6).ToString("0.00")
+" ML":l>=1e4?(l/1000).ToString("0.0")+" kL":l.ToString("0")+" L";}static string Dist(double m){return m>=1000?(m/1000).ToString("0.0")+" km":m.ToString("0")+" m";
}static string Dur(double min){return min>=6000?">99 h":min>=120?(min/60).ToString("0.0")+" h":Math.Max(0,min).ToString("0")+" min";}static string Pw(double mw,bool
sign=false){return Math.Abs(mw)>=0.9995?mw.ToString(sign?"+0.0;-0.0":"0.0")+" MW":(mw*1000).ToString(sign?"+0;-0;0":"0")+" kW";}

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
    for (int i = 0; i < _e.Count; i++)
    {
        var p = _e[i]; if (p == null || !Ours(p)) continue;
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
