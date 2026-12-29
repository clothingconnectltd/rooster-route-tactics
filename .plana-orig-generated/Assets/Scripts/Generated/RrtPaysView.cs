using TMPro;
using UnityEngine;

/// <summary>
/// The pay table: every face, what three of it pays on the cabinet in play, how many
/// stops of it each strip carries, and what the three lines are.
///
/// The stop counts are read back out of the live strips rather than restated from the
/// design, so the composition a player reads here is the composition being played. The
/// screen also says plainly what the game is: virtual credits, no cash prizes, no odds
/// and no return figure claimed anywhere.
/// </summary>
public sealed class RrtPaysView : MonoBehaviour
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
            RrtPalette.WithAlpha(RrtPalette.Ink, 0.7f));

        int index = RrtStore.Cabinet;
        RrtCabinet cabinet = RrtCabinet.At(index);
        RrtStrip strip = new RrtStrip().Init(cabinet, this.Seed(), index);

        RrtWidgets.SheetHead(frame, "PAY TABLE", () => this.Menu());
        RectTransform note = RrtUi.At(frame, "Cabinet", RrtConfig.CanvasHalf, 330f, 960f, 56f);
        RrtUi.Label(note, this.Font(),
                    RrtText.Join(cabinet.Name, "BET " + RrtConfig.Stake.ToString(), "3 LINES"),
                    RrtConfig.BodySize, RrtPalette.TextSoft);

        this.BuildRows(frame, cabinet, strip);
        this.BuildLines(frame);
        this.BuildRules(frame);
        RrtWidgets.SheetFoot(frame, () => this.Menu());
        CanvasGroup group = RrtUi.Group(frame.gameObject);
        this.StartCoroutine(RrtUi.SlideIn(frame, group, RrtConfig.PanelRise, RrtConfig.PanelFade));
    }

    private int Seed()
    {
        RrtApp app = RrtApp.Instance;
        if (app == null)
        {
            return 1;
        }

        return app.SessionSeed;
    }

    private void BuildRows(RectTransform frame, RrtCabinet cabinet, RrtStrip strip)
    {
        for (int face = 0; face < RrtSymbols.Count; face++)
        {
            this.BuildRow(frame, cabinet, strip, face, 440f + face * 142f);
        }
    }

    private void BuildRow(RectTransform frame, RrtCabinet cabinet, RrtStrip strip, int face, float centreY)
    {
        Color rim = RrtPalette.Face(face);
        RectTransform body = RrtWidgets.Card(frame, "Row" + face.ToString(), RrtConfig.CanvasHalf,
                                             centreY, RrtConfig.WideCard, 128f, rim);

        // The glyph is point-anchored to the body's LEFT edge with pivot (0, 0.5), so its
        // anchored x IS its left edge and the four columns beside it can be laid out as
        // plain insets that never share an x band.
        RectTransform glyph = RrtUi.Node(body, "Glyph");
        glyph.anchorMin = new Vector2(0f, 0.5f);
        glyph.anchorMax = new Vector2(0f, 0.5f);
        glyph.pivot = new Vector2(0f, 0.5f);
        glyph.sizeDelta = new Vector2(90f, 90f);
        glyph.anchoredPosition = new Vector2(22f, 0f);
        RrtWidgets.FaceGlyph(glyph, face, 90f, false);

        RrtWidgets.Left(body, "Name", 340f, 44f, 130f, -22f, RrtSymbols.Name(face),
                        RrtConfig.BodySize, RrtPalette.TextHi);
        RrtWidgets.Left(body, "Role", 340f, 36f, 130f, 26f, RrtSymbols.Role(face),
                        RrtConfig.CaptionSize, RrtPalette.TextMuted);
        RrtWidgets.Left(body, "Stops", 200f, 44f, 500f, 0f,
                        this.StopLine(strip, face), RrtConfig.CaptionSize, RrtPalette.TextSoft);
        RrtWidgets.Right(body, "Pay", 160f, 52f, 26f, 0f, RrtText.Pays(cabinet.Payout(face)),
                         RrtConfig.ValueSize, rim);
    }

    /// <summary>How many of this reel's twenty stops carry the face, read off the strips
    /// the cabinet is really spinning.</summary>
    private string StopLine(RrtStrip strip, int face)
    {
        int stops = strip.StopsOf(0, face);
        return stops.ToString() + " / " + strip.Stops.ToString() + " STOPS";
    }

    private void BuildLines(RectTransform frame)
    {
        RectTransform body = RrtWidgets.Card(frame, "LineCard", RrtConfig.CanvasHalf, 1370f,
                                             RrtConfig.WideCard, 290f, RrtPalette.Cyan);
        RrtWidgets.Left(body, "Title", 620f, 48f, 34f, -94f, "THE THREE LINES",
                        RrtConfig.HeadSize, RrtPalette.TextHi);
        for (int line = 0; line < RrtPaytable.Lines; line++)
        {
            float down = -24f + line * 56f;
            RrtWidgets.Left(body, "LineName" + line.ToString(), 240f, 42f, 34f, down,
                            RrtPaytable.LineName(line), RrtConfig.CaptionSize, RrtPalette.Cyan);
            RrtWidgets.Left(body, "LineShape" + line.ToString(), 600f, 42f, 270f, down,
                            RrtPaytable.LineShape(line), RrtConfig.CaptionSize, RrtPalette.TextSoft);
        }
    }

    private void BuildRules(RectTransform frame)
    {
        RectTransform body = RrtWidgets.Card(frame, "RuleCard", RrtConfig.CanvasHalf, 1740f,
                                             RrtConfig.WideCard, 380f, RrtPalette.Magenta);
        RrtWidgets.Left(body, "Title", 620f, 48f, 34f, -140f, "HOW A SPIN PAYS",
                        RrtConfig.HeadSize, RrtPalette.TextHi);
        RectTransform text = RrtUi.Local(body, "Text", 0f, 24f, RrtConfig.WideCard - 90f, 220f);
        RrtUi.Label(text, this.Font(),
                    RrtText.Lines("A LINE PAYS WHEN ITS THREE CELLS HOLD ONE FACE.",
                                  "SIGNAL STANDS IN FOR ANY FACE ON ANY REEL.",
                                  "SEVERAL LINES CAN PAY ON ONE SPIN AND THEY ADD UP."),
                    RrtConfig.CaptionSize, RrtPalette.TextSoft);
        RectTransform more = RrtUi.Local(body, "More", 0f, 136f, RrtConfig.WideCard - 90f, 90f);
        RrtUi.Label(more, this.Font(),
                    RrtText.Lines("EVERY SPIN FEEDS THE FEATHER METER.",
                                  "A FULL METER OPENS THREE FREE LEGS AT X1, X2, X3."),
                    RrtConfig.CaptionSize, RrtPalette.Amber);

        RectTransform fair = RrtUi.At(frame, "Fair", RrtConfig.CanvasHalf, 2020f, 960f, 90f);
        RrtUi.Label(fair, this.Font(),
                    RrtText.Lines("18+  -  VIRTUAL CREDITS ONLY  -  NO CASH PRIZES",
                                  "NO DEPOSITS, NO WITHDRAWALS, NO REAL-MONEY PLAY"),
                    RrtConfig.CaptionSize, RrtPalette.TextMuted);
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
