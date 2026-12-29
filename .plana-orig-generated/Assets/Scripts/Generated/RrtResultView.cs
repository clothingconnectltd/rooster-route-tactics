using TMPro;
using UnityEngine;

/// <summary>
/// The run report: what a sitting at the cabinet came to.
///
/// A slot round never ends by itself, so this screen is reached by CHOOSING to end a run
/// from the pause card - and it is the one place the whole sitting is added up. It reads
/// entirely from figures the game recorded BEFORE it was shown, so the card is right on
/// the very first frame anyone sees of it.
/// </summary>
public sealed class RrtResultView : MonoBehaviour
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
        RrtApp app = RrtApp.Instance;
        RrtArt art = RrtArt.Instance;
        RectTransform frame = RrtWidgets.Screen(this.transform,
            art == null ? null : art.BgGame,
            RrtPalette.WithAlpha(RrtPalette.Ink, 0.74f));

        int spins = 0;
        int staked = 0;
        int won = 0;
        int best = 0;
        int runs = 0;
        string cabinet = RrtCabinet.At(0).Name;
        if (app != null)
        {
            spins = app.LastSpins;
            staked = app.LastStaked;
            won = app.LastWon;
            best = app.LastBestWin;
            runs = app.LastRuns;
            if (app.LastCabinet.Length > 0)
            {
                cabinet = app.LastCabinet;
            }
        }

        this.BuildHead(frame, cabinet, spins);
        this.BuildFigure(frame, won);
        this.BuildStats(frame, spins, best, runs, staked);
        this.BuildLedger(frame, won);
        this.BuildKeys(frame);
        CanvasGroup group = RrtUi.Group(frame.gameObject);
        this.StartCoroutine(RrtUi.SlideIn(frame, group, RrtConfig.PanelRise, RrtConfig.PanelFade));
    }

    private void BuildHead(RectTransform frame, string cabinet, int spins)
    {
        RectTransform head = RrtUi.At(frame, "Head", RrtConfig.CanvasHalf, 320f, 960f, 110f);
        RrtUi.Label(head, this.Font(), this.Headline(spins), RrtConfig.TitleSize, RrtPalette.TextHi);
        RectTransform note = RrtUi.At(frame, "HeadNote", RrtConfig.CanvasHalf, 430f, 960f, 60f);
        RrtUi.Label(note, this.Font(), cabinet, RrtConfig.BodySize, RrtPalette.TextSoft);
    }

    /// <summary>The headline is about the SITTING, not about winning: a slot has no lose
    /// state, and calling a quiet run a defeat would be a lie the player can check.</summary>
    private string Headline(int spins)
    {
        if (spins <= 0)
        {
            return "RUN CLOSED";
        }

        return "CROSSING LOGGED";
    }

    private void BuildFigure(RectTransform frame, int won)
    {
        RectTransform body = RrtWidgets.Card(frame, "WonCard", RrtConfig.CanvasHalf, 660f,
                                             RrtConfig.WideCard, 260f, RrtPalette.Amber);
        RectTransform label = RrtUi.Local(body, "Label", 0f, -66f, 820f, 50f);
        RrtUi.Label(label, this.Font(), "CREDITS WON THIS RUN", RrtConfig.BodySize, RrtPalette.TextSoft);
        RectTransform figure = RrtUi.Local(body, "Value", 0f, 36f, 820f, 110f);
        RrtUi.Label(figure, this.Font(), RrtText.Credits(won), RrtConfig.DisplaySize, RrtPalette.Amber);
    }

    private void BuildStats(RectTransform frame, int spins, int best, int runs, int staked)
    {
        float width = 300f;
        RrtWidgets.StatCard(frame, "StatSpins", 196f, 980f, width, 200f,
                            spins.ToString(), "SPINS", RrtPalette.Cyan);
        RrtWidgets.StatCard(frame, "StatBest", RrtConfig.CanvasHalf, 980f, width, 200f,
                            best.ToString(), "BEST LINE", RrtPalette.Amber);
        RrtWidgets.StatCard(frame, "StatRuns", 884f, 980f, width, 200f,
                            runs.ToString(), "DAWN RUNS", RrtPalette.Magenta);
        RectTransform note = RrtUi.At(frame, "StakedNote", RrtConfig.CanvasHalf, 1140f, 960f, 56f);
        RrtUi.Label(note, this.Font(),
                    RrtText.Join("STAKED " + staked.ToString(), "VIRTUAL CREDITS ONLY"),
                    RrtConfig.CaptionSize, RrtPalette.TextMuted);
    }

    private void BuildLedger(RectTransform frame, int won)
    {
        RectTransform body = RrtWidgets.Card(frame, "LedgerCard", RrtConfig.CanvasHalf, 1390f,
                                             RrtConfig.WideCard, 300f, RrtPalette.Cyan);
        RrtWidgets.Left(body, "Title", 620f, 48f, 34f, -98f, "THE LEDGER",
                        RrtConfig.HeadSize, RrtPalette.TextHi);
        RrtWidgets.Left(body, "BestLabel", 520f, 42f, 34f, -26f, "BEST RUN POSTED",
                        RrtConfig.BodySize, RrtPalette.TextSoft);
        RrtWidgets.Right(body, "BestValue", 300f, 42f, 34f, -26f,
                         RrtText.Credits(RrtStore.BestRun), RrtConfig.BodySize, RrtPalette.Amber);
        RrtWidgets.Left(body, "CreditLabel", 520f, 42f, 34f, 36f, "CREDITS IN HAND",
                        RrtConfig.BodySize, RrtPalette.TextSoft);
        RrtWidgets.Right(body, "CreditValue", 300f, 42f, 34f, 36f,
                         RrtText.Credits(RrtStore.Credits), RrtConfig.BodySize, RrtPalette.Amber);
        if (won < RrtStore.BestRun)
        {
            return;
        }

        RectTransform flag = RrtUi.Local(body, "Flag", 0f, 100f, 820f, 40f);
        RrtUi.Label(flag, this.Font(), "A NEW BEST RUN IS ON THE BOARD",
                    RrtConfig.CaptionSize, RrtPalette.Positive);
    }

    private void BuildKeys(RectTransform frame)
    {
        RrtWidgets.Slab(frame, "AgainKey", RrtConfig.CanvasHalf, 1700f,
                        "SPIN AGAIN", RrtWidgets.LayerScreen, () => this.Again());
        RrtWidgets.Key(frame, "MenuKey", RrtConfig.CanvasHalf, 1910f, 420f, 132f, "MENU",
                       RrtPalette.Raised, RrtPalette.TextHi, RrtWidgets.LayerScreen,
                       () => this.Menu());
        RectTransform note = RrtUi.At(frame, "Note", RrtConfig.CanvasHalf, 2090f, 960f, 56f);
        RrtUi.Label(note, this.Font(), "18+  -  NO CASH PRIZES  -  NO DEPOSITS",
                    RrtConfig.CaptionSize, RrtPalette.TextMuted);
    }

    private void Again()
    {
        RrtApp app = RrtApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenGame();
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
