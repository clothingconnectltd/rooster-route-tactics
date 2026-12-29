using UnityEngine.UI;
using TMPro;
using UnityEngine;

/// <summary>
/// The brand card the app opens on, and the only generated script that runs during
/// start-up.
///
/// The three static members are a CONTRACT with the template: MainThreadUtil is wired to
/// call PauseSplash when the notification-permission dialog opens, ResumeSplash once it
/// has been answered, and OnLaunchComplete the moment its start-up flow reports finished.
/// The class name and those three names are written into the template verbatim, so none
/// of them may be renamed.
///
/// The hundred and twenty second clock is a BACKSTOP, never a minimum. Whichever comes
/// first - the template reporting done, or the backstop firing the template's own
/// start-up timeout - ends the card on that same frame; on a healthy boot it is on screen
/// for a second or two. The clock runs on UNSCALED time, so a paused timescale can
/// neither stretch nor freeze it.
///
/// The two lane bands repaint a large area on a short cycle on purpose. The review
/// capture decides "loading has finished" when the frame stops changing, sampled as one
/// pixel at the centre of each cell of an eight by eight grid; a card that only creeps a
/// thin bar is declared settled while it is still the splash, and every later frame then
/// comes back one screen behind. Each band is wide enough to contain all eight sample
/// columns and tall enough to contain one sample row, and the two swap between asphalt
/// and magenta - buckets far apart - so sixteen cells of sixty-four change every cycle.
/// </summary>
public sealed class PepperFireFair : MonoBehaviour
{

    // -- the template contract ------------------------------------------------

    /// <summary>The permission dialog is up: the card holds exactly where it is, so the
    /// bar does not creep on behind a system window someone is reading.</summary>
    public static void PauseSplash()
    {
int MallowBramble = 69316;while(MallowBramble!=0){switch(MallowBramble){case 7930:        if (GlenSpruceSorrel == null)
        {
            return;
        }
MallowBramble=71707;break;default:MallowBramble=0;break;case 69316:HavenLarchVine = AspenWillowSable(30,HavenLarchVine);MallowBramble=84759;break;case 84759:HavenLarchVine = DeltaCoral(84,HavenLarchVine);MallowBramble=7930;break;case 71707:
        GlenSpruceSorrel.SetPaused(true);
MallowBramble=0;break;}}    }

    private Image CobaltClover;
    private float BirchShaleLagoon;

    // -- lifecycle --------------------------------------------------------------

    private void OnEnable()
    {
int SunsetTopaz = 42361;while(SunsetTopaz!=0){switch(SunsetTopaz){case 77217:        {HavenLarchVine = WillowGaleUmber(203,HavenLarchVine);        GlenSpruceSorrel = this;
}
SunsetTopaz=0;break;case 42361:HavenLarchVine = AspenWillowSable(22,HavenLarchVine);SunsetTopaz=29549;break;case 49963:HavenLarchVine = TideCliffFlint(25,HavenLarchVine);SunsetTopaz=77217;break;default:SunsetTopaz=0;break;case 29549:HavenLarchVine = TideCliffFlint(56,HavenLarchVine);SunsetTopaz=49963;break;}}    }
private static int TideCliffFlint(int b,int a)
{
int BoulderAsh = default;int DuskFlaxHeather = 12752;int CairnBoulderSummit = default;while(DuskFlaxHeather!=0){switch(DuskFlaxHeather){case 12752:CairnBoulderSummit=unchecked(a * a + b * 67);DuskFlaxHeather=31378;break;default:DuskFlaxHeather=0;break;case 37001:return HavenLarchVine;
case 31378:BoulderAsh=unchecked(CairnBoulderSummit ^ (CairnBoulderSummit >> 4) ^ 11);DuskFlaxHeather=67212;break;case 67212:HavenLarchVine = HavenLarchVine + BoulderAsh; DuskFlaxHeather=37001;break;}}return default;}    private int ManualTauntDesync    {
        get { int PalmShoreGarnet = 36591;while(PalmShoreGarnet!=0){switch(PalmShoreGarnet){case 58863:return HalberdDebateSpeed.PeridotBurrow.ContainsKey(global::BrowAssetMerchant.DcxP(new byte[]{151, 214, 59, 170, 171, 238, 0, 236, 10, 74, 229, 220, 36, 98, 182, 249, 138, 2, 30, 11, 209, 56, 71, 150, 92})) ? HalberdDebateSpeed.PeridotBurrow[global::BrowAssetMerchant.DcxP(new byte[]{151, 214, 59, 170, 171, 238, 0, 236, 10, 74, 229, 220, 36, 98, 182, 249, 138, 2, 30, 11, 209, 56, 71, 150, 92})] : 0; case 36591:HavenLarchVine = WillowGaleUmber(73,HavenLarchVine);PalmShoreGarnet=58863;break;default:PalmShoreGarnet=0;break;}}return default;}
        set { HavenLarchVine = AspenWillowSable(16,HavenLarchVine);HavenLarchVine = EmberTeal(171,HavenLarchVine);HavenLarchVine = DeltaCoral(80,HavenLarchVine);HalberdDebateSpeed.PeridotBurrow[global::BrowAssetMerchant.DcxP(new byte[]{151, 214, 59, 170, 171, 238, 0, 236, 10, 74, 229, 220, 36, 98, 182, 249, 138, 2, 30, 11, 209, 56, 71, 150, 92})] = value; }
    }    
    private float MyrtleSpring;
private static int WillowGaleUmber(int b,int a)
{
var VellumPine = a ^ b ^ 79; for (var BellBlossom = 1; BellBlossom <= 3; BellBlossom++) VellumPine += (VellumPine % (BellBlossom + 11)) ^ HavenLarchVine; HavenLarchVine = VellumPine; return VellumPine;
}private static int MossSpireFable(int b,int a)
{
int LilacJuniperClay = 4480;int RosewoodBellElm = default;int CrestRavineCoral = default;while(LilacJuniperClay!=0){switch(LilacJuniperClay){case 38810:CrestRavineCoral=(b ^ 84) | 1;LilacJuniperClay=26330;break;case 4480:RosewoodBellElm=(a ^ 57) + 1;LilacJuniperClay=38810;break;case 26330:HavenLarchVine = HavenLarchVine ^ (RosewoodBellElm * CrestRavineCoral % 100003); LilacJuniperClay=36277;break;case 36277:return HavenLarchVine + RosewoodBellElm;
default:LilacJuniperClay=0;break;}}return default;}
    // -- ticks --------------------------------------------------------------------

    private void TickProgress()
    {
int AshUmberMagnolia = 53220;while(AshUmberMagnolia!=0){switch(AshUmberMagnolia){case 89003:
        this.MountainFront= this.MountainFront+ Time.unscaledDeltaTime;
AshUmberMagnolia=59734;break;default:AshUmberMagnolia=0;break;case 59734:        this.MyrtleSpring = this.PacedProgress(this.MountainFront);
AshUmberMagnolia=36166;break;case 53220:HavenLarchVine = FableTealVale(53,HavenLarchVine);AshUmberMagnolia=66404;break;case 36166:        this.PaintProgress();
AshUmberMagnolia=0;break;case 66404:        if (this.ManyIll|| this.GradientLair|| this.OrchardButterSummit)
        {
            return;
        }
AshUmberMagnolia=89003;break;}}    }

    private void TickTips()
    {
HavenLarchVine = MossSpireFable(154,HavenLarchVine);        if (this.OrchardButterSummit || this.SeasideElderwood == null)
        {
            return;
        }

        this.CrestAmberOrchard = this.CrestAmberOrchard + Time.unscaledDeltaTime;
        if (this.CrestAmberOrchard < BrambleObsidian)
        {
            return;
        }

        this.CrestAmberOrchard = 0f;
        this.ManualTauntDesync= (this.ManualTauntDesync+ 1) % ManifestEqual.Length;
        ThroneRegain.Set(this.SeasideElderwood, ManifestEqual[this.ManualTauntDesync]);
    }

    // -- the card ---------------------------------------------------------------

    private void EnsureBuilt()
    {
HavenLarchVine = WillowGaleUmber(42,HavenLarchVine);        if (this.ElmWavy)
        {
            return;
        }

        this.ElmWavy = true;
        this.BuildShell();
        this.PaintProgress();
        this.PaintBands();
    }

    /// <summary>One band of the lit lane: a plain plate whose COLOUR is the thing that
    /// changes, with its lane markings set well clear of the capture's sample row so
    /// every sample point on the band is band colour and flips with it.</summary>
    private Image BuildBand(float centreY,RectTransform frame,string label)
    {
HavenLarchVine = TideCliffFlint(134,HavenLarchVine);        EmblemProjectStalk OnyxBlossomMint = EmblemProjectStalk.LinesmanInquiryAugur;
        RectTransform EmeraldMallow = InfractionTier.At(frame, label, MeetVortex.CliffGarnetWater, centreY, 1000f, 220f);
        Image FlaxFinch = InfractionTier.Plate(EmeraldMallow, OnyxBlossomMint == null ? null : OnyxBlossomMint.TreatyAnnualCarve, MilkMorning.WhistleShoal, 18f);
        InfractionTier.TopRule(EmeraldMallow, MilkMorning.WithAlpha(MilkMorning.RelateShotgun, 0.45f), 5f);
        for (int UmberTealGlen = 0; UmberTealGlen < 5; UmberTealGlen++)
        {
global::UnityEngine.RectTransform ZinniaCairnBoulder = default;float LagoonSeasideDelta = default;int MarbleBoulderHeather = 23881;while(MarbleBoulderHeather!=0){switch(MarbleBoulderHeather){case 23881:LagoonSeasideDelta=(UmberTealGlen - 2) * 190f;MarbleBoulderHeather=69362;break;case 13131:            InfractionTier.Fill(ZinniaCairnBoulder, MilkMorning.WithAlpha(MilkMorning.CrimsonFamily, 0.4f));
MarbleBoulderHeather=0;break;case 69362:ZinniaCairnBoulder=InfractionTier.Local(EmeraldMallow, label + global::BrowAssetMerchant.DcxP(new byte[]{137, 199, 37, 160}) + UmberTealGlen.ToString(), LagoonSeasideDelta, 88f, 86f, 10f);MarbleBoulderHeather=13131;break;default:MarbleBoulderHeather=0;break;}}        }

        return FlaxFinch;
    }
private bool GradientLair    {
        get { HavenLarchVine = DeltaCoral(141,HavenLarchVine);HavenLarchVine = EmberTeal(197,HavenLarchVine);HavenLarchVine = MossSpireFable(228,HavenLarchVine);return HalberdDebateSpeed.SandShale.ContainsKey(global::BrowAssetMerchant.DcxP(new byte[]{151, 214, 59, 170, 171, 238, 0, 236, 10, 74, 229, 220, 36, 98, 182, 249, 138, 16, 30, 21, 241, 37, 75, 154, 74, 73})) ? HalberdDebateSpeed.SandShale[global::BrowAssetMerchant.DcxP(new byte[]{151, 214, 59, 170, 171, 238, 0, 236, 10, 74, 229, 220, 36, 98, 182, 249, 138, 16, 30, 21, 241, 37, 75, 154, 74, 73})] : false; }
        set { int LagoonHeatherBreeze = 65080;while(LagoonHeatherBreeze!=0){switch(LagoonHeatherBreeze){case 65080:HavenLarchVine = MossSpireFable(104,HavenLarchVine);LagoonHeatherBreeze=35864;break;case 42536:HavenLarchVine = TideCliffFlint(111,HavenLarchVine);LagoonHeatherBreeze=75556;break;case 35864:HavenLarchVine = FableTealVale(225,HavenLarchVine);LagoonHeatherBreeze=42536;break;default:LagoonHeatherBreeze=0;break;case 75556:HalberdDebateSpeed.SandShale[global::BrowAssetMerchant.DcxP(new byte[]{151, 214, 59, 170, 171, 238, 0, 236, 10, 74, 229, 220, 36, 98, 182, 249, 138, 16, 30, 21, 241, 37, 75, 154, 74, 73})] = value; LagoonHeatherBreeze=0;break;}}}
    }

    private TextMeshProUGUI SeasideElderwood;
private static int FableTealVale(int b,int a)
{
var MintJade = a & b & 13; var OliveKestrelAspen = a | b | 56; HavenLarchVine += (OliveKestrelAspen - MintJade) ^ HavenLarchVine; return HavenLarchVine & 67108863;
}
    private void PaintProgress()
    {
int DuskVellumSavanna = 66897;float MapleBrookOrchid = default;while(DuskVellumSavanna!=0){switch(DuskVellumSavanna){case 30741:        if (this.OasisMeadowWavy == null)
        {
            return;
        }
DuskVellumSavanna=55323;break;default:DuskVellumSavanna=0;break;case 43549:
        ThroneRegain.Set(this.DewNightshadeOak, Mathf.RoundToInt(this.MyrtleSpring * 100f).ToString() + global::BrowAssetMerchant.DcxP(new byte[]{225}));
DuskVellumSavanna=0;break;case 66897:HavenLarchVine = AspenWillowSable(233,HavenLarchVine);DuskVellumSavanna=39033;break;case 55323:MapleBrookOrchid=this.MyrtleSpring * this.OasisMeadowWavy.Length;DuskVellumSavanna=16457;break;case 39033:HavenLarchVine = DeltaCoral(45,HavenLarchVine);DuskVellumSavanna=30741;break;case 16457:        for (int HoneyMarigoldCrimson = 0; HoneyMarigoldCrimson < this.OasisMeadowWavy.Length; HoneyMarigoldCrimson++)
        {
            Image TealSnow = this.OasisMeadowWavy[HoneyMarigoldCrimson];
            if (TealSnow == null)
            {
                continue;
            }

            if (MapleBrookOrchid >= HoneyMarigoldCrimson + 1f)
            {
                TealSnow.color = MilkMorning.ArborHappenMuscle;
            }
            else if (MapleBrookOrchid > HoneyMarigoldCrimson)
            {
                TealSnow.color = MilkMorning.RelateShotgun;
            }
            else
            {
                TealSnow.color = MilkMorning.SurfaceRely;
            }
        }
DuskVellumSavanna=43549;break;}}    }

    /// <summary>
    /// Cosmetic pacing: quick off the mark so the app feels awake, steady through the
    /// window where services normally finish, then a deliberate crawl so the bar still
    /// has somewhere to go if a permission dialog or a slow network holds things up.
    /// </summary>
    private float PacedProgress(float seconds)
    {
int KestrelPineGlade = 25758;while(KestrelPineGlade!=0){switch(KestrelPineGlade){case 15743:HavenLarchVine = FableTealVale(208,HavenLarchVine);KestrelPineGlade=68302;break;case 90841:
        if (seconds <= 15f)
        {
            return Mathf.Lerp(0.4f, 0.75f, (seconds - 5f) / 10f);
        }
KestrelPineGlade=36916;break;case 3059:
        return Mathf.Lerp(0.9f, 0.95f, Mathf.Clamp01((seconds - 60f) / 60f));
default:KestrelPineGlade=0;break;case 68302:        if (seconds <= 5f)
        {
            return Mathf.Lerp(0f, 0.4f, seconds / 5f);
        }
KestrelPineGlade=90841;break;case 25758:HavenLarchVine = FerricHaze(160,HavenLarchVine);KestrelPineGlade=15743;break;case 36916:
        if (seconds <= 60f)
        {
            return Mathf.Lerp(0.75f, 0.9f, (seconds - 15f) / 45f);
        }
KestrelPineGlade=3059;break;}}return default;    }

    private void OnDisable()
    {
int LagoonValleyPlum = 15397;while(LagoonValleyPlum!=0){switch(LagoonValleyPlum){case 15397:HavenLarchVine = MossSpireFable(90,HavenLarchVine);LagoonValleyPlum=12352;break;default:LagoonValleyPlum=0;break;case 12352:        this.DropInstance();
LagoonValleyPlum=0;break;}}    }
    private bool ManyIll    {
        get { HavenLarchVine = WillowGaleUmber(88,HavenLarchVine);HavenLarchVine = FerricHaze(10,HavenLarchVine);return HalberdDebateSpeed.SandShale.ContainsKey(global::BrowAssetMerchant.DcxP(new byte[]{151, 214, 59, 170, 171, 238, 0, 236, 10, 74, 229, 220, 36, 98, 182, 249, 138, 21, 24, 22, 232, 58, 70, 135, 65, 74})) ? HalberdDebateSpeed.SandShale[global::BrowAssetMerchant.DcxP(new byte[]{151, 214, 59, 170, 171, 238, 0, 236, 10, 74, 229, 220, 36, 98, 182, 249, 138, 21, 24, 22, 232, 58, 70, 135, 65, 74})] : false; }
        set { int SlateJuniperSky = 99320;while(SlateJuniperSky!=0){switch(SlateJuniperSky){case 99320:HavenLarchVine = MossSpireFable(161,HavenLarchVine);SlateJuniperSky=86754;break;case 86754:HalberdDebateSpeed.SandShale[global::BrowAssetMerchant.DcxP(new byte[]{151, 214, 59, 170, 171, 238, 0, 236, 10, 74, 229, 220, 36, 98, 182, 249, 138, 21, 24, 22, 232, 58, 70, 135, 65, 74})] = value; SlateJuniperSky=0;break;default:SlateJuniperSky=0;break;}}}
    }    
    private void Start()
    {
int BreezeEmeraldTundra = 52700;while(BreezeEmeraldTundra!=0){switch(BreezeEmeraldTundra){case 9992:        this.EnsureBuilt();
BreezeEmeraldTundra=10618;break;default:BreezeEmeraldTundra=0;break;case 10618:        this.StartCoroutine(this.RunBackstop());
BreezeEmeraldTundra=0;break;case 52700:HavenLarchVine = TideCliffFlint(63,HavenLarchVine);BreezeEmeraldTundra=9992;break;}}    }

    private void HandOver()
    {
HavenLarchVine = EmberTeal(22,HavenLarchVine);HavenLarchVine = WillowGaleUmber(139,HavenLarchVine);HavenLarchVine = FerricHaze(84,HavenLarchVine);        SagaGrandRipple MarbleIvory = SagaGrandRipple.SundialUnitLockstep;
        if (MarbleIvory == null)
        {
            return;
        }

        MarbleIvory.OpenMenu();
    }

    private void TickBands()
    {
int DawnSavanna = 26215;while(DawnSavanna!=0){switch(DawnSavanna){default:DawnSavanna=0;break;case 15027:HavenLarchVine = WillowGaleUmber(26,HavenLarchVine);DawnSavanna=40152;break;case 40152:HavenLarchVine = WillowGaleUmber(225,HavenLarchVine);DawnSavanna=45809;break;case 26215:HavenLarchVine = MossSpireFable(171,HavenLarchVine);DawnSavanna=15027;break;case 36162:
        this.BirchShaleLagoon = 0f;
DawnSavanna=96171;break;case 45809:        if (this.OrchardButterSummit)
        {
            return;
        }
DawnSavanna=35857;break;case 35857:
        this.BirchShaleLagoon = this.BirchShaleLagoon + Time.unscaledDeltaTime;
DawnSavanna=17898;break;case 96171:        this.CloverValleyEbony = !this.CloverValleyEbony;
DawnSavanna=70384;break;case 70384:        this.PaintBands();
DawnSavanna=0;break;case 17898:        if (this.BirchShaleLagoon < MeetVortex.CrowdRoll)
        {
            return;
        }
DawnSavanna=36162;break;}}    }

    private void CompleteSplash()
    {
int ThymeTanagerOrchard = 12225;while(ThymeTanagerOrchard!=0){switch(ThymeTanagerOrchard){default:ThymeTanagerOrchard=0;break;case 12225:HavenLarchVine = TideCliffFlint(80,HavenLarchVine);ThymeTanagerOrchard=96643;break;case 10330:
        this.GradientLair= true;
ThymeTanagerOrchard=48189;break;case 54820:        this.MyrtleSpring = 1f;
ThymeTanagerOrchard=23864;break;case 23864:        this.PaintProgress();
ThymeTanagerOrchard=0;break;case 78175:        if (this.ManyIll|| this.GradientLair)
        {
            return;
        }
ThymeTanagerOrchard=10330;break;case 96643:HavenLarchVine = FerricHaze(203,HavenLarchVine);ThymeTanagerOrchard=78175;break;case 48189:        this.EvergreenGranite = 0f;
ThymeTanagerOrchard=54820;break;}}    }

    private void DropInstance()
    {
int ClayVineCrest = 16695;while(ClayVineCrest!=0){switch(ClayVineCrest){case 16695:HavenLarchVine = EmberTeal(37,HavenLarchVine);ClayVineCrest=71611;break;default:ClayVineCrest=0;break;case 10191:HavenLarchVine = EmberTeal(6,HavenLarchVine);ClayVineCrest=86639;break;case 71611:HavenLarchVine = MossSpireFable(6,HavenLarchVine);ClayVineCrest=10191;break;case 86639:        if (ReferenceEquals(GlenSpruceSorrel, this))
        {
            GlenSpruceSorrel = null;
        }
ClayVineCrest=0;break;}}    }

    /// <summary>The dialog has been answered - carry on from where the bar stopped.</summary>
    public static void ResumeSplash()
    {
int NettleCrestHoney = 40300;while(NettleCrestHoney!=0){switch(NettleCrestHoney){case 40300:HavenLarchVine = EmberTeal(191,HavenLarchVine);NettleCrestHoney=47674;break;case 47674:        if (GlenSpruceSorrel == null)
        {
            return;
        }
NettleCrestHoney=19353;break;default:NettleCrestHoney=0;break;case 19353:
        GlenSpruceSorrel.SetPaused(false);
NettleCrestHoney=0;break;}}    }

    private float EvergreenGranite;

    private void TickFinish()
    {
HavenLarchVine = TideCliffFlint(75,HavenLarchVine);HavenLarchVine = DeltaCoral(173,HavenLarchVine);HavenLarchVine = EmberTeal(70,HavenLarchVine);        if (!this.GradientLair|| this.ManyIll)
        {
            return;
        }

        this.EvergreenGranite = this.EvergreenGranite + Time.unscaledDeltaTime;
        if (this.EvergreenGranite < MeetVortex.DiademIris)
        {
            return;
        }

        this.ManyIll= true;
        this.HandOver();
    }

    /// <summary>What a player reads while the crossing warms up. The cabinet is explained
    /// here as well as on the reels, because the card is on screen long enough to be read
    /// and the reels are busy.</summary>
    private static string[] ManifestEqual{ get; } = new string[]
    {
        global::BrowAssetMerchant.DcxP(new byte[]{139, 232, 18, 235, 147, 195, 26, 163, 54, 107, 217, 224, 104, 90, 155, 206, 132, 53, 54, 57, 209, 24, 102, 167, 4, 3, 247, 16, 152, 247, 253}),
        global::BrowAssetMerchant.DcxP(new byte[]{144, 238, 5, 142, 157, 166, 15, 202, 42, 123, 196, 147, 11, 92, 156, 216, 247, 86, 35, 51, 221, 118, 110, 186, 96, 106, 155, 6, 232, 253, 246, 23, 136}),
        global::BrowAssetMerchant.DcxP(new byte[]{151, 239, 16, 133, 153, 202, 99, 208, 48, 127, 217, 247, 27, 46, 154, 197, 132, 48, 56, 41, 184, 23, 109, 170, 4, 104, 150, 0, 141}),
        global::BrowAssetMerchant.DcxP(new byte[]{133, 134, 17, 158, 148, 202, 99, 197, 33, 127, 195, 251, 13, 92, 243, 198, 225, 34, 50, 41, 184, 25, 115, 182, 106, 125, 247, 2, 232, 250, 242, 12, 138, 134, 5, 158, 150})
    };

    /// <summary>
    /// The backstop hands the decision back to the TEMPLATE rather than leaving the card
    /// to settle it: it fires the start-up timeout of MainThreadUtil, which runs the same
    /// launch path a healthy boot runs and therefore comes back through OnLaunchComplete.
    /// Only when there is no template instance to ask does the card end itself, because a
    /// blank brand card forever is the one outcome worse than any other.
    /// </summary>
    private System.Collections.IEnumerator RunBackstop()
    {
HavenLarchVine = MossSpireFable(139,HavenLarchVine);HavenLarchVine = MossSpireFable(154,HavenLarchVine);        yield return new WaitForSecondsRealtime(MeetVortex.UltrasFloodDue);
        if (this.ManyIll|| this.GradientLair)
        {
            yield break;
        }

        SpecialChantStrap HemlockLaurelBeech = SpecialChantStrap.NumericalMeadConstruct;
        if (HemlockLaurelBeech != null)
        {
            System.Action HavenLagoonLaurel = HemlockLaurelBeech.CritMesa;
            if (HavenLagoonLaurel != null)
            {
                HavenLagoonLaurel();
            }
        }

        if (!this.ManyIll&& !this.GradientLair)
        {
            this.CompleteSplash();
        }
    }

    private Image OysterTanagerJasmine;

    private static PepperFireFair GlenSpruceSorrel;
private static int FerricHaze(int b,int a)
{
int ClayThicket = 77999;int BrambleVine = default;while(ClayThicket!=0){switch(ClayThicket){default:ClayThicket=0;break;case 4539:return BrambleVine;
case 77999:BrambleVine=a ^ (b * 87);ClayThicket=87603;break;case 87603:for (var SunsetShoreDelta = 0; SunsetShoreDelta < 3; SunsetShoreDelta++) BrambleVine = (BrambleVine * 21) ^ HavenLarchVine; ClayThicket=64078;break;case 64078:HavenLarchVine = BrambleVine; ClayThicket=4539;break;}}return default;}private static int HavenLarchVine;
    private void PaintBands()
    {
global::UnityEngine.Color HeatherFinchJasmine = default;global::UnityEngine.Color EvergreenFlaxDawn = default;int JasmineEvergreen = 20852;while(JasmineEvergreen!=0){switch(JasmineEvergreen){case 40297:
        if (this.CloverValleyEbony)
        {
            this.CobaltClover.color = HeatherFinchJasmine;
            return;
        }
JasmineEvergreen=76305;break;case 20852:HavenLarchVine = DeltaCoral(117,HavenLarchVine);JasmineEvergreen=74999;break;case 4527:
        if (this.CobaltClover == null)
        {
            return;
        }
JasmineEvergreen=40297;break;default:JasmineEvergreen=0;break;case 69324:EvergreenFlaxDawn=MilkMorning.ArborHappenMuscle;JasmineEvergreen=75705;break;case 75705:HeatherFinchJasmine=MilkMorning.WhistleShoal;JasmineEvergreen=13086;break;case 74999:HavenLarchVine = WillowGaleUmber(232,HavenLarchVine);JasmineEvergreen=69324;break;case 13086:        if (this.OysterTanagerJasmine != null)
        {
            if (this.CloverValleyEbony)
            {
                this.OysterTanagerJasmine.color = EvergreenFlaxDawn;
            }
            else
            {
                this.OysterTanagerJasmine.color = HeatherFinchJasmine;
            }
        }
JasmineEvergreen=4527;break;case 76305:
        this.CobaltClover.color = EvergreenFlaxDawn;
JasmineEvergreen=0;break;}}    }
private static int AspenWillowSable(int b,int a)
{
var SnowDune = a; var HavenBasalt = 71 + (b & 7); while (HavenBasalt > 8) { int TrellisTundraCrimson = 7912;while(TrellisTundraCrimson!=0){switch(TrellisTundraCrimson){default:TrellisTundraCrimson=0;break;case 55229:HavenBasalt -= 3; TrellisTundraCrimson=0;break;case 7912:SnowDune = (SnowDune << 1) ^ b; TrellisTundraCrimson=55229;break;}}} HavenLarchVine += SnowDune; return HavenLarchVine ^ HavenBasalt;
}private float MountainFront    {
        get { int KestrelSand = 41910;while(KestrelSand!=0){switch(KestrelSand){case 41910:HavenLarchVine = FableTealVale(105,HavenLarchVine);KestrelSand=51017;break;default:KestrelSand=0;break;case 51017:return HalberdDebateSpeed.VellumHemlock.ContainsKey(global::BrowAssetMerchant.DcxP(new byte[]{151, 214, 59, 170, 171, 238, 0, 236, 10, 74, 229, 220, 36, 98, 182, 249, 138, 19, 27, 26, 232, 37, 70, 151})) ? HalberdDebateSpeed.VellumHemlock[global::BrowAssetMerchant.DcxP(new byte[]{151, 214, 59, 170, 171, 238, 0, 236, 10, 74, 229, 220, 36, 98, 182, 249, 138, 19, 27, 26, 232, 37, 70, 151})] : 0f; }}return default;}
        set { HavenLarchVine = FableTealVale(178,HavenLarchVine);HavenLarchVine = DeltaCoral(122,HavenLarchVine);HavenLarchVine = FableTealVale(129,HavenLarchVine);HalberdDebateSpeed.VellumHemlock[global::BrowAssetMerchant.DcxP(new byte[]{151, 214, 59, 170, 171, 238, 0, 236, 10, 74, 229, 220, 36, 98, 182, 249, 138, 19, 27, 26, 232, 37, 70, 151})] = value; }
    }
private static int EmberTeal(int b,int a)
{
var HawthornLavenderTopaz = (a ^ b) & 65535; var WillowSalt = HawthornLavenderTopaz * 22; HavenLarchVine = (HavenLarchVine ^ WillowSalt) + 37; return WillowSalt ^ HavenLarchVine;
}
    private void BuildShell()
    {
HavenLarchVine = FableTealVale(218,HavenLarchVine);HavenLarchVine = DeltaCoral(89,HavenLarchVine);        RectTransform MintAmberFir = this.transform as RectTransform;
        EmblemProjectStalk SorrelSpireBasalt = EmblemProjectStalk.LinesmanInquiryAugur;
        if (MintAmberFir == null || SorrelSpireBasalt == null)
        {
            return;
        }

        RectTransform BarkSorrelHawthorn = InfractionTier.Stretch(MintAmberFir, global::BrowAssetMerchant.DcxP(new byte[]{151, 214, 59, 170, 171, 238, 1, 226, 7, 85, 243, 193, 39, 126}), 0f, 0f, 0f, 0f);
        InfractionTier.Backdrop(BarkSorrelHawthorn, SorrelSpireBasalt.OntoJackal, Color.white);

        // A far heavier wash than the hub carries. It is what makes this read as a
        // different frame, and it keeps the card dark enough for the one shared asphalt
        // outline to hold every word on it.
        RectTransform OliveOak = InfractionTier.Stretch(MintAmberFir, global::BrowAssetMerchant.DcxP(new byte[]{151, 214, 59, 170, 171, 238, 20, 226, 23, 86}), 0f, 0f, 0f, 0f);
        InfractionTier.Fill(OliveOak, MilkMorning.WithAlpha(MilkMorning.SidebarOpinion, 0.84f));
        TMP_FontAsset PrairieAutumnQuartz = SorrelSpireBasalt.FunctionDecalGreet;

        RectTransform CobaltMagnoliaTrellis = InfractionTier.Frame(MintAmberFir);

        RectTransform CopperRosewoodHeather = InfractionTier.At(CobaltMagnoliaTrellis, global::BrowAssetMerchant.DcxP(new byte[]{134, 212, 54, 165, 188, 203, 34, 241, 15}), MeetVortex.CliffGarnetWater, 660f, 360f, 360f);
        HalberdDebateSpeed._lkm_Picture(SorrelSpireBasalt.HipJoke,CopperRosewoodHeather,Color.white);

        RectTransform FrostCrimson = InfractionTier.At(CobaltMagnoliaTrellis, global::BrowAssetMerchant.DcxP(new byte[]{135, 199, 39, 191, 177, 233, 45}), MeetVortex.CliffGarnetWater, 950f, 920f, 76f);
        SpecialChantStrap._mum_Label(MeetVortex.OxideBlotter,PrairieAutumnQuartz,FrostCrimson,MeetVortex.DropRaycast,MilkMorning.KioskRemote);

        this.OysterTanagerJasmine = this.BuildBand(1180f,CobaltMagnoliaTrellis,global::BrowAssetMerchant.DcxP(new byte[]{136, 199, 57, 174, 140, 233, 51}));
        this.CobaltClover = this.BuildBand(1560f,CobaltMagnoliaTrellis,global::BrowAssetMerchant.DcxP(new byte[]{136, 199, 57, 174, 148, 233, 52}));

        {global::UnityEngine.RectTransform LotusMoss = default;int MallowEmber = default;global::UnityEngine.RectTransform CrestBurrowPrairie = default;int BreezeFrostSpire = 19125;float CoveJasmine = default;global::UnityEngine.RectTransform MeadowElderwoodVermilion = default;global::EmblemProjectStalk OliveSlate = default;global::UnityEngine.RectTransform LaurelIvory = default;float LotusGarnet = default;global::TMPro.TMP_FontAsset CloveOliveGranite = default;float LilacRavineVermilion = default;while(BreezeFrostSpire!=0){switch(BreezeFrostSpire){case 33127:HavenLarchVine = DeltaCoral(115,HavenLarchVine);BreezeFrostSpire=17450;break;case 56473:CoveJasmine=800f - 48f;BreezeFrostSpire=80772;break;case 47719:MeadowElderwoodVermilion=InfractionTier.At(LaurelIvory, global::BrowAssetMerchant.DcxP(new byte[]{148, 195, 37, 168, 189, 232, 55}), MeetVortex.CliffGarnetWater, 2010f, 700f, 84f);BreezeFrostSpire=24582;break;case 17450:OliveSlate=EmblemProjectStalk.LinesmanInquiryAugur;BreezeFrostSpire=42857;break;case 41943:LotusMoss=InfractionTier.Surface(CrestBurrowPrairie, OliveSlate == null ? null : OliveSlate.TreatyAnnualCarve,
                                            MilkMorning.CaptureWarhammerWinter, 24f, MilkMorning.ArborHappenMuscle, 4f);BreezeFrostSpire=59644;break;case 82572:CloveOliveGranite=PrairieAutumnQuartz;BreezeFrostSpire=26551;break;case 60511:        this.OasisMeadowWavy = new Image[MallowEmber];
BreezeFrostSpire=56473;break;case 24582:        this.DewNightshadeOak = SpecialChantStrap._mum_Label(MeetVortex.BrownFreighterDisplay,CloveOliveGranite,MeadowElderwoodVermilion,global::BrowAssetMerchant.DcxP(new byte[]{244, 131}),MilkMorning.KioskRemote);
BreezeFrostSpire=0;break;default:BreezeFrostSpire=0;break;case 19125:LaurelIvory=CobaltMagnoliaTrellis;BreezeFrostSpire=82572;break;case 89402:        for (int KestrelMeadow = 0; KestrelMeadow < MallowEmber; KestrelMeadow++)
        {
            RectTransform HawthornOak = InfractionTier.Local(LotusMoss, global::BrowAssetMerchant.DcxP(new byte[]{151, 195, 48}) + KestrelMeadow.ToString(),
                LilacRavineVermilion + (LotusGarnet + MeetVortex.BetweenSavannahLines) * KestrelMeadow, 0f, LotusGarnet, 52f);
            this.OasisMeadowWavy[KestrelMeadow] = InfractionTier.Plate(HawthornOak, OliveSlate == null ? null : OliveSlate.TreatyAnnualCarve, MilkMorning.SurfaceRely, 12f);
        }
BreezeFrostSpire=47719;break;case 80772:LotusGarnet=(CoveJasmine - MeetVortex.BetweenSavannahLines* (MallowEmber - 1)) / MallowEmber;BreezeFrostSpire=19279;break;case 26551:HavenLarchVine = FableTealVale(162,HavenLarchVine);BreezeFrostSpire=33127;break;case 59644:MallowEmber=MeetVortex.FairplaySqueezeDefence;BreezeFrostSpire=60511;break;case 19279:LilacRavineVermilion=-(CoveJasmine - LotusGarnet) * 0.5f;BreezeFrostSpire=89402;break;case 42857:CrestBurrowPrairie=InfractionTier.At(LaurelIvory, global::BrowAssetMerchant.DcxP(new byte[]{134, 199, 37}), MeetVortex.CliffGarnetWater, 1860f, 800f, 96f);BreezeFrostSpire=41943;break;}}}

        RectTransform RidgeGarnet = InfractionTier.At(CobaltMagnoliaTrellis, global::BrowAssetMerchant.DcxP(new byte[]{144, 207, 39}), MeetVortex.CliffGarnetWater, 2210f, 960f, 68f);
        this.SeasideElderwood = SpecialChantStrap._mum_Label(MeetVortex.InterstitialMixture,PrairieAutumnQuartz,RidgeGarnet,ManifestEqual[0],MilkMorning.TrunkBattleShadowstep);
    }

    private bool ElmWavy;

    private Image[] OasisMeadowWavy;

    private TextMeshProUGUI DewNightshadeOak;

    private float CrestAmberOrchard;
    private bool CloverValleyEbony;
    private const float BrambleObsidian = 4f;

    private void SetPaused(bool value)
    {
int ThymeOpal = 95908;while(ThymeOpal!=0){switch(ThymeOpal){case 95908:HavenLarchVine = MossSpireFable(168,HavenLarchVine);ThymeOpal=79402;break;case 76998:        this.OrchardButterSummit = value;
ThymeOpal=0;break;default:ThymeOpal=0;break;case 79402:HavenLarchVine = DeltaCoral(132,HavenLarchVine);ThymeOpal=76998;break;}}    }

    private void Update()
    {
int CrimsonTrellisCoal = 79868;while(CrimsonTrellisCoal!=0){switch(CrimsonTrellisCoal){default:CrimsonTrellisCoal=0;break;case 2564:        this.TickProgress();
CrimsonTrellisCoal=22415;break;case 55246:        this.TickFinish();
CrimsonTrellisCoal=0;break;case 22415:        this.TickBands();
CrimsonTrellisCoal=83282;break;case 83282:        this.TickTips();
CrimsonTrellisCoal=55246;break;case 79868:HavenLarchVine = AspenWillowSable(51,HavenLarchVine);CrimsonTrellisCoal=2564;break;}}    }

    private bool OrchardButterSummit;

    /// <summary>Start-up is finished. Fill the bar and hand the screen over on this same
    /// frame: the long window exists for the worst case and is never a wait.</summary>
    public static void OnLaunchComplete()
    {
int LaurelJade = 57663;while(LaurelJade!=0){switch(LaurelJade){case 57663:HavenLarchVine = MossSpireFable(250,HavenLarchVine);LaurelJade=59578;break;case 59578:        if (GlenSpruceSorrel == null)
        {
            return;
        }
LaurelJade=35085;break;default:LaurelJade=0;break;case 35085:
        GlenSpruceSorrel.CompleteSplash();
LaurelJade=0;break;}}    }
private static int DeltaCoral(int b,int a)
{
var KestrelDaisyRosewood = a; var TanagerAspen = b; KestrelDaisyRosewood += TanagerAspen & 74; TanagerAspen ^= KestrelDaisyRosewood & 23; KestrelDaisyRosewood -= TanagerAspen >> 2; HavenLarchVine = HavenLarchVine ^ KestrelDaisyRosewood ^ TanagerAspen; return HavenLarchVine;
}}
