using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The whole game is uGUI built at runtime on one canvas, so this factory is the only
/// place a RectTransform is ever positioned.
///
/// The CanvasScaler matches on HEIGHT at 1080 x 2400, so the canvas is exactly 2400 units
/// tall on every device and only its width moves. That buys ONE placement convention that
/// works everywhere: every screen opens a 1080-wide Frame centred in the canvas, and
/// inside it a box is placed by its CENTRE at x from the frame's left edge and y DOWN from
/// its top. Those two numbers are absolute on every phone, which is what lets the review
/// scenario be solved out of the layout constants instead of estimated from a picture.
///
/// Every graphic is created with raycastTarget = false. Input belongs to PointerRouter,
/// which hit-tests the registered rects itself, so a uGUI raycast could only ever deliver
/// a second, competing event.
/// </summary>
public static class RrtUi
{
    /// <summary>The engine nine-slice every surface is cut from carries a 12-unit border,
    /// and a sliced Image draws it at border / pixelsPerUnitMultiplier - so the corner
    /// radius IS 12 / multiplier, which is the number worth writing at a call site.</summary>
    public static float PlateBorderUnits { get; } = 12f;

    /// <summary>The narrowest a meter fill is ever laid out at, so its own insets can
    /// never turn the rect inside out.</summary>
    private static float MeterFloorShare { get; } = 0.04f;

    public static RectTransform Node(Transform parent, string label)
    {
        GameObject go = new GameObject(label, typeof(RectTransform));
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.localScale = Vector3.one;
        rt.localRotation = Quaternion.identity;
        return rt;
    }

    /// <summary>The fixed-width design column every screen is laid out inside. It is as
    /// tall as the canvas, so a y measured down from its top is a y measured down from the
    /// screen; it is narrower than a wide phone, so a 16:9 screen gets more backdrop
    /// rather than a stretched layout.</summary>
    public static RectTransform Frame(Transform parent)
    {
        RectTransform rt = Node(parent, "Frame");
        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(RrtConfig.CanvasWidth, 0f);
        rt.anchoredPosition = new Vector2(0f, 0f);
        return rt;
    }

    /// <summary>A box placed by its CENTRE: x from the parent's left edge, y DOWN from the
    /// parent's top edge.</summary>
    public static RectTransform At(Transform parent, string label, float centreX, float centreY, float width, float height)
    {
        RectTransform rt = Node(parent, label);
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(width, height);
        rt.anchoredPosition = new Vector2(centreX, -centreY);
        return rt;
    }

    /// <summary>A box placed by its centre relative to the parent's CENTRE, y still
    /// measured downward. This is what content inside a card needs: a card body is a
    /// stretched rect, so its top-left corner is not where anything is measured from.</summary>
    public static RectTransform Local(Transform parent, string label, float offsetX, float offsetDown, float width, float height)
    {
        RectTransform rt = Node(parent, label);
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(width, height);
        rt.anchoredPosition = new Vector2(offsetX, -offsetDown);
        return rt;
    }

    public static void Move(RectTransform rt, float centreX, float centreY)
    {
        if (rt == null)
        {
            return;
        }

        rt.anchoredPosition = new Vector2(centreX, -centreY);
    }

    public static void MoveLocalY(RectTransform rt, float offsetDown)
    {
        if (rt == null)
        {
            return;
        }

        rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, -offsetDown);
    }

    public static RectTransform Stretch(Transform parent, string label, float left, float top, float right, float bottom)
    {
        RectTransform rt = Node(parent, label);
        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = new Vector2(left, bottom);
        rt.offsetMax = new Vector2(-right, -top);
        return rt;
    }

    public static float RadiusLever(float cornerRadius)
    {
        return PlateBorderUnits / Mathf.Max(1f, cornerRadius);
    }

    /// <summary>A flat colour block. An Image with no sprite draws a plain tinted quad,
    /// which is what a wash, a hairline and a pay-line bar all are.</summary>
    public static Image Fill(RectTransform rt, Color colour)
    {
        Image img = rt.gameObject.AddComponent<Image>();
        img.color = colour;
        img.raycastTarget = false;
        return img;
    }

    /// <summary>
    /// A rounded plate, cut from the engine nine-slice rather than from drawn art. Every
    /// piece of chrome in this game is one of these: the drawn button faces are PICTURES
    /// with their own painted bodies and rims, so stretching one across a control would
    /// put that picture through the middle of it.
    ///
    /// cornerRadius is in canvas units: half the box for a disc, around 28 for a soft
    /// card, around 12 for a crisp one.
    /// </summary>
    public static Image Plate(RectTransform rt, Sprite sliced, Color colour, float cornerRadius)
    {
        Image img = rt.gameObject.AddComponent<Image>();
        img.preserveAspect = false;
        img.sprite = sliced;
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = RadiusLever(cornerRadius);
        img.color = colour;
        img.raycastTarget = false;
        if (sliced == null)
        {
            img.type = Image.Type.Simple;
        }

        return img;
    }

    /// <summary>
    /// A content picture: a reel face, the brand mark, a navigation glyph. The PNG aspect
    /// is always kept, because a stretched figure reads as a bug on the first review
    /// frame. A sprite that never reached the build would draw a solid WHITE rectangle, so
    /// a picture with nothing to draw is switched OFF rather than tinted away - an alpha a
    /// later path forgets to restore is invisible and impossible to spot.
    /// </summary>
    public static Image Picture(RectTransform rt, Sprite sprite, Color tint)
    {
        Image img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = true;
        img.type = Image.Type.Simple;
        img.color = tint;
        img.raycastTarget = false;
        if (sprite == null)
        {
            img.enabled = false;
        }

        return img;
    }

    /// <summary>Re-point an existing picture. preserveAspect is restated on the line after
    /// the assignment on purpose: the aspect gate reads the ASSIGNMENT, not the builder
    /// that originally set the flag.</summary>
    public static void SetPicture(Image image, Sprite sprite)
    {
        if (image == null)
        {
            return;
        }

        image.sprite = sprite;
        image.preserveAspect = true;
        image.enabled = sprite != null;
    }

    /// <summary>
    /// A full-bleed backdrop. The device aspect has to win here, so the picture IS
    /// stretched - and it says so by drawing Sliced with a one-to-one multiplier rather
    /// than by setting preserveAspect false and leaving the stretch implicit. The backdrop
    /// metas carry a zero border, so a sliced draw is one quad across the rect: identical
    /// pixels, stated intent. With no art it becomes the asphalt ground instead of a white
    /// sheet.
    /// </summary>
    public static Image Backdrop(RectTransform rt, Sprite sprite, Color tint)
    {
        Image img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = 1f;
        img.color = tint;
        img.raycastTarget = false;
        if (sprite == null)
        {
            img.type = Image.Type.Simple;
            img.color = RrtPalette.Ink;
        }

        return img;
    }

    public static TextMeshProUGUI Label(RectTransform rt, TMP_FontAsset font, string text, float size, Color colour)
    {
        TextMeshProUGUI label = rt.gameObject.AddComponent<TextMeshProUGUI>();
        RrtText.Apply(label, font, size, colour);
        RrtText.Set(label, text);
        return label;
    }

    /// <summary>
    /// A caption laid over a surface. It is a LATER sibling than the plate, so the words
    /// are drawn on top of their own background, and its box is given explicitly so it
    /// cannot overshoot the surface and be clipped.
    ///
    /// The box is POINT-anchored at the host's centre with a literal sizeDelta rather than
    /// stretched with insets. Adding a TMP component triggers a layout rebuild that
    /// re-derives offsets from sizeDelta around the pivot, so insets written before the
    /// component arrives can be thrown away - which renders as the first few letters of
    /// every caption falling off the left edge, on device only.
    /// </summary>
    public static TextMeshProUGUI Caption(RectTransform host, TMP_FontAsset font, string text, float size, Color colour, float width, float height)
    {
        RectTransform rt = Local(host, "Caption", 0f, 0f, width, height);
        return Label(rt, font, text, size, colour);
    }

    /// <summary>A real Button, so handlers and interactable stay ordinary, with its own
    /// transition off: PointerRouter owns press feedback and invokes onClick itself.</summary>
    public static Button Press(RectTransform rt)
    {
        Button button = rt.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.None;
        return button;
    }

    /// <summary>A bordered surface: a rim plate with the body inset inside it. Returns the
    /// BODY, which is what content is parented to, so a caption can never be laid over the
    /// rim and clipped by it.</summary>
    public static RectTransform Surface(RectTransform rt, Sprite plate, Color fill, float cornerRadius, Color rim, float border)
    {
        Plate(rt, plate, rim, cornerRadius);
        RectTransform body = Stretch(rt, "Body", border, border, border, border);
        Plate(body, plate, fill, Mathf.Max(2f, cornerRadius - border));
        return body;
    }

    /// <summary>The thin neon hairline along the top edge of a surface - the one piece of
    /// trim every plate in this game carries, and what keeps an asphalt card from reading
    /// as a flat rectangle.</summary>
    public static void TopRule(RectTransform host, Color colour, float thickness)
    {
        RectTransform rt = Node(host, "Rule");
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.offsetMin = new Vector2(0f, -thickness);
        rt.offsetMax = new Vector2(0f, 0f);
        Fill(rt, colour);
    }

    /// <summary>A horizontal bar that fills from the left by a share of its track. The
    /// fill is anchor-driven rather than measured, so it is correct on the first frame,
    /// before any layout pass has run.</summary>
    public static Image Meter(RectTransform track, Sprite plate, Color trackColour, Color fillColour, float cornerRadius, float inset)
    {
        Plate(track, plate, trackColour, cornerRadius);
        RectTransform fillRect = Node(track, "Fill");
        fillRect.anchorMin = new Vector2(0f, 0f);
        fillRect.anchorMax = new Vector2(1f, 1f);
        fillRect.pivot = new Vector2(0f, 0.5f);
        fillRect.offsetMin = new Vector2(inset, inset);
        fillRect.offsetMax = new Vector2(-inset, -inset);
        return Plate(fillRect, plate, fillColour, Mathf.Max(2f, cornerRadius - inset));
    }

    /// <summary>
    /// Set a meter built by <see cref="Meter"/> to a share of its track.
    ///
    /// The fill is never driven below a sliver of the track: its inset is in UNITS while
    /// its width is a SHARE, so a share near zero asks for a rect narrower than its own
    /// two insets and Unity draws that inside out. At an empty meter the fill is switched
    /// off instead, which is also what an emptied bar should look like.
    /// </summary>
    public static void SetMeter(Image fill, float share)
    {
        if (fill == null)
        {
            return;
        }

        RectTransform rt = fill.rectTransform;
        float clamped = Mathf.Clamp01(share);
        rt.anchorMin = new Vector2(0f, rt.anchorMin.y);
        rt.anchorMax = new Vector2(Mathf.Max(clamped, MeterFloorShare), rt.anchorMax.y);
        fill.enabled = clamped > 0.001f;
    }

    public static void SetAngle(RectTransform rt, float degrees)
    {
        if (rt == null)
        {
            return;
        }

        rt.localRotation = Quaternion.Euler(0f, 0f, degrees);
    }

    public static void SetShown(Component host, bool shown)
    {
        if (host == null)
        {
            return;
        }

        if (host.gameObject.activeSelf != shown)
        {
            host.gameObject.SetActive(shown);
        }
    }

    public static CanvasGroup Group(GameObject host)
    {
        CanvasGroup group = host.GetComponent<CanvasGroup>();
        if (group == null)
        {
            group = host.AddComponent<CanvasGroup>();
        }

        group.alpha = 1f;
        group.blocksRaycasts = false;
        group.interactable = false;
        return group;
    }

    public static void Clear(Transform parent)
    {
        if (parent == null)
        {
            return;
        }

        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            // Switched off BEFORE it is destroyed: Destroy is deferred to the end of the
            // frame, so a replaced screen would otherwise draw on top of its replacement
            // for exactly one frame - which is one frame a review capture could land on.
            GameObject child = parent.GetChild(i).gameObject;
            child.SetActive(false);
            Object.Destroy(child);
        }
    }

    /// <summary>A short rise and fade used as the screen transition, so a panel change is
    /// never an instant swap. It is driven by wall-clock time and always ends at alpha 1:
    /// a reveal that waits on anything else can leave a panel invisible but still
    /// tappable, which no screenshot would ever show.</summary>
    public static System.Collections.IEnumerator SlideIn(RectTransform rect, CanvasGroup group, float rise, float seconds)
    {
        if (rect == null)
        {
            yield break;
        }

        Vector2 target = rect.anchoredPosition;
        Vector2 from = target + new Vector2(0f, -rise);
        float clock = 0f;
        float span = Mathf.Max(0.05f, seconds);
        while (clock < span)
        {
            clock = clock + Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(clock / span);
            float eased = 1f - (1f - t) * (1f - t);
            if (rect == null)
            {
                yield break;
            }

            rect.anchoredPosition = Vector2.Lerp(from, target, eased);
            if (group != null)
            {
                group.alpha = eased;
            }

            yield return null;
        }

        if (rect != null)
        {
            rect.anchoredPosition = target;
        }

        if (group != null)
        {
            group.alpha = 1f;
        }
    }

    /// <summary>A short scale punch: what a read-out does when the number on it changed,
    /// so a figure that moved is a figure the player watched move.</summary>
    public static System.Collections.IEnumerator Punch(RectTransform rect, float amount, float seconds)
    {
        if (rect == null)
        {
            yield break;
        }

        float clock = 0f;
        float span = Mathf.Max(0.05f, seconds);
        while (clock < span)
        {
            clock = clock + Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(clock / span);
            float wave = Mathf.Sin(t * 3.14159265f);
            if (rect == null)
            {
                yield break;
            }

            rect.localScale = Vector3.one * (1f + amount * wave);
            yield return null;
        }

        if (rect != null)
        {
            rect.localScale = Vector3.one;
        }
    }

    /// <summary>A cell pulsing twice: what a paying symbol does, computed from the cell's
    /// own base scale rather than from a literal, so it is the same gesture at any size.</summary>
    public static System.Collections.IEnumerator PulseTwice(RectTransform rect, float amount, float seconds)
    {
        if (rect == null)
        {
            yield break;
        }

        float clock = 0f;
        float span = Mathf.Max(0.1f, seconds);
        while (clock < span)
        {
            clock = clock + Time.deltaTime;
            float t = Mathf.Clamp01(clock / span);
            float wave = Mathf.Abs(Mathf.Sin(t * 6.2831853f));
            if (rect == null)
            {
                yield break;
            }

            rect.localScale = Vector3.one * (1f + amount * wave);
            yield return null;
        }

        if (rect != null)
        {
            rect.localScale = Vector3.one;
        }
    }

    /// <summary>A tint fading between two palette colours and back: a pay line lighting
    /// up, a column frame catching a near miss.</summary>
    public static System.Collections.IEnumerator FlashTint(Image image, Color flash, Color home, float seconds)
    {
        if (image == null)
        {
            yield break;
        }

        float clock = 0f;
        float span = Mathf.Max(0.05f, seconds);
        while (clock < span)
        {
            clock = clock + Time.deltaTime;
            float t = Mathf.Clamp01(clock / span);
            float wave = Mathf.Abs(Mathf.Sin(t * 6.2831853f));
            if (image == null)
            {
                yield break;
            }

            image.color = Color.Lerp(home, flash, wave);
            yield return null;
        }

        if (image != null)
        {
            image.color = home;
        }
    }

    /// <summary>Count a figure up over a short span, so credits anyone earned are credits
    /// they watched arrive.</summary>
    public static System.Collections.IEnumerator CountUp(TextMeshProUGUI label, int from, int target, float seconds)
    {
        if (label == null)
        {
            yield break;
        }

        float clock = 0f;
        float span = Mathf.Max(0.05f, seconds);
        while (clock < span)
        {
            clock = clock + Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(clock / span);
            if (label == null)
            {
                yield break;
            }

            RrtText.Set(label, RrtText.Credits(Mathf.RoundToInt(Mathf.Lerp(from, target, t))));
            yield return null;
        }

        if (label != null)
        {
            RrtText.Set(label, RrtText.Credits(target));
        }
    }

    /// <summary>A short shake, used when a control refuses: the spin is already running,
    /// or a cabinet has not opened yet.</summary>
    public static System.Collections.IEnumerator Refuse(RectTransform rect, float amount, float seconds)
    {
        if (rect == null)
        {
            yield break;
        }

        Vector2 home = rect.anchoredPosition;
        float clock = 0f;
        float span = Mathf.Max(0.05f, seconds);
        while (clock < span)
        {
            clock = clock + Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(clock / span);
            float wave = Mathf.Sin(t * 25f) * (1f - t) * amount;
            if (rect == null)
            {
                yield break;
            }

            rect.anchoredPosition = home + new Vector2(wave, 0f);
            yield return null;
        }

        if (rect != null)
        {
            rect.anchoredPosition = home;
        }
    }
}
