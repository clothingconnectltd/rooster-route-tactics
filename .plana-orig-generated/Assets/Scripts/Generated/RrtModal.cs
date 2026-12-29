using TMPro;
using UnityEngine;

/// <summary>
/// The card every result, pause, confirmation and notice in this app is shown on.
///
/// There is one shape, so WIN, OUT OF CREDITS, PAUSED, DAWN RUN and RESET EVERYTHING are
/// the same object with different words in it. Its keys register on the CARD layer, which
/// is what makes it modal: the router only ever considers the highest live layer, so
/// while a card is open nothing underneath can be tapped and there is no "is a card open"
/// flag for some path to forget to clear.
///
/// Every key carries its own meaningful caption. The close cross carries none - a cross
/// is told apart from the action keys by being a cross - and it is only built when the
/// card is one a player may dismiss; a card that must be answered has no cross at all.
/// </summary>
public sealed class RrtModal : MonoBehaviour
{
    private RectTransform _layer;

    private RectTransform _host;

    private System.Action<int> _pick;

    private bool _open;

    public bool IsOpen { get { return this._open; } }

    private void OnDisable()
    {
        this.Drop();
    }

    /// <summary>
    /// Raise a card.
    ///
    /// <paramref name="value"/> is the one big figure a card may carry - a win, a run
    /// total, a balance. Passing an empty string leaves it out entirely rather than
    /// drawing an empty plate, because a chip with nothing in it is a defect, not a
    /// layout.
    /// </summary>
    public void Open(string head, string body, string value, Color accent,
                     string[] captions, System.Action<int> pick, bool closable)
    {
        this.Drop();
        this._pick = pick;
        this._open = true;
        this._layer = RrtUi.Stretch(this.transform, "ModalLayer", 0f, 0f, 0f, 0f);
        this._host = RrtWidgets.Scrim(this._layer);
        this.BuildCard(head, body, value, accent, captions, closable);
    }

    public void Close()
    {
        this.Drop();
    }

    /// <summary>
    /// Tear the card down.
    ///
    /// It owns ONE child of the panel and destroys only that. Clearing the panel itself
    /// would take the screen underneath with it - the reels, the HUD and every key - and
    /// the card would look like it had closed onto a blank app.
    /// </summary>
    private void Drop()
    {
        this._open = false;
        this._pick = null;
        this._host = null;
        if (this._layer == null)
        {
            return;
        }

        PointerRouter router = PointerRouter.Instance;
        if (router != null)
        {
            router.UnregisterUnder(this._layer);
        }

        this._layer.gameObject.SetActive(false);
        Object.Destroy(this._layer.gameObject);
        this._layer = null;
    }

    private void BuildCard(string head, string body, string value, Color accent,
                           string[] captions, bool closable)
    {
        int keys = 0;
        if (captions != null)
        {
            keys = captions.Length;
        }

        float height = RrtConfig.PopHeight(keys);
        RectTransform card = RrtUi.At(this._host, "Card", RrtConfig.CanvasHalf,
                                      RrtConfig.PopCentreY, RrtConfig.PopWidth, height);
        RectTransform cardBody = RrtUi.Surface(card, this.Plate(), RrtPalette.Surface,
                                               RrtConfig.CardRadius,
                                               RrtPalette.WithAlpha(accent, 0.85f), 4f);
        RrtUi.TopRule(cardBody, RrtPalette.WithAlpha(accent, 0.6f), 5f);

        RectTransform title = RrtUi.Local(cardBody, "Head", 0f,
                                          RrtConfig.PopOffset(keys, RrtConfig.PopHeadFromTop),
                                          RrtConfig.PopWidth - 170f, 110f);
        RrtUi.Label(title, this.Font(), head, RrtConfig.TitleSize, RrtPalette.TextHi);

        RectTransform text = RrtUi.Local(cardBody, "Body", 0f,
                                         RrtConfig.PopOffset(keys, RrtConfig.PopBodyFromTop),
                                         RrtConfig.PopWidth - 120f, 190f);
        RrtUi.Label(text, this.Font(), body, RrtConfig.BodySize, RrtPalette.TextBody);

        if (value.Length > 0)
        {
            RectTransform figure = RrtUi.Local(cardBody, "Value", 0f,
                                               RrtConfig.PopOffset(keys, RrtConfig.PopValueFromTop),
                                               RrtConfig.PopWidth - 170f, 110f);
            RrtUi.Label(figure, this.Font(), value, RrtConfig.DisplaySize, accent);
        }

        for (int i = 0; i < keys; i++)
        {
            this.BuildKey(cardBody, keys, i, captions[i], accent);
        }

        if (!closable)
        {
            return;
        }

        RrtWidgets.Cross(cardBody, RrtConfig.PopCrossOffsetX,
                         RrtConfig.PopOffset(keys, RrtConfig.PopCrossFromTop),
                         RrtConfig.PopCrossSize, RrtWidgets.LayerCard, () => this.Choose(-1));
    }

    private void BuildKey(RectTransform cardBody, int keys, int index, string caption, Color accent)
    {
        float down = RrtConfig.PopOffset(keys, RrtConfig.PopFirstKeyFromTop + RrtConfig.PopKeyPitch * index);
        Color face = RrtPalette.Raised;
        Color ink = RrtPalette.TextHi;
        if (index == 0)
        {
            face = accent;
            ink = RrtPalette.Ink;
        }

        int captured = index;
        RrtWidgets.LocalKey(cardBody, "Key" + index.ToString(), 0f, down,
                            RrtConfig.PopKeyWidth, RrtConfig.PopKeyHeight, caption, face, ink,
                            RrtWidgets.LayerCard, () => this.Choose(captured));
    }

    /// <summary>The handler is read into a local and the card closed BEFORE it runs: a
    /// choice that opens another card would otherwise have its own card torn down by this
    /// one a moment later.</summary>
    private void Choose(int index)
    {
        System.Action<int> handler = this._pick;
        this.Drop();
        if (handler == null)
        {
            return;
        }

        handler(index);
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
