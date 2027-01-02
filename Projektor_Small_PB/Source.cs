// SEAI / PROJEKTOR SMALL 1.3.0 / MAS.Koparka / pa0l0s, MIT
// ------- CONFIG -------
const string Channel = "SpeedyWelder";
static readonly bool SkipMissingAssemblers = false;
const int BlocksPerRun = 40;
const int Clear = 2;
static readonly bool UseEmbeddedBlueprint = true;
const int ListRowsPerRun = 32;
const int CorridorCellsPerRun = 240;
// ----------------------
class _a6{public string Type,Sub;public int[]Part,Count;public int Critical;}class _t{public _a6 K;public Vector3I P,Lo,Hi;public Vector3I Pos,Min,Max;public
int[]Near;public _c S;public bool Skipped;public Vector3I Look,Front;public Vector3I Head,Up;public bool Start;public int Turn=-1;public Vector3I PlanCell,PlanDir;
public Vector3I Cell,Dir;}enum _c{Missing,There,Unfinished,Done,Wrong}List<_t>_a=new List<_t>();List<_a6>_cR=new List<_a6>();string[]_a7=new string[0];
string _a8="",_dQ="";bool _dR;int _cS;Dictionary<Vector3I,int>_bv=new Dictionary<Vector3I,int>();List<IMyProjector>_cT=new List<IMyProjector>();
IMyProjector _y;IMyCubeGrid _e;Vector3I _z,_C;Vector3I _cU,_bw,_cV;string _v="";int _f,_b3;int _m=-1,_dS;int _bx,_by,
_cW,_cX,_Y;bool _D;bool _I,_b4;List<int>_k=new List<int>();List<int>_ai=new List<int>();int _aj;int _n=-1,_ae,_a9,_dT;
Vector3I _dU,_dV;string _ba="",_b5="";static Vector3I[]_w={new Vector3I(1,0,0),new Vector3I(-1,0,0),new Vector3I(0,1,0),new Vector3I(0,
-1,0),new Vector3I(0,0,1),new Vector3I(0,0,-1)};static string[]_dW={"Right","Left","Up","Down","Backward","Forward"};IMyBroadcastListener _cY;double _d,_aM
=-99,_b6=-99,_cZ=-99;int _b=-1,_av=-1;int _aN;long _ak;double _c0,_dX=-99;const double _e1=60;Vector3I _aO,_al;string _bz="";
HashSet<int>_u=new HashSet<int>();HashSet<int>_aw=new HashSet<int>();Dictionary<string,int>_b7=new Dictionary<string,int>();public Program(){Runtime.UpdateFrequency
=UpdateFrequency.Update10;_cY=IGC.RegisterBroadcastListener(Channel+".weld");_c1=IGC.RegisterBroadcastListener(Channel+".pose2");_b8=(UseEmbeddedBlueprint
?_e2:_e3(Me.CustomData)).Split('\n');}void _dY(string s,HashSet<int>to,int _e4){var f=s.Split(',');int k;for(int i=0;i<f.Length;i++)if(int.TryParse(f[i],
out k)&&k>=0&&k<_a.Count*_e4)to.Add(k);}public void Save(){if(_bb)return;Storage="SEAI2R|"+_a8+_a.Count+"|"+string.Join(",",_u)+"|"+string.Join(",",
_aw)+"|"+_aN+"|"+_ak+"|"+_am;}public void Main(string _b9,UpdateType _fY){_d+=Runtime.TimeSinceLastRun.TotalSeconds;if((_b9??"").Trim().Equals("gps",
StringComparison.OrdinalIgnoreCase))_ca=true;if(_b9!=null&&_b9.Trim().ToLower()=="reset"){_bc();_u.Clear();_aw.Clear();_b=_n
=-1;_J();_Z=-1;_g=_o=-1;_aa.Clear();_m=-1;Save();}if(_bb){_e5();_c2();Echo("STACJA KOPARKA 1.3.0 / WCZYTUJE MAS.Koparka "
+_a.Count+"/291");return;}_e6();_v=_dQ;if(_v.Length==0)_v=_e7();_e8();if(_v.Length==0){if(_N>=0){_e9();_c2();
Echo("STACJA KOPARKA 1.3.0 / USTAWIAM LISTE "+Math.Max(0,_N)+"/"+_a.Count);return;}if(_m>=0&&_m<_a.Count)_fa();else if(_m<0){_ax.Clear();
_m=0;_bx=_by=_cW=_cX=_c3=_c4=0;_dS=_y.RemainingBlocks;}else if(_m==_a.Count){Compare();_m++;}else if(_m
==_a.Count+1){if(_I||_by==0)Sort();else _k.Clear();_m=-1;}if(_O>=0)_fb();_fc();_fd();if(_an>=_ao.Count
&&!_af&&_D&&(_I||_b4))_fe();_ff();_fg();}else{_m=-1;_D=_I=false;_Y=0;_n=-1;}if(_d-_dZ>=1||_v!=_d0||!string.IsNullOrWhiteSpace(_b9))
{_dZ=_d;_d0=_v;_fh();}_c2();Echo(_d1);Echo("\nCzas "+Runtime.LastRunTimeMs.ToString("0.00")+" ms, instr. "+Runtime.CurrentInstructionCount);
Runtime.UpdateFrequency=_d-_aM>90&&(_D||_v.Length>0)?UpdateFrequency.Update100:UpdateFrequency.Update10;}double _dZ=-99;string _d1="",_d0="";
Vector3I _d2(string s,int i){int d=_cb?s[i]-'0':Array.IndexOf(_dW,s.Split(' ')[i]);if(d<0||d>5)throw new Exception("orientacja");return _w[d];}Vector3I
_cc(string s){var a=_d3(s);return new Vector3I(a[0],a[1],a[2]);}int[]_d3(string s){if(s.Length==0)return new int[0];var f=s.Split(',');var a=new int[f.Length];
for(int i=0;i<a.Length;i++)a[i]=int.Parse(f[i]);return a;}List<IMyMotorStator>_cd=new List<IMyMotorStator>();double _d4;bool _d5(IMyCubeGrid _ce)
{if(_ce==null||_ce.GridSizeEnum!=VRage.Game.MyCubeSize.Small)return false;var _c5=Me.CubeGrid;if(_ce==_c5)return true;if(_c5.GridSizeEnum!=VRage.Game.MyCubeSize.Large)
return false;for(int i=0;i<_cd.Count;i++){var r=_cd[i];if(r!=null&&!r.Closed&&r.CubeGrid==_c5&&r.IsAttached&&r.TopGrid==_ce)return true;}return false;}void
_c6(){if(_bz.Length!=0){string[]f=_bz.Split('|');f[3]="0";f[4]="ZMIANA PROJEKCJI";f[7]=f[8]="";f[11]="1";IGC.SendBroadcastMessage(Channel+".job",new
MyTuple<MatrixD,string>(_bA,string.Join("|",f)));_bz="";_b6=-99;}_af=true;_bB=false;_y=null;_e=null;_cf=
false;_b=_n=_av=_N=_m=_O=-1;_D=_I=false;_Y=0;_J();}string _e7(){if(_dR)return"WYMAGANY PLAN SMALL";
bool _d6=Me.CubeGrid.GridSizeEnum==VRage.Game.MyCubeSize.Large;if(_y==null&&_d>=_d4){_d4=_d+3;_cd.Clear();if(_d6)GridTerminalSystem.GetBlocksOfType(_cd,
r=>r!=null&&!r.Closed&&r.CubeGrid==Me.CubeGrid);GridTerminalSystem.GetBlocksOfType(_cT,b=>b!=null&&!b.Closed&&_d5(b.CubeGrid));}IMyProjector p=null,_bd
=null;for(int i=0;i<_cT.Count;i++){var q=_cT[i];if(q==null||q.Closed||!_d5(q.CubeGrid))continue;if(!q.CustomName.Contains("[SEAI] KOPARKA")&&!q.CustomName.Contains("[SEAI] PEGASUS"))
continue;_bd=q;if(!q.IsFunctional||!q.IsWorking||!q.IsProjecting||q.TotalBlocks!=_a.Count)continue;if(p!=null&&p!=q){if(_y!=null)_c6();return"DWA PROJEKTORY KOPARKI / ZOSTAW JEDEN";
}p=q;}if(p==null){if(_y!=null)_c6();if(_bd==null)return _d6?"BRAK [SEAI] KOPARKA NA MALEJ GLOWICY ROTORA":"BRAK [SEAI] KOPARKA NA TYM GRIDZIE";
if(!_bd.IsFunctional||!_bd.IsWorking)return"projektor uszkodzony, wylaczony albo bez pradu";if(!_bd.IsProjecting)return"wczytaj "+_a8+" do malego projektora";return
"projektor ma "+_bd.TotalBlocks+" blokow, lista "+_a.Count+": to nie ten sam blueprint";}if(p==_y&&p.CubeGrid==_e&&p.ProjectionOffset==_cU&&p.ProjectionRotation
==_bw&&p.Position==_cV)return"";if(_y!=null)_c6();_y=p;_e=p.CubeGrid;_cU=p.ProjectionOffset;_bw=p.ProjectionRotation;_cV=p.Position;_m=
-1;_D=_I=false;_Y=0;_fi();_cf=true;return"";}void _fi(){_ao.Clear();_an=0;_ax.Clear();_h=null;_bB=
false;_af=true;_av=-1;var q=Quaternion.CreateFromYawPitchRoll(_bw.X*MathHelper.PiOver2,_bw.Y*MathHelper.PiOver2,_bw.Z*MathHelper.PiOver2);_ay
=Turn(q,new Vector3I(1,0,0));_az=Turn(q,new Vector3I(0,1,0));_aA=Turn(q,new Vector3I(0,0,1));_bC=_cV-Axes(_cU);_cg=new Vector3I(int.MaxValue);
_ch=new Vector3I(int.MinValue);_bv.Clear();_N=0;_b=_n=-1;_J();_Z=_g=-1;_O=-1;_k.Clear();_ai.Clear();
_ci=0;_be=-1;_o=-1;_cj=false;_aa.Clear();_aP=null;_fj();}void _e9(){for(int n=0;n<24&&Budget&&_N<_a.Count;
n++,_N++){int i=_N;var b=_a[i];b.Pos=_bC+_ay*b.P.X+_az*b.P.Y+_aA*b.P.Z;Vector3I a=_bC+_ay*b.Lo.X+_az*b.Lo.Y
+_aA*b.Lo.Z,c=_bC+_ay*b.Hi.X+_az*b.Hi.Y+_aA*b.Hi.Z;b.Min=Vector3I.Min(a,c);b.Max=Vector3I.Max(a,c);b.S=_c.Missing;b.Start=false;b.Front=_ay
*b.Look.X+_az*b.Look.Y+_aA*b.Look.Z;b.Up=_ay*b.Head.X+_az*b.Head.Y+_aA*b.Head.Z;b.Cell=_bC+_ay*b.PlanCell.X+_az*b.PlanCell.Y+_aA
*b.PlanCell.Z;b.Dir=_ay*b.PlanDir.X+_az*b.PlanDir.Y+_aA*b.PlanDir.Z;_cg=Vector3I.Min(_cg,b.Min);_ch=Vector3I.Max(_ch,b.Max);Vector3I
v;for(v.X=b.Min.X;v.X<=b.Max.X;v.X++)for(v.Y=b.Min.Y;v.Y<=b.Max.Y;v.Y++)for(v.Z=b.Min.Z;v.Z<=b.Max.Z;v.Z++){_bv[v]=i;_fk(v,i);}}if(_N<_a.Count)
return;_z=_cg;_C=_ch;Vector3I s=_C-_z;_f=s.X>=s.Y&&s.X>=s.Z?0:s.Y>=s.Z?1:2;_b3=int.MinValue;_N=-1;if(_cf)
{_cf=false;_fl();}}Vector3I Turn(Quaternion q,Vector3I v){return Axes(Vector3I.Round(Vector3.Transform((Vector3)v,q)));}Vector3I Axes(Vector3I
v){var o=_y.Orientation;return-Base6Directions.GetIntVector(o.Left)*v.X+Base6Directions.GetIntVector(o.Up)*v.Y-Base6Directions.GetIntVector(o.Forward)*v.Z;}void
_fl(){if(_y.GetProperty("KeepProjection")!=null)_y.SetValueBool("KeepProjection",true);}void _fa(){for(int n=0;n<BlocksPerRun&&Budget&&_m<_a.Count;
n++,_m++){var b=_a[_m];_c _ck=b.S;b.S=Look(b);if(b.S!=_ck)_c7(_m);_c8(_m);if(_D&&!_ap(b)&&_ck==_c.Missing&&b.S==_c.There
&&_d-_cZ<10&&_u.Add(_m))Save();if(!_D)b.Start=_fm(b);if(b.Skipped){_c3++;if(b.S==_c.Missing||b.S==_c.Wrong)_c4++;}if(b.S==_c.Missing)
_bx++;else if(b.S==_c.Wrong){_bx++;if(!b.Skipped)_cX++;}else{_by++;if(b.S==_c.Unfinished)_cW++;}}}_c _fn(_t b){if(!_e.CubeExists(b.Pos))
{Vector3I v;for(v.X=b.Min.X;v.X<=b.Max.X;v.X++)for(v.Y=b.Min.Y;v.Y<=b.Max.Y;v.Y++)for(v.Z=b.Min.Z;v.Z<=b.Max.Z;v.Z++)if(_e.CubeExists(v))return _c.Wrong;return
_c.Missing;}var s=_e.GetCubeBlock(b.Pos);if(s==null)return b.K.Type=="Assembler"?_c.Wrong:_c.There;var _c9=s.FatBlock;if(_c9==null||_c9.Min!=b.Min||_c9.Max!=b.Max
||s.BlockDefinition.TypeIdString!="MyObjectBuilder_"+b.K.Type||(s.BlockDefinition.SubtypeName??"")!=b.K.Sub)return _c.Wrong;return s.IsFullIntegrity?_c.Done:_c.Unfinished;
}bool _fm(_t b){Vector3I v;for(v.X=b.Min.X;v.X<=b.Max.X;v.X++)for(v.Y=b.Min.Y;v.Y<=b.Max.Y;v.Y++)for(v.Z=b.Min.Z;v.Z<=b.Max.Z;v.Z++)for(int d=0;d<6;d++)
{Vector3I c=v+_w[d];if(!_bv.ContainsKey(c)&&_e.CubeExists(c)&&_e.GetCubeBlock(c)==null)return true;}return false;}void Compare(){_aQ=_bx
-_c4;_aB=_c3;_aR=_cW;_D=true;_b4=_by==0;if(_b3==int.MinValue)for(int i=0;i<_a.Count;i++)
if(_a[i].Start){_b3=_a[i].Min[_f];break;}int _bD=_y.RemainingBlocks;if(_bD!=_dS)return;if(_bD==_bx){_Y=0;_I=_by>0;}else
if(++_Y>2)_I=false;}IMyBroadcastListener _c1;Vector3D _d7;double _cl=-99;int _E=-1,_da=-1;long _am;bool PoseFresh{
get{return _ak!=0&&_E>=0&&_d-_cl<3;}}void _e6(){for(int n=0;n<24&&_c1.HasPendingMessage;n++){var m=_c1.AcceptMessage();if(!(m.Data is MyTuple<long,long,int,int,Vector3D>))
continue;var d=(MyTuple<long,long,int,int,Vector3D>)m.Data;if(d.Item1!=0&&d.Item1!=Me.EntityId||d.Item2<=0||!d.Item5.IsValid())continue;if(d.Item4<0&&m.Source!=_ak)
continue;if(m.Source!=_ak){if(_ak!=0&&_d-_c0<_e1)continue;_ak=m.Source;_am=0;_b=_n=-1;_J();_g=-1;}if(d.Item2<_am||
d.Item2==_am&&d.Item3<=_da)continue;if(d.Item2!=_am){_am=d.Item2;_aN=-1;_da=-1;_b=_n=-1;_J();_g
=_o=-1;_Z=-1;if(_D)Sort();}_da=d.Item3;_E=d.Item4;_d7=d.Item5;_cl=_c0=_aM=_d;}}void _e8(){for(int n=0;
n<24&&_cY.HasPendingMessage;n++){var m=_cY.AcceptMessage();if(!(m.Data is MyTuple<long,long,int,int,int,MyTuple<Vector3I,Vector3I>>))continue;var d=(MyTuple<long,long,int,int,int,MyTuple<Vector3I,Vector3I>>)m.Data;
if(m.Source!=_ak||d.Item1!=Me.EntityId||d.Item2!=_am||_d-_cl>5)continue;int _P=d.Item4,_aS=d.Item5;if(_aS==1&&_P==_b&&_P>=0&&d.Item6.Item1==
_aO&&d.Item6.Item2==_al&&d.Item3==_aN)_cZ=_dX=_aM=_d;if(d.Item3<=_aN)continue;if(_aS==9){_bc();_aN=d.Item3;_u.Clear();
_aw.Clear();_b=_n=-1;_J();_Z=_g=_o=-1;_aa.Clear();_m=-1;Save();continue;}if(_aS==10)continue;if(_aS
<1||_aS>3||_P!=_b||_P<0||d.Item6.Item1!=_aO||d.Item6.Item2!=_al)continue;_aN=d.Item3;_c0=_aM=_d;if(_aS==1){_av=_P;_cZ=_dX
=_d;_u.Add(_P);}else{_av=-1;_fo(_aO);_a[_P].S=Look(_a[_P]);_c7(_P);if(_aS==2){_u.Remove(_P);_Z=-1;
}else{int _d8=Array.IndexOf(_w,_al);if(_d8>=0)_aw.Add(_P*6+_d8);_Z=_P;}_b=_n=-1;_J();_g=-1;Sort();}Save();}}bool Busy
{get{return _b>=0&&_av==_b&&_d-_aM<10;}}void _ff(){if(!_af&&_an>=_ao.Count&&_b<0&&_n>=0&&PoseFresh&&(_E==0||_E
==4)){_aT=_d9;_b=_n;_aO=_dU;_al=_dV;_n=-1;}if(_d-_b6<0.3)return;if(_b>=0&&(!_db(_b)||!_fp())){_Z=_b;
_b=_n=_av=-1;_J();_ax.Clear();_m=-1;}if(_b>=0){_a[_b].S=Look(_a[_b]);if(_a[_b].Skipped)_ea(_b);}
var sb=new StringBuilder("W2S|");int _bD=_aQ;bool _fq=_aR>0||_u.Count>0;sb.Append(_bD).Append('|').Append(_a.Count-_aB).Append('|').Append(_D
&&_I&&_bD==0&&!_fq?1:0).Append('|');sb.Append(_Y>2?"lista nie pasuje do projektora":!_D||!_I&&!_b4?"stacja sprawdza bloki":_ae>0?_eb()
+": "+_ba:"").Append('|');Vector3I lo=_e.Min,hi=_e.Max;_bf(sb,lo).Append(',');_bf(sb,hi).Append('|');_bf(sb,Vector3I.Min(lo,_z)).Append(',');_bf(sb,
Vector3I.Max(hi,_C)).Append('|');if(_b>=0){var b=_a[_b];var _cm=b.S==_c.Unfinished?_e.GetCubeBlock(b.Pos):null;sb.Append(_b).Append(';');_bf(sb,
_aO).Append(';');_bf(sb,_al).Append(';').Append((int)b.S).Append(';');sb.Append(_cm!=null?(int)(_cm.BuildLevelRatio*1000):0).Append(';').Append(_ag(b)).Append(';');
if(_cm==null)_ec(sb,b);else{_b7.Clear();_cm.GetMissingComponents(_b7);bool _ed=true;for(int i=0;i<b.K.Part.Length;i++){int n;string c=_a7[b.K.Part[i]];
if(!_b7.TryGetValue(c,out n)||n<=0)continue;sb.Append(_ed?"":",").Append(c).Append('*').Append(n);_ed=false;_b7.Remove(c);}}if(_dc(b)>0)sb.Append(';').Append(_dc(b));
}sb.Append('|');for(int i=0,n=0;i<_ai.Count&&n<48;i++)if(_ai[i]!=_b&&_aC(_ai[i])&&_a[_ai[i]].S==_c.Missing&&!_a[_ai[i]].Skipped){if(n++
>0)sb.Append(';');_ec(sb,_a[_ai[i]]);}sb.Append('|').Append(_ak).Append('|').Append(_am).Append('|').Append(_af?1:0);_fr(sb);string
t=sb.ToString();if(t==_bz&&_d-_b6<1)return;_bz=t;_b6=_d;IGC.SendBroadcastMessage(Channel+".job",new MyTuple<MatrixD,string>(_e.WorldMatrix,t));}static
StringBuilder _bf(StringBuilder sb,Vector3I v){return sb.Append(v.X).Append(',').Append(v.Y).Append(',').Append(v.Z);}void _ec(StringBuilder sb,_t b){for(int
i=0;i<b.K.Part.Length;i++)sb.Append(i==0?"":",").Append(_a7[b.K.Part[i]]).Append('*').Append(b.K.Count[i]);}bool _dd(int i){if(_a[i].Skipped)return false;
var s=_a[i].S;return s==_c.Unfinished||s==_c.There&&!_ap(_a[i])&&_u.Contains(i);}int _O=-1,_ci;int _be=-1,_de;int _cn,
_co,_Q,_cp=-1,_cq=-1;double[]_aP;int _df;bool _cj;string _bg="";List<int>_R=new List<int>(),_dg=new
List<int>();HashSet<int>_aa=new HashSet<int>();Queue<int>_bh=new Queue<int>();int[]_aD;int _bE,_o=-1;Dictionary<int,string>
_A=new Dictionary<int,string>();Dictionary<int,Vector3I>_bi=new Dictionary<int,Vector3I>();int _bF,_dh=-1,_bG=-1;
bool _bj;double _di;void _bc(){_A.Clear();_bi.Clear();_bF=_S;_bj=false;_bG=-1;
_aj=0;_ae=0;_ba="";_bg="";}void _fs(){if(_bF!=_S||_bj&&_d>=_di){_bc();_aa.Clear();
}}void _dj(int i,string _bk){if(!_aq(i))return;if(_A.Count==0){_bF=_S;_bG=i;}_A[i]=_bk;if(_g==i&&
_bH&&_K<0)_bi[i]=_ee;}void _dk(string _bk){_dj(_o,_bk);foreach(int i in _bl)_dj(i,"zalezne dojscie");
_o=-1;}string _ef(){var sb=new StringBuilder();int n=0;foreach(var _aE in _A){if(!_aq(_aE.Key))continue;var b=_a[_aE.Key];
if(n++>=3){sb.Append(" ...");break;}if(sb.Length>0)sb.Append("; ");sb.Append('#').Append(_aE.Key).Append(" L").Append(_bm(_aE.Key)+1).Append(' ').Append(_ag(b)).Append(" [").Append(b.Pos.X).Append(',').Append(b.Pos.Y).Append(',').Append(b.Pos.Z)
.Append("] ").Append(_aE.Value);}return sb.ToString();}bool _aq(int i){return i>=0&&i<_a.Count&&!_a[i].Skipped&&(_a[i].S==_c.Missing||_dd(i));
}bool _eg(int i){var s=_a[i].S;return!_a[i].Skipped&&s!=_c.Missing&&s!=_c.Wrong;}bool _ap(_t b){return b.K.Type=="CubeBlock"&&b.K.Sub.IndexOf("Armor",
StringComparison.OrdinalIgnoreCase)>=0;}void _c8(int i){var b=_a[i];if(b.Skipped){_ea(i);return;}if(b.S!=_c.Done&&!(b.S==_c.There&&_ap(b)))
return;_A.Remove(i);_bi.Remove(i);if(i!=_b&&_u.Remove(i))Save();}void _ft(){if(_ci!=0)return;int _bI=_b3;if
(_bI==int.MinValue){_bI=_z[_f];for(int i=0;i<_a.Count;i++)if(_eg(i)){_bI=_a[i].Min[_f];break;}}_ci=_bI-_z[_f]<=
_C[_f]-_bI?1:-1;}int _bm(int i){var b=_a[i];return _ci>=0?b.Min[_f]-_z[_f]:_C[_f]-b.Max[_f];}bool _aU(int
i){return _aq(i)&&_a[i].S==_c.Missing&&!_a[i].Start&&!_dl(_a[i]);}bool _fu(int i){if(!UseEmbeddedBlueprint)return false;switch(i){case 117:
return _aU(17)||_aU(60);case 267:return _aU(58)||_aU(290);case 275:return _aU(288);case 276:return _aU(287);case 277:return
_aU(289);}return false;}bool _db(int i){return _Q==0||!_ap(_a[i])||_fu(i)||i==_b&&_eg(i);}bool _aC(int i){return _aq(i)
&&_db(i);}int _eh(int i){return!_ap(_a[i])?0:_Q>0?2:1;}double _fv(int i){var b=_a[i];int a=(_f+1)%3,c=(_f+2)%3;double x=((double)b.Min[a]+b.Max[a]-_z[a]-_C[a])/Math.Max(1,_C[a]-_z[a]+1);
double y=((double)b.Min[c]+b.Max[c]-_z[c]-_C[c])/Math.Max(1,_C[c]-_z[c]+1);double z=((double)b.Min[_f]+b.Max[_f]-_z[_f]-_C[_f])/Math.Max(1,_C[_f]-_z[_f]+1);
string _ab=b.K.Type;int _fw=_ap(b)?3:_ab=="Conveyor"||_ab=="ConveyorConnector"||_ab=="ConveyorSorter"||_ab=="Reactor"||_ab=="CargoContainer"||_ab=="Cockpit"
?0:_ab=="Thrust"||_ab=="Drill"||_ab=="ReflectorLight"||_ab=="TextPanel"||_ab=="CameraBlock"?2:1;return _fw*10.0+x*x+y*y+z*z*.25+_bm(i)*.0001;}void Sort()
{if(_O>=0){_cj=true;return;}_ft();if(_aP==null||_aP.Length!=_a.Count){_aP=new double[_a.Count];_df=0;}_O=0;
_cn=_co=0;_cq=-1;_R.Clear();_dg.Clear();}void _ei(List<int>_q,int i){double _ej=_aP[i];int lo=0,hi=_q.Count;while(lo<hi)
{int _x=(lo+hi)/2,_ek=_q[_x];double r=_aP[_ek];if(r<_ej||r==_ej&&_ek<i)lo=_x+1;else hi=_x;}_q.Insert(lo,i);}void _fb(){for(int n=0;n<96&&
Budget&&_O<_a.Count;n++,_O++){int i=_O;if(i>=_df){_aP[i]=_fv(i);_df=i+1;}_c8(i);if(!_aq(i))continue;
if(!_ap(_a[i])){_co++;if(_cq<0)_cq=i;}if(_a[i].S==_c.Missing)_ei(_dg,i);if(_a[i].Start||_dl(_a[i])||_dd(i))
{_ei(_R,i);_cn++;}}if(_O<_a.Count)return;bool _aF=_dh!=_S||_Q!=_co;_Q=_co;
_cp=_cq;if(_Q>0){int _bJ=0;for(int j=0;j<_R.Count;j++)if(_db(_R[j]))_R[_bJ++]=_R[j];if(_bJ<_R.Count)
_R.RemoveRange(_bJ,_R.Count-_bJ);_cn=_bJ;}_aF=_aF||_k.Count!=_R.Count;for(int j=0;!_aF&&j<_k.Count;j++)if(_k[j]!=_R[j])
_aF=true;if(_aF){_dh=_S;_k.Clear();_k.AddRange(_R);_bc();_a9=0;_b5="";if(_b<0&&_n<0){_be=_k.Count>0?_bm(_k[0]):-1;
if(_k.Count>0)_de=_eh(_k[0]);}}_ai.Clear();_ai.AddRange(_dg);_dT=_cn;_O=-1;if(_o<0&&_g<0)
_aa.Clear();if(_cj){_cj=false;Sort();}}void _cr(int _F){_o=_F;_bh.Clear();if(_aD==null||_aD.Length!=_a.Count)
_aD=new int[_a.Count];if(++_bE==int.MaxValue){Array.Clear(_aD,0,_aD.Length);_bE=1;}_aD[_F]=_bE;
_bh.Enqueue(_F);}int _fx(){for(int n=0;n<96&&Budget&&_bh.Count>0;n++){int i=_bh.Dequeue();var b=_a[i];if(!_aC(i)
||_aa.Contains(i)||_A.ContainsKey(i))continue;if(_dd(i)||b.Start||_dl(b))return i;for(int j=0;j<b.Near.Length;j++){int k=b.Near[j];if(_aD[k]==_bE
||_a[k].Skipped||_a[k].S==_c.Wrong||_aa.Contains(k))continue;_aD[k]=_bE;_bh.Enqueue(k);}}return _bh.Count>0
?-2:-1;}string _eb(){if(_be<0)return _O>=0?"UKLADAM KOLEJKE WARSTW":"";return"WARSTWA "+(_be+1)+"/"+(_C[_f]-_z[_f]+1)+" / "+(_de==2?"PODPORA WNETRZA":_Q>0?"WNETRZE / ZOSTALO "+_Q:"PANCERZ OD SRODKA")
+(_bg.Length>0?" / "+_bg:"");}int Checking{get{return _T>=0?_T:_g>=0?_g:_o;}}string _el(){if(!PoseFresh)
return _E<0&&_d-_cl<3?"DRON STOP":"CZEKAM NA DRONA";if(_E!=0&&_E!=4)return"DRON W MANEWRZE";if(_an<_ao.Count)return"SKAN PO SPAWANIU";
if(_bj&&_ae>0)return _bG<0?"BRAK PODPORY":"BRAK DOJŚCIA #"+_bG;int i=Checking;if(i>=0)return"SPRAWDZAM #"+i+" "+_em(_a[i].K);if(_k.Count>0)
return"DOJŚCIA "+Math.Min(_aj,_k.Count)+" / "+_k.Count;return"SKAN PODPÓR";}string _fy(){var s=_el();if(_T>=0)s+=" / "+_ar+" z "+_bn.Count;
if(_bj&&_ae>0)s+=" / "+_ba+" / ponowie za "+Math.Max(0,(int)Math.Ceiling(_di-_d))+" s";return s;}void _fz(){_bj=true;_di=_d+15;
_ae=_A.Count;if(_ae==0&&_aQ>0&&!_b4){_ae=1;_bG=-1;_ba=_cp>=0?"wnetrze #"+_cp+" "+_ag(_a[_cp])+" bez podpory":"brak bloku z podpora";
}else _ba=_ef();if(_ae>0)_bg="SPRAWDZONO DOJSCIA "+_aj+"/"+_k.Count;}void _fe(){if(_b>=0||_n>=0||!PoseFresh||_E!=0&&_E!=4)
return;if(_T>=0&&_en!=_S){int _F=_o;_J();if(_aq(_F))_cr(_F);return;}if(_T>=0)
{int _bK=_fA();if(_bK==-2)return;int _G=_T;_T=_aV=_K=_g=-1;_aW=false;if(_bK>=0){
_aa.Add(_G);_bl.Add(_G);_bg="NAJPIERW DOJSCIE DO "+_ag(_a[_bK]);if(_bl.Contains(_bK)){_dk("zalezne dojscia");
_a9++;_b5="zalezne dojscia";return;}_cr(_bK);return;}_eo(_G,_ep,_eq);return;}if(_g<0){if(_o<0)
{if(_O>=0&&(_dh!=_S||_k.Count==0))return;_fs();if(_bj)return;_bl.Clear();_aa.Clear();int
_F=_Z;_Z=-1;if(!_aC(_F)||_A.ContainsKey(_F)){int n=0;while(_aj<_k.Count&&(!_aC(_k[_aj])||_A.ContainsKey(_k[_aj]))
&&n++<96&&Budget)_aj++;if(_aj>=_k.Count){_fz();return;}if(n>=96||!Budget)return;_F=_k[_aj++];}_a[_F].S=Look(_a[_F]);if(!_aC(_F))
{Sort();return;}_cr(_F);}int i=_fx();if(i==-2)return;if(i<0){_a9++;_b5=_ag(_a[_o])+" / brak polaczenia";_dk("brak dostepnej podpory");
return;}_a[i].S=Look(_a[i]);if(!_aC(i)){_o=-1;Sort();return;}_dm(i);}Vector3I c,d;int _H=_cs(out c,out d);if(_H==0)
return;if(_H>0){_er=_aG;if(_a[_g].S==_c.Missing)_fB(_g,c,d);else _eo(_g,c,d);}else{_a9++;
if(_a9<4)_b5+=(_a9>1?", ":"")+_ag(_a[_g]);_aa.Add(_g);string _bk=_aX.Count==0?"brak pozostalych stron":_h!=null
&&!_bH?"obrys stacji przy rotorze":"brak dojscia z 6 stron";if(_g!=_o){_dj(_g,_bk);_cr(_o);}
else _dk(_bk);_g=-1;}}void _eo(int _G,Vector3I _i,Vector3I _p){if(!_aC(_G)){_J();Sort();return;}_d9=_er;
_n=_G;_dU=_i;_dV=_p;_g=-1;_be=_bm(_G);_de=_eh(_G);_A.Remove(_G);_bi.Remove(_G);
_bg=_n!=_o?"PODPORA DLA "+_ag(_a[_o]):_bl.Count>0?"ZACHOWUJE DOJSCIE DO WNETRZA":"";_o=-1;_ae=0;_ba="";
}static double _U(Vector3D p,int k){return k==0?p.X:k==1?p.Y:p.Z;}class _es{public Vector3D Center,Half;public MatrixD Axes;public Vector3D Local(Vector3D
p){return Vector3D.TransformNormal(p-Center,MatrixD.Transpose(Axes));}public Vector3D World(Vector3D p){return Center+Vector3D.TransformNormal(p,Axes);}public int
Face(Vector3D p){int k=0;for(int i=1;i<3;i++)if(Math.Abs(_U(p,i))-_U(Half,i)>Math.Abs(_U(p,k))-_U(Half,k))k=i;return k;}public bool Cuts(Vector3D
p,Vector3D q,double _ct){double lo=0,hi=1;for(int i=0;i<3;i++){double h=_U(Half,i)+_ct,x=_U(p,i),d=_U(q,i)-x;if(Math.Abs(d)<1e-8){if(Math.Abs(x)>h)
return false;continue;}double a=(-h-x)/d,b=(h-x)/d;lo=Math.Max(lo,Math.Min(a,b));hi=Math.Min(hi,Math.Max(a,b));if(hi<lo)return false;}return true;}}_es _h;
int _aG,_er,_d9,_aT;void _fC(){var g=Me.CubeGrid;if(g==_e){_h=null;return;}MatrixD m=g.WorldMatrix;Vector3D _et=((Vector3D)g.Max-(Vector3D)g.Min+Vector3D.One)*(g.GridSize*.5);
Vector3D _bL=Vector3D.Transform(((Vector3D)g.Max+(Vector3D)g.Min)*(g.GridSize*.5),m);if(_h!=null&&(Vector3D.DistanceSquared(_bL,_h.Center)>.0025||
_et!=_h.Half||Vector3D.DistanceSquared(m.Up,_h.Axes.Up)>.000004||Vector3D.DistanceSquared(m.Forward,_h.Axes.Forward)>.000004)){_bB=false;
_J();_n=_b=_av=-1;_S++;_bc();Array.Clear(_as,0,_as.Length);_ax.Clear();}if(_h==null)_h=new
_es();_h.Center=_bL;_h.Half=_et;_h.Axes=m;}void _cu(StringBuilder sb,Vector3D v){var c=System.Globalization.CultureInfo.InvariantCulture;
sb.Append(',').Append(v.X.ToString("R",c)).Append(',').Append(v.Y.ToString("R",c)).Append(',').Append(v.Z.ToString("R",c));}void _fr(StringBuilder sb){sb.Append('|').Append(_b<0?0:_aT);
if(_h==null)return;_cu(sb,_h.Center);_cu(sb,_h.Half);_cu(sb,_h.Axes.Forward);_cu(sb,_h.Axes.Up);}bool _cv(Vector3I
_i,Vector3I _p){return _cv(_i,_p,0);}bool _cv(Vector3I _i,Vector3I _p,int _fD){if(_h==null)return true;var _bM=_e.WorldMatrix;
Vector3D v=Vector3D.TransformNormal((Vector3D)_p,_bM);Vector3D _aY=Vector3D.Transform(((Vector3D)_i+(Vector3D)_p*.5)*.5,_bM);Vector3D p=_h.Local(_aY),n=Vector3D.TransformNormal(v,MatrixD.Transpose(_h.Axes));
int a=_h.Face(p);double _dn=_U(p,a)>=0?1:-1;double _do=Math.Abs(_U(p,a))-_U(_h.Half,a);double _eu=_U(n,a)*_dn;if(_do<45
&&_eu<-.35)return false;if(!_h.Cuts(p+n*.5,p+n*65,2.0))return true;if(_fD==0||_eu<.99999||_do<-4)return false;if(_do>.30)return true;
var g=Me.CubeGrid;Vector3I lo=g.Min,hi=g.Max;for(int k=0;k<3;k++){double _bL=(lo[k]+hi[k])*.5+_U(p,k)/g.GridSize;double _ct=(k==a?.30:2.1)/g.GridSize+.5;
if(k!=a||_dn>0)lo[k]=Math.Max(lo[k],(int)Math.Ceiling(_bL-_ct));if(k!=a||_dn<0)hi[k]=Math.Min(hi[k],(int)Math.Floor(_bL+_ct));}Vector3I c;for(c.X=lo.X;c.X<=hi.X;
c.X++)for(c.Y=lo.Y;c.Y<=hi.Y;c.Y++)for(c.Z=lo.Z;c.Z<=hi.Z;c.Z++)if(g.CubeExists(c))return false;return true;}bool _fp(){int k=Array.IndexOf(_w,_al);
if(k<0||!_cv(_aO,_al,_aT))return false;Vector3I r=_w[(k+2)%6],u=_w[(k+4)%6];for(int z=3;z>_aT;z--){Vector3I c=_aO+_al*z;
for(int i=-Clear;i<=Clear;i++)for(int j=-Clear;j<=Clear;j++)if(_e.CubeExists(c+r*i+u*j)){if(z>2)return false;_aT=z;return true;}}return true;}class _dp
{public Vector3I Cell;public int Side,Shell;public double Distance;}List<_dp>_aX=new List<_dp>();int _g=-1,_aZ,_Z=-1;Vector3I
_aH,_dq,_dr;int _bN,_bO,_cw;bool _bo;bool _bH;Vector3I _ee;Dictionary<Vector3I,byte>_ax=new Dictionary<Vector3I,byte>();
bool Budget{get{return Runtime.CurrentInstructionCount<Runtime.MaxInstructionCount*0.65;}}void _dm(int i){_aG=0;_g=i;_aZ=
0;_bo=false;_aX.Clear();_bH=false;var b=_a[i];for(int d=0;d<6;d++){if(!_aW&&_aw.Contains(i*6+d)||_fE(b,_w[d]))
continue;if(_dc(b)>0){Vector3I _ev=_ew(b)?b.Front:b.Up;if(_w[d]==_ev)_ex(_ew(b)?b.Pos:(b.Min+b.Max)/2+_ev,d);continue;}Vector3I v;for(v.X=b.Min.X;
v.X<=b.Max.X;v.X++)for(v.Y=b.Min.Y;v.Y<=b.Max.Y;v.Y++)for(v.Z=b.Min.Z;v.Z<=b.Max.Z;v.Z++)if(v[d/2]==(d%2==0?b.Max:b.Min)[d/2])_ex(v,d);}_aX.Sort((a,b2)
=>{if(a.Shell!=b2.Shell)return a.Shell.CompareTo(b2.Shell);int _ey=a.Distance.CompareTo(b2.Distance);return _ey!=0?_ey:a.Side.CompareTo(b2.Side);});}void _ex(Vector3I
c,int d){Vector3D _aY=Vector3D.Transform(((Vector3D)c+(Vector3D)_w[d]*0.5)*_e.GridSize,_e.WorldMatrix);int _ez=0;if(_Q>0&&!_aW){for(int z=1;
z<=4;z++){int i;if(_bv.TryGetValue(c+_w[d]*z,out i)&&_ap(_a[i])&&_aq(i))_ez+=5-z;}}_aX.Add(new _dp{Cell=c,Side=d,Shell=_ez,Distance=Vector3D.DistanceSquared(_d7,_aY)
});}int _cs(out Vector3I _i,out Vector3I _p){return _cs(out _i,out _p,CorridorCellsPerRun);}int _cs(out Vector3I _i,out Vector3I
_p,int _fF){_i=_p=Vector3I.Zero;_cw=0;for(int _eA=0;_eA<4096&&_cw<_fF&&Budget;_eA++){if(_aZ>=_aX.Count){if(_aG>=2
||_aX.Count==0)return-1;_aG++;_aZ=0;_bo=false;}var a=_aX[_aZ];Vector3I f=_w[a.Side];if(_K>=0&&_ds(_a[_K],a.Cell+f*_aG,f))
{_aZ++;_bo=false;continue;}if(!_bo){if(!_cv(a.Cell,f,_aG)){_aZ++;continue;}_aH=a.Cell+f*(1+_aG);_dq=_w[(a.Side+2)%6];
_dr=_w[(a.Side+4)%6];_bN=_bO=-Clear;_bo=true;}byte _cx;int _eB=1<<a.Side;int _bp=a.Side/2;if((a.Side%2==0?_aH[_bp]>_e.Max[_bp]:_aH[_bp]<_e.Min[_bp])
||_ax.TryGetValue(_aH,out _cx)&&(_cx&_eB)!=0){for(Vector3I c=a.Cell+f*(1+_aG);c!=_aH;c+=f){_ax.TryGetValue(c,out _cx);_ax[c]=(byte)(_cx|_eB);
}_i=a.Cell;_p=f;return 1;}_cw++;if(_e.CubeExists(_aH+_dq*_bN+_dr*_bO)){if(!_bH&&_K<0){_ee=_aH+_dq*_bN+_dr*_bO;
_bH=true;}_aZ++;_bo=false;continue;}if(++_bO>Clear){_bO=-Clear;if(++_bN>Clear){_bN=-Clear;_aH+=f;}}}return 0;}static bool
_fE(_t b,Vector3I d){return b.K.Type=="Drill"&&d==b.Front;}static bool _ew(_t b){return b.K.Type=="CameraBlock";}static int _dc(_t b){return 0;}string
_ag(_t b){return b.K.Sub.Length>0?b.K.Sub:b.K.Type;}void _fh(){var sb=new StringBuilder("PROJEKTOR KOPARKA 1.3.0 / OD SRODKA");if(_a8.Length>0)sb.Append(": ").Append(_a8);
sb.Append('\n');if(_v.Length==0)sb.Append(_e==Me.CubeGrid?"SMALL / LOKALNIE":"SMALL / ROTOR").Append(_af?" / CZEKAM NA BEZRUCH":" / OK").Append('\n');
if(_v.Length>0)sb.Append(_v);else if(!_D)sb.Append("sprawdzam bloki...");else{int _cy=_a.Count-_aB-_aQ,un=_aR,
_eC=_cX;string _fG="terminal",_fH="sprawdz projekcje";sb.Append(_Y>2?"LISTA NIE PASUJE, nie buduj":_cy==0?"lista wczytana, postaw pierwszy blok"
:!_I?"sprawdzam liste...":_cy==_a.Count-_aB?(un>0?"WSZYSTKO STOI, sa niedospawane":"GOTOWE"):"LISTA OK");sb.Append("\nStoi ").Append(_cy).Append(" z ").Append(_a.Count-_aB).Append(", projektor: brakuje ").Append(_y.RemainingBlocks);
if(_aB>0)sb.Append("\nPOMINIETE ASSEMBLERY: ").Append(_aB);sb.Append("\n").Append(_eb());if(un>0)sb.Append("\nNiedospawane: ").Append(un).Append(" (").Append(_fG).Append(')');
if(_eC>0)sb.Append("\nINNY BLOK W TYM MIEJSCU: ").Append(_eC).Append(" (").Append(_fH).Append(')');if(_b<0&&_I&&(_aQ>0||un>0||_u.Count
>0))sb.Append("\n").Append(_fy());if(_b>=0&&_Y<3){var b=_a[_b];sb.Append("\nNastepny: #").Append(_b).Append(" ").Append(_ag(b)).Append(", dojscie od ").Append(Side(_al)).Append(_aT==2
?" / DYSTANS 1.06 m":_aT==1?" / DYSTANS 0.68 m":"");for(int i=0;i<b.K.Part.Length;i++)sb.Append(i==0?"\n  ":", ").Append(_a7[b.K.Part[i]]).Append(' ').Append(b.K.Count[i]);
}sb.Append("\nDron: ").Append(_d-_aM>10?"nie melduje pracy":Busy?"spawa "+_ag(_a[_b]):_E==4?"w doku":_E==0?(_b<0?"czeka na zlecenie"
:"ma zlecenie"):"leci");if(_A.Count>0)sb.Append("\nZALEGLE / PONOWIE: ").Append(_A.Count).Append("\n").Append(_ef());if(_cy<_a.Count)
sb.Append("\nDo postawienia teraz: ").Append(_dT).Append(" (projektor: ").Append(_y.BuildableBlocksCount).Append(')');}if(_cz.Length>0)sb.Append("\n").Append(_cz);
string t=sb.ToString();_d1=t;}string Side(Vector3I d){var o=_y.Orientation;return d==Base6Directions.GetIntVector(o.Forward)?"przodu projektora":d==-Base6Directions.GetIntVector(o.Forward)
?"tylu projektora":d==Base6Directions.GetIntVector(o.Up)?"gory projektora":d==-Base6Directions.GetIntVector(o.Up)?"dolu projektora":d==Base6Directions.GetIntVector(o.Left)
?"lewej projektora":"prawej projektora";}Color _dt=new Color(5,16,27),_du=new Color(13,40,59),_bP=new Color(38,79,99),_bq=new Color(239,249,255),_a0
=new Color(157,194,213),_a1=new Color(78,225,249),_at=new Color(82,246,170),_V=new Color(255,201,84),_bQ=new Color(255,104,101);List<MySprite>_cA=new
List<MySprite>(64);Dictionary<string,Vector2>_cB=new Dictionary<string,Vector2>();StringBuilder _dv=new StringBuilder(32);string[]_cC=new string[2];
double[]_eD=new double[2];bool[]_dw=new bool[2];IMyTextSurface _ac;Vector2 _dx;float _br,_dy;int _dz;double _dA;int _eE=-1,_bR
=1;double _eF;void _c2(){if(_d<_dA||Runtime.CurrentInstructionCount>Runtime.MaxInstructionCount*0.48)return;int i=_dz;_dz=0;_dA=_d+0.82;
try{int n=Me.SurfaceCount;if(n<=i)return;if(i==0&&n>1){_dz=1;_dA=_d+0.12;}_ac=Me.GetSurface(i);Vector2 v=_ac.SurfaceSize,_dB=_ac.TextureSize;if(v.X<
1||v.Y<1||_dB.X<1||_dB.Y<1)return;_br=v.X/400f;_dy=v.Y/_br;_dx=(_dB-v)*0.5f;bool _eG=_ac.ContentType!=ContentType.SCRIPT||_ac.Script!="";
if(_eG){_ac.ContentType=ContentType.SCRIPT;_ac.Script="";}if(_ac.ScriptBackgroundColor!=_dt)_ac.ScriptBackgroundColor=_dt;bool _ad=_v.Length>0;bool
_ah=!_ad&&!_bb&&_N<0&&_e!=null&&_D;bool _cD=!_ad&&_e!=null&&_e!=Me.CubeGrid;int _B=_a.Count-_aB;int _r
=_ah?Math.Max(0,_B-_aQ):-1;bool _a2=_ah&&_B>0&&_I&&_r==_B&&_aR==0&&_u.Count==0;int _l=!_ah||_Y>2||
_a2?-1:_b>=0?_b:_n;bool _eH=_l>=0&&Busy&&!_af;int _bS=!_ah?-1:_a2?_C[_f]-_z[_f]:_l>=0?_bm(_l):_be;
bool _eI=_eH&&((int)_d&1)!=0;string _aI=_d-_aM>10?"BRAK SYGNAŁU":_E<0?"STOP":_E==4?"W DOKU":_eH?"SPAWA":_af||_ad?"PAUZA"
:_E==0?(_b>=0?"MA ZLECENIE":"CZEKA"):"W LOCIE";string _cE=_ad?_fI():_bb?"WCZYTUJĘ PLAN":_N>=0?"USTAWIAM PLAN":_af?"CZEKAM NA BEZRUCH"
:!_ah?"SKANUJĘ BLOKI":_Y>2?"PLAN NIE PASUJE":_a2?"BUDOWA GOTOWA":_l>=0?(_Q>0&&_ap(_a[_l])?"PODPORA #"+_l:_em(_a[_l].K)):_r
==0?"POSTAW PIERWSZY BLOK":_r==_B?"DOKOŃCZ SPAWANIE":!_I?"SPRAWDZAM PLAN":_el();bool _W=_ad||_Y>2||(_ah&&!_a2&&_ae>0&&_l<0);if
(i==1&&_l!=_eE){_eE=_l;_eF=_d;_bR=1;}int _bT=i==1&&_l>=0?(int)((_d-_eF)/3)%_bR:0;string _bU=i==0?_aI+_cE+"|"+_bS+"|"+_eI+"|"
+_cD+"|"+_W+"|"+_r+"|"+_B+"|"+_Q:_l>=0?"R"+_l+"|"+_bT:_aR+"|"+_u.Count+"|"+_a2+"|"+_ad+"|"+_ah;bool _eJ=_d>=
_eD[i];if(!_eG&&!_eJ&&_cC[i]==_bU)return;_cA.Clear();if(i==0)_fJ(_cE,_aI,_cD,_r,_B,_bS,_a2,_W,_eI,_l);else _fK(_l,_ah,_a2,_ad,_bT);
if(_eJ){_dw[i]=!_dw[i];_eD[i]=_d+(_cC[i]==null?3:15);}using(var _bM=_ac.DrawFrame()){if(_dw[i])_bM.Add(new MySprite(SpriteType.TEXTURE,"SquareSimple",new
Vector2(-4),new Vector2(1),new Color(0,0,0,0)));_bM.AddRange(_cA);}_cC[i]=_bU;}catch(Exception){_cC[i]=null;Echo("LCD PB "+i+" / PONOWIĘ");}}void _j(string
s,float x,float y,float w,float h,Color c,TextAlignment a=TextAlignment.CENTER){Vector2 d;if(!_cB.TryGetValue(s,out d)){_dv.Clear();_dv.Append(s);
d=_ac.MeasureStringInPixels(_dv,"White",1);if(d.X<=0||d.Y<=0)throw new Exception();if(_cB.Count>128)_cB.Clear();_cB[s]=d;}float k=Math.Min(w/
d.X,h/d.Y);var t=MySprite.CreateText(s,"White",c,k*_br,a);t.Position=_dx+new Vector2(x,y-d.Y*k* .5f)*_br;_cA.Add(t);}void _au(string id,float
x,float y,float w,float h,Color c,float _fL=0){_cA.Add(new MySprite(SpriteType.TEXTURE,id,_dx+new Vector2(x,y)*_br,new Vector2(w,h)*_br,c,null,TextAlignment.CENTER,_fL));
}void _X(float x,float y,float w,float h,Color c){if(w>0&&h>0)_au("SquareSimple",x,y,w,h,c);}void _eK(float x,float y,float r,bool _L,bool _W,bool
_bV){Color _dC=_W?_bQ:_L?_at:_a1;float z= .43f*r;for(int j=1;j>=-1;j--){float _x=y+j*z;Color _eL=j==-1?_dC:j==0?new Color(44,158,195):new Color(29,102,144);
_au("Triangle",x,_x-z/2,2*r,z+1,_eL);_au("Triangle",x,_x+z/2,2*r,z+1,_eL,MathHelper.Pi);if(j==-1){_au("Triangle",x,_x-z*.39f,1.56f*r,.78f*z+1,_du);
_au("Triangle",x,_x+z*.39f,1.56f*r,.78f*z+1,_du,MathHelper.Pi);}}_au("Triangle",x,y-z*1.14f,.57f*r,.27f*z+1,_bV?_V:_dC);_au("Triangle",x,y-z*.86f,.57f*r,.27f*z+1,_bV
?_V:_dC,MathHelper.Pi);if(_bV){_X(x,y-1.6f*z,3,.94f*z,_V);_au("Circle",x,y-z,10,10,_bq);}}void _fJ(string _cE,string _aI,bool _cD,int
_r,int _B,int _bS,bool _L,bool _W,bool _bV,int _l){float h=_dy;bool _bW=h<335;float _aJ=_bW?.145f:.115f,_dD=_bW?.466f:.462f;float _x=(_aJ+_dD)*h*.5f;
bool _eM=_r>0&&_r==_B&&!_L;Color _dE=_W?_bQ:_L?_at:_eM?_V:_a1;_j("MAS.Koparka",14,h*_aJ*.49f,235,h*_aJ*.74f,_a1,TextAlignment.LEFT);
_j(_W?"UWAGA":_e==null?"SMALL":_cD?"ROTOR":"LOKALNIE",386,h*_aJ*.49f,117,h*_aJ*.57f,_W?_V:_a0,TextAlignment.RIGHT);_X(200,h*_aJ,374,2,_a1);
_X(200,_x,374,(_dD-_aJ)*h-12,_du);_eK(_bW?64:95,_x,Math.Min(66,(_dD-_aJ)*h*.44f),_L,_W,_bV);int _cF=_r<0||_B<=0?-1:100*_r/_B;string
_eN=_r<0?(_bW?"--":"BLOKI"):_r+" / "+_B;if(_bW){_j(_cF<0?"--":_cF+"%",194,_x,150,h*.225f,_bq);_j("BLOKI",322,_x-h*.058f,104,h*.085f,_a0);
_j(_eN,322,_x+h*.048f,118,h*.123f,_dE);}else{_j(_cF<0?"--":_cF+"%",275,_x-h*.049f,195,h*.185f,_bq);_j(_eN,275,_x+h*.095f,192,h*.089f,_dE);
}float _dF=h*.506f,bh=h*.049f;_X(200,_dF,374,bh,_bP);float _eO=_B>0&&_r>0?374f*_r/_B:0;_X(13+_eO*.5f,_dF,_eO,bh,_W?_bQ:_eM?_V:_at);
for(int i=1;i<10;i++)_X(13+37.4f*i,_dF,2,bh+1,_dt);_X(200,h*.649f,2,h*.151f,_bP);_j("BRAKUJE",103,h*.596f,162,h*.069f,_a0);bool _eP=UseEmbeddedBlueprint
&&_Q>0&&!_L&&_r>0;_j(_eP?"WNĘTRZE":"WARSTWA",297,h*.596f,162,h*.069f,_a0);_j(_r<0?"--":(_B-_r).ToString(),103,h*.69f,169,h*.115f,_r>0&&_r==_B?_at:_V);
_j(_eP?(_eQ-_Q)+" / "+_eQ:_bS<0?"--":(_bS+1)+" / "+(_C[_f]-_z[_f]+1),297,h*.69f,172,h*.106f,_bq);_X(200,h*.77f,374,2,_bP);
_j("DRON",14,h*.826f,104,h*.075f,_a0,TextAlignment.LEFT);Color _fM=_aI=="SPAWA"?_at:_aI=="BRAK SYGNAŁU"||_aI=="PAUZA"||_aI=="STOP"?_V:_a1;
_j(_aI,386,h*.826f,245,h*.086f,_fM,TextAlignment.RIGHT);Color _fN=_W?new Color(69,29,39):_L?new Color(9,65,56):new Color(14,50,68);_X(200,h*.929f,374,h*.108f,_fN);
_X(16,h*.929f,6,h*.108f,_dE);_j(_cE,204,h*.929f,348,h*.077f,_W?_bQ:_L?_at:_l>=0?_bq:_V);}int[]_bs=new int[24],_a3=new int[24];void
_fK(int _l,bool _ah,bool _L,bool _ad,int _bT){float h=_dy;if(_l<0){if(!_ah||_L){_eK(72,h*.5f,Math.Min(53,h*.42f),_L,_ad,false);_j(_L?"GOTOWE":_ad?"PROJEKTOR":"KOPARKA",261,h*.5f,240,h*.47f,_ad?_bQ:_L?_at:_a1);
return;}_j("DO SPAWANIA",101,h*.26f,173,h*.29f,_a0);_j("DO KONTROLI",299,h*.26f,173,h*.29f,_a0);_X(200,h*.5f,2,h*.77f,_bP);_j(_aR.ToString(),101,h*.68f,160,h*.48f,_aR>0?_V:_at);
_j(_u.Count.ToString(),299,h*.68f,160,h*.48f,_u.Count>0?_V:_at);return;}_a6 b=_a[_l].K;int n=0;for(int i=0;i<b.Part.Length&&i<_bs.Length;
i++){int j=0;while(j<n&&_bs[j]!=b.Part[i])j++;if(j==n){_bs[n]=b.Part[i];_a3[n++]=0;}_a3[j]+=b.Count[i];}_bR=Math.Max(1,(n+2)/3);int _cG=3*_bT,_eR=Math.Min(3,n-_cG);
_j("NA BLOK #"+_l,13,h*.175f,220,h*.29f,_a1,TextAlignment.LEFT);if(_bR>1)_j((_bT+1)+" / "+_bR,387,h*.175f,135,h*.27f,_V,TextAlignment.RIGHT);
_X(200,h*.35f,374,2,_bP);for(int i=0;i<_cG+_eR;i++){int _bt=i;for(int j=i+1;j<n;j++)if(_a3[j]>_a3[_bt])_bt=j;int id=_bs[_bt],_fO=_a3[_bt];
_bs[_bt]=_bs[i];_a3[_bt]=_a3[i];if(i<_cG)continue;float w=378f/_eR,x=11+w*(i-_cG)+w*.5f,z=Math.Min(w*.45f,h*.52f);_au("MyObjectBuilder_Component/"+_a7[id],x-z*.56f,h*.665f,z,z,Color.White);
_j(_fO.ToString(),x+z*.54f,h*.665f,Math.Min(w*.45f,115),Math.Min(w*.46f,h*.40f),_bq);}}string _fI(){if(_v.StartsWith("BRAK [SEAI]"))return"BRAK PROJEKTORA";
if(_v.StartsWith("DWA PROJEKTORY"))return"DWA PROJEKTORY";if(_v.StartsWith("wczytaj"))return"WCZYTAJ KOPARKĘ";if(_v.StartsWith("projektor ma "))return"INNY BLUEPRINT";
if(_v.StartsWith("projektor uszkodzony"))return"SPRAWDŹ PROJEKTOR";return"BŁĄD PLANU";}string _em(_a6 b){switch(b.Type){case"CubeBlock":return b.Sub.Contains("Slope")?"SKOS PANCERZA":"PANCERZ";
case"Thrust":return"SILNIK JONOWY";case"Drill":return"WIERTŁO";case"ConveyorConnector":return b.Sub.Contains("Curved")?"KOLANKO":"RURA TRANSPORTOWA";case"Conveyor":
return"WĘZEŁ TRANSPORTOWY";case"ConveyorSorter":return"SORTER";case"CargoContainer":return"KONTENER";case"Reactor":return"REAKTOR";case"Cockpit":return"KOKPIT";case
"Beacon":return"NADAJNIK";case"Gyro":return"ŻYROSKOP";case"OreDetector":return"DETEKTOR RUD";case"BatteryBlock":return"BATERIA";case"ShipConnector":return"KONEKTOR";
case"SensorBlock":return"CZUJNIK";case"ReflectorLight":return"REFLEKTOR";case"RadioAntenna":return"ANTENA";case"MyProgrammableBlock":return"BLOK PROGRAMOWALNY";case
"TextPanel":return"PANEL LCD";case"CameraBlock":return"KAMERA";}return b.Sub;}bool _bb=true;string[]_b8;int _cH,_M,_dG=-1,_a4,_bX;
bool _cb,_cI;List<List<int>>_cJ=new List<List<int>>();void _e5(){try{for(int n=0;n<ListRowsPerRun&&Budget&&_cH<_b8.Length;n++,
_cH++){var f=_b8[_cH].Trim().Split('|');if(f[0].Length==0)continue;if(f[0]=="WDL1"||f[0]=="WDL2"||f[0]=="WDL3"){if(_M!=0||f.Length!=4)throw
new Exception("naglowek");_cI=f[0]=="WDL3";_cb=f[0]=="WDL2";_a8=f[1];_dR=f[2]=="Large";_M=int.Parse(f[3]);if(_M<1||_M>30000
||(f[2]!="Large"&&f[2]!="Small"))throw new Exception("rozmiar");}else if(_M==0||_dG>=0)throw new Exception("kolejnosc");else if(f[0]=="C")_a7=f[1].Split(',');
else if(f[0]=="T"){var k=new _a6();int _eS=f[1].IndexOf('/');k.Type=f[1].Substring(0,_eS);k.Sub=f[1].Substring(_eS+1);k.Critical=int.Parse(f[3]);var r=f[2].Split(',');
k.Part=new int[r.Length];k.Count=new int[r.Length];for(int j=0;j<r.Length;j++){var q=r[j].Split('*');k.Part[j]=int.Parse(q[0]);k.Count[j]=int.Parse(q[1]);if(k.Part[j]
<0||k.Part[j]>=_a7.Length||k.Count[j]<=0)throw new Exception("komponent");}_cR.Add(k);}else if(f[0]=="B"){var q=f[1].Split(';');if(q.Length!=6)throw new Exception("wiersz bloku");
if(_cI){Vector3I p=(_a.Count==0?Vector3I.Zero:_a[_a.Count-1].P)+_dH(q[1]);if(q[4].Length!=1)throw new Exception("orientacja");int _cK
=_bu(q[4]);if(_cK<0||_cK>=36)throw new Exception("orientacja");int[]_bY=_fP(q[5],_a.Count);_a.Add(new _t{K=_cR[_bu(q[0])],
P=p,Lo=p+_dH(q[2]),Hi=p+_dH(q[3]),Near=_bY,Look=_w[_cK/6],Head=_w[_cK%6]});_cJ.Add(new List<int>(_bY));}else{Vector3I p=_cc(q[1]);
_a.Add(new _t{K=_cR[int.Parse(q[0])],P=p,Lo=_cb&&q[2].Length==0?p:_cc(q[2]),Hi=_cb&&q[3].Length==0?p:_cc(q[3]),Near=_d3(q[5]),Look=_d2(q[4],
0),Head=_d2(q[4],1)});}if(_a.Count>_M)throw new Exception("za duzo blokow");}else if(f[0]=="O"){var q=f[1].Split(';');var b=_a[int.Parse(q[0])];
if(b.Turn>=0)throw new Exception("powtorzony plan");b.Turn=_cS++;b.PlanCell=_cc(q[1]);int d=Array.IndexOf(_dW,q[2]);if(d<0)throw new Exception("kierunek planu");
b.PlanDir=_w[d];}else if(f[0]=="E")_dG=int.Parse(f[1]);else throw new Exception("nieznany wiersz");}if(_cH<_b8.Length)return;if(_M==0||_dG
!=_M||_a.Count!=_M)throw new Exception("lista ucieta: "+_a.Count+"/"+_M);if(_cS!=0&&_cS!=_M)throw new Exception("plan niepelny");
for(int n=0;n<ListRowsPerRun&&Budget&&_a4<_a.Count;n++,_a4++){var b=_a[_a4];if(Vector3I.Min(b.Lo,b.Hi)!=b.Lo||Vector3I.Dot(b.Look,b.Head)
!=0)throw new Exception("geometria");for(int j=0;j<b.Near.Length;j++){int _bZ=b.Near[j];if(_bZ<0||_bZ>=_M||_bZ==_a4)throw new
Exception("sasiad");if(_cI){if(_bZ<=_a4)throw new Exception("kierunek polaczenia");_cJ[_bZ].Add(_a4);}}}if(_a4<_a.Count)
return;if(_cI){for(int n=0;n<ListRowsPerRun&&Budget&&_bX<_a.Count;n++,_bX++){var _bY=_cJ[_bX];_bY.Sort();_a[_bX].Near
=_bY.ToArray();}if(_bX<_a.Count)return;_cJ.Clear();}_bb=false;_aQ=_a.Count;var a=(Storage??"").Split('|');if(a.Length==
7&&(a[0]=="SEAI2S"||a[0]=="SEAI2R")&&a[1]==_a8+_a.Count){_dY(a[2],_u,1);if(a[0]=="SEAI2R")_dY(a[3],_aw,6);int.TryParse(a[4],out _aN);long.TryParse(a[5],out
_ak);long.TryParse(a[6],out _am);}}catch(Exception e){_bb=false;_dQ="LISTA USZKODZONA: "+e.Message;}}int _bu(string _s){if(_s.Length==0)
return 0;bool _dI=_s[0]=='-';int _H=0;if(_dI&&_s.Length==1)throw new Exception("liczba");for(int i=_dI?1:0;i<_s.Length;i++){char c=_s[i];
int _dJ=c>='0'&&c<='9'?c-'0':c>='a'&&c<='z'?c-'a'+10:-1;if(_dJ<0||_H>(int.MaxValue-_dJ)/36)throw new Exception("liczba");_H=_H*36+_dJ;}return
_dI?-_H:_H;}Vector3I _dH(string _s){if(_s.Length==0)return Vector3I.Zero;var _aK=_s.Split(',');if(_aK.Length!=3)throw new Exception("wektor");
return new Vector3I(_bu(_aK[0]),_bu(_aK[1]),_bu(_aK[2]));}int[]_fP(string _s,int _a5){if(_s.Length==0)return new int[0];var _aK
=_s.Split(',');var _H=new int[_aK.Length];for(int i=0;i<_aK.Length;i++){int _dK=_bu(_aK[i]);if(_dK<=0||_dK>=_M-_a5)throw new Exception("polaczenie");
_a5+=_dK;_H[i]=_a5;}return _H;}int _N=-1;int _aQ,_aR;bool _cf;Vector3I _ay,_az,_aA,
_bC,_cg,_ch;Dictionary<Vector3I,List<int>>_b0=new Dictionary<Vector3I,List<int>>();Vector3I[]_cL,_cM;bool[]_as;
HashSet<int>_eT=new HashSet<int>(),_bl=new HashSet<int>();List<int>_bn=new List<int>();int _T=-1,_ar,_aV=-1,_K=-1,
_S,_en;bool _cN,_aW;Vector3I _ep,_eq;Vector3I _fQ(Vector3I c,int _bp){c[_bp]=int.MinValue;return c;
}void _fk(Vector3I c,int i){for(int a=0;a<3;a++){Vector3I _bU=_fQ(c,a);List<int>_q;if(!_b0.TryGetValue(_bU,out _q)){_q=new List<int>();
_b0.Add(_bU,_q);}if(_q.Count==0||_q[_q.Count-1]!=i)_q.Add(i);}}void _fj(){_bc();_b0.Clear();_cL=new Vector3I[_a.Count];
_cM=new Vector3I[_a.Count];_as=new bool[_a.Count];_J();}void _J(){_T=_aV=_K=_g=_o=-1;
_aW=false;_bl.Clear();_aa.Clear();}bool _ds(_t b,Vector3I _i,Vector3I _p){int a=_p.X!=0?0:_p.Y!=0?1:2,r=(a+1)%3,u=(a+2)%3;
return _i[r]>=b.Min[r]-Clear&&_i[r]<=b.Max[r]+Clear&&_i[u]>=b.Min[u]-Clear&&_i[u]<=b.Max[u]+Clear&&(_p[a]>0?b.Max[a]>_i[a]:b.Min[a]<_i[a]);}void _c7(int
i){if(_as==null)return;_ax.Clear();_S++;_as[i]=false;var b=_a[i];for(int a=0;a<3;a++){int r=(a+1)%3,u=(a+2)%3;Vector3I
v=Vector3I.Zero;v[a]=int.MinValue;for(v[r]=b.Min[r]-Clear;v[r]<=b.Max[r]+Clear;v[r]++)for(v[u]=b.Min[u]-Clear;v[u]<=b.Max[u]+Clear;v[u]++){List<int>_q;if(!_b0.TryGetValue(v,out
_q))continue;for(int j=0;j<_q.Count;j++){int k=_q[j];if(_as[k]&&_ds(b,_cL[k],_cM[k]))_as[k]=false;if(b.S==_c.Missing)for(int
d=0;d<6;d++)_aw.Remove(k*6+d);}}}}void _fB(int _G,Vector3I _i,Vector3I _p){_T=_G;_ep=_i;_eq=_p;_ar=0;_aV=-1;
_en=_S;_eT.Clear();_bn.Clear();var b=_a[_G];for(int a=0;a<3;a++){int r=(a+1)%3,u=(a+2)%3;Vector3I v=Vector3I.Zero;
v[a]=int.MinValue;for(v[r]=b.Min[r]-Clear;v[r]<=b.Max[r]+Clear;v[r]++)for(v[u]=b.Min[u]-Clear;v[u]<=b.Max[u]+Clear;v[u]++){List<int>_q;if(!_b0.TryGetValue(v,out
_q))continue;for(int j=0;j<_q.Count;j++){int k=_q[j];if(k!=_G&&_aq(k)&&_eT.Add(k))_bn.Add(k);}}}}bool _fZ(Vector3I c){if(_K>=0
&&c.IsInsideInclusiveEnd(_a[_K].Min,_a[_K].Max))return true;return _e.CubeExists(c);}int _fA(){int _dL=0;while(_ar<_bn.Count
&&Budget&&_dL<CorridorCellsPerRun){int i=_bn[_ar];if(!_aC(i)){_ar++;continue;}if(_aV<0){if(_as[i]&&!_ds(_a[_T],_cL[i],_cM[i]))
{_ar++;continue;}_aV=i;_cN=false;_K=_T;_aW=true;_dm(i);}Vector3I _i,_p;int _H=_cs(out
_i,out _p,CorridorCellsPerRun-_dL);_dL+=_cw;if(_H==0)return-2;if(_H>0){_as[i]=true;_cL[i]=_i;_cM[i]=_p;if(_cN)
{_K=-1;_aW=false;return i;}_ar++;_aV=-1;}else if(!_cN){_cN=true;_K=-1;_dm(i);}else{
_ar++;_aV=-1;}}_K=-1;_aW=false;return _ar<_bn.Count?-2:-1;}const string _b1="[SEAI GPS BEGIN]",_b2="[SEAI GPS END]";
bool _ca;double _eU;string _cz="";void _fg(){if(_ca||_d>=_eU)_fR();}string _e3(string _s){_s=_s??"";
int a=_s.IndexOf(_b1,StringComparison.Ordinal);if(a<0)return _s;int b=_s.IndexOf(_b2,a+_b1.Length,StringComparison.Ordinal);if(b<0)return _s;
return _s.Remove(a,b+_b2.Length-a);}void _eV(StringBuilder sb,string _fS,Vector3D _i){Vector3D p=Vector3D.Transform(_i*_e.GridSize,_e.WorldMatrix);
var _dM=System.Globalization.CultureInfo.InvariantCulture;sb.Append("GPS:SEAI ").Append(_fS).Append(':').Append(p.X.ToString("0.00",_dM)).Append(':').Append(p.Y.ToString("0.00",_dM)).Append(':')
.Append(p.Z.ToString("0.00",_dM)).Append(":\n");}void _fR(){if(_e==null||!_D||_N>=0)return;_eU=_d+5;var sb=new StringBuilder(_b1+"\nGPS zaleglych blokow / pozycja w chwili eksportu.\nCEL = brakujacy/niedokonczony blok. PRZESZKODA = zajeta komorka na najblizszym sprawdzonym podejsciu.\nTo wskazanie miejsca, nie lista wszystkich blokow do usuniecia.\nSkopiuj linie GPS do Terminal > GPS > Nowy ze schowka; Pokaz na HUD.\n");
int n=0;bool _eW=_A.Count>0&&_bF!=_S;foreach(var _aE in _A){if(_bF!=_S)break;int i=_aE.Key;
if(!_aq(i))continue;Vector3I _dN;bool _eX=_bi.TryGetValue(i,out _dN);if(_eX&&!_e.CubeExists(_dN)){_eW=true;
continue;}if(n++>=8){n=8;sb.Append("Pierwsze 8 zaleglych. Po odslonieciu powtorz gps.\n");break;}var b=_a[i];sb.Append('#').Append(i).Append(" WARSTWA ").Append(_bm(i)+1).Append(' ').Append(_ag(b)).Append(" / ").Append(_aE.Value).Append('\n');
_eV(sb,"B"+i+" CEL",((Vector3D)b.Min+(Vector3D)b.Max)*0.5);if(_eX)_eV(sb,"B"+i+" PRZESZKODA",_dN);}if(_eW)sb.Append("Geometria zmieniona: nieaktualne wskazania usuniete, trwa ponowna ocena dojscia.\n");
else if(n==0)sb.Append("Brak aktualnych zablokowanych celow. Stare wspolrzedne wyczyszczone.\n");sb.Append(_b2);string _aL=Me.CustomData??"";int a=_aL.IndexOf(_b1,StringComparison.Ordinal),
z=a<0?-1:_aL.IndexOf(_b2,a+_b1.Length,StringComparison.Ordinal);if(a>=0&&z<0){_cz="GPS: napraw niezamknieta sekcje GPS w Custom Data";_ca=false;
return;}string _eY=a>=0?_aL.Substring(0,a)+sb+_aL.Substring(z+_b2.Length):_aL+(_aL.EndsWith("\n")||_aL.Length==0?"":"\n")+sb;if(_eY!=_aL)
Me.CustomData=_eY;_cz="GPS AUTO: "+n+" celow w Custom Data tego PB / gps = odswiez teraz";_ca=false;}int _c3,_c4,_aB;
_c Look(_t b){_c _dO=_fn(b);b.Skipped=SkipMissingAssemblers&&b.K.Type=="Assembler"&&_dO!=_c.Done&&_dO!=_c.Unfinished;return _dO;}void _ea(int
i){_A.Remove(i);_bi.Remove(i);bool _aF=_u.Remove(i);for(int d=0;d<6;d++)_aF|=_aw.Remove(i*6+d);if(_b==i){_b=-1;_av=-1;}if(_n==i)
_n=-1;if(_Z==i)_Z=-1;if(_g==i||_o==i||_T==i)_J();if(_aF)Save();}bool _fT(_t _cO,_t
_cP){int a;for(int d=0;d<6;d++){a=d/2;int r=(a+1)%3,u=(a+2)%3;Vector3I lo=Vector3I.Max(_cO.Min,_cP.Min),hi=Vector3I.Min(_cO.Max,_cP.Max);int _aY=(d%2==0?_cO.Max[a]+1:_cO.Min[a]-1);
if(_aY<_cP.Min[a]||_aY>_cP.Max[a])continue;Vector3I v=Vector3I.Zero;v[a]=_aY;for(v[r]=lo[r];v[r]<=hi[r];v[r]++)for(v[u]=lo[u];v[u]<=hi[u];v[u]++)if(_e.CubeExists(v)
&&_e.GetCubeBlock(v)==null)return true;}return false;}bool _dl(_t b){for(int j=0;j<b.Near.Length;j++){var _cQ=_a[b.Near[j]];if(_cQ.Skipped){if(_fT(b,_cQ))
return true;}else if(_cQ.S!=_c.Missing&&_cQ.S!=_c.Wrong)return true;}return false;}bool _af=true,_bB;MatrixD _bA;double _eZ,
_dP=-1;void _fd(){_fC();var m=_e.WorldMatrix;double dt=_d-_eZ;if(!_bB){_bB=true;_dP=_d;}else if(dt>0.01)
{double _fU=Vector3D.Distance(m.Translation,_bA.Translation)/dt;double _fV=Math.Max((m.Forward-_bA.Forward).Length(),(m.Up-_bA.Up).Length())/dt;
if(_fU>0.05||_fV>0.002)_dP=_d;}_af=_d-_dP<2;_bA=m;_eZ=_d;}List<int>_ao=new List<int>();int _an;void
_fo(Vector3I _fW){_ao.Clear();_an=0;var _fX=new HashSet<int>();for(int x=-5;x<=5;x++)for(int y=-5;y<=5;y++)for(int z=-5;z<=5;z++){int
_a5;if(_bv.TryGetValue(_fW+new Vector3I(x,y,z),out _a5)&&_fX.Add(_a5))_ao.Add(_a5);}}void _fc(){bool _e0=false;for(int n=0;n<12
&&Budget&&_an<_ao.Count;n++,_an++){int i=_ao[_an];var b=_a[i];_c _ck=b.S;b.S=Look(b);if(b.S!=_ck)_c7(i);if(b.S==_c.Unfinished)
_u.Add(i);_c8(i);_e0=true;}if(_e0&&_an==_ao.Count)Sort();}const int _eQ=112;const string _e2=@"WDL2|MAS.Koparka|Small|291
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
