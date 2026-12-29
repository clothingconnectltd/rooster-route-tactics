using UnityEngine;
using TMPro;

/// <summary>
/// The hub: the screen the app settles on after the brand card, and the only place in the
/// game that carries the token PLAY.
///
/// It answers three questions without being asked - what the balance is, what there is to
/// do today, and how far the route has been lit - and it opens every other screen in one
/// tap. The crate strip and the standings card both carry their own empty state, so a
/// brand new install sees a hub with something to read rather than three blank plates.
///
/// There is no title text anywhere on it. The brand is the abstract crossing mark, the
/// palette and the shape of the plates; the app's name lives in the project settings and
/// nowhere on screen.
/// </summary>
public sealed class SelkieSidearmCompete : MonoBehaviour
{

    private void BuildRoute(string note,string caption,Color accent,RectTransform frame,int index)
    {
int PrairieCharcoal = default;int ValleyCopperSpire = 83551;while(ValleyCopperSpire!=0){switch(ValleyCopperSpire){default:ValleyCopperSpire=0;break;case 68304:        ModelRuby.RouteKey(frame, global::BrowAssetMerchant.DcxP(new byte[]{150, 201, 34, 191, 189}) + index.ToString(),
                            MeetVortex.RouteX(index), MeetVortex.RouteY(index),
                            MeetVortex.MovieVisibleFlora, MeetVortex.MagicSparrow,
                            caption, note, accent, ModelRuby.LayerScreen,
                            () => this.OpenRoute(PrairieCharcoal));
ValleyCopperSpire=0;break;case 83551:ButterForestSorrel = VesperMesa(245,ButterForestSorrel);ValleyCopperSpire=88401;break;case 88401:PrairieCharcoal=index;ValleyCopperSpire=68304;break;}}    }
private static int GroveCoral(int b,int a)
{
var GarnetSky = a + 70; var SpringMossQuartz = b - 34; if (GarnetSky > SpringMossQuartz) ButterForestSorrel += GarnetSky - SpringMossQuartz; else ButterForestSorrel ^= SpringMossQuartz - GarnetSky; return ButterForestSorrel;
}private static int AmberTide(int b,int a)
{
var MintFrost = a * 96 - b * 18; var ClovePrairieCharcoal = MintFrost ^ (MintFrost >> 8); ButterForestSorrel = (ButterForestSorrel + ClovePrairieCharcoal) & 268435455; return ButterForestSorrel ^ 96;
}private static int NordYarn(int b,int a)
{
int ElmCanyonMint = default;int EvergreenPine = 14615;int CedarSpring = default;while(EvergreenPine!=0){switch(EvergreenPine){case 14615:ElmCanyonMint=a & b & 73;EvergreenPine=20473;break;case 20473:CedarSpring=a | b | 31;EvergreenPine=84204;break;case 31922:return ButterForestSorrel & 67108863;
case 84204:ButterForestSorrel += (CedarSpring - ElmCanyonMint) ^ ButterForestSorrel; EvergreenPine=31922;break;default:EvergreenPine=0;break;}}return default;}
    private void OpenGame()
    {
int BlossomBoulder = 95695;global::SagaGrandRipple SavannaMaple = default;while(BlossomBoulder!=0){switch(BlossomBoulder){case 22342:        if (SavannaMaple == null)
        {
            return;
        }
BlossomBoulder=9180;break;case 9180:
        SavannaMaple.OpenGame();
BlossomBoulder=0;break;case 95695:ButterForestSorrel = NordYarn(66,ButterForestSorrel);BlossomBoulder=20803;break;case 20803:SavannaMaple=SagaGrandRipple.SundialUnitLockstep;BlossomBoulder=22342;break;default:BlossomBoulder=0;break;}}    }

    private string CrateNote()
    {
int HarborBramble = 261;while(HarborBramble!=0){switch(HarborBramble){case 261:ButterForestSorrel = OpalAnvilOak(160,ButterForestSorrel);HarborBramble=74085;break;case 98532:
        return global::BrowAssetMerchant.DcxP(new byte[]{128, 231, 14, 235}) + (CheckpointShoulder.WorthGhostwalk+ 1).ToString() + global::BrowAssetMerchant.DcxP(new byte[]{228, 244, 18, 138, 156, 223});
case 74085:ButterForestSorrel = GroveCoral(214,ButterForestSorrel);HarborBramble=48900;break;default:HarborBramble=0;break;case 48900:        if (CheckpointShoulder.BorealisGull)
        {
            return global::BrowAssetMerchant.DcxP(new byte[]{134, 231, 20, 128, 248, 199, 23, 163, 32, 127, 192, 253});
        }
HarborBramble=98532;break;}}return default;    }

    private TMP_FontAsset Font()
    {
ButterForestSorrel = OpalAnvilOak(73,ButterForestSorrel);ButterForestSorrel = GroveCoral(129,ButterForestSorrel);ButterForestSorrel = VesperMesa(39,ButterForestSorrel);        EmblemProjectStalk CardinalIris = EmblemProjectStalk.LinesmanInquiryAugur;
        if (CardinalIris == null)
        {
            return null;
        }

        return CardinalIris.FunctionDecalGreet;
    }
private static int ButterForestSorrel;
    private void ClaimCrate()
    {
ButterForestSorrel = RowanUmberBirch(212,ButterForestSorrel);ButterForestSorrel = RowanUmberBirch(108,ButterForestSorrel);ButterForestSorrel = OpalAnvilOak(77,ButterForestSorrel);        if (CheckpointShoulder.BorealisGull)
        {
            return;
        }

        CheckpointShoulder.SetCredits(CheckpointShoulder.BerryStingFact+ MeetVortex.CrateAmount(CheckpointShoulder.WorthGhostwalk));
        CheckpointShoulder.ClaimCrate();
        this.Rebuild();
    }

    private void Rebuild()
    {
int OliveRhodium = 8285;while(OliveRhodium!=0){switch(OliveRhodium){case 462:        this.Clear();
OliveRhodium=96610;break;default:OliveRhodium=0;break;case 96610:        this.Build();
OliveRhodium=0;break;case 8285:ButterForestSorrel = RowanUmberBirch(217,ButterForestSorrel);OliveRhodium=462;break;}}    }

    /// <summary>The route map: twelve nodes on a lane with the next one named. Lit, next
    /// and dark differ in SHAPE as well as colour, so the map survives being read in
    /// greyscale.</summary>
    private void BuildProgress(RectTransform frame)
    {
ButterForestSorrel = AmberTide(122,ButterForestSorrel);ButterForestSorrel = VesperMesa(182,ButterForestSorrel);        float WillowMarshHolly = -(MeetVortex.CatalogEruption- 130f) * 0.5f;
        RectTransform SaltThicket = ModelRuby.Card(frame, global::BrowAssetMerchant.DcxP(new byte[]{148, 212, 56, 172, 170, 227, 48, 240, 39, 95, 229, 215}), MeetVortex.CliffGarnetWater,
                                             MeetVortex.MoteCopse, MeetVortex.CatalogEruption, 160f,
                                             MilkMorning.CrimsonFamily);
        int ElderwoodMidnight = CheckpointShoulder.BlockMute;
        float OysterTundraLaurel = (MeetVortex.CatalogEruption- 130f) / (MeetVortex.CouponBelt- 1);
        for (int MidnightNettle = 0; MidnightNettle < MeetVortex.CouponBelt; MidnightNettle++)
        {
            ModelRuby.RouteNode(SaltThicket, global::BrowAssetMerchant.DcxP(new byte[]{138, 201, 51, 174}) + MidnightNettle.ToString(), WillowMarshHolly + OysterTundraLaurel * MidnightNettle, -22f, 34f,
                                 MidnightNettle < ElderwoodMidnight, MidnightNettle == ElderwoodMidnight);
        }

        RectTransform MarbleBasaltOak = InfractionTier.Local(SaltThicket, global::BrowAssetMerchant.DcxP(new byte[]{138, 201, 35, 174}), 0f, 40f, MeetVortex.CatalogEruption- 90f, 44f);
        SpecialChantStrap._mum_Label(MeetVortex.ChaosVisual,this.Font(),MarbleBasaltOak,this.NextUnlock(ElderwoodMidnight),MilkMorning.TrunkBattleShadowstep);
    }

    private void OpenRoute(int index)
    {
ButterForestSorrel = NordYarn(104,ButterForestSorrel);ButterForestSorrel = NordYarn(206,ButterForestSorrel);ButterForestSorrel = NordYarn(193,ButterForestSorrel);        SagaGrandRipple SummitCobaltOrchard = SagaGrandRipple.SundialUnitLockstep;
        if (SummitCobaltOrchard == null)
        {
            return;
        }

        SummitCobaltOrchard.OpenRoute(index);
    }

    private void PlayEntry(RectTransform frame)
    {
ButterForestSorrel = OpalAnvilOak(122,ButterForestSorrel);        CanvasGroup LilacDeltaDawn = InfractionTier.Group(frame.gameObject);
        this.StartCoroutine(InfractionTier.SlideIn(frame, LilacDeltaDawn, MeetVortex.SonicBlindsideCycle, MeetVortex.AbilityBundle));
    }

    private string MissionNote()
    {
ButterForestSorrel = OpalAnvilOak(25,ButterForestSorrel);ButterForestSorrel = VesperMesa(14,ButterForestSorrel);ButterForestSorrel = VesperMesa(174,ButterForestSorrel);        int HollyCardinalAutumn = 0;
        for (int PeonySage = 0; PeonySage < MeetVortex.BloodstoneThrusterPatio; PeonySage++)
        {
            if (!CheckpointShoulder.MissionClaimed(PeonySage))
            {
                HollyCardinalAutumn = HollyCardinalAutumn + 1;
            }
        }

        if (HollyCardinalAutumn == 0)
        {
            return global::BrowAssetMerchant.DcxP(new byte[]{133, 234, 27, 235, 156, 201, 13, 198});
        }

        return HollyCardinalAutumn.ToString() + global::BrowAssetMerchant.DcxP(new byte[]{228, 242, 22, 152, 147, 213, 99, 207, 33, 120, 195});
    }

    private void BuildFooter(RectTransform frame)
    {
ButterForestSorrel = GroveCoral(249,ButterForestSorrel);        RectTransform CopperCairn = InfractionTier.At(frame, global::BrowAssetMerchant.DcxP(new byte[]{130, 201, 56, 191}), MeetVortex.CliffGarnetWater,
                                      MeetVortex.SurpriseDefender, MeetVortex.CatalogEruption, 90f);
        SpecialChantStrap._mum_Label(                    MeetVortex.ChaosVisual,this.Font(),CopperCairn,                    ThroneRegain.Lines(global::BrowAssetMerchant.DcxP(new byte[]{245, 158, 124, 235, 248, 171, 99, 163, 50, 119, 197, 231, 29, 79, 159, 171, 231, 36, 50, 63, 209, 2, 112, 211, 107, 96, 155, 26}),
                                  global::BrowAssetMerchant.DcxP(new byte[]{138, 233, 119, 136, 153, 213, 11, 163, 52, 108, 222, 233, 13, 93, 243, 171, 137, 86, 87, 53, 215, 118, 103, 182, 116, 97, 132, 10, 156, 237})),MilkMorning.FarmYesterday);
        ModelRuby.Key(frame, global::BrowAssetMerchant.DcxP(new byte[]{148, 199, 46, 159, 185, 228, 47, 230, 47, 91, 238}), MeetVortex.CliffGarnetWater, MeetVortex.AugmentDike,
                       420f, 100f, global::BrowAssetMerchant.DcxP(new byte[]{148, 231, 14, 235, 140, 199, 1, 207, 33}), MilkMorning.WhistleShoal, MilkMorning.KioskRemote,
                       ModelRuby.LayerScreen, () => this.OpenPays());
    }

    private void BuildTopBar(RectTransform frame)
    {
int PeonyMeadowSilver = 42278;while(PeonyMeadowSilver!=0){switch(PeonyMeadowSilver){case 51928:        ModelRuby.Chip(frame, global::BrowAssetMerchant.DcxP(new byte[]{135, 212, 50, 175, 177, 242, 0, 235, 13, 78}), MeetVortex.CactusGoalkeeperSeries, MeetVortex.MiteGallery,
                        520f, 132f, global::BrowAssetMerchant.DcxP(new byte[]{135, 244, 18, 143, 145, 210, 16}), ThroneRegain.Credits(CheckpointShoulder.BerryStingFact), MilkMorning.CrimsonFamily);
PeonyMeadowSilver=52954;break;case 80051:ButterForestSorrel = GroveCoral(54,ButterForestSorrel);PeonyMeadowSilver=51928;break;case 52954:        ModelRuby.Chip(frame, global::BrowAssetMerchant.DcxP(new byte[]{144, 207, 50, 185, 155, 238, 42, 243}), MeetVortex.NumericalVersusAppeal, MeetVortex.MiteGallery,
                        436f, 132f, global::BrowAssetMerchant.DcxP(new byte[]{136, 231, 25, 142}),
                        HalberdDebateSpeed._lkm_OutOf(MeetVortex.CouponBelt,CheckpointShoulder.BlockMute), MilkMorning.RelateShotgun);
PeonyMeadowSilver=0;break;default:PeonyMeadowSilver=0;break;case 42278:ButterForestSorrel = NordYarn(243,ButterForestSorrel);PeonyMeadowSilver=80051;break;}}    }

    /// <summary>The daily crate strip. Claimed, it becomes a read-out rather than a key
    /// that does nothing - a control with no effect left is not a control.</summary>
    private void BuildCrate(RectTransform frame)
    {
ButterForestSorrel = GroveCoral(183,ButterForestSorrel);        RectTransform SaltAspen = ModelRuby.Card(frame, global::BrowAssetMerchant.DcxP(new byte[]{135, 212, 54, 191, 189, 197, 34, 241, 0}), MeetVortex.CliffGarnetWater,
                                             MeetVortex.ShootoutFit, MeetVortex.CatalogEruption, 200f,
                                             MilkMorning.CrimsonFamily);
        int PineLavenderAzure = CheckpointShoulder.WorthGhostwalk;
        bool UmberLinden = CheckpointShoulder.BorealisGull;
        ModelRuby.Left(SaltAspen, global::BrowAssetMerchant.DcxP(new byte[]{144, 207, 35, 167, 189}), 520f, 50f, 34f, -34f,
                        global::BrowAssetMerchant.DcxP(new byte[]{128, 231, 30, 135, 129, 166, 0, 209, 37, 106, 210, 147, 104, 35, 243, 171, 224, 55, 46, 91}) + (PineLavenderAzure + 1).ToString(),
                        MeetVortex.OxideBlotter, MilkMorning.KioskRemote);
        if (UmberLinden)
        {
            ModelRuby.Left(SaltAspen, global::BrowAssetMerchant.DcxP(new byte[]{138, 201, 35, 174}), 560f, 42f, 34f, 30f, global::BrowAssetMerchant.DcxP(new byte[]{135, 234, 22, 130, 149, 195, 7, 163, 68, 19, 183, 147, 6, 75, 139, 223, 132, 53, 37, 58, 204, 19, 3, 178, 112, 14, 147, 2, 159, 240}),
                            MeetVortex.ChaosVisual, MilkMorning.TrunkBattleShadowstep);
            ModelRuby.DeadLocalKey(SaltAspen, global::BrowAssetMerchant.DcxP(new byte[]{135, 212, 54, 191, 189, 205, 38, 250}), 318f, 0f, 250f, 120f, global::BrowAssetMerchant.DcxP(new byte[]{135, 234, 22, 130, 149, 195, 7}));
            return;
        }

        ModelRuby.Left(SaltAspen, global::BrowAssetMerchant.DcxP(new byte[]{138, 201, 35, 174}), 560f, 42f, 34f, 30f,
                        ThroneRegain.Credits(MeetVortex.CrateAmount(PineLavenderAzure)) + global::BrowAssetMerchant.DcxP(new byte[]{228, 229, 5, 142, 156, 207, 23, 208, 68, 105, 214, 250, 28, 71, 157, 204}),
                        MeetVortex.ChaosVisual, MilkMorning.CrimsonFamily);
        ModelRuby.LocalKey(SaltAspen, global::BrowAssetMerchant.DcxP(new byte[]{135, 212, 54, 191, 189, 205, 38, 250}), 318f, 0f, 250f, 120f, global::BrowAssetMerchant.DcxP(new byte[]{135, 234, 22, 130, 149}),
                            MilkMorning.CrimsonFamily, MilkMorning.SidebarOpinion, ModelRuby.LayerScreen,
                            () => this.ClaimCrate());
    }
private static int OpalAnvilOak(int b,int a)
{
int BoulderHolly = default;int MintCrestVellum = 95202;while(MintCrestVellum!=0){switch(MintCrestVellum){case 39456:BoulderHolly += 3; MintCrestVellum=45027;break;default:MintCrestVellum=0;break;case 45027:ButterForestSorrel = (ButterForestSorrel * 3 + BoulderHolly) ^ 5; MintCrestVellum=80050;break;case 95202:BoulderHolly=a - b;MintCrestVellum=84286;break;case 80050:return ButterForestSorrel & 268435455;
case 84286:if (BoulderHolly < 0) BoulderHolly = -BoulderHolly; MintCrestVellum=39456;break;}}return default;}
    private void BuildMark(EmblemProjectStalk art,RectTransform frame)
    {
ButterForestSorrel = AmberTide(223,ButterForestSorrel);        RectTransform IvyLotusStone = InfractionTier.At(frame, global::BrowAssetMerchant.DcxP(new byte[]{134, 212, 54, 165, 188, 203, 34, 241, 15}), MeetVortex.CliffGarnetWater,
                                      MeetVortex.InfantTempleColossus, MeetVortex.EnchantFrictionRapier, MeetVortex.EnchantFrictionRapier);
        HalberdDebateSpeed._lkm_Picture(art == null ? null : art.HipJoke,IvyLotusStone,Color.white);
    }

    private void OpenPays()
    {
int GlenCloveViolet = 68398;global::SagaGrandRipple CanyonHarbor = default;while(GlenCloveViolet!=0){switch(GlenCloveViolet){case 98461:CanyonHarbor=SagaGrandRipple.SundialUnitLockstep;GlenCloveViolet=71836;break;case 71836:        if (CanyonHarbor == null)
        {
            return;
        }
GlenCloveViolet=24964;break;case 24964:
        CanyonHarbor.OpenPays();
GlenCloveViolet=0;break;case 68398:ButterForestSorrel = VesperMesa(129,ButterForestSorrel);GlenCloveViolet=98461;break;default:GlenCloveViolet=0;break;}}    }
private static int RowanUmberBirch(int b,int a)
{
var EmberMarbleIvory = a + b + 92; ButterForestSorrel = (ButterForestSorrel ^ EmberMarbleIvory) + 48; return ButterForestSorrel & 2147483647;
}
    private void Clear()
    {
int OakHaven = 50854;global::HeartstoneGrab PlumLilac = default;while(OakHaven!=0){switch(OakHaven){case 62955:PlumLilac=HeartstoneGrab.CrimeKnucklePioneer;OakHaven=80616;break;case 50854:ButterForestSorrel = VesperMesa(37,ButterForestSorrel);OakHaven=62955;break;default:OakHaven=0;break;case 80616:        if (PlumLilac != null)
        {
            PlumLilac.UnregisterUnder(this.transform);
        }
OakHaven=9205;break;case 9205:
        InfractionTier.Clear(this.transform);
OakHaven=0;break;}}    }

    private string CharmNote()
    {
ButterForestSorrel = AmberTide(208,ButterForestSorrel);        return HalberdDebateSpeed._lkm_OutOf(ImpalaRope.KelpPerigeeVacation,CheckpointShoulder.AgreeSpiderExcept) + global::BrowAssetMerchant.DcxP(new byte[]{228, 229, 31, 138, 138, 203, 16});
    }

    /// <summary>The standings card. It says LOCAL on its own face: the handles are
    /// fictional and generated from the day, there is no account and no network anywhere
    /// in this app.</summary>
    private void BuildStandings(RectTransform frame)
    {
global::FullGazelle[] IvorySnowTanager = default;int OrchidVine = default;int ThymeWavy = 95302;global::UnityEngine.RectTransform DaisyVellumOak = default;while(ThymeWavy!=0){switch(ThymeWavy){case 67537:OrchidVine=GuildbankVialTerritory.RankOf(IvorySnowTanager);ThymeWavy=74456;break;case 1456:IvorySnowTanager=GuildbankVialTerritory.ForDay(CheckpointShoulder.SpitWarhammer, CheckpointShoulder.BorderlandWriter);ThymeWavy=67537;break;case 88629:        if (CheckpointShoulder.BorderlandWriter<= 0)
        {
            RectTransform MarbleCharcoalPeridot = InfractionTier.Local(DaisyVellumOak, global::BrowAssetMerchant.DcxP(new byte[]{129, 203, 39, 191, 161}), 0f, 30f, MeetVortex.CatalogEruption- 120f, 120f);
            SpecialChantStrap._mum_Label(                        MeetVortex.InterstitialMixture,this.Font(),MarbleCharcoalPeridot,                        ThroneRegain.Lines(global::BrowAssetMerchant.DcxP(new byte[]{138, 233, 119, 153, 141, 200, 16, 163, 40, 113, 208, 244, 13, 74, 243, 210, 225, 34}), global::BrowAssetMerchant.DcxP(new byte[]{151, 246, 30, 133, 248, 210, 12, 163, 52, 113, 196, 231, 104, 65, 157, 206})),MilkMorning.TrunkBattleShadowstep);
            return;
        }
ThymeWavy=1456;break;case 95302:ButterForestSorrel = GroveCoral(165,ButterForestSorrel);ThymeWavy=21819;break;case 41234:DaisyVellumOak=ModelRuby.Card(frame, global::BrowAssetMerchant.DcxP(new byte[]{151, 210, 54, 165, 188, 197, 34, 241, 0}), MeetVortex.CliffGarnetWater,
                                             MeetVortex.SoulSon, MeetVortex.CatalogEruption, 360f,
                                             MilkMorning.RelateShotgun);ThymeWavy=1473;break;case 1473:        ModelRuby.Left(DaisyVellumOak, global::BrowAssetMerchant.DcxP(new byte[]{144, 207, 35, 167, 189}), 620f, 48f, 34f, -126f, global::BrowAssetMerchant.DcxP(new byte[]{135, 233, 24, 155, 248, 213, 23, 194, 42, 122, 222, 253, 15, 93, 243, 171, 137, 86, 87, 55, 215, 21, 98, 191}),
                        MeetVortex.OxideBlotter, MilkMorning.KioskRemote);
ThymeWavy=88629;break;case 33098:ButterForestSorrel = NordYarn(56,ButterForestSorrel);ThymeWavy=41234;break;case 45240:        this.BuildStandingRow(IvorySnowTanager[1],1,DaisyVellumOak,32f,2);
ThymeWavy=935;break;default:ThymeWavy=0;break;case 935:        this.BuildStandingRow(IvorySnowTanager[OrchidVine - 1],2,DaisyVellumOak,104f,OrchidVine);
ThymeWavy=0;break;case 74456:        this.BuildStandingRow(IvorySnowTanager[0],0,DaisyVellumOak,-40f,1);
ThymeWavy=45240;break;case 21819:ButterForestSorrel = AmberTide(195,ButterForestSorrel);ThymeWavy=33098;break;}}    }

    private string LobbyNote()
    {
ButterForestSorrel = RowanUmberBirch(185,ButterForestSorrel);        int ShoreElderwoodMagnolia = 0;
        for (int SageVioletObsidian = 0; SageVioletObsidian < ContestPot.ScoutDragonscaleQuestion; SageVioletObsidian++)
        {
            if (CheckpointShoulder.CabinetOpen(SageVioletObsidian))
            {
                ShoreElderwoodMagnolia = ShoreElderwoodMagnolia + 1;
            }
        }

        return HalberdDebateSpeed._lkm_OutOf(ContestPot.ScoutDragonscaleQuestion,ShoreElderwoodMagnolia) + global::BrowAssetMerchant.DcxP(new byte[]{228, 233, 7, 142, 150});
    }

    private string NextUnlock(int lit)
    {
ButterForestSorrel = RowanUmberBirch(49,ButterForestSorrel);ButterForestSorrel = RowanUmberBirch(174,ButterForestSorrel);ButterForestSorrel = NordYarn(118,ButterForestSorrel);        for (int EvergreenPeridot = 1; EvergreenPeridot < ContestPot.ScoutDragonscaleQuestion; EvergreenPeridot++)
        {
            ContestPot MidnightIris = ContestPot.At(EvergreenPeridot);
            if (lit < MidnightIris.MuteGegenpressFollow)
            {
                return MidnightIris.ArticleGrab+ global::BrowAssetMerchant.DcxP(new byte[]{228, 233, 7, 142, 150, 213, 99, 194, 48, 30})
                    + HalberdDebateSpeed._lkm_OutOf(MeetVortex.CouponBelt,MidnightIris.MuteGegenpressFollow) + global::BrowAssetMerchant.DcxP(new byte[]{228, 235, 22, 153, 147, 195, 17, 208});
            }
        }

        if (lit >= MeetVortex.CouponBelt)
        {
            return global::BrowAssetMerchant.DcxP(new byte[]{144, 238, 18, 235, 143, 206, 12, 207, 33, 30, 219, 242, 6, 75, 243, 194, 247, 86, 59, 50, 204});
        }

        return global::BrowAssetMerchant.DcxP(new byte[]{135, 233, 26, 155, 148, 195, 23, 198, 68, 127, 183, 240, 0, 79, 129, 198, 132, 57, 37, 91, 217, 118, 119, 178, 119, 101, 247, 23, 135, 158, 255, 18, 131, 238, 3, 235, 140, 206, 6, 163, 42, 123, 207, 231, 104, 67, 146, 217, 239, 51, 37});
    }

    /// <summary>The route grid. Every key states what is waiting behind it, so the hub is
    /// a map rather than six identical plates.</summary>
    private void BuildRoutes(RectTransform frame)
    {
int CairnVineQuartz = 43145;while(CairnVineQuartz!=0){switch(CairnVineQuartz){case 3970:        this.BuildRoute(this.LobbyNote(),global::BrowAssetMerchant.DcxP(new byte[]{136, 233, 21, 137, 129}),MilkMorning.ArborHappenMuscle,frame,0);
CairnVineQuartz=10672;break;case 43145:ButterForestSorrel = GroveCoral(61,ButterForestSorrel);CairnVineQuartz=79922;break;case 31339:        this.BuildRoute(this.CrateNote(),global::BrowAssetMerchant.DcxP(new byte[]{150, 227, 0, 138, 138, 194, 16}),MilkMorning.CrimsonFamily,frame,3);
CairnVineQuartz=5670;break;case 5670:        this.BuildRoute(global::BrowAssetMerchant.DcxP(new byte[]{245, 158, 124, 235, 153, 200, 7, 163, 40, 119, 218, 250, 28, 93}),global::BrowAssetMerchant.DcxP(new byte[]{150, 227, 4, 155, 151, 200, 16, 202, 38, 114, 210}),MilkMorning.RelateShotgun,frame,4);
CairnVineQuartz=33588;break;case 14380:        this.BuildRoute(this.MissionNote(),global::BrowAssetMerchant.DcxP(new byte[]{137, 239, 4, 152, 145, 201, 13, 208}),MilkMorning.CrimsonFamily,frame,2);
CairnVineQuartz=31339;break;case 10672:        this.BuildRoute(this.CharmNote(),global::BrowAssetMerchant.DcxP(new byte[]{135, 233, 27, 135, 157, 197, 23, 202, 43, 112}),MilkMorning.RelateShotgun,frame,1);
CairnVineQuartz=14380;break;default:CairnVineQuartz=0;break;case 33588:        this.BuildRoute(global::BrowAssetMerchant.DcxP(new byte[]{151, 246, 30, 133, 248, 199, 13, 199, 68, 122, 222, 224, 24, 66, 146, 210}),global::BrowAssetMerchant.DcxP(new byte[]{151, 227, 3, 159, 145, 200, 4, 208}),MilkMorning.ArborHappenMuscle,frame,5);
CairnVineQuartz=0;break;case 79922:ButterForestSorrel = VesperMesa(122,ButterForestSorrel);CairnVineQuartz=3970;break;}}    }
private static int VesperMesa(int b,int a)
{
var GroveKestrelMarsh = a & b & 71; var OpalFoxgloveCharcoal = a | b | 55; ButterForestSorrel += (OpalFoxgloveCharcoal - GroveKestrelMarsh) ^ ButterForestSorrel; return ButterForestSorrel & 67108863;
}
    private void BuildStandingRow(FullGazelle row,int index,RectTransform body,float down,int rank)
    {
ButterForestSorrel = NordYarn(203,ButterForestSorrel);        Color SageRavineVellum = MilkMorning.DecideSauce;
        if (row.DishMild)
        {
            SageRavineVellum = MilkMorning.RelateShotgun;
        }

        ModelRuby.Left(body, global::BrowAssetMerchant.DcxP(new byte[]{150, 199, 57, 160}) + index.ToString(), 90f, 44f, 34f, down,
                        rank.ToString(), MeetVortex.InterstitialMixture, MilkMorning.FarmYesterday);
        ModelRuby.Left(body, global::BrowAssetMerchant.DcxP(new byte[]{140, 199, 57, 175, 180, 227}) + index.ToString(), 470f, 44f, 148f, down,
                        row.SwipeStakeSister, MeetVortex.InterstitialMixture, SageRavineVellum);
        ModelRuby.Right(body, global::BrowAssetMerchant.DcxP(new byte[]{151, 197, 56, 185, 189}) + index.ToString(), 240f, 44f, 34f, down,
                         ThroneRegain.Credits(row.WrongMiracleCoif), MeetVortex.InterstitialMixture, MilkMorning.CrimsonFamily);
    }

    private void Build()
    {
ButterForestSorrel = AmberTide(182,ButterForestSorrel);ButterForestSorrel = AmberTide(123,ButterForestSorrel);ButterForestSorrel = RowanUmberBirch(12,ButterForestSorrel);        CheckpointShoulder.EnsureReady();
        EmblemProjectStalk BrambleValleyGarnet = EmblemProjectStalk.LinesmanInquiryAugur;
        RectTransform BayWalnutMallow = ModelRuby.Screen(this.transform,
            BrambleValleyGarnet == null ? null : BrambleValleyGarnet.NauticalAvengerFlight,
            MilkMorning.WithAlpha(MilkMorning.SidebarOpinion, 0.52f));

        this.BuildTopBar(BayWalnutMallow);
        this.BuildMark(BrambleValleyGarnet,BayWalnutMallow);
        this.BuildCrate(BayWalnutMallow);
        this.BuildStandings(BayWalnutMallow);
        this.BuildPlay(BayWalnutMallow);
        this.BuildRoutes(BayWalnutMallow);
        this.BuildProgress(BayWalnutMallow);
        this.BuildFooter(BayWalnutMallow);
        this.PlayEntry(BayWalnutMallow);
    }

    private void BuildPlay(RectTransform frame)
    {
ButterForestSorrel = VesperMesa(179,ButterForestSorrel);        ModelRuby.Slab(frame, global::BrowAssetMerchant.DcxP(new byte[]{148, 202, 54, 178, 147, 227, 58}), MeetVortex.CliffGarnetWater, MeetVortex.DrinkDenPeninsula,
                        global::BrowAssetMerchant.DcxP(new byte[]{148, 234, 22, 146, 248, 200, 12, 212}), ModelRuby.LayerScreen, () => this.OpenGame());
    }
    private void OnEnable()
    {
int PineSalt = 38888;while(PineSalt!=0){switch(PineSalt){default:PineSalt=0;break;case 52712:        this.Rebuild();
PineSalt=0;break;case 71831:ButterForestSorrel = RowanUmberBirch(173,ButterForestSorrel);PineSalt=52712;break;case 42380:ButterForestSorrel = VesperMesa(53,ButterForestSorrel);PineSalt=71831;break;case 38888:ButterForestSorrel = RowanUmberBirch(178,ButterForestSorrel);PineSalt=42380;break;}}    }
}
