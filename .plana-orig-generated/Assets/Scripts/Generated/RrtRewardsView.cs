using TMPro;
using UnityEngine;

/// <summary>
/// The daily crate ladder: seven steps, climbed one a day.
///
/// The rule is stated on the screen rather than discovered - miss a day and the ladder
/// restarts at the first step - so a player who comes back after a week knows why their
/// hundred credits are not a thousand. Today's step is raised, past steps are marked and
/// future ones are drained.
/// </summary>
public sealed class RrtRewardsView : MonoBehaviour
{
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
        PointerRouter router = PointerRouter.Instance;
        if (router != null)
        {
            router.UnregisterUnder(this.transform);
        }

        RrtUi.Clear(this.transform);
    }

    private void Build()
    {
        RrtStore.EnsureReady();
        RrtArt art = RrtArt.Instance;
        RectTransform frame = RrtWidgets.Screen(this.transform,
            art == null ? null : art.BgMain,
            RrtPalette.WithAlpha(RrtPalette.Ink, 0.68f));

        RrtWidgets.SheetHead(frame, "DAILY CRATE", () => this.Menu());
        this.BuildLadder(frame);
        this.BuildClaim(frame);
        this.BuildRule(frame);
        RrtWidgets.SheetFoot(frame, () => this.Menu());
        CanvasGroup group = RrtUi.Group(frame.gameObject);
        this.StartCoroutine(RrtUi.SlideIn(frame, group, RrtConfig.PanelRise, RrtConfig.PanelFade));
    }

    private void BuildLadder(RectTransform frame)
    {
        int step = RrtStore.CrateStep;
        float width = 128f;
        float gap = 14f;
        float span = width * RrtConfig.CrateDays + gap * (RrtConfig.CrateDays - 1);
        float startX = RrtConfig.CanvasHalf - span * 0.5f + width * 0.5f;
        for (int i = 0; i < RrtConfig.CrateDays; i++)
        {
            this.BuildDay(frame, i, step, startX + (width + gap) * i, width);
        }
    }

    private void BuildDay(RectTransform frame, int index, int step, float centreX, float width)
    {
        bool past = index < step;
        bool today = index == step;
        float height = 230f;
        float centreY = 560f;
        if (today)
        {
            height = 270f;
            centreY = 548f;
        }

        Color rim = RrtPalette.Locked;
        Color ink = RrtPalette.TextMuted;
        Color value = RrtPalette.TextMuted;
        if (past)
        {
            rim = RrtPalette.Positive;
            ink = RrtPalette.TextSoft;
            value = RrtPalette.Positive;
        }

        if (today)
        {
            rim = RrtPalette.Amber;
            ink = RrtPalette.TextHi;
            value = RrtPalette.Amber;
        }

        RectTransform body = RrtWidgets.Card(frame, "Day" + index.ToString(), centreX, centreY,
                                             width, height, rim);
        RectTransform day = RrtUi.Local(body, "Day", 0f, -height * 0.28f, width - 26f, 44f);
        RrtUi.Label(day, this.Font(), "DAY " + (index + 1).ToString(), RrtConfig.CaptionSize, ink);
        RectTransform amount = RrtUi.Local(body, "Amount", 0f, 0f, width - 20f, 56f);
        RrtUi.Label(amount, this.Font(), RrtText.Credits(RrtConfig.CrateAmount(index)),
                    RrtConfig.BodySize, value);
        RectTransform mark = RrtUi.Local(body, "Mark", 0f, height * 0.28f, width - 26f, 40f);
        RrtUi.Label(mark, this.Font(), this.DayMark(past, today), RrtConfig.CaptionSize, value);
    }

    private string DayMark(bool past, bool today)
    {
        if (past)
        {
            return "TAKEN";
        }

        if (today)
        {
            return "TODAY";
        }

        return "LATER";
    }

    private void BuildClaim(RectTransform frame)
    {
        if (RrtStore.CrateClaimedToday)
        {
            RrtWidgets.EmptyState(frame, "Claimed", RrtConfig.CanvasHalf, 880f,
                                  RrtConfig.WideCard, 230f,
                                  "COME BACK TOMORROW", "NEXT CRATE AT DAWN");
            return;
        }

        RectTransform note = RrtUi.At(frame, "ClaimNote", RrtConfig.CanvasHalf, 800f, 960f, 56f);
        RrtUi.Label(note, this.Font(),
                    RrtText.Credits(RrtConfig.CrateAmount(RrtStore.CrateStep)) + " CREDITS WAITING",
                    RrtConfig.BodySize, RrtPalette.TextSoft);
        RrtWidgets.Key(frame, "ClaimKey", RrtConfig.CanvasHalf, 930f, 520f, 150f, "CLAIM",
                       RrtPalette.Amber, RrtPalette.Ink, RrtWidgets.LayerScreen,
                       () => this.Claim());
    }

    private void Claim()
    {
        if (RrtStore.CrateClaimedToday)
        {
            return;
        }

        RrtStore.SetCredits(RrtStore.Credits + RrtConfig.CrateAmount(RrtStore.CrateStep));
        RrtStore.ClaimCrate();
        this.Rebuild();
    }

    private void BuildRule(RectTransform frame)
    {
        RectTransform body = RrtWidgets.Card(frame, "RuleCard", RrtConfig.CanvasHalf, 1260f,
                                             RrtConfig.WideCard, 280f, RrtPalette.Cyan);
        RrtWidgets.Left(body, "Title", 620f, 48f, 34f, -88f, "HOW THE LADDER WORKS",
                        RrtConfig.HeadSize, RrtPalette.TextHi);
        RectTransform text = RrtUi.Local(body, "Text", 0f, 30f, RrtConfig.WideCard - 90f, 150f);
        RrtUi.Label(text, this.Font(),
                    RrtText.Lines("ONE CRATE A DAY, CLIMBING TO 1000 CREDITS.",
                                  "MISS A DAY AND THE LADDER RESTARTS AT DAY 1.",
                                  "CREDITS ARE VIRTUAL - THERE IS NOTHING TO BUY."),
                    RrtConfig.CaptionSize, RrtPalette.TextSoft);

        RectTransform hand = RrtUi.At(frame, "InHand", RrtConfig.CanvasHalf, 1500f, 960f, 56f);
        RrtUi.Label(hand, this.Font(),
                    RrtText.Join("CREDITS IN HAND", RrtText.Credits(RrtStore.Credits)),
                    RrtConfig.BodySize, RrtPalette.Amber);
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
