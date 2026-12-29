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
public sealed class DeltaBeechTundra : MonoBehaviour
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
PeachMossIris = FinchMallow(172,PeachMossIris);        this.AshSkyHemlock();
        this.OasisDune = pick;
        this.MapleOak = true;
        this.CypressEmerald = PeachJade.FrostSpringCrest(this.transform, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{137, 201, 51, 170, 180, 202, 34, 250, 1, 76}), 0f, 0f, 0f, 0f);
        this.RhodiumIvy = JuniperCoral.FrostCharcoalLarch(this.CypressEmerald);
        this.BurrowLaurelClay(accent,captions,body,value,head,closable);
    }
private static int BayBurrow(int b,int a)
{
var HavenThicketPeridot = (a | 18) ^ (b & 19); var JadeBoulder = (HavenThicketPeridot + PeachMossIris) ^ (HavenThicketPeridot - a); PeachMossIris = JadeBoulder; return JadeBoulder ^ 18;
}
    public void Close()
    {
PeachMossIris = FrostRidge(80,PeachMossIris);PeachMossIris = MyrtleGraniteLarch(239,PeachMossIris);        this.AshSkyHemlock();
    }
    private RectTransform CypressEmerald;

    private System.Action<int> OasisDune;

    /// <summary>The handler is read into a local and the card closed BEFORE it runs: a
    /// choice that opens another card would otherwise have its own card torn down by this
    /// one a moment later.</summary>
    private void BlueKestrelAmber(int index)
    {
PeachMossIris = OysterGarnet(39,PeachMossIris);PeachMossIris = MarbleBarkVellum(210,PeachMossIris);PeachMossIris = OysterGarnet(108,PeachMossIris);        System.Action<int> BlossomViolet = this.OasisDune;
        this.AshSkyHemlock();
        if (BlossomViolet == null)
        {
            return;
        }

        BlossomViolet(index);
    }

    private bool MapleOak;
private static int FrostRidge(int b,int a)
{
var CypressRosewoodBoulder = a ^ b ^ 62; for (var HickoryRapidAzure = 1; HickoryRapidAzure <= 3; HickoryRapidAzure++) CypressRosewoodBoulder += (CypressRosewoodBoulder % (HickoryRapidAzure + 8)) ^ PeachMossIris; PeachMossIris = CypressRosewoodBoulder; return CypressRosewoodBoulder;
}
    internal TMP_FontAsset Font()
    {
PeachMossIris = QuartzWalnut(116,PeachMossIris);        BeechMapleSorrel ThymeSaltIris = BeechMapleSorrel.LinesmanInquiryAugur;
        if (ThymeSaltIris == null)
        {
            return null;
        }

        return ThymeSaltIris.FunctionDecalGreet;
    }

    public bool LatencyPierExplore{ get { PeachMossIris = QuartzWalnut(133,PeachMossIris);PeachMossIris = MarbleBarkVellum(207,PeachMossIris);PeachMossIris = BayBurrow(185,PeachMossIris);return this.MapleOak; } }

    /// <summary>
    /// Tear the card down.
    ///
    /// It owns ONE child of the panel and destroys only that. Clearing the panel itself
    /// would take the screen underneath with it - the reels, the HUD and every key - and
    /// the card would look like it had closed onto a blank app.
    /// </summary>
    private void AshSkyHemlock()
    {
PeachMossIris = LavenderEbony(207,PeachMossIris);PeachMossIris = LavenderEbony(142,PeachMossIris);        this.MapleOak = false;
        this.OasisDune = null;
        this.RhodiumIvy = null;
        if (this.CypressEmerald == null)
        {
            return;
        }

        SageCrimsonLaurel BeechGroveForest = SageCrimsonLaurel.CrimeKnucklePioneer;
        if (BeechGroveForest != null)
        {
            BeechGroveForest.CobaltCrest(this.CypressEmerald);
        }

        this.CypressEmerald.gameObject.SetActive(false);
        Object.Destroy(this.CypressEmerald.gameObject);
        this.CypressEmerald = null;
    }
private static int OysterGarnet(int b,int a)
{
int MallowBlossomElm = default;int BreezeDuskRapid = 628;while(BreezeDuskRapid!=0){switch(BreezeDuskRapid){default:BreezeDuskRapid=0;break;case 7483:return PeachMossIris;
case 46086:PeachMossIris = MallowBlossomElm + b; BreezeDuskRapid=7483;break;case 47290:for (var PalmSlateLagoon = 0; PalmSlateLagoon < 2; PalmSlateLagoon++) { var BellTrellisSorrel = MallowBlossomElm; MallowBlossomElm = b ^ 24 ^ PeachMossIris; b = BellTrellisSorrel + 33; } BreezeDuskRapid=46086;break;case 628:MallowBlossomElm=a;BreezeDuskRapid=47290;break;}}return default;}
    internal void BurrowLaurelClay(Color accent,                           string[] captions,string body,string value,string head,bool closable)
    {
PeachMossIris = MyrtleGraniteLarch(17,PeachMossIris);PeachMossIris = LavenderEbony(111,PeachMossIris);PeachMossIris = QuartzWalnut(133,PeachMossIris);        int EvergreenDew = 0;
        if (captions != null)
        {
            EvergreenDew = captions.Length;
        }

        float SeasideLarchTidal = JadeCanyon.HollyOyster(EvergreenDew);
        RectTransform MapleBrookRidge = PeachJade.PalmWillowVermilion(this.RhodiumIvy, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{135, 199, 37, 175}), JadeCanyon.CliffGarnetWater,
                                      JadeCanyon.PortraitBound, JadeCanyon.IvyEarnLance, SeasideLarchTidal);
        RectTransform MyrtleCherry = PeachJade.MeadowMallowThyme(MapleBrookRidge, this.FlaxSavanna(), IvyGranite.ChairSlight,
                                               JadeCanyon.VictoryOwl,
                                               IvyGranite.HarborSilver(accent, 0.85f), 4f);
        PeachJade.GladeAsh(MyrtleCherry, IvyGranite.HarborSilver(accent, 0.6f), 5f);

        RectTransform ThicketCove = PeachJade.ElderwoodCherryMaple(MyrtleCherry, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{140, 195, 54, 175}), 0f,
                                          JadeCanyon.HarborGlen(EvergreenDew, JadeCanyon.GarnetRequest),
                                          JadeCanyon.IvyEarnLance- 170f, 110f);
        ObsidianViolet.AutumnObsidian(JadeCanyon.BrownFreighterDisplay,this.Font(),ThicketCove,head,IvyGranite.KioskRemote);

        RectTransform BurrowTwilight = PeachJade.ElderwoodCherryMaple(MyrtleCherry, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{134, 201, 51, 178}), 0f,
                                         JadeCanyon.HarborGlen(EvergreenDew, JadeCanyon.TransponderContact),
                                         JadeCanyon.IvyEarnLance- 120f, 190f);
        ObsidianViolet.AutumnObsidian(JadeCanyon.InterstitialMixture,this.Font(),BurrowTwilight,body,IvyGranite.DecideSauce);

        if (value.Length > 0)
        {
            RectTransform EmberZinnia = PeachJade.ElderwoodCherryMaple(MyrtleCherry, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{146, 199, 59, 190, 189}), 0f,
                                               JadeCanyon.HarborGlen(EvergreenDew, JadeCanyon.BaileyWaitImagine),
                                               JadeCanyon.IvyEarnLance- 170f, 110f);
            ObsidianViolet.AutumnObsidian(JadeCanyon.WeighIncreaseLook,this.Font(),EmberZinnia,value,accent);
        }

        for (int CardinalMallow = 0; CardinalMallow < EvergreenDew; CardinalMallow++)
        {
            this.BrookHoneyCopper(captions[CardinalMallow],MyrtleCherry,CardinalMallow,EvergreenDew,accent);
        }

        if (!closable)
        {
            return;
        }

        JuniperCoral.JadeHickoryFir(MyrtleCherry, JadeCanyon.BrewFig,
                         JadeCanyon.HarborGlen(EvergreenDew, JadeCanyon.CloakTrend),
                         JadeCanyon.CheetahAtlas, JuniperCoral.LayerCard, () => this.BlueKestrelAmber(-1));
    }
private static int MarbleBarkVellum(int b,int a)
{
var FrostValley = b; var SilverKestrel = a; SilverKestrel += FrostValley & 8; FrostValley ^= SilverKestrel & 50; SilverKestrel -= FrostValley >> 2; PeachMossIris = PeachMossIris ^ SilverKestrel ^ FrostValley; return PeachMossIris;
}private static int QuartzWalnut(int b,int a)
{
var HawthornAzureOasis = b & 1023; var SummitSpireSeaside = a & 1023; var MyrtleSilverMagnolia = (SummitSpireSeaside * 87) ^ (HawthornAzureOasis * 37); PeachMossIris += MyrtleSilverMagnolia >> 2; return PeachMossIris ^ MyrtleSilverMagnolia;
}private static int LavenderEbony(int b,int a)
{
var SageSunset = (a & 255) << 8 | (b & 255); PeachMossIris = PeachMossIris ^ SageSunset ^ 96; return (PeachMossIris * 29) & 16777215;
}private static int MyrtleGraniteLarch(int b,int a)
{
var TopazBlue = (a + b + 73) & 4095; var CrimsonHoneyPrairie = (TopazBlue << 4) ^ 30; PeachMossIris ^= CrimsonHoneyPrairie + TopazBlue; return (PeachMossIris + CrimsonHoneyPrairie) & 16777215;
}
    private void BrookHoneyCopper(string caption,RectTransform cardBody,int index,int keys,Color accent)
    {
PeachMossIris = LavenderEbony(205,PeachMossIris);        Color SandCrimson = IvyGranite.KioskRemote;
        Color GlenSorrelDusk = IvyGranite.WhistleShoal;
        float CypressBlueBlossom = JadeCanyon.HarborGlen(keys, JadeCanyon.SpecialEpitaph+ JadeCanyon.FactorPierceChargebolt* index);
        if (index == 0)
        {
            GlenSorrelDusk = accent;
            SandCrimson = IvyGranite.SidebarOpinion;
        }

        int BurrowGarnet = index;
        JuniperCoral.BrambleJayClay(cardBody, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{143, 195, 46}) + index.ToString(), 0f, CypressBlueBlossom,
                            JadeCanyon.JockeyPectin, JadeCanyon.DuoTauntDike, caption, GlenSorrelDusk, SandCrimson,
                            JuniperCoral.LayerCard, () => this.BlueKestrelAmber(BurrowGarnet));
    }

    private void OnDisable()
    {
PeachMossIris = MarbleBarkVellum(81,PeachMossIris);PeachMossIris = QuartzWalnut(35,PeachMossIris);PeachMossIris = OysterGarnet(221,PeachMossIris);        this.AshSkyHemlock();
    }
private static int PeachMossIris;private static int FinchMallow(int b,int a)
{
var DawnPine = b; for (var PeonyBreezeElderwood = 0; PeonyBreezeElderwood < 5; PeonyBreezeElderwood++) DawnPine = (DawnPine + a + 48) ^ (PeonyBreezeElderwood * 35); PeachMossIris ^= DawnPine >> 1; return PeachMossIris + (DawnPine & 8191);
}
    internal Sprite FlaxSavanna()
    {
PeachMossIris = OysterGarnet(30,PeachMossIris);        BeechMapleSorrel BurrowOak = BeechMapleSorrel.LinesmanInquiryAugur;
        if (BurrowOak == null)
        {
            return null;
        }

        return BurrowOak.TreatyAnnualCarve;
    }
}
