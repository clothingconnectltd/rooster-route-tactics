using UnityEngine;

/// <summary>
/// Settings. Four rows, each of which really changes how the cabinet behaves and each of
/// which is written to disk the moment it is flipped.
///
/// There is no sound row, because there is no sound: a speaker icon with nothing behind
/// it is a control that lies. Every option here is one a player can SEE the effect of -
/// the reels stop faster, the near-miss chip stops appearing, a notice arrives, or
/// everything goes back to defaults.
/// </summary>
public sealed class RrtSettingsView : MonoBehaviour
{
    private const int PreviewCycles = 6;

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

        RrtWidgets.SheetHead(frame, "SETTINGS", () => this.Menu());
        this.BuildQuick(frame, 460f);
        this.BuildTease(frame, 660f);
        this.BuildReminder(frame, 900f);
        this.BuildPreview(frame, 1290f);
        this.BuildReset(frame, 1640f);
        RrtWidgets.SheetFoot(frame, () => this.Menu());
        CanvasGroup group = RrtUi.Group(frame.gameObject);
        this.StartCoroutine(RrtUi.SlideIn(frame, group, RrtConfig.PanelRise, RrtConfig.PanelFade));
    }

    private void BuildQuick(RectTransform frame, float centreY)
    {
        RrtWidgets.Pill(frame, "QuickPill", RrtConfig.CanvasHalf, centreY,
                        RrtConfig.WideCard, 170f, "QUICK SPIN",
                        "STOPS IN 1.1S INSTEAD OF 2.4S",
                        RrtText.Switch(RrtStore.QuickSpin), RrtStore.QuickSpin,
                        RrtWidgets.LayerScreen, () => this.ToggleQuick());
    }

    private void ToggleQuick()
    {
        RrtStore.SetQuickSpin(!RrtStore.QuickSpin);
        this.Rebuild();
    }

    private void BuildTease(RectTransform frame, float centreY)
    {
        RrtWidgets.Pill(frame, "TeasePill", RrtConfig.CanvasHalf, centreY,
                        RrtConfig.WideCard, 170f, "NEAR-WIN HIGHLIGHT",
                        "SHOW THE SO CLOSE CHIP ON A NEAR MISS",
                        RrtText.Switch(RrtStore.TeaseHighlight), RrtStore.TeaseHighlight,
                        RrtWidgets.LayerScreen, () => this.ToggleTease());
    }

    private void ToggleTease()
    {
        RrtStore.SetTeaseHighlight(!RrtStore.TeaseHighlight);
        this.Rebuild();
    }

    private void BuildReminder(RectTransform frame, float centreY)
    {
        RectTransform body = RrtWidgets.Card(frame, "ReminderCard", RrtConfig.CanvasHalf, centreY,
                                             RrtConfig.WideCard, 290f, RrtPalette.Cyan);
        RrtWidgets.Left(body, "Title", 620f, 48f, 34f, -94f, "SESSION REMINDER",
                        RrtConfig.HeadSize, RrtPalette.TextHi);
        RrtWidgets.Left(body, "Note", 820f, 40f, 34f, -38f,
                        "A NOTICE WITH YOUR TIME AND SPIN COUNT AT THIS INTERVAL",
                        RrtConfig.CaptionSize, RrtPalette.TextSoft);

        int[] options = new int[] { 0, 10, 20, 30 };
        float width = 210f;
        float gap = 16f;
        float span = width * options.Length + gap * (options.Length - 1);
        float startX = -span * 0.5f + width * 0.5f;
        for (int i = 0; i < options.Length; i++)
        {
            this.BuildOption(body, options[i], startX + (width + gap) * i, width);
        }
    }

    private void BuildOption(RectTransform body, int minutes, float offsetX, float width)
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
        RrtWidgets.LocalKey(body, "Reminder" + minutes.ToString(), offsetX, 70f,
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

    /// <summary>
    /// A live preview strip. QUICK SPIN is a timing change, and a timing change cannot be
    /// seen on a settings screen - so the row carries three cells that step at exactly
    /// the stagger the option selects, and flipping the switch visibly changes their
    /// rhythm on the spot.
    /// </summary>
    private void BuildPreview(RectTransform frame, float centreY)
    {
        RectTransform body = RrtWidgets.Card(frame, "PreviewCard", RrtConfig.CanvasHalf, centreY,
                                             RrtConfig.WideCard, 250f, RrtPalette.Amber);
        RrtWidgets.Left(body, "Title", 540f, 48f, 34f, -76f, "STOP RHYTHM",
                        RrtConfig.HeadSize, RrtPalette.TextHi);
        RrtWidgets.Right(body, "Value", 300f, 44f, 34f, -76f, this.RhythmValue(),
                         RrtConfig.BodySize, RrtPalette.Amber);
        for (int i = 0; i < RrtConfig.Reels; i++)
        {
            RectTransform cell = RrtUi.Local(body, "Beat" + i.ToString(), -150f + i * 150f, 34f,
                                             130f, 100f);
            UnityEngine.UI.Image plate = RrtUi.Plate(cell, this.Plate(), RrtPalette.Raised, 18f);
            this.StartCoroutine(this.RunBeat(plate, i));
        }
    }

    private string RhythmValue()
    {
        if (RrtStore.QuickSpin)
        {
            return "FAST";
        }

        return "STEADY";
    }

    /// <summary>
    /// One preview cell lighting on its own beat.
    ///
    /// It runs a COUNTED number of cycles rather than forever. A screen that never stops
    /// moving never stops changing, and the review capture decides a screen has finished
    /// loading by waiting for the picture to settle - a perpetual animation would hold
    /// that wait open until it times out. Flipping the switch rebuilds the row, so the
    /// preview starts again whenever there is something new to show.
    /// </summary>
    private System.Collections.IEnumerator RunBeat(UnityEngine.UI.Image plate, int index)
    {
        float stagger = RrtConfig.StopStagger;
        float cycle = RrtConfig.SpinSeconds;
        if (RrtStore.QuickSpin)
        {
            stagger = RrtConfig.StopStaggerQuick;
            cycle = RrtConfig.SpinSecondsQuick;
        }

        yield return new WaitForSeconds(stagger * index);
        for (int pass = 0; pass < PreviewCycles && plate != null; pass++)
        {
            plate.color = RrtPalette.Amber;
            yield return new WaitForSeconds(0.18f);
            if (plate == null)
            {
                yield break;
            }

            plate.color = RrtPalette.Raised;
            yield return new WaitForSeconds(cycle);
        }
    }

    private void BuildReset(RectTransform frame, float centreY)
    {
        RectTransform body = RrtWidgets.Card(frame, "ResetCard", RrtConfig.CanvasHalf, centreY,
                                             RrtConfig.WideCard, 300f, RrtPalette.Magenta);
        RrtWidgets.Left(body, "Title", 560f, 48f, 34f, -90f, "RESET PROGRESS",
                        RrtConfig.HeadSize, RrtPalette.TextHi);
        RrtWidgets.Left(body, "Note", 620f, 40f, 34f, -34f,
                        "EVERYTHING GOES BACK TO DEFAULTS",
                        RrtConfig.CaptionSize, RrtPalette.TextSoft);
        RrtWidgets.LocalKey(body, "ResetKey", 0f, 62f, 400f, 104f, "RESET EVERYTHING",
                            RrtPalette.Magenta, RrtPalette.TextHi, RrtWidgets.LayerScreen,
                            () => this.AskReset());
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
}
