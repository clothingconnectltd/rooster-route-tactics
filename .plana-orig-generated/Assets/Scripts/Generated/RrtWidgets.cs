using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The parts every screen of this app is assembled from: keys, cards, chips, rails, reel
/// faces, empty states and the header each sheet opens with.
///
/// Keeping them here is what makes the app read as one thing. A card on the missions
/// screen and a card on the rewards ladder are the same object with different words in
/// it, and a change to the rim or the corner radius moves every screen at once.
///
/// Registration with the pointer router happens INSIDE the key calls. A key a view forgot
/// to register would look perfect in a screenshot and do nothing at all, so there is no
/// way to build one without it.
/// </summary>
public static class RrtWidgets
{
    /// <summary>Layers give modality: a card registered above the screen under it makes
    /// everything below unreachable without a blocking backdrop to remember.</summary>
    public const int LayerScreen = 0;

    public const int LayerCard = 10;

    private static Sprite Plate()
    {
        RrtArt art = RrtArt.Instance;
        if (art == null)
        {
            return null;
        }

        return art.Plate;
    }

    private static TMP_FontAsset Font()
    {
        RrtArt art = RrtArt.Instance;
        if (art == null)
        {
            return null;
        }

        return art.Font;
    }

    private static void Wire(RectTransform rect, Button button, int layer)
    {
        PointerRouter router = PointerRouter.Instance;
        if (router == null)
        {
            return;
        }

        router.Register(rect, button, layer);
    }

    // -- keys ----------------------------------------------------------------

    /// <summary>The primary key of a screen: the drawn rectangular face at its own aspect
    /// with the caption on top of it.</summary>
    public static Button Slab(Transform parent, string name, float centreX, float centreY,
                              string caption, int layer, System.Action action)
    {
        RrtArt art = RrtArt.Instance;
        RectTransform rect = RrtUi.At(parent, name, centreX, centreY,
                                      RrtConfig.SlabWidth, RrtConfig.SlabHeight);
        RrtUi.Plate(rect, Plate(), RrtPalette.Magenta, RrtConfig.KeyRadius);
        RectTransform face = RrtUi.Local(rect, "Face", 0f, 0f, RrtConfig.SlabWidth, RrtConfig.SlabHeight);
        RrtUi.Picture(face, art == null ? null : art.KeyFace, Color.white);
        RrtUi.Caption(rect, Font(), caption, RrtConfig.TitleSize, RrtPalette.TextHi,
                      RrtConfig.SlabWidth - 64f, RrtConfig.SlabHeight - 48f);
        Button button = RrtUi.Press(rect);
        button.onClick.AddListener(() => action());
        Wire(rect, button, layer);
        return button;
    }

    /// <summary>A secondary key cut from the engine plate with a single caption: the shape
    /// every hub route, footer key and in-row control uses.</summary>
    public static Button Key(Transform parent, string name, float centreX, float centreY,
                             float width, float height, string caption, Color face, Color ink,
                             int layer, System.Action action)
    {
        RectTransform rect = RrtUi.At(parent, name, centreX, centreY, width, height);
        RrtUi.Surface(rect, Plate(), face, RrtConfig.KeyRadius,
                      RrtPalette.WithAlpha(RrtPalette.Magenta, 0.75f), RrtConfig.RimWidth);
        RrtUi.Caption(rect, Font(), caption, RrtConfig.KeySize, ink, width - 40f, height - 32f);
        Button button = RrtUi.Press(rect);
        button.onClick.AddListener(() => action());
        Wire(rect, button, layer);
        return button;
    }

    /// <summary>A hub route key: caption over a note, so the grid says where each key goes
    /// and what is waiting there.</summary>
    public static Button RouteKey(Transform parent, string name, float centreX, float centreY,
                                  float width, float height, string caption, string note,
                                  Color accent, int layer, System.Action action)
    {
        RectTransform rect = RrtUi.At(parent, name, centreX, centreY, width, height);
        RectTransform body = RrtUi.Surface(rect, Plate(), RrtPalette.Surface, RrtConfig.KeyRadius,
                                           RrtPalette.WithAlpha(accent, 0.7f), RrtConfig.RimWidth);
        RrtUi.TopRule(body, RrtPalette.WithAlpha(accent, 0.55f), 4f);
        RectTransform top = RrtUi.Local(body, "Title", 0f, -height * 0.13f, width - 44f, height * 0.34f);
        RrtUi.Label(top, Font(), caption, RrtConfig.HeadSize, RrtPalette.TextHi);
        RectTransform low = RrtUi.Local(body, "Note", 0f, height * 0.24f, width - 36f, height * 0.26f);
        RrtUi.Label(low, Font(), note, RrtConfig.CaptionSize, RrtPalette.TextSoft);
        Button button = RrtUi.Press(rect);
        button.onClick.AddListener(() => action());
        Wire(rect, button, layer);
        return button;
    }

    /// <summary>A compact key placed relative to the CENTRE of its parent - which is what
    /// a key living inside a card needs, because a card's body is a stretched rect whose
    /// top-left corner is not where anything is measured from.</summary>
    public static Button LocalKey(Transform parent, string name, float offsetX, float offsetDown,
                                  float width, float height, string caption, Color face, Color ink,
                                  int layer, System.Action action)
    {
        RectTransform rect = RrtUi.Local(parent, name, offsetX, offsetDown, width, height);
        RrtUi.Plate(rect, Plate(), face, RrtConfig.KeyRadius);
        RrtUi.Caption(rect, Font(), caption, RrtConfig.BodySize, ink, width - 30f, height - 24f);
        Button button = RrtUi.Press(rect);
        button.onClick.AddListener(() => action());
        Wire(rect, button, layer);
        return button;
    }

    /// <summary>A key that is spent or not yet earned: the same shape, drained, and with
    /// NO handler at all - it is a state read-out, not a control that does nothing.</summary>
    public static void DeadLocalKey(Transform parent, string name, float offsetX, float offsetDown,
                                    float width, float height, string caption)
    {
        RectTransform rect = RrtUi.Local(parent, name, offsetX, offsetDown, width, height);
        RrtUi.Plate(rect, Plate(), RrtPalette.Dim, RrtConfig.KeyRadius);
        RrtUi.Caption(rect, Font(), caption, RrtConfig.BodySize, RrtPalette.TextMuted,
                      width - 30f, height - 24f);
    }

    /// <summary>A round key wearing the drawn circular face with a glyph on it and its
    /// name underneath, so the control reads even where the glyph does not.</summary>
    public static Button RoundKey(Transform parent, string name, float centreX, float centreY,
                                  float size, Sprite glyph, string caption, int layer,
                                  System.Action action)
    {
        RrtArt art = RrtArt.Instance;
        RectTransform rect = RrtUi.At(parent, name, centreX, centreY, size, size + 46f);
        RectTransform disc = RrtUi.Local(rect, "Disc", 0f, -23f, size, size);
        RrtUi.Picture(disc, art == null ? null : art.RoundFace, Color.white);
        RectTransform mark = RrtUi.Local(disc, "Glyph", 0f, 0f, size * 0.5f, size * 0.5f);
        RrtUi.Picture(mark, glyph, RrtPalette.TextHi);
        RectTransform label = RrtUi.Local(rect, "Name", 0f, size * 0.5f + 6f, size + 46f, 40f);
        RrtUi.Label(label, Font(), caption, RrtConfig.CaptionSize, RrtPalette.TextSoft);
        Button button = RrtUi.Press(rect);
        button.onClick.AddListener(() => action());
        Wire(rect, button, layer);
        return button;
    }

    /// <summary>The close cross of a card: drawn from two turned bars rather than taken
    /// from art, so it can never arrive as a white square, and carrying no caption of its
    /// own - a cross is told apart from the action keys by being a cross.</summary>
    public static Button Cross(Transform parent, float offsetX, float offsetDown, float size,
                               int layer, System.Action action)
    {
        RectTransform rect = RrtUi.Local(parent, "Cross", offsetX, offsetDown, size, size);
        RrtUi.Plate(rect, Plate(), RrtPalette.Raised, size * 0.5f);
        RectTransform barA = RrtUi.Local(rect, "BarA", 0f, 0f, size * 0.52f, 7f);
        RrtUi.Fill(barA, RrtPalette.TextHi);
        RrtUi.SetAngle(barA, 45f);
        RectTransform barB = RrtUi.Local(rect, "BarB", 0f, 0f, size * 0.52f, 7f);
        RrtUi.Fill(barB, RrtPalette.TextHi);
        RrtUi.SetAngle(barB, -45f);
        Button button = RrtUi.Press(rect);
        button.onClick.AddListener(() => action());
        Wire(rect, button, layer);
        return button;
    }

    // -- surfaces -------------------------------------------------------------

    /// <summary>A card: a neon-rimmed asphalt sheet with a hairline along its top edge.
    /// Returns the BODY, so a caption can never be laid over the rim and clipped.</summary>
    public static RectTransform Card(Transform parent, string name, float centreX, float centreY,
                                     float width, float height, Color rim)
    {
        RectTransform rect = RrtUi.At(parent, name, centreX, centreY, width, height);
        RectTransform body = RrtUi.Surface(rect, Plate(), RrtPalette.Surface, RrtConfig.CardRadius,
                                           RrtPalette.WithAlpha(rim, 0.7f), RrtConfig.RimWidth);
        RrtUi.TopRule(body, RrtPalette.WithAlpha(rim, 0.5f), 4f);
        return body;
    }

    /// <summary>A card drawn cold: a locked cabinet, a spent ladder step, a claimed row.</summary>
    public static RectTransform ColdCard(Transform parent, string name, float centreX, float centreY,
                                         float width, float height)
    {
        RectTransform rect = RrtUi.At(parent, name, centreX, centreY, width, height);
        return RrtUi.Surface(rect, Plate(), RrtPalette.Dim, RrtConfig.CardRadius,
                             RrtPalette.Locked, RrtConfig.RimWidth);
    }

    /// <summary>A read-out: a caption above a value, both centred, on a raised chip. The
    /// value carries the colour, so the chip answers before it is read.</summary>
    public static TextMeshProUGUI Chip(Transform parent, string name, float centreX, float centreY,
                                       float width, float height, string label, string value, Color accent)
    {
        RectTransform rect = RrtUi.At(parent, name, centreX, centreY, width, height);
        RectTransform body = RrtUi.Surface(rect, Plate(), RrtPalette.Raised, RrtConfig.ChipRadius,
                                           RrtPalette.WithAlpha(accent, 0.55f), 2f);
        RectTransform top = RrtUi.Local(body, "Label", 0f, -height * 0.22f, width - 34f, height * 0.34f);
        RrtUi.Label(top, Font(), label, RrtConfig.CaptionSize, RrtPalette.TextSoft);
        RectTransform bottom = RrtUi.Local(body, "Value", 0f, height * 0.16f, width - 34f, height * 0.44f);
        return RrtUi.Label(bottom, Font(), value, RrtConfig.ValueSize, accent);
    }

    /// <summary>
    /// A stat card: an accent pip, a big figure and a small caption. There is no raster
    /// icon anywhere in it on purpose - a generated sprite brings its own aspect and its
    /// own padding, so a row of them never lines up. Colour carries the meaning instead.
    /// </summary>
    public static void StatCard(Transform parent, string name, float centreX, float centreY,
                                float width, float height, string value, string label, Color accent)
    {
        RectTransform rect = RrtUi.At(parent, name, centreX, centreY, width, height);
        RectTransform body = RrtUi.Surface(rect, Plate(), RrtPalette.Raised, RrtConfig.ChipRadius,
                                           RrtPalette.WithAlpha(accent, 0.45f), 2f);
        RectTransform pip = RrtUi.Local(body, "Pip", 0f, -height * 0.3f, 14f, 14f);
        RrtUi.Plate(pip, Plate(), accent, 7f);
        RectTransform figure = RrtUi.Local(body, "Value", 0f, -height * 0.02f, width - 28f, height * 0.36f);
        RrtUi.Label(figure, Font(), value, RrtConfig.ValueSize, accent);
        RectTransform caption = RrtUi.Local(body, "Label", 0f, height * 0.3f, width - 22f, height * 0.24f);
        RrtUi.Label(caption, Font(), label, RrtConfig.CaptionSize, RrtPalette.TextSoft);
    }

    /// <summary>A bar that fills from the left. Returns the fill so the owner can drive it
    /// by share.</summary>
    public static Image Meter(Transform parent, string name, float centreX, float centreY,
                              float width, float height, Color fill)
    {
        RectTransform rect = RrtUi.At(parent, name, centreX, centreY, width, height);
        return RrtUi.Meter(rect, Plate(), RrtPalette.Deep, fill, height * 0.5f, 5f);
    }

    /// <summary>The same bar placed inside a card, relative to the body centre.</summary>
    public static Image LocalMeter(Transform parent, string name, float offsetX, float offsetDown,
                                   float width, float height, Color fill)
    {
        RectTransform rect = RrtUi.Local(parent, name, offsetX, offsetDown, width, height);
        return RrtUi.Meter(rect, Plate(), RrtPalette.Deep, fill, height * 0.5f, 5f);
    }

    /// <summary>A caption pinned to the LEFT of a card body, point-anchored so adding the
    /// text component cannot move it.</summary>
    public static TextMeshProUGUI Left(RectTransform body, string name, float width, float height,
                                       float inset, float down, string text, float size, Color colour)
    {
        RectTransform rt = RrtUi.Node(body, name);
        rt.anchorMin = new Vector2(0f, 0.5f);
        rt.anchorMax = new Vector2(0f, 0.5f);
        rt.pivot = new Vector2(0f, 0.5f);
        rt.sizeDelta = new Vector2(width, height);
        rt.anchoredPosition = new Vector2(inset, -down);
        TextMeshProUGUI label = RrtUi.Label(rt, Font(), text, size, colour);
        RrtText.Align(label, TextAlignmentOptions.Left);
        return label;
    }

    /// <summary>A value pinned to the RIGHT of a card body.</summary>
    public static TextMeshProUGUI Right(RectTransform body, string name, float width, float height,
                                        float inset, float down, string text, float size, Color colour)
    {
        RectTransform rt = RrtUi.Node(body, name);
        rt.anchorMin = new Vector2(1f, 0.5f);
        rt.anchorMax = new Vector2(1f, 0.5f);
        rt.pivot = new Vector2(1f, 0.5f);
        rt.sizeDelta = new Vector2(width, height);
        rt.anchoredPosition = new Vector2(-inset, -down);
        TextMeshProUGUI label = RrtUi.Label(rt, Font(), text, size, colour);
        RrtText.Align(label, TextAlignmentOptions.Right);
        return label;
    }

    /// <summary>A settings pill: filled when the option is on, drained when it is off. The
    /// whole row is the key, so the target is a comfortable size, and the pill moves on
    /// the same frame as the tap.</summary>
    public static Button Pill(Transform parent, string name, float centreX, float centreY,
                              float width, float height, string title, string note,
                              string state, bool on, int layer, System.Action action)
    {
        RectTransform rect = RrtUi.At(parent, name, centreX, centreY, width, height);
        RectTransform body = RrtUi.Surface(rect, Plate(), RrtPalette.Surface, RrtConfig.ChipRadius,
                                           RrtPalette.WithAlpha(RrtPalette.Magenta, 0.5f), 2f);
        Left(body, "Title", width - 320f, 50f, 34f, -20f, title, RrtConfig.HeadSize, RrtPalette.TextBody);
        Left(body, "Note", width - 320f, 42f, 34f, 32f, note, RrtConfig.CaptionSize, RrtPalette.TextSoft);

        RectTransform knob = RrtUi.Node(body, "Pill");
        knob.anchorMin = new Vector2(1f, 0.5f);
        knob.anchorMax = new Vector2(1f, 0.5f);
        knob.pivot = new Vector2(1f, 0.5f);
        knob.sizeDelta = new Vector2(200f, 76f);
        knob.anchoredPosition = new Vector2(-30f, 0f);
        Color face = RrtPalette.Dim;
        Color ink = RrtPalette.TextMuted;
        if (on)
        {
            face = RrtPalette.Amber;
            ink = RrtPalette.Ink;
        }

        RrtUi.Plate(knob, Plate(), face, 38f);
        RectTransform word = RrtUi.Local(knob, "State", 0f, 0f, 180f, 54f);
        RrtUi.Label(word, Font(), state, RrtConfig.BodySize, ink);

        Button button = RrtUi.Press(rect);
        button.onClick.AddListener(() => action());
        Wire(rect, button, layer);
        return button;
    }

    // -- the reel faces -------------------------------------------------------

    /// <summary>
    /// The wild, DRAWN rather than taken from art: a chevron built from two turned bars on
    /// its own plate.
    ///
    /// The symbol the whole paytable leans on is the one that must never arrive as a white
    /// rectangle, and a road chevron also tells the set apart at a glance - every other
    /// face is an object, this one is a sign. Both arms clear the host box: an arm turned
    /// forty-five degrees reaches its own length times 0.707, and the offsets below keep
    /// that inside the plate.
    /// </summary>
    public static void Chevron(RectTransform host, float size, Color colour)
    {
        float arm = size * 0.46f;
        float thick = size * 0.15f;
        RectTransform left = RrtUi.Local(host, "ChevronLeft", -size * 0.15f, size * 0.02f, arm, thick);
        RrtUi.Plate(left, Plate(), colour, thick * 0.5f);
        RrtUi.SetAngle(left, -45f);
        RectTransform right = RrtUi.Local(host, "ChevronRight", size * 0.15f, size * 0.02f, arm, thick);
        RrtUi.Plate(right, Plate(), colour, thick * 0.5f);
        RrtUi.SetAngle(right, 45f);
    }

    /// <summary>
    /// One face as the reels and the paytable draw it: a picture (or the drawn chevron for
    /// the wild) over a plate, with the face's three-letter key underneath.
    ///
    /// The key is not decoration. One shared font material means every word on screen is
    /// light, and a player who cannot tell two warm pictures apart at reel size can always
    /// read GRN from LTN - colour and picture and letters are three independent cues.
    /// </summary>
    public static void FaceGlyph(RectTransform host, int face, float size, bool showKey)
    {
        RrtArt art = RrtArt.Instance;
        Color tint = RrtPalette.Face(face);
        float art_size = size * 0.62f;
        float drop = 0f;
        if (showKey)
        {
            drop = -size * 0.08f;
        }

        if (RrtSymbols.IsWild(face))
        {
            RectTransform sign = RrtUi.Local(host, "Sign", 0f, drop, art_size, art_size);
            RrtUi.Plate(sign, Plate(), RrtPalette.WithAlpha(RrtPalette.Magenta, 0.9f), art_size * 0.22f);
            Chevron(sign, art_size, RrtPalette.Cyan);
        }
        else
        {
            RectTransform picture = RrtUi.Local(host, "Face", 0f, drop, art_size, art_size);
            RrtUi.Picture(picture, art == null ? null : art.Face(face), Color.white);
        }

        if (!showKey)
        {
            return;
        }

        RectTransform key = RrtUi.Local(host, "Key", 0f, size * 0.33f, size - 24f, size * 0.17f);
        RrtUi.Label(key, Font(), RrtSymbols.Key(face), RrtConfig.CaptionSize, tint);
    }

    // -- states ----------------------------------------------------------------

    /// <summary>The themed message a list shows when it has nothing in it. No screen in
    /// this app is ever a blank area.</summary>
    public static void EmptyState(Transform parent, string name, float centreX, float centreY,
                                  float width, float height, string head, string body)
    {
        RectTransform rect = RrtUi.At(parent, name, centreX, centreY, width, height);
        RectTransform inner = RrtUi.Surface(rect, Plate(), RrtPalette.Dim, RrtConfig.CardRadius,
                                            RrtPalette.Locked, 2f);
        RectTransform top = RrtUi.Local(inner, "Head", 0f, -32f, width - 70f, 66f);
        RrtUi.Label(top, Font(), head, RrtConfig.HeadSize, RrtPalette.TextSoft);
        RectTransform low = RrtUi.Local(inner, "Body", 0f, 42f, width - 70f, 58f);
        RrtUi.Label(low, Font(), body, RrtConfig.BodySize, RrtPalette.TextMuted);
    }

    /// <summary>The header every sheet opens with: the hub key on the left and the
    /// screen's own name beside it. One shape, so the way back is in the same place on
    /// every screen of the app.</summary>
    public static void SheetHead(Transform parent, string title, System.Action home)
    {
        RrtArt art = RrtArt.Instance;
        RoundKey(parent, "HomeKey", RrtConfig.SheetHomeX, RrtConfig.SheetHomeY,
                 RrtConfig.SheetHomeSize, art == null ? null : art.IconHome, "MENU",
                 LayerScreen, home);
        RectTransform rect = RrtUi.At(parent, "SheetTitle", RrtConfig.CanvasHalf + 60f,
                                      RrtConfig.SheetTitleY, 680f, 110f);
        TextMeshProUGUI label = RrtUi.Label(rect, Font(), title, RrtConfig.TitleSize, RrtPalette.TextHi);
        RrtText.Align(label, TextAlignmentOptions.Right);
    }

    /// <summary>The MENU key at the foot of a sheet: the second way back, so a player who
    /// never looks at the top bar still has one.</summary>
    public static void SheetFoot(Transform parent, System.Action home)
    {
        Key(parent, "FootMenu", RrtConfig.CanvasHalf, RrtConfig.SheetFootY,
            RrtConfig.SheetFootWidth, RrtConfig.SheetFootHeight, "MENU",
            RrtPalette.Raised, RrtPalette.TextHi, LayerScreen, home);
    }

    /// <summary>The backdrop plus wash every screen opens on. The wash is what makes the
    /// hub, the reels and the brand card read as three different frames even where they
    /// share a picture.</summary>
    public static RectTransform Screen(Transform parent, Sprite backdrop, Color wash)
    {
        RectTransform back = RrtUi.Stretch(parent, "Backdrop", 0f, 0f, 0f, 0f);
        RrtUi.Backdrop(back, backdrop, Color.white);
        RectTransform tint = RrtUi.Stretch(parent, "Wash", 0f, 0f, 0f, 0f);
        RrtUi.Fill(tint, wash);
        return RrtUi.Frame(parent);
    }

    /// <summary>The dim behind a modal card. It has no handler: a stray tap outside a card
    /// does nothing rather than closing it by accident.</summary>
    public static RectTransform Scrim(Transform parent)
    {
        RectTransform rect = RrtUi.Stretch(parent, "Scrim", 0f, 0f, 0f, 0f);
        RrtUi.Fill(rect, RrtPalette.WithAlpha(RrtPalette.Ink, 0.8f));
        return RrtUi.Frame(parent);
    }

    /// <summary>One node of the route map: lit, next, or dark. Shape and colour both
    /// change, so the map is readable without colour alone.</summary>
    public static void RouteNode(Transform parent, string name, float offsetX, float offsetDown,
                                 float size, bool lit, bool next)
    {
        RectTransform rect = RrtUi.Local(parent, name, offsetX, offsetDown, size, size);
        Color face = RrtPalette.Locked;
        if (lit)
        {
            face = RrtPalette.Amber;
        }
        else if (next)
        {
            face = RrtPalette.Cyan;
        }

        RrtUi.Plate(rect, Plate(), face, size * 0.5f);
        if (!next || lit)
        {
            return;
        }

        RectTransform ring = RrtUi.Local(rect, "Ring", 0f, 0f, size * 0.46f, size * 0.46f);
        RrtUi.Plate(ring, Plate(), RrtPalette.Ink, size * 0.23f);
    }
}
