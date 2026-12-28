// SEAI 2.0 / Spawarka_PB / baza: pa0l0s, MIT
// PB SPAWARKI: start | kontynuuj | dock | stop | reset
// ------- CONFIG -------

        const string Channel = "SpeedyWelder";
const string DockChannel = "PaoloWelder"; // kanal dokow matki
const double NoMotionSeconds = 10; // zmiana strony po rzeczywistym braku ruchu  // the same text in all scripts of the drone; change it on a public server

        // Everybody within these ranges sees the drone. All of it is set on every start and recompile.
        const float AntennaRange = 2000;       // m, at most: it sends only as far as it has to, in the port not at all
        const float AntennaSpare = 200;        // m added to the distance to the one it talks to
        static readonly float BeaconRange = 0;           // m, 0 = beacon off
        static readonly bool StatusLights = true;    // interior lights show the state; false = dark
        static readonly bool HudStatus = false;      // state in the name of the antenna signal; in trouble always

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

        const double MaxCargoKg = 0; // 0 = bez limitu masy ladunku; pojemnosc z MaxVolume kontenerow
        static readonly bool ScrapToBase = true; // scrap from repairs goes to the mother ship, out into space only when she has no room; false = always out
        static readonly bool HelpOthers = true; // repairs other ships of the faction too, within WorkRange of its base; the base comes first
        static readonly bool OrderParts = true; // orders missing components from the assemblers of the mother ship
        const double WorkCharge = 0.60;        // battery level needed to go to work
        const double WeldGap = 0.5;            // m between the tip of the welder and the block
        const double WeldSettle = 2.5, PlateTime = 0.1;   // s without a component used until armour is finished: at least, and more for each plate


        const string NetChannel = "SWFNet";        // the same text in all scripts of the faction

// ----------------------
enum _b{Idle,Docked,Undock,Wait,Home,Dock,Dead,Build}static string[]_gm={"STOI","W PORCIE","ODLATUJE","CZEKA OBOK","WRACA","DOKUJE","AWARIA","BUDUJE"};const double
_gn=13.9;const double _eF=0.3;const double _go=1.5;const double _cw=0.4;const double _eG=0.8;List<IMyTerminalBlock>_bO=new List<IMyTerminalBlock>();
List<IMyThrust>_C=new List<IMyThrust>();List<IMyGyro>_ad=new List<IMyGyro>();List<IMyBatteryBlock>_q=new List<IMyBatteryBlock>();List<IMyRadioAntenna>_X
=new List<IMyRadioAntenna>();List<IMyBeacon>_bP=new List<IMyBeacon>();List<IMyInteriorLight>_bg=new List<IMyInteriorLight>();List<IMyShipWelder>_D
=new List<IMyShipWelder>();IMyRemoteControl _l;IMyShipConnector _e;IMyMessageProvider _cx;_b _c=_b.Idle,_eH=_b.Dead;bool _N;string _d="",_bh
="",_dq="";double _O,_a,_az,_eI=-99,_eJ=-99,_eK=-99;int _bQ,_bi;Vector3D _k,_r,_n,_Q;double _aA=6000,_bR=6000;double _aB,_Y,_bS,
_cy;Vector3D[]_ah=new Vector3D[6];double[]_bj=new double[6],_cz=new double[6];int _bk,_aY;bool _cA;MatrixD _s;Vector3D _cB,_aZ,_w,_aK,
_bT;double _ai,_a0=-99;bool _aj,_cC,_dr,_ds;long _a1;Dictionary<long,Vector3D>_Z=new Dictionary<long,Vector3D>();int _gp;double _a2
=-1,_dt;bool _du=true;bool _bU,_ak;double _eL=1e9,_dv=-1e9;long _G,_dw,_E;string _dx="";double _cD=-99;bool _cE;double _eM=-99,_bV
=-1,_cF,_eN,_bW,_bl;bool _dy,_z;bool _al,_dz,_cG;public Program(){_cx=IGC.UnicastListener;_dA+=_gq;_eO();int s;string _R=Storage
??"";int _cH=_R.LastIndexOf('@');bool _dB=_R.Length>0&&(_cH<0||_R.Substring(_cH+1)!=Me.EntityId.ToString());_R=_dB?"":_cH>=0?_R.Substring(0,_cH):_R;int
_cI=_R.IndexOf('#');string _bm=_cI>=0?_R.Substring(_cI+1):"";var a=(_cI>=0?_R.Substring(0,_cI):_R).Split('|');int.TryParse(a[0],out s);_eP=IGC.RegisterBroadcastListener(Channel
+".job");_eQ=IGC.RegisterBroadcastListener(DockChannel+".fix");_a3=(int)(DateTime.Now.Ticks%1000000007);_u=false;_bn=_y=_o=false;s%=100;_bo=
_y;_gr(_bm);_gs(false);if(a.Length>1)long.TryParse(a[1],out _E);double kg;if(a.Length>2&&double.TryParse(a[2],out kg)&&kg>1000)_aA=_bR=kg;for(int
i=3;i+3<a.Length;i+=i==3?5:4){long id;double x,y,z;if(!long.TryParse(a[i],out id)||id==0||!double.TryParse(a[i+1],out x)||!double.TryParse(a[i+2],out y)||!double.TryParse(a[i
+3],out z))continue;var up=new Vector3D(x,y,z)/1e4;if(up.LengthSquared()<0.5)continue;_Z[id]=up;if(i==3)_a1=id;}if(a.Length>7)long.TryParse(a[7],out _G);
if(_e!=null&&_e.Status==MyShipConnectorStatus.Connected)_h(_b.Docked);else _h(_b.Idle);_dy=Attached;_gt();_S("--- start skryptu, zapisany stan "+
a[0]+(_dB?"pominiety, jest z innego drona (blueprint)":""));if(_dB)Save();Runtime.UpdateFrequency=UpdateFrequency.Update10;}public void Save(){Storage=((int)(_ak
?_b.Dock:_c)+(_u?100:0)+(_c==_b.Build&&_t==_i.Go?200:0)+(_o&&!_y&&_c==_b.Build||_bn?400:0)+(_y&&_c==_b.Build?800:0))+"|"+_E+"|"+Math.Round(_bR)
+"|"+_cJ(_a1)+"|"+_G;foreach(var k in _Z.Keys)if(k!=_a1)Storage+="|"+_cJ(k);if(Near)Storage+="#"+_cK("poz",_g.Hull)+_cK("promien",_g.R);
Storage+="@"+Me.EntityId;}long _eR(int n){foreach(var k in _Z.Keys)if(n-- ==0)return k;return 0;}string _cJ(long id){Vector3D u;_Z.TryGetValue(id,out
u);return id+"|"+Math.Round(u.X*1e4)+"|"+Math.Round(u.Y*1e4)+"|"+Math.Round(u.Z*1e4);}void _gs(bool _gu){for(int i=0;i<_bO.Count;i++){var b=_bO[i];if(b.CubeGrid
!=Me.CubeGrid)continue;b.ShowOnHUD=false;if(b is IMyReflectorLight)((IMyReflectorLight)b).Enabled=false;else if(b is IMyBatteryBlock||b is IMyReactor)((IMyFunctionalBlock)b).Enabled
=true;}for(int i=0;i<_X.Count;i++){_X[i].Enabled=true;_X[i].EnableBroadcasting=!Attached;_X[i].Radius=AntennaRange;}if(_f(_l))_l.SetAutoPilotEnabled(false);
for(int i=0;i<_bP.Count;i++){_bP[i].Enabled=BeaconRange>0;if(BeaconRange>0)_bP[i].Radius=BeaconRange;}_am=Me.SurfaceCount>0?Me.GetSurface(0):null;
if(_am!=null){_am.ContentType=ContentType.SCRIPT;_am.Script="";_am.ScriptBackgroundColor=Color.Black;}for(int i=0;i<_ad.Count;i++)_ad[i].GyroPower=1;for
(int i=0;i<_D.Count;i++)_D[i].Enabled=false;if(_e!=null){_e.Enabled=!_gu;_e.ThrowOut=false;_e.CollectAll=false;}}public void Main(string _aC,
UpdateType _hB){try{_gv(_aC);}catch(Exception e){_dC(true);_eS(_K.Broken);_S("BLAD SKRYPTU: "+e);_eT();throw;}}void _gv(string _aC)
{_dD+=Runtime.TimeSinceLastRun.TotalSeconds;if(_dE&&++_gw%3!=0&&!_cx.HasPendingMessage&&string.IsNullOrWhiteSpace(_aC)){Echo(_dq);return;}_O=
_dD;_dD=0;_a+=_O;_gx();_gy();if(_aj)_bn=!Attached&&(_bn||_o&&!_y&&_c==_b.Build)&&Vector3D.Distance(_k,_w)<_ai+Clearance-4;
_gz();_gA();if(_a-_eI>10)_eO();bool _bX=Attached;if(_dy&&!_bX){_aA=_bR;_bl=_a+0.2;}_dy=_bX;bool _eU=_bl>0&&_a>=_bl;if(_eU)_bl
=0;bool _cL=_eU||_a-_eJ>=1;if(_cL){_eJ=_a;_eV();}if(_cL||_N||_c!=_b.Docked&&_c!=_b.Idle)_eW();_cJ(_bX);if(!string.IsNullOrWhiteSpace(_aC))
_gB(_aC.Trim().ToLower());if(Flying)_gC();_gD();_gE();_gF();_gG();if(_cL||_c!=_eX)_gH();_gI(_aC);bool _aD=_c==_b.Undock
||_c==_b.Dock||_ak,_eY=_o&&!_y&&(_c==_b.Build||_c==_b.Wait)||_bn&&_c==_b.Home,_eZ=_N||_aD||_eY||_c==_b.Home;if(_e!=null&&(_c!=_eH
||_a-_eK>=(_eZ?1:4))){_eK=_a;_eH=_c;long _an=_aL(),_dF=_an!=0?_an:_G!=0?_G:_a1;IGC.SendBroadcastMessage(DockChannel+".dron",new MyTuple<long,
long,long,int>(_e.EntityId,_an!=0&&_an!=_G?-1:Lone?0:_E,_dF,(_eZ?1:0)+(_aD?2:0)+(_eY?16:0)+(_an==0&&_dF!=0&&_Z.ContainsKey(_dF)?4:0)));if(_Z.Count
>0&&!_aD&&(_an==0||_an==_G))IGC.SendBroadcastMessage(DockChannel+".dron",new MyTuple<long,long,long,int>(_e.EntityId,_E,_eR(_gp++ %_Z.Count),
8));}if(_cL){_gJ();_eS(_gK());}Echo(_dq);_dE=(_c==_b.Dock||_c==_b.Undock)&&(!_aj||Out()<15);Runtime.UpdateFrequency=_dE?UpdateFrequency.Update1
:_c==_b.Idle||_c==_b.Docked&&!_N&&(!_u||!_bp||_d.StartsWith("dyzur"))?UpdateFrequency.Update100:UpdateFrequency.Update10;}void _gH(){_eX=_c;
double _e0=_c!=_b.Dead?_gL():0;bool on=_c!=_b.Docked||_N||_e0>0;double r=AntennaRange;if(_c!=_b.Dead&&_aj&&_a-_a0<10){r=Vector3D.Distance(_k,
_w)+_ai;if(!_o&&(_c==_b.Build||_c==_b.Wait&&_u))r=_ao&&_a-_T<10?Math.Max(r,Vector3D.Distance(_k,_aE)+_aF):AntennaRange;r=Math.Min(AntennaRange,
Math.Ceiling((Math.Max(r,_e0)+AntennaSpare)/100)*100);}for(int i=0;i<_X.Count;i++){var a=_X[i];if(!_f(a))continue;if(a.EnableBroadcasting!=on)a.EnableBroadcasting
=on;if(!on||r<=a.Radius+1&&(r>=a.Radius-1||_a-_e1<5))continue;a.Radius=(float)r;_e1=_a;}}_b _eX=_b.Idle;double _e1=-99;bool _dE;int _gw;double
_dD;bool Flying{get{return _c==_b.Undock||_c==_b.Wait||_c==_b.Home||_c==_b.Dock||_c==_b.Build;}}static bool _f(IMyTerminalBlock b){return b!=null&&!b.Closed
&&b.IsFunctional;}void _h(_b s){if(!Flying)_eN=_a;_bU=s==_b.Home;_ak=_bU&&(_ak||_c==_b.Undock||_c==_b.Dock);_a2=-1;_c=s;_az=_a;_al=false;_cF
=0;_bV=-1;_bW=0;_cG=_cE=false;if(s!=_b.Docked)_N=false;if(_f(_e)&&_e.ThrowOut)_e.ThrowOut=false;_dC(s!=_b.Docked);if(s==_b.Build){_t=_i.Go;
_bq=_a4=_a;_v=-1;_A=0;_bY=false;_cM=0;_cN=_a;}if(s==_b.Docked){_cO=_a;_a5=-99;_dG=0;_cP=false;}if(Flying&&_f(_l)){_l.SetAutoPilotEnabled(false);
_l.DampenersOverride=false;}if(s==_b.Docked)_bQ=0;Save();}void _dC(bool on){_bZ=0;_aM.Clear();_cQ=float.NaN;for(int i=0;i<_C.Count;i++)if(!_C[i].Closed)
{_C[i].ThrustOverridePercentage=0;_C[i].Enabled=on;}for(int i=0;i<_ad.Count;i++)if(!_ad[i].Closed){var g=_ad[i];g.Pitch=g.Yaw=g.Roll=0;g.GyroOverride
=false;g.Enabled=on;}for(int i=0;i<_D.Count;i++)if(_f(_D[i]))_D[i].Enabled=false;if(on)for(int i=0;i<_q.Count;i++)if(_f(_q[i]))_q[i].ChargeMode
=ChargeMode.Auto;if(_f(_l))_l.DampenersOverride=true;}void _gB(string c){if(c=="start"||c=="kontynuuj"){if(Attached)_h(_b.Docked);else if(_c!=_b.Build&&
_c!=_b.Wait){_v=-1;_bY=false;_au(_i.Go);_h(_b.Build);}_u=true;_j="";_d="";_a4=_a;Save();}else if(c=="reset"){_a3++;_b0(false,-1,9);_b0(true,
-1,9);_d="stacja i baza zapomnialy zgloszone bloki";}else if(c=="wylot"){_u=false;if(_c!=_b.Docked){_d="wylot dziala tylko z portu";return;}string no=_b1();
if(no!=null){_d=no;return;}_N=true;}else if(c=="dock"){_N=_u=false;if(_c==_b.Build){_j="rozkaz";Save();return;}if(Attached){if(_c!=_b.Docked)
{_d="";_h(_b.Docked);}return;}_d="rozkaz";_bQ=0;_eM=_a;_h(_b.Home);}else if(c=="stop"){_N=_u=false;_d="stop";if(Attached){if(_c!=_b.Docked)
_h(_b.Docked);}else if(_f(_l))_h(_b.Idle);else{_d="hamuje bez Remote Control, zabierz mnie";if(_c!=_b.Dead)_h(_b.Dead);}}else _d="nie znam: "+c;}string
_b1(){return _bh.Length>0?"brakuje: "+_bh:!_f(_l)?"Remote Control uszkodzony":_bS<=0?"baterie wylaczone":_aY==0?"gyro uszkodzone":_bk<_bi
||_cA?"uszkodzony silnik":_Y<ReadyCharge?_e2:null;}const string _e2="bateria sie laduje";bool Lone{get{return!Attached&&(_E==0&&!_ak&&_c!=
_b.Dock&&_c!=_b.Undock||_c==_b.Home&&!_ak&&!_bo&&_a-_a0>10&&_a-_eM>10);}}void _gx(){long _an=Flying?0:_aL();while(_cx.HasPendingMessage){var
m=_cx.AcceptMessage();if(_e3(m)||_gM(m)||m.Tag!=DockChannel+".port")continue;if(!(m.Data is MyTuple<MatrixD,Vector3D,Vector3D,Vector3D,double,MyTuple<bool,
bool,long,long,long,Vector3D>>)){_dx="odebrane dane sa w innym formacie, skrypt nadawcy jest z innej wersji";_cD=_a;continue;}var d=(MyTuple<MatrixD,Vector3D,
Vector3D,Vector3D,double,MyTuple<bool,bool,long,long,long,Vector3D>>)m.Data;long id=d.Item6.Item3;if(_an!=0?id!=_an:d.Item6.Item5!=_E&&!Lone){_dx=_an!=0?
"slysze baze, czekam, az wybierze ten connector":"slysze inna baze niz moja, dock poprosi ja o port";_cD=_a;continue;}if((_c==_b.Dock||_c==_b.Undock||_ak)
&&_G!=0&&id!=_G){if(_a2<0||_a-_dt>3)_a2=_a;_dt=_a;_cC=_dr=false;continue;}if(id==0)continue;_a2=-1;if(_E!=d.Item6.Item5){_E=d.Item6.Item5;
Save();}_s=d.Item1;_cB=d.Item2;_aZ=d.Item3;_w=d.Item4;_ai=d.Item5;_cC=d.Item6.Item1;_dr=d.Item6.Item2;_G=id;_dw=d.Item6.Item4;_eL=d.Item6.Item6.X;
_dv=d.Item6.Item6.Y;_a0=_a;_aj=true;_ds=true;_cD=-99;}if(_a2>=0&&_a-_a2>15&&_a-_dt<3&&_a-_a0>_b2&&!Attached&&(_c==_b.Dock||_c==_b.Undock
||_ak)){_a2=-1;_d="moj port zniknal, zabierz mnie";_h(_b.Dead);}if(_aj&&!_ds&&_O>0){if(!Fresh)_aZ=Vector3D.Zero;Vector3D _gN=_a6(_w)*_O,
p=_s.Translation;double w=_aZ.Length();if(w>1e-6){MatrixD r=MatrixD.CreateFromAxisAngle(_aZ/w,w*_O);_s=MatrixD.CreateWorld(p,Vector3D.TransformNormal(_s.Forward,
r),Vector3D.TransformNormal(_s.Up,r));}_s.Translation=p+_cB*_O;_w+=_gN;}_ds=false;}void _cJ(bool _bX){if(!_bX){_du=true;return;}if(!_du||!_f(_l)
||!Fresh||_G==0||_aL()!=_G)return;_du=false;MatrixD m=_e.OtherConnector.WorldMatrix;_a1=_G;if(_Z.Count>9&&!_Z.ContainsKey(_a1))_Z.Remove(_eR(0));
_Z[_a1]=Vector3D.TransformNormal(_aN(_Q,m.Forward),MatrixD.Transpose(m));Save();}bool _gO(){double d=Out();return d>0&&d<_dH()-1&&(_k-_s.Translation
-_s.Forward*d).Length()<2.5;}long _aL(){return _f(_e)&&_e.Status==MyShipConnectorStatus.Connected?_e4():0;}bool Attached{get{return _e!=null&&!_e.Closed
&&_e.Status==MyShipConnectorStatus.Connected;}}long _e4(){var o=_e.OtherConnector;return o!=null?o.EntityId:0;}const double _b2=30;bool Fresh{get{return
_aj&&_a-_a0<3;}}bool Steady{get{return Fresh&&_cC&&_aZ.Length()<0.005;}}bool Open{get{return _dr&&(_dw==0||_e!=null&&_dw==_e.EntityId);
}}bool Barred{get{return _dv>0;}}double Out(){return Vector3D.Dot(_k-_s.Translation,_s.Forward);}void _dI(){_L((_aj&&_a-_a0<_b2?_cB:Vector3D.Zero)
-_r);_P(_n,Vector3D.Zero);}Vector3D _a6(Vector3D p){return _cB+_aZ.Cross(p-_s.Translation);}double _dH(){Vector3D o=_s.Translation-_w;double
r=_ai+Clearance+7,b=Vector3D.Dot(o,_s.Forward),s=b*b-o.LengthSquared()+r*r;return Math.Max(StandOff,s>0?-b+Math.Sqrt(s):0);}void _eO(){_eI=_a;_bZ=0;_aM.Clear();
_C.Clear();_ad.Clear();_q.Clear();_X.Clear();_bP.Clear();_D.Clear();_bg.Clear();_l=null;_e=null;GridTerminalSystem.GetBlocks(_bO);for
(int i=0;i<_bO.Count;i++){var b=_bO[i];if(b.CubeGrid!=Me.CubeGrid)continue;if(b is IMyThrust)_C.Add((IMyThrust)b);else if(b is IMyGyro)_ad.Add((IMyGyro)b);
else if(b is IMyBatteryBlock)_q.Add((IMyBatteryBlock)b);else if(b is IMyRadioAntenna)_X.Add((IMyRadioAntenna)b);else if(b is IMyBeacon)_bP.Add((IMyBeacon)b);
else if(b is IMyShipWelder)_D.Add((IMyShipWelder)b);else if(b is IMyInteriorLight){if(!b.CustomName.Contains("Ignore"))_bg.Add((IMyInteriorLight)b);}else
if(b is IMyRemoteControl)_l=(IMyRemoteControl)b;else if(b is IMyShipConnector)_e=(IMyShipConnector)b;}if(_C.Count>_bi)_bi=_C.Count;_bh
=(_l==null?"Remote Control, ":"")+(_e==null?"connector, ":"")+(_C.Count==0?"silniki, ":"")+(_ad.Count==0?"gyro, ":"")+(_q.Count==0?"bateria, ":"")+(_X.Count
==0?"antena, ":"")+(_D.Count==0?"spawarka, ":"");}void _eV(){double _dJ=0,_ae=0;_bS=_cy=0;for(int i=0;i<_q.Count;i++)if(_f(_q[i])&&_q[i].Enabled)
{_ae+=_q[i].CurrentStoredPower;_dJ+=_q[i].MaxStoredPower;_bS+=_q[i].MaxOutput;double io=_q[i].CurrentInput-_q[i].CurrentOutput;_cy+=io>0?io*0.8
:io;}_Y=_dJ>0?_ae/_dJ:0;if(_f(_l)&&_bl<=0)_aA=Math.Max(1,_l.CalculateShipMass().PhysicalMass);if(_aL()==0&&_bl<=0){if(_f(_l))_bR=_aA;else _aA
=_bR;}if(_c==_b.Docked)_gP();if(_aa.Count==0)_cR();else _e5();string _br=(Room*1000).ToString("0")+" L";if(_br!=_dK&&_aa.Count>0){_dK
=_br;_S("LADOWNOSC "+_br);}}string _dK="";void _eW(){bool rc=_f(_l);MatrixD m=rc?_l.WorldMatrix:Me.WorldMatrix;_k=rc?_l.CenterOfMass:Me.GetPosition();
_r=rc?_l.GetShipVelocities().LinearVelocity:(Vector3D)Me.CubeGrid.LinearVelocity;_n=_f(_e)?_e.WorldMatrix.Forward:m.Backward;_Q=_aN(m.Up,_n);_ah[0]=m.Right;
_ah[1]=m.Left;_ah[2]=m.Up;_ah[3]=m.Down;_ah[4]=m.Backward;_ah[5]=m.Forward;if(_a>=_bZ)_e6();double _cS=double.MaxValue;for(int k=0;k<6;k++)_cS=Math.Min(_cS,
_bj[k]);_cA=_cS<1;_aB=_cS*MaxPush/_aA;}double _bZ;List<int>_cT=new List<int>();List<float>_aM=new List<float>();float _cQ=float.NaN,_e7,_e8;void _e6()
{_bZ=_a+0.5;_cQ=float.NaN;for(int k=0;k<6;k++)_bj[k]=0;_bk=0;_aY=0;_cT.Clear();_aM.Clear();for(int i=0;i<_C.Count;i++){if(!_f(_C[i])){_cT.Add(0);
_aM.Add(0);continue;}int _M=_gQ(_C[i]);_cT.Add(_M);_aM.Add(_C[i].ThrustOverridePercentage);if(_e9(_C[i])){_bk++;_bj[_M]+=_C[i].MaxEffectiveThrust;
}}for(int i=0;i<_ad.Count;i++)if(_e9(_ad[i]))_aY++;}bool _e9(IMyTerminalBlock b){return _f(b)&&(!Flying||_a-_eN<1||b.IsWorking);}int _gQ(IMyThrust
t){Vector3D d=t.WorldMatrix.Backward;for(int k=0;k<5;k++)if(Vector3D.Dot(d,_ah[k])>0.7)return k;return 5;}void _gC(){if(!_f(_l)||_aY==0||_cA){if(_aL()
!=0){_d="awaria przed odpieciem, zostaje";_h(_b.Docked);return;}_d=!_f(_l)?"brak Remote Control, zabierz mnie":_aY==0?"gyro zniszczone, zabierz mnie"
:"brak ciagu w jedna strone, zabierz mnie";_h(_b.Dead);return;}Vector2 r=_l.RotationIndicator;if(_l.IsUnderControl&&(_l.MoveIndicator.LengthSquared()>0.01f
||r.LengthSquared()>0.01f||Math.Abs(_l.RollIndicator)>0.01f)){_d="przejales stery";_u=false;_h(_b.Idle);return;}if((_c==_b.Home||_z)&&_Y<SosCharge)
{_d="malo pradu, zabierz mnie";_h(_b.Dead);return;}if(_c!=_b.Wait&&_c!=_b.Build)return;string _a7=_Y<HomeCharge?"malo pradu":_bk<_bi?"uszkodzony silnik"
:null;if(_a7==null&&_c==_b.Build)_a7=!_cU()?"uszkodzona spawarka":_a-Math.Max(_T,0)>20?_o?"nie slysze statku do naprawy":"nie slysze stacji budowy":null;
if(_a7!=null){if(_c==_b.Build){if(_j.Length==0)_j=_a7;}else{_d=_a7;_h(_b.Home);}}}void _gD(){_z=_c==_b.Wait;_bs=_eG;switch(_c){case _b.Build:
if(Attached){_d="";_h(_b.Docked);break;}Build();break;case _b.Idle:if(_f(_e)&&_e.Status==MyShipConnectorStatus.Connected){_d="";_h(_b.Docked);}break;
case _b.Docked:if(!_f(_e)||_e.Status!=MyShipConnectorStatus.Connected){_d="odpiety recznie";_h(_b.Idle);break;}if(!_cP){if(_a>=_cV){_cV=_a+0.5;
_cP=!_gR();}if(!_cP)break;}if(_u&&!_N&&_a>=_dG){_cW=false;_gS();_dG=_cW?0:_a+0.9;}if(!_N)break;string no=_b1();if(no
!=null){_d=no;_N=false;break;}if(!Steady||_G!=_aL()){_z=true;_d=Fresh?"czekam, az baza przestanie sie obracac":"brak sygnalu bazy";break;}if(!Open
||Barred){_z=true;_d=Open?"czekam: wylot z portu zasloniety":"czekam: port bez pradu";break;}_d="";_dL();_h(_b.Undock);break;case _b.Undock:if(Attached)
{if(!Steady||!Open||Barred){_h(_b.Docked);_N=true;break;}_bZ=0;_eV();_eW();string _a8=_b1();if(_a8!=null){_d=_a8;_h(_b.Docked);break;}_e.Disconnect();
break;}if(_fa(true)){_bT=_k-_w;_h(_b.Wait);}break;case _b.Wait:if(Attached){_d="";_h(_b.Docked);break;}if(_a9&&_gT())break;if(_u&&_a-_az>
0.1){string _cX=_fb();if(_cX==null&&_o&&!ShipSteady)_cX="czekam, az statek stanie";if(_cX==null){_d=_j="";_h(_b.Build);break;}_d=_cX;if(_a-_az
>30){_h(_b.Home);break;}}if(!Fresh){_dI();break;}double _b3=_ai+Clearance+7,_ae=_bT.Length();if(_ae>1&&_ae<_b3)_bT*=_b3/_ae;_b4(_w+_bT,_a6(_w));
_P(_n,Vector3D.Zero);break;case _b.Home:if(Attached){_d="";_h(_b.Docked);break;}if(!_f(_e)){_d="connector uszkodzony, nie zadokuje";_h(_b.Idle);break;
}if(_bQ>=MaxTries){_d="nie moge zadokowac, zabierz mnie";_h(_b.Dead);break;}if(!Fresh){double _aD=Vector3D.Distance(_k,_w),_fc=_ai+150;if(_bo&&_aj
&&_aD>_fc+20){_d="wracam w zasieg bazy";_b4(_w+(_k-_w)*(_fc/_aD),Vector3D.Zero);_P(_n,Vector3D.Zero);break;}_bo=false;_dI();_z=true;_d="czekam na sygnal portu";
break;}_bo=false;if(_bU){_bU=_ak=false;Save();if(_gO()){_dL();_h(_b.Dock);_al=true;break;}}if(_d.StartsWith("czekam")||_d.StartsWith("wracam w"))
_d="";Vector3D f=_s.Forward,q=_s.Translation+f*_dH(),qv=_a6(q);_b4(q,qv);_P(-f,Vector3D.Zero);if(Vector3D.Distance(_k,q)>1.5||(_r-qv).Length()
>0.3||Vector3D.Dot(_n,f)>-0.998)break;if(!Open||Barred){_z=true;_d=Open?"czekam: wylot z portu zasloniety":"czekam: port zajety albo bez pradu";break;}if(!Steady)
{_z=true;_d="czekam, az baza przestanie sie obracac";break;}_dL();if(_Z.ContainsKey(_G))_aK=_Z[_G];else _aK=Math.Abs(_aK.X)
>Math.Abs(_aK.Y)?new Vector3D(Math.Sign(_aK.X),0,0):new Vector3D(0,_aK.Y<0?-1:1,0);_h(_b.Dock);break;case _b.Dead:if(_aL()!=0){_d="";_h(_b.Docked);
break;}if(!_f(_l)){_L(-_r);_dz=true;}else if(_dz){_dz=false;_dC(true);}break;case _b.Dock:if(!_f(_e))_aO("connector uszkodzony, odlatuje");
else if(_e.Status==MyShipConnectorStatus.Connected){if(_aL()==_G){_d="";_h(_b.Docked);break;}_e.Disconnect();_aO("to nie moj port, odlatuje");}
if(!Fresh)_aO("zgubiony sygnal portu, odlatuje");else if(!Open)_aO("port zajety albo bez pradu, odlatuje");else if(_eL<Out())_aO("cos stoi przed portem, odlatuje");
else if(!Steady)_aO("baza sie rusza, odlatuje");bool _ba=!_al&&_e.Status==MyShipConnectorStatus.Connectable;long o=_ba?_e4():0;if(o!=0&&o!=_G){_aO("to nie moj port, odlatuje");
_ba=false;}if(!_ba)_bV=-1;else if(_bV<0)_bV=_a;if(_fa(_al)&&_al){_h(_b.Home);_bU=_ak=false;Save();break;}if(_ba&&!_al&&(_cE||_a-_bV
>3))_e.Connect();break;}}void _gG(){if(!_f(_e)||Attached)return;bool on=!(_c==_b.Undock||_c==_b.Dock&&_al||_ak)||_aj&&Vector3D.Dot(_e.GetPosition()
+_n*ConnectorFace-_s.Translation,_s.Forward)>6;if(_e.Enabled!=on)_e.Enabled=on;}void _aO(string _dM){if(_al)return;_al=true;_az=_a;_bQ++;_d
=_dM;}void _dL(){_aK=Vector3D.TransformNormal(_aN(_Q,_s.Forward),MatrixD.Transpose(_s));}bool _fa(bool _b5){Vector3D f=_s.Forward,up=_aN(Vector3D.TransformNormal(_aK,
_s),f);Vector3D c=_f(_e)?_e.GetPosition()+_n*ConnectorFace-_k:_n*2;Vector3D _bt=_s.Translation+f*Vector3D.Dot(c,_n)-up*Vector3D.Dot(c,_Q)+f.Cross(up)*
Vector3D.Dot(c,_n.Cross(_Q));Vector3D x=_k-_bt,u=_r-_a6(_bt);double d=Vector3D.Dot(x,f);bool _ba=!_b5&&d<6;if(_ba)_bs=_cw;Vector3D _bu=x-f*d,_M=_bu
*(_ba?-0.8:-0.4);double _aG=_bu.Length(),l=_M.Length(),_gU=Vector3D.Dot(_n,-f),_H;if(l>1)_M/=l;_P(-f,up);if(_b5){if(_a-_a0>_b2){_z=true;_d
="czekam na sygnal portu";_L(-_r);return false;}if(_dv>Out()){_z=true;_d="czekam: droga od portu zaslonieta";_L(_M-u);return false;}if(_d.StartsWith("czekam"))
_d="";_H=d<3?1.5:CorridorSpeed;_L(f*Math.Min(_H,0.6+_aB*(_a-_az))+_M-u);return Vector3D.Dot(_k-_s.Translation,f)>_dH()-1;}_H=-Math.Min(CorridorSpeed,
Math.Sqrt(DockSpeed*DockSpeed+2*Math.Min(0.15,0.2*_aB)*Math.Max(0,Math.Min(d,6)-1.5)+2*Math.Min(0.4,0.25*_aB)*Math.Max(0,d-6)));double _gV=d>2.5?0.15+0.05*d:d>
1.5?0.04:0.1;_cE=_aG<_gV&&_gU>0.998&&(d>8||Vector3D.Dot(_Q,up)>0.998);if(!_cE){_H=d<2?0.2:0;_cG=false;}else{_H=Math.Max(_H,-Math.Max(0,d+0.1));double
_fd=-Vector3D.Dot(u,f);if(_fd>0.05)_cG=true;if(d<0.5&&_fd<0.03&&(_cG||d<0.05)){_bW+=_O;_H=0;}else if(_bW<0.7)_bW=0;if(_bW>=0.7)_H=0;
}_L(f*_H+_M-u);_cF=d<1?_cF+_O:0;if(_cF>10||_a-_az>180)_aO("poprawiam podejscie nr "+(_bQ+2));return false;}void _b4(Vector3D q,Vector3D pv)
{Vector3D e=q-_k;double d=e.Length(),a=0.55*_aB,_dN=1.5;double sp=Math.Min(Cruise,Math.Sqrt(a*a*_dN*_dN+2*a*d)-a*_dN);Vector3D _H=d>0.01?e/d*sp:Vector3D.Zero;
_L(_gW(_gX(_gY(_H+pv,d),d),d)-_r);}Vector3D _gY(Vector3D _U,double _bb){return _aj?Round(_U,_bb,_w,_ai+Clearance,_a6(_w),
_bn||_o&&!_y&&_c==_b.Build):_U;}Vector3D _gW(Vector3D _U,double _bb){return Near?Round(_U,_bb,_g.Hull,_g.R+Clearance,_g.V,true)
:_U;}Vector3D _gX(Vector3D _U,double _bb){return _b6?Round(_U,_bb,_bv,_bw,Vector3D.Zero,true):_U;}Vector3D Round(Vector3D _U,double _bb,Vector3D
c,double R,Vector3D bv,bool _gZ){Vector3D w=_U-bv,q=_k-c;double _b7=q.Length(),s=w.Length();if(_b7<1||s<0.01)return _U;Vector3D qn=q/_b7,wn=w/s;if(_b7<R
-4)return!_gZ&&Vector3D.Dot(qn,wn)>0.3?_U:bv+qn*3;double _dO=-Vector3D.Dot(q,wn);if(_dO<=0||_dO>_bb)return _U;Vector3D _dP=q+wn*_dO;if(_dP.Length()
>=R)return _U;Vector3D m=_dP.Length()>0.5?_dP:Vector3D.CalculatePerpendicularVector(qn);m=_aN(m,qn);double _dQ=Math.Min(1,R/_b7),_g0=Math.Sqrt(1-_dQ*_dQ);double
_g1=_b7<3*R?Math.Min(s,Math.Max(3,Math.Sqrt(0.55*_aB*R))):s;return bv+(m*_dQ-qn*_g0)*_g1;}void _L(Vector3D dv){_bx=dv+_r;Vector3D a=dv/_bs;double _b8=
_bx.Length(),_bc=_eF;if(_r.Length()<0.01&&_b8>0.01&&_a>=_cY)_cY=_a+0.15;if(_c!=_b.Build||_b8<0.03||Vector3D.Dot(_r,_bx)>0.2*_b8*_b8)_dR=_a;else
if(_a-_dR>0.4){_bc=Math.Min(_go,_eF+1.2*(_a-_dR-0.4));_cY=_a+0.15;}if(_a<_cY&&a.Length()<_bc&&_b8>0.01)a=Vector3D.Normalize(_bx)*_bc;double
mw=0;for(int k=0;k<6;k++){double _by=Vector3D.Dot(a,_ah[k])*_aA;_cz[k]=_by>0&&_bj[k]>0?Math.Min(MaxPush,_by/_bj[k]):0;mw+=_cz[k]*_bj[k]*_gn
/1e6;}double _g2=mw>_bS*MaxPush?_bS*MaxPush/mw:1;if(_aM.Count!=_C.Count)_e6();for(int i=0;i<_C.Count;i++){float o=(float)(_cz[_cT[i]]*_g2),
_cZ=_aM[i];if(o<0.002f)o=0;if(Math.Abs(_cZ-o)<=0.004f&&(o!=0||_cZ==0)||!_f(_C[i]))continue;_C[i].ThrustOverridePercentage=o;_aM[i]=o;}}void _P(Vector3D _fe,
Vector3D up){Vector3D x=_n.Cross(_fe);double s=x.Length(),c=Vector3D.Dot(_n,_fe),_c0=Math.Atan2(s,c);Vector3D w=s>1e-6?x/s*_dS(_c0):c<0?_Q*_dS(Math.PI):Vector3D.Zero;
if(up!=Vector3D.Zero&&_c0<0.8){Vector3D p=_aN(up,_n);w+=_n*_dS(Math.Atan2(Vector3D.Dot(_Q.Cross(p),_n),Vector3D.Dot(_Q,p)));}if(w.Length()<0.001)w=_n*((long)_a
%2==0?0.001:-0.001);w*=AttitudeSign;float gx=(float)Vector3D.Dot(w,_ah[0]),gy=(float)Vector3D.Dot(w,_ah[2]),gz=(float)Vector3D.Dot(w,_ah[4]);if(Math.Abs(gx-_cQ)
<0.0005f&&Math.Abs(gy-_e7)<0.0005f&&Math.Abs(gz-_e8)<0.0005f)return;_cQ=gx;_e7=gy;_e8=gz;for(int i=0;i<_ad.Count;i++){var g=_ad[i];if(!_f(g))continue;Vector3D
l=Vector3D.TransformNormal(w,MatrixD.Transpose(g.WorldMatrix));g.Pitch=(float)l.X;g.Yaw=(float)l.Y;g.Roll=(float)l.Z;g.GyroOverride=true;}}static double _dS(double
_c0){return MathHelper.Clamp(_c0*1.5,-0.7,0.7);}static Vector3D _aN(Vector3D v,Vector3D _dT){Vector3D r=v-_dT*Vector3D.Dot(v,_dT);return r.LengthSquared()>1e-8
?Vector3D.Normalize(r):Vector3D.CalculatePerpendicularVector(_dT);}enum _i{Go,In,Work,Out}const double _dU=0.171,_hC=1.3;const double _g3=1.5;const double
_b9=3;class _ap{public string Part;public int Count;}IMyBroadcastListener _eP,_eQ;class _bd{public MatrixD Grid;public string[]F;public double T=-99;public
bool New,Shift,Mine,Free,Job;public long From;public Vector3D Hull,V,W;public double R;public bool Held;}_bd _dV=new _bd(),_aq=new _bd(),_g=new _bd();
bool _o;bool _y,_bo;bool _bn;bool _b6;Vector3D _bv;int _ff=-1;double _dW;double _bw,_dX,_cN;bool _u,_ao;bool _bY,_c1;string
_j="",_aH="",_dY="";double _T=-99,_a4,_aF;MatrixD _ar;Vector3D _aE;Vector3I _fg,_fh,_c2,_ca;int _c3,_bz,_I=-1,_cb,_c4;
const double _g4=WeldGap+_dU+1.2;double _dZ,_d0;const double _g5=0.3,_g6=3,_g7=1.1,_g8=0.25;int _av;double _d1;double _fi,
_aP;bool _bA;bool _fj,_bp=true;double _fk=-99,_fl;List<_ap>_F=new List<_ap>(),_c5=new List<_ap>();_i _t;int _v=-1,_a3;int _aQ
=-1,_c6;Vector3I _d2;Vector3I _aI,_ab,_c7,_cc;const double _g9=0.8;Vector3D _V;double _bq,_d3,_aR,_d4,_A,_fm=-99,
_cM;int _d5,_d6,_d7;bool HasJob{get{return _ao&&_bp&&_I>=0&&!Left&&_a-_T<5;}}bool Left{get{return _I==_aQ&&_ca==_d2;
}}void _gy(){_fn(_eP,_dV,false);_fn(_eQ,_aq,true);_ha();if(_a>_g.T&&_a-_g.T<_b2)_g.Hull+=_g.V*_O;var j=Job();if(j.New)
_fo(j);if(_o){_aE=ShipAt;_aF=ShipR+Clearance;if(_ao&&_a>_T)_ar.Translation+=_fp(_ar.Translation)*_O;}}_bd Job(){return!_o?_dV:_y?
_g:_aq;}Vector3D ShipAt{get{return _y?_g.Hull:_w;}}double ShipR{get{return _y?_g.R:_ai;}}bool ShipFresh{get{return _y?_a-_g.T<
3:Fresh;}}bool ShipHeld{get{return _y?_g.Held:_cC;}}double ShipTurn{get{return(_y?_g.W:_aZ).Length();}}bool ShipSteady{get{return ShipFresh&&ShipHeld
&&ShipTurn<0.005;}}Vector3D _fp(Vector3D p){return!_y?_a6(p):ShipFresh?_g.V+_g.W.Cross(p-_g.Hull):_a-_g.T<_b2?_g.V:Vector3D.Zero;
}bool Near{get{return _g.R>0&&_a-_g.T<120;}}void _gr(string s){Vector3D at=Vector3D.Zero;double r=0;foreach(var x in s.Split(';')){if(x.StartsWith("poz="))
_fq(x.Substring(4),out at);else if(x.StartsWith("promien="))_cd(x.Substring(8),out r);}if(r>0){_g.Hull=at;_g.R=r;_g.T=-30;}}bool _hb(Vector3D
p,double r){return _fr(p,r).Length==0;}const double _hc=4;string _fr(Vector3D p,double r){double a=r+_ai+2*Clearance+_hc-Vector3D.Distance(p,
_w),b=_b6?r+Clearance+_bw+15-Vector3D.Distance(p,_bv):-1;return a>=0?"za blisko bazy drona, odlec "+(int)(a+1)+" m":b>=0?"za blisko stacji budowy, odlec "
+(int)(b+1)+" m":"";}bool _gM(MyIGCMessage m){if(m.Tag!=NetChannel+".praca")return false;if(!(m.Data is MyTuple<MatrixD,string,MyTuple<Vector3D,double,Vector3D,
Vector3D,bool>>))return true;var d=(MyTuple<MatrixD,string,MyTuple<Vector3D,double,Vector3D,Vector3D,bool>>)m.Data;var f=(d.Item2??"").Split('|');var s=d.Item3;if
(!HelpOthers||m.Source==_E||f.Length<12||f[0]!="W1"||f[10]!=m.Source.ToString()||f[9]!=Me.EntityId.ToString())return true;if(!(s.Item2>0&&s.Item2<2000)||!s.Item1.IsValid()
||!s.Item3.IsValid()||!s.Item4.IsValid()||!d.Item1.IsValid()||!_hd(f))return true;if(_m==0&&_a<15&&_u&&_E!=0){_m=m.Source;_ce=_B;}if(m.Source
!=_m)return true;var j=_g;j.From=m.Source;j.Grid=d.Item1;j.F=f;j.T=_a;j.New=j.Shift=j.Mine=true;j.Job=f[7].Split(';').Length>6;j.Hull=s.Item1;j.R=s.Item2;
j.V=s.Item3;j.W=s.Item4;j.Held=s.Item5;return true;}static bool _hd(string[]f){try{int.Parse(f[1]);int.Parse(f[2]);var b=f[5].Split(',');_af(b,0);_af(b,3);b=f[7].Split(';');
var n=new List<_ap>();if(b.Length>6){int.Parse(b[0]);_af(b[1].Split(','),0);_af(b[2].Split(','),0);int.Parse(b[3]);int.Parse(b[4]);_c8(b[6],n);if(b.Length>7)
int.Parse(b[7]);if(b.Length>8)_af(b[8].Split(','),0);}foreach(var x in f[8].Split(';'))_c8(x,n);return true;}catch(Exception){return false;}}double _gL()
{double r=0;foreach(var c in _as)if(c.Key!=_be&&(_B-c.Value.Heard<_c9||c.Key==_m))r=Math.Max(r,Vector3D.Distance(_k,c.Value.At)+c.Value.R);
return _m!=0&&_m==_g.From&&Near?Math.Max(r,Vector3D.Distance(_k,_g.Hull)+_g.R):r;}void _fn(IMyBroadcastListener from,_bd j,bool _aS){while
(from.HasPendingMessage){var m=from.AcceptMessage();if(!(m.Data is MyTuple<MatrixD,string>))continue;var d=(MyTuple<MatrixD,string>)m.Data;var f=d.Item2.Split('|');
if(f.Length<(_aS?11:11)||f[0]!=(_aS?"W1":"W2")||_aS&&f[10]!=_E.ToString())continue;if(!_aS){if(_cf!=0&&m.Source!=_cf)continue;_cf=m.Source;
if(f[9]==Me.EntityId.ToString()&&f[10]!=_d8.ToString())continue;}j.Grid=d.Item1;j.F=f;j.T=_a;j.New=true;j.Shift=f.Length>9;j.Mine=!j.Shift||f[9]==Me.EntityId.ToString();
j.Job=f[7].Split(';').Length>6;j.Free=j.Shift&&f[9]=="0"&&j.Job&&(f.Length<12||f[11]=="0"||f[11]==Me.OwnerId.ToString());if(_aS)continue;var b=f[6].Split(',');Vector3D
lo=Vector3D.Transform((Vector3D)_af(b,0)*2.5,j.Grid),hi=Vector3D.Transform((Vector3D)_af(b,3)*2.5,j.Grid);_bv=(lo+hi)/2;_bw=Vector3D.Distance(lo,hi)/2+2.2+_b9
+6;_b6=true;}}void _ha(){if(_c==_b.Build&&(_t!=_i.Go||_bY))return;bool _fs=_a-_aq.T<5;bool _H=_fs&&_aq.Job&&(_aq.Mine||_aq.Free
&&(_c!=_b.Build||_o&&!_y));if(_m!=0&&_m!=_E){if(_he)_cg("moja baza wzywa");else if(_g.From==_m&&_a-_g.T<5&&!_hb(_g.Hull,
_g.R))_cg("za blisko mojej bazy");}bool _da=_m!=0&&_m!=_E&&_g.From==_m,_ae=_da&&_a-_g.T<5&&_g.Job;if(_da?_ae:_H)_dX=
_a;bool _ch=_u&&_da&&(_ae||_y&&_a-_dX<10);bool _ci=_ch||_u&&!_da&&(_H||_o&&!_y&&_a-_dX<10&&(!_fs||_aq.Mine||_aq.Free));if(_ci
==_o&&_ch==_y)return;_o=_ci;_y=_ch;_bo|=_ch;Save();_S(_ch?"NAPRAWA innego statku":_ci?"NAPRAWA statku":"koniec naprawy");_v=_aQ=_I=-1;
_F.Clear();_c5.Clear();_a4=_cN=_a;var j=Job();_ao=j.F!=null;_T=j.T;if(_ao)_fo(j);if(!_ci){_aE=_bv;_aF=_bw;}if(!_ci&&_c==_b.Build
&&_j.Length==0&&_a-_dV.T>5)_j="naprawione";}void _fo(_bd j){var f=j.F;j.New=false;_ar=j.Grid;_T=j.T;_ao=true;_fj=j.Shift;_bp=j.Mine;_c3
=int.Parse(f[1]);_bz=int.Parse(f[2]);_bA=f[3]=="1";_aH=f[4];var b=f[5].Split(',');_fg=_af(b,0);_fh=_af(b,3);if(!_o){_aE=_bv;_aF=_bw;}b=f[7].Split(';');
int _cZ=_I;_F.Clear();if(b.Length<7)_I=-1;else{_I=int.Parse(b[0]);_c2=_af(b[1].Split(','),0);_ca=_af(b[2].Split(','),0);_cb=int.Parse(b[3]);
_c4=int.Parse(b[4]);_dY=b[5];_c8(b[6],_F);_fi=b.Length>7?int.Parse(b[7])/10.0:0;_c7=b.Length>8?_af(b[8].Split(','),0):Vector3I.Zero;}if(_I
!=_cZ)_aQ=-1;_c5.Clear();b=f[8].Split(';');for(int i=0;i<b.Length;i++)_c8(b[i],_c5);}static Vector3I _af(string[]f,int i){return new Vector3I(int.Parse(f[i]),
int.Parse(f[i+1]),int.Parse(f[i+2]));}static void _c8(string s,List<_ap>to){var f=s.Split(',');for(int i=0;i<f.Length;i++){int k=f[i].IndexOf('*');if(k>0)to.Add(new
_ap{Part=f[i].Substring(0,k),Count=int.Parse(f[i].Substring(k+1))});}}Vector3D At(Vector3I c){return Vector3D.Transform((Vector3D)c*2.5,_ar);}bool _cU(){for
(int i=0;i<_D.Count;i++)if(_f(_D[i]))return true;return false;}const string _d9="buduje inny dron, czekam na kolej",_ea="czekam na kolej do naprawy";
void _gA(){_ft=HelpOthers;if(_db==null)_db=_fr;_hf(_O);string no=_b1();bool _cj=no==null&&_c!=_b.Home&&_c!=_b.Dock&&(_c!=_b.Docked||
_Y>=WorkCharge);if(_cj)_fl=_a;bool _aT=_u&&_E!=0&&_c!=_b.Idle&&_c!=_b.Dead&&_cU()&&(no==null||no==_e2||_m!=0&&_c!=_b.Docked);if(_m
==0&&_aT&&_a<15&&_a-_aq.T<2&&_aq.Mine){_m=_E;_ce=_B;}if(_a-_fl>60)_cg("laduje baterie");_fu=_c==_b.Build?1000:0;_hg(_aT,
_cj,_E,_k,_w);if(!_fj||!_u||_bA||_o||!_cj||_a-_fk<5)return;_fk=_a;_b0(false,-1,10);}string _fb(){if(_o)return!_ao||_a-_T>
10?"nie slysze statku do naprawy":_aH.Length>0?"naprawa czeka: "+_aH:!_bp?_ea:!HasJob?"statek nie daje bloku":null;bool _aT=_a-_aq.T<30;string
_fv=_B-_fw<25?"statek wzywa, ale stoi "+_fx:"nie ma nic do naprawy";if(_aT&&!_b6)return"dyzur, "+_fv;if(!_ao||_a-_T>10)return"nie slysze stacji budowy";
if(_bA&&_aT)return"dyzur: BUDOWA GOTOWA, "+_fv;if(_bA){_u=false;Save();return"BUDOWA GOTOWA";}if(!_bp)return _d9;if(!HasJob)return"stacja nie daje bloku"
+(_aH.Length>0?": "+_aH:"");double d=Vector3D.Distance(_aE,_w),_b3=_aF+_ai+Clearance+15;if(d<_b3)return"stacja za blisko bazy: "+d.ToString("0")
+" m, trzeba "+_b3.ToString("0")+" m";return null;}void _au(_i p){_t=p;_bq=_a;if(p!=_i.Work)_dc(false);Save();}void _dc(bool on){for(int i=0;i<_D.Count;
i++)if(_f(_D[i])&&_D[i].Enabled!=on)_D[i].Enabled=on;}void _ck(int _cl,int _aU,bool _fy=false){if(_fy&&_a-_fm<1)return;if(!_fy)_a3++;
_fm=_a;_b0(_o,_cl,_aU);}void _b0(bool _aS,int _cl,int _aU){if(_aS&&_y)_bB(_g.From,"SPAW","blok="+_cl+";co="+_aU+";nr="+_a3);else if
(_aS)IGC.SendBroadcastMessage(DockChannel+".fixed",new MyTuple<long,int,int,int>(_E,_cl,_aU,_a3));else IGC.SendBroadcastMessage(Channel+".weld",new MyTuple<long,
long,int,int,int,MyTuple<Vector3I,Vector3I>>(_cf,_d8,_a3,_cl,_aU,new MyTuple<Vector3I,Vector3I>(_aI,_ab)));}Vector3D _hh(Vector3D
t,Vector3D f,Vector3D up){Vector3D c=Vector3D.Zero;for(int i=0;i<_D.Count;i++)if(_f(_D[i])){c=_D[i].GetPosition()+_D[i].WorldMatrix.Forward
*(_g3-_dU)-_k;break;}return t-f*Vector3D.Dot(c,_n)-up*Vector3D.Dot(c,_Q)-f.Cross(up)*Vector3D.Dot(c,_n.Cross(_Q));}void Build(){Vector3D sv=_o?_fp(_k)
:Vector3D.Zero;if(_bY){if(_cM==0){_V=_n;_cM=1;_fz=_k;}_P(_V,Vector3D.Zero);_bs=_cw;Vector3D _eb=_k-_fz,_hi=_eb-_V*Vector3D.Dot(_eb,_V);
_L(_V*Math.Min(2,0.3+0.2*(_a-_bq))-_hi*0.8+sv-_r);if(_eb.Length()>60||_ao&&Vector3D.Distance(_k,_aE)>_aF){_bY=false;_cM=0;if(!_u&&_j.Length
==0)_j="po rekompilacji";_au(_i.Go);}return;}if(!_ao){_z=true;_P(_n,Vector3D.Zero);_L(sv-_r);if(_j.Length>0){_d=_j;_h(_b.Home);}return;
}if(_J.Count==0||_a-_a5>20){_a5=_a;_cR();}if(_j.Length==0&&!_bp&&!(_o&&Job().Free)&&_a-_T<5)_j=_o?_ea:_d9;if(_o){bool
_dd=Vector3D.Distance(_k,_aE)<_aF;bool ok=_dd?ShipFresh&&ShipHeld&&ShipTurn<0.02:ShipSteady;if(ok)_cN=_a;if(_j.Length==0){if(_I<0&&_aH.Length
>0)_j="naprawa czeka: "+_aH;else if(!ShipFresh||_a-_T>5){if(_dd||_a-_T>20)_j="nie slysze statku do naprawy";}else if(_a-_cN>(_dd?3:90))_j
="statek nie stoi dla drona";}if(_t==_i.Go&&!ok&&!_dd&&_j.Length==0){_z=true;_P(_n,Vector3D.Zero);_L(sv-_r);return;}}if(_t==_i.Go){if(_j.Length==
0&&_bA)_j="BUDOWA GOTOWA";if(_j.Length==0&&!_u)_j="po rekompilacji";if(HasJob||!_o&&_a-_T<5)_a4=_a;else if(_j.Length==0&&_a-_a4>20)_j
=(_o?"naprawione":"stacja nie daje bloku")+(_aH.Length>0?": "+_aH:"");if(_j.Length==0&&HasJob&&!_hj())_j="po komponenty";if(_j.Length>0){
_d=_j;_j="";_h(_b.Home);return;}if(!HasJob){_z=true;_P(_n,Vector3D.Zero);_L(sv-_r);return;}if(_I!=_v||_c2!=_aI||_ca!=_ab||_c7
!=_cc){_v=_I;_aP=_fi;_aI=_c2;_ab=_ca;_cc=_c7;_bq=_a;Vector3D f0=Vector3D.TransformNormal((Vector3D)_ab,_ar),_aw=Vector3D.Zero;
double _fA=-9;for(int k=0;k<6;k++){Vector3D a=k<2?_ar.Right:k<4?_ar.Up:_ar.Forward;if(k%2==1)a=-a;if(Math.Abs(Vector3D.Dot(a,f0))>0.5)continue;double z=Vector3D.Dot(a,
_Q);if(z>_fA){_fA=z;_aw=a;}}_V=_aw;}}Vector3D f=Vector3D.TransformNormal((Vector3D)_ab,_ar);Vector3D _hk=At(_aI)+f*1.25+Vector3D.TransformNormal((Vector3D)_cc,
_ar)*_g9;Vector3D _bt=_hh(_hk+f*(WeldGap+_dU-_A),f,_V);Vector3D _at=(Vector3D)_ab;Vector3I _hl=_at.X+_at.Y+_at.Z>0?_fh:_fg;double _bC=Vector3D.Dot((Vector3D)(_hl
-_aI),_at)*2.5;Vector3D x=_k-_bt;double d=Vector3D.Dot(x,f);Vector3D _bu=x-f*d,_M=_bu*-0.8;double _aG=_bu.Length(),l=_M.Length();if(l>1.5)_M*=1.5/l;bool
_de=Vector3D.Dot(_n,f)>0.998&&Vector3D.Dot(_Q,_V)>0.998;_df=Vector3D.TransformNormal(x,MatrixD.Transpose(_ar));_cm=d;_ec=_aG;_fB=f;bool _fC
=_bC<=0&&_aP==0;if(_t!=_i.Go)_bs=_cw;switch(_t){case _i.Go:_A=0;if(Vector3D.Dot(_n,f)>0.99&&d>_bC+1.5&&Vector3D.Distance(_k,_aE)<_aF+6){_bs=
_cw;_P(f,_V);double h=_bC+_b9-d;double v0=Math.Min(6,Math.Sqrt(2*0.35*_aB*_aG));if(_aG>1)_M=_bu*(-v0/_aG);_L(_M+f*MathHelper.Clamp(h*0.4,-3,1.5)+sv
-_r);if(_aG<0.3&&_de&&d<_bC+_b9+40)_au(_i.In);break;}Vector3D o=_bt-_aE;double b=Vector3D.Dot(o,f),R=_aF+4,q=b*b-o.LengthSquared()+R*R;Vector3D _fD
=_bt+f*Math.Max(_bC+_b9,q>0?-b+Math.Sqrt(q):0);_b4(_fD,sv);_P(f,_V);if(Vector3D.Distance(_k,_fD)<1.5&&(_r-sv).Length()<0.5&&_de)_au(_i.In);break;
case _i.In:if(_j.Length>0||HasJob&&(_I!=_v||_ca!=_ab||_c2!=_aI||_c7!=_cc)){_au(_i.Out);break;}if(_a-_bq>150){_d="nie moge podejsc do bloku";
_bD(3);break;}_P(f,_V);bool _hm=_de&&_aG<(_fC?0.3:0.05+0.05*Math.Max(0,d-2));double _H=_hm?-Math.Min(CorridorSpeed,Math.Sqrt(2*Math.Min(0.8,0.3*_aB)
*Math.Max(0,d-0.5))+Math.Max(0,Math.Min(0.25,d*0.8))):0;if(d<0)_H=-d*0.5;_L(f*_H+_M+sv-_r);if(d>-0.08&&d<0.12&&_aG<(_fC?0.1:0.05)&&_de&&(_r-sv).Length()
<0.15){_au(_i.Work);_d3=_aR=_a;_d4=-1;_av=0;_d5=_fE();_d6=_c4;_d7=_fF(_F);_ck(_v,1);_dc(true);}break;case _i.Work:_P(f,
_V);_L(f*(_aP>0||_A>WeldGap||_av>0?MathHelper.Clamp(-d,-0.4,0.4):MathHelper.Clamp(-d*0.6,-0.15,0.15))+_M+sv-_r);_dc(true);_ck(_v,1,true);if
(_j.Length>0){_au(_i.Out);break;}Work();break;case _i.Out:_P(f,_V);_L(f*Math.Min(d<4?1.5:CorridorSpeed,0.3+0.7*(_a-_bq))+_M+sv-_r);if(d-_A>_bC+_b9
-0.5){_A=0;_v=-1;_a4=_a;_au(_i.Go);}break;}}Vector3D _fz;void Work(){int _fG=_fE(),_by=_fF(_F);bool _ed=HasJob&&_I==_v;if(_fG!=_d5||
_ed&&(_c4!=_d6||_by!=_d7)){_d5=_fG;if(_ed){_d6=_c4;_d7=_by;}_aR=_a;}if(_av==2&&_aR>=_a)_A-=_cm;if(!_ed){if(_I
>=0&&_a-_d3>5)_au(_i.Out);return;}if(_cb==3){_bD(2);return;}if(_cb==0){if(_a-_d3>12)_bD(3);return;}if(_d4<0){_d4=_a;if(_aR<_a)_aR
=_a;}if(_cb==2&&_av==0&&_A<_aP){_A=Math.Min(_aP,_A+0.4*_O);_aR=_a;}double _dg=_a-_aR;if(_cb==1){if(_dg<WeldSettle+PlateTime
*_by)return;for(int i=0;i<_F.Count;i++)if(_aV(_F[i].Part)==0){_j="po komponenty";return;}_bD(2);return;}if(_dg<5)return;bool _ee=_F.Count==0;for
(int i=0;i<_F.Count&&!_ee;i++)_ee=_aV(_F[i].Part)>0;if(!_ee){_j="po komponenty";return;}if(_av>0){_ef();return;}double _fH=Deepest;if(_aP
==0&&_A<_fH){if(_A>WeldGap-0.1&&_ec>0.05&&_dg<40)return;_dZ=_a;if(_cm<0.35){_A=Math.Min(_fH,_A+0.2*_O);_d0=_a;}else if(_a
-_d0>2)_ef();return;}if(_dg>12&&_a-_dZ>4)_ef();}double Deepest{get{return _cc==Vector3I.Zero?_g4:WeldGap-0.1;}}void _ef(){if(_av==0){_av
=1;_d1=_a;_A=Math.Min(_A,_aP>0?_aP:Deepest)+_g5;return;}if(_av==1){if(_a-_d1<_g6)return;_av=2;_A-=_cm;}_A-=_g8
*_O;if(_A>WeldGap-_g7)return;if(_aR>_d1){_av=0;_A=0;_dZ=_d0=_a;}else _bD(3);}void _gz(){if(_aQ<0||!Left||_a-_T>3){_eg
=0;return;}_ck(_aQ,_c6,true);_eg+=_O;if(_eg>15&&_c6!=3)_aQ=-1;}double _eg;void _bD(int _aU){_ck(_v,_aU);_aQ=_v;
_d2=_ab;_c6=_aU;_au(_i.Out);}List<IMyInventory>_J=new List<IMyInventory>(),_ac=new List<IMyInventory>();List<IMyTerminalBlock>_eh=new List<IMyTerminalBlock>();
List<MyInventoryItem>_p=new List<MyInventoryItem>();Dictionary<string,int>_aW=new Dictionary<string,int>();IMyInventory _bE;List<IMyInventory>_aa=new List<IMyInventory>();
double _fI=1;double _a5=-99,_cO,_fJ=-99,_fK;string _cn="";static MyItemType _dh(string _ax){return MyItemType.MakeComponent(_ax);}int _aV(string
_ax){int n=0;for(int i=0;i<_J.Count;i++)n+=(int)_J[i].GetItemAmount(_dh(_ax));return n;}int _fE(){int n=0;for(int i=0;i<_J.Count;i++){_p.Clear();_J[i].GetItems(_p);
for(int j=0;j<_p.Count;j++)if(_p[j].Type.TypeId.EndsWith("_Component"))n+=(int)_p[j].Amount;}return n;}static int _fF(List<_ap>a){int n=0;for(int i=
0;i<a.Count;i++)n+=a[i].Count;return n;}bool _hj(){if(_F.Count==0)return true;if(_aV(_F[0].Part)==0)return false;double kg=0,m3=0;bool _co=true;_aW.Clear();
for(int i=0;i<_F.Count;i++){Add(_F[i],_F[i].Count,ref kg,ref m3);if(_aV(_F[i].Part)<_aW[_F[i].Part])_co=false;}return _co||_fL()>0.85&&(kg>MaxKg
||m3>Room);}void Add(_ap n,int _aJ,ref double kg,ref double m3){int w;_aW.TryGetValue(n.Part,out w);_aW[n.Part]=w+_aJ;var f=_dh(n.Part).GetItemInfo();kg
+=_aJ*f.Mass;m3+=_aJ*f.Volume;}double Room{get{double m=0;for(int i=0;i<_aa.Count;i++)m+=(double)_aa[i].MaxVolume;return m;}}double MaxKg{get{return MaxCargoKg
>0?MaxCargoKg*_fI:double.MaxValue;}}double _fL(){double kg=0,m3=0,_br=Room;for(int i=0;i<_J.Count;i++)kg+=(double)_J[i].CurrentMass;for(int i=0;i<_aa.Count;
i++)m3+=(double)_aa[i].CurrentVolume;return Math.Max(kg/MaxKg,_br>0?m3/_br:1);}void _e5(){if(!_f(_l))return;var m=_l.CalculateShipMass();double _fM=m.PhysicalMass
-m.BaseMass,_co=m.TotalMass-m.BaseMass;if(_fM>50&&_co>50)_fI=MathHelper.Clamp(_co/_fM,0.1,100);}void _cR(){_J.Clear();_ac.Clear();_bF.Clear();
_di.Clear();_aa.Clear();_bE=null;_e5();var _bm=Attached?_e.OtherConnector:null;GridTerminalSystem.GetBlocks(_eh);for(int i=0;i<_eh.Count;i++){var
b=_eh[i];if(!_f(b)||b.InventoryCount==0)continue;if(b.CubeGrid==Me.CubeGrid){if(!(b is IMyCargoContainer||b is IMyShipWelder||b is IMyShipConnector))continue;var
v=b.GetInventory(0);_J.Add(v);if(b is IMyCargoContainer&&(_bE==null||v.MaxVolume>_bE.MaxVolume))_bE=v;if(b is IMyCargoContainer)_aa.Insert(0,v);else if
(b is IMyShipConnector)_aa.Add(v);}else if(_bm!=null&&b.IsSameConstructAs(_bm)){if(b is IMyCargoContainer)_bF.Add(b.GetInventory(0));if(b is IMyCargoContainer)
_ac.Insert(0,b.GetInventory(0));else if(b is IMyShipConnector)_ac.Add(b.GetInventory(0));else if(b is IMyAssembler){_ac.Add(((IMyAssembler)b).OutputInventory);
_di.Add((IMyAssembler)b);}}}}bool _a9,_cP,_fN;double _cV;List<IMyInventory>_bF=new List<IMyInventory>();static bool _dj(MyInventoryItem it){
return it.Type.SubtypeId=="Scrap";}bool _gR(){if(_a-_a5>20){_a5=_a;_cR();}_a9=false;for(int i=0;i<_J.Count;i++){_p.Clear();_J[i].GetItems(_p);
for(int k=0;k<_p.Count;k++){if(!_dj(_p[k]))continue;for(int j=0;j<_bF.Count&&ScrapToBase;j++)if(_bF[j].CanItemsBeAdded(_p[k].Amount,_p[k].Type)
&&_J[i].CanTransferItemTo(_bF[j],_p[k].Type)&&_J[i].TransferItemTo(_bF[j],_p[k]))return true;_a9=true;}}if(_a9)_S(ScrapToBase?"ZLOM: baza nie ma miejsca, wyrzuce w locie"
:"ZLOM: wyrzuce w locie");return false;}bool _gT(){if(_fN||!_f(_e)||_bE==null){_a9=false;return false;}if(_a-_az>120){_fN=true;_a9=false;_e.ThrowOut
=false;_az=_a;_S("ZLOM: nie moge wyrzucic, oproznij spawarke recznie");return false;}_z=true;_d="wyrzuca zlom";if(!Fresh){if(_e.ThrowOut)_e.ThrowOut=false;
_dI();return true;}double _at=_ai+55;Vector3D u=Vector3D.Normalize(_bT),s=_bv-_w;if(_b6&&s.Length()>1){double d=s.Length();s/=d;u=Math.Sqrt(d*d+_at*
_at)-_bw>55?_aN(u,s):-s;}else if(Near)u=_aN(u,Vector3D.Normalize(_g.Hull-_w));Vector3D q=_w+u*_at,qv=_a6(_w);_b4(q,qv);_P(u,Vector3D.Zero);
bool _dk=Vector3D.Distance(_k,q)<3&&Vector3D.Dot(_n,u)>0.99&&(_r-qv).Length()<0.5;if(!_dk){if(_e.ThrowOut)_e.ThrowOut=false;return true;}if(_a<_cV)return
true;_cV=_a+0.5;var c=_e.GetInventory(0);bool _cp=false,_ei=true;_p.Clear();c.GetItems(_p);for(int i=0;i<_p.Count;i++)if(_dj(_p[i]))_cp=true;
else if(!c.TransferItemTo(_bE,_p[i]))_ei=false;for(int i=0;i<_J.Count;i++){if(_J[i]==c)continue;_p.Clear();_J[i].GetItems(_p);for(int k=0;k<
_p.Count;k++)if(_dj(_p[k])){_cp=true;_J[i].TransferItemTo(c,_p[k]);}}if(_e.ThrowOut!=(_cp&&_ei))_e.ThrowOut=_cp&&_ei;if(_cp)return true;_a9
=false;_d="";_az=_a;_S("ZLOM wyrzucony");return false;}bool _cW;double _dG;void _gS(){if(_a-_a5>20||_aa.Count==0){_a5=_a;_cR();}if(_j.Length
>0)_j="";string no=_fb();if(no!=null){_d=no;_cO=_a;return;}if(_aa.Count==0){_d="brak kontenera i konektora";return;}if(!_cU()){_d="uszkodzona spawarka";
return;}double kg=0,m3=0;_aW.Clear();_c1=false;_fO(_F,ref kg,ref m3);var _ay=new List<_ap>();foreach(var w in _aW)_ay.Add(new _ap{Part=w.Key,Count=
w.Value});if(!_c1)_fO(_c5,ref kg,ref m3);foreach(var h in _aa){_p.Clear();h.GetItems(_p);for(int i=0;i<_p.Count;i++){var it=_p[i];int w=0;
if(_dj(it))continue;bool _ax=it.Type.TypeId.EndsWith("_Component");if(_ax)_aW.TryGetValue(it.Type.SubtypeId,out w);int _ej=_ax?Math.Min((int)it.Amount,_aV(it.Type.SubtypeId)
-w):(int)Math.Ceiling((double)it.Amount);if(_ej<=0)continue;for(int j=0;j<_ac.Count;j++)if(_ac[j].CanItemsBeAdded(_ej,it.Type)&&h.CanTransferItemTo(_ac[j],
it.Type)&&h.TransferItemTo(_ac[j],it,_ej)){_cW=true;return;}}}bool ok=true;for(int i=0;i<_ay.Count;i++)if(_aV(_ay[i].Part)<_ay[i].Count)ok=false;if(_a-
_fJ>2)_fK=_a;_fJ=_a;bool _ek=true,_fP=ok&&_a-_fK>12,_el=OrderParts&&_a-_fQ>3;if(_el)_bG="";_cn="";foreach(var w in _aW){int _aX=w.Value
-_aV(w.Key);if(_fP||_aX<=0)continue;var _dl=_dh(w.Key);int _em=0;for(int j=0;j<_ac.Count;j++){int _dk=(int)_ac[j].GetItemAmount(_dl);if(_dk<=0)continue;
_em+=_dk;var _en=_ac[j].FindItem(_dl);bool _aD=false;foreach(var h in _aa){if(!_ac[j].CanTransferItemTo(h,_dl))continue;_aD=true;int _bH=(int)(((double)h.MaxVolume
-(double)h.CurrentVolume)/_dl.GetItemInfo().Volume+0.001);if(_bH>0&&_en.HasValue&&_ac[j].TransferItemTo(h,_en.Value,Math.Min(_bH,Math.Min(_aX,(int)_en.Value.Amount))))
{_cW=true;_cO=_a;_d="laduje komponenty";return;}}if(!_aD)_ek=false;}if(_el&&_aX>_em)_hn(w.Key,_aX-_em);}if(_el)_fQ=_a;for(int i=0;i<_ay.Count;
i++){int _aX=_ay[i].Count-_aV(_ay[i].Part);if(_aX>0){_cn+=(_cn.Length>0?", ":"")+_ay[i].Part+" "+_aX+(_aX<_ay[i].Count?" z "+_ay[i].Count:"");}}if
(ok||!_o||_I!=_ff){_ff=_I;_dW=_a;}else if(_a-_dW>(_bG.Length>0?300:60)){_dW=_a;_a3++;_b0(true,_I,4);_S("NAPRAWA odlozona, brakuje: "
+_cn);}if(!ok){_fR=_a;_d=(_ek?"baza nie ma: ":"przenosnik nie przepuszcza: ")+_cn+(_ek?_bG:"");return;}if(!_fP&&_a-_cO<2){_d="laduje komponenty";
return;}string _a8=_b1();if(_a8==null&&_Y<WorkCharge)_a8="bateria sie laduje";if(_a8!=null){_d=_a8;return;}_d="";_N=true;}List<IMyAssembler>_di
=new List<IMyAssembler>();List<MyProductionItem>_bI=new List<MyProductionItem>();double _fQ=-99;string _bG="";void _hn(string _ax,int _aJ){IMyAssembler
_aw=null;MyDefinitionId id=new MyDefinitionId();int _fS=0;bool _eo=false;for(int k=0;k<2&&_aw==null;k++){if(!MyDefinitionId.TryParse("MyObjectBuilder_BlueprintDefinition/"
+_ax+(k==1?"Component":""),out id))continue;for(int i=0;i<_di.Count;i++){var a=_di[i];if(!_f(a)||a.Mode!=MyAssemblerMode.Assembly||!a.CanUseBlueprint(id))
continue;a.GetQueue(_bI);for(int j=0;j<_bI.Count;j++)if(_bI[j].BlueprintId==id){_aJ-=(int)Math.Ceiling((double)_bI[j].Amount);_eo|=a.IsProducing;}
if(!a.IsWorking||a.Repeating||a.CooperativeMode||a.CustomName.Contains("Ignore")||a.BlockDefinition.TypeIdString.Contains("SurvivalKit"))continue;if(_aw==null||
_bI.Count<_fS){_aw=a;_fS=_bI.Count;}}}if(_aJ>0&&_aw!=null){_aw.AddQueueItem(id,(MyFixedPoint)_aJ);_S("ZLECAM "+_ax+" "+_aJ+" w "+_aw.CustomName);
_eo=true;}string s=_aJ>0&&_aw==null?", nie ma wolnej montowni do "+_ax:_eo?", zlecone montowni":", montownia stoi (brak sztabek albo pradu?)";if(_bG.Length
==0||_bG==", zlecone montowni")_bG=s;}void _fO(List<_ap>_dm,ref double kg,ref double m3){for(int i=0;i<_dm.Count&&!_c1;i++){var f=_dh(_dm[i].Part).GetItemInfo();
int n=_dm[i].Count;int _bH=(int)Math.Min(n,Math.Min((MaxKg-kg)/f.Mass,(Room-m3)/f.Volume));if(_bH<n)_c1=true;if(_bH>0)Add(_dm[i],_bH,ref kg,ref m3);}}void _gP()
{int _cq=-1;for(int i=0;i<_q.Count;i++)if(_f(_q[i])&&_q[i].Enabled&&(_cq<0||_ep(_q[i])>_ep(_q[_cq])+(_q[_cq].ChargeMode==ChargeMode.Auto
?0.1:0)))_cq=i;for(int i=0;i<_q.Count;i++){if(!_f(_q[i]))continue;var m=i!=_cq&&!_N&&_ep(_q[i])<0.99?ChargeMode.Recharge:ChargeMode.Auto;if(_q[i].ChargeMode
!=m)_q[i].ChargeMode=m;}}static double _ep(IMyBatteryBlock b){return b.MaxStoredPower>0?b.CurrentStoredPower/b.MaxStoredPower:0;}const string _eq="=== DZIENNIK DRONA ===";
const int _fT=80;List<string>_bJ=new List<string>();string _er="",_dn="";bool _es;double _fU=-99,_cr=-1,_et;Vector3D _df,_fB,_bx;
double _cm,_ec,_cY,_dR,_bs=_eG;void _gt(){string t=Me.CustomData??"";int i=t.IndexOf(_eq);_er=(i<0?t:t.Substring(0,i)).TrimEnd();if(i<0)
return;var f=t.Substring(i+_eq.Length).Split('\n');for(int k=0;k<f.Length;k++)if(f[k].Trim().Length>0)_bJ.Add(f[k].TrimEnd());}void _S(string s){_bJ.Add(DateTime.Now.ToString("HH:mm:ss ")
+s);if(_bJ.Count>_fT)_bJ.RemoveRange(0,_bJ.Count-_fT);_es=true;}void _eT(){_fU=_a;_es=false;Me.CustomData=(_er.Length>0?_er+"\n\n"
:"")+_eq+"\n"+string.Join("\n",_bJ);}void _gI(string _aC){if(!string.IsNullOrWhiteSpace(_aC))_S("KOMENDA "+_aC.Trim());string _W=_c+(_c==
_b.Build?" "+_t+_v:"")+" ";for(int i=0;i<_d.Length;i++)if(!char.IsDigit(_d[i]))_W+=_d[i];if(_c==_b.Docked&&_d=="laduje komponenty"&&_dn.StartsWith("Docked"))
_W=_dn;if(_W!=_dn){_dn=_W;_S(_fV());_cr=-1;}bool _ho=Flying&&_c!=_b.Wait&&!(_c==_b.Build&&_t==_i.Work)&&_r.Length()<0.15;if(!_ho)_cr
=-1;else if(_cr<0){_cr=_a;_et=_a+10;}else if(_a>_et){_et=_a+30;_S("STOI od "+(_a-_cr).ToString("0")+" s: "+_fV());}if(_es
&&_a-_fU>5)_eT();}string _fV(){string s=_c+(_d.Length>0?" ("+_d+")":"")+(_z?" czeka":"");double _bc=0;for(int k=0;k<6;k++)_bc=Math.Max(_bc,_cz[k]);
if(_c==_b.Build){s+=" "+_t+" blok "+_v+" "+(_v==_I?_dY:"")+" komorka "+_aI.X+","+_aI.Y+","+_aI.Z+" strona "+_ab.X+","+_ab.Y+","+
_ab.Z;if(_v>=0)s+=" | do celu "+F(_cm)+" w bok "+F(_ec)+" m (osie stacji "+F(_df.X)+" "+F(_df.Y)+" "+F(_df.Z)+") kat "+_fW(_n,_fB)+" obrot "
+_fW(_Q,_V);s+=" | sygnal stacji "+(_a-_T).ToString("0")+" s temu";}if(Flying)s+=" | v "+F(_r.Length())+" chce "+F(_bx.Length())+" m/s ciag "+(_bc*100).ToString("0")
+"% masa "+(_aA/1000).ToString("0.0")+" t acc "+F(_aB)+" silniki "+_bk+"/"+_bi+" gyro "+_aY;return s;}static string F(double x){return x.ToString("0.00");
}static string _fW(Vector3D a,Vector3D b){return(Math.Acos(MathHelper.Clamp(Vector3D.Dot(a,b),-1,1))*180/Math.PI).ToString("0.0");}void _gJ(){string _fX=_o&&
_c==_b.Build?"NAPRAWIA":_gm[(int)_c];var sb=new StringBuilder("SPAWARKA 2.0\n");sb.Append(_fX);if(_d.Length>0)sb.Append(" (").Append(_d).Append(')');sb.Append("\nBateria ").Append((_Y
*100).ToString("0")).Append("%  masa ").Append((_aA/1000).ToString("0.0")).Append(" t");if(_aj)sb.Append("\nDo portu ").Append(Vector3D.Distance(_k,_s.Translation).ToString("0")).Append(" m");
sb.Append(!Fresh?"\nBRAK SYGNALU PORTU: "+(_a-_cD<15?_dx:(_c==_b.Idle&&_E!=0&&!Attached?"moja baza milczy. Jesli to inna baza niz ostatnio albo ma nowy PB, daj mi dock. "
:"")+"Nic nie odbieram na "+Channel+". Sprawdz linie Port drona na panelu PB bazy, "+(Attached?"":"antene bazy, ")+"wlasciciela obu PB"):!Open?"\nPORT ZAJETY ALBO BEZ PRADU"
:Barred?"\nWYLOT Z PORTU ZASLONIETY":"");if(_c==_b.Build&&_z)sb.Append("\nczeka na blok od stacji");if(_bh.Length>0)sb.Append("\nBRAKUJE: ").Append(_bh);
if(_u||_c==_b.Build){if(_o)sb.Append(_y?"\nNaprawa innego statku, uszkodzone bloki: ":"\nNaprawa bazy, uszkodzone bloki: ").Append(_c3);else if(_ao)
sb.Append("\nBudowa: stoi ").Append(_bz-_c3).Append(" z ").Append(_bz);if(_c==_b.Build)sb.Append("\n").Append(_t==_i.Go?"leci do: ":_t==_i.In?"podchodzi do: "
:_t==_i.Work?"spawa: ":"odsuwa sie, ").Append(_dY);sb.Append("\nLadunek ").Append((_fL()*100).ToString("0")).Append("% z ").Append(_dK);}sb.Append("\n\nKomendy: start kontynuuj wylot dock stop reset\nCzas ").Append(Runtime.LastRunTimeMs.ToString("0.00")).Append(" ms, instr. ").Append(Runtime.CurrentInstructionCount);
_dq=sb.ToString();try{_hp();}catch(Exception){_am=null;}string _fY=!HudStatus&&_c!=_b.Dead?"":"Dron: "+_fX+(_c==_b.Dead?": "+_d:"")+(_c!=_b.Docked&&_Y
<0.1?" SOS MALO PRADU":"");for(int i=0;i<_X.Count;i++)if(_f(_X[i])&&_X[i].HudText!=_fY)_X[i].HudText=_fY;}enum _K{None,Work,Ready,Rest,Wait,Broken}
_K _eu;int _fZ;double _fR=-99,_f0,_f1=-99;bool Broken{get{return _bh.Length>0||!_f(_l)||!_f(_e)||_aY==0||_cA||_bk<_bi;}}_K
_gK(){if(_c==_b.Dead||Broken||!_cU())return _K.Broken;bool _ev;if(_c==_b.Docked){bool _hq=_d.Length==0||_d==_d9||_d==_ea||_d.StartsWith("dyzur")
||_d=="laduje komponenty"||_d=="bateria sie laduje"&&_cy>0.0005;_ev=_a-_fR<4||(_u||_N)&&!_hq;}else _ev=Flying&&(_c==_b.Wait?_d.Length>0:_z
||_al||_Y<HomeCharge);if(_ev)_f1=_a;else _f0=_a;if(_a-_f0>5||_eu==_K.Wait&&_a-_f1<4)return _K.Wait;return Flying?_K.Work:_c==_b.Docked
&&_bA?_K.Ready:_K.Rest;}void _eS(_K m){if(m==_eu&&_bg.Count==_fZ)return;_eu=m;_fZ=_bg.Count;for(int i=0;i<_bg.Count;i++){var l=_bg[i];
if(!_f(l))continue;l.Enabled=StatusLights;if(!StatusLights)continue;l.Color=m==_K.Broken?_bK:m==_K.Wait?_bL:m==_K.Rest?_f2:_cs;l.BlinkIntervalSeconds
=m==_K.Broken?0.5f:m==_K.Wait?1.5f:m==_K.Ready?3:0;l.BlinkLength=50;}}IMyTextSurface _am;string _f3="";double _f4=-99;bool _ew;static Color _cs=
new Color(50,220,90),_f2=new Color(60,160,255),_bL=new Color(255,200,30),_bK=new Color(255,50,40),_bf=new Color(130,130,130),_hr=new Color(45,45,45);void _hp()
{if(_am==null)return;bool _ex=Broken;bool _f5=_c==_b.Docked&&_cy>0.0005,_b5=_c==_b.Undock||_c==_b.Dock&&_al;int _do=!Fresh?0:Open&&!Barred?2:1;float
_f6=_c==_b.Build&&_bz>0?(_bz-_c3)/(float)_bz:0;string _ey=(_Y*100).ToString("0")+"%",_ae=_c+_ey+_ex+_z+_f5+_b5+_do+(_c==_b.Build?_f6.ToString("0.00")
+(_t==_i.Work):"");if(_ae==_f3&&_a-_f4<10)return;_f3=_ae;_f4=_a;_ew=!_ew;Vector2 _ag=_am.SurfaceSize,o=(_am.TextureSize-_ag)/2;float w=_ag.X,
h=_ag.Y;using(var f=_am.DrawFrame()){if(_ew)f.Add(new MySprite());float cy=o.Y+h*0.33f,u=Math.Min(h*0.5f,w*0.27f);if(_c==_b.Dead)_f7(f,o.X+w*0.38f,cy,h*0.6f,
_bK);else{Color c=_ex?_bK:_c==_b.Docked?_cs:_c==_b.Idle?_bf:_z?_bL:_f2;float x=o.X+w*(_c==_b.Docked?0.13f:0.38f)+u/2,_bM=o.X+w*0.25f;_x(f,"SquareSimple",
o.X+w*0.05f,cy,w*0.07f,h*0.6f,_bf);_x(f,"SquareSimple",o.X+w*0.1f,cy,w*0.04f,h*0.2f,_bf);_x(f,"SquareSimple",x,cy,u,u,c);if(_ex)_f7(f,x,cy,u*0.85f,Color.Black);
else if(_c==_b.Docked){_x(f,"SquareSimple",x-u*0.17f,cy+u*0.1f,u*0.14f,u*0.38f,Color.Black,-Math.PI/4);_x(f,"SquareSimple",x+u*0.1f,cy,u*0.14f,u*0.68f,Color.Black,
Math.PI/4);}if(_c==_b.Docked){}else if(_c==_b.Idle)_x(f,"SquareSimple",_bM,cy,u*0.36f,u*0.36f,c);else if(_z){_x(f,"SquareSimple",_bM-u*0.14f,cy,u*0.15f,u*
0.6f,c);_x(f,"SquareSimple",_bM+u*0.14f,cy,u*0.15f,u*0.6f,c);}else if(_c==_b.Build){float k=u*0.6f,_ez=k*_f6;_x(f,"SquareSimple",_bM,cy,k,k,_bf);if(_ez>1)
_x(f,"SquareSimple",_bM,cy+(k-_ez)/2,k,_ez,_t==_i.Work?_bL:_cs);}else _x(f,"Triangle",_bM,cy,u*0.8f,u*0.55f,c,_b5?Math.PI/2:-Math.PI/2);}float bx=o.X
+w*0.85f,by=o.Y+h*0.6f,b=w*0.065f;for(int i=0;i<3;i++){float bh=h*(0.18f+0.16f*i);_x(f,"SquareSimple",bx+(i-1)*b*1.4f,by-bh/2,b,bh,_do==0?_bf:_do==1?_bL:_cs);
}if(_do==0){_x(f,"SquareSimple",bx,by-h*0.25f,b*0.8f,h*0.5f,_bK,Math.PI/4);_x(f,"SquareSimple",bx,by-h*0.25f,b*0.8f,h*0.5f,_bK,-Math.PI/4);}float ty=o.Y+h*0.83f,
th=h*0.28f,tw=w*0.45f,tx=o.X+w*0.03f,e=h*0.025f;Color q=_Y>=ReadyCharge?_cs:_Y>=HomeCharge?_bL:_bK;_x(f,"SquareSimple",tx+tw/2,ty,tw,th,_bf);_x(f,
"SquareSimple",tx+tw+w*0.015f,ty,w*0.03f,th*0.45f,_bf);_x(f,"SquareSimple",tx+tw/2,ty,tw-2*e,th-2*e,_hr);float _eA=(tw-4*e)*(float)MathHelper.Clamp(_Y,0,
1);if(_eA>1)_x(f,"SquareSimple",tx+2*e+_eA/2,ty,_eA,th-4*e,q);if(_f5)_x(f,"IconEnergy",tx+tw/2,ty,th*0.95f,th*0.95f,Color.White);Vector2 _ct=_am.MeasureStringInPixels(new
StringBuilder(_ey),"White",1f);if(_ct.X>0&&_ct.Y>0){float sc=Math.Min(w*0.42f/_ct.X,h*0.38f/_ct.Y);f.Add(new MySprite(SpriteType.TEXT,_ey,new Vector2(o.X+w*0.98f,
ty-_ct.Y*sc/2),null,q,"White",TextAlignment.RIGHT,sc));}}}void _f7(MySpriteDrawFrame f,float x,float y,float _ag,Color c){Color _f8=c==Color.Black?_bL:Color.Black;
_x(f,"Triangle",x,y,_ag*1.1f,_ag,c);_x(f,"SquareSimple",x,y+_ag*0.05f,_ag*0.12f,_ag*0.32f,_f8);_x(f,"SquareSimple",x,y+_ag*0.37f,_ag*0.12f,_ag*0.12f,_f8);
}void _x(MySpriteDrawFrame f,string _hs,float x,float y,float w,float h,Color c,double _ht=0){f.Add(new MySprite(SpriteType.TEXTURE,_hs,new Vector2(x,y),new
Vector2(w,h),c,null,TextAlignment.CENTER,(float)_ht));}long _cf;long _d8=DateTime.UtcNow.Ticks;int _hu;double _f9=-99,_cu=-1;
Vector3D _ga;int _gb=-1;_i _gc;void _gF(){if(_a-_f9<0.5)return;_f9=_a;int _hv=!_u?-1:_c==_b.Docked?4:_c==_b.Wait
?0:_c==_b.Build?(int)_t:5;IGC.SendBroadcastMessage(Channel+".pose2",new MyTuple<long,long,int,int,Vector3D>(_cf,_d8,++_hu,_hv,_k));}void
_gE(){bool _gd=_c==_b.Build&&!_o&&!_z&&_v>=0&&(_t==_i.Go||_t==_i.In||_t==_i.Out)&&_bx.Length()>0.35;if(!_gd||_gb!=_v||_gc!=_t
||Vector3D.DistanceSquared(_k,_ga)>0.25){_ga=_k;_gb=_v;_gc=_t;_cu=_gd?_a:-1;return;}if(_cu<0)_cu=_a;
if(_a-_cu<NoMotionSeconds)return;_cu=-1;if(_t==_i.Out){_u=false;_d="WYCOFANIE: brak ruchu 10 s / stop / sterowanie reczne";_h(_b.Idle);
_S(_d);return;}_S("ODRZUCAM DOJSCIE: blok "+_v+" strona "+_ab+" / brak ruchu 10 s");if(_t==_i.In)_bD(3);else{_ck(_v,3);_aQ=_v;_d2=_ab;
_c6=3;_v=-1;_a4=_a;_L(-_r);_dc(false);}}class _eB{public long From;public bool All;public string Kind;public Dictionary<string,string>F=new Dictionary<string,
string>();public string Get(string _W){string v;return F.TryGetValue(_W,out v)?v:"";}public double Num(string _W,double _bm){double v;return _cd(Get(_W),
out v)?v:_bm;}public long Id(string _W){long v;return long.TryParse(Get(_W),out v)?v:0;}}IMyBroadcastListener _dp;Action<_eB>_dA;double _B;void _hf(double
dt){_B+=dt;if(_dp==null)_dp=IGC.RegisterBroadcastListener(NetChannel);for(int i=0;i<20&&_dp.HasPendingMessage;i++)_e3(_dp.AcceptMessage());}bool
_e3(MyIGCMessage m){if(m.Tag!=NetChannel)return false;if(!(m.Data is MyTuple<long,long,string,string>))return true;var d=(MyTuple<long,long,string,string>)m.Data;
if(d.Item1!=m.Source||d.Item1==Me.EntityId||d.Item2!=0&&d.Item2!=Me.EntityId||d.Item3==null||_dA==null)return true;var _ge=new _eB{From=d.Item1,All=d.Item2
==0,Kind=d.Item3};foreach(var f in(d.Item4??"").Split(';')){int k=f.IndexOf('=');if(k>0)_ge.F[f.Substring(0,k)]=f.Substring(k+1);}_dA(_ge);return true;}bool _bB(long
to,string _hw,string _hx=""){var d=new MyTuple<long,long,string,string>(Me.EntityId,to,_hw,_hx);if(to!=0)return IGC.SendUnicastMessage(to,NetChannel,d);IGC.SendBroadcastMessage(NetChannel,
d);return true;}static System.Globalization.CultureInfo _cv=System.Globalization.CultureInfo.InvariantCulture;static string _cK(string _W,double v){return
_W+"="+v.ToString("0.##",_cv)+";";}static string _cK(string _W,Vector3D v){return _W+"="+v.X.ToString("0.#",_cv)+","+v.Y.ToString("0.#",_cv)+","+v.Z.ToString("0.#",
_cv)+";";}static bool _cd(string s,out double v){return double.TryParse(s,System.Globalization.NumberStyles.Float,_cv,out v)&&!double.IsNaN(v)&&!double.IsInfinity(v);
}const double WorkRange=2000;const double _c9=25,_hy=60;class _bN{public Vector3D At;public double R,T,Heard,Mute;public int Blocks,Tries;}Dictionary<long,
_bN>_as=new Dictionary<long,_bN>();long _m,_be;bool _gf,_eC;bool _ft=false;Func<Vector3D,double,string>_db;string _fx="";
double _fw=-1e9;double _fu;double _ce,_gg;Vector3D _eD,_gh;bool _he{get{_bN c;return _m!=0&&_m!=_be&&_as.TryGetValue(_be,
out c)&&_B-c.T<_c9;}}void _hg(bool _aT,bool _cj,long _hz,Vector3D at,Vector3D _a7){_gf=_aT;_eC=_cj;_be=_hz;_eD=at;_gh=_a7;
if(_m==0)return;if(!_aT){_cg("koniec dyzuru");return;}if(_B-_ce>_hy){_cg("nie slysze statku");return;}if(_B-_gg>=5)_gi();}
void _gi(){_gg=_B;_bB(_m,"LECE");}void _cg(string _dM){if(_m==0)return;_bB(_m,"KONIEC","powod="+_dM);_as.Remove(_m);_m
=0;}double _gj(long id,_bN c){return id==_be?-1:Vector3D.Distance(c.At,_eD);}void _gq(_eB m){_bN c;_as.TryGetValue(m.From,out c);
if(m.Kind=="NAPRAWA"){Vector3D at;if(!_gf||!_ft&&m.From!=_be||!_fq(m.Get("poz"),out at))return;double _at=Vector3D.Distance(at,_gh);string no
=m.From==_be?"":_at>WorkRange?"za daleko od bazy drona, podlec "+Math.Ceiling(_at-WorkRange)+" m":_db!=null?_db(at,m.Num("promien",50)):"";if(no.Length>0)
{_fx=no;_fw=_B;_bB(m.From,"NIE","powod="+no);return;}if(c==null){if(_as.Count>20)_hA();if(_as.Count>20)return;_as[m.From]=c=new
_bN{Mute=-1e9};}long _gk=m.Id("dla");bool _gl=m.Get("ma")=="1"||_gk!=0&&_gk!=Me.OwnerId;c.At=at;c.Heard=_B;c.T=_gl?-1e9:_B;c.R=m.Num("promien",50);
c.Blocks=(int)m.Num("bloki",0);bool _eE=_m==0&&_eC;foreach(var o in _as)if(o.Value!=c&&_B-o.Value.T<_c9&&_B>=o.Value.Mute&&_gj(o.Key,
o.Value)<_gj(m.From,c))_eE=false;if(_eE&&!_gl&&_B>=c.Mute&&++c.Tries>3){c.Tries=0;c.Mute=_B+60;}_bB(m.From,"MOGE",_cK("daleko",Vector3D.Distance(at,
_eD)+_fu)+"wlasciciel="+Me.OwnerId+";gotowy="+(_eE?1:0));}else if(m.All)return;else if(m.Kind=="BIERZ"){if(m.From==_m){_ce=_B;return;}if(_m
!=0||!_eC||c==null){_bB(m.From,"KONIEC","powod=zajety");return;}_m=m.From;_ce=_B;c.Tries=0;_gi();}else if(m.Kind=="KONIEC"&&m.From==_m)
{_as.Remove(_m);_m=0;}}static bool _fq(string s,out Vector3D v){v=Vector3D.Zero;var p=s.Split(',');return p.Length==3&&_cd(p[0],out v.X)&&_cd(p[1],
out v.Y)&&_cd(p[2],out v.Z);}void _hA(){var _R=new List<long>();foreach(var o in _as)if(_B-o.Value.T>_c9&&_B>=o.Value.Mute)_R.Add(o.Key);
for(int i=0;i<_R.Count;i++)_as.Remove(_R[i]);}
