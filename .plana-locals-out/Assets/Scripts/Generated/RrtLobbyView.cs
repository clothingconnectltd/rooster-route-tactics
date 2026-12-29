using UnityEngine;
using TMPro;

/// <summary>
/// The lobby: three cabinets, each with its composition, its top three payout rows and a
/// preview of the DAWN RUN legs.
///
/// A locked cabinet states the EXACT condition that opens it and its ENTER key is a
/// read-out rather than a control that refuses - a key that cannot do anything is not
/// drawn as a key. Picking a cabinet re-dresses the reels the moment they open, which is
/// the visible confirmation a selection owes its player.
/// </summary>
public sealed class SubstitutionBarbican : MonoBehaviour
{
    private void OnEnable()
    {
SpringSpireCairn = SpireFlintBasin(116,SpringSpireCairn);SpringSpireCairn = SpireFlintBasin(87,SpringSpireCairn);SpringSpireCairn = ThornJade(186,SpringSpireCairn);        this.Rebuild();
    }
private void _hkbqm7bebj()
{
    SpringSpireCairn = SpireRowan(142,SpringSpireCairn);
    SpringSpireCairn = ThornJade(235,SpringSpireCairn);
    CheckpointShoulder.EnsureReady();
}private static int SpireFlintBasin(int b,int a)
{
var BreezeIvory = 17; var LilacHoney = a; LilacHoney = (LilacHoney + b) * BreezeIvory + 25; BreezeIvory = (BreezeIvory ^ LilacHoney) & 255; SpringSpireCairn ^= LilacHoney + BreezeIvory; return SpringSpireCairn;
}
    private int[] ByPayout(ContestPot cabinet)
    {
int DawnSavannaAspen = 61255;int[] VinePeridotAsh = default;while(DawnSavannaAspen!=0){switch(DawnSavannaAspen){case 40365:SpringSpireCairn = SpireRowan(158,SpringSpireCairn);DawnSavannaAspen=1581;break;case 61255:SpringSpireCairn = SpireFlintBasin(224,SpringSpireCairn);DawnSavannaAspen=40365;break;case 1581:SpringSpireCairn = TealGalePike(19,SpringSpireCairn);DawnSavannaAspen=61881;break;case 52852:
        return VinePeridotAsh;
case 6067:        for (int WavySableObsidian = 0; WavySableObsidian < VinePeridotAsh.Length; WavySableObsidian++)
        {
            VinePeridotAsh[WavySableObsidian] = WavySableObsidian;
        }
DawnSavannaAspen=4399;break;default:DawnSavannaAspen=0;break;case 61881:VinePeridotAsh=new int[ImpalaRope.IdentifyRageDawnbreaker];DawnSavannaAspen=6067;break;case 4399:
        for (int ElderwoodEmberCairn = 1; ElderwoodEmberCairn < VinePeridotAsh.Length; ElderwoodEmberCairn++)
        {
            int SummitUmberElm = ElderwoodEmberCairn - 1;
            int ZinniaRhodium = VinePeridotAsh[ElderwoodEmberCairn];
            while (SummitUmberElm >= 0 && cabinet.Payout(VinePeridotAsh[SummitUmberElm]) < cabinet.Payout(ZinniaRhodium))
            {
                VinePeridotAsh[SummitUmberElm + 1] = VinePeridotAsh[SummitUmberElm];
                SummitUmberElm = SummitUmberElm - 1;
            }

            VinePeridotAsh[SummitUmberElm + 1] = ZinniaRhodium;
        }
DawnSavannaAspen=52852;break;}}return default;    }

    /// <summary>The three best-paying faces of this cabinet, with the figure each one
    /// pays. It is the card's whole argument for being played.</summary>
    private void BuildTopRows(ContestPot cabinet,RectTransform body,bool open)
    {
SpringSpireCairn = OakTamar(195,SpringSpireCairn);        int[] CobaltShaleCherry = this.ByPayout(cabinet);
        for (int LindenMallow = 0; LindenMallow < 3; LindenMallow++)
        {
            float BurrowLindenCairn = -300f + LindenMallow * 150f;
            int FinchCopper = CobaltShaleCherry[LindenMallow];
            RectTransform RidgeGarnetTeal = InfractionTier.Local(body, global::BrowAssetMerchant.DcxP(new byte[]{144, 201, 39}) + LindenMallow.ToString(), BurrowLindenCairn, -20f, 130f, 150f);
            ModelRuby.FaceGlyph(RidgeGarnetTeal, FinchCopper, 96f, false);
            Color HickorySpringRidge = MilkMorning.Face(FinchCopper);
            if (!open)
            {
                HickorySpringRidge = MilkMorning.FarmYesterday;
            }

            RectTransform IrisBarkWalnut = InfractionTier.Local(RidgeGarnetTeal, global::BrowAssetMerchant.DcxP(new byte[]{148, 199, 46}), 0f, 52f, 126f, 40f);
            SpecialChantStrap._mum_Label(                        MeetVortex.ChaosVisual,this.Font(),IrisBarkWalnut,HalberdDebateSpeed._lkm_Pays(cabinet.Payout(FinchCopper)),HickorySpringRidge);
        }
    }

    private void Menu()
    {
SpringSpireCairn = SpireRowan(195,SpringSpireCairn);SpringSpireCairn = TealGalePike(58,SpringSpireCairn);SpringSpireCairn = ThornJade(183,SpringSpireCairn);        SagaGrandRipple SorrelDaisyMarsh = SagaGrandRipple.SundialUnitLockstep;
        if (SorrelDaisyMarsh == null)
        {
            return;
        }

        SorrelDaisyMarsh.OpenMenu();
    }

    private void Enter(int index)
    {
SpringSpireCairn = SpireRowan(88,SpringSpireCairn);SpringSpireCairn = SpireRowan(226,SpringSpireCairn);SpringSpireCairn = TealGalePike(249,SpringSpireCairn);        SagaGrandRipple DuneSorrel = SagaGrandRipple.SundialUnitLockstep;
        if (DuneSorrel == null)
        {
            return;
        }

        DuneSorrel.SelectCabinet(index);
        DuneSorrel.OpenGame();
    }

    private TMP_FontAsset Font()
    {
SpringSpireCairn = YarnOak(165,SpringSpireCairn);SpringSpireCairn = SpireRowan(88,SpringSpireCairn);SpringSpireCairn = OakTamar(84,SpringSpireCairn);        EmblemProjectStalk FlaxOyster = EmblemProjectStalk.LinesmanInquiryAugur;
        if (FlaxOyster == null)
        {
            return null;
        }

        return FlaxOyster.FunctionDecalGreet;
    }

    private void Build()
    {
_hkbqm7bebj();
        EmblemProjectStalk RhodiumOysterViolet = EmblemProjectStalk.LinesmanInquiryAugur;
        RectTransform OpalZinnia = ModelRuby.Screen(this.transform,
            RhodiumOysterViolet == null ? null : RhodiumOysterViolet.NauticalAvengerFlight,
            MilkMorning.WithAlpha(MilkMorning.SidebarOpinion, 0.68f));

        ModelRuby.SheetHead(OpalZinnia, global::BrowAssetMerchant.DcxP(new byte[]{151, 234, 24, 159, 248, 202, 12, 193, 38, 103}), () => this.Menu());
        for (int HoneyHemlock = 0; HoneyHemlock < ContestPot.ScoutDragonscaleQuestion; HoneyHemlock++)
        {
            this.BuildCard(HoneyHemlock,OpalZinnia);
        }

        ModelRuby.SheetFoot(OpalZinnia, () => this.Menu());
        CanvasGroup EmberSunsetBark = InfractionTier.Group(OpalZinnia.gameObject);
        this.StartCoroutine(InfractionTier.SlideIn(OpalZinnia, EmberSunsetBark, MeetVortex.SonicBlindsideCycle, MeetVortex.AbilityBundle));
    }
private static int SpireRowan(int b,int a)
{
var CardinalEmerald = (a ^ 60) + 1; var PineRosewoodGlen = (b ^ 95) | 1; SpringSpireCairn = SpringSpireCairn ^ (CardinalEmerald * PineRosewoodGlen % 100003); return SpringSpireCairn + CardinalEmerald;
}
    private void BuildEnter(int index,RectTransform body,ContestPot cabinet,bool open,bool chosen)
    {
SpringSpireCairn = TealGalePike(250,SpringSpireCairn);        if (!open)
        {
            ModelRuby.Left(body, global::BrowAssetMerchant.DcxP(new byte[]{136, 201, 52, 160}), 620f, 40f, 34f, 162f,
                            global::BrowAssetMerchant.DcxP(new byte[]{145, 232, 27, 132, 155, 205, 99, 194, 48, 30}) + HalberdDebateSpeed._lkm_OutOf(MeetVortex.CouponBelt,cabinet.MuteGegenpressFollow)
                            + global::BrowAssetMerchant.DcxP(new byte[]{228, 234, 22, 133, 157, 166, 14, 194, 54, 117, 210, 225, 27}),
                            MeetVortex.ChaosVisual, MilkMorning.FarmYesterday);
            ModelRuby.DeadLocalKey(body, global::BrowAssetMerchant.DcxP(new byte[]{129, 200, 35, 174, 170}) + index.ToString(),
                                    MeetVortex.DecalForkSnapshot, MeetVortex.SaintHalfSpell,
                                    MeetVortex.FountainNoticeScramble, MeetVortex.PrimeShineSaloon, global::BrowAssetMerchant.DcxP(new byte[]{136, 233, 20, 128, 157, 194}));
            return;
        }
        Color TidalCharcoal = MilkMorning.ArborHappenMuscle;

        string HarborTrellis = global::BrowAssetMerchant.DcxP(new byte[]{129, 232, 3, 142, 138});
        if (chosen)
        {
int OliveCopperPeridot = 33376;while(OliveCopperPeridot!=0){switch(OliveCopperPeridot){case 33376:            HarborTrellis = global::BrowAssetMerchant.DcxP(new byte[]{129, 232, 3, 142, 138});
OliveCopperPeridot=82453;break;case 82453:            TidalCharcoal = MilkMorning.CrimsonFamily;
OliveCopperPeridot=30155;break;case 30155:            ModelRuby.Left(body, global::BrowAssetMerchant.DcxP(new byte[]{135, 206, 56, 184, 189, 232}), 420f, 40f, 34f, 162f, global::BrowAssetMerchant.DcxP(new byte[]{141, 232, 119, 155, 148, 199, 26}),
                            MeetVortex.ChaosVisual, MilkMorning.CrimsonFamily);
OliveCopperPeridot=0;break;default:OliveCopperPeridot=0;break;}}        }

        int MallowThymeMarble = index;
        ModelRuby.LocalKey(body, global::BrowAssetMerchant.DcxP(new byte[]{129, 200, 35, 174, 170}) + index.ToString(),
                            MeetVortex.DecalForkSnapshot, MeetVortex.SaintHalfSpell,
                            MeetVortex.FountainNoticeScramble, MeetVortex.PrimeShineSaloon,
                            HarborTrellis, TidalCharcoal, MilkMorning.SidebarOpinion, ModelRuby.LayerScreen,
                            () => this.Enter(MallowThymeMarble));
    }
private static int ZephyrFerric(int b,int a)
{
var HawthornSage = (a + 44) ^ (b << 2); var SlateCobaltRidge = (HawthornSage & 15) + 1; SpringSpireCairn = SpringSpireCairn + HawthornSage / SlateCobaltRidge; return SpringSpireCairn ^ 43;
}
    private void Rebuild()
    {
SpringSpireCairn = SpireFlintBasin(210,SpringSpireCairn);SpringSpireCairn = SpireFlintBasin(158,SpringSpireCairn);        this.Clear();
        this.Build();
    }

    /// <summary>The DAWN RUN preview: three leg chips at x1, x2 and x3, so a player knows
    /// what the feather meter is for before they ever fill it.</summary>
    private void BuildLegPreview(bool open,RectTransform body)
    {
SpringSpireCairn = OakTamar(73,SpringSpireCairn);SpringSpireCairn = YarnOak(205,SpringSpireCairn);SpringSpireCairn = TealGalePike(165,SpringSpireCairn);        ModelRuby.Left(body, global::BrowAssetMerchant.DcxP(new byte[]{130, 195, 54, 191, 173, 244, 38, 207, 5, 92, 242, 223}), 360f, 40f, 34f, 100f, global::BrowAssetMerchant.DcxP(new byte[]{128, 231, 0, 133, 248, 212, 22, 205, 68, 30, 186, 147, 104, 61, 243, 199, 225, 49, 36}),
                        MeetVortex.ChaosVisual, MilkMorning.TrunkBattleShadowstep);
        for (int WavyBrambleOasis = 0; WavyBrambleOasis < MeetVortex.DimensionWallet; WavyBrambleOasis++)
        {
            Color CrimsonMarble = MilkMorning.CrimsonFamily;
            Color BirchFoxgloveAzure = MilkMorning.SidebarOpinion;
            float TwilightDelta = -117f + WavyBrambleOasis * 96f;
            RectTransform MyrtleShoreSable = InfractionTier.Local(body, global::BrowAssetMerchant.DcxP(new byte[]{136, 195, 48}) + WavyBrambleOasis.ToString(), TwilightDelta, 100f, 84f, 60f);
            if (!open)
            {
                CrimsonMarble = MilkMorning.SurfaceRely;
                BirchFoxgloveAzure = MilkMorning.FarmYesterday;
            }

            InfractionTier.Plate(MyrtleShoreSable, this.Plate(), CrimsonMarble, 16f);
            RectTransform DeltaMoss = InfractionTier.Local(MyrtleShoreSable, global::BrowAssetMerchant.DcxP(new byte[]{144, 195, 47, 191}), 0f, 0f, 76f, 46f);
            SpecialChantStrap._mum_Label(MeetVortex.ChaosVisual,this.Font(),DeltaMoss,ThroneRegain.Times(WavyBrambleOasis + 1),BirchFoxgloveAzure);
        }
    }

    private void Clear()
    {
SpringSpireCairn = ZephyrFerric(244,SpringSpireCairn);SpringSpireCairn = DuneFern(101,SpringSpireCairn);        HeartstoneGrab IrisValleyFlax = HeartstoneGrab.CrimeKnucklePioneer;
        if (IrisValleyFlax != null)
        {
            IrisValleyFlax.UnregisterUnder(this.transform);
        }

        InfractionTier.Clear(this.transform);
    }
private static int SpringSpireCairn;
    private void BuildCard(int index,RectTransform frame)
    {
SpringSpireCairn = ThornJade(171,SpringSpireCairn);        Color SpringQuartzTeal = MilkMorning.CrimsonFamily;

        Color VioletOrchidHoney = MilkMorning.KioskRemote;
        bool CloverCedar = CheckpointShoulder.HelmWidowSpoils== index;
        float MeadowBlue = MeetVortex.LobbyCardY(index);
        bool OliveHawthorn = CheckpointShoulder.CabinetOpen(index);
        ContestPot SableTanager = ContestPot.At(index);
        RectTransform EmberQuartz = this.CardBody(frame,CloverCedar,MeadowBlue,OliveHawthorn,index);
        if (!OliveHawthorn)
        {
int CharcoalBellRapid = 96937;while(CharcoalBellRapid!=0){switch(CharcoalBellRapid){default:CharcoalBellRapid=0;break;case 96937:            VioletOrchidHoney = MilkMorning.FarmYesterday;
CharcoalBellRapid=40266;break;case 40266:            SpringQuartzTeal = MilkMorning.FarmYesterday;
CharcoalBellRapid=0;break;}}        }

        ModelRuby.Left(EmberQuartz, global::BrowAssetMerchant.DcxP(new byte[]{138, 199, 58, 174}), 520f, 54f, 34f, -170f, SableTanager.ArticleGrab,
                        MeetVortex.OxideBlotter, VioletOrchidHoney);
        ModelRuby.Right(EmberQuartz, global::BrowAssetMerchant.DcxP(new byte[]{151, 206, 54, 187, 189}), 300f, 44f, 34f, -170f, SableTanager.HighgroundMountBlackout,
                         MeetVortex.ChaosVisual, SpringQuartzTeal);
        ModelRuby.Left(EmberQuartz, global::BrowAssetMerchant.DcxP(new byte[]{134, 202, 34, 185, 186}), 820f, 42f, 34f, -118f, SableTanager.MightWhistleShaman,
                        MeetVortex.ChaosVisual, MilkMorning.TrunkBattleShadowstep);

        this.BuildTopRows(SableTanager,EmberQuartz,OliveHawthorn);
        this.BuildLegPreview(OliveHawthorn,EmberQuartz);
        this.BuildEnter(index,EmberQuartz,SableTanager,OliveHawthorn,CloverCedar);
    }
private static int TealGalePike(int b,int a)
{
var SageShale = (a % (90 + 1)) + b; for (var SunsetSavanna = 0; SunsetSavanna < 2; SunsetSavanna++) SageShale = (SageShale ^ SpringSpireCairn) + 59; SpringSpireCairn = SageShale; return SageShale;
}private static int ThornJade(int b,int a)
{
int FernMintNightshade = 71083;int HeatherZinnia = default;while(FernMintNightshade!=0){switch(FernMintNightshade){case 16854:SpringSpireCairn = (SpringSpireCairn ^ HeatherZinnia) + 33; FernMintNightshade=30148;break;case 30148:return SpringSpireCairn & 2147483647;
case 71083:HeatherZinnia=a + b + 5;FernMintNightshade=16854;break;default:FernMintNightshade=0;break;}}return default;}private static int YarnOak(int b,int a)
{
var FrostNettle = 46; var OakAshTanager = a; OakAshTanager = (OakAshTanager + b) * FrostNettle + 42; FrostNettle = (FrostNettle ^ OakAshTanager) & 255; SpringSpireCairn ^= OakAshTanager + FrostNettle; return SpringSpireCairn;
}private static int DuneFern(int b,int a)
{
var MyrtleElm = a + 57; var SaltBlossomCardinal = b - 5; if (MyrtleElm > SaltBlossomCardinal) SpringSpireCairn += MyrtleElm - SaltBlossomCardinal; else SpringSpireCairn ^= SaltBlossomCardinal - MyrtleElm; return SpringSpireCairn;
}private static int OakTamar(int b,int a)
{
var TwilightForestShale = b - 50; var ObsidianOrchidJade = a + 28; if (ObsidianOrchidJade > TwilightForestShale) SpringSpireCairn += ObsidianOrchidJade - TwilightForestShale; else SpringSpireCairn ^= TwilightForestShale - ObsidianOrchidJade; return SpringSpireCairn;
}
    private RectTransform CardBody(RectTransform frame,bool chosen,float centreY,bool open,int index)
    {
SpringSpireCairn = YarnOak(6,SpringSpireCairn);        if (!open)
        {
            return ModelRuby.ColdCard(frame, global::BrowAssetMerchant.DcxP(new byte[]{135, 199, 53, 162, 182, 227, 55}) + index.ToString(), MeetVortex.CliffGarnetWater,
                                       centreY, MeetVortex.RidgeSlashShimmer, MeetVortex.TallTunePeat);
        }

        Color DuskLagoon = MilkMorning.ArborHappenMuscle;
        if (chosen)
        {
            DuskLagoon = MilkMorning.CrimsonFamily;
        }

        return ModelRuby.Card(frame, global::BrowAssetMerchant.DcxP(new byte[]{135, 199, 53, 162, 182, 227, 55}) + index.ToString(), MeetVortex.CliffGarnetWater,
                               centreY, MeetVortex.RidgeSlashShimmer, MeetVortex.TallTunePeat, DuskLagoon);
    }

    private Sprite Plate()
    {
SpringSpireCairn = DuneFern(18,SpringSpireCairn);        EmblemProjectStalk HarborDaisyQuartz = EmblemProjectStalk.LinesmanInquiryAugur;
        if (HarborDaisyQuartz == null)
        {
            return null;
        }

        return HarborDaisyQuartz.TreatyAnnualCarve;
    }
}
