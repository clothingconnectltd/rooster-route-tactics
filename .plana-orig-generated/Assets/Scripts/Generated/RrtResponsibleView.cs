using TMPro;
using UnityEngine;

/// <summary>
/// Responsible play: the 18+ statement, what this app is and is not, the live session,
/// the reminder interval and a way to wipe everything.
///
/// The session card reads the real clock, the real spin count and the real credits
/// staked, so a player checking how long they have been at it gets an answer rather than
/// a slogan.
/// </summary>
public sealed class RrtResponsibleView : MonoBehaviour
{
    private RrtModal _modal;

    private void OnEnable()
    {
        this.Rebuild();
    }

    private void Rebuild()
    {
        this.Clear();
        this.Build();
    }

    private void Clear()
    {
        this._modal = this.EnsureModal();
        this._modal.Close();
        PointerRouter router = PointerRouter.Instance;
        if (router != null)
        {
            router.UnregisterUnder(this.transform);
        }

        RrtUi.Clear(this.transform);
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

    private void Build()
    {
        RrtStore.EnsureReady();
        RrtArt art = RrtArt.Instance;
        RectTransform frame = RrtWidgets.Screen(this.transform,
            art == null ? null : art.BgMain,
            RrtPalette.WithAlpha(RrtPalette.Ink, 0.72f));

        RrtWidgets.SheetHead(frame, "RESPONSIBLE", () => this.Menu());
        this.BuildStatement(frame);
        this.BuildSession(frame);
        this.BuildReminder(frame);
        this.BuildReset(frame);
        RrtWidgets.SheetFoot(frame, () => this.Menu());
        CanvasGroup group = RrtUi.Group(frame.gameObject);
        this.StartCoroutine(RrtUi.SlideIn(frame, group, RrtConfig.PanelRise, RrtConfig.PanelFade));
    }

    private void BuildStatement(RectTransform frame)
    {
        RectTransform body = RrtWidgets.Card(frame, "Statement", RrtConfig.CanvasHalf, 500f,
                                             RrtConfig.WideCard, 340f, RrtPalette.Cyan);
        RectTransform badge = RrtUi.Local(body, "Badge", -360f, -96f, 150f, 110f);
        RrtUi.Plate(badge, this.Plate(), RrtPalette.Cyan, 20f);
        RectTransform badgeText = RrtUi.Local(badge, "Text", 0f, 0f, 130f, 76f);
        RrtUi.Label(badgeText, this.Font(), "18+", RrtConfig.TitleSize, RrtPalette.Ink);
        RrtWidgets.Left(body, "Head", 500f, 48f, 280f, -96f, "SOCIAL CASINO",
                        RrtConfig.HeadSize, RrtPalette.TextHi);
        RectTransform text = RrtUi.Local(body, "Text", 0f, 58f, RrtConfig.WideCard - 90f, 180f);
        RrtUi.Label(text, this.Font(),
                    RrtText.Lines("VIRTUAL CREDITS ONLY. NO CASH PRIZES.",
                                  "NO DEPOSITS, NO WITHDRAWALS, NO PAYMENTS.",
                                  "THIS APP OFFERS NO REAL-MONEY GAMBLING."),
                    RrtConfig.CaptionSize, RrtPalette.TextSoft);
    }

    /// <summary>The live session, read from the app root rather than recomputed, so this
    /// card and the time-check notice can never disagree.</summary>
    private void BuildSession(RectTransform frame)
    {
        RrtApp app = RrtApp.Instance;
        float seconds = 0f;
        int spins = 0;
        int staked = 0;
        if (app != null)
        {
            seconds = app.SessionSeconds;
            spins = app.SessionSpins;
            staked = app.SessionStaked;
        }

        RectTransform body = RrtWidgets.Card(frame, "Session", RrtConfig.CanvasHalf, 840f,
                                             RrtConfig.WideCard, 260f, RrtPalette.Amber);
        RrtWidgets.Left(body, "Title", 620f, 48f, 34f, -80f, "THIS SESSION",
                        RrtConfig.HeadSize, RrtPalette.TextHi);
        float pitch = 290f;
        this.BuildSessionStat(body, "ClockStat", -pitch, RrtText.Clock(seconds), "TIME", RrtPalette.Cyan);
        this.BuildSessionStat(body, "SpinStat", 0f, spins.ToString(), "SPINS", RrtPalette.TextHi);
        this.BuildSessionStat(body, "StakeStat", pitch, staked.ToString(), "STAKED", RrtPalette.Amber);
    }

    private void BuildSessionStat(RectTransform body, string name, float offsetX,
                                  string value, string label, Color accent)
    {
        RectTransform rect = RrtUi.Local(body, name, offsetX, 40f, 270f, 120f);
        RrtUi.Plate(rect, this.Plate(), RrtPalette.Raised, RrtConfig.ChipRadius);
        RectTransform figure = RrtUi.Local(rect, "Value", 0f, -16f, 240f, 56f);
        RrtUi.Label(figure, this.Font(), value, RrtConfig.ValueSize, accent);
        RectTransform caption = RrtUi.Local(rect, "Label", 0f, 34f, 240f, 38f);
        RrtUi.Label(caption, this.Font(), label, RrtConfig.CaptionSize, RrtPalette.TextSoft);
    }

    /// <summary>The reminder interval, mirrored from settings so the two screens can
    /// never say different things.</summary>
    private void BuildReminder(RectTransform frame)
    {
        RectTransform body = RrtWidgets.Card(frame, "Reminder", RrtConfig.CanvasHalf, 1170f,
                                             RrtConfig.WideCard, 290f, RrtPalette.Cyan);
        RrtWidgets.Left(body, "Title", 620f, 48f, 34f, -94f, "SESSION REMINDER",
                        RrtConfig.HeadSize, RrtPalette.TextHi);
        RrtWidgets.Left(body, "Note", 820f, 40f, 34f, -38f,
                        "A NOTICE WITH YOUR TIME AND SPIN COUNT AT THE CHOSEN INTERVAL",
                        RrtConfig.CaptionSize, RrtPalette.TextSoft);

        int[] options = new int[] { 0, 10, 20, 30 };
        float width = 210f;
        float gap = 16f;
        float span = width * options.Length + gap * (options.Length - 1);
        float startX = -span * 0.5f + width * 0.5f;
        for (int i = 0; i < options.Length; i++)
        {
            this.BuildOption(body, options[i], startX + (width + gap) * i, 70f, width);
        }
    }

    private void BuildOption(RectTransform body, int minutes, float offsetX, float offsetDown, float width)
    {
        bool on = RrtStore.Reminder == minutes;
        Color face = RrtPalette.Raised;
        Color ink = RrtPalette.TextHi;
        if (on)
        {
            face = RrtPalette.Cyan;
            ink = RrtPalette.Ink;
        }

        int captured = minutes;
        RrtWidgets.LocalKey(body, "Reminder" + minutes.ToString(), offsetX, offsetDown,
                            width, 104f, this.OptionCaption(minutes), face, ink,
                            RrtWidgets.LayerScreen, () => this.SetReminder(captured));
    }

    private string OptionCaption(int minutes)
    {
        if (minutes <= 0)
        {
            return "OFF";
        }

        return minutes.ToString() + " MIN";
    }

    private void SetReminder(int minutes)
    {
        RrtStore.SetReminder(minutes);
        this.Rebuild();
    }

    private void BuildReset(RectTransform frame)
    {
        RectTransform body = RrtWidgets.Card(frame, "ResetCard", RrtConfig.CanvasHalf, 1545f,
                                             RrtConfig.WideCard, 300f, RrtPalette.Magenta);
        RrtWidgets.Left(body, "Title", 560f, 48f, 34f, -90f, "RESET PROGRESS",
                        RrtConfig.HeadSize, RrtPalette.TextHi);
        RrtWidgets.Left(body, "Note", 560f, 40f, 34f, -34f,
                        "CREDITS, CHARMS, TASKS AND THE LANE GO BACK TO DEFAULTS",
                        RrtConfig.CaptionSize, RrtPalette.TextSoft);
        RrtWidgets.LocalKey(body, "ResetKey", 0f, 62f, 400f, 104f, "RESET EVERYTHING",
                            RrtPalette.Magenta, RrtPalette.TextHi, RrtWidgets.LayerScreen,
                            () => this.AskReset());

        if (!RrtStore.Recovered)
        {
            return;
        }

        RectTransform warn = RrtUi.At(frame, "Recovered", RrtConfig.CanvasHalf, 1770f, 960f, 90f);
        RrtUi.Label(warn, this.Font(),
                    RrtText.Lines("SAVED PROGRESS COULD NOT BE READ.",
                                  "A FRESH ROOST WAS STARTED."),
                    RrtConfig.CaptionSize, RrtPalette.Amber);
    }

    private void AskReset()
    {
        this._modal.Open("RESET EVERYTHING",
            RrtText.Lines("CREDITS, CHARMS, TASKS, CABINETS AND THE LANE",
                          "ALL GO BACK TO DEFAULTS. THIS CANNOT BE UNDONE."),
            "", RrtPalette.Magenta,
            new string[] { "RESET", "KEEP MY PROGRESS" },
            index => this.PickReset(index), true);
    }

    private void PickReset(int index)
    {
        if (index != 0)
        {
            return;
        }

        RrtStore.Reset();
        RrtApp app = RrtApp.Instance;
        if (app != null)
        {
            app.SelectCabinet(0);
        }

        this.Menu();
    }

    private void Menu()
    {
        RrtApp app = RrtApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenMenu();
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
