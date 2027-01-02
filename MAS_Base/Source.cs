// MAS / BAZA 1.2.34 - SEAI. Gospodarka wlasnego grida + ODCZYT lotu; bez sterowania lotem/dokami.
// CALOSC do PB MAS. AutoStart=true: start po kompilacji/restarcie. Run: start | stop | refresh.
// Puste Custom Data zatrzymuje AUTO. Run matka: jawne przywrocenie profilu matki.
// LCD: [MAS] ENERGIA / GAZY / RUDY / INGOTS / PRODUKCJA / JEDZENIE / KOMPONENTY L / KOMPONENTY R / KUCHNIA. Fotel automatycznie; wybor: [MAS] KOKPIT.
// Cele w TEKSCIE LCD: KOMPONENTY L/R, KUCHNIA, WYPOSAZENIE, BRON, AMMO L/R. Nazwa=cel, jedna na linie; 0=OFF.
// Demontaz: DisassembleExcess=true. Wolny assembler automatycznie zmienia tryb; cel 0=OFF.
// Cargo: [MAS]Seed / [MAS]Food (jedzenie + butle), [MAS IN] (wejscie) / [MAS ORE] [MAS INGOT] [MAS COMP] [MAS FOOD] [MAS ICE] [MAS OTHER].
// Maszyny wlasnego grida sa wykrywane po typie, bez oznaczania AUTO. Wyklucz: [MAS IGNORE].
// EMPTY w nazwie cargo: TYLKO oproznianie, nigdy cel (rowniez przy innych tagach).

const string Version = "MAS 1.2.34";
double cpuDebt;
int rests, minWork, makeBurst;
double nextTitle;
bool editPanels, checkModes, checkedMake, makeDone;
int countWorkers;
readonly Queue<IMyTerminalBlock> rename=new Queue<IMyTerminalBlock>();
bool namePass;
double lastSort=-30, sortStart;
bool sortScan;
int sortBurst;
bool moreRecycle;
readonly List<MyInventoryItem> lookup=new List<MyInventoryItem>();
const StringComparison IgnoreCase=StringComparison.OrdinalIgnoreCase, Exact=StringComparison.Ordinal;
readonly System.Globalization.CultureInfo Invariant=System.Globalization.CultureInfo.InvariantCulture;
int makePos, lookups;
string delivery="--";
readonly Dictionary<long, double> rUntil = new Dictionary<long, double>();
readonly Dictionary<long, string> rKey = new Dictionary<long, string>();
readonly Dictionary<long, double> ra = new Dictionary<long, double>();
string recStatus = "CZEKAM NA SKAN";
string configSeen = "", refineryStatus = "CZEKAM NA SKAN", refineryNote = "CZEKAM NA SKAN";
bool refineryIssue;
double nextConfig, cost, avg, allowance=10000;
string report = "";
string previousTask="START", slowTask="";
// One assembly slot in every four regular jobs, in addition to the fresh-stock burst.
readonly string[] tasks={"DEM","MON","WSAD","MIERNIKI","DEM","MON","RAF","ECHO","DEM","MON","WSAD","MIERNIKI","DEM","MON","RAF","GAZ","DEM","MON","WSAD","REAKTOR","DEM","MON","ECHO","BUTLE","LOT","MON","ALARM","WSAD"};
bool inMain, dirty, sampled;
readonly double[] times = new double[30];
int sample, samples, workAfterScan;
int refineryPos;
readonly List<IMyTerminalBlock> irrigation = new List<IMyTerminalBlock>();
readonly Dictionary<long, double> queueStalled = new Dictionary<long, double>(), queueProgress = new Dictionary<long, double>();
readonly Dictionary<long, uint> queueHead = new Dictionary<long, uint>();
readonly Dictionary<string, double> bottleCooldown = new Dictionary<string, double>();
IMyGasTank bottleTank;
double bottleReady, irrigationIce, irrigationLow = 5000, irrigationCritical = 1000, fIce = 1000000, nFarm;
double bottleInterval = 120;
int irrigationLevel, irrigationBad;
bool bottleOn = true;
string irrigationName = "", fStatus = "", bottleStatus = "", productionWait = "";
const string IgnoreTag = "[MAS IGNORE]", AlarmTag = "[MAS ALARM]";
readonly string[] categories = { "ORE", "INGOT", "COMP", "FOOD", "ICE", "OTHER", "SEED" };
readonly string[] views = { "ENERGIA", "GAZY", "RUDY", "INGOTS", "PRODUKCJA", "JEDZENIE" };
readonly string[] oreOrderDefault = { "Iron", "Nickel", "Cobalt", "Silicon", "Magnesium", "Silver", "Gold", "Platinum", "Uranium", "Stone" };
readonly MyIni cfg = new MyIni(), restore = new MyIni();
readonly List<MyIniKey> cfgKeys = new List<MyIniKey>();
readonly List<IMyTerminalBlock> blocks = new List<IMyTerminalBlock>();
readonly List<Slot> slots = new List<Slot>(), cargo = new List<Slot>();
readonly List<Slot> outputs = new List<Slot>();
// 0..6 are named destinations, 7 holds spare cargo on the same grid.
readonly List<Slot>[] bins = new List<Slot>[8];
Slot routeSource;
uint routeItem;
int routeBin, routeIndex, routeStart, routeFull, transferState;
// Publish the live sources together with the LCD totals. No independent cargo search limit.
Dictionary<string,List<Slot>> sources = new Dictionary<string,List<Slot>>(), scanning = new Dictionary<string,List<Slot>>();
readonly List<Recipe> surplus = new List<Recipe>();
readonly List<Recipe> goals = new List<Recipe>();
readonly List<IMyAssembler> assemblers = new List<IMyAssembler>();
readonly List<IMyShipConnector> ports=new List<IMyShipConnector>();
int pullCheck;
bool nativeOnly, isolated;
readonly List<IMyRefinery> refineries = new List<IMyRefinery>();
readonly List<IMyGasGenerator> generators = new List<IMyGasGenerator>();
readonly List<IMyGasTank> tanks = new List<IMyGasTank>();
class JumpSample { public double At=-1, Stored, Rate; }
readonly List<IMyJumpDrive> drives=new List<IMyJumpDrive>();
readonly Dictionary<long,JumpSample> jumpSamples=new Dictionary<long,JumpSample>();
IMyJumpDrive selectedDrive;
bool jumpScreen, jumping;
int jumpRank;
string jumpDetail;
int jumpPos, jumpCount, readyCount, jumpWait;
double nextJump, chargeSum, jumpMax, waitTime, jumpEnd, jumpFill=-1;
string jumpState="POMIAR", jumpTarget="--", jumpLabel="CEL SKOKU", jumpHeader="--";
readonly List<IMyBatteryBlock> batteries = new List<IMyBatteryBlock>();
readonly List<IMyReactor> reactors = new List<IMyReactor>();
readonly List<IMyPowerProducer> power = new List<IMyPowerProducer>();
readonly List<Farm> farms = new List<Farm>();
readonly List<Screen> screens = new List<Screen>();
readonly List<Screen> visible=new List<Screen>();
int lcdDue, lcdCredit, countDue;
double lcdPause;
int workers, loaded, readings;
List<MySprite> drawList=new List<MySprite>();
bool lcdReady;
string echoCache="";
readonly List<IMyCockpit> cockpits = new List<IMyCockpit>();
readonly List<IMyShipController> flightControllers = new List<IMyShipController>();
readonly List<IMyThrust> flightThrusters = new List<IMyThrust>();
readonly double[] flightForce = new double[6];
bool flightValid, flightNoBrake, flightDampeners, autoStart = true, h2RateValid;
double flightSpeed, flightMass, flightDistance, flightSeconds;
double h2SampleAt = -1, h2Previous, h2Capacity, h2Rate;
long h2TankSet, h2PreviousSet;
readonly List<IMyTerminalBlock> detectors = new List<IMyTerminalBlock>();
readonly List<IMyLightingBlock> lights = new List<IMyLightingBlock>();
readonly List<MyInventoryItem> countItems = new List<MyInventoryItem>(), moveItems = new List<MyInventoryItem>();
readonly List<MyInventoryItem> refineryItems = new List<MyInventoryItem>();
readonly List<MyItemType> acceptedOre = new List<MyItemType>();
readonly List<MyProductionItem> queue = new List<MyProductionItem>();
readonly List<MyDetectedEntityInfo> detections = new List<MyDetectedEntityInfo>();
readonly Dictionary<long, Contact> contacts = new Dictionary<long, Contact>();
readonly List<long> expired = new List<long>();
readonly List<Recipe>[] banks = { new List<Recipe>(), new List<Recipe>(), new List<Recipe>(), new List<Recipe>(), new List<Recipe>(), new List<Recipe>(), new List<Recipe>() };
readonly string[] bankNames = { "KOMPONENTY / L", "KOMPONENTY / R", "KUCHNIA / CELE", "WYPOSAZENIE", "BRON", "AMMO / L", "AMMO / R" };
readonly Dictionary<long, string> titleSeen = new Dictionary<long, string>(), titleErrors = new Dictionary<long, string>();
Dictionary<string, double> dismantling = new Dictionary<string, double>(), countDismantling = new Dictionary<string, double>();
Dictionary<string, double> stock = new Dictionary<string, double>(), pending = new Dictionary<string, double>();
Dictionary<string, double> countStock = new Dictionary<string, double>(), countPending = new Dictionary<string, double>();
readonly Dictionary<string,double> cargoParts=new Dictionary<string,double>();
double countCargoUsed, countCargoMax, countEmptyItems;
readonly Dictionary<string, double> ingotTargets = new Dictionary<string, double>(), oreTargets = new Dictionary<string, double>();
readonly Dictionary<string, Recipe> recipeByItem = new Dictionary<string, Recipe>(), recipeByBlueprint = new Dictionary<string, Recipe>();
readonly List<Recipe> recipes = new List<Recipe>();
readonly HashSet<string> foodTypes = new HashSet<string>(), edibleTypes = new HashSet<string>();
readonly List<Row> foodRows = new List<Row>();
readonly List<Row>[] rows = { new List<Row>(), new List<Row>() };
readonly Dictionary<string,Vector2> fontSizes = new Dictionary<string,Vector2>();
HashSet<string> spriteNames;
readonly StringBuilder measure = new StringBuilder();
readonly Color bg = Color.Black, tile = new Color(18, 18, 18), white = Color.White;
readonly Color dim = new Color(190, 190, 190), cyan = new Color(75, 220, 245), green = new Color(55, 240, 110);
readonly Color yellow = new Color(255, 195, 65), red = new Color(255, 84, 95);
bool disassembleExcess, foodOn = true;
int titlePos, recyclePos;
bool active, configOk, discovering, counting, gasDemand = true, farmNeeds;
int recycler, feedMachine;
bool sortOn = true, productionOn = true, refineryOn = true, gasOn = true, alarmOn = true, serviceScreens = true, autoCockpit = true;
int blockPos, slotPos, itemPos, queuePos, sortPos, feedPos, recipePos, screenPos, detectorPos, actionPhase, destinationPos, pullPos;
int pbOff, pbROff, pbDem, pbPower, refineryWorking, assemblerWorking, foodWorking, unknownTanks, stockpileTanks, offBatteries, ambiguousCargo;
int oxygenTanks, hydrogenTanks;
string cockpitStatus = "SKAN";
int moves, added, failedMoves, alarmLevel, farmReady, farmDead, farmGrowing;
long gridId;
double now, nextScan, nextCount, nextRecycle, lastStock = -1, sampleAt = -1;
double energy, energyMax, batteryIn, batteryOut, batteryRate, previousEnergy, previousCapacity;
double solarMW, solarAvailable;
int solarCount, solarWorking, generatorWorking;
double hydrogen, hydrogenMax, oxygen, oxygenMax, reactorMW, producerMW, cargoUsed, cargoMax, edibleCount, algaeRate, algaeNext = -1, emptyItems;
string cookingKey = "", cookingStatus = "BRAK KOLEJKI";
string supplyIssue = "", assemblerSupply = "";
double cookingQueue;
double gasLow = .75, gasHigh = .98, iceTarget = 3000, refineryKg = 2000, batchMax = 50, rB = 500;
double iceCargo, iceGens;
bool maxGas, needGas, syncLCD;
double uraniumSmall = 100, uraniumLarge = 500, reactorInterval = 30, nextReactor;
int reactorPos, powerIndex;
double nextPower, powerHave, powerMax;
bool canDischarge;
int autoPos, reactorOn, reactorDenied;
string powerText="SKAN";
double alarmHold = 3, alarmRange = 10000;
string message = "OBSERWACJA - start uruchamia automatyke", configError = "";
string[] oreOrder;
IMyTextSurface drawing;
Vector2 origin;
float scale, height, bodyTop, bodyBottom;
bool iconsLoaded;

class Slot { public IMyTerminalBlock Block; public IMyInventory Inv; public int Index, Category, Cursor; public bool Source, Algae; public string Label; }
class Farm { public IMyTerminalBlock Block; public IMySolarFoodGenerator Algae; public IMyFarmPlotLogic Plot; }
class Screen { public IMyTerminalBlock Block; public IMyTextSurface Surface; public int View, Index; public List<MySprite> Last; public string Stamp; public double SyncAt; public bool Pad, Cockpit; }
class Recipe { public string Key, Blueprint, Name, Label; public int Bank; public double Yield, Target, Left; public MyDefinitionId Id; public readonly List<Ingredient> Ingredients = new List<Ingredient>(); }
class Ingredient { public MyItemType Type; public double Amount; }
class Row { public string Key, Name; public double Amount; }
class Contact { public long Id; public string Name; public int Level; public double Seen, Distance; }

int boot;
string deferred="";
public Program()
{
    gridId = Me.CubeGrid.EntityId;
    Runtime.UpdateFrequency = UpdateFrequency.Update10;
}
public void Save() { if (inMain) dirty=true; else if (boot>=3) { Storage = restore.ToString(); dirty=false; } }
void Boot()
{
    switch(boot)
    {
        case 0: previousTask="KATALOG"; if (!LoadCatalog()) return; break;
        case 1:
            previousTask="LISTY";
            for (int i=0;i<bins.Length;i++) bins[i]=new List<Slot>();
            BuildBanks(); break;
        case 2:
            previousTask="STORAGE";
            MyIniParseResult result;
            if (restore.TryParse(Storage ?? "",out result)) Recover(); else restore.Clear();
            break;
        case 3: previousTask="DZWIEK"; SilenceLegacySounds(); break;
        case 4:
            previousTask="INI"; LoadConfig();
            active=configOk && autoStart && deferred!="stop";
            message=active?"AUTOMATYKA MAS / START AUTOMATYCZNY":configError;
            break;
    }
    boot++;
}
public void Main(string argument, UpdateType updateSource)
{
    try
    {
        string cmd = (argument ?? "").Trim().ToLowerInvariant();
        inMain=true; lookups=0;
        if (sampled)
        {
            double ms=Runtime.LastRunTimeMs;
            if (ms>=.3) slowTask=" | ostatnie >=0.3: "+previousTask+" "+ms.ToString("0.000");
            if (ms>=.3 && previousTask!="CPU")
                lcdPause=Math.Max(lcdPause,now+(previousTask=="LCD"?Math.Min(30,ms*4):1));
            cost+=ms-times[sample]; times[sample]=ms; sample=(sample+1)%30;
            samples=Math.Min(30,samples+1); avg=cost/samples;
            // Pay for slow operations from later Update10 slots. Do not
            // schedule extra calls to dilute the measured average.
            if (ms>=.30 || avg>=.29 || cpuDebt>0)
                cpuDebt=Clamp(cpuDebt+ms-(ms>=.20 && ms<.29 ? .30 : .20),0,2);
            // LastRunTimeMs is retrospective. Keep Update10, leave headroom
            // below 0.30 ms and adjust the instruction ceiling continuously.
            allowance=Clamp(ms>.30 ? allowance*.22/ms : allowance+(.215-avg)*4500,4600,10000);
        }
        sampled=true;
        if (boot>=5) now+=Math.Max(0,Math.Min(30,Runtime.TimeSinceLastRun.TotalSeconds));
        if (nativeOnly && active && !PortSafe()) nativeOnly=false;
        if (cmd=="" && gridId==Me.CubeGrid.EntityId && cpuDebt>.02 && rests<10)
        {
            lcdCredit=lcdDue=countDue=0;
            rests++; previousTask="CPU"; Echo(echoCache); return;
        }
        rests=0;
        if (boot<5)
        {
            if (cmd!="") deferred=cmd;
            Boot();
            Echo(echoCache=Version+" / START "+previousTask+" "+recipes.Count+" / "+avg.ToString("0.000")+" ms");
            return;
        }
        bool hot=avg>.20 || now<lcdPause || cpuDebt>.02;
        if (hot) lcdCredit=lcdDue=countDue=0;
        if (deferred!="") { if (cmd=="") cmd=deferred; deferred=""; }
        // Each extra callback renders one surface or reads a bounded part
        // of a pending inventory scan. Transfers stay on Update10.
        if (cmd=="" && updateSource==UpdateType.Once)
        {
            if (gridId==Me.CubeGrid.EntityId)
            {
                if (!hot && JumpDue()) { previousTask="JUMP"; JumpStep(); }
                else if (lcdDue>0) { previousTask="LCD"; DrawNext(); lcdDue--; }
                else if (counting && countDue>0) { previousTask="ZAPASY"; countDue--; CountStep(); }
                if (lcdDue>0 || counting && countDue>0) Runtime.UpdateFrequency|=UpdateFrequency.Once;
            }
            Echo(echoCache); return;
        }
        if (cmd=="matka")
        {
            active=false; Recover(); Me.CustomData=stationPreset;
            discovering=counting=false; actionPhase=0; cmd="start";
        }
        if (cmd == "stop") { active = false; Recover(); message = "STOP - kolejki maszyn pozostaja; ekrany i odczyt aktywne"; }
        else if (cmd == "start" && (!active || configSeen!=Me.CustomData)) { LoadConfig(); active = configOk; message = active ? "AUTOMATYKA MAS WLACZONA" : configError; nextScan = nextRecycle = 0; }
        else if (cmd=="start") cmd="";
        else if (cmd == "refresh") { bool resume = active; Recover(); LoadConfig(); active = resume && configOk; nextScan = nextRecycle = 0; message = "ODSWIEZONO / " + (active ? "AUTO" : "STOP"); }
        else if (cmd.Length > 0) message = "Komendy: start | stop | refresh | matka";
        if (now >= nextConfig)
        {
            nextConfig = now + 2;
            if (configSeen != Me.CustomData) { bool resume = active; Recover(); LoadConfig(); active = resume && configOk; nextScan = 0; }
        }
        if (gridId != Me.CubeGrid.EntityId)
        { active = false; Recover(); gridId = Me.CubeGrid.EntityId; discovering = counting = false; lastStock = -1; stock.Clear(); pending.Clear(); dismantling.Clear(); BuildRows(); nextScan = nextRecycle = 0; message = "ZMIANA GRIDA - wymagany start"; }
        // Recheck one cached machine per ordinary tick, independent of queues and production settings.
        if (active && assemblers.Count>0 && Budget())
        {
            if (pullCheck>=assemblers.Count) pullCheck=0;
            FeedAsm(assemblers[pullCheck++]);
        }
        // One work unit per callback. Cursors survive budget boundaries.
        bool status = false; checkedMake=false;
        // A slow full inventory count can outlast the rediscovery interval.
        // Always allow one rotation of actual work before automatic rediscovery.
        bool firstMake=active && productionOn && !counting && makeBurst>0 && now-lastStock<=.20;
        if (!discovering && !counting && now>=nextScan && (nextScan==0 || !firstMake && workAfterScan>=tasks.Length))
        { previousTask="LISTA"; BeginScan(); }
        else if (discovering) { previousTask="BLOKI"; DiscoverStep(); }
        // Independent of the uranium timer, stock scans and LCD pauses.
        else if (!firstMake && active && configOk && reactors.Count>0 && now>=nextPower && nextScan!=0)
        { previousTask="REAKTOR"; PowerStep(); }
        // Poll one editable panel on a clock, even during long counts. An edit gets its own slice.
        else if (!firstMake && configOk && editPanels && now>=nextTitle && ReadPanelTitle()) previousTask="CELE";
        else if (counting) { previousTask="ZAPASY"; CountStep(); }
        else if (active && configOk && productionOn && makeBurst>0 && nextCount!=0 && now-lastStock<3 && FastMake())
            previousTask="MON";
        else if (active && configOk && irrigation.Count>0 && now>=nFarm && nextCount!=0)
        { previousTask="FARMA"; FFeed(); nFarm=now+2; }
        else if (active && configOk && moreRecycle && nextCount!=0 && now-lastStock<12)
        {
            previousTask="DEM"; RecycleStep(); nextRecycle=now+.3;
        }
        else if (now>=nextCount && (nextCount==0 || workAfterScan>=minWork || now-lastStock>=15))
        { previousTask="SKAN"; BeginCount(); CountStep(); }
        else if (!lcdReady && screens.Count>0)
        { previousTask="MIERNIKI"; ReadMeters(); lcdReady=true; }
        // Drain this pass in bounded slices after production. Never rescan a clean container.
        else if (active && configOk && sortOn && sortPos<outputs.Count && sortBurst<2 && now-lastStock<30)
        { sortBurst++; previousTask="SORT"; SortStep(); }
        else
        {
            sortBurst=0;
            bool run=active && configOk && lastStock>=0 && now-lastStock<30;
            int job=actionPhase;
            workAfterScan++;
            previousTask=tasks[job];
            actionPhase=(actionPhase+1)%tasks.Length;
            switch(job)
            {
                case 0: case 4: case 8: case 12: case 16: case 20:
                    if (run && now>=nextRecycle) { RecycleStep(); nextRecycle=now+.3; } break;
                case 1: case 5: case 9: case 13: case 17: case 21: case 25: if (run && productionOn && !checkedMake && !makeDone) ProduceStep(); break;
                case 2: case 10: case 18: if (run) FeedStep(); break;
                case 6: case 14: if (run) RefineryStep(); break;
                case 3: case 11: ReadMeters(); break;
                case 15: if (run && gasOn) GasControl(); break;
                case 19: if (run) ReactorStep(); break;
                case 23: if (run && bottleOn) BottleTick(); break;
                case 7: case 22: status=true; break;
                case 24: ReadFlight(); break;
                case 26: AlarmTick(); break;
                case 27: if (run) FeedStep(); break;
            }
        }
        // The name is never used to decide grid ownership. A queued block may
        // have been detached, renamed by the player or given to another owner.
        if (namePass && active && configOk && (previousTask=="BLOKI" || previousTask=="ZAPASY" || previousTask=="SKAN" || previousTask=="CELE"))
        {
            for(int i=0;i<Cap(8) && rename.Count>0 && Budget();i++)
            {
                var b=rename.Dequeue();
                if (Usable(b) && b.HasPlayerAccess(Me.OwnerId) && b.CustomName.StartsWith("S.",Exact))
                    b.CustomName="M."+b.CustomName.Substring(2);
            }
            if (!discovering && rename.Count==0)
            { namePass=false; restore.Set("MAS","M",true); Save(); }
        }
        // Six Update10 groups per simulation second. Fractional credit
        // keeps the cadence exact even for a non-multiple of six panels.
        if (!hot && (updateSource & UpdateType.Update10)!=0)
        {
            countDue=counting?Cap(2):0;
            if (lcdReady) lcdCredit+=visible.Count;
            lcdDue=Math.Min(visible.Count,lcdDue+lcdCredit/6);
            lcdCredit%=6;
            if (lcdDue+countDue>0 || JumpDue()) Runtime.UpdateFrequency|=UpdateFrequency.Once;
        }
        if (cmd!="") previousTask="KOMENDA";
        string cpu="CPU "+samples+" prob: "+avg.ToString("0.000")+" / 0.300 ms"+slowTask+
            (hot?"\nLCD: PAUZA CPU":"")+(reactors.Count>0?"\nREAKTOR "+(active?powerText:"STOP"):discovering?"":"\nREAKTOR BRAK NA GRIDZIE PB")+"\nDEM KOLEJKI "+loaded+"/"+workers+(nativeOnly?" AUTO PULL":" AUTO PULL + PB")+"\n";
        if (report=="" && !status)
        {
            Echo(echoCache=cpu+Version+(active?" AUTO":" OBSERWACJA")+"\n"+
                 (discovering?"SKAN BLOKI "+blockPos+"/"+blocks.Count:
                  counting?"SKAN ZAPASY "+slotPos+"/"+slots.Count+" | kolejki "+queuePos+"/"+assemblers.Count:
                  "SKAN GOTOWY | transfery "+moves+"\nOSTATNI WSAD: "+delivery)+
                 "\nCargo: "+cargo.Count+" | assemblery: "+assemblers.Count+"\n"+(configOk?message:configError));
            return;
        }
        if (cmd!="" || status)
        {
        report=Version + " | " + (active ? "AUTO" : "OBSERWACJA") + " | tylko grid PB\n" +
            "Cargo: " + cargo.Count + " | ekrany: " + screens.Count + " | baterie: "+batteries.Count+" | sensory/wieze: " + detectors.Count +
            "\nAssemblery: " + assemblers.Count + " | rafinerie: " + refineries.Count + " | generatory: " + generators.Count +
            "\nRAFINERIE: " + (refineryOn ? "ON" : "OFF") + " / MAX " + refineryKg.ToString("0") + " kg RAZEM\n" + refineryStatus +
            "\nKOLEJNOSC: " + string.Join(" > ", oreOrder ?? oreOrderDefault) +
            "\nO2: " + oxygenTanks + " zb. / " + Litres(oxygen) + " | H2: " + hydrogenTanks + " zb. / " + Litres(hydrogen) + " | nieznane: " + unknownTanks +
            "\nKokpit: " + cockpitStatus +
            "\nTransfery: " + moves + " | dodane partie: " + added + " | nieudane proby: " + failedMoves +
            "\nICE: "+bins[4].Count+" cargo / "+N(iceCargo)+" kg | O2/H2: "+N(iceGens)+" kg | CEL: "+(farmNeeds?"WODA":needGas?"O2/H2":"ICE")+
            "\nPRODUKCJA: " + MachineStatus(false) + "\nDEMONTAZ: " + (active ? recStatus : "STOP") + "\nOSTATNI WSAD: "+delivery+"\nKUCHNIA: " + MachineStatus(true) +
            "\n" + IrrigationText() + " | " + fStatus + " | BUTLE: " + bottleStatus + "\n" + productionWait +
            (assemblerSupply.Length > 0 ? "\nMONTAZ: " + assemblerSupply : "") +
            "\nStan magazynow: " + (lastStock < 0 ? "SKAN" : (now - lastStock).ToString("0") + " s temu") +
            (alarmLevel>0?"\n"+AlarmText()+" | kontakty: "+contacts.Count:"") + "\n" + message +
            (emptyItems > .000001 ? "\nEMPTY: CZEKA NA OPROZNIENIE (sprawdz miejsce / tagi / conveyory)" : "") +
            (configOk ? "" : "\n" + configError) + (ambiguousCargo > 0 ? "\nBLEDNE TAGI CARGO: " + ambiguousCargo : "") +
            "\nstart / stop / refresh";
        }
        Echo(echoCache=cpu+report+"\nInstrukcje: "+Runtime.CurrentInstructionCount+"/"+Runtime.MaxInstructionCount+" | poprz. "+Runtime.LastRunTimeMs.ToString("0.00")+" ms");
    }
    catch (Exception ex)
    {
        active = false;
        message = "BLAD - AUTO STOP: " + ex.Message;
        Recover();
        lcdDue=0; report=message + "\nPo korekcie: refresh -> start"; Echo(echoCache=report);
    }
    finally { inMain=false; if (dirty) Save(); }
}
bool Budget() { return Runtime.CurrentInstructionCount < Math.Min(allowance,Runtime.MaxInstructionCount * .4); }
int Cap(int n) { return avg>.29 ? 1 : (int)Math.Ceiling(n*allowance/10000); }
bool Own(IMyTerminalBlock b) { return b != null && !b.Closed && b.CubeGrid == Me.CubeGrid; }
bool Has(IMyTerminalBlock b, string tag) { return (b.CustomName ?? "").IndexOf(tag, IgnoreCase) >= 0; }
bool Usable(IMyTerminalBlock b) { return Own(b) && b.IsFunctional && !Has(b, IgnoreTag); }
void SilenceLegacySounds()
{
    var speakers = new List<IMySoundBlock>();
    GridTerminalSystem.GetBlocksOfType(speakers, b => Own(b) && b.IsFunctional);
    foreach (var speaker in speakers) speaker.Stop();
}
bool Manage(IMyTerminalBlock b)
{
    // Machine automation must not turn unlabelled cargo, farms or connectors into transfer targets.
    return Usable(b) && b.HasPlayerAccess(Me.OwnerId) &&
        (b is IMyAssembler || b is IMyRefinery || b is IMyReactor || b is IMyCollector ||
        b is IMyGasGenerator && b.BlockDefinition.SubtypeId != "IrrigationSystem");
}
bool EmptyCargo(IMyTerminalBlock b) { return b is IMyCargoContainer && Has(b, "EMPTY"); }
// -1 spare, -2 ambiguous, -3 EMPTY, -4 intake. Re-evaluate only on rename.
int LiveTag(Slot s) { return s.Label==s.Block.CustomName ? s.Category : CargoCategory(s.Block); }
double Get(Dictionary<string, double> values, string key) { double n; return values.TryGetValue(key, out n) ? n : 0; }
void Add(Dictionary<string, double> values, string key, double n) { values[key] = Get(values, key) + n; }
static double Clamp(double x, double lo, double hi) { return Math.Max(lo, Math.Min(hi, x)); }
double Number(string section, string key, double fallback, double min, double max)
{
    double v;
    if (!double.TryParse(cfg.Get(section, key).ToString(fallback.ToString(Invariant)), System.Globalization.NumberStyles.Float, Invariant, out v) || double.IsNaN(v) || double.IsInfinity(v) || v < min || v > max)
        throw new Exception(section + "/" + key + ": liczba " + min + ".." + max);
    return v;
}
void ParseSettings(string data)
{
    MyIniParseResult error;
    if (cfg.TryParse(data,out error)) return;
    // Preserve a foreign, delimited flight log as the MyIni end content.
    // Never strip other sections, invalid keys or an incomplete log.
    const string begin="[SEAI FLIGHT LOG]", end="[/SEAI FLIGHT LOG]";
    int start=data.IndexOf(begin,Exact);
    if (start<0 || start>0 && data[start-1]!='\n') throw new Exception(error.ToString());
    int last=data.IndexOf("\n"+end,start,Exact);
    if (last<0) throw new Exception(error.ToString());
    int tail=last+end.Length+1;
    string block=data.Substring(start,tail-start);
    if (!block.Contains("\nFL1|") || block.IndexOf("\n[",Exact)!=last-start ||
        tail<data.Length && data[tail]!='\r' && data[tail]!='\n') throw new Exception(error.ToString());
    if (!cfg.TryParse(data.Remove(start,tail-start),out error)) throw new Exception(error.ToString());
    cfg.EndContent=block+(string.IsNullOrEmpty(cfg.EndContent)?"":"\n"+cfg.EndContent);
}
void LoadConfig()
{
    configOk = false;
    try
    {
        string original=Me.CustomData;
        if (string.IsNullOrWhiteSpace(original)) throw new Exception("PUSTE / Run: matka");
        ParseSettings(original);
        cfg.Delete("Alarm", "RepeatSeconds"); cfg.Delete("Alarm", "EnemySound"); cfg.Delete("Alarm", "NeutralSound"); cfg.Delete("Alarm", "UnknownSound");
        cfg.Delete("Irrigation", "RepeatSeconds");
        sortOn = cfg.Get("MAS", "Sort").ToBoolean(true); productionOn = cfg.Get("MAS", "Production").ToBoolean(true);
        foodOn = cfg.Get("MAS", "FoodProduction").ToBoolean(true); disassembleExcess = cfg.Get("MAS", "DisassembleExcess").ToBoolean(false);
        autoStart = cfg.Get("MAS", "AutoStart").ToBoolean(true);
        cfg.Set("MAS", "AutoStart", autoStart);
        cfg.Delete("MAS", "EmptyIdleAssemblers"); // Input ingredients are never sorting sources.
        if (cfg.Get("Screens", "Cockpit0").ToString("OVERVIEW").Trim().ToUpperInvariant() == "OVERVIEW") cfg.Set("Screens", "Cockpit0", "LOT");
        refineryOn = cfg.Get("MAS", "Refinery").ToBoolean(true); gasOn = cfg.Get("MAS", "Gas").ToBoolean(true); alarmOn = cfg.Get("MAS", "Alarm").ToBoolean(true);
        serviceScreens = cfg.Get("MAS", "ServiceScreens").ToBoolean(true);
        autoCockpit = cfg.Get("Screens", "AutoCockpit").ToBoolean(true);
        gasLow = Number("MAS", "GasLow", .75, .01, .98); gasHigh = Number("MAS", "GasHigh", .98, gasLow + .01, 1);
        iceTarget = Number("MAS", "IcePerGenerator", 3000, 0, 1000000);
        maxGas=cfg.Get("MAS","FillGeneratorsToMax").ToBoolean(true);
        syncLCD=cfg.Get("MAS","SyncNewLCD").ToBoolean(false);
        uraniumSmall = Number("MAS", "UraniumSmallReactor", 100, 0, 100000); uraniumLarge = Number("MAS", "UraniumLargeReactor", 500, 0, 100000);
        reactorInterval = Number("MAS", "ReactorCheckSeconds", 30, 5, 3600);
        refineryKg = Number("MAS", "OrePerRefinery", 2000, 1, 100000); batchMax = Number("MAS", "ProductionBatch", 50, 1, 1000);
        rB = Number("MAS", "RecycleBatch", 500, 1, 10000); cfg.Set("MAS", "RecycleBatch", rB);
        alarmHold = Number("Alarm", "HoldSeconds", 3, 2, 60); alarmRange = Number("Alarm", "MaxDistance", 10000, 1, 100000);
        irrigationLow = Number("Irrigation", "LowIceKg", 5000, 1, 1000000);
        irrigationCritical = Number("Irrigation", "CriticalIceKg", 1000, 0, irrigationLow);
        double minFarmIce = Math.Min(1000000, irrigationLow + 1);
        fIce = Number("Irrigation", "TargetIceKg", 1000000, minFarmIce, 1000000);
        if (fIce == 10000) fIce = 1000000;
        cfg.Set("Irrigation", "LowIceKg", irrigationLow); cfg.Set("Irrigation", "CriticalIceKg", irrigationCritical); cfg.Set("Irrigation", "TargetIceKg", fIce);
        bottleOn = cfg.Get("Bottles", "Refill").ToBoolean(true); bottleInterval = Number("Bottles", "CycleSeconds", 120, 10, 3600);
        cfg.Set("Bottles", "Refill", bottleOn); cfg.Set("Bottles", "CycleSeconds", bottleInterval);
        string order=cfg.Get("MAS", "OrePriority").ToString(string.Join(",", oreOrderDefault));
        oreOrder=order.Split(',');
        if (oreOrder.Length > 30) throw new Exception("OrePriority: maks. 30 rud");
        if (OreRank(MyItemType.MakeOre("Scrap"))==oreOrder.Length) oreOrder=(order+",Scrap").Split(',');
        foreach (var r in recipes) r.Target = 0;
        cfgKeys.Clear(); cfg.GetKeys("Targets", cfgKeys);
        foreach (var k in cfgKeys)
        {
            // Migrate old generated goals; these are not normal assembler products.
            if (ExcludedTarget(k.Name)) { cfg.Delete("Targets", k.Name); continue; }
            Recipe r;
            if (!recipeByItem.TryGetValue(k.Name,out r)) throw new Exception("Nieznany cel: " + k.Name);
            r.Target = Number("Targets", k.Name, 0, 0, 1000000);
        }
        // Optional manual stock goals, display only. Do not infer recipe cost:
        // assembler efficiency and server multipliers differ between worlds.
        ingotTargets.Clear(); oreTargets.Clear();
        cfgKeys.Clear(); cfg.GetKeys("IngotTargets", cfgKeys);
        foreach (var k in cfgKeys) ingotTargets[k.Name] = Number("IngotTargets", k.Name, 0, 0, 1000000000);
        cfgKeys.Clear(); cfg.GetKeys("OreTargets", cfgKeys);
        foreach (var k in cfgKeys) oreTargets[k.Name] = Number("OreTargets", k.Name, 0, 0, 1000000000);
        cfg.Delete("MAS", "UraniumPerReactor");
        cfg.Set("MAS", "UraniumSmallReactor", uraniumSmall); cfg.Set("MAS", "UraniumLargeReactor", uraniumLarge); cfg.Set("MAS", "ReactorCheckSeconds", reactorInterval);
        if (Me.CustomData!=original) throw new Exception("ZMIANA W TRAKCIE ODCZYTU");
        configSeen=cfg.ToString(); if (configSeen!=original) Me.CustomData=configSeen;
        UpdateGoals();
        configOk = true; configError = ""; titleSeen.Clear(); titleErrors.Clear(); nextReactor = 0; reactorPos = 0;
    }
    catch (Exception e) { configSeen = Me.CustomData; configError = "CUSTOM DATA: " + e.Message; active = false; }
}
// Explicit recovery command only. Never write a preset on startup or refresh.
const string stationPreset="[MAS]\nSort=true\nProduction=true\nRefinery=true\nGas=true\nAlarm=false\nGasLow=0.50\nGasHigh=0.98\nIcePerGenerator=10000\nFillGeneratorsToMax=true\nSyncNewLCD=true\nUraniumSmallReactor=100\nOrePerRefinery=50000\nProductionBatch=50\nOrePriority=Stone,Iron,Uranium,Silver,Gold,Platinum,Magnesium,Nickel,Cobalt,Silicon\nUraniumLargeReactor=500\nReactorCheckSeconds=120\nAutoStart=true\nFoodProduction=true\nDisassembleExcess=true\nRecycleBatch=50\n\n[Alarm]\nHoldSeconds=3\nMaxDistance=10000\n\n[Targets]\nSteelPlate=1000\nConstruction=500\nInteriorPlate=500\nMotor=500\nComputer=300\nSmallTube=200\nLargeTube=200\nMetalGrid=300\nDisplay=200\nBulletproofGlass=200\nPowerCell=100\nGirder=200\nReactor=50\nSolarCell=100\nRadioCommunication=50\nDetector=50\nMealPack_KelpCrisp=70\nCanvas=0\nExplosives=50\nGravityGenerator=100\nMedical=50\nInsectMeatCooked=0\nMammalMeatCooked=0\nMealPack_Burrito=0\nMealPack_Chili=0\nMealPack_Curry=0\nMealPack_Dumplings=0\nMealPack_Flatbread=0\nMealPack_FrontierStew=0\nMealPack_FruitBar=0\nMealPack_FruitPastry=0\nMealPack_GardenSlaw=0\nMealPack_GreenPellets=0\nMealPack_Lasagna=0\nMealPack_Ramen=0\nMealPack_RedPellets=0\nMealPack_SearedSabiroid=0\nMealPack_Spaghetti=0\nMealPack_SteakDinner=0\nMealPack_VeggieBurger=0\nSuperconductor=200\nThrust=100\nAntiPersonnelTurret_Mag=0\nLargeCalibreAmmo=300\nMediumCalibreAmmo=600\nAutocannonClip=0\nFireworksBoxBlue=0\nFireworksBoxGreen=0\nFireworksBoxPink=0\nFireworksBoxRainbow=0\nFireworksBoxRed=0\nFireworksBoxYellow=0\nFlareBox=0\nFlareClip=0\nNATO_25x184mm=300\nAutomaticRifleGun_Mag_20rd=0\nUltimateAutomaticRifleGun_Mag_30rd=50\nRapidFireAutomaticRifleGun_Mag_50rd=0\nPreciseAutomaticRifleGun_Mag_5rd=0\nLargeRailgunAmmo=0\nSmallRailgunAmmo=0\nMissile200mm=0\nMissile200mmHoming=0\nSemiAutoPistolMagazine=0\nElitePistolMagazine=0\nFullAutoPistolMagazine=0\nTorpedo=0\nTorpedo_Heavy=0\nTorpedo_Piercing=0\nTorpedo_Seeking=0\n\n[Screens]\nCockpit0=LOT\nCockpit1=ENERGIA\nCockpit2=GAZY\nCockpit3=JEDZENIE\nCockpit4=PRODUKCJA\n\n[Irrigation]\nLowIceKg=10000\nCriticalIceKg=5000\nTargetIceKg=1000000\n\n[Bottles]\nRefill=true\nCycleSeconds=120\n";
void UpdateGoals()
{
    demStage=0; moreRecycle=false;
    makeDone=false; goals.Clear();
    foreach (var r in recipes) if (r.Target>0) goals.Add(r);
}
bool ExcludedTarget(string key)
{
    string sub = key.Substring(key.IndexOf('/') + 1);
    return sub.StartsWith("Prototech", IgnoreCase) || sub.IndexOf("Plushie", IgnoreCase) >= 0 || sub.Equals("ZoneChip", IgnoreCase);
}
void AddRecipe(string key, string blueprint, double yield, int bank, string label, string ingredients)
{
    var r = new Recipe { Key = key, Name = key.Substring(key.IndexOf('/') + 1), Blueprint = blueprint, Yield = yield, Bank = bank, Label = label,
        Id = MyDefinitionId.Parse("MyObjectBuilder_BlueprintDefinition/" + blueprint) };
    foreach (string part in ingredients.Split('|'))
    {
        string[] pair = part.Split('=');
        r.Ingredients.Add(new Ingredient { Type = MyItemType.Parse(CatalogKey(pair[0])), Amount = double.Parse(pair[1], Invariant) });
    }
    recipes.Add(r); recipeByItem[key] = recipeByItem[r.Name] = r; recipeByBlueprint[blueprint] = r;
}
int CargoCategory(IMyTerminalBlock b)
{
    if (EmptyCargo(b)) return -3;
    int category = -1;
    string label=(b.CustomName??"").Trim();
    for (int i=0;i<categories.Length;i++)
    {
        string t=categories[i];
        if (label.IndexOf("[MAS "+t+"]",IgnoreCase)<0 && label.IndexOf("[MAS]"+t,IgnoreCase)<0 &&
            label.IndexOf("[MAS] "+t,IgnoreCase)<0 && !label.Equals("MAS "+t,IgnoreCase) &&
            !label.EndsWith(".MAS "+t,IgnoreCase)) continue;
        if (category!=-1) return -2;
        category=i;
    }
    if (category==-1 && (Has(b,"[MAS IN]") || Has(b,"[MAS]IN") || Has(b,"[MAS] IN"))) return -4;
    if (category==-1 && Has(b,"[MAS]")) return -2;
    return category;
}
int Category(MyItemType type)
{
    string t = type.TypeId;
    if (t == "MyObjectBuilder_Ore") return type.SubtypeId == "Ice" ? 4 : 0;
    if (t == "MyObjectBuilder_Ingot") return type.SubtypeId=="Scrap"?0:1;
    if (t == "MyObjectBuilder_Component") return 2;
    if (t == "MyObjectBuilder_SeedItem") return 6;
    if (foodTypes.Contains(type.ToString()) || t == "MyObjectBuilder_OxygenContainerObject" || t == "MyObjectBuilder_GasContainerObject") return 3;
    return 5;
}
void BeginScan()
{
    isolated=true; editPanels=false;
    namePass=active && configOk && !restore.ContainsKey("MAS","M");
    if (jumpSamples.Count>drives.Count+8) jumpSamples.Clear();
    drives.Clear(); jumpScreen=false; jumpPos=0; nextJump=0;
    powerIndex=0; nextPower=0; sortPos=0; moreRecycle=false; report="";
    rename.Clear(); blocks.Clear(); GridTerminalSystem.GetBlocksOfType(blocks);
    routeSource=null; outputs.Clear(); scanning.Clear(); sources.Clear(); foreach (var list in bins) list.Clear();
    irrigation.Clear();
    slots.Clear(); cargo.Clear(); assemblers.Clear(); refineries.Clear(); generators.Clear(); tanks.Clear(); batteries.Clear(); reactors.Clear(); power.Clear(); farms.Clear(); screens.Clear(); detectors.Clear(); lights.Clear();
    cockpits.Clear(); flightControllers.Clear(); flightThrusters.Clear(); cockpitStatus = "SKAN";
    workAfterScan = blockPos = 0; ambiguousCargo = 0; discovering = true; counting = false;
}
void DiscoverStep()
{
    int done = 0;
    int take=Cap(14);
    while (blockPos < blocks.Count && done++ < take && Budget())
    {
        IMyTerminalBlock b = blocks[blockPos++];
        if (!Own(b)) { isolated=false; continue; }
        if (b is IMyMechanicalConnectionBlock) isolated=false;
        var port=b as IMyShipConnector;
        if (port!=null && !ports.Contains(port)) ports.Add(port);
        if (Own(b) && !Has(b, IgnoreTag) && b.BlockDefinition.SubtypeId == "IrrigationSystem") irrigation.Add(b);
        if (!Usable(b)) continue;
        if (namePass && b.CustomName.StartsWith("S.",Exact)) rename.Enqueue(b);
        var a = b as IMyAssembler; if (a != null) { assemblers.Add(a); FeedAsm(a); }
        var r = b as IMyRefinery; if (r != null) refineries.Add(r);
        var g = b as IMyGasGenerator;
        if (g != null && b.BlockDefinition.SubtypeId != "IrrigationSystem") generators.Add(g);
        if (active && g != null && g.HasPlayerAccess(Me.OwnerId) && g.UseConveyorSystem) { Remember(g); g.UseConveyorSystem = false; }
        var t = b as IMyGasTank; if (t != null) tanks.Add(t);
        var jd=b as IMyJumpDrive; if (jd!=null && jd.HasPlayerAccess(Me.OwnerId)) drives.Add(jd);
        var bat = b as IMyBatteryBlock; if (bat != null) batteries.Add(bat);
        var re = b as IMyReactor; if (re != null) reactors.Add(re);
        var pp = b as IMyPowerProducer; if (pp != null && bat == null) power.Add(pp);
        var fc = b as IMyShipController; if (fc != null) flightControllers.Add(fc);
        var ft = b as IMyThrust; if (ft != null) flightThrusters.Add(ft);
        if (b is IMySensorBlock || b is IMyLargeTurretBase || b is IMyTurretControlBlock) detectors.Add(b);
        var l = b as IMyLightingBlock; if (l != null && Has(b, AlarmTag)) lights.Add(l);
        if (b.Components != null)
        {
            IMySolarFoodGenerator algae; IMyFarmPlotLogic plot;
            b.Components.TryGet<IMySolarFoodGenerator>(out algae); b.Components.TryGet<IMyFarmPlotLogic>(out plot);
            if (algae != null || plot != null) farms.Add(new Farm { Block = b, Algae = algae, Plot = plot });
        }
        bool isCargo = b is IMyCargoContainer;
        bool algaeOutput = b.BlockDefinition.SubtypeId == "LargeBlockAlgaeFarm" || b.BlockDefinition.SubtypeId == "LargeBlockAlgaeFarmReskin" ||
            (farms.Count > 0 && farms[farms.Count - 1].Block == b && farms[farms.Count - 1].Algae != null);
        int cat = isCargo ? CargoCategory(b) : -1;
        if (cat == -2) { ambiguousCargo++; continue; }
        for (int i = 0; i < b.InventoryCount; i++)
        {
            var inv = b.GetInventory(i); if (inv == null) continue;
            // The product side can change between scans. Check the actual inventory at transfer time.
            var s = new Slot { Block = b, Inv = inv, Index = i, Category = cat, Label = isCargo ? b.CustomName : null, Algae = algaeOutput,
                Source = isCargo || a != null || (r != null && inv == r.OutputInventory) || algaeOutput || b is IMyCollector || b is IMyShipConnector };
            // EMPTY and IN are always source-only. Never mix them into spare storage.
            slots.Add(s); if (isCargo && i == 0 && Usable(b)) cargo.Add(s);
            if (isCargo && i==0 && cat>=0) bins[cat].Add(s);
            else if (isCargo && i==0 && cat==-1) bins[7].Add(s);
        }
        var provider = b as IMyTextSurfaceProvider;
        var panel = b as IMyTextPanel;
        if (provider == null && panel == null) continue;
        if (b.EntityId == Me.EntityId && provider != null && provider.SurfaceCount > 0)
        {
            for(int j=0;j<2&&j<provider.SurfaceCount;j++){
                var surface=provider.GetSurface(j);
                if(surface!=null)screens.Add(new Screen { Block=b, Surface=surface, View=9, Index=j });
            }
            continue;
        }
        if(b is IMyProgrammableBlock)continue;
        if (serviceScreens && provider != null && provider.SurfaceCount > 0)
        {
            bool medical = b is IMyMedicalRoom || b.BlockDefinition.SubtypeId.IndexOf("RefillStation", IgnoreCase) >= 0;
            bool kitchen = b.BlockDefinition.SubtypeId == "FoodProcessor";
            if (medical || kitchen)
            {
                screens.Add(new Screen { Block = b, Surface = provider.GetSurface(0), View = medical ? 7 : 8, Index = 0 });
                continue; // Main screen only; decorative keyboard and other screens remain unchanged.
            }
        }
        var cockpit = b as IMyCockpit;
        if (cockpit != null && provider != null && provider.SurfaceCount > 0)
        {
            cockpits.Add(cockpit); // Select after discovery, so block enumeration order cannot choose the pilot.
            continue;
        }
        string label = (b.CustomName ?? "").ToUpperInvariant();
        int marker = label.IndexOf("[MAS]");
        int view = marker < 0 ? -1 : ViewId(label.Substring(marker + 5).Trim());
        if (panel!=null && TargetBank(view)>=0) editPanels=true;
        if (view >= 0 && (panel != null || provider.SurfaceCount > 0))
            screens.Add(new Screen { Block = b, Surface = panel != null ? (IMyTextSurface)panel : provider.GetSurface(0), View = view, Index = 0 });
    }
    if (blockPos < blocks.Count) return;
    SelectCockpitScreens();
    nativeOnly=isolated && PortSafe();
    for(int i=0;i<screens.Count && i<visible.Count;i++)
    {
        var s=screens[i]; var old=visible[i];
        if(old.Surface==s.Surface && old.View==s.View) { s.Last=old.Last; s.Stamp=old.Stamp; s.SyncAt=old.SyncAt; s.Pad=old.Pad; }
    }
    visible.Clear(); visible.AddRange(screens);
    discovering = false; nextScan = now + 60; nFarm = 0; farmNeeds=irrigation.Count>0;
    BeginCount();
    if (!iconsLoaded && screens.Count>0 && Usable(screens[0].Block))
    {
        var names=new List<string>(); screens[0].Surface.GetSprites(names);
        spriteNames=new HashSet<string>(names); iconsLoaded=names.Count>0;
    }
}
void SelectCockpitScreens()
{
    int tagged = 0;
    foreach (var c in cockpits) if (Usable(c) && Has(c, "[MAS] KOKPIT")) { AddCockpitScreens(c); tagged++; }
    if (tagged > 0) { cockpitStatus = "[MAS] KOKPIT x" + tagged; return; }
    if (!autoCockpit) { cockpitStatus = "AUTO WYBOR WYLACZONY"; return; }
    // Main cockpit, occupied cockpit, unique OpenCockpitLarge, then sole cockpit.
    // Never set control/main-cockpit flags or look outside the PB grid.
    for (int preference = 0; preference < 4; preference++)
    {
        IMyCockpit chosen = null; int count = 0;
        foreach (var c in cockpits) if (Usable(c) &&
            (preference == 0 ? c.IsMainCockpit : preference == 1 ? c.IsUnderControl : preference == 2 ? c.BlockDefinition.SubtypeId == "OpenCockpitLarge" : true))
        { chosen = c; count++; }
        if (count != 1) continue;
        AddCockpitScreens(chosen); cockpitStatus = chosen.CustomName + " / " + chosen.SurfaceCount + " ekranow"; return;
    }
    cockpitStatus = cockpits.Count == 0 ? "NIE WYKRYTO NA GRIDZIE PB" : "KILKA FOTELI - wybierz [MAS] KOKPIT";
}
void AddCockpitScreens(IMyCockpit cockpit)
{
    for (int i = 0; i < cockpit.SurfaceCount && i < 16; i++)
    {
        string fallback = i == 0 ? "LOT" : i == 1 ? "ENERGIA" : i == 2 ? "GAZY" : i == 3 ? "JEDZENIE" : "PRODUKCJA";
        string setting=cfg.Get("Screens", "Cockpit" + i).ToString(fallback).Trim().ToUpperInvariant();
        int view=setting=="JUMP" || setting=="JUMP DRIVE" ? 20 : ViewId(setting);
        // Legacy cockpit ENERGIA becomes jump telemetry. Standalone ENERGIA is unchanged.
        if (view==0 || view==20) { view=20; jumpScreen=true; }
        if (view >= 0) screens.Add(new Screen { Block = cockpit, Surface = cockpit.GetSurface(i), View = view, Index = i, Cockpit = true });
    }
}
int ViewId(string name)
{
    if (name == "FARMA" || name == "WODA" || name == "IRRIGATION") return 19;
    name = name.Trim().ToUpperInvariant();
    if (name == "LOT" || name == "FLIGHT") return 14;
    if (name == "OVERVIEW") return 6; if (name == "ZAPASY") return 7; if (name == "FOODCOUNT") return 8; if (name == "SLONCE") return 10;
    if (name == "KOMPONENTY L" || name == "COMPONENTS L") return 11;
    if (name == "KOMPONENTY R" || name == "COMPONENTS R") return 12;
    if (name == "KUCHNIA" || name == "FOOD PRODUCTION") return 13;
    if (name == "WYPOSAZENIE" || name == "NARZEDZIA" || name == "TOOLS") return 15;
    if (name == "BRON" || name == "WEAPONS") return 16;
    if (name == "AMMO L" || name == "AMUNICJA L") return 17;
    if (name == "AMMO R" || name == "AMUNICJA R") return 18;
    if (name == "WLEWKI" || name == "INGOT") return 3;
    for (int i = 0; i < views.Length; i++) if (views[i] == name) return i;
    return -1;
}
void BuildBanks()
{
    foreach (var r in recipes) if (r.Bank >= 0) banks[r.Bank].Add(r);
    foreach (var list in banks) list.Sort((a, b) => string.Compare(a.Name, b.Name, Exact));
    for (int i = 3; i < banks.Length; i++) banks[i].Sort((a, b) => string.Compare(TargetLabel(a), TargetLabel(b), Exact));
    foreach (int i in new int[] { 0, 5 })
    {
        int half = (banks[i].Count + 1) / 2;
        banks[i + 1].AddRange(banks[i].GetRange(half, banks[i].Count - half));
        banks[i].RemoveRange(half, banks[i].Count - half);
    }
}
int TargetBank(int view) { return view >= 15 && view <= 18 ? view - 12 : view >= 11 && view <= 13 ? view - 11 : -1; }
string TargetName(Recipe r) { return r.Name.Replace("MealPack_", ""); }
string TitleTemplate(int bank)
{
    var b = new StringBuilder();
    if (bank == 0) b.Append("Production=").Append(productionOn ? "true" : "false").Append(";DisassembleExcess=").Append(disassembleExcess ? "true" : "false").Append(';');
    if (bank == 2) b.Append("FoodProduction=").Append(foodOn ? "true" : "false").Append(';');
    foreach (var r in banks[bank]) b.Append(TargetName(r)).Append('=').Append(r.Target.ToString("0", Invariant)).Append(';');
    return b.ToString().Replace(";", "\n");
}
void WritePanelList(IMyTextPanel panel, int bank, string id)
{
    string text = TitleTemplate(bank);
    if (panel.WriteText(text, false))
    {
        titleSeen[panel.EntityId] = ListText(text); cfg.Set("LCDText", id, titleSeen[panel.EntityId]);
        panel.WritePublicTitle(bankNames[bank], false);
        configSeen=cfg.ToString(); if (configSeen!=Me.CustomData) Me.CustomData=configSeen;
    }
    else titleSeen.Remove(panel.EntityId);
}
string ListText(string text) { return (text ?? "").Replace("\r\n", "\n").Trim(); }
bool ReadPanelTitle()
{
    nextTitle=now+(avg>.20?.8:.49);
    if (screens.Count == 0 || Me.CustomData!=configSeen) return false;
    // One bank owner per view (lowest entity id); extra displays are mirrors.
    for (int n = 0; n < screens.Count; n++)
    {
        var s = screens[titlePos++ % screens.Count]; var panel = s.Block as IMyTextPanel;
        if (TargetBank(s.View) < 0 || panel == null || !Usable(panel) || !panel.HasPlayerAccess(Me.OwnerId)) continue;
        bool mirror = false;
        foreach (var other in screens) if (other.View == s.View && other.Block is IMyTextPanel && Usable(other.Block) && other.Block.EntityId < panel.EntityId) mirror = true;
        if (mirror) continue;
        string title = ListText(panel.GetText()), seen;
        if (syncLCD && !titleSeen.ContainsKey(panel.EntityId) && !cfg.ContainsKey("LCDText",panel.EntityId.ToString()))
        { WritePanelList(panel,TargetBank(s.View),panel.EntityId.ToString()); return true; }
        if (titleSeen.TryGetValue(panel.EntityId, out seen) && title == seen) return false;
        titleSeen[panel.EntityId] = title;
        int bank = TargetBank(s.View); string id = panel.EntityId.ToString();
        string saved = ListText(cfg.Get("LCDText", id).ToString());
        string legacy = panel.GetPublicTitle() ?? "";
        if (string.IsNullOrWhiteSpace(title) && !cfg.ContainsKey("LCDText", id) && legacy.Contains("=") && legacy != cfg.Get("LCDTitles", id).ToString()) title = legacy;
        if (string.IsNullOrWhiteSpace(title) || (saved.Length > 0 && saved == title))
        {
            WritePanelList(panel, bank, id);
            return true;
        }
        try
        {
            var values = new Dictionary<Recipe, double>(); var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            bool prod = productionOn, food = foodOn, recycle = disassembleExcess;
            foreach (string part in title.Replace('\n', ';').Split(';'))
            {
                if (part.Trim().Length == 0) continue;
                var pair = part.Split('='); if (pair.Length != 2) throw new Exception("uzyj Nazwa=ilosc;");
                string key = pair[0].Trim(), raw = pair[1].Trim();
                if (bank < 2 && ExcludedTarget(key)) continue;
                if (!keys.Add(key)) throw new Exception("powtorzone: " + key);
                if (bank == 0 && (key.Equals("Production", IgnoreCase) || key.Equals("DisassembleExcess", IgnoreCase)) || bank == 2 && key.Equals("FoodProduction", IgnoreCase))
                {
                    bool value; if (!bool.TryParse(raw, out value)) throw new Exception(key + "=true/false");
                    if (key.Equals("Production", IgnoreCase)) prod = value;
                    else if (bank == 2) food = value; else recycle = value;
                    continue;
                }
                Recipe found = null;
                foreach (var r in banks[bank]) if (r.Name.Equals(key, IgnoreCase) || TargetName(r).Equals(key, IgnoreCase)) { found = r; break; }
                // L/R was repartitioned after removing loot; import a pending old edit once.
                if (found == null && bank < 2) foreach (var r in recipes) if (r.Bank == 0 && r.Name.Equals(key, IgnoreCase)) { found = r; break; }
                double amount;
                if (found == null) throw new Exception("nieznana nazwa: " + key);
                if (!double.TryParse(raw, System.Globalization.NumberStyles.Integer, Invariant, out amount) || amount < 0 || amount > 1000000) throw new Exception(key + ": 0..1000000");
                if (values.ContainsKey(found)) throw new Exception("powtorzony cel: " + key);
                values[found] = amount;
            }
            if (keys.Count == 0) throw new Exception("pusta lista");
            // Validate everything before committing. Empty/omitted rows keep their goals.
            foreach (var kv in values) { kv.Key.Target = kv.Value; cfg.Set("Targets", kv.Key.Name, kv.Value); cfg.Delete("Targets", kv.Key.Key); }
            UpdateGoals();
            if (!counting && active)
            {
                if (now-lastStock>1) nextCount=0;
                else makeBurst=Math.Min(12,assemblers.Count);
            }
            productionOn = prod; foodOn = food; disassembleExcess = recycle;
            cfg.Set("MAS", "Production", prod); cfg.Set("MAS", "FoodProduction", food); cfg.Set("MAS", "DisassembleExcess", recycle);
            WritePanelList(panel, bank, id);
            if (!titleSeen.ContainsKey(panel.EntityId)) Me.CustomData = configSeen = cfg.ToString();
            titleErrors.Remove(panel.EntityId); message = "CELE Z LCD ZAPISANE";
        }
        catch (Exception e) { titleErrors[panel.EntityId] = e.Message; message = "LISTA LCD: " + e.Message; }
        return true;
    }
    return false;
}
void BeginCount()
{
    demStage=0; moreRecycle=checkModes=false; countWorkers=0; minWork=workAfterScan+2;
    nextCount=now+1;
    // Reuse item source lists. Classify cargo only once per scheduled sort pass.
    foreach (var list in scanning.Values) list.Clear();
    sortScan=active && sortOn && cargo.Count>0 && sortPos>=outputs.Count && now-lastSort>=(avg>.20?30:10);
    if (sortScan) { sortStart=now; outputs.Clear(); sortPos=0; routeSource=null; }
    cargoParts.Clear();
    iceGens=iceCargo=0;
    needGas=false;
    countStock.Clear(); countPending.Clear(); countDismantling.Clear(); countItems.Clear(); queuePos = slotPos = itemPos = 0;
    counting = true; countCargoUsed = countCargoMax = countEmptyItems = 0;
}
void SwapCounts(ref Dictionary<string, double> a, ref Dictionary<string, double> b) { var old = a; a = b; b = old; }
void CountStep()
{
    int work = 0;
    while (queuePos < assemblers.Count && work++ < 4 && Budget())
    {
        var a = assemblers[queuePos++]; if (!Usable(a)) continue;
        queue.Clear(); if (!a.IsQueueEmpty) a.GetQueue(queue);
        if (Worker(a))
        {
            countWorkers++;
            if (a.Mode==MyAssemblerMode.Disassembly || a.CooperativeMode || a.Repeating ||
                restore.ContainsKey(a.EntityId.ToString(),"Recycle")) checkModes=true;
        }
        // Credit loaded material only against its own reservation. Unrelated
        // output stock must never create a surplus in the mother's cargo.
        Recipe head;
        if (queue.Count>0 && a.Mode==MyAssemblerMode.Disassembly && recipeByBlueprint.TryGetValue(queue[0].BlueprintId.SubtypeName,out head) && head.Bank==0)
            Add(cargoParts,head.Key,Math.Min((double)queue[0].Amount*head.Yield,(double)a.OutputInventory.GetItemAmount(MyItemType.Parse(head.Key))));
        foreach (var q in queue) { Recipe r; if (recipeByBlueprint.TryGetValue(q.BlueprintId.SubtypeName, out r)) Add(a.Mode == MyAssemblerMode.Assembly ? countPending : countDismantling, r.Key, a.Repeating ? 1000000000 : (double)q.Amount * r.Yield); }
        string reservedKey; double reservedAmount, reservedUntil; bool reservedVisible = false;
        if (a.Mode == MyAssemblerMode.Disassembly && rKey.TryGetValue(a.EntityId, out reservedKey))
        {
            foreach (var q in queue) { Recipe r; if (recipeByBlueprint.TryGetValue(q.BlueprintId.SubtypeName, out r) && r.Key == reservedKey) { reservedVisible = true; break; } }
            if (reservedVisible) { rKey.Remove(a.EntityId); ra.Remove(a.EntityId); }
            else if (ra.TryGetValue(a.EntityId, out reservedAmount) && rUntil.TryGetValue(a.EntityId, out reservedUntil) && now <= reservedUntil) Add(countDismantling, reservedKey, reservedAmount);
            else { rKey.Remove(a.EntityId); ra.Remove(a.EntityId); }
        }
        if (a.Mode == MyAssemblerMode.Disassembly)
            foreach (var entry in restore.Get(a.EntityId.ToString(), "Paused").ToString().Split(';'))
            {
                var p = entry.Split('='); Recipe r; double n;
                if (p.Length == 2 && recipeByBlueprint.TryGetValue(p[0], out r) && double.TryParse(p[1], System.Globalization.NumberStyles.Float, Invariant, out n)) Add(countPending, r.Key, restore.Get(a.EntityId.ToString(), "AssemblerRepeating").ToBoolean() ? 1000000000 : n * r.Yield);
            }
    }
    if (queuePos < assemblers.Count) return;
    work = 0;
    int reads=Cap(12), units=Cap(30);
    while (slotPos < slots.Count && work++ < units && Budget())
    {
        var s = slots[slotPos];
        if (!Usable(s.Block)) { slotPos++; itemPos = 0; countItems.Clear(); continue; }
        if (itemPos == 0 && countItems.Count == 0)
        {
            if (s.Inv.ItemCount>0)
            {
                if (reads--<=0) return;
                s.Inv.GetItems(countItems);
            }
            if (gasOn && s.Block is IMyGasGenerator && Manage(s.Block) && s.Index==0 &&
                (double)(s.Inv.MaxVolume-s.Inv.CurrentVolume)>.00001 && (maxGas || (double)s.Inv.GetItemAmount(MyItemType.MakeOre("Ice"))<iceTarget)) needGas=true;
            if (s.Block is IMyCargoContainer && s.Index == 0) { countCargoUsed += (double)s.Inv.CurrentVolume * 1000; countCargoMax += (double)s.Inv.MaxVolume * 1000; }
        }
        if (itemPos < countItems.Count)
        {
            var it = countItems[itemPos++]; string key = it.Type.ToString();
            Add(countStock, key, (double)it.Amount);
            // One entry per non-empty eligible source, starting at its first misplaced stack.
            if (sortScan && s.Source && (outputs.Count==0 || outputs[outputs.Count-1]!=s) &&
                (s.Block is IMyCargoContainer ? LiveTag(s)!=Category(it.Type) : itemPos==1 && SourceAllowed(s)))
            { s.Cursor=itemPos-1; outputs.Add(s); }
            // A connector only supplies the sorter. Wait for a confirmed cargo
            // snapshot before considering its items for dismantling.
            if (it.Type.TypeId=="MyObjectBuilder_Component" && s.Block is IMyCargoContainer && s.Block.HasPlayerAccess(Me.OwnerId))
                Add(cargoParts,key,(double)it.Amount);
            if (EmptyCargo(s.Block)) countEmptyItems += (double)it.Amount;
            if (s.Block is IMyGasGenerator && key=="MyObjectBuilder_Ore/Ice" && Manage(s.Block)) iceGens+=(double)it.Amount;
            if (s.Block is IMyCargoContainer || s.Block is IMyCollector || (s.Block is IMyRefinery && s.Source))
            {
                List<Slot> list;
                if (s.Category==4 && key=="MyObjectBuilder_Ore/Ice" && s.Block.HasPlayerAccess(Me.OwnerId)) iceCargo+=(double)it.Amount;
                if (!scanning.TryGetValue(key, out list)) scanning[key] = list = new List<Slot>();
                if (list.Count == 0 || list[list.Count-1] != s) list.Add(s);
            }
        }
        else { slotPos++; itemPos = 0; countItems.Clear(); }
    }
    if (slotPos < slots.Count || inMain && (work>8 || !Budget())) return;
    var oldSources = sources; sources = scanning; scanning = oldSources;
    SwapCounts(ref stock, ref countStock); SwapCounts(ref pending, ref countPending); SwapCounts(ref dismantling, ref countDismantling);
    cargoUsed = countCargoUsed; cargoMax = countCargoMax; emptyItems = countEmptyItems;
    nFarm=0; farmNeeds=irrigation.Count>0;
    if (sortScan) lastSort=sortStart;
    makeDone=false; makeBurst=Math.Min(12,assemblers.Count);
    counting = false; lastStock = now; nextCount=Math.Max(nextCount,now+(avg>.20?1.5:.66)); BuildRows();
}
void BuildRows()
{
    foreach (var list in rows) list.Clear(); edibleCount = 0; foodRows.Clear();
    foreach (var kv in stock)
    {
        // All other views use stock directly. Allocate only rows the HUD will draw.
        int c=kv.Key.StartsWith("MyObjectBuilder_Ore/",Exact)?0:kv.Key.StartsWith("MyObjectBuilder_Ingot/",Exact)?1:-1;
        if (c>=0) rows[c].Add(new Row { Key = kv.Key, Name = kv.Key.Substring(kv.Key.IndexOf('/')+1), Amount = kv.Value });
        else if (edibleTypes.Contains(kv.Key) && kv.Value > 0)
        {
            Recipe r; recipeByItem.TryGetValue(kv.Key,out r);
            edibleCount += kv.Value; foodRows.Add(new Row { Key = kv.Key, Name = r == null ? Short(MyItemType.Parse(kv.Key).SubtypeId) : TargetLabel(r), Amount = kv.Value });
        }
    }
    // Include missing standard materials: a zero reserve must remain visible.
    for (int c = 0; c < 2; c++)
    {
        foreach (string sub in oreOrderDefault)
        {
            string key = "MyObjectBuilder_" + (c == 0 ? "Ore/" : "Ingot/") + sub;
            if (!stock.ContainsKey(key)) rows[c].Add(new Row { Key = key, Name = sub });
        }
    }
    if (!stock.ContainsKey("MyObjectBuilder_Ore/Ice")) rows[0].Add(new Row { Key = "MyObjectBuilder_Ore/Ice", Name = "Ice" });
    foreach (var list in rows) list.Sort((a, b) => string.Compare(a.Name, b.Name, Exact));
    foodRows.Sort((a, b) => string.Compare(a.Name, b.Name, Exact));
}
bool SourceAllowed(Slot s)
{
    if (!s.Source || !BottleAccess(s.Block)) return false;
    if (s.Block is IMyShipConnector) return true;
    var a = s.Block as IMyAssembler;
    if (a != null) return a.Mode == MyAssemblerMode.Disassembly ? s.Inv == a.InputInventory :
        s.Inv == a.OutputInventory && restore.Get(a.EntityId.ToString(), "Recycle").ToInt32() == 0;
    var r = s.Block as IMyRefinery;
    if (r != null) return s.Inv == r.OutputInventory || SupplyRefinery(r, s.Inv);
    if (s.Algae) return true;
    if (s.Block is IMyCargoContainer) return LiveTag(s)!=-2;
    return !(s.Block is IMyGasGenerator) && Manage(s.Block);
}
void SortStep()
{
    if (sortPos>=outputs.Count || cargo.Count==0) return;
    int startMoves = moves, probes=Cap(12), removed=0, limit=Cap(4);
    Slot reading=null;
    for (int check = 0; check < 14 && moves - startMoves < limit && sortPos < outputs.Count && Budget(); check++)
    {
        var src=outputs[sortPos];
        if (reading!=src)
        {
            removed=0; moveItems.Clear();
            if (SourceAllowed(src)) src.Inv.GetItems(moveItems);
            reading=src;
        }
        if (src.Cursor+removed>=moveItems.Count)
        {
            sortPos++; src.Cursor=0; routeSource=null; continue;
        }
        var item = moveItems[src.Cursor+removed]; int category = Category(item.Type);
        // A waiting appliance must not strand misplaced ice inside Seed, Comp, etc.
        // Leave inbound ice for direct feed. Named bins with the wrong contents
        // can always be cleaned up via Ice, which is itself a supply source.
        if (category==4 && (farmNeeds || needGas) && !(src.Block is IMyShipConnector) && (!(src.Block is IMyCargoContainer) || LiveTag(src)<0)) { src.Cursor++; continue; }
        if (src.Algae && item.Type.ToString() != "MyObjectBuilder_PhysicalObject/Algae") { src.Cursor++; continue; }
        if (src.Block is IMyCargoContainer && LiveTag(src) == category) { src.Cursor++; continue; }
        // Continue a long list on the next slice. Only proven lack of space
        // permits overflow. Do not treat denied or rejected moves as full bins.
        if (routeSource!=src || routeItem!=item.ItemId)
        {
            routeSource=src; routeItem=item.ItemId; routeBin=category;
            routeIndex=routeFull=0; routeStart=destinationPos;
        }
        bool moved=false;
        while(true)
        {
            var targets=bins[routeBin];
            if (routeIndex>=targets.Count)
            {
                if (routeBin==7 || routeFull!=1 || src.Block is IMyCargoContainer && LiveTag(src)==-1) break;
                routeBin=7; routeIndex=0; continue;
            }
            if (probes--<=0 || !Budget()) return;
            int index=(routeStart+routeIndex++)%targets.Count;
            var dst=targets[index];
            if (dst.Inv==src.Inv || !Usable(dst.Block) || LiveTag(dst)!=(routeBin==7?-1:category)) continue;
            destinationPos=index+1;
            if (Move(src,dst,item,(double)item.Amount,routeBin==7))
            {
                // Transfers use ItemId. Reuse this snapshot after a whole stack,
                // but reload a split stack before forwarding the remainder.
                moved=true; if (transferState==3) removed++; else reading=null; break;
            }
            routeFull=Math.Max(routeFull,transferState);
        }
        routeSource=null;
        // Removing a stack shifts the next one into its index. Do not skip it.
        if (!moved) { src.Cursor++; if (EmptyCargo(src.Block)) message = "EMPTY: BRAK MIEJSCA / TAGU / CONVEYORA"; }
    }
}
bool Move(Slot src, Slot dst, MyInventoryItem item, double wanted, bool overflow=false)
{
    transferState=0;
    if (!BottleAccess(dst.Block) || dst.Block is IMyShipConnector || src.Inv == dst.Inv || wanted <= 0) return false;
    if (src.Block is IMyShipConnector && !(dst.Block is IMyCargoContainer)) return false;
    if (src.Block is IMyGasGenerator || !SourceAllowed(src)) return false;
    var a=src.Block as IMyAssembler;
    if (a!=null && (a.Mode==MyAssemblerMode.Disassembly)!=(item.Type.TypeId=="MyObjectBuilder_Ingot")) return false;
    if (dst.Block is IMyCargoContainer)
    {
        if (LiveTag(dst)!=(overflow?-1:Category(item.Type))) return false;
    }
    else if (!Manage(dst.Block) && !FarmOK(dst.Block,dst.Inv)) return false;
    if (!src.Inv.CanTransferItemTo(dst.Inv, item.Type)) { supplyIssue = "BRAK TRANSFERU / CONVEYOR: " + src.Block.CustomName; return false; }
    var info = item.Type.GetItemInfo();
    double free = Math.Max(0, (double)(dst.Inv.MaxVolume - dst.Inv.CurrentVolume));
    double fit = info.Volume > 0 ? (info.UsesFractions ? free * .999999 : free + .0000005) / info.Volume : wanted;
    double amount = Math.Min(Math.Min(wanted, (double)item.Amount), fit);
    if (!info.UsesFractions) amount = Math.Floor(amount);
    if (amount < .000001) { transferState=1; supplyIssue = "PELNY MAGAZYN ODBIORCY"; return false; }
    transferState=2;
    var count = (MyFixedPoint)amount;
    double before = (double)dst.Inv.GetItemAmount(item.Type);
    src.Inv.TransferItemTo(dst.Inv, item, count);
    double moved = (double)dst.Inv.GetItemAmount(item.Type) - before;
    if (moved > 0)
    {
        if (moved+.0000005>=(double)item.Amount) transferState=3;
        // A sort can move an entire stack between the count and the next
        // production task. Publish its new location without recounting totals.
        if (before==0 && dst.Block is IMyCargoContainer)
        {
            string key=item.Type.ToString(); List<Slot> list;
            if (!sources.TryGetValue(key,out list)) sources[key]=list=new List<Slot>();
            if (!list.Contains(dst)) list.Add(dst);
        }
        moves++; supplyIssue = ""; message = "PRZENIESIONO " + Short(item.Type.SubtypeId) + " " + N(moved); return true;
    }
    supplyIssue = "ODMOWA TRANSFERU: " + src.Block.CustomName;
    failedMoves++; return false;
}
bool Pull(IMyTerminalBlock block, IMyInventory inv, MyItemType type, double target)
{
    supplyIssue = "";
    bool water = FarmOK(block,inv);
    if (!Manage(block) && !water) return false;
    if ((double)inv.GetItemAmount(type) >= target) return false;
    var dst = new Slot { Block = block, Inv = inv };
    List<Slot> list;
    if (!sources.TryGetValue(type.ToString(), out list)) list = null;
    int n = list == null ? 0 : list.Count, sent = 0;
    int start = n == 0 ? 0 : pullPos % n;
    for (int i = 0; i < n && Budget(); i++)
    {
        int j = (start+i)%n; var src = list[j]; pullPos = j+1;
        if (block is IMyAssembler && inv==((IMyAssembler)block).OutputInventory && !(src.Block is IMyCargoContainer)) continue;
        if (!Usable(src.Block) || src.Inv==inv || src.Block is IMyGasGenerator || src.Block is IMyAssembler && !SourceAllowed(src)) continue;
        if (!src.Block.HasPlayerAccess(Me.OwnerId)) { supplyIssue = "BRAK DOSTEPU: " + src.Block.CustomName; continue; }
        var stack = src.Inv.FindItem(type);
        // Some live inventories expose a stack to GetItems but FindItem misses
        // it. Match the complete item type and use its current physical item ID.
        if (!stack.HasValue && Budget() && lookups++<2)
        {
            lookup.Clear(); src.Inv.GetItems(lookup);
            foreach(var it in lookup) if (it.Type==type) { stack=it; break; }
        }
        if (!stack.HasValue) continue;
        double need = target - (double)inv.GetItemAmount(type);
        if (!Move(src,dst,stack.Value,need)) continue;
        if (block is IMyAssembler) delivery=Short(type.SubtypeId)+" / "+src.Block.CustomName+" -> "+block.CustomName+" "+N((double)inv.GetItemAmount(type));
        if (++sent == 4 || (double)inv.GetItemAmount(type) >= target || (double)(inv.MaxVolume-inv.CurrentVolume) <= .000001) break;
    }
    if (sent > 0) { supplyIssue = ""; return true; }
    supplyIssue = Short(type.SubtypeId) + " / " + (supplyIssue.Length > 0 ? supplyIssue : !Budget() ? "KOLEJNY CYKL" : n>0 && type.TypeId=="MyObjectBuilder_Component" ? "SPRAWDZAM STOS" : "BRAK W CARGO MATKI");
    return false;
}
bool FarmOK(IMyTerminalBlock b, IMyInventory inv)
{
    return Usable(b) && b.HasPlayerAccess(Me.OwnerId) && b.BlockDefinition.SubtypeId == "IrrigationSystem" && inv == b.GetInventory(0);
}
void FFeed()
{
    farmNeeds = false;
    fStatus = irrigation.Count == 0 ? "BRAK FARMY" : "";
    if (irrigation.Count == 0) return;
    var ice = MyItemType.MakeOre("Ice");
    for (int i = 0; i < irrigation.Count; i++)
    {
        if (!Budget()) { farmNeeds = true; break; }
        var farm = irrigation[i];
        if (!Usable(farm) || !FarmOK(farm, farm.GetInventory(0))) continue;
        var conveyor = farm as IMyGasGenerator;
        if (conveyor != null && conveyor.UseConveyorSystem) { Remember(farm); conveyor.UseConveyorSystem = false; }
        var inv = farm.GetInventory(0);
        double before = (double)inv.GetItemAmount(ice), free = (double)(inv.MaxVolume - inv.CurrentVolume);
        if (before < fIce && free > .00001) Pull(farm, inv, ice, fIce);
        free = (double)(inv.MaxVolume - inv.CurrentVolume);
        double after = (double)inv.GetItemAmount(ice);
        bool need = after < fIce && free > .00001;
        if (!farmNeeds) fStatus = farm.CustomName + " / " + (!need ? "PELNA / CEL" : after > before ? "+" + N(after-before) + " kg" : supplyIssue);
        farmNeeds |= need;
    }
}
void FeedStep()
{
    if (generators.Count > 0)
    {
        var g = generators[feedPos++ % generators.Count];
        if (Manage(g))
        {
            if (g.UseConveyorSystem) { Remember(g); g.UseConveyorSystem = false; }
            if (gasOn && !farmNeeds && (double)(g.GetInventory(0).MaxVolume-g.GetInventory(0).CurrentVolume)>.00001)
                Pull(g,g.GetInventory(0),MyItemType.MakeOre("Ice"),maxGas?1e9:iceTarget);
        }
    }
    if (!productionOn || assemblers.Count == 0 || !Budget()) return;
    var a = assemblers[feedMachine++ % assemblers.Count]; if (!SupplyAssembler(a, a.InputInventory) || !a.Enabled) return;
    FeedJob(a);
}
void FeedJob(IMyAssembler a)
{
    if (a.IsQueueEmpty) return;
    queue.Clear(); a.GetQueue(queue); if (queue.Count == 0) return;
    FeedAsm(a);
    UnblockQueue(a);
    if (nativeOnly && a.UseConveyorSystem) { assemblerSupply=""; return; }
    Recipe recipe; if (!recipeByBlueprint.TryGetValue(queue[0].BlueprintId.SubtypeName, out recipe)) return;
    double batches = Math.Min(5, (double)queue[0].Amount);
    assemblerSupply = "";
    // Refill all ingredients of the first job; repeated consumption of the first
    // ingredient must not starve the others (e.g. iron before silicon).
    foreach (var ingredient in recipe.Ingredients)
    {
        Pull(a, a.InputInventory, ingredient.Type, ingredient.Amount * batches);
        if (supplyIssue.Length > 0 && assemblerSupply.Length == 0) assemblerSupply = a.CustomName + " / " + supplyIssue;
        if (!Budget()) break;
    }
}
void RefineryStep()
{
    refineryIssue = false;
    if (!refineryOn || refineries.Count == 0) { refineryStatus = refineryNote = "BRAK / WYLACZONE"; return; }
    var r = refineries[refineryPos++ % refineries.Count];
    if (!SupplyRefinery(r, r.InputInventory)) { refineryIssue = true; refineryNote = "SPRAWDZ ON / DOSTEP"; refineryStatus = r.CustomName + " / WYMAGA ON, WLASNEGO GRIDA I DOSTEPU"; return; }
    if (r.UseConveyorSystem) { Remember(r); r.UseConveyorSystem = false; }
    refineryStatus = r.CustomName; refineryNote = "WSAD OK";
    FeedRefinery(r);
}
bool SupplyRefinery(IMyTerminalBlock b, IMyInventory inv)
{
    var r = b as IMyRefinery;
    return refineryOn && r != null && Usable(r) && r.HasPlayerAccess(Me.OwnerId) && r.Enabled && inv == r.InputInventory;
}
bool Refinable(MyItemType t)
{
    return t.TypeId=="MyObjectBuilder_Ore" && t.SubtypeId!="Ice" ||
           t.TypeId=="MyObjectBuilder_Ingot" && t.SubtypeId=="Scrap";
}
int OreRank(MyItemType type)
{
    if (Refinable(type))
        for (int i = 0; i < oreOrder.Length; i++)
            if (string.Equals(type.SubtypeId, oreOrder[i].Trim(), IgnoreCase)) return i;
    return oreOrder.Length;
}
bool OrderRefinery(IMyInventory inv)
{
    refineryItems.Clear(); inv.GetItems(refineryItems);
    int moved = 0;
    for (int i = 0; i < refineryItems.Count && moved < 4 && Budget(); i++)
    {
        int best = i;
        for (int j = i + 1; j < refineryItems.Count; j++)
            if (OreRank(refineryItems[j].Type) < OreRank(refineryItems[best].Type)) best = j;
        if (best == i) continue;
        // Same-inventory transfer swaps unlike stacks in the game and rebuilds the refinery queue.
        var type = refineryItems[best].Type;
        if (!inv.TransferItemTo(inv, best, i, false)) return false;
        moved++; refineryItems.Clear(); inv.GetItems(refineryItems);
        if (i >= refineryItems.Count || refineryItems[i].Type != type) return false;
    }
    return true;
}
double RefineryLoad(IMyInventory inv)
{
    refineryItems.Clear(); inv.GetItems(refineryItems);
    double kg = 0;
    foreach (var item in refineryItems) if (Refinable(item.Type)) kg += (double)item.Amount;
    return kg;
}
string refIssue = "";
void ReturnRefinery(IMyRefinery r, double kg, double volume, int minRank)
{
    RefineryLoad(r.InputInventory);
    refineryItems.Sort((a, b) => OreRank(b.Type).CompareTo(OreRank(a.Type)));
    var input = new Slot { Block = r, Inv = r.InputInventory, Source = true };
    int moved = 0;
    bool tagged = false, access = false, room = false, linked = false;
    foreach (var item in refineryItems)
    {
        if ((kg <= .000001 && volume <= .000001) || moved >= 4 || !Budget()) break;
        if (!Refinable(item.Type) || OreRank(item.Type) < minRank) continue;
        double unit = item.Type.GetItemInfo().Volume, want = Math.Max(kg, unit > 0 ? volume / unit : 0);
        int start = cargo.Count == 0 ? 0 : destinationPos % cargo.Count;
        for (int j = 0; j < cargo.Count && j < 40 && Budget(); j++)
        {
            int index = (start + j) % cargo.Count; destinationPos = index + 1; var dst = cargo[index];
            if (CargoCategory(dst.Block) != Category(item.Type)) continue;
            tagged = true;
            if (!Usable(dst.Block) || !dst.Block.HasPlayerAccess(Me.OwnerId)) continue;
            access = true;
            if (dst.Inv.CurrentVolume >= dst.Inv.MaxVolume) continue;
            room = true;
            if (!input.Inv.CanTransferItemTo(dst.Inv, item.Type)) continue;
            linked = true;
            double before = (double)input.Inv.GetItemAmount(item.Type);
            if (!Move(input, dst, item, want)) continue;
            double sent = before - (double)input.Inv.GetItemAmount(item.Type);
            kg -= sent; volume -= sent * unit; moved++; break;
        }
    }
    refIssue = !tagged ? "BRAK MAGAZYNU [MAS ORE]" : !access ? "BRAK DOSTEPU DO [MAS ORE]" :
        !room ? "MAGAZYN [MAS ORE] PELNY" : !linked ? "BRAK CONVEYORA DO [MAS ORE]" : "ZWROT NIEPELNY / TRANSFER ODRZUCONY";
}
void FeedRefinery(IMyRefinery r)
{
    var inv = r.InputInventory;
    bool ordered = OrderRefinery(inv);
    double total = RefineryLoad(inv);
    if (total > refineryKg + .001)
    {
        ReturnRefinery(r, total - refineryKg, 0, 0);
        total = RefineryLoad(inv);
        if (total > refineryKg + .001) { refineryIssue = true; refineryNote = "NADMIAR: " + N(total - refineryKg) + " kg"; refineryStatus += " / NADMIAR " + (total - refineryKg).ToString("0") + " kg / " + refIssue; return; }
    }
    // Capacity-independent compatibility: CanItemsBeAdded is false for a full refinery.
    acceptedOre.Clear(); inv.GetAcceptedItems(acceptedOre);
    int best = oreOrder.Length;
    foreach (var item in refineryItems)
        if (acceptedOre.Contains(item.Type)) best = Math.Min(best, OreRank(item.Type));
    Slot source = null;
    MyInventoryItem chosen = default(MyInventoryItem);
    // Scan only inventories that held compatible ore in the last published count.
    foreach (var type in acceptedOre)
    {
        if (!Budget()) break;
        int rank=OreRank(type); List<Slot> list;
        if (rank>=oreOrder.Length || rank>best || rank==best && source!=null ||
            !sources.TryGetValue(type.ToString(),out list) || list.Count==0 || (double)inv.GetItemAmount(type)>=refineryKg) continue;
        int start=pullPos%list.Count;
        for (int j=0;j<list.Count && Budget();j++)
        {
            int index=(start+j)%list.Count; var src=list[index]; pullPos=index+1;
            if (!(src.Block is IMyCargoContainer) || !SourceAllowed(src)) continue;
            var item=src.Inv.FindItem(type);
            if (!item.HasValue || !src.Inv.CanTransferItemTo(inv,type)) continue;
            best=rank; source=src; chosen=item.Value; break;
        }
        if (source != null && best == 0) break;
    }
    if (source != null)
    {
        double need = Math.Min(refineryKg - (double)inv.GetItemAmount(chosen.Type), (double)chosen.Amount);
        double space = need * chosen.Type.GetItemInfo().Volume - (double)(inv.MaxVolume - inv.CurrentVolume);
        bool exchange = total + need > refineryKg || space > .000001;
        if (exchange) ReturnRefinery(r, total + need - refineryKg, space, best + 1);
        need = Math.Min(need, Math.Max(0, refineryKg - RefineryLoad(inv)));
        var input = new Slot { Block = r, Inv = inv, Source = true };
        if (Move(source, input, chosen, need)) ordered = OrderRefinery(inv);
        else if (exchange) { refineryIssue = true; refineryNote = "CZEKA: " + chosen.Type.SubtypeId; refineryStatus += " / " + refIssue; }
        else if (need > .001) { refineryIssue = true; refineryNote = "BRAK TRANSFERU RUDY"; refineryStatus += " / BRAK UZUPELNIENIA: miejsce, conveyor"; }
    }
    total = RefineryLoad(inv);
    if (!ordered) { refineryIssue = true; refineryNote = "SORTOWANIE: ODMOWA"; }
    else if (!refineryIssue) refineryNote = (refineryItems.Count > 0 ? refineryItems[0].Type.SubtypeId + " / " + N(total) + " kg" : "BRAK RUDY");
    refineryStatus += " / " + total.ToString("0") + "/" + refineryKg.ToString("0") + " kg" +
        (refineryItems.Count > 0 ? " / " + refineryItems[0].Type.SubtypeId : " / PUSTO") + (ordered ? "" : " / SORTOWANIE: ODMOWA TRANSFERU");
}
bool SupplyAssembler(IMyTerminalBlock b, IMyInventory inv)
{
    var a = b as IMyAssembler;
    return a != null && Usable(a) && a.HasPlayerAccess(Me.OwnerId) && a.Mode == MyAssemblerMode.Assembly && inv == a.InputInventory;
}
// Separate from uranium delivery. Commit only after a complete reading of this grid.
// The saved grid ID means that this grid is in the charging part of the 25-98% cycle.
void PowerStep()
{
    if (powerIndex==0) { powerHave=powerMax=0; canDischarge=false; autoPos=reactorOn=reactorDenied=0; }
    int left=Cap(20);
    while (powerIndex<batteries.Count && left>0 && Budget())
    {
        var b=batteries[powerIndex++]; left--;
        if (!Usable(b) || b.MaxStoredPower<=0) continue;
        double stored=b.CurrentStoredPower;
        powerHave+=stored; powerMax+=b.MaxStoredPower;
        if (b.Enabled && b.ChargeMode!=ChargeMode.Recharge && stored>0) canDischarge=true;
    }
    if (powerIndex<batteries.Count) return;
    if (powerMax>0)
    {
        long id=Me.CubeGrid.EntityId;
        bool old=restore.Get("MAS","Charge").ToInt64()==id;
        // Allow for rounding in the float power readings at exactly 25 and 98 percent.
        bool on=powerHave<=powerMax*.2500001 || old && powerHave<powerMax*.9799999;
        powerText=Pct(powerHave,powerMax)+" | ";
        // At cutoff release Recharge only when there is no battery able to supply power.
        // Confirm on a new pass before opening the reactor circuit.
        if (!on && !canDischarge && powerHave>=powerMax*.9799999)
        {
            while (autoPos<batteries.Count)
            {
                if (left--<=0 || !Budget()) return;
                var b=batteries[autoPos++];
                if (Usable(b) && b.Enabled && b.HasPlayerAccess(Me.OwnerId) && b.ChargeMode==ChargeMode.Recharge)
                    b.ChargeMode=ChargeMode.Auto;
            }
            powerText+="SPRAWDZ AUTO / ZASILANIE";
            powerIndex=0; nextPower=now+1; return;
        }
        if (on || canDischarge)
        {
            if (old!=on) { restore.Set("MAS","Charge",on?id:0L); Save(); }
            while (powerIndex-batteries.Count<reactors.Count)
            {
                if (left--<=0 || !Budget()) return;
                var r=reactors[powerIndex++-batteries.Count];
                if (!Manage(r)) { reactorDenied++; continue; }
                if (r.Enabled!=on) r.Enabled=on;
                if (r.Enabled) reactorOn++;
            }
            powerText+=(on?"CEL ON":"CEL OFF")+" | WL "+reactorOn+"/"+reactors.Count+(reactorDenied>0?" | BRAK DOSTEPU "+reactorDenied:"");
        }
        else powerText+="BRAK ZASILANIA Z BATERII";
    }
    else powerText="BRAK BATERII";
    powerIndex=0; nextPower=now+3;
}
void ReactorStep()
{
    if (now < nextReactor || reactors.Count == 0) return;
    reactorPos %= reactors.Count; var r = reactors[reactorPos++];
    if (reactorPos >= reactors.Count) { reactorPos = 0; nextReactor = now + reactorInterval; }
    if (!Manage(r)) return;
    // Small/Large is the reactor variant, not the ship grid size. Includes Warfare skins.
    double target = r.BlockDefinition.SubtypeId.Contains("LargeGenerator") ? uraniumLarge : uraniumSmall;
    if (target <= 0) return;
    Remember(r); if (r.UseConveyorSystem) r.UseConveyorSystem = false;
    var inv = r.GetInventory(0); var uranium = new MyItemType("MyObjectBuilder_Ingot", "Uranium");
    double excess = (double)inv.GetItemAmount(uranium) - target;
    if (excess > .000001)
    {
        var src = new Slot { Block = r, Inv = inv, Source = true };
        moveItems.Clear(); inv.GetItems(moveItems, it => it.Type == uranium);
        bool moved = false;
        foreach (var dst in cargo)
        {
            if (!Usable(dst.Block) || CargoCategory(dst.Block) != 1) continue;
            foreach (var it in moveItems) if (Move(src, dst, it, excess)) { moved = true; break; }
            if (moved || !Budget()) break;
        }
        if (!moved) message = "URAN: NADWYZKA / BRAK MIEJSCA W INGOT";
    }
    else Pull(r, inv, uranium, target);
}
bool ReadyAssembler(IMyAssembler a) { return Usable(a) && a.HasPlayerAccess(Me.OwnerId) && !Has(a, "[MAS RECYCLE]") && restore.Get(a.EntityId.ToString(), "Recycle").ToInt32() == 0 && a.Enabled && a.Mode == MyAssemblerMode.Assembly && !a.CooperativeMode && !a.Repeating; }
// Shared conveyors use additional local staging. This never disables Automatic Push/Pull.
bool PortSafe()
{
    for(int i=ports.Count-1;i>=0;i--)
        if (!Own(ports[i])) ports.RemoveAt(i);
        else if (ports[i].Status!=MyShipConnectorStatus.Unconnected) return false;
    return true;
}
void FeedAsm(IMyAssembler a)
{
    // Do not store an OFF value for rollback. Recheck grid and access before every write.
    if (active && Own(a) && !a.UseConveyorSystem && Manage(a)) a.UseConveyorSystem=true;
}
string MachineStatus(bool kitchen)
{
    if (!active) return "AUTO STOP";
    if (!productionOn || (kitchen && !foodOn)) return "PRODUKCJA OFF";
    if (discovering || lastStock < 0) return "SKAN MASZYN / ZAPASOW";
    int total = 0, on = 0, ready = 0, jobs = 0, working = 0, dis=0;
    foreach (var a in assemblers)
    {
        if (!Usable(a) || !a.HasPlayerAccess(Me.OwnerId) || Has(a, "[MAS RECYCLE]") || (a.BlockDefinition.SubtypeId.IndexOf("FoodProcessor", IgnoreCase) >= 0) != kitchen) continue;
        total++; if (a.Enabled) on++; if (ReadyAssembler(a)) ready++;
        if (a.Mode==MyAssemblerMode.Disassembly) dis++;
        if (!a.IsQueueEmpty) jobs++; if (a.IsProducing) working++;
    }
    if (total == 0) return kitchen ? "BRAK FOOD PROCESSORA" : "BRAK ASSEMBLERA";
    if (on == 0) return "MASZYNY WYLACZONE";
    if (!kitchen && dis>0) return "MONTAZ "+ready+" / DEM "+dis+" / PRACUJE "+working;
    if (jobs > 0) return "KOLEJKA " + jobs + " / PRACUJE " + working;
    return ready == 0 ? "SPRAWDZ TRYB / REPEAT / COOP" : "GOTOWE MASZYNY " + ready;
}
// Start promptly on a complete snapshot. Yield to normal tasks when no order is possible.
bool FastMake()
{
    int before=added;
    makeBurst--; checkedMake=true;
    bool searched=ProduceStep();
    if (added==before) makeBurst=0;
    return searched || !Budget();
}
bool ProduceStep()
{
    bool searched=false;
    if (goals.Count == 0 || assemblers.Count==0) { makeDone=true; return false; }
    int orders = 0;
    // Skip satisfied/disabled goals in this call, rather than one recipe per tick.
    for (int k = 0; k < goals.Count && Budget(); k++)
    {
        var r = goals[recipePos++ % goals.Count];
        if (!foodOn && edibleTypes.Contains(r.Key)) continue;
        double need = r.Target - Get(stock, r.Key) - Get(pending, r.Key);
        if (r.Target <= 0 || need < r.Yield || Get(dismantling, r.Key) > 0) continue;
        searched=true;
        double batches = Math.Floor(Math.Min(batchMax, need / r.Yield));
        IMyAssembler chosen = null; int shortest = int.MaxValue, offset=0;
        for(int i=0;i<assemblers.Count && Budget();i++)
        {
            var a=assemblers[(makePos+i)%assemblers.Count];
            if (!ReadyAssembler(a) || !a.IsWorking || !a.CanUseBlueprint(r.Id)) continue;
            if (a.IsQueueEmpty) { chosen=a; offset=i; break; }
            queue.Clear(); a.GetQueue(queue); bool existing = false;
            foreach (var q in queue) if (q.BlueprintId == r.Id) existing = true;
            if (!existing && queue.Count < 50 && queue.Count < shortest) { chosen = a; shortest = queue.Count; offset=i; }
            if (shortest==0) break;
        }
        if (chosen == null) continue;
        makePos=(makePos+offset+1)%assemblers.Count;
        FeedAsm(chosen); chosen.AddQueueItem(r.Id, (MyFixedPoint)batches);
        // Reserve immediately: multiplayer AddQueueItem is a request, not a synchronous receipt.
        Add(pending, r.Key, batches * r.Yield); added++; message = "PRODUKCJA " + Short(r.Name) + " +" + N(batches * r.Yield);
        if (Budget() && (!nativeOnly || !chosen.UseConveyorSystem)) FeedJob(chosen);
        if (++orders >= (inMain?1:Cap(2))) break;
    }
    // A complete pass with no deficit is valid until the next stock or target change.
    makeDone=!searched && Budget();
    return searched;
}
void UnblockQueue(IMyAssembler a)
{
    if (!ReadyAssembler(a) || !a.IsWorking || queue.Count < 2) return;
    uint head = queue[0].ItemId, old; double since, progress;
    if (!queueHead.TryGetValue(a.EntityId, out old) || old != head || !queueProgress.TryGetValue(a.EntityId, out progress) || Math.Abs(progress - a.CurrentProgress) > .00001 || a.IsProducing)
    { queueHead[a.EntityId] = head; queueProgress[a.EntityId] = a.CurrentProgress; queueStalled[a.EntityId] = now; return; }
    if (!queueStalled.TryGetValue(a.EntityId, out since) || now - since < 5) return;
    if ((double)a.OutputInventory.CurrentVolume >= (double)a.OutputInventory.MaxVolume * .95) { productionWait = a.CustomName + ": PELNE WYJSCIE"; return; }
    a.MoveQueueItemRequest(head, queue.Count - 1); queueStalled[a.EntityId] = now;
    productionWait = a.CustomName + ": ODLOZONE " + queue[0].BlueprintId.SubtypeName + " / BRAK POSTEPU";
    queue.Clear(); a.GetQueue(queue);
}
bool Waiting(IMyAssembler a)
{
    double wait;
    return rUntil.TryGetValue(a.EntityId,out wait) && (now < wait || lastStock < wait);
}
bool Worker(IMyAssembler a)
{
    return Manage(a) && a.Enabled && a.IsWorking && a.BlockDefinition.SubtypeId.IndexOf("FoodProcessor",IgnoreCase)<0;
}
double Excess(Recipe r) { return Get(cargoParts,r.Key)-r.Target-Get(dismantling,r.Key); }
int demStage, planIndex, planBest, planSlots, planBusy, planWorkers, planLeft;
double backlog;
IMyAssembler producer;
Recipe shortage;
void RecycleStep()
{
    bool enabled = productionOn && disassembleExcess;
    moreRecycle=true;
    if (demStage==0)
    {
        backlog=0; surplus.Clear(); shortage=null; producer=null;
        planIndex=planBest=planSlots=planBusy=planWorkers=0;
        demStage=1;
    }
    // Pricing, checking machines and issuing orders never share an Update10.
    if (demStage==1)
    {
        if (inMain) previousTask="DEM CELE";
        int end=inMain?Math.Min(goals.Count,planIndex+10):goals.Count;
        while (productionOn && planIndex<end && Budget())
        {
            var r=goals[planIndex++];
            if (r.Target <= 0 || r.Bank == 2 || r.Bank < 0) continue;
            if (shortage == null && r.Target-Get(stock,r.Key) >= r.Yield && Get(dismantling,r.Key)==0) shortage = r;
            if (enabled && r.Bank==0 && Get(pending,r.Key)==0)
            {
                r.Left=Math.Floor(Excess(r)/r.Yield);
                if (r.Left>0) { surplus.Add(r); backlog+=r.Left; }
            }
        }
        if (productionOn && planIndex<goals.Count) return;
        // No surplus, no recycler to return, no manual mode to service. Keep the next count on time.
        if (inMain && backlog<1 && !checkModes)
        {
            workers=countWorkers; loaded=demStage=0; moreRecycle=false;
            recStatus=enabled?"BRAK NADWYZEK":"OFF";
            return;
        }
        planIndex=0; demStage=2;
        if (inMain) return;
    }
    if (demStage==2)
    {
        if (inMain) previousTask="DEM MASZYNY";
        int end=inMain?Math.Min(assemblers.Count,planIndex+4):assemblers.Count;
        while (planIndex<end && Budget())
        {
            var a=assemblers[planIndex++];
            if (!Worker(a)) continue;
            planWorkers++;
            if (a.Mode==MyAssemblerMode.Disassembly && !a.IsQueueEmpty) { planBusy++; continue; }
            if (Waiting(a) || restore.Get(a.EntityId.ToString(),"Recycle").ToInt32()==3) continue;
            planSlots++;
            if (shortage == null || Has(a,"[MAS RECYCLE]") || !a.CanUseBlueprint(shortage.Id)) continue;
            int score = ReadyAssembler(a) ? 3 : 1;
            if (a.Mode==MyAssemblerMode.Assembly && !a.IsQueueEmpty)
            {
                queue.Clear(); a.GetQueue(queue);
                foreach (var q in queue) if (q.BlueprintId==shortage.Id) score=4;
            }
            if (score>planBest) { planBest=score; producer=a; }
        }
        if (planIndex<assemblers.Count) return;
        if (producer!=null) planSlots--;
        workers=planWorkers; loaded=planBusy;
        planLeft=assemblers.Count; demStage=3;
        recStatus = !enabled ? "OFF" : surplus.Count==0 ? "BRAK NADWYZEK" : "CZEKA NA MASZYNE";
        if (inMain && planLeft>0) return;
    }
    string issue = "";
    int attempts=0, unconfirmed=0, busy=planBusy;
    int dispatch=inMain?1:Cap(2);
    for (int i=0; planLeft>0 && (!inMain || i<3) && attempts<dispatch && Budget(); i++)
    {
        planLeft--;
        recycler %= assemblers.Count;
        var a = assemblers[recycler++];
        if (!Worker(a)) continue;
        string section = a.EntityId.ToString();
        int owned = restore.Get(section,"Recycle").ToInt32();
        bool dis = a.Mode==MyAssemblerMode.Disassembly, dedicated = Has(a,"[MAS RECYCLE]");
        if (dis && !a.IsQueueEmpty)
        {
            if (owned>0 && enabled && !a.IsProducing)
            {
                FeedAsm(a);
                if (nativeOnly && a.UseConveyorSystem) continue;
                queue.Clear(); a.GetQueue(queue); Recipe job;
                if (queue.Count>0 && recipeByBlueprint.TryGetValue(queue[0].BlueprintId.SubtypeName,out job) && job.Bank==0 && job.Target>0)
                {
                    var type = MyItemType.Parse(job.Key);
                    double count = (double)queue[0].Amount*job.Yield;
                    double target = Math.Min(count, Math.Max(0,count+Excess(job)));
                    if ((double)a.OutputInventory.GetItemAmount(type)<target)
                    {
                        attempts++;
                        if (!Pull(a,a.OutputInventory,type,target)) issue = a.CustomName+" / "+supplyIssue;
                    }
                }
            }
            continue;
        }
        if (Waiting(a)) { if (rKey.ContainsKey(a.EntityId)) unconfirmed++; continue; }
        if (owned==3 || (owned==2 && !dis))
        { RetAsm(a); continue; }
        // Idle Disassembly can be left by an older PB even without a Storage record.
        if (a==producer || !enabled || backlog<1)
        {
            if (owned>0 || dis && !dedicated && (enabled || a==producer)) RetAsm(a);
            if (a==producer && a.Mode==MyAssemblerMode.Assembly && a.IsQueueEmpty && (a.CooperativeMode || a.Repeating))
            { Remember(a); a.CooperativeMode=false; a.Repeating=false; }
            continue;
        }
        // Prefer a complete load when there is enough of one component.
        // Keep rotating among suitable types and try smaller loads if blocked.
        double load=Math.Min(rB,Math.Ceiling(backlog/Math.Max(1,planSlots--)));
        for(int j=0;j<surplus.Count;j++)
        {
            recyclePos%=surplus.Count;
            if (surplus[recyclePos].Left>=load) break;
            recyclePos++;
        }
        attempts++;
        bool assigned = false;
        for (int k=0; k<surplus.Count && Budget(); k++)
        {
            recyclePos %= surplus.Count;
            var r = surplus[recyclePos++];
            // Share the combined backlog, not every subtype independently.
            double batches = Math.Min(r.Left,load);
            if (batches<1 || !a.CanUseBlueprint(r.Id)) continue;
            var type = MyItemType.Parse(r.Key);
            FeedAsm(a);
            if (!dis)
            {
                if (owned==0)
                {
                    Remember(a);
                    queue.Clear(); a.GetQueue(queue); var paused=new StringBuilder();
                    foreach (var q in queue) paused.Append(q.BlueprintId.SubtypeName).Append('=').Append(((double)q.Amount).ToString(Invariant)).Append(';');
                    restore.Set(section,"Paused",paused.ToString()); restore.Set(section,"Recycle",1); Save();
                    owned=1;
                }
                a.CooperativeMode=false; a.Repeating=false;
                a.Mode=MyAssemblerMode.Disassembly;
                dis=a.Mode==MyAssemblerMode.Disassembly;
                if (!dis) { recStatus="USTAWIAM DEMONTAZ: "+a.CustomName; assigned=true; break; }
            }
            if (!a.IsQueueEmpty) { assigned=true; break; }
            if (a.Repeating) { Remember(a); a.Repeating=false; if (a.Repeating) { assigned=true; break; } }
            // Pre-stage from mother cargo on a shared conveyor. Native pulling remains enabled.
            if (!Budget()) { assigned=true; break; }
            if (!nativeOnly || !a.UseConveyorSystem)
            {
                Pull(a,a.OutputInventory,type,batches*r.Yield);
                batches=Math.Min(batches,Math.Floor((double)a.OutputInventory.GetItemAmount(type)/r.Yield));
                if (batches<1) { if (issue=="") issue=a.CustomName+" / "+supplyIssue; continue; }
            }
            if (a.Mode!=MyAssemblerMode.Disassembly || !a.IsQueueEmpty) { assigned=true; break; }
            a.AddQueueItem(r.Id,(MyFixedPoint)batches);
            Add(dismantling,r.Key,batches*r.Yield);
            r.Left-=batches; backlog-=batches;
            rUntil[a.EntityId]=now+2;
            rKey[a.EntityId]=r.Key; ra[a.EntityId]=batches*r.Yield;
            if (owned>0 || !dedicated) { Remember(a); restore.Set(section,"Recycle",2); Save(); }
            recStatus=a.CustomName+" / "+Short(r.Name)+" -"+N(batches*r.Yield);
            queue.Clear(); a.GetQueue(queue);
            if (queue.Count>0 && queue[0].BlueprintId==r.Id && queue[0].Amount==(MyFixedPoint)batches)
            { message="DEMONTAZ "+recStatus; busy++; }
            else unconfirmed++;
            assigned=true; break;
        }
        if (!assigned && Budget() && (owned>0 || dis && !dedicated) && a.IsQueueEmpty)
        {
            RetAsm(a);
            if (issue!="") rUntil[a.EntityId]=now+1;
        }
    }
    loaded=planBusy=busy;
    moreRecycle=inMain && planLeft>0 && nextCount!=0;
    if (!moreRecycle) demStage=0;
    if (issue!="" && busy==0 && unconfirmed==0) recStatus="CZEKA NA TRANSFER: "+issue;
    else if (unconfirmed>0) recStatus="CZEKAM NA KOLEJKE "+unconfirmed;
    else if (busy>0) recStatus="POTWIERDZONE KOLEJKI "+busy;
}
void RetAsm(IMyAssembler a)
{
    if (a.Mode != MyAssemblerMode.Assembly) a.Mode = MyAssemblerMode.Assembly;
    if (a.Mode != MyAssemblerMode.Assembly)
    {
        restore.Set(a.EntityId.ToString(), "Recycle", 3); Save();
        recStatus = "OCZEKUJE NA POWROT MONTAZU: " + a.CustomName;
        return;
    }
    string section = a.EntityId.ToString();
    if (restore.ContainsKey(section, "AssemblerCooperative")) a.CooperativeMode = restore.Get(section, "AssemblerCooperative").ToBoolean();
    if (restore.ContainsKey(section, "AssemblerRepeating")) a.Repeating = restore.Get(section, "AssemblerRepeating").ToBoolean();
    restore.Delete(section, "Recycle"); restore.Delete(section, "Paused"); restore.Delete(section, "AssemblerCooperative"); restore.Delete(section, "AssemblerRepeating"); rUntil.Remove(a.EntityId); rKey.Remove(a.EntityId); ra.Remove(a.EntityId); Save();
    nextCount = 0; // Do not schedule another batch using the pre-disassembly stock snapshot.
}
void GasControl()
{
    if (hydrogenMax <= 0 && oxygenMax <= 0) return;
    if (unknownTanks > 0) { message = "NIEZNANY GAZ: oznacz zbiornik [H2] lub [O2]"; return; }
    if ((hydrogenMax > 0 && hydrogen / hydrogenMax < gasLow) || (oxygenMax > 0 && oxygen / oxygenMax < gasLow)) gasDemand = true;
    else if ((hydrogenMax <= 0 || hydrogen / hydrogenMax >= gasHigh) && (oxygenMax <= 0 || oxygen / oxygenMax >= gasHigh)) gasDemand = false;
    foreach (var g in generators) if (Manage(g) && g.BlockDefinition.SubtypeId != "IrrigationSystem")
    {
        if (!gasDemand && g.Enabled) { Remember(g); g.Enabled = false; }
        else if (gasDemand && !g.Enabled) { Remember(g); g.Enabled = true; }
        if (!Budget()) break;
    }
}
void Remember(IMyTerminalBlock b)
{
    string section = b.EntityId.ToString(); if (!restore.ContainsSection(section)) restore.Set(section, "Grid", Me.CubeGrid.EntityId);
    var g = b as IMyGasGenerator; if (g != null) { if (b.BlockDefinition.SubtypeId != "IrrigationSystem" && !restore.ContainsKey(section, "Gas")) restore.Set(section, "Gas", g.Enabled); if (!restore.ContainsKey(section, "GasConveyor")) restore.Set(section, "GasConveyor", g.UseConveyorSystem); }
    var r = b as IMyRefinery; if (r != null && !restore.ContainsKey(section, "Conveyor")) restore.Set(section, "Conveyor", r.UseConveyorSystem);
    var re = b as IMyReactor; if (re != null && !restore.ContainsKey(section, "ReactorConveyor")) restore.Set(section, "ReactorConveyor", re.UseConveyorSystem);
    var a = b as IMyAssembler;
    if (a != null)
    {
        if (!restore.ContainsKey(section, "AssemblerCooperative")) restore.Set(section, "AssemblerCooperative", a.CooperativeMode);
        if (!restore.ContainsKey(section, "AssemblerRepeating")) restore.Set(section, "AssemblerRepeating", a.Repeating);
    }
    var l = b as IMyLightingBlock;
    if (l != null && !restore.ContainsKey(section, "Light")) { restore.Set(section, "Light", true); restore.Set(section, "Enabled", l.Enabled); restore.Set(section, "R", l.Color.R); restore.Set(section, "G", l.Color.G); restore.Set(section, "B", l.Color.B); restore.Set(section, "Blink", l.BlinkIntervalSeconds); restore.Set(section, "Length", l.BlinkLength); }
    var t = b as IMyGasTank; if (t != null && !restore.ContainsKey(section, "Refill")) restore.Set(section, "Refill", t.AutoRefillBottles);
    Save();
}
void Recover()
{
    nativeOnly=false;
    var keep = new MyIni();
    if (restore.ContainsKey("MAS","M")) keep.Set("MAS","M",true);
    if (restore.Get("MAS","Charge").ToInt64()==Me.CubeGrid.EntityId) keep.Set("MAS","Charge",Me.CubeGrid.EntityId);
    var sections = new List<string>(); restore.GetSections(sections);
    foreach (var section in sections)
    {
        long id; if (!long.TryParse(section, out id)) continue;
        var b = GridTerminalSystem.GetBlockWithId(id);
        if (!Own(b) || restore.Get(section, "Grid").ToInt64() != Me.CubeGrid.EntityId) continue;
        var g = b as IMyGasGenerator; if (g != null) { if (restore.ContainsKey(section, "Gas")) g.Enabled = restore.Get(section, "Gas").ToBoolean(); if (restore.ContainsKey(section, "GasConveyor")) g.UseConveyorSystem = restore.Get(section, "GasConveyor").ToBoolean(); }
        var r = b as IMyRefinery; if (r != null && restore.ContainsKey(section, "Conveyor")) r.UseConveyorSystem = restore.Get(section, "Conveyor").ToBoolean();
        var re = b as IMyReactor; if (re != null && restore.ContainsKey(section, "ReactorConveyor")) re.UseConveyorSystem = restore.Get(section, "ReactorConveyor").ToBoolean();
        var a = b as IMyAssembler; // Ignore legacy AssemblerConveyor=false in Storage.
        if (a != null && restore.Get(section, "Recycle").ToInt32() > 0)
        {
            int recycleState = restore.Get(section, "Recycle").ToInt32();
            if (a.IsQueueEmpty && !a.IsProducing) a.Mode = MyAssemblerMode.Assembly;
            if (a.Mode != MyAssemblerMode.Assembly)
            { keep.Set(section, "Grid", Me.CubeGrid.EntityId); keep.Set(section, "Recycle", recycleState == 3 ? 3 : 2); keep.Set(section, "Paused", restore.Get(section, "Paused").ToString()); if (restore.ContainsKey(section, "AssemblerCooperative")) keep.Set(section, "AssemblerCooperative", restore.Get(section, "AssemblerCooperative").ToBoolean()); if (restore.ContainsKey(section, "AssemblerRepeating")) keep.Set(section, "AssemblerRepeating", restore.Get(section, "AssemblerRepeating").ToBoolean()); }
            else
            {
                if (restore.ContainsKey(section, "AssemblerCooperative")) a.CooperativeMode = restore.Get(section, "AssemblerCooperative").ToBoolean();
                if (restore.ContainsKey(section, "AssemblerRepeating")) a.Repeating = restore.Get(section, "AssemblerRepeating").ToBoolean();
            }
        }
        else if (a != null)
        {
            if (restore.ContainsKey(section, "AssemblerCooperative")) a.CooperativeMode = restore.Get(section, "AssemblerCooperative").ToBoolean();
            if (restore.ContainsKey(section, "AssemblerRepeating")) a.Repeating = restore.Get(section, "AssemblerRepeating").ToBoolean();
        }
        var l = b as IMyLightingBlock;
        if (l != null && restore.Get(section, "Light").ToBoolean()) { l.Enabled = restore.Get(section, "Enabled").ToBoolean(); l.Color = new Color(restore.Get(section, "R").ToInt32(), restore.Get(section, "G").ToInt32(), restore.Get(section, "B").ToInt32()); l.BlinkIntervalSeconds = restore.Get(section, "Blink").ToSingle(); l.BlinkLength = restore.Get(section, "Length").ToSingle(); }
        var t = b as IMyGasTank; if (t != null && restore.ContainsKey(section, "Refill")) t.AutoRefillBottles = restore.Get(section, "Refill").ToBoolean();
    }
    restore.Clear(); restore.TryParse(keep.ToString()); Save();
}
void ReadMeters()
{
    readings++;
    ReadIrrigation();
    energy = energyMax = batteryIn = batteryOut = hydrogen = hydrogenMax = oxygen = oxygenMax = reactorMW = producerMW = 0;
    pbOff = pbROff = pbDem = pbPower = unknownTanks = stockpileTanks = offBatteries = refineryWorking = assemblerWorking = foodWorking = farmReady = farmDead = farmGrowing = 0;
    oxygenTanks = hydrogenTanks = 0;
    h2TankSet = 0;
    algaeRate = 0; algaeNext = -1;
    solarMW = solarAvailable = 0; solarCount = solarWorking = generatorWorking = 0;
    foreach (var b in batteries) if (Usable(b)) { energy += b.CurrentStoredPower; energyMax += b.MaxStoredPower; batteryIn += b.CurrentInput; batteryOut += b.CurrentOutput; if (!b.Enabled) offBatteries++; }
    foreach (var p in power) if (Usable(p)) { producerMW += p.CurrentOutput; if (p is IMySolarPanel) { solarCount++; solarMW += p.CurrentOutput; solarAvailable += p.MaxOutput; if (p.IsWorking) solarWorking++; } }
    foreach (var g in generators) if (Usable(g) && g.IsWorking) generatorWorking++;
    foreach (var r in reactors) if (Usable(r)) { reactorMW += r.CurrentOutput; if(r.Enabled)pbPower++; }
    foreach (var t in tanks) if (Usable(t))
    {
        bool h = Has(t, "[H2]"), o = Has(t, "[O2]");
        IMyResourceStorageComponent storage;
        if (t.Components != null && t.Components.TryGet<IMyResourceStorageComponent>(out storage) && storage != null)
        { h = storage.IsResourceStorage(MyDefinitionId.Parse("MyObjectBuilder_GasProperties/Hydrogen")); o = storage.IsResourceStorage(MyDefinitionId.Parse("MyObjectBuilder_GasProperties/Oxygen")); }
        if (!h && !o)
        {
            string sub = t.BlockDefinition.SubtypeId ?? "";
            h = sub.IndexOf("Hydrogen", IgnoreCase) >= 0;
            // CubeBlocks_Logistics.sbc: large-grid Small Oxygen Tank has <SubtypeId />.
            o = sub.Length == 0 || sub.IndexOf("Oxygen", IgnoreCase) >= 0 || sub == "LargeBlockSmallTank" || sub == "SmallBlockSmallTank";
        }
        if (h == o) { unknownTanks++; continue; }
        if (h) { h2TankSet ^= t.EntityId; hydrogenTanks++; hydrogen += t.Capacity * t.FilledRatio; hydrogenMax += t.Capacity; }
        else { oxygenTanks++; oxygen += t.Capacity * t.FilledRatio; oxygenMax += t.Capacity; }
        if (t.Stockpile) stockpileTanks++;
    }
    foreach (var r in refineries) if (Usable(r)) {
        if (r.IsProducing) refineryWorking++;
        else if (!r.Enabled) pbROff++;
    }
    cookingKey = ""; cookingStatus = "BRAK KOLEJKI"; cookingQueue = 0;
    foreach (var a in assemblers) if (Usable(a))
    {
        bool working=a.IsProducing,empty=a.IsQueueEmpty;
        if (working) assemblerWorking++;
        else if(!a.Enabled)pbOff++;
        if (empty && !working) continue;
        if (a.Mode!=MyAssemblerMode.Assembly) { if(working)pbDem++; continue; }
        if (empty) continue;
        queue.Clear(); a.GetQueue(queue);
        Recipe r; if (queue.Count > 0 && a.Mode == MyAssemblerMode.Assembly && recipeByBlueprint.TryGetValue(queue[0].BlueprintId.SubtypeName, out r) && edibleTypes.Contains(r.Key))
        {
            if (working) foodWorking++;
            if (cookingKey.Length == 0 || a.IsProducing) { cookingKey = r.Key; cookingQueue = (double)queue[0].Amount * r.Yield; cookingStatus = working ? "GOTUJE" : !a.Enabled ? "WYLACZONY" : !a.IsWorking ? "BRAK ZASILANIA / SPRAWDZ BLOK" : "CZEKA: SKLADNIKI / WYJSCIE"; }
        }
    }
    foreach (var f in farms) if (Usable(f.Block))
    {
        if (f.Algae != null && f.Block.IsWorking) { algaeRate += Math.Max(0, f.Algae.ItemsPerMinute); double t = f.Algae.TimeRemainingUntilNextBatch; if (t >= 0 && (algaeNext < 0 || t < algaeNext)) algaeNext = t; }
        if (f.Plot != null && f.Plot.IsPlantPlanted) { if (!f.Plot.IsAlive) farmDead++; else if (f.Plot.IsPlantFullyGrown) farmReady++; else farmGrowing++; }
    }
    if (sampleAt < 0 || Math.Abs(energyMax - previousCapacity) > .0001 || now - sampleAt > 30)
    { sampleAt = now; previousEnergy = energy; previousCapacity = energyMax; batteryRate = 0; }
    else if (now - sampleAt >= 5) { batteryRate = (energy - previousEnergy) * 3600 / (now - sampleAt); previousEnergy = energy; sampleAt = now; }
    ReadHydrogenRate();
}
void ReadHydrogenRate()
{
    double dt = now - h2SampleAt;
    if (h2SampleAt < 0 || dt > 30 || hydrogenMax != h2Capacity || h2TankSet != h2PreviousSet || hydrogenMax <= 0)
    { h2SampleAt = now; h2Previous = hydrogen; h2Capacity = hydrogenMax; h2PreviousSet = h2TankSet; h2Rate = 0; h2RateValid = false; }
    else if (dt >= 5) { h2Rate = (hydrogen - h2Previous) / dt; h2Previous = hydrogen; h2SampleAt = now; h2RateValid = true; }
}
void ReadFlight()
{
    IMyShipController c = null; int best = -1;
    foreach (var b in flightControllers) if (Usable(b) && b.IsWorking)
    {
        int rank = b.IsUnderControl ? 4 : b.IsMainCockpit ? 3 : Has(b, "[MAS] KOKPIT") ? 2 : 1;
        if (rank > best) { c = b; best = rank; }
    }
    flightValid = c != null; flightNoBrake = false;
    flightSpeed = flightMass = flightDistance = flightSeconds = 0;
    if (!flightValid) return;
    var inv = MatrixD.Transpose(c.WorldMatrix);
    var v = Vector3D.TransformNormal(c.GetShipVelocities().LinearVelocity, inv);
    var gravity = Vector3D.TransformNormal(c.GetNaturalGravity(), inv);
    flightSpeed = v.Length(); flightMass = c.CalculateShipMass().PhysicalMass; flightDampeners = c.DampenersOverride;
    if (flightSpeed < .1) return;
    if (flightMass <= 0) { flightNoBrake = true; return; }
    for (int i = 0; i < 6; i++) flightForce[i] = 0;
    foreach (var t in flightThrusters) if (Usable(t) && t.Enabled && t.IsWorking)
    {
        var d = Vector3D.TransformNormal(t.WorldMatrix.Backward, inv);
        for (int i = 0; i < 3; i++) { double x = d.GetDim(i); if (Math.Abs(x) > .9) flightForce[i * 2 + (x > 0 ? 0 : 1)] += t.MaxEffectiveThrust; }
    }
    // Independent-axis full braking at current orientation; not a flight command.
    double distance2 = 0;
    for (int i = 0; i < 3; i++)
    {
        double x = v.GetDim(i), speed = Math.Abs(x); if (speed < .05) continue;
        double dec = flightForce[i * 2 + (x > 0 ? 1 : 0)] / flightMass - gravity.GetDim(i) * Math.Sign(x);
        if (dec <= .001) { flightNoBrake = true; continue; }
        double seconds = speed / dec, distance = speed * seconds / 2;
        flightSeconds = Math.Max(flightSeconds, seconds); distance2 += distance * distance;
    }
    flightDistance = Math.Sqrt(distance2);
}
void AcceptContact(MyDetectedEntityInfo info)
{
    if (info.IsEmpty() || info.EntityId == Me.CubeGrid.EntityId || (info.Type != MyDetectedEntityType.LargeGrid && info.Type != MyDetectedEntityType.SmallGrid && info.Type != MyDetectedEntityType.CharacterHuman)) return;
    int level = RelationLevel(info.Relationship); if (level == 0) return;
    double distance = Vector3D.Distance(Me.GetPosition(), info.Position); if (distance > alarmRange) return;
    Contact c;
    if (!contacts.TryGetValue(info.EntityId, out c))
    {
        if (contacts.Count >= 64) return;
        c = new Contact { Id = info.EntityId }; contacts[c.Id] = c;
    }
    c.Level = level; c.Name = info.Name; c.Seen = now; c.Distance = distance;
}
static int RelationLevel(MyRelationsBetweenPlayerAndBlock relation)
{
    if (relation == MyRelationsBetweenPlayerAndBlock.Enemies) return 3;
    if (relation == MyRelationsBetweenPlayerAndBlock.Neutral) return 2;
    if (relation == MyRelationsBetweenPlayerAndBlock.NoOwnership) return 1;
    return 0;
}
void AlarmTick()
{
    int count = Math.Min(8, detectors.Count);
    for (int i = 0; i < count; i++)
    {
        var b = detectors[detectorPos++ % detectors.Count]; if (!Usable(b) || !b.IsWorking) continue;
        var sensor = b as IMySensorBlock;
        if (sensor != null) { detections.Clear(); sensor.DetectedEntities(detections); foreach (var d in detections) AcceptContact(d); }
        var turret = b as IMyLargeTurretBase; if (turret != null) AcceptContact(turret.GetTargetedEntity());
        var control = b as IMyTurretControlBlock; if (control != null) AcceptContact(control.GetTargetedEntity());
    }
    expired.Clear(); alarmLevel = 0;
    foreach (var kv in contacts) { if (now - kv.Value.Seen > alarmHold) expired.Add(kv.Key); else alarmLevel = Math.Max(alarmLevel, kv.Value.Level); }
    foreach (long id in expired) contacts.Remove(id);
    if (active && alarmOn)
    {
        foreach (var l in lights) if (Usable(l) && Has(l, AlarmTag))
        {
            Remember(l); l.Enabled = alarmLevel > 0; l.Color = alarmLevel == 3 ? red : yellow;
            l.BlinkIntervalSeconds = alarmLevel == 3 ? .6f : 1.5f; l.BlinkLength = 50;
        }
    }
}
string AlarmText() { return alarmLevel == 3 ? "WROG / ENEMY" : alarmLevel == 2 ? "STATEK NEUTRALNY" : alarmLevel == 1 ? "NIEZNANY / BEZ WLASCICIELA" : ""; }

// ---- Drawing: actual in-game item sprites, adaptive viewport, one surface per update. ----
string Stamp(Screen s,string notice)
{
    int v=s.View,b=TargetBank(v);
    var k=new StringBuilder(notice);
    k.Append(active).Append(v).Append('/').Append(scale).Append('/').Append(height).Append(origin);
    if(v==9)
    {
        if(s.Index==1 && s.Block.EntityId==Me.EntityId)
        {
            if(batteryRate>.001)return null;
            return k.Append(s.Pad).Append(energy).Append('/').Append(energyMax).Append('/').Append(reactors.Count).Append('/').Append(pbPower).Append('/').Append(reactorMW).Append('/').Append(FuelKg()).Append('/').Append(FuelLoad()).ToString();
        }
        if(assemblerWorking>0)return null;
        return k.Append(s.Pad).Append(pbOff).Append('/').Append(pbROff).Append(sortOn).Append(moves).Append('/').Append(assemblers.Count).Append('/').Append(refineries.Count).Append('/').Append(refineryWorking).Append('/').Append(cargoUsed).Append('/').Append(cargoMax).Append('/').Append(cargo.Count).Append('/').Append(refineryKg).Append(refineryNote).Append(refineryIssue).ToString();
    }
    if(v==2 || v==3 || v==5 || v==8)
    {
        foreach(var r in v<4?rows[v-2]:foodRows) k.Append(r.Key).Append('=').Append(r.Amount);
    }
    else if(b>=0)
    {
        k.Append(productionOn).Append(foodOn).Append(disassembleExcess).Append(recStatus).Append(readings).Append(titleErrors.ContainsKey(s.Block.EntityId));
        foreach(var r in banks[b]) k.Append('/').Append(r.Target).Append(':').Append(Get(stock,r.Key)).Append(':').Append(Get(pending,r.Key)).Append(':').Append(Get(dismantling,r.Key));
    }
    else return null;
    return k.ToString();
}
void DrawNext()
{
    if (visible.Count == 0) return;
    var s = visible[screenPos++ % visible.Count]; if (!Usable(s.Block)) return;
    drawing = s.Surface;
    if (drawing.ContentType!=ContentType.SCRIPT) { s.Stamp=null; s.Last=null; drawing.ContentType=ContentType.SCRIPT; }
    if (!string.IsNullOrEmpty(drawing.Script)) { s.Stamp=null; s.Last=null; drawing.Script=""; }
    if (drawing.ScriptBackgroundColor!=bg) drawing.ScriptBackgroundColor=bg;
    if (drawing.ScriptForegroundColor!=white) drawing.ScriptForegroundColor=white;
    Vector2 size = drawing.SurfaceSize;
    if (size.X <= 0 || size.Y <= 0) return;
    scale = size.X / 512f; height = size.Y / scale;
    origin = (drawing.TextureSize - size) / 2f;
    float header = (float)Clamp(height * .13, 40, 58);
    string notice = !configOk ? "BLAD CUSTOM DATA" : alarmLevel > 0 ? AlarmText() : irrigationLevel > 0 ? IrrigationText() : ambiguousCargo > 0 ? "BLEDNE TAGI CARGO" : emptyItems > .000001 ? "EMPTY: BRAK ODBIORU" : "";
    bodyTop = header + 12; bodyBottom = height - (notice.Length > 0 ? 48 : 12);
    if(s.View==9){
        if(drawing.TextureSize.X<=0||drawing.TextureSize.Y<=0)return;
        if(now>=s.SyncAt){s.Pad=!s.Pad;s.SyncAt=now+(s.SyncAt==0?2:10);}
    }
    var stamp=Stamp(s,notice);
    if(stamp!=null && s.Stamp==stamp && s.Last!=null) return;
    s.Stamp=stamp;
    var f=drawList; f.Clear();
    // Re-send static sprite indices to late-joining clients on the PB alone.
    if(s.View==9&&s.Pad)Box(f,-8,-8,1,1,new Color(0,0,0,0));
    if(s.View==9 && s.Index==1 && s.Block.EntityId==Me.EntityId) PbPower(f);
    else
    {
        Box(f, 256, height / 2, 512, height, bg);
        string title = s.View==20 ? "JUMP DRIVE" : s.View == 19 ? "FARMA / NAWADNIANIE" : TargetBank(s.View) >= 0 ? bankNames[TargetBank(s.View)] : s.View == 14 ? "MAS / LOT" : s.View == 6 ? "MAS / CENTRUM" : s.View == 7 ? "ZAPASY MAS" : s.View == 8 ? "JEDZENIE" : s.View == 9 ? "MAS / BAZA" : s.View == 10 ? "SLONCE" : views[s.View];
        FitText(f, title, 14, header * .43f, 323, header * .65f, cyan, TextAlignment.LEFT);
        FitText(f, s.View==20?jumpHeader:active ? "AUTO" : "PODGLAD", 498, header * .43f, s.View==20?185:146, header * .57f, s.View==20?cyan:active ? green : yellow, TextAlignment.RIGHT);
        Box(f, 256, header, 484, 2, cyan);
        if (s.View==20) JumpPanel(f);
        else if (s.View == 19) IrrigationPanel(f);
        else if (s.View == 14) FlightPanel(f);
        else if (s.View >= 11) TargetsPanel(f, s);
        else if (s.View == 7) ServicePanel(f);
        else if (s.View == 8 || s.View == 5) FoodPanel(f);
        else if (s.View == 6) Overview(f);
        else if (s.View == 9) PbPanel(f);
        else if (s.View == 10) SolarPanel(f);
        else if (s.View == 0) EnergyPanel(f);
        else if (s.View == 1) GasPanel(f);
        else if (s.View == 2 || s.View == 3) InventoryPanel(f, s.View - 2);
        else if (s.View == 4) ProductionPanel(f);
        if (notice.Length > 0)
        {
            Box(f, 256, height - 23, 512, 46, new Color(28, 28, 28));
            FitText(f, notice, 256, height - 23, 482, 32, yellow);
        }
    }
    var old=s.Last;
    if (old!=null && old.Count==f.Count)
    {
        int i=0;
        while(i<f.Count && old[i].Equals(f[i])) i++;
        if(i==f.Count) return;
    }
    using(var frame=drawing.DrawFrame()) frame.AddRange(f);
    s.Last=f; drawList=old??new List<MySprite>();
}
// Keep terminal reads off the frame renderer. Only the selected drive's destination is shown.
bool JumpDue() { return jumpScreen && !discovering && now>=nextJump; }
void JumpStep()
{
    if (jumpPos==0)
    {
        jumpCount=readyCount=jumpWait=0; chargeSum=jumpMax=waitTime=0;
        selectedDrive=null; jumping=false; jumpRank=-1;
    }
    int left=Cap(6); bool probed=false;
    while (jumpPos<drives.Count && left>0 && Budget())
    {
        left--; var d=drives[jumpPos++];
        if (!Usable(d) || !d.HasPlayerAccess(Me.OwnerId)) continue;
        double max=d.MaxStoredPower, have=d.CurrentStoredPower;
        if (max<=0) continue;
        // Prefer an explicitly tagged drive, then a working drive with a selected target.
        // Query DetailedInfo on at most one candidate per invocation.
        int rank=(Has(d,"[MAS JD]")?8:0)+(d.Enabled && d.IsWorking?2:0);
        if (rank+1>jumpRank || rank+1==jumpRank && d.EntityId<selectedDrive.EntityId)
        {
            if (probed) { jumpPos--; return; }
            probed=true;
            string info=(d.DetailedInfo??"").TrimEnd();
            if (info.EndsWith("%",Exact)) rank++;
            if (rank>jumpRank || rank==jumpRank && d.EntityId<selectedDrive.EntityId)
            { selectedDrive=d; jumpRank=rank; jumpDetail=info; }
        }
        jumpCount++; chargeSum+=have; jumpMax+=max;
        var state=d.Status;
        if (state==MyJumpDriveStatus.Jumping) jumping=true;
        JumpSample q;
        if (!jumpSamples.TryGetValue(d.EntityId,out q)) jumpSamples[d.EntityId]=q=new JumpSample();
        double dt=now-q.At;
        if (!d.Enabled || !d.IsWorking || state==MyJumpDriveStatus.Ready || !d.Recharge)
        {
            q.At=-1; q.Rate=0;
            if (state==MyJumpDriveStatus.Ready && d.Enabled && d.IsWorking) readyCount++;
            else jumpWait=3;
            continue;
        }
        // Charging updates arrive in pulses. Measure over multiple pulses, reset after a jump.
        if (q.At<0 || dt>18 || have<q.Stored) { q.At=now; q.Stored=have; q.Rate=0; }
        else if (dt>=6)
        {
            q.Rate=have>q.Stored?(have-q.Stored)/dt:-1;
            q.At=now; q.Stored=have;
        }
        if (q.Rate>0) waitTime=Math.Max(waitTime,(max-have)/q.Rate);
        else jumpWait=Math.Max(jumpWait,q.Rate<0?2:1);
    }
    if (jumpPos<drives.Count) return;
    if (jumpCount>0 && (!Budget() || left==0)) return;
    jumpPos=0; nextJump=now+2;
    jumpHeader="GOT. "+readyCount+"/"+jumpCount;
    jumpFill=jumpMax>0?chargeSum/jumpMax:-1;
    jumpEnd=now+waitTime;
    jumpState=jumping?"SKOK":readyCount==jumpCount?"GOTOWY":jumpWait==3?"PAUZA":jumpWait==2?"BRAK MOCY":jumpWait==1?"POMIAR":"";
    jumpLabel="CEL SKOKU"; jumpTarget="--";
    var drive=selectedDrive;
    if (!Usable(drive) || !drive.HasPlayerAccess(Me.OwnerId)) return;
    // In this game build DetailedInfo ends in km for a blind jump or a percentage
    // for a selected GPS/beacon. The terminal listbox name is not exposed to PB.
    string detail=jumpDetail;
    if (detail.EndsWith("%",Exact))
    {
        jumpTarget="GPS / BEACON";
        var line=(drive.CustomData??"").Split('\n')[0].Trim();
        string label=line.StartsWith("GPS:",IgnoreCase)?line.Split(':')[1]:line.StartsWith("Cel=",IgnoreCase)?line.Substring(4).Trim():"";
        if (label.Length>0) { jumpLabel="GPS / BEACON - OPIS"; jumpTarget=label.Length>22?label.Substring(0,20)+"..":label; }
    }
    else if (detail.EndsWith(" km",Exact))
    {
        jumpLabel="SKOK WPROST";
        jumpTarget=(drive.JumpDistanceMeters/1000d).ToString("0.#")+" km";
    }
    else jumpTarget="BRAK DANYCH";
}
void JumpPanel(List<MySprite> f)
{
    float y=bodyTop,h=bodyBottom-y;
    if (jumpFill<0) { FitText(f,"BRAK NAPEDU",256,y+h*.46f,470,h*.19f,yellow); return; }
    int sec=(int)Clamp(Math.Ceiling(jumpEnd-now),1,359999);
    string eta=jumpState==""?"~"+(sec/60)+":"+(sec%60).ToString("00"):jumpState;
    Color ink=jumpState=="GOTOWY"?green:jumpState==""?cyan:yellow;
    FitText(f,"NALADOWANIE",120,y+h*.09f,216,h*.13f,dim);
    FitText(f,"DO PELNA",374,y+h*.09f,232,h*.13f,dim);
    FitText(f,Pct(jumpFill,1),120,y+h*.32f,216,h*.28f,ink);
    FitText(f,eta,374,y+h*.32f,242,h*.28f,ink);
    Bar(f,256,y+h*.53f,466,jumpFill,ink);
    FitText(f,jumpLabel,256,y+h*.68f,466,h*.12f,dim);
    FitText(f,jumpTarget,256,y+h*.88f,470,h*.205f,white);
}
void FlightPanel(List<MySprite> f)
{
    float h = bodyBottom - bodyTop, y = bodyTop;
    if (!flightValid) { FitText(f, "BRAK KOKPITU / REMOTE", 256, y + h * .45f, 474, h * .15f, yellow); return; }
    FitText(f, flightSpeed.ToString("0.0") + " m/s", 256, y + h * .15f, 460, h * .28f, cyan);
    Box(f, 256, y + h * .32f, 474, 2, dim);
    FitText(f, "HAMOWANIE / SZAC.", 256, y + h * .39f, 460, h * .08f, dim);
    FitText(f, flightNoBrake ? "BRAK CIAGU" : flightDistance >= 1000 ? (flightDistance / 1000).ToString("0.00") + " km" : flightDistance.ToString("0") + " m", 135, y + h * .53f, 222, h * .19f, flightNoBrake ? red : white);
    FitText(f, flightNoBrake ? "--" : flightSeconds.ToString("0.0") + " s", 382, y + h * .53f, 222, h * .19f, flightNoBrake ? red : white);
    Box(f, 256, y + h * .66f, 474, 2, dim);
    GasIcon(f, true, 44, y + h * .77f, Math.Min(44, h * .15f));
    string rate = !h2RateValid ? "-- L/s" : (h2Rate >= 0 ? "+" : "-") + N(Math.Abs(h2Rate)) + " L/s";
    FitText(f, rate, 245, y + h * .77f, 325, h * .18f, h2Rate < -.01 ? yellow : green);
    FitText(f, "H2 BILANS ZBIORNIKOW", 256, y + h * .89f, 440, h * .07f, dim);
    FitText(f, "MASA " + N(flightMass / 1000) + " t / TLUMIKI " + (flightDampeners ? "ON" : "OFF"), 256, y + h * .97f, 478, h * .07f, flightDampeners ? dim : yellow);
}
void Box(List<MySprite> f, float x, float y, float w, float h, Color c) { if (w > 0 && h > 0) f.Add(new MySprite(SpriteType.TEXTURE, "SquareSimple", origin + new Vector2(x, y) * scale, new Vector2(w, h) * scale, c)); }
void Circle(List<MySprite> f, float x, float y, float d, Color c) { f.Add(new MySprite(SpriteType.TEXTURE, "Circle", origin + new Vector2(x, y) * scale, new Vector2(d) * scale, c)); }
void Round(List<MySprite> f, float x, float y, float w, float h, float radius, Color c)
{
    float r = Math.Min(radius, Math.Min(w, h) / 2); if (r <= 0) return;
    Box(f, x, y, w - 2 * r, h, c); Box(f, x, y, w, h - 2 * r, c);
    Circle(f, x - w / 2 + r, y - h / 2 + r, r * 2, c); Circle(f, x + w / 2 - r, y - h / 2 + r, r * 2, c);
    Circle(f, x - w / 2 + r, y + h / 2 - r, r * 2, c); Circle(f, x + w / 2 - r, y + h / 2 - r, r * 2, c);
}
void FitText(List<MySprite> f, string text, float x, float cy, float maxWidth, float maxHeight, Color color, TextAlignment align = TextAlignment.CENTER)
{
    if (maxWidth <= 0 || maxHeight <= 0) return;
    if (string.IsNullOrEmpty(text)) return;
    Vector2 one;
    if (!fontSizes.TryGetValue(text,out one))
    {
        measure.Clear(); measure.Append(text);
        one = drawing.MeasureStringInPixels(measure, "White", 1f);
        if (fontSizes.Count>=384) fontSizes.Clear();
        if (one.X>0 && one.Y>0) fontSizes[text]=one;
    }
    if (one.X <= 0 || one.Y <= 0) return;
    float font = Math.Min(maxWidth / one.X, maxHeight / one.Y);
    var sprite = MySprite.CreateText(text, "White", color, font * scale, align);
    sprite.Position = origin + new Vector2(x, cy - one.Y * font / 2) * scale;
    f.Add(sprite);
}
void GasIcon(List<MySprite> f, bool h2, float x, float y, float size)
{
    string key = h2 ? "IconHydrogen" : "IconOxygen";
    if (iconsLoaded && spriteNames.Contains(key)) f.Add(new MySprite(SpriteType.TEXTURE, key, origin + new Vector2(x, y) * scale, new Vector2(size) * scale, h2 ? cyan : green));
    else FitText(f, h2 ? "H2" : "O2", x, y, size, size * .72f, h2 ? cyan : green);
}
void Icon(List<MySprite> f, string key, float x, float y, float size)
{
    if (iconsLoaded && spriteNames.Contains(key)) f.Add(new MySprite(SpriteType.TEXTURE, key, origin + new Vector2(x, y) * scale, new Vector2(size) * scale, white));
    else { Round(f, x, y, size * .82f, size * .82f, 8, tile); string name = key.Substring(key.IndexOf('/') + 1); FitText(f, name.Substring(0, Math.Min(3, name.Length)).ToUpperInvariant(), x, y, size * .76f, size * .4f, cyan); }
}
Color Reserve(double value, double max) { double p = max > 0 ? value / max : 0; return max <= 0 ? dim : p > .5 ? green : p > .25 ? yellow : red; }
string Pct(double value, double max) { return max > 0 ? (Clamp(value / max, 0, 1) * 100).ToString("0") + "%" : "--"; }
string N(double n) { double v = Math.Abs(n); return v >= 1000000 ? (n / 1000000).ToString("0.##") + "M" : v >= 1000 ? (n / 1000).ToString("0.##") + "k" : n.ToString("0.##"); }
string Litres(double n) { return N(n) + " L"; }
string MW(double n) { return n < 1 ? (n * 1000).ToString("0") + " kW" : n.ToString("0.00") + " MW"; }
string Short(string key)
{
    switch (key)
    {
        case "SteelPlate": return "PLYTY STALOWE"; case "Construction": return "KONSTRUKCYJNE"; case "InteriorPlate": return "PLYTY WEWNETRZNE"; case "Motor": return "SILNIKI";
        case "Computer": return "KOMPUTERY"; case "SmallTube": return "MALE RURY"; case "LargeTube": return "DUZE RURY"; case "MetalGrid": return "METALOWE SIATKI";
        case "Display": return "EKRANY"; case "PowerCell": return "OGNIWA"; case "BulletproofGlass": return "SZKLO PANCERNE"; case "Reactor": return "REAKTOR";
        case "Iron": return "ZELAZO"; case "Nickel": return "NIKIEL"; case "Cobalt": return "KOBALT"; case "Silicon": return "KRZEM"; case "Magnesium": return "MAGNEZ";
        case "Silver": return "SREBRO"; case "Gold": return "ZLOTO"; case "Platinum": return "PLATYNA"; case "Uranium": return "URAN"; case "Stone": return "KAMIEN"; case "Ice": return "LOD";
        default: return key.Replace("MealPack_", "").Replace("Component", "");
    }
}
void Battery(List<MySprite> f, float x, float y, float w, float h)
{
    double p = energyMax > 0 ? Clamp(energy / energyMax, 0, 1) : 0;
    float border = Math.Min(4, h * .05f);
    Round(f, x + w / 2 + 5, y, 16, h * .4f, 4, white);
    Round(f, x, y, w, h, h * .15f, white);
    Round(f, x, y, w - 2 * border, h - 2 * border, h * .1f, bg);
    float fill = (w - 4 * border) * (float)p;
    if (fill > 0) Round(f, x - w / 2 + 2 * border + fill / 2, y, fill, h - 4 * border, border, Reserve(energy, energyMax));
    if (batteryRate > .001 && p < .995 && fill > 10)
    {
        float px = x - w / 2 + 2 * border + (float)(now % 2 / 2) * (fill - 4);
        Box(f, px, y, 3, h - 5 * border, white);
    }
    // Opaque number window: the percentage stays readable over every fill level and colour.
    Round(f, x, y, w * .57f, h * .64f, h * .08f, bg);
    FitText(f, Pct(energy, energyMax), x, y, w * .54f, h * .58f, white);
}
void Bar(List<MySprite> f, float x, float y, float w, double p, Color c)
{
    Box(f, x, y, w, 10, tile); float fill = w * (float)Clamp(p, 0, 1);
    if (fill > 0) Box(f, x - w / 2 + fill / 2, y, fill, 10, c);
}
// Stock is the last complete pass over this grid, including reactor
// inventories. Do not add the fuel from reactors a second time.
// Vanilla reactor: 3600 MW*s per kg. Project continued reactor output
// plus only the shortfall that is currently coming from the batteries.
const string UraniumKey="MyObjectBuilder_Ingot/Uranium";
double FuelKg(){return lastStock<0?-1:Get(stock,UraniumKey);}
double FuelLoad(){return reactorMW+Math.Max(0,batteryOut-batteryIn);}
string FuelTime(double kg,double load)
{
    if(kg<0)return "--";
    if(reactors.Count==0)return "BRAK REAKTORA";
    if(kg==0)return "BRAK URANU";
    if(load<=0)return "BRAK POBORU";
    long m=(long)Math.Floor(60*kg/load);
    if(m<1)return "<1 min";
    if(m>=1440)return "~"+m/1440+" d "+m/60%24+" h";
    return "~"+(m>=60?m/60+" h ":"")+m%60+" min";
}
void FuelPanel(List<MySprite> f,float top,float h,bool small)
{
    double kg=FuelKg(),load=FuelLoad();
    string weight=kg<0?"SKAN":(kg>0&&kg<.01?"<0.01":kg.ToString("0.##"))+" kg";
    Box(f,256,top+h/2,484,h,new Color(12,37,52));
    if(!small)
    {
        Icon(f,UraniumKey,48,top+h*.5f,Math.Min(57,h*.65f));
        FitText(f,"URAN",160,top+h*.24f,154,h*.31f,cyan);
        FitText(f,load>0?"PRZY "+MW(load):"CZAS PRACY",376,top+h*.24f,218,h*.31f,dim);
    }
    float y=top+h*(small?.5f:.69f),z=h*(small?.76f:.42f);
    if(small&&reactors.Count==0){FitText(f,"URAN  "+weight,256,y,430,z,white);return;}
    FitText(f,small?"U "+weight:weight,small?128:160,y,small?208:166,z,kg==0?red:white);
    FitText(f,FuelTime(kg,load),376,y,218,z,kg==0?red:load>0?yellow:dim);
}
void EnergyPanel(List<MySprite> f)
{
    float h = bodyBottom - bodyTop;
    Battery(f, 250, bodyTop + h * .161f, 418, h * .278f);
    string state = offBatteries > 0 ? "BATERIA WYLACZONA" : energyMax <= 0 ? "BRAK BATERII" : energy >= energyMax * .995 ? "PELNE" : batteryRate > .001 ? "LADUJE" : batteryRate < -.001 ? "ROZLADOWUJE" : "STABILNIE";
    FitText(f, state, 256, bodyTop + h * .353f, 470, h * .084f, offBatteries > 0 ? yellow : cyan);
    FitText(f, "WEJSCIE", 134, bodyTop + h * .448f, 218, h * .087f, dim);
    FitText(f, "WYJSCIE", 378, bodyTop + h * .448f, 218, h * .087f, dim);
    FitText(f, MW(batteryIn), 134, bodyTop + h * .564f, 224, h * .135f, green);
    FitText(f, MW(batteryOut), 378, bodyTop + h * .564f, 224, h * .135f, yellow);
    Box(f, 256, bodyTop + h * .644f, 480, 2, tile);
    FitText(f, "REAKTOR", 18, bodyTop + h * .702f, 206, h * .084f, dim, TextAlignment.LEFT);
    FitText(f, MW(reactorMW), 492, bodyTop + h * .702f, 246, h * .093f, white, TextAlignment.RIGHT);
    FuelPanel(f,bodyTop+h*.773f,h*.227f,false);
}
void GasPanel(List<MySprite> f)
{
    float h = bodyBottom - bodyTop;
    for (int i = 0; i < 2; i++)
    {
        float x = i == 0 ? 132 : 380; double value = i == 0 ? hydrogen : oxygen, max = i == 0 ? hydrogenMax : oxygenMax;
        GasIcon(f, i == 0, x, bodyTop + h * .16f, Math.Min(105, h * .23f));
        FitText(f, Pct(value, max), x, bodyTop + h * .40f, 230, h * .28f, Reserve(value, max));
        Bar(f, x, bodyTop + h * .59f, 206, max > 0 ? value / max : 0, Reserve(value, max));
        FitText(f, max > 0 ? Litres(value) : "BRAK ZBIORNIKA", x, bodyTop + h * .72f, 231, h * .12f, white);
    }
    Icon(f, "MyObjectBuilder_Ore/Ice", 43, bodyTop + h * .91f, h * .16f);
    FitText(f, N(Get(stock, "MyObjectBuilder_Ore/Ice")) + " kg", 82, bodyTop + h * .91f, 230, h * .12f, white, TextAlignment.LEFT);
    FitText(f, "GEN " + generatorWorking + "/" + generators.Count, 492, bodyTop + h * .91f, 168, h * .10f, cyan, TextAlignment.RIGHT);
}
string Symbol(string name)
{
    switch (name) { case "Iron": return "Fe"; case "Nickel": return "Ni"; case "Cobalt": return "Co"; case "Silicon": return "Si"; case "Magnesium": return "Mg"; case "Silver": return "Ag"; case "Gold": return "Au"; case "Platinum": return "Pt"; case "Uranium": return "U"; case "Stone": return "ROCK"; case "Ice": return "H2O"; } return name;
}
void InventoryPanel(List<MySprite> f, int category)
{
    var list = rows[category];
    int cols = height < 360 ? 2 : 1, count = Math.Max(1, (list.Count + cols - 1) / cols);
    float width = 484f / cols, h = (bodyBottom - bodyTop - 25) / count;
    FitText(f, "ZAPAS / kg", 496, bodyTop + 8, 460, 20, dim, TextAlignment.RIGHT);
    for (int i = 0; i < list.Count; i++)
    {
        var r = list[i]; float x = 14 + (i / count) * width, y = bodyTop + 25 + (i % count + .5f) * h;
        if (i % 2 == 0) Box(f, x + width / 2, y, width - 4, h - 1, tile);
        Icon(f, r.Key, x + 23, y, Math.Min(38, h * .88f));
        string symbol = category == 1 && r.Name == "Stone" ? "GRAVEL" : Symbol(r.Name);
        FitText(f, symbol, x + 50, y, width * .52f - 68, h * .70f, cyan, TextAlignment.LEFT);
        FitText(f, N(r.Amount) + " kg", x + width - 10, y, width * .48f, h * .78f, r.Amount > 0 ? white : dim, TextAlignment.RIGHT);
    }
}
string TargetLabel(Recipe r)
{
    if (r.Bank >= 3) return r.Label;
    switch (r.Name) {
    case "BulletproofGlass": return "Szklo"; case "Construction": return "Konstrukcja"; case "InteriorPlate": return "Wewnetrzne";
    case "SteelPlate": return "Stalowe"; case "RadioCommunication": return "Radio"; case "GravityGenerator": return "Grawitacja";
    case "SmallTube": return "Male rury"; case "LargeTube": return "Duze rury"; case "PowerCell": return "Ogniwa";
    case "MammalMeatCooked": return "Mieso"; case "InsectMeatCooked": return "Owady";
    }
    return TargetName(r);
}
void TargetsPanel(List<MySprite> f, Screen screen)
{
    int bank = TargetBank(screen.View); var list = banks[bank];
    int cols = height < 360 ? 2 : 1, count = Math.Max(1, (list.Count + cols - 1) / cols);
    float width = 484f / cols, available = bodyBottom - bodyTop, h = (available - 62) / count;
    for (int col = 0; col < cols; col++)
    {
        float x = 14 + col * width;
        FitText(f, "STAN", x + width * .59f, bodyTop + 9, width * .17f, 18, dim, TextAlignment.RIGHT);
        FitText(f, "CEL", x + width * .80f, bodyTop + 9, width * .18f, 18, cyan, TextAlignment.RIGHT);
        FitText(f, "+/-", x + width - 5, bodyTop + 9, width * .16f, 18, dim, TextAlignment.RIGHT);
    }
    for (int i = 0; i < list.Count; i++)
    {
        var r = list[i]; float x = 14 + i / count * width, y = bodyTop + 25 + (i % count + .5f) * h;
        if (i % 2 == 0) Box(f, x + width / 2, y, width - 4, h - 1, tile);
        float icon = Math.Min(32, h * .90f);
        Icon(f, r.Key, x + icon / 2 + 2, y, icon);
        FitText(f, TargetLabel(r), x + icon + 7, y, width * .41f - icon - 8, h * .74f, white, TextAlignment.LEFT);
        double amount = Get(stock, r.Key), make = Get(pending, r.Key), recycle = Get(dismantling, r.Key);
        FitText(f, lastStock < 0 ? "--" : N(amount), x + width * .59f, y, width * .18f, h * .78f, lastStock < 0 ? dim : r.Target <= 0 ? white : amount >= r.Target ? green : amount > 0 ? yellow : red, TextAlignment.RIGHT);
        FitText(f, r.Target > 0 ? N(r.Target) : "OFF", x + width * .80f, y, width * .19f, h * .78f, r.Target > 0 ? cyan : dim, TextAlignment.RIGHT);
        string q = make > 0 ? "+" + N(make) : recycle > 0 ? "-" + N(recycle) : "-";
        FitText(f, q, x + width - 5, y, width * .17f, h * .72f, make > 0 ? cyan : recycle > 0 ? yellow : dim, TextAlignment.RIGHT);
    }
    string error; bool bad = titleErrors.TryGetValue(screen.Block.EntityId, out error);
    string status = bad ? "BLAD LISTY / SPRAWDZ PB" : bank == 2 ? "GOTOWANIE " + (productionOn && foodOn ? "ON" : "OFF") : "MONTAZ " + (productionOn ? "ON" : "OFF") + (bank < 2 ? " / DEM " + (disassembleExcess ? "ON" : "OFF") : "");
    FitText(f, status, 256, bodyBottom - 24, 480, 20, bad ? red : cyan);
    bool blocked = bank<2 && active && recStatus.StartsWith("CZEKA NA TRANSFER");
    FitText(f, blocked ? recStatus.Substring(19) : MachineStatus(bank == 2), 256, bodyBottom - 5, 480, 16, blocked ? yellow : white);
}

void Gear(List<MySprite> f, float x, float y, float size, bool moving)
{
    Circle(f, x, y, size * .78f, cyan); Circle(f, x, y, size * .45f, bg);
    for (int i = 0; i < 8; i++)
    {
        double a = i * Math.PI / 4 + (moving ? now * .7 : 0);
        Vector2 p = new Vector2((float)Math.Cos(a), (float)Math.Sin(a)) * size * .36f;
        f.Add(new MySprite(SpriteType.TEXTURE, "SquareSimple", origin + (new Vector2(x, y) + p) * scale, new Vector2(size * .20f, size * .16f) * scale, cyan, null, TextAlignment.CENTER, (float)a));
    }
}
void ProductionPanel(List<MySprite> f)
{
    float band = bodyBottom - bodyTop;
    for (int i = 0; i < 2; i++)
    {
        float x = i == 0 ? 132 : 380; int working = i == 0 ? assemblerWorking : refineryWorking, total = i == 0 ? assemblers.Count : refineries.Count;
        Gear(f, x, bodyTop + band * .20f, Math.Min(80, band * .32f), working > 0);
        FitText(f, working + "/" + total, x, bodyTop + band * .54f, 228, band * .30f, working > 0 ? green : white);
        FitText(f, i == 0 ? "MONTAZ" : "RAFINERIE", x, bodyTop + band * .77f, 234, band * .13f, dim);
    }
    FitText(f, "CELE: TEKST LCD DANEJ KATEGORII", 256, bodyTop + band * .96f, 474, band * .07f, cyan);
}
void FoodPanel(List<MySprite> f)
{
    float available = bodyBottom - bodyTop;
    FitText(f, "RAZEM " + N(edibleCount) + " SZT.", 256, bodyTop + 17, 474, 30, edibleCount > 0 ? green : dim);
    if (foodRows.Count == 0) { FitText(f, "BRAK JEDZENIA", 256, bodyTop + available * .6f, 474, available * .16f, dim); return; }
    int cols = (height < 360 && foodRows.Count > 6) || (height < 700 && foodRows.Count > 12) ? 2 : 1;
    int count = (foodRows.Count + cols - 1) / cols;
    float width = 484f / cols, h = Math.Min(60, (available - 44) / count);
    for (int i = 0; i < foodRows.Count; i++)
    {
        var r = foodRows[i]; float x = 14 + i / count * width, y = bodyTop + 44 + (i % count + .5f) * h, icon = Math.Min(40, h * .88f);
        if (i % 2 == 0) Box(f, x + width / 2, y, width - 4, h - 1, tile);
        Icon(f, r.Key, x + icon / 2 + 2, y, icon);
        FitText(f, r.Name, x + icon + 8, y, width * .76f - icon - 12, h * .70f, white, TextAlignment.LEFT);
        FitText(f, N(r.Amount), x + width - 8, y, width * .23f, h * .78f, green, TextAlignment.RIGHT);
    }
}
void Overview(List<MySprite> f) { SummaryCells(f, true); }
void ServicePanel(List<MySprite> f) { SummaryCells(f, false); }
void SummaryCells(List<MySprite> f, bool overview)
{
    float h = bodyBottom - bodyTop, row = h / 2;
    bool supplies = true;
    for (int i = 0; i < 4; i++)
    {
        float x = i % 2 == 0 ? 130 : 382, y = bodyTop + (i / 2) * row;
        if (i == 0)
        {
            FitText(f, "BATERIE", x, y + row * .13f, 226, row * .20f, dim);
            Battery(f, x - 5, y + row * .60f, 212, row * .56f);
        }
        else if (i == 1 || i == 2 && supplies)
        {
            bool h2 = i == 1; double amount = h2 ? hydrogen : oxygen, max = h2 ? hydrogenMax : oxygenMax;
            GasIcon(f, h2, x, y + row * .20f, row * .34f);
            FitText(f, Pct(amount, max), x, y + row * .66f, 231, row * .48f, Reserve(amount, max));
        }
        else if (i == 3 && supplies)
        {
            FitText(f, "JEDZENIE", x, y + row * .13f, 226, row * .20f, dim);
            Icon(f, "MyObjectBuilder_ConsumableItem/MealPack_KelpCrisp", x - 77, y + row * .62f, Math.Min(69, row * .65f));
            FitText(f, N(edibleCount), x + 36, y + row * .62f, 150, row * .56f, edibleCount > 0 ? green : red);
        }
        else if (i == 2)
        {
            FitText(f, "CARGO", x, y + row * .13f, 226, row * .20f, dim);
            FitText(f, Pct(cargoUsed, cargoMax), x, y + row * .62f, 231, row * .52f, cyan);
        }
        else
        {
            FitText(f, "MONTAZ", x, y + row * .13f, 226, row * .20f, dim);
            FitText(f, assemblerWorking + "/" + assemblers.Count, x, y + row * .62f, 231, row * .52f, green);
        }
    }
    Box(f, 256, bodyTop + row, 480, 2, tile);
    Box(f, 256, bodyTop + h / 2, 2, h, tile);
}
// These two surfaces belong to Me. All numbers come from the normal
// completed stock count and meter pass, never from a second grid scan.
void PbPower(List<MySprite> f)
{
    float h=height;
    if(energyMax>0) Battery(f,249,h*.25f,358,h*.411f);
    else FitText(f,"BRAK BATERII",256,h*.25f,455,h*.26f,dim);
    FitText(f,reactors.Count==0?"BRAK REAKTORA":pbPower>0?"REAKTOR ON  "+MW(reactorMW):"REAKTOR OFF",
        256,h*.58f,472,h*.188f,reactors.Count==0?dim:pbPower>0?yellow:cyan);
    FuelPanel(f,h*.714f,h*.263f,true);
}
void PbPanel(List<MySprite> f)
{
    float t=bodyTop,h=bodyBottom-t;
    bool tall=h>360;
    float band=tall?.375f:.303f;
    var ink=new Color(12,37,52);
    Box(f,256,t+h*band/2,486,h*band,ink);
    Box(f,256,t+h*band/2,3,h*band,bg);
    for(int i=0;i<2;i++)
    {
        bool a=i==0;
        int n=a?assemblerWorking:refineryWorking;
        float x=a?134:378,px=tall?x:x-76,py=t+h*(tall?.102f:.15f);
        float z=Math.Min(tall?92:68,h*(tall?.16f:.232f));
        if(a)Gear(f,px,py,z,n>0);
        else
        {
            // Refinery silhouette, lit windows show actual activity.
            for(int j=0;j<2;j++)
            {
                float u=px+(j-1)*z*.27f-z*.06f,d=z*(.43f-j*.1f);
                Box(f,u,py-d/2,z*.169f,d,yellow);
                Box(f,u,py-d+z*.092f,z*.18f,z*.046f,ink);
            }
            Box(f,px,py+z*.174f,z*.82f,z*.397f,yellow);
            Box(f,px+z*.31f,py-z*.076f,z*.202f,z*.24f,yellow);
            for(int j=-1;j<2;j++)Box(f,px+j*z*.246f,py+z*.155f,z*.14f,z*.145f,n>0?white:ink);
            Box(f,px,py+z*.389f,z*.96f,z*.074f,yellow);
        }
        // OFF counts disabled blocks only. Idle machines do not trigger this warning.
        int off=a?pbOff:pbROff;
        if(off>0){
            FitText(f,"OFF",x+82,t+h*(tall?.073f:.069f),62,h*(tall?.049f:.075f),yellow);
            FitText(f,off.ToString(),x+82,t+h*(tall?.139f:.148f),62,h*(tall?.069f:.085f),yellow);
        }
        bool compact=!tall&&off>0;
        if(!tall)x+=35;
        FitText(f,n+"/"+(a?assemblers.Count:refineries.Count),compact?x-32:x,t+h*(tall?.241f:.107f),tall?216:compact?88:150,h*(tall?.099f:.157f),n>0?green:white);
        FitText(f,a?"MASZYNY":"RAFINERIE",x,t+h*(tall?.327f:.232f),tall?207:153,h*(tall?.055f:.081f),dim);
    }
    t+=h*band; h*=1-band;
    for(int j=0;j<3;j++)
    {
        int n=j==0?assemblerWorking-foodWorking-pbDem:j==1?pbDem:foodWorking;
        FitText(f,(j==0?"MON ":j==1?"DEM ":"FOOD ")+n,93+163*j,t+h*.096f,151,h*.12f,n>0?cyan:dim);
    }
    Box(f,256,t+h*.193f,478,2,ink);
    double p=cargoMax>0?cargoUsed/cargoMax:0;
    Color c=p>=.95?red:p>=.8?yellow:cyan;
    FitText(f,"CARGO",76,t+h*.329f,122,h*.14f,white);
    FitText(f,cargo.Count+" MAG",250,t+h*.329f,164,h*.109f,dim);
    FitText(f,Pct(cargoUsed,cargoMax),414,t+h*.318f,154,h*.18f,c);
    float y=t+h*.468f;
    Box(f,256,y,476,h*.085f,ink);
    float fill=476*(float)Clamp(p,0,1);
    Box(f,18+fill/2,y,fill,h*.085f,c);
    for(int j=1;j<10;j++)Box(f,18+j*47.6f,y,3,h*.086f,bg);
    bool sort=active&&sortOn;
    FitText(f,sort?"SORT ON":"SORT OFF",104,t+h*.654f,181,h*.125f,sort?green:yellow);
    FitText(f,"TRANSFERY "+moves,350,t+h*.654f,275,h*.12f,white);
    Box(f,256,t+h*.877f,486,h*.218f,ink);
    FitText(f,!configOk?"BLAD DANYCH":!active?"STOP":refineryNote,158,t+h*.877f,276,h*.118f,!configOk?red:!active||refineryIssue?yellow:white);
    FitText(f,"MAX "+N(refineryKg)+" kg",405,t+h*.877f,170,h*.105f,cyan);
}
void SolarPanel(List<MySprite> f)
{
    float h = bodyBottom - bodyTop;
    Icon(f, "MyObjectBuilder_Component/SolarCell", 256, bodyTop + h * .22f, Math.Min(150, h * .38f));
    FitText(f, MW(solarMW), 256, bodyTop + h * .58f, 474, h * .23f, yellow);
    FitText(f, solarWorking + "/" + solarCount + " PANELE", 256, bodyTop + h * .82f, 474, h * .12f, white);
    FitText(f, "DOSTEPNE " + MW(solarAvailable), 256, bodyTop + h * .96f, 474, h * .09f, dim);
}


void ReadIrrigation()
{
    irrigationIce = 0; irrigationLevel = irrigationBad = 0; irrigationName = "";
    foreach (var b in irrigation)
    {
        if (!Own(b) || Has(b, IgnoreTag)) continue;
        var inv = b.GetInventory(0); double ice = inv == null ? 0 : (double)inv.GetItemAmount(MyItemType.MakeOre("Ice"));
        irrigationIce += ice;
        int level = !b.IsWorking ? 3 : ice <= irrigationCritical ? 2 : ice <= irrigationLow ? 1 : 0;
        if (level > 0) irrigationBad++;
        if (level > irrigationLevel) { irrigationLevel = level; irrigationName = b.CustomName; }
    }
}
string IrrigationText()
{
    return irrigationLevel == 3 ? "FARMA: NAWADNIANIE NIE DZIALA" : irrigationLevel == 2 ? "FARMA: KRYTYCZNIE MALO LODU" : irrigationLevel == 1 ? "FARMA: UZUPELNIJ LOD" : irrigation.Count == 0 ? "BRAK IRRIGATION SYSTEM" : "FARMA: LOD OK";
}
void IrrigationPanel(List<MySprite> f)
{
    float h = bodyBottom - bodyTop;
    Icon(f, "MyObjectBuilder_Ore/Ice", 90, bodyTop + h * .21f, Math.Min(120, h * .3f));
    FitText(f, N(irrigationIce) + " kg", 310, bodyTop + h * .21f, 340, h * .24f, irrigationLevel >= 2 ? red : irrigationLevel == 1 ? yellow : cyan);
    FitText(f, "LOD / " + irrigation.Count + " URZADZEN", 256, bodyTop + h * .41f, 480, h * .12f, white);
    Box(f, 256, bodyTop + h * .53f, 476, 8, irrigationLevel >= 2 ? red : irrigationLevel == 1 ? yellow : green);
    FitText(f, irrigationLevel > 0 ? irrigationName : IrrigationText(), 256, bodyTop + h * .65f, 480, h * .14f, irrigationLevel >= 2 ? red : irrigationLevel == 1 ? yellow : green);
    FitText(f, "UZUPELNIJ < " + N(irrigationLow) + " kg / SZT.", 256, bodyTop + h * .82f, 480, h * .11f, yellow);
    FitText(f, "KRYTYCZNY <= " + N(irrigationCritical) + " kg", 256, bodyTop + h * .96f, 480, h * .10f, red);
}
int BottleKind(MyItemType t)
{
    return t.TypeId == "MyObjectBuilder_OxygenContainerObject" && t.SubtypeId == "OxygenBottle" ? 1 : t.TypeId == "MyObjectBuilder_GasContainerObject" && t.SubtypeId == "HydrogenBottle" ? 2 : 0;
}
int TankKind(IMyGasTank t)
{
    if (!BottleAccess(t)) return 0;
    bool h = Has(t, "[H2]"), o = Has(t, "[O2]"); string sub = t.BlockDefinition.SubtypeId ?? "";
    IMyResourceStorageComponent storage;
    if (t.Components != null && t.Components.TryGet<IMyResourceStorageComponent>(out storage) && storage != null)
    { h = storage.IsResourceStorage(MyDefinitionId.Parse("MyObjectBuilder_GasProperties/Hydrogen")); o = storage.IsResourceStorage(MyDefinitionId.Parse("MyObjectBuilder_GasProperties/Oxygen")); }
    if (!h && !o) { h = sub.IndexOf("Hydrogen", StringComparison.OrdinalIgnoreCase) >= 0; o = sub.Length == 0 || sub.IndexOf("Oxygen", StringComparison.OrdinalIgnoreCase) >= 0 || sub == "LargeBlockSmallTank" || sub == "SmallBlockSmallTank"; }
    return h == o ? 0 : h ? 2 : 1;
}
bool BottleAccess(IMyTerminalBlock b) { return Usable(b) && b.HasPlayerAccess(Me.OwnerId); }
bool BottleGas(IMyGasTank t, double extra)
{
    if (!BottleAccess(t) || !t.IsWorking || TankKind(t) == 0) return false;
    double need = extra + 1; var list = new List<MyInventoryItem>(); t.GetInventory(0).GetItems(list);
    foreach (var it in list) if (BottleKind(it.Type) == TankKind(t)) need += (double)it.Amount * (TankKind(t) == 2 ? 400 : 40);
    return t.Capacity * t.FilledRatio >= need;
}
bool BottleMove(IMyTerminalBlock from, IMyInventory src, IMyTerminalBlock to, IMyInventory dst, MyInventoryItem it, double amount)
{
    if (!BottleAccess(from) || !BottleAccess(to) || !src.CanTransferItemTo(dst, it.Type) || !dst.CanItemsBeAdded((MyFixedPoint)amount, it.Type)) return false;
    double before = (double)src.GetItemAmount(it.Type);
    src.TransferItemTo(dst, it, (MyFixedPoint)amount);
    return (double)src.GetItemAmount(it.Type) < before;
}
void StartBottleRefill(IMyGasTank t)
{
    Remember(t); t.AutoRefillBottles = true; t.RefillBottles(); bottleTank = t; bottleReady = now + 3;
    bottleStatus = "NAPELNIAM / " + t.CustomName;
}
void BottleTick()
{
    var expired = new List<string>();
    foreach (var pair in bottleCooldown) if (now >= pair.Value) expired.Add(pair.Key);
    foreach (var key in expired) bottleCooldown.Remove(key);
    if (bottleTank != null)
    {
        var t = bottleTank;
        if (!BottleAccess(t)) { bottleTank = null; bottleStatus = "ZBIORNIK NIEDOSTEPNY"; return; }
        if (!t.IsWorking || t.FilledRatio <= 0) { bottleReady = now + 3; bottleStatus = "CZEKAM NA GAZ / PRAD"; return; }
        if (now < bottleReady) { t.RefillBottles(); return; }
        var list = new List<MyInventoryItem>(); var inv = t.GetInventory(0); inv.GetItems(list);
        foreach (var it in list)
        {
            if (BottleKind(it.Type) != TankKind(t)) continue;
            foreach (var dst in cargo)
            {
                if (!BottleAccess(dst.Block) || EmptyCargo(dst.Block) || CargoCategory(dst.Block) != 3) continue;
                double free = (double)(dst.Inv.MaxVolume - dst.Inv.CurrentVolume), volume = it.Type.GetItemInfo().Volume;
                double count = Math.Min((double)it.Amount, Math.Floor(free / Math.Max(.000001, volume)));
                var previous = new List<MyInventoryItem>(); dst.Inv.GetItems(previous);
                if (count < 1 || !BottleMove(t, inv, dst.Block, dst.Inv, it, count)) continue;
                var returned = new List<MyInventoryItem>(); dst.Inv.GetItems(returned);
                foreach (var item in returned) if (item.Type == it.Type)
                {
                    double before = 0; foreach (var old in previous) if (old.ItemId == item.ItemId) before = (double)old.Amount;
                    if ((double)item.Amount > before) bottleCooldown[dst.Block.EntityId + "/" + item.ItemId] = now + bottleInterval;
                }
                bottleStatus = "POWROT DO FOOD"; return;
            }
            bottleStatus = "BRAK ODBIORU FOOD / CONVEYOR"; return;
        }
        bottleTank = null; bottleStatus = "CYKL ZAKONCZONY";
    }
    // Recover bottles left inside a tank after STOP/recompile before accepting a new batch.
    foreach (var t in tanks)
    {
        if (!BottleGas(t, 0)) continue;
        var list = new List<MyInventoryItem>(); t.GetInventory(0).GetItems(list);
        foreach (var it in list) if (BottleKind(it.Type) == TankKind(t)) { StartBottleRefill(t); return; }
        if (!Budget()) return;
    }
    foreach (var src in cargo)
    {
        if (!BottleAccess(src.Block) || EmptyCargo(src.Block) || CargoCategory(src.Block) != 3) continue;
        var list = new List<MyInventoryItem>(); src.Inv.GetItems(list);
        foreach (var it in list)
        {
            int kind = BottleKind(it.Type); double due;
            if (kind == 0 || bottleCooldown.TryGetValue(src.Block.EntityId + "/" + it.ItemId, out due) && now < due) continue;
            foreach (var t in tanks)
            {
                double amount = Math.Min(20, (double)it.Amount);
                if (BottleAccess(t)) amount = Math.Min(amount, Math.Floor((double)(t.GetInventory(0).MaxVolume - t.GetInventory(0).CurrentVolume) / Math.Max(.000001, it.Type.GetItemInfo().Volume)));
                if (amount < 1) continue;
                if (TankKind(t) != kind || !BottleGas(t, amount * (kind == 2 ? 400 : 40))) continue;
                if (!BottleMove(src.Block, src.Inv, t, t.GetInventory(0), it, amount)) continue;
                StartBottleRefill(t); return;
            }
            bottleStatus = "BUTLE: BRAK ZBIORNIKA / GAZU / DROGI";
        }
        if (!Budget()) return;
    }
}

// BEGIN INSTALLED CATALOG - generated from normal Assembler / FoodProcessor classes
readonly string[] types = { "Component", "Ingot", "ConsumableItem", "PhysicalObject", "SeedItem", "PhysicalGunObject", "AmmoMagazine", "OxygenContainerObject", "GasContainerObject", "Datapad" };
string CatalogKey(string key)
{
    return "MyObjectBuilder_" + types[key[0] - '0'] + key.Substring(1);
}
string[] catalog;
int rowPos;
bool LoadCatalog()
{
    if (catalog==null)
    {
        foreach (string key in "2/ClangCola|2/CosmicCoffee|2/Fruit|2/InsectMeatCooked|2/InsectMeatRaw|2/MammalMeatCooked|2/MammalMeatRaw|2/MealPack_BananaBeef|2/MealPack_Burrito|2/MealPack_Chili|2/MealPack_ClangCrunchies|2/MealPack_Curry|2/MealPack_Dumplings|2/MealPack_ExpiredSlop|2/MealPack_Flatbread|2/MealPack_FoodPaste|2/MealPack_FrontierStew|2/MealPack_FruitBar|2/MealPack_FruitPastry|2/MealPack_GardenSlaw|2/MealPack_GreenPellets|2/MealPack_Hardtack|2/MealPack_KelpCrisp|2/MealPack_Lasagna|2/MealPack_Ramen|2/MealPack_RedPellets|2/MealPack_SearedSabiroid|2/MealPack_Spaghetti|2/MealPack_SteakDinner|2/MealPack_SynthLoaf|2/MealPack_Unknown|2/MealPack_VeggieBurger|2/Mushrooms|2/Vegetables|3/Algae|3/Grain|4/Fruit|4/Grain|4/Mushrooms|4/Vegetables".Split('|')) foodTypes.Add(CatalogKey(key));
        foreach (string key in "2/ClangCola|2/CosmicCoffee|2/Fruit|2/InsectMeatCooked|2/MammalMeatCooked|2/MealPack_BananaBeef|2/MealPack_Burrito|2/MealPack_Chili|2/MealPack_ClangCrunchies|2/MealPack_Curry|2/MealPack_Dumplings|2/MealPack_Flatbread|2/MealPack_FoodPaste|2/MealPack_FrontierStew|2/MealPack_FruitBar|2/MealPack_FruitPastry|2/MealPack_GardenSlaw|2/MealPack_GreenPellets|2/MealPack_Hardtack|2/MealPack_KelpCrisp|2/MealPack_Lasagna|2/MealPack_Ramen|2/MealPack_RedPellets|2/MealPack_SearedSabiroid|2/MealPack_Spaghetti|2/MealPack_SteakDinner|2/MealPack_SynthLoaf|2/MealPack_Unknown|2/MealPack_VeggieBurger|2/Mushrooms|2/Vegetables".Split('|')) edibleTypes.Add(CatalogKey(key));
    const string data = @"
0/Construction;ConstructionComponent;1;0;;1/Iron=8
0/Girder;GirderComponent;1;0;;1/Iron=6
0/MetalGrid;MetalGrid;1;0;;1/Iron=12|1/Nickel=5|1/Cobalt=3
0/InteriorPlate;InteriorPlate;1;0;;1/Iron=3
0/SteelPlate;SteelPlate;1;0;;1/Iron=21
0/SmallTube;SmallTube;1;0;;1/Iron=5
0/LargeTube;LargeTube;1;0;;1/Iron=30
0/Motor;MotorComponent;1;0;;1/Iron=20|1/Nickel=5
0/Display;Display;1;0;;1/Iron=1|1/Silicon=5
0/BulletproofGlass;BulletproofGlass;1;0;;1/Silicon=15
0/Computer;ComputerComponent;1;0;;1/Iron=0.5|1/Silicon=0.2
0/Reactor;ReactorComponent;1;0;;1/Stone=20|1/Iron=15|1/Silver=5
0/Thrust;ThrustComponent;1;0;;1/Iron=30|1/Cobalt=10|1/Gold=1|1/Platinum=0.4
0/GravityGenerator;GravityGeneratorComponent;1;0;;1/Iron=600|1/Cobalt=220|1/Silver=5|1/Gold=10
0/Medical;MedicalComponent;1;0;;1/Iron=60|1/Nickel=70|1/Silver=20
0/RadioCommunication;RadioCommunicationComponent;1;0;;1/Iron=8|1/Silicon=1
0/Detector;DetectorComponent;1;0;;1/Iron=5|1/Nickel=15
0/Explosives;ExplosivesComponent;1;0;;1/Silicon=0.5|1/Magnesium=2
0/SolarCell;SolarCell;1;0;;1/Nickel=3|1/Silicon=6
0/PowerCell;PowerCell;1;0;;1/Iron=10|1/Silicon=1|1/Nickel=2
0/Superconductor;Superconductor;1;0;;1/Iron=10|1/Gold=2
7/OxygenBottle;Position0010_OxygenBottle;1;3;Butla O2;1/Iron=80|1/Silicon=10|1/Nickel=30
8/HydrogenBottle;Position0020_HydrogenBottle;1;3;Butla H2;1/Iron=80|1/Silicon=10|1/Nickel=30
2/Medkit;Position0021_Medkit;1;3;Medkit;1/Iron=4.5|1/Silicon=2.75|1/Nickel=1.75
2/Powerkit;Position0022_Powerkit;1;3;Powerkit;1/Iron=6|1/Silicon=1.25|1/Nickel=1.75
9/Datapad;Position0030_Datapad;1;3;Datapad;1/Iron=1|1/Silicon=5|1/Nickel=1
0/Canvas;Position0040_Canvas;1;0;;1/Iron=2|1/Silicon=35
5/FlareGunItem;Position0000_FlareGun;1;4;FlareGun;1/Iron=1|1/Silicon=0.4|1/Nickel=0.2
6/FlareClip;Position0000_FlareGunMagazine;1;5;FlareClip;1/Iron=0.2|1/Nickel=0.05|1/Magnesium=0.17
6/FlareBox;Position0071_FlareBox;1;5;FlareBox;1/Iron=0.6|1/Nickel=0.15|1/Magnesium=0.5
6/FireworksBoxBlue;Position0060_FireworksBoxBlue;1;5;Fajerwerki Blue;1/Iron=0.6|1/Nickel=0.15|1/Magnesium=0.5
6/FireworksBoxGreen;Position0061_FireworksBoxGreen;1;5;Fajerwerki Green;1/Iron=0.6|1/Nickel=0.15|1/Magnesium=0.5
6/FireworksBoxRed;Position0062_FireworksBoxRed;1;5;Fajerwerki Red;1/Iron=0.6|1/Nickel=0.15|1/Magnesium=0.5
6/FireworksBoxYellow;Position0063_FireworksBoxYellow;1;5;Fajerwerki Yellow;1/Iron=0.6|1/Nickel=0.15|1/Magnesium=0.5
6/FireworksBoxPink;Position0064_FireworksBoxPink;1;5;Fajerwerki Pink;1/Iron=0.6|1/Nickel=0.15|1/Magnesium=0.5
6/FireworksBoxRainbow;Position0065_FireworksBoxRainbow;1;5;Fajerwerki Rainbow;1/Iron=0.6|1/Nickel=0.15|1/Magnesium=0.5
5/SemiAutoPistolItem;Position0010_SemiAutoPistol;1;4;S-10;1/Iron=1|1/Nickel=0.3
5/FullAutoPistolItem;Position0020_FullAutoPistol;1;4;S-20A;5/SemiAutoPistolItem=1|1/Cobalt=0.5
5/ElitePistolItem;Position0030_EliteAutoPistol;1;4;S-10E;5/SemiAutoPistolItem=1|1/Silver=1|1/Platinum=0.25
5/AutomaticRifleItem;Position0040_AutomaticRifle;1;4;MR-20;1/Iron=3|1/Silicon=1|1/Nickel=1|1/Cobalt=1
5/RapidFireAutomaticRifleItem;Position0050_RapidFireAutomaticRifle;1;4;MR-50A;5/AutomaticRifleItem=1|1/Nickel=2|1/Cobalt=1
5/PreciseAutomaticRifleItem;Position0060_PreciseAutomaticRifle;1;4;MR-8P;5/AutomaticRifleItem=1|1/Cobalt=1|1/Silver=1
5/UltimateAutomaticRifleItem;Position0070_UltimateAutomaticRifle;1;4;MR-30E;5/AutomaticRifleItem=1|1/Cobalt=1|1/Nickel=2|1/Silver=1|1/Platinum=0.5
5/BasicHandHeldLauncherItem;Position0080_BasicHandHeldLauncher;1;4;Wyrzutnia;1/Iron=20|1/Silicon=8|1/Nickel=10|1/Cobalt=5
5/AdvancedHandHeldLauncherItem;Position0090_AdvancedHandHeldLauncher;1;4;Wyrzutnia PRO;5/BasicHandHeldLauncherItem=1|1/Platinum=0.75
5/AngleGrinderItem;Position0010_AngleGrinder;1;3;Szlifierka 1;1/Iron=6|1/Silicon=2|1/Nickel=2
5/AngleGrinder2Item;Position0020_AngleGrinder2;1;3;Szlifierka 2;5/AngleGrinderItem=1|1/Cobalt=1
5/AngleGrinder3Item;Position0030_AngleGrinder3;1;3;Szlifierka 3;5/AngleGrinder2Item=1|1/Silver=1
5/AngleGrinder4Item;Position0040_AngleGrinder4;1;3;Szlifierka 4;5/AngleGrinder3Item=1|1/Platinum=1
5/HandDrillItem;Position0050_HandDrill;1;3;Wiertarka 1;1/Iron=8|1/Silicon=3|1/Nickel=3
5/HandDrill2Item;Position0060_HandDrill2;1;3;Wiertarka 2;5/HandDrillItem=1|1/Cobalt=1.5
5/HandDrill3Item;Position0070_HandDrill3;1;3;Wiertarka 3;5/HandDrill2Item=1|1/Silver=1
5/HandDrill4Item;Position0080_HandDrill4;1;3;Wiertarka 4;5/HandDrill3Item=1|1/Platinum=1
5/WelderItem;Position0090_Welder;1;3;Spawarka 1;1/Iron=5|1/Silicon=3|1/Nickel=1
5/Welder2Item;Position0100_Welder2;1;3;Spawarka 2;5/WelderItem=1|1/Cobalt=1.5
5/Welder3Item;Position0110_Welder3;1;3;Spawarka 3;5/Welder2Item=1|1/Silver=1
5/Welder4Item;Position0120_Welder4;1;3;Spawarka 4;5/Welder3Item=1|1/Platinum=1
6/SemiAutoPistolMagazine;Position0010_SemiAutoPistolMagazine;1;5;S-10 ammo;1/Iron=0.25|1/Nickel=0.05|1/Magnesium=0.05
6/FullAutoPistolMagazine;Position0020_FullAutoPistolMagazine;1;5;S-20A ammo;1/Iron=0.5|1/Nickel=0.1|1/Magnesium=0.1
6/ElitePistolMagazine;Position0030_ElitePistolMagazine;1;5;S-10E ammo;1/Iron=0.3|1/Nickel=0.1|1/Magnesium=0.1
6/AutomaticRifleGun_Mag_20rd;Position0040_AutomaticRifleGun_Mag_20rd;1;5;MR-20 ammo;1/Iron=0.8|1/Nickel=0.2|1/Magnesium=0.15
6/RapidFireAutomaticRifleGun_Mag_50rd;Position0050_RapidFireAutomaticRifleGun_Mag_50rd;1;5;MR-50A ammo;1/Iron=2|1/Nickel=0.5|1/Magnesium=0.4
6/PreciseAutomaticRifleGun_Mag_5rd;Position0060_PreciseAutomaticRifleGun_Mag_5rd;1;5;MR-8P ammo;1/Iron=1|1/Nickel=0.3|1/Magnesium=0.25
6/UltimateAutomaticRifleGun_Mag_30rd;Position0070_UltimateAutomaticRifleGun_Mag_30rd;1;5;MR-30E ammo;1/Iron=1.2|1/Nickel=0.4|1/Magnesium=0.25
6/AntiPersonnelTurret_Mag;Position0075_AntiPersonnelTurretMagazine;1;5;AP turret;1/Iron=20|1/Nickel=2|1/Magnesium=1
6/NATO_25x184mm;Position0080_NATO_25x184mmMagazine;1;5;Gatling 25 mm;1/Iron=40|1/Nickel=5|1/Magnesium=3
6/AutocannonClip;Position0090_AutocannonClip;1;5;AutocannonClip;1/Iron=25|1/Nickel=3|1/Magnesium=2
6/Missile200mm;Position0100_Missile200mm;1;5;Rakieta 200 mm;1/Iron=55|1/Nickel=7|1/Silicon=0.2|1/Magnesium=1.2
6/Missile200mmHoming;Position0101_Missile200mmHoming;1;5;Rakieta homing;1/Iron=55|1/Nickel=7|1/Silicon=0.3|1/Uranium=0.1|1/Platinum=0.04|1/Magnesium=0.8
6/MediumCalibreAmmo;Position0110_MediumCalibreAmmo;1;5;Assault shell;1/Iron=15|1/Nickel=2|1/Magnesium=1.2
6/LargeCalibreAmmo;Position0120_LargeCalibreAmmo;1;5;Artillery shell;1/Iron=60|1/Nickel=8|1/Magnesium=5|1/Uranium=0.1
6/SmallRailgunAmmo;Position0130_SmallRailgunAmmo;1;5;Railgun S;1/Iron=4|1/Nickel=0.5|1/Silicon=5|1/Uranium=0.2
6/LargeRailgunAmmo;Position0140_LargeRailgunAmmo;1;5;Railgun L;1/Iron=20|1/Nickel=3|1/Silicon=30|1/Uranium=1
6/Torpedo;Position0200_Torpedo;1;5;Torpedo;1/Iron=400|1/Nickel=30|1/Silicon=1|1/Uranium=1|1/Platinum=1|1/Magnesium=10
6/Torpedo_Seeking;Position0210_Torpedo_Seeking;1;5;Torpedo_Seeking;1/Iron=400|1/Nickel=30|1/Silicon=1|1/Uranium=1|1/Platinum=2|1/Magnesium=5
6/Torpedo_Heavy;Position0220_Torpedo_Heavy;1;5;Torpedo_Heavy;1/Iron=400|1/Nickel=30|1/Silicon=1|1/Uranium=2|1/Platinum=1|1/Magnesium=20
6/Torpedo_Piercing;Position0230_Torpedo_Piercing;1;5;Torpedo_Piercing;1/Iron=400|1/Nickel=30|1/Silicon=1|1/Uranium=3|1/Platinum=1|1/Magnesium=5
2/MammalMeatCooked;Position0010_CookMammalMeat;1;2;;2/MammalMeatRaw=1
2/InsectMeatCooked;Position0020_CookSpiderMeat;1;2;;2/InsectMeatRaw=1
2/MealPack_KelpCrisp;Position0030_MealPack_KelpCrisp;1;2;;3/Algae=4
2/MealPack_FruitBar;Position0040_MealPack_FruitBar;1;2;;3/Grain=1|2/Fruit=1
2/MealPack_GardenSlaw;Position0050_MealPack_GardenSlaw;1;2;;2/Vegetables=2|2/Fruit=1
2/MealPack_RedPellets;Position0060_MealPack_RedPellets;1;2;;2/Fruit=2|2/Vegetables=1
2/MealPack_Chili;Position0070_MealPack_Chili;1;2;;2/Vegetables=3|2/Fruit=1
2/MealPack_Flatbread;Position0080_MealPack_Flatbread;1;2;;3/Grain=1|2/Vegetables=1|2/Fruit=1
2/MealPack_Ramen;Position0090_MealPack_Ramen;1;2;;3/Grain=1|2/Vegetables=1|3/Algae=2
2/MealPack_FruitPastry;Position0100_MealPack_FruitPastry;1;2;;3/Grain=2|2/Fruit=2
2/MealPack_VeggieBurger;Position0110_MealPack_VeggieBurger;1;2;;3/Grain=1|2/Vegetables=2|2/Mushrooms=1
2/MealPack_Curry;Position0120_MealPack_Curry;1;2;;3/Grain=1|2/Vegetables=1|2/Fruit=2
2/MealPack_GreenPellets;Position0130_MealPack_GreenPellets;1;2;;2/Vegetables=1|3/Algae=2|2/InsectMeatCooked=1
2/MealPack_Dumplings;Position0140_MealPack_Dumplings;1;2;;3/Grain=2|2/Vegetables=1|2/Mushrooms=1
2/MealPack_Spaghetti;Position0150_MealPack_Spaghetti;1;2;;3/Grain=3|2/Vegetables=1|2/Mushrooms=1
2/MealPack_Lasagna;Position0160_MealPack_Lasagna;1;2;;3/Grain=2|2/Vegetables=1|2/MammalMeatCooked=1
2/MealPack_Burrito;Position0170_MealPack_Burrito;1;2;;3/Grain=2|2/Vegetables=2|2/MammalMeatCooked=1
2/MealPack_FrontierStew;Position0180_MealPack_FrontierStew;1;2;;3/Grain=1|2/Mushrooms=2|3/Algae=2|2/InsectMeatCooked=1
2/MealPack_SearedSabiroid;Position0190_MealPack_SearedSabiroid;1;2;;3/Grain=1|2/Vegetables=1|2/Mushrooms=1|3/Algae=1|2/InsectMeatCooked=1
2/MealPack_SteakDinner;Position0200_MealPack_SteakDinner;1;2;;3/Grain=1|2/Vegetables=1|2/Mushrooms=1|2/Fruit=1|2/MammalMeatCooked=1
4/Fruit;Position0010_Seeds_Fruit;1;-1;;2/Fruit=1
4/Grain;Position0020_Seeds_Grain;1;-1;;3/Grain=1
4/Vegetables;Position0030_Seeds_Vegetables;1;-1;;2/Vegetables=1
4/Mushrooms;Position0040_Spores_Mushrooms;1;-1;;2/Mushrooms=1
";
        catalog=data.Split('\n'); return false;
    }
    for(int i=0;i<6 && rowPos<catalog.Length && Budget();i++)
    {
        string line=catalog[rowPos++];
        if (string.IsNullOrWhiteSpace(line)) continue;
        var p = line.Trim().Split(';');
        AddRecipe(CatalogKey(p[0]), p[1], double.Parse(p[2], System.Globalization.CultureInfo.InvariantCulture), int.Parse(p[3]), p[4], p[5]);
    }
    if(rowPos<catalog.Length) return false;
    catalog=null; return true;
}
// END INSTALLED CATALOG
