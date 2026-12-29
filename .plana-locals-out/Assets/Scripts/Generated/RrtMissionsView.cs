using TMPro;
using UnityEngine;

/// <summary>
/// The day's tasks. Three of them, generated from the date and checked completable
/// inside a normal session before they are ever shown.
///
/// A row that is not finished shows how far along it is; a row that is finished offers
/// its reward; a row already claimed becomes a read-out instead of a key that would do
/// nothing. Claiming pays credits and lights a route node, which is what ties the daily
/// loop to the progression the hub draws.
/// </summary>
public sealed class CisternJitterChant : MonoBehaviour
{

    private void ClaimTask(int index)
    {
SpringVermilion = AnvilLumen(65,SpringVermilion);SpringVermilion = AnvilLumen(138,SpringVermilion);        if (CheckpointShoulder.MissionClaimed(index))
        {
            return;
        }

        InventoryKilt SpruceGraniteHemlock = this.QuartzSalt[index];
        if (CheckpointShoulder.MissionProgress(index) < SpruceGraniteHemlock.DemonAccess)
        {
            return;
        }

        CheckpointShoulder.ClaimMission(index);
        CheckpointShoulder.SetCredits(CheckpointShoulder.BerryStingFact+ SpruceGraniteHemlock.CollarVote);
        CheckpointShoulder.LightNode();
        this.Rebuild();
    }
private static int LagoonLime(int b,int a)
{
var WillowRhodium = unchecked(a * a + b * 34); var FoxgloveForestRapid = unchecked(WillowRhodium ^ (WillowRhodium >> 4) ^ 43); SpringVermilion = SpringVermilion + FoxgloveForestRapid; return SpringVermilion;
}
    private void Build()
    {
_nppyksurup();        CheckpointShoulder.EnsureReady();
        this.QuartzSalt = DamageRamPlan.ForDay(CheckpointShoulder.SpitWarhammer);
        EmblemProjectStalk TealCrimsonHemlock = EmblemProjectStalk.LinesmanInquiryAugur;
        RectTransform ShoreWavyIvory = ModelRuby.Screen(this.transform,
            TealCrimsonHemlock == null ? null : TealCrimsonHemlock.NauticalAvengerFlight,
            MilkMorning.WithAlpha(MilkMorning.SidebarOpinion, 0.68f));

        ModelRuby.SheetHead(ShoreWavyIvory, global::BrowAssetMerchant.DcxP(new byte[]{128, 231, 30, 135, 129, 166, 23, 194, 55, 117, 196}), () => this.Menu());
        RectTransform FrostAspenCardinal = InfractionTier.At(ShoreWavyIvory, global::BrowAssetMerchant.DcxP(new byte[]{138, 201, 35, 174}), MeetVortex.CliffGarnetWater, 330f, 960f, 56f);
        SpecialChantStrap._mum_Label(MeetVortex.InterstitialMixture,this.Font(),FrostAspenCardinal,global::BrowAssetMerchant.DcxP(new byte[]{133, 134, 25, 142, 143, 166, 16, 198, 48, 30, 214, 225, 26, 71, 133, 206, 247, 86, 54, 47, 184, 18, 98, 164, 106}),                    MilkMorning.TrunkBattleShadowstep);

        if (this.AllClaimed())
        {
            ModelRuby.EmptyState(ShoreWavyIvory, global::BrowAssetMerchant.DcxP(new byte[]{133, 202, 59, 143, 183, 232, 38}), MeetVortex.CliffGarnetWater, 560f,
                                  MeetVortex.CatalogEruption, 240f,
                                  global::BrowAssetMerchant.DcxP(new byte[]{133, 234, 27, 235, 140, 199, 16, 200, 55, 30, 211, 252, 6, 75}), global::BrowAssetMerchant.DcxP(new byte[]{138, 227, 0, 235, 140, 199, 16, 200, 55, 30, 214, 231, 104, 74, 146, 220, 234}));
            this.BuildSummary(880f,ShoreWavyIvory);
            ModelRuby.SheetFoot(ShoreWavyIvory, () => this.Menu());
            return;
        }

        for (int RhodiumMallow = 0; RhodiumMallow < this.QuartzSalt.Length; RhodiumMallow++)
        {
            this.BuildRow(520f + RhodiumMallow * 300f,RhodiumMallow,ShoreWavyIvory);
        }

        this.BuildSummary(1500f,ShoreWavyIvory);
        ModelRuby.SheetFoot(ShoreWavyIvory, () => this.Menu());
        CanvasGroup PalmCloveVermilion = InfractionTier.Group(ShoreWavyIvory.gameObject);
        this.StartCoroutine(InfractionTier.SlideIn(ShoreWavyIvory, PalmCloveVermilion, MeetVortex.SonicBlindsideCycle, MeetVortex.AbilityBundle));
    }
    private InventoryKilt[] QuartzSalt;

    private void Clear()
    {
SpringVermilion = QuillLarch(170,SpringVermilion);        HeartstoneGrab DewAspenIris = HeartstoneGrab.CrimeKnucklePioneer;
        if (DewAspenIris != null)
        {
            DewAspenIris.UnregisterUnder(this.transform);
        }

        InfractionTier.Clear(this.transform);
    }

    private void Rebuild()
    {
SpringVermilion = AnvilLumen(46,SpringVermilion);        this.Clear();
        this.Build();
    }

    private void BuildRow(float centreY,int index,RectTransform frame)
    {
SpringVermilion = QuillLarch(35,SpringVermilion);SpringVermilion = LagoonLime(80,SpringVermilion);SpringVermilion = HollowYarnFlint(201,SpringVermilion);        InventoryKilt PrairieSpruce = this.QuartzSalt[index];
        int ThymeClover = CheckpointShoulder.MissionProgress(index);
        bool FrostMarigold = CheckpointShoulder.MissionClaimed(index);
        if (ThymeClover > PrairieSpruce.DemonAccess)
        {
            ThymeClover = PrairieSpruce.DemonAccess;
        }
        Color HollySpring = MilkMorning.RelateShotgun;

        bool ThicketSpruce = ThymeClover >= PrairieSpruce.DemonAccess;
        if (ThicketSpruce)
        {
            HollySpring = MilkMorning.SomebodyIdleCroft;
        }

        RectTransform RavineJade = ModelRuby.Card(frame, global::BrowAssetMerchant.DcxP(new byte[]{144, 199, 36, 160}) + index.ToString(), MeetVortex.CliffGarnetWater,
                                             centreY, MeetVortex.CatalogEruption, 260f, HollySpring);
        ModelRuby.Left(RavineJade, global::BrowAssetMerchant.DcxP(new byte[]{144, 207, 35, 167, 189}), 560f, 50f, 34f, -78f, PrairieSpruce.DocumentKingslayerRetire,
                        MeetVortex.OxideBlotter, MilkMorning.KioskRemote);
        ModelRuby.Right(RavineJade, global::BrowAssetMerchant.DcxP(new byte[]{150, 195, 32, 170, 170, 226}), 280f, 46f, 34f, -78f,
                         ThroneRegain.Credits(PrairieSpruce.CollarVote), MeetVortex.InterstitialMixture, MilkMorning.CrimsonFamily);
        ModelRuby.Left(RavineJade, global::BrowAssetMerchant.DcxP(new byte[]{138, 201, 35, 174}), 560f, 40f, 34f, -22f, PrairieSpruce.OftenKioskRain,
                        MeetVortex.ChaosVisual, MilkMorning.TrunkBattleShadowstep);
        ModelRuby.Right(RavineJade, global::BrowAssetMerchant.DcxP(new byte[]{135, 201, 34, 165, 172}), 280f, 40f, 34f, -22f,
                         HalberdDebateSpeed._lkm_OutOf(PrairieSpruce.DemonAccess,ThymeClover),
                         MeetVortex.ChaosVisual, MilkMorning.DecideSauce);
        UnityEngine.UI.Image FoxglovePeridot = ModelRuby.LocalMeter(RavineJade, global::BrowAssetMerchant.DcxP(new byte[]{134, 199, 37}), -150f, 40f, 600f, 28f,
                                                          ThicketSpruce ? MilkMorning.SomebodyIdleCroft: MilkMorning.RelateShotgun);

        float MarigoldDuskOnyx = (float)ThymeClover / (float)PrairieSpruce.DemonAccess;
        InfractionTier.SetMeter(FoxglovePeridot, MarigoldDuskOnyx);

        if (FrostMarigold)
        {
            ModelRuby.DeadLocalKey(RavineJade, global::BrowAssetMerchant.DcxP(new byte[]{135, 202, 54, 162, 181}) + index.ToString(), 318f, 40f, 250f, 92f, global::BrowAssetMerchant.DcxP(new byte[]{135, 234, 22, 130, 149, 195, 7}));
            return;
        }

        if (!ThicketSpruce)
        {
            ModelRuby.DeadLocalKey(RavineJade, global::BrowAssetMerchant.DcxP(new byte[]{135, 202, 54, 162, 181}) + index.ToString(), 318f, 40f, 250f, 92f, global::BrowAssetMerchant.DcxP(new byte[]{141, 232, 119, 155, 148, 199, 26}));
            return;
        }

        int RapidJay = index;
        ModelRuby.LocalKey(RavineJade, global::BrowAssetMerchant.DcxP(new byte[]{135, 202, 54, 162, 181}) + index.ToString(), 318f, 40f, 250f, 92f, global::BrowAssetMerchant.DcxP(new byte[]{135, 234, 22, 130, 149}),
                            MilkMorning.CrimsonFamily, MilkMorning.SidebarOpinion, ModelRuby.LayerScreen,
                            () => this.ClaimTask(RapidJay));
    }

    private void BuildSummary(float centreY,RectTransform frame)
    {
SpringVermilion = LagoonLime(164,SpringVermilion);        RectTransform SunsetDawn = ModelRuby.Card(frame, global::BrowAssetMerchant.DcxP(new byte[]{151, 211, 58, 166, 185, 244, 58}), MeetVortex.CliffGarnetWater, centreY,
                                             MeetVortex.CatalogEruption, 200f, MilkMorning.CrimsonFamily);
        ModelRuby.Left(SunsetDawn, global::BrowAssetMerchant.DcxP(new byte[]{135, 212, 50, 175, 177, 242, 15, 226, 6, 91, 251}), 520f, 44f, 34f, -34f, global::BrowAssetMerchant.DcxP(new byte[]{135, 244, 18, 143, 145, 210, 16, 163, 45, 112, 183, 251, 9, 64, 151}),
                        MeetVortex.InterstitialMixture, MilkMorning.TrunkBattleShadowstep);
        ModelRuby.Right(SunsetDawn, global::BrowAssetMerchant.DcxP(new byte[]{135, 212, 50, 175, 177, 242, 21, 226, 8, 75, 242}), 300f, 44f, 34f, -34f,
                         ThroneRegain.Credits(CheckpointShoulder.BerryStingFact), MeetVortex.InterstitialMixture, MilkMorning.CrimsonFamily);
        ModelRuby.Left(SunsetDawn, global::BrowAssetMerchant.DcxP(new byte[]{138, 201, 51, 174, 148, 231, 33, 230, 8}), 520f, 44f, 34f, 34f, global::BrowAssetMerchant.DcxP(new byte[]{136, 231, 25, 142, 248, 203, 2, 209, 47, 123, 197, 224, 104, 66, 154, 223}),
                        MeetVortex.InterstitialMixture, MilkMorning.TrunkBattleShadowstep);
        ModelRuby.Right(SunsetDawn, global::BrowAssetMerchant.DcxP(new byte[]{138, 201, 51, 174, 142, 231, 47, 246, 1}), 300f, 44f, 34f, 34f,
                         HalberdDebateSpeed._lkm_OutOf(MeetVortex.CouponBelt,CheckpointShoulder.BlockMute),
                         MeetVortex.InterstitialMixture, MilkMorning.RelateShotgun);
    }

    private TMP_FontAsset Font()
    {
SpringVermilion = HollowYarnFlint(216,SpringVermilion);        EmblemProjectStalk BasaltSpring = EmblemProjectStalk.LinesmanInquiryAugur;
        if (BasaltSpring == null)
        {
            return null;
        }

        return BasaltSpring.FunctionDecalGreet;
    }
private static int QuillLarch(int b,int a)
{
var TidalRosewood = a; if ((b & 28) != 0) TidalRosewood = (TidalRosewood + 11) ^ SpringVermilion; else TidalRosewood = (TidalRosewood - 11) ^ b; SpringVermilion = TidalRosewood; return TidalRosewood + 28;
}
    private void OnEnable()
    {
SpringVermilion = LagoonLime(79,SpringVermilion);        this.Rebuild();
    }

    private bool AllClaimed()
    {
SpringVermilion = LagoonLime(20,SpringVermilion);        for (int MossAshClay = 0; MossAshClay < this.QuartzSalt.Length; MossAshClay++)
        {
            if (!CheckpointShoulder.MissionClaimed(MossAshClay))
            {
                return false;
            }
        }

        return true;
    }
private static int SpringVermilion;
    private void Menu()
    {
SpringVermilion = QuillLarch(194,SpringVermilion);SpringVermilion = AnvilLumen(14,SpringVermilion);SpringVermilion = QuillLarch(10,SpringVermilion);        SagaGrandRipple OnyxTopaz = SagaGrandRipple.SundialUnitLockstep;
        if (OnyxTopaz == null)
        {
            return;
        }

        OnyxTopaz.OpenMenu();
    }
private void _nppyksurup()
{
    SpringVermilion = AnvilLumen(158,SpringVermilion);
    SpringVermilion = AnvilLumen(8,SpringVermilion);
    SpringVermilion = QuillLarch(95,SpringVermilion);
}private static int HollowYarnFlint(int b,int a)
{
var ShoreStoneThicket = b | 56; var RhodiumTrellisLilac = ~a ^ 18; SpringVermilion = (SpringVermilion + RhodiumTrellisLilac) ^ ShoreStoneThicket; return SpringVermilion - RhodiumTrellisLilac;
}private static int AnvilLumen(int b,int a)
{
var BasaltAshIvy = a; switch (b % 5) { case 3: BasaltAshIvy &= 3; break; default: BasaltAshIvy -= 24; break; case 2: BasaltAshIvy |= b; break; case 1: BasaltAshIvy ^= 24; break; case 0: BasaltAshIvy += 3; break; } SpringVermilion ^= BasaltAshIvy; return SpringVermilion + BasaltAshIvy;
}}
