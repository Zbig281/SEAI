// SEAI / SPAWARKA 2.2.0 / Small + Large / pa0l0s, MIT
// ------- CONFIG -------
const string Channel = "SpeedyWelder";
const string DockChannel = "PaoloWelder";
const double MinStationBaseDistance = 100;
const double NoMotionSeconds = 10;
const float AntennaRange = 2000;
const float AntennaSpare = 200;
static readonly float BeaconRange = 0;
static readonly bool StatusLights = true;
static readonly bool HudStatus = true;
const double Cruise = 20;
const double CorridorSpeed = 6;
const double DockSpeed = 0.3;
const double StandOff = 30;
const double Clearance = 8;
const double HomeCharge = 0.35;
const double SosCharge = 0.12;
const int MaxTries = 5;
const double ReadyCharge = 0.50;
const double MaxPush = 0.9;
const double AttitudeSign = -1;
const double ConnectorFace = 0.5;
const double MaxCargoKg = 0;
static readonly bool ScrapToBase = true;
static readonly bool HelpOthers = true;
static readonly bool OrderParts = true;
const double WorkCharge = 0.60;
const double WeldGap = 0.5;
const double WeldSettle = 2.5, PlateTime = 0.1;
const string NetChannel = "SWFNet";
// ----------------------
enum _b{Idle,Docked,Undock,Wait,Home,Dock,Dead,Build}static string[]_g2={"STOI","W PORCIE","ODLATUJE","CZEKA OBOK","WRACA","DOKUJE","AWARIA","BUDUJE"};const double
_g3=13.9;const double _fd=0.3;const double _g4=1.5;const double _cZ=0.4;const double _fe=0.8;List<IMyTerminalBlock>_b7=new List<IMyTerminalBlock>();
List<IMyThrust>_G=new List<IMyThrust>();List<IMyGyro>_ae=new List<IMyGyro>();List<IMyBatteryBlock>_t=new List<IMyBatteryBlock>();List<IMyRadioAntenna>_ak
=new List<IMyRadioAntenna>();List<IMyBeacon>_bt=new List<IMyBeacon>();List<IMyInteriorLight>_bu=new List<IMyInteriorLight>();List<IMyShipWelder>_H
=new List<IMyShipWelder>();IMyRemoteControl _m;IMyShipConnector _e;IMyMessageProvider _c0;_b _c=_b.Idle,_ff=_b.Dead;bool _S;string _d="",_bv
="",_dV="";double _T,_a,_aM,_fg=-99,_fh=-99,_b8=-99;int _b9,_bw;Vector3D _i,_o,_p,_X;double _aN=6000,_ca=6000;double _aA,_U,_cb,
_bx;Vector3D[]_ar=new Vector3D[6];double[]_by=new double[6],_c1=new double[6];int _bz,_a7;bool _c2;MatrixD _u;Vector3D _c3,_a8,_x,_aT,
_cc;double _aB,_a9=-99;bool _af,_cd,_c4,_dW;long _ba;Dictionary<long,Vector3D>_Y=new Dictionary<long,Vector3D>();int _g5;double _bb
=-1,_dX;bool _c5=true;bool _ce,_aC;double _fi=1e9,_dY=-1e9;long _y,_dZ,_z;string _d0="";double _c6=-99;bool _c7;double _g6=-99,_cf
=-1,_c8,_fj,_cg,_bA;bool _d1,_w;bool _al,_d2,_c9;public Program(){_c0=IGC.UnicastListener;_d3+=_g7;_fk();int s;string _Z=Storage
??"";int _da=_Z.LastIndexOf('@');bool _d4=_Z.Length>0&&(_da<0||_Z.Substring(_da+1)!=Me.EntityId.ToString());_Z=_d4?"":_da>=0?_Z.Substring(0,_da):_Z;int
_db=_Z.IndexOf('#');string _D=_db>=0?_Z.Substring(_db+1):"";var a=(_db>=0?_Z.Substring(0,_db):_Z).Split('|');int.TryParse(a[0],out s);_fl=IGC.RegisterBroadcastListener(Channel
+".job");_fm=IGC.RegisterBroadcastListener(DockChannel+".fix");_bc=(int)(DateTime.Now.Ticks%1000000007);_v=false;_bB=_C=_l=false;s%=100;_ch=
_C;_g8(_D);_g9(false);if(a.Length>1)long.TryParse(a[1],out _z);double kg;if(a.Length>2&&double.TryParse(a[2],out kg)&&kg>1000)_aN=_ca=kg;for(int
i=3;i+3<a.Length;i+=i==3?5:4){long id;double x,y,z;if(!long.TryParse(a[i],out id)||id==0||!double.TryParse(a[i+1],out x)||!double.TryParse(a[i+2],out y)||!double.TryParse(a[i
+3],out z))continue;var up=new Vector3D(x,y,z)/1e4;if(up.LengthSquared()<0.5)continue;_Y[id]=up;if(i==3)_ba=id;}if(a.Length>7)long.TryParse(a[7],out _y);
if(_e!=null&&_e.Status==MyShipConnectorStatus.Connected)_j(_b.Docked);else _j(_b.Idle);_d1=Attached;_ha();_N("--- start skryptu, zapisany stan "+
a[0]+(_d4?"pominiety, jest z innego drona (blueprint)":""));if(_d4)Save();Runtime.UpdateFrequency=UpdateFrequency.Update10;}public void Save(){Storage=((int)(_aC
?_b.Dock:_c)+(_v?100:0)+(_c==_b.Build&&_q==_f.Go?200:0)+(_l&&!_C&&_c==_b.Build||_bB?400:0)+(_C&&_c==_b.Build?800:0))+"|"+_z+"|"+Math.Round(_ca)
+"|"+_dc(_ba)+"|"+_y;foreach(var k in _Y.Keys)if(k!=_ba)Storage+="|"+_dc(k);if(Near)Storage+="#"+_dd("poz",_h.Hull)+_dd("promien",_h.R);
Storage+="@"+Me.EntityId;}long _fn(int n){foreach(var k in _Y.Keys)if(n-- ==0)return k;return 0;}string _dc(long id){Vector3D u;_Y.TryGetValue(id,out
u);return id+"|"+Math.Round(u.X*1e4)+"|"+Math.Round(u.Y*1e4)+"|"+Math.Round(u.Z*1e4);}void _g9(bool _hb){for(int i=0;i<_b7.Count;i++){var b=_b7[i];if(!_am(b))
continue;b.ShowOnHUD=false;if(b is IMyReflectorLight)((IMyReflectorLight)b).Enabled=false;else if(b is IMyBatteryBlock||b is IMyReactor)((IMyFunctionalBlock)b).Enabled
=true;}for(int i=0;i<_ak.Count;i++){if(!_am(_ak[i]))continue;_ak[i].Enabled=true;_ak[i].EnableBroadcasting=!Attached;_ak[i].Radius=AntennaRange;}if(_g(_m))
_m.SetAutoPilotEnabled(false);for(int i=0;i<_bt.Count;i++){if(!_am(_bt[i]))continue;_bt[i].Enabled=BeaconRange>0;if(BeaconRange>0)_bt[i].Radius
=BeaconRange;}_as=Me.SurfaceCount>0?Me.GetSurface(0):null;if(_as!=null){_as.ContentType=ContentType.SCRIPT;_as.Script="";_as.ScriptBackgroundColor=Color.Black;
}for(int i=0;i<_ae.Count;i++)if(_am(_ae[i]))_ae[i].GyroPower=1;for(int i=0;i<_H.Count;i++)if(_am(_H[i]))_H[i].Enabled=false;if(_am(_e))
{_e.Enabled=!_hb;_e.ThrowOut=false;_e.CollectAll=false;}}public void Main(string _aO,UpdateType _iu){try{_hc(_aO);}catch(Exception e){_d5(true);
_fo(_O.Broken);_N("BLAD SKRYPTU: "+e);_fp();throw;}}void _hc(string _aO){_d6+=Runtime.TimeSinceLastRun.TotalSeconds;if(_d7&&++_hd%3!=0&&!_c0.HasPendingMessage
&&string.IsNullOrWhiteSpace(_aO)){Echo(_dV);return;}_T=_d6;_d6=0;_a+=_T;_de();_he();_hf();if(_af)_bB=!Attached&&(_bB
||_l&&!_C&&_c==_b.Build)&&Vector3D.Distance(_i,_x)<_aB+Clearance-4;_hg();_hh();if(_a-_fg>10)_fk();bool _ci=Attached;if(_d1&&!_ci){_aN
=_ca;_bA=_a+0.2;}_d1=_ci;bool _fq=_bA>0&&_a>=_bA;if(_fq)_bA=0;bool _df=_fq||_a-_fh>=1;if(_df){_fh=_a;_fr();}if(_df||_S||_c!=_b.Docked
&&_c!=_b.Idle)_fs();_dc(_ci);if(!string.IsNullOrWhiteSpace(_aO))_hi(_aO.Trim().ToLower());if(Flying)_hj();_hk();_hl();_hm();
_hn();if(_df||_c!=_ft)_ho();_hp(_aO);bool _at=_c==_b.Undock||_c==_b.Dock||_aC,_dg=_l&&!_C&&(_c==_b.Build||_c==_b.Wait)||_bB&&_c
==_b.Home,_dh=_S||_at||_dg||_c==_b.Home;if(_am(_e)&&(_c!=_ff||_a-_b8>=(_dh?1:4))){_b8=_a;_ff=_c;long _V=_aU(),_cj=_V!=0?_V:Lone
?0:_y;IGC.SendBroadcastMessage(DockChannel+".dron",new MyTuple<long,long,long,int>(_e.EntityId,_hq(_V),_cj,_hr(_dh,_at,_dg,_V,_cj)));
if(_z!=0&&DockRadioFresh&&_Y.Count>0&&!_at&&(_V==0||_V==_y))IGC.SendBroadcastMessage(DockChannel+".dron",new MyTuple<long,long,long,int>(_e.EntityId,
_z,_fn(_g5++ %_Y.Count),8));}if(_df){_hs();_fo(_ht());}Echo(_dV);_d7=(_c==_b.Dock||_c==_b.Undock)&&(!_af||Out()<15);Runtime.UpdateFrequency
=_d7?UpdateFrequency.Update1:_c==_b.Idle||_c==_b.Docked&&!_S&&(!_v||!_bC||_d.StartsWith("dyzur"))?UpdateFrequency.Update100:UpdateFrequency.Update10;
}void _ho(){_ft=_c;double _fu=_c!=_b.Dead?_hu():0;bool on=_c!=_b.Docked||_S||_fu>0;double r=AntennaRange;if(_c!=_b.Dead&&_af&&_a-_a9
<10){r=Vector3D.Distance(_i,_x)+_aB;if(!_l&&(_c==_b.Build||_c==_b.Wait&&_v))r=_an&&_a-_P<10?Math.Max(r,Vector3D.Distance(_i,_aD)+_aP):AntennaRange;
r=Math.Min(AntennaRange,Math.Ceiling((Math.Max(r,_fu)+AntennaSpare)/100)*100);}for(int i=0;i<_ak.Count;i++){var a=_ak[i];if(!_g(a))continue;if(a.EnableBroadcasting
!=on)a.EnableBroadcasting=on;if(!on||r<=a.Radius+1&&(r>=a.Radius-1||_a-_fv<5))continue;a.Radius=(float)r;_fv=_a;}}_b _ft=_b.Idle;double _fv=-99;
bool _d7;int _hd;double _d6;bool Flying{get{return _c==_b.Undock||_c==_b.Wait||_c==_b.Home||_c==_b.Dock||_c==_b.Build;}}bool _am(IMyTerminalBlock b){
return b!=null&&!b.Closed&&b.CubeGrid==Me.CubeGrid;}bool _g(IMyTerminalBlock b){return _am(b)&&b.IsFunctional;}void _j(_b s){if(!Flying)_fj=_a;_ce=s==_b.Home;
_aC=_ce&&(_aC||_c==_b.Undock||_c==_b.Dock);_bb=-1;_c=s;_aM=_a;_al=false;_c8=0;_cf=-1;_cg=0;_c9=_c7=false;if(s!=_b.Docked)_S=false;
if(_g(_e)&&_e.ThrowOut)_e.ThrowOut=false;_d5(s!=_b.Docked);if(s==_b.Build){_q=_f.Go;_bD=_aV=_a;_s=-1;_A=0;_ck=false;_di=0;_dj=_a;}if(s
==_b.Docked){_dk=_a;_bd=-99;_d8=0;_dl=false;}if(Flying&&_g(_m)){_m.SetAutoPilotEnabled(false);_m.DampenersOverride=false;}if(s==_b.Docked)_b9
=0;Save();}void _d5(bool on){_cl=0;_aW.Clear();_dm=float.NaN;for(int i=0;i<_G.Count;i++)if(_am(_G[i])){_G[i].ThrustOverridePercentage=0;_G[i].Enabled
=on;}for(int i=0;i<_ae.Count;i++)if(_am(_ae[i])){var g=_ae[i];g.Pitch=g.Yaw=g.Roll=0;g.GyroOverride=false;g.Enabled=on;}for(int i=0;i<_H.Count;i++)
if(_g(_H[i]))_H[i].Enabled=false;if(on)for(int i=0;i<_t.Count;i++)if(_g(_t[i]))_t[i].ChargeMode=ChargeMode.Auto;if(_g(_m))_m.DampenersOverride
=true;}void _hi(string c){if(c=="dock"||c=="start"||c=="kontynuuj"||c=="wylot")_b8=-99;if(c=="start"||c=="kontynuuj"){if(Attached)_j(_b.Docked);else if(_c
!=_b.Build&&_c!=_b.Wait){_s=-1;_ck=false;_ag(_f.Go);_j(_b.Build);}_v=true;_k="";_d="";_aV=_a;Save();}else if(c=="reset"){_bc++;_cm(false,
-1,9);_cm(true,-1,9);_d="stacja i baza zapomnialy zgloszone bloki";}else if(c=="wylot"){_v=false;if(_c!=_b.Docked){_d="wylot dziala tylko z portu";return;
}string no=_cn();if(no!=null){_d=no;return;}_S=true;}else if(c=="dock"){_S=_v=false;if(_c==_b.Build){_k="rozkaz";Save();return;}if(Attached)
{if(_c!=_b.Docked){_d="";_j(_b.Docked);}return;}_d="rozkaz";_b9=0;_g6=_a;_j(_b.Home);}else if(c=="stop"){_S=_v=false;_d="stop";if(Attached)
{if(_c!=_b.Docked)_j(_b.Docked);}else if(_g(_m))_j(_b.Idle);else{_d="hamuje bez Remote Control, zabierz mnie";if(_c!=_b.Dead)_j(_b.Dead);}}else _d
="nie znam: "+c;}string _cn(){return _bv.Length>0?"brakuje: "+_bv:!_g(_m)?"Remote Control uszkodzony":_cb<=0?"baterie wylaczone":_a7==0?"gyro uszkodzone"
:_bz<_bw||_c2?"uszkodzony silnik":_U<ReadyCharge?_d9:null;}const string _d9="bateria sie laduje";bool Lone{get{return!Attached&&!DockCorridor
&&(_z==0||!DockRadioFresh);}}void _he(){long _V=Flying?0:_aU();while(_c0.HasPendingMessage){var m=_c0.AcceptMessage();if(_fw(m)||_hv(m)
||m.Tag!=DockChannel+".port")continue;if(!(m.Data is MyTuple<MatrixD,Vector3D,Vector3D,Vector3D,double,MyTuple<bool,bool,long,long,long,Vector3D>>)){_d0="odebrane dane sa w innym formacie, skrypt nadawcy jest z innej wersji";
_c6=_a;continue;}var d=(MyTuple<MatrixD,Vector3D,Vector3D,Vector3D,double,MyTuple<bool,bool,long,long,long,Vector3D>>)m.Data;if(m.Source!=d.Item6.Item5||m.Source
==0)continue;long id=d.Item6.Item3;if(_V!=0?id!=_V:d.Item6.Item5!=_z&&!Lone){_d0=_V!=0?"slysze baze, czekam, az wybierze ten connector":"slysze inna baze niz moja, dock poprosi ja o port";
_c6=_a;continue;}_ea=_a;if((_c==_b.Dock||_c==_b.Undock||_aC)&&_y!=0&&id!=_y){if(_bb<0||_a-_dX>3)_bb=_a;_dX=_a;_cd=_c4=false;
continue;}if(id==0){_hw(d.Item6.Item5);continue;}_bb=-1;bool _eb=_z!=d.Item6.Item5||_y!=id;_fx(d.Item6.Item5);_u=d.Item1;_c3=d.Item2;
_a8=d.Item3;_x=d.Item4;_aB=d.Item5;_cd=d.Item6.Item1;_c4=d.Item6.Item2;_y=id;_dZ=d.Item6.Item4;_fi=d.Item6.Item6.X;_dY=d.Item6.Item6.Y;_a9
=_a;_af=true;_dW=true;_c6=-99;if(_eb){_b8=-99;Save();_N("MATKA PRZYDZIELILA PORT "+_y+" / PB "+_z);}}if(_bb>=0&&_a-_bb>15&&_a-_dX<3
&&_a-_a9>_co&&!Attached&&(_c==_b.Dock||_c==_b.Undock||_aC)){_bb=-1;_d="moj port zniknal, zabierz mnie";_j(_b.Dead);}if(_af&&!_dW&&_T>0)
{if(!Fresh)_a8=Vector3D.Zero;Vector3D _hx=_be(_x)*_T,p=_u.Translation;double w=_a8.Length();if(w>1e-6){MatrixD r=MatrixD.CreateFromAxisAngle(_a8
/w,w*_T);_u=MatrixD.CreateWorld(p,Vector3D.TransformNormal(_u.Forward,r),Vector3D.TransformNormal(_u.Up,r));}_u.Translation=p+_c3*_T;_x+=_hx;
}_dW=false;}void _dc(bool _ci){if(!_ci){_c5=true;return;}if(!_c5||!_g(_m)||!Fresh||_y==0||_aU()!=_y)return;_c5=false;MatrixD m=_e.OtherConnector.WorldMatrix;
_ba=_y;if(_Y.Count>9&&!_Y.ContainsKey(_ba))_Y.Remove(_fn(0));_Y[_ba]=Vector3D.TransformNormal(_aX(_X,m.Forward),MatrixD.Transpose(m));
Save();}bool _hy(){double d=Out();return d>0&&d<_ec()-1&&(_i-_u.Translation-_u.Forward*d).Length()<2.5;}long _aU(){return _g(_e)&&_e.Status==
MyShipConnectorStatus.Connected?_fy():0;}bool Attached{get{return _am(_e)&&_e.Status==MyShipConnectorStatus.Connected;}}long _fy(){var o=_e.OtherConnector;
return o!=null?o.EntityId:0;}const double _co=30;bool Fresh{get{return _af&&_a-_a9<3;}}bool Steady{get{return Fresh&&_cd&&_a8.Length()<0.005;}
}bool Open{get{return _c4&&(_dZ==0||_e!=null&&_dZ==_e.EntityId);}}bool Barred{get{return _dY>0;}}double Out(){return Vector3D.Dot(_i-_u.Translation,
_u.Forward);}void _ed(){_E((_af&&_a-_a9<_co?_c3:Vector3D.Zero)-_o);_Q(_p,Vector3D.Zero);}Vector3D _be(Vector3D p){return _c3+_a8.Cross(p
-_u.Translation);}double _ec(){Vector3D o=_u.Translation-_x;double r=_aB+Clearance+7,b=Vector3D.Dot(o,_u.Forward),s=b*b-o.LengthSquared()+r*
r;return Math.Max(StandOff,s>0?-b+Math.Sqrt(s):0);}void _fk(){_fg=_a;_cl=0;_aW.Clear();_G.Clear();_ae.Clear();_t.Clear();_ak.Clear();_bt.Clear();
_H.Clear();_bu.Clear();_m=null;_e=null;GridTerminalSystem.GetBlocks(_b7);for(int i=0;i<_b7.Count;i++){var b=_b7[i];if(b.CubeGrid!=Me.CubeGrid)continue;
if(b is IMyThrust)_G.Add((IMyThrust)b);else if(b is IMyGyro)_ae.Add((IMyGyro)b);else if(b is IMyBatteryBlock)_t.Add((IMyBatteryBlock)b);else if(b is IMyRadioAntenna)
_ak.Add((IMyRadioAntenna)b);else if(b is IMyBeacon)_bt.Add((IMyBeacon)b);else if(b is IMyShipWelder)_H.Add((IMyShipWelder)b);else if(b is IMyInteriorLight)
{if(!b.CustomName.Contains("Ignore"))_bu.Add((IMyInteriorLight)b);}else if(b is IMyRemoteControl)_m=(IMyRemoteControl)b;else if(b is IMyShipConnector)_e=(IMyShipConnector)b;
}if(_G.Count>_bw)_bw=_G.Count;_bv=(_m==null?"Remote Control, ":"")+(_e==null?"connector, ":"")+(_G.Count==0?"silniki, ":"")+(_ae.Count
==0?"gyro, ":"")+(_t.Count==0?"bateria, ":"")+(_ak.Count==0?"antena, ":"")+(_H.Count==0?"spawarka, ":"");}void _fr(){double _ee=0,_ao=0;_cb=_bx=0;
for(int i=0;i<_t.Count;i++)if(_g(_t[i])&&_t[i].Enabled){_ao+=_t[i].CurrentStoredPower;_ee+=_t[i].MaxStoredPower;_cb+=_t[i].MaxOutput;double io
=_t[i].CurrentInput-_t[i].CurrentOutput;_bx+=io>0?io*0.8:io;}_U=_ee>0?_ao/_ee:0;if(_g(_m)&&_bA<=0)_aN=Math.Max(1,_m.CalculateShipMass().PhysicalMass);
if(_aU()==0&&_bA<=0){if(_g(_m))_ca=_aN;else _aN=_ca;}if(_c==_b.Docked)_hz();if(_ah.Count==0)_bE();else _fz();string _bF=(Room*1000).ToString("0")
+" L";if(_bF!=_ef&&_ah.Count>0){_ef=_bF;_N("LADOWNOSC "+_bF);}}string _ef="";void _fs(){bool rc=_g(_m);MatrixD m=rc?_m.WorldMatrix:Me.WorldMatrix;
_i=rc?_m.CenterOfMass:Me.GetPosition();_o=rc?_m.GetShipVelocities().LinearVelocity:(Vector3D)Me.CubeGrid.LinearVelocity;_p=_g(_e)?_e.WorldMatrix.Forward:m.Backward;
_X=_aX(m.Up,_p);_ar[0]=m.Right;_ar[1]=m.Left;_ar[2]=m.Up;_ar[3]=m.Down;_ar[4]=m.Backward;_ar[5]=m.Forward;if(_a>=_cl)_fA();double _dn=double.MaxValue;
for(int k=0;k<6;k++)_dn=Math.Min(_dn,_by[k]);_c2=_dn<1;_aA=_dn*MaxPush/_aN;}double _cl;List<int>_do=new List<int>();List<float>_aW=new List<float>();
float _dm=float.NaN,_fB,_fC;void _fA(){_cl=_a+0.5;_dm=float.NaN;for(int k=0;k<6;k++)_by[k]=0;_bz=0;_a7=0;_do.Clear();_aW.Clear();for(int i=
0;i<_G.Count;i++){if(!_g(_G[i])){_do.Add(0);_aW.Add(0);continue;}int _R=_hA(_G[i]);_do.Add(_R);_aW.Add(_G[i].ThrustOverridePercentage);if(_fD(_G[i]))
{_bz++;_by[_R]+=_G[i].MaxEffectiveThrust;}}for(int i=0;i<_ae.Count;i++)if(_fD(_ae[i]))_a7++;}bool _fD(IMyTerminalBlock b){return _g(b)&&
(!Flying||_a-_fj<1||b.IsWorking);}int _hA(IMyThrust t){Vector3D d=t.WorldMatrix.Backward;for(int k=0;k<5;k++)if(Vector3D.Dot(d,_ar[k])>0.7)return k;return 5;
}void _hj(){if(!_g(_m)||_a7==0||_c2){if(_aU()!=0){_d="awaria przed odpieciem, zostaje";_j(_b.Docked);return;}_d=!_g(_m)?"brak Remote Control, zabierz mnie"
:_a7==0?"gyro zniszczone, zabierz mnie":"brak ciagu w jedna strone, zabierz mnie";_j(_b.Dead);return;}Vector2 r=_m.RotationIndicator;if(_m.IsUnderControl
&&(_m.MoveIndicator.LengthSquared()>0.01f||r.LengthSquared()>0.01f||Math.Abs(_m.RollIndicator)>0.01f)){_d="przejales stery";_v=false;_j(_b.Idle);return;
}if((_c==_b.Home||_w)&&_U<SosCharge){_d="malo pradu, zabierz mnie";_j(_b.Dead);return;}if(_c!=_b.Wait&&_c!=_b.Build)return;string _bf=_U<HomeCharge
?"malo pradu":_bz<_bw?"uszkodzony silnik":null;if(_bf==null&&_c==_b.Build)_bf=!_dp()?"uszkodzona spawarka":_a-Math.Max(_P,0)>20?_l?"nie slysze statku do naprawy"
:"nie slysze stacji budowy":null;if(_bf!=null){if(_c==_b.Build){if(_k.Length==0)_k=_bf;}else{_d=_bf;_j(_b.Home);}}}void _hk(){_w=_c==_b.Wait;
_bG=_fe;switch(_c){case _b.Build:if(Attached){_d="";_j(_b.Docked);break;}Build();break;case _b.Idle:if(_g(_e)&&_e.Status==MyShipConnectorStatus.Connected)
{_d="";_j(_b.Docked);}break;case _b.Docked:if(!_g(_e)||_e.Status!=MyShipConnectorStatus.Connected){_d="odpiety recznie";_j(_b.Idle);break;}if(!_dl)
{if(_a>=_dq){_dq=_a+0.5;_dl=!_hB();}if(!_dl)break;}if(_v&&!_S&&_a>=_d8){_dr=false;_hC();_d8=_dr?0:_a+0.9;}if(!_S)
break;string no=_cn();if(no!=null){_d=no;_S=false;break;}if(!Steady||_y!=_aU()){_w=true;_d=Fresh?"czekam, az baza przestanie sie obracac"
:"brak sygnalu bazy";break;}if(!Open||Barred){_w=true;_d=Open?"czekam: wylot z portu zasloniety":"czekam: port bez pradu";break;}_d="";_eg();_j(_b.Undock);
break;case _b.Undock:if(Attached){if(!Steady||!Open||Barred){_j(_b.Docked);_S=true;break;}_cl=0;_fr();_fs();string _bg=_cn();if(_bg!=null){_d
=_bg;_j(_b.Docked);break;}_e.Disconnect();break;}if(_fE(true)){_cc=_i-_x;_j(_b.Wait);}break;case _b.Wait:if(Attached){_d="";_j(_b.Docked);break;
}if(_aY&&_hD())break;if(_v&&_a-_aM>0.1){string _ds=_fF();if(_ds==null&&_l&&!ShipSteady)_ds="czekam, az statek stanie";if(_ds==null){_d=_k="";
_j(_b.Build);break;}_d=_ds;if(_a-_aM>30){_j(_b.Home);break;}}if(!Fresh){_ed();break;}double _cp=_aB+Clearance+7,_ao=_cc.Length();if(_ao>1&&_ao<_cp)
_cc*=_cp/_ao;_cq(_x+_cc,_be(_x));_Q(_p,Vector3D.Zero);break;case _b.Home:if(Attached){_d="";_j(_b.Docked);break;}if(!_g(_e)){_d="connector uszkodzony, nie zadokuje";
_j(_b.Idle);break;}if(_b9>=MaxTries){_d="nie moge zadokowac, zabierz mnie";_j(_b.Dead);break;}if(!Fresh){double _at=Vector3D.Distance(_i,_x),_fG=_aB
+150;if(_ch&&_af&&_at>_fG+20){_d="wracam w zasieg bazy";_cq(_x+(_i-_x)*(_fG/_at),Vector3D.Zero);_Q(_p,Vector3D.Zero);break;}_ch=false;_ed();
_w=true;_d=DockRadioFresh?"czekam na przydzial portu od matki":"szukam matki przez radio";break;}_ch=false;if(_ce){_ce=_aC=false;Save();if(_hy())
{_eg();_j(_b.Dock);_al=true;break;}}if(_d.StartsWith("czekam")||_d.StartsWith("wracam w"))_d="";Vector3D f=_u.Forward,q=_u.Translation+f*_ec(),
qv=_be(q);_cq(q,qv);_Q(-f,Vector3D.Zero);if(Vector3D.Distance(_i,q)>1.5||(_o-qv).Length()>0.3||Vector3D.Dot(_p,f)>-0.998)break;if(!Open||Barred){_w=true;
_d=Open?"czekam: wylot z portu zasloniety":"czekam: port zajety albo bez pradu";break;}if(!Steady){_w=true;_d="czekam, az baza przestanie sie obracac";break;
}_eg();if(_Y.ContainsKey(_y))_aT=_Y[_y];else _aT=Math.Abs(_aT.X)>Math.Abs(_aT.Y)?new Vector3D(Math.Sign(_aT.X),0,
0):new Vector3D(0,_aT.Y<0?-1:1,0);_j(_b.Dock);break;case _b.Dead:if(_aU()!=0){_d="";_j(_b.Docked);break;}if(!_g(_m)){_E(-_o);_d2=true;}else if
(_d2){_d2=false;_d5(true);}break;case _b.Dock:if(!_g(_e)){_d="connector poza gridem lub uszkodzony";_j(_b.Idle);break;}else if(_e.Status==MyShipConnectorStatus.Connected)
{if(_aU()==_y){_d="";_j(_b.Docked);break;}_e.Disconnect();_bh("to nie moj port, odlatuje");}if(!Fresh)_bh("zgubiony sygnal portu, odlatuje");else
if(!Open)_bh("port zajety albo bez pradu, odlatuje");else if(_fi<Out())_bh("cos stoi przed portem, odlatuje");else if(!Steady)_bh("baza sie rusza, odlatuje");
bool _bi=!_al&&_e.Status==MyShipConnectorStatus.Connectable;long o=_bi?_fy():0;if(o!=0&&o!=_y){_bh("to nie moj port, odlatuje");_bi=false;}if(!_bi)
_cf=-1;else if(_cf<0)_cf=_a;if(_fE(_al)&&_al){_j(_b.Home);_ce=_aC=false;Save();break;}if(_bi&&!_al&&(_c7||_a-_cf>3))_e.Connect();
break;}}void _hn(){if(!_g(_e)||Attached)return;bool on=!(_c==_b.Undock||_c==_b.Dock&&_al||_aC)||_af&&Vector3D.Dot(_e.GetPosition()+_p*ConnectorFace
-_u.Translation,_u.Forward)>6;if(_e.Enabled!=on)_e.Enabled=on;}void _bh(string _eh){if(_al)return;_al=true;_aM=_a;_b9++;_d=_eh;}void _eg()
{_aT=Vector3D.TransformNormal(_aX(_X,_u.Forward),MatrixD.Transpose(_u));}bool _fE(bool _cr){Vector3D f=_u.Forward,up=_aX(Vector3D.TransformNormal(_aT,
_u),f);Vector3D c=_g(_e)?_e.GetPosition()+_p*ConnectorFace-_i:_p*2;Vector3D _aE=_u.Translation+f*Vector3D.Dot(c,_p)-up*Vector3D.Dot(c,_X)+f.Cross(up)*
Vector3D.Dot(c,_p.Cross(_X));Vector3D x=_i-_aE,u=_o-_be(_aE);double d=Vector3D.Dot(x,f);bool _bi=!_cr&&d<6;if(_bi)_bG=_cZ;Vector3D _bH=x-f*d,_R=_bH
*(_bi?-0.8:-0.4);double _aF=_bH.Length(),l=_R.Length(),_hE=Vector3D.Dot(_p,-f),_K;if(l>1)_R/=l;_Q(-f,up);if(_cr){if(_a-_a9>_co){_w=true;_d
="czekam na sygnal portu";_E(-_o);return false;}if(_dY>Out()){_w=true;_d="czekam: droga od portu zaslonieta";_E(_R-u);return false;}if(_d.StartsWith("czekam"))
_d="";_K=d<3?1.5:CorridorSpeed;_E(f*Math.Min(_K,0.6+_aA*(_a-_aM))+_R-u);return Vector3D.Dot(_i-_u.Translation,f)>_ec()-1;}_K=-Math.Min(CorridorSpeed,
Math.Sqrt(DockSpeed*DockSpeed+2*Math.Min(0.15,0.2*_aA)*Math.Max(0,Math.Min(d,6)-1.5)+2*Math.Min(0.4,0.25*_aA)*Math.Max(0,d-6)));double _hF=d>2.5?0.15+0.05*d:d>
1.5?0.04:0.1;_c7=_aF<_hF&&_hE>0.998&&(d>8||Vector3D.Dot(_X,up)>0.998);if(!_c7){_K=d<2?0.2:0;_c9=false;}else{_K=Math.Max(_K,-Math.Max(0,d+0.1));double
_fH=-Vector3D.Dot(u,f);if(_fH>0.05)_c9=true;if(d<0.5&&_fH<0.03&&(_c9||d<0.05)){_cg+=_T;_K=0;}else if(_cg<0.7)_cg=0;if(_cg>=0.7)_K=0;
}_E(f*_K+_R-u);_c8=d<1?_c8+_T:0;if(_c8>10||_a-_aM>180)_bh("poprawiam podejscie nr "+(_b9+2));return false;}static double _L(Vector3D
p,int k){return k==0?p.X:k==1?p.Y:p.Z;}class _dt{public Vector3D Center,Half;public MatrixD Axes;public Vector3D Local(Vector3D p){return Vector3D.TransformNormal(p-Center,MatrixD.Transpose(Axes));
}public Vector3D World(Vector3D p){return Center+Vector3D.TransformNormal(p,Axes);}public int Face(Vector3D p){int k=0;for(int i=1;i<3;i++)if(Math.Abs(_L(p,i))-_L(Half,i)>Math.Abs(_L(p,k))-_L(Half,k))
k=i;return k;}public bool Cuts(Vector3D p,Vector3D q,double _hG){double lo=0,hi=1;for(int i=0;i<3;i++){double h=_L(Half,i)+_hG,x=_L(p,i),d=_L(q,i)-x;
if(Math.Abs(d)<1e-8){if(Math.Abs(x)>h)return false;continue;}double a=(-h-x)/d,b=(h-x)/d;lo=Math.Max(lo,Math.Min(a,b));hi=Math.Min(hi,Math.Max(a,b));if(hi<lo)return
false;}return true;}}static Vector3D _ei(Vector3D p,int k,double _ej){if(k==0)p.X=_ej;else if(k==1)p.Y=_ej;else p.Z=_ej;return p;}_dt _W;int _cs,
_bj;bool _hH(string value,out _dt _fI,out int _bI){_fI=null;var a=value.Split(',');if(!int.TryParse(a[0],out _bI)||_bI<0||_bI>2)return
false;if(a.Length==1)return true;if(a.Length!=13)return false;Vector3D[]v=new Vector3D[4];for(int i=0;i<4;i++){double x,y,z;if(!_aZ(a[1+i*3],out x)||!_aZ(a[2+i*3],out
y)||!_aZ(a[3+i*3],out z))return false;v[i]=new Vector3D(x,y,z);}if(Math.Abs(v[2].LengthSquared()-1)>.0001||Math.Abs(v[3].LengthSquared()-1)>.0001||Math.Abs(Vector3D.Dot(v[2],v[3]))>.0001
||v[1].X<1.24||v[1].Y<1.24||v[1].Z<1.24)return false;_fI=new _dt{Center=v[0],Half=v[1],Axes=MatrixD.CreateWorld(Vector3D.Zero,v[2],v[3])};return true;}Vector3D[]
_ct=new Vector3D[8];bool[]_fJ=new bool[8];Vector3D _fK(Vector3D _cu){if(_W==null||!SmallBuild)return _cu;Vector3D q=_W.Local(_cu);
int a=_W.Face(q);double x=_L(q,a),_fL=_L(_W.Half,a);if(Math.Abs(x)>=_fL+7.5)return _cu;return _W.World(_ei(q,a,(x>=0?1:-1)*(_fL+9)));
}Vector3D _hI(Vector3D _aE){var h=_W;if(h==null||!SmallBuild)return _aE;Vector3D p=h.Local(_i),g=h.Local(_aE);int _bk=h.Face(p);if(Math.Abs(_L(p,_bk))<_L(h.Half,_bk)+6)
{p=_ei(p,_bk,(_L(p,_bk)>=0?1:-1)*(_L(h.Half,_bk)+10));return h.World(p);}if(!h.Cuts(p,g,5.9))return _aE;Vector3D r=h.Half+new Vector3D(10),_ai=p;
double _ek=double.MaxValue;for(int i=0;i<8;i++){_ct[i]=new Vector3D((i&1)==0?r.X:-r.X,(i&2)==0?r.Y:-r.Y,(i&4)==0?r.Z:-r.Z);_fJ[i]=!h.Cuts(_ct[i],g,6);
}for(int i=0;i<8;i++){Vector3D a=_ct[i];if(h.Cuts(p,a,5.9))continue;double d=Vector3D.Distance(p,a);for(int k=0;k<8;k++){if(!_fJ[k]||(i^k)==7)continue;double
_el=d+Vector3D.Distance(a,_ct[k])+Vector3D.Distance(_ct[k],g);if(_el<_ek-.01||i==k&&_el<=_ek+.01){_ek=_el;_ai=a;}}}return h.World(_ai);}Vector3D
_hJ(Vector3D _au){if(_W==null||!SmallBuild||_au.LengthSquared()<1e-8)return _au;var h=_W;Vector3D p=h.Local(_i),v=Vector3D.TransformNormal(_au,MatrixD.Transpose(h.Axes));
int _cv=h.Face(p);double _fM=_L(p,_cv)>=0?1:-1;double _du=Math.Abs(_L(p,_cv))-_L(h.Half,_cv)-5.1;double a=Math.Max(.01,_aA*.45),_hK=Math.Max(_o.Length(),_au.Length());
if(!h.Cuts(p,p+v*(1.5+_hK/(2*a)),5.1))return _au;double _fN=Math.Sqrt(a*a*2.25+2*a*Math.Max(0,_du))-1.5*a;if(_L(v,_cv)*_fM<-_fN)v=_ei(v,_cv,-_fN*_fM);
return Vector3D.TransformNormal(v,h.Axes);}void _cq(Vector3D q,Vector3D pv){if(_W!=null&&SmallBuild)q=_hI(q);Vector3D e=q-_i;double d=e.Length(),
a=0.55*_aA,_em=1.5;double sp=Math.Min(Cruise,Math.Sqrt(a*a*_em*_em+2*a*d)-a*_em);Vector3D _K=d>0.01?e/d*sp:Vector3D.Zero;_E(_hJ(_hL(_hM(_hN(_K
+pv,d),d),d))-_o);}Vector3D _hN(Vector3D _aa,double _bl){return _af?Round(_aa,_bl,_x,_aB+Clearance,_be(_x),_bB||_l&&!_C&&_c==_b.Build)
:_aa;}Vector3D _hL(Vector3D _aa,double _bl){return Near?Round(_aa,_bl,_h.Hull,_h.R+Clearance,_h.V,true):_aa;}Vector3D _hM(Vector3D _aa,
double _bl){return _bm?Round(_aa,_bl,_bJ,_bK,Vector3D.Zero,true):_aa;}Vector3D Round(Vector3D _aa,double _bl,Vector3D c,double R,Vector3D bv,bool _hO)
{Vector3D w=_aa-bv,q=_i-c;double _cw=q.Length(),s=w.Length();if(_cw<1||s<0.01)return _aa;Vector3D qn=q/_cw,wn=w/s;if(_cw<R-4)return!_hO&&Vector3D.Dot(qn,wn)
>0.3?_aa:bv+qn*3;double _en=-Vector3D.Dot(q,wn);if(_en<=0||_en>_bl)return _aa;Vector3D _eo=q+wn*_en;if(_eo.Length()>=R)return _aa;Vector3D m=_eo.Length()
>0.5?_eo:Vector3D.CalculatePerpendicularVector(qn);m=_aX(m,qn);double _ep=Math.Min(1,R/_cw),_hP=Math.Sqrt(1-_ep*_ep);double _hQ=_cw<3*R?Math.Min(s,Math.Max(3,
Math.Sqrt(0.55*_aA*R))):s;return bv+(m*_ep-qn*_hP)*_hQ;}void _E(Vector3D dv){_bL=dv+_o;Vector3D a=dv/_bG;double _au=_bL.Length(),_bn=_fd;if(_o.Length()
<0.01&&_au>0.01&&_a>=_dv)_dv=_a+0.15;if(_c!=_b.Build||_au<0.03||Vector3D.Dot(_o,_bL)>0.2*_au*_au)_eq=_a;else if(_a-_eq>0.4){_bn=Math.Min(_g4,
_fd+1.2*(_a-_eq-0.4));_dv=_a+0.15;}if(_a<_dv&&a.Length()<_bn&&_au>0.01)a=Vector3D.Normalize(_bL)*_bn;double mw=0;for(int k=0;k<6;k++){double _bM=
Vector3D.Dot(a,_ar[k])*_aN;_c1[k]=_bM>0&&_by[k]>0?Math.Min(MaxPush,_bM/_by[k]):0;mw+=_c1[k]*_by[k]*_g3/1e6;}double _hR=mw>_cb*MaxPush
?_cb*MaxPush/mw:1;if(_aW.Count!=_G.Count)_fA();for(int i=0;i<_G.Count;i++){float o=(float)(_c1[_do[i]]*_hR),_dw=_aW[i];if(o<0.002f)o=0;if(Math.Abs(_dw
-o)<=0.004f&&(o!=0||_dw==0)||!_g(_G[i]))continue;_G[i].ThrustOverridePercentage=o;_aW[i]=o;}}void _Q(Vector3D _fO,Vector3D up){Vector3D x=_p.Cross(_fO);double
s=x.Length(),c=Vector3D.Dot(_p,_fO),_dx=Math.Atan2(s,c);Vector3D w=s>1e-6?x/s*_er(_dx):c<0?_X*_er(Math.PI):Vector3D.Zero;if(up!=Vector3D.Zero&&_dx<0.8){Vector3D
p=_aX(up,_p);w+=_p*_er(Math.Atan2(Vector3D.Dot(_X.Cross(p),_p),Vector3D.Dot(_X,p)));}if(w.Length()<0.001)w=_p*((long)_a%2==0?0.001:-0.001);w*=AttitudeSign;float
gx=(float)Vector3D.Dot(w,_ar[0]),gy=(float)Vector3D.Dot(w,_ar[2]),gz=(float)Vector3D.Dot(w,_ar[4]);if(Math.Abs(gx-_dm)<0.0005f&&Math.Abs(gy-_fB)<0.0005f&&Math.Abs(gz
-_fC)<0.0005f)return;_dm=gx;_fB=gy;_fC=gz;for(int i=0;i<_ae.Count;i++){var g=_ae[i];if(!_g(g))continue;Vector3D l=Vector3D.TransformNormal(w,MatrixD.Transpose(g.WorldMatrix));
g.Pitch=(float)l.X;g.Yaw=(float)l.Y;g.Roll=(float)l.Z;g.GyroOverride=true;}}static double _er(double _dx){return MathHelper.Clamp(_dx*1.5,-0.7,0.7);}static Vector3D
_aX(Vector3D v,Vector3D _es){Vector3D r=v-_es*Vector3D.Dot(v,_es);return r.LengthSquared()>1e-8?Vector3D.Normalize(r):Vector3D.CalculatePerpendicularVector(_es);
}enum _f{Go,In,Work,Out}const double _dy=0.171,_hS=1.3;const double _hT=1.5;const double _cx=3;class _av{public string Part;public int Count;}IMyBroadcastListener
_fl,_fm;class _bo{public MatrixD Grid;public string[]F;public double T=-99;public bool New,Shift,Mine,Free,Job;public long From;public Vector3D Hull,V,W;public
double R;public bool Held;}_bo _aG=new _bo(),_aw=new _bo(),_h=new _bo();bool _l;bool _C,_ch;bool _bB;bool _bm;Vector3D _bJ;int _fP
=-1;double _et;double _bK,_eu,_dj;bool _v,_an;bool _ck,_dz;string _k="",_aH="",_dA="";double _P=-99,_aV,_aP;MatrixD _ax;
Vector3D _aD;Vector3I _fQ,_fR,_cy,_bN;int _dB,_bO,_I=-1,_cz,_dC;bool _bP,_dD,_bQ;bool SmallBuild{get{return _bP
&&!_l;}}bool EnableRepairs{get{return!_bP;}}double BuildCellSize{get{return SmallBuild?0.5:2.5;}}double FlatDeep{get{return WeldGap+_dy+(SmallBuild?0.2:1.2);
}}bool CanRebind{get{return _c==_b.Docked||_c==_b.Idle||_c==_b.Wait;}}void _fS(){_W=null;_bj=_cs=0;_bp=0;_aG.F=null;_aG.T
=-99;_aG.Job=_aG.New=_aG.Mine=_bm=false;_bQ=_dD=_bP=false;if(_l)return;_an=_a0=false;_P=-99;_s=_I=_aQ
=_ev=-1;_J.Clear();_cA.Clear();_dA=_aH="";}double _ew,_ex;const double _hU=0.3,_hV=3,_hW=1.1,_hX=0.25;int _aI;
double _ey;double _fT,_a1;bool _a0;bool _fU,_bC=true;double _fV=-99,_fW;List<_av>_J=new List<_av>(),_cA=new List<_av>();_f _q;int
_s=-1,_bc;int _aQ=-1,_dE;Vector3I _ez;Vector3I _aJ,_ab,_dF,_cB;const double _hY=0.8;Vector3D _ac;double _bD,_eA,_aR,
_eB,_A,_fX=-99,_di;int _eC,_eD,_eE;bool HasJob{get{return _an&&_bC&&_I>=0&&!Left&&_a-_P<5;}}bool Left{get{return _I==
_aQ&&_bN==_ez;}}void _hf(){if(_aG.F!=null&&CanRebind&&_a-_aG.T>4)_fS();_fY(_fl,_aG,false);_fY(_fm,_aw,true);_hZ();
if(_a>_h.T&&_a-_h.T<_co)_h.Hull+=_h.V*_T;var j=Job();if(j.New)_fZ(j);if(_l){_aD=ShipAt;_aP=ShipR+Clearance;if(_an&&_a>_P)_ax.Translation
+=_f0(_ax.Translation)*_T;}}_bo Job(){return!_l?_aG:_C?_h:_aw;}Vector3D ShipAt{get{return _C?_h.Hull:_x;}}double ShipR{get{return
_C?_h.R:_aB;}}bool ShipFresh{get{return _C?_a-_h.T<3:Fresh;}}bool ShipHeld{get{return _C?_h.Held:_cd;}}double ShipTurn{get{return(_C
?_h.W:_a8).Length();}}bool ShipSteady{get{return ShipFresh&&ShipHeld&&ShipTurn<0.005;}}Vector3D _f0(Vector3D p){return!_C?_be(p):ShipFresh?_h.V
+_h.W.Cross(p-_h.Hull):_a-_h.T<_co?_h.V:Vector3D.Zero;}bool Near{get{return _h.R>0&&_a-_h.T<120;}}void _g8(string s){Vector3D at
=Vector3D.Zero;double r=0;foreach(var x in s.Split(';')){if(x.StartsWith("poz="))_f1(x.Substring(4),out at);else if(x.StartsWith("promien="))_aZ(x.Substring(8),
out r);}if(r>0){_h.Hull=at;_h.R=r;_h.T=-30;}}bool _h0(Vector3D p,double r){return _f2(p,r).Length==0;}const double _h1=4;string _f2(Vector3D
p,double r){double a=r+_aB+2*Clearance+_h1-Vector3D.Distance(p,_x),b=_bm?r+Clearance+_bK+15-Vector3D.Distance(p,_bJ):-1;return a>=0?"za blisko bazy drona, odlec "
+(int)(a+1)+" m":b>=0?"za blisko stacji budowy, odlec "+(int)(b+1)+" m":"";}bool _hv(MyIGCMessage m){if(m.Tag!=NetChannel+".praca")return false;if(!(m.Data
is MyTuple<MatrixD,string,MyTuple<Vector3D,double,Vector3D,Vector3D,bool>>))return true;var d=(MyTuple<MatrixD,string,MyTuple<Vector3D,double,Vector3D,Vector3D,bool>>)m.Data;
var f=(d.Item2??"").Split('|');var s=d.Item3;if(!HelpOthers||m.Source==_z||f.Length<12||f[0]!="W1"||f[10]!=m.Source.ToString()||f[9]!=Me.EntityId.ToString())return
true;if(!(s.Item2>0&&s.Item2<2000)||!s.Item1.IsValid()||!s.Item3.IsValid()||!s.Item4.IsValid()||!d.Item1.IsValid()||!_h2(f))return true;if(_n==0&&_a<15&&_v
&&_z!=0){_n=m.Source;_cC=_F;}if(m.Source!=_n)return true;var j=_h;j.From=m.Source;j.Grid=d.Item1;j.F=f;j.T=_a;j.New=j.Shift=j.Mine=true;j.Job
=f[7].Split(';').Length>6;j.Hull=s.Item1;j.R=s.Item2;j.V=s.Item3;j.W=s.Item4;j.Held=s.Item5;return true;}static bool _h2(string[]f){try{int.Parse(f[1]);int.Parse(f[2]);
var b=f[5].Split(',');_ap(b,0);_ap(b,3);b=f[7].Split(';');var n=new List<_av>();if(b.Length>6){int.Parse(b[0]);_ap(b[1].Split(','),0);_ap(b[2].Split(','),0);
int.Parse(b[3]);int.Parse(b[4]);_dG(b[6],n);if(b.Length>7)int.Parse(b[7]);if(b.Length>8)_ap(b[8].Split(','),0);}foreach(var x in f[8].Split(';'))_dG(x,n);return
true;}catch(Exception){return false;}}double _hu(){double r=0;foreach(var c in _ay)if(c.Key!=_bq&&(_F-c.Value.Heard<_dH||c.Key==_n))r=
Math.Max(r,Vector3D.Distance(_i,c.Value.At)+c.Value.R);return _n!=0&&_n==_h.From&&Near?Math.Max(r,Vector3D.Distance(_i,_h.Hull)+_h.R):r;}void
_fY(IMyBroadcastListener from,_bo j,bool _bR){while(from.HasPendingMessage){var m=from.AcceptMessage();if(!(m.Data is MyTuple<MatrixD,string>))continue;var d=
(MyTuple<MatrixD,string>)m.Data;if(string.IsNullOrEmpty(d.Item2))continue;var f=d.Item2.Split('|');if(f.Length<11)continue;bool _bS=f[0]=="W2S";if(_bR?f[0]!="W1"
||f[10]!=_z.ToString():_bS?f.Length!=13||(f[11]!="0"&&f[11]!="1"):f[0]!="W2"||f.Length!=11)continue;if(!_bR){if(f[9]==Me.EntityId.ToString()&&f[10]!=_eF.ToString())
continue;if(_bp!=0&&m.Source!=_bp)continue;_dt _f3=null;int _bI=0;if(_bS&&!_hH(f[12],out _f3,out _bI))continue;if(_bp
!=0&&_bS!=_bP){if(!CanRebind){_bQ=true;continue;}_fS();}if(_bQ&&!CanRebind)continue;_bp=m.Source;_bQ=false;
_bP=_bS;_W=_f3;_cs=_bI;_dD=_bS&&f[11]!="0";}j.Grid=d.Item1;j.F=f;j.T=_a;j.New=true;j.Shift=f.Length>9;j.Mine=!j.Shift||f[9]==Me.EntityId.ToString();
j.Job=f[7].Split(';').Length>6;j.Free=j.Shift&&f[9]=="0"&&j.Job&&(f.Length<12||f[11]=="0"||f[11]==Me.OwnerId.ToString());if(_bR)continue;var b=f[6].Split(',');double
_f4=_bS?0.5:2.5;Vector3D lo=Vector3D.Transform((Vector3D)_ap(b,0)*_f4,j.Grid),hi=Vector3D.Transform((Vector3D)_ap(b,3)*_f4,j.Grid);_bJ=(lo+hi)
/2;_bK=Vector3D.Distance(lo,hi)/2+2.2+_cx+6;_bm=true;}}void _hZ(){if(_c==_b.Build&&(_q!=_f.Go||_ck))return;bool _f5=_a-_aw.T<5;bool _K=EnableRepairs
&&_f5&&_aw.Job&&(_aw.Mine||_aw.Free&&(_c!=_b.Build||_l&&!_C));if(_n!=0&&_n!=_z){if(_h3)_cD("moja baza wzywa");else if(_h.From
==_n&&_a-_h.T<5&&!_h0(_h.Hull,_h.R))_cD("za blisko mojej bazy");}bool _dI=_n!=0&&_n!=_z&&_h.From==_n,_ao=_dI&&_a-_h.T
<5&&_h.Job;if(_dI?_ao:_K)_eu=_a;bool _cE=EnableRepairs&&_v&&_dI&&(_ao||_C&&_a-_eu<10);bool _cF=_cE||EnableRepairs&&_v&&!_dI&&(_K||_l
&&!_C&&_a-_eu<10&&(!_f5||_aw.Mine||_aw.Free));if(_cF==_l&&_cE==_C)return;_l=_cF;_C=_cE;_ch|=_cE;Save();_N(_cE?"NAPRAWA innego statku"
:_cF?"NAPRAWA statku":"koniec naprawy");_s=_aQ=_I=-1;_J.Clear();_cA.Clear();_aV=_dj=_a;var j=Job();_an=j.F!=null;_P=j.T;if(_an)_fZ(j);
if(!_cF){_aD=_bJ;_aP=_bK;}if(!_cF&&_c==_b.Build&&_k.Length==0&&_a-_aG.T>5)_k="naprawione";}void _fZ(_bo j){var f=j.F;j.New=false;_ax=j.Grid;
_P=j.T;_an=true;_fU=j.Shift;_bC=j.Mine;_dB=int.Parse(f[1]);_bO=int.Parse(f[2]);_a0=f[3]=="1";_aH=f[4];var b=f[5].Split(',');_fQ=_ap(b,0);
_fR=_ap(b,3);if(!_l){_aD=_bJ;_aP=_bK;}b=f[7].Split(';');int _dw=_I;_J.Clear();if(b.Length<7)_I=-1;else{_I=int.Parse(b[0]);_cy=_ap(b[1].Split(','),
0);_bN=_ap(b[2].Split(','),0);_cz=int.Parse(b[3]);_dC=int.Parse(b[4]);_dA=b[5];_dG(b[6],_J);_fT=b.Length>7?int.Parse(b[7])/10.0:0;_dF=b.Length
>8?_ap(b[8].Split(','),0):Vector3I.Zero;}if(_I!=_dw)_aQ=-1;_cA.Clear();b=f[8].Split(';');for(int i=0;i<b.Length;i++)_dG(b[i],_cA);}static Vector3I
_ap(string[]f,int i){return new Vector3I(int.Parse(f[i]),int.Parse(f[i+1]),int.Parse(f[i+2]));}static void _dG(string s,List<_av>to){var f=s.Split(',');for(int
i=0;i<f.Length;i++){int k=f[i].IndexOf('*');if(k>0)to.Add(new _av{Part=f[i].Substring(0,k),Count=int.Parse(f[i].Substring(k+1))});}}Vector3D At(Vector3I c){return
Vector3D.Transform((Vector3D)c*BuildCellSize,_ax);}bool _dp(){for(int i=0;i<_H.Count;i++)if(_g(_H[i]))return true;return false;}const string _eG
="buduje inny dron, czekam na kolej",_eH="czekam na kolej do naprawy";void _hh(){_f6=EnableRepairs&&HelpOthers;if(_dJ==null)_dJ=_f2;_h4(_T);
string no=_cn();bool _cG=no==null&&_c!=_b.Home&&_c!=_b.Dock&&(_c!=_b.Docked||_U>=WorkCharge);if(_cG)_fW=_a;bool _a2=_v&&_z!=0&&_c!=_b.Idle
&&_c!=_b.Dead&&_dp()&&(no==null||no==_d9||_n!=0&&_c!=_b.Docked);if(_n==0&&_a2&&_a<15&&_a-_aw.T<2&&_aw.Mine){_n=_z;_cC=_F;
}if(_a-_fW>60)_cD("laduje baterie");_f7=_c==_b.Build?1000:0;_h5(EnableRepairs&&_a2,EnableRepairs&&_cG,_z,_i,_x);if(!_fU||!_v||_a0
||_l||!_cG||_a-_fV<5)return;_fV=_a;_cm(false,-1,10);}string _fF(){if(_l)return!_an||_a-_P>10?"nie slysze statku do naprawy":_aH.Length
>0?"naprawa czeka: "+_aH:!_bC?_eH:!HasJob?"statek nie daje bloku":null;bool _a2=EnableRepairs&&_a-_aw.T<30;string _f8=_F-_f9<25?"statek wzywa, ale stoi "
+_ga:"nie ma nic do naprawy";if(_a2&&!_bm)return"dyzur, "+_f8;if(!_an||_a-_P>(SmallBuild?3:10))return"nie slysze stacji budowy";if(_dD)
return"projektor SMALL musi stac";if(_a0&&_a2)return"dyzur: BUDOWA GOTOWA, "+_f8;if(_a0){_v=false;Save();return"BUDOWA GOTOWA";}if(!_bC)return _eG;
if(!HasJob)return"stacja nie daje bloku"+(_aH.Length>0?": "+_aH:"");double d=Vector3D.Distance(_aD,_x),_cp=MinStationBaseDistance;if(d<_cp)return"stacja za blisko bazy: "
+d.ToString("0")+" m, trzeba "+_cp.ToString("0")+" m";return null;}void _ag(_f p){_q=p;_bD=_a;if(p!=_f.Work)_bT(false);Save();}void _bT(bool on){for(int i=
0;i<_H.Count;i++)if(_g(_H[i])&&_H[i].Enabled!=on)_H[i].Enabled=on;}void _cH(int _cI,int _a3,bool _gb=false){if(_gb&&_a-_fX<1)
return;if(!_gb)_bc++;_fX=_a;_cm(_l,_cI,_a3);}void _cm(bool _bR,int _cI,int _a3){if(_bR&&_C)_bU(_h.From,"SPAW","blok="+_cI+";co="+
_a3+";nr="+_bc);else if(_bR)IGC.SendBroadcastMessage(DockChannel+".fixed",new MyTuple<long,int,int,int>(_z,_cI,_a3,_bc));else IGC.SendBroadcastMessage(Channel
+".weld",new MyTuple<long,long,int,int,int,MyTuple<Vector3I,Vector3I>>(_bp,_eF,_bc,_cI,_a3,new MyTuple<Vector3I,Vector3I>(_aJ,_ab)));
}Vector3D _h6(Vector3D t,Vector3D f,Vector3D up){Vector3D c=Vector3D.Zero;for(int i=0;i<_H.Count;i++)if(_g(_H[i])){c=_H[i].GetPosition()+_H[i].WorldMatrix.Forward
*(_hT-_dy)-_i;break;}return t-f*Vector3D.Dot(c,_p)-up*Vector3D.Dot(c,_X)-f.Cross(up)*Vector3D.Dot(c,_p.Cross(_X));}void Build(){if(!_l&&(_bQ
||SmallBuild&&(_dD||_a-_P>3))){_w=true;_d=_bQ?"ZMIANA PROJEKTORA / STOP":"PROJEKTOR: RUCH LUB BRAK SYGNALU";_bT(false);_Q(_p,Vector3D.Zero);
_E(-_o);return;}Vector3D sv=_l?_f0(_i):Vector3D.Zero;if(_ck){if(_di==0){_ac=_p;_di=1;_gc=_i;}_Q(_ac,Vector3D.Zero);_bG=_cZ;Vector3D _eI=_i
-_gc,_h7=_eI-_ac*Vector3D.Dot(_eI,_ac);_E(_ac*Math.Min(2,0.3+0.2*(_a-_bD))-_h7*0.8+sv-_o);if(_eI.Length()>60||_an&&Vector3D.Distance(_i,_aD)>
_aP){_ck=false;_di=0;if(!_v&&_k.Length==0)_k="po rekompilacji";_ag(_f.Go);}return;}if(!_an){_w=true;_Q(_p,Vector3D.Zero);_E(sv-_o);
if(_k.Length>0){_d=_k;_j(_b.Home);}return;}if(_M.Count==0||_a-_bd>20){_bd=_a;_bE();}if(_k.Length==0&&!_bC&&!(_l&&Job().Free)&&_a-
_P<5)_k=_l?_eH:_eG;if(_l){bool _dK=Vector3D.Distance(_i,_aD)<_aP;bool ok=_dK?ShipFresh&&ShipHeld&&ShipTurn<0.02:ShipSteady;if(ok)
_dj=_a;if(_k.Length==0){if(_I<0&&_aH.Length>0)_k="naprawa czeka: "+_aH;else if(!ShipFresh||_a-_P>5){if(_dK||_a-_P>20)_k="nie slysze statku do naprawy";
}else if(_a-_dj>(_dK?3:90))_k="statek nie stoi dla drona";}if(_q==_f.Go&&!ok&&!_dK&&_k.Length==0){_w=true;_Q(_p,Vector3D.Zero);_E(sv-_o);return;
}}if(_q==_f.Go){if(_k.Length==0&&_a0)_k="BUDOWA GOTOWA";if(_k.Length==0&&!_v)_k="po rekompilacji";if(HasJob||!_l&&_a-_P<5)_aV=_a;else if
(_k.Length==0&&_a-_aV>20)_k=(_l?"naprawione":"stacja nie daje bloku")+(_aH.Length>0?": "+_aH:"");if(_k.Length==0&&HasJob&&!_h8())_k
="po komponenty";if(_k.Length>0){_d=_k;_k="";_j(_b.Home);return;}if(!HasJob){_w=true;_Q(_p,Vector3D.Zero);_E(sv-_o);return;}if(_I!=_s||
_cy!=_aJ||_bN!=_ab||_dF!=_cB||_bj!=_cs){_bj=_cs;_s=_I;_a1=_fT;_aJ=_cy;_ab=_bN;_cB=_dF;_bD=_a;
Vector3D f0=Vector3D.TransformNormal((Vector3D)_ab,_ax),_ai=Vector3D.Zero;double _gd=-9;for(int k=0;k<6;k++){Vector3D a=k<2?_ax.Right:k<4?_ax.Up:_ax.Forward;
if(k%2==1)a=-a;if(Math.Abs(Vector3D.Dot(a,f0))>0.5)continue;double z=Vector3D.Dot(a,_X);if(z>_gd){_gd=z;_ai=a;}}_ac=_ai;}}Vector3D f=Vector3D.TransformNormal((Vector3D)_ab,
_ax);Vector3D _bk=At(_aJ)+f*(BuildCellSize/2)+Vector3D.TransformNormal((Vector3D)_cB,_ax)*_hY;bool _bV=SmallBuild&&_bj>0;double _du=_bV
?(_bj==1? .68:1.06):WeldGap;Vector3D _aE=_h6(_bk+f*(_du+_dy-_A),f,_ac);Vector3D _az=(Vector3D)_ab;Vector3I _h9=_az.X+_az.Y+_az.Z>0?_fR:_fQ;
double _bW=Vector3D.Dot((Vector3D)(_h9-_aJ),_az)*BuildCellSize;Vector3D x=_i-_aE;double d=Vector3D.Dot(x,f);Vector3D _bH=x-f*d,_R=_bH*-0.8;double _aF=_bH.Length(),
l=_R.Length();if(l>1.5)_R*=1.5/l;double _ge=SmallBuild?0.99995:0.998;bool _cJ=Vector3D.Dot(_p,f)>_ge&&Vector3D.Dot(_X,_ac)>_ge;double _eJ=SmallBuild
?_hS-_dy-_du-.04: .12;_dL=Vector3D.TransformNormal(x,MatrixD.Transpose(_ax));_cK=d;_eK=_aF;_gf=f;bool _gg=_bW<=0&&_a1==0&&!_bV;if(SmallBuild
&&(_q==_f.In||_q==_f.Work)&&(!HasJob||_bj!=_cs||_I!=_s||_ab!=_bN||_aJ!=_cy)){_ag(_f.Out);_E(sv-_o);return;}if(_q!=_f.Go)_bG=_cZ;
switch(_q){case _f.Go:_A=0;if(_W==null&&Vector3D.Dot(_p,f)>0.99&&d>_bW+1.5&&Vector3D.Distance(_i,_aD)<_aP+6){_bG=_cZ;_Q(f,_ac);double h=_bW+
_cx-d;double v0=Math.Min(6,Math.Sqrt(2*0.35*_aA*_aF));if(_aF>1)_R=_bH*(-v0/_aF);_E(_R+f*MathHelper.Clamp(h*0.4,-3,1.5)+sv-_o);if(_aF<0.3&&_cJ&&d<_bW
+_cx+40)_ag(_f.In);break;}Vector3D o=_aE-_aD;double b=Vector3D.Dot(o,f),R=_aP+4,q=b*b-o.LengthSquared()+R*R;Vector3D _cu=_aE+f*Math.Max(_bW+_cx,q>0?
-b+Math.Sqrt(q):0);Vector3D _gh=_fK(_cu);_cq(_gh,sv);_Q(f,_ac);if(Vector3D.Distance(_i,_gh)<1.5&&(_o-sv).Length()<0.5&&_cJ)_ag(_f.In);
break;case _f.In:if(_k.Length>0||HasJob&&(_I!=_s||_bN!=_ab||_cy!=_aJ||_dF!=_cB)){_ag(_f.Out);break;}if(_a-_bD>150){_d="nie moge podejsc do bloku";
_br(3);break;}_Q(f,_ac);bool _ia=_cJ&&_aF<(SmallBuild&&_W!=null? .05:_gg?0.3:0.05+0.05*Math.Max(0,d-2));double _K=_ia?-Math.Min(CorridorSpeed,
Math.Sqrt(2*Math.Min(0.8,0.3*_aA)*Math.Max(0,d-0.5))+Math.Max(0,Math.Min(0.25,d*0.8))):0;if(d<0)_K=-d*0.5;_E(f*_K+_R+sv-_o);if(d>(_bV?-.022:-.08)&&d
<_eJ&&_aF<(!SmallBuild&&_gg?0.1:0.05)&&_cJ&&(_o-sv).Length()<(_bV? .055: .15)){_ag(_f.Work);_eA=_aR=_a;_eB=-1;_aI=0;_eC=_gi();_eD
=_dC;_eE=_gj(_J);_cH(_s,1);_bT(true);}break;case _f.Work:if(SmallBuild&&(!_cJ||_aF>0.10||_bV&&(d<-.035||d>_eJ+.008)||!_bV&&d-_A>_eJ+.008))
{_bT(false);_ag(_f.In);break;}_Q(f,_ac);_E(f*(_a1>0||_A>WeldGap||_aI>0?MathHelper.Clamp(-d,-0.4,0.4):MathHelper.Clamp(-d*0.6,-0.15,0.15))+_R+
sv-_o);_bT(true);_cH(_s,1,true);if(_k.Length>0){_ag(_f.Out);break;}Work();break;case _f.Out:_Q(f,_ac);if(d-_A>_bW+_cx-0.5&&(!SmallBuild||_W==null
||Vector3D.Distance(_i,_aD)>=_aP+2)){if(SmallBuild&&_W!=null){Vector3D _gk=_fK(_i)-_i;if(_gk.LengthSquared()>.01){_E(Vector3D.Normalize(_gk)*1.5-_o);
break;}_E(-_o);_A=0;_s=-1;_aV=_a;_ag(_f.Go);break;}_A=0;_s=-1;_aV=_a;_ag(_f.Go);}_E(f*Math.Min(d<4?1.5:CorridorSpeed,0.3+0.7*(_a-_bD))
+_R+sv-_o);break;}}Vector3D _gc;void Work(){int _gl=_gi(),_bM=_gj(_J);bool _eL=HasJob&&_I==_s;if(_gl!=_eC||_eL&&(_dC!=_eD||_bM!=
_eE)){_eC=_gl;if(_eL){_eD=_dC;_eE=_bM;}_aR=_a;}if(_aI==2&&_aR>=_a)_A-=_cK;if(!_eL){if(_I>=0&&_a-_eA>5)_ag(_f.Out);
return;}if(_cz==3){if(!SmallBuild||_a-_aR>=WeldSettle)_br(2);return;}if(_cz==0){if(_a-_eA>12)_br(3);return;}if(_eB<0){_eB=_a;if(_aR<_a)
_aR=_a;}if(_cz==2&&_aI==0&&_A<_a1){_A=Math.Min(_a1,_A+0.4*_T);_aR=_a;}double _cL=_a-_aR;if(_cz==1){if(_cL<WeldSettle+PlateTime
*_bM)return;for(int i=0;i<_J.Count;i++)if(_a4(_J[i].Part)==0){_k="po komponenty";return;}_br(2);return;}if(_cL<5)return;bool _eM=_J.Count==0;for
(int i=0;i<_J.Count&&!_eM;i++)_eM=_a4(_J[i].Part)>0;if(!_eM){_k="po komponenty";return;}if(SmallBuild&&_bj>0){if(_cL>8)_br(3);return;}if(_aI
>0){_eN();return;}double _gm=Deepest;if(_a1==0&&_A<_gm){if(_A>WeldGap-0.1&&_eK>0.05&&_cL<40)return;_ew=_a;if(_cK<0.35){_A=Math.Min(_gm,
_A+0.2*_T);_ex=_a;}else if(_a-_ex>2)_eN();return;}if(_cL>12&&_a-_ew>4)_eN();}double Deepest{get{return _cB==Vector3I.Zero?FlatDeep:WeldGap
-0.1;}}void _eN(){if(_aI==0){_aI=1;_ey=_a;_A=Math.Min(_A,_a1>0?_a1:Deepest)+_hU;return;}if(_aI==1){if(_a-_ey<_hV)return;
_aI=2;_A-=_cK;}_A-=_hX*_T;if(_A>WeldGap-_hW)return;if(_aR>_ey){_aI=0;_A=0;_ew=_ex=_a;}else _br(3);}void _hg()
{if(_aQ<0||!Left||_a-_P>3){_eO=0;return;}_cH(_aQ,_dE,true);_eO+=_T;if(_eO>15&&_dE!=3)_aQ=-1;}double _eO;void _br(int
_a3){_cH(_s,_a3);_aQ=_s;_ez=_ab;_dE=_a3;_ag(_f.Out);}List<IMyInventory>_M=new List<IMyInventory>(),_aj=new List<IMyInventory>();
List<IMyTerminalBlock>_eP=new List<IMyTerminalBlock>();List<MyInventoryItem>_r=new List<MyInventoryItem>();Dictionary<string,int>_a5=new Dictionary<string,
int>();IMyInventory _bX;List<IMyInventory>_ah=new List<IMyInventory>();double _gn=1;double _bd=-99,_dk,_go=-99,_gp;string _cM="";static MyItemType
_dM(string _aK){return MyItemType.MakeComponent(_aK);}int _a4(string _aK){int n=0;for(int i=0;i<_M.Count;i++)n+=(int)_M[i].GetItemAmount(_dM(_aK));return
n;}int _gi(){int n=0;for(int i=0;i<_M.Count;i++){_r.Clear();_M[i].GetItems(_r);for(int j=0;j<_r.Count;j++)if(_r[j].Type.TypeId.EndsWith("_Component"))
n+=(int)_r[j].Amount;}return n;}static int _gj(List<_av>a){int n=0;for(int i=0;i<a.Count;i++)n+=a[i].Count;return n;}bool _h8(){if(_J.Count==0)return true;
if(_a4(_J[0].Part)==0)return false;double kg=0,m3=0;bool _cN=true;_a5.Clear();for(int i=0;i<_J.Count;i++){Add(_J[i],_J[i].Count,ref kg,ref m3);if(_a4(_J[i].Part)
<_a5[_J[i].Part])_cN=false;}return _cN||_gq()>0.85&&(kg>MaxKg||m3>Room);}void Add(_av n,int _aS,ref double kg,ref double m3){int w;_a5.TryGetValue(n.Part,
out w);_a5[n.Part]=w+_aS;var f=_dM(n.Part).GetItemInfo();kg+=_aS*f.Mass;m3+=_aS*f.Volume;}double Room{get{double m=0;for(int i=0;i<_ah.Count;i++)m+=(double)_ah[i].MaxVolume;
return m;}}double MaxKg{get{return MaxCargoKg>0?MaxCargoKg*_gn:double.MaxValue;}}double _gq(){double kg=0,m3=0,_bF=Room;for(int i=0;i<_M.Count;i++)kg+=(double)_M[i].CurrentMass;
for(int i=0;i<_ah.Count;i++)m3+=(double)_ah[i].CurrentVolume;return Math.Max(kg/MaxKg,_bF>0?m3/_bF:1);}void _fz(){if(!_g(_m))return;var m=_m.CalculateShipMass();
double _gr=m.PhysicalMass-m.BaseMass,_cN=m.TotalMass-m.BaseMass;if(_gr>50&&_cN>50)_gn=MathHelper.Clamp(_cN/_gr,0.1,100);}long _gs;List<KeyValuePair<IMyTerminalBlock,
bool>>_cO=new List<KeyValuePair<IMyTerminalBlock,bool>>();void _de(){var _D=Attached?_e.OtherConnector:null;long _cP=_D!=null&&!_D.Closed
?_D.EntityId:0;if(_cP!=_gs){_bE();return;}for(int i=0;i<_cO.Count;i++){var p=_cO[i];var b=p.Key;if(b.Closed||b.CubeGrid
!=(p.Value?Me.CubeGrid:_D==null?null:_D.CubeGrid)){_bE();return;}}}void _bE(){_M.Clear();_aj.Clear();_bY.Clear();_cQ.Clear();_ah.Clear();
_bX=null;_fz();var _D=Attached?_e.OtherConnector:null;_cO.Clear();_gs=_D!=null&&!_D.Closed?_D.EntityId:0;GridTerminalSystem.GetBlocks(_eP);
for(int i=0;i<_eP.Count;i++){var b=_eP[i];if(b==null||b.Closed||!b.IsFunctional||b.InventoryCount==0)continue;if(_am(b)){if(b is IMyAssembler)_cQ.Add((IMyAssembler)b);
if(!(b is IMyCargoContainer||b is IMyShipWelder||b is IMyShipConnector))continue;var v=b.GetInventory(0);_cO.Add(new KeyValuePair<IMyTerminalBlock,bool>(b,
true));_M.Add(v);if(b is IMyCargoContainer&&(_bX==null||v.MaxVolume>_bX.MaxVolume))_bX=v;if(b is IMyCargoContainer)_ah.Insert(0,v);else if(b is IMyShipConnector)
_ah.Add(v);}else if(_D!=null&&!_D.Closed&&b.CubeGrid==_D.CubeGrid){_cO.Add(new KeyValuePair<IMyTerminalBlock,bool>(b,false));if(b is IMyCargoContainer)
_bY.Add(b.GetInventory(0));if(b is IMyCargoContainer)_aj.Insert(0,b.GetInventory(0));else if(b is IMyShipConnector)_aj.Add(b.GetInventory(0));else if(b is
IMyAssembler){_aj.Add(((IMyAssembler)b).OutputInventory);_cQ.Add((IMyAssembler)b);}}}}bool _aY,_dl,_gt;double _dq;List<IMyInventory>_bY=new
List<IMyInventory>();static bool _dN(MyInventoryItem it){return it.Type.SubtypeId=="Scrap";}bool _hB(){_de();if(_a-_bd>20){_bd=_a;_bE();
}_aY=false;for(int i=0;i<_M.Count;i++){_r.Clear();_M[i].GetItems(_r);for(int k=0;k<_r.Count;k++){if(!_dN(_r[k]))continue;for(int j=0;j<_bY.Count
&&ScrapToBase;j++)if(_bY[j].CanItemsBeAdded(_r[k].Amount,_r[k].Type)&&_M[i].CanTransferItemTo(_bY[j],_r[k].Type)&&_M[i].TransferItemTo(_bY[j],
_r[k]))return true;_aY=true;}}if(_aY)_N(ScrapToBase?"ZLOM: baza nie ma miejsca, wyrzuce w locie":"ZLOM: wyrzuce w locie");return false;}bool _hD(){_de();
if(_gt||!_g(_e)||_bX==null){_aY=false;return false;}if(_a-_aM>120){_gt=true;_aY=false;_e.ThrowOut=false;_aM=_a;_N("ZLOM: nie moge wyrzucic, oproznij spawarke recznie");
return false;}_w=true;_d="wyrzuca zlom";if(!Fresh){if(_e.ThrowOut)_e.ThrowOut=false;_ed();return true;}double _az=_aB+55;Vector3D u=Vector3D.Normalize(_cc),
s=_bJ-_x;if(_bm&&s.Length()>1){double d=s.Length();s/=d;u=Math.Sqrt(d*d+_az*_az)-_bK>55?_aX(u,s):-s;}else if(Near)u=_aX(u,Vector3D.Normalize(_h.Hull
-_x));Vector3D q=_x+u*_az,qv=_be(_x);_cq(q,qv);_Q(u,Vector3D.Zero);bool _dO=Vector3D.Distance(_i,q)<3&&Vector3D.Dot(_p,u)>0.99&&(_o-qv).Length()<
0.5;if(!_dO){if(_e.ThrowOut)_e.ThrowOut=false;return true;}if(_a<_dq)return true;_dq=_a+0.5;var c=_e.GetInventory(0);bool _cR=false,_eQ=true;_r.Clear();
c.GetItems(_r);for(int i=0;i<_r.Count;i++)if(_dN(_r[i]))_cR=true;else if(!c.TransferItemTo(_bX,_r[i]))_eQ=false;for(int i=0;i<_M.Count;i++)
{if(_M[i]==c)continue;_r.Clear();_M[i].GetItems(_r);for(int k=0;k<_r.Count;k++)if(_dN(_r[k])){_cR=true;_M[i].TransferItemTo(c,_r[k]);}
}if(_e.ThrowOut!=(_cR&&_eQ))_e.ThrowOut=_cR&&_eQ;if(_cR)return true;_aY=false;_d="";_aM=_a;_N("ZLOM wyrzucony");return false;}bool _dr;double _d8;
void _hC(){_de();if(_a-_bd>20||_ah.Count==0){_bd=_a;_bE();}if(_k.Length>0)_k="";string no=_fF();if(no!=null){_d=no;_dk=
_a;return;}if(_ah.Count==0){_d="brak kontenera i konektora";return;}if(!_dp()){_d="uszkodzona spawarka";return;}double kg=0,m3=0;_a5.Clear();_dz=false;
_gu(_J,ref kg,ref m3);var _aL=new List<_av>();foreach(var w in _a5)_aL.Add(new _av{Part=w.Key,Count=w.Value});if(!_dz)_gu(_cA,ref kg,ref m3);foreach
(var h in _ah){_r.Clear();h.GetItems(_r);for(int i=0;i<_r.Count;i++){var it=_r[i];int w=0;if(_dN(it))continue;bool _aK=it.Type.TypeId.EndsWith("_Component");
if(_aK)_a5.TryGetValue(it.Type.SubtypeId,out w);int _eR=_aK?Math.Min((int)it.Amount,_a4(it.Type.SubtypeId)-w):(int)Math.Ceiling((double)it.Amount);if(_eR<=
0)continue;for(int j=0;j<_aj.Count;j++)if(_aj[j].CanItemsBeAdded(_eR,it.Type)&&h.CanTransferItemTo(_aj[j],it.Type)&&h.TransferItemTo(_aj[j],it,_eR)){_dr
=true;return;}}}bool ok=true;for(int i=0;i<_aL.Count;i++)if(_a4(_aL[i].Part)<_aL[i].Count)ok=false;if(_a-_go>2)_gp=_a;_go=_a;bool _eS=true,_gv=ok&&
_a-_gp>12,_eT=OrderParts&&_a-_gw>3;if(_eT)_bZ="";_cM="";foreach(var w in _a5){int _a6=w.Value-_a4(w.Key);if(_gv||_a6<=0)continue;var _dP=_dM(w.Key);
int _eU=0;for(int j=0;j<_aj.Count;j++){int _dO=(int)_aj[j].GetItemAmount(_dP);if(_dO<=0)continue;_eU+=_dO;var _eV=_aj[j].FindItem(_dP);bool _at
=false;foreach(var h in _ah){if(!_aj[j].CanTransferItemTo(h,_dP))continue;_at=true;int _b0=(int)(((double)h.MaxVolume-(double)h.CurrentVolume)/_dP.GetItemInfo().Volume
+0.001);if(_b0>0&&_eV.HasValue&&_aj[j].TransferItemTo(h,_eV.Value,Math.Min(_b0,Math.Min(_a6,(int)_eV.Value.Amount)))){_dr=true;_dk=_a;_d="laduje komponenty";
return;}}if(!_at)_eS=false;}if(_eT&&_a6>_eU)_ib(w.Key,_a6-_eU);}if(_eT)_gw=_a;for(int i=0;i<_aL.Count;i++){int _a6=_aL[i].Count-_a4(_aL[i].Part);
if(_a6>0){_cM+=(_cM.Length>0?", ":"")+_aL[i].Part+" "+_a6+(_a6<_aL[i].Count?" z "+_aL[i].Count:"");}}if(ok||!_l||_I!=_fP){_fP=_I;_et
=_a;}else if(_a-_et>(_bZ.Length>0?300:60)){_et=_a;_bc++;_cm(true,_I,4);_N("NAPRAWA odlozona, brakuje: "+_cM);}if(!ok){_gx=_a;_d=(_eS?"baza nie ma: "
:"przenosnik nie przepuszcza: ")+_cM+(_eS?_bZ:"");return;}if(!_gv&&_a-_dk<2){_d="laduje komponenty";return;}string _bg=_cn();if(_bg==null&&_U
<WorkCharge)_bg="bateria sie laduje";if(_bg!=null){_d=_bg;return;}_d="";_S=true;}List<IMyAssembler>_cQ=new List<IMyAssembler>();List<MyProductionItem>
_b1=new List<MyProductionItem>();double _gw=-99;string _bZ="";bool _gy(IMyAssembler a){if(_g(a))return true;var _D=Attached?_e.OtherConnector:
null;return a!=null&&!a.Closed&&a.IsFunctional&&_D!=null&&!_D.Closed&&a.CubeGrid==_D.CubeGrid;}void _ib(string _aK,int _aS){IMyAssembler _ai=null;
MyDefinitionId id=new MyDefinitionId();int _gz=0;bool _eW=false;for(int k=0;k<2&&_ai==null;k++){if(!MyDefinitionId.TryParse("MyObjectBuilder_BlueprintDefinition/"
+_aK+(k==1?"Component":""),out id))continue;for(int i=0;i<_cQ.Count;i++){var a=_cQ[i];if(!_gy(a)||a.Mode!=MyAssemblerMode.Assembly||!a.CanUseBlueprint(id))
continue;a.GetQueue(_b1);for(int j=0;j<_b1.Count;j++)if(_b1[j].BlueprintId==id){_aS-=(int)Math.Ceiling((double)_b1[j].Amount);_eW|=a.IsProducing;}
if(!a.IsWorking||a.Repeating||a.CooperativeMode||a.CustomName.Contains("Ignore")||a.BlockDefinition.TypeIdString.Contains("SurvivalKit"))continue;if(_ai==null||
_b1.Count<_gz){_ai=a;_gz=_b1.Count;}}}if(_aS>0&&_gy(_ai)){_ai.AddQueueItem(id,(MyFixedPoint)_aS);_N("ZLECAM "+_aK+" "+_aS+" w "+_ai.CustomName);
_eW=true;}string s=_aS>0&&_ai==null?", nie ma wolnej montowni do "+_aK:_eW?", zlecone montowni":", montownia stoi (brak sztabek albo pradu?)";if(_bZ.Length
==0||_bZ==", zlecone montowni")_bZ=s;}void _gu(List<_av>_dQ,ref double kg,ref double m3){for(int i=0;i<_dQ.Count&&!_dz;i++){var f=_dM(_dQ[i].Part).GetItemInfo();
int n=_dQ[i].Count;int _b0=(int)Math.Min(n,Math.Min((MaxKg-kg)/f.Mass,(Room-m3)/f.Volume));if(_b0<n)_dz=true;if(_b0>0)Add(_dQ[i],_b0,ref kg,ref m3);}}void _hz()
{int _cS=-1;for(int i=0;i<_t.Count;i++)if(_g(_t[i])&&_t[i].Enabled&&(_cS<0||_eX(_t[i])>_eX(_t[_cS])+(_t[_cS].ChargeMode==ChargeMode.Auto
?0.1:0)))_cS=i;for(int i=0;i<_t.Count;i++){if(!_g(_t[i]))continue;var m=i!=_cS&&!_S&&_eX(_t[i])<0.99?ChargeMode.Recharge:ChargeMode.Auto;if(_t[i].ChargeMode
!=m)_t[i].ChargeMode=m;}}static double _eX(IMyBatteryBlock b){return b.MaxStoredPower>0?b.CurrentStoredPower/b.MaxStoredPower:0;}const string _eY="=== DZIENNIK DRONA ===";
const int _gA=80;List<string>_b2=new List<string>();string _eZ="",_dR="";bool _e0;double _gB=-99,_cT=-1,_e1;Vector3D _dL,_gf,_bL;
double _cK,_eK,_dv,_eq,_bG=_fe;void _ha(){string t=Me.CustomData??"";int i=t.IndexOf(_eY);_eZ=(i<0?t:t.Substring(0,i)).TrimEnd();if(i<0)
return;var f=t.Substring(i+_eY.Length).Split('\n');for(int k=0;k<f.Length;k++)if(f[k].Trim().Length>0)_b2.Add(f[k].TrimEnd());}void _N(string s){_b2.Add(DateTime.Now.ToString("HH:mm:ss ")
+s);if(_b2.Count>_gA)_b2.RemoveRange(0,_b2.Count-_gA);_e0=true;}void _fp(){_gB=_a;_e0=false;Me.CustomData=(_eZ.Length>0?_eZ+"\n\n"
:"")+_eY+"\n"+string.Join("\n",_b2);}void _hp(string _aO){if(!string.IsNullOrWhiteSpace(_aO))_N("KOMENDA "+_aO.Trim());string _ad=_c+(_c==
_b.Build?" "+_q+_s:"")+" ";for(int i=0;i<_d.Length;i++)if(!char.IsDigit(_d[i]))_ad+=_d[i];if(_c==_b.Docked&&_d=="laduje komponenty"&&_dR.StartsWith("Docked"))
_ad=_dR;if(_ad!=_dR){_dR=_ad;_N(_gC());_cT=-1;}bool _ic=Flying&&_c!=_b.Wait&&!(_c==_b.Build&&_q==_f.Work)&&_o.Length()<0.15;if(!_ic)_cT
=-1;else if(_cT<0){_cT=_a;_e1=_a+10;}else if(_a>_e1){_e1=_a+30;_N("STOI od "+(_a-_cT).ToString("0")+" s: "+_gC());}if(_e0
&&_a-_gB>5)_fp();}string _gC(){string s=_c+(_d.Length>0?" ("+_d+")":"")+(_w?" czeka":"");double _bn=0;for(int k=0;k<6;k++)_bn=Math.Max(_bn,_c1[k]);
if(_c==_b.Build){s+=" "+_q+" blok "+_s+" "+(_s==_I?_dA:"")+" komorka "+_aJ.X+","+_aJ.Y+","+_aJ.Z+" strona "+_ab.X+","+_ab.Y+","+
_ab.Z;if(_s>=0)s+=" | do celu "+F(_cK)+" w bok "+F(_eK)+" m (osie stacji "+F(_dL.X)+" "+F(_dL.Y)+" "+F(_dL.Z)+") kat "+_gD(_p,_gf)+" obrot "
+_gD(_X,_ac);s+=" | sygnal stacji "+(_a-_P).ToString("0")+" s temu";}if(Flying)s+=" | v "+F(_o.Length())+" chce "+F(_bL.Length())+" m/s ciag "+(_bn*100).ToString("0")
+"% masa "+(_aN/1000).ToString("0.0")+" t acc "+F(_aA)+" silniki "+_bz+"/"+_bw+" gyro "+_a7;return s;}static string F(double x){return x.ToString("0.00");
}static string _gD(Vector3D a,Vector3D b){return(Math.Acos(MathHelper.Clamp(Vector3D.Dot(a,b),-1,1))*180/Math.PI).ToString("0.0");}void _hs(){string _id=_l&&
_c==_b.Build?"NAPRAWIA":_g2[(int)_c];var sb=new StringBuilder("SPAWARKA 2.2.0 / ");sb.Append(!_bm?"CZEKAM NA PROJEKTOR":_bP?"SMALL 0.5 m":"LARGE 2.5 m").Append('\n');
sb.Append(_id);if(_d.Length>0)sb.Append(" (").Append(_d).Append(')');sb.Append("\nBateria ").Append((_U*100).ToString("0")).Append("%  masa ").Append((_aN
/1000).ToString("0.0")).Append(" t");if(_af)sb.Append("\nDo portu ").Append(Vector3D.Distance(_i,_u.Translation).ToString("0")).Append(" m");_ie(sb);
sb.Append(DockRadioFresh&&!_af?"\nMATKA ODPOWIADA / CZEKAM NA WOLNY PORT":!Fresh?"\nBRAK SYGNALU PORTU: "+(_a-_c6<15?_d0:(_c==_b.Idle&&_z!=0&&!Attached
?"moja baza milczy. Jesli to inna baza niz ostatnio albo ma nowy PB, daj mi dock. ":"")+"Nic nie odbieram na "+DockChannel+". Sprawdz linie Port drona na panelu PB bazy, "
+(Attached?"":"antene bazy, ")+"wlasciciela obu PB"):!Open?"\nPORT ZAJETY ALBO BEZ PRADU":Barred?"\nWYLOT Z PORTU ZASLONIETY":"");if(_c==_b.Build&&_w)sb.Append("\nczeka na blok od stacji");
if(_bv.Length>0)sb.Append("\nBRAKUJE: ").Append(_bv);if(_v||_c==_b.Build){if(_l)sb.Append(_C?"\nNaprawa innego statku, uszkodzone bloki: ":"\nNaprawa bazy, uszkodzone bloki: ").Append(_dB);
else if(_an)sb.Append("\nBudowa: stoi ").Append(_bO-_dB).Append(" z ").Append(_bO);if(_c==_b.Build)sb.Append("\n").Append(_q==_f.Go?"leci do: ":_q
==_f.In?"podchodzi do: ":_q==_f.Work?"spawa: ":"odsuwa sie, ").Append(_dA);sb.Append("\nLadunek ").Append((_gq()*100).ToString("0")).Append("% z ").Append(_ef);
}sb.Append("\n\nKomendy: start kontynuuj wylot dock stop reset\nCzas ").Append(Runtime.LastRunTimeMs.ToString("0.00")).Append(" ms, instr. ").Append(Runtime.CurrentInstructionCount);
_dV=sb.ToString();try{_if();}catch(Exception){_as=null;}_ig();}enum _O{None,Work,Ready,Rest,Wait,Broken}_O _e2;int _gE;double _gx=-99,_gF,
_gG=-99;bool Broken{get{return _bv.Length>0||!_g(_m)||!_g(_e)||_a7==0||_c2||_bz<_bw;}}_O _ht(){if(_c==_b.Dead||Broken||!_dp())
return _O.Broken;bool _e3;if(_c==_b.Docked){bool _ih=_d.Length==0||_d==_eG||_d==_eH||_d.StartsWith("dyzur")||_d=="laduje komponenty"
||_d=="bateria sie laduje"&&_bx>0.0005;_e3=_a-_gx<4||(_v||_S)&&!_ih;}else _e3=Flying&&(_c==_b.Wait?_d.Length>0:_w||_al||_U<HomeCharge);
if(_e3)_gG=_a;else _gF=_a;if(_a-_gF>5||_e2==_O.Wait&&_a-_gG<4)return _O.Wait;return Flying?_O.Work:_c==_b.Docked&&_a0?_O.Ready:_O.Rest;
}void _fo(_O m){if(m==_e2&&_bu.Count==_gE)return;_e2=m;_gE=_bu.Count;for(int i=0;i<_bu.Count;i++){var l=_bu[i];if(!_g(l))continue;l.Enabled
=StatusLights;if(!StatusLights)continue;l.Color=m==_O.Broken?_b3:m==_O.Wait?_b4:m==_O.Rest?_gH:_cU;l.BlinkIntervalSeconds=m==_O.Broken?0.5f:m==_O.Wait
?1.5f:m==_O.Ready?3:0;l.BlinkLength=50;}}IMyTextSurface _as;string _gI="";double _gJ=-99;bool _e4;static Color _cU=new Color(50,220,90),_gH=new Color(60,
160,255),_b4=new Color(255,200,30),_b3=new Color(255,50,40),_bs=new Color(130,130,130),_ii=new Color(45,45,45);void _if(){if(_as==null)return;bool _e5=
Broken;bool _gK=_c==_b.Docked&&_bx>0.0005,_cr=_c==_b.Undock||_c==_b.Dock&&_al;int _dS=!Fresh?0:Open&&!Barred?2:1;float _gL=_c==_b.Build&&_bO>0?(_bO
-_dB)/(float)_bO:0;string _e6=(_U*100).ToString("0")+"%",_ao=_c+_e6+_e5+_w+_gK+_cr+_dS+(_c==_b.Build?_gL.ToString("0.00")+(_q==_f.Work):"");
if(_ao==_gI&&_a-_gJ<10)return;_gI=_ao;_gJ=_a;_e4=!_e4;Vector2 _aq=_as.SurfaceSize,o=(_as.TextureSize-_aq)/2;float w=_aq.X,h=_aq.Y;using(var
f=_as.DrawFrame()){if(_e4)f.Add(new MySprite());float cy=o.Y+h*0.33f,u=Math.Min(h*0.5f,w*0.27f);if(_c==_b.Dead)_gM(f,o.X+w*0.38f,cy,h*0.6f,_b3);else{Color c
=_e5?_b3:_c==_b.Docked?_cU:_c==_b.Idle?_bs:_w?_b4:_gH;float x=o.X+w*(_c==_b.Docked?0.13f:0.38f)+u/2,_b5=o.X+w*0.25f;_B(f,"SquareSimple",o.X+w*0.05f,
cy,w*0.07f,h*0.6f,_bs);_B(f,"SquareSimple",o.X+w*0.1f,cy,w*0.04f,h*0.2f,_bs);_B(f,"SquareSimple",x,cy,u,u,c);if(_e5)_gM(f,x,cy,u*0.85f,Color.Black);else
if(_c==_b.Docked){_B(f,"SquareSimple",x-u*0.17f,cy+u*0.1f,u*0.14f,u*0.38f,Color.Black,-Math.PI/4);_B(f,"SquareSimple",x+u*0.1f,cy,u*0.14f,u*0.68f,Color.Black,
Math.PI/4);}if(_c==_b.Docked){}else if(_c==_b.Idle)_B(f,"SquareSimple",_b5,cy,u*0.36f,u*0.36f,c);else if(_w){_B(f,"SquareSimple",_b5-u*0.14f,cy,u*0.15f,u*
0.6f,c);_B(f,"SquareSimple",_b5+u*0.14f,cy,u*0.15f,u*0.6f,c);}else if(_c==_b.Build){float k=u*0.6f,_e7=k*_gL;_B(f,"SquareSimple",_b5,cy,k,k,_bs);if(_e7>1)
_B(f,"SquareSimple",_b5,cy+(k-_e7)/2,k,_e7,_q==_f.Work?_b4:_cU);}else _B(f,"Triangle",_b5,cy,u*0.8f,u*0.55f,c,_cr?Math.PI/2:-Math.PI/2);}float bx=o.X
+w*0.85f,by=o.Y+h*0.6f,b=w*0.065f;for(int i=0;i<3;i++){float bh=h*(0.18f+0.16f*i);_B(f,"SquareSimple",bx+(i-1)*b*1.4f,by-bh/2,b,bh,_dS==0?_bs:_dS==1?_b4:_cU);
}if(_dS==0){_B(f,"SquareSimple",bx,by-h*0.25f,b*0.8f,h*0.5f,_b3,Math.PI/4);_B(f,"SquareSimple",bx,by-h*0.25f,b*0.8f,h*0.5f,_b3,-Math.PI/4);}float ty=o.Y+h*0.83f,
th=h*0.28f,tw=w*0.45f,tx=o.X+w*0.03f,e=h*0.025f;Color q=_U>=ReadyCharge?_cU:_U>=HomeCharge?_b4:_b3;_B(f,"SquareSimple",tx+tw/2,ty,tw,th,_bs);_B(f,
"SquareSimple",tx+tw+w*0.015f,ty,w*0.03f,th*0.45f,_bs);_B(f,"SquareSimple",tx+tw/2,ty,tw-2*e,th-2*e,_ii);float _e8=(tw-4*e)*(float)MathHelper.Clamp(_U,0,
1);if(_e8>1)_B(f,"SquareSimple",tx+2*e+_e8/2,ty,_e8,th-4*e,q);if(_gK)_B(f,"IconEnergy",tx+tw/2,ty,th*0.95f,th*0.95f,Color.White);Vector2 _cV=_as.MeasureStringInPixels(new
StringBuilder(_e6),"White",1f);if(_cV.X>0&&_cV.Y>0){float sc=Math.Min(w*0.42f/_cV.X,h*0.38f/_cV.Y);f.Add(new MySprite(SpriteType.TEXT,_e6,new Vector2(o.X+w*0.98f,
ty-_cV.Y*sc/2),null,q,"White",TextAlignment.RIGHT,sc));}}}void _gM(MySpriteDrawFrame f,float x,float y,float _aq,Color c){Color _gN=c==Color.Black?_b4:Color.Black;
_B(f,"Triangle",x,y,_aq*1.1f,_aq,c);_B(f,"SquareSimple",x,y+_aq*0.05f,_aq*0.12f,_aq*0.32f,_gN);_B(f,"SquareSimple",x,y+_aq*0.37f,_aq*0.12f,_aq*0.12f,_gN);
}void _B(MySpriteDrawFrame f,string _ij,float x,float y,float w,float h,Color c,double _ik=0){f.Add(new MySprite(SpriteType.TEXTURE,_ij,new Vector2(x,y),new
Vector2(w,h),c,null,TextAlignment.CENTER,(float)_ik));}string _il(){if(_c==_b.Dead)return"AWARIA";if(_c==_b.Idle)return"STOP";if(_aY)return"ROZLADUNEK ZLOMU";
if(_c==_b.Docked){if(_d.StartsWith("baza nie ma:"))return"CZEKAM NA KOMPONENTY";if(_d.StartsWith("przenosnik nie przepuszcza:"))return"BLOKADA TRANSPORTU";if
(_d=="laduje komponenty")return"ZALADUNEK";if(_d==_d9&&_bx<=0.0005)return"CZEKAM NA PRAD";if(_bx>0.0005&&_U<0.999)return"LADUJE "+(_U*100).ToString("0")
+"%";if(_w)return _gO();if(_a0)return"BUDOWA GOTOWA";return _v?"CZEKAM NA ZLECENIE":"W DOKU";}if(_w)return _gO();if(_c==_b.Build){if
(_q==_f.Out)return"COFAM";if(_q==_f.Work)return _l?"NAPRAWIAM":"BUDUJE";return _q==_f.In?"PODCHODZE DO BLOKU":"DOLOT DO BUDOWY";}if(_c==_b.Home)return _d
=="po komponenty"?"PO KOMPONENTY":_d=="malo pradu"?"PO PRAD":"WRACAM";if(_c==_b.Dock)return _al?"COFAM Z DOKU":"DOKUJE";if(_c==_b.Undock)return"ODLATUJE";return
"CZEKAM NA ZLECENIE";}string _gO(){if(_d.Contains("sygnal"))return"CZEKAM NA SYGNAL";return _c==_b.Build||_c==_b.Wait?"CZEKAM NA ZLECENIE":"CZEKAM NA PORT";
}void _ig(){string _im=_il();for(int i=0;i<_ak.Count;i++){var a=_ak[i];if(!_g(a))continue;string _dT=HudStatus||_c==_b.Dead?a.CustomName+
" | "+_im:"";if(_dT.Length>0&&_c!=_b.Docked&&_U<0.1)_dT+=" / MALO PRADU";if(a.HudText!=_dT)a.HudText=_dT;}}long _bp;long _eF=DateTime.UtcNow.Ticks;
int _in;double _gP=-99,_cW=-1;Vector3D _gQ;int _ev=-1;_f _gR;void _hm(){if(_a-_gP<0.5)return;_gP=_a;
int _io=!_v?-1:_c==_b.Docked?4:_c==_b.Wait?0:_c==_b.Build?(int)_q:5;IGC.SendBroadcastMessage(Channel+".pose2",new MyTuple<long,long,int,int,Vector3D>(_bp,_eF,++_in,_io,_i));
}void _hl(){bool _gS=_c==_b.Build&&!_l&&!_w&&_s>=0&&(_q==_f.Go||_q==_f.In||_q==_f.Out)&&_bL.Length()>0.35;if(!_gS||_ev!=_s||
_gR!=_q||Vector3D.DistanceSquared(_i,_gQ)>0.25){_gQ=_i;_ev=_s;_gR=_q;_cW=_gS?_a:-1;return;}if(_cW<0)
_cW=_a;if(_a-_cW<NoMotionSeconds)return;_cW=-1;if(_q==_f.Out){_v=false;_d="WYCOFANIE: brak ruchu 10 s / stop / sterowanie reczne";
_j(_b.Idle);_N(_d);return;}_N("ODRZUCAM DOJSCIE: blok "+_s+" strona "+_ab+" / brak ruchu 10 s");if(_q==_f.In)_br(3);else{_cH(_s,3);_aQ=_s;
_ez=_ab;_dE=3;_s=-1;_aV=_a;_E(-_o);_bT(false);}}class _e9{public long From;public bool All;public string Kind;public Dictionary<string,
string>F=new Dictionary<string,string>();public string Get(string _ad){string v;return F.TryGetValue(_ad,out v)?v:"";}public double Num(string _ad,double _D){
double v;return _aZ(Get(_ad),out v)?v:_D;}public long Id(string _ad){long v;return long.TryParse(Get(_ad),out v)?v:0;}}IMyBroadcastListener _dU;Action<_e9>
_d3;double _F;void _h4(double dt){_F+=dt;if(_dU==null)_dU=IGC.RegisterBroadcastListener(NetChannel);for(int i=0;i<20&&_dU.HasPendingMessage;
i++)_fw(_dU.AcceptMessage());}bool _fw(MyIGCMessage m){if(m.Tag!=NetChannel)return false;if(!(m.Data is MyTuple<long,long,string,string>))return true;
var d=(MyTuple<long,long,string,string>)m.Data;if(d.Item1!=m.Source||d.Item1==Me.EntityId||d.Item2!=0&&d.Item2!=Me.EntityId||d.Item3==null||_d3==null)return true;
var _gT=new _e9{From=d.Item1,All=d.Item2==0,Kind=d.Item3};foreach(var f in(d.Item4??"").Split(';')){int k=f.IndexOf('=');if(k>0)_gT.F[f.Substring(0,k)]=f.Substring(k
+1);}_d3(_gT);return true;}bool _bU(long to,string _ip,string _iq=""){var d=new MyTuple<long,long,string,string>(Me.EntityId,to,_ip,_iq);if(to!=0)return
IGC.SendUnicastMessage(to,NetChannel,d);IGC.SendBroadcastMessage(NetChannel,d);return true;}static System.Globalization.CultureInfo _cX=System.Globalization.CultureInfo.InvariantCulture;
static string _dd(string _ad,double v){return _ad+"="+v.ToString("0.##",_cX)+";";}static string _dd(string _ad,Vector3D v){return _ad+"="+v.X.ToString("0.#",
_cX)+","+v.Y.ToString("0.#",_cX)+","+v.Z.ToString("0.#",_cX)+";";}static bool _aZ(string s,out double v){return double.TryParse(s,System.Globalization.NumberStyles.Float,
_cX,out v)&&!double.IsNaN(v)&&!double.IsInfinity(v);}const double _gU=2000;const double _dH=25,_ir=60;class _b6{public Vector3D At;public
double R,T,Heard,Mute;public int Blocks,Tries;}Dictionary<long,_b6>_ay=new Dictionary<long,_b6>();long _n,_bq;bool _gV,_fa;bool _f6
=false;Func<Vector3D,double,string>_dJ;string _ga="";double _f9=-1e9;double _f7;double _cC,_gW;Vector3D _fb,_gX;bool _h3{get{
_b6 c;return _n!=0&&_n!=_bq&&_ay.TryGetValue(_bq,out c)&&_F-c.T<_dH;}}void _h5(bool _a2,bool _cG,long _is,Vector3D at,
Vector3D _bf){_gV=_a2;_fa=_cG;_bq=_is;_fb=at;_gX=_bf;if(_n==0)return;if(!_a2){_cD("koniec dyzuru");return;}if(_F-_cC>_ir)
{_cD("nie slysze statku");return;}if(_F-_gW>=5)_gY();}void _gY(){_gW=_F;_bU(_n,"LECE");}void _cD(string _eh){if(_n==0)return;
_bU(_n,"KONIEC","powod="+_eh);_ay.Remove(_n);_n=0;}double _gZ(long id,_b6 c){return id==_bq?-1:Vector3D.Distance(c.At,_fb);}void
_g7(_e9 m){_b6 c;_ay.TryGetValue(m.From,out c);if(m.Kind=="NAPRAWA"){Vector3D at;if(!_gV||!_f6&&m.From!=_bq||!_f1(m.Get("poz"),
out at))return;double _az=Vector3D.Distance(at,_gX);string no=m.From==_bq?"":_az>_gU?"za daleko od bazy drona, podlec "+Math.Ceiling(_az-_gU)
+" m":_dJ!=null?_dJ(at,m.Num("promien",50)):"";if(no.Length>0){_ga=no;_f9=_F;_bU(m.From,"NIE","powod="+no);return;}if(c==null){if(_ay.Count
>20)_it();if(_ay.Count>20)return;_ay[m.From]=c=new _b6{Mute=-1e9};}long _g0=m.Id("dla");bool _g1=m.Get("ma")=="1"||_g0!=0&&_g0!=Me.OwnerId;
c.At=at;c.Heard=_F;c.T=_g1?-1e9:_F;c.R=m.Num("promien",50);c.Blocks=(int)m.Num("bloki",0);bool _fc=_n==0&&_fa;foreach(var o in _ay)if(o.Value
!=c&&_F-o.Value.T<_dH&&_F>=o.Value.Mute&&_gZ(o.Key,o.Value)<_gZ(m.From,c))_fc=false;if(_fc&&!_g1&&_F>=c.Mute&&++c.Tries>3){c.Tries=0;
c.Mute=_F+60;}_bU(m.From,"MOGE",_dd("daleko",Vector3D.Distance(at,_fb)+_f7)+"wlasciciel="+Me.OwnerId+";gotowy="+(_fc?1:0));}else if(m.All)return;
else if(m.Kind=="BIERZ"){if(m.From==_n){_cC=_F;return;}if(_n!=0||!_fa||c==null){_bU(m.From,"KONIEC","powod=zajety");return;}_n=m.From;
_cC=_F;c.Tries=0;_gY();}else if(m.Kind=="KONIEC"&&m.From==_n){_ay.Remove(_n);_n=0;}}static bool _f1(string s,out Vector3D v){v=Vector3D.Zero;
var p=s.Split(',');return p.Length==3&&_aZ(p[0],out v.X)&&_aZ(p[1],out v.Y)&&_aZ(p[2],out v.Z);}void _it(){var _Z=new List<long>();foreach(var o
in _ay)if(_F-o.Value.T>_dH&&_F>=o.Value.Mute)_Z.Add(o.Key);for(int i=0;i<_Z.Count;i++)_ay.Remove(_Z[i]);}double _ea=-99;bool DockRadioFresh
{get{return _ea>=0&&_a-_ea<10;}}bool DockCorridor{get{return _aC||_c==_b.Dock||_c==_b.Undock;}}long _hq(long _V){if(_V!=0&&(_V
!=_y||!Fresh))return-1;return Lone?0:_z;}int _hr(bool _dh,bool _at,bool _dg,long _V,long _cj){return(_dh?1:0)+(_at?2:0)+(_dg?16:0)+(_V==
0&&_cj!=0&&_Y.ContainsKey(_cj)?4:0)+(Me.CubeGrid.GridSizeEnum==MyCubeSize.Small?64:0);}void _fx(long _cY){if(_z==_cY)return;_z=_cY;_ba=0;_Y.Clear();
_c5=true;}void _hw(long _cY){bool _eb=_z!=_cY||_y!=0;_fx(_cY);_y=0;_af=_cd=_c4=false;_a9=-99;if(_eb){_b8=-99;
Save();_N("MATKA ODPOWIADA / CZEKAM NA PRZYDZIAL PORTU");}}void _ie(StringBuilder sb){var _cP=Attached?_e.OtherConnector:null;if(_cP!=null&&!_cP.Closed)
sb.Append("\nPort: ").Append(_cP.CustomName);else if(_y!=0)sb.Append("\nPort matki ID: ").Append(_y);sb.Append("\nRadio dokow: ").Append(DockChannel);
}
