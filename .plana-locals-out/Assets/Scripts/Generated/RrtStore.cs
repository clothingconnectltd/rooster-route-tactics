using UnityEngine;

/// <summary>
/// The one place anything is written to disk.
///
/// Only the directors call it; no view ever writes. Everything is PlayerPrefs - there is
/// no account, no server and no network code anywhere in this app - and a save whose
/// version does not match is DISCARDED rather than half-read, with the screens saying so
/// instead of quietly starting a player over with no explanation.
/// </summary>
public static class CheckpointShoulder
{

    // -- cabinets and progress ---------------------------------------------

    public static int HelmWidowSpoils{ get { int VellumCypressCoal = 27791;while(VellumCypressCoal!=0){switch(VellumCypressCoal){case 27791:SaltEmeraldVermilion = CedarAspen(65,SaltEmeraldVermilion);VellumCypressCoal=25170;break;case 12634:return PlayerPrefs.GetInt(HalberdDebateSpeed.RavineTwilightOasis, 0); case 25170:SaltEmeraldVermilion = ValeGrove(125,SaltEmeraldVermilion);VellumCypressCoal=12634;break;default:VellumCypressCoal=0;break;}}return default;} }

    public static void SetQuickSpin(bool on)
    {
SaltEmeraldVermilion = ValeGrove(180,SaltEmeraldVermilion);SaltEmeraldVermilion = ValeGrove(62,SaltEmeraldVermilion);        PlayerPrefs.SetInt(ThymeQuartzOrchard, on ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void Reset()
    {
SaltEmeraldVermilion = HazeThorn(154,SaltEmeraldVermilion);SaltEmeraldVermilion = CedarAspen(229,SaltEmeraldVermilion);        OnyxJade = false;
        WriteDefaults();
    }

    public static void SetCredits(int value)
    {
SaltEmeraldVermilion = HazeThorn(238,SaltEmeraldVermilion);SaltEmeraldVermilion = CedarAspen(8,SaltEmeraldVermilion);SaltEmeraldVermilion = BriarCedar(72,SaltEmeraldVermilion);        int BurrowMossDusk = value;
        if (BurrowMossDusk < 0)
        {
            BurrowMossDusk = 0;
        }

        PlayerPrefs.SetInt(HalberdDebateSpeed.SlateCrestEmerald, BurrowMossDusk);
        PlayerPrefs.Save();
    }

    public static void AddMissionProgress(int index, int amount)
    {
int EmeraldTopaz = 47502;while(EmeraldTopaz!=0){switch(EmeraldTopaz){default:EmeraldTopaz=0;break;case 64943:        PlayerPrefs.SetInt(KeyMissionProgress + index.ToString(), MissionProgress(index) + amount);
EmeraldTopaz=80473;break;case 47502:SaltEmeraldVermilion = PineCloverSpire(79,SaltEmeraldVermilion);EmeraldTopaz=64943;break;case 80473:        PlayerPrefs.Save();
EmeraldTopaz=0;break;}}    }

    public static void LightNode()
    {
SaltEmeraldVermilion = ValeGrove(155,SaltEmeraldVermilion);SaltEmeraldVermilion = BasinHaze(85,SaltEmeraldVermilion);        int VermilionEvergreenDaisy = BlockMute+ 1;
        if (VermilionEvergreenDaisy > MeetVortex.CouponBelt)
        {
            VermilionEvergreenDaisy = MeetVortex.CouponBelt;
        }

        PlayerPrefs.SetInt(CharcoalOpal, VermilionEvergreenDaisy);
        PlayerPrefs.Save();
    }
private static int CedarAspen(int b,int a)
{
var DaisyFern = a; DaisyFern = (DaisyFern << 5) - DaisyFern + b + 81; SaltEmeraldVermilion = SaltEmeraldVermilion ^ (DaisyFern * 7); return SaltEmeraldVermilion + (DaisyFern & 4095);
}
    // -- the ledger --------------------------------------------------------

    public static int PitchSonFixture{ get { SaltEmeraldVermilion = HazeThorn(239,SaltEmeraldVermilion);SaltEmeraldVermilion = BasinHaze(100,SaltEmeraldVermilion);return PlayerPrefs.GetInt(SpecialChantStrap.OpalMidnightMallow, 0); } }

    public static bool BorealisGull    {
        get { SaltEmeraldVermilion = HazeThorn(111,SaltEmeraldVermilion);SaltEmeraldVermilion = CedarAspen(244,SaltEmeraldVermilion);return PlayerPrefs.GetInt(GroveCypress, 0) == 1 && HitboxGambeson== SpitWarhammer; }
    }

    public static int MissionProgress(int index)
    {
SaltEmeraldVermilion = ValeGrove(194,SaltEmeraldVermilion);SaltEmeraldVermilion = HazeThorn(214,SaltEmeraldVermilion);SaltEmeraldVermilion = ValeGrove(168,SaltEmeraldVermilion);        return PlayerPrefs.GetInt(KeyMissionProgress + index.ToString(), 0);
    }

    private static readonly string ThymeQuartzOrchard = global::BrowAssetMerchant.DcxP(new byte[]{182, 212, 35, 229, 169, 243, 42, 224, 15});

    public static void SetReminder(int minutes)
    {
SaltEmeraldVermilion = HazeThorn(247,SaltEmeraldVermilion);        PlayerPrefs.SetInt(HeatherMarble, minutes);
        PlayerPrefs.Save();
    }

    public static int SustainProveHusband{ get { SaltEmeraldVermilion = BasinHaze(124,SaltEmeraldVermilion);SaltEmeraldVermilion = BasinHaze(218,SaltEmeraldVermilion);SaltEmeraldVermilion = HazeThorn(166,SaltEmeraldVermilion);return PlayerPrefs.GetInt(SpecialChantStrap.PineOnyxSilver, 0); } }
private static int BasinHaze(int b,int a)
{
var MossCypress = a; switch ((b + 13) & 3) { case 2: MossCypress -= b; break; case 1: MossCypress ^= SaltEmeraldVermilion; break; case 0: MossCypress += 5; break; default: MossCypress |= 13; break; } SaltEmeraldVermilion ^= MossCypress; return SaltEmeraldVermilion;
}
    public static int WonderSkillTroop{ get { SaltEmeraldVermilion = CedarAspen(171,SaltEmeraldVermilion);SaltEmeraldVermilion = HazeThorn(84,SaltEmeraldVermilion);return PlayerPrefs.GetInt(SpecialChantStrap.IrisFern, 0); } }

    public static void OpenMissionDay(int day)
    {
SaltEmeraldVermilion = PineCloverSpire(48,SaltEmeraldVermilion);SaltEmeraldVermilion = PineCloverSpire(134,SaltEmeraldVermilion);        PlayerPrefs.SetInt(HalberdDebateSpeed.TealOnyx, day);
        for (int SavannaSunsetRidge = 0; SavannaSunsetRidge < MeetVortex.BloodstoneThrusterPatio; SavannaSunsetRidge++)
        {
            PlayerPrefs.SetInt(KeyMissionProgress + SavannaSunsetRidge.ToString(), 0);
            PlayerPrefs.SetInt(SpecialChantStrap.FirSaltBoulder + SavannaSunsetRidge.ToString(), 0);
        }

        PlayerPrefs.Save();
    }
private static int ValeGrove(int b,int a)
{
var CoalSunset = a | b | 33; var SlateShorePalm = a & b & 84; SaltEmeraldVermilion += (CoalSunset - SlateShorePalm) ^ SaltEmeraldVermilion; return SaltEmeraldVermilion & 67108863;
}
    // -- missions ----------------------------------------------------------

    public static int WrongRogueKnuckle{ get { SaltEmeraldVermilion = BasinHaze(167,SaltEmeraldVermilion);SaltEmeraldVermilion = BriarCedar(138,SaltEmeraldVermilion);return PlayerPrefs.GetInt(HalberdDebateSpeed.TealOnyx, 0); } }

    /// <summary>Called by the directors before the first read. There is no Awake anywhere
    /// in this project that depends on another object having run first; whoever needs the
    /// store ready asks for it.</summary>
    public static void EnsureReady()
    {
SaltEmeraldVermilion = PineCloverSpire(147,SaltEmeraldVermilion);SaltEmeraldVermilion = ValeGrove(138,SaltEmeraldVermilion);SaltEmeraldVermilion = CedarAspen(11,SaltEmeraldVermilion);        if (HollyFinchPeony)
        {
            return;
        }

        HollyFinchPeony = true;
        NettleGladeAzure = PlayerPrefs.GetInt(KeyVersion, 0);
        if (NettleGladeAzure == HalberdDebateSpeed.SorrelOpalJasmine)
        {
            return;
        }

        OnyxJade = NettleGladeAzure != 0;
        WriteDefaults();
    }

    public static void SetTeaseHighlight(bool on)
    {
SaltEmeraldVermilion = BasinHaze(77,SaltEmeraldVermilion);SaltEmeraldVermilion = BasinHaze(126,SaltEmeraldVermilion);SaltEmeraldVermilion = CedarAspen(249,SaltEmeraldVermilion);        PlayerPrefs.SetInt(VineWillow, on ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void ClaimCrate()
    {
SaltEmeraldVermilion = PineCloverSpire(141,SaltEmeraldVermilion);SaltEmeraldVermilion = BasinHaze(22,SaltEmeraldVermilion);        int DuneLilac = WorthGhostwalk+ 1;
        if (DuneLilac >= MeetVortex.HopperLibertyBattle)
        {
            DuneLilac = 0;
        }

        PlayerPrefs.SetInt(HalberdDebateSpeed.BirchVermilion, DuneLilac);
        PlayerPrefs.SetInt(GroveCypress, 1);
        PlayerPrefs.Save();
    }

    public static void CountSpin(int stake, int win)
    {
SaltEmeraldVermilion = BriarCedar(178,SaltEmeraldVermilion);SaltEmeraldVermilion = CedarAspen(197,SaltEmeraldVermilion);SaltEmeraldVermilion = HazeThorn(180,SaltEmeraldVermilion);        PlayerPrefs.SetInt(SpecialChantStrap.OpalMidnightMallow, PitchSonFixture+ 1);
        PlayerPrefs.SetInt(SpecialChantStrap.IrisFern, WonderSkillTroop+ stake);
        if (win > SustainProveHusband)
        {
            PlayerPrefs.SetInt(SpecialChantStrap.PineOnyxSilver, win);
        }

        PlayerPrefs.Save();
    }

    /// <summary>The equipped frame skin, keyed by the charm face that unlocked it, or
    /// -1 for the house frame.</summary>
    public static int OathTranslate{ get { int LichenTwilight = 75092;while(LichenTwilight!=0){switch(LichenTwilight){default:LichenTwilight=0;break;case 46773:return PlayerPrefs.GetInt(FoxgloveWavy, -1); case 75092:SaltEmeraldVermilion = BriarCedar(51,SaltEmeraldVermilion);LichenTwilight=46773;break;}}return default;} }
private static void _mj8759dcx0(int step,int day)
{
    PlayerPrefs.SetInt(HalberdDebateSpeed.BirchVermilion, step);
    PlayerPrefs.SetInt(HalberdDebateSpeed.SkyWillowJuniper, day);
    PlayerPrefs.SetInt(GroveCypress, 0);
}
    /// <summary>A whole-day index, so "a new day" is one subtraction and the crate ladder
    /// can tell "tomorrow" from "a week later".</summary>
    public static int SpitWarhammer    {
        get
        {
SaltEmeraldVermilion = CedarAspen(154,SaltEmeraldVermilion);SaltEmeraldVermilion = BriarCedar(213,SaltEmeraldVermilion);SaltEmeraldVermilion = BriarCedar(110,SaltEmeraldVermilion);            System.DateTime JuniperSageIris = System.DateTime.UtcNow;
            return JuniperSageIris.Year * 400 + JuniperSageIris.DayOfYear;
        }
    }

    public static int BlockMute{ get { SaltEmeraldVermilion = CedarAspen(155,SaltEmeraldVermilion);SaltEmeraldVermilion = PineCloverSpire(156,SaltEmeraldVermilion);return PlayerPrefs.GetInt(CharcoalOpal, 0); } }
private static int BriarCedar(int b,int a)
{
int CherryRidgeAsh = default;int WillowHarborShore = default;int MallowDune = 10833;while(MallowDune!=0){switch(MallowDune){case 10833:CherryRidgeAsh=(a | 55) ^ (b & 8);MallowDune=97786;break;case 79889:return WillowHarborShore ^ 55;
case 74994:SaltEmeraldVermilion = WillowHarborShore; MallowDune=79889;break;case 97786:WillowHarborShore=(CherryRidgeAsh + SaltEmeraldVermilion) ^ (CherryRidgeAsh - a);MallowDune=74994;break;default:MallowDune=0;break;}}return default;}    private static readonly string GroveCypress = global::BrowAssetMerchant.DcxP(new byte[]{182, 212, 35, 229, 187, 244, 34, 247, 1, 93, 251, 210, 33, 99, 182, 239});

    private static readonly string VineWillow = global::BrowAssetMerchant.DcxP(new byte[]{182, 212, 35, 229, 172, 227, 34, 240, 1});

    public static void SetCabinet(int index)
    {
SaltEmeraldVermilion = ValeGrove(99,SaltEmeraldVermilion);        PlayerPrefs.SetInt(HalberdDebateSpeed.RavineTwilightOasis, index);
        PlayerPrefs.Save();
    }
private static int PineCloverSpire(int b,int a)
{
var DaisyBurrowCanyon = unchecked(a * a + b * 61); var WillowForestPlum = unchecked(DaisyBurrowCanyon ^ (DaisyBurrowCanyon >> 4) ^ 55); SaltEmeraldVermilion = SaltEmeraldVermilion + WillowForestPlum; return SaltEmeraldVermilion;
}
    // -- charms ------------------------------------------------------------

    public static int Shards(int face)
    {
SaltEmeraldVermilion = HazeThorn(195,SaltEmeraldVermilion);        return PlayerPrefs.GetInt(HalberdDebateSpeed.ShaleMeadow + face.ToString(), 0);
    }
private static int HazeThorn(int b,int a)
{
var AutumnGranite = (a << 1) ^ b; SaltEmeraldVermilion += AutumnGranite * 82; if ((AutumnGranite & 1) == 0) SaltEmeraldVermilion ^= 47; else SaltEmeraldVermilion -= a; return SaltEmeraldVermilion;
}
    public static void RecordRun(int total)
    {
SaltEmeraldVermilion = BriarCedar(214,SaltEmeraldVermilion);        if (total <= BorderlandWriter)
        {
            return;
        }

        PlayerPrefs.SetInt(SpecialChantStrap.BoulderBellDaisy, total);
        PlayerPrefs.Save();
    }

    // -- settings ----------------------------------------------------------

    public static bool FeldsparPalace{ get { SaltEmeraldVermilion = PineCloverSpire(50,SaltEmeraldVermilion);SaltEmeraldVermilion = CedarAspen(105,SaltEmeraldVermilion);SaltEmeraldVermilion = PineCloverSpire(17,SaltEmeraldVermilion);return PlayerPrefs.GetInt(ThymeQuartzOrchard, 0) == 1; } }

    /// <summary>True when the save on disk could not be read and defaults were written
    /// over it. Every screen that can show it says so, rather than leaving a player to
    /// work out on their own why their credits moved.</summary>
    public static bool IsleHutSprite{ get { SaltEmeraldVermilion = CedarAspen(223,SaltEmeraldVermilion);return OnyxJade; } }

    /// <summary>Minutes between session reminders, or zero for off.</summary>
    public static int RushOstlerVeil{ get { SaltEmeraldVermilion = CedarAspen(124,SaltEmeraldVermilion);return PlayerPrefs.GetInt(HeatherMarble, 0); } }

    public static bool OmenRiggingCrazy{ get { SaltEmeraldVermilion = ValeGrove(88,SaltEmeraldVermilion);SaltEmeraldVermilion = CedarAspen(10,SaltEmeraldVermilion);SaltEmeraldVermilion = CedarAspen(175,SaltEmeraldVermilion);return PlayerPrefs.GetInt(VineWillow, 1) == 1; } }

    public static int HitboxGambeson{ get { SaltEmeraldVermilion = HazeThorn(161,SaltEmeraldVermilion);SaltEmeraldVermilion = PineCloverSpire(21,SaltEmeraldVermilion);return PlayerPrefs.GetInt(HalberdDebateSpeed.SkyWillowJuniper, 0); } }
private static int SaltEmeraldVermilion;    private static readonly string FoxgloveWavy = global::BrowAssetMerchant.DcxP(new byte[]{182, 212, 35, 229, 171, 237, 42, 237});

    /// <summary>Open the ladder for a new day. One day missed and the streak restarts at
    /// the first step - which the rewards screen states in words.</summary>
    public static void OpenCrateDay(int day)
    {
SaltEmeraldVermilion = HazeThorn(151,SaltEmeraldVermilion);SaltEmeraldVermilion = ValeGrove(91,SaltEmeraldVermilion);        int LotusBellOlive = day - HitboxGambeson;
        int TopazGroveMagnolia = WorthGhostwalk;
        if (HitboxGambeson== 0 || LotusBellOlive > 1)
        {
            TopazGroveMagnolia = 0;
        }

        _mj8759dcx0(TopazGroveMagnolia,day);
        PlayerPrefs.Save();
    }

    public static int VambraceVisitor{ get { SaltEmeraldVermilion = HazeThorn(156,SaltEmeraldVermilion);return PlayerPrefs.GetInt(KeySessions, 0); } }

    public static bool CharmDone(int face)
    {
int SpireFoxgloveMoss = 54810;while(SpireFoxgloveMoss!=0){switch(SpireFoxgloveMoss){case 82013:        return Shards(face) >= MeetVortex.InletWest;
default:SpireFoxgloveMoss=0;break;case 54810:SaltEmeraldVermilion = BasinHaze(58,SaltEmeraldVermilion);SpireFoxgloveMoss=82013;break;}}return default;    }

    public static void ClaimMission(int index)
    {
SaltEmeraldVermilion = BriarCedar(112,SaltEmeraldVermilion);SaltEmeraldVermilion = PineCloverSpire(137,SaltEmeraldVermilion);        PlayerPrefs.SetInt(SpecialChantStrap.FirSaltBoulder + index.ToString(), 1);
        PlayerPrefs.Save();
    }
    private static int NettleGladeAzure;

    private static bool HollyFinchPeony;

    private static readonly string HeatherMarble = global::BrowAssetMerchant.DcxP(new byte[]{182, 212, 35, 229, 170, 227, 46, 234, 10, 90, 242, 193});

    public static int BorderlandWriter{ get { SaltEmeraldVermilion = HazeThorn(193,SaltEmeraldVermilion);return PlayerPrefs.GetInt(SpecialChantStrap.BoulderBellDaisy, 0); } }

    public static bool MissionClaimed(int index)
    {
SaltEmeraldVermilion = PineCloverSpire(208,SaltEmeraldVermilion);SaltEmeraldVermilion = ValeGrove(149,SaltEmeraldVermilion);SaltEmeraldVermilion = HazeThorn(228,SaltEmeraldVermilion);        return PlayerPrefs.GetInt(SpecialChantStrap.FirSaltBoulder + index.ToString(), 0) == 1;
    }
    private static readonly string CharcoalOpal = global::BrowAssetMerchant.DcxP(new byte[]{182, 212, 35, 229, 182, 233, 39, 230, 23});

    public static void CountSession()
    {
SaltEmeraldVermilion = PineCloverSpire(231,SaltEmeraldVermilion);        PlayerPrefs.SetInt(KeySessions, VambraceVisitor+ 1);
        PlayerPrefs.Save();
    }

    private static void WriteDefaults()
    {
SaltEmeraldVermilion = BriarCedar(147,SaltEmeraldVermilion);SaltEmeraldVermilion = HazeThorn(42,SaltEmeraldVermilion);        PlayerPrefs.SetInt(KeyVersion, HalberdDebateSpeed.SorrelOpalJasmine);
        PlayerPrefs.SetInt(HalberdDebateSpeed.SlateCrestEmerald, MeetVortex.BlackUranium);
        PlayerPrefs.SetInt(HalberdDebateSpeed.RavineTwilightOasis, 0);
        PlayerPrefs.SetInt(CharcoalOpal, 0);
        PlayerPrefs.SetInt(FoxgloveWavy, -1);
        PlayerPrefs.SetInt(SpecialChantStrap.OpalMidnightMallow, 0);
        PlayerPrefs.SetInt(KeySessions, 0);
        PlayerPrefs.SetInt(SpecialChantStrap.PineOnyxSilver, 0);
        PlayerPrefs.SetInt(SpecialChantStrap.BoulderBellDaisy, 0);
        PlayerPrefs.SetInt(SpecialChantStrap.IrisFern, 0);
        PlayerPrefs.SetInt(HalberdDebateSpeed.BirchVermilion, 0);
        PlayerPrefs.SetInt(HalberdDebateSpeed.SkyWillowJuniper, 0);
        PlayerPrefs.SetInt(GroveCypress, 0);
        PlayerPrefs.SetInt(HalberdDebateSpeed.TealOnyx, 0);
        PlayerPrefs.SetInt(ThymeQuartzOrchard, 0);
        PlayerPrefs.SetInt(VineWillow, 1);
        PlayerPrefs.SetInt(HeatherMarble, 0);
        for (int EmberQuartzViolet = 0; EmberQuartzViolet < ImpalaRope.KelpPerigeeVacation; EmberQuartzViolet++)
        {
            PlayerPrefs.SetInt(HalberdDebateSpeed.ShaleMeadow + EmberQuartzViolet.ToString(), 0);
        }

        for (int SkyShore = 0; SkyShore < MeetVortex.BloodstoneThrusterPatio; SkyShore++)
        {
int OnyxSaltMoss = 57845;while(OnyxSaltMoss!=0){switch(OnyxSaltMoss){case 57845:            PlayerPrefs.SetInt(KeyMissionProgress + SkyShore.ToString(), 0);
OnyxSaltMoss=89818;break;default:OnyxSaltMoss=0;break;case 89818:            PlayerPrefs.SetInt(SpecialChantStrap.FirSaltBoulder + SkyShore.ToString(), 0);
OnyxSaltMoss=0;break;}}        }

        PlayerPrefs.Save();
    }

    private static bool OnyxJade;

    public static void SetSkin(int index)
    {
SaltEmeraldVermilion = ValeGrove(114,SaltEmeraldVermilion);        PlayerPrefs.SetInt(FoxgloveWavy, index);
        PlayerPrefs.Save();
    }

    /// <summary>Tier is one plus the number of unlock thresholds already passed, which is
    /// what the hub badge says and what a lobby card's condition line is measured against.</summary>
    public static int PreventDuoArc    {
        get
        {
int HawthornMeadow = 97313;int BayTwilightWavy = default;while(HawthornMeadow!=0){switch(HawthornMeadow){case 74390:SaltEmeraldVermilion = ValeGrove(4,SaltEmeraldVermilion);HawthornMeadow=7079;break;case 11320:
            return BayTwilightWavy;
case 97313:SaltEmeraldVermilion = PineCloverSpire(36,SaltEmeraldVermilion);HawthornMeadow=74390;break;default:HawthornMeadow=0;break;case 7079:SaltEmeraldVermilion = CedarAspen(246,SaltEmeraldVermilion);HawthornMeadow=14625;break;case 14625:BayTwilightWavy=1;HawthornMeadow=89908;break;case 89908:            for (int OysterKestrelZinnia = 1; OysterKestrelZinnia < ContestPot.ScoutDragonscaleQuestion; OysterKestrelZinnia++)
            {
                if (BlockMute>= ContestPot.At(OysterKestrelZinnia).MuteGegenpressFollow)
                {
                    BayTwilightWavy = BayTwilightWavy + 1;
                }
            }
HawthornMeadow=11320;break;}}return default;        }
    }

    public static bool CabinetOpen(int index)
    {
SaltEmeraldVermilion = PineCloverSpire(228,SaltEmeraldVermilion);SaltEmeraldVermilion = BriarCedar(204,SaltEmeraldVermilion);SaltEmeraldVermilion = HazeThorn(124,SaltEmeraldVermilion);        return BlockMute>= ContestPot.At(index).MuteGegenpressFollow;
    }

    /// <summary>Returns true when this shard completed the charm, which is the moment the
    /// reward is paid and a route node lights.</summary>
    public static bool AddShard(int face)
    {
SaltEmeraldVermilion = BriarCedar(118,SaltEmeraldVermilion);SaltEmeraldVermilion = CedarAspen(17,SaltEmeraldVermilion);        int ThicketDawnBurrow = Shards(face);
        if (ThicketDawnBurrow >= MeetVortex.InletWest)
        {
            return false;
        }

        ThicketDawnBurrow = ThicketDawnBurrow + 1;
        PlayerPrefs.SetInt(HalberdDebateSpeed.ShaleMeadow + face.ToString(), ThicketDawnBurrow);
        PlayerPrefs.Save();
        return ThicketDawnBurrow >= MeetVortex.InletWest;
    }

    // -- the daily crate ---------------------------------------------------

    public static int WorthGhostwalk{ get { int LarchQuartzMarble = 68391;while(LarchQuartzMarble!=0){switch(LarchQuartzMarble){default:LarchQuartzMarble=0;break;case 60135:return PlayerPrefs.GetInt(HalberdDebateSpeed.BirchVermilion, 0); case 68391:SaltEmeraldVermilion = PineCloverSpire(169,SaltEmeraldVermilion);LarchQuartzMarble=60135;break;}}return default;} }

    public static int AgreeSpiderExcept    {
        get
        {
int ClayLinden = default;int EvergreenRosewood = 37882;while(EvergreenRosewood!=0){switch(EvergreenRosewood){case 27316:            for (int TundraSeasideSable = 0; TundraSeasideSable < ImpalaRope.KelpPerigeeVacation; TundraSeasideSable++)
            {
                if (CharmDone(TundraSeasideSable))
                {
                    ClayLinden = ClayLinden + 1;
                }
            }
EvergreenRosewood=64615;break;case 82702:ClayLinden=0;EvergreenRosewood=27316;break;case 37882:SaltEmeraldVermilion = PineCloverSpire(70,SaltEmeraldVermilion);EvergreenRosewood=13850;break;default:EvergreenRosewood=0;break;case 20668:SaltEmeraldVermilion = ValeGrove(110,SaltEmeraldVermilion);EvergreenRosewood=82702;break;case 64615:
            return ClayLinden;
case 13850:SaltEmeraldVermilion = HazeThorn(204,SaltEmeraldVermilion);EvergreenRosewood=20668;break;}}return default;        }
    }

    // -- credits -----------------------------------------------------------

    public static int BerryStingFact    {
        get { SaltEmeraldVermilion = PineCloverSpire(116,SaltEmeraldVermilion);return PlayerPrefs.GetInt(HalberdDebateSpeed.SlateCrestEmerald, MeetVortex.BlackUranium); }
    }
}
