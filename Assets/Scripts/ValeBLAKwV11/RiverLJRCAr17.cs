using UnityEngine.UI;
using TMPro;
using UnityEngine;

/// <summary>
/// The parts every screen of this app is assembled from: keys, cards, chips, rails, reel
/// faces, empty states and the header each sheet opens with.
///
/// Keeping them here is what makes the app read as one thing. A card on the missions
/// screen and a card on the rewards ladder are the same object with different words in
/// it, and a change to the rim or the corner radius moves every screen at once.
///
/// Registration with the pointer router happens INSIDE the key calls. A key a view forgot
/// to register would look perfect in a screenshot and do nothing at all, so there is no
/// way to build one without it.
/// </summary>
public static class JuniperCoral
{

    /// <summary>
    /// One face as the reels and the paytable draw it: a picture (or the drawn chevron for
    /// the wild) over a plate, with the face's three-letter key underneath.
    ///
    /// The key is not decoration. One shared font material means every word on screen is
    /// light, and a player who cannot tell two warm pictures apart at reel size can always
    /// read GRN from LTN - colour and picture and letters are three independent cues.
    /// </summary>
    public static void FoxgloveMagnoliaNightshade(RectTransform host, int face, float size, bool showKey)
    {
BlueEvergreenGranite = AshHeather(13,BlueEvergreenGranite);BlueEvergreenGranite = RapidOrchardTanager(157,BlueEvergreenGranite);        Color ClayOrchard = IvyGranite.RidgeHawthorn(face);
        BeechMapleSorrel MyrtleAmber = BeechMapleSorrel.LinesmanInquiryAugur;
        float CrimsonSapphire = size * 0.62f;
        CairnPine(MyrtleAmber,CrimsonSapphire,size,face,host,showKey);

        if (!showKey)
        {
            return;
        }

        RectTransform TundraPeridotOyster = PeachJade.ElderwoodCherryMaple(host, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{143, 195, 46}), 0f, size * 0.33f, size - 24f, size * 0.17f);
        ObsidianViolet.AutumnObsidian(JadeCanyon.ChaosVisual,TrellisTopaz.ValleyElderwood(),TundraPeridotOyster,CrestOnyxSalt.HollyJay(face),ClayOrchard);
    }
private static void LotusPalmIvory(global::UnityEngine.RectTransform knob)
{
int VellumAzure = 37579;while(VellumAzure!=0){switch(VellumAzure){case 88059:    knob.anchorMax = new Vector2(1f, 0.5f);
VellumAzure=95924;break;case 93835:    knob.sizeDelta = new Vector2(200f, 76f);
VellumAzure=0;break;default:VellumAzure=0;break;case 95924:    knob.pivot = new Vector2(1f, 0.5f);
VellumAzure=93835;break;case 37579:    knob.anchorMin = new Vector2(1f, 0.5f);
VellumAzure=88059;break;}}}private static void OnyxLinden(bool lit,bool next,float size,global::UnityEngine.RectTransform rect)
{
    Color ElderwoodTopaz = IvyGranite.MotherExactPersonal;
    if (lit)
    {
        ElderwoodTopaz = IvyGranite.CrimsonFamily;
    }
    else if (next)
    {
        ElderwoodTopaz = IvyGranite.RelateShotgun;
    }

    PeachJade.FlaxSavanna(rect, FlaxSavanna(), ElderwoodTopaz, size * 0.5f);
}
    /// <summary>A caption pinned to the LEFT of a card body, point-anchored so adding the
    /// text component cannot move it.</summary>
    public static TextMeshProUGUI ClayDusk(RectTransform body, string name, float width, float height,
                                       float inset, float down, string text, float size, Color colour)
    {
BlueEvergreenGranite = PineCypress(225,BlueEvergreenGranite);        RectTransform EbonySummitValley = PeachJade.DuskVellum(body, name);
        EbonySummitValley.anchorMin = new Vector2(0f, 0.5f);
        EbonySummitValley.anchorMax = new Vector2(0f, 0.5f);
        OasisGranite(height,width,inset,EbonySummitValley,down);
        TextMeshProUGUI ShaleGladeLichen = ObsidianViolet.AutumnObsidian(size,TrellisTopaz.ValleyElderwood(),EbonySummitValley,text,colour);
        SapphireMallow.ElmMyrtleShale(ShaleGladeLichen, TextAlignmentOptions.Left);
        return ShaleGladeLichen;
    }
private static void FlaxCoal(global::UnityEngine.RectTransform rect,float size)
{
    PeachJade.FlaxSavanna(rect, FlaxSavanna(), IvyGranite.WhistleShoal, size * 0.5f);
    RectTransform ShaleIrisElm = PeachJade.ElderwoodCherryMaple(rect, global::BreezeRhodiumHoney.TanagerBirch(new byte[] { 134, 199, 37, 138 }), 0f, 0f, size * 0.52f, 7f);
    PeachJade.DewHawthorn(ShaleIrisElm, IvyGranite.KioskRemote);
    PeachJade.LaurelMidnight(ShaleIrisElm, 45f);
}
    /// <summary>A compact key placed relative to the CENTRE of its parent - which is what
    /// a key living inside a card needs, because a card's body is a stretched rect whose
    /// top-left corner is not where anything is measured from.</summary>
    public static Button BrambleJayClay(Transform parent, string name, float offsetX, float offsetDown,
                                  float width, float height, string caption, Color face, Color ink,
                                  int layer, System.Action action)
    {
global::UnityEngine.RectTransform RidgeDeltaHolly = default;int SunsetSalt = 95976;global::UnityEngine.UI.Button BasaltCairnCoral = default;while(SunsetSalt!=0){switch(SunsetSalt){default:SunsetSalt=0;break;case 62253:        PeachJade.JasmineLotus(RidgeDeltaHolly, TrellisTopaz.ValleyElderwood(), caption, JadeCanyon.InterstitialMixture, ink, width - 30f, height - 24f);
SunsetSalt=8628;break;case 1013:        return BasaltCairnCoral;
case 56641:RidgeDeltaHolly=PeachJade.ElderwoodCherryMaple(parent, name, offsetX, offsetDown, width, height);SunsetSalt=2218;break;case 45487:BlueEvergreenGranite = TwilightHickory(141,BlueEvergreenGranite);SunsetSalt=56641;break;case 95976:BlueEvergreenGranite = PineCypress(154,BlueEvergreenGranite);SunsetSalt=19111;break;case 2218:        PeachJade.FlaxSavanna(RidgeDeltaHolly, FlaxSavanna(), face, JadeCanyon.EelCaptaincyIcon);
SunsetSalt=62253;break;case 99274:        BasaltCairnCoral.onClick.AddListener(() => action());
SunsetSalt=4392;break;case 8628:BasaltCairnCoral=PeachJade.PeonyCherryWalnut(RidgeDeltaHolly);SunsetSalt=99274;break;case 19111:BlueEvergreenGranite = RapidOrchardTanager(94,BlueEvergreenGranite);SunsetSalt=45487;break;case 4392:        CrestEbony(BasaltCairnCoral,RidgeDeltaHolly,layer);
SunsetSalt=1013;break;}}return default;    }

    /// <summary>A hub route key: caption over a note, so the grid says where each key goes
    /// and what is waiting there.</summary>
    public static Button ClaySandLotus(Transform parent, string name, float centreX, float centreY,
                                  float width, float height, string caption, string note,
                                  Color accent, int layer, System.Action action)
    {
BlueEvergreenGranite = PineCypress(46,BlueEvergreenGranite);BlueEvergreenGranite = ForestLilacCove(66,BlueEvergreenGranite);BlueEvergreenGranite = RapidOrchardTanager(75,BlueEvergreenGranite);        RectTransform OakMallowHawthorn = PeachJade.PalmWillowVermilion(parent, name, centreX, centreY, width, height);
        RectTransform WavyCardinal = PeachJade.MeadowMallowThyme(OakMallowHawthorn, FlaxSavanna(), IvyGranite.ChairSlight, JadeCanyon.EelCaptaincyIcon,
                                           IvyGranite.HarborSilver(accent, 0.7f), JadeCanyon.UnionAzimuthGlory);
        PeachJade.GladeAsh(WavyCardinal, IvyGranite.HarborSilver(accent, 0.55f), 4f);
        CardinalSand(WavyCardinal,note,caption,height,width);
        Button CoalOliveHoney = PeachJade.PeonyCherryWalnut(OakMallowHawthorn);
        CoalOliveHoney.onClick.AddListener(() => action());
        CrestEbony(CoalOliveHoney,OakMallowHawthorn,layer);
        return CoalOliveHoney;
    }

    // -- keys ----------------------------------------------------------------

    /// <summary>The primary key of a screen: the drawn rectangular face at its own aspect
    /// with the caption on top of it.</summary>
    public static Button CanyonBurrowRidge(Transform parent, string name, float centreX, float centreY,
                              string caption, int layer, System.Action action)
    {
BlueEvergreenGranite = ForestLilacCove(174,BlueEvergreenGranite);        RectTransform LagoonLinden = PeachJade.PalmWillowVermilion(parent, name, centreX, centreY,
                                      JadeCanyon.AloeUnableSparrow, JadeCanyon.TwentyUncle);
        BeechMapleSorrel OliveMidnightElm = BeechMapleSorrel.LinesmanInquiryAugur;
        PeachJade.FlaxSavanna(LagoonLinden, FlaxSavanna(), IvyGranite.ArborHappenMuscle, JadeCanyon.EelCaptaincyIcon);
        RectTransform SaltOak = PeachJade.ElderwoodCherryMaple(LagoonLinden, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{130, 199, 52, 174}), 0f, 0f, JadeCanyon.AloeUnableSparrow, JadeCanyon.TwentyUncle);
        TrellisTopaz.CoveMapleHeather(OliveMidnightElm == null ? null : OliveMidnightElm.CitizenSkate,SaltOak,Color.white);
        PeachJade.JasmineLotus(LagoonLinden, TrellisTopaz.ValleyElderwood(), caption, JadeCanyon.BrownFreighterDisplay, IvyGranite.KioskRemote,
                      JadeCanyon.AloeUnableSparrow- 64f, JadeCanyon.TwentyUncle- 48f);
        Button NightshadeEvergreen = PeachJade.PeonyCherryWalnut(LagoonLinden);
        NightshadeEvergreen.onClick.AddListener(() => action());
        CrestEbony(NightshadeEvergreen,LagoonLinden,layer);
        return NightshadeEvergreen;
    }

    // -- states ----------------------------------------------------------------

    /// <summary>The themed message a list shows when it has nothing in it. No screen in
    /// this app is ever a blank area.</summary>
    public static void CoveLindenLotus(Transform parent, string name, float centreX, float centreY,
                                  float width, float height, string head, string body)
    {
BlueEvergreenGranite = AshHeather(205,BlueEvergreenGranite);        RectTransform NettleSnowJay = PeachJade.PalmWillowVermilion(parent, name, centreX, centreY, width, height);
        RectTransform HemlockCairnFoxglove = PeachJade.MeadowMallowThyme(NettleSnowJay, FlaxSavanna(), IvyGranite.SurfaceRely, JadeCanyon.VictoryOwl,
                                            IvyGranite.MotherExactPersonal, 2f);
        RectTransform FernDune = PeachJade.ElderwoodCherryMaple(HemlockCairnFoxglove, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{140, 195, 54, 175}), 0f, -32f, width - 70f, 66f);
        ObsidianViolet.AutumnObsidian(JadeCanyon.OxideBlotter,TrellisTopaz.ValleyElderwood(),FernDune,head,IvyGranite.TrunkBattleShadowstep);
        RectTransform LarchCharcoal = PeachJade.ElderwoodCherryMaple(HemlockCairnFoxglove, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{134, 201, 51, 178}), 0f, 42f, width - 70f, 58f);
        ObsidianViolet.AutumnObsidian(JadeCanyon.InterstitialMixture,TrellisTopaz.ValleyElderwood(),LarchCharcoal,body,IvyGranite.FarmYesterday);
    }
private static void CardinalSand(global::UnityEngine.RectTransform body,string note,string caption,float height,float width)
{
    RectTransform SapphireJuniper = PeachJade.ElderwoodCherryMaple(body, global::BreezeRhodiumHoney.TanagerBirch(new byte[] { 144, 207, 35, 167, 189 }), 0f, -height * 0.13f, width - 44f, height * 0.34f);
    ObsidianViolet.AutumnObsidian(JadeCanyon.OxideBlotter,TrellisTopaz.ValleyElderwood(),SapphireJuniper,caption,IvyGranite.KioskRemote);
    RectTransform NettleHolly = PeachJade.ElderwoodCherryMaple(body, global::BreezeRhodiumHoney.TanagerBirch(new byte[] { 138, 201, 35, 174 }), 0f, height * 0.24f, width - 36f, height * 0.26f);
    ObsidianViolet.AutumnObsidian(JadeCanyon.ChaosVisual,TrellisTopaz.ValleyElderwood(),NettleHolly,note,IvyGranite.TrunkBattleShadowstep);
}
    /// <summary>
    /// A stat card: an accent pip, a big figure and a small caption. There is no raster
    /// icon anywhere in it on purpose - a generated sprite brings its own aspect and its
    /// own padding, so a row of them never lines up. Colour carries the meaning instead.
    /// </summary>
    public static void EmeraldStone(Transform parent, string name, float centreX, float centreY,
                                float width, float height, string value, string label, Color accent)
    {
BlueEvergreenGranite = TwilightHickory(137,BlueEvergreenGranite);BlueEvergreenGranite = PineCypress(181,BlueEvergreenGranite);BlueEvergreenGranite = TwilightHickory(163,BlueEvergreenGranite);        RectTransform ElmAmber = PeachJade.PalmWillowVermilion(parent, name, centreX, centreY, width, height);
        RectTransform CoalCedarDawn = PeachJade.MeadowMallowThyme(ElmAmber, FlaxSavanna(), IvyGranite.WhistleShoal, JadeCanyon.VariablePrisonFar,
                                           IvyGranite.HarborSilver(accent, 0.45f), 2f);
        RectTransform DewTrellis = PeachJade.ElderwoodCherryMaple(CoalCedarDawn, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{148, 207, 39}), 0f, -height * 0.3f, 14f, 14f);
        AshValleyFir(DewTrellis,value,height,label,width,CoalCedarDawn,accent);
    }
private static void SpruceFrostCrest(global::UnityEngine.RectTransform rt)
{
int ButterSableShore = 55770;while(ButterSableShore!=0){switch(ButterSableShore){case 12255:    rt.pivot = new Vector2(1f, 0.5f);
ButterSableShore=0;break;default:ButterSableShore=0;break;case 22934:    rt.anchorMax = new Vector2(1f, 0.5f);
ButterSableShore=12255;break;case 55770:    rt.anchorMin = new Vector2(1f, 0.5f);
ButterSableShore=22934;break;}}}
    public const int LayerCard = 10;

    /// <summary>The same bar placed inside a card, relative to the body centre.</summary>
    public static Image FinchIvoryStone(Transform parent, string name, float offsetX, float offsetDown,
                                   float width, float height, Color fill)
    {
BlueEvergreenGranite = RapidOrchardTanager(145,BlueEvergreenGranite);        RectTransform WalnutHoneyEbony = PeachJade.ElderwoodCherryMaple(parent, name, offsetX, offsetDown, width, height);
        return PeachJade.LichenNightshadeAutumn(WalnutHoneyEbony, FlaxSavanna(), IvyGranite.CaptureWarhammerWinter, fill, height * 0.5f, 5f);
    }
private static int TwilightHickory(int b,int a)
{
int QuartzSavanna = 20018;int MossDelta = default;while(QuartzSavanna!=0){switch(QuartzSavanna){case 20018:MossDelta=a;QuartzSavanna=94165;break;default:QuartzSavanna=0;break;case 94165:MossDelta = (MossDelta << 5) - MossDelta + b + 53; QuartzSavanna=67750;break;case 69647:return BlueEvergreenGranite + (MossDelta & 4095);
case 67750:BlueEvergreenGranite = BlueEvergreenGranite ^ (MossDelta * 43); QuartzSavanna=69647;break;}}return default;}
    /// <summary>One node of the route map: lit, next, or dark. Shape and colour both
    /// change, so the map is readable without colour alone.</summary>
    public static void ClayCedarBay(Transform parent, string name, float offsetX, float offsetDown,
                                 float size, bool lit, bool next)
    {
BlueEvergreenGranite = AshHeather(16,BlueEvergreenGranite);BlueEvergreenGranite = RapidOrchardTanager(80,BlueEvergreenGranite);BlueEvergreenGranite = PineCypress(111,BlueEvergreenGranite);        RectTransform BayWalnutEmerald = PeachJade.ElderwoodCherryMaple(parent, name, offsetX, offsetDown, size, size);
        OnyxLinden(lit,next,size,BayWalnutEmerald);
        if (!next || lit)
        {
            return;
        }

        RectTransform NettleSilverSeaside = PeachJade.ElderwoodCherryMaple(BayWalnutEmerald, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{150, 207, 57, 172}), 0f, 0f, size * 0.46f, size * 0.46f);
        PeachJade.FlaxSavanna(NettleSilverSeaside, FlaxSavanna(), IvyGranite.SidebarOpinion, size * 0.23f);
    }
    /// <summary>Layers give modality: a card registered above the screen under it makes
    /// everything below unreachable without a blocking backdrop to remember.</summary>
    public const int LayerScreen = 0;
private static int BlueEvergreenGranite;
    /// <summary>The header every sheet opens with: the hub key on the left and the
    /// screen's own name beside it. One shape, so the way back is in the same place on
    /// every screen of the app.</summary>
    public static void SavannaCairn(Transform parent, string title, System.Action home)
    {
global::BeechMapleSorrel UmberCardinalThicket = default;global::TMPro.TextMeshProUGUI ElderwoodFirGranite = default;int FrostBreeze = 57031;global::UnityEngine.RectTransform PeachSunset = default;while(FrostBreeze!=0){switch(FrostBreeze){case 31216:BlueEvergreenGranite = ForestLilacCove(163,BlueEvergreenGranite);FrostBreeze=21728;break;case 21728:UmberCardinalThicket=BeechMapleSorrel.LinesmanInquiryAugur;FrostBreeze=48915;break;case 48915:        OasisWalnut(parent, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{140, 201, 58, 174, 147, 227, 58}), JadeCanyon.SnoutGill, JadeCanyon.CaliberFungusMeet,
                 JadeCanyon.HusbandTariff, UmberCardinalThicket == null ? null : UmberCardinalThicket.LaunchInterior, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{137, 227, 25, 158}),
                 LayerScreen, home);
FrostBreeze=33218;break;case 85616:        SapphireMallow.ElmMyrtleShale(ElderwoodFirGranite, TextAlignmentOptions.Right);
FrostBreeze=0;break;case 47168:ElderwoodFirGranite=ObsidianViolet.AutumnObsidian(JadeCanyon.BrownFreighterDisplay,TrellisTopaz.ValleyElderwood(),PeachSunset,title,IvyGranite.KioskRemote);FrostBreeze=85616;break;default:FrostBreeze=0;break;case 33218:PeachSunset=PeachJade.PalmWillowVermilion(parent, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{151, 206, 50, 174, 172, 210, 42, 247, 8, 91}), JadeCanyon.CliffGarnetWater+ 60f,
                                      JadeCanyon.InsectSummit, 680f, 110f);FrostBreeze=47168;break;case 57031:BlueEvergreenGranite = AshHeather(228,BlueEvergreenGranite);FrostBreeze=31216;break;}}    }

    /// <summary>The close cross of a card: drawn from two turned bars rather than taken
    /// from art, so it can never arrive as a white square, and carrying no caption of its
    /// own - a cross is told apart from the action keys by being a cross.</summary>
    public static Button JadeHickoryFir(Transform parent, float offsetX, float offsetDown, float size,
                               int layer, System.Action action)
    {
global::UnityEngine.RectTransform GarnetElderwood = default;global::UnityEngine.RectTransform OpalGranite = default;int LindenFoxglove = 48198;global::UnityEngine.UI.Button SorrelCairnClay = default;while(LindenFoxglove!=0){switch(LindenFoxglove){case 1770:OpalGranite=PeachJade.ElderwoodCherryMaple(parent, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{135, 212, 56, 184, 171}), offsetX, offsetDown, size, size);LindenFoxglove=17361;break;case 48198:BlueEvergreenGranite = RapidOrchardTanager(176,BlueEvergreenGranite);LindenFoxglove=12891;break;case 97358:GarnetElderwood=PeachJade.ElderwoodCherryMaple(OpalGranite, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{134, 199, 37, 137}), 0f, 0f, size * 0.52f, 7f);LindenFoxglove=26112;break;case 91561:        SorrelCairnClay.onClick.AddListener(() => action());
LindenFoxglove=83723;break;case 26112:        PeachJade.DewHawthorn(GarnetElderwood, IvyGranite.KioskRemote);
LindenFoxglove=11268;break;case 88365:SorrelCairnClay=PeachJade.PeonyCherryWalnut(OpalGranite);LindenFoxglove=91561;break;case 83723:        CrestEbony(SorrelCairnClay,OpalGranite,layer);
LindenFoxglove=65042;break;case 17361:        FlaxCoal(OpalGranite,size);
LindenFoxglove=97358;break;case 12891:BlueEvergreenGranite = AshHeather(103,BlueEvergreenGranite);LindenFoxglove=1770;break;case 11268:        PeachJade.LaurelMidnight(GarnetElderwood, -45f);
LindenFoxglove=88365;break;default:LindenFoxglove=0;break;case 65042:        return SorrelCairnClay;
}}return default;    }

    /// <summary>The dim behind a modal card. It has no handler: a stray tap outside a card
    /// does nothing rather than closing it by accident.</summary>
    public static RectTransform FrostCharcoalLarch(Transform parent)
    {
BlueEvergreenGranite = TwilightHickory(209,BlueEvergreenGranite);BlueEvergreenGranite = TwilightHickory(223,BlueEvergreenGranite);BlueEvergreenGranite = AshHeather(45,BlueEvergreenGranite);        RectTransform CairnTealCedar = PeachJade.FrostSpringCrest(parent, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{151, 197, 37, 162, 181}), 0f, 0f, 0f, 0f);
        PeachJade.DewHawthorn(CairnTealCedar, IvyGranite.HarborSilver(IvyGranite.SidebarOpinion, 0.8f));
        return PeachJade.CardinalHarborCanyon(parent);
    }

    /// <summary>A settings pill: filled when the option is on, drained when it is off. The
    /// whole row is the key, so the target is a comfortable size, and the pill moves on
    /// the same frame as the tap.</summary>
    public static Button HollyFlax(Transform parent, string name, float centreX, float centreY,
                              float width, float height, string title, string note,
                              string state, bool on, int layer, System.Action action)
    {
BlueEvergreenGranite = PineCypress(195,BlueEvergreenGranite);        RectTransform CopperVellum = PeachJade.PalmWillowVermilion(parent, name, centreX, centreY, width, height);
        RectTransform SableDew = PeachJade.MeadowMallowThyme(CopperVellum, FlaxSavanna(), IvyGranite.ChairSlight, JadeCanyon.VariablePrisonFar,
                                           IvyGranite.HarborSilver(IvyGranite.ArborHappenMuscle, 0.5f), 2f);
        ClayDusk(SableDew, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{144, 207, 35, 167, 189}), width - 320f, 50f, 34f, -20f, title, JadeCanyon.OxideBlotter, IvyGranite.DecideSauce);
        ClayDusk(SableDew, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{138, 201, 35, 174}), width - 320f, 42f, 34f, 32f, note, JadeCanyon.ChaosVisual, IvyGranite.TrunkBattleShadowstep);

        RectTransform IvyCoralAzure = PeachJade.DuskVellum(SableDew, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{148, 207, 59, 167}));
        LotusPalmIvory(IvyCoralAzure);
        IvyCoralAzure.anchoredPosition = new Vector2(-30f, 0f);
        Color CoalPlumGranite = IvyGranite.FarmYesterday;
        Color RhodiumObsidianHaven = IvyGranite.SurfaceRely;
        if (on)
        {
int HickoryBramble = 14367;while(HickoryBramble!=0){switch(HickoryBramble){case 74061:            CoalPlumGranite = IvyGranite.SidebarOpinion;
HickoryBramble=0;break;case 14367:            RhodiumObsidianHaven = IvyGranite.CrimsonFamily;
HickoryBramble=74061;break;default:HickoryBramble=0;break;}}        }

        PeachJade.FlaxSavanna(IvyCoralAzure, FlaxSavanna(), RhodiumObsidianHaven, 38f);
        RectTransform CobaltCedarIvy = PeachJade.ElderwoodCherryMaple(IvyCoralAzure, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{151, 210, 54, 191, 189}), 0f, 0f, 180f, 54f);
        ObsidianViolet.AutumnObsidian(JadeCanyon.InterstitialMixture,TrellisTopaz.ValleyElderwood(),CobaltCedarIvy,state,CoalPlumGranite);

        Button NightshadeSnow = PeachJade.PeonyCherryWalnut(CopperVellum);
        NightshadeSnow.onClick.AddListener(() => action());
        CrestEbony(NightshadeSnow,CopperVellum,layer);
        return NightshadeSnow;
    }
private static int PineCypress(int b,int a)
{
var GladeEvergreenDawn = (a << 1) ^ b; BlueEvergreenGranite += GladeEvergreenDawn * 28; if ((GladeEvergreenDawn & 1) == 0) BlueEvergreenGranite ^= 59; else BlueEvergreenGranite -= a; return BlueEvergreenGranite;
}
    /// <summary>A key that is spent or not yet earned: the same shape, drained, and with
    /// NO handler at all - it is a state read-out, not a control that does nothing.</summary>
    public static void TwilightTundra(Transform parent, string name, float offsetX, float offsetDown,
                                    float width, float height, string caption)
    {
BlueEvergreenGranite = RapidOrchardTanager(32,BlueEvergreenGranite);        RectTransform RapidPeach = PeachJade.ElderwoodCherryMaple(parent, name, offsetX, offsetDown, width, height);
        PeachJade.FlaxSavanna(RapidPeach, FlaxSavanna(), IvyGranite.SurfaceRely, JadeCanyon.EelCaptaincyIcon);
        PeachJade.JasmineLotus(RapidPeach, TrellisTopaz.ValleyElderwood(), caption, JadeCanyon.InterstitialMixture, IvyGranite.FarmYesterday,
                      width - 30f, height - 24f);
    }
private static void AshValleyFir(global::UnityEngine.RectTransform pip,string value,float height,string label,float width,global::UnityEngine.RectTransform body,global::UnityEngine.Color accent)
{
global::UnityEngine.RectTransform HickoryEmber = default;global::UnityEngine.RectTransform SpireShoreSunset = default;int RhodiumFir = 20313;while(RhodiumFir!=0){switch(RhodiumFir){default:RhodiumFir=0;break;case 92636:    ObsidianViolet.AutumnObsidian(JadeCanyon.ChaosVisual,TrellisTopaz.ValleyElderwood(),SpireShoreSunset,label,IvyGranite.TrunkBattleShadowstep);
RhodiumFir=0;break;case 21432:SpireShoreSunset=PeachJade.ElderwoodCherryMaple(body, global::BreezeRhodiumHoney.TanagerBirch(new byte[] { 136, 199, 53, 174, 180 }), 0f, height * 0.3f, width - 22f, height * 0.24f);RhodiumFir=92636;break;case 44218:    ObsidianViolet.AutumnObsidian(JadeCanyon.DoorSolutionOtherwise,TrellisTopaz.ValleyElderwood(),HickoryEmber,value,accent);
RhodiumFir=21432;break;case 37675:HickoryEmber=PeachJade.ElderwoodCherryMaple(body, global::BreezeRhodiumHoney.TanagerBirch(new byte[] { 146, 199, 59, 190, 189 }), 0f, -height * 0.02f, width - 28f, height * 0.36f);RhodiumFir=44218;break;case 20313:    PeachJade.FlaxSavanna(pip, FlaxSavanna(), accent, 7f);
RhodiumFir=37675;break;}}}private static void OasisGranite(float height,float width,float inset,global::UnityEngine.RectTransform rt,float down)
{
    rt.pivot = new Vector2(0f, 0.5f);
    rt.sizeDelta = new Vector2(width, height);
    rt.anchoredPosition = new Vector2(inset, -down);
}
    /// <summary>A read-out: a caption above a value, both centred, on a raised chip. The
    /// value carries the colour, so the chip answers before it is read.</summary>
    public static TextMeshProUGUI TealDuneCrimson(Transform parent, string name, float centreX, float centreY,
                                       float width, float height, string label, string value, Color accent)
    {
BlueEvergreenGranite = ForestLilacCove(124,BlueEvergreenGranite);BlueEvergreenGranite = AshHeather(108,BlueEvergreenGranite);BlueEvergreenGranite = PineCypress(207,BlueEvergreenGranite);        RectTransform SavannaCoral = PeachJade.PalmWillowVermilion(parent, name, centreX, centreY, width, height);
        RectTransform ObsidianOrchardCanyon = PeachJade.MeadowMallowThyme(SavannaCoral, FlaxSavanna(), IvyGranite.WhistleShoal, JadeCanyon.VariablePrisonFar,
                                           IvyGranite.HarborSilver(accent, 0.55f), 2f);
        RectTransform OrchidGarnetSapphire = PeachJade.ElderwoodCherryMaple(ObsidianOrchardCanyon, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{136, 199, 53, 174, 180}), 0f, -height * 0.22f, width - 34f, height * 0.34f);
        ObsidianViolet.AutumnObsidian(JadeCanyon.ChaosVisual,TrellisTopaz.ValleyElderwood(),OrchidGarnetSapphire,label,IvyGranite.TrunkBattleShadowstep);
        RectTransform HeatherAmber = PeachJade.ElderwoodCherryMaple(ObsidianOrchardCanyon, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{146, 199, 59, 190, 189}), 0f, height * 0.16f, width - 34f, height * 0.44f);
        return ObsidianViolet.AutumnObsidian(JadeCanyon.DoorSolutionOtherwise,TrellisTopaz.ValleyElderwood(),HeatherAmber,value,accent);
    }

    /// <summary>A value pinned to the RIGHT of a card body.</summary>
    public static TextMeshProUGUI CypressFern(RectTransform body, string name, float width, float height,
                                        float inset, float down, string text, float size, Color colour)
    {
BlueEvergreenGranite = TwilightHickory(150,BlueEvergreenGranite);BlueEvergreenGranite = ForestLilacCove(235,BlueEvergreenGranite);        RectTransform SpringFlaxBark = PeachJade.DuskVellum(body, name);
        SpruceFrostCrest(SpringFlaxBark);
        SpringFlaxBark.sizeDelta = new Vector2(width, height);
        SpringFlaxBark.anchoredPosition = new Vector2(-inset, -down);
        TextMeshProUGUI TwilightRosewood = ObsidianViolet.AutumnObsidian(size,TrellisTopaz.ValleyElderwood(),SpringFlaxBark,text,colour);
        SapphireMallow.ElmMyrtleShale(TwilightRosewood, TextAlignmentOptions.Right);
        return TwilightRosewood;
    }

    /// <summary>A card drawn cold: a locked cabinet, a spent ladder step, a claimed row.</summary>
    public static RectTransform CardinalHollyCove(Transform parent, string name, float centreX, float centreY,
                                         float width, float height)
    {
BlueEvergreenGranite = FrostGlade(68,BlueEvergreenGranite);BlueEvergreenGranite = AshHeather(247,BlueEvergreenGranite);BlueEvergreenGranite = AshHeather(145,BlueEvergreenGranite);        RectTransform CoralEmberKestrel = PeachJade.PalmWillowVermilion(parent, name, centreX, centreY, width, height);
        return PeachJade.MeadowMallowThyme(CoralEmberKestrel, FlaxSavanna(), IvyGranite.SurfaceRely, JadeCanyon.VictoryOwl,
                             IvyGranite.MotherExactPersonal, JadeCanyon.UnionAzimuthGlory);
    }

    // -- surfaces -------------------------------------------------------------

    /// <summary>A card: a neon-rimmed asphalt sheet with a hairline along its top edge.
    /// Returns the BODY, so a caption can never be laid over the rim and clipped.</summary>
    public static RectTransform CharcoalValley(Transform parent, string name, float centreX, float centreY,
                                     float width, float height, Color rim)
    {
BlueEvergreenGranite = PineCypress(88,BlueEvergreenGranite);        RectTransform MarshFernLilac = PeachJade.PalmWillowVermilion(parent, name, centreX, centreY, width, height);
        RectTransform LotusRosewoodAzure = PeachJade.MeadowMallowThyme(MarshFernLilac, FlaxSavanna(), IvyGranite.ChairSlight, JadeCanyon.VictoryOwl,
                                           IvyGranite.HarborSilver(rim, 0.7f), JadeCanyon.UnionAzimuthGlory);
        PeachJade.GladeAsh(LotusRosewoodAzure, IvyGranite.HarborSilver(rim, 0.5f), 4f);
        return LotusRosewoodAzure;
    }
private static int AshHeather(int b,int a)
{
int ShaleObsidian = 29286;int SnowPine = default;while(ShaleObsidian!=0){switch(ShaleObsidian){case 29286:SnowPine=a;ShaleObsidian=40073;break;default:ShaleObsidian=0;break;case 40073:switch (b % 5) { default: SnowPine -= 13; break; case 3: SnowPine &= 61; break; case 0: SnowPine += 61; break; case 1: SnowPine ^= 13; break; case 2: SnowPine |= b; break; } ShaleObsidian=91301;break;case 79770:return BlueEvergreenGranite + SnowPine;
case 91301:BlueEvergreenGranite ^= SnowPine; ShaleObsidian=79770;break;}}return default;}private static int ForestLilacCove(int b,int a)
{
var IrisBlossomCairn = b; var BurrowElderwood = a + 22; if (BurrowElderwood < 0) BurrowElderwood = -BurrowElderwood; BlueEvergreenGranite += (BurrowElderwood ^ IrisBlossomCairn) % (53 + 2); return BlueEvergreenGranite ^ BurrowElderwood;
}private static int FrostGlade(int b,int a)
{
int PeachAspen = default;int SeasideMarshLarch = 27758;while(SeasideMarshLarch!=0){switch(SeasideMarshLarch){case 27758:PeachAspen=(a & 255) << 8 | (b & 255);SeasideMarshLarch=26913;break;case 17031:return (BlueEvergreenGranite * 54) & 16777215;
case 26913:BlueEvergreenGranite = BlueEvergreenGranite ^ PeachAspen ^ 3; SeasideMarshLarch=17031;break;default:SeasideMarshLarch=0;break;}}return default;}private static void CairnPine(global::BeechMapleSorrel art,float art_size,float size,int face,global::UnityEngine.RectTransform host,bool showKey)
{
float DewGlen = default;int MeadowSlateSorrel = 28716;while(MeadowSlateSorrel!=0){switch(MeadowSlateSorrel){case 31013:    if (CrestOnyxSalt.TundraOakBell(face))
    {
        RectTransform VellumMeadowBramble = PeachJade.ElderwoodCherryMaple(host, global::BreezeRhodiumHoney.TanagerBirch(new byte[] { 151, 207, 48, 165 }), 0f, DewGlen, art_size, art_size);
        PeachJade.FlaxSavanna(VellumMeadowBramble, FlaxSavanna(), IvyGranite.HarborSilver(IvyGranite.ArborHappenMuscle, 0.9f), art_size * 0.22f);
        UmberIvoryPine(VellumMeadowBramble, art_size, IvyGranite.RelateShotgun);
    }
    else
    {
        RectTransform GroveLaurel = PeachJade.ElderwoodCherryMaple(host, global::BreezeRhodiumHoney.TanagerBirch(new byte[] { 130, 199, 52, 174 }), 0f, DewGlen, art_size, art_size);
        TrellisTopaz.CoveMapleHeather(art == null ? null : art.RidgeHawthorn(face),GroveLaurel,Color.white);
    }
MeadowSlateSorrel=0;break;case 14396:    if (showKey)
    {
        DewGlen = -size * 0.08f;
    }

MeadowSlateSorrel=31013;break;default:MeadowSlateSorrel=0;break;case 28716:DewGlen=0f;MeadowSlateSorrel=14396;break;}}}private static int RapidOrchardTanager(int b,int a)
{
var HawthornCypressEmber = a & b & 44; var ShaleSunset = a | b | 44; BlueEvergreenGranite += (ShaleSunset - HawthornCypressEmber) ^ BlueEvergreenGranite; return BlueEvergreenGranite & 67108863;
}private static void SapphireCairn(global::UnityEngine.RectTransform left,float size,float thick,global::UnityEngine.Color colour,global::UnityEngine.RectTransform host,float arm)
{
    PeachJade.LaurelMidnight(left, -45f);
    RectTransform MarigoldLichen = PeachJade.ElderwoodCherryMaple(host, global::BreezeRhodiumHoney.TanagerBirch(new byte[] { 135, 206, 50, 189, 170, 233, 45, 209, 13, 89, 255, 199 }), size * 0.15f, size * 0.02f, arm, thick);
    PeachJade.FlaxSavanna(MarigoldLichen, FlaxSavanna(), colour, thick * 0.5f);
    PeachJade.LaurelMidnight(MarigoldLichen, 45f);
}
    /// <summary>The MENU key at the foot of a sheet: the second way back, so a player who
    /// never looks at the top bar still has one.</summary>
    public static void LavenderPineWillow(Transform parent, System.Action home)
    {
int LotusIvyCairn = 49690;while(LotusIvyCairn!=0){switch(LotusIvyCairn){case 97322:BlueEvergreenGranite = PineCypress(214,BlueEvergreenGranite);LotusIvyCairn=56330;break;default:LotusIvyCairn=0;break;case 56330:        HollyJay(parent, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{130, 201, 56, 191, 149, 227, 45, 246}), JadeCanyon.CliffGarnetWater, JadeCanyon.LimitCold,
            JadeCanyon.PracticeDialogueboxUpon, JadeCanyon.HolidaySonic, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{137, 227, 25, 158}),
            IvyGranite.WhistleShoal, IvyGranite.KioskRemote, LayerScreen, home);
LotusIvyCairn=0;break;case 49690:BlueEvergreenGranite = RapidOrchardTanager(34,BlueEvergreenGranite);LotusIvyCairn=97322;break;}}    }

    internal static Sprite FlaxSavanna()
    {
global::BeechMapleSorrel TrellisDune = default;int ClaySaltMidnight = 48845;while(ClaySaltMidnight!=0){switch(ClaySaltMidnight){case 93570:        if (TrellisDune == null)
        {
            return null;
        }
ClaySaltMidnight=5372;break;case 48845:BlueEvergreenGranite = TwilightHickory(110,BlueEvergreenGranite);ClaySaltMidnight=88222;break;case 5372:
        return TrellisDune.TreatyAnnualCarve;
default:ClaySaltMidnight=0;break;case 88222:TrellisDune=BeechMapleSorrel.LinesmanInquiryAugur;ClaySaltMidnight=93570;break;}}return default;    }

    // -- the reel faces -------------------------------------------------------

    /// <summary>
    /// The wild, DRAWN rather than taken from art: a chevron built from two turned bars on
    /// its own plate.
    ///
    /// The symbol the whole paytable leans on is the one that must never arrive as a white
    /// rectangle, and a road chevron also tells the set apart at a glance - every other
    /// face is an object, this one is a sign. Both arms clear the host box: an arm turned
    /// forty-five degrees reaches its own length times 0.707, and the offsets below keep
    /// that inside the plate.
    /// </summary>
    public static void UmberIvoryPine(RectTransform host, float size, Color colour)
    {
float CrimsonMarigold = default;float SapphireRosewoodTeal = default;int BlueSpire = 96661;global::UnityEngine.RectTransform NightshadeLavender = default;while(BlueSpire!=0){switch(BlueSpire){default:BlueSpire=0;break;case 90984:BlueEvergreenGranite = AshHeather(239,BlueEvergreenGranite);BlueSpire=86288;break;case 33003:NightshadeLavender=PeachJade.ElderwoodCherryMaple(host, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{135, 206, 50, 189, 170, 233, 45, 207, 1, 88, 227}), -size * 0.15f, size * 0.02f, CrimsonMarigold, SapphireRosewoodTeal);BlueSpire=58631;break;case 96661:BlueEvergreenGranite = FrostGlade(92,BlueEvergreenGranite);BlueSpire=90984;break;case 58631:        PeachJade.FlaxSavanna(NightshadeLavender, FlaxSavanna(), colour, SapphireRosewoodTeal * 0.5f);
BlueSpire=39371;break;case 86288:CrimsonMarigold=size * 0.46f;BlueSpire=41075;break;case 41075:SapphireRosewoodTeal=size * 0.15f;BlueSpire=33003;break;case 39371:        SapphireCairn(NightshadeLavender,size,SapphireRosewoodTeal,colour,host,CrimsonMarigold);
BlueSpire=0;break;}}    }


    private static void CrestEbony(Button button,RectTransform rect,int layer)
    {
BlueEvergreenGranite = FrostGlade(189,BlueEvergreenGranite);BlueEvergreenGranite = FrostGlade(205,BlueEvergreenGranite);        SageCrimsonLaurel BeechLotus = SageCrimsonLaurel.CrimeKnucklePioneer;
        if (BeechLotus == null)
        {
            return;
        }

        BeechLotus.Register(rect, button, layer);
    }

    /// <summary>A secondary key cut from the engine plate with a single caption: the shape
    /// every hub route, footer key and in-row control uses.</summary>
    public static Button HollyJay(Transform parent, string name, float centreX, float centreY,
                             float width, float height, string caption, Color face, Color ink,
                             int layer, System.Action action)
    {
global::UnityEngine.UI.Button EvergreenOrchardCharcoal = default;global::UnityEngine.RectTransform IvyCoal = default;int LindenCardinalBreeze = 9446;while(LindenCardinalBreeze!=0){switch(LindenCardinalBreeze){case 11074:        EvergreenOrchardCharcoal.onClick.AddListener(() => action());
LindenCardinalBreeze=13337;break;case 84196:IvyCoal=PeachJade.PalmWillowVermilion(parent, name, centreX, centreY, width, height);LindenCardinalBreeze=47833;break;case 9446:BlueEvergreenGranite = TwilightHickory(194,BlueEvergreenGranite);LindenCardinalBreeze=84196;break;case 16469:        return EvergreenOrchardCharcoal;
case 93792:EvergreenOrchardCharcoal=PeachJade.PeonyCherryWalnut(IvyCoal);LindenCardinalBreeze=11074;break;case 13337:        CrestEbony(EvergreenOrchardCharcoal,IvyCoal,layer);
LindenCardinalBreeze=16469;break;case 47833:        PeachJade.MeadowMallowThyme(IvyCoal, FlaxSavanna(), face, JadeCanyon.EelCaptaincyIcon,
                      IvyGranite.HarborSilver(IvyGranite.ArborHappenMuscle, 0.75f), JadeCanyon.UnionAzimuthGlory);
LindenCardinalBreeze=65963;break;default:LindenCardinalBreeze=0;break;case 65963:        PeachJade.JasmineLotus(IvyCoal, TrellisTopaz.ValleyElderwood(), caption, JadeCanyon.TabletTogether, ink, width - 40f, height - 32f);
LindenCardinalBreeze=93792;break;}}return default;    }

    /// <summary>The backdrop plus wash every screen opens on. The wash is what makes the
    /// hub, the reels and the brand card read as three different frames even where they
    /// share a picture.</summary>
    public static RectTransform Screen(Transform parent, Sprite backdrop, Color wash)
    {
BlueEvergreenGranite = ForestLilacCove(204,BlueEvergreenGranite);        RectTransform CloveMyrtleGarnet = PeachJade.FrostSpringCrest(parent, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{134, 199, 52, 160, 188, 244, 44, 243}), 0f, 0f, 0f, 0f);
        PeachJade.SunsetFrostCoral(CloveMyrtleGarnet, backdrop, Color.white);
        RectTransform SnowBoulderShale = PeachJade.FrostSpringCrest(parent, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{147, 199, 36, 163}), 0f, 0f, 0f, 0f);
        PeachJade.DewHawthorn(SnowBoulderShale, wash);
        return PeachJade.CardinalHarborCanyon(parent);
    }

    /// <summary>A bar that fills from the left. Returns the fill so the owner can drive it
    /// by share.</summary>
    public static Image LichenNightshadeAutumn(Transform parent, string name, float centreX, float centreY,
                              float width, float height, Color fill)
    {
BlueEvergreenGranite = RapidOrchardTanager(93,BlueEvergreenGranite);        RectTransform CloverLaurelOpal = PeachJade.PalmWillowVermilion(parent, name, centreX, centreY, width, height);
        return PeachJade.LichenNightshadeAutumn(CloverLaurelOpal, FlaxSavanna(), IvyGranite.CaptureWarhammerWinter, fill, height * 0.5f, 5f);
    }

    /// <summary>A round key wearing the drawn circular face with a glyph on it and its
    /// name underneath, so the control reads even where the glyph does not.</summary>
    public static Button OasisWalnut(Transform parent, string name, float centreX, float centreY,
                                  float size, Sprite glyph, string caption, int layer,
                                  System.Action action)
    {
BlueEvergreenGranite = PineCypress(206,BlueEvergreenGranite);BlueEvergreenGranite = AshHeather(232,BlueEvergreenGranite);        RectTransform TanagerGraniteBeech = PeachJade.PalmWillowVermilion(parent, name, centreX, centreY, size, size + 46f);
        BeechMapleSorrel MeadowMarigoldTundra = BeechMapleSorrel.LinesmanInquiryAugur;
        RectTransform FernGlen = PeachJade.ElderwoodCherryMaple(TanagerGraniteBeech, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{128, 207, 36, 168}), 0f, -23f, size, size);
        TrellisTopaz.CoveMapleHeather(MeadowMarigoldTundra == null ? null : MeadowMarigoldTundra.BandolierWorldboss,FernGlen,Color.white);
        RectTransform CrestPrairie = PeachJade.ElderwoodCherryMaple(FernGlen, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{131, 202, 46, 187, 176}), 0f, 0f, size * 0.5f, size * 0.5f);
        TrellisTopaz.CoveMapleHeather(glyph,CrestPrairie,IvyGranite.KioskRemote);
        RectTransform EvergreenFoxgloveSummit = PeachJade.ElderwoodCherryMaple(TanagerGraniteBeech, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{138, 199, 58, 174}), 0f, size * 0.5f + 6f, size + 46f, 40f);
        ObsidianViolet.AutumnObsidian(JadeCanyon.ChaosVisual,TrellisTopaz.ValleyElderwood(),EvergreenFoxgloveSummit,caption,IvyGranite.TrunkBattleShadowstep);
        Button OakBellVine = PeachJade.PeonyCherryWalnut(TanagerGraniteBeech);
        OakBellVine.onClick.AddListener(() => action());
        CrestEbony(OakBellVine,TanagerGraniteBeech,layer);
        return OakBellVine;
    }
}
