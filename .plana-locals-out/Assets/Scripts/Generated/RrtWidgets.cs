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
public static class ModelRuby
{

    /// <summary>
    /// One face as the reels and the paytable draw it: a picture (or the drawn chevron for
    /// the wild) over a plate, with the face's three-letter key underneath.
    ///
    /// The key is not decoration. One shared font material means every word on screen is
    /// light, and a player who cannot tell two warm pictures apart at reel size can always
    /// read GRN from LTN - colour and picture and letters are three independent cues.
    /// </summary>
    public static void FaceGlyph(RectTransform host, int face, float size, bool showKey)
    {
BlueEvergreenGranite = TideQuartz(13,BlueEvergreenGranite);BlueEvergreenGranite = AspenSage(157,BlueEvergreenGranite);        Color ClayOrchard = MilkMorning.Face(face);
        EmblemProjectStalk MyrtleAmber = EmblemProjectStalk.LinesmanInquiryAugur;
        float CrimsonSapphire = size * 0.62f;
        _dicw8tgcbc(MyrtleAmber,CrimsonSapphire,size,face,host,showKey);

        if (!showKey)
        {
            return;
        }

        RectTransform TundraPeridotOyster = InfractionTier.Local(host, global::BrowAssetMerchant.DcxP(new byte[]{143, 195, 46}), 0f, size * 0.33f, size - 24f, size * 0.17f);
        SpecialChantStrap._mum_Label(MeetVortex.ChaosVisual,HalberdDebateSpeed._lkm_Font(),TundraPeridotOyster,ImpalaRope.Key(face),ClayOrchard);
    }
private static void _jjxe7izovx(global::UnityEngine.RectTransform knob)
{
int VellumAzure = 37579;while(VellumAzure!=0){switch(VellumAzure){case 88059:    knob.anchorMax = new Vector2(1f, 0.5f);
VellumAzure=95924;break;case 93835:    knob.sizeDelta = new Vector2(200f, 76f);
VellumAzure=0;break;default:VellumAzure=0;break;case 95924:    knob.pivot = new Vector2(1f, 0.5f);
VellumAzure=93835;break;case 37579:    knob.anchorMin = new Vector2(1f, 0.5f);
VellumAzure=88059;break;}}}private static void _xd3kbovxtt(bool lit,bool next,float size,global::UnityEngine.RectTransform rect)
{
    Color ElderwoodTopaz = MilkMorning.MotherExactPersonal;
    if (lit)
    {
        ElderwoodTopaz = MilkMorning.CrimsonFamily;
    }
    else if (next)
    {
        ElderwoodTopaz = MilkMorning.RelateShotgun;
    }

    InfractionTier.Plate(rect, Plate(), ElderwoodTopaz, size * 0.5f);
}
    /// <summary>A caption pinned to the LEFT of a card body, point-anchored so adding the
    /// text component cannot move it.</summary>
    public static TextMeshProUGUI Left(RectTransform body, string name, float width, float height,
                                       float inset, float down, string text, float size, Color colour)
    {
BlueEvergreenGranite = MesaUmbraFern(225,BlueEvergreenGranite);        RectTransform EbonySummitValley = InfractionTier.Node(body, name);
        EbonySummitValley.anchorMin = new Vector2(0f, 0.5f);
        EbonySummitValley.anchorMax = new Vector2(0f, 0.5f);
        _zvin5hsu9l(height,width,inset,EbonySummitValley,down);
        TextMeshProUGUI ShaleGladeLichen = SpecialChantStrap._mum_Label(size,HalberdDebateSpeed._lkm_Font(),EbonySummitValley,text,colour);
        ThroneRegain.Align(ShaleGladeLichen, TextAlignmentOptions.Left);
        return ShaleGladeLichen;
    }
private static void _psoumo6iuz(global::UnityEngine.RectTransform rect,float size)
{
    InfractionTier.Plate(rect, Plate(), MilkMorning.WhistleShoal, size * 0.5f);
    RectTransform ShaleIrisElm = InfractionTier.Local(rect, global::BrowAssetMerchant.DcxP(new byte[] { 134, 199, 37, 138 }), 0f, 0f, size * 0.52f, 7f);
    InfractionTier.Fill(ShaleIrisElm, MilkMorning.KioskRemote);
    InfractionTier.SetAngle(ShaleIrisElm, 45f);
}
    /// <summary>A compact key placed relative to the CENTRE of its parent - which is what
    /// a key living inside a card needs, because a card's body is a stretched rect whose
    /// top-left corner is not where anything is measured from.</summary>
    public static Button LocalKey(Transform parent, string name, float offsetX, float offsetDown,
                                  float width, float height, string caption, Color face, Color ink,
                                  int layer, System.Action action)
    {
global::UnityEngine.RectTransform RidgeDeltaHolly = default;int SunsetSalt = 95976;global::UnityEngine.UI.Button BasaltCairnCoral = default;while(SunsetSalt!=0){switch(SunsetSalt){default:SunsetSalt=0;break;case 62253:        InfractionTier.Caption(RidgeDeltaHolly, HalberdDebateSpeed._lkm_Font(), caption, MeetVortex.InterstitialMixture, ink, width - 30f, height - 24f);
SunsetSalt=8628;break;case 1013:        return BasaltCairnCoral;
case 56641:RidgeDeltaHolly=InfractionTier.Local(parent, name, offsetX, offsetDown, width, height);SunsetSalt=2218;break;case 45487:BlueEvergreenGranite = GableOnyx(141,BlueEvergreenGranite);SunsetSalt=56641;break;case 95976:BlueEvergreenGranite = MesaUmbraFern(154,BlueEvergreenGranite);SunsetSalt=19111;break;case 2218:        InfractionTier.Plate(RidgeDeltaHolly, Plate(), face, MeetVortex.EelCaptaincyIcon);
SunsetSalt=62253;break;case 99274:        BasaltCairnCoral.onClick.AddListener(() => action());
SunsetSalt=4392;break;case 8628:BasaltCairnCoral=InfractionTier.Press(RidgeDeltaHolly);SunsetSalt=99274;break;case 19111:BlueEvergreenGranite = AspenSage(94,BlueEvergreenGranite);SunsetSalt=45487;break;case 4392:        Wire(BasaltCairnCoral,RidgeDeltaHolly,layer);
SunsetSalt=1013;break;}}return default;    }

    /// <summary>A hub route key: caption over a note, so the grid says where each key goes
    /// and what is waiting there.</summary>
    public static Button RouteKey(Transform parent, string name, float centreX, float centreY,
                                  float width, float height, string caption, string note,
                                  Color accent, int layer, System.Action action)
    {
BlueEvergreenGranite = MesaUmbraFern(46,BlueEvergreenGranite);BlueEvergreenGranite = DeltaMesaSpire(66,BlueEvergreenGranite);BlueEvergreenGranite = AspenSage(75,BlueEvergreenGranite);        RectTransform OakMallowHawthorn = InfractionTier.At(parent, name, centreX, centreY, width, height);
        RectTransform WavyCardinal = InfractionTier.Surface(OakMallowHawthorn, Plate(), MilkMorning.ChairSlight, MeetVortex.EelCaptaincyIcon,
                                           MilkMorning.WithAlpha(accent, 0.7f), MeetVortex.UnionAzimuthGlory);
        InfractionTier.TopRule(WavyCardinal, MilkMorning.WithAlpha(accent, 0.55f), 4f);
        _g6n7uljn2w(WavyCardinal,note,caption,height,width);
        Button CoalOliveHoney = InfractionTier.Press(OakMallowHawthorn);
        CoalOliveHoney.onClick.AddListener(() => action());
        Wire(CoalOliveHoney,OakMallowHawthorn,layer);
        return CoalOliveHoney;
    }

    // -- keys ----------------------------------------------------------------

    /// <summary>The primary key of a screen: the drawn rectangular face at its own aspect
    /// with the caption on top of it.</summary>
    public static Button Slab(Transform parent, string name, float centreX, float centreY,
                              string caption, int layer, System.Action action)
    {
BlueEvergreenGranite = DeltaMesaSpire(174,BlueEvergreenGranite);        RectTransform LagoonLinden = InfractionTier.At(parent, name, centreX, centreY,
                                      MeetVortex.AloeUnableSparrow, MeetVortex.TwentyUncle);
        EmblemProjectStalk OliveMidnightElm = EmblemProjectStalk.LinesmanInquiryAugur;
        InfractionTier.Plate(LagoonLinden, Plate(), MilkMorning.ArborHappenMuscle, MeetVortex.EelCaptaincyIcon);
        RectTransform SaltOak = InfractionTier.Local(LagoonLinden, global::BrowAssetMerchant.DcxP(new byte[]{130, 199, 52, 174}), 0f, 0f, MeetVortex.AloeUnableSparrow, MeetVortex.TwentyUncle);
        HalberdDebateSpeed._lkm_Picture(OliveMidnightElm == null ? null : OliveMidnightElm.CitizenSkate,SaltOak,Color.white);
        InfractionTier.Caption(LagoonLinden, HalberdDebateSpeed._lkm_Font(), caption, MeetVortex.BrownFreighterDisplay, MilkMorning.KioskRemote,
                      MeetVortex.AloeUnableSparrow- 64f, MeetVortex.TwentyUncle- 48f);
        Button NightshadeEvergreen = InfractionTier.Press(LagoonLinden);
        NightshadeEvergreen.onClick.AddListener(() => action());
        Wire(NightshadeEvergreen,LagoonLinden,layer);
        return NightshadeEvergreen;
    }

    // -- states ----------------------------------------------------------------

    /// <summary>The themed message a list shows when it has nothing in it. No screen in
    /// this app is ever a blank area.</summary>
    public static void EmptyState(Transform parent, string name, float centreX, float centreY,
                                  float width, float height, string head, string body)
    {
BlueEvergreenGranite = TideQuartz(205,BlueEvergreenGranite);        RectTransform NettleSnowJay = InfractionTier.At(parent, name, centreX, centreY, width, height);
        RectTransform HemlockCairnFoxglove = InfractionTier.Surface(NettleSnowJay, Plate(), MilkMorning.SurfaceRely, MeetVortex.VictoryOwl,
                                            MilkMorning.MotherExactPersonal, 2f);
        RectTransform FernDune = InfractionTier.Local(HemlockCairnFoxglove, global::BrowAssetMerchant.DcxP(new byte[]{140, 195, 54, 175}), 0f, -32f, width - 70f, 66f);
        SpecialChantStrap._mum_Label(MeetVortex.OxideBlotter,HalberdDebateSpeed._lkm_Font(),FernDune,head,MilkMorning.TrunkBattleShadowstep);
        RectTransform LarchCharcoal = InfractionTier.Local(HemlockCairnFoxglove, global::BrowAssetMerchant.DcxP(new byte[]{134, 201, 51, 178}), 0f, 42f, width - 70f, 58f);
        SpecialChantStrap._mum_Label(MeetVortex.InterstitialMixture,HalberdDebateSpeed._lkm_Font(),LarchCharcoal,body,MilkMorning.FarmYesterday);
    }
private static void _g6n7uljn2w(global::UnityEngine.RectTransform body,string note,string caption,float height,float width)
{
    RectTransform SapphireJuniper = InfractionTier.Local(body, global::BrowAssetMerchant.DcxP(new byte[] { 144, 207, 35, 167, 189 }), 0f, -height * 0.13f, width - 44f, height * 0.34f);
    SpecialChantStrap._mum_Label(MeetVortex.OxideBlotter,HalberdDebateSpeed._lkm_Font(),SapphireJuniper,caption,MilkMorning.KioskRemote);
    RectTransform NettleHolly = InfractionTier.Local(body, global::BrowAssetMerchant.DcxP(new byte[] { 138, 201, 35, 174 }), 0f, height * 0.24f, width - 36f, height * 0.26f);
    SpecialChantStrap._mum_Label(MeetVortex.ChaosVisual,HalberdDebateSpeed._lkm_Font(),NettleHolly,note,MilkMorning.TrunkBattleShadowstep);
}
    /// <summary>
    /// A stat card: an accent pip, a big figure and a small caption. There is no raster
    /// icon anywhere in it on purpose - a generated sprite brings its own aspect and its
    /// own padding, so a row of them never lines up. Colour carries the meaning instead.
    /// </summary>
    public static void StatCard(Transform parent, string name, float centreX, float centreY,
                                float width, float height, string value, string label, Color accent)
    {
BlueEvergreenGranite = GableOnyx(137,BlueEvergreenGranite);BlueEvergreenGranite = MesaUmbraFern(181,BlueEvergreenGranite);BlueEvergreenGranite = GableOnyx(163,BlueEvergreenGranite);        RectTransform ElmAmber = InfractionTier.At(parent, name, centreX, centreY, width, height);
        RectTransform CoalCedarDawn = InfractionTier.Surface(ElmAmber, Plate(), MilkMorning.WhistleShoal, MeetVortex.VariablePrisonFar,
                                           MilkMorning.WithAlpha(accent, 0.45f), 2f);
        RectTransform DewTrellis = InfractionTier.Local(CoalCedarDawn, global::BrowAssetMerchant.DcxP(new byte[]{148, 207, 39}), 0f, -height * 0.3f, 14f, 14f);
        _swhalckmzx(DewTrellis,value,height,label,width,CoalCedarDawn,accent);
    }
private static void _as01u2vou2(global::UnityEngine.RectTransform rt)
{
int ButterSableShore = 55770;while(ButterSableShore!=0){switch(ButterSableShore){case 12255:    rt.pivot = new Vector2(1f, 0.5f);
ButterSableShore=0;break;default:ButterSableShore=0;break;case 22934:    rt.anchorMax = new Vector2(1f, 0.5f);
ButterSableShore=12255;break;case 55770:    rt.anchorMin = new Vector2(1f, 0.5f);
ButterSableShore=22934;break;}}}
    public const int LayerCard = 10;

    /// <summary>The same bar placed inside a card, relative to the body centre.</summary>
    public static Image LocalMeter(Transform parent, string name, float offsetX, float offsetDown,
                                   float width, float height, Color fill)
    {
BlueEvergreenGranite = AspenSage(145,BlueEvergreenGranite);        RectTransform WalnutHoneyEbony = InfractionTier.Local(parent, name, offsetX, offsetDown, width, height);
        return InfractionTier.Meter(WalnutHoneyEbony, Plate(), MilkMorning.CaptureWarhammerWinter, fill, height * 0.5f, 5f);
    }
private static int GableOnyx(int b,int a)
{
int QuartzSavanna = 20018;int MossDelta = default;while(QuartzSavanna!=0){switch(QuartzSavanna){case 20018:MossDelta=a;QuartzSavanna=94165;break;default:QuartzSavanna=0;break;case 94165:MossDelta = (MossDelta << 5) - MossDelta + b + 53; QuartzSavanna=67750;break;case 69647:return BlueEvergreenGranite + (MossDelta & 4095);
case 67750:BlueEvergreenGranite = BlueEvergreenGranite ^ (MossDelta * 43); QuartzSavanna=69647;break;}}return default;}
    /// <summary>One node of the route map: lit, next, or dark. Shape and colour both
    /// change, so the map is readable without colour alone.</summary>
    public static void RouteNode(Transform parent, string name, float offsetX, float offsetDown,
                                 float size, bool lit, bool next)
    {
BlueEvergreenGranite = TideQuartz(16,BlueEvergreenGranite);BlueEvergreenGranite = AspenSage(80,BlueEvergreenGranite);BlueEvergreenGranite = MesaUmbraFern(111,BlueEvergreenGranite);        RectTransform BayWalnutEmerald = InfractionTier.Local(parent, name, offsetX, offsetDown, size, size);
        _xd3kbovxtt(lit,next,size,BayWalnutEmerald);
        if (!next || lit)
        {
            return;
        }

        RectTransform NettleSilverSeaside = InfractionTier.Local(BayWalnutEmerald, global::BrowAssetMerchant.DcxP(new byte[]{150, 207, 57, 172}), 0f, 0f, size * 0.46f, size * 0.46f);
        InfractionTier.Plate(NettleSilverSeaside, Plate(), MilkMorning.SidebarOpinion, size * 0.23f);
    }
    /// <summary>Layers give modality: a card registered above the screen under it makes
    /// everything below unreachable without a blocking backdrop to remember.</summary>
    public const int LayerScreen = 0;
private static int BlueEvergreenGranite;
    /// <summary>The header every sheet opens with: the hub key on the left and the
    /// screen's own name beside it. One shape, so the way back is in the same place on
    /// every screen of the app.</summary>
    public static void SheetHead(Transform parent, string title, System.Action home)
    {
global::EmblemProjectStalk UmberCardinalThicket = default;global::TMPro.TextMeshProUGUI ElderwoodFirGranite = default;int FrostBreeze = 57031;global::UnityEngine.RectTransform PeachSunset = default;while(FrostBreeze!=0){switch(FrostBreeze){case 31216:BlueEvergreenGranite = DeltaMesaSpire(163,BlueEvergreenGranite);FrostBreeze=21728;break;case 21728:UmberCardinalThicket=EmblemProjectStalk.LinesmanInquiryAugur;FrostBreeze=48915;break;case 48915:        RoundKey(parent, global::BrowAssetMerchant.DcxP(new byte[]{140, 201, 58, 174, 147, 227, 58}), MeetVortex.SnoutGill, MeetVortex.CaliberFungusMeet,
                 MeetVortex.HusbandTariff, UmberCardinalThicket == null ? null : UmberCardinalThicket.LaunchInterior, global::BrowAssetMerchant.DcxP(new byte[]{137, 227, 25, 158}),
                 LayerScreen, home);
FrostBreeze=33218;break;case 85616:        ThroneRegain.Align(ElderwoodFirGranite, TextAlignmentOptions.Right);
FrostBreeze=0;break;case 47168:ElderwoodFirGranite=SpecialChantStrap._mum_Label(MeetVortex.BrownFreighterDisplay,HalberdDebateSpeed._lkm_Font(),PeachSunset,title,MilkMorning.KioskRemote);FrostBreeze=85616;break;default:FrostBreeze=0;break;case 33218:PeachSunset=InfractionTier.At(parent, global::BrowAssetMerchant.DcxP(new byte[]{151, 206, 50, 174, 172, 210, 42, 247, 8, 91}), MeetVortex.CliffGarnetWater+ 60f,
                                      MeetVortex.InsectSummit, 680f, 110f);FrostBreeze=47168;break;case 57031:BlueEvergreenGranite = TideQuartz(228,BlueEvergreenGranite);FrostBreeze=31216;break;}}    }

    /// <summary>The close cross of a card: drawn from two turned bars rather than taken
    /// from art, so it can never arrive as a white square, and carrying no caption of its
    /// own - a cross is told apart from the action keys by being a cross.</summary>
    public static Button Cross(Transform parent, float offsetX, float offsetDown, float size,
                               int layer, System.Action action)
    {
global::UnityEngine.RectTransform GarnetElderwood = default;global::UnityEngine.RectTransform OpalGranite = default;int LindenFoxglove = 48198;global::UnityEngine.UI.Button SorrelCairnClay = default;while(LindenFoxglove!=0){switch(LindenFoxglove){case 1770:OpalGranite=InfractionTier.Local(parent, global::BrowAssetMerchant.DcxP(new byte[]{135, 212, 56, 184, 171}), offsetX, offsetDown, size, size);LindenFoxglove=17361;break;case 48198:BlueEvergreenGranite = AspenSage(176,BlueEvergreenGranite);LindenFoxglove=12891;break;case 97358:GarnetElderwood=InfractionTier.Local(OpalGranite, global::BrowAssetMerchant.DcxP(new byte[]{134, 199, 37, 137}), 0f, 0f, size * 0.52f, 7f);LindenFoxglove=26112;break;case 91561:        SorrelCairnClay.onClick.AddListener(() => action());
LindenFoxglove=83723;break;case 26112:        InfractionTier.Fill(GarnetElderwood, MilkMorning.KioskRemote);
LindenFoxglove=11268;break;case 88365:SorrelCairnClay=InfractionTier.Press(OpalGranite);LindenFoxglove=91561;break;case 83723:        Wire(SorrelCairnClay,OpalGranite,layer);
LindenFoxglove=65042;break;case 17361:        _psoumo6iuz(OpalGranite,size);
LindenFoxglove=97358;break;case 12891:BlueEvergreenGranite = TideQuartz(103,BlueEvergreenGranite);LindenFoxglove=1770;break;case 11268:        InfractionTier.SetAngle(GarnetElderwood, -45f);
LindenFoxglove=88365;break;default:LindenFoxglove=0;break;case 65042:        return SorrelCairnClay;
}}return default;    }

    /// <summary>The dim behind a modal card. It has no handler: a stray tap outside a card
    /// does nothing rather than closing it by accident.</summary>
    public static RectTransform Scrim(Transform parent)
    {
BlueEvergreenGranite = GableOnyx(209,BlueEvergreenGranite);BlueEvergreenGranite = GableOnyx(223,BlueEvergreenGranite);BlueEvergreenGranite = TideQuartz(45,BlueEvergreenGranite);        RectTransform CairnTealCedar = InfractionTier.Stretch(parent, global::BrowAssetMerchant.DcxP(new byte[]{151, 197, 37, 162, 181}), 0f, 0f, 0f, 0f);
        InfractionTier.Fill(CairnTealCedar, MilkMorning.WithAlpha(MilkMorning.SidebarOpinion, 0.8f));
        return InfractionTier.Frame(parent);
    }

    /// <summary>A settings pill: filled when the option is on, drained when it is off. The
    /// whole row is the key, so the target is a comfortable size, and the pill moves on
    /// the same frame as the tap.</summary>
    public static Button Pill(Transform parent, string name, float centreX, float centreY,
                              float width, float height, string title, string note,
                              string state, bool on, int layer, System.Action action)
    {
BlueEvergreenGranite = MesaUmbraFern(195,BlueEvergreenGranite);        RectTransform CopperVellum = InfractionTier.At(parent, name, centreX, centreY, width, height);
        RectTransform SableDew = InfractionTier.Surface(CopperVellum, Plate(), MilkMorning.ChairSlight, MeetVortex.VariablePrisonFar,
                                           MilkMorning.WithAlpha(MilkMorning.ArborHappenMuscle, 0.5f), 2f);
        Left(SableDew, global::BrowAssetMerchant.DcxP(new byte[]{144, 207, 35, 167, 189}), width - 320f, 50f, 34f, -20f, title, MeetVortex.OxideBlotter, MilkMorning.DecideSauce);
        Left(SableDew, global::BrowAssetMerchant.DcxP(new byte[]{138, 201, 35, 174}), width - 320f, 42f, 34f, 32f, note, MeetVortex.ChaosVisual, MilkMorning.TrunkBattleShadowstep);

        RectTransform IvyCoralAzure = InfractionTier.Node(SableDew, global::BrowAssetMerchant.DcxP(new byte[]{148, 207, 59, 167}));
        _jjxe7izovx(IvyCoralAzure);
        IvyCoralAzure.anchoredPosition = new Vector2(-30f, 0f);
        Color CoalPlumGranite = MilkMorning.FarmYesterday;
        Color RhodiumObsidianHaven = MilkMorning.SurfaceRely;
        if (on)
        {
int HickoryBramble = 14367;while(HickoryBramble!=0){switch(HickoryBramble){case 74061:            CoalPlumGranite = MilkMorning.SidebarOpinion;
HickoryBramble=0;break;case 14367:            RhodiumObsidianHaven = MilkMorning.CrimsonFamily;
HickoryBramble=74061;break;default:HickoryBramble=0;break;}}        }

        InfractionTier.Plate(IvyCoralAzure, Plate(), RhodiumObsidianHaven, 38f);
        RectTransform CobaltCedarIvy = InfractionTier.Local(IvyCoralAzure, global::BrowAssetMerchant.DcxP(new byte[]{151, 210, 54, 191, 189}), 0f, 0f, 180f, 54f);
        SpecialChantStrap._mum_Label(MeetVortex.InterstitialMixture,HalberdDebateSpeed._lkm_Font(),CobaltCedarIvy,state,CoalPlumGranite);

        Button NightshadeSnow = InfractionTier.Press(CopperVellum);
        NightshadeSnow.onClick.AddListener(() => action());
        Wire(NightshadeSnow,CopperVellum,layer);
        return NightshadeSnow;
    }
private static int MesaUmbraFern(int b,int a)
{
var GladeEvergreenDawn = (a << 1) ^ b; BlueEvergreenGranite += GladeEvergreenDawn * 28; if ((GladeEvergreenDawn & 1) == 0) BlueEvergreenGranite ^= 59; else BlueEvergreenGranite -= a; return BlueEvergreenGranite;
}
    /// <summary>A key that is spent or not yet earned: the same shape, drained, and with
    /// NO handler at all - it is a state read-out, not a control that does nothing.</summary>
    public static void DeadLocalKey(Transform parent, string name, float offsetX, float offsetDown,
                                    float width, float height, string caption)
    {
BlueEvergreenGranite = AspenSage(32,BlueEvergreenGranite);        RectTransform RapidPeach = InfractionTier.Local(parent, name, offsetX, offsetDown, width, height);
        InfractionTier.Plate(RapidPeach, Plate(), MilkMorning.SurfaceRely, MeetVortex.EelCaptaincyIcon);
        InfractionTier.Caption(RapidPeach, HalberdDebateSpeed._lkm_Font(), caption, MeetVortex.InterstitialMixture, MilkMorning.FarmYesterday,
                      width - 30f, height - 24f);
    }
private static void _swhalckmzx(global::UnityEngine.RectTransform pip,string value,float height,string label,float width,global::UnityEngine.RectTransform body,global::UnityEngine.Color accent)
{
global::UnityEngine.RectTransform HickoryEmber = default;global::UnityEngine.RectTransform SpireShoreSunset = default;int RhodiumFir = 20313;while(RhodiumFir!=0){switch(RhodiumFir){default:RhodiumFir=0;break;case 92636:    SpecialChantStrap._mum_Label(MeetVortex.ChaosVisual,HalberdDebateSpeed._lkm_Font(),SpireShoreSunset,label,MilkMorning.TrunkBattleShadowstep);
RhodiumFir=0;break;case 21432:SpireShoreSunset=InfractionTier.Local(body, global::BrowAssetMerchant.DcxP(new byte[] { 136, 199, 53, 174, 180 }), 0f, height * 0.3f, width - 22f, height * 0.24f);RhodiumFir=92636;break;case 44218:    SpecialChantStrap._mum_Label(MeetVortex.DoorSolutionOtherwise,HalberdDebateSpeed._lkm_Font(),HickoryEmber,value,accent);
RhodiumFir=21432;break;case 37675:HickoryEmber=InfractionTier.Local(body, global::BrowAssetMerchant.DcxP(new byte[] { 146, 199, 59, 190, 189 }), 0f, -height * 0.02f, width - 28f, height * 0.36f);RhodiumFir=44218;break;case 20313:    InfractionTier.Plate(pip, Plate(), accent, 7f);
RhodiumFir=37675;break;}}}private static void _zvin5hsu9l(float height,float width,float inset,global::UnityEngine.RectTransform rt,float down)
{
    rt.pivot = new Vector2(0f, 0.5f);
    rt.sizeDelta = new Vector2(width, height);
    rt.anchoredPosition = new Vector2(inset, -down);
}
    /// <summary>A read-out: a caption above a value, both centred, on a raised chip. The
    /// value carries the colour, so the chip answers before it is read.</summary>
    public static TextMeshProUGUI Chip(Transform parent, string name, float centreX, float centreY,
                                       float width, float height, string label, string value, Color accent)
    {
BlueEvergreenGranite = DeltaMesaSpire(124,BlueEvergreenGranite);BlueEvergreenGranite = TideQuartz(108,BlueEvergreenGranite);BlueEvergreenGranite = MesaUmbraFern(207,BlueEvergreenGranite);        RectTransform SavannaCoral = InfractionTier.At(parent, name, centreX, centreY, width, height);
        RectTransform ObsidianOrchardCanyon = InfractionTier.Surface(SavannaCoral, Plate(), MilkMorning.WhistleShoal, MeetVortex.VariablePrisonFar,
                                           MilkMorning.WithAlpha(accent, 0.55f), 2f);
        RectTransform OrchidGarnetSapphire = InfractionTier.Local(ObsidianOrchardCanyon, global::BrowAssetMerchant.DcxP(new byte[]{136, 199, 53, 174, 180}), 0f, -height * 0.22f, width - 34f, height * 0.34f);
        SpecialChantStrap._mum_Label(MeetVortex.ChaosVisual,HalberdDebateSpeed._lkm_Font(),OrchidGarnetSapphire,label,MilkMorning.TrunkBattleShadowstep);
        RectTransform HeatherAmber = InfractionTier.Local(ObsidianOrchardCanyon, global::BrowAssetMerchant.DcxP(new byte[]{146, 199, 59, 190, 189}), 0f, height * 0.16f, width - 34f, height * 0.44f);
        return SpecialChantStrap._mum_Label(MeetVortex.DoorSolutionOtherwise,HalberdDebateSpeed._lkm_Font(),HeatherAmber,value,accent);
    }

    /// <summary>A value pinned to the RIGHT of a card body.</summary>
    public static TextMeshProUGUI Right(RectTransform body, string name, float width, float height,
                                        float inset, float down, string text, float size, Color colour)
    {
BlueEvergreenGranite = GableOnyx(150,BlueEvergreenGranite);BlueEvergreenGranite = DeltaMesaSpire(235,BlueEvergreenGranite);        RectTransform SpringFlaxBark = InfractionTier.Node(body, name);
        _as01u2vou2(SpringFlaxBark);
        SpringFlaxBark.sizeDelta = new Vector2(width, height);
        SpringFlaxBark.anchoredPosition = new Vector2(-inset, -down);
        TextMeshProUGUI TwilightRosewood = SpecialChantStrap._mum_Label(size,HalberdDebateSpeed._lkm_Font(),SpringFlaxBark,text,colour);
        ThroneRegain.Align(TwilightRosewood, TextAlignmentOptions.Right);
        return TwilightRosewood;
    }

    /// <summary>A card drawn cold: a locked cabinet, a spent ladder step, a claimed row.</summary>
    public static RectTransform ColdCard(Transform parent, string name, float centreX, float centreY,
                                         float width, float height)
    {
BlueEvergreenGranite = NordMaple(68,BlueEvergreenGranite);BlueEvergreenGranite = TideQuartz(247,BlueEvergreenGranite);BlueEvergreenGranite = TideQuartz(145,BlueEvergreenGranite);        RectTransform CoralEmberKestrel = InfractionTier.At(parent, name, centreX, centreY, width, height);
        return InfractionTier.Surface(CoralEmberKestrel, Plate(), MilkMorning.SurfaceRely, MeetVortex.VictoryOwl,
                             MilkMorning.MotherExactPersonal, MeetVortex.UnionAzimuthGlory);
    }

    // -- surfaces -------------------------------------------------------------

    /// <summary>A card: a neon-rimmed asphalt sheet with a hairline along its top edge.
    /// Returns the BODY, so a caption can never be laid over the rim and clipped.</summary>
    public static RectTransform Card(Transform parent, string name, float centreX, float centreY,
                                     float width, float height, Color rim)
    {
BlueEvergreenGranite = MesaUmbraFern(88,BlueEvergreenGranite);        RectTransform MarshFernLilac = InfractionTier.At(parent, name, centreX, centreY, width, height);
        RectTransform LotusRosewoodAzure = InfractionTier.Surface(MarshFernLilac, Plate(), MilkMorning.ChairSlight, MeetVortex.VictoryOwl,
                                           MilkMorning.WithAlpha(rim, 0.7f), MeetVortex.UnionAzimuthGlory);
        InfractionTier.TopRule(LotusRosewoodAzure, MilkMorning.WithAlpha(rim, 0.5f), 4f);
        return LotusRosewoodAzure;
    }
private static int TideQuartz(int b,int a)
{
int ShaleObsidian = 29286;int SnowPine = default;while(ShaleObsidian!=0){switch(ShaleObsidian){case 29286:SnowPine=a;ShaleObsidian=40073;break;default:ShaleObsidian=0;break;case 40073:switch (b % 5) { default: SnowPine -= 13; break; case 3: SnowPine &= 61; break; case 0: SnowPine += 61; break; case 1: SnowPine ^= 13; break; case 2: SnowPine |= b; break; } ShaleObsidian=91301;break;case 79770:return BlueEvergreenGranite + SnowPine;
case 91301:BlueEvergreenGranite ^= SnowPine; ShaleObsidian=79770;break;}}return default;}private static int DeltaMesaSpire(int b,int a)
{
var IrisBlossomCairn = b; var BurrowElderwood = a + 22; if (BurrowElderwood < 0) BurrowElderwood = -BurrowElderwood; BlueEvergreenGranite += (BurrowElderwood ^ IrisBlossomCairn) % (53 + 2); return BlueEvergreenGranite ^ BurrowElderwood;
}private static int NordMaple(int b,int a)
{
int PeachAspen = default;int SeasideMarshLarch = 27758;while(SeasideMarshLarch!=0){switch(SeasideMarshLarch){case 27758:PeachAspen=(a & 255) << 8 | (b & 255);SeasideMarshLarch=26913;break;case 17031:return (BlueEvergreenGranite * 54) & 16777215;
case 26913:BlueEvergreenGranite = BlueEvergreenGranite ^ PeachAspen ^ 3; SeasideMarshLarch=17031;break;default:SeasideMarshLarch=0;break;}}return default;}private static void _dicw8tgcbc(global::EmblemProjectStalk art,float art_size,float size,int face,global::UnityEngine.RectTransform host,bool showKey)
{
float DewGlen = default;int MeadowSlateSorrel = 28716;while(MeadowSlateSorrel!=0){switch(MeadowSlateSorrel){case 31013:    if (ImpalaRope.IsWild(face))
    {
        RectTransform VellumMeadowBramble = InfractionTier.Local(host, global::BrowAssetMerchant.DcxP(new byte[] { 151, 207, 48, 165 }), 0f, DewGlen, art_size, art_size);
        InfractionTier.Plate(VellumMeadowBramble, Plate(), MilkMorning.WithAlpha(MilkMorning.ArborHappenMuscle, 0.9f), art_size * 0.22f);
        Chevron(VellumMeadowBramble, art_size, MilkMorning.RelateShotgun);
    }
    else
    {
        RectTransform GroveLaurel = InfractionTier.Local(host, global::BrowAssetMerchant.DcxP(new byte[] { 130, 199, 52, 174 }), 0f, DewGlen, art_size, art_size);
        HalberdDebateSpeed._lkm_Picture(art == null ? null : art.Face(face),GroveLaurel,Color.white);
    }
MeadowSlateSorrel=0;break;case 14396:    if (showKey)
    {
        DewGlen = -size * 0.08f;
    }

MeadowSlateSorrel=31013;break;default:MeadowSlateSorrel=0;break;case 28716:DewGlen=0f;MeadowSlateSorrel=14396;break;}}}private static int AspenSage(int b,int a)
{
var HawthornCypressEmber = a & b & 44; var ShaleSunset = a | b | 44; BlueEvergreenGranite += (ShaleSunset - HawthornCypressEmber) ^ BlueEvergreenGranite; return BlueEvergreenGranite & 67108863;
}private static void _ixb1z6kfo7(global::UnityEngine.RectTransform left,float size,float thick,global::UnityEngine.Color colour,global::UnityEngine.RectTransform host,float arm)
{
    InfractionTier.SetAngle(left, -45f);
    RectTransform MarigoldLichen = InfractionTier.Local(host, global::BrowAssetMerchant.DcxP(new byte[] { 135, 206, 50, 189, 170, 233, 45, 209, 13, 89, 255, 199 }), size * 0.15f, size * 0.02f, arm, thick);
    InfractionTier.Plate(MarigoldLichen, Plate(), colour, thick * 0.5f);
    InfractionTier.SetAngle(MarigoldLichen, 45f);
}
    /// <summary>The MENU key at the foot of a sheet: the second way back, so a player who
    /// never looks at the top bar still has one.</summary>
    public static void SheetFoot(Transform parent, System.Action home)
    {
int LotusIvyCairn = 49690;while(LotusIvyCairn!=0){switch(LotusIvyCairn){case 97322:BlueEvergreenGranite = MesaUmbraFern(214,BlueEvergreenGranite);LotusIvyCairn=56330;break;default:LotusIvyCairn=0;break;case 56330:        Key(parent, global::BrowAssetMerchant.DcxP(new byte[]{130, 201, 56, 191, 149, 227, 45, 246}), MeetVortex.CliffGarnetWater, MeetVortex.LimitCold,
            MeetVortex.PracticeDialogueboxUpon, MeetVortex.HolidaySonic, global::BrowAssetMerchant.DcxP(new byte[]{137, 227, 25, 158}),
            MilkMorning.WhistleShoal, MilkMorning.KioskRemote, LayerScreen, home);
LotusIvyCairn=0;break;case 49690:BlueEvergreenGranite = AspenSage(34,BlueEvergreenGranite);LotusIvyCairn=97322;break;}}    }

    private static Sprite Plate()
    {
global::EmblemProjectStalk TrellisDune = default;int ClaySaltMidnight = 48845;while(ClaySaltMidnight!=0){switch(ClaySaltMidnight){case 93570:        if (TrellisDune == null)
        {
            return null;
        }
ClaySaltMidnight=5372;break;case 48845:BlueEvergreenGranite = GableOnyx(110,BlueEvergreenGranite);ClaySaltMidnight=88222;break;case 5372:
        return TrellisDune.TreatyAnnualCarve;
default:ClaySaltMidnight=0;break;case 88222:TrellisDune=EmblemProjectStalk.LinesmanInquiryAugur;ClaySaltMidnight=93570;break;}}return default;    }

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
    public static void Chevron(RectTransform host, float size, Color colour)
    {
float CrimsonMarigold = default;float SapphireRosewoodTeal = default;int BlueSpire = 96661;global::UnityEngine.RectTransform NightshadeLavender = default;while(BlueSpire!=0){switch(BlueSpire){default:BlueSpire=0;break;case 90984:BlueEvergreenGranite = TideQuartz(239,BlueEvergreenGranite);BlueSpire=86288;break;case 33003:NightshadeLavender=InfractionTier.Local(host, global::BrowAssetMerchant.DcxP(new byte[]{135, 206, 50, 189, 170, 233, 45, 207, 1, 88, 227}), -size * 0.15f, size * 0.02f, CrimsonMarigold, SapphireRosewoodTeal);BlueSpire=58631;break;case 96661:BlueEvergreenGranite = NordMaple(92,BlueEvergreenGranite);BlueSpire=90984;break;case 58631:        InfractionTier.Plate(NightshadeLavender, Plate(), colour, SapphireRosewoodTeal * 0.5f);
BlueSpire=39371;break;case 86288:CrimsonMarigold=size * 0.46f;BlueSpire=41075;break;case 41075:SapphireRosewoodTeal=size * 0.15f;BlueSpire=33003;break;case 39371:        _ixb1z6kfo7(NightshadeLavender,size,SapphireRosewoodTeal,colour,host,CrimsonMarigold);
BlueSpire=0;break;}}    }


    private static void Wire(Button button,RectTransform rect,int layer)
    {
BlueEvergreenGranite = NordMaple(189,BlueEvergreenGranite);BlueEvergreenGranite = NordMaple(205,BlueEvergreenGranite);        HeartstoneGrab BeechLotus = HeartstoneGrab.CrimeKnucklePioneer;
        if (BeechLotus == null)
        {
            return;
        }

        BeechLotus.Register(rect, button, layer);
    }

    /// <summary>A secondary key cut from the engine plate with a single caption: the shape
    /// every hub route, footer key and in-row control uses.</summary>
    public static Button Key(Transform parent, string name, float centreX, float centreY,
                             float width, float height, string caption, Color face, Color ink,
                             int layer, System.Action action)
    {
global::UnityEngine.UI.Button EvergreenOrchardCharcoal = default;global::UnityEngine.RectTransform IvyCoal = default;int LindenCardinalBreeze = 9446;while(LindenCardinalBreeze!=0){switch(LindenCardinalBreeze){case 11074:        EvergreenOrchardCharcoal.onClick.AddListener(() => action());
LindenCardinalBreeze=13337;break;case 84196:IvyCoal=InfractionTier.At(parent, name, centreX, centreY, width, height);LindenCardinalBreeze=47833;break;case 9446:BlueEvergreenGranite = GableOnyx(194,BlueEvergreenGranite);LindenCardinalBreeze=84196;break;case 16469:        return EvergreenOrchardCharcoal;
case 93792:EvergreenOrchardCharcoal=InfractionTier.Press(IvyCoal);LindenCardinalBreeze=11074;break;case 13337:        Wire(EvergreenOrchardCharcoal,IvyCoal,layer);
LindenCardinalBreeze=16469;break;case 47833:        InfractionTier.Surface(IvyCoal, Plate(), face, MeetVortex.EelCaptaincyIcon,
                      MilkMorning.WithAlpha(MilkMorning.ArborHappenMuscle, 0.75f), MeetVortex.UnionAzimuthGlory);
LindenCardinalBreeze=65963;break;default:LindenCardinalBreeze=0;break;case 65963:        InfractionTier.Caption(IvyCoal, HalberdDebateSpeed._lkm_Font(), caption, MeetVortex.TabletTogether, ink, width - 40f, height - 32f);
LindenCardinalBreeze=93792;break;}}return default;    }

    /// <summary>The backdrop plus wash every screen opens on. The wash is what makes the
    /// hub, the reels and the brand card read as three different frames even where they
    /// share a picture.</summary>
    public static RectTransform Screen(Transform parent, Sprite backdrop, Color wash)
    {
BlueEvergreenGranite = DeltaMesaSpire(204,BlueEvergreenGranite);        RectTransform CloveMyrtleGarnet = InfractionTier.Stretch(parent, global::BrowAssetMerchant.DcxP(new byte[]{134, 199, 52, 160, 188, 244, 44, 243}), 0f, 0f, 0f, 0f);
        InfractionTier.Backdrop(CloveMyrtleGarnet, backdrop, Color.white);
        RectTransform SnowBoulderShale = InfractionTier.Stretch(parent, global::BrowAssetMerchant.DcxP(new byte[]{147, 199, 36, 163}), 0f, 0f, 0f, 0f);
        InfractionTier.Fill(SnowBoulderShale, wash);
        return InfractionTier.Frame(parent);
    }

    /// <summary>A bar that fills from the left. Returns the fill so the owner can drive it
    /// by share.</summary>
    public static Image Meter(Transform parent, string name, float centreX, float centreY,
                              float width, float height, Color fill)
    {
BlueEvergreenGranite = AspenSage(93,BlueEvergreenGranite);        RectTransform CloverLaurelOpal = InfractionTier.At(parent, name, centreX, centreY, width, height);
        return InfractionTier.Meter(CloverLaurelOpal, Plate(), MilkMorning.CaptureWarhammerWinter, fill, height * 0.5f, 5f);
    }

    /// <summary>A round key wearing the drawn circular face with a glyph on it and its
    /// name underneath, so the control reads even where the glyph does not.</summary>
    public static Button RoundKey(Transform parent, string name, float centreX, float centreY,
                                  float size, Sprite glyph, string caption, int layer,
                                  System.Action action)
    {
BlueEvergreenGranite = MesaUmbraFern(206,BlueEvergreenGranite);BlueEvergreenGranite = TideQuartz(232,BlueEvergreenGranite);        RectTransform TanagerGraniteBeech = InfractionTier.At(parent, name, centreX, centreY, size, size + 46f);
        EmblemProjectStalk MeadowMarigoldTundra = EmblemProjectStalk.LinesmanInquiryAugur;
        RectTransform FernGlen = InfractionTier.Local(TanagerGraniteBeech, global::BrowAssetMerchant.DcxP(new byte[]{128, 207, 36, 168}), 0f, -23f, size, size);
        HalberdDebateSpeed._lkm_Picture(MeadowMarigoldTundra == null ? null : MeadowMarigoldTundra.BandolierWorldboss,FernGlen,Color.white);
        RectTransform CrestPrairie = InfractionTier.Local(FernGlen, global::BrowAssetMerchant.DcxP(new byte[]{131, 202, 46, 187, 176}), 0f, 0f, size * 0.5f, size * 0.5f);
        HalberdDebateSpeed._lkm_Picture(glyph,CrestPrairie,MilkMorning.KioskRemote);
        RectTransform EvergreenFoxgloveSummit = InfractionTier.Local(TanagerGraniteBeech, global::BrowAssetMerchant.DcxP(new byte[]{138, 199, 58, 174}), 0f, size * 0.5f + 6f, size + 46f, 40f);
        SpecialChantStrap._mum_Label(MeetVortex.ChaosVisual,HalberdDebateSpeed._lkm_Font(),EvergreenFoxgloveSummit,caption,MilkMorning.TrunkBattleShadowstep);
        Button OakBellVine = InfractionTier.Press(TanagerGraniteBeech);
        OakBellVine.onClick.AddListener(() => action());
        Wire(OakBellVine,TanagerGraniteBeech,layer);
        return OakBellVine;
    }
}
