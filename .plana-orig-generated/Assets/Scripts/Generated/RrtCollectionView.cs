using TMPro;
using UnityEngine;

/// <summary>
/// The charm shelf: one socket per ordinary face, filled a shard at a time by landing
/// that face on a pay line.
///
/// A completed charm pays credits, lights a route node and unlocks a reel-frame skin.
/// The skin is PURELY visual: it recolours the frame and touches nothing about the
/// strips, the paytable or the wild count, which is stated on the screen so nobody has to
/// take it on trust.
/// </summary>
public sealed class RrtCollectionView : MonoBehaviour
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

        RrtWidgets.SheetHead(frame, "CHARM SHELF", () => this.Menu());
        this.BuildShelf(frame);
        this.BuildSkins(frame);
        RrtWidgets.SheetFoot(frame, () => this.Menu());
        CanvasGroup group = RrtUi.Group(frame.gameObject);
        this.StartCoroutine(RrtUi.SlideIn(frame, group, RrtConfig.PanelRise, RrtConfig.PanelFade));
    }

    /// <summary>
    /// The shelf is laid out the SAME WAY whether it is full or empty: five sockets in
    /// two rows, with one line above them that either counts the charms or says how to
    /// start one. A screen whose geometry changes with its state is a screen whose spacing
    /// was only ever checked in one of them.
    /// </summary>
    private void BuildShelf(RectTransform frame)
    {
        RectTransform note = RrtUi.At(frame, "ShelfNote", RrtConfig.CanvasHalf, 340f, 960f, 56f);
        RrtUi.Label(note, this.Font(), this.ShelfLine(), RrtConfig.BodySize, RrtPalette.TextSoft);
        this.BuildShelfRow(frame, 0, 3, 540f);
        this.BuildShelfRow(frame, 3, 2, 860f);
    }

    private string ShelfLine()
    {
        if (this.TotalShards() <= 0)
        {
            return "NO SHARDS YET  -  LAND A PAY LINE TO COLLECT ONE";
        }

        return RrtText.OutOf(RrtStore.CharmsDone, RrtSymbols.Wild) + " CHARMS COMPLETE";
    }

    private void BuildShelfRow(RectTransform frame, int first, int count, float centreY)
    {
        float width = 280f;
        float gap = 24f;
        float span = width * count + gap * (count - 1);
        float startX = RrtConfig.CanvasHalf - span * 0.5f + width * 0.5f;
        for (int i = 0; i < count; i++)
        {
            this.BuildSocket(frame, first + i, startX + (width + gap) * i, centreY, width);
        }
    }

    private void BuildSocket(RectTransform frame, int face, float centreX, float centreY, float width)
    {
        bool done = RrtStore.CharmDone(face);
        int held = RrtStore.Shards(face);
        Color rim = RrtPalette.Locked;
        if (done)
        {
            rim = RrtPalette.Amber;
        }

        RectTransform body = RrtWidgets.Card(frame, "Charm" + face.ToString(), centreX, centreY,
                                             width, 300f, rim);
        RectTransform glyph = RrtUi.Local(body, "Glyph", 0f, -56f, 140f, 140f);
        RrtWidgets.FaceGlyph(glyph, face, 140f, false);
        RectTransform name = RrtUi.Local(body, "Name", 0f, 52f, width - 40f, 44f);
        Color ink = RrtPalette.TextSoft;
        if (done)
        {
            ink = RrtPalette.TextHi;
        }

        RrtUi.Label(name, this.Font(), RrtSymbols.Name(face), RrtConfig.CaptionSize, ink);
        RectTransform count = RrtUi.Local(body, "Count", 0f, 104f, width - 40f, 44f);
        RrtUi.Label(count, this.Font(), RrtText.OutOf(held, RrtConfig.CharmShards),
                    RrtConfig.CaptionSize, done ? RrtPalette.Amber : RrtPalette.TextMuted);
    }

    private int TotalShards()
    {
        int total = 0;
        for (int face = 0; face < RrtSymbols.Wild; face++)
        {
            total = total + RrtStore.Shards(face);
        }

        return total;
    }

    /// <summary>The skins a completed charm unlocks. Equipping one recolours the preview
    /// swatch on this screen immediately and the reel frame the next time the cabinet
    /// opens - a change the player can see in both places.</summary>
    private void BuildSkins(RectTransform frame)
    {
        RectTransform head = RrtUi.At(frame, "SkinHead", RrtConfig.CanvasHalf, 1120f, 960f, 60f);
        RrtUi.Label(head, this.Font(), "FRAME SKINS", RrtConfig.HeadSize, RrtPalette.TextHi);

        int done = RrtStore.CharmsDone;
        if (done <= 0)
        {
            RrtWidgets.EmptyState(frame, "NoSkins", RrtConfig.CanvasHalf, 1300f,
                                  RrtConfig.WideCard, 220f,
                                  "NO SKINS YET", "COMPLETE A CHARM TO UNLOCK A FRAME");
            this.BuildSkinNote(frame, 1520f);
            return;
        }

        // The house frame is always on the rail, so a player who equips a skin can always
        // put it back - an unlock that cannot be undone is a trap, not a reward.
        int[] slots = new int[done + 1];
        slots[0] = -1;
        int at = 1;
        for (int face = 0; face < RrtSymbols.Wild && at < slots.Length; face++)
        {
            if (!RrtStore.CharmDone(face))
            {
                continue;
            }

            slots[at] = face;
            at = at + 1;
        }

        float width = 200f;
        float gap = 20f;
        int shown = slots.Length;
        if (shown > 4)
        {
            shown = 4;
        }

        float span = width * shown + gap * (shown - 1);
        float startX = RrtConfig.CanvasHalf - span * 0.5f + width * 0.5f;
        for (int i = 0; i < shown; i++)
        {
            this.BuildSwatch(frame, slots[i], startX + (width + gap) * i, 1300f, width);
        }

        this.BuildSkinNote(frame, 1520f);
    }

    private void BuildSwatch(RectTransform frame, int skin, float centreX, float centreY, float width)
    {
        bool equipped = RrtStore.Skin == skin;
        Color face = RrtPalette.Frame(skin);
        string tag = "House";
        if (skin >= 0)
        {
            tag = RrtSymbols.Key(skin);
        }

        RectTransform rect = RrtUi.At(frame, "Skin" + tag, centreX, centreY, width, 150f);
        Color rim = RrtPalette.Locked;
        if (equipped)
        {
            rim = RrtPalette.Amber;
        }

        RectTransform body = RrtUi.Surface(rect, this.Plate(), RrtPalette.Surface,
                                           RrtConfig.CardRadius, rim, RrtConfig.RimWidth);
        RectTransform swatch = RrtUi.Local(body, "Swatch", 0f, -18f, width - 60f, 54f);
        RrtUi.Plate(swatch, this.Plate(), face, 14f);
        RectTransform label = RrtUi.Local(body, "Label", 0f, 42f, width - 30f, 40f);
        string caption = "EQUIP";
        if (equipped)
        {
            caption = "EQUIPPED";
        }

        RrtUi.Label(label, this.Font(), caption, RrtConfig.CaptionSize,
                    equipped ? RrtPalette.Amber : RrtPalette.TextSoft);
        int captured = skin;
        UnityEngine.UI.Button button = RrtUi.Press(rect);
        button.onClick.AddListener(() => this.Equip(captured));
        PointerRouter router = PointerRouter.Instance;
        if (router != null)
        {
            router.Register(rect, button, RrtWidgets.LayerScreen);
        }
    }

    private void BuildSkinNote(RectTransform frame, float centreY)
    {
        RectTransform note = RrtUi.At(frame, "SkinNote", RrtConfig.CanvasHalf, centreY, 960f, 90f);
        RrtUi.Label(note, this.Font(),
                    RrtText.Lines("A SKIN CHANGES THE FRAME COLOUR ONLY.",
                                  "STRIPS, PAYOUTS AND WILDS ARE UNTOUCHED."),
                    RrtConfig.CaptionSize, RrtPalette.TextMuted);
    }

    private void Equip(int index)
    {
        RrtStore.SetSkin(index);
        this.Rebuild();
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
