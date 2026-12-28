// SEAI / MINEREK 3.5.9 / KOPANIE + RADIO DOK + RADAR 3x3
// ARGUMENTY (Run / Uruchom):
// start - odlot, skan przodem, kopanie, powrot do matki.
// kop - kop z BIEZACEJ pozycji i w BIEZACYM kierunku; bez szukania.
// stop - przerwij automat, hamuj, oddaj sterowanie.
// reset - zapomnij zadanie; mapa, zloza i dok zostaja.
// kontynuuj - wznow po stop (do ponownej kompilacji).
// dock - wycofaj sie i zadokuj; zostan u matki.
// log - zapisz ostatni przebieg lotu w Custom Data tego PB, bez zatrzymywania.
// kop uran / start uran - lec do zapisanego zloza.
// Surowce: uran, zelazo, nikiel, kobalt, srebro, zloto, krzem, magnez, platyna, lod, kamien.
// Historia w Storage PB. Reczny lot: celuj przodem, skany zapisuja asteroidy.
// Wszystkie kamery grida: auto ON + raycast, takze [ZOOM]. Zoom i limity bez zmian.
// Radar: 9 przezroczystych LCD 3x3 przed kokpitem, ta sama orientacja.
// Kolejnosc reczna: [SEAI] RADAR 1..9, od lewego gornego rzedami.
// Kompilacja NIE uruchamia lotu. Wklej CALY Script.cs.
// Opis ustawien: Source.cs / MINER.md.
static readonly double NavSearchRadius=10000;// Maksymalna odleglosc poszukiwania od ostatniej znanej matki (metry).
static readonly double NavScanRange=3000;// Dlugosc promienia pomiaru, NIE ustawienie kamery. Limit kamery pozostaje bez zmian.
static readonly double NavMaxSpeed=50;// m/s w wolnej przestrzeni; masa, ciag i skany ograniczaja predkosc.
static readonly double NavApproachSpeed=5;// m/s na koncowym dolocie do asteroidy; hamuje przed punktem startu kopania.
const string MapLcdName="";// Puste: [SEAI] MAP albo dolny z dwoch LCD. Gorny pokazuje cargo/status.
const int MapMaxAsteroids=512;// Historia w Storage PB; pelna mapa nie usuwa starych wpisow.
// USTAWIENIA KOPANIA: pierwszy otwor tutaj; 4 = 2x2, 9 = 3x3, 25 = 5x5.
const double MinerDepth=30;// Metry OD POZYCJI STARTU; wspolna plaszczyzna dna wszystkich otworow.
const int MinerHoles=9;// 1..100. 9 = kwadrat 3x3; 100 = 10x10.
const double MinerSpacing=0;// Metry miedzy osiami. 0 = obrys statku + 0.5 m.
static readonly bool MinerRequireTunnelCoverage=false;// Blokady gabarytow OFF; true sprawdza przekroj i wystajacy dziob.
const double MinerDigSpeed=0.25;// m/s; do 0.5. Powolne kopanie do przodu.
const double MinerReturnSpeed=0.6;// m/s; do 1. Cofanie oraz przesuwanie.
const double MinerCargoLimit=0.90;// Powrot przy 90% kontenerow LUB wiertel; pojemnosci liczone osobno.
const double MinerBatteryReserve=0.25;// Powrot przy 25% energii.
const string MinerCameraName="";// Puste = automatyczny wybor przedniej kamery; moze byc ich kilka.
const string MinerSensorName="";// Puste = jedyny czujnik; przeznacz go dla tego PB.
static readonly bool DockAfterMining=true;// Po osiagnieciu limitu zasobow i wycofaniu; matka z protokolem PaoloDock.
static readonly bool CycleResumeMining=true;// Po rozladunku i naladowaniu wraca do przerwanego otworu.
const string DockChannel="PaoloDock";
static readonly long DockBaseId=0;// 0 = pierwsza odpowiadajaca matka; zapamietana w Storage.
const string DockConnectorName="";// Puste = jedyny tylny konektor Minerka.
// Kamery: auto ON + raycast. Limity, zoom i ustawienia anten bez zmian (PVP).
const double DockSearchDistance=30;// Odleglosc oczekiwania przed portem; dolot bez limitu zasiegu.
const double DockMaxSpeed=100;// m/s w dalekim powrocie; hamowanie z aktualnej masy i ciagu.
const double DockTransitSpeed=10;// m/s przy obchodzeniu matki, przed ustawieniem do portu.
const double DockApproachSpeed=1.5;// m/s przy podejsciu do portu.
const double DockFinalSpeed=.3;// m/s na ostatnich 3 m; protokol matki ogranicza koncowke do 0.3.
// 6 kierunkow kamer, 1 czujnik, tylny konektor, antena; matka: PaoloDock.
// Po kompilacji STOP. Wklej calosc. Instrukcja: MINER.md. LCD kontenera: [SEAI] CARGO.
const string CockpitName="";// Puste: glowny, sterowany albo jedyny kokpit.
const string CargoLcdName="";// Puste: jedyny LCD lub LCD z [SEAI] CARGO w nazwie; mozna wpisac dokladna nazwe.
readonly int ScreenIndex=0;// Srodek: ladownia.
readonly int BatteryScreenIndex=1;// Lewy: bateria.
readonly int ResourceScreenIndex=2;// Prawy: jeden zasob naraz.
readonly bool IncludeDrills=false;// true: licz tez zawartosc i pojemnosc wiertel.
const double PageSeconds=5;
const int RowsPerPage=1;
const int MaxTransferChecksPerRun=32;
const double BatterySampleSeconds=5;
const double BatteryRateEpsilon=0.00001;// MW; 10 W = bilans praktycznie zerowy.
readonly List<IMyBatteryBlock>batteries=new List<IMyBatteryBlock>();
readonly List<IMyCargoContainer>containers=new List<IMyCargoContainer>();
readonly List<IMyShipDrill>drills=new List<IMyShipDrill>();
readonly List<IMyCockpit>cockpits=new List<IMyCockpit>();
readonly List<IMyTextPanel>cargoLcds=new List<IMyTextPanel>();
readonly List<IMyShipDrill>lcdDrills=new List<IMyShipDrill>();
readonly List<MyInventoryItem>items=new List<MyInventoryItem>();
readonly Dictionary<MyItemType,double>totals=new Dictionary<MyItemType,double>();
readonly List<ResourceRow>rows=new List<ResourceRow>();
readonly List<IMyShipConnector>connectors=new List<IMyShipConnector>();
readonly List<IMyShipConnector>batteryDocks=new List<IMyShipConnector>();
readonly List<IMyCargoContainer>unloadTargets=new List<IMyCargoContainer>();
readonly List<UnloadStack>unloadStacks=new List<UnloadStack>();
readonly Color background=new Color(0,0,0);
readonly Color white=new Color(225,241,252);
readonly Color cyan=new Color(75,220,255);
readonly Color green=new Color(100,245,164);
readonly Color amber=new Color(255,195,70);
readonly Color red=new Color(255,100,100);
readonly Color panel=new Color(4,8,12);
readonly Color dim=new Color(160,186,202);
readonly StringBuilder measure=new StringBuilder();
Vector2 origin;
float scale,canvasHeight;
IMyTextSurface screen;
IMyCockpit selectedCockpit;
double stored,maxStored,input,output,usedVolume,maxVolume;
double pageTime;
int page;
bool autoUnload;
long unloadCursor,lastDockGrid;
string unloadStatus="AUTO ROZLADUNEK: GOTOWY";
int batteryCount,disabledBatteries,rechargeBatteries;
double batterySampleAge,batterySampleStored,batteryRateMW;
bool batterySampleStarted,batteryEstimateReady;
string batteryKey="",batterySampleKey="";
class ResourceRow
{
public string Name;
public string Key;
public double Amount;
public bool Mass;
}
class UnloadStack
{
public IMyCargoContainer Source;
public int InventoryIndex;
public uint ItemId;
}
public Program()
{
autoUnload=(Storage??"").Split('\n')[0]!="unload=off";
Runtime.UpdateFrequency=UpdateFrequency.Update100;
DockLoad();
CycleRecover();
MapLoad();
FlightLoad();
MinerRecover();
NavDiscover();NavResetProbes();
FlightAdd("BOOT 3.5.9");
if(minerMessage!="GOTOWY / start")minerLcdUntil=15;
}
public void Save(){Storage=(autoUnload?"unload=on":"unload=off")+DockStorage()+CycleStorage()+MapStorage()+FlightStorage()+MinerOwnership();}
public void Main(string argument,UpdateType updateSource)
{
try
{
double dt=Math.Max(0,Runtime.TimeSinceLastRun.TotalSeconds);
minerClock+=dt;
minerDashboardAge+=dt;
bool wasMining=minerActive;
bool wasDocking=dockActive;
bool wasCycling=cycleStage>1;
bool wasNavigating=navStage!=NavStage.Off;
string previousMessage=minerMessage;
string minerArgument=(argument??"").Trim().ToLowerInvariant();
if(minerArgument.Length>0)FlightAdd("CMD "+minerArgument);
NavCommand(minerArgument);
DockRadioTick();
MinerTick(wasMining?dt:0);// Do not count the idle Update100 interval as a flight outage.
NavAfterMine(wasMining);
if(wasMining&&!minerActive&&minerMission!=null&&minerMission.Phase==MinerPhase.Done&&dockPending)
{dockPending=false;DockStart();if(!dockActive)CycleCancel();}
DockTick(wasDocking?dt:0);
CycleTick(wasCycling?dt:0);
NavTick(wasNavigating?dt:0);
FlightTick();
bool minerNotice=previousMessage!=minerMessage||(wasMining&&!minerActive)||
minerArgument=="miner"||minerArgument=="start"||minerArgument=="stop"||
minerArgument=="back"||MinerContinueCommand(minerArgument)||minerArgument.StartsWith("miner ")||minerArgument.StartsWith("dock");
if(minerNotice)minerLcdUntil=!dockActive&&minerMessage.StartsWith("DOK: ")&&!minerMessage.StartsWith("DOK: POLACZONY")?double.MaxValue:minerClock+15;
if(minerDashboardAge>=1.5||!string.IsNullOrEmpty(argument)||minerNotice)
{
MapTick();RunDashboard("",minerDashboardAge);
minerDashboardAge=0;
}
Echo("MINER: "+minerMessage+(minerMission==null?"":"\n"+MinerProgress())+"\nObrys szer/wys/dl: "+
minerWidth.ToString("0.00")+" / "+minerHeight.ToString("0.00")+" / "+minerLength.ToString("0.00")+
" m | Krok: "+minerStep.ToString("0.00")+" m\n"+
"Wiertla: "+minerDrills.Count+" | Kamera: "+MinerLcdBlock(minerCamera)+" | Czujnik: "+MinerLcdBlock(minerSensor));
Echo("LOG: "+flightRows.Count+" / argument log -> Custom Data PB");
}
catch(Exception ex)
{
FlightAdd("EXCEPTION "+ex.Message);
dockActive=dockPending=false;
navStage=NavStage.Off;navRun=false;
MinerStop("BLAD SKRYPTU / STERUJ RECZNIE");
throw;
}
}
// Bounded flight recorder. Storage keeps history across recompiles; export only
// replaces our own marked section of this PB's CustomData. No radio telemetry.
readonly List<string>flightRows=new List<string>();
long flightSequence;
double flightSample=-1e9,flightRayTime=-1e9;
string flightState="",flightRay="none";
Vector3D flightDesired,flightTarget;
string FlightVector(Vector3D v){return string.Format(System.Globalization.CultureInfo.InvariantCulture,"{0:0.00},{1:0.00},{2:0.00}",v.X,v.Y,v.Z);}
string FlightState(){return "M="+(minerMission==null?"-":minerMission.Phase+"/"+(minerMission.Hole+1)+"/"+minerMission.ShiftLeg)+" D="+dockPhase+" N="+navStage+" C="+cycleStage+" own="+minerOwned;}
void FlightKeep(string row){flightRows.Add(row.Length>620?row.Substring(0,620):row);if(flightRows.Count>96)flightRows.RemoveAt(0);}
void FlightLoad()
{
foreach(var row in (Storage??"").Split('\n'))if(row.StartsWith("FL1|"))
{var p=row.Split('|');long n;if(p.Length>3&&long.TryParse(p[1],out n)&&n>=0){FlightKeep(row);flightSequence=Math.Max(flightSequence,n);}}
}
string FlightStorage(){return flightRows.Count==0?"":"\n"+string.Join("\n",flightRows);}
void FlightAdd(string why)
{
try{
why=why.Replace('\n',' ').Replace('\r',' ').Replace('|','/');if(why.Length>110)why=why.Substring(0,110);
var s=new StringBuilder("FL1|").Append(++flightSequence).Append('|').Append(minerClock.ToString("0.0",System.Globalization.CultureInfo.InvariantCulture)).Append('|').Append(why).Append('|').Append(FlightState());
if(CycleWaiting())s.Append('|').Append(cycleReport);
if(MinerOwn(minerSeat))
{
var v=minerSeat.GetShipVelocities();
s.Append("|p=").Append(FlightVector(minerSeat.GetPosition())).Append(" v=").Append(FlightVector(v.LinearVelocity)).Append(" w=").Append(FlightVector(v.AngularVelocity)).Append(" f=").Append(FlightVector(minerSeat.WorldMatrix.Forward));
}
s.Append("|target=").Append(FlightVector(flightTarget)).Append(" want=").Append(FlightVector(flightDesired)).Append(" kg=").Append(minerMass.ToString("0")).Append(" a=").Append(minerAcceleration.ToString("0.000"));
s.Append("|sensor=");
if(MinerOwn(minerSensor)&&minerSensor.IsWorking)
{
minerDetected.Clear();minerSensor.DetectedEntities(minerDetected);
for(int i=0;i<minerDetected.Count&&i<3;i++)s.Append(minerDetected[i].Type).Append(':').Append(minerDetected[i].EntityId).Append(',');
if(minerDetected.Count==0)s.Append("clear");
}else s.Append("offline");
s.Append("|ray=").Append(flightRay).Append(" age=").Append((minerClock-flightRayTime).ToString("0.0")).Append(" radioAge=").Append((minerClock-dockSeen).ToString("0.0"));
FlightKeep(s.ToString());
}catch{FlightKeep("FL1|"+(++flightSequence)+"|0|RECORDER ERROR");}
}
void FlightTick()
{
string state=FlightState();
bool service=CycleWaiting();
if(state!=flightState||(minerOwned||service)&&minerClock-flightSample>=(service?10:2))
{FlightAdd(minerMessage);flightState=state;flightSample=minerClock;if(service)FlightExport();}
}
void FlightRay(IMyCameraBlock camera,MyDetectedEntityInfo hit)
{
flightRayTime=minerClock;
flightRay=camera.EntityId+":"+(hit.IsEmpty()?"clear":hit.Type+":"+hit.EntityId)+":"+(hit.HitPosition.HasValue?Vector3D.Distance(camera.GetPosition(),hit.HitPosition.Value).ToString("0.0"):"-");
}
void FlightExport()
{
try{
const string begin="[SEAI FLIGHT LOG]",end="[/SEAI FLIGHT LOG]";
string data=Me.CustomData??"";int a=data.LastIndexOf(begin,StringComparison.Ordinal),b=a<0?-1:data.IndexOf(end,a,StringComparison.Ordinal);
string block=begin+"\n3.5.9 | t = seconds since boot | M=phase/hole/shift D=dock N=nav C=service | p/v/w/f=position/velocity/spin/forward\n"+string.Join("\n",flightRows)+"\n"+end;
Me.CustomData=a>=0&&b>=a?data.Substring(0,a)+block+data.Substring(b+end.Length):data+"\n"+block;
}catch{Echo("LOG: BLAD ZAPISU Custom Data PB");}
}
void RunDashboard(string argument,double elapsed)
{
string command=(argument??"").Trim().ToLowerInvariant();
pageTime+=Math.Min(elapsed,10);
if(command=="refresh"){page=0;pageTime=0;batterySampleStarted=false;batteryEstimateReady=false;}
if(command=="unload off"){autoUnload=false;Save();}
if(command=="unload on"){autoUnload=true;Save();}
ReadShip();
if(UnloadCargo())ReadShip();
ReadBatteryBank();
UpdateBatteryEstimate(elapsed);// Once per Main, even when unloading rereads cargo.
int pages=Math.Max(1,(rows.Count+RowsPerPage-1)/RowsPerPage);
if(command=="next"||pageTime>=Math.Max(1,PageSeconds))
{
page++;
pageTime=0;
}
page%=pages;
Echo("SEAI / MINEREK 3.0\nOdczyty/ekran: tylko grid PB.\n"+
"Baterie: "+batteryCount+" | "+BatteryText()+" | "+BatteryEnergyText()+"\n"+
BatteryStatusText()+" | Recharge: "+rechargeBatteries+"\n"+
"Doplyw: "+BatteryPower(input)+" | Pobor z baterii: "+BatteryPower(output)+"\n"+
BatteryTimeLabel()+": "+BatteryTimeValue()+" (przy podobnym obciazeniu)\n"+
"Kontenery: "+containers.Count+(IncludeDrills?" | Wiertla: "+drills.Count:"")+"\n"+
"Wolne: "+Litres(Math.Max(0,maxVolume-usedVolume))+"\n"+
"Zajete: "+Litres(usedVolume)+" / "+Litres(maxVolume)+"\n"+
"Rodzaje przedmiotow: "+rows.Count+" | Strona: "+(page+1)+"/"+pages+
"\n"+unloadStatus);
DrawCargoLcd();DrawMapLcd();
if(!BindScreen())return;
if(SelectSurface(BatteryScreenIndex))DrawBattery();
if(SelectSurface(ScreenIndex))DrawMainPanel();
if(SelectSurface(ResourceScreenIndex))DrawResources(pages);
}
void DrawMainPanel()
{
if(navStage!=NavStage.Off)DrawNav();
else if(cycleStage>1||(cycleStage==1&&!minerActive&&!dockActive))DrawCycle();
else if(dockActive)DrawDock();
else if(minerActive||minerClock<minerLcdUntil)DrawMiner();
else DrawCargo();
}
void ReadShip()
{
GridTerminalSystem.GetBlocksOfType(containers,b=>b.CubeGrid==Me.CubeGrid);
usedVolume=maxVolume=0;
totals.Clear();
rows.Clear();
foreach(var container in containers)ReadInventory(container);
drills.Clear();
if(IncludeDrills)
{
GridTerminalSystem.GetBlocksOfType(drills,b=>b.CubeGrid==Me.CubeGrid);
foreach(var drill in drills)ReadInventory(drill);
}
foreach(var entry in totals)
{
string type=entry.Key.TypeId.ToString();
string subtype=entry.Key.SubtypeId.ToString();
bool ore=type=="MyObjectBuilder_Ore";
bool ingot=type=="MyObjectBuilder_Ingot";
string prefix=ore?"R: ":ingot?"W: ":type=="MyObjectBuilder_Component"?"C: ":"";
rows.Add(new ResourceRow{
Name=prefix+ResourceName(subtype,ingot),
Key=type+"/"+subtype,
Amount=entry.Value,
Mass=ore||ingot
});
}
rows.Sort((a,b)=>{
int compare=string.Compare(a.Name,b.Name,StringComparison.OrdinalIgnoreCase);
return compare!=0?compare:string.Compare(a.Key,b.Key,StringComparison.Ordinal);
});
}
void ReadBatteryBank()
{
GridTerminalSystem.GetBlocksOfType(batteries,b=>b.CubeGrid==Me.CubeGrid);
batteries.Sort((a,b)=>a.EntityId.CompareTo(b.EntityId));
stored=maxStored=input=output=0;
batteryCount=disabledBatteries=rechargeBatteries=0;
measure.Clear();
measure.Append(Me.CubeGrid.EntityId).Append('/');
foreach(var battery in batteries)
{
if(battery.Closed||battery.CubeGrid!=Me.CubeGrid)continue;
batteryCount++;
stored+=battery.CurrentStoredPower;
maxStored+=battery.MaxStoredPower;
input+=battery.CurrentInput;
output+=battery.CurrentOutput;
if(!battery.IsWorking)disabledBatteries++;
if(battery.ChargeMode==ChargeMode.Recharge)rechargeBatteries++;
measure.Append(battery.EntityId).Append(':').Append(battery.IsWorking).Append(':')
.Append((int)battery.ChargeMode).Append(':').Append(battery.MaxStoredPower).Append(';');
}
GridTerminalSystem.GetBlocksOfType(batteryDocks,c=>c.CubeGrid==Me.CubeGrid&&
c.Status==MyShipConnectorStatus.Connected);
batteryDocks.Sort((a,b)=>a.EntityId.CompareTo(b.EntityId));
measure.Append("/dock/");
foreach(var dock in batteryDocks)
{
if(dock.Closed||dock.CubeGrid!=Me.CubeGrid)continue;
var peer=dock.OtherConnector;
measure.Append(dock.EntityId).Append(':').Append(peer==null?0:peer.EntityId).Append(';');
}
batteryKey=measure.ToString();
}
void ReadInventory(IMyTerminalBlock block)
{
for(int i=0;i<block.InventoryCount;i++)
{
var inventory=block.GetInventory(i);
if(inventory==null)continue;
usedVolume+=(double)inventory.CurrentVolume;
maxVolume+=(double)inventory.MaxVolume;
items.Clear();
inventory.GetItems(items);
foreach(var item in items)
{
double amount;
totals.TryGetValue(item.Type,out amount);
totals[item.Type]=amount+(double)item.Amount;
}
}
}
bool UnloadCargo()
{
if(!autoUnload){unloadStatus="AUTO ROZLADUNEK: WYLACZONY";return false;}
GridTerminalSystem.GetBlocksOfType(connectors,c=>c.CubeGrid==Me.CubeGrid&&
c.Status==MyShipConnectorStatus.Connected&&c.OtherConnector!=null&&
c.OtherConnector.CubeGrid!=Me.CubeGrid);
if(connectors.Count==0)
{
lastDockGrid=0;
unloadCursor=0;
unloadStatus="AUTO ROZLADUNEK: CZEKA NA DOK";
return false;
}
var dock=connectors[0];
var peer=dock.OtherConnector;
if(!SameDock(dock,peer)){unloadStatus="DOK ROZLACZONY";return false;}
foreach(var connector in connectors)
{
if(connector.OtherConnector==null||connector.OtherConnector.CubeGrid!=peer.CubeGrid)
{
unloadStatus="PAUZA: POLACZONO KILKA GRIDOW";
return false;
}
}
if(lastDockGrid!=peer.CubeGrid.EntityId)
{
lastDockGrid=peer.CubeGrid.EntityId;
unloadCursor=0;
}
// Exact partner grid, NOT IsSameConstructAs and NOT every conveyor-connected grid.
GridTerminalSystem.GetBlocksOfType(unloadTargets,c=>c.CubeGrid==peer.CubeGrid&&
c.CubeGrid!=Me.CubeGrid&&c.HasPlayerAccess(Me.OwnerId));
unloadTargets.Sort((a,b)=>a.EntityId.CompareTo(b.EntityId));
containers.Sort((a,b)=>a.EntityId.CompareTo(b.EntityId));
unloadStacks.Clear();
foreach(var container in containers)
{
if(container.CubeGrid!=Me.CubeGrid||!container.HasPlayerAccess(Me.OwnerId))continue;
for(int i=0;i<container.InventoryCount;i++)
{
var inventory=container.GetInventory(i);
if(inventory==null)continue;
items.Clear();
inventory.GetItems(items);
foreach(var item in items)
unloadStacks.Add(new UnloadStack{Source=container,InventoryIndex=i,ItemId=item.ItemId});
}
}
if(unloadStacks.Count==0){unloadStatus="KONTENERY: PUSTE";return false;}
if(unloadTargets.Count==0){unloadStatus="BRAK DOSTEPNEGO MAGAZYNU W DOKU";return false;}
long pairs=(long)unloadStacks.Count*unloadTargets.Count;
bool moved=false;
int checks=0;
while(checks<MaxTransferChecksPerRun&&checks<pairs&&
Runtime.CurrentInstructionCount<Runtime.MaxInstructionCount*0.60)
{
long pair=unloadCursor%pairs;
unloadCursor=(pair+1)%pairs;
checks++;
var stack=unloadStacks[(int)(pair/unloadTargets.Count)];
var target=unloadTargets[(int)(pair%unloadTargets.Count)];
if(!SameDock(dock,peer)){unloadStatus="DOK ROZLACZONY";return moved;}
if(stack.Source.CubeGrid!=Me.CubeGrid||target.CubeGrid!=peer.CubeGrid||
target.CubeGrid==Me.CubeGrid||!stack.Source.HasPlayerAccess(Me.OwnerId)||
!target.HasPlayerAccess(Me.OwnerId))continue;
var sourceInventory=stack.Source.GetInventory(stack.InventoryIndex);
var targetInventory=target.GetInventory();
if(sourceInventory==null||targetInventory==null||targetInventory.IsFull)continue;
var current=sourceInventory.GetItemByID(stack.ItemId);
if(!current.HasValue||!sourceInventory.CanTransferItemTo(targetInventory,current.Value.Type))continue;
// Check the docking relationship again immediately before submitting a transfer.
if(!SameDock(dock,peer)){unloadStatus="DOK ROZLACZONY";return moved;}
double before=(double)current.Value.Amount;
sourceInventory.TransferItemTo(targetInventory,current.Value);
var after=sourceInventory.GetItemByID(stack.ItemId);
if(!after.HasValue||(double)after.Value.Amount<before)moved=true;
}
bool empty=true;
foreach(var container in containers)
{
if(container.CubeGrid!=Me.CubeGrid)continue;
for(int i=0;i<container.InventoryCount;i++)
{
var inventory=container.GetInventory(i);
if(inventory!=null&&inventory.ItemCount>0)empty=false;
}
}
unloadStatus=empty?"ROZLADUNEK: GOTOWE":moved?"ROZLADUNEK W TOKU":"CZEKAM: MIEJSCE / TRANSPORT";
return moved;
}
bool SameDock(IMyShipConnector dock,IMyShipConnector peer)
{
return dock!=null&&peer!=null&&dock.CubeGrid==Me.CubeGrid&&peer.CubeGrid!=Me.CubeGrid&&
dock.Status==MyShipConnectorStatus.Connected&&peer.Status==MyShipConnectorStatus.Connected&&
dock.OtherConnector!=null&&peer.OtherConnector!=null&&
dock.OtherConnector.EntityId==peer.EntityId&&peer.OtherConnector.EntityId==dock.EntityId;
}
bool BindScreen()
{
selectedCockpit=null;
if(ScreenIndex<0||BatteryScreenIndex<0||ResourceScreenIndex<0||
ScreenIndex==BatteryScreenIndex||ScreenIndex==ResourceScreenIndex||BatteryScreenIndex==ResourceScreenIndex)
{
Echo("BLAD: ustaw trzy rozne indeksy ekranow.");
return false;
}
int lastScreen=Math.Max(ScreenIndex,Math.Max(BatteryScreenIndex,ResourceScreenIndex));
GridTerminalSystem.GetBlocksOfType(cockpits,c=>c.CubeGrid==Me.CubeGrid&&c.IsFunctional&&
c.SurfaceCount>lastScreen&&(CockpitName.Length==0||c.CustomName==CockpitName));
selectedCockpit=cockpits.Find(c=>c.IsMainCockpit)??cockpits.Find(c=>c.IsUnderControl);
if(selectedCockpit==null&&cockpits.Count==1)selectedCockpit=cockpits[0];
if(selectedCockpit==null)
{
Echo("BRAK KOKPITU: potrzebne 3 ekrany na tym gridzie. Przy kilku kokpitach wpisz CockpitName.");
return false;
}
Echo("Kokpit: "+selectedCockpit.CustomName+" | bateria="+BatteryScreenIndex+
", cargo="+ScreenIndex+", surowce="+ResourceScreenIndex);
return true;
}
bool SelectSurface(int index)
{
if(selectedCockpit==null||selectedCockpit.CubeGrid!=Me.CubeGrid||
index<0||index>=selectedCockpit.SurfaceCount)return false;
screen=selectedCockpit.GetSurface(index);
screen.ContentType=ContentType.SCRIPT;
screen.Script="";
screen.ScriptBackgroundColor=background;
scale=screen.SurfaceSize.X/512f;
if(scale<=0)return false;
canvasHeight=screen.SurfaceSize.Y/scale;
origin=(screen.TextureSize-screen.SurfaceSize)/2f;
return true;
}
void DrawCargoLcd()
{
GridTerminalSystem.GetBlocksOfType(cargoLcds,p=>p.CubeGrid==Me.CubeGrid&&p.IsWorking&&!RadarPanel(p)&&(CargoLcdName.Length==0||p.CustomName==CargoLcdName));
GridTerminalSystem.GetBlocksOfType(lcdDrills,d=>d.CubeGrid==Me.CubeGrid&&!d.Closed&&d.Enabled);
foreach(var p in cargoLcds)
{
if(RadarPanel(p)||p==MapPanel())continue;
if(CargoLcdName.Length==0&&cargoLcds.Count>2&&!p.CustomName.Contains("[SEAI] CARGO"))continue;
if(p.SurfaceSize.X<=0||p.SurfaceSize.Y<=0)continue;
screen=p;screen.ContentType=ContentType.SCRIPT;screen.Script="";screen.ScriptBackgroundColor=background;
scale=screen.SurfaceSize.X/512f;canvasHeight=screen.SurfaceSize.Y/scale;origin=(screen.TextureSize-screen.SurfaceSize)/2f;
if(lcdDrills.Count==0){DrawMainPanel();continue;}
float h=canvasHeight;double fill=Ratio(usedVolume,maxVolume);Color color=fill>=.9?amber:cyan;
int pages=Math.Max(1,(rows.Count+2)/3),part=(int)(minerClock/8)%pages;
string work=minerActive?MinerProgress():dockActive?"WYCOFUJE":cycleStage==4?"WEJSCIE DO TUNELU":"WIERTLA WL";
var info=work.Split('|');
using(var f=screen.DrawFrame())
{
Rect(f,0,0,512,h,background);
Label(f,info[0].Trim(),222,h*.065f,396,h*.085f,cyan,TextAlignment.CENTER);
DrawRadioIcon(f);
Label(f,info.Length>1?info[1].Trim():"",256,h*.19f,476,h*.13f,white,TextAlignment.CENTER);
Label(f,info.Length>1?(minerMission.Phase==MinerPhase.Shift?"DO CELU":"OD STARTU"):"",256,h*.28f,476,h*.045f,dim,TextAlignment.CENTER);
Label(f,Litres(Math.Max(0,maxVolume-usedVolume)),256,h*.405f,476,h*.15f,color,TextAlignment.CENTER);
Label(f,"WOLNE / ZAJETE "+(fill*100).ToString("0.0")+"%",256,h*.52f,476,h*.065f,white,TextAlignment.CENTER);
Meter(f,20,h*.57f,472,fill,color);
for(int i=0;i<3&&part*3+i<rows.Count;i++)
{
var row=rows[part*3+i];float y=h*(.65f+i*.105f);
Label(f,row.Name,20,y,270,h*.075f,white);
Label(f,row.Amount.ToString("N0")+(row.Mass?" kg":" szt."),492,y,190,h*.075f,cyan,TextAlignment.RIGHT);
}
Label(f,rows.Count==0?"PUSTO":(part+1)+" / "+pages,256,h*.96f,476,h*.05f,dim,TextAlignment.CENTER);
}
}
}
void DrawBattery()
{
float h=canvasHeight;
double charge=Ratio(stored,maxStored);
Color color=maxStored<=0?dim:charge<0.15?red:charge<0.3?amber:green;
using(var frame=screen.DrawFrame())
{
Rect(frame,0,0,512,h,background);
Label(frame,BatteryStatusText(),256,h*.065f,476,h*.07f,
disabledBatteries>0?amber:white,TextAlignment.CENTER);
Label(frame,BatteryText(),256,h*.215f,476,h*.215f,color,TextAlignment.CENTER);
Label(frame,BatteryEnergyText(),256,h*.355f,476,h*.07f,dim,TextAlignment.CENTER);
Meter(frame,20,h*.405f,472,charge,color);
Label(frame,"LADOWANIE",132,h*.50f,224,h*.065f,white,TextAlignment.CENTER);
Label(frame,"POBOR Z BATERII",380,h*.50f,224,h*.065f,white,TextAlignment.CENTER);
Label(frame,BatteryPower(input),132,h*.62f,224,h*.125f,
input>BatteryRateEpsilon?green:dim,TextAlignment.CENTER);
Label(frame,BatteryPower(output),380,h*.62f,224,h*.125f,
output>BatteryRateEpsilon?amber:dim,TextAlignment.CENTER);
Rect(frame,20,h*.71f,472,1,new Color(40,78,93));
Label(frame,BatteryTimeLabel(),256,h*.775f,476,h*.065f,white,TextAlignment.CENTER);
Label(frame,BatteryTimeValue(),256,h*.91f,476,h*.155f,
disabledBatteries>0?amber:batteryRateMW>BatteryRateEpsilon?green:cyan,
TextAlignment.CENTER);
}
}
void DrawCargo()
{
float h=canvasHeight;
double cargo=Ratio(usedVolume,maxVolume);
Color color=cargo>=0.95?red:cargo>=0.8?amber:cyan;
using(var frame=screen.DrawFrame())
{
Rect(frame,0,0,512,h,background);
CargoIcon(frame,30,h*0.10f-16,color);
Label(frame,"WOLNE MIEJSCE",86,h*0.10f,330,h*0.075f,white);
DrawRadioIcon(frame);
Label(frame,maxVolume>0?(Math.Max(0,maxVolume-usedVolume)*1000).ToString("N0"):"--",
256,h*0.34f,476,h*0.26f,color,TextAlignment.CENTER);
Label(frame,"LITROW",256,h*0.50f,472,h*0.075f,white,TextAlignment.CENTER);
Meter(frame,20,h*0.60f,472,cargo,color);
Label(frame,maxVolume>0?"ZAJETE "+(cargo*100).ToString("0.0")+"%":"BRAK KONTENEROW",
256,h*0.73f,472,h*0.10f,white,TextAlignment.CENTER);
Color statusColor=!autoUnload?dim:unloadStatus=="CZEKAM: MIEJSCE / TRANSPORT"||
unloadStatus=="BRAK DOSTEPNEGO MAGAZYNU W DOKU"?amber:green;
Label(frame,ShortUnloadStatus(),256,h*0.93f,476,h*0.075f,statusColor,TextAlignment.CENTER);
}
}
void DrawMiner()
{
float h=canvasHeight;
string state=MinerLcdState();
Color color=minerActive?cyan:state=="BLOKADA"||state=="BLAD ZAPISU"?red:state=="GOTOWY"||state=="KONIEC"||state=="DOK GOTOWY"?green:amber;
double cargo=Ratio(usedVolume,maxVolume);
int total=minerMission==null?MinerHoles:minerMission.Count;
using(var frame=screen.DrawFrame())
{
Rect(frame,0,0,512,h,background);
Label(frame,state,222,h*.105f,396,h*.15f,color,TextAlignment.CENTER);
DrawRadioIcon(frame);
Label(frame,minerMission==null?"PLAN: "+total+" OTW.":
"OTWOR "+(minerMission.Hole+1)+" / "+total,
256,h*.265f,476,h*.11f,white,TextAlignment.CENTER);
double targetDepth=minerMission==null?MinerDepth:minerMission.Depth;
string depthText="PLAN "+targetDepth.ToString("0.#")+" m";
double depth=0;
bool haveDepth=minerMission!=null&&minerMission.ShaftKnown&&MinerOwn(minerSeat);
if(haveDepth)
{
depth=Math.Max(0,Vector3D.Dot(minerSeat.GetPosition()-minerMission.Entry,
minerMission.Forward));
depthText=Math.Min(depth,targetDepth).ToString("0.0")+" / "+targetDepth.ToString("0.#")+" m";
}
bool shift=minerMission!=null&&minerMission.Phase==MinerPhase.Shift&&MinerOwn(minerSeat);
if(shift)depthText=Vector3D.Distance(minerSeat.GetPosition(),minerMission.Target).ToString("0.0")+" m";
Label(frame,shift?"DO CELU":"OD STARTU",256,h*.365f,476,h*.07f,white,TextAlignment.CENTER);
Label(frame,depthText,256,h*.47f,476,h*.14f,cyan,TextAlignment.CENTER);
Meter(frame,20,h*.56f,472,haveDepth?Ratio(depth,targetDepth):0,cyan);
DrawMinerNotice(frame,MinerLcdNotice(),white);
Rect(frame,20,h*.855f,472,1,new Color(40,78,93));
Label(frame,maxVolume>0?"LADUNEK "+(cargo*100).ToString("0")+"%":"BRAK KONTENEROW",
256,h*.925f,476,h*.10f,cargo>=.9?amber:white,TextAlignment.CENTER);
}
}
string MinerLcdState()
{
if(minerMessage.StartsWith("PORT ZAPISANY"))return "DOK GOTOWY";
if(minerMessage.StartsWith("BIND: "))return "BLAD ZAPISU";
if(minerActive)
{
if(minerAngleCorrection||minerAxisCorrection)return "USTAWIAM";
if(minerMission.Phase==MinerPhase.Dig)return "KOPIE";
if(minerMission.Phase==MinerPhase.Back)return "COFAM";
if(minerMission.Phase==MinerPhase.Shift)return MinerShiftText();
return "POMIAR";
}
if(minerMessage.StartsWith("BLOKADA"))return "BLOKADA";
if(minerMessage.StartsWith("KONTROLA OK"))return "GOTOWY";
if(minerMessage.StartsWith("ZADANIE ZAKONCZONE"))return "KONIEC";
return "STOP";
}
string MinerLcdBlock(IMyFunctionalBlock block)
{return !MinerOwn(block)?"--":block.IsWorking?"OK":"OFF";}
void DrawMinerNotice(MySpriteDrawFrame frame,string message,Color color)
{
string remaining=(message??"").Trim();
for(int row=0;row<3&&remaining.Length>0;row++)
{
int length=Math.Min(22,remaining.Length);
int newline=remaining.IndexOf('\n');
if(newline>=0&&newline<length)length=newline;
if(remaining.Length>length)
{
int space=remaining.LastIndexOf(' ',length-1,length);
if((newline<0||newline>length)&&space>=8)length=space;
}
string line=remaining.Substring(0,length).Trim();
remaining=remaining.Substring(length).TrimStart();
if(row==2&&remaining.Length>0)line+="...";
Label(frame,line,256,canvasHeight*(.635f+row*.085f),476,
canvasHeight*.08f,color,TextAlignment.CENTER);
}
}
string MinerLcdNotice()
{
if(minerMessage.StartsWith("KONTROLA OK"))return "start = KOPANIE";
if(minerMessage=="STOP / TLUMIKI ON")return minerMission!=null&&minerMission.Phase==MinerPhase.Stopped?
"kontynuuj = WZNOW\nSTEROWANIE RECZNE":"STEROWANIE RECZNE";
if(minerActive&&minerMission.Phase==MinerPhase.Shift&&minerMission.ShiftLeg==4)
return "SKALA Z BOKU / COFAM\nODSTEP "+minerMission.ShiftBack.ToString("0.0")+" m\nstop = HAMUJ";
if(minerActive&&minerMission.Phase==MinerPhase.Shift&&MinerOwn(minerSeat))
return "RUCH "+minerSeat.GetShipSpeed().ToString("0.00")+" m/s\nCEL "+minerWantedSpeed.ToString("0.00")+" m/s\n"+
(minerProgressAge>3?"BRAK POSTEPU "+minerProgressAge.ToString("0")+" s":"stop = HAMUJ");
if(minerActive&&(minerMessage==MinerProgress()||minerMessage.StartsWith("KOPANIE /")))
return "stop = HAMUJ\ndock = WROC DO MATKI";
if(minerMessage.StartsWith("BLOKADA: "))return minerMessage.Substring(9);
return minerMessage;
}
void DrawResources(int pages)
{
float h=canvasHeight;
using(var frame=screen.DrawFrame())
{
Rect(frame,0,0,512,h,background);
Label(frame,"SUROWCE",20,h*0.09f,340,h*0.085f,white);
Label(frame,(page+1)+"/"+pages,490,h*0.09f,110,h*0.085f,dim,TextAlignment.RIGHT);
if(rows.Count==0)
{
Label(frame,"PUSTO",256,h*0.49f,472,h*0.27f,dim,TextAlignment.CENTER);
Label(frame,maxVolume>0?"BRAK LADUNKU":"BRAK KONTENEROW",256,h*0.84f,
472,h*0.10f,dim,TextAlignment.CENTER);
return;
}
var row=rows[page*RowsPerPage];
bool prefix=row.Name.Length>2&&row.Name[1]==':';
string kind=prefix?row.Name.Substring(0,1):"P";
string name=prefix?row.Name.Substring(3):row.Name;
Color color=kind=="R"?amber:kind=="W"?cyan:green;
Rect(frame,20,h*0.31f-22,44,44,color);
Label(frame,kind,42,h*0.31f,34,35,background,TextAlignment.CENTER);
Label(frame,Clip(name,18),82,h*0.31f,410,h*0.18f,white);
Label(frame,row.Amount.ToString(row.Mass?"N1":"N0"),256,h*0.62f,
476,h*0.28f,color,TextAlignment.CENTER);
string unit=row.Mass?"kg":"szt.";
string category=kind=="R"?"RUDA":kind=="W"?"WLEWKI":kind=="C"?"KOMPONENTY":"PRZEDMIOTY";
Label(frame,unit+" / "+category,256,h*0.89f,472,h*0.10f,dim,TextAlignment.CENTER);
}
}
void Label(MySpriteDrawFrame frame,string value,float x,float cy,float width,float height,Color color,
TextAlignment alignment=TextAlignment.LEFT)
{
measure.Clear();
measure.Append(value);
Vector2 one=screen.MeasureStringInPixels(measure,"Debug",1f);
if(one.X<=0||one.Y<=0)return;
float fontSize=Math.Min(width*scale/one.X,height*scale/one.Y);
var sprite=MySprite.CreateText(value,"Debug",color,fontSize,alignment);
sprite.Position=origin+new Vector2(x*scale,cy*scale-one.Y*fontSize/2);
frame.Add(sprite);
}
void Rect(MySpriteDrawFrame frame,float x,float y,float width,float height,Color color)
{
frame.Add(new MySprite(SpriteType.TEXTURE,"SquareSimple",origin+new Vector2(x+width/2,y+height/2)*scale,
new Vector2(width,height)*scale,color));
}
void Meter(MySpriteDrawFrame frame,float x,float y,float width,double fraction,Color color)
{
Rect(frame,x,y,width,7,new Color(42,63,76));
if(fraction>0)Rect(frame,x,y,width*(float)fraction,7,color);
}
void DrawRadioIcon(MySpriteDrawFrame f)
{
bool online=dockBase!=0&&minerClock-dockHeard<=(dockActive||dockDepart?3:6);
float z=Math.Min(1,canvasHeight/400f),bottom=canvasHeight*.11f;
for(int i=0;i<3;i++)Rect(f,443+i*15,bottom-(10+i*10)*z,10,(10+i*10)*z,online?green:panel);
if(!online)Label(f,"X",463,bottom-15*z,52,36*z,red,TextAlignment.CENTER);
}
void CargoIcon(MySpriteDrawFrame frame,float x,float y,Color color)
{
Rect(frame,x,y,32,32,color);
Rect(frame,x+3,y+3,26,26,panel);
Rect(frame,x+10,y+3,3,26,color);
Rect(frame,x+20,y+3,3,26,color);
Rect(frame,x+3,y+14,26,3,color);
}
string Clip(string text,int length)
{
return text.Length<=length?text:text.Substring(0,length-1)+"~";
}
string ShortUnloadStatus()
{
switch(unloadStatus)
{
case "AUTO ROZLADUNEK: WYLACZONY":return "AUTO ROZLADUNEK: OFF";
case "AUTO ROZLADUNEK: CZEKA NA DOK":return "DOK: NIEPOLACZONY";
case "DOK ROZLACZONY":return "DOK: ROZLACZONY";
case "PAUZA: POLACZONO KILKA GRIDOW":return "DOK: KILKA GRIDOW!";
case "BRAK DOSTEPNEGO MAGAZYNU W DOKU":return "DOK: BRAK MAGAZYNU";
case "CZEKAM: MIEJSCE / TRANSPORT":return "DOK: BRAK MIEJSCA/DROGI";
default:return unloadStatus;
}
}
string BatteryText()
{
return maxStored>0?(Ratio(stored,maxStored)*100).ToString("0.0")+"%":"BRAK";
}
void UpdateBatteryEstimate(double dt)
{
if(!batterySampleStarted||batterySampleKey!=batteryKey||dt>30||
dt<0||double.IsNaN(dt)||double.IsInfinity(dt)||maxStored<=0)
{
batterySampleStored=stored;
batterySampleKey=batteryKey;
batterySampleAge=batteryRateMW=0;
batterySampleStarted=true;
batteryEstimateReady=false;
return;
}
batterySampleAge+=dt;
if(batterySampleAge<BatterySampleSeconds)return;
batteryRateMW=(stored-batterySampleStored)*3600/batterySampleAge;
batterySampleStored=stored;
batterySampleAge=0;
batteryEstimateReady=true;
}
string BatteryStatusText()
{
if(maxStored<=0)return "BRAK BATERII";
if(disabledBatteries>0)return "BATERIE / NIEAKTYWNE: "+disabledBatteries;
if(!batteryEstimateReady)return "BATERIE / POMIAR";
if(batteryRateMW>BatteryRateEpsilon)return "BATERIE / LADOWANIE";
if(batteryRateMW<-BatteryRateEpsilon)return "BATERIE / ROZLADOWANIE";
return "BATERIE / STABILNIE";
}
string BatteryEnergyText()
{
return maxStored>0?(stored*1000).ToString("0.#")+" / "+
(maxStored*1000).ToString("0.#")+" kWh":"--";
}
string BatteryTimeLabel()
{
if(maxStored<=0)return "BRAK BATERII";
if(disabledBatteries>0)return "NIEAKTYWNE: "+disabledBatteries;
if(!batteryEstimateReady)return "CZAS BATERII";
if(batteryRateMW<-BatteryRateEpsilon&&rechargeBatteries>0)
return "BLOKADA / RECHARGE: "+rechargeBatteries;
if(batteryRateMW>BatteryRateEpsilon)return "DO PELNA / SZACUNEK";
if(batteryRateMW<-BatteryRateEpsilon)return "CZAS PRACY / SZACUNEK";
return "BILANS ENERGII ~0";
}
string BatteryTimeValue()
{
if(maxStored<=0||disabledBatteries>0)return "--";
if(!batteryEstimateReady)return "POMIAR 5 s";
if(batteryRateMW<-BatteryRateEpsilon&&rechargeBatteries>0)return "--";
if(batteryRateMW<-BatteryRateEpsilon)return BatteryDuration(stored/-batteryRateMW);
if(batteryRateMW>BatteryRateEpsilon)return BatteryDuration(Math.Max(0,maxStored-stored)/batteryRateMW);
if(Ratio(stored,maxStored)>=.9999)return "PELNE";
if(stored<=.000001)return "PUSTE";
return "STABILNIE";
}
string BatteryDuration(double hours)
{
if(double.IsNaN(hours)||double.IsInfinity(hours)||hours<0)return "--";
if(hours>=100)return ">99 h";
int seconds=(int)Math.Ceiling(hours*3600);
if(seconds<3600)return "~"+(seconds/60)+"m "+(seconds%60).ToString("00")+"s";
int minutes=(int)Math.Ceiling(hours*60);
if(minutes>=6000)return ">99 h";
return "~"+(minutes/60)+"h "+(minutes%60).ToString("00")+"m";
}
string BatteryPower(double mw)
{
return mw>=1?mw.ToString("0.00")+" MW":(mw*1000).ToString("0.0")+" kW";
}
double Ratio(double value,double maximum)
{
return maximum>0?Math.Max(0,Math.Min(1,value/maximum)):0;
}
string Litres(double cubicMetres)
{
return(cubicMetres*1000).ToString("N0")+" L";
}
string ResourceName(string subtype,bool ingot)
{
switch(subtype)
{
case "Iron":return "Zelazo";
case "Nickel":return "Nikiel";
case "Cobalt":return "Kobalt";
case "Silicon":return "Krzem";
case "Magnesium":return "Magnez";
case "Silver":return "Srebro";
case "Gold":return "Zloto";
case "Platinum":return "Platyna";
case "Uranium":return "Uran";
case "Stone":return ingot?"Zwir":"Kamien";
case "Ice":return "Lod";
case "Scrap":return "Zlom";
case "SteelPlate":return "Plyta stalowa";
case "Construction":return "Konstr. komponent";
case "InteriorPlate":return "Plyta wewnetrzna";
case "Motor":return "Silnik";
case "Computer":return "Komputer";
default:return subtype;
}
}
// ---- DOCK: PaoloDock radio protocol; mother script is not modified ----
long dockOwnId,dockPortId,dockSeatId,dockBase,dockBoundPort;
long dockNextPort; // 0 = current; -1 = no port; positive = reassigned while leaving old corridor
Vector3D dockUp=Vector3D.Up,dockOwnOffset,dockVelocity,dockAngular,dockCenter;
MatrixD dockLastFrame=MatrixD.Identity;
IMyShipConnector dockOwn;
bool dockActive,dockPending,dockHavePose,dockConsent,dockAvailable,dockBlocked,dockDepart;
bool dockNoPort;
int dockPhase; // -2 shaft clearance, -1 radio, 0 transit, 1 gate, 2 approach, 3 mating, 4 retreat
long dockLearned;
double dockAge,dockSeen=-1e9,dockHeard=-1e9,dockSent=-1e9,dockPersist=-1e9,dockDistance,dockRadius,dockHalf,dockLength,dockB0,dockB1;
Vector3D dockExit,dockExitOrigin,dockHoldForward,dockHoldUp;
bool dockExitBrake;
double dockClearAge,dockExitTravel,dockExitStall;
readonly List<IMyRadioAntenna>dockAntennas=new List<IMyRadioAntenna>();
string DockSetup()
{
var all=new List<IMyShipConnector>();
GridTerminalSystem.GetBlocksOfType(all,c=>MinerOwn(c)&&c.IsFunctional&&(DockConnectorName.Length==0||c.CustomName==DockConnectorName));
if(!MinerOwn(minerSeat))
{
var seats=new List<IMyCockpit>();GridTerminalSystem.GetBlocksOfType(seats,c=>MinerOwn(c)&&c.IsFunctional&&(CockpitName.Length==0||c.CustomName==CockpitName));
minerSeat=null;foreach(var c in seats)if(minerSeat==null||c.IsMainCockpit)minerSeat=c;
if(minerSeat==null||seats.Count>1&&!minerSeat.IsMainCockpit)return "USTAW GLOWNY KOKPIT";
}
all.RemoveAll(c=>Vector3D.Dot(c.WorldMatrix.Forward,minerSeat.WorldMatrix.Backward)<.99);
if(all.Count!=1)return "WYBIERZ TYLNY KONEKTOR / DockConnectorName";
dockOwn=all[0];dockOwnId=dockOwn.EntityId;dockSeatId=minerSeat.EntityId;
dockOwnOffset=Vector3D.TransformNormal(DockFace(dockOwn).Translation-minerSeat.GetPosition(),MatrixD.Transpose(minerSeat.WorldMatrix));
Vector3D face=DockFace(dockOwn).Translation;dockHalf=1.25;dockLength=2.5;
for(int i=0;i<8;i++)
{
var g=Me.CubeGrid;
var cell=new Vector3I((i&1)==0?g.Min.X:g.Max.X,(i&2)==0?g.Min.Y:g.Max.Y,(i&4)==0?g.Min.Z:g.Max.Z);
var edge=new Vector3D((i&1)==0?-.5:.5,(i&2)==0?-.5:.5,(i&4)==0?-.5:.5)*g.GridSize;
Vector3D p=g.GridIntegerToWorld(cell)+Vector3D.TransformNormal(edge,g.WorldMatrix)-face;
double axial=Vector3D.Dot(p,dockOwn.WorldMatrix.Forward);
dockHalf=Math.Max(dockHalf,(p-dockOwn.WorldMatrix.Forward*axial).Length());dockLength=Math.Max(dockLength,-axial);
}
GridTerminalSystem.GetBlocksOfType(dockAntennas,a=>MinerOwn(a)&&a.IsFunctional);
if(dockAntennas.Count==0)return "DODAJ RADIO ANTENNA";
return "";
}
MatrixD DockFace(IMyShipConnector c)
{
MatrixD m=c.WorldMatrix;Vector3I f=Base6Directions.GetIntVector(c.Orientation.Forward),size=c.Max-c.Min+Vector3I.One;
m.Translation+=m.Forward*(Math.Abs(f.X*size.X+f.Y*size.Y+f.Z*size.Z)*c.CubeGrid.GridSize*.5);return m;
}
bool DockFresh(){return dockHavePose&&!dockNoPort&&minerClock-dockSeen<=3;}
bool DockReady(){return DockFresh()&&dockConsent&&dockAvailable&&!dockBlocked;}
void DockRelease()
{
dockDepart=false;
if(MinerOwn(dockOwn))DockSend(0);
}
void DockSend(int flags)
{
if(!MinerOwn(dockOwn))return;
long port=dockNextPort!=0?Math.Max(0,dockNextPort):dockPortId;
if(dockNextPort!=0)flags&=~2; // Do not force the old connector back onto the mother's client table.
if(dockOwn.Status==MyShipConnectorStatus.Connected&&dockOwn.OtherConnector!=null)port=dockOwn.OtherConnector.EntityId;
if(port!=0&&port==dockLearned)flags|=4;
long host=minerClock-dockHeard>10?0:dockBase;
IGC.SendBroadcastMessage(DockChannel+".ask",new VRage.MyTuple<long,long,long,int,double,double>(dockOwnId,host,port,flags,dockHalf,dockLength));
dockSent=minerClock;
}
void DockRadioTick()
{
bool wants=dockActive||dockDepart;
if(!MinerOwn(dockOwn)&&(wants||navRun||dockBase!=0||dockBoundPort!=0))
{string error=DockSetup();if(error.Length>0){if(wants)minerMessage="DOK: "+error;return;}}
bool listening=wants||navRun||dockBase!=0||dockBoundPort!=0;
if(dockBoundPort!=0&&MinerOwn(dockOwn)&&dockOwn.Status!=MyShipConnectorStatus.Connected)
{dockBoundPort=0;Save();} // bind identifies a physically connected mother, not a permanent port reservation.
var input=IGC.UnicastListener;
for(int i=0;i<32&&input.HasPendingMessage;i++)
{
var m=input.AcceptMessage();
if(!listening||m.Tag!=DockChannel+".port"||!(m.Data is VRage.MyTuple<MatrixD,Vector3D,Vector3D,Vector3D,double,VRage.MyTuple<bool,bool,long,long,long,Vector3D>>))continue;
var d=(VRage.MyTuple<MatrixD,Vector3D,Vector3D,Vector3D,double,VRage.MyTuple<bool,bool,long,long,long,Vector3D>>)m.Data;
long host=d.Item6.Item5,port=d.Item6.Item3;
if(host<=0||host==Me.EntityId||m.Source!=host)continue;
if(DockBaseId!=0&&host!=DockBaseId)continue;
if(dockBase!=0&&host!=dockBase&&!(minerClock-dockHeard>10&&port!=0&&port==dockPortId))continue;
if(dockBoundPort!=0&&port!=dockBoundPort)continue;
if(port!=0&&(!DockMath.Basis(d.Item1.Forward,d.Item1.Up)||!DockFinite(d.Item1.Translation)||!DockFinite(d.Item2)||!DockFinite(d.Item3)||!DockFinite(d.Item4)||!DockFinite(d.Item6.Item6)||!(d.Item5>0&&d.Item5<1e6)||d.Item2.Length()>500||d.Item3.Length()>2))continue;
bool newBase=host!=dockBase;
dockBase=host;dockHeard=minerClock;
if(port==0)
{
dockNoPort=true;dockNextPort=-1;dockAvailable=dockConsent=false;
if(dockActive&&dockPhase>=2)dockPhase=4;
if(newBase)Save();continue;
}
if((dockActive&&dockPhase>=2||cycleStage==2||navStage==NavStage.Depart)&&port!=dockPortId)
{dockNextPort=port;dockAvailable=dockConsent=false;dockPhase=4;continue;}
bool changed=port!=dockPortId;
if(changed){FlightAdd("DOCK PORT "+dockPortId+" -> "+port);dockLearned=0;dockUp=Vector3D.Up;dockPhase=dockPhase==-2?-2:0;NavResetProbes();}
dockNoPort=false;dockNextPort=0;
dockPortId=port;dockLastFrame=MatrixD.CreateWorld(d.Item1.Translation,d.Item1.Forward,d.Item1.Up);dockVelocity=d.Item2;dockAngular=d.Item3;
dockCenter=d.Item4;dockRadius=d.Item5;dockConsent=d.Item6.Item1;
dockAvailable=d.Item6.Item2&&(d.Item6.Item4==0||d.Item6.Item4==dockOwnId);
dockB0=d.Item6.Item6.X;dockB1=d.Item6.Item6.Y;dockBlocked=dockB1>=0;
dockSeen=minerClock;dockHavePose=true;
if(dockBoundPort==port){dockBoundPort=0;DockLearn();changed=true;}
if(newBase||changed||minerClock-dockPersist>5){dockPersist=minerClock;Save();}
}
if(listening&&minerClock-dockSent>=(wants?1:4))
DockSend(wants?(dockDepart&&(cycleStage==2||navStage==NavStage.Depart)||dockActive&&dockPhase>=2?3:1):0);
}
bool DockFinite(Vector3D v){return !double.IsNaN(v.LengthSquared())&&!double.IsInfinity(v.LengthSquared())&&v.LengthSquared()<1e20;}
void DockLearn()
{
if(!MinerOwn(dockOwn)||dockOwn.Status!=MyShipConnectorStatus.Connected||dockOwn.OtherConnector==null||dockOwn.OtherConnector.EntityId!=dockPortId||!MinerOwn(minerSeat))return;
dockUp=Vector3D.TransformNormal(minerSeat.WorldMatrix.Up,MatrixD.Transpose(DockFace(dockOwn.OtherConnector)));
dockLearned=dockPortId;
}
bool DockCommand(string command)
{
command=string.Join(" ",command.Split((char[])null,StringSplitOptions.RemoveEmptyEntries));
if(command=="stop"||command=="miner stop"){dockActive=dockPending=false;DockRelease();return false;}
if(dockActive){if(command.Length>0)minerMessage="DOKOWANIE / stop = PRZERWIJ";return true;}
if(command=="dock clear")
{DockRelease();dockBase=dockPortId=dockBoundPort=dockLearned=dockNextPort=0;dockHavePose=dockNoPort=false;Save();minerMessage="DOK: BAZA USUNIETA";return true;}
if(command!="dock"&&command!="dock bind")return false;
if(command=="dock bind"||!minerActive)
{
string error=DockSetup();if(error.Length>0){minerMessage="DOK: "+error;return true;}
if(command=="dock bind")
{
if(minerActive){minerMessage="DOK: NAJPIERW stop";return true;}
if(dockOwn.Status!=MyShipConnectorStatus.Connected||dockOwn.OtherConnector==null){minerMessage="DOK: bind WYMAGA POLACZENIA / LUB UZYJ dock";return true;}
dockBase=0;dockBoundPort=dockPortId=dockOwn.OtherConnector.EntityId;dockHavePose=dockNoPort=false;dockLearned=dockNextPort=0;
DockSend(0);Save();minerMessage="DOK: PYTAM MATKE O RADIO";return true;
}
if(dockOwn.Status==MyShipConnectorStatus.Connected)
{dockBoundPort=dockOwn.OtherConnector!=null?dockOwn.OtherConnector.EntityId:0;DockSend(0);minerMessage="DOK: POLACZONY / PYTAM MATKE";return true;}
}
if(minerMission!=null&&minerMission.ShaftKnown&&minerMission.Phase!=MinerPhase.Done)
{MinerCommand("back");dockPending=minerActive&&minerMission.Phase==MinerPhase.Back;if(dockPending)minerMessage="COFAM Z TUNELU / POTEM DOK";}
else if(minerActive)minerMessage="DOK: ZAKONCZ PRZESUWANIE / stop";
else DockStart();
return true;
}
void DockStart()
{
NavDiscover();NavResetProbes();navAvoid=false;navAvoidCount=0;
string error=MinerScan();if(error.Length==0)error=MinerCheckHardware(false);if(error.Length==0)error=DockSetup();
if(error.Length>0){minerMessage="DOK: "+error;return;}
dockHoldForward=minerSeat.WorldMatrix.Forward;dockHoldUp=minerSeat.WorldMatrix.Up;
dockPhase=-1;dockAge=0;dockConsent=false;dockDepart=false;
if(DockRock())dockPhase=-2;
dockExitOrigin=minerSeat.GetPosition();dockExit=dockExitOrigin-dockHoldForward*(minerLength+5);
dockExitBrake=true;dockClearAge=dockExitTravel=dockExitStall=0;
minerGridId=Me.CubeGrid.EntityId;minerGridMin=Me.CubeGrid.Min;minerGridMax=Me.CubeGrid.Max;
MinerCapturePilot();minerOwned=true;dockActive=true;Save();MinerSetDrills(dockPhase==-2);
minerWarmup=0;Runtime.UpdateFrequency=UpdateFrequency.Update10;
MinerDrive(Vector3D.Zero,dockHoldForward,dockHoldUp,Vector3D.Zero,Vector3D.Zero);
DockSend(1);minerMessage="DOK: PYTAM MATKE / RADIO";
}
bool DockRock()
{
minerDetected.Clear();minerSensor.DetectedEntities(minerDetected);bool rock=false;
foreach(var e in minerDetected)if(!e.IsEmpty()&&e.Type==MyDetectedEntityType.Asteroid){NavRemember(e);rock=true;}
return rock;
}
void DockStop(string reason)
{
FlightAdd("DOCK STOP "+reason);
dockActive=dockPending=false;
if(reason=="POLACZONY / ROZLADUNEK"){DockLearn();Save();}
DockRelease();MinerStop("DOK: "+reason);
}
MatrixD DockPose(){return DockMath.Predict(dockLastFrame,dockVelocity,dockAngular,minerClock-dockSeen);}
MatrixD DockAttitude(MatrixD pose)
{
Vector3D up=dockLearned==dockPortId?Vector3D.TransformNormal(dockUp,pose):pose.Up;
return MatrixD.CreateWorld(Vector3D.Zero,pose.Forward,up);
}
Vector3D DockGoal(MatrixD pose){return pose.Translation-Vector3D.TransformNormal(dockOwnOffset,DockAttitude(pose));}
double DockStand(MatrixD pose)
{
Vector3D x=pose.Translation-dockCenter;double b=Vector3D.Dot(x,pose.Forward),r=dockRadius+15;
return Math.Max(Math.Max(30,DockSearchDistance),Math.Sqrt(Math.Max(0,b*b-x.LengthSquared()+r*r))-b);
}
Vector3D DockFeed(Vector3D point,MatrixD pose){return dockVelocity+Vector3D.Cross(dockAngular,point-pose.Translation);}
void DockHold(string text)
{
minerMessage=text;
MinerDrive(Vector3D.Zero,minerSeat.WorldMatrix.Forward,minerSeat.WorldMatrix.Up,Vector3D.Zero,Vector3D.Zero);
}
void DockTick(double dt)
{
if(!dockActive)return;
dockAge+=dt;minerWarmup+=dt;
if(dt>1){DockStop("PRZERWA STEROWANIA");return;}
if(!MinerOwn(dockOwn)||!dockOwn.IsWorking){DockStop("KONEKTOR NIEDOSTEPNY");return;}
if(dockOwn.Status==MyShipConnectorStatus.Connected)
{DockStop(dockOwn.OtherConnector!=null&&dockOwn.OtherConnector.EntityId==dockPortId?"POLACZONY / ROZLADUNEK":"INNY KONEKTOR");return;}
string error=MinerCheckHardware(true);if(error.Length>0){DockStop(error);return;}
Vector3D position=minerSeat.GetPosition();
if(dockPhase==-2)
{
bool rock=DockRock();dockClearAge=rock?0:dockClearAge+dt;
if(dockExitBrake)
{
MinerDrive(Vector3D.Zero,dockHoldForward,dockHoldUp,Vector3D.Zero,Vector3D.Zero);minerMessage="DOK: HAMUJE PRZED WYCOFANIEM";
if(minerSeat.GetShipSpeed()>.08){if(dockAge>20)DockStop("BRAK HAMOWANIA / log");return;}
dockExitBrake=false;dockExitOrigin=position;dockExit=position-dockHoldForward*(minerLength+5);
}
if(rock&&Vector3D.Distance(position,dockExit)<3)
{
dockExit-=dockHoldForward*Math.Max(3,minerLength*.5);
if(Vector3D.Distance(dockExit,dockExitOrigin)>120){DockStop("BRAK WYJSCIA ZE SKALY / log");return;}
FlightAdd("EXTEND ROCK EXIT");
}
flightTarget=dockExit;
Vector3D delta=dockExit-position;MinerDrive(MinerMath.VelocityTo(delta,.5,minerAcceleration),dockHoldForward,dockHoldUp,Vector3D.Zero,Vector3D.Zero);
minerMessage="DOK: WYCOFUJE POZA SKALE";
double travel=Vector3D.Dot(dockExitOrigin-position,dockHoldForward);
if(travel>dockExitTravel+.1){dockExitTravel=travel;dockExitStall=0;}else dockExitStall+=dt;
if(!rock&&dockClearAge>=1&&MinerMath.Arrived(position,dockExit,minerSeat.GetShipSpeed()))
{FlightAdd("ROCK EXIT CLEAR");MinerSetDrills(false);dockPhase=-1;dockAge=0;NavResetProbes();}
else if(dockExitStall>20||dockAge>360)DockStop("WYCOFANIE: BRAK POSTEPU / log");return;
}
if(!dockHavePose){DockHold(minerClock-dockHeard<=3?"DOK: BRAK WOLNEGO PORTU":"DOK: CZEKAM NA RADIO MATKI");return;}
MatrixD pose=DockPose(),att=DockAttitude(pose);
Vector3D n=pose.Forward,goal=DockGoal(pose);double stand=DockStand(pose);
Vector3D gate=goal+n*stand;
flightTarget=gate;
double along=Vector3D.Dot(position-goal,n),lateral=MinerMath.CrossTrack(position,goal,n);
dockDistance=Vector3D.Distance(position,goal);
var motion=minerSeat.GetShipVelocities();
Vector3D velocity=motion.LinearVelocity+Vector3D.Cross(motion.AngularVelocity,position-minerSeat.CenterOfMass);
bool fresh=DockFresh(),ready=DockReady();
if(dockPhase==2||dockPhase==3)
{
if(!ready){dockPhase=4;dockAge=0;}
else if(dockOwn.Status==MyShipConnectorStatus.Connectable&&dockOwn.OtherConnector!=null)
{
if(dockOwn.OtherConnector.EntityId!=dockPortId){DockStop("INNY KONEKTOR");return;}
if(MinerMath.OrientationError(minerSeat.WorldMatrix,att.Forward,att.Up)<.06)
{
MinerDrive(DockFeed(goal,pose),att.Forward,att.Up,dockAngular,Vector3D.Zero);dockOwn.Connect();
if(dockOwn.Status==MyShipConnectorStatus.Connected)DockStop("POLACZONY / ROZLADUNEK");else minerMessage="DOK: ZOLTY / LACZE";return;
}
}
}
if(dockPhase==4)
{
if(dockBlocked&&dockB1>=along-.5&&dockB0<=stand+dockLength){DockHold("DOK: WYJSCIE ZASLONIETE / CZEKAM");return;}
Vector3D delta=gate-position,feedBack=fresh?DockFeed(gate,pose):Vector3D.Zero;
MinerDrive(feedBack+MinerMath.VelocityTo(delta,1,minerAcceleration),att.Forward,att.Up,fresh?dockAngular:Vector3D.Zero,Vector3D.Zero);
minerMessage=fresh?"DOK: COFAM / ZMIANA PORTU LUB ZGODY":"DOK: BRAK RADIA / COFAM PO OSI";
if(Vector3D.Distance(position,gate)<.5&&(velocity-feedBack).Length()<.2){dockPhase=0;dockAge=0;}
return;
}
if(!fresh&&dockPhase>=1){DockHold(minerClock-dockHeard<=3?"DOK: CZEKAM NA WOLNY PORT":"DOK: NA MIEJSCU / CZEKAM NA RADIO");return;}
if(dockPhase<0)dockPhase=0;
if(dockPhase==1&&Vector3D.Distance(position,gate)>2)dockPhase=0;
Vector3D target=gate;double cap=DockMaxSpeed;
Vector3D feedTarget=fresh?DockFeed(gate,pose):Vector3D.Zero;
if(dockPhase==0)
{
bool inside;target=DockMath.Waypoint(position,gate,dockCenter,dockRadius+dockHalf+2,out inside);
if(target!=gate)cap=DockTransitSpeed;
if(navCameras.Count>0)
{
bool arrived=NavMove(target,att.Forward,att.Up,cap,0);
if(!minerOwned){dockActive=false;DockRelease();return;}
if(arrived&&target==gate)dockPhase=1;
return;
}
if(Vector3D.Distance(position,gate)<.5&&(velocity-feedTarget).Length()<.2)dockPhase=1;
minerMessage=(fresh?"DOLOT ":"OSTATNIA POZYCJA ")+velocity.Length().ToString("0.0")+" m/s\nHAMOWANIE "+DockMath.BrakingDistance(velocity.Length(),minerAcceleration).ToString("0.0")+" m";
}
if(dockPhase==1)
{
minerMessage=!fresh?(minerClock-dockHeard<=3?"DOK: CZEKAM NA WOLNY PORT":"DOK: NA MIEJSCU / CZEKAM NA RADIO"):!dockAvailable?"DOK: PORT ZAJETY":dockBlocked?"DOK: MATKA ZGLASZA ZASLONIETY PORT":!dockConsent?"DOK: CZEKAM NA ZGODE MATKI":"DOK: WYROWNUJE KONEKTOR";
if(ready&&Vector3D.Distance(position,gate)<.5&&(velocity-feedTarget).Length()<.2&&MinerMath.OrientationError(minerSeat.WorldMatrix,att.Forward,att.Up)<.03)
{dockPhase=2;DockSend(3);}
}
if(dockPhase>=2)
{
if(lateral>2||along<-.4){dockPhase=4;dockAge=0;return;}
target=goal+n*(dockPhase==2?3:.02);cap=dockPhase==2?DockApproachSpeed:Math.Min(.3,DockFinalSpeed);
if(dockPhase==2&&Vector3D.Distance(position,target)<.3&&(velocity-DockFeed(target,pose)).Length()<.2)dockPhase=3;
minerMessage=dockPhase==2?"DOK: PODEJSCIE / RADIO":"DOK: DOSUWAM / CZEKAM NA ZOLTY";
if(dockPhase==3&&lateral>.12)target=goal+n*along;
}
Vector3D deltaTarget=target-position;
flightTarget=target;
double desired=Math.Min(cap,DockMath.CruiseSpeed(deltaTarget.Length(),minerAcceleration));
if(dockPhase>=1&&MinerMath.OrientationError(minerSeat.WorldMatrix,att.Forward,att.Up)>.05)desired=0;
Vector3D feed=fresh?DockFeed(target,pose):Vector3D.Zero;
Vector3D accel=fresh?Vector3D.Cross(dockAngular,Vector3D.Cross(dockAngular,target-pose.Translation)):Vector3D.Zero;
if(accel.Length()>minerAcceleration*.4){DockHold("DOK: CZEKAM AZ MATKA ZWOLNI");return;}
MinerDrive(feed+(deltaTarget.Length()>.001?deltaTarget/deltaTarget.Length()*desired:Vector3D.Zero),att.Forward,att.Up,fresh?dockAngular:Vector3D.Zero,accel);
}
bool DockDepartureReady(IMyShipConnector link)
{
if(!dockDepart){dockDepart=true;dockConsent=false;dockSent=-1e9;}
if(!DockReady()){minerMessage="ODLOT: "+(!DockFresh()?"CZEKAM NA RADIO":!dockAvailable?"PORT NIEDOSTEPNY":dockBlocked?"WYLOT ZASLONIETY":"CZEKAM NA ZGODE MATKI");return false;}
return link.OtherConnector!=null&&link.OtherConnector.EntityId==dockPortId;
}
bool DockDepartureFly(Vector3D position)
{
MatrixD pose=DockPose(),att=DockAttitude(pose);double stand=DockStand(pose);
Vector3D goal=DockGoal(pose)+pose.Forward*stand;
flightTarget=goal;
cycleDistance=Vector3D.Distance(position,goal);
if(!DockReady()){DockHold("ODLOT: CZEKAM NA RADIO / ZGODE / WOLNY WYLOT");return false;}
Vector3D feed=DockFeed(goal,pose),delta=goal-position;
MinerDrive(feed+MinerMath.VelocityTo(delta,Math.Min(5,DockTransitSpeed),minerAcceleration),att.Forward,att.Up,dockAngular,Vector3D.Zero);
minerMessage="ODLOT PO OSI / RADIO MATKI";
if(Vector3D.Distance(DockFace(dockOwn).Translation,pose.Translation)>=6)dockOwn.Enabled=true;
var motion=minerSeat.GetShipVelocities();
Vector3D v=motion.LinearVelocity+Vector3D.Cross(motion.AngularVelocity,position-minerSeat.CenterOfMass);
return cycleDistance<.5&&(v-feed).Length()<.2;
}
string DockStorage()
{
return "\nDOCKRAD1|"+dockBase+"|"+dockPortId+"|"+dockOwnId+"|"+dockLearned+"|"+DockMath.V(dockUp)+"|"+
(dockHavePose?"1":"0")+"|"+DockMath.V(dockLastFrame.Translation)+"|"+DockMath.V(dockLastFrame.Forward)+"|"+DockMath.V(dockLastFrame.Up)+"|"+
DockMath.V(dockCenter)+"|"+dockRadius.ToString("R",System.Globalization.CultureInfo.InvariantCulture)+"|"+dockBoundPort;
}
void DockLoad()
{
foreach(string line in(Storage??"").Split('\n'))
{
var p=line.Split('|');
if(p[0]=="DOCKCAM1"&&p.Length>=14)
{
Vector3D center,f,u,offset,n;
if(long.TryParse(p[2],out dockPortId)&&long.TryParse(p[3],out dockOwnId)&&DockMath.TryV(p[11],out center)&&DockMath.TryV(p[12],out f)&&DockMath.TryV(p[13],out u)&&
DockMath.TryV(p[9],out offset)&&DockMath.TryV(p[10],out n)&&DockMath.Basis(f,u))
{
MatrixD old=MatrixD.CreateWorld(center,f,u);dockCenter=center;
Vector3D forward=Vector3D.TransformNormal(n,old),up=old.Up;
if(Math.Abs(Vector3D.Dot(forward,up))>.9)up=Vector3D.CalculatePerpendicularVector(forward);
dockLastFrame=MatrixD.CreateWorld(center+Vector3D.TransformNormal(offset,old),forward,up);
dockRadius=Math.Max(10,offset.Length());dockHavePose=true;
}
continue;
}
if(p[0]!="DOCKRAD1"||p.Length!=13)continue;
long host,port,own,learned,bound;Vector3D roll,position,fw,uw,hull;double radius;
if(!long.TryParse(p[1],out host)||!long.TryParse(p[2],out port)||!long.TryParse(p[3],out own)||!long.TryParse(p[4],out learned)||
!DockMath.TryV(p[5],out roll)||!DockMath.TryV(p[7],out position)||!DockMath.TryV(p[8],out fw)||!DockMath.TryV(p[9],out uw)||!DockMath.TryV(p[10],out hull)||
!double.TryParse(p[11],System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out radius)||!long.TryParse(p[12],out bound)||
!DockMath.Basis(fw,uw)||!DockMath.Basis(Vector3D.Forward,roll)||!(radius>=0&&radius<1e6)||host<0||port<0)continue;
dockBase=host;dockPortId=port;dockOwnId=own;dockLearned=learned;dockUp=roll;dockBoundPort=bound;
dockHavePose=p[6]=="1";dockLastFrame=MatrixD.CreateWorld(position,fw,uw);dockCenter=hull;dockRadius=radius;
}
// Pose is a travel hint; consent and freshness never survive reload.
}
void DrawDock()
{
using(var frame=screen.DrawFrame())
{
float h=canvasHeight;Rect(frame,0,0,512,h,background);
Label(frame,"AUTODOK / RADIO",222,h*.12f,396,h*.13f,cyan,TextAlignment.CENTER);
DrawRadioIcon(frame);
Label(frame,dockHavePose?dockDistance.ToString("0.0")+" m":"SZUKAM PORTU",256,h*.32f,476,h*.16f,white,TextAlignment.CENTER);
Label(frame,DockFresh()?"AKTUALNA POZYCJA MATKI":minerClock-dockHeard<=3?"RADIO OK / BRAK PRZYDZIALU":"CZEKAM NA RADIO MATKI",256,h*.49f,476,h*.08f,white,TextAlignment.CENTER);
DrawMinerNotice(frame,minerMessage,white);
Label(frame,"stop = STERUJ RECZNIE",256,h*.93f,476,h*.08f,amber,TextAlignment.CENTER);
}
}

static class DockMath
{
public static double BrakingDistance(double speed,double acceleration)
{return speed*speed/(2*Math.Max(.001,acceleration*.55))+speed*1.2;}
public static double CruiseSpeed(double distance,double acceleration)
{
double a=Math.Max(.001,acceleration*.55),delay=a*1.2;
return Math.Min(Math.Max(0,distance)*.35,Math.Sqrt(delay*delay+2*a*Math.Max(0,distance))-delay);
}
public static string V(Vector3D v)
{
var c=System.Globalization.CultureInfo.InvariantCulture;
return v.X.ToString("R",c)+","+v.Y.ToString("R",c)+","+v.Z.ToString("R",c);
}
public static bool TryV(string text,out Vector3D v)
{
v=Vector3D.Zero;var p=text.Split(',');double x,y,z;
var c=System.Globalization.CultureInfo.InvariantCulture;var n=System.Globalization.NumberStyles.Float;
if(p.Length!=3||!double.TryParse(p[0],n,c,out x)||!double.TryParse(p[1],n,c,out y)||
!double.TryParse(p[2],n,c,out z)||double.IsNaN(x+y+z)||double.IsInfinity(x+y+z))return false;
v=new Vector3D(x,y,z);return v.LengthSquared()<1e20;
}
public static bool Basis(Vector3D f,Vector3D u)
{return Math.Abs(f.LengthSquared()-1)<.001&&Math.Abs(u.LengthSquared()-1)<.001&&Math.Abs(Vector3D.Dot(f,u))<.001;}
public static MatrixD Predict(MatrixD pose,Vector3D velocity,Vector3D angular,double age)
{
double speed=angular.Length();age=Math.Max(0,Math.Min(3,age));
MatrixD turn=speed>1e-8?MatrixD.CreateFromAxisAngle(angular/speed,speed*age):MatrixD.Identity;
return MatrixD.CreateWorld(pose.Translation+velocity*age,Vector3D.TransformNormal(pose.Forward,turn),Vector3D.TransformNormal(pose.Up,turn));
}
public static Vector3D Waypoint(Vector3D from,Vector3D goal,Vector3D center,double radius,out bool inside)
{
Vector3D a=from-center,b=goal-center,path=goal-from;
inside=a.Length()<radius;
if(inside||path.LengthSquared()<.001)return goal;
double t=Math.Max(0,Math.Min(1,-Vector3D.Dot(a,path)/path.LengthSquared()));
if((a+path*t).Length()>=radius)return goal;
Vector3D radial=Vector3D.Normalize(a),want=Vector3D.Normalize(b);
Vector3D tangent=want-radial*Vector3D.Dot(want,radial);
if(tangent.Length()<.001)tangent=Vector3D.CalculatePerpendicularVector(radial);else tangent.Normalize();
return center+(radial*Math.Cos(.35)+tangent*Math.Sin(.35))*radius*1.15;
}
}
// ---- END DOCK ----
// ---- CYCLE: service at the taught port, then return to the same mining route ----
int cycleStage;// 0 off, 1 awaiting service, 2 undocking, 3 return, 4 tunnel entry
bool cycleChargeHold;
long cycleConnector;
double cycleAge,cycleLevel,cycleDistance;
string cycleReport="";
readonly HashSet<long>cyclePower=new HashSet<long>();
readonly List<IMyBatteryBlock>cycleBats=new List<IMyBatteryBlock>();
readonly List<IMyShipConnector>cycleLinks=new List<IMyShipConnector>();
readonly List<IMyTerminalBlock>cycleCargo=new List<IMyTerminalBlock>();
bool CycleWaiting(){return cycleStage==1&&!minerActive&&!dockActive&&!dockPending;}
void CycleArm(){if(CycleResumeMining){cycleStage=1;cycleChargeHold=false;cycleReport="";}}
bool CycleCommand(string command)
{
if(command=="unload off"){autoUnload=false;Save();}
if(command=="stop"||command=="miner stop"){CycleCancel();return false;}
if(cycleStage>1&&command.Length>0){minerMessage="CYKL AUTO / stop = PRZERWIJ";return true;}
if(command=="start"||command=="miner"||command=="miner start"||command=="back"||
command=="miner back"||command=="dock"||command=="dock bind"||command=="dock clear"||command=="miner reset")
{cycleStage=0;cycleChargeHold=false;}
return false;
}
void CycleAutoPower()
{
foreach(long id in cyclePower)
{var b=GridTerminalSystem.GetBlockWithId(id)as IMyBatteryBlock;if(MinerOwn(b))b.ChargeMode=ChargeMode.Auto;}
cyclePower.Clear();
}
void CycleCancel()
{
cycleStage=0;dockPending=false;cycleChargeHold=true;DockRelease();
CycleAutoPower();
var c=GridTerminalSystem.GetBlockWithId(cycleConnector)as IMyShipConnector;
if(MinerOwn(c))c.Enabled=true;
cycleConnector=0;Save();
}
string CycleStorage(){return cycleConnector==0&&cyclePower.Count==0?"":"\nCYCLE1|"+cycleConnector+"|"+string.Join(",",cyclePower);}
void CycleRecover()
{
foreach(string line in(Storage??"").Split('\n'))
{
if(!line.StartsWith("CYCLE1|"))continue;
var p=line.Split('|');long id;
if(p.Length!=3)continue;
if(long.TryParse(p[1],out id))
{var c=GridTerminalSystem.GetBlockWithId(id)as IMyShipConnector;if(MinerOwn(c))c.Enabled=true;}
foreach(string item in p[2].Split(','))if(long.TryParse(item,out id))
{var b=GridTerminalSystem.GetBlockWithId(id)as IMyBatteryBlock;if(MinerOwn(b))b.ChargeMode=ChargeMode.Auto;}
}
cycleChargeHold=(Storage??"").Contains("\nCYCLE1|");// Recovery never schedules departure.
}
void CycleTick(double dt)
{
GridTerminalSystem.GetBlocksOfType(cycleLinks,c=>MinerOwn(c)&&c.Status==MyShipConnectorStatus.Connected);
bool joined=cycleLinks.Count>0;
if(!joined)cycleChargeHold=false;
GridTerminalSystem.GetBlocksOfType(cycleBats,b=>MinerOwn(b));
double energy=0,capacity=0,low=1,input=0;int off=0;bool full=cycleBats.Count>0,changed=false;
foreach(var b in cycleBats)
{
energy+=b.CurrentStoredPower;capacity+=b.MaxStoredPower;
low=Math.Min(low,b.MaxStoredPower>0?b.CurrentStoredPower/b.MaxStoredPower:0);input+=b.CurrentInput;
if(!b.IsWorking)off++;
if(!b.IsWorking||b.MaxStoredPower<=0||b.CurrentStoredPower<b.MaxStoredPower*.999)full=false;
if(joined&&!cycleChargeHold&&cycleStage<2&&cyclePower.Add(b.EntityId))changed=true;
}
cycleLevel=capacity>0?energy/capacity:0;
if(changed)Save();
if(joined&&!cycleChargeHold&&cycleStage<2)
{foreach(var b in cycleBats)b.ChargeMode=full?ChargeMode.Auto:ChargeMode.Recharge;}
else if(cyclePower.Count>0){CycleAutoPower();Save();}
if(cycleStage==0)return;
if(cycleStage>1){CycleFly(dt,joined);return;}
if(minerActive||dockActive||dockPending)return;
if(!joined||minerMission==null){CycleCancel();return;}
var link=cycleLinks[0];var other=link.OtherConnector;
if(cycleLinks.Count!=1||link.EntityId!=dockOwnId||other==null||other.EntityId!=dockPortId)
{MinerStop("CYKL: INNY DOK / STOP");return;}
GridTerminalSystem.GetBlocksOfType(cycleCargo,b=>MinerOwn(b)&&(b is IMyCargoContainer||b is IMyShipDrill||b is IMyShipConnector));
CycleDrain();
int stacks=0;double liters=0;
foreach(var b in cycleCargo)for(int i=0;i<b.InventoryCount;i++)
{var v=b.GetInventory(i);stacks+=v.ItemCount;liters+=(double)v.CurrentVolume*1000;}
cycleReport=string.Format(System.Globalization.CultureInfo.InvariantCulture,"bat={0:0.0} low={1:0.0} inMW={2:0.0000} off={3} cargoL={4:0.00} stacks={5}",cycleLevel*100,low*100,input,off,liters,stacks);
minerMessage=!autoUnload?"WLACZ unload on":stacks>0?"KARGO "+liters.ToString("0.0")+" L\n"+unloadStatus:!full?
off>0?"BATERIA NIE DZIALA: "+off:cycleBats.Count==0?"BRAK BATERII":input<=0?"PUSTY / BRAK LADOWANIA":"LADUJE / MIN. "+(low*100).ToString("0.0")+"%":"PELNE BATERIE / START";
if(!autoUnload||stacks>0||!full)return;
if(!DockDepartureReady(link))return;
CycleAutoPower();Save();
string error=MinerScan();
if(error.Length==0)error=MinerCheckHardware(false,true);
if(error.Length==0)error=MinerResourceLimit();
if(error.Length>0){minerMessage="CYKL: "+error;return;}
if(!MinerOwn(link)||link.Status!=MyShipConnectorStatus.Connected||link.OtherConnector==null||link.OtherConnector.EntityId!=dockPortId)return;
minerGridId=Me.CubeGrid.EntityId;minerGridMin=Me.CubeGrid.Min;minerGridMax=Me.CubeGrid.Max;
MinerCapturePilot();minerOwned=true;minerWarmup=0;
cycleConnector=link.EntityId;cycleStage=2;cycleAge=0;Save();
link.Disconnect();link.Enabled=false;
Runtime.UpdateFrequency=UpdateFrequency.Update10;
}
void CycleDrain()
{
if(!autoUnload)return;
int attempts=0;
foreach(var b in cycleCargo)
{
if(b is IMyCargoContainer)continue;
for(int i=0;i<b.InventoryCount;i++)
{
var source=b.GetInventory(i);items.Clear();source.GetItems(items);
foreach(var item in items)foreach(var to in cycleCargo)
{
if(!(to is IMyCargoContainer))continue;
if(++attempts>16)return;
var target=to.GetInventory(0);
var current=source.GetItemByID(item.ItemId);
if(!current.HasValue)break;
if(!target.IsFull&&source.CanTransferItemTo(target,current.Value.Type))source.TransferItemTo(target,current.Value);
if(!source.GetItemByID(item.ItemId).HasValue)break;
}
}
}
}
void CycleFly(double dt,bool joined)
{
cycleAge+=dt;minerWarmup+=dt;
if(dt>1||minerMission==null){MinerStop("CYKL: PRZERWA / STOP");return;}
if(joined)
{if(cycleAge>5)MinerStop("CYKL: NIE ODLACZONO");return;}
string error=MinerCheckHardware(true);
if(error.Length==0)error=MinerResourceLimit();
if(error.Length>0){MinerStop(error);return;}
Vector3D position=minerSeat.GetPosition(),entry=minerMission.Entry;
if(cycleStage==2)
{
if(!DockDepartureFly(position))return;
dockOwn.Enabled=true;cycleConnector=0;cycleStage=3;DockRelease();Save();return;
}
Vector3D goal=cycleStage==3?entry-minerMission.Forward*(minerLength+5):entry;
Vector3D forward=minerMission.Forward,up=minerMission.Up;
Vector3D target=goal;
if(cycleStage==3)
{bool inside;target=DockMath.Waypoint(position,goal,dockCenter,dockRadius+minerLength+3,out inside);}
if(cycleStage==3&&navCameras.Count>0)
{
bool arrived=NavMove(target,forward,up,DockMaxSpeed,navRock);
if(arrived&&target==goal){cycleStage=4;NavResetProbes();}return;
}
cycleDistance=Vector3D.Distance(position,goal);
double cap=target==goal?DockMaxSpeed:DockTransitSpeed;
flightTarget=target;
Vector3D delta=target-position;
Vector3D desired=delta.Length()>.01?Vector3D.Normalize(delta)*Math.Min(cap,DockMath.CruiseSpeed(delta.Length(),minerAcceleration)):Vector3D.Zero;
double angle=MinerMath.OrientationError(minerSeat.WorldMatrix,forward,up);
if(cycleStage==4)
{
error=MinerObstacle();if(error.Length>0){MinerStop(error);return;}
desired=angle>.05?Vector3D.Zero:MinerMath.VelocityTo(delta,MinerReturnSpeed,minerAcceleration);
}
MinerSetDrills(cycleStage==4);
MinerDrive(desired,forward,up,Vector3D.Zero,Vector3D.Zero);
minerMessage="LOT "+minerSeat.GetShipSpeed().ToString("0.0")+" m/s\nOTWOR "+(minerMission.Hole+1)+"/"+minerMission.Count;
if(cycleDistance>.25||minerSeat.GetShipSpeed()>.15||angle>.03)return;
if(cycleStage<4){cycleStage++;return;}
cycleStage=0;minerMission.SetRock(minerMission.RockDistance);minerMission.ContinueAfterBack=true;
minerActive=true;minerWarmup=0;minerResourceAge=minerRayAge=1;minerRayWait=0;
MinerNewStage();Save();minerMessage="KONTYNUUJE KOPANIE";
}
void DrawCycle()
{
using(var frame=screen.DrawFrame())
{
float h=canvasHeight;Rect(frame,0,0,512,h,background);
string title=cycleStage==1?"SERWIS / DOK":cycleStage==2?"ODLACZAM":cycleStage==3?"WRACAM DO KOPANIA":"WEJSCIE DO TUNELU";
Label(frame,title,222,h*.12f,396,h*.13f,cyan,TextAlignment.CENTER);
DrawRadioIcon(frame);
Label(frame,cycleStage==1?(cycleLevel*100).ToString("0.0")+"%":cycleDistance.ToString("0.0")+" m",256,h*.32f,476,h*.17f,white,TextAlignment.CENTER);
Label(frame,cycleStage==1?"BATERIE / OTWOR "+(minerMission.Hole+1)+"/"+minerMission.Count:"DO CELU",256,h*.49f,476,h*.08f,white,TextAlignment.CENTER);
DrawMinerNotice(frame,minerMessage,white);
Label(frame,"stop = ANULUJ CYKL",256,h*.93f,476,h*.08f,amber,TextAlignment.CENTER);
}
}
// ---- END CYCLE ----
// ---- MAP: history of actual ray hits and ores actually gained while drilling ----
class MapRock {public long Id;public Vector3D Center;public double Radius;public string OreLabel="";}
class MapDeposit {public long Rock;public string Ore;public Vector3D Entry,Forward,Up;}
readonly List<MapRock>mapRocks=new List<MapRock>();
readonly Dictionary<long,MapRock>mapLookup=new Dictionary<long,MapRock>();
readonly HashSet<string>mapKnownDeposits=new HashSet<string>();
readonly List<MapDeposit>mapDeposits=new List<MapDeposit>();
readonly List<IMyTerminalBlock>mapInventory=new List<IMyTerminalBlock>();
readonly List<IMyShipDrill>mapDrilling=new List<IMyShipDrill>();
readonly List<IMyShipController>mapSeats=new List<IMyShipController>();
readonly List<IMyTextPanel>mapDisplays=new List<IMyTextPanel>();
readonly Dictionary<string,double>mapPrevious=new Dictionary<string,double>(),mapNow=new Dictionary<string,double>();
MapDeposit mapTarget;
IMyShipController mapObserver;
bool mapBaseline,mapWasDrilling,mapDirty;
long mapCutRock;
Vector3D mapCutEntry,mapCutForward,mapCutUp;
double mapSaved,mapPassiveAt=-1e9;
string mapNotice="";
MapRock MapRemember(MyDetectedEntityInfo e)
{
if(e.IsEmpty()||e.Type!=MyDetectedEntityType.Asteroid||!DockFinite(e.Position))return null;
double radius=e.BoundingBox.HalfExtents.Length();if(!(radius>0&&radius<50000))return null;
MapRock rock;mapLookup.TryGetValue(e.EntityId,out rock);
if(rock==null)
{
if(mapRocks.Count>=MapMaxAsteroids){mapNotice="HISTORIA PELNA / "+MapMaxAsteroids;return null;}
rock=new MapRock{Id=e.EntityId};mapRocks.Add(rock);mapLookup[rock.Id]=rock;mapDirty=true;
}
if(Vector3D.Distance(rock.Center,e.Position)>.1||Math.Abs(rock.Radius-radius)>.1)mapDirty=true;
rock.Center=e.Position;rock.Radius=radius;return rock;
}
string MapOre(string text)
{
text=text.Trim().ToLowerInvariant().Replace('ż','z').Replace('ł','l').Replace('ó','o');
switch(text)
{
case "uran":case "uranium":return "Uranium";
case "zelazo":case "iron":return "Iron";
case "nikiel":case "nickel":return "Nickel";
case "kobalt":case "cobalt":return "Cobalt";
case "srebro":case "silver":return "Silver";
case "zloto":case "gold":return "Gold";
case "krzem":case "silicon":return "Silicon";
case "magnez":case "magnesium":return "Magnesium";
case "platyna":case "platinum":return "Platinum";
case "lod":case "ice":return "Ice";
case "kamien":case "stone":return "Stone";
}
return "";
}
MapDeposit MapFindOre(string ore)
{
if(ore.Length==0)return null;
MapDeposit result=null;double best=double.MaxValue;
Vector3D home=dockHavePose?dockCenter:Me.GetPosition();
foreach(var d in mapDeposits)
{
if(d.Ore!=ore||Vector3D.Distance(d.Entry,home)>NavSearchRadius)continue;
double distance=Vector3D.Distance(d.Entry,Me.GetPosition());
if(distance<best){best=distance;result=d;}
}
return result;
}
void MapGoTarget()
{
MapRock rock;mapLookup.TryGetValue(mapTarget.Rock,out rock);
if(rock==null||Vector3D.Distance(mapTarget.Entry,navHome)>NavSearchRadius)
{NavReturn("ZLOZE POZA 10 km / POWROT");return;}
navRock=rock.Id;navForward=mapTarget.Forward;navUp=mapTarget.Up;navEntry=mapTarget.Entry;
Vector3D offset=navEntry-rock.Center;double b=Vector3D.Dot(offset,-navForward),radius=rock.Radius+minerLength+10;
double back=Math.Max(30,Math.Sqrt(Math.Max(0,b*b-offset.LengthSquared()+radius*radius))-b);
navGate=navEntry-navForward*back;navStage=NavStage.Gate;navAvoid=false;navAvoidCount=0;NavResetProbes();
minerMessage="LOT DO ZAPISU: "+mapTarget.Ore;
}
void MapTick()
{
GridTerminalSystem.GetBlocksOfType(mapSeats,c=>MinerOwn(c)&&c.IsWorking);
mapObserver=mapSeats.Find(c=>c.IsMainCockpit)??(mapSeats.Count>0?mapSeats[0]:null);
GridTerminalSystem.GetBlocksOfType(mapInventory,b=>MinerOwn(b)&&(b is IMyCargoContainer||b is IMyShipDrill||b is IMyShipConnector));
GridTerminalSystem.GetBlocksOfType(mapDrilling,d=>MinerOwn(d)&&d.Enabled&&d.IsWorking);
MapPassive();
bool cutting=mapObserver!=null&&mapDrilling.Count>0;
foreach(var b in mapInventory){var c=b as IMyShipConnector;if(c!=null&&c.Status==MyShipConnectorStatus.Connected)cutting=false;}
mapNow.Clear();
foreach(var b in mapInventory)for(int k=0;k<b.InventoryCount;k++)
{
items.Clear();b.GetInventory(k).GetItems(items);
foreach(var item in items)if(item.Type.TypeId=="MyObjectBuilder_Ore")
{double n;mapNow.TryGetValue(item.Type.SubtypeId,out n);mapNow[item.Type.SubtypeId]=n+(double)item.Amount;}
}
if(cutting)
{
if(!mapWasDrilling)
{mapCutRock=0;mapCutEntry=mapObserver.GetPosition();mapCutForward=mapObserver.WorldMatrix.Forward;mapCutUp=mapObserver.WorldMatrix.Up;}
// Mining route origin is outside the tunnel; never save the moving drill tip as a landing point.
if(minerActive&&minerMission!=null)
{mapCutEntry=minerMission.Entry;mapCutForward=minerMission.Forward;mapCutUp=minerMission.Up;}
if(navCameras.Count==0)NavDiscover();
IMyCameraBlock camera=null;
foreach(var c in navCameras)if(NavRaycast(c)&&(c.RaycastDistanceLimit<0||c.RaycastDistanceLimit>=50)&&Vector3D.Dot(c.WorldMatrix.Forward,mapObserver.WorldMatrix.Forward)>.999&&c.CanScan(50)&&
(camera==null||c.AvailableScanRange>camera.AvailableScanRange))camera=c;
long observed=0;
if(camera!=null)
{
var hit=camera.Raycast(50);var rock=MapRemember(hit);
if(rock!=null&&hit.HitPosition.HasValue&&Vector3D.Distance(hit.HitPosition.Value,mapObserver.GetPosition())<Math.Max(12,minerTip+4))observed=rock.Id;
}
if(observed!=0)
{
if(mapCutRock!=0&&mapCutRock!=observed){mapCutEntry=mapObserver.GetPosition();mapCutForward=mapObserver.WorldMatrix.Forward;mapCutUp=mapObserver.WorldMatrix.Up;}
mapCutRock=observed;
if(mapBaseline)foreach(var pair in mapNow)
{
double previous;mapPrevious.TryGetValue(pair.Key,out previous);
if(pair.Value>previous+.01)MapLearn(pair.Key,mapCutEntry,mapCutForward,mapCutUp);
}
}
}
mapWasDrilling=cutting;mapPrevious.Clear();foreach(var pair in mapNow)mapPrevious[pair.Key]=pair.Value;mapBaseline=true;
if(mapDirty&&minerClock-mapSaved>=10){mapSaved=minerClock;mapDirty=false;Save();}
}
void MapPassive()
{
if(mapObserver==null||NavBusy()||mapDrilling.Count>0||minerClock-mapPassiveAt<1.5)return;
mapPassiveAt=minerClock;NavDiscover();
IMyCameraBlock best=null;double distance=0;
foreach(var c in navCameras)
{
if(!NavRaycast(c)||Vector3D.Dot(c.WorldMatrix.Forward,mapObserver.WorldMatrix.Forward)<.999)continue;
double reach=Math.Min(NavScanRange,NavSearchRadius);
if(c.RaycastDistanceLimit>0)reach=Math.Min(reach,c.RaycastDistanceLimit);
if(reach<1||!c.CanScan(reach))continue;
if(best==null||reach>distance||reach==distance&&c.AvailableScanRange>best.AvailableScanRange){best=c;distance=reach;}
}
if(best!=null)MapRemember(best.Raycast(distance));
}
void MapLearn(string ore,Vector3D entry,Vector3D forward,Vector3D up)
{
if(ore.Length==0||ore.IndexOfAny(new char[]{'|','\n','\r'})>=0||!DockMath.Basis(forward,up))return;
if(mapKnownDeposits.Contains(mapCutRock+"|"+ore))return;
if(mapDeposits.Count>=512){mapNotice="PELNY KATALOG ZLOZ";return;}
mapDeposits.Add(new MapDeposit{Rock=mapCutRock,Ore=ore,Entry=entry,Forward=forward,Up=up});
mapKnownDeposits.Add(mapCutRock+"|"+ore);MapRock rock;
if(ore!="Stone"&&ore!="Ice"&&mapLookup.TryGetValue(mapCutRock,out rock)&&rock.OreLabel.Length==0)rock.OreLabel=ore;
mapDirty=true;mapNotice="ZAPISANO "+ore.ToUpperInvariant();
}
string MapStorage()
{
var b=new StringBuilder();
foreach(var r in mapRocks)b.Append("\nMAPR1|").Append(r.Id).Append('|').Append(DockMath.V(r.Center)).Append('|').Append(r.Radius.ToString("R",System.Globalization.CultureInfo.InvariantCulture));
foreach(var d in mapDeposits)b.Append("\nMAPO1|").Append(d.Rock).Append('|').Append(d.Ore).Append('|').Append(DockMath.V(d.Entry)).Append('|').Append(DockMath.V(d.Forward)).Append('|').Append(DockMath.V(d.Up));
return b.ToString();
}
void MapLoad()
{
foreach(string line in(Storage??"").Split('\n'))
{
var p=line.Split('|');long id;Vector3D a,f,u;double radius;
if(p.Length==4&&p[0]=="MAPR1"&&long.TryParse(p[1],out id)&&id>0&&DockMath.TryV(p[2],out a)&&
double.TryParse(p[3],System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out radius)&&radius>0&&radius<50000&&
mapRocks.Count<MapMaxAsteroids&&!mapLookup.ContainsKey(id))
{var rock=new MapRock{Id=id,Center=a,Radius=radius};mapRocks.Add(rock);mapLookup[id]=rock;}
if(p.Length==6&&p[0]=="MAPO1"&&long.TryParse(p[1],out id)&&mapLookup.ContainsKey(id)&&p[2].Length>0&&p[2].Length<64&&
DockMath.TryV(p[3],out a)&&DockMath.TryV(p[4],out f)&&DockMath.TryV(p[5],out u)&&DockMath.Basis(f,u)&&mapDeposits.Count<512&&
!mapKnownDeposits.Contains(id+"|"+p[2]))
{mapDeposits.Add(new MapDeposit{Rock=id,Ore=p[2],Entry=a,Forward=f,Up=u});mapKnownDeposits.Add(id+"|"+p[2]);
if(p[2]!="Stone"&&p[2]!="Ice"&&mapLookup[id].OreLabel.Length==0)mapLookup[id].OreLabel=p[2];}
}
}
bool RadarPanel(IMyTextPanel p){return p.CustomName.Contains("[SEAI] RADAR")||p.BlockDefinition.SubtypeId.Contains("TransparentLCD")&&!p.CustomName.Contains("[SEAI] MAP")&&!p.CustomName.Contains("[SEAI] CARGO");}
readonly List<IMyTextPanel>radarPanels=new List<IMyTextPanel>();
readonly IMyTextPanel[]radarTiles=new IMyTextPanel[9];
bool RadarFind()
{
GridTerminalSystem.GetBlocksOfType(radarPanels,p=>MinerOwn(p)&&p.IsWorking&&RadarPanel(p));
Array.Clear(radarTiles,0,9);
bool named=false;
foreach(var p in radarPanels)if(p.CustomName.Contains("[SEAI] RADAR"))named=true;
if(named)radarPanels.RemoveAll(p=>!p.CustomName.Contains("[SEAI] RADAR"));
if(radarPanels.Count!=9)return false;
if(named)
{
foreach(var p in radarPanels)
{
int start=p.CustomName.IndexOf("[SEAI] RADAR",StringComparison.Ordinal),n;
if(start<0||!int.TryParse(p.CustomName.Substring(start+12).Trim(),out n)||n<1||n>9||radarTiles[n-1]!=null)return false;
radarTiles[n-1]=p;
}
return true;
}
if(mapObserver==null)return false;
Vector3D up=new Vector3D(Base6Directions.GetIntVector(mapObserver.Orientation.Up)),forward=new Vector3D(Base6Directions.GetIntVector(mapObserver.Orientation.Forward)),right=Vector3D.Cross(forward,up);
double left=double.MaxValue,bottom=left,top=double.MinValue,end=top;
Vector3D first=new Vector3D(radarPanels[0].Position);
foreach(var p in radarPanels)
{
Vector3D pos=new Vector3D(p.Position);
if(Math.Abs(Vector3D.Dot(pos-first,forward))>.01||p.Orientation.Up!=radarPanels[0].Orientation.Up||p.Orientation.Forward!=radarPanels[0].Orientation.Forward)return false;
left=Math.Min(left,Vector3D.Dot(pos,right));end=Math.Max(end,Vector3D.Dot(pos,right));bottom=Math.Min(bottom,Vector3D.Dot(pos,up));top=Math.Max(top,Vector3D.Dot(pos,up));
}
if(end-left<1||top-bottom<1)return false;
foreach(var p in radarPanels)
{
Vector3D pos=new Vector3D(p.Position);double x=(Vector3D.Dot(pos,right)-left)*2/(end-left),y=(top-Vector3D.Dot(pos,up))*2/(top-bottom);
int col=(int)Math.Round(x),row=(int)Math.Round(y);
if(Math.Abs(x-col)>.01||Math.Abs(y-row)>.01||radarTiles[row*3+col]!=null)return false;
radarTiles[row*3+col]=p;
}
return true;
}
IMyTextPanel MapPanel()
{
GridTerminalSystem.GetBlocksOfType(mapDisplays,p=>MinerOwn(p)&&p.IsWorking&&!RadarPanel(p));
if(MapLcdName.Length>0)return mapDisplays.Find(p=>p.CustomName==MapLcdName);
var named=mapDisplays.Find(p=>p.CustomName.Contains("[SEAI] MAP"));if(named!=null)return named;
if(mapDisplays.Count!=2||mapObserver==null)return null;
Vector3D up=new Vector3D(Base6Directions.GetIntVector(mapObserver.Orientation.Up));
double a=Vector3D.Dot(new Vector3D(mapDisplays[0].Position),up),b=Vector3D.Dot(new Vector3D(mapDisplays[1].Position),up);
return a==b?(mapDisplays[0].EntityId>mapDisplays[1].EntityId?mapDisplays[0]:mapDisplays[1]):a<b?mapDisplays[0]:mapDisplays[1];
}
Vector2 MapProject(Vector3D point,Vector3D center,MatrixD inverse,double range,float h)
{
Vector3D v=Vector3D.TransformNormal(point-center,inverse)/range;
float radius=Math.Min(226,h*.37f);
return new Vector2(256+(float)v.X*radius,h*.51f+(float)(v.Z*.46-v.Y*.70)*radius);
}
void MapLine(MySpriteDrawFrame f,Vector2 a,Vector2 b,Color color,float width=1)
{
Vector2 d=b-a;if(d.Length()<.01)return;
f.Add(new MySprite(SpriteType.TEXTURE,"SquareSimple",origin+(a+b)*(.5f*scale),new Vector2(d.Length()*scale,width*scale),color,null,TextAlignment.CENTER,(float)Math.Atan2(d.Y,d.X)));
}
readonly List<MySprite>radarSprites=new List<MySprite>();
double mapZoom=250;
class MapBlip {public Vector2 Point;public double Height;public int Count;public bool Mother,Target;}
void MapAdd(Dictionary<int,MapBlip> blips,Vector2 point,double height,bool mother,bool target)
{
if(mother){blips[-1]=new MapBlip{Point=point,Height=height,Mother=true};return;}
int x=(int)(point.X/40),y=(int)(point.Y/40),key=x+y*32;
MapBlip found=null;
for(int dy=-1;dy<=1&&found==null;dy++)for(int dx=-1;dx<=1;dx++)
{
MapBlip item;
if(blips.TryGetValue(x+dx+(y+dy)*32,out item)&&Vector2.DistanceSquared(item.Point,point)<1296){found=item;break;}
}
if(found==null&&!blips.TryGetValue(key,out found))
{
if(blips.Count>=64)return;
found=new MapBlip{Point=point};blips.Add(key,found);
}
found.Point=(found.Point*found.Count+point)/(found.Count+1);found.Height+=height;found.Count++;
found.Target|=target;
}
string MapDistance(double d){return d<1000?d.ToString("0")+" m":(d/1000).ToString("0.0")+" km";}
void DrawMapLcd()
{
var p=MapPanel();
if(p!=null&&p.SurfaceSize.X>0&&p.SurfaceSize.Y>0)
{
screen=p;screen.ContentType=ContentType.SCRIPT;screen.Script="";screen.ScriptBackgroundColor=background;
scale=screen.SurfaceSize.X/512f;canvasHeight=screen.SurfaceSize.Y/scale;origin=(screen.TextureSize-screen.SurfaceSize)/2f;
DrawRadar(false);
}
bool ready=RadarFind();
if(radarPanels.Count==0)return;
if(!ready)
{
Echo("RADAR 3x3: 9 LCD w jednej plaszczyznie albo nazwy [SEAI] RADAR 1..9");
foreach(var lcd in radarPanels){lcd.ContentType=ContentType.SCRIPT;lcd.Script="";lcd.ScriptBackgroundColor=new Color(0,0,0,0);using(var blank=lcd.DrawFrame()){} }
return;
}
screen=radarTiles[0];scale=1;origin=Vector2.Zero;canvasHeight=512;radarSprites.Clear();DrawRadar(true);
for(int i=0;i<9;i++)
{
var lcd=radarTiles[i];if(lcd.SurfaceSize.X<=0||lcd.SurfaceSize.Y<=0)continue;
lcd.ContentType=ContentType.SCRIPT;lcd.Script="";lcd.ScriptBackgroundColor=new Color(0,0,0,0);
float zoom=Math.Min(lcd.SurfaceSize.X,lcd.SurfaceSize.Y)*3/512;
Vector2 offset=(lcd.TextureSize-lcd.SurfaceSize)/2-new Vector2(i%3,i/3)*(512f/3)*zoom;
using(var frame=lcd.DrawFrame())foreach(var original in radarSprites)
{
var sprite=original;sprite.Position=offset+original.Position*zoom;sprite.Size=original.Size*zoom;
if(sprite.Type==SpriteType.TEXT)sprite.RotationOrScale*=zoom;
else if(sprite.Position.HasValue&&sprite.Size.HasValue)
{
float margin=sprite.Size.Value.Length()/2;Vector2 at=sprite.Position.Value;
if(at.X+margin<0||at.Y+margin<0||at.X-margin>lcd.TextureSize.X||at.Y-margin>lcd.TextureSize.Y)continue;
}
frame.Add(sprite);
}
}
}
void DrawRadar(bool hud)
{
MatrixD basis=mapObserver!=null?mapObserver.WorldMatrix:Me.WorldMatrix,inverse=MatrixD.Transpose(basis);
Vector3D center=mapObserver!=null?mapObserver.GetPosition():Me.GetPosition();
double motherDistance=Vector3D.Distance(dockCenter,center),farthest=80;
foreach(var rock in mapRocks){double d=Vector3D.Distance(rock.Center,center);if(d<=NavSearchRadius)farthest=Math.Max(farthest,d);}
if(dockHavePose&&motherDistance<=NavSearchRadius)farthest=Math.Max(farthest,motherDistance);
double want=Math.Min(NavSearchRadius,farthest*1.12);
if(mapZoom<want||mapZoom>want*2.5)
{mapZoom=NavSearchRadius;foreach(double level in new double[]{100,250,500,1000,2000,3000,5000,10000})if(level>=want){mapZoom=Math.Min(level,NavSearchRadius);break;}}
double range=mapZoom;float h=canvasHeight,radius=Math.Min(226,h*.37f);
Vector2 own=new Vector2(256,h*.51f);
var blips=new Dictionary<int,MapBlip>();
if(dockHavePose&&motherDistance<=range)MapAdd(blips,MapProject(dockCenter,center,inverse,range,h),Vector3D.Dot(dockCenter-center,basis.Up),true,false);
for(int pass=0;pass<2;pass++)foreach(var rock in mapRocks)
{
if((rock.Id==navRock)!=(pass==0)||Vector3D.Distance(rock.Center,center)>range)continue;
MapAdd(blips,MapProject(rock.Center,center,inverse,range,h),Vector3D.Dot(rock.Center-center,basis.Up),false,rock.Id==navRock);
}
using(var f=hud?new MySpriteDrawFrame(frame=>frame.AddToList(radarSprites)):screen.DrawFrame())
{
if(!hud)Rect(f,0,0,512,h,background);Label(f,"RADAR 3D",20,h*.048f,hud?136:230,h*.065f,amber);DrawRadioIcon(f);
Label(f,MapDistance(range),414,h*.048f,180,h*.045f,white,TextAlignment.RIGHT);
Label(f,"PRZOD",256,h*.103f,150,h*.032f,dim,TextAlignment.CENTER);
// Thin segments retain their width when stretched over the transparent wall.
foreach(float ring in new float[]{.25f,.5f,.75f,1})
{
Vector2 previous=own+new Vector2(radius*ring,0);
for(int step=1;step<=48;step++)
{
double angle=step*Math.PI/24;
Vector2 next=own+new Vector2((float)Math.Cos(angle)*radius*ring,(float)Math.Sin(angle)*radius*ring*.46f);
MapLine(f,previous,next,ring==1?new Color(230,115,20):new Color(140,67,13),ring==1?1.2f:.7f);previous=next;
}
}
MapLine(f,own-new Vector2(radius,0),own+new Vector2(radius,0),new Color(65,30,8));
MapLine(f,own,own+new Vector2(-radius*.707f,-radius*.325f),new Color(145,70,12));
MapLine(f,own,own+new Vector2(radius*.707f,-radius*.325f),new Color(145,70,12));
for(int tick=0;tick<12;tick++)
{
double angle=tick*Math.PI/6;Vector2 n=new Vector2((float)Math.Sin(angle),(float)Math.Cos(angle)*.46f);
MapLine(f,own+n*(radius+4),own+n*(radius+9),new Color(210,100,15),2);
}
f.Add(new MySprite(SpriteType.TEXTURE,"Triangle",origin+own*scale,new Vector2(20,12)*scale,amber));
int visible=0;
MapBlip motherBlip;bool motherVisible=blips.TryGetValue(-1,out motherBlip);
Vector2 motherLabel=motherVisible?motherBlip.Point:Vector2.Zero;
if(motherVisible&&Vector2.DistanceSquared(motherLabel,own)<625)motherLabel=own+new Vector2(-30,-20);
foreach(var blip in blips.Values)
{
visible+=blip.Count;
string key=blip.Mother?"M":"A"+(blip.Count>1?blip.Count.ToString():"");
Color c=blip.Mother?(DockFresh()?cyan:amber):blip.Target?green:amber;
double height=blip.Height/(blip.Mother?1:Math.Max(1,blip.Count));
Vector2 foot=blip.Point+new Vector2(0,(float)(height/range)*radius*.7f);
MapLine(f,foot,blip.Point,c,2);
f.Add(new MySprite(SpriteType.TEXTURE,"CircleHollow",origin+foot*scale,new Vector2(13,6)*scale,c));
float size=Math.Min(27,Math.Max(16,h*.048f)),width=Math.Max(26,key.Length*size*.65f);
Vector2 label=blip.Point;
if(Vector2.DistanceSquared(label,own)<625)label=own+new Vector2(blip.Mother?-30:30,-20);
if(!blip.Mother&&motherVisible&&Math.Abs(label.X-motherLabel.X)<(width+26)/2+4&&Math.Abs(label.Y-motherLabel.Y)<size+4)
label.Y=motherLabel.Y+(label.Y<motherLabel.Y?-1:1)*(size+8);
if(!hud)Rect(f,label.X-width/2-2,label.Y-size/2-2,width+4,size+4,background);
Label(f,key,label.X,label.Y,width,size,c,TextAlignment.CENTER);
}
if(hud)
{
Label(f,"ASTEROIDY",85,h*.845f,146,h*.045f,amber,TextAlignment.CENTER);
Label(f,visible+" / "+mapRocks.Count,85,h*.91f,146,h*.065f,amber,TextAlignment.CENTER);
Label(f,"A = ASTEROIDA",256,h*.86f,146,h*.03f,dim,TextAlignment.CENTER);
Label(f,"M = MATKA",256,h*.915f,146,h*.03f,cyan,TextAlignment.CENTER);
Label(f,"KRESKA = WYSOKOSC",256,h*.97f,146,h*.025f,dim,TextAlignment.CENTER);
Label(f,"MATKA",427,h*.845f,146,h*.045f,cyan,TextAlignment.CENTER);
Label(f,dockHavePose?MapDistance(motherDistance):"BRAK",427,h*.91f,146,h*.065f,dockHavePose&&DockFresh()?cyan:dim,TextAlignment.CENTER);
Label(f,dockHavePose?(DockFresh()?"RADIO":"ZAPIS"):"",427,h*.97f,146,h*.025f,dim,TextAlignment.CENTER);
}
else
{
Label(f,"ASTEROIDY "+visible+" / "+mapRocks.Count,20,h*.925f,250,h*.04f,amber);
Label(f,dockHavePose?"M: "+MapDistance(motherDistance)+(DockFresh()?"":" / ZAPIS"):"M: BRAK",492,h*.925f,225,h*.04f,dockHavePose&&DockFresh()?cyan:dim,TextAlignment.RIGHT);
Label(f,"A = ASTEROIDA   M = MATKA   KRESKA = WYSOKOSC",256,h*.975f,476,h*.03f,dim,TextAlignment.CENTER);
}
}
}
// ---- END MAP ----
// ---- NAVIGATION: own-grid cameras, autonomous search and approach ----
enum NavStage {Off,Service,Depart,Search,Travel,Gate,Approach}
NavStage navStage,navPaused;
bool navRun,navResumeRun,navResumeDock;
int navResumeCycle,navNode,navScanFace,navScanCell,navScanMask,navProbeIndex,navAvoidCount;
MyDetectedEntityInfo navCandidate;
long navRock;
double navAge,navScanAge,navDistance,navProgressAge,navLastDistance=double.MaxValue;
double navAlignSince=-1;
Vector3D navAlignGoal;
bool navContact;
Vector3D navContactPoint;
double navContactSince;
Vector3D navHome,navGoal,navEntry,navForward,navUp,navSearchForward,navSearchUp;
Vector3D navGate;
Vector3D navAvoidGoal,navAvoidTarget;
Vector3D navProgressGoal;
bool navAvoid;
readonly List<IMyCameraBlock>navCameras=new List<IMyCameraBlock>();
readonly List<MyDetectedEntityInfo>navObstacles=new List<MyDetectedEntityInfo>();
readonly Vector3D[]navProbeStart=new Vector3D[5],navProbeDirection=new Vector3D[5];
readonly double[]navProbeRange=new double[5],navProbeTime=new double[5];
Vector3D navRayEnd;
bool NavCamera(IMyCameraBlock c){return MinerOwn(c);}
bool NavRaycast(IMyCameraBlock c)
{
if(!NavCamera(c)||!c.IsFunctional)return false;
if(!c.Enabled)c.Enabled=true;
if(!c.EnableRaycast)c.EnableRaycast=true;
return c.IsWorking&&c.EnableRaycast;
}
void NavDiscover()
{
GridTerminalSystem.GetBlocksOfType(navCameras,c=>NavCamera(c)&&c.IsFunctional);
foreach(var c in navCameras)NavRaycast(c);
}
string NavCoverage()
{
NavDiscover();int mask=0;
foreach(var c in navCameras)
{
if(!NavRaycast(c))return "KAMERA NIEDOSTEPNA: "+c.CustomName;
int a=MinerMath.Axis(Vector3D.TransformNormal(c.WorldMatrix.Forward,MatrixD.Transpose(minerSeat.WorldMatrix)));
if(a>=0)mask|=1<<a;
}
return mask==63?"":"KAMERY: POTRZEBNE 6 KIERUNKOW";
}
bool NavBusy(){return navStage!=NavStage.Off||minerActive||dockActive||dockPending||cycleStage>0;}
void NavCommand(string command)
{
if(command.Length==0)return;
if(command=="log"){FlightExport();Save();return;}
if(command=="reset")
{
navStage=navPaused=NavStage.Off;navRun=navResumeRun=navResumeDock=false;navResumeCycle=0;
dockActive=dockPending=false;MinerStop("RESET / KOPANIE USUNIETE / MAPA ZOSTAJE");
minerMission=null;mapTarget=null;navAvoid=false;NavResetProbes();Save();return;
}
if(command.StartsWith("kop ")||command.StartsWith("start "))
{
if(NavBusy()){minerMessage="AUTO PRACUJE / stop = STERUJ RECZNIE";return;}
string ore=MapOre(command.Substring(command.IndexOf(' ')+1));
mapTarget=MapFindOre(ore);
if(mapTarget==null){minerMessage="BRAK ZAPISANEGO ZLOZA: "+ore;return;}
command="start";
}
else if(command=="start"||command=="kop")mapTarget=null;
if(command=="stop")
{
navPaused=navStage;navResumeDock=dockActive||dockPending;navResumeCycle=cycleStage;navResumeRun=navRun;
navStage=NavStage.Off;navRun=false;CycleCommand("stop");DockCommand("stop");MinerCommand("stop");return;
}
if(command=="dock")
{
navStage=navPaused=NavStage.Off;navRun=navResumeRun=navResumeDock=false;navResumeCycle=0;
if(dockActive)return;
if(minerActive&&minerMission!=null&&minerMission.Phase==MinerPhase.Shift)
{
CycleCancel();minerMission.ShiftAbort=true;if(minerMission.ShiftLeg==2)minerMission.ShiftLeg=3;
dockPending=true;MinerNewStage();minerMessage="WYCHODZE Z SERII / POTEM DOK";return;
}
if(minerActive&&minerMission!=null&&minerMission.Phase==MinerPhase.Survey)MinerStop("WRACAM DO MATKI");
if(minerOwned&&!minerActive)MinerStop("WRACAM DO MATKI");
CycleCommand("dock");DockCommand("dock");return;
}
if(command!="start"&&command!="kop"&&command!="kontynuuj")
{minerMessage="KOMENDY: start / kop / stop / kontynuuj / dock / reset";return;}
if(NavBusy()){minerMessage="AUTO PRACUJE / stop = STERUJ RECZNIE";return;}
if(command=="kontynuuj")
{
if(navResumeDock){navResumeDock=false;DockCommand("dock");return;}
if(navPaused!=NavStage.Off||navResumeCycle>0)
{
string error=MinerScan();if(error.Length==0)error=NavCoverage();
bool joined=NavConnected();
if(error.Length==0)error=MinerCheckHardware(false,joined);
if(error.Length>0){minerMessage=error;return;}
navRun=navResumeRun;NavResetProbes();
if(navResumeCycle>0)
{
if(minerMission==null){minerMessage="BRAK ZAPAMIETANEGO KOPANIA / start";return;}
cycleStage=joined?1:Math.Max(2,navResumeCycle);cycleChargeHold=false;cycleAge=0;
if(!joined)NavOwn();navResumeCycle=0;return;
}
navStage=joined?NavStage.Service:navPaused;navPaused=NavStage.Off;navAge=0;
if(!joined)NavOwn();else cycleChargeHold=false;
Runtime.UpdateFrequency=UpdateFrequency.Update10;return;
}
navRun=navResumeRun;MinerCommand("kontynuuj");return;
}
if(command=="kop")
{
MinerCommand("miner");
if(minerActive)
{
navRun=true;navPaused=NavStage.Off;navResumeDock=false;navResumeCycle=0;
autoUnload=true;Save();
}
return;
}
if(minerMission!=null&&minerMission.ShaftKnown&&minerMission.Phase!=MinerPhase.Done)
{minerMessage="TUNEL ZAPAMIETANY / kontynuuj / dock / reset";return;}
string problem=MinerScan();if(problem.Length==0)problem=NavCoverage();
bool connected=NavConnected();
if(problem.Length==0)problem=MinerCheckHardware(false,connected);
if(problem.Length==0)problem=DockSetup();
if(problem.Length>0){minerMessage=problem;return;}
if(!(NavSearchRadius>=100&&NavSearchRadius<=50000&&NavScanRange>=100&&NavScanRange<=10000&&NavMaxSpeed>0&&NavMaxSpeed<=100&&NavApproachSpeed>0&&NavApproachSpeed<=NavMaxSpeed))
{minerMessage="BLEDNE USTAWIENIA SZUKANIA";return;}
navRun=true;navPaused=NavStage.Off;navResumeDock=false;navResumeCycle=0;minerMission=null;
navNode=navScanFace=navScanCell=navScanMask=navAvoidCount=0;navAge=navScanAge=0;navRock=0;navAvoid=false;navObstacles.Clear();navCandidate=new MyDetectedEntityInfo();
navHome=dockHavePose?dockCenter:minerSeat.GetPosition();
navSearchForward=navForward=minerSeat.WorldMatrix.Forward;navSearchUp=navUp=minerSeat.WorldMatrix.Up;
navStage=connected?NavStage.Service:NavStage.Search;cycleChargeHold=false;autoUnload=true;NavResetProbes();
if(connected)
{
if(dockOwn.OtherConnector!=null){dockBoundPort=dockPortId=dockOwn.OtherConnector.EntityId;DockSend(0);}
}
else NavOwn();
Runtime.UpdateFrequency=UpdateFrequency.Update10;Save();minerMessage="AUTO / SPRAWDZAM PRZOD";
}
bool NavConnected()
{
foreach(var b in minerBlocks){var c=b as IMyShipConnector;if(MinerOwn(c)&&c.Status==MyShipConnectorStatus.Connected)return true;}
return false;
}
void NavOwn()
{
minerGridId=Me.CubeGrid.EntityId;minerGridMin=Me.CubeGrid.Min;minerGridMax=Me.CubeGrid.Max;
if(!minerOwned)MinerCapturePilot();minerOwned=true;minerWarmup=0;NavResetProbes();Save();
MinerSetDrills(false);MinerDrive(Vector3D.Zero,minerSeat.WorldMatrix.Forward,minerSeat.WorldMatrix.Up,Vector3D.Zero,Vector3D.Zero);
Runtime.UpdateFrequency=UpdateFrequency.Update10;
}
void NavFail(string reason)
{
FlightAdd("NAV FAIL "+reason);
navResumeDock=dockActive||dockPending;navResumeCycle=cycleStage;
navPaused=navStage;navResumeRun=navRun;navStage=NavStage.Off;navRun=false;
MinerStop(reason);
}
void NavReturn(string reason)
{
navStage=navPaused=NavStage.Off;navRun=false;navResumeDock=true;
MinerStop(reason);DockStart();
if(dockActive)navResumeDock=false;
}
void NavTick(double dt)
{
if(navStage==NavStage.Off)return;
if(dt>1){NavFail("PRZERWA STEROWANIA / kontynuuj");return;}
navAge+=dt;navScanAge+=dt;
if(navStage==NavStage.Service)
{
if(!MinerOwn(dockOwn)||dockOwn.Status!=MyShipConnectorStatus.Connected)
{NavFail("ODLACZONO PRZED STARTEM / start");return;}
GridTerminalSystem.GetBlocksOfType(cycleCargo,b=>MinerOwn(b)&&(b is IMyCargoContainer||b is IMyShipDrill||b is IMyShipConnector));
CycleDrain();bool empty=true,full=cycleBats.Count>0;
foreach(var b in cycleCargo)for(int i=0;i<b.InventoryCount;i++)if(b.GetInventory(i).ItemCount>0)empty=false;
foreach(var b in cycleBats)if(!b.IsWorking||b.MaxStoredPower<=0||b.CurrentStoredPower<b.MaxStoredPower*.999)full=false;
minerMessage=!empty?"ROZLADUNEK / CZEKAM NA MIEJSCE":!full?"LADUJE / POTEM SZUKAM ASTEROIDY":"GOTOWY DO ODLOTU";
if(!empty||!full||!DockDepartureReady(dockOwn))return;
CycleAutoPower();string error=MinerCheckHardware(false,true);
if(error.Length==0)error=MinerResourceLimit();if(error.Length>0){minerMessage=error;return;}
navHome=dockCenter;NavOwn();navStage=NavStage.Depart;navAge=0;cycleConnector=dockOwn.EntityId;Save();
dockOwn.Disconnect();dockOwn.Enabled=false;return;
}
if(navStage==NavStage.Depart&&NavConnected())
{if(navAge>5)NavFail("KONEKTOR NIE ODLACZYL / kontynuuj");return;}
string fault=MinerCheckHardware(true);minerWarmup+=dt;
if(fault.Length>0){NavFail(fault);return;}
foreach(var c in navCameras)if(!NavRaycast(c))
{NavFail("KAMERA NIEDOSTEPNA / kontynuuj");return;}
if(navStage==NavStage.Depart)
{
if(!dockDepart){dockDepart=true;dockConsent=false;dockSent=-1e9;}
if(!DockDepartureFly(minerSeat.GetPosition()))return;
dockOwn.Enabled=true;cycleConnector=0;DockRelease();
navStage=NavStage.Search;navAge=0;Save();return;
}
string resource=MinerResourceLimit();if(resource.Length>0){NavReturn("POWROT: "+resource);return;}
if(navStage==NavStage.Search)
{
if(DockFresh())navHome=dockCenter;
minerMessage="SKAN PRZODEM / "+(navScanFace*9+navScanCell)+" / 54\nPROMIEN DO "+NavScanRange.ToString("0")+" m";
for(int i=0;i<3&&navScanFace<6;i++)if(!NavSearch())break;
if(navScanFace>=6)
{
if(mapTarget!=null){MapGoTarget();return;}
if(NavAsteroid(navCandidate)){NavSelect(navCandidate,minerSeat.GetPosition());return;}
navScanCell=navScanFace=navScanMask=0;navNode++;navAge=0;
if(navNode>30){NavReturn("BRAK ASTEROIDY / POWROT");return;}
navGoal=NavSearchPoint(navHome,navNode);navForward=Vector3D.Normalize(navGoal-minerSeat.GetPosition());navUp=NavUpright(navForward);
navStage=NavStage.Travel;NavResetProbes();
}
return;
}
if(navStage==NavStage.Travel)
{
if(NavMove(navGoal,navForward,navUp,NavMaxSpeed,0))
{navStage=NavStage.Search;navAge=0;navSearchForward=minerSeat.WorldMatrix.Forward;navSearchUp=minerSeat.WorldMatrix.Up;}
return;
}
if(navStage==NavStage.Approach&&NavAtRock())return;
Vector3D target=navStage==NavStage.Gate?navGate:navEntry;
if(NavMove(target,navForward,navUp,navStage==NavStage.Gate?NavMaxSpeed:NavApproachSpeed,navRock))
{
if(navStage==NavStage.Gate){navStage=NavStage.Approach;navAge=0;NavResetProbes();return;}
MyDetectedEntityInfo check;
if(!NavRay(minerSeat.GetPosition()+navForward*(minerTip+20),out check))return;
if(!NavAsteroid(check)||check.EntityId!=navRock){NavFail("BRAK POTWIERDZENIA SKALY / start");return;}
double surface=Vector3D.Dot(check.HitPosition.Value-minerSeat.GetPosition(),navForward);
if(surface>minerTip+3||surface<minerFront+.1)
{navEntry=check.HitPosition.Value-navForward*(minerTip+1);NavResetProbes();return;}
NavMine(surface);
}
}
// A measured rock face may stop the clearance controller before the old waypoint.
// Brake and hand off here; reaching that exact point is not a prerequisite to drill.
bool NavAtRock()
{
Vector3D position=minerSeat.GetPosition();
if(!navContact)
{
if(navAvoid||Vector3D.Distance(position,navEntry)>Math.Max(12,minerLength))return false;
MyDetectedEntityInfo hit;
bool scanned=NavRay(position+navForward*(Math.Max(minerTip,minerFront)+20),out hit,0,true);
double surface=0;bool close=false;
if(scanned&&NavAsteroid(hit)&&hit.EntityId==navRock)
{
surface=Vector3D.Dot(hit.HitPosition.Value-position,navForward);
close=surface>0&&surface<=minerTip+3;
}
// Sensor confirms the selected asteroid, not an arbitrary side/rear contact.
// The entry plane was measured by a camera earlier; a sensor has no surface point.
if(!close&&(!scanned||hit.IsEmpty()||hit.Type==MyDetectedEntityType.Asteroid&&hit.EntityId==navRock))
{
Vector3D delta=navEntry-position;double along=Vector3D.Dot(delta,navForward);
if(along>=-1&&along<=2.5&&(delta-navForward*along).Length()<1.5)
{
minerDetected.Clear();minerSensor.DetectedEntities(minerDetected);
foreach(var entity in minerDetected)if(entity.Type==MyDetectedEntityType.Asteroid&&entity.EntityId==navRock)
{surface=along+minerTip+1;close=true;break;}
}
}
if(!close)return false;
navContact=true;navContactSince=minerClock;navContactPoint=position+navForward*surface;
}
MinerDrive(Vector3D.Zero,navForward,navUp,Vector3D.Zero,Vector3D.Zero);
var motion=minerSeat.GetShipVelocities();
Vector3D pointVelocity=motion.LinearVelocity+Vector3D.Cross(motion.AngularVelocity,position-minerSeat.CenterOfMass);
double angle=MinerMath.OrientationError(minerSeat.WorldMatrix,navForward,navUp);
navDistance=Math.Max(0,Vector3D.Dot(navContactPoint-position,navForward)-minerTip);
minerMessage=pointVelocity.Length()>=.1?"SKALA PRZED WIERTLAMI / HAMUJE":"SKALA PRZED WIERTLAMI / USTAWIAM";
if(pointVelocity.Length()<.1&&motion.AngularVelocity.Length()<.03&&angle<.03)
{NavMine(Math.Max(0,Vector3D.Dot(navContactPoint-position,navForward)));return true;}
if(minerClock-navContactSince>60)NavFail("BRAK USTAWIENIA PRZY SKALE / kontynuuj");
return true;
}
void NavHold(string text)
{
minerMessage=text;MinerDrive(Vector3D.Zero,navSearchForward,navSearchUp,Vector3D.Zero,Vector3D.Zero);
}
Vector3D NavUpright(Vector3D f)
{
Vector3D u=navSearchUp-f*Vector3D.Dot(navSearchUp,f);
return u.LengthSquared()>.01?Vector3D.Normalize(u):Vector3D.CalculatePerpendicularVector(f);
}
bool NavAsteroid(MyDetectedEntityInfo e)
{
return !e.IsEmpty()&&e.Type==MyDetectedEntityType.Asteroid&&e.HitPosition.HasValue&&
DockFinite(e.HitPosition.Value)&&Vector3D.Distance(e.HitPosition.Value,navHome)<=NavSearchRadius;
}
void NavSelect(MyDetectedEntityInfo e,Vector3D eye)
{
navRock=e.EntityId;navForward=Vector3D.Normalize(e.HitPosition.Value-eye);navUp=NavUpright(navForward);
navEntry=e.HitPosition.Value-navForward*(minerTip+1);navStage=NavStage.Gate;navAge=0;navAvoid=false;navAvoidCount=0;NavResetProbes();
navGate=navEntry-navForward*Math.Max(25,minerLength*2);MapRemember(e);
minerMessage="ASTEROIDA ZNALEZIONA / PODLATUJE";
}
bool NavSearch()
{
if(navScanFace>=6)return false;
MatrixD basis=MatrixD.CreateWorld(Vector3D.Zero,navSearchForward,navSearchUp);
int face=navScanFace==1?2:navScanFace==2?1:navScanFace;
Vector3D axis=NavAxis(face,basis),u=face<4?basis.Up:face==4?basis.Backward:basis.Forward,r=Vector3D.Cross(axis,u);
MinerDrive(Vector3D.Zero,axis,u,Vector3D.Zero,Vector3D.Zero);
if(minerSeat.GetShipSpeed()>.1)return false;
Vector2I point=MinerMath.Spiral(navScanCell);
Vector3D direction=Vector3D.Normalize(axis+r*Math.Tan(point.X*.38)+u*Math.Tan(point.Y*.38));
Vector3D eye=minerSeat.GetPosition(),offset=eye-navHome;double along=Vector3D.Dot(offset,direction);
double range=Math.Min(NavScanRange,Math.Max(0,Math.Sqrt(Math.Max(0,along*along-offset.LengthSquared()+NavSearchRadius*NavSearchRadius))-along));
Vector3D end=eye+direction*range;
MyDetectedEntityInfo hit;
if(range<20){navScanCell++;if(navScanCell>=9){navScanCell=0;navScanFace++;}return false;}
if(!NavRay(end,out hit,0,true))
{
minerMessage="SKAN PRZODEM / OBROT LUB LADUJE KAMERY";return false;
}
navScanCell++;if(navScanCell>=9){navScanCell=0;navScanFace++;}
if(NavAsteroid(hit)&&(!NavAsteroid(navCandidate)||Vector3D.Distance(hit.HitPosition.Value,eye)<Vector3D.Distance(navCandidate.HitPosition.Value,eye)))navCandidate=hit;
NavRemember(hit);return true;
}
Vector3D NavAxis(int n,MatrixD b)
{return n==0?b.Forward:n==1?b.Backward:n==2?b.Right:n==3?b.Left:n==4?b.Up:b.Down;}
Vector3D NavSearchPoint(Vector3D home,int n)
{
int shell=(n-1)/6+1,face=(n-1)%6;double radius=NavSearchRadius*shell/5;
double a=(shell-1)*.43;MatrixD rot=MatrixD.CreateFromAxisAngle(Vector3D.Normalize(new Vector3D(1,2,3)),a);
return home+NavAxis(face,rot)*radius;
}
bool NavRay(Vector3D target,out MyDetectedEntityInfo hit,double reserve=0,bool frontOnly=false)
{
hit=new MyDetectedEntityInfo();IMyCameraBlock best=null;double charge=-1;
foreach(var c in navCameras)
{
if(!NavRaycast(c))continue;
if(frontOnly&&Vector3D.Dot(c.WorldMatrix.Forward,minerSeat.WorldMatrix.Forward)<.999)continue;
Vector3D ray=target-c.GetPosition();double distance=ray.Length();
if(c.RaycastDistanceLimit>0)distance=Math.Min(distance,c.RaycastDistanceLimit);
Vector3D end=c.GetPosition()+Vector3D.Normalize(ray)*distance;
if(c.AvailableScanRange<distance+reserve||!c.CanScan(end))continue;
if(c.AvailableScanRange>charge){best=c;charge=c.AvailableScanRange;navRayEnd=end;}
}
if(best==null){flightRay="no ready camera";flightRayTime=minerClock;return false;}
hit=best.Raycast(navRayEnd);FlightRay(best,hit);MapRemember(hit);return true;
}
void NavRemember(MyDetectedEntityInfo hit)
{
MapRemember(hit);
if(hit.IsEmpty()||hit.EntityId==Me.CubeGrid.EntityId||hit.Type==MyDetectedEntityType.FloatingObject)return;
for(int i=0;i<navObstacles.Count;i++)if(navObstacles[i].EntityId==hit.EntityId){navObstacles[i]=hit;return;}
if(navObstacles.Count>=32)navObstacles.RemoveAt(0);navObstacles.Add(hit);
}
void NavResetProbes()
{
for(int i=0;i<5;i++){navProbeTime[i]=-1e9;navProbeRange[i]=0;}
navProbeIndex=0;navProgressAge=0;navLastDistance=double.MaxValue;navAlignSince=-1;navContact=false;
}
double NavClearance(Vector3D direction,double requested,long allowed)
{
Vector3D start=minerSeat.GetPosition();double speed=minerSeat.GetShipSpeed();
double range=Math.Min(1500,Math.Max(80,DockMath.BrakingDistance(speed+1,minerAcceleration)+50));
Vector3D u=Vector3D.CalculatePerpendicularVector(direction),r=Vector3D.Cross(direction,u);
int index=navProbeIndex;double half=Math.Max(minerWidth,minerHeight)*.55;
Vector3D offset=index==0?Vector3D.Zero:index==1?u*half:index==2?-u*half:index==3?r*half:-r*half;
MyDetectedEntityInfo hit;
if(NavRay(start+direction*range+offset,out hit))
{
double clear=Math.Max(0,Vector3D.Dot(navRayEnd-start,direction));
if(!hit.IsEmpty()&&hit.Type!=MyDetectedEntityType.FloatingObject)
{
if(hit.EntityId==Me.CubeGrid.EntityId)clear=0;
else
{
clear=hit.HitPosition.HasValue?Math.Max(0,Vector3D.Dot(hit.HitPosition.Value-start,direction)):0;
if(hit.EntityId!=allowed)NavRemember(hit);
}
}
navProbeStart[index]=start;navProbeDirection[index]=direction;navProbeRange[index]=clear;navProbeTime[index]=minerClock;
navProbeIndex=(index+1)%5;
}
double extent=0;
// Bounding corner offsets at scan time may be old; use current grid geometry.
for(int i=0;i<8;i++)
{
Vector3I cell=new Vector3I((i&1)==0?Me.CubeGrid.Min.X:Me.CubeGrid.Max.X,(i&2)==0?Me.CubeGrid.Min.Y:Me.CubeGrid.Max.Y,(i&4)==0?Me.CubeGrid.Min.Z:Me.CubeGrid.Max.Z);
extent=Math.Max(extent,Vector3D.Dot(Me.CubeGrid.GridIntegerToWorld(cell)-start,direction)+Me.CubeGrid.GridSize*.87);
}
double available=double.MaxValue;
for(int i=0;i<5;i++)
{
Vector3D moved=start-navProbeStart[i];double along=Vector3D.Dot(moved,navProbeDirection[i]);
if(minerClock-navProbeTime[i]>2||Vector3D.Dot(direction,navProbeDirection[i])<.995||
(moved-navProbeDirection[i]*along).Length()>Math.Max(2,half))return 0;
available=Math.Min(available,navProbeRange[i]-along-extent-.5);
}
return Math.Min(requested,DockMath.CruiseSpeed(Math.Max(0,available),minerAcceleration));
}
bool NavMove(Vector3D goal,Vector3D forward,Vector3D up,double cap,long allowed)
{
Vector3D position=minerSeat.GetPosition();navDistance=Vector3D.Distance(position,goal);
if(Vector3D.Distance(navProgressGoal,goal)>5){navProgressGoal=goal;navLastDistance=double.MaxValue;navProgressAge=minerClock;}
Vector3D target=goal;
if(navAvoid&&Vector3D.Distance(goal,navAvoidGoal)>5)navAvoid=false;
if(navAvoid)
{
target=navAvoidTarget;
if(Vector3D.Distance(position,target)<2&&minerSeat.GetShipSpeed()<1){navAvoid=false;target=goal;NavResetProbes();}
}
if(!navAvoid)
{
double closest=double.MaxValue;
foreach(var e in navObstacles)
{
if(e.EntityId==allowed)continue;
bool inside;double radius=e.BoundingBox.HalfExtents.Length()+minerLength+3;
Vector3D waypoint=DockMath.Waypoint(position,goal,e.Position,radius,out inside);
if(inside)
{
Vector3D radial=position-e.Position;if(radial.Length()<1)radial=-forward;else radial.Normalize();
waypoint=e.Position+radial*(radius+10);
}
if(waypoint==goal)continue;
double distance=Vector3D.Distance(position,e.Position);
if(distance<closest){closest=distance;target=waypoint;}
}
if(target!=goal)
{
navAvoid=true;navAvoidGoal=goal;navAvoidTarget=target;NavResetProbes();
if(++navAvoidCount>100){NavFail("TRASA ZASLONIETA / kontynuuj");return false;}
}
}
flightTarget=target;
Vector3D delta=target-position;
double distanceLeft=delta.Length();Vector3D direction=distanceLeft>.01?delta/distanceLeft:forward;
// Latch final attitude. Rotating an offset cockpit moves its position; never aim
// the nose back at that tiny error. Correct it by translation while keeping attitude.
if(navAlignSince>=0&&(navAvoid||Vector3D.Distance(goal,navAlignGoal)>3))navAlignSince=-1;
navAlignGoal=goal;
if(!navAvoid&&(navAlignSince>=0||navDistance<1))
{
if(navAlignSince<0)navAlignSince=minerClock;
MinerDrive(MinerMath.VelocityTo(delta,Math.Min(cap,.5),minerAcceleration),forward,up,Vector3D.Zero,Vector3D.Zero);
var motion=minerSeat.GetShipVelocities();
Vector3D pointVelocity=motion.LinearVelocity+Vector3D.Cross(motion.AngularVelocity,position-minerSeat.CenterOfMass);
double error=MinerMath.OrientationError(minerSeat.WorldMatrix,forward,up);
minerMessage="USTAWIAM KIERUNEK / "+MathHelper.ToDegrees(error).ToString("0")+" st\nODCHYLKA "+navDistance.ToString("0.00")+" m";
if(navDistance<.25&&pointVelocity.Length()<.1&&error<.03&&motion.AngularVelocity.Length()<.03)return true;
if(minerClock-navAlignSince>60){NavFail("BRAK USTAWIENIA / kontynuuj");return false;}
return false;
}
// Point the camera bank along each travel leg; six cones still have diagonal gaps.
if(distanceLeft>.25){forward=direction;up=NavUpright(direction);}
double desired=Math.Min(cap,DockMath.CruiseSpeed(distanceLeft,minerAcceleration));
desired=NavClearance(direction,desired,allowed);
double angle=MinerMath.OrientationError(minerSeat.WorldMatrix,forward,up);
if(angle>.25)desired=0;
// Do not accelerate toward a new leg while carrying substantial sideways velocity.
Vector3D velocity=minerSeat.GetShipVelocities().LinearVelocity;
double lateral=(velocity-direction*Vector3D.Dot(velocity,direction)).Length();
if(lateral>Math.Max(.5,desired*.2))desired=0;
MinerDrive(direction*desired,forward,up,Vector3D.Zero,Vector3D.Zero);
minerMessage=(navAvoid?"OMIJAM / ":"DOLOT / ")+minerSeat.GetShipSpeed().ToString("0.0")+" m/s\nHAMOWANIE "+DockMath.BrakingDistance(minerSeat.GetShipSpeed(),minerAcceleration).ToString("0.0")+" m";
if(distanceLeft<navLastDistance-Math.Min(.5,Math.Max(.02,distanceLeft*.2))){navLastDistance=distanceLeft;navProgressAge=minerClock;}
else if(navProgressAge==0)navProgressAge=minerClock;
else if(minerClock-navProgressAge>90){NavFail("BRAK POSTEPU / KAMERY LUB PRZESZKODA");return false;}
return false;
}
void NavMine(double surface)
{
navStage=NavStage.Off;navPaused=NavStage.Off;navAvoid=false;
minerMission=new MinerRoute(minerSeat.GetPosition(),minerSeat.WorldMatrix,MinerHoles,MinerDepth,minerStep,Me.CubeGrid.EntityId,minerSeat.EntityId);
minerMission.SetRock(Math.Max(0,surface-minerTip));minerActive=true;minerWarmup=0;
minerResourceAge=minerRayAge=1;minerRayWait=0;MinerNewStage();MinerSetDrills(true);Save();minerMessage="KOPIE / OD POZYCJI STARTU";
}
void NavAfterMine(bool wasMining)
{
if(!wasMining||minerActive||minerMission==null)return;
if(minerMission.Phase==MinerPhase.Done)
{
if(navRun&&!dockPending&&cycleStage==0){navRun=false;dockPending=true;}
}
else if(navRun){navResumeRun=true;navRun=false;}
}
void DrawNav()
{
using(var frame=screen.DrawFrame())
{
float h=canvasHeight;Rect(frame,0,0,512,h,background);
string title=navStage==NavStage.Service?"PRZYGOTOWANIE":navStage==NavStage.Depart?"ODLOT":navStage==NavStage.Search?"SZUKAM ASTEROIDY":"LOT DO ASTEROIDY";
Label(frame,title,222,h*.12f,396,h*.12f,cyan,TextAlignment.CENTER);DrawRadioIcon(frame);
Label(frame,navStage==NavStage.Service?(cycleLevel*100).ToString("0.0")+"%":navStage==NavStage.Search?(NavSearchRadius/1000).ToString("0")+" km":navDistance.ToString("0.0")+" m",256,h*.32f,476,h*.16f,white,TextAlignment.CENTER);
Label(frame,"PLAN "+MinerHoles+" OTW. / "+MinerDepth+" m",256,h*.49f,476,h*.08f,white,TextAlignment.CENTER);
DrawMinerNotice(frame,minerMessage,white);
Label(frame,"stop = STERUJ RECZNIE",256,h*.93f,476,h*.08f,amber,TextAlignment.CENTER);
}
}
// ---- END NAVIGATION ----
// ---- MINER: only own grid; no automatic start or saved-route resume ----
readonly List<IMyTerminalBlock>minerBlocks=new List<IMyTerminalBlock>();
readonly List<IMyShipController>minerSeats=new List<IMyShipController>();
readonly List<MinerPilotControl>minerPilotControls=new List<MinerPilotControl>();
readonly List<IMyThrust>minerThrusters=new List<IMyThrust>();
readonly List<int>minerThrustAxes=new List<int>();
readonly List<IMyGyro>minerGyros=new List<IMyGyro>();
readonly List<IMyShipDrill>minerDrills=new List<IMyShipDrill>();
readonly List<MyDetectedEntityInfo>minerDetected=new List<MyDetectedEntityInfo>();
readonly List<Vector2D>minerCutCenters=new List<Vector2D>();
readonly List<double>minerCutRadii=new List<double>();
readonly double[] minerForces=new double[6];
readonly float[] minerSensorExtents=new float[6];
readonly Vector3D[] minerCorners=new Vector3D[8];
IMyShipController minerSeat;
IMyCameraBlock minerCamera;
IMySensorBlock minerSensor;
MinerRoute minerMission;
bool minerActive,minerOwned,minerAngleCorrection,minerAxisCorrection;
long minerGridId;
Vector3I minerGridMin,minerGridMax;
double minerClock,minerDashboardAge=2,minerWarmup,minerStageAge,minerProgressAge;
double minerLcdUntil;
double minerLastRemaining=double.MaxValue,minerResourceAge,minerRayAge,minerRayWait;
double minerAlignAge,minerAxisAge,minerAxisCooldown;
double minerMass,minerAcceleration,minerTip,minerFront,minerStep;
double minerWidth,minerHeight,minerLength,minerWantedSpeed;
string minerMessage="GOTOWY / start";
const double MinerMinAcceleration=.05;// Slaby ciag zaladowanego statku: dluzsze hamowanie, nie stala predkosc doku.
const double MinerSearchRange=60;
const double MinerPilotOverrideFloor=.000001;// Keep every thruster outside manual-input allocation; cleared by stop.
string MinerProgress()
{
if(minerMission==null)return minerMessage;
double depth=MinerOwn(minerSeat)?Math.Max(0,Vector3D.Dot(minerSeat.GetPosition()-
minerMission.Entry,minerMission.Forward)):0;
string phase=!minerActive?"STOP":minerMission.Phase==MinerPhase.Dig?"KOPIE":
minerMission.Phase==MinerPhase.Back?"COFAM":minerMission.Phase==MinerPhase.Shift?MinerShiftText():"POMIAR";
if(minerMission.Phase==MinerPhase.Done)phase="KONIEC";
return phase+" "+(minerMission.Hole+1)+"/"+minerMission.Count+
(minerMission.Phase==MinerPhase.Shift?" | "+Vector3D.Distance(minerSeat.GetPosition(),minerMission.Target).ToString("0.0")+" m":
minerMission.Phase==MinerPhase.Dig?" | "+Math.Min(depth,MinerDepth).ToString("0.0")+"/"+MinerDepth+" m":"");
}
bool MinerOwn(IMyTerminalBlock b){return b!=null&&!b.Closed&&b.CubeGrid==Me.CubeGrid;}
bool MinerContinueCommand(string command)
{
return command=="kontynuuj"||command=="kontynuluj"||command=="kontnułuj"||
command=="continue"||command=="miner kontynuuj"||command=="miner continue";
}
void MinerCommand(string command)
{
if(command=="start")command="miner";
if(command=="back")command="miner back";
if(MinerContinueCommand(command))command="miner continue";
if(command=="stop"||command=="miner stop"){MinerStop("STOP / TLUMIKI ON");return;}
if(command=="miner reset")
{
if(minerActive){minerMessage="NAJPIERW miner stop";return;}
minerMission=null;minerMessage="STOP / TRASA USUNIETA";return;
}
if(command!="miner"&&command!="miner start"&&command!="miner check"&&command!="miner back"&&
command!="miner continue")return;
if(command=="miner back"&&minerActive)
{
if(minerMission.Phase==MinerPhase.Dig||minerMission.Phase==MinerPhase.Back)
{minerMission.StartBack(false);MinerNewStage();minerMessage="RECZNY POWROT / KONIEC SERII";}
else MinerStop("STOP POZA OTWOREM / TLUMIKI ON");
return;
}
if(minerActive){minerMessage="JUZ PRACUJE / miner stop";return;}
if(command=="miner continue"&&(minerMission==null||minerMission.Phase!=MinerPhase.Stopped))
{minerMessage="BRAK PRZERWANEJ TRASY / start";return;}
string error=MinerScan();
if(error.Length==0)error=MinerCheckHardware(false);
if(error.Length==0&&command!="miner back")error=MinerResourceLimit();
if(error.Length>0){minerMessage="BLOKADA: "+error;return;}
if(command=="miner check")
{
minerMessage="KONTROLA OK / WIERTLA "+minerDrills.Count+" / KROK "+minerStep.ToString("0.0")+
" m / KAMERA "+minerCamera.AvailableScanRange.ToString("0")+" m / BEZ RUCHU";
return;
}
if(command=="miner continue")
{
if(minerMission.Grid!=Me.CubeGrid.EntityId||minerMission.Controller!=minerSeat.EntityId||
!MinerMath.CanResume(minerMission,minerSeat.GetPosition(),minerSeat.WorldMatrix))
{minerMessage="POZA ZAPAMIETANA TRASA / USTAW STATEK";return;}
if(minerSeat.GetShipSpeed()>.15){minerMessage="NAJPIERW ZATRZYMAJ STATEK";return;}
minerMission.Phase=minerMission.PausedPhase;
}
else if(command=="miner back")
{
if(minerMission==null||!minerMission.ShaftKnown||minerMission.Grid!=Me.CubeGrid.EntityId||
minerMission.Controller!=minerSeat.EntityId||
!MinerMath.CanRetract(minerMission,minerSeat.GetPosition(),minerSeat.WorldMatrix))
{minerMessage="BRAK POTWIERDZONEJ OSI POWROTU / STERUJ RECZNIE";return;}
minerMission.StartBack(false);
}
else
{
if(minerMission!=null&&minerMission.ShaftKnown&&minerMission.Phase!=MinerPhase.Done)
{minerMessage="ZADANIE PRZERWANE: kontynuuj / dock";return;}
if(minerSeat.GetShipSpeed()>.15){minerMessage="NAJPIERW ZATRZYMAJ STATEK";return;}
minerMission=new MinerRoute(minerSeat.GetPosition(),minerSeat.WorldMatrix,
MinerHoles,MinerDepth,minerStep,Me.CubeGrid.EntityId,minerSeat.EntityId);
}
minerGridId=Me.CubeGrid.EntityId;
minerGridMin=Me.CubeGrid.Min;minerGridMax=Me.CubeGrid.Max;
MinerCapturePilot();
minerOwned=true;
Save();// Persist ownership BEFORE the first override, for recovery after recompile/load.
minerActive=true;
minerWarmup=0;
minerResourceAge=1;minerRayAge=1;minerRayWait=0;
MinerNewStage();
MinerFly(Vector3D.Zero);// Take pilot input out of the loop immediately, before the next tick.
Runtime.UpdateFrequency=UpdateFrequency.Update10;
minerMessage=command=="miner continue"?"WZNOWIONO / "+MinerProgress():"START / SPRAWDZAM CZUJNIK";
}
string MinerScan()
{
if(!MinerMath.ValidHoles(MinerHoles))return "LICZBA OTWOROW: USTAW 1..100";
if(!MinerMath.ValidConfiguration(MinerDepth,MinerHoles,MinerSpacing,MinerDigSpeed,
MinerReturnSpeed,MinerCargoLimit,MinerBatteryReserve))
return "NIEPRAWIDLOWE USTAWIENIA MINERA";
GridTerminalSystem.GetBlocksOfType(minerBlocks,b=>MinerOwn(b));
if(minerBlocks.Count>400)return "ZA DUZA KONSTRUKCJA / LIMIT 400 BLOKOW TERMINALA";
minerSeats.Clear();minerThrusters.Clear();minerThrustAxes.Clear();minerGyros.Clear();minerDrills.Clear();
minerSeat=null;minerCamera=null;minerSensor=null;
int cameras=0,sensors=0;
foreach(var b in minerBlocks)
{
if(b.CubeGrid!=Me.CubeGrid)return "SUBGRID / ROTOR / TLOK: TEN STEROWNIK WYMAGA JEDNEGO GRIDA";
var seat=b as IMyShipController;
if(seat!=null&&seat.IsFunctional)minerSeats.Add(seat);
}
foreach(var c in minerSeats)
if(c is IMyCockpit&&(CockpitName.Length==0||c.CustomName==CockpitName)&&
(minerSeat==null||c.IsMainCockpit))minerSeat=c;
int matching=0;
foreach(var c in minerSeats)if(c is IMyCockpit&&(CockpitName.Length==0||c.CustomName==CockpitName))matching++;
if(minerSeat==null||(matching>1&&!minerSeat.IsMainCockpit))return "USTAW CockpitName / GLOWNY KOKPIT";
MatrixD inverse=MatrixD.Transpose(minerSeat.WorldMatrix);
foreach(var b in minerBlocks)
{
var t=b as IMyThrust;
if(t!=null)
{
if(t.ThrustOverridePercentage>0)return "OBCY OVERRIDE SILNIKA: "+t.CustomName;
int axis=MinerMath.Axis(Vector3D.TransformNormal(t.WorldMatrix.Backward,inverse));
if(axis<0)return "SILNIK NIEZGODNY Z OSIAMI KOKPITU";
if(t.IsWorking){minerThrusters.Add(t);minerThrustAxes.Add(axis);}
}
var g=b as IMyGyro;
if(g!=null)
{
if(g.GyroOverride)return "OBCY OVERRIDE ZYROSKOPU: "+g.CustomName;
if(g.IsWorking)minerGyros.Add(g);
}
var d=b as IMyShipDrill;
if(d!=null)
{
if(!d.IsFunctional||Vector3D.Dot(d.WorldMatrix.Forward,minerSeat.WorldMatrix.Forward)<.999)
return "WIERTLA MUSZA BYC SPRAWNE I PATRZEC DO PRZODU KOKPITU";
minerDrills.Add(d);
}
var camera=b as IMyCameraBlock;
if(camera!=null&&NavCamera(camera)&&(MinerCameraName.Length==0||camera.CustomName==MinerCameraName)&&
Vector3D.Dot(camera.WorldMatrix.Forward,minerSeat.WorldMatrix.Forward)>.999)
{cameras++;minerCamera=camera;}
var sensor=b as IMySensorBlock;
if(sensor!=null&&(MinerSensorName.Length==0||sensor.CustomName==MinerSensorName))
{sensors++;minerSensor=sensor;}
}
if(minerDrills.Count==0||minerDrills.Count>16)return "WYMAGANE 1..16 WIERTEL DO PRZODU";
if(minerGyros.Count==0)return "BRAK SPRAWNEGO ZYROSKOPU";
if(cameras<1)return "BRAK KAMERY DO PRZODU / USTAW MinerCameraName";
if(sensors!=1)return "JEDEN CZUJNIK / USTAW MinerSensorName";
if(!NavRaycast(minerCamera)||!minerSensor.IsWorking)return "KAMERA / CZUJNIK NIEDOSTEPNY";
string fit=MinerMeasureHull();
if(fit.Length>0)return fit;
string sensing=MinerSetupSensor();
if(sensing.Length>0)return sensing;
return "";
}
string MinerMeasureHull()
{
Vector3D center=minerSeat.GetPosition();
MatrixD inverse=MatrixD.Transpose(minerSeat.WorldMatrix);
Vector3D min=new Vector3D(double.MaxValue),max=new Vector3D(double.MinValue);
for(int i=0;i<8;i++)
{
Vector3I cell=new Vector3I((i&1)==0?Me.CubeGrid.Min.X:Me.CubeGrid.Max.X,
(i&2)==0?Me.CubeGrid.Min.Y:Me.CubeGrid.Max.Y,(i&4)==0?Me.CubeGrid.Min.Z:Me.CubeGrid.Max.Z);
Vector3D edge=new Vector3D((i&1)==0?-.5:.5,(i&2)==0?-.5:.5,(i&4)==0?-.5:.5)*Me.CubeGrid.GridSize;
minerCorners[i]=Me.CubeGrid.GridIntegerToWorld(cell)+Vector3D.TransformNormal(edge,Me.CubeGrid.WorldMatrix);
Vector3D local=Vector3D.TransformNormal(minerCorners[i]-center,inverse);
min=Vector3D.Min(min,local);max=Vector3D.Max(max,local);
}
minerFront=-min.Z;
minerWidth=max.X-min.X;minerHeight=max.Y-min.Y;minerLength=max.Z-min.Z;
minerStep=MinerSpacing>0?MinerSpacing:Math.Max(minerWidth,minerHeight)+.5;
if(minerStep<.5)return "ZA MALY ODSTEP OTWOROW";
minerCutCenters.Clear();minerCutRadii.Clear();minerTip=double.MinValue;
double nearestTip=double.MaxValue;
foreach(var d in minerDrills)
{
string subtype=d.BlockDefinition.SubtypeId;
if(subtype!="SmallBlockDrill"&&subtype!="LargeBlockDrill")return "NIEZNANY PROMIEN WIERTLA: "+subtype;
double radius=subtype=="SmallBlockDrill"?1.3:1.9;
double offset=subtype=="SmallBlockDrill"?.6:2.8;
Vector3D cut=Vector3D.TransformNormal(d.GetPosition()+d.WorldMatrix.Forward*offset-center,inverse);
minerCutCenters.Add(new Vector2D(cut.X,cut.Y));minerCutRadii.Add(radius-.08);
minerTip=Math.Max(minerTip,-cut.Z+radius);nearestTip=Math.Min(nearestTip,-cut.Z+radius);
if(MinerRequireTunnelCoverage&&-cut.Z+radius<minerFront+.08)
return "ELEMENT WYSTAJE PRZED ZASIEG WIERTEL / COFNIJ GO";
}
if(minerTip-nearestTip>.5)return "WIERTLA MUSZA BYC W JEDNYM PRZEDNIM RZEDZIE";
if(MinerRequireTunnelCoverage&&!MinerMath.CoversHull(min.X,max.X,min.Y,max.Y,minerCutCenters,minerCutRadii))
return "KADLUB SZERSZY NIZ BEZPIECZNY TUNEL / ROZSTAW WIERTLA";
return "";
}
string MinerSetupSensor()
{
MatrixD inverse=MatrixD.Transpose(minerSensor.WorldMatrix);
Vector3D min=Vector3D.Zero,max=Vector3D.Zero;
foreach(var corner in minerCorners)
{
Vector3D p=Vector3D.TransformNormal(corner-minerSensor.GetPosition(),inverse);
min=Vector3D.Min(min,p);max=Vector3D.Max(max,p);
}
double margin=MinerMath.SensorMargin(MinerReturnSpeed,MinerMinAcceleration);
double largest=Math.Max(Math.Max(Math.Max(-min.X,max.X),Math.Max(-min.Y,max.Y)),Math.Max(-min.Z,max.Z))+margin;
if(largest>minerSensor.MaxRange)return "CZUJNIK NIE OBEJMUJE CALEGO STATKU";
minerSensor.LeftExtend=(float)(-min.X+margin);minerSensor.RightExtend=(float)(max.X+margin);
minerSensor.BottomExtend=(float)(-min.Y+margin);minerSensor.TopExtend=(float)(max.Y+margin);
minerSensor.FrontExtend=(float)(-min.Z+margin);minerSensor.BackExtend=(float)(max.Z+margin);
minerSensorExtents[0]=minerSensor.LeftExtend;minerSensorExtents[1]=minerSensor.RightExtend;
minerSensorExtents[2]=minerSensor.BottomExtend;minerSensorExtents[3]=minerSensor.TopExtend;
minerSensorExtents[4]=minerSensor.FrontExtend;minerSensorExtents[5]=minerSensor.BackExtend;
minerSensor.DetectPlayers=true;minerSensor.DetectSmallShips=true;minerSensor.DetectLargeShips=true;
minerSensor.DetectStations=true;minerSensor.DetectSubgrids=true;minerSensor.DetectAsteroids=true;
minerSensor.DetectOwner=true;minerSensor.DetectFriendly=true;minerSensor.DetectNeutral=true;minerSensor.DetectEnemy=true;
minerSensor.DetectFloatingObjects=false;
return "";
}
string MinerCheckHardware(bool running,bool attached=false)
{
if(!MinerOwn(minerSeat)||!minerSeat.IsWorking)return "BRAK KOKPITU";
if(Me.CubeGrid.IsStatic||minerSeat.GetNaturalGravity().Length()>.05)return "TYLKO STATEK W KOSMOSIE";
if(!NavRaycast(minerCamera)||!MinerOwn(minerSensor)||!minerSensor.IsWorking)return "KAMERA / CZUJNIK NIEDOSTEPNY";
if(running&&!MinerSensorValid())return "ZMIANA USTAWIEN CZUJNIKA";
foreach(var b in minerBlocks)
{
if(!MinerOwn(b))return "ZMIANA GRIDA LUB USUNIETY BLOK";
var c=b as IMyShipConnector;if(c!=null&&c.Status==MyShipConnectorStatus.Connected&&!attached)return "ZADOKOWANY";
var gear=b as IMyLandingGear;if(gear!=null&&gear.IsLocked)return "PODWOZIE ZABLOKOWANE";
var merge=b as IMyShipMergeBlock;if(merge!=null&&merge.IsConnected)return "MERGE POLACZONY";
var rc=b as IMyRemoteControl;if(rc!=null&&rc.IsAutoPilotEnabled)return "AUTOPILOT REMOTE CONTROL";
var ai=b as IMyFlightMovementBlock;if(ai!=null&&ai.Enabled)return "WYLACZ BLOK AI FLIGHT";
}
foreach(var d in minerDrills)if(!MinerOwn(d)||!d.IsFunctional)return "USZKODZONE WIERTLO";
foreach(var g in minerGyros)if(!MinerOwn(g)||!g.IsWorking||(running&&!g.GyroOverride&&minerWarmup>.5))return "ZYROSKOP NIEDOSTEPNY";
Array.Clear(minerForces,0,minerForces.Length);
for(int i=0;i<minerThrusters.Count;i++)
{
var t=minerThrusters[i];
if(!MinerOwn(t)||!t.IsWorking)return "UTRATA SILNIKA";
minerForces[minerThrustAxes[i]]+=t.MaxEffectiveThrust;
}
minerMass=minerSeat.CalculateShipMass().PhysicalMass;
minerAcceleration=MinerMath.MinAcceleration(minerForces,minerMass);
if(minerAcceleration<MinerMinAcceleration&&(!attached||minerAcceleration<=0))return "ZA MALO CIAGU / POTRZEBNE HAMOWANIE W 6 KIERUNKACH";
if(running&&(Me.CubeGrid.EntityId!=minerGridId||Me.CubeGrid.Min!=minerGridMin||Me.CubeGrid.Max!=minerGridMax))return "ZMIANA KONSTRUKCJI";
return "";
}
bool MinerSensorValid()
{
return minerSensor.DetectPlayers&&minerSensor.DetectSmallShips&&minerSensor.DetectLargeShips&&
minerSensor.DetectStations&&minerSensor.DetectSubgrids&&minerSensor.DetectAsteroids&&
minerSensor.DetectOwner&&minerSensor.DetectFriendly&&minerSensor.DetectNeutral&&minerSensor.DetectEnemy&&
minerSensor.LeftExtend+.001f>=minerSensorExtents[0]&&minerSensor.RightExtend+.001f>=minerSensorExtents[1]&&
minerSensor.BottomExtend+.001f>=minerSensorExtents[2]&&minerSensor.TopExtend+.001f>=minerSensorExtents[3]&&
minerSensor.FrontExtend+.001f>=minerSensorExtents[4]&&minerSensor.BackExtend+.001f>=minerSensorExtents[5];
}
string MinerResourceLimit()
{
double charge=0,capacity=0,cargoVolume=0,cargoCapacity=0,drillVolume=0,drillCapacity=0;
double hydrogen=0,hCapacity=0;
bool usesH2=false;
foreach(var t in minerThrusters)if(t.BlockDefinition.SubtypeId.Contains("Hydrogen"))usesH2=true;
foreach(var b in minerBlocks)
{
if(!MinerOwn(b))continue;
var battery=b as IMyBatteryBlock;
if(battery!=null)
{
if(!battery.IsWorking||battery.ChargeMode==ChargeMode.Recharge)return "BATERIA NIEAKTYWNA / RECHARGE";
charge+=battery.CurrentStoredPower;capacity+=battery.MaxStoredPower;
}
var tank=b as IMyGasTank;
if(tank!=null&&tank.BlockDefinition.SubtypeId.Contains("Hydrogen"))
{
hCapacity+=tank.Capacity;
if(tank.IsWorking&&!tank.Stockpile)hydrogen+=tank.Capacity*tank.FilledRatio;
}
if(!(b is IMyCargoContainer)&&!(b is IMyShipDrill))continue;
for(int i=0;i<b.InventoryCount;i++)
{
var inv=b.GetInventory(i);if(inv==null)continue;
double used=(double)inv.CurrentVolume,max=(double)inv.MaxVolume;
if(b is IMyCargoContainer){cargoVolume+=used;cargoCapacity+=max;}
else
{
drillVolume+=used;drillCapacity+=max;
if(max>0&&used/max>=.98)return "PELNE WIERTLO / SPRAWDZ TRANSPORTERY";
}
}
}
if(capacity<=0||charge/capacity<=MinerBatteryReserve)return "REZERWA BATERII";
if(usesH2&&(hCapacity<=0||hydrogen/hCapacity<=.15))return "REZERWA H2 / STOCKPILE";
if(cargoCapacity>0&&cargoVolume/cargoCapacity>=MinerCargoLimit)return "LADOWNIA PELNA";
if(drillCapacity>0&&drillVolume/drillCapacity>=MinerCargoLimit)return "WIERTLA PELNE";
if(cargoCapacity+drillCapacity<=0)return "BRAK LADOWNI I POJEMNOSCI WIERTEL";
return "";
}
string MinerObstacle()
{
minerDetected.Clear();minerSensor.DetectedEntities(minerDetected);
foreach(var e in minerDetected)
{
if(e.IsEmpty()||e.EntityId==Me.CubeGrid.EntityId||e.Type==MyDetectedEntityType.FloatingObject)continue;
if(e.Type==MyDetectedEntityType.Asteroid)continue;
return "PRZESZKODA W CZUJNIKU: "+e.Type;
}
return "";
}
bool MinerRockNear()
{
foreach(var hit in minerDetected)if(!hit.IsEmpty()&&hit.Type==MyDetectedEntityType.Asteroid)return true;
return false;
}
bool MinerShiftBlocked()
{
Vector3D position=minerSeat.GetPosition(),delta=minerMission.ShiftPoint(1)-position;
if(delta.LengthSquared()<.01)return false;
Vector3D direction=Vector3D.Normalize(delta),f=minerMission.Forward;
Vector3D target=position+delta+direction*(Math.Max(minerWidth,minerHeight)*.5+.25);
// Sensor sees the whole asteroid. Probe only the short lateral passage;
// never infer local voxel contact from the asteroid's bounding box.
for(int i=0;i<5;i++)
{
Vector3D offset=i==0?Vector3D.Zero:i==1?f*minerFront:i==2?-f*(minerLength-minerFront):
minerMission.Up*(i==3?minerHeight*.5:-minerHeight*.5);
MyDetectedEntityInfo hit;
if(!NavRay(target+offset,out hit)||hit.IsEmpty()||hit.EntityId==Me.CubeGrid.EntityId||hit.Type==MyDetectedEntityType.FloatingObject||!hit.HitPosition.HasValue)continue;
double front=Vector3D.Dot(hit.HitPosition.Value-position,f);
if(front<=minerFront+.25&&front>=minerFront-minerLength-.25)return true;
}
return false;
}
void MinerShiftRetreat(bool brake=true)
{
Vector3D position=minerSeat.GetPosition();
double back=Math.Max(minerMission.ShiftBack,-Vector3D.Dot(position-minerMission.Origin,minerMission.Forward))+Math.Max(2,minerStep*.5);
if(back>MinerSearchRange*2){MinerStop("BRAK MIEJSCA NA ZMIANE OTWORU / stop");return;}
// Brake lateral motion first, then withdraw from its actual position. Never
// return sideways through the obstacle to the old shaft or move the job origin.
minerMission.ShiftBack=back;
if(brake){minerMission.ShiftStart=position;minerMission.ShiftLeg=4;minerMission.ShiftBraking=true;MinerFly(Vector3D.Zero);}
MinerNewStage();MinerSetDrills(true);
minerMessage="SKALA Z BOKU / COFAM DALEJ";
}
void MinerTick(double dt)
{
if(!minerActive)return;
if(dt>1||double.IsNaN(dt)||double.IsInfinity(dt)){MinerStop("PRZERWA STEROWANIA / kontynuuj");return;}
string error=MinerCheckHardware(true);
if(error.Length>0){MinerStop(error);return;}
error=MinerObstacle();
if(error.Length>0){MinerStop(error);return;}
minerWarmup+=dt;minerStageAge+=dt;minerResourceAge+=dt;minerRayAge+=dt;
if(minerResourceAge>=.5)
{
minerResourceAge=0;
string resource=MinerResourceLimit();
if(resource.Length>0&&minerMission.Phase!=MinerPhase.Back)
{
if(minerMission.Phase==MinerPhase.Shift)
{
if(!minerMission.ShiftAbort)
{
minerMission.ShiftAbort=true;
if(minerMission.ShiftLeg==2)minerMission.ShiftLeg=3;
dockPending=DockAfterMining;if(dockPending)CycleArm();MinerNewStage();
}
}
else if(minerMission.Phase==MinerPhase.Dig){dockPending=DockAfterMining;if(dockPending)CycleArm();minerMission.StartBack(false);MinerNewStage();minerMessage="POWROT: "+resource;}
else{MinerStop(resource);return;}
}
}
if(minerWarmup<2){MinerFly(Vector3D.Zero);return;}
MinerSetDrills(MinerCutting());
if(MinerCutting())foreach(var drill in minerDrills)if(!drill.IsWorking){MinerStop("WIERTLO NIE PRACUJE");return;}
double angle=MinerMath.OrientationError(minerSeat.WorldMatrix,minerMission.Forward,minerMission.Up);
minerAngleCorrection=angle>(minerAngleCorrection?2:5)*Math.PI/180;
if(minerAngleCorrection)
{
minerAlignAge+=dt;
if(minerAlignAge>8){MinerStop("KIERUNEK: BRAK KOREKTY 8 s / SPRAWDZ ZYRO");return;}
minerMessage="WYROWNUJE KIERUNEK";
MinerFly(Vector3D.Zero);return;
}
minerAlignAge=0;
if(minerMessage=="WYROWNUJE KIERUNEK")minerMessage=MinerProgress();
if(minerMission.Phase==MinerPhase.Shift&&minerMission.ShiftLeg==1&&MinerShiftBlocked())
{MinerShiftRetreat();return;}
if(minerMission.Phase==MinerPhase.Survey)
{
MinerSetDrills(false);
MinerFly(MinerMath.VelocityTo(minerMission.Entry-minerSeat.GetPosition(),.2,minerAcceleration));
if(!MinerMath.Arrived(minerSeat.GetPosition(),minerMission.Entry,minerSeat.GetShipSpeed()))return;
if(!minerCamera.CanScan(MinerSearchRange))
{
minerMessage="CZEKA NA NALADOWANIE KAMERY";
if(minerStageAge>45)MinerStop("KAMERA NIE GOTOWA");
return;
}
var hit=minerCamera.Raycast(MinerSearchRange);
FlightRay(minerCamera,hit);
if(!hit.IsEmpty()&&hit.Type!=MyDetectedEntityType.Asteroid)
{MinerStop("KAMERA: OBIEKT PRZED WIERTLAMI");return;}
double surface=hit.HitPosition.HasValue?Vector3D.Dot(hit.HitPosition.Value-minerMission.Entry,minerMission.Forward):0;
minerMission.SetRock(Math.Max(0,surface-minerTip));
MinerSetDrills(true);
MinerNewStage();minerWarmup=0;
minerMessage="KOPANIE / OTWOR "+(minerMission.Hole+1);
return;
}
if(minerMission.Phase==MinerPhase.Dig||minerMission.Phase==MinerPhase.Back)
{
Vector3D offset=minerSeat.GetPosition()-minerMission.Entry;
Vector3D sideways=offset-minerMission.Forward*Vector3D.Dot(offset,minerMission.Forward);
minerAxisCooldown=Math.Max(0,minerAxisCooldown-dt);
if(sideways.Length()>2){MinerStop("ODCHYLENIE OSI > 2 m / stop LUB dock");return;}
minerAxisCorrection=minerAxisCooldown<=0&&sideways.Length()>(minerAxisCorrection?.25:.5);
if(minerAxisCorrection)
{
minerAxisAge+=dt;
if(minerAxisAge<4)
{
minerMessage="KOREKTA OSI / MAX 4 s";
MinerFly(MinerMath.VelocityTo(-sideways,Math.Min(.15,MinerDigSpeed),minerAcceleration));return;
}
minerAxisCorrection=false;minerAxisCooldown=6;
}
minerAxisAge=0;
if(minerMessage.StartsWith("KOREKTA OSI"))minerMessage=MinerProgress();
}
if(minerMission.Phase==MinerPhase.Dig&&minerRayAge>=.5)
{
if(!minerCamera.CanScan(15))
{
minerRayWait+=dt;MinerFly(Vector3D.Zero);
if(minerRayWait>30)MinerStop("BRAK ODCZYTU KAMERY");
return;
}
minerRayWait=0;minerRayAge=0;
var hit=minerCamera.Raycast(15);
FlightRay(minerCamera,hit);
if(!hit.IsEmpty()&&hit.EntityId!=Me.CubeGrid.EntityId&&hit.Type!=MyDetectedEntityType.Asteroid)
{MinerStop("KAMERA: OBIEKT PRZED WIERTLAMI");return;}
}
if(minerMission.Phase==MinerPhase.Shift&&minerMission.ShiftLeg==4&&minerMission.ShiftBraking)
{
if(minerStageAge>20){MinerStop("ZMIANA OTWORU: BRAK HAMOWANIA / stop");return;}
if(minerSeat.GetShipSpeed()>.08){MinerFly(Vector3D.Zero);return;}
minerMission.ShiftStart=minerSeat.GetPosition();minerMission.ShiftBraking=false;MinerNewStage();
}
Vector3D target=minerMission.Target;
Vector3D position=minerSeat.GetPosition();
bool atDepth=minerMission.Phase==MinerPhase.Dig&&
Math.Abs(Vector3D.Dot(target-position,minerMission.Forward))<.1&&
MinerMath.CrossTrack(position,minerMission.Entry,minerMission.Forward)<=.5&&minerSeat.GetShipSpeed()<.15;
if(atDepth||MinerMath.Arrived(position,target,minerSeat.GetShipSpeed()))
{
minerMission.Arrive();MinerNewStage();
if(minerMission.Phase==MinerPhase.Done){MinerStop("ZADANIE ZAKONCZONE / TLUMIKI ON");return;}
MinerSetDrills(MinerCutting());
minerMessage=MinerProgress();
MinerFly(Vector3D.Zero);
return;
}
double remaining=Vector3D.Distance(position,target);
if(remaining<minerLastRemaining-.1)
{
minerLastRemaining=remaining;minerProgressAge=0;
if(minerMessage=="KOPIE / CZEKAM NA POSTEP")minerMessage="KOPANIE / OTWOR "+(minerMission.Hole+1);
}
else minerProgressAge+=dt;
if(minerMission.Phase==MinerPhase.Shift&&minerMission.ShiftLeg==1&&minerProgressAge>3)
{MinerShiftRetreat();return;}
double speed=minerMission.Phase==MinerPhase.Dig?MinerDigSpeed:MinerReturnSpeed;
if(minerMission.Phase==MinerPhase.Shift&&minerMission.ShiftLeg==2)speed=Math.Min(speed,MinerDigSpeed);
if(minerMission.Phase==MinerPhase.Dig)
{
if(minerProgressAge>20)minerMessage="KOPIE / CZEKAM NA POSTEP";
}
else if(minerProgressAge>20||minerStageAge>(MinerSearchRange+MinerDepth+minerStep)/Math.Min(MinerDigSpeed,MinerReturnSpeed)*3+60)
{MinerStop("BRAK POSTEPU / kontynuuj LUB stop");return;}
Vector3D desired=MinerMath.VelocityTo(target-position,speed,minerAcceleration);
if(minerMission.Phase==MinerPhase.Dig||minerMission.Phase==MinerPhase.Back)
{
Vector3D offset=position-minerMission.Entry;
Vector3D side=offset-minerMission.Forward*Vector3D.Dot(offset,minerMission.Forward);
double along=Vector3D.Dot(target-position,minerMission.Forward);
double feed=side.Length()>.5?Math.Min(.08,speed):speed;
desired=MinerMath.VelocityTo(minerMission.Forward*along,feed,minerAcceleration)+
MinerMath.VelocityTo(-side,.15,minerAcceleration);
if(desired.Length()>speed)desired=Vector3D.Normalize(desired)*speed;
}
MinerFly(desired);
}
void MinerNewStage()
{
minerStageAge=minerProgressAge=0;minerLastRemaining=double.MaxValue;
minerAngleCorrection=minerAxisCorrection=false;
minerAlignAge=minerAxisAge=minerAxisCooldown=0;
}
void MinerFly(Vector3D desired)
{
flightTarget=minerMission.Target;
minerWantedSpeed=desired.Length();
MinerDrive(desired,minerMission.Forward,minerMission.Up,Vector3D.Zero,Vector3D.Zero);
}
bool MinerCutting(){return minerMission.Phase==MinerPhase.Dig||minerMission.Phase==MinerPhase.Back||minerMission.Phase==MinerPhase.Shift&&minerMission.ShiftLeg!=1;}
string MinerShiftText(){return minerMission.ShiftLeg==4?"OMIJAM SKALE":minerMission.ShiftLeg==1?"PRZESUWAM":minerMission.ShiftLeg==2?"PODCHODZE":"ODSUWAM";}
void MinerDrive(Vector3D desired,Vector3D forward,Vector3D up,Vector3D angularFeed,Vector3D accelerationFeed)
{
flightDesired=desired;
var motion=minerSeat.GetShipVelocities();
Vector3D velocity=motion.LinearVelocity+Vector3D.Cross(motion.AngularVelocity,minerSeat.GetPosition()-minerSeat.CenterOfMass);
Vector3D force=Vector3D.TransformNormal(((desired-velocity)*1.5+accelerationFeed)*minerMass,
MatrixD.Transpose(minerSeat.WorldMatrix));
for(int i=0;i<minerThrusters.Count;i++)
{
int axis=minerThrustAxes[i];
double need=force.GetDim(axis/2)*(axis%2==0?1:-1);
minerThrusters[i].ThrustOverridePercentage=(float)Math.Max(MinerPilotOverrideFloor,Math.Min(.8,need/minerForces[axis]));
}
Vector3D omega=MinerMath.AngularCommand(minerSeat.WorldMatrix,forward,up,motion.AngularVelocity-angularFeed)+angularFeed;
foreach(var g in minerGyros)
{
Vector3D local=Vector3D.TransformNormal(-omega,MatrixD.Transpose(g.WorldMatrix));
g.GyroOverride=true;// Game setters ignore Pitch/Yaw/Roll until override is enabled.
g.Pitch=(float)local.X;g.Yaw=(float)local.Y;g.Roll=(float)local.Z;
}
MinerLockPilot();// Apply overrides first; keep the game's thrust solver enabled.
minerSeat.DampenersOverride=false;
}
void MinerCapturePilot()
{
minerPilotControls.Clear();
foreach(var c in minerSeats)if(MinerOwn(c))
{
var gyroInput=c.GetProperty("ControlGyros")as Sandbox.ModAPI.Interfaces.ITerminalProperty<bool>;
minerPilotControls.Add(new MinerPilotControl{Seat=c,Thrusters=c.ControlThrusters,Wheels=c.ControlWheels,
GyroInput=gyroInput,Gyros=gyroInput!=null&&gyroInput.GetValue(c)});
}
}
void MinerLockPilot()
{
foreach(var c in minerPilotControls)if(MinerOwn(c.Seat))
{
c.Seat.ControlThrusters=true;c.Seat.ControlWheels=false;
if(c.GyroInput!=null)c.GyroInput.SetValue(c.Seat,false);
}
}
void MinerRestorePilot()
{
foreach(var c in minerPilotControls)if(MinerOwn(c.Seat))
{
c.Seat.ControlThrusters=c.Thrusters;c.Seat.ControlWheels=c.Wheels;
if(c.GyroInput!=null)c.GyroInput.SetValue(c.Seat,c.Gyros);
}
minerPilotControls.Clear();
}
void MinerSetDrills(bool enabled){foreach(var d in minerDrills)if(MinerOwn(d))d.Enabled=enabled;}
void MinerStop(string reason)
{
FlightAdd("STOP "+reason);
if(reason!="ZADANIE ZAKONCZONE / TLUMIKI ON"&&reason!="DOK: POLACZONY / ROZLADUNEK")CycleCancel();
minerActive=false;
if(minerOwned)
{
foreach(var t in minerThrusters)if(MinerOwn(t))t.ThrustOverridePercentage=0;
foreach(var g in minerGyros)if(MinerOwn(g)){g.Pitch=g.Yaw=g.Roll=0;g.GyroOverride=false;}
MinerSetDrills(false);
if(MinerOwn(minerSeat))minerSeat.DampenersOverride=true;
MinerRestorePilot();
minerOwned=false;Save();
}
if(minerMission!=null&&minerMission.Phase!=MinerPhase.Done&&minerMission.Phase!=MinerPhase.Stopped)
{minerMission.PausedPhase=minerMission.Phase;minerMission.Phase=MinerPhase.Stopped;}
Runtime.UpdateFrequency=UpdateFrequency.Update100;
minerMessage=reason;
FlightExport();Save();
}
string MinerOwnership()
{
if(!minerOwned||minerSeat==null)return "";
var s=new StringBuilder("\nMINER3|").Append(minerSeat.EntityId).Append('|');
foreach(var t in minerThrusters)s.Append(t.EntityId).Append(',');
s.Append('|');foreach(var g in minerGyros)s.Append(g.EntityId).Append(',');
s.Append('|');foreach(var d in minerDrills)s.Append(d.EntityId).Append(',');
s.Append('|');foreach(var c in minerPilotControls)
s.Append(c.Seat.EntityId).Append(':').Append(c.Thrusters?'1':'0').Append(':').Append(c.Wheels?'1':'0')
.Append(':').Append(c.GyroInput==null?'-':c.Gyros?'1':'0').Append(',');
return s.ToString();
}
void MinerRecover()
{
string data=Storage??"";
int start=data.IndexOf("\nMINER3|",StringComparison.Ordinal);
bool pilotSaved=start>=0;
if(start<0)start=data.IndexOf("\nMINER2|",StringComparison.Ordinal);
if(start<0)return;
var fields=data.Substring(start+1).Split('|');
if(fields.Length!=(pilotSaved?6:5)){minerMessage="USZKODZONY ZAPIS OVERRIDE / SPRAWDZ SILNIKI RECZNIE";return;}
for(int kind=1;kind<5;kind++)foreach(var token in fields[kind].Split(','))
{
long id;if(!long.TryParse(token,out id))continue;
var b=GridTerminalSystem.GetBlockWithId(id);
if(!MinerOwn(b))continue;
var seat=b as IMyShipController;if(kind==1&&seat!=null)seat.DampenersOverride=true;
var t=b as IMyThrust;if(kind==2&&t!=null)t.ThrustOverridePercentage=0;
var g=b as IMyGyro;if(kind==3&&g!=null){g.Pitch=g.Yaw=g.Roll=0;g.GyroOverride=false;}
var d=b as IMyShipDrill;if(kind==4&&d!=null)d.Enabled=false;
}
if(pilotSaved)foreach(var token in fields[5].Split(','))
{
var values=token.Split(':');
long id;
if((values.Length!=3&&values.Length!=4)||!long.TryParse(values[0],out id)||
(values[1]!="0"&&values[1]!="1")||(values[2]!="0"&&values[2]!="1"))continue;
var c=GridTerminalSystem.GetBlockWithId(id)as IMyShipController;
if(!MinerOwn(c))continue;
c.ControlThrusters=values[1]=="1";c.ControlWheels=values[2]=="1";
if(values.Length==4&&(values[3]=="0"||values[3]=="1"))
{
var gyroInput=c.GetProperty("ControlGyros")as Sandbox.ModAPI.Interfaces.ITerminalProperty<bool>;
if(gyroInput!=null)gyroInput.SetValue(c,values[3]=="1");
}
}
minerPilotControls.Clear();
Save();minerMessage="ODZYSKANO STEROWANIE / STOP / NOWY START RECZNY";
}
enum MinerPhase{Survey,Dig,Back,Shift,Done,Stopped}
class MinerPilotControl
{
public IMyShipController Seat;
public bool Thrusters,Wheels,Gyros;
public Sandbox.ModAPI.Interfaces.ITerminalProperty<bool>GyroInput;
}
class MinerRoute
{
public readonly Vector3D Origin,Forward,Right,Up;
public readonly double Depth,Spacing;
public readonly int Count;
public readonly long Grid,Controller;
public int Hole,ShiftLeg;
public double ShiftBack;
public Vector3D ShiftStart;
public bool ShiftBraking;
public bool ShiftAbort;
public MinerPhase Phase=MinerPhase.Survey;
public MinerPhase PausedPhase=MinerPhase.Survey;
public double RockDistance,EndDistance;
public bool ShaftKnown,ContinueAfterBack;
public MinerRoute(Vector3D origin,MatrixD matrix,int count,double depth,double spacing,long grid,long controller=0)
{Origin=origin;Forward=matrix.Forward;Right=matrix.Right;Up=matrix.Up;Count=count;Depth=depth;Spacing=spacing;Grid=grid;Controller=controller;}
public Vector3D Entry
{
get{Vector2I p=MinerMath.Spiral(Hole);return Origin+Right*(p.X*Spacing)+Up*(p.Y*Spacing);}
}
public Vector3D ShiftPoint(int leg)
{
if(leg==4)return ShiftStart-Forward*(ShiftBack+Vector3D.Dot(ShiftStart-Origin,Forward));
Vector2I p=MinerMath.Spiral(leg<1?Hole-1:Hole);
return Origin+Right*(p.X*Spacing)+Up*(p.Y*Spacing)-Forward*(leg>=0&&leg!=2?ShiftBack:0);
}
public Vector3D Target{get{return Phase==MinerPhase.Shift?ShiftPoint(ShiftLeg):Phase==MinerPhase.Dig?Entry+Forward*EndDistance:Entry;}}
public void SetRock(double distance){RockDistance=distance;EndDistance=Depth;ShaftKnown=true;Phase=MinerPhase.Dig;}
public void StartBack(bool repeat){ContinueAfterBack=repeat;Phase=MinerPhase.Back;}
public void Arrive()
{
if(Phase==MinerPhase.Dig){StartBack(true);return;}
if(Phase==MinerPhase.Back)
{
if(!ContinueAfterBack||Hole+1>=Count){Phase=MinerPhase.Done;return;}
Hole++;ShaftKnown=false;ShiftLeg=0;ShiftBack=0;ShiftAbort=false;Phase=MinerPhase.Shift;return;
}
if(Phase==MinerPhase.Shift)
{if(ShiftAbort)Phase=MinerPhase.Done;else if(ShiftLeg==4)ShiftLeg=1;else if(++ShiftLeg>2)Phase=MinerPhase.Survey;}
}
}
static class MinerMath
{
public static bool ValidHoles(int holes){return holes>=1&&holes<=100;}
public static bool ValidConfiguration(double depth,int holes,double spacing,double dig,double travel,double cargo,double battery)
{
return depth>=.5&&depth<=100&&ValidHoles(holes)&&spacing>=0&&spacing<=30&&
dig>=.05&&dig<=.5&&travel>=.05&&travel<=1&&cargo>=.2&&cargo<=.95&&battery>=.15&&battery<=.8;
}
public static Vector2I Spiral(int index)
{
int x=0,y=0,done=0,length=1,direction=0;
while(done<index)
{
for(int leg=0;leg<2&&done<index;leg++)
{
for(int step=0;step<length&&done<index;step++)
{if(direction==0)x++;else if(direction==1)y--;else if(direction==2)x--;else y++;done++;}
direction=(direction+1)%4;
}
length++;
}
return new Vector2I(x,y);
}
public static int Axis(Vector3D d)
{
for(int i=0;i<3;i++)if(Math.Abs(d.GetDim(i))>.999)return i*2+(d.GetDim(i)>0?0:1);
return-1;
}
public static double SensorMargin(double speed,double acceleration)
{return Math.Max(1.5,speed*speed/(2*.4*acceleration)+speed*1.5+.5);}
public static double MinAcceleration(double[] forces,double mass)
{
if(mass<=0||double.IsNaN(mass)||double.IsInfinity(mass))return 0;
double min=double.MaxValue;
foreach(double force in forces)min=Math.Min(min,force/mass);
return min;
}
public static double CrossTrack(Vector3D p,Vector3D origin,Vector3D forward)
{Vector3D d=p-origin;return(d-forward*Vector3D.Dot(d,forward)).Length();}
public static bool Arrived(Vector3D p,Vector3D target,double speed)
{return Vector3D.DistanceSquared(p,target)<.01&&speed<.08;}
public static Vector3D VelocityTo(Vector3D error,double maximum,double acceleration)
{
double distance=error.Length();
if(distance<.01||acceleration<=0)return Vector3D.Zero;
double speed=Math.Min(maximum,Math.Min(distance*.6,Math.Sqrt(2*acceleration*.4*distance)));
return error/distance*speed;
}
public static double OrientationError(MatrixD current,Vector3D forward,Vector3D up)
{return Math.Acos(Math.Max(-1,Math.Min(1,Math.Min(Vector3D.Dot(current.Forward,forward),Vector3D.Dot(current.Up,up)))));}
public static Vector3D AngularCommand(MatrixD current,Vector3D forward,Vector3D up,Vector3D spin)
{
MatrixD target=MatrixD.CreateWorld(Vector3D.Zero,forward,up);
MatrixD delta=MatrixD.Transpose(current.GetOrientation())*target;
QuaternionD q=QuaternionD.CreateFromRotationMatrix(delta);
if(q.W<0)q=new QuaternionD(-q.X,-q.Y,-q.Z,-q.W);
Vector3D axis=new Vector3D(q.X,q.Y,q.Z);
double sine=axis.Length();
Vector3D w=sine>.000001?axis/sine*(2*Math.Atan2(sine,Math.Max(0,q.W))*.8):Vector3D.Zero;
w-=spin*.4;
double length=w.Length();return length>.25?w/length*.25:w;
}
public static bool CanRetract(MinerRoute route,Vector3D position,MatrixD matrix)
{
double along=Vector3D.Dot(position-route.Entry,route.Forward);
return route.ShaftKnown&&CrossTrack(position,route.Entry,route.Forward)<=Math.Max(1,route.Spacing/2)&&
along>=-.2&&along<=route.EndDistance+.5;
}
public static bool CanResume(MinerRoute route,Vector3D position,MatrixD matrix)
{
if(route.Phase!=MinerPhase.Stopped)return false;
if(route.PausedPhase==MinerPhase.Dig||route.PausedPhase==MinerPhase.Back)return CanRetract(route,position,matrix);
double corridor=Math.Max(1,route.Spacing/2);
if(route.PausedPhase==MinerPhase.Survey)return Vector3D.Distance(position,route.Entry)<=corridor;
if(route.PausedPhase!=MinerPhase.Shift||route.Hole<1)return false;
Vector3D from=route.ShiftLeg==4?route.ShiftStart:route.ShiftLeg==3?route.Entry:route.ShiftPoint(route.ShiftLeg-1);
Vector3D line=route.ShiftPoint(route.ShiftLeg)-from;
if(line.LengthSquared()<.0001)return Vector3D.Distance(position,from)<=corridor;
double t=Math.Max(0,Math.Min(1,Vector3D.Dot(position-from,line)/line.LengthSquared()));
return Vector3D.Distance(position,from+line*t)<=corridor;
}
public static bool CoversHull(double minX,double maxX,double minY,double maxY,List<Vector2D>centers,List<double>radii)
{
double dx=(maxX-minX)/20,dy=(maxY-minY)/20;
double halfDiagonal=Math.Sqrt(dx*dx+dy*dy)/2;
for(int x=0;x<20;x++)for(int y=0;y<20;y++)
{
Vector2D p=new Vector2D(minX+(x+.5)*dx,minY+(y+.5)*dy);
bool covered=false;
for(int i=0;i<centers.Count;i++)
if(radii[i]>halfDiagonal&&Vector2D.DistanceSquared(p,centers[i])<=(radii[i]-halfDiagonal)*(radii[i]-halfDiagonal))
{covered=true;break;}
if(!covered)return false;
}
return true;
}
}
