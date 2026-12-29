using TMPro;
using UnityEngine;

/// <summary>
/// The lobby: three cabinets, each with its composition, its top three payout rows and a
/// preview of the DAWN RUN legs.
///
/// A locked cabinet states the EXACT condition that opens it and its ENTER key is a
/// read-out rather than a control that refuses - a key that cannot do anything is not
/// drawn as a key. Picking a cabinet re-dresses the reels the moment they open, which is
/// the visible confirmation a selection owes its player.
/// </summary>
public sealed class RrtLobbyView : MonoBehaviour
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

        RrtWidgets.SheetHead(frame, "SLOT LOBBY", () => this.Menu());
        for (int i = 0; i < RrtCabinet.Count; i++)
        {
            this.BuildCard(frame, i);
        }

        RrtWidgets.SheetFoot(frame, () => this.Menu());
        CanvasGroup group = RrtUi.Group(frame.gameObject);
        this.StartCoroutine(RrtUi.SlideIn(frame, group, RrtConfig.PanelRise, RrtConfig.PanelFade));
    }

    private void BuildCard(RectTransform frame, int index)
    {
        RrtCabinet cabinet = RrtCabinet.At(index);
        bool open = RrtStore.CabinetOpen(index);
        bool chosen = RrtStore.Cabinet == index;
        float centreY = RrtConfig.LobbyCardY(index);
        RectTransform body = this.CardBody(frame, index, open, chosen, centreY);

        Color ink = RrtPalette.TextHi;
        Color accent = RrtPalette.Amber;
        if (!open)
        {
            ink = RrtPalette.TextMuted;
            accent = RrtPalette.TextMuted;
        }

        RrtWidgets.Left(body, "Name", 520f, 54f, 34f, -170f, cabinet.Name,
                        RrtConfig.HeadSize, ink);
        RrtWidgets.Right(body, "Shape", 300f, 44f, 34f, -170f, cabinet.Shape,
                         RrtConfig.CaptionSize, accent);
        RrtWidgets.Left(body, "Blurb", 820f, 42f, 34f, -118f, cabinet.Blurb,
                        RrtConfig.CaptionSize, RrtPalette.TextSoft);

        this.BuildTopRows(body, cabinet, open);
        this.BuildLegPreview(body, open);
        this.BuildEnter(body, index, cabinet, open, chosen);
    }

    private RectTransform CardBody(RectTransform frame, int index, bool open, bool chosen, float centreY)
    {
        if (!open)
        {
            return RrtWidgets.ColdCard(frame, "Cabinet" + index.ToString(), RrtConfig.CanvasHalf,
                                       centreY, RrtConfig.LobbyCardWidth, RrtConfig.LobbyCardHeight);
        }

        Color rim = RrtPalette.Magenta;
        if (chosen)
        {
            rim = RrtPalette.Amber;
        }

        return RrtWidgets.Card(frame, "Cabinet" + index.ToString(), RrtConfig.CanvasHalf,
                               centreY, RrtConfig.LobbyCardWidth, RrtConfig.LobbyCardHeight, rim);
    }

    /// <summary>The three best-paying faces of this cabinet, with the figure each one
    /// pays. It is the card's whole argument for being played.</summary>
    private void BuildTopRows(RectTransform body, RrtCabinet cabinet, bool open)
    {
        int[] order = this.ByPayout(cabinet);
        for (int i = 0; i < 3; i++)
        {
            int face = order[i];
            float x = -300f + i * 150f;
            RectTransform cell = RrtUi.Local(body, "Top" + i.ToString(), x, -20f, 130f, 150f);
            RrtWidgets.FaceGlyph(cell, face, 96f, false);
            Color tint = RrtPalette.Face(face);
            if (!open)
            {
                tint = RrtPalette.TextMuted;
            }

            RectTransform pay = RrtUi.Local(cell, "Pay", 0f, 52f, 126f, 40f);
            RrtUi.Label(pay, this.Font(), RrtText.Pays(cabinet.Payout(face)),
                        RrtConfig.CaptionSize, tint);
        }
    }

    private int[] ByPayout(RrtCabinet cabinet)
    {
        int[] order = new int[RrtSymbols.Count];
        for (int i = 0; i < order.Length; i++)
        {
            order[i] = i;
        }

        for (int i = 1; i < order.Length; i++)
        {
            int value = order[i];
            int j = i - 1;
            while (j >= 0 && cabinet.Payout(order[j]) < cabinet.Payout(value))
            {
                order[j + 1] = order[j];
                j = j - 1;
            }

            order[j + 1] = value;
        }

        return order;
    }

    /// <summary>The DAWN RUN preview: three leg chips at x1, x2 and x3, so a player knows
    /// what the feather meter is for before they ever fill it.</summary>
    private void BuildLegPreview(RectTransform body, bool open)
    {
        RrtWidgets.Left(body, "FeatureLabel", 360f, 40f, 34f, 100f, "DAWN RUN  -  3 LEGS",
                        RrtConfig.CaptionSize, RrtPalette.TextSoft);
        for (int leg = 0; leg < RrtConfig.FeatureLegs; leg++)
        {
            float x = -117f + leg * 96f;
            RectTransform chip = RrtUi.Local(body, "Leg" + leg.ToString(), x, 100f, 84f, 60f);
            Color face = RrtPalette.Amber;
            Color ink = RrtPalette.Ink;
            if (!open)
            {
                face = RrtPalette.Dim;
                ink = RrtPalette.TextMuted;
            }

            RrtUi.Plate(chip, this.Plate(), face, 16f);
            RectTransform text = RrtUi.Local(chip, "Text", 0f, 0f, 76f, 46f);
            RrtUi.Label(text, this.Font(), RrtText.Times(leg + 1), RrtConfig.CaptionSize, ink);
        }
    }

    private void BuildEnter(RectTransform body, int index, RrtCabinet cabinet, bool open, bool chosen)
    {
        if (!open)
        {
            RrtWidgets.Left(body, "Lock", 620f, 40f, 34f, 162f,
                            "UNLOCK AT " + RrtText.OutOf(cabinet.UnlockNodes, RrtConfig.RouteNodes)
                            + " LANE MARKERS",
                            RrtConfig.CaptionSize, RrtPalette.TextMuted);
            RrtWidgets.DeadLocalKey(body, "Enter" + index.ToString(),
                                    RrtConfig.LobbyEnterOffsetX, RrtConfig.LobbyEnterOffsetY,
                                    RrtConfig.LobbyEnterWidth, RrtConfig.LobbyEnterHeight, "LOCKED");
            return;
        }

        string caption = "ENTER";
        Color face = RrtPalette.Magenta;
        if (chosen)
        {
            caption = "ENTER";
            face = RrtPalette.Amber;
            RrtWidgets.Left(body, "Chosen", 420f, 40f, 34f, 162f, "IN PLAY",
                            RrtConfig.CaptionSize, RrtPalette.Amber);
        }

        int captured = index;
        RrtWidgets.LocalKey(body, "Enter" + index.ToString(),
                            RrtConfig.LobbyEnterOffsetX, RrtConfig.LobbyEnterOffsetY,
                            RrtConfig.LobbyEnterWidth, RrtConfig.LobbyEnterHeight,
                            caption, face, RrtPalette.Ink, RrtWidgets.LayerScreen,
                            () => this.Enter(captured));
    }

    private void Enter(int index)
    {
        RrtApp app = RrtApp.Instance;
        if (app == null)
        {
            return;
        }

        app.SelectCabinet(index);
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
