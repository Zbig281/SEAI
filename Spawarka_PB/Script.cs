// SEAI SPAWARKA 1.8.2 / budowa jednego statku
// WYCOFANIE MAX 30 m lacznie: po czesci i przy zmianie strony; kamery/sensor sprawdzaja dalszy objazd.
// Argumenty: start / kontynuuj = buduj lub wznow z miejsca; dock = wroc; stop = przerwij; wylot = odlec obok; reset = wyzeruj zgloszenia budowy; odblokuj = wydostan sie i wznow poprzednie zadanie; po stop/rekompilacji zostan w miejscu.
// Kompilacja nie uruchamia lotu. Start dziala tez poza dokiem; odblokuj uzywa kamer i sensora.
// ------- CONFIG -------
const string Channel = "SpeedyWelder";  // kanal budowy, taki sam w PB stacji projektora
const string DockChannel = "PaoloWelder"; // DroneChannel matki; osobno od kanalu budowy
// Everybody within these ranges sees the drone. All of it is set on every start and recompile.
const float AntennaRange = 2000;       // m, at most: it sends only as far as it has to, in the port not at all
const float AntennaSpare = 200;        // m added to the distance to the one it talks to
static readonly float BeaconRange = 0;           // m, 0 = beacon off
static readonly bool StatusLights = true;    // interior lights show the state; false = dark
static readonly bool HudStatus = false;      // state in the name of the antenna signal; in trouble always
const double NoMotionSeconds = 10; // odklinowanie dopiero po tylu sekundach bez postepu przy zadanym ruchu
const double Cruise = 0; // 0 = bez stalego limitu; predkosc z drogi hamowania i masy
const double CorridorSpeed = 0; // 0 = predkosc z hamowania; precyzyjne laczenie osobno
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
static readonly double MaxCargoKg = 0; // 0 = pojemnosc kontenera; >0 = dodatkowy limit kg komponentow
static readonly bool ScrapToBase = true; // scrap from repairs goes to the mother ship, out into space only when she has no room; false = always out
static readonly bool OrderParts = true; // orders missing components from the assemblers of the mother ship
const double WorkCharge = 0.60;        // battery level needed to go to work
const double WeldGap = 0.5;            // m between the tip of the welder and the block
const double WeldSettle = 2.5, PlateTime = 0.1;   // s without a component used until armour is finished: at least, and more for each plate
// ----------------------
enum St{Idle,Docked,Undock,Wait,Home,Dock,Dead,Build}static readonly string[]Names={"STOI","W PORCIE","ODLATUJE","CZEKA OBOK","WRACA","DOKUJE","AWARIA","BUDUJE"}
;const double WattPerNewton=13.9;const double Kick=0.3;const double LaneTau=0.4;const double Tau=0.8;readonly List<IMyTerminalBlock>_aH=new List<IMyTerminalBlock>();
readonly List<IMyThrust>_n=new List<IMyThrust>();readonly List<IMyGyro>_H=new List<IMyGyro>();readonly List<IMyBatteryBlock>_j=new List<IMyBatteryBlock>();
readonly List<IMyRadioAntenna>_C=new List<IMyRadioAntenna>();readonly List<IMyBeacon>_aI=new List<IMyBeacon>();readonly List<IMyInteriorLight>_an=new
List<IMyInteriorLight>();readonly List<IMyShipWelder>_p=new List<IMyShipWelder>();IMyRemoteControl _f;IMyShipConnector _d;readonly IMyMessageProvider _aZ;
St _b=St.Idle,_bT=St.Dead;bool _y;string _c="",_ao="",_br="";double _I,_a,_U,_bU=-99,_bV=-99,_bW=-99;int _aJ,_ap;Vector3D
_k,_m,_g,_A;double _V=6000,_aK=6000;double _W,_D,_aL,_a0;readonly Vector3D[]_L=new Vector3D[6];readonly double[]_aq=new double[6],_a1=new double[6];
int _ar,_af;bool _a2;MatrixD _l;Vector3D _a3,_ag,_t,_aa,_aM;double _X,_ah=-99;bool _Q,_a4,_bs,_bt;bool noPort;long _ai;readonly
Dictionary<long,Vector3D>_E=new Dictionary<long,Vector3D>();int _cv;double _aj=-1,_bu;bool _bv=true;bool _aN,_J;double _bX=1e9,_bw=-1e9;long
_q,_bx,_M;string _by="";double _a5=-99;bool _a6;double _bY=-99,_aO=-1,_a7,_bZ,_aP,_as;bool _bz,_o;bool _N,_bA,_a8;public
Program(){_aZ=IGC.UnicastListener;Scan();string old=Storage??"";int own=old.LastIndexOf('@');bool alien=old.Length>0&&(own<0||old.Substring(own+1)!=Me.EntityId.ToString());
SightSetup();var a=(alien?"":own>=0?old.Substring(0,own):old).Split('|');_b0=IGC.RegisterBroadcastListener(Channel+".job");_b1=IGC.RegisterBroadcastListener(DockChannel+".fix");_at=(int)(DateTime.Now.Ticks%1000000007);_r=_i=_au=false;Setup(false);if(a.Length>1)long.TryParse(a[1],out _M);double kg;if(a.Length>2&&double.TryParse(a[2],out kg)&&kg>1000)_V=_aK=kg;for(int i=3;i+3<a.Length;
i+=i==3?5:4){long id;double x,y,z;if(!long.TryParse(a[i],out id)||id==0||!double.TryParse(a[i+1],out x)||!double.TryParse(a[i+2],out y)||!double.TryParse(a[i+3],
out z))continue;var up=new Vector3D(x,y,z)/1e4;if(up.LengthSquared()<0.5)continue;_E[id]=up;if(i==3)_ai=id;}if(a.Length>7)long.TryParse(a[7],out _q);if
(_d!=null&&_d.Status==MyShipConnectorStatus.Connected)Enter(St.Docked);else Enter(St.Idle);_bz=Attached;OpenLog();Log("--- start skryptu, zapisany stan "
+a[0]+(alien?"pominiety, jest z innego drona (blueprint)":""));if(alien)Save();Runtime.UpdateFrequency=UpdateFrequency.Update10;}public void Save(){Storage=((int)(_J
?St.Dock:_b)+(_r?100:0)+(_b==St.Build&&_u==Ph.Go?200:0)+(_i&&_b==St.Build||_au?400:0))+"|"+_M+"|"+Math.Round(_aK)+"|"+Seat(_ai)+"|"+_q;foreach
(var k in _E.Keys)if(k!=_ai)Storage+="|"+Seat(k);Storage+="@"+Me.EntityId;}long SeatNo(int n){foreach(var k in _E.Keys)if(n-- ==0)return k;return 0;}string
Seat(long id){Vector3D u;_E.TryGetValue(id,out u);return id+"|"+Math.Round(u.X*1e4)+"|"+Math.Round(u.Y*1e4)+"|"+Math.Round(u.Z*1e4);}void Setup(bool lane){for
(int i=0;i<_aH.Count;i++){var b=_aH[i];if(!b.IsSameConstructAs(Me))continue;b.ShowOnHUD=false;if(b is IMyReflectorLight)((IMyReflectorLight)b).Enabled=false;else
if(b is IMyBatteryBlock||b is IMyReactor)((IMyFunctionalBlock)b).Enabled=true;}for(int i=0;i<_C.Count;i++){_C[i].Enabled=true;_C[i].EnableBroadcasting=!Attached;
_C[i].Radius=AntennaRange;}if(Ok(_f))_f.SetAutoPilotEnabled(false);for(int i=0;i<_aI.Count;i++){_aI[i].Enabled=BeaconRange>0;if(BeaconRange>0)_aI[i].Radius
=BeaconRange;}_O=Me.SurfaceCount>0?Me.GetSurface(0):null;if(_O!=null){_O.ContentType=ContentType.SCRIPT;_O.Script="";_O.ScriptBackgroundColor=Color.Black;
}for(int i=0;i<_H.Count;i++)_H[i].GyroPower=1;for(int i=0;i<_p.Count;i++)_p[i].Enabled=false;if(_d!=null){_d.Enabled=!lane;_d.ThrowOut=
false;_d.CollectAll=false;}}public void Main(string argument,UpdateType updateSource){try{Run(argument);}catch(Exception e){Release(true);Light(Mood.Broken);Log("BLAD SKRYPTU: "
+e);WriteLog();throw;}}void Run(string argument){_bB+=Runtime.TimeSinceLastRun.TotalSeconds;if(_bC&&++_cw%3!=0&&!_aZ.HasPendingMessage&&string.IsNullOrWhiteSpace(argument))
{Echo(_br);return;}_I=_bB;_bB=0;_a+=_I;Listen();ListenJob();if(_Q)_au=!Attached&&(_au||_i&&_b==St.Build)&&Vector3D.Distance(_k,_t)<_X
+Clearance-4;Remind();AskTurn();if(_a-_bU>10){Scan();SightSetup();}bool held=Attached;if(_bz&&!held){_V=_aK;_as=_a+0.2;}_bz=held;bool weigh=_as>0&&_a>=_as;if
(weigh)_as=0;bool sec=weigh||_a-_bV>=1;if(sec){_bV=_a;Slow();}if(sec||_y||_b!=St.Docked&&_b!=St.Idle)Measure();Seat(held);if(!string.IsNullOrWhiteSpace(argument))
Command(argument.Trim().ToLower());if(Flying)Watch();Step();NavigationJam();Magnet();if(sec||_b!=_b2)Radio();Note(argument);bool way=_b==St.Undock||_b==St.Dock||_J,fixing
=_i&&(_b==St.Build||_b==St.Wait)||_au&&_b==St.Home,ask=_y||way||fixing||_b==St.Home;if(_d!=null&&(_b!=_bT||_a-_bW>=(ask?1:4))){_bW=_a;
_bT=_b;long here=Mate(),port=here!=0?here:_q!=0?_q:_ai;IGC.SendBroadcastMessage(DockChannel+".dron",new MyTuple<long,long,long,int>(_d.EntityId,here
!=0&&here!=_q?-1:Lone?0:_M,port,(ask?1:0)+(way?2:0)+(fixing?16:0)+(here==0&&port!=0&&_E.ContainsKey(port)?4:0)));if(_E.Count>0&&!way&&(here==0||here
==_q))IGC.SendBroadcastMessage(DockChannel+".dron",new MyTuple<long,long,long,int>(_d.EntityId,_M,SeatNo(_cv++ %_E.Count),8));}if(sec){Tell();Light(Feel());
}Echo(_br);_bC=(_b==St.Dock||_b==St.Undock)&&(!_Q||Out()<15);Runtime.UpdateFrequency=_bC?UpdateFrequency.Update1:_b==St.Idle||_b==St.Docked&&!_y
&&(!_r||!_av||_c.StartsWith("dyzur"))?UpdateFrequency.Update100:UpdateFrequency.Update10;}void Radio(){_b2=_b;bool on=_b!=St.Docked||_y;double
r=AntennaRange;if(_b!=St.Dead&&_Q&&_a-_ah<10){r=Vector3D.Distance(_k,_t)+_X;if(!_i&&(_b==St.Build||_b==St.Wait&&_r))r=_P&&_a-_F<10
?Math.Max(r,Vector3D.Distance(_k,_ab)+_Y):AntennaRange;r=Math.Min(AntennaRange,Math.Ceiling((r+AntennaSpare)/100)*100);}for(int i=0;i<_C.Count;i++){var a
=_C[i];if(!Ok(a))continue;if(a.EnableBroadcasting!=on)a.EnableBroadcasting=on;if(!on||r<=a.Radius+1&&(r>=a.Radius-1||_a-_b3<5))continue;a.Radius=(float)r;
_b3=_a;}}St _b2=St.Idle;double _b3=-99;bool _bC;int _cw;double _bB;bool Flying{get{return _b==St.Undock||_b==St.Wait||_b==St.Home||_b==St.Dock
||_b==St.Build;}}static bool Ok(IMyTerminalBlock b){return b!=null&&!b.Closed&&b.IsFunctional;}void Enter(St s){if(s==St.Home)LogReturn();if(s==St.Docked){DepartureClear();manifestReady=manifestPlanning=false;SupplyCancel();}ReturnReset();recoveryActive=false;navJamSince=-1;if(!Flying)_bZ=_a;_aN=s==St.Home;_J=_aN
&&(_J||_b==St.Undock||_b==St.Dock);_aj=-1;_b=s;_U=_a;_N=false;_a7=0;_aO=-1;_aP=0;_a8=_a6=false;if(s!=St.Docked)_y=false;if(Ok(_d)
&&_d.ThrowOut)_d.ThrowOut=false;Release(s!=St.Docked);if(s==St.Build){siteLane=false;_u=Ph.Go;_aw=_ax=_a;_z=-1;_R=0;_aQ=false;_a9=0;_ba=_a;}if(s==St.Docked)
{_bb=_a;_ak=-99;_bD=0;_bc=false;}if(Flying&&Ok(_f)){_f.SetAutoPilotEnabled(false);_f.DampenersOverride=false;}if(s==St.Docked)_aJ=0;Save();}void
Release(bool on){_aR=0;_ac.Clear();_bd=float.NaN;for(int i=0;i<_n.Count;i++)if(!_n[i].Closed){_n[i].ThrustOverridePercentage=0;_n[i].Enabled=on;}for(int
i=0;i<_H.Count;i++)if(!_H[i].Closed){var g=_H[i];g.Pitch=g.Yaw=g.Roll=0;g.GyroOverride=false;g.Enabled=on;}for(int i=0;i<_p.Count;i++)if(Ok(_p[i]))
_p[i].Enabled=false;if(on)for(int i=0;i<_j.Count;i++)if(Ok(_j[i]))_j[i].ChargeMode=ChargeMode.Auto;if(Ok(_f))_f.DampenersOverride=true;}void Command(string
c){if(c=="odblokuj"){ManualRecovery();return;}if(c=="start"||c=="kontynuuj"||c=="wznow"){StartAnywhere();return;}else if(c=="reset"){_at++;Say(false,-1,9);Say(true,-1,9);_c="stacja i baza zapomnialy zgloszone bloki";}else if(c=="wylot"){_r=false;if(_b!=St.Docked)
{_c="wylot dziala tylko z portu";return;}string no=NotReady();if(no!=null){_c=no;return;}_y=true;}else if(c=="dock"){SupplyCancel();_y=_r=false;if(recoveryActive){recoveryHome=true;_e="rozkaz";Save();return;}if(_b==St.Build)
{_e="rozkaz";Save();return;}if(Attached){if(_b!=St.Docked){_c="";Enter(St.Docked);}return;}_c="rozkaz";_aJ=0;_bY=_a;Enter(St.Home);}else if(c=="stop")
{RememberBuildPause();SupplyCancel();_y=_r=false;_c="stop";if(Attached){if(_b!=St.Docked)Enter(St.Docked);}else if(Ok(_f))Enter(St.Idle);else{_c="hamuje bez Remote Control, zabierz mnie";
if(_b!=St.Dead)Enter(St.Dead);}}else _c="nie znam: "+c;}string NotReady(){return _ao.Length>0?"brakuje: "+_ao:!Ok(_f)?"Remote Control uszkodzony":_aL
<=0?"baterie wylaczone":_af==0?"gyro uszkodzone":_ar<_ap||_a2?"uszkodzony silnik":_D<ReadyCharge?"bateria sie laduje":null;}bool Lone{get{return
!Attached&&(_M==0&&!_J&&_b!=St.Dock&&_b!=St.Undock||_b==St.Home&&!_J&&_a-_ah>10&&_a-_bY>10);}}void Listen(){long here=Flying?0:Mate();while(_aZ.HasPendingMessage)
{var m=_aZ.AcceptMessage();if(m.Tag!=DockChannel+".port")continue;if(!(m.Data is MyTuple<MatrixD,Vector3D,Vector3D,Vector3D,double,MyTuple<bool,bool,long,long,long,
Vector3D>>)){_by="odebrane dane sa w innym formacie, skrypt nadawcy jest z innej wersji";_a5=_a;continue;}var d=(MyTuple<MatrixD,Vector3D,Vector3D,Vector3D,
double,MyTuple<bool,bool,long,long,long,Vector3D>>)m.Data;long id=d.Item6.Item3;long host=d.Item6.Item5;if(host<=0||host==Me.EntityId||m.Source!=host)continue;if(here!=0?id!=here:d.Item6.Item5!=_M&&!Lone){_by=here!=0?"slysze baze, czekam, az wybierze ten connector"
:"slysze inna baze niz moja, dock poprosi ja o port";_a5=_a;continue;}if(id==0){noPort=true;_a4=_bs=false;_by="matka nie ma wolnego portu";_a5=_a;continue;}if((_b==St.Dock||_b==St.Undock||_J)&&_q!=0&&id!=_q){if(_aj<0||_a-_bu>
3)_aj=_a;_bu=_a;_a4=_bs=false;continue;}noPort=false;_aj=-1;bool changed=_M!=host||_q!=id;_M=host;_l=d.Item1;_a3=d.Item2;_ag
=d.Item3;_t=d.Item4;_X=d.Item5;_a4=d.Item6.Item1;_bs=d.Item6.Item2;_q=id;_bx=d.Item6.Item4;_bX=d.Item6.Item6.X;_bw=d.Item6.Item6.Y;_ah=_a;
_Q=true;_bt=true;_a5=-99;if(changed)Save();}if(_aj>=0&&_a-_aj>15&&_a-_bu<3&&_a-_ah>LostAfter&&!Attached&&(_b==St.Dock||_b==St.Undock||_J)){_aj=-1;_c="moj port zniknal, zabierz mnie";
Enter(St.Dead);}if(_Q&&!_bt&&_I>0){if(!Fresh)_ag=Vector3D.Zero;Vector3D step=PointV(_t)*_I,p=_l.Translation;double w=_ag.Length();if(w>1e-6)
{MatrixD r=MatrixD.CreateFromAxisAngle(_ag/w,w*_I);_l=MatrixD.CreateWorld(p,Vector3D.TransformNormal(_l.Forward,r),Vector3D.TransformNormal(_l.Up,r));
}_l.Translation=p+_a3*_I;_t+=step;}_bt=false;}void Seat(bool held){if(!held){_bv=true;return;}if(!_bv||!Ok(_f)||!Fresh||_q==0||Mate()!=_q)
return;_bv=false;MatrixD m=_d.OtherConnector.WorldMatrix;_ai=_q;if(_E.Count>9&&!_E.ContainsKey(_ai))_E.Remove(SeatNo(0));_E[_ai]=Vector3D.TransformNormal(Perp(_A,
m.Forward),MatrixD.Transpose(m));Save();}bool InLane(){double d=Out();return d>0&&d<StandDist()-1&&(_k-_l.Translation-_l.Forward*d).Length()<2.5;}long Mate()
{return Ok(_d)&&_d.Status==MyShipConnectorStatus.Connected?Other():0;}bool Attached{get{return _d!=null&&!_d.Closed&&_d.Status==MyShipConnectorStatus.Connected;
}}long Other(){var o=_d.OtherConnector;return o!=null?o.EntityId:0;}const double LostAfter=30;bool Fresh{get{return _Q&&!noPort&&_a-_ah<3;}}bool Steady{get{return
Fresh&&_a4&&_ag.Length()<0.005;}}bool Open{get{return _bs&&(_bx==0||_d!=null&&_bx==_d.EntityId);}}bool Barred{get{return _bw>0;}}double Out(){return
Vector3D.Dot(_k-_l.Translation,_l.Forward);}void Lost(){Drive((_Q&&_a-_ah<LostAfter?_a3:Vector3D.Zero)-_m);Aim(_g,Vector3D.Zero);}Vector3D PointV(Vector3D
p){return _a3+_ag.Cross(p-_l.Translation);}double StandDist(){Vector3D o=_l.Translation-_t;double r=_X+Clearance+7,b=Vector3D.Dot(o,_l.Forward),
s=b*b-o.LengthSquared()+r*r;return Math.Max(StandOff,s>0?-b+Math.Sqrt(s):0);}void Scan(){_bU=_a;_aR=0;_ac.Clear();_n.Clear();_H.Clear();_j.Clear();
_C.Clear();_aI.Clear();_p.Clear();_an.Clear();_f=null;_d=null;GridTerminalSystem.GetBlocks(_aH);for(int i=0;i<_aH.Count;i++){var b=_aH[i];
if(!b.IsSameConstructAs(Me))continue;if(b is IMyThrust)_n.Add((IMyThrust)b);else if(b is IMyGyro)_H.Add((IMyGyro)b);else if(b is IMyBatteryBlock)_j.Add((IMyBatteryBlock)b);
else if(b is IMyRadioAntenna)_C.Add((IMyRadioAntenna)b);else if(b is IMyBeacon)_aI.Add((IMyBeacon)b);else if(b is IMyShipWelder)_p.Add((IMyShipWelder)b);
else if(b is IMyInteriorLight){if(!b.CustomName.Contains("Ignore"))_an.Add((IMyInteriorLight)b);}else if(b is IMyRemoteControl)_f=(IMyRemoteControl)b;else if
(b is IMyShipConnector)_d=(IMyShipConnector)b;}if(_n.Count>_ap)_ap=_n.Count;_ao=(_f==null?"Remote Control, ":"")+(_d==null?"connector, "
:"")+(_n.Count==0?"silniki, ":"")+(_H.Count==0?"gyro, ":"")+(_j.Count==0?"bateria, ":"")+(_C.Count==0?"antena, ":"")+(_p.Count==0?"spawarka, ":
"");}void Slow(){double max=0,now=0;_aL=_a0=0;for(int i=0;i<_j.Count;i++)if(Ok(_j[i])&&_j[i].Enabled){now+=_j[i].CurrentStoredPower;max+=_j[i].MaxStoredPower;
_aL+=_j[i].MaxOutput;double io=_j[i].CurrentInput-_j[i].CurrentOutput;_a0+=io>0?io*0.8:io;}_D=max>0?now/max:0;if(Ok(_f)&&_as<=0)_V=Math.Max(1,
_f.CalculateShipMass().PhysicalMass);if(Mate()==0&&_as<=0){if(Ok(_f))_aK=_V;else _V=_aK;}if(_b==St.Docked)Charge();}void Measure(){bool rc=Ok(_f);
MatrixD m=rc?_f.WorldMatrix:Me.WorldMatrix;_k=rc?_f.CenterOfMass:Me.GetPosition();_m=rc?_f.GetShipVelocities().LinearVelocity:(Vector3D)Me.CubeGrid.LinearVelocity;
_g=Ok(_d)?_d.WorldMatrix.Forward:m.Backward;_A=Perp(m.Up,_g);_L[0]=m.Right;_L[1]=m.Left;_L[2]=m.Up;_L[3]=m.Down;_L[4]=m.Backward;_L[5]=m.Forward;
if(_a>=_aR)Thrusters();double low=double.MaxValue;for(int k=0;k<6;k++)low=Math.Min(low,_aq[k]);_a2=low<1;_W=low*MaxPush/_V;}double _aR;readonly List<int>
_be=new List<int>();readonly List<float>_ac=new List<float>();float _bd=float.NaN,_b4,_b5;void Thrusters(){_aR=_a+0.5;_bd=float.NaN;for(int k=0;k<6;k++)_aq[k]
=0;_ar=0;_af=0;_be.Clear();_ac.Clear();for(int i=0;i<_n.Count;i++){if(!Ok(_n[i])){_be.Add(0);_ac.Add(0);continue;}int side=Side(_n[i]);_be.Add(side);
_ac.Add(_n[i].ThrustOverridePercentage);if(Usable(_n[i])){_ar++;_aq[side]+=_n[i].MaxEffectiveThrust;}}for(int i=0;i<_H.Count;i++)if(Usable(_H[i]))
_af++;}bool Usable(IMyTerminalBlock b){return Ok(b)&&(!Flying||_a-_bZ<1||b.IsWorking);}int Side(IMyThrust t){Vector3D d=t.WorldMatrix.Backward;for(int k=0;
k<5;k++)if(Vector3D.Dot(d,_L[k])>0.7)return k;return 5;}void Watch(){if(!Ok(_f)||_af==0||_a2){if(Mate()!=0){_c="awaria przed odpieciem, zostaje";Enter(St.Docked);
return;}_c=!Ok(_f)?"brak Remote Control, zabierz mnie":_af==0?"gyro zniszczone, zabierz mnie":"brak ciagu w jedna strone, zabierz mnie";Enter(St.Dead);return;
}Vector2 r=_f.RotationIndicator;if(_f.IsUnderControl&&(_f.MoveIndicator.LengthSquared()>0.01f||r.LengthSquared()>0.01f||Math.Abs(_f.RollIndicator)>0.01f)){_c
="przejales stery";_r=false;Enter(St.Idle);return;}if((_b==St.Home||_o)&&_D<SosCharge){_c="malo pradu, zabierz mnie";Enter(St.Dead);return;}if(_b!=
St.Wait&&_b!=St.Build)return;string home=_D<HomeCharge?"malo pradu":_ar<_ap?"uszkodzony silnik":null;if(home==null&&_b==St.Build)home=!Welder()
?"uszkodzona spawarka":_i&&_a-Math.Max(_F,0)>20?"nie slysze statku do naprawy":null;if(home!=null){if(_b==St.Build){if(_e.Length
==0)_e=home;}else{_c=home;Enter(St.Home);}}}void Step(){if(recoveryActive){RecoveryTick();return;}_o=_b==St.Wait;_ay=Tau;switch(_b){case St.Build:if(Attached){_c="";Enter(St.Docked);break;}Build();
break;case St.Idle:if(Ok(_d)&&_d.Status==MyShipConnectorStatus.Connected){_c="";Enter(St.Docked);}break;case St.Docked:if(!Ok(_d)||_d.Status!=MyShipConnectorStatus.Connected)
{_c="odpiety recznie";Enter(St.Idle);break;}if(!_bc){if(_a>=_bf){_bf=_a+0.5;_bc=!Scrap();}if(!_bc)break;}if(_r&&!_y&&_a>=_bD){_bg
=false;Load();_bD=_bg?0:_a+0.9;}if(!_y)break;string no=NotReady();if(no!=null){_c=no;_y=false;break;}if(!Steady||_q!=Mate()){_o=true;
_c=Fresh?"czekam, az baza przestanie sie obracac":"brak sygnalu bazy";break;}if(!Open||Barred){_o=true;_c=Open?"czekam: wylot z portu zasloniety":"czekam: port bez pradu";
break;}_c="";KeepRoll();Enter(St.Undock);break;case St.Undock:if(Attached){if(!Steady||!Open||Barred){Enter(St.Docked);_y=true;break;}_aR=0;Slow();Measure();
string bad=NotReady();if(bad!=null){_c=bad;Enter(St.Docked);break;}_d.Disconnect();break;}if(Corridor(true)){_aM=_k-_t;Enter(St.Wait);}break;case St.Wait:
if(Attached){_c="";Enter(St.Docked);break;}if(_al&&Dump())break;if(_r&&_a-_U>0.1){string bad2=Blocked();if(bad2==null&&_i&&!Steady)bad2="czekam, az statek stanie";
if(bad2==null){_c=_e="";Enter(St.Build);break;}_c=bad2;}if(!Fresh){Lost();break;}double min=_X+Clearance+7,now=_aM.Length();
if(now>1&&now<min)_aM*=min/now;GoTo(_t+_aM,PointV(_t));Aim(_g,Vector3D.Zero);break;case St.Home:if(Attached){_c="";Enter(St.Docked);break;}if(!Ok(_d))
{_c="connector uszkodzony, nie zadokuje";Enter(St.Idle);break;}if(_aJ>=MaxTries){_c="nie moge zadokowac, zabierz mnie";Enter(St.Dead);break;}if(!Fresh){Lost();
_o=true;_c="czekam na sygnal portu";break;}if(_aN){_aN=_J=false;Save();if(InLane()){KeepRoll();Enter(St.Dock);_N=true;break;}}if(_c.StartsWith("czekam"))
_c="";Vector3D f=_l.Forward,q=_l.Translation+f*StandDist(),qv=PointV(q);if(ReturnFlight(q,qv))break;GoTo(q,qv);Aim(-f,Vector3D.Zero);if(Vector3D.Distance(_k,q)>1.5||(_m-qv).Length()
>0.3||Vector3D.Dot(_g,f)>-0.998)break;if(!Open||Barred){_o=true;_c=Open?"czekam: wylot z portu zasloniety":"czekam: port zajety albo bez pradu";break;}if(!Steady)
{_o=true;_c="czekam, az baza przestanie sie obracac";break;}KeepRoll();if(_E.ContainsKey(_q))_aa=_E[_q];else _aa=Math.Abs(_aa.X)
>Math.Abs(_aa.Y)?new Vector3D(Math.Sign(_aa.X),0,0):new Vector3D(0,_aa.Y<0?-1:1,0);Enter(St.Dock);break;case St.Dead:if(Mate()!=0){_c="";Enter(St.Docked);
break;}if(!Ok(_f)){Drive(-_m);_bA=true;}else if(_bA){_bA=false;Release(true);}break;case St.Dock:if(!Ok(_d))GiveUp("connector uszkodzony, odlatuje");
else if(_d.Status==MyShipConnectorStatus.Connected){if(Mate()==_q){_c="";Enter(St.Docked);break;}_d.Disconnect();GiveUp("to nie moj port, odlatuje");}
if(!Fresh)GiveUp("zgubiony sygnal portu, odlatuje");else if(!Open)GiveUp("port zajety albo bez pradu, odlatuje");else if(_bX<Out())GiveUp("cos stoi przed portem, odlatuje");
else if(!Steady)GiveUp("baza sie rusza, odlatuje");bool near=!_N&&_d.Status==MyShipConnectorStatus.Connectable;long o=near?Other():0;if(o!=0&&o!=_q){GiveUp("to nie moj port, odlatuje");
near=false;}if(!near)_aO=-1;else if(_aO<0)_aO=_a;if(Corridor(_N)&&_N){Enter(St.Home);_aN=_J=false;Save();break;}if(near&&!_N&&(_a6||_a-_aO
>3))_d.Connect();break;}}void Magnet(){if(!Ok(_d)||Attached)return;bool on=!(_b==St.Undock||_b==St.Dock&&_N||_J)||_Q&&Vector3D.Dot(_d.GetPosition()
+_g*ConnectorFace-_l.Translation,_l.Forward)>6;if(_d.Enabled!=on)_d.Enabled=on;}void GiveUp(string why){if(_N)return;_N=true;_U=_a;_aJ++;_c
=why;}void KeepRoll(){_aa=Vector3D.TransformNormal(Perp(_A,_l.Forward),MatrixD.Transpose(_l));}bool Corridor(bool leave){Vector3D f=_l.Forward,up=Perp(Vector3D.TransformNormal(_aa,
_l),f);Vector3D c=Ok(_d)?_d.GetPosition()+_g*ConnectorFace-_k:_g*2;Vector3D goal=_l.Translation+f*Vector3D.Dot(c,_g)-up*Vector3D.Dot(c,_A)+f.Cross(up)*
Vector3D.Dot(c,_g.Cross(_A));Vector3D x=_k-goal,u=_m-PointV(goal);double d=Vector3D.Dot(x,f);bool near=!leave&&d<6;if(near)_ay=LaneTau;Vector3D lat=x-f*d,side=lat
*(near?-0.8:-0.4);double off=lat.Length(),l=side.Length(),lean=Vector3D.Dot(_g,-f),want;if(l>1)side/=l;Aim(-f,up);if(leave){if(_a-_ah>LostAfter){_o=true;_c
="czekam na sygnal portu";Drive(-_m);return false;}if(_bw>Out()){_o=true;_c="czekam: droga od portu zaslonieta";Drive(side-u);return false;}if(_c.StartsWith("czekam"))
_c="";want=d<3?1.5:Math.Sqrt(2*Math.Max(0.01,_W*0.35)*Math.Max(0,StandDist()-d));Drive(f*Math.Min(want,0.6+_W*(_a-_U))+side-u);return Vector3D.Dot(_k-_l.Translation,f)>StandDist()-1;}want=-Math.Min(CorridorSpeed>0?CorridorSpeed:double.MaxValue,
Math.Sqrt(DockSpeed*DockSpeed+2*Math.Min(0.15,0.2*_W)*Math.Max(0,Math.Min(d,6)-1.5)+2*Math.Min(0.4,0.25*_W)*Math.Max(0,d-6)));double tol=d>2.5?0.15+0.05*d:d>
1.5?0.04:0.1;_a6=off<tol&&lean>0.998&&(d>8||Vector3D.Dot(_A,up)>0.998);if(!_a6){want=d<2?0.2:0;_a8=false;}else{want=Math.Max(want,-Math.Max(0,d+0.1));double
inward=-Vector3D.Dot(u,f);if(inward>0.05)_a8=true;if(d<0.5&&inward<0.03&&(_a8||d<0.05)){_aP+=_I;want=0;}else if(_aP<0.7)_aP=0;if(_aP>=0.7)want=0;
}Drive(f*want+side-u);_a7=d<1?_a7+_I:0;if(_a7>10||_a-_U>180)GiveUp("poprawiam podejscie nr "+(_aJ+2));return false;}void GoTo(Vector3D q,Vector3D pv)
{Vector3D e=q-_k;double d=e.Length(),a=0.55*_W,lag=1.5;double sp=Math.Min(Cruise>0?Cruise:double.MaxValue,Math.Sqrt(a*a*lag*lag+2*a*d)-a*lag);Vector3D want=d>0.01?e/d*sp:Vector3D.Zero;
Drive(AvoidSite(Avoid(want+pv,d),d)-_m);}Vector3D Avoid(Vector3D vel,double ahead){return _Q?Round(vel,ahead,_t,_X+Clearance,PointV(_t),_au||
_i&&_b==St.Build):vel;}Vector3D AvoidSite(Vector3D vel,double ahead){if((_b==St.Home||_b==St.Build)&&returnBoxKnown&&!_i)return vel;return _bh?Round(vel,ahead,_aS,_aT,Vector3D.Zero,true):vel;}Vector3D Round(Vector3D
vel,double ahead,Vector3D c,double R,Vector3D bv,bool strict){Vector3D w=vel-bv,q=_k-c;double dist=q.Length(),s=w.Length();if(dist<1||s<0.01)return vel;Vector3D qn
=q/dist,wn=w/s;if(dist<R-4)return!strict&&Vector3D.Dot(qn,wn)>0.3?vel:bv+qn*3;double along=-Vector3D.Dot(q,wn);if(along<=0||along>ahead)return vel;Vector3D miss=
q+wn*along;if(miss.Length()>=R)return vel;Vector3D m=miss.Length()>0.5?miss:Vector3D.CalculatePerpendicularVector(qn);m=Perp(m,qn);double sin=Math.Min(1,R/dist),
cos=Math.Sqrt(1-sin*sin);double slow=dist<3*R?Math.Min(s,Math.Max(3,Math.Sqrt(0.55*_W*R))):s;return bv+(m*sin-qn*cos)*slow;}void Drive(Vector3D dv){_aU=dv+_m;
Vector3D a=dv/_ay;if(_m.Length()<0.01&&_aU.Length()>0.01&&_a>=_bE)_bE=_a+0.15;if(_a<_bE&&a.Length()<Kick&&_aU.Length()>0.01)a=Vector3D.Normalize(_aU)
*Kick;if((_b==St.Home||_b==St.Build&&_u==Ph.Go)&&_W>0&&a.Length()>_W*0.8)a=Vector3D.Normalize(a)*(_W*0.8);double mw=0;for(int k=0;k<6;k++){double need=Vector3D.Dot(a,_L[k])*_V;_a1[k]=need>0&&_aq[k]>0?Math.Min(MaxPush,need/_aq[k]):0;mw+=_a1[k]*_aq[k]
*WattPerNewton/1e6;}double cut=mw>_aL*MaxPush?_aL*MaxPush/mw:1;if(_ac.Count!=_n.Count)Thrusters();for(int i=0;i<_n.Count;i++){float o=(float)(_a1[_be[i]]
*cut),was=_ac[i];if(o<0.002f)o=0;if(Math.Abs(was-o)<=0.004f&&(o!=0||was==0)||!Ok(_n[i]))continue;_n[i].ThrustOverridePercentage=o;_ac[i]=o;}}void Aim(Vector3D
dir,Vector3D up){Vector3D x=_g.Cross(dir);double s=x.Length(),c=Vector3D.Dot(_g,dir),ang=Math.Atan2(s,c);Vector3D w=s>1e-6?x/s*Rate(ang):c<0?_A*Rate(Math.PI):Vector3D.Zero;
if(up!=Vector3D.Zero&&ang<0.8){Vector3D p=Perp(up,_g);w+=_g*Rate(Math.Atan2(Vector3D.Dot(_A.Cross(p),_g),Vector3D.Dot(_A,p)));}if(w.Length()<0.001)w=_g*((long)_a
%2==0?0.001:-0.001);w*=AttitudeSign;float gx=(float)Vector3D.Dot(w,_L[0]),gy=(float)Vector3D.Dot(w,_L[2]),gz=(float)Vector3D.Dot(w,_L[4]);if(Math.Abs(gx-_bd)
<0.0005f&&Math.Abs(gy-_b4)<0.0005f&&Math.Abs(gz-_b5)<0.0005f)return;_bd=gx;_b4=gy;_b5=gz;for(int i=0;i<_H.Count;i++){var g=_H[i];if(!Ok(g))continue;Vector3D
l=Vector3D.TransformNormal(w,MatrixD.Transpose(g.WorldMatrix));g.Pitch=(float)l.X;g.Yaw=(float)l.Y;g.Roll=(float)l.Z;g.GyroOverride=true;}}static double Rate(double
ang){return MathHelper.Clamp(ang*1.5,-0.7,0.7);}static Vector3D Perp(Vector3D v,Vector3D unit){Vector3D r=v-unit*Vector3D.Dot(v,unit);return r.LengthSquared()>1e-8
?Vector3D.Normalize(r):Vector3D.CalculatePerpendicularVector(unit);}enum Ph{Go,In,Work,Out,Exit}const double BallIn=0.171,BallR=1.3;const double WelderHalf=1.5;const double
Lift=3;class Need{public string Part;public int Count;}IMyBroadcastListener _b0,_b1;class Feed{public MatrixD Grid;public string[]F;public double T=-99,FreeT;
public bool New,Shift,Mine,Free,Job;}readonly Feed _bi=new Feed(),_G=new Feed();bool _i;bool _au;bool _bh;Vector3D _aS;int _b6=-1;double _bF;
double _aT,_b7,_ba;bool _r,_P;bool _aQ,_bj;string _e="",_Z="",_bG="";double _F=-99,_ax,_Y;MatrixD _S;Vector3D _ab;
Vector3I _b8,_b9,_bk,_aV;int _bl,_az,_v=-1,_aW,_bm;double _ca,_aA;bool _aB;bool _cb,_av=true;double _cc=-99;readonly List<Need>
_s=new List<Need>(),_bn=new List<Need>();Ph _u;int _z=-1,_at;int _am=-1,_cd;Vector3I _ce;Vector3I _ad,_T;Vector3D _B;double
_aw,_bH,_aC,_bI,_R,_cf=-99,_a9;int _bJ,_bK,_bL;bool HasJob{get{return _P&&_av&&_v>=0&&!Left&&_a-_F<5;}}bool Left{
get{return _v==_am&&_aV==_ce;}}void ListenJob(){CargoPlanTick();SupplyListen();Take(_b0,_bi,false);Take(_b1,_G,true);Choose();var j=_i?_G:_bi;if(j.New)
Apply(j);if(_i){_ab=_t;_Y=_X+Clearance;if(_P&&_a>_F)_S.Translation+=PointV(_S.Translation)*_I;}}void Take(IMyBroadcastListener from,
Feed j,bool ship){while(from.HasPendingMessage){var m=from.AcceptMessage();if(!(m.Data is MyTuple<MatrixD,string>))continue;var d=(MyTuple<MatrixD,string>)m.Data;
var f=d.Item2.Split('|');if(f.Length<(ship?11:9)||f[0]!="W1"||ship&&f[10]!=_M.ToString())continue;if(!ship){if(supplyHost!=0&&supplyHost!=m.Source&&_a-_bi.T<10)continue;supplyHost=m.Source;}j.Grid=d.Item1;j.F=f;j.T=_a;j.New=true;j.Shift=f.Length>9;j.Mine
=!j.Shift||f[9]==Me.EntityId.ToString();j.Job=f[7].Split(';').Length>6;bool free=j.Shift&&f[9]=="0"&&j.Job;if(free&&!j.Free)j.FreeT=_a;j.Free=free;if(ship)continue;
var real=f[5].Split(',');ReturnBounds(j.Grid,Cell(real,0),Cell(real,3));var b=f[6].Split(',');Vector3D lo=Vector3D.Transform((Vector3D)Cell(b,0)*2.5,j.Grid),hi=Vector3D.Transform((Vector3D)Cell(b,3)*2.5,j.Grid);_aS=(lo+hi)/2;_aT=Vector3D.Distance(lo,
hi)/2+2.2+Lift+6;_bh=true;}}void Choose(){if(recoveryActive)return;if(_b==St.Build&&(GoMustClearSite()||_u!=Ph.Go||_aQ||siteLane&&_bh&&Vector3D.Distance(_k,_aS)<_aT+4))return;bool heard=_a-_G.T<5;bool want=heard&&_G.Job&&(_G.Mine
||_G.Free&&(_b!=St.Build||_a-_G.FreeT>5));if(want)_b7=_a;bool fix=_r&&(want||_i&&_a-_b7<10&&(!heard||_G.Mine||_G.Free));if(fix==_i)
return;_i=fix;Save();Log(fix?"NAPRAWA statku":"koniec naprawy");_z=_am=_v=-1;_s.Clear();_bn.Clear();cargoPlanText=null;_ax=_ba=_a;var j=fix?_G:_bi;_P
=j.F!=null;_F=j.T;if(_P)Apply(j);if(!fix){_ab=_aS;_Y=_aT;}if(!fix&&_b==St.Build&&_e.Length==0&&_a-_bi.T>5)_e="naprawione";}void Apply(Feed
j){var f=j.F;j.New=false;_S=j.Grid;_F=j.T;_P=true;_cb=j.Shift;_av=j.Mine;_bl=int.Parse(f[1]);_az=int.Parse(f[2]);_aB=f[3]=="1";_Z=f[4];
var b=f[5].Split(',');_b8=Cell(b,0);_b9=Cell(b,3);if(!_i){_ab=_aS;_Y=_aT;}b=f[7].Split(';');int was=_v;_s.Clear();if(b.Length<7)_v=-1;else{
_v=int.Parse(b[0]);_bk=Cell(b[1].Split(','),0);_aV=Cell(b[2].Split(','),0);_aW=int.Parse(b[3]);_bm=int.Parse(b[4]);_bG=b[5];Parts(b[6],_s);
_ca=b.Length>7?int.Parse(b[7])/10.0:0;}if(_v!=was){_am=-1;if(_r||_b==St.Build)Log("ZLECENIE: "+was+" -> "+_v+" "+_bG+" | "+CargoVolumeNote());}ReadCargoPlan(f[8]);}static Vector3I
Cell(string[]f,int i){return new Vector3I(int.Parse(f[i]),int.Parse(f[i+1]),int.Parse(f[i+2]));}static void Parts(string s,List<Need>to){var f=s.Split(',');for(int
i=0;i<f.Length;i++){int k=f[i].IndexOf('*');if(k>0)to.Add(new Need{Part=f[i].Substring(0,k),Count=int.Parse(f[i].Substring(k+1))});}}Vector3D At(Vector3I c){return
Vector3D.Transform((Vector3D)c*2.5,_S);}bool Welder(){for(int i=0;i<_p.Count;i++)if(Ok(_p[i]))return true;return false;}const string OtherBuilds="buduje inny dron, czekam na kolej",
OtherFixes="czekam na kolej do naprawy";void AskTurn(){if(!_cb||!_r||_aB||_i&&!_G.Job||_b==St.Home||_b==St.Dock||_b==St.Docked&&_D<WorkCharge
||_a-_cc<5)return;_cc=_a;Say(_i,-1,10);}string Blocked(){if(_i)return!_P||_a-_F>10?"nie slysze statku do naprawy":_Z.Length>0?"naprawa czeka: "
+_Z:!_av?OtherFixes:!HasJob?"statek nie daje bloku":null;bool duty=_a-_G.T<30;if(duty&&!_bh)return"dyzur, nie ma nic do naprawy";if(!_P||_a
-_F>10)return"nie slysze stacji budowy";if(_aB&&duty)return"dyzur: BUDOWA GOTOWA, nie ma nic do naprawy";if(_aB){_r=false;Save();return"BUDOWA GOTOWA";
}if(!_av)return OtherBuilds;if(!HasJob)return"stacja nie daje bloku"+(_Z.Length>0?": "+_Z:"");double d=Vector3D.Distance(_ab,_t),min=_Y+_X
+Clearance+15;if(d<min)return"stacja za blisko bazy: "+d.ToString("0")+" m, trzeba "+min.ToString("0")+" m";return null;}void Phase(Ph p){outTargetSet=false;if(p==Ph.In&&!_i){siteLane=true;DepartureClear();ReturnReset();}_u=p;_aw=_a;if(p!=Ph.Work)
Weld(false);Save();}void Weld(bool on){for(int i=0;i<_p.Count;i++)if(Ok(_p[i])&&_p[i].Enabled!=on)_p[i].Enabled=on;}void Report(int block,
int what,bool again=false){if(again&&_a-_cf<1)return;if(!again)_at++;_cf=_a;Say(_i,block,what);}void Say(bool ship,int block,int what){if(ship)IGC.SendBroadcastMessage(DockChannel+".fixed",new MyTuple<long,int,int,int>(_M,block,what,_at));else IGC.SendBroadcastMessage(Channel+".weld",new MyTuple<int,int,int>(block,what,_at));}Vector3D
MassFor(Vector3D t,Vector3D f,Vector3D up){Vector3D c=Vector3D.Zero;for(int i=0;i<_p.Count;i++)if(Ok(_p[i])){c=_p[i].GetPosition()+_p[i].WorldMatrix.Forward
*(WelderHalf-BallIn)-_k;break;}return t-f*Vector3D.Dot(c,_g)-up*Vector3D.Dot(c,_A)-f.Cross(up)*Vector3D.Dot(c,_g.Cross(_A));}void Build(){if(_u==Ph.Exit){SiteExitTick();return;}Vector3D sv=_i?PointV(_k)
:Vector3D.Zero;if(_aQ){if(_a9==0){_B=_g;_a9=1;_cg=_k;}Aim(_B,Vector3D.Zero);_ay=LaneTau;Vector3D gone=_k-_cg,drift=gone-_B*Vector3D.Dot(gone,_B);
Drive(_B*Math.Min(2,0.3+0.2*(_a-_aw))-drift*0.8+sv-_m);if(gone.Length()>BuildDepartureMax-0.5||_P&&Vector3D.Distance(_k,_ab)>_Y){_aQ=false;_a9=0;if(!_r&&_e.Length
==0)_e="po rekompilacji";Phase(Ph.Go);}return;}if(!_P){_o=true;Aim(_g,Vector3D.Zero);Drive(sv-_m);if(_e.Length>0){_c=_e;Enter(St.Home);}return;
}if(_w.Count==0||_a-_ak>20){_ak=_a;Inventories();}if(_e.Length==0&&!_av&&!(_i&&_G.Free)&&_a-_F<5)_e=_i?OtherFixes:OtherBuilds;if(_i){
bool close=Vector3D.Distance(_k,_t)<_Y;bool ok=close?Fresh&&_a4&&_ag.Length()<0.02:Steady;if(ok)_ba=_a;if(_e.Length==0){if(_v<0&&_Z.Length
>0)_e="naprawa czeka: "+_Z;else if(!Fresh||_a-_F>5){if(close||_a-_F>20)_e="nie slysze statku do naprawy";}else if(_a-_ba>(close?3:90))_e=
"statek nie stoi dla drona";}if(_u==Ph.Go&&!ok&&!close&&_e.Length==0){_o=true;Aim(_g,Vector3D.Zero);Drive(sv-_m);return;}}if(!_i&&_a-_F>5&&_e.Length==0){_o=true;_c="CZEKAM NA SYGNAL STACJI";Weld(false);Drive(-_m);return;}if(_u==Ph.Go){if(_e.Length==
0&&_aB)_e="BUDOWA GOTOWA";if(_e.Length==0&&!_r)_e="po rekompilacji";if(HasJob)_ax=_a;else if(_i&&_e.Length==0&&_a-_ax>20)_e="naprawione";if(_e.Length==0&&HasJob&&(!Enough()||supplyWorkShortage)){if(!SupplyBeforeReturn())return;_e=RefillReason();}else if(HasJob&&Enough())SupplyCancel();if(_e.Length>0){if(BeginSiteExit(true))return;_c=_e;_e="";
Enter(St.Home);return;}if(!HasJob&&!GoMustClearSite()){_o=true;Aim(_g,Vector3D.Zero);Drive(sv-_m);return;}if(siteLane&&_aV!=_T&&BeginSiteExit(false))return;if(!GoMustClearSite()&&HasJob&&(_v!=_z||_bk!=_ad||_aV!=_T)){_z=_v;_aA=_ca;
_ad=_bk;_T=_aV;_aw=_a;Vector3D f0=Vector3D.TransformNormal((Vector3D)_T,_S),best=Vector3D.Zero;double most=-9;for(int k=0;k<6;k++){Vector3D
a=k<2?_S.Right:k<4?_S.Up:_S.Forward;if(k%2==1)a=-a;if(Math.Abs(Vector3D.Dot(a,f0))>0.5)continue;double z=Vector3D.Dot(a,_A);if(z>most){most=z;best=a;}}_B
=best;}}Vector3D f=Vector3D.TransformNormal((Vector3D)_T,_S);Vector3D face=At(_ad)+f*1.25;Vector3D goal=MassFor(face+f*(WeldGap+BallIn-_R),f,_B);
Vector3D far=(Vector3D)_T;Vector3I end=far.X+far.Y+far.Z>0?_b9:_b8;double top=Vector3D.Dot((Vector3D)(end-_ad),far)*2.5;Vector3D x=_k-goal;double d=Vector3D.Dot(x,
f);Vector3D lat=x-f*d,side=lat*-0.8;double off=lat.Length(),l=side.Length();if(l>1.5)side*=1.5/l;bool straight=Vector3D.Dot(_g,f)>0.998&&Vector3D.Dot(_A,_B)>0.998;
_bo=Vector3D.TransformNormal(x,MatrixD.Transpose(_S));_ch=d;_ci=off;_cj=f;bool open=top<=0&&_aA==0;if(_u!=Ph.Go)_ay=LaneTau;switch(_u){case
Ph.Go:_R=0;if(!_i){BuildApproach(goal,f,sv,top);break;}if(siteLane&&Vector3D.Dot(_g,f)>0.99&&d>top+Lift-0.2&&Math.Abs(Vector3D.Dot(_m-sv,f))<0.3&&Vector3D.Distance(_k,_ab)<_Y+6){_ay=LaneTau;Aim(f,_B);double h=top+Lift-d;double v0=Math.Min(6,Math.Sqrt(2
*0.35*_W*off));if(off>1)side=lat*(-v0/off);Drive(side+f*MathHelper.Clamp(h*0.4,-3,1.5)+sv-_m);if(off<0.3&&straight&&(_m-sv).Length()<0.3&&d<top+Lift+40)Phase(Ph.In);break;}Vector3D o
=goal-_ab;double b=Vector3D.Dot(o,f),R=_Y+4,q=b*b-o.LengthSquared()+R*R;Vector3D start=goal+f*Math.Max(top+Lift,q>0?-b+Math.Sqrt(q):0);GoTo(start,sv);Aim(f,
_B);if(Vector3D.Distance(_k,start)<1.5&&(_m-sv).Length()<0.5&&straight)Phase(Ph.In);break;case Ph.In:if(_e.Length>0||HasJob&&(_v!=_z||_aV!=_T||_bk
!=_ad)){Phase(Ph.Out);break;}if(_a-_aw>150){_c="nie moge podejsc do bloku";Leave(3);break;}Aim(f,_B);bool lined=straight&&off<(open?0.3:0.05+0.05*Math.Max(0,
d-2));double want=lined?-Math.Min(CorridorSpeed>0?CorridorSpeed:double.MaxValue,Math.Sqrt(2*Math.Min(0.8,0.3*_W)*Math.Max(0,d-0.5))+Math.Max(0,Math.Min(0.25,d*0.8))):0;if(d<0)want=-d*0.5;Drive(f
*want+side+sv-_m);if(d>-0.08&&d<0.12&&off<(open?0.1:0.05)&&straight&&(_m-sv).Length()<0.15){Phase(Ph.Work);_bH=_aC=_a;_bI=-1;_bJ=Stock();_bK=_bm;
_bL=Sum(_s);Report(_z,1);Weld(true);}break;case Ph.Work:Aim(f,_B);Drive(f*(_aA>0?MathHelper.Clamp(-d,-0.4,0.4):MathHelper.Clamp(-d*0.6,-0.15,0.15))
+side+sv-_m);Weld(true);Report(_z,1,true);if(_e.Length>0){Phase(Ph.Out);break;}Work();break;case Ph.Out:RetractAndBrake(f,side,sv,d,top);break;}}Vector3D _cg;void Work(){int have=Stock(),need=Sum(_s);
bool same=HasJob&&_v==_z;if(have!=_bJ||same&&(_bm!=_bK||need!=_bL)){_bJ=have;if(same){_bK=_bm;_bL=need;}_aC=_a;}if(!same)
{if(_v>=0&&_a-_bH>5)Phase(Ph.Out);return;}if(_aW==3){Leave(2);return;}if(_aW==0){if(_a-_bH>12)Leave(3);return;}if(_bI<0){_bI=_a;if(_aC
<_a)_aC=_a;}if(_aW==2&&_R<_aA){_R=Math.Min(_aA,_R+0.4*_I);_aC=_a;}double idle=_a-_aC;if(_aW==1){if(idle<WeldSettle+PlateTime*
need)return;for(int i=0;i<_s.Count;i++)if(Have(_s[i].Part)==0){if(_i)_e=RefillReason();else{supplyWorkShortage=true;Phase(Ph.Out);}return;}Leave(2);return;}if(idle<5)return;bool some=_s.Count==0;for
(int i=0;i<_s.Count&&!some;i++)some=Have(_s[i].Part)>0;if(!some){if(_i)_e=RefillReason();else{supplyWorkShortage=true;Phase(Ph.Out);}return;}if(_aA==0)_R=Math.Min(WeldGap-0.05,_R+0.1*_I);if
(idle>12)Leave(3);}void Remind(){if(_am<0||!Left||_a-_F>3){_bM=0;return;}Report(_am,_cd,true);_bM+=_I;if(_bM>15)_am=-1;}double
_bM;void Leave(int what){Report(_z,what);_am=_z;_ce=_T;_cd=what;Phase(Ph.Out);}readonly List<IMyInventory>_w=new List<IMyInventory>(),
_K=new List<IMyInventory>();readonly List<IMyTerminalBlock>_bN=new List<IMyTerminalBlock>();readonly List<MyInventoryItem>_h=new List<MyInventoryItem>();
readonly Dictionary<string,int>_ae=new Dictionary<string,int>();IMyInventory _x;double _ak=-99,_bb,_ck=-99,_cl;string _aX="";static MyItemType
Item(string part){return MyItemType.MakeComponent(part);}int Have(string part){int n=0;for(int i=0;i<_w.Count;i++)n+=(int)_w[i].GetItemAmount(Item(part));return
n;}int Stock(){int n=0;for(int i=0;i<_w.Count;i++){_h.Clear();_w[i].GetItems(_h);for(int j=0;j<_h.Count;j++)if(_h[j].Type.TypeId.EndsWith("_Component"))
n+=(int)_h[j].Amount;}return n;}static int Sum(List<Need>a){int n=0;for(int i=0;i<a.Count;i++)n+=a[i].Count;return n;}bool Enough(){if(_s.Count==0)return true;
if(Have(_s[0].Part)==0)return false;double kg=0,m3=0;bool all=true;_ae.Clear();for(int i=0;i<_s.Count;i++){Add(_s[i],_s[i].Count,ref kg,ref m3);if(Have(_s[i].Part)
<_ae[_s[i].Part])all=false;}return all||Cargo()>0.85&&(kg>CargoMassLimit||m3>Room);}void Add(Need n,int count,ref double kg,ref double m3){int w;_ae.TryGetValue(n.Part,
out w);_ae[n.Part]=w+count;var f=Item(n.Part).GetItemInfo();kg+=count*f.Mass;m3+=count*f.Volume;}double Room{get{return _x!=null?(double)_x.MaxVolume
:0;}}double Cargo(){double kg=0;for(int i=0;i<_w.Count;i++)kg+=(double)_w[i].CurrentMass;return Math.Max(kg/CargoMassLimit,_x!=null&&Room>0?(double)_x.CurrentVolume
/Room:1);}void Inventories(){_w.Clear();_K.Clear();_aD.Clear();_bp.Clear();_x=null;var other=Attached?_d.OtherConnector:null;GridTerminalSystem.GetBlocks(_bN);
for(int i=0;i<_bN.Count;i++){var b=_bN[i];if(!Ok(b)||b.InventoryCount==0)continue;if(b.CubeGrid==Me.CubeGrid){if(!(b is IMyCargoContainer||b is IMyShipWelder||
b is IMyShipConnector))continue;var v=b.GetInventory(0);_w.Add(v);if(b is IMyCargoContainer&&(_x==null||v.MaxVolume>_x.MaxVolume))_x=v;}else if(other!=
null&&b.IsSameConstructAs(other)){if(b is IMyCargoContainer)_aD.Add(b.GetInventory(0));if(b is IMyCargoContainer||b is IMyShipConnector)_K.Insert(0,b.GetInventory(0));
else if(b is IMyAssembler){_K.Add(((IMyAssembler)b).OutputInventory);_bp.Add((IMyAssembler)b);}}}}bool _al,_bc,_cm;double _bf;readonly List<IMyInventory>
_aD=new List<IMyInventory>();static bool Junk(MyInventoryItem it){return it.Type.SubtypeId=="Scrap";}bool Scrap(){if(_a-_ak>20){_ak=_a;Inventories();}_al
=false;for(int i=0;i<_w.Count;i++){_h.Clear();_w[i].GetItems(_h);for(int k=0;k<_h.Count;k++){if(!Junk(_h[k]))continue;for(int j=0;j<_aD.Count
&&ScrapToBase;j++)if(_aD[j].CanItemsBeAdded(_h[k].Amount,_h[k].Type)&&_w[i].CanTransferItemTo(_aD[j],_h[k].Type)&&_w[i].TransferItemTo(_aD[j],
_h[k]))return true;_al=true;}}if(_al)Log(ScrapToBase?"ZLOM: baza nie ma miejsca, wyrzuce w locie":"ZLOM: wyrzuce w locie");return false;}bool Dump(){if(_cm
||!Ok(_d)||_x==null){_al=false;return false;}if(_a-_U>120){_cm=true;_al=false;_d.ThrowOut=false;_U=_a;Log("ZLOM: nie moge wyrzucic, oproznij spawarke recznie");
return false;}_o=true;_c="wyrzuca zlom";if(!Fresh){if(_d.ThrowOut)_d.ThrowOut=false;Lost();return true;}double far=_X+55;Vector3D u=Vector3D.Normalize(_aM),
s=_aS-_t;if(_bh&&s.Length()>1){double d=s.Length();s/=d;u=Math.Sqrt(d*d+far*far)-_aT>55?Perp(u,s):-s;}Vector3D q=_t+u*far,qv=PointV(_t);GoTo(q,qv);
Aim(u,Vector3D.Zero);bool there=Vector3D.Distance(_k,q)<3&&Vector3D.Dot(_g,u)>0.99&&(_m-qv).Length()<0.5;if(!there){if(_d.ThrowOut)_d.ThrowOut=false;return true;
}if(_a<_bf)return true;_bf=_a+0.5;var c=_d.GetInventory(0);bool any=false,good=true;_h.Clear();c.GetItems(_h);for(int i=0;i<_h.Count;i++)if
(Junk(_h[i]))any=true;else if(!c.TransferItemTo(_x,_h[i]))good=false;for(int i=0;i<_w.Count;i++){if(_w[i]==c)continue;_h.Clear();_w[i].GetItems(_h);
for(int k=0;k<_h.Count;k++)if(Junk(_h[k])){any=true;_w[i].TransferItemTo(c,_h[k]);}}if(_d.ThrowOut!=(any&&good))_d.ThrowOut=any&&good;if(any)return
true;_al=false;_c="";_U=_a;Log("ZLOM wyrzucony");return false;}bool _bg;double _bD;void Load(){if(_a-_ak>20||_x==null){_ak=_a;Inventories();
}if(_e.Length>0)_e="";string no=Blocked();if(no!=null){_c=no;_bb=_a;return;}if(_x==null){_c="brak kontenera";return;}if(!Welder()){_c="uszkodzona spawarka";
return;}if(cargoPendingRows!=null&&!manifestReady){_c="ODBIERAM PLAN ZALADUNKU";return;}if(!CargoManifest())return;var must=new List<Need>();foreach(var w in _ae)must.Add(new Need{Part=w.Key,Count=w.Value});if(CargoUnload())return;bool ok=true;for(int i=0;i<must.Count;i++)if(Have(must[i].Part)<must[i].Count)ok=false;if(_a-_ck>2)_cl=_a;_ck=_a;bool path
=true,late=_i&&ok&&_a-_cl>12,order=OrderParts&&_a-_cn>3;if(order)_aE="";_aX="";foreach(var w in _ae){int lack=w.Value-Have(w.Key);if(late||lack<=0)continue;
var type=Item(w.Key);int stock=0;for(int j=0;j<_K.Count;j++){int there=(int)_K[j].GetItemAmount(type);if(there<=0)continue;stock+=there;if(!_K[j].CanTransferItemTo(_x,
type)){path=false;continue;}var item=_K[j].FindItem(type);if(item.HasValue&&_K[j].TransferItemTo(_x,item.Value,Math.Min(lack,(int)item.Value.Amount))){_bg
=true;_bb=_a;_c="laduje komponenty";return;}}if(order&&lack>stock)Order(w.Key,lack-stock);}if(order)_cn=_a;for(int i=0;i<must.Count;i++){int lack=must[i].Count
-Have(must[i].Part);if(lack>0){_aX+=(_aX.Length>0?", ":"")+must[i].Part+" "+lack;}}if(ok||!_i||_v!=_b6){_b6=_v;_bF=_a;}else if(_a-_bF
>(_aE.Length>0?300:60)){_bF=_a;_at++;Say(true,_v,4);Log("NAPRAWA odlozona, brakuje: "+_aX);}if(!ok){_co=_a;_c=(path?"baza nie ma: ":"przenosnik nie przepuszcza: ")
+_aX+(path?_aE:"");return;}if(!late&&_a-_bb<2){_c="laduje komponenty";return;}string bad=NotReady();if(bad==null&&_D<WorkCharge)bad="bateria sie laduje";
if(bad!=null){_c=bad;return;}if(!CargoDepartureReady())return;_c="";_y=true;}readonly List<IMyAssembler>_bp=new List<IMyAssembler>();readonly List<MyProductionItem>_aF=new List<MyProductionItem>();
double _cn=-99;string _aE="";void Order(string part,int count){IMyAssembler best=null;MyDefinitionId id=new MyDefinitionId();int least=0;bool busy=false;for
(int k=0;k<2&&best==null;k++){if(!MyDefinitionId.TryParse("MyObjectBuilder_BlueprintDefinition/"+part+(k==1?"Component":""),out id))continue;for(int i=0;i<_bp.Count;
i++){var a=_bp[i];if(!Ok(a)||a.Mode!=MyAssemblerMode.Assembly||!a.CanUseBlueprint(id))continue;a.GetQueue(_aF);for(int j=0;j<_aF.Count;j++)if(_aF[j].BlueprintId
==id){count-=(int)Math.Ceiling((double)_aF[j].Amount);busy|=a.IsProducing;}if(!a.IsWorking||a.Repeating||a.CooperativeMode||a.CustomName.Contains("Ignore"))continue;
if(best==null||_aF.Count<least){best=a;least=_aF.Count;}}}if(count>0&&best!=null){best.AddQueueItem(id,(MyFixedPoint)count);Log("ZLECAM "+part+" "+count+" w "
+best.CustomName);busy=true;}string s=count>0&&best==null?", nie ma wolnej montowni do "+part:busy?", zlecone montowni":", montownia stoi (brak sztabek albo pradu?)";
if(_aE.Length==0||_aE==", zlecone montowni")_aE=s;}void Fill(List<Need>list,ref double kg,ref double m3){for(int i=0;i<list.Count&&!_bj;i++){var f=Item(list[i].Part).GetItemInfo();
int n=list[i].Count;int fit=(int)Math.Min(n,Math.Min((CargoMassLimit-kg)/f.Mass,(Room-m3)/f.Volume));if(fit<n)_bj=true;if(fit>0)Add(list[i],fit,ref kg,ref m3);}}void
Charge(){int full=-1;for(int i=0;i<_j.Count;i++)if(Ok(_j[i])&&_j[i].Enabled&&(full<0||Level(_j[i])>Level(_j[full])+(_j[full].ChargeMode==ChargeMode.Auto
?0.1:0)))full=i;for(int i=0;i<_j.Count;i++){if(!Ok(_j[i]))continue;var m=i!=full&&!_y&&Level(_j[i])<0.99?ChargeMode.Recharge:ChargeMode.Auto;if(_j[i].ChargeMode
!=m)_j[i].ChargeMode=m;}}static double Level(IMyBatteryBlock b){return b.MaxStoredPower>0?b.CurrentStoredPower/b.MaxStoredPower:0;}const string LogHead="=== DZIENNIK DRONA ===";
const int LogLines=80;readonly List<string>_aG=new List<string>();string _bO="",_bq="";bool _bP;double _cp=-99,_aY=-1,_bQ;Vector3D _bo,
_cj,_aU;double _ch,_ci,_bE,_ay=Tau;void OpenLog(){string t=Me.CustomData??"";int i=t.IndexOf(LogHead);_bO=(i<0?t:t.Substring(0,i)).TrimEnd();
if(i<0)return;var f=t.Substring(i+LogHead.Length).Split('\n');for(int k=0;k<f.Length;k++)if(f[k].Trim().Length>0)_aG.Add(f[k].TrimEnd());}void Log(string s){_aG.Add(DateTime.Now.ToString("HH:mm:ss ")
+s);if(_aG.Count>LogLines)_aG.RemoveRange(0,_aG.Count-LogLines);_bP=true;}void WriteLog(){_cp=_a;_bP=false;Me.CustomData=(_bO.Length>0?_bO+"\n\n"
:"")+LogHead+"\n"+string.Join("\n",_aG);}void Note(string argument){if(!string.IsNullOrWhiteSpace(argument))Log("KOMENDA "+argument.Trim());string key=_b+(_b==
St.Build?" "+_u+_z:"")+" ";for(int i=0;i<_c.Length;i++)if(!char.IsDigit(_c[i]))key+=_c[i];if(_b==St.Docked&&_c=="laduje komponenty"&&_bq.StartsWith("Docked"))
key=_bq;if(key!=_bq){_bq=key;Log(Where());_aY=-1;}bool still=Flying&&_b!=St.Wait&&!(_b==St.Build&&_u==Ph.Work)&&_m.Length()<0.15;if(!still)_aY
=-1;else if(_aY<0){_aY=_a;_bQ=_a+10;}else if(_a>_bQ){_bQ=_a+30;Log("STOI od "+(_a-_aY).ToString("0")+" s: "+Where());}if(_bP
&&_a-_cp>5)WriteLog();}string Where(){string s=_b+(_c.Length>0?" ("+_c+")":"")+(_o?" czeka":"");double push=0;for(int k=0;k<6;k++)push=Math.Max(push,_a1[k]);
if(_b==St.Build){s+=" "+_u+" blok "+_z+" "+(_z==_v?_bG:"")+" komorka "+_ad.X+","+_ad.Y+","+_ad.Z+" strona "+_T.X+","+_T.Y+","+
_T.Z;if(_z>=0||_u==Ph.Exit)s+=" | do celu "+F(_ch)+" w bok "+F(_ci)+" m (osie stacji "+F(_bo.X)+" "+F(_bo.Y)+" "+F(_bo.Z)+") kat "+Deg(_g,_cj)+" obrot "
+Deg(_A,_B);s+=" | sygnal stacji "+(_a-_F).ToString("0")+" s temu";}if(Flying)s+=" | v "+F(_m.Length())+" chce "+F(_aU.Length())+" m/s ciag "+(push*100).ToString("0")
+"% masa "+(_V/1000).ToString("0.0")+" t acc "+F(_W)+" silniki "+_ar+"/"+_ap+" gyro "+_af;return s;}static string F(double x){return x.ToString("0.00");
}static string Deg(Vector3D a,Vector3D b){return(Math.Acos(MathHelper.Clamp(Vector3D.Dot(a,b),-1,1))*180/Math.PI).ToString("0.0");}void Tell(){string name=recoveryActive?"ODKLINOWANIE":_b==St.Build&&_u==Ph.Exit?"WYLOT Z BUDOWY":_i&&
_b==St.Build?"NAPRAWIA":Names[(int)_b];var sb=new StringBuilder("WELDER DRONE 1.8.2\n");sb.Append(name);if(_c.Length>0)sb.Append(" (").Append(_c).Append(')');sb.Append("\nBateria ").Append((_D
*100).ToString("0")).Append("%  masa ").Append((_V/1000).ToString("0.0")).Append(" t");if(_Q)sb.Append("\nDo portu ").Append(Vector3D.Distance(_k,_l.Translation).ToString("0")).Append(" m");
sb.Append(!Fresh?"\nBRAK SYGNALU PORTU: "+(_a-_a5<15?_by:(_b==St.Idle&&_M!=0&&!Attached?"moja baza milczy. Jesli to inna baza niz ostatnio albo ma nowy PB, daj mi dock. "
:"")+"Nic nie odbieram na "+DockChannel+". Sprawdz linie Port drona na panelu PB bazy, "+(Attached?"":"antene bazy, ")+"wlasciciela obu PB"):!Open?"\nPORT ZAJETY ALBO BEZ PRADU"
:Barred?"\nWYLOT Z PORTU ZASLONIETY":"");if(_b==St.Build&&_o)sb.Append("\nczeka na blok od stacji");if(_ao.Length>0)sb.Append("\nBRAKUJE: ").Append(_ao);
if(_r||_b==St.Build){if(_i)sb.Append("\nNaprawa bazy, uszkodzone bloki: ").Append(_bl);else if(_P)sb.Append("\nBudowa: stoi ").Append(_az-_bl).Append(" z ").Append(_az);
if(_b==St.Build&&_u!=Ph.Exit&&!recoveryActive)sb.Append("\n").Append(_u==Ph.Go?"leci do: ":_u==Ph.In?"podchodzi do: ":_u==Ph.Work?"spawa: ":"odsuwa sie, ").Append(_bG);sb.Append("\nPartia: ").Append(cargoBatchBlocks).Append(" blokow / ").Append((cargoBatchVolume*1000).ToString("0")).Append(" L");sb.Append("\nLadunek ").Append((Cargo()
*100).ToString("0")).Append('%');}if(navJamSince>=0&&!recoveryActive)sb.Append("\nBRAK POSTEPU ").Append(Math.Max(0,_a-navJamSince).ToString("0.0")).Append(" / ").Append(NoMotionSeconds.ToString("0")).Append(" s");sb.Append("\n\nKomendy: start kontynuuj wylot dock stop reset odblokuj\nCzas ").Append(Runtime.LastRunTimeMs.ToString("0.00")).Append(" ms, instr. ").Append(Runtime.CurrentInstructionCount);
_br=sb.ToString();try{Draw();}catch(Exception){_O=null;}string hud=!HudStatus&&_b!=St.Dead?"":"Dron: "+name+(_b==St.Dead?": "+_c:"")+(_b!=St.Docked&&_D
<0.1?" SOS MALO PRADU":"");for(int i=0;i<_C.Count;i++)if(Ok(_C[i])&&_C[i].HudText!=hud)_C[i].HudText=hud;}enum Mood{None,Work,Ready,Rest,Wait,Broken}
Mood _bR;int _cq;double _co=-99,_cr,_cs=-99;bool Broken{get{return _ao.Length>0||!Ok(_f)||!Ok(_d)||_af==0||_a2||_ar<_ap;}}Mood
Feel(){if(_b==St.Dead||Broken||!Welder())return Mood.Broken;bool wait;if(_b==St.Docked){bool easy=_c.Length==0||_c==OtherBuilds||_c==OtherFixes||_c.StartsWith("dyzur")
||_c=="laduje komponenty"||_c=="bateria sie laduje"&&_a0>0.0005;wait=_a-_co<4||(_r||_y)&&!easy;}else wait=Flying&&(_b==St.Wait?_c.Length>0:_o
||_N||_D<HomeCharge);if(wait)_cs=_a;else _cr=_a;if(_a-_cr>5||_bR==Mood.Wait&&_a-_cs<4)return Mood.Wait;return Flying?Mood.Work:_b==St.Docked
&&_aB?Mood.Ready:Mood.Rest;}void Light(Mood m){if(m==_bR&&_an.Count==_cq)return;_bR=m;_cq=_an.Count;for(int i=0;i<_an.Count;i++){var l=_an[i];
if(!Ok(l))continue;l.Enabled=StatusLights;if(!StatusLights)continue;l.Color=m==Mood.Broken?Red:m==Mood.Wait?Yellow:m==Mood.Rest?Blue:Green;l.BlinkIntervalSeconds
=m==Mood.Broken?0.5f:m==Mood.Wait?1.5f:m==Mood.Ready?3:0;l.BlinkLength=50;}}IMyTextSurface _O;string _ct="";double _cu=-99;bool _bS;static readonly Color
Green=new Color(50,220,90),Blue=new Color(60,160,255),Yellow=new Color(255,200,30),Red=new Color(255,50,40),Gray=new Color(130,130,130),Dark=new Color(45,45,45);
void Draw(){if(_O==null)return;bool broken=Broken;bool load=_b==St.Docked&&_a0>0.0005,leave=_b==St.Undock||_b==St.Dock&&_N;int sig=!Fresh?0:Open&&!Barred
?2:1;float built=_b==St.Build&&_az>0?(_az-_bl)/(float)_az:0;string pct=(_D*100).ToString("0")+"%",now=_b+pct+broken+_o+load+leave+sig+(_b==
St.Build?built.ToString("0.00")+(_u==Ph.Work):"");if(now==_ct&&_a-_cu<10)return;_ct=now;_cu=_a;_bS=!_bS;Vector2 size=_O.SurfaceSize,o=(_O.TextureSize
-size)/2;float w=size.X,h=size.Y;using(var f=_O.DrawFrame()){if(_bS)f.Add(new MySprite());float cy=o.Y+h*0.33f,u=Math.Min(h*0.5f,w*0.27f);if(_b==St.Dead)Alarm(f,
o.X+w*0.38f,cy,h*0.6f,Red);else{Color c=broken?Red:_b==St.Docked?Green:_b==St.Idle?Gray:_o?Yellow:Blue;float x=o.X+w*(_b==St.Docked?0.13f:0.38f)+u/2,mid=o.X
+w*0.25f;Box(f,"SquareSimple",o.X+w*0.05f,cy,w*0.07f,h*0.6f,Gray);Box(f,"SquareSimple",o.X+w*0.1f,cy,w*0.04f,h*0.2f,Gray);Box(f,"SquareSimple",x,cy,u,u,c);if(broken)
Alarm(f,x,cy,u*0.85f,Color.Black);else if(_b==St.Docked){Box(f,"SquareSimple",x-u*0.17f,cy+u*0.1f,u*0.14f,u*0.38f,Color.Black,-Math.PI/4);Box(f,"SquareSimple",x
+u*0.1f,cy,u*0.14f,u*0.68f,Color.Black,Math.PI/4);}if(_b==St.Docked){}else if(_b==St.Idle)Box(f,"SquareSimple",mid,cy,u*0.36f,u*0.36f,c);else if(_o){Box(f,"SquareSimple",
mid-u*0.14f,cy,u*0.15f,u*0.6f,c);Box(f,"SquareSimple",mid+u*0.14f,cy,u*0.15f,u*0.6f,c);}else if(_b==St.Build){float k=u*0.6f,done=k*built;Box(f,"SquareSimple",mid,
cy,k,k,Gray);if(done>1)Box(f,"SquareSimple",mid,cy+(k-done)/2,k,done,_u==Ph.Work?Yellow:Green);}else Box(f,"Triangle",mid,cy,u*0.8f,u*0.55f,c,leave?Math.PI/2:-Math.PI
/2);}float bx=o.X+w*0.85f,by=o.Y+h*0.6f,b=w*0.065f;for(int i=0;i<3;i++){float bh=h*(0.18f+0.16f*i);Box(f,"SquareSimple",bx+(i-1)*b*1.4f,by-bh/2,b,bh,sig==0?Gray:
sig==1?Yellow:Green);}if(sig==0){Box(f,"SquareSimple",bx,by-h*0.25f,b*0.8f,h*0.5f,Red,Math.PI/4);Box(f,"SquareSimple",bx,by-h*0.25f,b*0.8f,h*0.5f,Red,-Math.PI/4);
}float ty=o.Y+h*0.83f,th=h*0.28f,tw=w*0.45f,tx=o.X+w*0.03f,e=h*0.025f;Color q=_D>=ReadyCharge?Green:_D>=HomeCharge?Yellow:Red;Box(f,"SquareSimple",tx+tw
/2,ty,tw,th,Gray);Box(f,"SquareSimple",tx+tw+w*0.015f,ty,w*0.03f,th*0.45f,Gray);Box(f,"SquareSimple",tx+tw/2,ty,tw-2*e,th-2*e,Dark);float fill=(tw-4*e)*(float)MathHelper.Clamp(_D,
0,1);if(fill>1)Box(f,"SquareSimple",tx+2*e+fill/2,ty,fill,th-4*e,q);if(load)Box(f,"IconEnergy",tx+tw/2,ty,th*0.95f,th*0.95f,Color.White);Vector2 one=_O.MeasureStringInPixels(new
StringBuilder(pct),"White",1f);if(one.X>0&&one.Y>0){float sc=Math.Min(w*0.42f/one.X,h*0.38f/one.Y);f.Add(new MySprite(SpriteType.TEXT,pct,new Vector2(o.X+w*0.98f,
ty-one.Y*sc/2),null,q,"White",TextAlignment.RIGHT,sc));}}}void Alarm(MySpriteDrawFrame f,float x,float y,float size,Color c){Color ink=c==Color.Black?Yellow:Color.Black;
Box(f,"Triangle",x,y,size*1.1f,size,c);Box(f,"SquareSimple",x,y+size*0.05f,size*0.12f,size*0.32f,ink);Box(f,"SquareSimple",x,y+size*0.37f,size*0.12f,size*0.12f,ink);
}void Box(MySpriteDrawFrame f,string sprite,float x,float y,float w,float h,Color c,double rot=0){f.Add(new MySprite(SpriteType.TEXTURE,sprite,new Vector2(x,y),new
Vector2(w,h),c,null,TextAlignment.CENTER,(float)rot));}
bool siteLane, siteExitHome;
Vector3D siteExitDirection, siteExitUp, siteExitTarget;
Vector3D navJamPosition;
double siteExitRemaining, siteExitDemand, navJamSince = -1;
bool navObstacleHold;
bool BeginSiteExit(bool home)
{
if (_i || !siteLane || !_bh) return false;
if (Vector3D.Distance(_k, _aS) >= _aT + 4) { siteLane = false; return false; }
siteExitDirection = Vector3D.TransformNormal((Vector3D)_T, _S);
if (siteExitDirection.LengthSquared() < 0.5)
{
NavigationBlocked("brak kierunku wyjscia z budowy");
return true;
}
siteExitDirection = Vector3D.Normalize(siteExitDirection);
siteExitUp = _B;
DepartureBegin(siteExitDirection);
double length = Math.Min(DepartureRemaining(siteExitDirection), returnBoxKnown ? ReturnExitDistance(siteExitDirection) : BuildDepartureMax);
siteExitTarget = _k + siteExitDirection * length;
siteExitHome = home;
navJamSince = -1;
Phase(Ph.Exit);
Log("WYLOT Z BUDOWY po korytarzu " + _T + " / " + F(length) + " m / " + (home ? _e : "zmiana strony"));
SiteExitTick();
return true;
}
void SiteExitTick()
{
_o = false;
_ay = LaneTau;
Weld(false);
Vector3D error = siteExitTarget - _k;
siteExitRemaining = Vector3D.Dot(error, siteExitDirection);
Vector3D side = error - siteExitDirection * siteExitRemaining;
double lateral = side.Length();
_ch = siteExitRemaining; _ci = lateral; _cj = siteExitDirection;
_bo = Vector3D.TransformNormal(error, MatrixD.Transpose(_S));
Aim(siteExitDirection, siteExitUp);
if (error.Length() < 0.35 && _m.Length() < 0.3)
{
bool home = siteExitHome || _e.Length > 0;
siteLane = false;
Log("KONIEC WYCOFANIA / wyhamowal / " + (home ? "powrot do matki" : "nowa strona"));
if (home) { _c = _e; _e = ""; Enter(St.Home); }
else { _c = ""; _z = -1; _ax = _a; Phase(Ph.Go); Drive(-_m); }
return;
}
double brake = Math.Max(0.01, 0.35 * _W), lag = 1.0;
double speed = Math.Min(CorridorSpeed>0?CorridorSpeed:double.MaxValue, Math.Sqrt(brake * brake * lag * lag + 2 * brake * Math.Abs(siteExitRemaining)) - brake * lag);
if (siteExitRemaining < 0) speed = -Math.Min(1, speed);
bool lined = Vector3D.Dot(_g, siteExitDirection) > 0.995 && Vector3D.Dot(_A, siteExitUp) > 0.995 && lateral < 0.5;
if (!lined) speed = 0;
if (speed > 0)
{
double scan = Math.Max(5, Math.Max(ReturnHullRadius() * 2 + 2, _m.LengthSquared() / (2 * brake) + _m.Length() + 2));
Sight seen = SightPath(siteExitDirection, scan);
if (!SightPass(seen))
{
_o = true; _c = "WYLOT / " + (seen == Sight.Blocked ? "PRZESZKODA" : "CZEKAM NA SKAN") + " / " + sightNote;
ReturnDrive(Vector3D.Zero);
if (seen == Sight.Blocked || sightSpeed == 0) navObstacleHold = true;
return;
}
}
if (lateral > 0) side *= Math.Min(1, lateral * 0.8) / lateral;
_c = "wylot " + Vector3D.Distance(_k, departureOrigin).ToString("0.0") + " / 30 m razem";
Vector3D wanted = siteExitDirection * speed + side;
if (wanted.Length() > sightSpeed) wanted = Vector3D.Normalize(wanted) * sightSpeed;
siteExitDemand = wanted.Length();
Vector3D correction = wanted - _m;
double demand = correction.Length(), limit = Math.Max(0.01, _W * 0.8) * _ay;
if (demand > limit) correction *= limit / demand;
Drive(correction);
}
void NavigationJam()
{
bool obstacle = navObstacleHold; navObstacleHold = false;
if (recoveryActive) { navJamSince = -1; return; }
bool monitored = _b == St.Home || _b == St.Build && _u != Ph.Work;
Vector3D frame = (_b == St.Home || _i) && Fresh ? PointV(_k) : Vector3D.Zero;
double wanted = _b == St.Build && _u == Ph.Exit ? siteExitDemand : (_aU - frame).Length();
bool blocked = monitored && (obstacle || !_o && wanted > 0.15);
if (!blocked) { navJamSince = -1; return; }
if (navJamSince >= 0) navJamPosition += frame * _I;
if (navJamSince < 0 || Vector3D.Distance(_k, navJamPosition) > 0.2) { navJamSince = _a; navJamPosition = _k; }
else if (_a - navJamSince >= NoMotionSeconds)
{
Log("BRAK POSTEPU przez " + NoMotionSeconds.ToString("0") + " s / odklinowanie | " + Where());
BeginRecovery();
}
}
void NavigationBlocked(string reason)
{
RememberRecoveryIntent();
Log("PRZERWANY LOT: " + reason + " | " + Where());
_y = _r = false; _e = ""; _c = "ZABLOKOWANY: " + reason + "; wyprowadz recznie";
navJamSince = -1;
Enter(St.Dead);
WriteLog();
}
const double RecoveryProbeSpeed = 1, RecoveryExitSpeed = 2;
const double RecoveryProbeSeconds = NoMotionSeconds;
bool recoveryActive, recoveryHome, recoverySite;
bool recoveryWaiting;
int recoveryStage, recoveryTry;
double recoveryStageSince, recoveryProgressSince;
Vector3D recoveryForward, recoveryUp, recoveryOrigin, recoveryProgress, recoveryGoal;
const int RecoveryWays = 14;
readonly Vector3D[] recoveryDirections = new Vector3D[RecoveryWays];
readonly bool[] recoveryFailed = new bool[RecoveryWays];
readonly string[] recoverySightNotes = new string[RecoveryWays];
int recoveryScanIndex, recoveryBest;
double recoverySightAt, recoverySightSince;
Vector3D recoverySightPosition;
string recoveryBestNote = "";
St recoveryInterrupted = St.Idle;
bool recoveryKeepWork;
string recoveryReason = "";
void RememberRecoveryIntent()
{
bool home = Flying && (_b == St.Home || _b == St.Dock || _e.Length > 0);
recoveryInterrupted = home ? St.Home : _r && (_b == St.Build || _b == St.Wait || _b == St.Undock) ? St.Build : St.Idle;
recoveryKeepWork = _r && recoveryInterrupted != St.Idle;
recoveryReason = home ? (_e.Length > 0 ? _e : returnCause.Length > 0 ? returnCause : _c) : "";
}
void ManualRecovery()
{
if (recoveryActive) return;
if (Attached) { _c = "odblokuj: jestem polaczony z portem"; return; }
if (_ao.Length > 0 || !Ok(_f) || _af == 0 || _a2 || _W <= 0 || _D < SosCharge)
{ _c = "odblokuj: sprawdz naped, gyro, Remote Control i baterie"; return; }
if (_b != St.Dead) RememberRecoveryIntent();
_y = false; _r = recoveryKeepWork;
_e = recoveryInterrupted == St.Home ? recoveryReason : ""; _c = _e;
St next = recoveryInterrupted == St.Idle ? St.Wait : recoveryInterrupted;
if (_b != next) Enter(next);
Log("ODKLINOWANIE: po wyjsciu " + (next == St.Build ? "BUDOWA" : next == St.Home ? "POWROT / " + recoveryReason : "POSTOJ"));
BeginRecovery();
}
bool GoMustClearSite()
{
return !_i && !siteLane && _bh && _z >= 0 && Vector3D.Distance(_k, _aS) < _aT + 2;
}
void BeginRecovery()
{
if (Attached || _i) { NavigationBlocked("brak postepu przez " + NoMotionSeconds.ToString("0") + " s"); return; }
recoveryActive = true;
recoveryHome = _b == St.Home || _e.Length > 0;
if (recoveryHome && _e.Length == 0) _e = returnCause.Length > 0 ? returnCause : _c;
recoverySite = _bh && Vector3D.Distance(_k, _aS) < _aT + 10;
recoveryStageSince = _a; recoveryWaiting = false;
recoveryForward = _g; recoveryUp = _A;
recoveryTry = 0; recoveryStage = 0;
recoveryScanIndex = 0; recoveryBest = -1; recoverySightSince = _a;
for (int k = 0; k < RecoveryWays; k++) { recoveryFailed[k] = false; recoverySightNotes[k] = ""; }
SightSetup();
Vector3D prefer = siteLane ? Vector3D.TransformNormal((Vector3D)_T, _S) : -_aU;
if (prefer.LengthSquared() < 0.01) prefer = _g;
DepartureBegin(prefer);
for (int k = 0; k < 6; k++) recoveryDirections[k] = _L[k];
for (int k = 0; k < 5; k++) for (int j = k + 1; j < 6; j++)
if (Vector3D.Dot(recoveryDirections[j], prefer) > Vector3D.Dot(recoveryDirections[k], prefer))
{ Vector3D t = recoveryDirections[k]; recoveryDirections[k] = recoveryDirections[j]; recoveryDirections[j] = t; }
for (int k = 0; k < 8; k++)
{
Vector3D ahead = k < 4 ? _L[4] : _L[5];
Vector3D lean = k % 4 < 2 ? _L[0] : _L[2];
if (k % 2 == 1) lean = -lean;
recoveryDirections[6 + k] = Vector3D.Normalize(ahead + lean * 0.35);
}
navJamSince = -1;
Release(true);
if (Ok(_f)) _f.DampenersOverride = false;
Aim(recoveryForward, recoveryUp);
_c = "ODKLINOWANIE / HAMUJE";
Log("ODKLINOWANIE 1.8.2: KAMERY " + sightCameras.Count + " / SENSORY " + sightSensors.Count + "; ruch 1/2 m/s | " + Where());
RecoveryDrive(Vector3D.Zero);
WriteLog();
}
void RecoveryDrive(Vector3D wanted)
{
_ay = LaneTau;
double speed = wanted.Length();
double top = Math.Min(RecoveryExitSpeed, sightSpeed);
if (speed > top) wanted *= top / speed;
Vector3D correction = wanted - _m;
double demand = correction.Length(), limit = Math.Max(0.01, Math.Min(1, _W * 0.8)) * _ay;
if (demand > limit) correction *= limit / demand;
Drive(correction);
}
void RecoveryNext()
{
Log("ODKLINOWANIE: kierunek " + (recoveryTry + 1) + " bez postepu / przesuniecie " + F(Vector3D.Distance(_k, recoveryOrigin)) + " m");
recoveryFailed[recoveryTry] = true;
recoveryScanIndex = 0; recoveryBest = -1; recoverySightSince = _a;
recoveryStage = 0; recoveryStageSince = _a;
RecoveryDrive(Vector3D.Zero);
}
void RecoveryTick()
{
_o = false; Weld(false);
if (Attached) { _c = ""; Enter(St.Docked); return; }
if (_D < SosCharge) { NavigationBlocked("za malo pradu na odklinowanie"); return; }
Aim(recoveryForward, recoveryUp);
if (recoveryStage == 0 || recoveryStage == 3)
{
_c = "ODKLINOWANIE / HAMUJE";
RecoveryDrive(Vector3D.Zero);
if (_m.Length() > 0.08 || _a - recoveryStageSince < 0.5) return;
if (recoveryStage == 3)
{
bool home = recoveryHome || _e.Length > 0;
if (home && returnBoxKnown) siteExitDirection = recoveryDirections[recoveryTry];
recoveryActive = false; siteLane = false; _R = 0; navJamSince = -1; ReturnReset();
Log("ODKLINOWANIE: WOLNY / wyhamowal / " + (home ? "powrot" : _r ? "wznawiam budowe" : "postoj"));
if (home) { _c = _e; _e = ""; Enter(St.Home); }
else if (_r)
{
_c = "";
if (_b != St.Build) Enter(St.Build);
_z = -1; _ax = _a; Phase(Ph.Go); Drive(-_m);
}
else { _c = "odblokowany / postoj"; Enter(St.Idle); }
WriteLog(); return;
}
recoveryStage = 4;
}
if (recoveryStage == 4)
{
RecoveryDrive(Vector3D.Zero);
_c = (recoveryWaiting ? "CZEKAM NA DROGE / " : "") + "SKAN " + (recoveryScanIndex + 1) + "/" + RecoveryWays + " / KAM " + sightCameras.Count + " SENSOR " + sightSensors.Count;
int k = recoveryScanIndex++;
if (!recoveryFailed[k] && DepartureRemaining(recoveryDirections[k]) > 0.5)
{
Sight path = SightPath(recoveryDirections[k], RecoveryLookAhead());
string note = path + " / " + sightNote;
if (recoverySightNotes[k] != note) { Log("ODKLINOWANIE SKAN " + (k + 1) + ": " + note); recoverySightNotes[k] = note; }
if (SightPass(path) && recoveryBest < 0) { recoveryBest = k; recoveryBestNote = sightNote; }
}
if (recoveryScanIndex < RecoveryWays && !(recoveryScanIndex == 6 && recoveryBest >= 0)) return;
if (recoveryBest < 0)
{
recoveryWaiting = true;
if (_a - recoverySightSince < NoMotionSeconds) { recoveryScanIndex = 0; return; }
int failed = 0; for (int n = 0; n < RecoveryWays; n++) if (recoveryFailed[n]) failed++;
Log("ODKLINOWANIE: KAM " + sightCameras.Count + " SENSOR " + sightSensors.Count + ": " + (failed > 0 ? "widoczne drogi nie daly ruchu" : "nie znaleziono wolnej drogi") + "; ponawiam skan");
for (int n = 0; n < RecoveryWays; n++) recoveryFailed[n] = false;
recoveryScanIndex = 0; recoverySightSince = _a;
WriteLog(); return;
}
recoveryTry = recoveryBest; recoveryWaiting = false;
if (!SightPass(SightPath(recoveryDirections[recoveryTry], RecoveryLookAhead())))
{ recoveryScanIndex = 0; recoveryBest = -1; return; }
recoverySightAt = _a; recoverySightPosition = _k;
recoveryOrigin = recoveryProgress = _k;
recoveryStage = 1; recoveryStageSince = recoveryProgressSince = _a;
Log("ODKLINOWANIE: wybrany kierunek " + (recoveryTry + 1) + "/" + RecoveryWays + " / " + recoveryBestNote);
}
Vector3D dir = recoveryDirections[recoveryTry];
if (_a - recoverySightAt > 0.4 || Vector3D.Distance(_k, recoverySightPosition) > 0.2)
{
Sight path = SightPath(dir, RecoveryLookAhead());
if (!SightPass(path))
{
Log("ODKLINOWANIE: HAMUJE / " + sightNote);
if (path == Sight.Blocked) recoveryFailed[recoveryTry] = true;
recoveryStage = 0; recoveryStageSince = recoverySightSince = _a;
recoveryScanIndex = 0; recoveryBest = -1;
RecoveryDrive(Vector3D.Zero); return;
}
recoverySightAt = _a; recoverySightPosition = _k;
}
Vector3D delta = _k - recoveryOrigin;
double moved = Vector3D.Dot(delta, dir);
Vector3D lateral = delta - dir * moved;
if (Vector3D.Dot(_k - recoveryProgress, dir) > 0.15)
{ recoveryProgress = _k; recoveryProgressSince = _a; }
if (recoveryStage == 1)
{
_c = "ODKLINOWANIE / DROGA SPRAWDZONA / 1 m/s";
if (moved >= 0.45 && lateral.Length() < 0.35)
{
double length = recoverySite ? (returnBoxKnown ? Math.Max(3, ReturnExitDistance(dir)) : BuildDepartureMax) : 3;
length = Math.Min(length, DepartureRemaining(dir));
recoveryGoal = _k + dir * length;
recoveryStage = 2; recoveryProgress = _k; recoveryProgressSince = _a;
Log("ODKLINOWANIE: jest ruch " + F(moved) + " m / wylot " + F(length) + " m");
}
else if (_a - recoveryProgressSince >= RecoveryProbeSeconds) { RecoveryNext(); return; }
}
double budget = DepartureRemaining(dir), stopping = Math.Max(0.01, Math.Min(1, _W * 0.8));
if (budget < 0.15) { recoveryStage = 3; recoveryStageSince = _a; RecoveryDrive(Vector3D.Zero); return; }
double speed = Math.Min(RecoveryProbeSpeed, Math.Sqrt(stopping * stopping + 2 * stopping * budget) - stopping);
if (recoveryStage == 2)
{
double remaining = Vector3D.Dot(recoveryGoal - _k, dir);
_c = "ODKLINOWANIE / WYLOT " + Math.Max(0, remaining).ToString("0.0") + " m / max 2 m/s";
if (remaining < 0.15 && lateral.Length() < 0.35)
{ recoveryStage = 3; recoveryStageSince = _a; RecoveryDrive(Vector3D.Zero); return; }
if (_a - recoveryProgressSince >= RecoveryProbeSeconds) { RecoveryNext(); return; }
double brake = Math.Max(0.01, Math.Min(1, _W * 0.8));
speed = Math.Min(RecoveryExitSpeed, Math.Sqrt(brake * brake + 2 * brake * Math.Max(0, remaining)) - brake);
}
Vector3D side = -lateral * 0.5;
if (side.Length() > 0.15) side = Vector3D.Normalize(side) * 0.15;
RecoveryDrive(dir * speed + side);
}
double RecoveryLookAhead()
{
double speed = Math.Max(RecoveryExitSpeed, _m.Length());
double brake = Math.Max(0.01, Math.Min(1, _W * 0.8));
return Math.Max(3, speed * speed / (2 * brake) + speed + 1);
}
enum Sight { Unknown, Clear, Blocked, Limited }
double sightSpeed = double.MaxValue;
bool SightPass(Sight s) { return s == Sight.Clear || s == Sight.Limited; }
readonly List<IMyCameraBlock> sightCameras = new List<IMyCameraBlock>();
readonly List<IMySensorBlock> sightSensors = new List<IMySensorBlock>();
readonly List<MyDetectedEntityInfo> sightEntities = new List<MyDetectedEntityInfo>();
string sightNote = "";
Vector3D sightCenter;
void SightSetup()
{
sightCameras.Clear(); sightSensors.Clear();
GridTerminalSystem.GetBlocksOfType(sightCameras, b => b.CubeGrid == Me.CubeGrid);
GridTerminalSystem.GetBlocksOfType(sightSensors, b => b.CubeGrid == Me.CubeGrid);
foreach (var c in sightCameras) if (Ok(c)) { c.Enabled = true; c.EnableRaycast = true; }
foreach (var s in sightSensors) if (Ok(s))
{
s.Enabled = true;
s.DetectAsteroids = s.DetectLargeShips = s.DetectSmallShips = s.DetectStations = true;
s.DetectPlayers = s.DetectOwner = s.DetectFriendly = s.DetectNeutral = s.DetectEnemy = true;
s.DetectFloatingObjects = s.DetectSubgrids = true;
s.FrontExtend = SightReach(s, s.WorldMatrix.Forward); s.BackExtend = SightReach(s, s.WorldMatrix.Backward);
s.LeftExtend = SightReach(s, s.WorldMatrix.Left); s.RightExtend = SightReach(s, s.WorldMatrix.Right);
s.TopExtend = SightReach(s, s.WorldMatrix.Up); s.BottomExtend = SightReach(s, s.WorldMatrix.Down);
}
}
Vector3D SightHullCenter()
{
var g = Me.CubeGrid;
return Vector3D.Transform(((Vector3D)g.Min + (Vector3D)g.Max) * (g.GridSize * 0.5), g.WorldMatrix);
}
double SightExtent(Vector3D axis)
{
var g = Me.CubeGrid; var m = g.WorldMatrix;
Vector3D half = ((Vector3D)g.Max - (Vector3D)g.Min + Vector3D.One) * (g.GridSize * 0.5);
return Math.Abs(Vector3D.Dot(m.Right, axis)) * half.X + Math.Abs(Vector3D.Dot(m.Up, axis)) * half.Y + Math.Abs(Vector3D.Dot(m.Backward, axis)) * half.Z;
}
float SightReach(IMySensorBlock s, Vector3D dir)
{
return (float)MathHelper.Clamp(Vector3D.Dot(SightHullCenter() - s.GetPosition(), dir) + SightExtent(dir) + Math.Max(4, RecoveryLookAhead() + 1), 0.1, s.MaxRange);
}
bool SightCovers(IMySensorBlock sensor, Vector3D dir, double distance)
{
var g = Me.CubeGrid; MatrixD inv = MatrixD.Transpose(sensor.WorldMatrix);
for (int end = 0; end < 2; end++) for (int n = 0; n < 8; n++)
{
Vector3D p = new Vector3D((n & 1) == 0 ? g.Min.X - 0.5 : g.Max.X + 0.5,
(n & 2) == 0 ? g.Min.Y - 0.5 : g.Max.Y + 0.5, (n & 4) == 0 ? g.Min.Z - 0.5 : g.Max.Z + 0.5);
p = Vector3D.Transform(p * g.GridSize, g.WorldMatrix) + dir * (end * distance);
p = Vector3D.TransformNormal(p - sensor.GetPosition(), inv);
if (p.X < -sensor.LeftExtend || p.X > sensor.RightExtend || p.Y < -sensor.BottomExtend || p.Y > sensor.TopExtend || p.Z < -sensor.FrontExtend || p.Z > sensor.BackExtend) return false;
}
return true;
}
bool SightOwn(MyDetectedEntityInfo hit) { return hit.EntityId == Me.CubeGrid.EntityId; }
Sight SightSensor(Vector3D dir, double distance)
{
bool covered = false;
Vector3D half = new Vector3D(SightExtent(Vector3D.Right), SightExtent(Vector3D.Up), SightExtent(Vector3D.Backward));
BoundingBoxD current = new BoundingBoxD(sightCenter - half, sightCenter + half);
BoundingBoxD swept = new BoundingBoxD(Vector3D.Min(current.Min, current.Min + dir * distance), Vector3D.Max(current.Max, current.Max + dir * distance));
foreach (var sensor in sightSensors)
{
if (!Ok(sensor) || !sensor.IsWorking || !sensor.DetectAsteroids || !sensor.DetectLargeShips || !sensor.DetectSmallShips || !sensor.DetectStations || !sensor.DetectPlayers || !sensor.DetectOwner || !sensor.DetectFriendly || !sensor.DetectNeutral || !sensor.DetectEnemy || !sensor.DetectFloatingObjects || !sensor.DetectSubgrids) continue;
sightEntities.Clear(); sensor.DetectedEntities(sightEntities);
bool uncertain = false;
foreach (var info in sightEntities)
{
if (info.IsEmpty() || SightOwn(info)) continue;
if (!swept.Intersects(info.BoundingBox)) continue;
if (current.Intersects(info.BoundingBox) || info.Type == MyDetectedEntityType.LargeGrid || info.Type == MyDetectedEntityType.SmallGrid) { uncertain = true; continue; }
sightNote = "sensor: obiekt na drodze " + info.Type;
return Sight.Blocked;
}
if (!uncertain && SightCovers(sensor, dir, distance)) covered = true;
}
if (covered) { sightNote = "sensor: pusty korytarz"; return Sight.Clear; }
return Sight.Unknown;
}
Sight SightPath(Vector3D dir, double distance)
{
sightNote = "brak widoku / czekam na skan";
sightSpeed = double.MaxValue;
if (dir.LengthSquared() < 0.9) return Sight.Unknown;
sightCenter = SightHullCenter();
Sight sensor = SightSensor(dir, distance);
if (sensor == Sight.Blocked) return sensor;
Vector3D across = Math.Abs(Vector3D.Dot(dir, Me.CubeGrid.WorldMatrix.Up)) < 0.8 ? Me.CubeGrid.WorldMatrix.Up : Me.CubeGrid.WorldMatrix.Right;
across = Perp(across, dir); Vector3D other = Vector3D.Normalize(Vector3D.Cross(dir, across));
double width = SightExtent(across), height = SightExtent(other);
double end = SightExtent(dir) + distance;
Vector3D center = sightCenter + dir * (SightExtent(dir) + Math.Max(5, distance));
int observed = 0, facing = 0, offline = 0, noCharge = 0, outsideCone = 0, selfHits = 0, maxRange = 0;
int masked = 0; bool centerSeen = false;
foreach (var cam in sightCameras) if (Ok(cam) && Vector3D.Dot(cam.WorldMatrix.Forward, dir) >= 0.7) facing++;
for (int ray = 0; ray < 9; ray++)
{
int x = 0, y = 0;
if (ray > 0) { int n = ray - 1; if (n >= 4) n++; x = n % 3 - 1; y = n / 3 - 1; }
Vector3D target = center + across * (x * width) + other * (y * height);
bool seen = false, own = false;
foreach (var cam in sightCameras)
{
if (!Ok(cam) || Vector3D.Dot(cam.WorldMatrix.Forward, dir) < 0.7) continue;
if (!cam.IsWorking || !cam.Enabled || !cam.EnableRaycast) { offline++; continue; }
Vector3D delta = target - cam.GetPosition(); double length = delta.Length();
if (length < 0.1) continue;
if (cam.RaycastDistanceLimit >= 0 && length > cam.RaycastDistanceLimit) { maxRange++; continue; }
if (cam.AvailableScanRange < length) { noCharge++; continue; }
Vector3D local = Vector3D.TransformNormal(delta, MatrixD.Transpose(cam.WorldMatrix));
double limit = cam.RaycastConeLimit * Math.PI / 180;
if (local.Z >= 0 || Math.Abs(Math.Atan2(local.X, -local.Z)) > limit || Math.Abs(Math.Atan2(local.Y, -local.Z)) > limit) { outsideCone++; continue; }
if (!cam.CanScan(target)) { noCharge++; continue; }
var hit = cam.Raycast(target);
if (!hit.IsEmpty())
{
if (SightOwn(hit)) { selfHits++; own = true; continue; }
if (hit.HitPosition.HasValue && Vector3D.Dot(hit.HitPosition.Value - sightCenter, dir) > end + 1e-6) { seen = true; break; }
sightNote = "kamera " + cam.CustomName + ": " + hit.Type + (hit.HitPosition.HasValue ? " " + Vector3D.Distance(cam.GetPosition(), hit.HitPosition.Value).ToString("0.0") + " m" : "");
return Sight.Blocked;
}
seen = true; break;
}
if (seen) { observed++; if (ray == 0) centerSeen = true; }
else if (own) masked++;
}
if (observed == 9) { sightNote = "kamera: 9/9 wolnych promieni"; return Sight.Clear; }
if (sensor == Sight.Clear) { sightNote = "sensor: pusty korytarz"; return Sight.Clear; }
if (centerSeen && observed >= 5 && observed + masked == 9)
{ sightSpeed = 1; sightNote = "WIDOK CZESCIOWY " + observed + "/9 / WLASNY KADLUB"; return Sight.Limited; }
if (masked > 0) sightSpeed = 0;
sightNote = "kam=" + sightCameras.Count + " w kierunku=" + facing + " promienie=" + observed + "/9";
if (offline > 0) sightNote += " nieczynna=" + offline;
if (noCharge > 0) sightNote += " ladowanie=" + noCharge;
if (outsideCone > 0) sightNote += " poza katem=" + outsideCone;
if (maxRange > 0) sightNote += " limit zasiegu=" + maxRange;
if (selfHits > 0) sightNote += " wlasny kadlub=" + selfHits;
sightNote += " sensor=" + sightSensors.Count + " bez potwierdzenia korytarza";
return Sight.Unknown;
}
bool resumeLane;
Vector3D resumePosition, resumeForward, resumeUp;
void RememberBuildPause()
{
resumeLane = _b == St.Build && !_i && siteLane && _z >= 0 && !recoveryActive;
resumePosition = _k; resumeForward = _g; resumeUp = _A;
}
void StartAnywhere()
{
if (recoveryActive) { _r = true; recoveryHome = false; _e = ""; Save(); return; }
if (Attached)
{
if (_b != St.Docked) Enter(St.Docked);
_r = true; _e = _c = ""; _ax = _a; Save(); return;
}
string no = NotReady();
if (no != null) { _c = "start: " + no; return; }
_r = true; _y = false; _e = _c = ""; _ax = _a;
if (_b == St.Build || _b == St.Undock) { ReturnReset(); navJamSince = -1; Save(); return; }
bool lane = resumeLane && Vector3D.Distance(_k, resumePosition) < 2 && Vector3D.Dot(_g, resumeForward) > 0.98 && Vector3D.Dot(_A, resumeUp) > 0.98;
int block = _z; double creep = _R;
Enter(St.Build); resumeLane = false;
if (lane)
{
siteLane = true; _z = block; _R = creep; Phase(Ph.Out);
_c = "kontynuuje / wychodze poprzednim korytarzem";
}
else { if (Vector3D.Distance(_k, resumePosition) >= 2) DepartureClear(); _c = HasJob ? "kontynuuje budowe" : "czekam na aktualne zlecenie stacji"; }
Log("START / WZNOWIENIE Z MIEJSCA: " + _c); Save();
}
bool outTargetSet;
Vector3D outTarget;
void RetractAndBrake(Vector3D f, Vector3D side, Vector3D frame, double d, double top)
{
if (!outTargetSet)
{
outTarget = _k + f * Math.Max(0, top + Lift + _R - d);
if (!_i) { DepartureBegin(f); outTarget = DepartureTarget(outTarget); }
outTargetSet = true;
}
else outTarget += frame * _I;
if (!_i) _c = "wycofanie " + Vector3D.Distance(_k, departureOrigin).ToString("0.0") + " / 30 m razem";
Aim(f, _B);
double remain = Vector3D.Dot(outTarget - _k, f);
double brake = Math.Max(0.01, _W * 0.35);
double speed = Math.Min(CorridorSpeed>0?CorridorSpeed:double.MaxValue, Math.Sqrt(brake * brake + 2 * brake * Math.Max(0, remain)) - brake);
Vector3D correction = f * speed + side + frame - _m;
double limit = Math.Max(0.01, _W * 0.8) * _ay;
if (correction.Length() > limit) correction = Vector3D.Normalize(correction) * limit;
Drive(correction);
if (remain <= 0.25 && (_m - frame).Length() < 0.15 && side.Length() < 0.2)
{
_R = 0; _z = -1; _ax = _a; _c = ""; Phase(Ph.Go);
Log("WYCOFANIE: koniec odcinka / wyhamowal / limit wspolny 30 m");
}
}
const double BuildDepartureMax = 30;
bool departureActive;
Vector3D departureOrigin, departureAxis;
void DepartureBegin(Vector3D direction)
{
if (departureActive || _i) return;
departureActive = true; departureOrigin = _k;
departureAxis = direction.LengthSquared() > 0.5 ? Vector3D.Normalize(direction) : _g;
Log("WYCOFANIE: wspolny limit 30 m od " + _k);
}
void DepartureClear() { departureActive = false; }
double DepartureRemaining(Vector3D direction)
{
if (!departureActive) return BuildDepartureMax - 0.5;
Vector3D offset = _k - departureOrigin;
double along = Vector3D.Dot(offset, direction), radius = BuildDepartureMax - 0.5;
if (offset.Length() >= radius && along >= 0) return 0;
return Math.Max(0, -along + Math.Sqrt(Math.Max(0, along * along - offset.LengthSquared() + radius * radius)));
}
Vector3D DepartureTarget(Vector3D point)
{
Vector3D delta = point - _k; double length = delta.Length();
if (length < 0.001) return point;
return _k + delta / length * Math.Min(length, DepartureRemaining(delta / length));
}
bool DepartureDetourAllowed(Vector3D point)
{
return !departureActive || Vector3D.Dot(point - departureOrigin, departureAxis) <= BuildDepartureMax - 0.5;
}
Vector3D DepartureClipDetour(Vector3D point)
{
if (!departureActive) return point;
double excess = Vector3D.Dot(point - departureOrigin, departureAxis) - (BuildDepartureMax - 0.5);
return excess > 0 ? point - departureAxis * excess : point;
}
bool returnBoxKnown, returnInsideLeg, returnReplan;
MatrixD returnFrame;
Vector3D returnRawMin, returnRawMax, returnMin, returnMax;
Vector3D returnGoal, returnForward, returnUp, returnScanPosition, returnScanDirection;
double returnScanAt = -99, returnHull;
int returnIndex;
readonly List<Vector3D> returnPath = new List<Vector3D>();
void ReturnBounds(MatrixD frame, Vector3I lo, Vector3I hi)
{
Vector3D min = (Vector3D)Vector3I.Min(lo, hi) * 2.5 - Vector3D.One * 1.25;
Vector3D max = (Vector3D)Vector3I.Max(lo, hi) * 2.5 + Vector3D.One * 1.25;
if (!returnBoxKnown || min != returnRawMin || max != returnRawMax ||
Vector3D.Distance(frame.Translation, returnFrame.Translation) > 0.1 ||
Vector3D.Dot(frame.Forward, returnFrame.Forward) < 0.9999 || Vector3D.Dot(frame.Up, returnFrame.Up) < 0.9999)
returnReplan = true;
returnFrame = frame; returnRawMin = min; returnRawMax = max; returnBoxKnown = true;
}
void ReturnReset()
{
returnPath.Clear(); returnIndex = 0; returnScanAt = -99; returnReplan = true;
}
Vector3D ReturnLocal(Vector3D world)
{
return Vector3D.TransformNormal(world - returnFrame.Translation, MatrixD.Transpose(returnFrame));
}
Vector3D ReturnWorld(Vector3D local) { return Vector3D.Transform(local, returnFrame); }
double ReturnHullRadius()
{
var grid = Me.CubeGrid; double radius = 0;
for (int n = 0; n < 8; n++)
{
Vector3D corner = new Vector3D((n & 1) == 0 ? grid.Min.X - 0.5 : grid.Max.X + 0.5,
(n & 2) == 0 ? grid.Min.Y - 0.5 : grid.Max.Y + 0.5, (n & 4) == 0 ? grid.Min.Z - 0.5 : grid.Max.Z + 0.5);
radius = Math.Max(radius, Vector3D.Distance(_k, Vector3D.Transform(corner * grid.GridSize, grid.WorldMatrix)));
}
return Math.Max(1, radius);
}
void ReturnEnvelope()
{
returnHull = ReturnHullRadius();
Vector3D margin = new Vector3D(SightExtent(returnFrame.Right), SightExtent(returnFrame.Up), SightExtent(returnFrame.Backward));
Vector3D offset = Vector3D.TransformNormal(SightHullCenter() - _k, MatrixD.Transpose(returnFrame));
returnMin = returnRawMin - offset - margin; returnMax = returnRawMax - offset + margin;
}
bool ReturnContains(Vector3D p)
{
return p.X >= returnMin.X && p.X <= returnMax.X && p.Y >= returnMin.Y && p.Y <= returnMax.Y && p.Z >= returnMin.Z && p.Z <= returnMax.Z;
}
bool ReturnSegmentClear(Vector3D a, Vector3D b)
{
Vector3D d = b - a; double first = 0, last = 1;
for (int k = 0; k < 3; k++)
{
double p = a.GetDim(k), v = d.GetDim(k), lo = returnMin.GetDim(k), hi = returnMax.GetDim(k);
if (Math.Abs(v) < 1e-8) { if (p <= lo + 1e-6 || p >= hi - 1e-6) return true; continue; }
double t0 = (lo - p) / v, t1 = (hi - p) / v;
if (t0 > t1) { double t = t0; t0 = t1; t1 = t; }
first = Math.Max(first, t0); last = Math.Min(last, t1);
if (first >= last - 1e-8) return true;
}
return false;
}
double ReturnExitDistance(Vector3D direction)
{
ReturnEnvelope(); Vector3D p = ReturnLocal(_k);
if (!ReturnContains(p)) return 0;
Vector3D d = Vector3D.TransformNormal(direction, MatrixD.Transpose(returnFrame));
double distance = double.MaxValue;
for (int k = 0; k < 3; k++)
{
double v = d.GetDim(k); if (Math.Abs(v) < 1e-6) continue;
double face = v > 0 ? returnMax.GetDim(k) : returnMin.GetDim(k);
distance = Math.Min(distance, (face - p.GetDim(k)) / v);
}
return distance == double.MaxValue ? BuildDepartureMax : Math.Max(0, distance);
}
bool ReturnPlan(Vector3D goal)
{
ReturnEnvelope(); returnPath.Clear(); returnIndex = 0; returnGoal = goal;
returnScanAt = -99; returnReplan = false;
Vector3D start = ReturnLocal(_k), end = ReturnLocal(goal);
returnInsideLeg = ReturnContains(start);
if (returnInsideLeg || ReturnContains(end)) return ReturnLocalPlan(goal);
if (ReturnFacePlan(start, end)) { ReturnAimLeg(); return true; }
var nodes = new Vector3D[10]; nodes[0] = start; nodes[1] = end;
for (int n = 0; n < 8; n++) nodes[n + 2] = ReturnLocal(DepartureClipDetour(ReturnWorld(new Vector3D(
(n & 1) == 0 ? returnMin.X : returnMax.X,
(n & 2) == 0 ? returnMin.Y : returnMax.Y,
(n & 4) == 0 ? returnMin.Z : returnMax.Z))));
var cost = new double[10]; var previous = new int[10]; var used = new bool[10];
for (int n = 0; n < 10; n++) { cost[n] = double.MaxValue; previous[n] = -1; } cost[0] = 0;
for (int pass = 0; pass < 10; pass++)
{
int next = -1;
for (int n = 0; n < 10; n++) if (!used[n] && cost[n] < double.MaxValue && (next < 0 || cost[n] < cost[next])) next = n;
if (next < 0 || next == 1) break;
used[next] = true;
for (int n = 1; n < 10; n++) if (!used[n] && ReturnSegmentClear(nodes[next], nodes[n]))
{
double trial = cost[next] + Vector3D.Distance(nodes[next], nodes[n]);
if (trial < cost[n]) { cost[n] = trial; previous[n] = next; }
}
}
if (previous[1] < 0) return false;
for (int n = 1; n > 0; n = previous[n]) returnPath.Insert(0, ReturnWorld(nodes[n]));
ReturnAimLeg();
Log("POWROT: trasa obok zbudowanych blokow / " + returnPath.Count + " odc. / " + F(cost[1]) + " m");
return true;
}
bool ReturnFacePlan(Vector3D start, Vector3D end)
{
if (ReturnSegmentClear(start, end)) { returnPath.Add(ReturnWorld(end)); return true; }
double best = double.MaxValue; Vector3D first = Vector3D.Zero, second = Vector3D.Zero;
for (int side = 0; side < 6; side++)
{
int axis = side / 2; double plane = side % 2 == 0 ? returnMin.GetDim(axis) : returnMax.GetDim(axis);
Vector3D a = start, b = end; a.SetDim(axis, plane); b.SetDim(axis, plane);
a = ReturnLocal(DepartureClipDetour(ReturnWorld(a))); b = ReturnLocal(DepartureClipDetour(ReturnWorld(b)));
if (!ReturnSegmentClear(start, a) || !ReturnSegmentClear(a, b) || !ReturnSegmentClear(b, end)) continue;
double cost = Vector3D.Distance(start, a) + Vector3D.Distance(a, b) + Vector3D.Distance(b, end);
if (cost < best) { best = cost; first = a; second = b; }
}
if (best == double.MaxValue) return false;
returnPath.Add(ReturnWorld(first)); returnPath.Add(ReturnWorld(second)); returnPath.Add(ReturnWorld(end));
Log("OBJAZD: obok sciany / " + F(best) + " m do celu"); return true;
}
bool ReturnLocalPlan(Vector3D goal)
{
Vector3D delta = goal - _k; double left = delta.Length();
if (left < 0.25) { returnInsideLeg = false; returnPath.Add(goal); return true; }
double step = Math.Min(6, left), best = 0.1; Vector3D chosen = Vector3D.Zero;
for (int n = 0; n < 15; n++)
{
Vector3D dir;
if (n == 0) dir = delta / left;
else if (n <= 6) dir = _L[n - 1];
else {
int fan = n - 7; Vector3D ahead = fan < 4 ? _L[4] : _L[5];
Vector3D lean = fan % 4 < 2 ? _L[0] : _L[2]; if (fan % 2 == 1) lean = -lean;
dir = Vector3D.Normalize(ahead + lean * 0.35);
}
Vector3D point = _k + dir * step;
double progress = left - Vector3D.Distance(point, goal);
if (progress < best || n != 0 && !DepartureDetourAllowed(point)) continue;
if (!SightPass(SightPath(dir, step))) continue;
best = progress; chosen = point;
}
if (best <= 0.1) return false;
returnPath.Add(chosen); returnInsideLeg = true; returnForward = _g; returnUp = _A;
Log("OBJAZD: sprawdzony krok do celu / " + F(Vector3D.Distance(chosen, _k)) + " m"); return true;
}
void ReturnAimLeg()
{
returnScanAt = -99;
if (returnInsideLeg || returnIndex >= returnPath.Count) return;
Vector3D dir = returnPath[returnIndex] - _k; if (dir.LengthSquared() < 0.01) return; dir.Normalize();
double sign = 1, best = -2;
foreach (var cam in sightCameras)
{
if (!Ok(cam) || !cam.IsWorking) continue;
double axis = Vector3D.Dot(cam.WorldMatrix.Forward, _g);
if (Math.Abs(axis) < 0.95) continue;
double score = Vector3D.Dot(cam.WorldMatrix.Forward, dir);
if (score > best) { best = score; sign = Math.Sign(axis); }
}
returnForward = dir * sign; returnUp = Perp(_A, returnForward);
}
void ReturnDrive(Vector3D velocity)
{
_ay = LaneTau; Vector3D change = velocity - _m;
double limit = Math.Max(0.01, _W * 0.8) * _ay;
if (change.Length() > limit) change = Vector3D.Normalize(change) * limit;
Drive(change);
}
void BuildApproach(Vector3D goal, Vector3D facing, Vector3D velocity, double top)
{
Vector3D start = goal + facing * Math.Min(BuildDepartureMax - 0.5, Math.Max(Lift, top + Lift));
if (!returnBoxKnown)
{
_o = true; _c = "CZEKAM NA OBRYS STACJI"; ReturnDrive(Vector3D.Zero); return;
}
if (ReturnFlight(start, velocity)) return;
ReturnDrive(velocity); Aim(facing, _B);
_c = "PODEJSCIE / USTAWIAM KIERUNEK";
if (Vector3D.Distance(_k, start) < 0.35 && (_m - velocity).Length() < 0.15 &&
Vector3D.Dot(_g, facing) > 0.998 && Vector3D.Dot(_A, _B) > 0.998)
{ _c = ""; Phase(Ph.In); }
}
bool ReturnFlight(Vector3D goal, Vector3D frameVelocity)
{
if (!returnBoxKnown || _i) return false;
_o = false; Weld(false);
if (!returnInsideLeg && returnPath.Count > 0 && Vector3D.Distance(goal, returnGoal) > 0.05)
{
Vector3D before = returnPath.Count > 1 ? returnPath[returnPath.Count - 2] : _k;
if (Vector3D.Distance(goal, returnGoal) <= 2 && ReturnSegmentClear(ReturnLocal(before), ReturnLocal(goal)))
{ returnPath[returnPath.Count - 1] = goal; returnGoal = goal; }
else returnReplan = true;
if (returnIndex >= returnPath.Count) returnIndex = returnPath.Count - 1;
}
if (returnReplan || returnPath.Count == 0 || Vector3D.Distance(goal, returnGoal) > 2 || Math.Abs(ReturnHullRadius() - returnHull) > 0.5)
{
_c = "POWROT / PLANUJE OBJAZD"; _o = true; ReturnDrive(Vector3D.Zero);
if (_m.Length() > 0.15) return true;
if (!ReturnPlan(goal)) { _c = "OBJAZD / BRAK WIDOCZNEJ DROGI / " + sightNote; navObstacleHold = true; return true; }
}
if (returnIndex >= returnPath.Count)
{
if (returnInsideLeg) { returnReplan = true; return true; }
_c = ""; return false;
}
Vector3D error = returnPath[returnIndex] - _k; double distance = error.Length();
bool cornerClear = returnInsideLeg || returnIndex + 1 >= returnPath.Count ||
ReturnSegmentClear(ReturnLocal(_k), ReturnLocal(returnPath[returnIndex + 1]));
if (distance < 0.3 && cornerClear)
{
ReturnDrive(frameVelocity);
if ((_m-frameVelocity).Length() < 0.15) { returnIndex++; ReturnAimLeg(); }
return true;
}
bool finishCorner = !cornerClear && distance < 0.3;
if (finishCorner)
{
Vector3D p = ReturnLocal(returnPath[returnIndex]);
for (int k = 0; k < 3; k++)
{
double v = p.GetDim(k);
if (Math.Abs(v-returnMin.GetDim(k)) < 1e-5) p.SetDim(k,v-0.1);
else if (Math.Abs(v-returnMax.GetDim(k)) < 1e-5) p.SetDim(k,v+0.1);
}
error = ReturnWorld(p)-_k; distance = error.Length();
}
Vector3D direction = distance > 1e-8 ? error / distance : returnForward;
Aim(returnForward, returnUp);
if (Vector3D.Dot(_g, returnForward) < 0.995 || Vector3D.Dot(_A, returnUp) < 0.995)
{ _c = "POWROT / USTAWIAM KAMERE"; _o = true; ReturnDrive(Vector3D.Zero); return true; }
double brake = Math.Max(0.01, _W * 0.35);
double speed = Math.Sqrt(brake * brake + 2 * brake * distance) - brake;
if (finishCorner) navObstacleHold = true;
double observedSpeed = Math.Max(speed, (_m-frameVelocity).Length());
double scan = Math.Max(Math.Min(5, distance), observedSpeed * observedSpeed / (2 * brake) + observedSpeed);
if (_a - returnScanAt > 0.4 || Vector3D.Distance(_k, returnScanPosition) > 0.4 || Vector3D.Dot(direction, returnScanDirection) < 0.99)
{
Sight seen = SightPath(direction, scan);
if (!SightPass(seen))
{
ReturnDrive(Vector3D.Zero); _o = true;
_c = "POWROT / " + (seen == Sight.Blocked ? "PRZESZKODA / HAMUJE" : "CZEKAM NA SKAN") + " / " + sightNote;
if (seen == Sight.Blocked || sightSpeed == 0) navObstacleHold = true;
return true;
}
returnScanAt = _a; returnScanPosition = _k; returnScanDirection = direction;
}
speed = Math.Min(speed, sightSpeed);
_c = (sightSpeed == 1 ? "WIDOK CZESCIOWY / " : finishCorner ? "KONCZE NAROZNIK / " : "OMIJAM BUDOWE / ") + (returnIndex + 1) + "/" + returnPath.Count + " / " + F(distance) + " m";
ReturnDrive(direction * speed + frameVelocity);
return true;
}
readonly List<List<Need>> cargoJobs = new List<List<Need>>();
string cargoPlanText;
string cargoPendingText;
string[] cargoPendingRows;
int cargoReadAt;
readonly List<List<Need>> cargoNextJobs = new List<List<Need>>();
readonly List<Need> cargoNextParts = new List<Need>();
int cargoBatchBlocks;
double cargoBatchVolume;
double CargoMassLimit { get { return MaxCargoKg > 0 ? MaxCargoKg : double.MaxValue; } }
void ReadCargoPlan(string plan)
{
if (plan == cargoPlanText || plan == cargoPendingText) return;
cargoPendingText = plan; cargoPendingRows = plan.Split(';'); cargoReadAt = 0;
cargoNextJobs.Clear(); cargoNextParts.Clear(); CargoPlanTick();
}
void CargoPlanTick()
{
if (cargoPendingRows == null) return;
while (cargoReadAt < cargoPendingRows.Length && Runtime.CurrentInstructionCount < Runtime.MaxInstructionCount * 0.45)
{
var job = new List<Need>(); Parts(cargoPendingRows[cargoReadAt++], job); cargoNextParts.AddRange(job);
if (job.Count > 0) cargoNextJobs.Add(job);
}
if (cargoReadAt < cargoPendingRows.Length) return;
_bn.Clear(); _bn.AddRange(cargoNextParts); cargoJobs.Clear(); cargoJobs.AddRange(cargoNextJobs);
cargoPlanText = cargoPendingText; cargoPendingText = null; cargoPendingRows = null;
}
void FillCargoPlan(ref double kg, ref double volume)
{
cargoBatchBlocks = _s.Count > 0 ? 1 : 0;
if (_i) Fill(_bn, ref kg, ref volume);
else
{
for (int i = 0; i < cargoJobs.Count && !_bj; i++)
{
double before = volume;
Fill(cargoJobs[i], ref kg, ref volume);
if (volume > before) cargoBatchBlocks++;
}
}
cargoBatchVolume = volume;
}
string CargoVolumeNote()
{
double used = 0, capacity = 0;
for (int i = 0; i < _w.Count; i++)
{ used += (double)_w[i].CurrentVolume; capacity += (double)_w[i].MaxVolume; }
if (capacity <= 0) return "ladunek: brak pomiaru";
return "ladunek " + (used * 1000).ToString("0") + "/" + (capacity * 1000).ToString("0") + " L";
}
string RefillReason()
{
var totals = new Dictionary<string, int>();
for (int i = 0; i < _s.Count; i++)
{ int n; totals.TryGetValue(_s[i].Part, out n); totals[_s[i].Part] = n + _s[i].Count; }
string detail = "", shortNote = ""; int missing = 0;
foreach (var part in totals)
{
int have = Have(part.Key);
if (have >= part.Value) continue;
string row = part.Key + " " + have + "/" + part.Value;
detail += (detail.Length > 0 ? ", " : "") + row;
if (missing++ < 3) shortNote += (shortNote.Length > 0 ? ", " : "") + row;
}
if (missing > 3) shortNote += ", +" + (missing - 3);
Log("BRAKI DO BLOKU " + _v + " " + _bG + ": " + (detail.Length > 0 ? detail : "brak aktualnej listy") + " (mam/potrzeba) | " + CargoVolumeNote());
return "po komponenty: " + (shortNote.Length > 0 ? shortNote : "brak aktualnej listy");
}
void LogReturn()
{
if(_bl<refillLeft){refillLeft=_bl;refillTrips=0;}
if((_c.Length>0?_c:_e).StartsWith("po komponenty"))refillTrips++;
returnCause = _c.Length > 0 ? _c : _e.Length > 0 ? _e : "bez opisu";
Log("POWROT DO MATKI: " + returnCause + " | " + CargoVolumeNote() + " | budowa po uzupelnieniu: " + (_r ? "TAK" : "NIE"));
}
string returnCause = "";
IMyBroadcastListener supplyReplies;
long supplyHost, supplyBoot = DateTime.UtcNow.Ticks;
int supplySequence, supplyJob = -1, supplyResult = -1, supplyAssigned = -1, supplyMode;
double supplySent = -99, supplyHeard = -99;
string supplyPayload = "";
bool supplyPending;
bool supplyWorkShortage;
readonly Dictionary<string,int> cargoManifest = new Dictionary<string,int>();
int cargoManifestJob = -1, refillTrips, refillLeft = int.MaxValue;
string departureStock = "";
bool manifestReady;
bool manifestPlanning;
int manifestAt;
double manifestKg, manifestVolume;
readonly List<List<Need>> manifestJobs = new List<List<Need>>();
string SupplyStock()
{
var counts = new Dictionary<string,int>();
foreach(var inv in _w) {
_h.Clear(); inv.GetItems(_h);
foreach(var item in _h) if(item.Type.TypeId.EndsWith("_Component")) {
int n; counts.TryGetValue(item.Type.SubtypeId,out n);
counts[item.Type.SubtypeId] = n + (int)item.Amount;
}
}
var keys = new List<string>(counts.Keys); keys.Sort();
var sb = new StringBuilder();
foreach(var key in keys) sb.Append(key).Append('*').Append(counts[key]).Append(',');
return sb.ToString();
}
void SupplyListen()
{
if(supplyReplies == null) supplyReplies = IGC.RegisterBroadcastListener(Channel + ".cargo.reply");
for(int n=0;n<16 && supplyReplies.HasPendingMessage;n++) {
var m=supplyReplies.AcceptMessage();
if(m.Source!=supplyHost || !(m.Data is MyTuple<long,long,int,int,int>)) continue;
var d=(MyTuple<long,long,int,int,int>)m.Data;
if(d.Item1!=Me.EntityId || d.Item2!=supplyBoot || d.Item3!=supplySequence || !supplyPending) continue;
supplyHeard=_a; supplyResult=d.Item4; supplyAssigned=d.Item5;
}
if(supplyPending && _r && _b==St.Build && _a-supplySent>=2) SupplySend();
}
void SupplyCancel() { supplyPending=false; supplyWorkShortage=false; supplyJob=-1; supplyResult=-1; }
void SupplyRequest(int mode)
{
if(!supplyPending || supplyJob!=_v || supplyMode!=mode) {
supplyPending=true; supplyJob=_v; supplyMode=mode; supplySequence++;
supplyResult=-1; supplyHeard=-99; supplySent=-99;
supplyPayload=mode+";"+SupplyStock();
}
if(_a-supplySent>=2) SupplySend();
}
void SupplySend()
{
if(supplyHost>0) {
supplySent=_a;
IGC.SendBroadcastMessage(Channel+".cargo",new MyTuple<long,long,int,int,string>(supplyHost,supplyBoot,supplySequence,supplyJob,supplyPayload));
}
}
bool SupplyBeforeReturn()
{
if(_i) return true;
if(supplyPending && supplyResult==1 && _v==supplyAssigned) { SupplyCancel(); return false; }
if(supplyResult==-2)SupplyCancel();
SupplyRequest(1);
if(supplyResult==0 && _a-supplyHeard<5) { SupplyCancel(); return true; }
_o=true; _c=supplyHost<=0 || _a-supplyHeard>5 ? "CZEKAM NA STACJE 1.3 / sprawdzenie cargo" : "STACJA DOBIERA BLOK DO LADUNKU";
Aim(_g,Vector3D.Zero); Drive(-_m); return false;
}
bool CargoManifest()
{
bool covers=true;
var needed=new Dictionary<string,int>();
foreach(var n in _s) { int value; needed.TryGetValue(n.Part,out value); needed[n.Part]=value+n.Count; }
foreach(var n in needed) { int value; cargoManifest.TryGetValue(n.Key,out value); if(value<n.Value)covers=false; }
if(!manifestPlanning && (!manifestReady || cargoManifestJob!=_v && !covers)) {
manifestKg=manifestVolume=0; manifestAt=0; cargoBatchBlocks=0; _bj=false;
cargoManifest.Clear();manifestJobs.Clear();manifestJobs.Add(new List<Need>(_s));
if(_i)manifestJobs.Add(new List<Need>(_bn));else manifestJobs.AddRange(cargoJobs);
manifestPlanning=true;cargoManifestJob=_v;
}
_ae.Clear(); foreach(var n in cargoManifest)_ae[n.Key]=n.Value;
if(manifestPlanning) {
while(manifestAt<manifestJobs.Count&&!_bj&&Runtime.CurrentInstructionCount<Runtime.MaxInstructionCount*0.55) {
double before=manifestVolume;Fill(manifestJobs[manifestAt++],ref manifestKg,ref manifestVolume);
if(manifestVolume>before)cargoBatchBlocks++;
}
cargoManifest.Clear(); foreach(var n in _ae)cargoManifest[n.Key]=n.Value;
if(manifestAt<manifestJobs.Count&&!_bj){_c="PLANUJE PELNY LADUNEK";return false;}
cargoBatchVolume=manifestVolume;manifestPlanning=false;manifestReady=true;
Log("ZALADUNEK: stala partia "+cargoBatchBlocks+" blokow / "+(manifestVolume*1000).ToString("0")+" L / cel 100%");
}
return true;
}
bool CargoUnload()
{
foreach(var inv in _w) {
_h.Clear(); inv.GetItems(_h);
foreach(var it in _h) {
int keep=0; bool part=it.Type.TypeId.EndsWith("_Component");
if(part)_ae.TryGetValue(it.Type.SubtypeId,out keep);
double excess=part ? Math.Max(0,Have(it.Type.SubtypeId)-keep) : (double)it.Amount;
double amount=Math.Min(excess,(double)it.Amount); if(amount<=0)continue;
foreach(var to in _aD) {
double volume=it.Type.GetItemInfo().Volume;
double room=volume>0 ? (double)(to.MaxVolume-to.CurrentVolume)/volume : amount;
double count=Math.Min(amount,part?Math.Floor(room):room);
if(count<=0)continue;
var move=(VRage.MyFixedPoint)count;
if(to.CanItemsBeAdded(move,it.Type) && inv.CanTransferItemTo(to,it.Type) && inv.TransferItemTo(to,it,move)) {
_bg=true; _bb=_a; _c="zostawiam zbedne rzeczy w bazie"; return true;
}
}
_c="BAZA NIE PRZYJMUJE: "+it.Type.SubtypeId; return true;
}
}
return false;
}
bool CargoDepartureReady()
{
string stock=SupplyStock();
if(refillTrips>=5 && _bl>=refillLeft && stock==departureStock) {
_c="5 KURSOW BEZ POSTEPU / ten sam ladunek; czekam na zmiane"; return false;
}
departureStock=stock; return true;
}
