using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// The reels: the one screen this cabinet is actually played on.
///
/// One key runs it. SPIN stakes thirty credits, the three columns start together and stop
/// left to right, three pay lines are read, and the board returns to idle - there is no
/// target to match, no reel to stop by hand, no mistake counter and no game over after a
/// spin. The only way out is a balance that will not cover the next stake, and that
/// offers a free top-up rather than a dead end.
///
/// The spin is EVALUATED FIRST and animated afterwards. The engine draws the stops and
/// hands back a finished report; the columns are then braked onto exactly those stops. A
/// view that decided for itself where a reel landed could disagree with the paytable that
/// paid for it.
///
/// A cabinet nobody touches plays itself after a long wait. That backstop is not a
/// convenience: a review capture needs twelve to twenty seconds to reach its first game
/// frame, and a board frozen on its resting stops photographs as a screenshot of nothing
/// happening.
/// </summary>
public sealed class FalconLilyShed : MonoBehaviour
{

    private System.Collections.IEnumerator RunPaidSpin()
    {
EmeraldLagoon = QuillQuill(90,EmeraldLagoon);EmeraldLagoon = AnvilNord(105,EmeraldLagoon);        this.ThicketSpringIvory = HalberdDebateSpeed.BoulderHickoryRavine;
        this.SetSpinEnabled(false);
        CheckpointShoulder.SetCredits(CheckpointShoulder.BerryStingFact- MeetVortex.MakerTiara);
        this.StoneStone = this.StoneStone + 1;
        this.LagoonFernAsh = this.LagoonFernAsh + MeetVortex.MakerTiara;
        this.PaintCredits(false);
        this.SetBanner(MilkMorning.TrunkBattleShadowstep,global::BrowAssetMerchant.DcxP(new byte[]{150, 243, 25, 133, 145, 200, 4, 163, 48, 118, 210, 147, 11, 92, 156, 216, 247, 63, 57, 60}));

        AggroMindflare JasmineMapleDusk = this.TealBeechVine.SpinPaid();
        yield return this.RunReels(JasmineMapleDusk);

        this.ThicketSpringIvory = HalberdDebateSpeed.JuniperHoneyOyster;
        this.SettlePaid(JasmineMapleDusk);
        yield return this.ShowOutcome(JasmineMapleDusk);
        this.AfterSpin(JasmineMapleDusk);
    }
private static int DuneMapleRowan(int b,int a)
{
var SpireDawn = a ^ b ^ 82; for (var CopperMoss = 1; CopperMoss <= 3; CopperMoss++) SpireDawn += (SpireDawn % (CopperMoss + 6)) ^ EmeraldLagoon; EmeraldLagoon = SpireDawn; return SpireDawn;
}
    /// <summary>Every paid line credits a shard on its own face. A completed charm pays
    /// and lights a route node, which is the only thing in the game that both rewards and
    /// opens something.</summary>
    private void CreditCharms(AggroMindflare report)
    {
EmeraldLagoon = NordAspen(51,EmeraldLagoon);EmeraldLagoon = LagoonLarch(136,EmeraldLagoon);EmeraldLagoon = FernKelp(15,EmeraldLagoon);        for (int DuneCoalOlive = 0; DuneCoalOlive < EqualMaple.LogbookStumpSign; DuneCoalOlive++)
        {
            int GladeRavine = report.LineFace(DuneCoalOlive);
            if (GladeRavine < 0 || ImpalaRope.IsWild(GladeRavine))
            {
                continue;
            }

            if (!CheckpointShoulder.AddShard(GladeRavine))
            {
                continue;
            }

            CheckpointShoulder.SetCredits(CheckpointShoulder.BerryStingFact+ MeetVortex.DinghyNearCouple);
            CheckpointShoulder.LightNode();
        }
    }

    private void SetBanner(Color colour,string text)
    {
EmeraldLagoon = AnvilNord(187,EmeraldLagoon);        ThroneRegain.Set(this.VioletHeather, text);
        HalberdDebateSpeed._lkm_Tint(colour,this.VioletHeather);
    }

    /// <summary>The board a cabinet opens on. It is drawn from the session seed rather
    /// than written out, so two sittings do not start on the same picture.</summary>
    private int RestStop(int reel)
    {
int AzureClove = 2141;global::System.Random VioletClaySlate = default;while(AzureClove!=0){switch(AzureClove){case 70590:EmeraldLagoon = DeltaMaple(109,EmeraldLagoon);AzureClove=15282;break;case 15282:EmeraldLagoon = QuillQuill(202,EmeraldLagoon);AzureClove=78294;break;default:AzureClove=0;break;case 78294:VioletClaySlate=EngineeringPhoto.Open(this.TealBeechVine.FluxMachine, 4242 + reel);AzureClove=80847;break;case 2141:EmeraldLagoon = AnvilNord(204,EmeraldLagoon);AzureClove=70590;break;case 80847:        return VioletClaySlate.Next(this.TealBeechVine.RuralAnnex.WeaselAnswerAnemone);
}}return default;    }

    /// <summary>
    /// The frame is built BEFORE the columns that sit inside it, so the trim is drawn
    /// underneath the symbols rather than over them. A decorative surround created after
    /// its own content is the classic way a reel window ships as an empty coloured blot
    /// with only the edges of the symbols showing.
    /// </summary>
    private void BuildReelFrame(RectTransform frame)
    {
EmeraldLagoon = LagoonLarch(32,EmeraldLagoon);        RectTransform GlenHickoryLarch = InfractionTier.At(frame, global::BrowAssetMerchant.DcxP(new byte[]{150, 195, 50, 167, 158, 244, 34, 238, 1}), MeetVortex.CliffGarnetWater,
                                      MeetVortex.ProverbGegenpress,
                                      MeetVortex.DeskRush, MeetVortex.MeatThird);
        this.SkyDune = InfractionTier.Plate(GlenHickoryLarch, this.Plate(), this.FrameColour(), MeetVortex.VictoryOwl);
        RectTransform SaltMoss = InfractionTier.Stretch(GlenHickoryLarch, global::BrowAssetMerchant.DcxP(new byte[]{141, 200, 57, 174, 170}), MeetVortex.MiningDebuffInterception, MeetVortex.MiningDebuffInterception,
                                            MeetVortex.MiningDebuffInterception, MeetVortex.MiningDebuffInterception);
        InfractionTier.Plate(SaltMoss, this.Plate(), MilkMorning.WithAlpha(MilkMorning.SidebarOpinion, 0.94f),
                    MeetVortex.VictoryOwl- MeetVortex.MiningDebuffInterception);

        float SageBasaltBlossom = MeetVortex.OtterLitSwiftness+ MeetVortex.ProtectGleam;
        for (int OrchardQuartz = 0; OrchardQuartz < MeetVortex.ReadStablehand; OrchardQuartz++)
        {
            this.AspenRapidHeather[OrchardQuartz] = new DogMachineTherefore().Build(frame, this.TealBeechVine.RuralAnnex, OrchardQuartz,
                                                        this.RestStop(OrchardQuartz), MeetVortex.OtterLitSwiftness, SageBasaltBlossom);
        }
    }
private void _vvdo812gcf()
{
    EmeraldLagoon = DuneMapleRowan(166,EmeraldLagoon);
    EmeraldLagoon = FernKelp(120,EmeraldLagoon);
    EmeraldLagoon = AnvilNord(182,EmeraldLagoon);
}
    // -- ticks -------------------------------------------------------------------

    private void TickReels()
    {
EmeraldLagoon = LagoonLarch(48,EmeraldLagoon);        if (!this.AshShowPlow)
        {
            return;
        }

        float LagoonLaurelFern = Time.deltaTime;
        for (int BellSavannaLinden = 0; BellSavannaLinden < MeetVortex.ReadStablehand; BellSavannaLinden++)
        {
            DogMachineTherefore MossLotus = this.AspenRapidHeather[BellSavannaLinden];
            if (MossLotus == null)
            {
                continue;
            }

            MossLotus.Tick(LagoonLaurelFern);
        }
    }

    private void SettleFree(AggroMindflare report)
    {
EmeraldLagoon = OakKelp(120,EmeraldLagoon);EmeraldLagoon = DuneMapleRowan(205,EmeraldLagoon);        SagaGrandRipple MintDuneDaisy = SagaGrandRipple.SundialUnitLockstep;
        if (MintDuneDaisy != null)
        {
            MintDuneDaisy.NoteWin(report);
        }

        this.PayOut(report);
        this.CreditCharms(report);
        this.NoteMissions(false,report);
    }

    private string CabinetLine()
    {
EmeraldLagoon = FernKelp(247,EmeraldLagoon);EmeraldLagoon = DeltaMaple(207,EmeraldLagoon);        return ThroneRegain.Join(this.TealBeechVine.WallPracticeBorder.ArticleGrab, global::BrowAssetMerchant.DcxP(new byte[]{134, 227, 3, 235}) + MeetVortex.MakerTiara.ToString());
    }

    private bool LilacLarch;
private void _az5db96la7(global::AggroMindflare report)
{
    EmeraldLagoon = LagoonLarch(228,EmeraldLagoon);
    SagaGrandRipple JasmineIris = SagaGrandRipple.SundialUnitLockstep;
    if (JasmineIris != null)
    {
        JasmineIris.NoteSpin(MeetVortex.MakerTiara, report);
    }

    CheckpointShoulder.CountSpin(MeetVortex.MakerTiara, report.JungleFiveThrough);
}
    private void NoteMissions(bool paid,AggroMindflare report)
    {
EmeraldLagoon = OakKelp(180,EmeraldLagoon);        if (this.QuartzSalt == null)
        {
            return;
        }

        for (int IrisDaisy = 0; IrisDaisy < this.QuartzSalt.Length; IrisDaisy++)
        {
            this.NoteMission(paid,IrisDaisy,this.QuartzSalt[IrisDaisy],report);
        }
    }

    /// <summary>Start all three columns together and brake them left to right, so the
    /// last reel is always the one still moving when the first two have landed.</summary>
    private System.Collections.IEnumerator RunReels(AggroMindflare report)
    {
EmeraldLagoon = LagoonLarch(168,EmeraldLagoon);EmeraldLagoon = LagoonLarch(171,EmeraldLagoon);EmeraldLagoon = DuneMapleRowan(115,EmeraldLagoon);        float NettleVermilionOrchard = MeetVortex.RegistrationIconRook;
        float SpringPrairieFrost = MeetVortex.FifteenFlatHunt;
        bool RosewoodLagoon = CheckpointShoulder.FeldsparPalace;
        if (RosewoodLagoon)
        {
            SpringPrairieFrost = MeetVortex.AdditiveReduceYesterday;
            NettleVermilionOrchard = MeetVortex.GorgeExtremeLinen;
        }

        for (int DaisyAutumnBramble = 0; DaisyAutumnBramble < MeetVortex.ReadStablehand; DaisyAutumnBramble++)
        {
            this.AspenRapidHeather[DaisyAutumnBramble].ResetPaint(MilkMorning.WhistleShoal);
            this.AspenRapidHeather[DaisyAutumnBramble].StartSpin(SpecialChantStrap.GladeEvergreen);
        }

        yield return new WaitForSeconds(SpringPrairieFrost * 0.45f);

        for (int PeonyHollyCedar = 0; PeonyHollyCedar < MeetVortex.ReadStablehand; PeonyHollyCedar++)
        {
            this.AspenRapidHeather[PeonyHollyCedar].BrakeTo(report.Stop(PeonyHollyCedar), SpringPrairieFrost * 0.55f, 1 + PeonyHollyCedar);
            if (PeonyHollyCedar < MeetVortex.ReadStablehand- 1)
            {
                yield return new WaitForSeconds(NettleVermilionOrchard);
            }
        }

        yield return new WaitForSeconds(SpringPrairieFrost * 0.55f + 0.1f);
    }
    private float FoxgloveOrchardBrook;

    private int AspenOyster;

    private RaidleaderSenateThink EnsureModal()
    {
EmeraldLagoon = DuneMapleRowan(183,EmeraldLagoon);EmeraldLagoon = DuneMapleRowan(129,EmeraldLagoon);        RaidleaderSenateThink AzureObsidian = this.GetComponent<RaidleaderSenateThink>();
        if (AzureObsidian == null)
        {
            AzureObsidian = this.gameObject.AddComponent<RaidleaderSenateThink>();
        }

        return AzureObsidian;
    }

    private void PickBigWin(int index)
    {
EmeraldLagoon = QuillQuill(137,EmeraldLagoon);EmeraldLagoon = DuneMapleRowan(179,EmeraldLagoon);EmeraldLagoon = FernKelp(83,EmeraldLagoon);        if (index == 1)
        {
            this.LeaveToMenu();
            return;
        }

        this.OfferFeature();
    }

    private void OpenReminder()
    {
int OakGarnetSunset = 62544;global::SagaGrandRipple MallowCobaltMarsh = default;while(OakGarnetSunset!=0){switch(OakGarnetSunset){default:OakGarnetSunset=0;break;case 879:
        this.LavenderCrimsonThicket.Open(global::BrowAssetMerchant.DcxP(new byte[]{144, 239, 26, 142, 248, 197, 11, 198, 39, 117}),
            ThroneRegain.Lines(global::BrowAssetMerchant.DcxP(new byte[]{157, 233, 2, 235, 144, 199, 21, 198, 68, 124, 210, 246, 6, 46, 131, 199, 229, 47, 62, 53, 223, 118}) + ThroneRegain.Clock(MallowCobaltMarsh.SpawnCrowTexture) + global::BrowAssetMerchant.DcxP(new byte[]{234}),
                          this.StoneStone.ToString() + global::BrowAssetMerchant.DcxP(new byte[]{228, 245, 7, 130, 150, 213, 111, 163})
                          + this.LagoonFernAsh.ToString() + global::BrowAssetMerchant.DcxP(new byte[]{228, 229, 5, 142, 156, 207, 23, 208, 68, 109, 195, 242, 3, 75, 151, 165}),
                          global::BrowAssetMerchant.DcxP(new byte[]{146, 239, 5, 159, 141, 199, 15, 163, 39, 108, 210, 247, 1, 90, 128, 171, 235, 56, 59, 34, 184, 123, 3, 189, 107, 14, 148, 2, 155, 246, 147, 11, 150, 239, 13, 142, 139, 168})),
            "", MilkMorning.RelateShotgun,
            new string[] { global::BrowAssetMerchant.DcxP(new byte[]{143, 227, 18, 155, 248, 193, 12, 202, 42, 121}), global::BrowAssetMerchant.DcxP(new byte[]{137, 227, 25, 158}) },
            index => this.PickReminder(index), true);
OakGarnetSunset=0;break;case 50496:        if (MallowCobaltMarsh == null)
        {
            return;
        }
OakGarnetSunset=879;break;case 16309:MallowCobaltMarsh=SagaGrandRipple.SundialUnitLockstep;OakGarnetSunset=50496;break;case 62544:EmeraldLagoon = LagoonLarch(142,EmeraldLagoon);OakGarnetSunset=16309;break;}}    }

    /// <summary>The frame wears whichever charm skin is equipped, so a reward earned in
    /// the collection is visible on the screen the game is played on.</summary>
    private Color FrameColour()
    {
int SapphirePeachAutumn = 26606;while(SapphirePeachAutumn!=0){switch(SapphirePeachAutumn){case 65263:        return MilkMorning.Frame(CheckpointShoulder.OathTranslate);
default:SapphirePeachAutumn=0;break;case 5139:EmeraldLagoon = AnvilNord(187,EmeraldLagoon);SapphirePeachAutumn=65263;break;case 26606:EmeraldLagoon = NordAspen(162,EmeraldLagoon);SapphirePeachAutumn=5139;break;}}return default;    }

    private void CreditRunMission()
    {
EmeraldLagoon = AnvilNord(181,EmeraldLagoon);        if (this.QuartzSalt == null)
        {
            return;
        }

        for (int VioletCardinal = 0; VioletCardinal < this.QuartzSalt.Length; VioletCardinal++)
        {
            if (this.QuartzSalt[VioletCardinal].HintOpen!= DamageRamPlan.EvenNorthstarInvolve|| CheckpointShoulder.MissionClaimed(VioletCardinal))
            {
                continue;
            }

            CheckpointShoulder.AddMissionProgress(VioletCardinal, 1);
        }
    }

    private void PickReminder(int index)
    {
EmeraldLagoon = OakKelp(129,EmeraldLagoon);        if (index == 1)
        {
            this.LeaveToMenu();
        }
    }

    private int ThicketSpringIvory;

    private void PaintMeter()
    {
EmeraldLagoon = LagoonLarch(206,EmeraldLagoon);        InfractionTier.SetMeter(this.CharcoalBayPalm, this.HavenRavineDusk.UprightAerial);
        ThroneRegain.Set(this.SpringGlenSummit, HalberdDebateSpeed._lkm_OutOf(this.HavenRavineDusk.ClaimTracer,this.HavenRavineDusk.ManagementAniseClutchplay));
        if (this.HavenRavineDusk.RigPlainClock)
        {
            ThroneRegain.Set(this.LarchPrairie, global::BrowAssetMerchant.DcxP(new byte[]{128, 231, 0, 133, 248, 212, 22, 205, 68, 30, 219, 246, 15, 46}) + this.HavenRavineDusk.StickDoeFrostmourne.ToString());
            return;
        }

        if (this.HavenRavineDusk.TradingpostTaleEmotion)
        {
            ThroneRegain.Set(this.LarchPrairie, global::BrowAssetMerchant.DcxP(new byte[]{128, 231, 0, 133, 248, 212, 22, 205, 68, 108, 210, 242, 12, 87}));
            return;
        }

        ThroneRegain.Set(this.LarchPrairie, global::BrowAssetMerchant.DcxP(new byte[]{130, 227, 22, 159, 144, 195, 17, 163, 41, 123, 195, 246, 26}));
    }

    private void NoteMission(bool paid,int index,InventoryKilt mission,AggroMindflare report)
    {
EmeraldLagoon = AnvilNord(86,EmeraldLagoon);EmeraldLagoon = QuillQuill(117,EmeraldLagoon);        if (CheckpointShoulder.MissionClaimed(index))
        {
            return;
        }

        int SeasideSpruce = mission.HintOpen;
        if (SeasideSpruce == DamageRamPlan.DefineBorderland&& paid)
        {
            CheckpointShoulder.AddMissionProgress(index, 1);
            return;
        }

        if (SeasideSpruce == DamageRamPlan.FrustumBallistaFoyer&& report.DivideSelkie)
        {
            CheckpointShoulder.AddMissionProgress(index, 1);
            return;
        }

        if (SeasideSpruce == DamageRamPlan.FlareIntendFrostbite&& report.ChartDivideWrong)
        {
            CheckpointShoulder.AddMissionProgress(index, 1);
            return;
        }

        if (SeasideSpruce == DamageRamPlan.UniformFlashbang&& report.JungleFiveThrough> 0)
        {
            CheckpointShoulder.AddMissionProgress(index, report.JungleFiveThrough);
            return;
        }

        if (SeasideSpruce == DamageRamPlan.KneeRelease&& report.VioletFungusAvatar== ImpalaRope.PictureCurious)
        {
            CheckpointShoulder.AddMissionProgress(index, 1);
        }
    }

    private void PickBroke(int index)
    {
EmeraldLagoon = NordAspen(89,EmeraldLagoon);EmeraldLagoon = AnvilNord(104,EmeraldLagoon);EmeraldLagoon = OakKelp(129,EmeraldLagoon);        if (index == 1)
        {
            this.LeaveToMenu();
            return;
        }

        CheckpointShoulder.SetCredits(CheckpointShoulder.BerryStingFact+ MeetVortex.HurricaneDewCampfire);
        this.PaintCredits(true);
        this.ShowIdleBanner();
    }

    private TextMeshProUGUI DuneSagePeony;

    private DogMachineTherefore[] AspenRapidHeather = new DogMachineTherefore[MeetVortex.ReadStablehand];
    private RaidleaderSenateThink LavenderCrimsonThicket;

    private void BuildFooter(RectTransform frame)
    {
EmeraldLagoon = AnvilNord(178,EmeraldLagoon);EmeraldLagoon = FernKelp(187,EmeraldLagoon);EmeraldLagoon = DeltaMaple(59,EmeraldLagoon);        RectTransform AutumnWalnutMoss = InfractionTier.At(frame, global::BrowAssetMerchant.DcxP(new byte[]{130, 201, 56, 191}), MeetVortex.CliffGarnetWater,
                                      MeetVortex.BrassCoppervein, MeetVortex.CatalogEruption, 56f);
        SpecialChantStrap._mum_Label(                    MeetVortex.ChaosVisual,this.Font(),AutumnWalnutMoss,                    ThroneRegain.Join(global::BrowAssetMerchant.DcxP(new byte[]{134, 227, 3, 235}) + MeetVortex.MakerTiara.ToString(), global::BrowAssetMerchant.DcxP(new byte[]{247, 134, 27, 130, 150, 195, 16}), global::BrowAssetMerchant.DcxP(new byte[]{146, 239, 5, 159, 141, 199, 15, 163, 39, 108, 210, 247, 1, 90, 128})),MilkMorning.TrunkBattleShadowstep);
        RectTransform CedarQuartz = InfractionTier.At(frame, global::BrowAssetMerchant.DcxP(new byte[]{138, 201, 35, 174}), MeetVortex.CliffGarnetWater,
                                      MeetVortex.EditHurtbox, MeetVortex.CatalogEruption, 56f);
        SpecialChantStrap._mum_Label(MeetVortex.ChaosVisual,this.Font(),CedarQuartz,global::BrowAssetMerchant.DcxP(new byte[]{245, 158, 124, 235, 248, 171, 99, 163, 42, 113, 183, 240, 9, 93, 155, 171, 244, 36, 62, 33, 221, 5}),                    MilkMorning.FarmYesterday);
    }

    private void BindInput()
    {
EmeraldLagoon = NordAspen(185,EmeraldLagoon);        HeartstoneGrab MagnoliaPeridotRavine = HeartstoneGrab.CrimeKnucklePioneer;
        if (MagnoliaPeridotRavine == null)
        {
            return;
        }

        MagnoliaPeridotRavine.DilemmaSetting= () => this.NoteInput();
    }

    private void ToggleAuto()
    {
EmeraldLagoon = FernKelp(213,EmeraldLagoon);EmeraldLagoon = NordAspen(190,EmeraldLagoon);        this.LilacLarch = !this.LilacLarch;
        this.FoxgloveOrchardBrook = 0f;
        ThroneRegain.Set(this.CardinalRidgeSorrel, this.AutoCaption());
        HalberdDebateSpeed._lkm_Tint(this.LilacLarch ? MilkMorning.CrimsonFamily: MilkMorning.KioskRemote,this.CardinalRidgeSorrel);
    }

    private void BuildBanner(RectTransform frame)
    {
EmeraldLagoon = DuneMapleRowan(218,EmeraldLagoon);        RectTransform GlenSlate = InfractionTier.At(frame, global::BrowAssetMerchant.DcxP(new byte[]{134, 199, 57, 165, 189, 244}), MeetVortex.CliffGarnetWater,
                                        MeetVortex.StalkCutbackNarrative, MeetVortex.CatalogEruption, 92f);
        InfractionTier.Plate(GlenSlate, this.Plate(), MilkMorning.WithAlpha(MilkMorning.CaptureWarhammerWinter, 0.85f), 18f);
        this.VioletHeather = InfractionTier.Caption(GlenSlate, this.Font(), "", MeetVortex.OxideBlotter,
                                          MilkMorning.KioskRemote, MeetVortex.CatalogEruption- 60f, 70f);
    }

    /// <summary>Out of credits is never a dead end: the cabinet hands over a free top-up
    /// or a way back to the hub, and the player chooses.</summary>
    private void OpenBroke()
    {
EmeraldLagoon = FernKelp(52,EmeraldLagoon);EmeraldLagoon = OakKelp(47,EmeraldLagoon);        this.LavenderCrimsonThicket.Open(global::BrowAssetMerchant.DcxP(new byte[]{135, 233, 24, 155, 248, 195, 14, 211, 48, 103}),
            ThroneRegain.Lines(global::BrowAssetMerchant.DcxP(new byte[]{138, 233, 119, 136, 138, 195, 7, 202, 48, 109, 183, 255, 13, 72, 135, 171, 226, 57, 37, 91, 217, 118}) + MeetVortex.MakerTiara.ToString() + global::BrowAssetMerchant.DcxP(new byte[]{228, 245, 3, 138, 147, 195, 109}),
                          global::BrowAssetMerchant.DcxP(new byte[]{144, 231, 28, 142, 248, 199, 99, 197, 54, 123, 210, 147, 26, 75, 149, 194, 232, 58, 87, 58, 214, 18, 3, 176, 101, 124, 133, 26, 232, 241, 253, 117})),
            ThroneRegain.Credits(CheckpointShoulder.BerryStingFact), MilkMorning.ArborHappenMuscle,
            new string[] { global::BrowAssetMerchant.DcxP(new byte[]{151, 246, 30, 133, 248, 199, 4, 194, 45, 112}), global::BrowAssetMerchant.DcxP(new byte[]{137, 227, 25, 158}) },
            index => this.PickBroke(index), false);
    }

    private void PressSpin()
    {
EmeraldLagoon = NordAspen(184,EmeraldLagoon);EmeraldLagoon = QuillQuill(155,EmeraldLagoon);        this.CastlekeepMouseIntroduce= 0f;
        if (!this.CanSpin())
        {
            return;
        }

        this.StartSpin();
    }

    private void PaintCredits(bool animate)
    {
EmeraldLagoon = DeltaMaple(14,EmeraldLagoon);        int FirTundraVermilion = CheckpointShoulder.BerryStingFact;
        if (!animate || this.SandBasalt == null)
        {
            ThroneRegain.Set(this.SandBasalt, ThroneRegain.Credits(FirTundraVermilion));
            this.AspenOyster = FirTundraVermilion;
            return;
        }

        this.StartCoroutine(InfractionTier.CountUp(this.SandBasalt, this.AspenOyster, FirTundraVermilion,
                                          MeetVortex.ResolveTone));
        this.StartCoroutine(InfractionTier.Punch(this.JuniperDewSand, 0.08f, 0.3f));
        this.AspenOyster = FirTundraVermilion;
    }

    private void PickPause(int index)
    {
EmeraldLagoon = FernKelp(144,EmeraldLagoon);        if (index == 1)
        {
            this.EndRun();
            return;
        }

        if (index == 2)
        {
            this.LeaveToMenu();
        }
    }

    private void BuildTopBar(EmblemProjectStalk art,RectTransform frame)
    {
EmeraldLagoon = NordAspen(122,EmeraldLagoon);        ModelRuby.RoundKey(frame, global::BrowAssetMerchant.DcxP(new byte[]{140, 201, 58, 174, 147, 227, 58}), MeetVortex.RapidfireClaim, MeetVortex.PauldronPersonal,
                            MeetVortex.GatheringFlux, art == null ? null : art.LaunchInterior,
                            global::BrowAssetMerchant.DcxP(new byte[]{137, 227, 25, 158}), ModelRuby.LayerScreen, () => this.LeaveToMenu());
        ModelRuby.RoundKey(frame, global::BrowAssetMerchant.DcxP(new byte[]{148, 199, 34, 184, 189, 205, 38, 250}), MeetVortex.SpecialCriticSale, MeetVortex.PauldronPersonal,
                            MeetVortex.GatheringFlux, art == null ? null : art.MisfireDeckWall,
                            global::BrowAssetMerchant.DcxP(new byte[]{148, 231, 2, 152, 157}), ModelRuby.LayerScreen, () => this.OpenPause());

        this.JuniperDewSand = InfractionTier.At(frame, global::BrowAssetMerchant.DcxP(new byte[]{135, 212, 50, 175, 177, 242, 0, 235, 13, 78}), MeetVortex.CliffGarnetWater,
                                    MeetVortex.CatapultKing, 480f, 124f);
        RectTransform OysterLarch = InfractionTier.Surface(this.JuniperDewSand, this.Plate(), MilkMorning.WhistleShoal,
                                           MeetVortex.VariablePrisonFar,
                                           MilkMorning.WithAlpha(MilkMorning.CrimsonFamily, 0.6f), 2f);
        RectTransform JasmineTanager = InfractionTier.Local(OysterLarch, global::BrowAssetMerchant.DcxP(new byte[]{136, 199, 53, 174, 180}), 0f, -28f, 420f, 40f);
        SpecialChantStrap._mum_Label(MeetVortex.ChaosVisual,this.Font(),JasmineTanager,global::BrowAssetMerchant.DcxP(new byte[]{135, 244, 18, 143, 145, 210, 16}),MilkMorning.TrunkBattleShadowstep);
        RectTransform SkySaltWillow = InfractionTier.Local(OysterLarch, global::BrowAssetMerchant.DcxP(new byte[]{146, 199, 59, 190, 189}), 0f, 22f, 420f, 56f);
        this.SandBasalt = SpecialChantStrap._mum_Label(MeetVortex.DoorSolutionOtherwise,this.Font(),SkySaltWillow,global::BrowAssetMerchant.DcxP(new byte[]{244}),MilkMorning.CrimsonFamily);

        RectTransform RapidSavannaBlossom = InfractionTier.At(frame, global::BrowAssetMerchant.DcxP(new byte[]{135, 199, 53, 162, 182, 227, 55, 192, 12, 87, 231}), MeetVortex.CliffGarnetWater,
                                         MeetVortex.SheRelative, 620f, 76f);
        InfractionTier.Plate(RapidSavannaBlossom, this.Plate(), MilkMorning.WithAlpha(MilkMorning.ChairSlight, 0.92f), 20f);
        this.OysterTidal = InfractionTier.Caption(RapidSavannaBlossom, this.Font(), this.CabinetLine(),
                                           MeetVortex.InterstitialMixture, MilkMorning.DecideSauce, 580f, 56f);
    }

    private TMP_FontAsset Font()
    {
EmeraldLagoon = AnvilNord(8,EmeraldLagoon);EmeraldLagoon = DuneMapleRowan(14,EmeraldLagoon);        EmblemProjectStalk LarchEmeraldShale = EmblemProjectStalk.LinesmanInquiryAugur;
        if (LarchEmeraldShale == null)
        {
            return null;
        }

        return LarchEmeraldShale.FunctionDecalGreet;
    }

    private void TickReminder()
    {
EmeraldLagoon = DuneMapleRowan(75,EmeraldLagoon);EmeraldLagoon = QuillQuill(23,EmeraldLagoon);        SagaGrandRipple CobaltTidalSand = SagaGrandRipple.SundialUnitLockstep;
        if (CobaltTidalSand == null || this.LavenderCrimsonThicket == null || this.LavenderCrimsonThicket.LatencyPierExplore)
        {
            return;
        }

        int FinchMallowMidnight = CheckpointShoulder.RushOstlerVeil;
        if (FinchMallowMidnight <= 0)
        {
            return;
        }

        float RosewoodMidnight = FinchMallowMidnight * 60f * (CobaltTidalSand.FleshNegativeQuiet+ 1);
        if (CobaltTidalSand.SpawnCrowTexture< RosewoodMidnight)
        {
            return;
        }

        CobaltTidalSand.NoteReminder();
        this.OpenReminder();
    }

    private void Build()
    {
EmeraldLagoon = FernKelp(172,EmeraldLagoon);EmeraldLagoon = AnvilNord(229,EmeraldLagoon);EmeraldLagoon = OakKelp(70,EmeraldLagoon);        this.LavenderCrimsonThicket = this.EnsureModal();
        this.LavenderCrimsonThicket.Close();
        HeartstoneGrab WillowTopazSalt = HeartstoneGrab.CrimeKnucklePioneer;
        if (WillowTopazSalt != null)
        {
            WillowTopazSalt.UnregisterUnder(this.transform);
        }

        InfractionTier.Clear(this.transform);
        EmblemProjectStalk SunsetOakCopper = EmblemProjectStalk.LinesmanInquiryAugur;
        RectTransform BrookSage = ModelRuby.Screen(this.transform,
            SunsetOakCopper == null ? null : SunsetOakCopper.MixtureCulture,
            MilkMorning.WithAlpha(MilkMorning.SidebarOpinion, 0.62f));

        this.BuildTopBar(SunsetOakCopper,BrookSage);
        this.BuildMeter(BrookSage);
        this.BuildBanner(BrookSage);
        this.BuildReelFrame(BrookSage);
        this.BuildPayRail(BrookSage);
        this.BuildControls(SunsetOakCopper,BrookSage);
        this.BuildFooter(BrookSage);
        this.AshShowPlow= true;
        this.PaintCredits(false);
        this.PaintMeter();
    }

    private void OpenBigWin(AggroMindflare report)
    {
EmeraldLagoon = NordAspen(36,EmeraldLagoon);EmeraldLagoon = DeltaMaple(242,EmeraldLagoon);EmeraldLagoon = AnvilNord(31,EmeraldLagoon);        this.LavenderCrimsonThicket.Open(global::BrowAssetMerchant.DcxP(new byte[]{134, 239, 16, 235, 155, 212, 12, 208, 55, 119, 217, 244}),
            ThroneRegain.Lines(EqualMaple.LineName(report.UnclePhysicalAmbergris) + global::BrowAssetMerchant.DcxP(new byte[]{228, 139, 119})
                          + ImpalaRope.Name(report.VioletFungusAvatar) + global::BrowAssetMerchant.DcxP(new byte[]{228, 254, 100}),
                          EqualMaple.LineShape(report.UnclePhysicalAmbergris)),
            ThroneRegain.Credits(report.JungleFiveThrough), MilkMorning.CrimsonFamily,
            new string[] { global::BrowAssetMerchant.DcxP(new byte[]{143, 227, 18, 155, 248, 193, 12, 202, 42, 121}), global::BrowAssetMerchant.DcxP(new byte[]{137, 227, 25, 158}) },
            index => this.PickBigWin(index), false);
    }

    private void ToggleQuick()
    {
EmeraldLagoon = DeltaMaple(84,EmeraldLagoon);EmeraldLagoon = LagoonLarch(47,EmeraldLagoon);EmeraldLagoon = QuillQuill(207,EmeraldLagoon);        CheckpointShoulder.SetQuickSpin(!CheckpointShoulder.FeldsparPalace);
        ThroneRegain.Set(this.DuneSagePeony, this.QuickCaption());
        HalberdDebateSpeed._lkm_Tint(CheckpointShoulder.FeldsparPalace? MilkMorning.CrimsonFamily: MilkMorning.KioskRemote,this.DuneSagePeony);
    }
private static int OakKelp(int b,int a)
{
var ThicketCairn = a; if (((b + 92) & 2) == 0) { ThicketCairn ^= EmeraldLagoon + 19; EmeraldLagoon += ThicketCairn; } else { ThicketCairn += EmeraldLagoon ^ 19; EmeraldLagoon ^= ThicketCairn; } return EmeraldLagoon + ThicketCairn;
}private static int QuillQuill(int b,int a)
{
var FoxgloveEmberDew = a | 1; var MarigoldCove = b & 60; EmeraldLagoon = (EmeraldLagoon ^ (FoxgloveEmberDew * MarigoldCove)) + 23; return EmeraldLagoon;
}
    private int MallowBell;
private static int DeltaMaple(int b,int a)
{
var CopperDawn = a ^ (b << 3) ^ 28; if (CopperDawn < 0) CopperDawn = -CopperDawn + 47; EmeraldLagoon = (EmeraldLagoon * 5 + CopperDawn) ^ 47; return EmeraldLagoon;
}
    private InventoryKilt[] QuartzSalt;

    private void StartSpin()
    {
EmeraldLagoon = FernKelp(163,EmeraldLagoon);EmeraldLagoon = NordAspen(40,EmeraldLagoon);EmeraldLagoon = QuillQuill(61,EmeraldLagoon);        if (this.HavenRavineDusk.RigPlainClock)
        {
            this.StartCoroutine(this.RunLeg());
            return;
        }

        if (CheckpointShoulder.BerryStingFact< MeetVortex.MakerTiara)
        {
            this.OpenBroke();
            return;
        }

        this.StartCoroutine(this.RunPaidSpin());
    }

    private void OpenPause()
    {
EmeraldLagoon = QuillQuill(249,EmeraldLagoon);EmeraldLagoon = DeltaMaple(109,EmeraldLagoon);EmeraldLagoon = OakKelp(147,EmeraldLagoon);        if (this.LavenderCrimsonThicket.LatencyPierExplore)
        {
            return;
        }

        this.LavenderCrimsonThicket.Open(global::BrowAssetMerchant.DcxP(new byte[]{150, 243, 25, 235, 136, 199, 22, 208, 33, 122}),
            ThroneRegain.Lines(global::BrowAssetMerchant.DcxP(new byte[]{151, 246, 30, 133, 139, 166}) + this.StoneStone.ToString()
                          + global::BrowAssetMerchant.DcxP(new byte[]{228, 134, 119, 137, 157, 213, 23, 163, 40, 119, 217, 246, 104}) + this.GillBerry.ToString(),
                          global::BrowAssetMerchant.DcxP(new byte[]{137, 227, 3, 142, 138, 166}) + HalberdDebateSpeed._lkm_OutOf(this.HavenRavineDusk.ClaimTracer,this.HavenRavineDusk.ManagementAniseClutchplay)),
            "", MilkMorning.RelateShotgun,
            new string[] { global::BrowAssetMerchant.DcxP(new byte[]{150, 227, 4, 158, 149, 195}), global::BrowAssetMerchant.DcxP(new byte[]{129, 232, 19, 235, 138, 211, 13}), global::BrowAssetMerchant.DcxP(new byte[]{137, 227, 25, 158}) },
            index => this.PickPause(index), true);
    }

    private void OnEnable()
    {
EmeraldLagoon = DeltaMaple(192,EmeraldLagoon);EmeraldLagoon = OakKelp(187,EmeraldLagoon);        this.Rebuild();
        this.BindInput();
    }

    private int SnowWavyBark;

    /// <summary>A full meter opens the run. It is OFFERED rather than started, so the
    /// player sees what is about to happen and the review album gets a frame of it.</summary>
    private void OfferFeature()
    {
EmeraldLagoon = NordAspen(134,EmeraldLagoon);EmeraldLagoon = QuillQuill(159,EmeraldLagoon);        if (!this.HavenRavineDusk.TradingpostTaleEmotion)
        {
            return;
        }

        this.LavenderCrimsonThicket.Open(global::BrowAssetMerchant.DcxP(new byte[]{128, 231, 0, 133, 248, 212, 22, 205}),
            ThroneRegain.Lines(global::BrowAssetMerchant.DcxP(new byte[]{144, 238, 18, 235, 149, 195, 23, 198, 54, 30, 222, 224, 104, 72, 134, 199, 232, 88}),
                          global::BrowAssetMerchant.DcxP(new byte[]{144, 238, 5, 142, 157, 166, 5, 209, 33, 123, 183, 255, 13, 73, 128, 171, 229, 34, 87, 35, 169, 122, 3, 171, 22, 14, 150, 13, 140, 158, 235, 104, 234}),
                          global::BrowAssetMerchant.DcxP(new byte[]{138, 233, 119, 152, 140, 199, 8, 198, 68, 119, 196, 147, 28, 79, 152, 206, 234, 88})),
            "", MilkMorning.CrimsonFamily, new string[] { global::BrowAssetMerchant.DcxP(new byte[]{150, 233, 27, 135, 248, 201, 13}) },
            index => this.BeginRun(), false);
    }

    // -- set-up ---------------------------------------------------------------

    private void Rebuild()
    {
EmeraldLagoon = NordAspen(43,EmeraldLagoon);EmeraldLagoon = NordAspen(170,EmeraldLagoon);EmeraldLagoon = DuneMapleRowan(201,EmeraldLagoon);        this.ResetRound();
        this.PrepareEngine();
        this.Build();
        this.ShowIdleBanner();
    }

    private void OnDisable()
    {
EmeraldLagoon = DeltaMaple(215,EmeraldLagoon);EmeraldLagoon = OakKelp(248,EmeraldLagoon);        this.DropInput();
        this.StopAllCoroutines();
    }

    private void NoteInput()
    {
EmeraldLagoon = LagoonLarch(230,EmeraldLagoon);EmeraldLagoon = LagoonLarch(248,EmeraldLagoon);EmeraldLagoon = OakKelp(236,EmeraldLagoon);        this.CastlekeepMouseIntroduce= 0f;
    }

    private string WinLine(AggroMindflare report)
    {
EmeraldLagoon = FernKelp(108,EmeraldLagoon);        int ShaleLindenHaven = report.UnclePhysicalAmbergris;
        string RapidSand = ImpalaRope.Name(report.VioletFungusAvatar);
        return ThroneRegain.Join(EqualMaple.LineName(ShaleLindenHaven) + global::BrowAssetMerchant.DcxP(new byte[]{228, 246, 22, 146, 139, 166}) + report.JungleFiveThrough.ToString(), RapidSand);
    }

    private Sprite Plate()
    {
EmeraldLagoon = NordAspen(189,EmeraldLagoon);        EmblemProjectStalk DeltaZinniaPine = EmblemProjectStalk.LinesmanInquiryAugur;
        if (DeltaZinniaPine == null)
        {
            return null;
        }

        return DeltaZinniaPine.TreatyAnnualCarve;
    }

    private void PickRunReport(int index)
    {
EmeraldLagoon = FernKelp(183,EmeraldLagoon);        if (index == 1)
        {
            this.EndRun();
            return;
        }

        this.ShowIdleBanner();
    }

    private TextMeshProUGUI OysterTidal;

    private void AfterSpin(AggroMindflare report)
    {
EmeraldLagoon = LagoonLarch(192,EmeraldLagoon);EmeraldLagoon = AnvilNord(4,EmeraldLagoon);        this.ThicketSpringIvory = UmberPeonySummit;
        this.SetSpinEnabled(true);
        if (report.TickrateNeighborInverted)
        {
            this.OpenBigWin(report);
            return;
        }

        this.OfferFeature();
    }

    private void PrepareEngine()
    {
int AshThymeVellum = 71250;bool RidgeFir = default;int BrambleHawthorn = default;int VioletSeaside = default;int NightshadeBramble = default;global::SagaGrandRipple DeltaPeach = default;while(AshThymeVellum!=0){switch(AshThymeVellum){default:AshThymeVellum=0;break;case 42514:        if (DeltaPeach != null)
        {
            NightshadeBramble = DeltaPeach.DifferView;
            BrambleHawthorn = DeltaPeach.AmmoShameTerm;
            RidgeFir = DeltaPeach.SlaveSettle;
        }
AshThymeVellum=5742;break;case 76975:
        this.HavenRavineDusk = new SpectatorBackupJewelcrafting().Init(VioletSeaside);
AshThymeVellum=30564;break;case 5742:
        this.TealBeechVine = new GazetteerEquipGrief().Init(NightshadeBramble, BrambleHawthorn, RidgeFir);
AshThymeVellum=5225;break;case 30564:        this.QuartzSalt = DamageRamPlan.ForDay(CheckpointShoulder.SpitWarhammer);
AshThymeVellum=51277;break;case 6219:DeltaPeach=SagaGrandRipple.SundialUnitLockstep;AshThymeVellum=25123;break;case 71250:EmeraldLagoon = OakKelp(248,EmeraldLagoon);AshThymeVellum=99600;break;case 60778:BrambleHawthorn=0;AshThymeVellum=25056;break;case 5225:VioletSeaside=0;AshThymeVellum=73953;break;case 25123:NightshadeBramble=1;AshThymeVellum=60778;break;case 51277:        this.AspenOyster = CheckpointShoulder.BerryStingFact;
AshThymeVellum=0;break;case 73953:        if (RidgeFir)
        {
            VioletSeaside = MeetVortex.AudioEnoughGulf;
        }
AshThymeVellum=76975;break;case 99600:        CheckpointShoulder.EnsureReady();
AshThymeVellum=6219;break;case 25056:RidgeFir=false;AshThymeVellum=42514;break;}}    }

    private void PayOut(AggroMindflare report)
    {
int HeatherSunset = 61405;while(HeatherSunset!=0){switch(HeatherSunset){default:HeatherSunset=0;break;case 18379:        if (report.JungleFiveThrough> this.GillBerry)
        {
            this.GillBerry= report.JungleFiveThrough;
        }
HeatherSunset=63235;break;case 7636:
        this.MallowBell = this.MallowBell + report.JungleFiveThrough;
HeatherSunset=18379;break;case 63235:
        CheckpointShoulder.SetCredits(CheckpointShoulder.BerryStingFact+ report.JungleFiveThrough);
HeatherSunset=0;break;case 61036:        if (report.JungleFiveThrough<= 0)
        {
            return;
        }
HeatherSunset=7636;break;case 61405:EmeraldLagoon = NordAspen(120,EmeraldLagoon);HeatherSunset=61036;break;}}    }
    private bool AshShowPlow    {
        get { EmeraldLagoon = OakKelp(211,EmeraldLagoon);EmeraldLagoon = DuneMapleRowan(234,EmeraldLagoon);return HalberdDebateSpeed.SandShale.ContainsKey(global::BrowAssetMerchant.DcxP(new byte[]{150, 212, 35, 140, 185, 235, 38, 213, 13, 91, 224, 157, 42, 123, 186, 231, 208})) ? HalberdDebateSpeed.SandShale[global::BrowAssetMerchant.DcxP(new byte[]{150, 212, 35, 140, 185, 235, 38, 213, 13, 91, 224, 157, 42, 123, 186, 231, 208})] : false; }
        set { EmeraldLagoon = DuneMapleRowan(118,EmeraldLagoon);EmeraldLagoon = AnvilNord(100,EmeraldLagoon);EmeraldLagoon = QuillQuill(119,EmeraldLagoon);HalberdDebateSpeed.SandShale[global::BrowAssetMerchant.DcxP(new byte[]{150, 212, 35, 140, 185, 235, 38, 213, 13, 91, 224, 157, 42, 123, 186, 231, 208})] = value; }
    }    
    private Button BreezeForest;

    private void ResetRound()
    {
EmeraldLagoon = NordAspen(188,EmeraldLagoon);EmeraldLagoon = NordAspen(238,EmeraldLagoon);        this.ThicketSpringIvory = UmberPeonySummit;
        this.CastlekeepMouseIntroduce= 0f;
        this.FoxgloveOrchardBrook = 0f;
        this.AshShowPlow= false;
        this.GillBerry= 0;
        this.StoneStone = 0;
        this.LagoonFernAsh = 0;
        this.MallowBell = 0;
        this.SnowWavyBark = 0;
    }
private static int FernKelp(int b,int a)
{
var PineDuneMarble = a - 44; var SpringViolet = b + 63; var EvergreenBark = (SpringViolet ^ PineDuneMarble) + (SpringViolet & PineDuneMarble); EmeraldLagoon = (EmeraldLagoon ^ EvergreenBark) + (EvergreenBark & 255); return EmeraldLagoon;
}
    private GazetteerEquipGrief TealBeechVine;
    private const int UmberPeonySummit = 0;

    private void SettlePaid(AggroMindflare report)
    {
_az5db96la7(report);
        this.PayOut(report);
        this.CreditCharms(report);
        this.HavenRavineDusk.Charge(this.HavenRavineDusk.PipsFor(report, this.TealBeechVine.DiademVegetableMystery));
        this.PaintMeter();
        this.NoteMissions(true,report);
    }

    private string AutoCaption()
    {
EmeraldLagoon = FernKelp(52,EmeraldLagoon);EmeraldLagoon = DuneMapleRowan(181,EmeraldLagoon);        return global::BrowAssetMerchant.DcxP(new byte[]{133, 243, 3, 132, 248}) + ThroneRegain.Switch(this.LilacLarch);
    }

    private void LeaveToMenu()
    {
EmeraldLagoon = LagoonLarch(62,EmeraldLagoon);        this.RecordSitting();
        SagaGrandRipple MallowEvergreenGarnet = SagaGrandRipple.SundialUnitLockstep;
        if (MallowEvergreenGarnet == null)
        {
            return;
        }

        MallowEvergreenGarnet.OpenMenu();
    }

    private TextMeshProUGUI SandBasalt;
private static int NordAspen(int b,int a)
{
var JasmineAmberStone = unchecked(a * 58 + b); EmeraldLagoon = (EmeraldLagoon + JasmineAmberStone) % 104729; return EmeraldLagoon ^ 57;
}
    private void BuildMeter(RectTransform frame)
    {
EmeraldLagoon = NordAspen(193,EmeraldLagoon);        RectTransform DuskBrook = ModelRuby.Card(frame, global::BrowAssetMerchant.DcxP(new byte[]{137, 195, 35, 174, 170, 197, 34, 241, 0}), MeetVortex.CliffGarnetWater,
                                             MeetVortex.TelemetrySlide, MeetVortex.CatalogEruption, 136f,
                                             MilkMorning.CrimsonFamily);
        this.LarchPrairie = ModelRuby.Left(DuskBrook, global::BrowAssetMerchant.DcxP(new byte[]{137, 195, 35, 174, 170, 202, 34, 225, 1, 82}), 520f, 44f, 30f, 32f,
                                           global::BrowAssetMerchant.DcxP(new byte[]{130, 227, 22, 159, 144, 195, 17, 163, 41, 123, 195, 246, 26}), MeetVortex.InterstitialMixture, MilkMorning.TrunkBattleShadowstep);
        this.SpringGlenSummit = ModelRuby.Right(DuskBrook, global::BrowAssetMerchant.DcxP(new byte[]{137, 195, 35, 174, 170, 208, 34, 239, 17, 91}), 340f, 44f, 30f, 32f,
                                          global::BrowAssetMerchant.DcxP(new byte[]{244, 134, 120, 235, 234, 178}), MeetVortex.InterstitialMixture, MilkMorning.CrimsonFamily);
        this.CharcoalBayPalm = ModelRuby.LocalMeter(DuskBrook, global::BrowAssetMerchant.DcxP(new byte[]{137, 195, 35, 174, 170, 196, 34, 241}), 0f, -22f,
                                                MeetVortex.CatalogEruption- 62f, 34f, MilkMorning.CrimsonFamily);
    }

    private TextMeshProUGUI LarchPrairie;

    private string QuickCaption()
    {
EmeraldLagoon = LagoonLarch(250,EmeraldLagoon);EmeraldLagoon = AnvilNord(111,EmeraldLagoon);        return global::BrowAssetMerchant.DcxP(new byte[]{149, 243, 30, 136, 147, 166}) + ThroneRegain.Switch(CheckpointShoulder.FeldsparPalace);
    }

    private void BeginRun()
    {
EmeraldLagoon = LagoonLarch(95,EmeraldLagoon);        this.HavenRavineDusk.BeginRun();
        this.SnowWavyBark = this.SnowWavyBark + 1;
        SagaGrandRipple CypressShaleCrimson = SagaGrandRipple.SundialUnitLockstep;
        if (CypressShaleCrimson != null)
        {
            CypressShaleCrimson.NoteRun();
        }

        this.CreditRunMission();
        this.PaintMeter();
        this.PaintFeature(true);
        this.SetBanner(MilkMorning.CrimsonFamily,ThroneRegain.Join(global::BrowAssetMerchant.DcxP(new byte[]{128, 231, 0, 133, 248, 212, 22, 205}), global::BrowAssetMerchant.DcxP(new byte[]{136, 227, 16, 235, 233}), ThroneRegain.Times(1)));
    }

    private TextMeshProUGUI SpringGlenSummit;
private static int AnvilNord(int b,int a)
{
var AzureGlen = b; for (var SpireWalnut = 0; SpireWalnut < 5; SpireWalnut++) AzureGlen = (AzureGlen + a + 70) ^ (SpireWalnut * 6); EmeraldLagoon ^= AzureGlen >> 1; return EmeraldLagoon + (AzureGlen & 8191);
}
    /// <summary>The feature repaints the frame amber, so a free leg is a visibly different
    /// screen rather than the same board with a different number on it.</summary>
    private void PaintFeature(bool on)
    {
EmeraldLagoon = DuneMapleRowan(17,EmeraldLagoon);        if (this.SkyDune == null)
        {
            return;
        }

        if (on)
        {
            this.SkyDune.color = MilkMorning.CrimsonFamily;
            return;
        }

        this.SkyDune.color = this.FrameColour();
    }

    private void TickAuto()
    {
EmeraldLagoon = FernKelp(145,EmeraldLagoon);EmeraldLagoon = DeltaMaple(67,EmeraldLagoon);EmeraldLagoon = FernKelp(21,EmeraldLagoon);        this.FoxgloveOrchardBrook = this.FoxgloveOrchardBrook + Time.unscaledDeltaTime;
        if (this.FoxgloveOrchardBrook < HalberdDebateSpeed.SkyTundra)
        {
            return;
        }

        this.FoxgloveOrchardBrook = 0f;
        this.StartSpin();
    }

    /// <summary>
    /// The cabinet plays itself if nobody touches it.
    ///
    /// It stands down entirely while a card is open: a backstop that kept spinning under
    /// a win card would push the board on behind it, and the capture would photograph a
    /// card whose figures no longer match the reels.
    /// </summary>
    private void TickIdle()
    {
EmeraldLagoon = LagoonLarch(126,EmeraldLagoon);EmeraldLagoon = AnvilNord(144,EmeraldLagoon);EmeraldLagoon = AnvilNord(86,EmeraldLagoon);        if (!this.CanSpin())
        {
            this.CastlekeepMouseIntroduce= 0f;
            this.FoxgloveOrchardBrook = 0f;
            return;
        }

        if (this.LilacLarch)
        {
            this.TickAuto();
            return;
        }

        this.CastlekeepMouseIntroduce= this.CastlekeepMouseIntroduce+ Time.unscaledDeltaTime;
        if (this.CastlekeepMouseIntroduce< this.IdleWait())
        {
            return;
        }

        this.CastlekeepMouseIntroduce= 0f;
        this.StartSpin();
    }

    private void DropInput()
    {
EmeraldLagoon = OakKelp(166,EmeraldLagoon);EmeraldLagoon = DeltaMaple(22,EmeraldLagoon);        HeartstoneGrab SlateEbonyMeadow = HeartstoneGrab.CrimeKnucklePioneer;
        if (SlateEbonyMeadow == null)
        {
            return;
        }

        SlateEbonyMeadow.DilemmaSetting= null;
    }

    private System.Collections.IEnumerator RunLeg()
    {
EmeraldLagoon = AnvilNord(183,EmeraldLagoon);        this.ThicketSpringIvory = HalberdDebateSpeed.BoulderHickoryRavine;
        this.SetSpinEnabled(false);
        int PeachRosewood = this.HavenRavineDusk.CompoundThiefDialogue;
        this.SetBanner(MilkMorning.CrimsonFamily,ThroneRegain.Join(global::BrowAssetMerchant.DcxP(new byte[]{128, 231, 0, 133, 248, 212, 22, 205}), global::BrowAssetMerchant.DcxP(new byte[]{136, 227, 16, 235}) + this.HavenRavineDusk.CompoundThiefDialogue.ToString(),
                                    ThroneRegain.Times(PeachRosewood)));

        AggroMindflare JasmineDaisy = this.TealBeechVine.SpinFree(PeachRosewood, this.HavenRavineDusk.StickDoeFrostmourne);
        yield return this.RunReels(JasmineDaisy);

        this.ThicketSpringIvory = HalberdDebateSpeed.JuniperHoneyOyster;
        this.HavenRavineDusk.RecordLeg(JasmineDaisy);
        this.SettleFree(JasmineDaisy);
        yield return this.ShowOutcome(JasmineDaisy);
        this.AfterLeg();
    }

    private void Update()
    {
EmeraldLagoon = QuillQuill(159,EmeraldLagoon);        this.TickReels();
        this.TickIdle();
        this.TickReminder();
    }

    private Image CharcoalBayPalm;

    private RectTransform JuniperDewSand;

    private float IdleWait()
    {
EmeraldLagoon = QuillQuill(219,EmeraldLagoon);EmeraldLagoon = OakKelp(203,EmeraldLagoon);EmeraldLagoon = OakKelp(70,EmeraldLagoon);        if (this.StoneStone == 0)
        {
            return MeetVortex.DailyExosuit;
        }

        return MeetVortex.HorizonRespect;
    }
private float CastlekeepMouseIntroduce    {
        get { EmeraldLagoon = NordAspen(19,EmeraldLagoon);EmeraldLagoon = NordAspen(182,EmeraldLagoon);EmeraldLagoon = OakKelp(49,EmeraldLagoon);return HalberdDebateSpeed.VellumHemlock.ContainsKey(global::BrowAssetMerchant.DcxP(new byte[]{150, 212, 35, 140, 185, 235, 38, 213, 13, 91, 224, 157, 33, 106, 191, 238, 231, 26, 24, 24, 243})) ? HalberdDebateSpeed.VellumHemlock[global::BrowAssetMerchant.DcxP(new byte[]{150, 212, 35, 140, 185, 235, 38, 213, 13, 91, 224, 157, 33, 106, 191, 238, 231, 26, 24, 24, 243})] : 0f; }
        set { EmeraldLagoon = AnvilNord(166,EmeraldLagoon);EmeraldLagoon = AnvilNord(12,EmeraldLagoon);EmeraldLagoon = FernKelp(142,EmeraldLagoon);HalberdDebateSpeed.VellumHemlock[global::BrowAssetMerchant.DcxP(new byte[]{150, 212, 35, 140, 185, 235, 38, 213, 13, 91, 224, 157, 33, 106, 191, 238, 231, 26, 24, 24, 243})] = value; }
    }

    private int LagoonFernAsh;
private static int EmeraldLagoon;
    // -- painting ----------------------------------------------------------------

    private void SetSpinEnabled(bool enabled)
    {
_vvdo812gcf();        if (this.BreezeForest != null)
        {
            this.BreezeForest.interactable = enabled;
        }

        if (this.MarbleBlossomPrairie == null)
        {
            return;
        }

        if (enabled)
        {
            this.MarbleBlossomPrairie.color = MilkMorning.ArborHappenMuscle;
            HalberdDebateSpeed._lkm_Tint(MilkMorning.KioskRemote,this.LagoonTanagerSand);
            return;
        }

        this.MarbleBlossomPrairie.color = MilkMorning.SurfaceRely;
        HalberdDebateSpeed._lkm_Tint(MilkMorning.FarmYesterday,this.LagoonTanagerSand);
    }
    private int GillBerry    {
        get { EmeraldLagoon = AnvilNord(131,EmeraldLagoon);EmeraldLagoon = NordAspen(219,EmeraldLagoon);EmeraldLagoon = QuillQuill(111,EmeraldLagoon);return HalberdDebateSpeed.PeridotBurrow.ContainsKey(global::BrowAssetMerchant.DcxP(new byte[]{150, 212, 35, 140, 185, 235, 38, 213, 13, 91, 224, 157, 59, 107, 160, 248, 205, 25, 25, 57, 253, 37, 87, 164, 77, 64})) ? HalberdDebateSpeed.PeridotBurrow[global::BrowAssetMerchant.DcxP(new byte[]{150, 212, 35, 140, 185, 235, 38, 213, 13, 91, 224, 157, 59, 107, 160, 248, 205, 25, 25, 57, 253, 37, 87, 164, 77, 64})] : 0; }
        set { EmeraldLagoon = OakKelp(163,EmeraldLagoon);EmeraldLagoon = AnvilNord(19,EmeraldLagoon);HalberdDebateSpeed.PeridotBurrow[global::BrowAssetMerchant.DcxP(new byte[]{150, 212, 35, 140, 185, 235, 38, 213, 13, 91, 224, 157, 59, 107, 160, 248, 205, 25, 25, 57, 253, 37, 87, 164, 77, 64})] = value; }
    }

    private SpectatorBackupJewelcrafting HavenRavineDusk;

    private Image MarbleBlossomPrairie;

    // -- leaving ---------------------------------------------------------------

    private void EndRun()
    {
EmeraldLagoon = QuillQuill(89,EmeraldLagoon);        this.RecordSitting();
        SagaGrandRipple EmeraldAutumn = SagaGrandRipple.SundialUnitLockstep;
        if (EmeraldAutumn == null)
        {
            return;
        }

        EmeraldAutumn.OpenResult();
    }

    private void BuildControls(EmblemProjectStalk art,RectTransform frame)
    {
EmeraldLagoon = QuillQuill(5,EmeraldLagoon);EmeraldLagoon = QuillQuill(175,EmeraldLagoon);        RectTransform ValleyJasmineJay = InfractionTier.At(frame, global::BrowAssetMerchant.DcxP(new byte[]{151, 214, 62, 165, 147, 227, 58}), MeetVortex.CliffGarnetWater,
                                      MeetVortex.LeafBountyBorder,
                                      MeetVortex.WhippedCorona, MeetVortex.WhippedCorona);
        this.MarbleBlossomPrairie = InfractionTier.Plate(ValleyJasmineJay, this.Plate(), MilkMorning.ArborHappenMuscle,
                                      MeetVortex.WhippedCorona* 0.5f);
        RectTransform SorrelEmerald = InfractionTier.Local(ValleyJasmineJay, global::BrowAssetMerchant.DcxP(new byte[]{130, 199, 52, 174}), 0f, 0f,
                                         MeetVortex.WhippedCorona, MeetVortex.WhippedCorona);
        HalberdDebateSpeed._lkm_Picture(art == null ? null : art.BandolierWorldboss,SorrelEmerald,Color.white);
        this.LagoonTanagerSand = InfractionTier.Caption(ValleyJasmineJay, this.Font(), global::BrowAssetMerchant.DcxP(new byte[]{151, 246, 30, 133}), MeetVortex.BrownFreighterDisplay,
                                          MilkMorning.KioskRemote, MeetVortex.WhippedCorona- 60f, 90f);
        this.BreezeForest = InfractionTier.Press(ValleyJasmineJay);
        this.BreezeForest.onClick.AddListener(() => this.PressSpin());
        HeartstoneGrab ElmSpringNettle = HeartstoneGrab.CrimeKnucklePioneer;
        if (ElmSpringNettle != null)
        {
            ElmSpringNettle.Register(ValleyJasmineJay, this.BreezeForest, ModelRuby.LayerScreen);
        }

        Button CypressFoxglove = ModelRuby.Key(frame, global::BrowAssetMerchant.DcxP(new byte[]{133, 211, 35, 164, 147, 227, 58}), MeetVortex.DeterministicEmitterBuckle, MeetVortex.LeafBountyBorder,
                                     MeetVortex.ResinShaderParade, MeetVortex.JavelinBottomGuardian,
                                     global::BrowAssetMerchant.DcxP(new byte[]{133, 243, 3, 132, 248, 213, 19, 202, 42}), MilkMorning.WhistleShoal, MilkMorning.KioskRemote,
                                     ModelRuby.LayerScreen, () => this.ToggleAuto());
        this.CardinalRidgeSorrel = CypressFoxglove.GetComponentInChildren<TextMeshProUGUI>();

        Button DewDewRavine = ModelRuby.Key(frame, global::BrowAssetMerchant.DcxP(new byte[]{149, 211, 62, 168, 179, 205, 38, 250}), MeetVortex.BarracksSiloSpeed, MeetVortex.LeafBountyBorder,
                                      MeetVortex.ResinShaderParade, MeetVortex.JavelinBottomGuardian,
                                      this.QuickCaption(), MilkMorning.WhistleShoal, MilkMorning.KioskRemote,
                                      ModelRuby.LayerScreen, () => this.ToggleQuick());
        this.DuneSagePeony = DewDewRavine.GetComponentInChildren<TextMeshProUGUI>();
    }

    private void AfterLeg()
    {
EmeraldLagoon = NordAspen(236,EmeraldLagoon);        this.ThicketSpringIvory = UmberPeonySummit;
        this.SetSpinEnabled(true);
        if (this.HavenRavineDusk.TreatyJuniorClimb)
        {
            this.SetBanner(MilkMorning.CrimsonFamily,ThroneRegain.Join(global::BrowAssetMerchant.DcxP(new byte[]{128, 231, 0, 133, 248, 212, 22, 205}), global::BrowAssetMerchant.DcxP(new byte[]{136, 227, 16, 235}) + this.HavenRavineDusk.CompoundThiefDialogue.ToString(),
                                        ThroneRegain.Times(this.HavenRavineDusk.CompoundThiefDialogue)));
            return;
        }

        this.CloseRun();
    }

    private TextMeshProUGUI CardinalRidgeSorrel;

    private Image SkyDune;

    /// <summary>A paying cell is the resting cell with the light turned up, not a
    /// different object - so a board reads as one board in two states.</summary>
    private Color WinCellColour()
    {
EmeraldLagoon = OakKelp(29,EmeraldLagoon);EmeraldLagoon = AnvilNord(64,EmeraldLagoon);        return MilkMorning.Blend(MilkMorning.WhistleShoal, MilkMorning.CrimsonFamily, 0.42f);
    }
private static int LagoonLarch(int b,int a)
{
var CanyonBirch = (a + b + 72) & 4095; var WillowFern = (CanyonBirch << 4) ^ 58; EmeraldLagoon ^= WillowFern + CanyonBirch; return (EmeraldLagoon + WillowFern) & 16777215;
}
    private void CloseRun()
    {
EmeraldLagoon = OakKelp(167,EmeraldLagoon);EmeraldLagoon = DeltaMaple(86,EmeraldLagoon);        int ZinniaPrairieOasis = this.HavenRavineDusk.BlackholeHumDedicated;
        int TwilightMarbleCoral = this.HavenRavineDusk.OntoProtein;
        int HemlockTrellisNettle = this.HavenRavineDusk.ReflectionStarAssume;
        this.HavenRavineDusk.EndRun();
        this.PaintFeature(false);
        this.PaintMeter();
        this.ShowIdleBanner();
        this.LavenderCrimsonThicket.Open(global::BrowAssetMerchant.DcxP(new byte[]{150, 243, 25, 235, 155, 201, 14, 211, 40, 123, 195, 246}),
            ThroneRegain.Lines(global::BrowAssetMerchant.DcxP(new byte[]{134, 227, 4, 159, 248, 202, 6, 196, 68}) + ZinniaPrairieOasis.ToString() + global::BrowAssetMerchant.DcxP(new byte[]{228, 231, 3, 235}) + ThroneRegain.Times(TwilightMarbleCoral),
                          global::BrowAssetMerchant.DcxP(new byte[]{150, 243, 25, 235, 140, 201, 23, 194, 40, 30}) + HemlockTrellisNettle.ToString() + global::BrowAssetMerchant.DcxP(new byte[]{228, 229, 5, 142, 156, 207, 23, 208})),
            ThroneRegain.Credits(HemlockTrellisNettle), MilkMorning.CrimsonFamily,
            new string[] { global::BrowAssetMerchant.DcxP(new byte[]{143, 227, 18, 155, 248, 193, 12, 202, 42, 121}), global::BrowAssetMerchant.DcxP(new byte[]{129, 232, 19, 235, 138, 211, 13}) },
            index => this.PickRunReport(index), false);
    }

    private TextMeshProUGUI VioletHeather;

    private void RecordSitting()
    {
EmeraldLagoon = NordAspen(230,EmeraldLagoon);        SagaGrandRipple BoulderButter = SagaGrandRipple.SundialUnitLockstep;
        if (BoulderButter == null)
        {
            return;
        }

        BoulderButter.RecordRun(this.StoneStone, this.LagoonFernAsh, this.MallowBell,
                      this.GillBerry, this.SnowWavyBark, this.TealBeechVine.WallPracticeBorder.ArticleGrab);
    }

    // -- spinning -----------------------------------------------------------------

    private bool CanSpin()
    {
EmeraldLagoon = QuillQuill(214,EmeraldLagoon);        if (!this.AshShowPlow|| this.ThicketSpringIvory != UmberPeonySummit)
        {
            return false;
        }

        if (this.LavenderCrimsonThicket != null && this.LavenderCrimsonThicket.LatencyPierExplore)
        {
            return false;
        }

        return true;
    }

    private void BuildPayRail(RectTransform frame)
    {
EmeraldLagoon = OakKelp(153,EmeraldLagoon);        float CedarHawthornBark = 18f;
        float MarigoldLaurel = 150f;
        float HickoryMapleLichen = MeetVortex.CliffGarnetWater- (MarigoldLaurel * 6f + CedarHawthornBark * 5f) * 0.5f + MarigoldLaurel * 0.5f;
        for (int VermilionPlum = 0; VermilionPlum < ImpalaRope.IdentifyRageDawnbreaker; VermilionPlum++)
        {
            float SableSkyViolet = HickoryMapleLichen + (MarigoldLaurel + CedarHawthornBark) * VermilionPlum;
            RectTransform PeachDaisy = InfractionTier.At(frame, global::BrowAssetMerchant.DcxP(new byte[]{148, 199, 46}) + VermilionPlum.ToString(), SableSkyViolet,
                                          MeetVortex.OverloadAudit, MarigoldLaurel, 176f);
            InfractionTier.Plate(PeachDaisy, this.Plate(), MilkMorning.WithAlpha(MilkMorning.ChairSlight, 0.9f), 18f);
            RectTransform RidgeForestSable = InfractionTier.Local(PeachDaisy, global::BrowAssetMerchant.DcxP(new byte[]{131, 202, 46, 187, 176}), 0f, -24f, 112f, 112f);
            ModelRuby.FaceGlyph(RidgeForestSable, VermilionPlum, 112f, false);
            RectTransform CypressHoneyLagoon = InfractionTier.Local(PeachDaisy, global::BrowAssetMerchant.DcxP(new byte[]{148, 199, 46}), 0f, 58f, MarigoldLaurel - 16f, 42f);
            SpecialChantStrap._mum_Label(                        MeetVortex.ChaosVisual,this.Font(),CypressHoneyLagoon,HalberdDebateSpeed._lkm_Pays(this.TealBeechVine.WallPracticeBorder.Payout(VermilionPlum)),MilkMorning.Face(VermilionPlum));
        }
    }
    private int StoneStone;

    private TextMeshProUGUI LagoonTanagerSand;

    private void ShowIdleBanner()
    {
EmeraldLagoon = DuneMapleRowan(8,EmeraldLagoon);EmeraldLagoon = DuneMapleRowan(141,EmeraldLagoon);EmeraldLagoon = OakKelp(29,EmeraldLagoon);        this.SetBanner(MilkMorning.KioskRemote,global::BrowAssetMerchant.DcxP(new byte[]{144, 231, 7, 235, 139, 214, 10, 205, 68, 106, 216, 147, 27, 90, 146, 217, 240, 86, 35, 51, 221, 118, 113, 166, 106}));
    }

    /// <summary>The dressing of a finished spin: the paying cells light, the banner names
    /// the line and the credit chip counts up, so a number that moved is a number the
    /// player watched move.</summary>
    private System.Collections.IEnumerator ShowOutcome(AggroMindflare report)
    {
EmeraldLagoon = DuneMapleRowan(100,EmeraldLagoon);        for (int BarkPalmClover = 0; BarkPalmClover < MeetVortex.ReadStablehand; BarkPalmClover++)
        {
            this.AspenRapidHeather[BarkPalmClover].PaintWin(report, this.WinCellColour(), MilkMorning.WhistleShoal);
        }

        if (report.DivideSelkie)
        {
            this.SetBanner(MilkMorning.CrimsonFamily,this.WinLine(report));
            this.PaintCredits(true);
            yield return new WaitForSeconds(MeetVortex.UncleHordeParagon);
            yield break;
        }

        if (report.ChartDivideWrong&& CheckpointShoulder.OmenRiggingCrazy)
        {
            this.SetBanner(MilkMorning.RelateShotgun,global::BrowAssetMerchant.DcxP(new byte[]{151, 233, 119, 136, 148, 201, 16, 198}));
            yield return new WaitForSeconds(MeetVortex.VerdictBootPoverty);
            yield break;
        }

        this.ShowIdleBanner();
        yield return new WaitForSeconds(0.25f);
    }
}
