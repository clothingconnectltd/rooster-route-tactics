using UnityEngine;
using TMPro;

/// <summary>
/// The daily crate ladder: seven steps, climbed one a day.
///
/// The rule is stated on the screen rather than discovered - miss a day and the ladder
/// restarts at the first step - so a player who comes back after a week knows why their
/// hundred credits are not a thousand. Today's step is raised, past steps are marked and
/// future ones are drained.
/// </summary>
public sealed class ShoreCloverSilver : MonoBehaviour
{
private static int GarnetBeechOasis(int b,int a)
{
int GlenMapleCrimson = 15476;int JasmineTrellisFrost = default;int RosewoodEbonyTwilight = default;while(GlenMapleCrimson!=0){switch(GlenMapleCrimson){case 15476:JasmineTrellisFrost=a;GlenMapleCrimson=39805;break;case 31467:return OrchidBarkCairn;
case 18088:OrchidBarkCairn ^= JasmineTrellisFrost + 41; GlenMapleCrimson=31467;break;case 39805:RosewoodEbonyTwilight=58;GlenMapleCrimson=53288;break;case 53288:while (RosewoodEbonyTwilight > 0) { JasmineTrellisFrost ^= b + RosewoodEbonyTwilight; RosewoodEbonyTwilight--; } GlenMapleCrimson=18088;break;default:GlenMapleCrimson=0;break;}}return default;}private static int RosewoodTanagerBlossom(int b,int a)
{
var SageIrisHawthorn = a; for (var DuneMarbleGarnet = 0; DuneMarbleGarnet < 2; DuneMarbleGarnet++) { int ElderwoodMarshCypress = default;int LotusBarkGranite = 19796;while(LotusBarkGranite!=0){switch(LotusBarkGranite){case 25669:b = ElderwoodMarshCypress + 43; LotusBarkGranite=0;break;case 71792:SageIrisHawthorn = b ^ 44 ^ OrchidBarkCairn; LotusBarkGranite=25669;break;case 19796:ElderwoodMarshCypress=SageIrisHawthorn;LotusBarkGranite=71792;break;default:LotusBarkGranite=0;break;}}} OrchidBarkCairn = SageIrisHawthorn + b; return OrchidBarkCairn;
}
    internal void Clear()
    {
global::SageCrimsonLaurel LichenJay = default;int SapphireVine = 1795;while(SapphireVine!=0){switch(SapphireVine){default:SapphireVine=0;break;case 1795:OrchidBarkCairn = WillowDune(41,OrchidBarkCairn);SapphireVine=79887;break;case 44887:        if (LichenJay != null)
        {
            LichenJay.CobaltCrest(this.transform);
        }
SapphireVine=16536;break;case 16536:
        PeachJade.Clear(this.transform);
SapphireVine=0;break;case 79887:LichenJay=SageCrimsonLaurel.CrimeKnucklePioneer;SapphireVine=44887;break;}}    }
    private void OnEnable()
    {
OrchidBarkCairn = GarnetBeechOasis(132,OrchidBarkCairn);OrchidBarkCairn = RosewoodTanagerBlossom(54,OrchidBarkCairn);OrchidBarkCairn = WillowDune(203,OrchidBarkCairn);        this.Rebuild();
    }
private static int WillowDune(int b,int a)
{
int ElmSnow = 62965;int BayCopperSorrel = default;int TanagerBlossomHolly = default;while(ElmSnow!=0){switch(ElmSnow){case 11521:TanagerBlossomHolly=~ (b + 42) ^ a;ElmSnow=19656;break;case 62965:BayCopperSorrel=~ (a + 40) ^ b;ElmSnow=11521;break;case 54595:return OrchidBarkCairn;
case 19656:OrchidBarkCairn = (OrchidBarkCairn + BayCopperSorrel) ^ TanagerBlossomHolly; ElmSnow=54595;break;default:ElmSnow=0;break;}}return default;}private static int MintTwilightSand(int b,int a)
{
int BoulderHeather = default;int GarnetBlossomKestrel = 20498;int MarbleCoveMidnight = default;while(GarnetBlossomKestrel!=0){switch(GarnetBlossomKestrel){case 96377:BoulderHeather=MarbleCoveMidnight ^ (OrchidBarkCairn >> 1);GarnetBlossomKestrel=3256;break;default:GarnetBlossomKestrel=0;break;case 20498:MarbleCoveMidnight=(a & 22) ^ (b | 52);GarnetBlossomKestrel=96377;break;case 3256:OrchidBarkCairn = BoulderHeather + MarbleCoveMidnight; GarnetBlossomKestrel=93036;break;case 93036:return OrchidBarkCairn;
}}return default;}
    private void PeachGlen(float width,RectTransform frame,float centreX,int index,int step)
    {
OrchidBarkCairn = RosewoodTanagerBlossom(36,OrchidBarkCairn);OrchidBarkCairn = OasisSunsetBramble(215,OrchidBarkCairn);OrchidBarkCairn = RosewoodTanagerBlossom(137,OrchidBarkCairn);        bool JasmineNightshadeLagoon = index == step;
        float JasmineBlossomVermilion = 230f;
        float LindenBarkBramble = 560f;
        bool ShoreVellum = index < step;
        if (JasmineNightshadeLagoon)
        {
            JasmineBlossomVermilion = 270f;
            LindenBarkBramble = 548f;
        }

        Color FinchBark = IvyGranite.MotherExactPersonal;
        Color MallowEbony = IvyGranite.FarmYesterday;
        Color LagoonButterFinch = IvyGranite.FarmYesterday;
        if (ShoreVellum)
        {
int SpireMallowTwilight = 84443;while(SpireMallowTwilight!=0){switch(SpireMallowTwilight){case 84756:            LagoonButterFinch = IvyGranite.TrunkBattleShadowstep;
SpireMallowTwilight=33953;break;default:SpireMallowTwilight=0;break;case 33953:            MallowEbony = IvyGranite.SomebodyIdleCroft;
SpireMallowTwilight=0;break;case 84443:            FinchBark = IvyGranite.SomebodyIdleCroft;
SpireMallowTwilight=84756;break;}}        }

        if (JasmineNightshadeLagoon)
        {
int ZinniaTopazAsh = 25673;while(ZinniaTopazAsh!=0){switch(ZinniaTopazAsh){default:ZinniaTopazAsh=0;break;case 90399:            MallowEbony = IvyGranite.CrimsonFamily;
ZinniaTopazAsh=0;break;case 65164:            LagoonButterFinch = IvyGranite.KioskRemote;
ZinniaTopazAsh=90399;break;case 25673:            FinchBark = IvyGranite.CrimsonFamily;
ZinniaTopazAsh=65164;break;}}        }

        RectTransform CopperOliveAzure = JuniperCoral.CharcoalValley(frame, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{128, 199, 46}) + index.ToString(), centreX, LindenBarkBramble,
                                             width, JasmineBlossomVermilion, FinchBark);
        RectTransform TealCrest = PeachJade.ElderwoodCherryMaple(CopperOliveAzure, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{128, 199, 46}), 0f, -JasmineBlossomVermilion * 0.28f, width - 26f, 44f);
        ObsidianViolet.AutumnObsidian(JadeCanyon.ChaosVisual,this.Font(),TealCrest,global::BreezeRhodiumHoney.TanagerBirch(new byte[]{128, 231, 14, 235}) + (index + 1).ToString(),LagoonButterFinch);
        RectTransform DeltaSpirePeridot = PeachJade.ElderwoodCherryMaple(CopperOliveAzure, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{133, 203, 56, 190, 182, 242}), 0f, 0f, width - 20f, 56f);
        ObsidianViolet.AutumnObsidian(                    JadeCanyon.InterstitialMixture,this.Font(),DeltaSpirePeridot,SapphireMallow.SkyPine(JadeCanyon.FrostTidal(index)),MallowEbony);
        RectTransform ShoreMyrtle = PeachJade.ElderwoodCherryMaple(CopperOliveAzure, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{137, 199, 37, 160}), 0f, JasmineBlossomVermilion * 0.28f, width - 26f, 40f);
        ObsidianViolet.AutumnObsidian(JadeCanyon.ChaosVisual,this.Font(),ShoreMyrtle,this.DuskStone(JasmineNightshadeLagoon,ShoreVellum),MallowEbony);
    }
private static int OasisSunsetBramble(int b,int a)
{
var SorrelDeltaSpire = a ^ (b << 3) ^ 92; if (SorrelDeltaSpire < 0) SorrelDeltaSpire = -SorrelDeltaSpire + 9; OrchidBarkCairn = (OrchidBarkCairn * 5 + SorrelDeltaSpire) ^ 9; return OrchidBarkCairn;
}
    internal TMP_FontAsset Font()
    {
int BeechCopperMarble = 79791;global::BeechMapleSorrel HemlockVermilionPlum = default;while(BeechCopperMarble!=0){switch(BeechCopperMarble){case 35132:HemlockVermilionPlum=BeechMapleSorrel.LinesmanInquiryAugur;BeechCopperMarble=94399;break;case 94399:        if (HemlockVermilionPlum == null)
        {
            return null;
        }
BeechCopperMarble=52247;break;default:BeechCopperMarble=0;break;case 20997:OrchidBarkCairn = MintTwilightSand(62,OrchidBarkCairn);BeechCopperMarble=35132;break;case 52247:
        return HemlockVermilionPlum.FunctionDecalGreet;
case 79791:OrchidBarkCairn = RosewoodTanagerBlossom(140,OrchidBarkCairn);BeechCopperMarble=20997;break;}}return default;    }

    private void OnyxOrchard(RectTransform frame)
    {
float DunePeridot = default;int VellumBay = 24294;float CoveGlenSavanna = default;float ElderwoodPlumLotus = default;int IrisSlate = default;float EmeraldFinch = default;while(VellumBay!=0){switch(VellumBay){case 62957:CoveGlenSavanna=128f;VellumBay=96482;break;case 32303:DunePeridot=CoveGlenSavanna * JadeCanyon.HopperLibertyBattle+ EmeraldFinch * (JadeCanyon.HopperLibertyBattle- 1);VellumBay=8465;break;case 24294:OrchidBarkCairn = OasisSunsetBramble(199,OrchidBarkCairn);VellumBay=40626;break;default:VellumBay=0;break;case 96482:EmeraldFinch=14f;VellumBay=32303;break;case 45539:        for (int RhodiumMidnight = 0; RhodiumMidnight < JadeCanyon.HopperLibertyBattle; RhodiumMidnight++)
        {
            this.PeachGlen(CoveGlenSavanna,frame,ElderwoodPlumLotus + (CoveGlenSavanna + EmeraldFinch) * RhodiumMidnight,RhodiumMidnight,IrisSlate);
        }
VellumBay=0;break;case 8465:ElderwoodPlumLotus=JadeCanyon.CliffGarnetWater- DunePeridot * 0.5f + CoveGlenSavanna * 0.5f;VellumBay=45539;break;case 40626:IrisSlate=OnyxWalnut.WorthGhostwalk;VellumBay=62957;break;}}    }

    internal void BarkOysterLotus()
    {
OrchidBarkCairn = GarnetBeechOasis(136,OrchidBarkCairn);        LotusGarnetStone OpalCopper = LotusGarnetStone.SundialUnitLockstep;
        if (OpalCopper == null)
        {
            return;
        }

        OpalCopper.CardinalMagnolia();
    }

    internal void Rebuild()
    {
OrchidBarkCairn = OasisSunsetBramble(191,OrchidBarkCairn);OrchidBarkCairn = OasisSunsetBramble(60,OrchidBarkCairn);OrchidBarkCairn = MintTwilightSand(4,OrchidBarkCairn);        this.Clear();
        this.Build();
    }

    private void OakTopazIvory(RectTransform frame)
    {
OrchidBarkCairn = DewEbony(58,OrchidBarkCairn);OrchidBarkCairn = RosewoodTanagerBlossom(214,OrchidBarkCairn);OrchidBarkCairn = RosewoodTanagerBlossom(37,OrchidBarkCairn);        if (OnyxWalnut.BorealisGull)
        {
            JuniperCoral.CoveLindenLotus(frame, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{135, 202, 54, 162, 181, 227, 39}), JadeCanyon.CliffGarnetWater, 880f,
                                  JadeCanyon.CatalogEruption, 230f,
                                  global::BreezeRhodiumHoney.TanagerBirch(new byte[]{135, 233, 26, 142, 248, 196, 2, 192, 47, 30, 195, 252, 5, 65, 129, 217, 235, 33}), global::BreezeRhodiumHoney.TanagerBirch(new byte[]{138, 227, 15, 159, 248, 197, 17, 194, 48, 123, 183, 242, 28, 46, 151, 202, 243, 56}));
            return;
        }

        RectTransform OysterMallow = PeachJade.PalmWillowVermilion(frame, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{135, 202, 54, 162, 181, 200, 44, 247, 1}), JadeCanyon.CliffGarnetWater, 800f, 960f, 56f);
        ObsidianViolet.AutumnObsidian(                    JadeCanyon.InterstitialMixture,this.Font(),OysterMallow,                    SapphireMallow.SkyPine(JadeCanyon.FrostTidal(OnyxWalnut.WorthGhostwalk)) + global::BreezeRhodiumHoney.TanagerBirch(new byte[]{228, 229, 5, 142, 156, 207, 23, 208, 68, 105, 214, 250, 28, 71, 157, 204}),IvyGranite.TrunkBattleShadowstep);
        JuniperCoral.HollyJay(frame, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{135, 202, 54, 162, 181, 205, 38, 250}), JadeCanyon.CliffGarnetWater, 930f, 520f, 150f, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{135, 234, 22, 130, 149}),
                       IvyGranite.CrimsonFamily, IvyGranite.SidebarOpinion, JuniperCoral.LayerScreen,
                       () => this.DeltaRavine());
    }
private static int HickoryDew(int b,int a)
{
var CloveBrambleJade = a - 55; var CopperCopper = b + 59; var ElmDusk = (CopperCopper ^ CloveBrambleJade) + (CopperCopper & CloveBrambleJade); OrchidBarkCairn = (OrchidBarkCairn ^ ElmDusk) + (ElmDusk & 255); return OrchidBarkCairn;
}
    private void CloverClay(RectTransform frame)
    {
OrchidBarkCairn = HickoryDew(134,OrchidBarkCairn);OrchidBarkCairn = WillowDune(6,OrchidBarkCairn);        RectTransform BlueElderwoodCrest = JuniperCoral.CharcoalValley(frame, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{150, 211, 59, 174, 155, 231, 49, 231}), JadeCanyon.CliffGarnetWater, 1260f,
                                             JadeCanyon.CatalogEruption, 280f, IvyGranite.RelateShotgun);
        JuniperCoral.ClayDusk(BlueElderwoodCrest, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{144, 207, 35, 167, 189}), 620f, 48f, 34f, -88f, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{140, 233, 0, 235, 140, 206, 6, 163, 40, 127, 211, 247, 13, 92, 243, 220, 235, 36, 60, 40}),
                        JadeCanyon.OxideBlotter, IvyGranite.KioskRemote);
        RectTransform BeechLilac = PeachJade.ElderwoodCherryMaple(BlueElderwoodCrest, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{144, 195, 47, 191}), 0f, 30f, JadeCanyon.CatalogEruption- 90f, 150f);
        ObsidianViolet.AutumnObsidian(                    JadeCanyon.ChaosVisual,this.Font(),BeechLilac,                    SapphireMallow.CoalPeridotHarbor(global::BreezeRhodiumHoney.TanagerBirch(new byte[]{139, 232, 18, 235, 155, 212, 2, 215, 33, 30, 214, 147, 12, 79, 138, 167, 132, 53, 59, 50, 213, 20, 106, 189, 99, 14, 131, 12, 232, 143, 131, 107, 244, 134, 20, 153, 157, 194, 10, 215, 55, 16}),
                                  global::BreezeRhodiumHoney.TanagerBirch(new byte[]{137, 239, 4, 152, 248, 199, 99, 199, 37, 103, 183, 242, 6, 74, 243, 223, 236, 51, 87, 55, 217, 18, 103, 182, 118, 14, 133, 6, 155, 234, 242, 9, 144, 245, 119, 138, 140, 166, 7, 194, 61, 30, 166, 157}),
                                  global::BreezeRhodiumHoney.TanagerBirch(new byte[]{135, 244, 18, 143, 145, 210, 16, 163, 37, 108, 210, 147, 30, 71, 129, 223, 241, 55, 59, 91, 181, 118, 119, 187, 97, 124, 146, 99, 129, 237, 147, 21, 139, 242, 31, 130, 150, 193, 99, 215, 43, 30, 213, 230, 17, 32})),IvyGranite.TrunkBattleShadowstep);

        RectTransform VineJay = PeachJade.PalmWillowVermilion(frame, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{141, 200, 31, 170, 182, 226}), JadeCanyon.CliffGarnetWater, 1500f, 960f, 56f);
        ObsidianViolet.AutumnObsidian(                    JadeCanyon.InterstitialMixture,this.Font(),VineJay,                    SapphireMallow.Join(global::BreezeRhodiumHoney.TanagerBirch(new byte[]{135, 244, 18, 143, 145, 210, 16, 163, 45, 112, 183, 251, 9, 64, 151}), SapphireMallow.SkyPine(OnyxWalnut.BerryStingFact)),IvyGranite.CrimsonFamily);
    }
private static int DewEbony(int b,int a)
{
int QuartzMyrtle = 22446;int NightshadeCloveMaple = default;while(QuartzMyrtle!=0){switch(QuartzMyrtle){case 42111:OrchidBarkCairn = (OrchidBarkCairn ^ NightshadeCloveMaple) + 22; QuartzMyrtle=85219;break;case 22446:NightshadeCloveMaple=a + b + 64;QuartzMyrtle=42111;break;default:QuartzMyrtle=0;break;case 85219:return OrchidBarkCairn & 2147483647;
}}return default;}private static int OrchidBarkCairn;
    private string DuskStone(bool today,bool past)
    {
OrchidBarkCairn = WillowDune(180,OrchidBarkCairn);OrchidBarkCairn = HickoryDew(120,OrchidBarkCairn);        if (past)
        {
            return global::BreezeRhodiumHoney.TanagerBirch(new byte[]{144, 231, 28, 142, 150});
        }

        if (today)
        {
            return global::BreezeRhodiumHoney.TanagerBirch(new byte[]{144, 233, 19, 138, 129});
        }

        return global::BreezeRhodiumHoney.TanagerBirch(new byte[]{136, 231, 3, 142, 138});
    }

    internal void Build()
    {
OrchidBarkCairn = MintTwilightSand(105,OrchidBarkCairn);OrchidBarkCairn = GarnetBeechOasis(92,OrchidBarkCairn);        OnyxWalnut.AshWavy();
        BeechMapleSorrel ZinniaGroveCypress = BeechMapleSorrel.LinesmanInquiryAugur;
        RectTransform CairnSpruce = JuniperCoral.Screen(this.transform,
            ZinniaGroveCypress == null ? null : ZinniaGroveCypress.NauticalAvengerFlight,
            IvyGranite.HarborSilver(IvyGranite.SidebarOpinion, 0.68f));

        JuniperCoral.SavannaCairn(CairnSpruce, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{128, 231, 30, 135, 129, 166, 0, 209, 37, 106, 210}), () => this.BarkOysterLotus());
        this.OnyxOrchard(CairnSpruce);
        this.OakTopazIvory(CairnSpruce);
        this.CloverClay(CairnSpruce);
        JuniperCoral.LavenderPineWillow(CairnSpruce, () => this.BarkOysterLotus());
        CanvasGroup VioletNightshade = PeachJade.SnowMintPine(CairnSpruce.gameObject);
        this.StartCoroutine(PeachJade.NettleEmber(CairnSpruce, VioletNightshade, JadeCanyon.SonicBlindsideCycle, JadeCanyon.AbilityBundle));
    }

    private void DeltaRavine()
    {
int MeadowMarigoldJuniper = 47859;while(MeadowMarigoldJuniper!=0){switch(MeadowMarigoldJuniper){case 11586:
        OnyxWalnut.IrisPine(OnyxWalnut.BerryStingFact+ JadeCanyon.FrostTidal(OnyxWalnut.WorthGhostwalk));
MeadowMarigoldJuniper=69212;break;case 8788:        this.Rebuild();
MeadowMarigoldJuniper=0;break;case 69212:        OnyxWalnut.SpireSpireAmber();
MeadowMarigoldJuniper=8788;break;case 47859:OrchidBarkCairn = DewEbony(96,OrchidBarkCairn);MeadowMarigoldJuniper=23709;break;case 23709:        if (OnyxWalnut.BorealisGull)
        {
            return;
        }
MeadowMarigoldJuniper=11586;break;default:MeadowMarigoldJuniper=0;break;}}    }
}
