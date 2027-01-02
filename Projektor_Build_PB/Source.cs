// SEAI 2.2.2 / Projektor_Build_PB / baza: pa0l0s, MIT
// PB STACJI PRZY PROJEKTORZE: GPS automatycznie w Custom Data | gps = odswiez | reset = odrzucone podejscia
// ------- CONFIG -------

        const string Channel = "SpeedyWelder";  // the same text as in the script of the drone
        const float AntennaRange = 2000;       // m, set on every start and recompile
        const float BeaconRange = 1000;        // m, if the station has one; 0 = beacon off
        static readonly bool SkipMissingAssemblers = true; // limit serwera: pomin brakujace/zastapione assemblery; istniejace dokonczy
        const int BlocksPerRun = 40;           // blocks checked in one run
        const int Clear = 0;                   // free cells on every side of the way of the drone, which is one cell wide
        static readonly bool UseEmbeddedBlueprint = true; // MAS MobileBase, 2319 blokow
const int ListRowsPerRun = 32;
const int CorridorCellsPerRun = 240; // praca rozlozona na ticki PB
static readonly bool CockpitDisplays = true; // tylko LCD, bez sterowania kokpitem
static readonly bool AutoCockpitLayout = true; // Flight Seat: materialy ekran 5, maly status ekran 3
const string CockpitTag = "[SEAI] BUDOWA"; // nazwa kokpitu stanowiska; jeden kokpit wykrywa sam
const int ScreenBuild=0, ScreenDrone=1, ScreenGps=2, ScreenParts=3, ScreenPower=4; // -1 = ekran wylaczony
// ----------------------
class _br{public string Type,Sub;public int[]Part,Count;public int Critical;}class _o{public _br K;public Vector3I P,Lo,Hi;public Vector3I Pos,Min,Max;public
int[]Near;public _b S;public bool Skipped;public Vector3I Look,Front;public Vector3I Head,Up;public bool Start;public int Turn=-1;public Vector3I PlanCell,PlanDir;
public Vector3I Cell,Dir;}enum _b{Missing,There,Unfinished,Done,Wrong}List<_o>_a=new List<_o>();List<_br>_b7=new List<_br>();string[]_aD=new string[0];
string _ae="",_c5="";bool _b8;int _b9;Dictionary<Vector3I,int>_aU=new Dictionary<Vector3I,int>();List<IMyProjector>_ca=new List<IMyProjector>();
IMyProjector _u;IMyCubeGrid _f;Vector3I _B,_E;Vector3I _cb,_aV,_cc;string _F="";int _q,_bs;int _m=-1,_c6;int _aW,_aX,
_cd,_ce,_W;bool _y;bool _R,_bt;List<int>_z=new List<int>();List<int>_af=new List<int>();int _X;int _n=-1,_cf,_aE,_c7;
Vector3I _c8,_c9;string _cg="",_bu="";static Vector3I[]_p={new Vector3I(1,0,0),new Vector3I(-1,0,0),new Vector3I(0,1,0),new Vector3I(0,
-1,0),new Vector3I(0,0,1),new Vector3I(0,0,-1)};static string[]_da={"Right","Left","Up","Down","Backward","Forward"};IMyBroadcastListener _ch;double _d,_aF
=-99,_ci=-99,_cj=-99;int _c=-1,_bv=-1;int _aq;long _I;double _ck,_db=-99;const double _d7=60;Vector3I _bw,_aG;string _dc="";
HashSet<int>_J=new HashSet<int>();HashSet<int>_ag=new HashSet<int>();Dictionary<string,int>_bx=new Dictionary<string,int>();public Program(){Runtime.UpdateFrequency
=UpdateFrequency.Update10;_ch=IGC.RegisterBroadcastListener(Channel+".weld");_cl=IGC.RegisterBroadcastListener(Channel+".pose2");_by=(UseEmbeddedBlueprint
?_d8:_d9(Me.CustomData)).Split('\n');GridTerminalSystem.GetBlocksOfType(_ca,b=>b.CubeGrid==Me.CubeGrid);}void _dd(string s,HashSet<int>
to,int _ea){var f=s.Split(',');int k;for(int i=0;i<f.Length;i++)if(int.TryParse(f[i],out k)&&k>=0&&k<_a.Count*_ea)to.Add(k);}public void Save(){if(_aH)
return;Storage="SEAI2|"+_ae+_a.Count+"|"+string.Join(",",_J)+"|"+string.Join(",",_ag)+"|"+_aq+"|"+_I+"|"+_Y;}public void Main(string _bz,
UpdateType _e6){_d+=Runtime.TimeSinceLastRun.TotalSeconds;if((_bz??"").Trim().Equals("gps",StringComparison.OrdinalIgnoreCase))_bA=true;if
(_bz!=null&&_bz.Trim().ToLower()=="reset"){_bB();_J.Clear();_ag.Clear();_c=_n=-1;_Z();_S=-1;_h=_k
=-1;_K.Clear();_m=-1;Save();}if(_aH){_eb();_cm();Echo("STACJA 2.2.2 / WCZYTUJE MAS "+_a.Count+"/2319");return;}_ec();
_ed();_F=_c5;if(_F.Length==0)_F=_ee();if(_F.Length==0){if(_L>=0){_ef();_cm();Echo("STACJA 2.2.2 / USTAWIAM LISTE "
+Math.Max(0,_L)+"/"+_a.Count);return;}if(_m>=0&&_m<_a.Count)_eg();else if(_m<0){_m=0;_aW=_aX=_cd=_ce=_cn
=_co=0;_c6=_u.RemainingBlocks;}else if(_m==_a.Count){Compare();_m++;}else if(_m==_a.Count+1){if(_R||_aX==0)Sort();else _z.Clear();
_m=-1;}if(_M>=0)_eh();if(_y&&(_R||_bt))_ei();_ej();_ek();}else{_m=-1;_y=_R=false;_W=0;_n=-1;}if(_d-_de>=1||_F!=
_df||!string.IsNullOrWhiteSpace(_bz)){_de=_d;_df=_F;_el();}_cm();Echo(_dg);if(_aY.Length>0)Echo(_aY);Echo("\nCzas "
+Runtime.LastRunTimeMs.ToString("0.00")+" ms, instr. "+Runtime.CurrentInstructionCount);Runtime.UpdateFrequency=_d-_aF>90&&(_y||_F.Length>0)?UpdateFrequency.Update100
:UpdateFrequency.Update10;}double _de=-99;string _dg="",_df="";Vector3I _dh(string s,int i){int d=_bC?s[i]-'0':Array.IndexOf(_da,s.Split(' ')[i]);
if(d<0||d>5)throw new Exception("orientacja");return _p[d];}Vector3I _bD(string s){var a=_di(s);return new Vector3I(a[0],a[1],a[2]);}int[]_di(string s){if(s.Length
==0)return new int[0];var f=s.Split(',');var a=new int[f.Length];for(int i=0;i<a.Length;i++)a[i]=int.Parse(f[i]);return a;}string _ee(){if((Me.CubeGrid.GridSizeEnum
==VRage.Game.MyCubeSize.Large)!=_b8)return"lista jest dla "+(_b8?"duzej":"malej")+" siatki, a stacja jest inna";IMyProjector p=null,_aZ=null;for(int i=0;i<
_ca.Count;i++){var q=_ca[i];if(q.Closed||!q.IsFunctional)continue;_aZ=q;if(q.IsWorking&&q.IsProjecting&&q.TotalBlocks==_a.Count){p=q;break;}}if(p==null)
{_u=null;return _aZ==null?"BRAK PROJEKTORA na tym gridzie (po dobudowaniu kliknij Recompile)":!_aZ.IsWorking?"projektor wylaczony albo bez pradu":!_aZ.IsProjecting
?"projektor nic nie wyswietla, wczytaj "+_ae:"projektor ma "+_aZ.TotalBlocks+" blokow, lista "+_a.Count+": to nie ten sam blueprint";}if(p==_u&&p.ProjectionOffset
==_cb&&p.ProjectionRotation==_aV&&p.Position==_cc)return"";bool _bE=p!=_u;_u=p;_f=p.CubeGrid;_cb=p.ProjectionOffset;_aV=p.ProjectionRotation;_cc=p.Position;
_m=-1;_y=_R=false;_W=0;_n=-1;_em();_cp|=_bE;return"";}void _em(){var q=Quaternion.CreateFromYawPitchRoll(_aV.X*MathHelper.PiOver2,
_aV.Y*MathHelper.PiOver2,_aV.Z*MathHelper.PiOver2);_ah=Turn(q,new Vector3I(1,0,0));_ai=Turn(q,new Vector3I(0,1,0));_aj=Turn(q,new Vector3I(0,0,1));
_a0=_cc-_dj(_cb);_bF=new Vector3I(int.MaxValue);_bG=new Vector3I(int.MinValue);_aU.Clear();_L=0;_c=_n=-1;_Z();_S
=_h=-1;_M=-1;_z.Clear();_af.Clear();_bH=0;_ak=-1;_k=-1;_bI=false;_K.Clear();_ar=null;_en();
}void _ef(){for(int n=0;n<24&&Budget&&_L<_a.Count;n++,_L++){int i=_L;var b=_a[i];b.Pos=_a0+_ah*b.P.X+_ai
*b.P.Y+_aj*b.P.Z;Vector3I a=_a0+_ah*b.Lo.X+_ai*b.Lo.Y+_aj*b.Lo.Z,c=_a0+_ah*b.Hi.X+_ai*b.Hi.Y+_aj*b.Hi.Z;b.Min=Vector3I.Min(a,
c);b.Max=Vector3I.Max(a,c);b.S=_b.Missing;b.Start=false;b.Front=_ah*b.Look.X+_ai*b.Look.Y+_aj*b.Look.Z;b.Up=_ah*b.Head.X+_ai*b.Head.Y+_aj
*b.Head.Z;b.Cell=_a0+_ah*b.PlanCell.X+_ai*b.PlanCell.Y+_aj*b.PlanCell.Z;b.Dir=_ah*b.PlanDir.X+_ai*b.PlanDir.Y+_aj*b.PlanDir.Z;_bF
=Vector3I.Min(_bF,b.Min);_bG=Vector3I.Max(_bG,b.Max);Vector3I v;for(v.X=b.Min.X;v.X<=b.Max.X;v.X++)for(v.Y=b.Min.Y;v.Y<=b.Max.Y;v.Y++)for(v.Z=b.Min.Z;
v.Z<=b.Max.Z;v.Z++){_aU[v]=i;_eo(v,i);}}if(_L<_a.Count)return;_B=_bF;_E=_bG;Vector3I s=_E-_B;_q=s.X>=s.Y
&&s.X>=s.Z?0:s.Y>=s.Z?1:2;_bs=int.MinValue;_L=-1;if(_cp){_cp=false;_ep();}}Vector3I Turn(Quaternion q,Vector3I
v){return _dj(Vector3I.Round(Vector3.Transform((Vector3)v,q)));}Vector3I _dj(Vector3I v){var o=_u.Orientation;return-Base6Directions.GetIntVector(o.Left)*v.X
+Base6Directions.GetIntVector(o.Up)*v.Y-Base6Directions.GetIntVector(o.Forward)*v.Z;}void _ep(){if(_u.GetProperty("KeepProjection")!=null)_u.SetValueBool("KeepProjection",
true);var _a1=new List<IMyTerminalBlock>();GridTerminalSystem.GetBlocksOfType(_a1,b=>b.CubeGrid==_f&&!_aU.ContainsKey(b.Position));for(int i=0;i<_a1.Count;
i++){var a=_a1[i]as IMyRadioAntenna;var c=_a1[i]as IMyBeacon;var t=_a1[i]as IMyBatteryBlock;if(a!=null){a.Enabled=true;a.EnableBroadcasting=true;a.Radius=AntennaRange;
}if(c!=null){c.Enabled=BeaconRange>0;if(BeaconRange>0)c.Radius=BeaconRange;}if(t!=null){t.Enabled=true;t.ChargeMode=ChargeMode.Auto;}}}void _eg(){for(int n=0;n<
BlocksPerRun&&Budget&&_m<_a.Count;n++,_m++){var b=_a[_m];_b _dk=b.S;b.S=Look(b);if(b.S!=_dk)_dl(_m);_dm(_m);if(_y
&&!_bJ(b)&&_dk==_b.Missing&&b.S==_b.There&&_d-_cj<10&&_J.Add(_m))Save();if(!_y)b.Start=_eq(b);if(b.Skipped){_cn++;if(b.S==_b.Missing||
b.S==_b.Wrong)_co++;}if(b.S==_b.Missing)_aW++;else if(b.S==_b.Wrong){_aW++;if(!b.Skipped)_ce++;}else{_aX++;if(b.S==_b.Unfinished)_cd++;
}}}_b _er(_o b){if(!_f.CubeExists(b.Pos)){Vector3I v;for(v.X=b.Min.X;v.X<=b.Max.X;v.X++)for(v.Y=b.Min.Y;v.Y<=b.Max.Y;v.Y++)for(v.Z=b.Min.Z;v.Z<=b.Max.Z;
v.Z++)if(_f.CubeExists(v))return _b.Wrong;return _b.Missing;}var s=_f.GetCubeBlock(b.Pos);if(s==null)return b.K.Type=="Assembler"?_b.Wrong:_b.There;var _cq
=s.FatBlock;if(_cq==null||_cq.Min!=b.Min||_cq.Max!=b.Max||s.BlockDefinition.TypeIdString!="MyObjectBuilder_"+b.K.Type||(s.BlockDefinition.SubtypeName??"")!=b.K.Sub)
return _b.Wrong;return s.IsFullIntegrity?_b.Done:_b.Unfinished;}bool _eq(_o b){Vector3I v;for(v.X=b.Min.X;v.X<=b.Max.X;v.X++)for(v.Y=b.Min.Y;v.Y<=b.Max.Y;
v.Y++)for(v.Z=b.Min.Z;v.Z<=b.Max.Z;v.Z++)for(int d=0;d<6;d++){Vector3I c=v+_p[d];if(!_aU.ContainsKey(c)&&_f.CubeExists(c)&&_f.GetCubeBlock(c)==null)return
true;}return false;}void Compare(){_a2=_aW-_co;_T=_cn;_bK=_cd;_y=true;_bt=_aX==0;
if(_bs==int.MinValue)for(int i=0;i<_a.Count;i++)if(_a[i].Start){_bs=_a[i].Min[_q];break;}int _a3=_u.RemainingBlocks;if(_a3
!=_c6)return;if(_a3==_aW){_W=0;_R=_aX>0;}else if(++_W>2)_R=false;}IMyBroadcastListener _cl;Vector3D _cr;double _a4=-99;
int _C=-1,_cs=-1;long _Y;bool PoseFresh{get{return _I!=0&&_C>=0&&_d-_a4<3;}}void _ec(){for(int n=0;n<24&&_cl.HasPendingMessage;
n++){var m=_cl.AcceptMessage();if(!(m.Data is MyTuple<long,long,int,int,Vector3D>))continue;var d=(MyTuple<long,long,int,int,Vector3D>)m.Data;if(d.Item1!=0&&
d.Item1!=Me.EntityId||d.Item2<=0||!d.Item5.IsValid())continue;if(d.Item4<0&&m.Source!=_I)continue;if(m.Source!=_I){if(_I!=0&&_d-_ck<_d7)continue;_I
=m.Source;_Y=0;_c=_n=-1;_Z();_h=-1;}if(d.Item2<_Y||d.Item2==_Y&&d.Item3<=_cs)continue;if(d.Item2!=_Y)
{_Y=d.Item2;_aq=-1;_cs=-1;_c=_n=-1;_Z();_h=_k=-1;_S=-1;if(_y)Sort();}_cs=d.Item3;_C
=d.Item4;_cr=d.Item5;_a4=_ck=_aF=_d;}}void _ed(){for(int n=0;n<24&&_ch.HasPendingMessage;n++){var m=_ch.AcceptMessage();if(!(m.Data is MyTuple<long,long,int,int,int,MyTuple<Vector3I,Vector3I>>))
continue;var d=(MyTuple<long,long,int,int,int,MyTuple<Vector3I,Vector3I>>)m.Data;if(m.Source!=_I||d.Item1!=Me.EntityId||d.Item2!=_Y||_d-_a4>5)continue;
int _G=d.Item4,_as=d.Item5;if(_as==1&&_G==_c&&_G>=0&&d.Item6.Item1==_bw&&d.Item6.Item2==_aG&&d.Item3==_aq)_cj=_db=_aF=_d;if(d.Item3
<=_aq)continue;if(_as==9){_bB();_aq=d.Item3;_J.Clear();_ag.Clear();_c=_n=-1;_Z();_S=_h=_k=-1;_K.Clear();
_m=-1;Save();continue;}if(_as==10)continue;if(_as<1||_as>3||_G!=_c||_G<0||d.Item6.Item1!=_bw||d.Item6.Item2!=_aG)continue;_aq=d.Item3;
_ck=_aF=_d;if(_as==1){_bv=_G;_cj=_db=_d;_J.Add(_G);}else{_bv=-1;_a[_G].S=Look(_a[_G]);_dl(_G);if(_as==2){
_J.Remove(_G);_S=-1;}else{int _dn=Array.IndexOf(_p,_aG);if(_dn>=0)_ag.Add(_G*6+_dn);_S=_G;}_c=_n=-1;_Z();_h
=-1;Sort();}Save();}}bool Busy{get{return _c>=0&&_bv==_c&&_d-_aF<10;}}void _ej(){if(_c<0&&_n>=0&&PoseFresh&&(_C==0||_C==4)){_c=
_n;_bw=_c8;_aG=_c9;_n=-1;}if(_d-_ci<0.3)return;if(_c>=0){_a[_c].S=Look(_a[_c]);if(_a[_c].Skipped)_do(_c);
}var sb=new StringBuilder("W2|");int _a3=_a2;bool _es=_bK>0||_J.Count>0;sb.Append(_a3).Append('|').Append(_a.Count-_T).Append('|').Append(_y
&&_R&&_a3==0&&!_es?1:0).Append('|');sb.Append(_W>2?"lista nie pasuje do projektora":!_y||!_R&&!_bt?"stacja sprawdza bloki":_cf>0?_dp()
+": "+_cg:"").Append('|');Vector3I lo=_f.Min,hi=_f.Max;_aI(sb,lo).Append(',');_aI(sb,hi).Append('|');_aI(sb,Vector3I.Min(lo,_B)).Append(',');_aI(sb,
Vector3I.Max(hi,_E)).Append('|');if(_c>=0){var b=_a[_c];var _bL=b.S==_b.Unfinished?_f.GetCubeBlock(b.Pos):null;sb.Append(_c).Append(';');_aI(sb,
_bw).Append(';');_aI(sb,_aG).Append(';').Append((int)b.S).Append(';');sb.Append(_bL!=null?(int)(_bL.BuildLevelRatio*1000):0).Append(';').Append(_N(b)).Append(';');
if(_bL==null)_dq(sb,b);else{_bx.Clear();_bL.GetMissingComponents(_bx);bool _bE=true;for(int i=0;i<b.K.Part.Length;i++){int n;string c=_aD[b.K.Part[i]];
if(!_bx.TryGetValue(c,out n)||n<=0)continue;sb.Append(_bE?"":",").Append(c).Append('*').Append(n);_bE=false;_bx.Remove(c);}}if(_ct(b)>0)sb.Append(';').Append(_ct(b));
}sb.Append('|');for(int i=0,n=0;i<_af.Count&&n<160;i++)if(_af[i]!=_c&&_a[_af[i]].S==_b.Missing&&!_a[_af[i]].Skipped){if(n++ >0)sb.Append(';');
_dq(sb,_a[_af[i]]);}sb.Append('|').Append(_I).Append('|').Append(_Y);string t=sb.ToString();if(t==_dc&&_d-_ci<1)return;_dc=t;_ci=_d;IGC.SendBroadcastMessage(Channel
+".job",new MyTuple<MatrixD,string>(_f.WorldMatrix,t));}static StringBuilder _aI(StringBuilder sb,Vector3I v){return sb.Append(v.X).Append(',').Append(v.Y).Append(',').Append(v.Z);
}void _dq(StringBuilder sb,_o b){for(int i=0;i<b.K.Part.Length;i++)sb.Append(i==0?"":",").Append(_aD[b.K.Part[i]]).Append('*').Append(b.K.Count[i]);}bool
_cu(int i){if(_a[i].Skipped)return false;var s=_a[i].S;return s==_b.Unfinished||s==_b.There&&!_bJ(_a[i])&&_J.Contains(i);}int _M=
-1,_bH;int _ak=-1,_cv;int _cw;double[]_ar;int _cx;bool _bI;string _aJ="";List<int>_cy=new List<int>(),
_cz=new List<int>();HashSet<int>_K=new HashSet<int>();Queue<int>_aK=new Queue<int>();int[]_al;int _a5,_k
=-1;Dictionary<int,string>_i=new Dictionary<int,string>();Dictionary<int,Vector3I>_at=new Dictionary<int,Vector3I>();int _aL;double
_cA;void _bB(){_i.Clear();_at.Clear();_aL=_aa;_cA=_d+15;}void _et()
{if(_i.Count>0&&(_aL!=_aa||_X>=_z.Count&&_d>=_cA)){_bB();_X=0;_K.Clear();}}void _dr(int
i,string _cB){if(!_H(i))return;if(_i.Count==0){_aL=_aa;_cA=_d+15;}_i[i]=_cB;if(_h==i&&_bM
&&_O<0)_at[i]=_ds;}void _cC(string _cB){_dr(_k,_cB);foreach(int i in _aM)_dr(i,"zalezne dojscie");
_k=-1;}string _dt(){var sb=new StringBuilder();int n=0;foreach(var _U in _i){if(!_H(_U.Key))continue;var b=_a[_U.Key];
if(n++>=3){sb.Append(" ...");break;}if(sb.Length>0)sb.Append("; ");sb.Append('#').Append(_U.Key).Append(" L").Append(_a6(_U.Key)+1).Append(' ').Append(_N(b)).Append(" [").Append(b.Pos.X).Append(',').Append(b.Pos.Y).Append(',').Append(b.Pos.Z)
.Append("] ").Append(_U.Value);}return sb.ToString();}bool _H(int i){return i>=0&&i<_a.Count&&!_a[i].Skipped&&(_a[i].S==_b.Missing||_cu(i));
}bool _eu(int i){var s=_a[i].S;return!_a[i].Skipped&&s!=_b.Missing&&s!=_b.Wrong;}bool _bJ(_o b){return b.K.Type=="CubeBlock"&&b.K.Sub.IndexOf("Armor",
StringComparison.OrdinalIgnoreCase)>=0;}void _dm(int i){var b=_a[i];if(b.Skipped){_do(i);return;}if(b.S!=_b.Done&&!(b.S==_b.There&&_bJ(b)))
return;_i.Remove(i);_at.Remove(i);if(i!=_c&&_J.Remove(i))Save();}void _ev(){if(_bH!=0)return;int _a7=_bs;if
(_a7==int.MinValue){_a7=_B[_q];for(int i=0;i<_a.Count;i++)if(_eu(i)){_a7=_a[i].Min[_q];break;}}_bH=_a7-_B[_q]<=
_E[_q]-_a7?1:-1;}int _a6(int i){var b=_a[i];return _bH>=0?b.Min[_q]-_B[_q]:_E[_q]-b.Max[_q];}int _cD(int i){
return _bJ(_a[i])?1:0;}double _ew(int i){var b=_a[i];int a=(_q+1)%3,c=(_q+2)%3;double x=((double)b.Min[a]+b.Max[a]-_B[a]-_E[a])/Math.Max(1,_E[a]-_B[a]+1);
double y=((double)b.Min[c]+b.Max[c]-_B[c]-_E[c])/Math.Max(1,_E[c]-_B[c]+1);return _a6(i)*10.0+_cD(i)*3.0+x*x+y*y;}void Sort(){if(_M
>=0){_bI=true;return;}_ev();if(_ar==null||_ar.Length!=_a.Count){_ar=new double[_a.Count];_cx=0;}_M=0;_cw=0;
_cy.Clear();_cz.Clear();}void _du(List<int>_l,int i){double _dv=_ar[i];int lo=0,hi=_l.Count;while(lo<hi){int _cE=(lo+hi)/2,_dw=_l[_cE];
double r=_ar[_dw];if(r<_dv||r==_dv&&_dw<i)lo=_cE+1;else hi=_cE;}_l.Insert(lo,i);}void _eh(){for(int n=0;n<96&&Budget&&_M<_a.Count;n++,_M++)
{int i=_M;if(i>=_cx){_ar[i]=_ew(i);_cx=i+1;}_dm(i);if(!_H(i))continue;_du(_cy,i);if(_a[i].S==_b.Missing)
_du(_cz,i);if(_a[i].Start||_cF(_a[i])||_cu(i))_cw++;}if(_M<_a.Count)return;_z.Clear();_z.AddRange(_cy);
_af.Clear();_af.AddRange(_cz);_X=0;_c7=_cw;_ak=_z.Count>0?_a6(_z[0]):-1;if(_z.Count>0)_cv=_cD(_z[0]);
_aE=0;_bu="";_aJ="";_M=-1;if(_k<0&&_h<0)_K.Clear();if(_bI){_bI=false;Sort();}}void _bN(int
_r){_k=_r;_aK.Clear();if(_al==null||_al.Length!=_a.Count)_al=new int[_a.Count];if(++_a5==int.MaxValue)
{Array.Clear(_al,0,_al.Length);_a5=1;}_al[_r]=_a5;_aK.Enqueue(_r);}int _ex(){for(int n=0;n<96
&&Budget&&_aK.Count>0;n++){int i=_aK.Dequeue();var b=_a[i];if(b.Skipped||_K.Contains(i)||b.S==_b.Wrong)continue;if(_cu(i)
||b.Start||_cF(b))return i;for(int j=0;j<b.Near.Length;j++){int k=b.Near[j];if(_al[k]==_a5||_a[k].Skipped||_a[k].S==_b.Wrong||_K.Contains(k))
continue;_al[k]=_a5;_aK.Enqueue(k);}}return _aK.Count>0?-2:-1;}string _dp(){if(_ak<0)return _M>=0?
"UKLADAM KOLEJKE WARSTW":"";return"WARSTWA "+(_ak+1)+"/"+(_E[_q]-_B[_q]+1)+" / "+(_cv==0?"WNETRZE":"PANCERZ OD SRODKA")+(_aJ.Length>0?" / "+_aJ:"");
}class _cG{public Vector3I Cell;public int Side;public double Distance;}List<_cG>_a8=new List<_cG>();int _h=-1,_bO,_S
=-1;Vector3I _a9,_cH,_cI,_dx,_dy;int _ba,_bb,_cJ;bool _bP;bool _bM;Vector3I _ds;bool Budget{get{return
Runtime.CurrentInstructionCount<Runtime.MaxInstructionCount*0.65;}}void _cK(int i){_h=i;_bO=0;_bP=false;_a8.Clear();
_bM=false;var b=_a[i];for(int d=0;d<6;d++){if(!_aN&&_ag.Contains(i*6+d)||_ey(b,_p[d]))continue;if(_ct(b)>0){Vector3I _dz=_cL(b)
?b.Front:b.Up;if(_p[d]==_dz)_dA(_cL(b)?b.Pos:(b.Min+b.Max)/2+_dz,d);continue;}Vector3I v;for(v.X=b.Min.X;v.X<=b.Max.X;v.X++)for(v.Y=b.Min.Y;v.Y<=b.Max.Y;
v.Y++)for(v.Z=b.Min.Z;v.Z<=b.Max.Z;v.Z++)if(v[d/2]==(d%2==0?b.Max:b.Min)[d/2])_dA(v,d);}_a8.Sort((a,b2)=>{int _dB=a.Distance.CompareTo(b2.Distance);
return _dB!=0?_dB:a.Side.CompareTo(b2.Side);});}void _dA(Vector3I c,int d){Vector3D _bc=Vector3D.Transform(((Vector3D)c+(Vector3D)_p[d]*0.5)*_f.GridSize,
_f.WorldMatrix);_a8.Add(new _cG{Cell=c,Side=d,Distance=Vector3D.DistanceSquared(_cr,_bc)});}int _bQ(out Vector3I _j,out Vector3I
_v){return _bQ(out _j,out _v,CorridorCellsPerRun);}int _bQ(out Vector3I _j,out Vector3I _v,int _ez){_j=_v=Vector3I.Zero;_cJ=0;
for(int _dC=0;_dC<_ez&&Budget;){if(_bO>=_a8.Count)return-1;var a=_a8[_bO];Vector3I f=_p[a.Side];if(!_bP){
_a9=a.Cell+f;_cH=_p[(a.Side+2)%6];_cI=_p[(a.Side+4)%6];_dx=Vector3I.Min(_f.Min,_B)-1;_dy=Vector3I.Max(_f.Max,_E)+1;_ba=_bb=-Clear;
_bP=true;}if(!_a9.IsInsideInclusiveEnd(_dx,_dy)){_j=a.Cell;_v=f;return 1;}_dC++;_cJ++;if(_eA(_a9+_cH*_ba+_cI*_bb)){
if(!_bM&&_O<0){_ds=_a9+_cH*_ba+_cI*_bb;_bM=true;}_bO++;_bP=false;continue;}if(++_bb>Clear)
{_bb=-Clear;if(++_ba>Clear){_ba=-Clear;_a9+=f;}}}return 0;}void _ei(){if(_c>=0||_n>=0||!PoseFresh||_C!=0&&_C!=4)return;if(_ab>=0
&&_dD!=_aa){int _r=_k;_Z();if(_H(_r))_bN(_r);return;}if(_ab>=0){int _bd=_eB();
if(_bd==-2)return;int _P=_ab;_ab=_au=_O=_h=-1;_aN=false;if(_bd>=0){_K.Add(_P);
_aM.Add(_P);_aJ="NAJPIERW DOJSCIE DO "+_N(_a[_bd]);if(_aM.Contains(_bd)){_cC("zalezne dojscia");_aE++;
_bu="zalezne dojscia";return;}_bN(_bd);return;}_dE(_P,_dF,_dG);return;}if(_h<0){if(_k<0){if(_M>=0)
return;_et();_aM.Clear();_K.Clear();int _r=_S;_S=-1;if(!_H(_r)||_i.ContainsKey(_r)){int n=0;while(_X<_z.Count
&&(!_H(_z[_X])||_i.ContainsKey(_z[_X]))&&n++<96&&Budget)_X++;if(_X>=_z.Count){_n=-1;_cf=_i.Count;_cg=_dt();
if(_ak>=0)_aJ="BRAK DOSTEPNEGO ZADANIA / ZALEGLE "+_i.Count;return;}if(n>=96||!Budget)return;_r=_z[_X++];}_a[_r].S=Look(_a[_r]);
if(!_H(_r)){Sort();return;}_ak=_a6(_r);_cv=_cD(_r);_bN(_r);}int i=_ex();if(i==-2)return;if(i<0){_aE++;
_bu=_N(_a[_k])+" / brak polaczenia";_cC("brak dostepnej podpory");return;}_a[i].S=Look(_a[i]);if(!_H(i)){_k=-1;
Sort();return;}_cK(i);}Vector3I c,d;int _A=_bQ(out c,out d);if(_A==0)return;if(_A>0){if(_a[_h].S==_b.Missing)_eC(_h,c,d);
else _dE(_h,c,d);}else{_aE++;if(_aE<4)_bu+=(_aE>1?", ":"")+_N(_a[_h]);_K.Add(_h);
if(_h!=_k)_bN(_k);else _cC("brak dojscia z 6 stron");_h=-1;}}void _dE(int _P,Vector3I _j,Vector3I
_v){_n=_P;_c8=_j;_c9=_v;_h=-1;_i.Remove(_P);_at.Remove(_P);_aJ=_n!=_k?"PODPORA DLA "+_N(_a[_k]):_aM.Count>0?"ZACHOWUJE DOJSCIE DO WNETRZA":"";
_k=-1;_cf=0;_cg="";}static bool _ey(_o b,Vector3I d){return b.K.Type=="Drill"&&d==b.Front;}static bool _cL(_o b){return b.K.Type==
"CameraBlock";}static int _ct(_o b){if(_cL(b))return 21;if(b.Max-b.Min!=new Vector3I(2))return 0;return b.K.Type=="LargeGatlingTurret"?b.K.Sub==""?31:23:b.K.Type
=="LargeMissileTurret"&&b.K.Sub==""?23:0;}bool _e7(Vector3I c,int d,int _eD){int k;for(int n=0;n<6;n++)if(n/2!=d/2&&_aU.TryGetValue(c+_p[d]+_p[n],out k)
&&_a[k].S==_b.Missing&&(_eD==2?_cF(_a[k]):_a[k].Max[d/2]>_a[k].Min[d/2]))return false;return true;}bool _e8(Vector3I c,int d,bool _eE){Vector3I
f=_p[d],r=_p[(d+2)%6],u=_p[(d+4)%6],lo=_f.Min-1,hi=_f.Max+1;if(_eE){c+=f;if(_f.CubeExists(c))return false;}for(c+=f;c.IsInsideInclusiveEnd(lo,hi);
c+=f)for(int i=-Clear;i<=Clear;i++)for(int j=-Clear;j<=Clear;j++)if(_f.CubeExists(c+r*i+u*j))return false;return true;}string _N(_o b){return b.K.Sub.Length
>0?b.K.Sub:b.K.Type;}void _el(){var sb=new StringBuilder("PROJEKTOR 2.2.2 / WARSTWY OD SRODKA");if(_ae.Length>0)sb.Append(": ").Append(_ae);sb.Append('\n');
if(_F.Length>0)sb.Append(_F);else if(!_y)sb.Append("sprawdzam bloki...");else{int _bR=_a.Count-_T-_a2,un=_bK,
_dH=_ce;string _eF="terminal",_eG="sprawdz projekcje";sb.Append(_W>2?"LISTA NIE PASUJE, nie buduj":_bR==0?"lista wczytana, postaw pierwszy blok"
:!_R?"sprawdzam liste...":_bR==_a.Count-_T?(un>0?"WSZYSTKO STOI, sa niedospawane":"GOTOWE"):"LISTA OK");sb.Append("\nStoi ").Append(_bR).Append(" z ").Append(_a.Count-_T).Append(", projektor: brakuje ").Append(_u.RemainingBlocks);
if(_T>0)sb.Append("\nPOMINIETE ASSEMBLERY: ").Append(_T);sb.Append("\n").Append(_dp());if(un>0)sb.Append("\nNiedospawane: ").Append(un).Append(" (").Append(_eF).Append(')');
if(_dH>0)sb.Append("\nINNY BLOK W TYM MIEJSCU: ").Append(_dH).Append(" (").Append(_eG).Append(')');if(_c>=0&&_W<3){var b=_a[_c];sb.Append("\nNastepny: ").Append(_N(b)).Append(", dojscie od ").Append(Side(_aG));
for(int i=0;i<b.K.Part.Length;i++)sb.Append(i==0?"\n  ":", ").Append(_aD[b.K.Part[i]]).Append(' ').Append(b.K.Count[i]);}sb.Append("\nDron: ").Append(_d-_aF
>10?"nie melduje pracy":Busy?"spawa "+_N(_a[_c]):_C==4?"w doku":_C==0?(_c<0?"czeka na zlecenie":"ma zlecenie"):"leci");if(_i.Count
>0)sb.Append("\nZALEGLE / PONOWIE: ").Append(_i.Count).Append("\n").Append(_dt());if(_bR<_a.Count)sb.Append("\nDo postawienia teraz: ").Append(_c7).Append(" (projektor: ").Append(_u.BuildableBlocksCount).Append(')');
}if(_bS.Length>0)sb.Append("\n").Append(_bS);string t=sb.ToString();_dg=t;_eH(t);}string Side(Vector3I d){var o=_u.Orientation;return d==Base6Directions.GetIntVector(o.Forward)
?"przodu projektora":d==-Base6Directions.GetIntVector(o.Forward)?"tylu projektora":d==Base6Directions.GetIntVector(o.Up)?"gory projektora":d==-Base6Directions.GetIntVector(o.Up)
?"dolu projektora":d==Base6Directions.GetIntVector(o.Left)?"lewej projektora":"prawej projektora";}string _dI="";void _eH(string t){if(t==_dI||Me.SurfaceCount
==0)return;_dI=t;var s=Me.GetSurface(0);s.ContentType=ContentType.TEXT_AND_IMAGE;s.Font="Debug";s.Alignment=TextAlignment.LEFT;s.TextPadding=2;var sb=new StringBuilder();
int _be=0;var _bf=t.Replace("\n"," \n ").Split(' ');for(int i=0;i<_bf.Length;i++){if(_bf[i]=="\n"){sb.Append('\n');_be=0;continue;}if(_be>0&&_be+_bf[i].Length
>34){sb.Append("\n  ");_be=2;}sb.Append(_bf[i]).Append(' ');_be+=_bf[i].Length+1;}Vector2 m=s.MeasureStringInPixels(sb,"Debug",1),v=s.SurfaceSize*0.94f;s.FontSize
=Math.Max(0.3f,Math.Min(2,Math.Min(v.X/Math.Max(1,m.X),v.Y/Math.Max(1,m.Y))));s.WriteText(sb);}bool _aH=true;string[]_by;int _bT,_D,_cM
=-1,_av,_bg;bool _bC,_bU;List<List<int>>_bV=new List<List<int>>();void _eb(){try{for(int n=0;n<ListRowsPerRun&&Budget&&_bT
<_by.Length;n++,_bT++){var f=_by[_bT].Trim().Split('|');if(f[0].Length==0)continue;if(f[0]=="WDL1"||f[0]=="WDL2"||f[0]=="WDL3"){if(_D
!=0||f.Length!=4)throw new Exception("naglowek");_bU=f[0]=="WDL3";_bC=f[0]=="WDL2";_ae=f[1];_b8=f[2]=="Large";_D=int.Parse(f[3]);if(_D
<1||_D>30000||(f[2]!="Large"&&f[2]!="Small"))throw new Exception("rozmiar");}else if(_D==0||_cM>=0)throw new Exception("kolejnosc");else if(f[0]
=="C")_aD=f[1].Split(',');else if(f[0]=="T"){var k=new _br();int _dJ=f[1].IndexOf('/');k.Type=f[1].Substring(0,_dJ);k.Sub=f[1].Substring(_dJ+1);k.Critical=int.Parse(f[3]);
var r=f[2].Split(',');k.Part=new int[r.Length];k.Count=new int[r.Length];for(int j=0;j<r.Length;j++){var q=r[j].Split('*');k.Part[j]=int.Parse(q[0]);k.Count[j]=int.Parse(q[1]);
if(k.Part[j]<0||k.Part[j]>=_aD.Length||k.Count[j]<=0)throw new Exception("komponent");}_b7.Add(k);}else if(f[0]=="B"){var q=f[1].Split(';');if(q.Length!=6)
throw new Exception("wiersz bloku");if(_bU){Vector3I p=(_a.Count==0?Vector3I.Zero:_a[_a.Count-1].P)+_cN(q[1]);if(q[4].Length!=1)throw new
Exception("orientacja");int _bW=_aO(q[4]);if(_bW<0||_bW>=36)throw new Exception("orientacja");int[]_bh=_eI(q[5],_a.Count);
_a.Add(new _o{K=_b7[_aO(q[0])],P=p,Lo=p+_cN(q[2]),Hi=p+_cN(q[3]),Near=_bh,Look=_p[_bW/6],Head=_p[_bW%6]});_bV.Add(new
List<int>(_bh));}else{Vector3I p=_bD(q[1]);_a.Add(new _o{K=_b7[int.Parse(q[0])],P=p,Lo=_bC&&q[2].Length==0?p:_bD(q[2]),Hi=_bC&&q[3].Length
==0?p:_bD(q[3]),Near=_di(q[5]),Look=_dh(q[4],0),Head=_dh(q[4],1)});}if(_a.Count>_D)throw new Exception("za duzo blokow");}else if(f[0]=="O"){var q=f[1].Split(';');
var b=_a[int.Parse(q[0])];if(b.Turn>=0)throw new Exception("powtorzony plan");b.Turn=_b9++;b.PlanCell=_bD(q[1]);int d=Array.IndexOf(_da,q[2]);if(d
<0)throw new Exception("kierunek planu");b.PlanDir=_p[d];}else if(f[0]=="E")_cM=int.Parse(f[1]);else throw new Exception("nieznany wiersz");}if(_bT<_by.Length)
return;if(_D==0||_cM!=_D||_a.Count!=_D)throw new Exception("lista ucieta: "+_a.Count+"/"+_D);if(_b9!=0&&_b9!=
_D)throw new Exception("plan niepelny");for(int n=0;n<ListRowsPerRun&&Budget&&_av<_a.Count;n++,_av++){var b=_a[_av];if(Vector3I.Min(b.Lo,
b.Hi)!=b.Lo||Vector3I.Dot(b.Look,b.Head)!=0)throw new Exception("geometria");for(int j=0;j<b.Near.Length;j++){int _bi=b.Near[j];if(_bi<0||_bi>=
_D||_bi==_av)throw new Exception("sasiad");if(_bU){if(_bi<=_av)throw new Exception("kierunek polaczenia");_bV[_bi].Add(_av);
}}}if(_av<_a.Count)return;if(_bU){for(int n=0;n<ListRowsPerRun&&Budget&&_bg<_a.Count;n++,_bg++){var _bh=_bV[_bg];
_bh.Sort();_a[_bg].Near=_bh.ToArray();}if(_bg<_a.Count)return;_bV.Clear();}_aH=false;_a2=_a.Count;var a=(Storage
??"").Split('|');if(a.Length==7&&a[0]=="SEAI2"&&a[1]==_ae+_a.Count){_dd(a[2],_J,1);_dd(a[3],_ag,6);int.TryParse(a[4],out _aq);long.TryParse(a[5],out
_I);long.TryParse(a[6],out _Y);}}catch(Exception e){_aH=false;_c5="LISTA USZKODZONA: "+e.Message;}}int _aO(string _g){if(_g.Length==0)
return 0;bool _cO=_g[0]=='-';int _A=0;if(_cO&&_g.Length==1)throw new Exception("liczba");for(int i=_cO?1:0;i<_g.Length;i++){char c=_g[i];
int _cP=c>='0'&&c<='9'?c-'0':c>='a'&&c<='z'?c-'a'+10:-1;if(_cP<0||_A>(int.MaxValue-_cP)/36)throw new Exception("liczba");_A=_A*36+_cP;}return
_cO?-_A:_A;}Vector3I _cN(string _g){if(_g.Length==0)return Vector3I.Zero;var _am=_g.Split(',');if(_am.Length!=3)throw new Exception("wektor");
return new Vector3I(_aO(_am[0]),_aO(_am[1]),_aO(_am[2]));}int[]_eI(string _g,int _aw){if(_g.Length==0)return new int[0];var _am
=_g.Split(',');var _A=new int[_am.Length];for(int i=0;i<_am.Length;i++){int _cQ=_aO(_am[i]);if(_cQ<=0||_cQ>=_D-_aw)throw new Exception("polaczenie");
_aw+=_cQ;_A[i]=_aw;}return _A;}int _L=-1;int _a2,_bK;bool _cp;Vector3I _ah,_ai,_aj,
_a0,_bF,_bG;Dictionary<Vector3I,List<int>>_bj=new Dictionary<Vector3I,List<int>>();Vector3I[]_bX,_bY;bool[]_ax;
HashSet<int>_dK=new HashSet<int>(),_aM=new HashSet<int>();List<int>_bk=new List<int>();int _ab=-1,_an,_au=-1,_O=-1,
_aa,_dD;bool _bZ,_aN;Vector3I _dF,_dG;Vector3I _eJ(Vector3I c,int _eK){c[_eK]=int.MinValue;return c;
}void _eo(Vector3I c,int i){for(int a=0;a<3;a++){Vector3I _dL=_eJ(c,a);List<int>_l;if(!_bj.TryGetValue(_dL,out _l)){_l=new List<int>();
_bj.Add(_dL,_l);}if(_l.Count==0||_l[_l.Count-1]!=i)_l.Add(i);}}void _en(){_bB();_bj.Clear();_bX=new Vector3I[_a.Count];
_bY=new Vector3I[_a.Count];_ax=new bool[_a.Count];_Z();}void _Z(){_ab=_au=_O=_h=_k=-1;
_aN=false;_aM.Clear();_K.Clear();}bool _dM(_o b,Vector3I _j,Vector3I _v){int a=_v.X!=0?0:_v.Y!=0?1:2,r=(a+1)%3,u=(a+2)%3;
return _j[r]>=b.Min[r]-Clear&&_j[r]<=b.Max[r]+Clear&&_j[u]>=b.Min[u]-Clear&&_j[u]<=b.Max[u]+Clear&&(_v[a]>0?b.Max[a]>_j[a]:b.Min[a]<_j[a]);}void _dl(int
i){if(_ax==null)return;_aa++;_ax[i]=false;var b=_a[i];for(int a=0;a<3;a++){int r=(a+1)%3,u=(a+2)%3;Vector3I v=Vector3I.Zero;v[a]=int.MinValue;
for(v[r]=b.Min[r]-Clear;v[r]<=b.Max[r]+Clear;v[r]++)for(v[u]=b.Min[u]-Clear;v[u]<=b.Max[u]+Clear;v[u]++){List<int>_l;if(!_bj.TryGetValue(v,out _l))
continue;for(int j=0;j<_l.Count;j++){int k=_l[j];if(_ax[k]&&_dM(b,_bX[k],_bY[k]))_ax[k]=false;if(b.S==_b.Missing)for(int
d=0;d<6;d++)_ag.Remove(k*6+d);}}}}void _eC(int _P,Vector3I _j,Vector3I _v){_ab=_P;_dF=_j;_dG=_v;_an=0;_au=-1;
_dD=_aa;_dK.Clear();_bk.Clear();var b=_a[_P];for(int a=0;a<3;a++){int r=(a+1)%3,u=(a+2)%3;Vector3I v=Vector3I.Zero;
v[a]=int.MinValue;for(v[r]=b.Min[r]-Clear;v[r]<=b.Max[r]+Clear;v[r]++)for(v[u]=b.Min[u]-Clear;v[u]<=b.Max[u]+Clear;v[u]++){List<int>_l;if(!_bj.TryGetValue(v,out
_l))continue;for(int j=0;j<_l.Count;j++){int k=_l[j];if(k!=_P&&_H(k)&&_dK.Add(k))_bk.Add(k);}}}}bool _eA(Vector3I c){if(_O>=0
&&c.IsInsideInclusiveEnd(_a[_O].Min,_a[_O].Max))return true;return _f.CubeExists(c);}int _eB(){int _cR=0;while(_an<_bk.Count
&&Budget&&_cR<CorridorCellsPerRun){int i=_bk[_an];if(!_H(i)){_an++;continue;}if(_au<0){if(_ax[i]&&!_dM(_a[_ab],_bX[i],_bY[i]))
{_an++;continue;}_au=i;_bZ=false;_O=_ab;_aN=true;_cK(i);}Vector3I _j,_v;int _A=_bQ(out
_j,out _v,CorridorCellsPerRun-_cR);_cR+=_cJ;if(_A==0)return-2;if(_A>0){_ax[i]=true;_bX[i]=_j;_bY[i]=_v;if(_bZ)
{_O=-1;_aN=false;return i;}_an++;_au=-1;}else if(!_bZ){_bZ=true;_O=-1;_cK(i);}else{
_an++;_au=-1;}}_O=-1;_aN=false;return _an<_bk.Count?-2:-1;}const string _bl="[SEAI GPS BEGIN]",_bm="[SEAI GPS END]";
bool _bA;double _dN;string _bS="";void _ek(){if(_bA||_d>=_dN)_eL();}string _d9(string _g){_g=_g??"";
int a=_g.IndexOf(_bl,StringComparison.Ordinal);if(a<0)return _g;int b=_g.IndexOf(_bm,a+_bl.Length,StringComparison.Ordinal);if(b<0)return _g;
return _g.Remove(a,b+_bm.Length-a);}void _dO(StringBuilder sb,string _ay,Vector3D _j){Vector3D p=Vector3D.Transform(_j*_f.GridSize,_f.WorldMatrix);
var _cS=System.Globalization.CultureInfo.InvariantCulture;sb.Append("GPS:SEAI ").Append(_ay).Append(':').Append(p.X.ToString("0.00",_cS)).Append(':').Append(p.Y.ToString("0.00",_cS)).Append(':')
.Append(p.Z.ToString("0.00",_cS)).Append(":\n");}void _eL(){if(_f==null||!_y||_L>=0)return;_dN=_d+5;var sb=new StringBuilder(_bl+"\nGPS zaleglych blokow / pozycja w chwili eksportu.\nCEL = brakujacy/niedokonczony blok. PRZESZKODA = zajeta komorka na najblizszym sprawdzonym podejsciu.\nTo wskazanie miejsca, nie lista wszystkich blokow do usuniecia.\nSkopiuj linie GPS do Terminal > GPS > Nowy ze schowka; Pokaz na HUD.\n");
int n=0;bool _dP=_i.Count>0&&_aL!=_aa;foreach(var _U in _i){if(_aL!=_aa)break;int i=_U.Key;
if(!_H(i))continue;Vector3I _aP;bool _dQ=_at.TryGetValue(i,out _aP);if(_dQ&&!_f.CubeExists(_aP)){_dP=true;
continue;}if(n++>=8){n=8;sb.Append("Pierwsze 8 zaleglych. Po odslonieciu powtorz gps.\n");break;}var b=_a[i];sb.Append('#').Append(i).Append(" WARSTWA ").Append(_a6(i)+1).Append(' ').Append(_N(b)).Append(" / ").Append(_U.Value).Append('\n');
_dO(sb,"B"+i+" CEL",((Vector3D)b.Min+(Vector3D)b.Max)*0.5);if(_dQ)_dO(sb,"B"+i+" PRZESZKODA",_aP);}if(_dP)sb.Append("Geometria zmieniona: nieaktualne wskazania usuniete, trwa ponowna ocena dojscia.\n");
else if(n==0)sb.Append("Brak aktualnych zablokowanych celow. Stare wspolrzedne wyczyszczone.\n");sb.Append(_bm);string _ao=Me.CustomData??"";int a=_ao.IndexOf(_bl,StringComparison.Ordinal),
z=a<0?-1:_ao.IndexOf(_bm,a+_bl.Length,StringComparison.Ordinal);if(a>=0&&z<0){_bS="GPS: napraw niezamknieta sekcje GPS w Custom Data";_bA=false;
return;}string _dR=a>=0?_ao.Substring(0,a)+sb+_ao.Substring(z+_bm.Length):_ao+(_ao.EndsWith("\n")||_ao.Length==0?"":"\n")+sb;if(_dR!=_ao)
Me.CustomData=_dR;_bS="GPS AUTO: "+n+" celow w Custom Data tego PB / gps = odswiez teraz";_bA=false;}List<IMyCockpit>_aQ=new List<IMyCockpit>();
List<IMyBatteryBlock>_cT=new List<IMyBatteryBlock>();List<int>_az=new List<int>();List<int>_aR=new List<int>();Dictionary<int,int>_b0
=new Dictionary<int,int>();IMyCockpit _Q;double _dS=-99,_dT=-99;string _aY="";static Color _s=new Color(225,240,245),_V=new Color(45,215,240),
_bn=new Color(65,235,150),_w=new Color(255,195,55),_cU=new Color(255,85,70),_aA=new Color(125,155,175),_aB=new Color(5,12,20),_cV=new Color(28,55,72);
bool _cW(IMyTerminalBlock b){return b!=null&&!b.Closed&&b.CubeGrid==Me.CubeGrid;}bool _b1(IMyCockpit c){var p=c as IMyTextSurfaceProvider;return _cW(c)
&&c.IsFunctional&&p!=null&&p.SurfaceCount>0;}void _eM(){_dT=_d;GridTerminalSystem.GetBlocksOfType(_aQ,c=>_b1(c));GridTerminalSystem.GetBlocksOfType(_cT,b=>_cW(b));
IMyCockpit _dU=null;int _cX=0;for(int i=0;i<_aQ.Count;i++)if((_aQ[i].CustomName??"").IndexOf(CockpitTag,StringComparison.OrdinalIgnoreCase)>=0){_dU=_aQ[i];
_cX++;}if(_cX==1)_Q=_dU;else if(_cX>1)_Q=null;else if(!_b1(_Q))_Q=_aQ.Count==1?_aQ[0]:null;_aY=_Q==null?"LCD: nazwij jeden kokpit "+CockpitTag:"";
}void _cm(){if(!CockpitDisplays||_d-_dS<1||Runtime.CurrentInstructionCount>Runtime.MaxInstructionCount*0.65)return;_dS=_d;try{if(_d-_dT>=10
||_Q!=null&&!_b1(_Q))_eM();if(!_b1(_Q))return;_eN();bool _dV=AutoCockpitLayout&&_Q.BlockDefinition.SubtypeName=="LargeBlockCockpitSeat";
_bo(ScreenBuild,0);_bo(ScreenDrone,1);_bo(ScreenGps,2);_bo(_dV&&ScreenParts>=0?5:ScreenParts,3);_bo(ScreenPower,4);if(_dV)_eO(3);
_aY="";}catch(Exception){_aY="LCD: blad rysowania; budowa dziala dalej";}}bool HudRadio{get{return _I!=0&&_d-_a4<3;}}bool HudReady{get{return!_aH
&&_L<0&&_y&&_F.Length==0;}}string _dW(){if(_aH)return"WCZYTUJE BLUEPRINT";if(_L>=0)return"USTAWIAM LISTE";if(_F.Length>0)return
_F;if(!_y)return"SPRAWDZAM BLOKI";if(_W>2)return"LISTA NIE PASUJE";if(!_R&&!_bt)return"POROWNUJE Z PROJEKTOREM";if(_c>=0)return"ZADANIE #"+_c;return
_i.Count>0?"ZALEGLE: "+_i.Count+" / PONOWIE":"OCZEKIWANIE NA ZLECENIE";}string _eP(){if(!HudRadio)return"BRAK SYGNALU";switch(_C)
{case-1:return"AUTOMAT STOP";case 0:return _c>=0?"LOT DO BLOKU":"CZEKA NA BLOK";case 1:return"PODEJSCIE";case 2:return"SPAWANIE";case 3:return"WYCOFANIE";case 4:return
"W DOKU";default:return"LOT / OBSLUGA DOKU";}}void _eN(){_az.Clear();if(!HudReady||_f==null||_aL!=_aa)return;foreach(var _U
in _i){int i=_U.Key;if(!_H(i))continue;Vector3I _aP;if(_at.TryGetValue(i,out _aP)&&!_f.CubeExists(_aP))continue;_az.Add(i);
if(_az.Count>=8)break;}}void _bo(int _cY,int _x){var p=_Q as IMyTextSurfaceProvider;if(p==null||_cY<0||_cY>=p.SurfaceCount)return;var s=p.GetSurface(_cY);
if(s==null)return;s.ContentType=ContentType.SCRIPT;s.Script="";s.ScriptBackgroundColor=_aB;var v=new RectangleF((s.TextureSize-s.SurfaceSize)/2,s.SurfaceSize);
using(var f=s.DrawFrame()){f.Add(new MySprite());_ac(f,v,0.5f,0.5f,1,1,_aB);_ac(f,v,0.5f,0.012f,0.94f,0.012f,_x==2?_w:_V);string _eQ=_x==0?"KONTROLA BUDOWY":_x==1?"SPAWARKA":_x==2?"ZALEGLE / GPS":_x==3?"MATERIALY":"BATERIE";
_cZ(f,v,_x,0.07f,0.07f,0.075f,_x==2?_w:_V);_e(f,s,v,_eQ,0.07f,0.075f,_x==2?_w:_V,true);for(int i=0;i<3;i++)_ac(f,v,0.90f+i*0.025f,0.09f-i*0.012f,0.016f,0.025f+i*0.024f,HudRadio?_bn:_cV);
if(!HudRadio)_aS(f,s,"X",v.X+v.Width*0.93f,v.Y+v.Height*0.07f,v.Width*0.09f,v.Height*0.09f,_cU,TextAlignment.CENTER);_ac(f,v,0.5f,0.135f,0.92f,0.003f,_cV);
if(_x==0)_eR(f,s,v);else if(_x==1)_eS(f,s,v);else if(_x==2)_eT(f,s,v);else if(_x==3)_eU(f,s,v);else _eV(f,s,v);}}void _eR(MySpriteDrawFrame
f,IMyTextSurface s,RectangleF v){_e(f,s,v,_ae.Length>0?_ae:"BLUEPRINT",0.20f,0.07f,_aA);if(!HudReady){_e(f,s,v,"...",0.40f,0.24f,_w);_e(f,s,v,_dW(),0.65f,0.11f,_w);
return;}int _b2=_a.Count-_T,_dX=Math.Max(0,_b2-_a2);double _ap=_b2>0?(double)_dX/_b2:0;_e(f,s,v,(_ap*100).ToString("0.0")+"%",0.37f,0.24f,_V);
_ac(f,v,0.5f,0.535f,0.90f,0.035f,_cV);float _ad=(float)MathHelper.Clamp(_ap,0,1)*0.90f;if(_ad>0)_ac(f,v,0.05f+_ad/2,0.535f,_ad,0.035f,_V);_e(f,s,v,"STOI "+_dX+" / "+_b2+" BLOKOW",0.64f,0.10f,_s);
int _eW=_E[_q]-_B[_q]+1;_e(f,s,v,_ak<0?"WARSTWA: --":"WARSTWA "+(_ak+1)+" / "+_eW+(_T>0?" / POM: "+_T:""),0.77f,0.10f,_s);
_e(f,s,v,_dW(),0.91f,0.08f,_W>2?_cU:_w);}void _eS(MySpriteDrawFrame f,IMyTextSurface s,RectangleF v){_e(f,s,v,_eP(),0.27f,0.15f,HudRadio?_bn:_w);
_e(f,s,v,HudRadio?_eX(Vector3D.Distance(_cr,Me.GetPosition())):"--",0.48f,0.20f,_s);_e(f,s,v,"OD STANOWISKA",0.62f,0.075f,_aA);_e(f,s,v,_I==0?"BRAK ZGLOSZENIA":"OSTATNI SYGNAL "+Math.Max(0,_d-_a4).ToString("0.0")+" s",0.76f,0.085f,_s);
_e(f,s,v,_c>=0?"PRZYDZIELONY BLOK #"+_c:"CZEKA NA ZADANIE",0.91f,0.09f,_V);}void _eT(MySpriteDrawFrame f,IMyTextSurface s,RectangleF v){if(_az.Count==0)
{bool _c0=_i.Count>0;_e(f,s,v,_c0?"OCENA":"BRAK",0.40f,0.21f,_c0?_w:_bn);_e(f,s,v,!HudReady?"CZEKAM NA SKAN":_c0?"PONOWNE SPRAWDZANIE DOJSCIA":"ZABLOKOWANYCH CELOW",0.61f,0.09f,_s);
_e(f,s,v,"GPS W CUSTOM DATA PB",0.88f,0.075f,_aA);return;}int _x=(int)(_d/8)%_az.Count,i=_az[_x];var b=_a[i];_e(f,s,v,_i.Count+" ZALEGLE",0.22f,0.10f,_w);
_cZ(f,v,2,0.5f,0.37f,0.15f,_w);_e(f,s,v,"B"+i,0.56f,0.23f,_s);_e(f,s,v,_dY(_N(b)),0.72f,0.09f,_aA);_e(f,s,v,"GPS W PB / "+(_x+1)+" z "+_az.Count,0.90f,0.10f,_w);
}void _eU(MySpriteDrawFrame f,IMyTextSurface s,RectangleF v){int id=_c>=0?_c:_n;if(!HudReady||id<0||id>=_a.Count){_e(f,s,v,"BRAK",0.40f,0.18f,_aA);
_e(f,s,v,"AKTUALNEGO ZLECENIA",0.58f,0.075f,_s);_e(f,s,v,"NIEDOSPAWANE URZADZENIA",0.78f,0.06f,_aA);_e(f,s,v,HudReady?_bK.ToString():"--",0.9f,0.14f,_w);
return;}var b=_a[id];_e(f,s,v,"BLOK #"+id,0.22f,0.12f,_V);_e(f,s,v,_dY(_N(b)),0.34f,0.10f,_s);_aR.Clear();_b0.Clear();for(int
k=0;k<b.K.Part.Length;k++){int _c1=b.K.Part[k],_dZ;if(!_b0.TryGetValue(_c1,out _dZ))_aR.Add(_c1);_b0[_c1]=_dZ+b.K.Count[k];
}if(_aR.Count==0)return;int pg=(int)(_d/4)%_aR.Count,_d0=_aR[pg];string _ay=_aD[_d0];float d=Math.Min(v.Width,v.Height)*0.23f;_t(f,"MyObjectBuilder_Component/"+_ay,v.X+v.Width*0.27f,v.Y+v.Height*0.52f,d,d,_s);
_aS(f,s,_b0[_d0].ToString(),v.X+v.Width*0.67f,v.Y+v.Height*0.52f,v.Width*0.49f,v.Height*0.24f,_V,TextAlignment.CENTER);_e(f,s,v,_eY(_ay),0.73f,0.12f,_s);
_e(f,s,v,"RECEPTURA / "+(pg+1)+" z "+_aR.Count,0.92f,0.085f,_V);}void _eV(MySpriteDrawFrame f,IMyTextSurface s,RectangleF v){double _d1=0,_aT=0,_d2=0,_d3=0;
for(int i=0;i<_cT.Count;i++){var b=_cT[i];if(!_cW(b)||!b.IsFunctional)continue;_d1+=b.CurrentStoredPower;_aT+=b.MaxStoredPower;_d2+=b.CurrentInput;
_d3+=b.CurrentOutput;}double _b3=_d2-_d3;float _ap=_aT>0?(float)MathHelper.Clamp(_d1/_aT,0,1):0;Color c=_aT<=0?_aA:_ap<=0.25f?_cU:_ap<=0.5f?_w:_bn;
_c2(f,v,0.49f,0.40f,0.82f,0.36f,0.035f,_s);_ac(f,v,0.925f,0.40f,0.05f,0.14f,_s);_c2(f,v,0.49f,0.40f,0.79f,0.31f,0.024f,_aB);float _ad=0.77f*_ap;if(_ad>0)
{_c2(f,v,0.105f+_ad/2,0.40f,_ad,0.29f,0.02f,c);if(_b3>0.0005&&_ap<0.999f){float _c3=Math.Min(0.06f,_ad),x=0.105f+_c3/2+(_ad-_c3)*(float)((_d%4)/4);
_ac(f,v,x,0.28f,_c3,0.015f,_s);}}string _d4=_aT>0?(_ap*100).ToString("0")+"%":"--";for(int i=0;i<4;i++)_aS(f,s,_d4,v.X+v.Width*0.49f+(i<2?(i==0?-1:1)*v.Width*0.004f:0),v.Y+v.Height*0.40f+(i>=2?(i==2?-1:1)*v.Height*0.006f:0),v.Width*0.73f,v.Height*0.24f,_aB,TextAlignment.CENTER);
_aS(f,s,_d4,v.X+v.Width*0.49f,v.Y+v.Height*0.40f,v.Width*0.73f,v.Height*0.24f,_s,TextAlignment.CENTER);_e(f,s,v,_aT<=0?"BRAK BATERII":(_b3>0.0005?"LADUJE ":_b3<-0.0005?"POBOR ":"BILANS ")+_eZ(Math.Abs(_b3)),0.70f,0.13f,_s);
bool on=_u!=null&&!_u.Closed&&_u.IsWorking;_e(f,s,v,"PROJEKTOR "+(on?"ON":"OFF"),0.89f,0.11f,on?_bn:_w);}void _eO(int _aw){var p=_Q
as IMyTextSurfaceProvider;if(p==null||_aw<0||_aw>=p.SurfaceCount)return;var s=p.GetSurface(_aw);if(s==null)return;s.ContentType=ContentType.SCRIPT;s.Script="";
s.ScriptBackgroundColor=_aB;var v=new RectangleF((s.TextureSize-s.SurfaceSize)/2,s.SurfaceSize);using(var f=s.DrawFrame()){f.Add(new MySprite());_ac(f,v,0.5f,0.5f,1,1,_aB);
Color c=HudRadio?_V:_w;_cZ(f,v,1,0.18f,0.36f,0.31f,c);_aS(f,s,_c>=0?"B"+_c:"--",v.X+v.Width*0.63f,v.Y+v.Height*0.36f,v.Width*0.67f,v.Height*0.36f,_s,TextAlignment.CENTER);
string _bp=!HudRadio?"BRAK RADIA":_C==2?"SPAWA":_C==4?"W DOKU":_C<0?"STOP":_C==3?"WYCOFUJE":"PRACA";_e(f,s,v,_bp,0.79f,0.19f,c);
}}string _eY(string _ay){switch(_ay){case"SteelPlate":return"PLYTY STALOWE";case"InteriorPlate":return"PLYTY WEWNETRZNE";case"Construction":return"KOMP. KONSTRUKCYJNE";
case"SmallTube":return"MALE RURY";case"LargeTube":return"DUZE RURY";case"Motor":return"SILNIKI";case"Computer":return"KOMPUTERY";case"MetalGrid":return"SIATKI METALOWE";
case"Display":return"WYSWIETLACZE";case"PowerCell":return"OGNIWA ENERGII";case"SolarCell":return"OGNIWA SLONECZNE";case"BulletproofGlass":return"SZKLO PANCERNE";
}return _ay;}string _dY(string s){return s.Replace("ArmorBlock","Pancerz").Replace("ArmorSlope","Pancerz skos").Replace("LargeBlock","").Replace("SmallBlock","").Replace("Large","").Replace("Conveyor","Conveyor ");
}string _eX(double d){return d>=1000?(d/1000).ToString("0.00")+" km":d.ToString("0.0")+" m";}string _eZ(double p){return p>=1?p.ToString("0.00")+" MW":(p*1000).ToString("0")+" kW";
}void _ac(MySpriteDrawFrame f,RectangleF v,float x,float y,float w,float h,Color c){f.Add(new MySprite(SpriteType.TEXTURE,"SquareSimple",new Vector2(v.X+v.Width*x,v.Y+v.Height*y),new
Vector2(v.Width*w,v.Height*h),c));}void _c2(MySpriteDrawFrame f,RectangleF v,float x,float y,float w,float h,float _e0,Color c){x=v.X+v.Width*x;y=v.Y+v.Height*y;
w*=v.Width;h*=v.Height;float r=Math.Min(v.Height*_e0,Math.Min(w,h)/2);if(w>2*r)_t(f,"SquareSimple",x,y,w-2*r,h,c);if(h>2*r)_t(f,"SquareSimple",x,y,w,h-2*r,c);
for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2)_t(f,"Circle",x+a*(w/2-r),y+b*(h/2-r),2*r,2*r,c);}void _e(MySpriteDrawFrame f,IMyTextSurface s,RectangleF v,string
_g,float y,float _e1,Color c,bool _c4=false){_aS(f,s,_g,v.X+v.Width*(_c4?0.13f:0.5f),v.Y+v.Height*y,v.Width*(_c4?0.70f:0.92f),v.Height*_e1,c,_c4?TextAlignment.LEFT:TextAlignment.CENTER);
}void _aS(MySpriteDrawFrame f,IMyTextSurface s,string _g,float x,float y,float w,float h,Color c,TextAlignment _e2){Vector2 _aC=s.MeasureStringInPixels(new
StringBuilder(_g),"White",1);if(_aC.X<=0||_aC.Y<=0||w<=0||h<=0)return;float _d5=Math.Min(w/_aC.X,h/_aC.Y);f.Add(new MySprite(SpriteType.TEXT,_g,new Vector2(x,y-_aC.Y*_d5/2),null,c,"White",_e2,_d5));
}void _t(MySpriteDrawFrame f,string _e3,float x,float y,float w,float h,Color c,float _e4=0){f.Add(new MySprite(SpriteType.TEXTURE,_e3,new Vector2(x,y),new
Vector2(w,h),c,null,TextAlignment.CENTER,_e4));}void _cZ(MySpriteDrawFrame f,RectangleF v,int _bq,float cx,float cy,float _aC,Color c){float x=v.X+v.Width*cx,y=v.Y+v.Height*cy,d=Math.Min(v.Width,v.Height)*_aC;
if(_bq==0||_bq==3){int n=_bq==0?3:2;for(int a=0;a<n;a++)for(int b=0;b<n;b++)_t(f,"SquareSimple",x+(a-(n-1)*0.5f)*d/n,y+(b-(n-1)*0.5f)*d/n,d/n*0.72f,d/n*0.72f,c);
}else if(_bq==1){_t(f,"SquareSimple",x,y,d*0.22f,d*0.85f,c,0.65f);_t(f,"CircleHollow",x+d*0.25f,y-d*0.32f,d*0.45f,d*0.45f,c);_t(f,"SquareSimple",x-d*0.25f,y+d*0.32f,d*0.4f,d*0.24f,c,0.65f);
}else if(_bq==2){_t(f,"CircleHollow",x,y,d*0.75f,d*0.75f,c);_t(f,"SquareSimple",x,y,d*0.18f,d*0.18f,c);for(int a=-1;a<=1;a+=2){_t(f,"SquareSimple",x+a*d*0.47f,y,d*0.25f,d*0.09f,c);
_t(f,"SquareSimple",x,y+a*d*0.47f,d*0.09f,d*0.25f,c);}}else{_t(f,"SquareSimple",x,y,d,d*0.65f,c);_t(f,"SquareSimple",x,y,d*0.78f,d*0.43f,_aB);_t(f,"SquareSimple",x+d*0.57f,y,d*0.14f,d*0.28f,c);
_t(f,"SquareSimple",x-d*0.12f,y,d*0.5f,d*0.28f,c);}}int _cn,_co,_T;_b Look(_o b){_b _bp=_er(b);b.Skipped=SkipMissingAssemblers
&&b.K.Type=="Assembler"&&_bp!=_b.Done&&_bp!=_b.Unfinished;return _bp;}void _do(int i){_i.Remove(i);_at.Remove(i);bool _d6=_J.Remove(i);
for(int d=0;d<6;d++)_d6|=_ag.Remove(i*6+d);if(_c==i){_c=-1;_bv=-1;}if(_n==i)_n=-1;if(_S==i)_S=-1;if(_h==i||_k==i||_ab==i)
_Z();if(_d6)Save();}bool _e5(_o _b4,_o _b5){int a;for(int d=0;d<6;d++){a=d/2;int r=(a+1)%3,u=(a+2)%3;Vector3I lo=Vector3I.Max(_b4.Min,_b5.Min),
hi=Vector3I.Min(_b4.Max,_b5.Max);int _bc=(d%2==0?_b4.Max[a]+1:_b4.Min[a]-1);if(_bc<_b5.Min[a]||_bc>_b5.Max[a])continue;Vector3I v=Vector3I.Zero;
v[a]=_bc;for(v[r]=lo[r];v[r]<=hi[r];v[r]++)for(v[u]=lo[u];v[u]<=hi[u];v[u]++)if(_f.CubeExists(v)&&_f.GetCubeBlock(v)==null)return true;}return false;}bool
_cF(_o b){for(int j=0;j<b.Near.Length;j++){var _b6=_a[b.Near[j]];if(_b6.Skipped){if(_e5(b,_b6))return true;}else if(_b6.S!=_b.Missing
&&_b6.S!=_b.Wrong)return true;}return false;}const string _d8=@"WDL3|MAS_MobileBase v_1_0|Large|2319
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
