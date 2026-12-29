// SEAI 2.2.1 / Projektor_Build_PB / baza: pa0l0s, MIT
// PB STACJI PRZY PROJEKTORZE: GPS automatycznie w Custom Data | gps = odswiez | reset = odrzucone podejscia
// ------- CONFIG -------

        const string Channel = "SpeedyWelder";  // the same text as in the script of the drone
        const float AntennaRange = 2000;       // m, set on every start and recompile
        const float BeaconRange = 1000;        // m, if the station has one; 0 = beacon off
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
class _bo{public string Type,Sub;public int[]Part,Count;public int Critical;}class _x{public _bo K;public Vector3I P,Lo,Hi;public Vector3I Pos,Min,Max;public
int[]Near;public _c S;public Vector3I Look,Front;public Vector3I Head,Up;public bool Start;public int Turn=-1;public Vector3I PlanCell,PlanDir;public Vector3I Cell,
Dir;}enum _c{Missing,There,Unfinished,Done,Wrong}List<_x>_a=new List<_x>();List<_bo>_b0=new List<_bo>();string[]_aB=new string[0];string _aa
="",_cX="";bool _b1;int _b2;Dictionary<Vector3I,int>_aT=new Dictionary<Vector3I,int>();List<IMyProjector>_b3=new List<IMyProjector>();IMyProjector
_t;IMyCubeGrid _f;Vector3I _B,_E;Vector3I _b4,_aU,_b5;string _F="";int _o,_bp;int _l=-1,_cY;int _aV,_aW,_b6,
_b7,_U;bool _y;bool _Q,_bq;List<int>_z=new List<int>();List<int>_an=new List<int>();int _V;int _p=-1,_b8,_aC,_cZ;Vector3I
_c0,_c1;string _b9="",_br="";static Vector3I[]_n={new Vector3I(1,0,0),new Vector3I(-1,0,0),new Vector3I(0,1,0),new Vector3I(0,-1,0),new
Vector3I(0,0,1),new Vector3I(0,0,-1)};static string[]_c2={"Right","Left","Up","Down","Backward","Forward"};IMyBroadcastListener _ca;double _d,_aD=-99,_cb
=-99,_cc=-99;int _b=-1,_cd=-1;int _ao;long _I;double _ce,_c3=-99;const double _dX=60;Vector3I _bs,_aE;string _c4="";HashSet<int>
_R=new HashSet<int>();HashSet<int>_ap=new HashSet<int>();Dictionary<string,int>_bt=new Dictionary<string,int>();public Program(){Runtime.UpdateFrequency=UpdateFrequency.Update10;
_ca=IGC.RegisterBroadcastListener(Channel+".weld");_cf=IGC.RegisterBroadcastListener(Channel+".pose2");_bu=(UseEmbeddedBlueprint?_dY:_dZ(Me.CustomData)).Split('\n');
GridTerminalSystem.GetBlocksOfType(_b3,b=>b.CubeGrid==Me.CubeGrid);}void _c5(string s,HashSet<int>to,int _d0){var f=s.Split(',');int k;for(int i=0;i<f.Length;
i++)if(int.TryParse(f[i],out k)&&k>=0&&k<_a.Count*_d0)to.Add(k);}public void Save(){if(_aF)return;Storage="SEAI2|"+_aa+_a.Count+"|"+string.Join(",",
_R)+"|"+string.Join(",",_ap)+"|"+_ao+"|"+_I+"|"+_W;}public void Main(string _bv,UpdateType _eW){_d+=Runtime.TimeSinceLastRun.TotalSeconds;
if((_bv??"").Trim().Equals("gps",StringComparison.OrdinalIgnoreCase))_bw=true;if(_bv!=null&&_bv.Trim().ToLower()=="reset"){_bx();
_R.Clear();_ap.Clear();_b=_p=-1;_ab();_ac=-1;_h=_m=-1;_J.Clear();_l=-1;Save();}if(_aF){_d1();
_cg();Echo("STACJA 2.2.1 / WCZYTUJE MAS "+_a.Count+"/2319");return;}_d2();_d3();_F=_cX;if(_F.Length==0)_F=_d4();if(_F.Length
==0){if(_K>=0){_d5();_cg();Echo("STACJA 2.2.1 / USTAWIAM LISTE "+Math.Max(0,_K)+"/"+_a.Count);return;}if(_l>=0&&_l<_a.Count)
_d6();else if(_l<0){_l=0;_aV=_aW=_b6=_b7=0;_cY=_t.RemainingBlocks;}else if(_l==_a.Count){Compare();_l++;}else if(_l
==_a.Count+1){if(_Q||_aW==0)Sort();else _z.Clear();_l=-1;}if(_L>=0)_d7();if(_y&&(_Q||_bq))_d8();_d9();_ea();}else{_l
=-1;_y=_Q=false;_U=0;_p=-1;}if(_d-_c6>=1||_F!=_c7||!string.IsNullOrWhiteSpace(_bv)){_c6=_d;_c7=_F;_eb();}_cg();Echo(_c8);
if(_aX.Length>0)Echo(_aX);Echo("\nCzas "+Runtime.LastRunTimeMs.ToString("0.00")+" ms, instr. "+Runtime.CurrentInstructionCount);Runtime.UpdateFrequency
=_d-_aD>90&&(_y||_F.Length>0)?UpdateFrequency.Update100:UpdateFrequency.Update10;}double _c6=-99;string _c8="",_c7="";Vector3I _c9(string s,
int i){int d=_by?s[i]-'0':Array.IndexOf(_c2,s.Split(' ')[i]);if(d<0||d>5)throw new Exception("orientacja");return _n[d];}Vector3I _bz(string s){var
a=_da(s);return new Vector3I(a[0],a[1],a[2]);}int[]_da(string s){if(s.Length==0)return new int[0];var f=s.Split(',');var a=new int[f.Length];for(int i=0;i<a.Length;
i++)a[i]=int.Parse(f[i]);return a;}string _d4(){if((Me.CubeGrid.GridSizeEnum==VRage.Game.MyCubeSize.Large)!=_b1)return"lista jest dla "+(_b1?"duzej"
:"malej")+" siatki, a stacja jest inna";IMyProjector p=null,_aY=null;for(int i=0;i<_b3.Count;i++){var q=_b3[i];if(q.Closed||!q.IsFunctional)continue;_aY=q;
if(q.IsWorking&&q.IsProjecting&&q.TotalBlocks==_a.Count){p=q;break;}}if(p==null){_t=null;return _aY==null?"BRAK PROJEKTORA na tym gridzie (po dobudowaniu kliknij Recompile)"
:!_aY.IsWorking?"projektor wylaczony albo bez pradu":!_aY.IsProjecting?"projektor nic nie wyswietla, wczytaj "+_aa:"projektor ma "+_aY.TotalBlocks+" blokow, lista "
+_a.Count+": to nie ten sam blueprint";}if(p==_t&&p.ProjectionOffset==_b4&&p.ProjectionRotation==_aU&&p.Position==_b5)return"";bool _bA=p!=_t;_t
=p;_f=p.CubeGrid;_b4=p.ProjectionOffset;_aU=p.ProjectionRotation;_b5=p.Position;_l=-1;_y=_Q=false;_U=0;_p=-1;_ec();_ch|=_bA;
return"";}void _ec(){var q=Quaternion.CreateFromYawPitchRoll(_aU.X*MathHelper.PiOver2,_aU.Y*MathHelper.PiOver2,_aU.Z*MathHelper.PiOver2);_ad=Turn(q,new Vector3I(1,0,0));
_ae=Turn(q,new Vector3I(0,1,0));_af=Turn(q,new Vector3I(0,0,1));_aZ=_b5-_db(_b4);_bB=new Vector3I(int.MaxValue);_bC=new Vector3I(int.MinValue);
_aT.Clear();_K=0;_b=_p=-1;_ab();_ac=_h=-1;_L=-1;_z.Clear();_an.Clear();_bD=0;_ag=-1;_m=-1;
_bE=false;_J.Clear();_aq=null;_ed();}void _d5(){for(int n=0;n<24&&Budget&&_K<_a.Count;n++,_K++){int i
=_K;var b=_a[i];b.Pos=_aZ+_ad*b.P.X+_ae*b.P.Y+_af*b.P.Z;Vector3I a=_aZ+_ad*b.Lo.X+_ae*b.Lo.Y+_af*b.Lo.Z,c=_aZ
+_ad*b.Hi.X+_ae*b.Hi.Y+_af*b.Hi.Z;b.Min=Vector3I.Min(a,c);b.Max=Vector3I.Max(a,c);b.S=_c.Missing;b.Start=false;b.Front=_ad*b.Look.X+_ae*b.Look.Y
+_af*b.Look.Z;b.Up=_ad*b.Head.X+_ae*b.Head.Y+_af*b.Head.Z;b.Cell=_aZ+_ad*b.PlanCell.X+_ae*b.PlanCell.Y+_af*b.PlanCell.Z;b.Dir=
_ad*b.PlanDir.X+_ae*b.PlanDir.Y+_af*b.PlanDir.Z;_bB=Vector3I.Min(_bB,b.Min);_bC=Vector3I.Max(_bC,b.Max);Vector3I v;for(v.X=b.Min.X;
v.X<=b.Max.X;v.X++)for(v.Y=b.Min.Y;v.Y<=b.Max.Y;v.Y++)for(v.Z=b.Min.Z;v.Z<=b.Max.Z;v.Z++){_aT[v]=i;_ee(v,i);}}if(_K<_a.Count)return;_B
=_bB;_E=_bC;Vector3I s=_E-_B;_o=s.X>=s.Y&&s.X>=s.Z?0:s.Y>=s.Z?1:2;_bp=int.MinValue;_K=-1;if(_ch){_ch=false;
_ef();}}Vector3I Turn(Quaternion q,Vector3I v){return _db(Vector3I.Round(Vector3.Transform((Vector3)v,q)));}Vector3I _db(Vector3I v){var o=_t.Orientation;
return-Base6Directions.GetIntVector(o.Left)*v.X+Base6Directions.GetIntVector(o.Up)*v.Y-Base6Directions.GetIntVector(o.Forward)*v.Z;}void _ef(){if(_t.GetProperty("KeepProjection")
!=null)_t.SetValueBool("KeepProjection",true);var _a0=new List<IMyTerminalBlock>();GridTerminalSystem.GetBlocksOfType(_a0,b=>b.CubeGrid==_f&&!_aT.ContainsKey(b.Position));
for(int i=0;i<_a0.Count;i++){var a=_a0[i]as IMyRadioAntenna;var c=_a0[i]as IMyBeacon;var t=_a0[i]as IMyBatteryBlock;if(a!=null){a.Enabled=true;a.EnableBroadcasting
=true;a.Radius=AntennaRange;}if(c!=null){c.Enabled=BeaconRange>0;if(BeaconRange>0)c.Radius=BeaconRange;}if(t!=null){t.Enabled=true;t.ChargeMode=ChargeMode.Auto;}
}}void _d6(){for(int n=0;n<BlocksPerRun&&Budget&&_l<_a.Count;n++,_l++){var b=_a[_l];_c _dc=b.S;b.S=Look(b);if(b.S!=_dc)_dd(_l);_de(_l);
if(_y&&!_bF(b)&&_dc==_c.Missing&&b.S==_c.There&&_d-_cc<10&&_R.Add(_l))Save();if(!_y)b.Start=_eg(b);if(b.S==_c.Missing)_aV++;else if(b.S
==_c.Wrong){_aV++;_b7++;}else{_aW++;if(b.S==_c.Unfinished)_b6++;}}}_c Look(_x b){if(!_f.CubeExists(b.Pos)){Vector3I v;for(v.X=b.Min.X;v.X
<=b.Max.X;v.X++)for(v.Y=b.Min.Y;v.Y<=b.Max.Y;v.Y++)for(v.Z=b.Min.Z;v.Z<=b.Max.Z;v.Z++)if(_f.CubeExists(v))return _c.Wrong;return _c.Missing;}var s=_f.GetCubeBlock(b.Pos);
if(s==null)return _c.There;var _ci=s.FatBlock;if(_ci==null||_ci.Min!=b.Min||_ci.Max!=b.Max||s.BlockDefinition.TypeIdString!="MyObjectBuilder_"+b.K.Type||(s.BlockDefinition.SubtypeName
??"")!=b.K.Sub)return _c.Wrong;return s.IsFullIntegrity?_c.Done:_c.Unfinished;}bool _eg(_x b){Vector3I v;for(v.X=b.Min.X;v.X<=b.Max.X;v.X++)for(v.Y=b.Min.Y;
v.Y<=b.Max.Y;v.Y++)for(v.Z=b.Min.Z;v.Z<=b.Max.Z;v.Z++)for(int d=0;d<6;d++){Vector3I c=v+_n[d];if(!_aT.ContainsKey(c)&&_f.CubeExists(c)&&_f.GetCubeBlock(c)
==null)return true;}return false;}void Compare(){_a1=_aV;_bG=_b6;_y=true;_bq=_aW==0;if(_bp==int.MinValue)
for(int i=0;i<_a.Count;i++)if(_a[i].Start){_bp=_a[i].Min[_o];break;}int _a2=_t.RemainingBlocks;if(_a2!=_cY)return;if(_a2==_aV)
{_U=0;_Q=_aW>0;}else if(++_U>2)_Q=false;}IMyBroadcastListener _cf;Vector3D _cj;double _a3=-99;int _C=-1,_ck=-1;
long _W;bool PoseFresh{get{return _I!=0&&_C>=0&&_d-_a3<3;}}void _d2(){for(int n=0;n<24&&_cf.HasPendingMessage;n++){var m=_cf.AcceptMessage();
if(!(m.Data is MyTuple<long,long,int,int,Vector3D>))continue;var d=(MyTuple<long,long,int,int,Vector3D>)m.Data;if(d.Item1!=0&&d.Item1!=Me.EntityId||d.Item2<=0||!d.Item5.IsValid())
continue;if(d.Item4<0&&m.Source!=_I)continue;if(m.Source!=_I){if(_I!=0&&_d-_ce<_dX)continue;_I=m.Source;_W=0;_b=_p=-1;_ab();
_h=-1;}if(d.Item2<_W||d.Item2==_W&&d.Item3<=_ck)continue;if(d.Item2!=_W){_W=d.Item2;_ao=-1;_ck=-1;_b=
_p=-1;_ab();_h=_m=-1;_ac=-1;if(_y)Sort();}_ck=d.Item3;_C=d.Item4;_cj=d.Item5;_a3=_ce=
_aD=_d;}}void _d3(){for(int n=0;n<24&&_ca.HasPendingMessage;n++){var m=_ca.AcceptMessage();if(!(m.Data is MyTuple<long,long,int,int,int,MyTuple<Vector3I,Vector3I>>))
continue;var d=(MyTuple<long,long,int,int,int,MyTuple<Vector3I,Vector3I>>)m.Data;if(m.Source!=_I||d.Item1!=Me.EntityId||d.Item2!=_W||_d-_a3>5)continue;
int _G=d.Item4,_ar=d.Item5;if(_ar==1&&_G==_b&&_G>=0&&d.Item6.Item1==_bs&&d.Item6.Item2==_aE&&d.Item3==_ao)_cc=_c3=_aD=_d;if(d.Item3
<=_ao)continue;if(_ar==9){_bx();_ao=d.Item3;_R.Clear();_ap.Clear();_b=_p=-1;_ab();_ac=_h=_m=-1;_J.Clear();
_l=-1;Save();continue;}if(_ar==10)continue;if(_ar<1||_ar>3||_G!=_b||_G<0||d.Item6.Item1!=_bs||d.Item6.Item2!=_aE)continue;_ao=d.Item3;
_ce=_aD=_d;if(_ar==1){_cd=_G;_cc=_c3=_d;_R.Add(_G);}else{_cd=-1;_a[_G].S=Look(_a[_G]);_dd(_G);if(_ar==2){
_R.Remove(_G);_ac=-1;}else{int _df=Array.IndexOf(_n,_aE);if(_df>=0)_ap.Add(_G*6+_df);_ac=_G;}_b=_p=-1;_ab();_h
=-1;Sort();}Save();}}bool Busy{get{return _b>=0&&_cd==_b&&_d-_aD<10;}}void _d9(){if(_b<0&&_p>=0&&PoseFresh&&(_C==0||_C==4)){_b=
_p;_bs=_c0;_aE=_c1;_p=-1;}if(_d-_cb<0.3)return;if(_b>=0)_a[_b].S=Look(_a[_b]);var sb=new StringBuilder("W2|");int _a2
=_a1;bool _eh=_bG>0||_R.Count>0;sb.Append(_a2).Append('|').Append(_a.Count).Append('|').Append(_y&&_Q&&_a2==0&&!_eh
?1:0).Append('|');sb.Append(_U>2?"lista nie pasuje do projektora":!_y||!_Q&&!_bq?"stacja sprawdza bloki":_b8>0?_dg()+": "+_b9:"").Append('|');
Vector3I lo=_f.Min,hi=_f.Max;_aG(sb,lo).Append(',');_aG(sb,hi).Append('|');_aG(sb,Vector3I.Min(lo,_B)).Append(',');_aG(sb,Vector3I.Max(hi,_E)).Append('|');
if(_b>=0){var b=_a[_b];var _bH=b.S==_c.Unfinished?_f.GetCubeBlock(b.Pos):null;sb.Append(_b).Append(';');_aG(sb,_bs).Append(';');_aG(sb,_aE).Append(';').Append((int)b.S).Append(';');
sb.Append(_bH!=null?(int)(_bH.BuildLevelRatio*1000):0).Append(';').Append(_M(b)).Append(';');if(_bH==null)_dh(sb,b);else{_bt.Clear();_bH.GetMissingComponents(_bt);
bool _bA=true;for(int i=0;i<b.K.Part.Length;i++){int n;string c=_aB[b.K.Part[i]];if(!_bt.TryGetValue(c,out n)||n<=0)continue;sb.Append(_bA?"":",").Append(c).Append('*').Append(n);
_bA=false;_bt.Remove(c);}}if(_cl(b)>0)sb.Append(';').Append(_cl(b));}sb.Append('|');for(int i=0,n=0;i<_an.Count&&n<160;i++)if(_an[i]!=_b&&_a[_an[i]].S
==_c.Missing){if(n++ >0)sb.Append(';');_dh(sb,_a[_an[i]]);}sb.Append('|').Append(_I).Append('|').Append(_W);string t=sb.ToString();if(t==_c4&&
_d-_cb<1)return;_c4=t;_cb=_d;IGC.SendBroadcastMessage(Channel+".job",new MyTuple<MatrixD,string>(_f.WorldMatrix,t));}static StringBuilder _aG(StringBuilder
sb,Vector3I v){return sb.Append(v.X).Append(',').Append(v.Y).Append(',').Append(v.Z);}void _dh(StringBuilder sb,_x b){for(int i=0;i<b.K.Part.Length;i++)sb.Append(i
==0?"":",").Append(_aB[b.K.Part[i]]).Append('*').Append(b.K.Count[i]);}bool _cm(int i){var s=_a[i].S;return s==_c.Unfinished||s==_c.There&&!_bF(_a[i])
&&_R.Contains(i);}int _L=-1,_bD;int _ag=-1,_cn;int _co;double[]_aq;int _cp;bool _bE;string _aH
="";List<int>_cq=new List<int>(),_cr=new List<int>();HashSet<int>_J=new HashSet<int>();Queue<int>_aI=new Queue<int>();int[]_ah;
int _a4,_m=-1;Dictionary<int,string>_i=new Dictionary<int,string>();Dictionary<int,Vector3I>_aJ=new Dictionary<int,Vector3I>();
int _aK;double _cs;void _bx(){_i.Clear();_aJ.Clear();_aK=_X;_cs=_d+15;
}void _ei(){if(_i.Count>0&&(_aK!=_X||_V>=_z.Count&&_d>=_cs)){_bx();_V=0;_J.Clear();
}}void _di(int i,string _ct){if(!_H(i))return;if(_i.Count==0){_aK=_X;_cs=_d+15;}_i[i]=_ct;if(_h==i
&&_bI&&_N<0)_aJ[i]=_dj;}void _cu(string _ct){_di(_m,_ct);foreach(int i in _aL)_di(i,"zalezne dojscie");
_m=-1;}string _dk(){var sb=new StringBuilder();int n=0;foreach(var _S in _i){if(!_H(_S.Key))continue;var b=_a[_S.Key];
if(n++>=3){sb.Append(" ...");break;}if(sb.Length>0)sb.Append("; ");sb.Append('#').Append(_S.Key).Append(" L").Append(_a5(_S.Key)+1).Append(' ').Append(_M(b)).Append(" [").Append(b.Pos.X).Append(',').Append(b.Pos.Y).Append(',').Append(b.Pos.Z)
.Append("] ").Append(_S.Value);}return sb.ToString();}bool _H(int i){return i>=0&&i<_a.Count&&(_a[i].S==_c.Missing||_cm(i));}bool _ej(int i)
{var s=_a[i].S;return s!=_c.Missing&&s!=_c.Wrong;}bool _bF(_x b){return b.K.Type=="CubeBlock"&&b.K.Sub.IndexOf("Armor",StringComparison.OrdinalIgnoreCase)
>=0;}void _de(int i){var b=_a[i];if(b.S!=_c.Done&&!(b.S==_c.There&&_bF(b)))return;_i.Remove(i);_aJ.Remove(i);if(i!=_b
&&_R.Remove(i))Save();}void _ek(){if(_bD!=0)return;int _a6=_bp;if(_a6==int.MinValue){_a6=_B[_o];for(int i=0;i<_a.Count;
i++)if(_ej(i)){_a6=_a[i].Min[_o];break;}}_bD=_a6-_B[_o]<=_E[_o]-_a6?1:-1;}int _a5(int i){var b=_a[i];return _bD
>=0?b.Min[_o]-_B[_o]:_E[_o]-b.Max[_o];}int _cv(int i){return _bF(_a[i])?1:0;}double _el(int i){var b=_a[i];int a=(_o+1)%3,
c=(_o+2)%3;double x=((double)b.Min[a]+b.Max[a]-_B[a]-_E[a])/Math.Max(1,_E[a]-_B[a]+1);double y=((double)b.Min[c]+b.Max[c]-_B[c]-_E[c])/Math.Max(1,_E[c]-_B[c]+1);
return _a5(i)*10.0+_cv(i)*3.0+x*x+y*y;}void Sort(){if(_L>=0){_bE=true;return;}_ek();if(_aq==null||_aq.Length!=_a.Count)
{_aq=new double[_a.Count];_cp=0;}_L=0;_co=0;_cq.Clear();_cr.Clear();}void _dl(List<int>_k,int i){double _dm=_aq[i];
int lo=0,hi=_k.Count;while(lo<hi){int _cw=(lo+hi)/2,_dn=_k[_cw];double r=_aq[_dn];if(r<_dm||r==_dm&&_dn<i)lo=_cw+1;else hi=_cw;}_k.Insert(lo,i);
}void _d7(){for(int n=0;n<96&&Budget&&_L<_a.Count;n++,_L++){int i=_L;if(i>=_cp){_aq[i]=_el(i);_cp=i+1;}_de(i);
if(!_H(i))continue;_dl(_cq,i);if(_a[i].S==_c.Missing)_dl(_cr,i);if(_a[i].Start||_cx(_a[i])||_cm(i))_co++;
}if(_L<_a.Count)return;_z.Clear();_z.AddRange(_cq);_an.Clear();_an.AddRange(_cr);_V=0;_cZ=_co;_ag=_z.Count>0?_a5(_z[0]):-1;
if(_z.Count>0)_cn=_cv(_z[0]);_aC=0;_br="";_aH="";_L=-1;if(_m<0&&_h<0)_J.Clear();
if(_bE){_bE=false;Sort();}}void _bJ(int _q){_m=_q;_aI.Clear();if(_ah==null||_ah.Length!=_a.Count)
_ah=new int[_a.Count];if(++_a4==int.MaxValue){Array.Clear(_ah,0,_ah.Length);_a4=1;}_ah[_q]=_a4;
_aI.Enqueue(_q);}int _em(){for(int n=0;n<96&&Budget&&_aI.Count>0;n++){int i=_aI.Dequeue();var b=_a[i];if(_J.Contains(i)
||b.S==_c.Wrong)continue;if(_cm(i)||b.Start||_cx(b))return i;for(int j=0;j<b.Near.Length;j++){int k=b.Near[j];if(_ah[k]==_a4||_a[k].S==_c.Wrong
||_J.Contains(k))continue;_ah[k]=_a4;_aI.Enqueue(k);}}return _aI.Count>0?-2:-1;}string _dg(){if(_ag<0)
return _L>=0?"UKLADAM KOLEJKE WARSTW":"";return"WARSTWA "+(_ag+1)+"/"+(_E[_o]-_B[_o]+1)+" / "+(_cn==0?"WNETRZE":"PANCERZ OD SRODKA")
+(_aH.Length>0?" / "+_aH:"");}class _cy{public Vector3I Cell;public int Side;public double Distance;}List<_cy>_a7=new List<_cy>();
int _h=-1,_bK,_ac=-1;Vector3I _a8,_cz,_cA,_do,_dp;int _a9,_ba,_cB;bool _bL;bool _bI;Vector3I
_dj;bool Budget{get{return Runtime.CurrentInstructionCount<Runtime.MaxInstructionCount*0.65;}}void _cC(int i){_h=i;_bK
=0;_bL=false;_a7.Clear();_bI=false;var b=_a[i];for(int d=0;d<6;d++){if(!_aM&&_ap.Contains(i*6+d)||_en(b,_n[d]))
continue;if(_cl(b)>0){Vector3I _dq=_cD(b)?b.Front:b.Up;if(_n[d]==_dq)_dr(_cD(b)?b.Pos:(b.Min+b.Max)/2+_dq,d);continue;}Vector3I v;for(v.X=b.Min.X;
v.X<=b.Max.X;v.X++)for(v.Y=b.Min.Y;v.Y<=b.Max.Y;v.Y++)for(v.Z=b.Min.Z;v.Z<=b.Max.Z;v.Z++)if(v[d/2]==(d%2==0?b.Max:b.Min)[d/2])_dr(v,d);}_a7.Sort((a,b2)
=>{int _ds=a.Distance.CompareTo(b2.Distance);return _ds!=0?_ds:a.Side.CompareTo(b2.Side);});}void _dr(Vector3I c,int d){Vector3D _eo=Vector3D.Transform(((Vector3D)c+(Vector3D)_n[d]*0.5)*_f.GridSize,
_f.WorldMatrix);_a7.Add(new _cy{Cell=c,Side=d,Distance=Vector3D.DistanceSquared(_cj,_eo)});}int _bM(out Vector3I _j,out Vector3I
_u){return _bM(out _j,out _u,CorridorCellsPerRun);}int _bM(out Vector3I _j,out Vector3I _u,int _ep){_j=_u=Vector3I.Zero;_cB=0;
for(int _dt=0;_dt<_ep&&Budget;){if(_bK>=_a7.Count)return-1;var a=_a7[_bK];Vector3I f=_n[a.Side];if(!_bL){
_a8=a.Cell+f;_cz=_n[(a.Side+2)%6];_cA=_n[(a.Side+4)%6];_do=Vector3I.Min(_f.Min,_B)-1;_dp=Vector3I.Max(_f.Max,_E)+1;_a9=_ba=-Clear;
_bL=true;}if(!_a8.IsInsideInclusiveEnd(_do,_dp)){_j=a.Cell;_u=f;return 1;}_dt++;_cB++;if(_eq(_a8+_cz*_a9+_cA*_ba)){
if(!_bI&&_N<0){_dj=_a8+_cz*_a9+_cA*_ba;_bI=true;}_bK++;_bL=false;continue;}if(++_ba>Clear)
{_ba=-Clear;if(++_a9>Clear){_a9=-Clear;_a8+=f;}}}return 0;}void _d8(){if(_b>=0||_p>=0||!PoseFresh||_C!=0&&_C!=4)return;if(_ai>=0
&&_du!=_X){int _q=_m;_ab();if(_H(_q))_bJ(_q);return;}if(_ai>=0){int _bb=_er();
if(_bb==-2)return;int _O=_ai;_ai=_as=_N=_h=-1;_aM=false;if(_bb>=0){_J.Add(_O);
_aL.Add(_O);_aH="NAJPIERW DOJSCIE DO "+_M(_a[_bb]);if(_aL.Contains(_bb)){_cu("zalezne dojscia");_aC++;
_br="zalezne dojscia";return;}_bJ(_bb);return;}_dv(_O,_dw,_dx);return;}if(_h<0){if(_m<0){if(_L>=0)
return;_ei();_aL.Clear();_J.Clear();int _q=_ac;_ac=-1;if(!_H(_q)||_i.ContainsKey(_q)){int n=0;while(_V<_z.Count
&&(!_H(_z[_V])||_i.ContainsKey(_z[_V]))&&n++<96&&Budget)_V++;if(_V>=_z.Count){_p=-1;_b8=_i.Count;_b9=_dk();
if(_ag>=0)_aH="BRAK DOSTEPNEGO ZADANIA / ZALEGLE "+_i.Count;return;}if(n>=96||!Budget)return;_q=_z[_V++];}_a[_q].S=Look(_a[_q]);
if(!_H(_q)){Sort();return;}_ag=_a5(_q);_cn=_cv(_q);_bJ(_q);}int i=_em();if(i==-2)return;if(i<0){_aC++;
_br=_M(_a[_m])+" / brak polaczenia";_cu("brak dostepnej podpory");return;}_a[i].S=Look(_a[i]);if(!_H(i)){_m=-1;
Sort();return;}_cC(i);}Vector3I c,d;int _A=_bM(out c,out d);if(_A==0)return;if(_A>0){if(_a[_h].S==_c.Missing)_es(_h,c,d);
else _dv(_h,c,d);}else{_aC++;if(_aC<4)_br+=(_aC>1?", ":"")+_M(_a[_h]);_J.Add(_h);
if(_h!=_m)_bJ(_m);else _cu("brak dojscia z 6 stron");_h=-1;}}void _dv(int _O,Vector3I _j,Vector3I
_u){_p=_O;_c0=_j;_c1=_u;_h=-1;_i.Remove(_O);_aJ.Remove(_O);_aH=_p!=_m?"PODPORA DLA "+_M(_a[_m]):_aL.Count>0?"ZACHOWUJE DOJSCIE DO WNETRZA":"";
_m=-1;_b8=0;_b9="";}static bool _en(_x b,Vector3I d){return b.K.Type=="Drill"&&d==b.Front;}static bool _cD(_x b){return b.K.Type==
"CameraBlock";}static int _cl(_x b){if(_cD(b))return 21;if(b.Max-b.Min!=new Vector3I(2))return 0;return b.K.Type=="LargeGatlingTurret"?b.K.Sub==""?31:23:b.K.Type
=="LargeMissileTurret"&&b.K.Sub==""?23:0;}bool _eX(Vector3I c,int d,int _et){int k;for(int n=0;n<6;n++)if(n/2!=d/2&&_aT.TryGetValue(c+_n[d]+_n[n],out k)
&&_a[k].S==_c.Missing&&(_et==2?_cx(_a[k]):_a[k].Max[d/2]>_a[k].Min[d/2]))return false;return true;}bool _cx(_x b){for(int j=0;j<b.Near.Length;
j++){var s=_a[b.Near[j]].S;if(s!=_c.Missing&&s!=_c.Wrong)return true;}return false;}bool _eY(Vector3I c,int d,bool _eu){Vector3I f=_n[d],r=_n[(d+2)%6],
u=_n[(d+4)%6],lo=_f.Min-1,hi=_f.Max+1;if(_eu){c+=f;if(_f.CubeExists(c))return false;}for(c+=f;c.IsInsideInclusiveEnd(lo,hi);c+=f)for(int i=-Clear;i<=
Clear;i++)for(int j=-Clear;j<=Clear;j++)if(_f.CubeExists(c+r*i+u*j))return false;return true;}string _M(_x b){return b.K.Sub.Length>0?b.K.Sub:b.K.Type;}void
_eb(){var sb=new StringBuilder("PROJEKTOR 2.2.1 / WARSTWY OD SRODKA");if(_aa.Length>0)sb.Append(": ").Append(_aa);sb.Append('\n');if(_F.Length>0)sb.Append(_F);
else if(!_y)sb.Append("sprawdzam bloki...");else{int _bN=_a.Count-_a1,un=_bG,_dy=_b7;string _ev="terminal",_ew
="sprawdz projekcje";sb.Append(_U>2?"LISTA NIE PASUJE, nie buduj":_bN==0?"lista wczytana, postaw pierwszy blok":!_Q?"sprawdzam liste...":_bN==_a.Count
?(un>0?"WSZYSTKO STOI, sa niedospawane":"GOTOWE"):"LISTA OK");sb.Append("\nStoi ").Append(_bN).Append(" z ").Append(_a.Count).Append(", projektor: brakuje ").Append(_t.RemainingBlocks);
sb.Append("\n").Append(_dg());if(un>0)sb.Append("\nNiedospawane: ").Append(un).Append(" (").Append(_ev).Append(')');if(_dy>0)sb.Append("\nINNY BLOK W TYM MIEJSCU: ").Append(_dy).Append(" (").Append(_ew).Append(')');
if(_b>=0&&_U<3){var b=_a[_b];sb.Append("\nNastepny: ").Append(_M(b)).Append(", dojscie od ").Append(Side(_aE));for(int i=0;i<b.K.Part.Length;i++)
sb.Append(i==0?"\n  ":", ").Append(_aB[b.K.Part[i]]).Append(' ').Append(b.K.Count[i]);}sb.Append("\nDron: ").Append(_d-_aD>10?"nie melduje pracy":Busy?"spawa "
+_M(_a[_b]):_C==4?"w doku":_C==0?(_b<0?"czeka na zlecenie":"ma zlecenie"):"leci");if(_i.Count>0)sb.Append("\nZALEGLE / PONOWIE: ").Append(_i.Count).Append("\n").Append(_dk());
if(_bN<_a.Count)sb.Append("\nDo postawienia teraz: ").Append(_cZ).Append(" (projektor: ").Append(_t.BuildableBlocksCount).Append(')');}if(_bO.Length>0)
sb.Append("\n").Append(_bO);string t=sb.ToString();_c8=t;_ex(t);}string Side(Vector3I d){var o=_t.Orientation;return d==Base6Directions.GetIntVector(o.Forward)
?"przodu projektora":d==-Base6Directions.GetIntVector(o.Forward)?"tylu projektora":d==Base6Directions.GetIntVector(o.Up)?"gory projektora":d==-Base6Directions.GetIntVector(o.Up)
?"dolu projektora":d==Base6Directions.GetIntVector(o.Left)?"lewej projektora":"prawej projektora";}string _dz="";void _ex(string t){if(t==_dz||Me.SurfaceCount
==0)return;_dz=t;var s=Me.GetSurface(0);s.ContentType=ContentType.TEXT_AND_IMAGE;s.Font="Debug";s.Alignment=TextAlignment.LEFT;s.TextPadding=2;var sb=new StringBuilder();
int _bc=0;var _bd=t.Replace("\n"," \n ").Split(' ');for(int i=0;i<_bd.Length;i++){if(_bd[i]=="\n"){sb.Append('\n');_bc=0;continue;}if(_bc>0&&_bc+_bd[i].Length
>34){sb.Append("\n  ");_bc=2;}sb.Append(_bd[i]).Append(' ');_bc+=_bd[i].Length+1;}Vector2 m=s.MeasureStringInPixels(sb,"Debug",1),v=s.SurfaceSize*0.94f;s.FontSize
=Math.Max(0.3f,Math.Min(2,Math.Min(v.X/Math.Max(1,m.X),v.Y/Math.Max(1,m.Y))));s.WriteText(sb);}bool _aF=true;string[]_bu;int _bP,_D,_cE
=-1,_at,_be;bool _by,_bQ;List<List<int>>_bR=new List<List<int>>();void _d1(){try{for(int n=0;n<ListRowsPerRun&&Budget&&_bP
<_bu.Length;n++,_bP++){var f=_bu[_bP].Trim().Split('|');if(f[0].Length==0)continue;if(f[0]=="WDL1"||f[0]=="WDL2"||f[0]=="WDL3"){if(_D
!=0||f.Length!=4)throw new Exception("naglowek");_bQ=f[0]=="WDL3";_by=f[0]=="WDL2";_aa=f[1];_b1=f[2]=="Large";_D=int.Parse(f[3]);if(_D
<1||_D>30000||(f[2]!="Large"&&f[2]!="Small"))throw new Exception("rozmiar");}else if(_D==0||_cE>=0)throw new Exception("kolejnosc");else if(f[0]
=="C")_aB=f[1].Split(',');else if(f[0]=="T"){var k=new _bo();int _dA=f[1].IndexOf('/');k.Type=f[1].Substring(0,_dA);k.Sub=f[1].Substring(_dA+1);k.Critical=int.Parse(f[3]);
var r=f[2].Split(',');k.Part=new int[r.Length];k.Count=new int[r.Length];for(int j=0;j<r.Length;j++){var q=r[j].Split('*');k.Part[j]=int.Parse(q[0]);k.Count[j]=int.Parse(q[1]);
if(k.Part[j]<0||k.Part[j]>=_aB.Length||k.Count[j]<=0)throw new Exception("komponent");}_b0.Add(k);}else if(f[0]=="B"){var q=f[1].Split(';');if(q.Length!=6)
throw new Exception("wiersz bloku");if(_bQ){Vector3I p=(_a.Count==0?Vector3I.Zero:_a[_a.Count-1].P)+_cF(q[1]);if(q[4].Length!=1)throw new
Exception("orientacja");int _bS=_aN(q[4]);if(_bS<0||_bS>=36)throw new Exception("orientacja");int[]_bf=_ey(q[5],_a.Count);
_a.Add(new _x{K=_b0[_aN(q[0])],P=p,Lo=p+_cF(q[2]),Hi=p+_cF(q[3]),Near=_bf,Look=_n[_bS/6],Head=_n[_bS%6]});_bR.Add(new
List<int>(_bf));}else{Vector3I p=_bz(q[1]);_a.Add(new _x{K=_b0[int.Parse(q[0])],P=p,Lo=_by&&q[2].Length==0?p:_bz(q[2]),Hi=_by&&q[3].Length
==0?p:_bz(q[3]),Near=_da(q[5]),Look=_c9(q[4],0),Head=_c9(q[4],1)});}if(_a.Count>_D)throw new Exception("za duzo blokow");}else if(f[0]=="O"){var q=f[1].Split(';');
var b=_a[int.Parse(q[0])];if(b.Turn>=0)throw new Exception("powtorzony plan");b.Turn=_b2++;b.PlanCell=_bz(q[1]);int d=Array.IndexOf(_c2,q[2]);if(d
<0)throw new Exception("kierunek planu");b.PlanDir=_n[d];}else if(f[0]=="E")_cE=int.Parse(f[1]);else throw new Exception("nieznany wiersz");}if(_bP<_bu.Length)
return;if(_D==0||_cE!=_D||_a.Count!=_D)throw new Exception("lista ucieta: "+_a.Count+"/"+_D);if(_b2!=0&&_b2!=
_D)throw new Exception("plan niepelny");for(int n=0;n<ListRowsPerRun&&Budget&&_at<_a.Count;n++,_at++){var b=_a[_at];if(Vector3I.Min(b.Lo,
b.Hi)!=b.Lo||Vector3I.Dot(b.Look,b.Head)!=0)throw new Exception("geometria");for(int j=0;j<b.Near.Length;j++){int _bg=b.Near[j];if(_bg<0||_bg>=
_D||_bg==_at)throw new Exception("sasiad");if(_bQ){if(_bg<=_at)throw new Exception("kierunek polaczenia");_bR[_bg].Add(_at);
}}}if(_at<_a.Count)return;if(_bQ){for(int n=0;n<ListRowsPerRun&&Budget&&_be<_a.Count;n++,_be++){var _bf=_bR[_be];
_bf.Sort();_a[_be].Near=_bf.ToArray();}if(_be<_a.Count)return;_bR.Clear();}_aF=false;_a1=_a.Count;var a=(Storage
??"").Split('|');if(a.Length==7&&a[0]=="SEAI2"&&a[1]==_aa+_a.Count){_c5(a[2],_R,1);_c5(a[3],_ap,6);int.TryParse(a[4],out _ao);long.TryParse(a[5],out
_I);long.TryParse(a[6],out _W);}}catch(Exception e){_aF=false;_cX="LISTA USZKODZONA: "+e.Message;}}int _aN(string _g){if(_g.Length==0)
return 0;bool _cG=_g[0]=='-';int _A=0;if(_cG&&_g.Length==1)throw new Exception("liczba");for(int i=_cG?1:0;i<_g.Length;i++){char c=_g[i];
int _cH=c>='0'&&c<='9'?c-'0':c>='a'&&c<='z'?c-'a'+10:-1;if(_cH<0||_A>(int.MaxValue-_cH)/36)throw new Exception("liczba");_A=_A*36+_cH;}return
_cG?-_A:_A;}Vector3I _cF(string _g){if(_g.Length==0)return Vector3I.Zero;var _aj=_g.Split(',');if(_aj.Length!=3)throw new Exception("wektor");
return new Vector3I(_aN(_aj[0]),_aN(_aj[1]),_aN(_aj[2]));}int[]_ey(string _g,int _au){if(_g.Length==0)return new int[0];var _aj
=_g.Split(',');var _A=new int[_aj.Length];for(int i=0;i<_aj.Length;i++){int _cI=_aN(_aj[i]);if(_cI<=0||_cI>=_D-_au)throw new Exception("polaczenie");
_au+=_cI;_A[i]=_au;}return _A;}int _K=-1;int _a1,_bG;bool _ch;Vector3I _ad,_ae,_af,
_aZ,_bB,_bC;Dictionary<Vector3I,List<int>>_bh=new Dictionary<Vector3I,List<int>>();Vector3I[]_bT,_bU;bool[]_av;
HashSet<int>_dB=new HashSet<int>(),_aL=new HashSet<int>();List<int>_bi=new List<int>();int _ai=-1,_ak,_as=-1,_N=-1,
_X,_du;bool _bV,_aM;Vector3I _dw,_dx;Vector3I _ez(Vector3I c,int _eA){c[_eA]=int.MinValue;return c;
}void _ee(Vector3I c,int i){for(int a=0;a<3;a++){Vector3I _dC=_ez(c,a);List<int>_k;if(!_bh.TryGetValue(_dC,out _k)){_k=new List<int>();
_bh.Add(_dC,_k);}if(_k.Count==0||_k[_k.Count-1]!=i)_k.Add(i);}}void _ed(){_bx();_bh.Clear();_bT=new Vector3I[_a.Count];
_bU=new Vector3I[_a.Count];_av=new bool[_a.Count];_ab();}void _ab(){_ai=_as=_N=_h=_m=-1;
_aM=false;_aL.Clear();_J.Clear();}bool _dD(_x b,Vector3I _j,Vector3I _u){int a=_u.X!=0?0:_u.Y!=0?1:2,r=(a+1)%3,u=(a+2)%3;
return _j[r]>=b.Min[r]-Clear&&_j[r]<=b.Max[r]+Clear&&_j[u]>=b.Min[u]-Clear&&_j[u]<=b.Max[u]+Clear&&(_u[a]>0?b.Max[a]>_j[a]:b.Min[a]<_j[a]);}void _dd(int
i){if(_av==null)return;_X++;_av[i]=false;var b=_a[i];for(int a=0;a<3;a++){int r=(a+1)%3,u=(a+2)%3;Vector3I v=Vector3I.Zero;v[a]=int.MinValue;
for(v[r]=b.Min[r]-Clear;v[r]<=b.Max[r]+Clear;v[r]++)for(v[u]=b.Min[u]-Clear;v[u]<=b.Max[u]+Clear;v[u]++){List<int>_k;if(!_bh.TryGetValue(v,out _k))
continue;for(int j=0;j<_k.Count;j++){int k=_k[j];if(_av[k]&&_dD(b,_bT[k],_bU[k]))_av[k]=false;if(b.S==_c.Missing)for(int
d=0;d<6;d++)_ap.Remove(k*6+d);}}}}void _es(int _O,Vector3I _j,Vector3I _u){_ai=_O;_dw=_j;_dx=_u;_ak=0;_as=-1;
_du=_X;_dB.Clear();_bi.Clear();var b=_a[_O];for(int a=0;a<3;a++){int r=(a+1)%3,u=(a+2)%3;Vector3I v=Vector3I.Zero;
v[a]=int.MinValue;for(v[r]=b.Min[r]-Clear;v[r]<=b.Max[r]+Clear;v[r]++)for(v[u]=b.Min[u]-Clear;v[u]<=b.Max[u]+Clear;v[u]++){List<int>_k;if(!_bh.TryGetValue(v,out
_k))continue;for(int j=0;j<_k.Count;j++){int k=_k[j];if(k!=_O&&_H(k)&&_dB.Add(k))_bi.Add(k);}}}}bool _eq(Vector3I c){if(_N>=0
&&c.IsInsideInclusiveEnd(_a[_N].Min,_a[_N].Max))return true;return _f.CubeExists(c);}int _er(){int _cJ=0;while(_ak<_bi.Count
&&Budget&&_cJ<CorridorCellsPerRun){int i=_bi[_ak];if(!_H(i)){_ak++;continue;}if(_as<0){if(_av[i]&&!_dD(_a[_ai],_bT[i],_bU[i]))
{_ak++;continue;}_as=i;_bV=false;_N=_ai;_aM=true;_cC(i);}Vector3I _j,_u;int _A=_bM(out
_j,out _u,CorridorCellsPerRun-_cJ);_cJ+=_cB;if(_A==0)return-2;if(_A>0){_av[i]=true;_bT[i]=_j;_bU[i]=_u;if(_bV)
{_N=-1;_aM=false;return i;}_ak++;_as=-1;}else if(!_bV){_bV=true;_N=-1;_cC(i);}else{
_ak++;_as=-1;}}_N=-1;_aM=false;return _ak<_bi.Count?-2:-1;}const string _bj="[SEAI GPS BEGIN]",_bk="[SEAI GPS END]";
bool _bw;double _dE;string _bO="";void _ea(){if(_bw||_d>=_dE)_eB();}string _dZ(string _g){_g=_g??"";
int a=_g.IndexOf(_bj,StringComparison.Ordinal);if(a<0)return _g;int b=_g.IndexOf(_bk,a+_bj.Length,StringComparison.Ordinal);if(b<0)return _g;
return _g.Remove(a,b+_bk.Length-a);}void _dF(StringBuilder sb,string _aw,Vector3D _j){Vector3D p=Vector3D.Transform(_j*_f.GridSize,_f.WorldMatrix);
var _cK=System.Globalization.CultureInfo.InvariantCulture;sb.Append("GPS:SEAI ").Append(_aw).Append(':').Append(p.X.ToString("0.00",_cK)).Append(':').Append(p.Y.ToString("0.00",_cK)).Append(':')
.Append(p.Z.ToString("0.00",_cK)).Append(":\n");}void _eB(){if(_f==null||!_y||_K>=0)return;_dE=_d+5;var sb=new StringBuilder(_bj+"\nGPS zaleglych blokow / pozycja w chwili eksportu.\nCEL = brakujacy/niedokonczony blok. PRZESZKODA = zajeta komorka na najblizszym sprawdzonym podejsciu.\nTo wskazanie miejsca, nie lista wszystkich blokow do usuniecia.\nSkopiuj linie GPS do Terminal > GPS > Nowy ze schowka; Pokaz na HUD.\n");
int n=0;bool _dG=_i.Count>0&&_aK!=_X;foreach(var _S in _i){if(_aK!=_X)break;int i=_S.Key;
if(!_H(i))continue;Vector3I _aO;bool _dH=_aJ.TryGetValue(i,out _aO);if(_dH&&!_f.CubeExists(_aO)){_dG=true;
continue;}if(n++>=8){n=8;sb.Append("Pierwsze 8 zaleglych. Po odslonieciu powtorz gps.\n");break;}var b=_a[i];sb.Append('#').Append(i).Append(" WARSTWA ").Append(_a5(i)+1).Append(' ').Append(_M(b)).Append(" / ").Append(_S.Value).Append('\n');
_dF(sb,"B"+i+" CEL",((Vector3D)b.Min+(Vector3D)b.Max)*0.5);if(_dH)_dF(sb,"B"+i+" PRZESZKODA",_aO);}if(_dG)sb.Append("Geometria zmieniona: nieaktualne wskazania usuniete, trwa ponowna ocena dojscia.\n");
else if(n==0)sb.Append("Brak aktualnych zablokowanych celow. Stare wspolrzedne wyczyszczone.\n");sb.Append(_bk);string _al=Me.CustomData??"";int a=_al.IndexOf(_bj,StringComparison.Ordinal),
z=a<0?-1:_al.IndexOf(_bk,a+_bj.Length,StringComparison.Ordinal);if(a>=0&&z<0){_bO="GPS: napraw niezamknieta sekcje GPS w Custom Data";_bw=false;
return;}string _dI=a>=0?_al.Substring(0,a)+sb+_al.Substring(z+_bk.Length):_al+(_al.EndsWith("\n")||_al.Length==0?"":"\n")+sb;if(_dI!=_al)
Me.CustomData=_dI;_bO="GPS AUTO: "+n+" celow w Custom Data tego PB / gps = odswiez teraz";_bw=false;}List<IMyCockpit>_aP=new List<IMyCockpit>();
List<IMyBatteryBlock>_cL=new List<IMyBatteryBlock>();List<int>_ax=new List<int>();List<int>_aQ=new List<int>();Dictionary<int,int>_bW
=new Dictionary<int,int>();IMyCockpit _P;double _dJ=-99,_dK=-99;string _aX="";static Color _r=new Color(225,240,245),_T=new Color(45,215,240),
_bl=new Color(65,235,150),_v=new Color(255,195,55),_cM=new Color(255,85,70),_ay=new Color(125,155,175),_az=new Color(5,12,20),_cN=new Color(28,55,72);
bool _cO(IMyTerminalBlock b){return b!=null&&!b.Closed&&b.CubeGrid==Me.CubeGrid;}bool _bX(IMyCockpit c){var p=c as IMyTextSurfaceProvider;return _cO(c)
&&c.IsFunctional&&p!=null&&p.SurfaceCount>0;}void _eC(){_dK=_d;GridTerminalSystem.GetBlocksOfType(_aP,c=>_bX(c));GridTerminalSystem.GetBlocksOfType(_cL,b=>_cO(b));
IMyCockpit _dL=null;int _cP=0;for(int i=0;i<_aP.Count;i++)if((_aP[i].CustomName??"").IndexOf(CockpitTag,StringComparison.OrdinalIgnoreCase)>=0){_dL=_aP[i];
_cP++;}if(_cP==1)_P=_dL;else if(_cP>1)_P=null;else if(!_bX(_P))_P=_aP.Count==1?_aP[0]:null;_aX=_P==null?"LCD: nazwij jeden kokpit "+CockpitTag:"";
}void _cg(){if(!CockpitDisplays||_d-_dJ<1||Runtime.CurrentInstructionCount>Runtime.MaxInstructionCount*0.65)return;_dJ=_d;try{if(_d-_dK>=10
||_P!=null&&!_bX(_P))_eC();if(!_bX(_P))return;_eD();bool _dM=AutoCockpitLayout&&_P.BlockDefinition.SubtypeName=="LargeBlockCockpitSeat";
_bm(ScreenBuild,0);_bm(ScreenDrone,1);_bm(ScreenGps,2);_bm(_dM&&ScreenParts>=0?5:ScreenParts,3);_bm(ScreenPower,4);if(_dM)_eE(3);
_aX="";}catch(Exception){_aX="LCD: blad rysowania; budowa dziala dalej";}}bool HudRadio{get{return _I!=0&&_d-_a3<3;}}bool HudReady{get{return!_aF
&&_K<0&&_y&&_F.Length==0;}}string _dN(){if(_aF)return"WCZYTUJE BLUEPRINT";if(_K>=0)return"USTAWIAM LISTE";if(_F.Length>0)return
_F;if(!_y)return"SPRAWDZAM BLOKI";if(_U>2)return"LISTA NIE PASUJE";if(!_Q&&!_bq)return"POROWNUJE Z PROJEKTOREM";if(_b>=0)return"ZADANIE #"+_b;return
_i.Count>0?"ZALEGLE: "+_i.Count+" / PONOWIE":"OCZEKIWANIE NA ZLECENIE";}string _eF(){if(!HudRadio)return"BRAK SYGNALU";switch(_C)
{case-1:return"AUTOMAT STOP";case 0:return _b>=0?"LOT DO BLOKU":"CZEKA NA BLOK";case 1:return"PODEJSCIE";case 2:return"SPAWANIE";case 3:return"WYCOFANIE";case 4:return
"W DOKU";default:return"LOT / OBSLUGA DOKU";}}void _eD(){_ax.Clear();if(!HudReady||_f==null||_aK!=_X)return;foreach(var _S
in _i){int i=_S.Key;if(!_H(i))continue;Vector3I _aO;if(_aJ.TryGetValue(i,out _aO)&&!_f.CubeExists(_aO))continue;_ax.Add(i);
if(_ax.Count>=8)break;}}void _bm(int _cQ,int _w){var p=_P as IMyTextSurfaceProvider;if(p==null||_cQ<0||_cQ>=p.SurfaceCount)return;var s=p.GetSurface(_cQ);
if(s==null)return;s.ContentType=ContentType.SCRIPT;s.Script="";s.ScriptBackgroundColor=_az;var v=new RectangleF((s.TextureSize-s.SurfaceSize)/2,s.SurfaceSize);
using(var f=s.DrawFrame()){f.Add(new MySprite());_Y(f,v,0.5f,0.5f,1,1,_az);_Y(f,v,0.5f,0.012f,0.94f,0.012f,_w==2?_v:_T);string _eG=_w==0?"KONTROLA BUDOWY":_w==1?"SPAWARKA":_w==2?"ZALEGLE / GPS":_w==3?"MATERIALY":"BATERIE";
_cR(f,v,_w,0.07f,0.07f,0.075f,_w==2?_v:_T);_e(f,s,v,_eG,0.07f,0.075f,_w==2?_v:_T,true);for(int i=0;i<3;i++)_Y(f,v,0.90f+i*0.025f,0.09f-i*0.012f,0.016f,0.025f+i*0.024f,HudRadio?_bl:_cN);
if(!HudRadio)_aR(f,s,"X",v.X+v.Width*0.93f,v.Y+v.Height*0.07f,v.Width*0.09f,v.Height*0.09f,_cM,TextAlignment.CENTER);_Y(f,v,0.5f,0.135f,0.92f,0.003f,_cN);
if(_w==0)_eH(f,s,v);else if(_w==1)_eI(f,s,v);else if(_w==2)_eJ(f,s,v);else if(_w==3)_eK(f,s,v);else _eL(f,s,v);}}void _eH(MySpriteDrawFrame
f,IMyTextSurface s,RectangleF v){_e(f,s,v,_aa.Length>0?_aa:"BLUEPRINT",0.20f,0.07f,_ay);if(!HudReady){_e(f,s,v,"...",0.40f,0.24f,_v);_e(f,s,v,_dN(),0.65f,0.11f,_v);
return;}int _bY=_a.Count,_dO=Math.Max(0,_bY-_a1);double _am=_bY>0?(double)_dO/_bY:0;_e(f,s,v,(_am*100).ToString("0.0")+"%",0.37f,0.24f,_T);
_Y(f,v,0.5f,0.535f,0.90f,0.035f,_cN);float _Z=(float)MathHelper.Clamp(_am,0,1)*0.90f;if(_Z>0)_Y(f,v,0.05f+_Z/2,0.535f,_Z,0.035f,_T);_e(f,s,v,"STOI "+_dO+" / "+_bY+" BLOKOW",0.64f,0.10f,_r);
int _eM=_E[_o]-_B[_o]+1;_e(f,s,v,_ag<0?"WARSTWA: --":"WARSTWA "+(_ag+1)+" / "+_eM,0.77f,0.10f,_r);_e(f,s,v,_dN(),0.91f,0.08f,_U>2?_cM:_v);
}void _eI(MySpriteDrawFrame f,IMyTextSurface s,RectangleF v){_e(f,s,v,_eF(),0.27f,0.15f,HudRadio?_bl:_v);_e(f,s,v,HudRadio?_eN(Vector3D.Distance(_cj,Me.GetPosition())):"--",0.48f,0.20f,_r);
_e(f,s,v,"OD STANOWISKA",0.62f,0.075f,_ay);_e(f,s,v,_I==0?"BRAK ZGLOSZENIA":"OSTATNI SYGNAL "+Math.Max(0,_d-_a3).ToString("0.0")+" s",0.76f,0.085f,_r);
_e(f,s,v,_b>=0?"PRZYDZIELONY BLOK #"+_b:"CZEKA NA ZADANIE",0.91f,0.09f,_T);}void _eJ(MySpriteDrawFrame f,IMyTextSurface s,RectangleF v){if(_ax.Count==0)
{bool _cS=_i.Count>0;_e(f,s,v,_cS?"OCENA":"BRAK",0.40f,0.21f,_cS?_v:_bl);_e(f,s,v,!HudReady?"CZEKAM NA SKAN":_cS?"PONOWNE SPRAWDZANIE DOJSCIA":"ZABLOKOWANYCH CELOW",0.61f,0.09f,_r);
_e(f,s,v,"GPS W CUSTOM DATA PB",0.88f,0.075f,_ay);return;}int _w=(int)(_d/8)%_ax.Count,i=_ax[_w];var b=_a[i];_e(f,s,v,_i.Count+" ZALEGLE",0.22f,0.10f,_v);
_cR(f,v,2,0.5f,0.37f,0.15f,_v);_e(f,s,v,"B"+i,0.56f,0.23f,_r);_e(f,s,v,_dP(_M(b)),0.72f,0.09f,_ay);_e(f,s,v,"GPS W PB / "+(_w+1)+" z "+_ax.Count,0.90f,0.10f,_v);
}void _eK(MySpriteDrawFrame f,IMyTextSurface s,RectangleF v){int id=_b>=0?_b:_p;if(!HudReady||id<0||id>=_a.Count){_e(f,s,v,"BRAK",0.40f,0.18f,_ay);
_e(f,s,v,"AKTUALNEGO ZLECENIA",0.58f,0.075f,_r);_e(f,s,v,"NIEDOSPAWANE URZADZENIA",0.78f,0.06f,_ay);_e(f,s,v,HudReady?_bG.ToString():"--",0.9f,0.14f,_v);
return;}var b=_a[id];_e(f,s,v,"BLOK #"+id,0.22f,0.12f,_T);_e(f,s,v,_dP(_M(b)),0.34f,0.10f,_r);_aQ.Clear();_bW.Clear();for(int
k=0;k<b.K.Part.Length;k++){int _cT=b.K.Part[k],_dQ;if(!_bW.TryGetValue(_cT,out _dQ))_aQ.Add(_cT);_bW[_cT]=_dQ+b.K.Count[k];
}if(_aQ.Count==0)return;int pg=(int)(_d/4)%_aQ.Count,_dR=_aQ[pg];string _aw=_aB[_dR];float d=Math.Min(v.Width,v.Height)*0.23f;_s(f,"MyObjectBuilder_Component/"+_aw,v.X+v.Width*0.27f,v.Y+v.Height*0.52f,d,d,_r);
_aR(f,s,_bW[_dR].ToString(),v.X+v.Width*0.67f,v.Y+v.Height*0.52f,v.Width*0.49f,v.Height*0.24f,_T,TextAlignment.CENTER);_e(f,s,v,_eO(_aw),0.73f,0.12f,_r);
_e(f,s,v,"RECEPTURA / "+(pg+1)+" z "+_aQ.Count,0.92f,0.085f,_T);}void _eL(MySpriteDrawFrame f,IMyTextSurface s,RectangleF v){double _dS=0,_aS=0,_dT=0,_dU=0;
for(int i=0;i<_cL.Count;i++){var b=_cL[i];if(!_cO(b)||!b.IsFunctional)continue;_dS+=b.CurrentStoredPower;_aS+=b.MaxStoredPower;_dT+=b.CurrentInput;
_dU+=b.CurrentOutput;}double _bZ=_dT-_dU;float _am=_aS>0?(float)MathHelper.Clamp(_dS/_aS,0,1):0;Color c=_aS<=0?_ay:_am<=0.25f?_cM:_am<=0.5f?_v:_bl;
_cU(f,v,0.49f,0.40f,0.82f,0.36f,0.035f,_r);_Y(f,v,0.925f,0.40f,0.05f,0.14f,_r);_cU(f,v,0.49f,0.40f,0.79f,0.31f,0.024f,_az);float _Z=0.77f*_am;if(_Z>0)
{_cU(f,v,0.105f+_Z/2,0.40f,_Z,0.29f,0.02f,c);if(_bZ>0.0005&&_am<0.999f){float _cV=Math.Min(0.06f,_Z),x=0.105f+_cV/2+(_Z-_cV)*(float)((_d%4)/4);
_Y(f,v,x,0.28f,_cV,0.015f,_r);}}string _dV=_aS>0?(_am*100).ToString("0")+"%":"--";for(int i=0;i<4;i++)_aR(f,s,_dV,v.X+v.Width*0.49f+(i<2?(i==0?-1:1)*v.Width*0.004f:0),v.Y+v.Height*0.40f+(i>=2?(i==2?-1:1)*v.Height*0.006f:0),v.Width*0.73f,v.Height*0.24f,_az,TextAlignment.CENTER);
_aR(f,s,_dV,v.X+v.Width*0.49f,v.Y+v.Height*0.40f,v.Width*0.73f,v.Height*0.24f,_r,TextAlignment.CENTER);_e(f,s,v,_aS<=0?"BRAK BATERII":(_bZ>0.0005?"LADUJE ":_bZ<-0.0005?"POBOR ":"BILANS ")+_eP(Math.Abs(_bZ)),0.70f,0.13f,_r);
bool on=_t!=null&&!_t.Closed&&_t.IsWorking;_e(f,s,v,"PROJEKTOR "+(on?"ON":"OFF"),0.89f,0.11f,on?_bl:_v);}void _eE(int _au){var p=_P
as IMyTextSurfaceProvider;if(p==null||_au<0||_au>=p.SurfaceCount)return;var s=p.GetSurface(_au);if(s==null)return;s.ContentType=ContentType.SCRIPT;s.Script="";
s.ScriptBackgroundColor=_az;var v=new RectangleF((s.TextureSize-s.SurfaceSize)/2,s.SurfaceSize);using(var f=s.DrawFrame()){f.Add(new MySprite());_Y(f,v,0.5f,0.5f,1,1,_az);
Color c=HudRadio?_T:_v;_cR(f,v,1,0.18f,0.36f,0.31f,c);_aR(f,s,_b>=0?"B"+_b:"--",v.X+v.Width*0.63f,v.Y+v.Height*0.36f,v.Width*0.67f,v.Height*0.36f,_r,TextAlignment.CENTER);
string _eQ=!HudRadio?"BRAK RADIA":_C==2?"SPAWA":_C==4?"W DOKU":_C<0?"STOP":_C==3?"WYCOFUJE":"PRACA";_e(f,s,v,_eQ,0.79f,0.19f,c);
}}string _eO(string _aw){switch(_aw){case"SteelPlate":return"PLYTY STALOWE";case"InteriorPlate":return"PLYTY WEWNETRZNE";case"Construction":return"KOMP. KONSTRUKCYJNE";
case"SmallTube":return"MALE RURY";case"LargeTube":return"DUZE RURY";case"Motor":return"SILNIKI";case"Computer":return"KOMPUTERY";case"MetalGrid":return"SIATKI METALOWE";
case"Display":return"WYSWIETLACZE";case"PowerCell":return"OGNIWA ENERGII";case"SolarCell":return"OGNIWA SLONECZNE";case"BulletproofGlass":return"SZKLO PANCERNE";
}return _aw;}string _dP(string s){return s.Replace("ArmorBlock","Pancerz").Replace("ArmorSlope","Pancerz skos").Replace("LargeBlock","").Replace("SmallBlock","").Replace("Large","").Replace("Conveyor","Conveyor ");
}string _eN(double d){return d>=1000?(d/1000).ToString("0.00")+" km":d.ToString("0.0")+" m";}string _eP(double p){return p>=1?p.ToString("0.00")+" MW":(p*1000).ToString("0")+" kW";
}void _Y(MySpriteDrawFrame f,RectangleF v,float x,float y,float w,float h,Color c){f.Add(new MySprite(SpriteType.TEXTURE,"SquareSimple",new Vector2(v.X+v.Width*x,v.Y+v.Height*y),new
Vector2(v.Width*w,v.Height*h),c));}void _cU(MySpriteDrawFrame f,RectangleF v,float x,float y,float w,float h,float _eR,Color c){x=v.X+v.Width*x;y=v.Y+v.Height*y;
w*=v.Width;h*=v.Height;float r=Math.Min(v.Height*_eR,Math.Min(w,h)/2);if(w>2*r)_s(f,"SquareSimple",x,y,w-2*r,h,c);if(h>2*r)_s(f,"SquareSimple",x,y,w,h-2*r,c);
for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2)_s(f,"Circle",x+a*(w/2-r),y+b*(h/2-r),2*r,2*r,c);}void _e(MySpriteDrawFrame f,IMyTextSurface s,RectangleF v,string
_g,float y,float _eS,Color c,bool _cW=false){_aR(f,s,_g,v.X+v.Width*(_cW?0.13f:0.5f),v.Y+v.Height*y,v.Width*(_cW?0.70f:0.92f),v.Height*_eS,c,_cW?TextAlignment.LEFT:TextAlignment.CENTER);
}void _aR(MySpriteDrawFrame f,IMyTextSurface s,string _g,float x,float y,float w,float h,Color c,TextAlignment _eT){Vector2 _aA=s.MeasureStringInPixels(new
StringBuilder(_g),"White",1);if(_aA.X<=0||_aA.Y<=0||w<=0||h<=0)return;float _dW=Math.Min(w/_aA.X,h/_aA.Y);f.Add(new MySprite(SpriteType.TEXT,_g,new Vector2(x,y-_aA.Y*_dW/2),null,c,"White",_eT,_dW));
}void _s(MySpriteDrawFrame f,string _eU,float x,float y,float w,float h,Color c,float _eV=0){f.Add(new MySprite(SpriteType.TEXTURE,_eU,new Vector2(x,y),new
Vector2(w,h),c,null,TextAlignment.CENTER,_eV));}void _cR(MySpriteDrawFrame f,RectangleF v,int _bn,float cx,float cy,float _aA,Color c){float x=v.X+v.Width*cx,y=v.Y+v.Height*cy,d=Math.Min(v.Width,v.Height)*_aA;
if(_bn==0||_bn==3){int n=_bn==0?3:2;for(int a=0;a<n;a++)for(int b=0;b<n;b++)_s(f,"SquareSimple",x+(a-(n-1)*0.5f)*d/n,y+(b-(n-1)*0.5f)*d/n,d/n*0.72f,d/n*0.72f,c);
}else if(_bn==1){_s(f,"SquareSimple",x,y,d*0.22f,d*0.85f,c,0.65f);_s(f,"CircleHollow",x+d*0.25f,y-d*0.32f,d*0.45f,d*0.45f,c);_s(f,"SquareSimple",x-d*0.25f,y+d*0.32f,d*0.4f,d*0.24f,c,0.65f);
}else if(_bn==2){_s(f,"CircleHollow",x,y,d*0.75f,d*0.75f,c);_s(f,"SquareSimple",x,y,d*0.18f,d*0.18f,c);for(int a=-1;a<=1;a+=2){_s(f,"SquareSimple",x+a*d*0.47f,y,d*0.25f,d*0.09f,c);
_s(f,"SquareSimple",x,y+a*d*0.47f,d*0.09f,d*0.25f,c);}}else{_s(f,"SquareSimple",x,y,d,d*0.65f,c);_s(f,"SquareSimple",x,y,d*0.78f,d*0.43f,_az);_s(f,"SquareSimple",x+d*0.57f,y,d*0.14f,d*0.28f,c);
_s(f,"SquareSimple",x-d*0.12f,y,d*0.5f,d*0.28f,c);}}const string _dY=@"WDL3|MAS_MobileBase v_1_0|Large|2319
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
