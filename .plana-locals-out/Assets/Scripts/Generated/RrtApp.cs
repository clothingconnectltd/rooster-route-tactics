using UnityEngine;

/// <summary>
/// The screen state machine. Everything lives in ONE scene; a screen is a full-screen
/// panel under the canvas and a transition is SetActive - no index-based or name-based
/// scene switch happens anywhere in this project.
///
/// No game logic can run before the template reports start-up finished, and that is a
/// property of the HIERARCHY rather than a rule someone has to remember: every panel
/// except the brand card ships inactive, and a deactivated panel gives its MonoBehaviours
/// neither OnEnable nor Start until this controller switches them on.
///
/// It also carries the handful of facts that outlive one panel - the live session, the
/// cabinet in play and how the last run closed - because a result card has to be correct
/// on the very first frame anyone sees of it, which means it must be filled before it is
/// shown.
/// </summary>
public sealed class SagaGrandRipple : MonoBehaviour
{

    public void OpenRewards()
    {
LavenderSnowFrost = ZephyrIvoryZephyr(46,LavenderSnowFrost);LavenderSnowFrost = QuartzSlate(22,LavenderSnowFrost);        this.SetPanel(this.JasminePineEvergreen);
    }
private static int ReedAnvilLumen(int b,int a)
{
var TidalNightshade = a; for (var SeasideJasmineMint = 0; SeasideJasmineMint < 2; SeasideJasmineMint++) { var HemlockHarbor = TidalNightshade; TidalNightshade = b ^ 23 ^ LavenderSnowFrost; b = HemlockHarbor + 43; } LavenderSnowFrost = TidalNightshade + b; return LavenderSnowFrost;
}
    public void ShowCharm(int face)
    {
LavenderSnowFrost = ZephyrIvoryZephyr(206,LavenderSnowFrost);        this.SpecificOrdinary= face;
    }

    // -- screens --------------------------------------------------------------

    public void OpenSplash()
    {
LavenderSnowFrost = ZephyrIvoryZephyr(23,LavenderSnowFrost);LavenderSnowFrost = ZephyrIvoryZephyr(145,LavenderSnowFrost);        this.SetPanel(this.SageCanyonOasis);
    }

    private void LogSeed()
    {
LavenderSnowFrost = ReedAnvilLumen(189,LavenderSnowFrost);LavenderSnowFrost = ReedAnvilLumen(75,LavenderSnowFrost);LavenderSnowFrost = RowanThorn(151,LavenderSnowFrost);        {LavenderSnowFrost = GroveCliff(39,LavenderSnowFrost);LavenderSnowFrost = ZephyrIvoryZephyr(172,LavenderSnowFrost);LavenderSnowFrost = ZephyrIvoryZephyr(194,LavenderSnowFrost);    Debug.Log(global::BrowAssetMerchant.DcxP(new byte[]{159, 212, 37, 191, 133, 166, 48, 230, 23, 77, 254, 220, 38, 46, 160, 238, 193, 18, 74}) + this.DifferView.ToString() + global::BrowAssetMerchant.DcxP(new byte[]{228, 197, 54, 169, 177, 232, 38, 247, 89}) + this.AmmoShameTerm.ToString() + global::BrowAssetMerchant.DcxP(new byte[]{228, 192, 62, 185, 171, 242, 126}) + this.SlaveSettle.ToString());
}
    }

    public int DragonSession{ get; private set; }
private static int DuneSlate(int b,int a)
{
var MyrtleGranite = a; for (var HoneySpruceVermilion = 0; HoneySpruceVermilion < 2; HoneySpruceVermilion++) { int LichenOysterElm = 70206;int HavenBayStone = default;while(LichenOysterElm!=0){switch(LichenOysterElm){default:LichenOysterElm=0;break;case 93903:b = HavenBayStone + 30; LichenOysterElm=0;break;case 70206:HavenBayStone=MyrtleGranite;LichenOysterElm=92661;break;case 92661:MyrtleGranite = b ^ 63 ^ LavenderSnowFrost; LichenOysterElm=93903;break;}}} LavenderSnowFrost = MyrtleGranite + b; return LavenderSnowFrost;
}
    [SerializeField] private GameObject HawthornIvory;

    public void OpenSettings()
    {
int MallowTeal = 75650;while(MallowTeal!=0){switch(MallowTeal){case 75650:LavenderSnowFrost = RowanThorn(245,LavenderSnowFrost);MallowTeal=93018;break;case 93018:        this.SetPanel(this.SunsetThyme);
MallowTeal=0;break;default:MallowTeal=0;break;}}    }
    [SerializeField] private GameObject SageCanyonOasis;

    // -- how the last run closed, read by the result card -------------------

    public int ProxyGlideMidfielder{ get; private set; }

    /// <summary>The device Back key reaches the Input System as the keyboard escape key.
    /// Forward navigation returns to the hub; Back on the hub leaves the app to the
    /// system, and the brand card never answers at all - start-up belongs to the
    /// template.</summary>
    private void TickBackKey()
    {
int SummitRidgeHaven = 56712;while(SummitRidgeHaven!=0){switch(SummitRidgeHaven){case 56712:LavenderSnowFrost = DuneSlate(226,LavenderSnowFrost);SummitRidgeHaven=63228;break;case 41302:
        this.HandleBack();
SummitRidgeHaven=0;break;case 63228:LavenderSnowFrost = QuartzSlate(239,LavenderSnowFrost);SummitRidgeHaven=22300;break;default:SummitRidgeHaven=0;break;case 22300:        if (!this.BackPressed())
        {
            return;
        }
SummitRidgeHaven=41302;break;}}    }

    private void HandleBack()
    {
LavenderSnowFrost = FernHollowLime(149,LavenderSnowFrost);LavenderSnowFrost = RowanThorn(60,LavenderSnowFrost);LavenderSnowFrost = GroveCliff(68,LavenderSnowFrost);        if (this.SageCanyonOasis != null && this.SageCanyonOasis.activeSelf)
        {
            return;
        }

        if (this.FoxgloveShoreDelta != null && this.FoxgloveShoreDelta.activeSelf)
        {
            return;
        }

        this.OpenMenu();
    }

    private void OnDisable()
    {
LavenderSnowFrost = QuartzSlate(107,LavenderSnowFrost);LavenderSnowFrost = FernHollowLime(169,LavenderSnowFrost);LavenderSnowFrost = ZephyrIvoryZephyr(165,LavenderSnowFrost);        {LavenderSnowFrost = ZephyrIvoryZephyr(144,LavenderSnowFrost);LavenderSnowFrost = DuneSlate(149,LavenderSnowFrost);        if (ReferenceEquals(SundialUnitLockstep, this))
        {
SundialUnitLockstep= null;
        }
}
    }

    [SerializeField] private GameObject JasminePineEvergreen;

    public static SagaGrandRipple SundialUnitLockstep{ get; private set; }

    private bool BackPressed()
    {
LavenderSnowFrost = ReedAnvilLumen(9,LavenderSnowFrost);LavenderSnowFrost = GroveCliff(179,LavenderSnowFrost);LavenderSnowFrost = GroveCliff(39,LavenderSnowFrost);        UnityEngine.InputSystem.Keyboard PeonyVioletThyme = UnityEngine.InputSystem.Keyboard.current;
        if (PeonyVioletThyme == null)
        {
            return false;
        }

        return PeonyVioletThyme.escapeKey.wasPressedThisFrame;
    }

    /// <summary>How many reminders have already been shown, so the next one is due at the
    /// next whole interval rather than every frame after the first.</summary>
    public int FleshNegativeQuiet{ get; private set; }

    public int RippleShock{ get; private set; }

    /// <summary>The day's tasks and crate step are opened once, here, so every screen that
    /// reads them sees the same day.</summary>
    private void RollDailies()
    {
int EmeraldOnyx = default;int BayDune = 54433;while(BayDune!=0){switch(BayDune){default:BayDune=0;break;case 88526:EmeraldOnyx=CheckpointShoulder.SpitWarhammer;BayDune=81975;break;case 54433:LavenderSnowFrost = QuartzSlate(206,LavenderSnowFrost);BayDune=88526;break;case 87058:
        if (CheckpointShoulder.HitboxGambeson!= EmeraldOnyx)
        {
            CheckpointShoulder.OpenCrateDay(EmeraldOnyx);
        }
BayDune=0;break;case 81975:        if (CheckpointShoulder.WrongRogueKnuckle!= EmeraldOnyx)
        {
            CheckpointShoulder.OpenMissionDay(EmeraldOnyx);
        }
BayDune=87058;break;}}    }

    [SerializeField] private GameObject BaySnow;

    public int DetailMeteorAlembic{ get; private set; }
private static int ZephyrIvoryZephyr(int b,int a)
{
var VermilionClayBrook = ~a ^ 10; var TanagerSummitSpring = b | 5; LavenderSnowFrost = (LavenderSnowFrost + VermilionClayBrook) ^ TanagerSummitSpring; return LavenderSnowFrost - VermilionClayBrook;
}
    [SerializeField] private GameObject CrimsonLaurel;

    /// <summary>Close the books on a sitting before the result card is raised, so the card
    /// is right on the very first frame it is drawn.</summary>
    public void RecordRun(int spins, int staked, int won, int bestWin, int runs, string cabinet)
    {
LavenderSnowFrost = QuartzSlate(218,LavenderSnowFrost);        this.ProxyGlideMidfielder= spins;
        this.HornpipeCord= staked;
        this.RippleShock= won;
        this.MiracleSister= bestWin;
        this.DetailMeteorAlembic= runs;
        this.TraveltimeDecade= cabinet;
        CheckpointShoulder.RecordRun(won);
    }

    public void OpenCollection()
    {
LavenderSnowFrost = GroveCliff(122,LavenderSnowFrost);LavenderSnowFrost = FernHollowLime(80,LavenderSnowFrost);        this.SetPanel(this.HawthornIvory);
    }
private static int QuartzSlate(int b,int a)
{
var GarnetAshJade = a; for (var GraniteSilverOrchard = 0; GraniteSilverOrchard < 4; GraniteSilverOrchard++) { GarnetAshJade = ((GarnetAshJade << 3) | (GarnetAshJade >> 2)) ^ (b + GraniteSilverOrchard + 21); } LavenderSnowFrost += GarnetAshJade % 39; return LavenderSnowFrost;
}
    private void SetPanel(GameObject target)
    {
LavenderSnowFrost = ZephyrIvoryZephyr(41,LavenderSnowFrost);        this.Toggle(target,this.SageCanyonOasis);
        this.Toggle(target,this.FoxgloveShoreDelta);
        this.Toggle(target,this.BaySnow);
        this.Toggle(target,this.CrimsonLaurel);
        this.Toggle(target,this.OakOyster);
        this.Toggle(target,this.HawthornIvory);
        this.Toggle(target,this.NightshadeTwilight);
        this.Toggle(target,this.JasminePineEvergreen);
        this.Toggle(target,this.GroveSandTeal);
        this.Toggle(target,this.RhodiumZinniaHeather);
        this.Toggle(target,this.SunsetThyme);
    }

    public int CourtLoyal{ get; private set; }

    // -- session book-keeping ------------------------------------------------

    public void NoteSpin(int stake, AggroMindflare report)
    {
LavenderSnowFrost = ZephyrIvoryZephyr(101,LavenderSnowFrost);        this.DragonSession= this.DragonSession+ 1;
        this.CrayfishRogue= this.CrayfishRogue+ stake;
        this.NoteWin(report);
    }

    private void Toggle(GameObject target,GameObject panel)
    {
LavenderSnowFrost = FernHollowLime(167,LavenderSnowFrost);LavenderSnowFrost = FernHollowLime(108,LavenderSnowFrost);        if (panel == null)
        {
            return;
        }

        bool GladePalmIris = target != null && ReferenceEquals(panel, target);
        if (panel.activeSelf != GladePalmIris)
        {
            panel.SetActive(GladePalmIris);
        }
    }

    private void Update()
    {
LavenderSnowFrost = QuartzSlate(86,LavenderSnowFrost);LavenderSnowFrost = ZephyrIvoryZephyr(5,LavenderSnowFrost);        {LavenderSnowFrost = ReedAnvilLumen(244,LavenderSnowFrost);LavenderSnowFrost = ReedAnvilLumen(27,LavenderSnowFrost);LavenderSnowFrost = RowanThorn(60,LavenderSnowFrost);        this.SpawnCrowTexture= this.SpawnCrowTexture+ Time.unscaledDeltaTime;
}
        this.TickBackKey();
    }

    public void NoteReminder()
    {
LavenderSnowFrost = FernHollowLime(141,LavenderSnowFrost);LavenderSnowFrost = FernHollowLime(243,LavenderSnowFrost);        this.FleshNegativeQuiet= this.FleshNegativeQuiet+ 1;
    }

    [SerializeField] private GameObject NightshadeTwilight;

    [SerializeField] private GameObject GroveSandTeal;

    [SerializeField] private GameObject RhodiumZinniaHeather;

    public int HornpipeCord{ get; private set; }

    /// <summary>
    /// Open the reels. The panel is switched OFF first even when it is already the open
    /// one, because SetActive(true) on an active object raises no OnEnable - and without
    /// that, SPIN AGAIN, the one key every finishing player reaches, would be dead.
    /// </summary>
    public void OpenGame()
    {
LavenderSnowFrost = QuartzSlate(44,LavenderSnowFrost);LavenderSnowFrost = FernHollowLime(225,LavenderSnowFrost);        {LavenderSnowFrost = ReedAnvilLumen(191,LavenderSnowFrost);        this.SetPanel(null);
}
        this.SetPanel(this.BaySnow);
    }

    public void NoteWin(AggroMindflare report)
    {
LavenderSnowFrost = ZephyrIvoryZephyr(41,LavenderSnowFrost);        if (report == null)
        {
            return;
        }

        this.MinimumZooChorus= this.MinimumZooChorus+ report.JungleFiveThrough;
        if (report.ChartDivideWrong)
        {
            this.CourtLoyal= this.CourtLoyal+ 1;
        }

        if (report.VioletFungusAvatar== ImpalaRope.PictureCurious)
        {
            this.ResultHand= this.ResultHand+ 1;
        }
    }

    public void OpenMissions()
    {
LavenderSnowFrost = GroveCliff(8,LavenderSnowFrost);LavenderSnowFrost = DuneSlate(86,LavenderSnowFrost);LavenderSnowFrost = FernHollowLime(103,LavenderSnowFrost);        this.SetPanel(this.NightshadeTwilight);
    }

    [SerializeField] private GameObject SunsetThyme;

    public int ResultHand{ get; private set; }

    [SerializeField] private GameObject OakOyster;

    // -- the live session, read by the responsible-play card ----------------

    public float SpawnCrowTexture{ get; private set; }

    /// <summary>
    /// True while this install has never taken a paid spin: the meter opens nearly full
    /// and the second paid spin is constructed to pay, so a new player meets the win
    /// dressing and the feature early.
    ///
    /// It is keyed off SPINS rather than off sessions on purpose. A session count is
    /// consumed by any launch at all - including one that opens the app and closes it
    /// again - so the welcome would be spent before the player ever pressed anything.
    /// Keyed off spins it cannot be spent without playing, and it cannot be farmed by
    /// restarting either, because the first spin ends it for good.
    /// </summary>
    public bool SlaveSettle{ get; private set; }

    public int MiracleSister{ get; private set; }
private static int FernHollowLime(int b,int a)
{
var SageElderwood = a + 76; var SunsetSkyJasmine = b; if (SageElderwood < 0) SageElderwood = -SageElderwood; LavenderSnowFrost += (SageElderwood ^ SunsetSkyJasmine) % (26 + 2); return LavenderSnowFrost ^ SageElderwood;
}
    public int MinimumZooChorus{ get; private set; }

    public string TraveltimeDecade{ get; private set; }

    public int CrayfishRogue{ get; private set; }

    /// <summary>The cabinet the reels will open on.</summary>
    public int AmmoShameTerm{ get; private set; }

    /// <summary>Which charm the collection sheet is showing in detail, or -1 for the
    /// shelf.</summary>
    public int SpecificOrdinary{ get; private set; }

    public void OpenLobby()
    {
LavenderSnowFrost = GroveCliff(187,LavenderSnowFrost);LavenderSnowFrost = GroveCliff(112,LavenderSnowFrost);LavenderSnowFrost = RowanThorn(29,LavenderSnowFrost);        this.SetPanel(this.OakOyster);
    }
private static int LavenderSnowFrost;
    public void OpenResult()
    {
LavenderSnowFrost = DuneSlate(208,LavenderSnowFrost);LavenderSnowFrost = RowanThorn(109,LavenderSnowFrost);LavenderSnowFrost = FernHollowLime(89,LavenderSnowFrost);        this.SetPanel(this.CrimsonLaurel);
    }

    public void SelectCabinet(int index)
    {
LavenderSnowFrost = ReedAnvilLumen(24,LavenderSnowFrost);LavenderSnowFrost = OnyxMossBriar(185,LavenderSnowFrost);LavenderSnowFrost = OnyxMossBriar(182,LavenderSnowFrost);        this.AmmoShameTerm= index;
        CheckpointShoulder.SetCabinet(index);
    }
private static int OnyxMossBriar(int b,int a)
{
var TwilightBreeze = a; var MintClay = b + 40; TwilightBreeze ^= MintClay >> 1; MintClay += TwilightBreeze & 50; LavenderSnowFrost = TwilightBreeze + MintClay; return LavenderSnowFrost;
}
    public void OpenPays()
    {
int FlaxZinnia = 16957;while(FlaxZinnia!=0){switch(FlaxZinnia){case 47224:        this.SetPanel(this.GroveSandTeal);
FlaxZinnia=0;break;default:FlaxZinnia=0;break;case 72624:LavenderSnowFrost = QuartzSlate(177,LavenderSnowFrost);FlaxZinnia=32134;break;case 16957:LavenderSnowFrost = DuneSlate(50,LavenderSnowFrost);FlaxZinnia=72624;break;case 32134:LavenderSnowFrost = GroveCliff(134,LavenderSnowFrost);FlaxZinnia=47224;break;}}    }

    public void OpenResponsible()
    {
LavenderSnowFrost = QuartzSlate(228,LavenderSnowFrost);LavenderSnowFrost = QuartzSlate(79,LavenderSnowFrost);LavenderSnowFrost = ReedAnvilLumen(50,LavenderSnowFrost);        this.SetPanel(this.RhodiumZinniaHeather);
    }

    /// <summary>The seed every draw of this session is mixed from. It is logged once, so
    /// a report of "this board was wrong" is reproducible from one number.</summary>
    public int DifferView{ get; private set; }

    public void OpenMenu()
    {
LavenderSnowFrost = GroveCliff(55,LavenderSnowFrost);LavenderSnowFrost = ZephyrIvoryZephyr(180,LavenderSnowFrost);        this.SetPanel(this.FoxgloveShoreDelta);
    }

    private void Start()
    {
LavenderSnowFrost = FernHollowLime(6,LavenderSnowFrost);        this.Prepare();
        this.OpenSplash();
    }

    public void NoteRun()
    {
LavenderSnowFrost = RowanThorn(164,LavenderSnowFrost);        this.RoleChess= this.RoleChess+ 1;
    }

    private void Prepare()
    {
int BlossomSpire = 2358;while(BlossomSpire!=0){switch(BlossomSpire){case 22450:LavenderSnowFrost = DuneSlate(237,LavenderSnowFrost);BlossomSpire=33567;break;case 93247:
        this.RollDailies();
BlossomSpire=31459;break;case 2358:LavenderSnowFrost = ZephyrIvoryZephyr(228,LavenderSnowFrost);BlossomSpire=76900;break;case 33567:        CheckpointShoulder.EnsureReady();
BlossomSpire=70160;break;case 8312:        if (!CheckpointShoulder.CabinetOpen(this.AmmoShameTerm))
        {
            this.AmmoShameTerm= 0;
            CheckpointShoulder.SetCabinet(0);
        }
BlossomSpire=93247;break;case 76900:LavenderSnowFrost = OnyxMossBriar(105,LavenderSnowFrost);BlossomSpire=22450;break;case 43585:        this.DifferView= EngineeringPhoto.Mix(System.Environment.TickCount, CheckpointShoulder.VambraceVisitor* 7919);
BlossomSpire=61887;break;case 61887:        this.AmmoShameTerm= CheckpointShoulder.HelmWidowSpoils;
BlossomSpire=8312;break;case 19420:        CheckpointShoulder.CountSession();
BlossomSpire=43585;break;default:BlossomSpire=0;break;case 70160:        this.SlaveSettle= CheckpointShoulder.PitchSonFixture== 0;
BlossomSpire=19420;break;case 31459:        this.LogSeed();
BlossomSpire=0;break;}}    }
private static int GroveCliff(int b,int a)
{
var OysterBay = a; switch ((b + 73) & 3) { case 1: OysterBay ^= LavenderSnowFrost; break; case 2: OysterBay -= b; break; case 0: OysterBay += 56; break; default: OysterBay |= 73; break; } LavenderSnowFrost ^= OysterBay; return LavenderSnowFrost;
}
    public int RoleChess{ get; private set; }
private static int RowanThorn(int b,int a)
{
var GroveUmberHarbor = (a + 35) ^ (b - 8); var BeechNightshade = (GroveUmberHarbor << 2) ^ (GroveUmberHarbor >> 1); LavenderSnowFrost += BeechNightshade & 65535; return LavenderSnowFrost ^ GroveUmberHarbor;
}
    private void OnEnable()
    {
int CedarSilverThicket = 26177;while(CedarSilverThicket!=0){switch(CedarSilverThicket){default:CedarSilverThicket=0;break;case 67297:        {LavenderSnowFrost = OnyxMossBriar(160,LavenderSnowFrost);SundialUnitLockstep= this;
        this.SpecificOrdinary= -1;
        this.TraveltimeDecade= "";
}
CedarSilverThicket=0;break;case 21217:LavenderSnowFrost = ReedAnvilLumen(30,LavenderSnowFrost);CedarSilverThicket=67297;break;case 26177:LavenderSnowFrost = FernHollowLime(145,LavenderSnowFrost);CedarSilverThicket=21217;break;}}    }

    /// <summary>Route a hub key by its index, so the grid is a table rather than six
    /// branches that can drift apart.</summary>
    public void OpenRoute(int route)
    {
LavenderSnowFrost = DuneSlate(215,LavenderSnowFrost);        if (route == 0)
        {
            this.OpenLobby();
            return;
        }

        if (route == 1)
        {
            this.OpenCollection();
            return;
        }

        if (route == 2)
        {
            this.OpenMissions();
            return;
        }

        if (route == 3)
        {
            this.OpenRewards();
            return;
        }

        if (route == 4)
        {
            this.OpenResponsible();
            return;
        }

        this.OpenSettings();
    }

    [SerializeField] private GameObject FoxgloveShoreDelta;
}
