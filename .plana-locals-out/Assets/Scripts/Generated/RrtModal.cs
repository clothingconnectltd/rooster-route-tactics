using TMPro;
using UnityEngine;

/// <summary>
/// The card every result, pause, confirmation and notice in this app is shown on.
///
/// There is one shape, so WIN, OUT OF CREDITS, PAUSED, DAWN RUN and RESET EVERYTHING are
/// the same object with different words in it. Its keys register on the CARD layer, which
/// is what makes it modal: the router only ever considers the highest live layer, so
/// while a card is open nothing underneath can be tapped and there is no "is a card open"
/// flag for some path to forget to clear.
///
/// Every key carries its own meaningful caption. The close cross carries none - a cross
/// is told apart from the action keys by being a cross - and it is only built when the
/// card is one a player may dismiss; a card that must be answered has no cross at all.
/// </summary>
public sealed class RaidleaderSenateThink : MonoBehaviour
{

    private RectTransform RhodiumIvy;

    /// <summary>
    /// Raise a card.
    ///
    /// <paramref name="value"/> is the one big figure a card may carry - a win, a run
    /// total, a balance. Passing an empty string leaves it out entirely rather than
    /// drawing an empty plate, because a chip with nothing in it is a defect, not a
    /// layout.
    /// </summary>
    public void Open(string head, string body, string value, Color accent,
                     string[] captions, System.Action<int> pick, bool closable)
    {
PeachMossIris = AnvilGroveSlate(172,PeachMossIris);        this.Drop();
        this.OasisDune = pick;
        this.MapleOak = true;
        this.CypressEmerald = InfractionTier.Stretch(this.transform, global::BrowAssetMerchant.DcxP(new byte[]{137, 201, 51, 170, 180, 202, 34, 250, 1, 76}), 0f, 0f, 0f, 0f);
        this.RhodiumIvy = ModelRuby.Scrim(this.CypressEmerald);
        this.BuildCard(accent,captions,body,value,head,closable);
    }
private static int ZephyrGroveBriar(int b,int a)
{
var HavenThicketPeridot = (a | 18) ^ (b & 19); var JadeBoulder = (HavenThicketPeridot + PeachMossIris) ^ (HavenThicketPeridot - a); PeachMossIris = JadeBoulder; return JadeBoulder ^ 18;
}
    public void Close()
    {
PeachMossIris = TarnIvory(80,PeachMossIris);PeachMossIris = VesperWrenHollow(239,PeachMossIris);        this.Drop();
    }
    private RectTransform CypressEmerald;

    private System.Action<int> OasisDune;

    /// <summary>The handler is read into a local and the card closed BEFORE it runs: a
    /// choice that opens another card would otherwise have its own card torn down by this
    /// one a moment later.</summary>
    private void Choose(int index)
    {
PeachMossIris = GroveReed(39,PeachMossIris);PeachMossIris = FerricTealOak(210,PeachMossIris);PeachMossIris = GroveReed(108,PeachMossIris);        System.Action<int> BlossomViolet = this.OasisDune;
        this.Drop();
        if (BlossomViolet == null)
        {
            return;
        }

        BlossomViolet(index);
    }

    private bool MapleOak;
private static int TarnIvory(int b,int a)
{
var CypressRosewoodBoulder = a ^ b ^ 62; for (var HickoryRapidAzure = 1; HickoryRapidAzure <= 3; HickoryRapidAzure++) CypressRosewoodBoulder += (CypressRosewoodBoulder % (HickoryRapidAzure + 8)) ^ PeachMossIris; PeachMossIris = CypressRosewoodBoulder; return CypressRosewoodBoulder;
}
    private TMP_FontAsset Font()
    {
PeachMossIris = CliffLagoon(116,PeachMossIris);        EmblemProjectStalk ThymeSaltIris = EmblemProjectStalk.LinesmanInquiryAugur;
        if (ThymeSaltIris == null)
        {
            return null;
        }

        return ThymeSaltIris.FunctionDecalGreet;
    }

    public bool LatencyPierExplore{ get { PeachMossIris = CliffLagoon(133,PeachMossIris);PeachMossIris = FerricTealOak(207,PeachMossIris);PeachMossIris = ZephyrGroveBriar(185,PeachMossIris);return this.MapleOak; } }

    /// <summary>
    /// Tear the card down.
    ///
    /// It owns ONE child of the panel and destroys only that. Clearing the panel itself
    /// would take the screen underneath with it - the reels, the HUD and every key - and
    /// the card would look like it had closed onto a blank app.
    /// </summary>
    private void Drop()
    {
PeachMossIris = NimbusBasinNimbus(207,PeachMossIris);PeachMossIris = NimbusBasinNimbus(142,PeachMossIris);        this.MapleOak = false;
        this.OasisDune = null;
        this.RhodiumIvy = null;
        if (this.CypressEmerald == null)
        {
            return;
        }

        HeartstoneGrab BeechGroveForest = HeartstoneGrab.CrimeKnucklePioneer;
        if (BeechGroveForest != null)
        {
            BeechGroveForest.UnregisterUnder(this.CypressEmerald);
        }

        this.CypressEmerald.gameObject.SetActive(false);
        Object.Destroy(this.CypressEmerald.gameObject);
        this.CypressEmerald = null;
    }
private static int GroveReed(int b,int a)
{
int MallowBlossomElm = default;int BreezeDuskRapid = 628;while(BreezeDuskRapid!=0){switch(BreezeDuskRapid){default:BreezeDuskRapid=0;break;case 7483:return PeachMossIris;
case 46086:PeachMossIris = MallowBlossomElm + b; BreezeDuskRapid=7483;break;case 47290:for (var PalmSlateLagoon = 0; PalmSlateLagoon < 2; PalmSlateLagoon++) { var BellTrellisSorrel = MallowBlossomElm; MallowBlossomElm = b ^ 24 ^ PeachMossIris; b = BellTrellisSorrel + 33; } BreezeDuskRapid=46086;break;case 628:MallowBlossomElm=a;BreezeDuskRapid=47290;break;}}return default;}
    private void BuildCard(Color accent,                           string[] captions,string body,string value,string head,bool closable)
    {
PeachMossIris = VesperWrenHollow(17,PeachMossIris);PeachMossIris = NimbusBasinNimbus(111,PeachMossIris);PeachMossIris = CliffLagoon(133,PeachMossIris);        int EvergreenDew = 0;
        if (captions != null)
        {
            EvergreenDew = captions.Length;
        }

        float SeasideLarchTidal = MeetVortex.PopHeight(EvergreenDew);
        RectTransform MapleBrookRidge = InfractionTier.At(this.RhodiumIvy, global::BrowAssetMerchant.DcxP(new byte[]{135, 199, 37, 175}), MeetVortex.CliffGarnetWater,
                                      MeetVortex.PortraitBound, MeetVortex.IvyEarnLance, SeasideLarchTidal);
        RectTransform MyrtleCherry = InfractionTier.Surface(MapleBrookRidge, this.Plate(), MilkMorning.ChairSlight,
                                               MeetVortex.VictoryOwl,
                                               MilkMorning.WithAlpha(accent, 0.85f), 4f);
        InfractionTier.TopRule(MyrtleCherry, MilkMorning.WithAlpha(accent, 0.6f), 5f);

        RectTransform ThicketCove = InfractionTier.Local(MyrtleCherry, global::BrowAssetMerchant.DcxP(new byte[]{140, 195, 54, 175}), 0f,
                                          MeetVortex.PopOffset(EvergreenDew, MeetVortex.GarnetRequest),
                                          MeetVortex.IvyEarnLance- 170f, 110f);
        SpecialChantStrap._mum_Label(MeetVortex.BrownFreighterDisplay,this.Font(),ThicketCove,head,MilkMorning.KioskRemote);

        RectTransform BurrowTwilight = InfractionTier.Local(MyrtleCherry, global::BrowAssetMerchant.DcxP(new byte[]{134, 201, 51, 178}), 0f,
                                         MeetVortex.PopOffset(EvergreenDew, MeetVortex.TransponderContact),
                                         MeetVortex.IvyEarnLance- 120f, 190f);
        SpecialChantStrap._mum_Label(MeetVortex.InterstitialMixture,this.Font(),BurrowTwilight,body,MilkMorning.DecideSauce);

        if (value.Length > 0)
        {
            RectTransform EmberZinnia = InfractionTier.Local(MyrtleCherry, global::BrowAssetMerchant.DcxP(new byte[]{146, 199, 59, 190, 189}), 0f,
                                               MeetVortex.PopOffset(EvergreenDew, MeetVortex.BaileyWaitImagine),
                                               MeetVortex.IvyEarnLance- 170f, 110f);
            SpecialChantStrap._mum_Label(MeetVortex.WeighIncreaseLook,this.Font(),EmberZinnia,value,accent);
        }

        for (int CardinalMallow = 0; CardinalMallow < EvergreenDew; CardinalMallow++)
        {
            this.BuildKey(captions[CardinalMallow],MyrtleCherry,CardinalMallow,EvergreenDew,accent);
        }

        if (!closable)
        {
            return;
        }

        ModelRuby.Cross(MyrtleCherry, MeetVortex.BrewFig,
                         MeetVortex.PopOffset(EvergreenDew, MeetVortex.CloakTrend),
                         MeetVortex.CheetahAtlas, ModelRuby.LayerCard, () => this.Choose(-1));
    }
private static int FerricTealOak(int b,int a)
{
var FrostValley = b; var SilverKestrel = a; SilverKestrel += FrostValley & 8; FrostValley ^= SilverKestrel & 50; SilverKestrel -= FrostValley >> 2; PeachMossIris = PeachMossIris ^ SilverKestrel ^ FrostValley; return PeachMossIris;
}private static int CliffLagoon(int b,int a)
{
var HawthornAzureOasis = b & 1023; var SummitSpireSeaside = a & 1023; var MyrtleSilverMagnolia = (SummitSpireSeaside * 87) ^ (HawthornAzureOasis * 37); PeachMossIris += MyrtleSilverMagnolia >> 2; return PeachMossIris ^ MyrtleSilverMagnolia;
}private static int NimbusBasinNimbus(int b,int a)
{
var SageSunset = (a & 255) << 8 | (b & 255); PeachMossIris = PeachMossIris ^ SageSunset ^ 96; return (PeachMossIris * 29) & 16777215;
}private static int VesperWrenHollow(int b,int a)
{
var TopazBlue = (a + b + 73) & 4095; var CrimsonHoneyPrairie = (TopazBlue << 4) ^ 30; PeachMossIris ^= CrimsonHoneyPrairie + TopazBlue; return (PeachMossIris + CrimsonHoneyPrairie) & 16777215;
}
    private void BuildKey(string caption,RectTransform cardBody,int index,int keys,Color accent)
    {
PeachMossIris = NimbusBasinNimbus(205,PeachMossIris);        Color SandCrimson = MilkMorning.KioskRemote;
        Color GlenSorrelDusk = MilkMorning.WhistleShoal;
        float CypressBlueBlossom = MeetVortex.PopOffset(keys, MeetVortex.SpecialEpitaph+ MeetVortex.FactorPierceChargebolt* index);
        if (index == 0)
        {
            GlenSorrelDusk = accent;
            SandCrimson = MilkMorning.SidebarOpinion;
        }

        int BurrowGarnet = index;
        ModelRuby.LocalKey(cardBody, global::BrowAssetMerchant.DcxP(new byte[]{143, 195, 46}) + index.ToString(), 0f, CypressBlueBlossom,
                            MeetVortex.JockeyPectin, MeetVortex.DuoTauntDike, caption, GlenSorrelDusk, SandCrimson,
                            ModelRuby.LayerCard, () => this.Choose(BurrowGarnet));
    }

    private void OnDisable()
    {
PeachMossIris = FerricTealOak(81,PeachMossIris);PeachMossIris = CliffLagoon(35,PeachMossIris);PeachMossIris = GroveReed(221,PeachMossIris);        this.Drop();
    }
private static int PeachMossIris;private static int AnvilGroveSlate(int b,int a)
{
var DawnPine = b; for (var PeonyBreezeElderwood = 0; PeonyBreezeElderwood < 5; PeonyBreezeElderwood++) DawnPine = (DawnPine + a + 48) ^ (PeonyBreezeElderwood * 35); PeachMossIris ^= DawnPine >> 1; return PeachMossIris + (DawnPine & 8191);
}
    private Sprite Plate()
    {
PeachMossIris = GroveReed(30,PeachMossIris);        EmblemProjectStalk BurrowOak = EmblemProjectStalk.LinesmanInquiryAugur;
        if (BurrowOak == null)
        {
            return null;
        }

        return BurrowOak.TreatyAnnualCarve;
    }
}
