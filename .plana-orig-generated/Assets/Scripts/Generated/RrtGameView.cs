using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
public sealed class RrtGameView : MonoBehaviour
{
    private const int PhaseIdle = 0;

    private const int PhaseSpinning = 1;

    private const int PhaseSettling = 2;

    private const float AutoWait = 1.6f;

    private const float ReelSpeed = 22f;

    private RrtModal _modal;

    private RrtSpinEngine _engine;

    private RrtMeter _meter;

    private RrtMission[] _missions;

    private RrtReelView[] _reels = new RrtReelView[RrtConfig.Reels];

    private Image _frameRim;

    private Image _meterFill;

    private Image _spinPlate;

    private Button _spinKey;

    private TextMeshProUGUI _creditLabel;

    private TextMeshProUGUI _cabinetLabel;

    private TextMeshProUGUI _meterLabel;

    private TextMeshProUGUI _legLabel;

    private TextMeshProUGUI _bannerLabel;

    private TextMeshProUGUI _spinCaption;

    private TextMeshProUGUI _autoCaption;

    private TextMeshProUGUI _quickCaption;

    private RectTransform _creditChip;

    private int _phase;

    private bool _auto;

    private bool _built;

    private float _idleClock;

    private float _autoClock;

    private int _shownCredits;

    private int _sessionBestWin;

    private int _sessionSpins;

    private int _sessionStaked;

    private int _sessionWon;

    private int _sessionRuns;

    private void OnEnable()
    {
        this.Rebuild();
        this.BindInput();
    }

    private void OnDisable()
    {
        this.DropInput();
        this.StopAllCoroutines();
    }

    private void Update()
    {
        this.TickReels();
        this.TickIdle();
        this.TickReminder();
    }

    // -- set-up ---------------------------------------------------------------

    private void Rebuild()
    {
        this.ResetRound();
        this.PrepareEngine();
        this.Build();
        this.ShowIdleBanner();
    }

    private void ResetRound()
    {
        this._phase = PhaseIdle;
        this._idleClock = 0f;
        this._autoClock = 0f;
        this._built = false;
        this._sessionBestWin = 0;
        this._sessionSpins = 0;
        this._sessionStaked = 0;
        this._sessionWon = 0;
        this._sessionRuns = 0;
    }

    private void PrepareEngine()
    {
        RrtStore.EnsureReady();
        RrtApp app = RrtApp.Instance;
        int seed = 1;
        int cabinet = 0;
        bool welcome = false;
        if (app != null)
        {
            seed = app.SessionSeed;
            cabinet = app.Cabinet;
            welcome = app.FirstSession;
        }

        this._engine = new RrtSpinEngine().Init(seed, cabinet, welcome);
        int pips = 0;
        if (welcome)
        {
            pips = RrtConfig.WelcomePips;
        }

        this._meter = new RrtMeter().Init(pips);
        this._missions = RrtMissions.ForDay(RrtStore.Today);
        this._shownCredits = RrtStore.Credits;
    }

    private void BindInput()
    {
        PointerRouter router = PointerRouter.Instance;
        if (router == null)
        {
            return;
        }

        router.OnAnyPress = () => this.NoteInput();
    }

    private void DropInput()
    {
        PointerRouter router = PointerRouter.Instance;
        if (router == null)
        {
            return;
        }

        router.OnAnyPress = null;
    }

    private void NoteInput()
    {
        this._idleClock = 0f;
    }

    private void Build()
    {
        this._modal = this.EnsureModal();
        this._modal.Close();
        PointerRouter router = PointerRouter.Instance;
        if (router != null)
        {
            router.UnregisterUnder(this.transform);
        }

        RrtUi.Clear(this.transform);
        RrtArt art = RrtArt.Instance;
        RectTransform frame = RrtWidgets.Screen(this.transform,
            art == null ? null : art.BgGame,
            RrtPalette.WithAlpha(RrtPalette.Ink, 0.62f));

        this.BuildTopBar(frame, art);
        this.BuildMeter(frame);
        this.BuildBanner(frame);
        this.BuildReelFrame(frame);
        this.BuildPayRail(frame);
        this.BuildControls(frame, art);
        this.BuildFooter(frame);
        this._built = true;
        this.PaintCredits(false);
        this.PaintMeter();
    }

    private RrtModal EnsureModal()
    {
        RrtModal modal = this.GetComponent<RrtModal>();
        if (modal == null)
        {
            modal = this.gameObject.AddComponent<RrtModal>();
        }

        return modal;
    }

    private void BuildTopBar(RectTransform frame, RrtArt art)
    {
        RrtWidgets.RoundKey(frame, "HomeKey", RrtConfig.GameHomeX, RrtConfig.GameTopY,
                            RrtConfig.GameTopKeySize, art == null ? null : art.IconHome,
                            "MENU", RrtWidgets.LayerScreen, () => this.LeaveToMenu());
        RrtWidgets.RoundKey(frame, "PauseKey", RrtConfig.GamePauseX, RrtConfig.GameTopY,
                            RrtConfig.GameTopKeySize, art == null ? null : art.IconPause,
                            "PAUSE", RrtWidgets.LayerScreen, () => this.OpenPause());

        this._creditChip = RrtUi.At(frame, "CreditChip", RrtConfig.CanvasHalf,
                                    RrtConfig.GameCreditY, 480f, 124f);
        RectTransform body = RrtUi.Surface(this._creditChip, this.Plate(), RrtPalette.Raised,
                                           RrtConfig.ChipRadius,
                                           RrtPalette.WithAlpha(RrtPalette.Amber, 0.6f), 2f);
        RectTransform label = RrtUi.Local(body, "Label", 0f, -28f, 420f, 40f);
        RrtUi.Label(label, this.Font(), "CREDITS", RrtConfig.CaptionSize, RrtPalette.TextSoft);
        RectTransform value = RrtUi.Local(body, "Value", 0f, 22f, 420f, 56f);
        this._creditLabel = RrtUi.Label(value, this.Font(), "0", RrtConfig.ValueSize, RrtPalette.Amber);

        RectTransform cabinet = RrtUi.At(frame, "CabinetChip", RrtConfig.CanvasHalf,
                                         RrtConfig.GameCabinetY, 620f, 76f);
        RrtUi.Plate(cabinet, this.Plate(), RrtPalette.WithAlpha(RrtPalette.Surface, 0.92f), 20f);
        this._cabinetLabel = RrtUi.Caption(cabinet, this.Font(), this.CabinetLine(),
                                           RrtConfig.BodySize, RrtPalette.TextBody, 580f, 56f);
    }

    private string CabinetLine()
    {
        return RrtText.Join(this._engine.Cabinet.Name, "BET " + RrtConfig.Stake.ToString());
    }

    private void BuildMeter(RectTransform frame)
    {
        RectTransform body = RrtWidgets.Card(frame, "MeterCard", RrtConfig.CanvasHalf,
                                             RrtConfig.GameMeterY, RrtConfig.WideCard, 136f,
                                             RrtPalette.Amber);
        this._meterLabel = RrtWidgets.Left(body, "MeterLabel", 520f, 44f, 30f, 32f,
                                           "FEATHER METER", RrtConfig.BodySize, RrtPalette.TextSoft);
        this._legLabel = RrtWidgets.Right(body, "MeterValue", 340f, 44f, 30f, 32f,
                                          "0 / 24", RrtConfig.BodySize, RrtPalette.Amber);
        this._meterFill = RrtWidgets.LocalMeter(body, "MeterBar", 0f, -22f,
                                                RrtConfig.WideCard - 62f, 34f, RrtPalette.Amber);
    }

    private void BuildBanner(RectTransform frame)
    {
        RectTransform banner = RrtUi.At(frame, "Banner", RrtConfig.CanvasHalf,
                                        RrtConfig.GameBannerY, RrtConfig.WideCard, 92f);
        RrtUi.Plate(banner, this.Plate(), RrtPalette.WithAlpha(RrtPalette.Deep, 0.85f), 18f);
        this._bannerLabel = RrtUi.Caption(banner, this.Font(), "", RrtConfig.HeadSize,
                                          RrtPalette.TextHi, RrtConfig.WideCard - 60f, 70f);
    }

    /// <summary>
    /// The frame is built BEFORE the columns that sit inside it, so the trim is drawn
    /// underneath the symbols rather than over them. A decorative surround created after
    /// its own content is the classic way a reel window ships as an empty coloured blot
    /// with only the edges of the symbols showing.
    /// </summary>
    private void BuildReelFrame(RectTransform frame)
    {
        RectTransform rect = RrtUi.At(frame, "ReelFrame", RrtConfig.CanvasHalf,
                                      RrtConfig.FrameCentreY,
                                      RrtConfig.FrameWidth, RrtConfig.FrameHeight);
        this._frameRim = RrtUi.Plate(rect, this.Plate(), this.FrameColour(), RrtConfig.CardRadius);
        RectTransform inner = RrtUi.Stretch(rect, "Inner", RrtConfig.FrameRim, RrtConfig.FrameRim,
                                            RrtConfig.FrameRim, RrtConfig.FrameRim);
        RrtUi.Plate(inner, this.Plate(), RrtPalette.WithAlpha(RrtPalette.Ink, 0.94f),
                    RrtConfig.CardRadius - RrtConfig.FrameRim);

        float pitch = RrtConfig.Cell + RrtConfig.CellGapY;
        for (int reel = 0; reel < RrtConfig.Reels; reel++)
        {
            this._reels[reel] = new RrtReelView().Build(frame, this._engine.Strip, reel,
                                                        this.RestStop(reel), RrtConfig.Cell, pitch);
        }
    }

    /// <summary>The board a cabinet opens on. It is drawn from the session seed rather
    /// than written out, so two sittings do not start on the same picture.</summary>
    private int RestStop(int reel)
    {
        System.Random random = RrtRng.Open(this._engine.SessionSeed, 4242 + reel);
        return random.Next(this._engine.Strip.Stops);
    }

    private void BuildPayRail(RectTransform frame)
    {
        float width = 150f;
        float gap = 18f;
        float first = RrtConfig.CanvasHalf - (width * 6f + gap * 5f) * 0.5f + width * 0.5f;
        for (int face = 0; face < RrtSymbols.Count; face++)
        {
            float x = first + (width + gap) * face;
            RectTransform chip = RrtUi.At(frame, "Pay" + face.ToString(), x,
                                          RrtConfig.GamePayRailY, width, 176f);
            RrtUi.Plate(chip, this.Plate(), RrtPalette.WithAlpha(RrtPalette.Surface, 0.9f), 18f);
            RectTransform glyph = RrtUi.Local(chip, "Glyph", 0f, -24f, 112f, 112f);
            RrtWidgets.FaceGlyph(glyph, face, 112f, false);
            RectTransform pay = RrtUi.Local(chip, "Pay", 0f, 58f, width - 16f, 42f);
            RrtUi.Label(pay, this.Font(), RrtText.Pays(this._engine.Cabinet.Payout(face)),
                        RrtConfig.CaptionSize, RrtPalette.Face(face));
        }
    }

    private void BuildControls(RectTransform frame, RrtArt art)
    {
        RectTransform spin = RrtUi.At(frame, "SpinKey", RrtConfig.CanvasHalf,
                                      RrtConfig.GameSpinY,
                                      RrtConfig.GameSpinSize, RrtConfig.GameSpinSize);
        this._spinPlate = RrtUi.Plate(spin, this.Plate(), RrtPalette.Magenta,
                                      RrtConfig.GameSpinSize * 0.5f);
        RectTransform face = RrtUi.Local(spin, "Face", 0f, 0f,
                                         RrtConfig.GameSpinSize, RrtConfig.GameSpinSize);
        RrtUi.Picture(face, art == null ? null : art.RoundFace, Color.white);
        this._spinCaption = RrtUi.Caption(spin, this.Font(), "SPIN", RrtConfig.TitleSize,
                                          RrtPalette.TextHi, RrtConfig.GameSpinSize - 60f, 90f);
        this._spinKey = RrtUi.Press(spin);
        this._spinKey.onClick.AddListener(() => this.PressSpin());
        PointerRouter router = PointerRouter.Instance;
        if (router != null)
        {
            router.Register(spin, this._spinKey, RrtWidgets.LayerScreen);
        }

        Button auto = RrtWidgets.Key(frame, "AutoKey", RrtConfig.GameAutoX, RrtConfig.GameSpinY,
                                     RrtConfig.GameChipWidth, RrtConfig.GameChipHeight,
                                     "AUTO SPIN", RrtPalette.Raised, RrtPalette.TextHi,
                                     RrtWidgets.LayerScreen, () => this.ToggleAuto());
        this._autoCaption = auto.GetComponentInChildren<TextMeshProUGUI>();

        Button quick = RrtWidgets.Key(frame, "QuickKey", RrtConfig.GameQuickX, RrtConfig.GameSpinY,
                                      RrtConfig.GameChipWidth, RrtConfig.GameChipHeight,
                                      this.QuickCaption(), RrtPalette.Raised, RrtPalette.TextHi,
                                      RrtWidgets.LayerScreen, () => this.ToggleQuick());
        this._quickCaption = quick.GetComponentInChildren<TextMeshProUGUI>();
    }

    private string QuickCaption()
    {
        return "QUICK " + RrtText.Switch(RrtStore.QuickSpin);
    }

    private string AutoCaption()
    {
        return "AUTO " + RrtText.Switch(this._auto);
    }

    private void BuildFooter(RectTransform frame)
    {
        RectTransform foot = RrtUi.At(frame, "Foot", RrtConfig.CanvasHalf,
                                      RrtConfig.GameFootY, RrtConfig.WideCard, 56f);
        RrtUi.Label(foot, this.Font(),
                    RrtText.Join("BET " + RrtConfig.Stake.ToString(), "3 LINES", "VIRTUAL CREDITS"),
                    RrtConfig.CaptionSize, RrtPalette.TextSoft);
        RectTransform note = RrtUi.At(frame, "Note", RrtConfig.CanvasHalf,
                                      RrtConfig.GameNoteY, RrtConfig.WideCard, 56f);
        RrtUi.Label(note, this.Font(), "18+  -  NO CASH PRIZES", RrtConfig.CaptionSize,
                    RrtPalette.TextMuted);
    }

    // -- ticks -------------------------------------------------------------------

    private void TickReels()
    {
        if (!this._built)
        {
            return;
        }

        float delta = Time.deltaTime;
        for (int reel = 0; reel < RrtConfig.Reels; reel++)
        {
            RrtReelView view = this._reels[reel];
            if (view == null)
            {
                continue;
            }

            view.Tick(delta);
        }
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
        if (!this.CanSpin())
        {
            this._idleClock = 0f;
            this._autoClock = 0f;
            return;
        }

        if (this._auto)
        {
            this.TickAuto();
            return;
        }

        this._idleClock = this._idleClock + Time.unscaledDeltaTime;
        if (this._idleClock < this.IdleWait())
        {
            return;
        }

        this._idleClock = 0f;
        this.StartSpin();
    }

    private void TickAuto()
    {
        this._autoClock = this._autoClock + Time.unscaledDeltaTime;
        if (this._autoClock < AutoWait)
        {
            return;
        }

        this._autoClock = 0f;
        this.StartSpin();
    }

    private float IdleWait()
    {
        if (this._sessionSpins == 0)
        {
            return RrtConfig.IdleFirst;
        }

        return RrtConfig.IdleLater;
    }

    private void TickReminder()
    {
        RrtApp app = RrtApp.Instance;
        if (app == null || this._modal == null || this._modal.IsOpen)
        {
            return;
        }

        int minutes = RrtStore.Reminder;
        if (minutes <= 0)
        {
            return;
        }

        float due = minutes * 60f * (app.RemindersShown + 1);
        if (app.SessionSeconds < due)
        {
            return;
        }

        app.NoteReminder();
        this.OpenReminder();
    }

    // -- spinning -----------------------------------------------------------------

    private bool CanSpin()
    {
        if (!this._built || this._phase != PhaseIdle)
        {
            return false;
        }

        if (this._modal != null && this._modal.IsOpen)
        {
            return false;
        }

        return true;
    }

    private void PressSpin()
    {
        this._idleClock = 0f;
        if (!this.CanSpin())
        {
            return;
        }

        this.StartSpin();
    }

    private void StartSpin()
    {
        if (this._meter.Running)
        {
            this.StartCoroutine(this.RunLeg());
            return;
        }

        if (RrtStore.Credits < RrtConfig.Stake)
        {
            this.OpenBroke();
            return;
        }

        this.StartCoroutine(this.RunPaidSpin());
    }

    private System.Collections.IEnumerator RunPaidSpin()
    {
        this._phase = PhaseSpinning;
        this.SetSpinEnabled(false);
        RrtStore.SetCredits(RrtStore.Credits - RrtConfig.Stake);
        this._sessionSpins = this._sessionSpins + 1;
        this._sessionStaked = this._sessionStaked + RrtConfig.Stake;
        this.PaintCredits(false);
        this.SetBanner("RUNNING THE CROSSING", RrtPalette.TextSoft);

        RrtSpinReport report = this._engine.SpinPaid();
        yield return this.RunReels(report);

        this._phase = PhaseSettling;
        this.SettlePaid(report);
        yield return this.ShowOutcome(report);
        this.AfterSpin(report);
    }

    private System.Collections.IEnumerator RunLeg()
    {
        this._phase = PhaseSpinning;
        this.SetSpinEnabled(false);
        int multiplier = this._meter.NextMultiplier;
        this.SetBanner(RrtText.Join("DAWN RUN", "LEG " + this._meter.NextMultiplier.ToString(),
                                    RrtText.Times(multiplier)), RrtPalette.Amber);

        RrtSpinReport report = this._engine.SpinFree(multiplier, this._meter.Leg);
        yield return this.RunReels(report);

        this._phase = PhaseSettling;
        this._meter.RecordLeg(report);
        this.SettleFree(report);
        yield return this.ShowOutcome(report);
        this.AfterLeg();
    }

    /// <summary>Start all three columns together and brake them left to right, so the
    /// last reel is always the one still moving when the first two have landed.</summary>
    private System.Collections.IEnumerator RunReels(RrtSpinReport report)
    {
        bool quick = RrtStore.QuickSpin;
        float run = RrtConfig.SpinSeconds;
        float stagger = RrtConfig.StopStagger;
        if (quick)
        {
            run = RrtConfig.SpinSecondsQuick;
            stagger = RrtConfig.StopStaggerQuick;
        }

        for (int reel = 0; reel < RrtConfig.Reels; reel++)
        {
            this._reels[reel].ResetPaint(RrtPalette.Raised);
            this._reels[reel].StartSpin(ReelSpeed);
        }

        yield return new WaitForSeconds(run * 0.45f);

        for (int reel = 0; reel < RrtConfig.Reels; reel++)
        {
            this._reels[reel].BrakeTo(report.Stop(reel), run * 0.55f, 1 + reel);
            if (reel < RrtConfig.Reels - 1)
            {
                yield return new WaitForSeconds(stagger);
            }
        }

        yield return new WaitForSeconds(run * 0.55f + 0.1f);
    }

    private void SettlePaid(RrtSpinReport report)
    {
        RrtApp app = RrtApp.Instance;
        if (app != null)
        {
            app.NoteSpin(RrtConfig.Stake, report);
        }

        RrtStore.CountSpin(RrtConfig.Stake, report.Win);
        this.PayOut(report);
        this.CreditCharms(report);
        this._meter.Charge(this._meter.PipsFor(report, this._engine.WinStreak));
        this.PaintMeter();
        this.NoteMissions(report, true);
    }

    private void SettleFree(RrtSpinReport report)
    {
        RrtApp app = RrtApp.Instance;
        if (app != null)
        {
            app.NoteWin(report);
        }

        this.PayOut(report);
        this.CreditCharms(report);
        this.NoteMissions(report, false);
    }

    private void PayOut(RrtSpinReport report)
    {
        if (report.Win <= 0)
        {
            return;
        }

        this._sessionWon = this._sessionWon + report.Win;
        if (report.Win > this._sessionBestWin)
        {
            this._sessionBestWin = report.Win;
        }

        RrtStore.SetCredits(RrtStore.Credits + report.Win);
    }

    /// <summary>Every paid line credits a shard on its own face. A completed charm pays
    /// and lights a route node, which is the only thing in the game that both rewards and
    /// opens something.</summary>
    private void CreditCharms(RrtSpinReport report)
    {
        for (int line = 0; line < RrtPaytable.Lines; line++)
        {
            int face = report.LineFace(line);
            if (face < 0 || RrtSymbols.IsWild(face))
            {
                continue;
            }

            if (!RrtStore.AddShard(face))
            {
                continue;
            }

            RrtStore.SetCredits(RrtStore.Credits + RrtConfig.CharmReward);
            RrtStore.LightNode();
        }
    }

    private void NoteMissions(RrtSpinReport report, bool paid)
    {
        if (this._missions == null)
        {
            return;
        }

        for (int i = 0; i < this._missions.Length; i++)
        {
            this.NoteMission(i, this._missions[i], report, paid);
        }
    }

    private void NoteMission(int index, RrtMission mission, RrtSpinReport report, bool paid)
    {
        if (RrtStore.MissionClaimed(index))
        {
            return;
        }

        int kind = mission.Kind;
        if (kind == RrtMissions.KindSpins && paid)
        {
            RrtStore.AddMissionProgress(index, 1);
            return;
        }

        if (kind == RrtMissions.KindWins && report.Paid)
        {
            RrtStore.AddMissionProgress(index, 1);
            return;
        }

        if (kind == RrtMissions.KindTeases && report.Tease)
        {
            RrtStore.AddMissionProgress(index, 1);
            return;
        }

        if (kind == RrtMissions.KindCredits && report.Win > 0)
        {
            RrtStore.AddMissionProgress(index, report.Win);
            return;
        }

        if (kind == RrtMissions.KindTopLine && report.BestFace == RrtSymbols.Crest)
        {
            RrtStore.AddMissionProgress(index, 1);
        }
    }

    /// <summary>The dressing of a finished spin: the paying cells light, the banner names
    /// the line and the credit chip counts up, so a number that moved is a number the
    /// player watched move.</summary>
    private System.Collections.IEnumerator ShowOutcome(RrtSpinReport report)
    {
        for (int reel = 0; reel < RrtConfig.Reels; reel++)
        {
            this._reels[reel].PaintWin(report, this.WinCellColour(), RrtPalette.Raised);
        }

        if (report.Paid)
        {
            this.SetBanner(this.WinLine(report), RrtPalette.Amber);
            this.PaintCredits(true);
            yield return new WaitForSeconds(RrtConfig.WinFlashSeconds);
            yield break;
        }

        if (report.Tease && RrtStore.TeaseHighlight)
        {
            this.SetBanner("SO CLOSE", RrtPalette.Cyan);
            yield return new WaitForSeconds(RrtConfig.TeaseSeconds);
            yield break;
        }

        this.ShowIdleBanner();
        yield return new WaitForSeconds(0.25f);
    }

    /// <summary>A paying cell is the resting cell with the light turned up, not a
    /// different object - so a board reads as one board in two states.</summary>
    private Color WinCellColour()
    {
        return RrtPalette.Blend(RrtPalette.Raised, RrtPalette.Amber, 0.42f);
    }

    private string WinLine(RrtSpinReport report)
    {
        int line = report.BestLine;
        string face = RrtSymbols.Name(report.BestFace);
        return RrtText.Join(RrtPaytable.LineName(line) + " PAYS " + report.Win.ToString(), face);
    }

    private void AfterSpin(RrtSpinReport report)
    {
        this._phase = PhaseIdle;
        this.SetSpinEnabled(true);
        if (report.BigWin)
        {
            this.OpenBigWin(report);
            return;
        }

        this.OfferFeature();
    }

    private void AfterLeg()
    {
        this._phase = PhaseIdle;
        this.SetSpinEnabled(true);
        if (this._meter.LegsLeft)
        {
            this.SetBanner(RrtText.Join("DAWN RUN", "LEG " + this._meter.NextMultiplier.ToString(),
                                        RrtText.Times(this._meter.NextMultiplier)), RrtPalette.Amber);
            return;
        }

        this.CloseRun();
    }

    /// <summary>A full meter opens the run. It is OFFERED rather than started, so the
    /// player sees what is about to happen and the review album gets a frame of it.</summary>
    private void OfferFeature()
    {
        if (!this._meter.Ready)
        {
            return;
        }

        this._modal.Open("DAWN RUN",
            RrtText.Lines("THE METER IS FULL.",
                          "THREE FREE LEGS AT X1, X2 AND X3.",
                          "NO STAKE IS TAKEN."),
            "", RrtPalette.Amber, new string[] { "ROLL ON" },
            index => this.BeginRun(), false);
    }

    private void BeginRun()
    {
        this._meter.BeginRun();
        this._sessionRuns = this._sessionRuns + 1;
        RrtApp app = RrtApp.Instance;
        if (app != null)
        {
            app.NoteRun();
        }

        this.CreditRunMission();
        this.PaintMeter();
        this.PaintFeature(true);
        this.SetBanner(RrtText.Join("DAWN RUN", "LEG 1", RrtText.Times(1)), RrtPalette.Amber);
    }

    private void CreditRunMission()
    {
        if (this._missions == null)
        {
            return;
        }

        for (int i = 0; i < this._missions.Length; i++)
        {
            if (this._missions[i].Kind != RrtMissions.KindRuns || RrtStore.MissionClaimed(i))
            {
                continue;
            }

            RrtStore.AddMissionProgress(i, 1);
        }
    }

    private void CloseRun()
    {
        int best = this._meter.BestLegWin;
        int multiplier = this._meter.BestLegMultiplier;
        int total = this._meter.RunTotal;
        this._meter.EndRun();
        this.PaintFeature(false);
        this.PaintMeter();
        this.ShowIdleBanner();
        this._modal.Open("RUN COMPLETE",
            RrtText.Lines("BEST LEG " + best.ToString() + " AT " + RrtText.Times(multiplier),
                          "RUN TOTAL " + total.ToString() + " CREDITS"),
            RrtText.Credits(total), RrtPalette.Amber,
            new string[] { "KEEP GOING", "END RUN" },
            index => this.PickRunReport(index), false);
    }

    private void PickRunReport(int index)
    {
        if (index == 1)
        {
            this.EndRun();
            return;
        }

        this.ShowIdleBanner();
    }

    private void OpenBigWin(RrtSpinReport report)
    {
        this._modal.Open("BIG CROSSING",
            RrtText.Lines(RrtPaytable.LineName(report.BestLine) + " - "
                          + RrtSymbols.Name(report.BestFace) + " X3",
                          RrtPaytable.LineShape(report.BestLine)),
            RrtText.Credits(report.Win), RrtPalette.Amber,
            new string[] { "KEEP GOING", "MENU" },
            index => this.PickBigWin(index), false);
    }

    private void PickBigWin(int index)
    {
        if (index == 1)
        {
            this.LeaveToMenu();
            return;
        }

        this.OfferFeature();
    }

    /// <summary>Out of credits is never a dead end: the cabinet hands over a free top-up
    /// or a way back to the hub, and the player chooses.</summary>
    private void OpenBroke()
    {
        this._modal.Open("COOP EMPTY",
            RrtText.Lines("NO CREDITS LEFT FOR A " + RrtConfig.Stake.ToString() + " STAKE.",
                          "TAKE A FREE REFILL AND CARRY ON."),
            RrtText.Credits(RrtStore.Credits), RrtPalette.Magenta,
            new string[] { "SPIN AGAIN", "MENU" },
            index => this.PickBroke(index), false);
    }

    private void PickBroke(int index)
    {
        if (index == 1)
        {
            this.LeaveToMenu();
            return;
        }

        RrtStore.SetCredits(RrtStore.Credits + RrtConfig.Refill);
        this.PaintCredits(true);
        this.ShowIdleBanner();
    }

    private void OpenPause()
    {
        if (this._modal.IsOpen)
        {
            return;
        }

        this._modal.Open("RUN PAUSED",
            RrtText.Lines("SPINS " + this._sessionSpins.ToString()
                          + "   BEST LINE " + this._sessionBestWin.ToString(),
                          "METER " + RrtText.OutOf(this._meter.Pips, this._meter.Size)),
            "", RrtPalette.Cyan,
            new string[] { "RESUME", "END RUN", "MENU" },
            index => this.PickPause(index), true);
    }

    private void PickPause(int index)
    {
        if (index == 1)
        {
            this.EndRun();
            return;
        }

        if (index == 2)
        {
            this.LeaveToMenu();
        }
    }

    private void OpenReminder()
    {
        RrtApp app = RrtApp.Instance;
        if (app == null)
        {
            return;
        }

        this._modal.Open("TIME CHECK",
            RrtText.Lines("YOU HAVE BEEN PLAYING " + RrtText.Clock(app.SessionSeconds) + ".",
                          this._sessionSpins.ToString() + " SPINS, "
                          + this._sessionStaked.ToString() + " CREDITS STAKED.",
                          "VIRTUAL CREDITS ONLY - NO CASH PRIZES."),
            "", RrtPalette.Cyan,
            new string[] { "KEEP GOING", "MENU" },
            index => this.PickReminder(index), true);
    }

    private void PickReminder(int index)
    {
        if (index == 1)
        {
            this.LeaveToMenu();
        }
    }

    // -- leaving ---------------------------------------------------------------

    private void EndRun()
    {
        this.RecordSitting();
        RrtApp app = RrtApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenResult();
    }

    private void LeaveToMenu()
    {
        this.RecordSitting();
        RrtApp app = RrtApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenMenu();
    }

    private void RecordSitting()
    {
        RrtApp app = RrtApp.Instance;
        if (app == null)
        {
            return;
        }

        app.RecordRun(this._sessionSpins, this._sessionStaked, this._sessionWon,
                      this._sessionBestWin, this._sessionRuns, this._engine.Cabinet.Name);
    }

    // -- painting ----------------------------------------------------------------

    private void SetSpinEnabled(bool enabled)
    {
        if (this._spinKey != null)
        {
            this._spinKey.interactable = enabled;
        }

        if (this._spinPlate == null)
        {
            return;
        }

        if (enabled)
        {
            this._spinPlate.color = RrtPalette.Magenta;
            RrtText.Tint(this._spinCaption, RrtPalette.TextHi);
            return;
        }

        this._spinPlate.color = RrtPalette.Dim;
        RrtText.Tint(this._spinCaption, RrtPalette.TextMuted);
    }

    private void ToggleAuto()
    {
        this._auto = !this._auto;
        this._autoClock = 0f;
        RrtText.Set(this._autoCaption, this.AutoCaption());
        RrtText.Tint(this._autoCaption, this._auto ? RrtPalette.Amber : RrtPalette.TextHi);
    }

    private void ToggleQuick()
    {
        RrtStore.SetQuickSpin(!RrtStore.QuickSpin);
        RrtText.Set(this._quickCaption, this.QuickCaption());
        RrtText.Tint(this._quickCaption, RrtStore.QuickSpin ? RrtPalette.Amber : RrtPalette.TextHi);
    }

    private void PaintCredits(bool animate)
    {
        int target = RrtStore.Credits;
        if (!animate || this._creditLabel == null)
        {
            RrtText.Set(this._creditLabel, RrtText.Credits(target));
            this._shownCredits = target;
            return;
        }

        this.StartCoroutine(RrtUi.CountUp(this._creditLabel, this._shownCredits, target,
                                          RrtConfig.CountUpSeconds));
        this.StartCoroutine(RrtUi.Punch(this._creditChip, 0.08f, 0.3f));
        this._shownCredits = target;
    }

    private void PaintMeter()
    {
        RrtUi.SetMeter(this._meterFill, this._meter.Share);
        RrtText.Set(this._legLabel, RrtText.OutOf(this._meter.Pips, this._meter.Size));
        if (this._meter.Running)
        {
            RrtText.Set(this._meterLabel, "DAWN RUN  LEG " + this._meter.Leg.ToString());
            return;
        }

        if (this._meter.Ready)
        {
            RrtText.Set(this._meterLabel, "DAWN RUN READY");
            return;
        }

        RrtText.Set(this._meterLabel, "FEATHER METER");
    }

    /// <summary>The feature repaints the frame amber, so a free leg is a visibly different
    /// screen rather than the same board with a different number on it.</summary>
    private void PaintFeature(bool on)
    {
        if (this._frameRim == null)
        {
            return;
        }

        if (on)
        {
            this._frameRim.color = RrtPalette.Amber;
            return;
        }

        this._frameRim.color = this.FrameColour();
    }

    /// <summary>The frame wears whichever charm skin is equipped, so a reward earned in
    /// the collection is visible on the screen the game is played on.</summary>
    private Color FrameColour()
    {
        return RrtPalette.Frame(RrtStore.Skin);
    }

    private void SetBanner(string text, Color colour)
    {
        RrtText.Set(this._bannerLabel, text);
        RrtText.Tint(this._bannerLabel, colour);
    }

    private void ShowIdleBanner()
    {
        this.SetBanner("TAP SPIN TO START THE RUN", RrtPalette.TextHi);
    }

    private Sprite Plate()
    {
        RrtArt art = RrtArt.Instance;
        if (art == null)
        {
            return null;
        }

        return art.Plate;
    }

    private TMP_FontAsset Font()
    {
        RrtArt art = RrtArt.Instance;
        if (art == null)
        {
            return null;
        }

        return art.Font;
    }
}
