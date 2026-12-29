using UnityEngine;

/// <summary>
/// The colour table of the cabinet: a night crossing lit by neon. Near-black asphalt for
/// every ground, magenta for rims and the primary call to action, cyan for the second
/// voice, and amber reserved for one thing only - credits and anything that pays.
///
/// The palette is DARK, and that decides how text works. The whole app shares ONE font
/// material carrying ONE outline, and that outline is the Ink below, so every word in the
/// game is LIGHT and reads against it. A dark caption on a dark outline is a blot no
/// backing can rescue, which is why there is no dark text colour in this file at all:
/// TextMuted, the dimmest one shipped, still measures 5.8:1 against the outline.
///
/// Measured against the outline (WCAG, computed from the sRGB values below):
/// TextHi 17.8:1, TextBody 13.6:1, TextSoft 9.3:1, TextMuted 5.8:1, Amber 10.8:1,
/// Cyan 14.6:1, Positive 11.5:1, Magenta 5.2:1. Locked is a FILL only - against the
/// outline it measures under 2:1 and is never put under a glyph.
/// </summary>
public static class RrtPalette
{
    /// <summary>Asphalt. The page ground, the vignette, and the colour the shared font
    /// outline is set to - so every text colour here is measured against it.</summary>
    public static Color Ink { get; } = new Color(0.039216f, 0.039216f, 0.058824f, 1f);

    /// <summary>Card bodies and sheet grounds.</summary>
    public static Color Surface { get; } = new Color(0.070588f, 0.070588f, 0.121569f, 1f);

    /// <summary>Raised plate: HUD band, bar tracks, reel cells.</summary>
    public static Color Raised { get; } = new Color(0.101961f, 0.101961f, 0.180392f, 1f);

    /// <summary>Deep blue: meter tracks, the inner plate of the reel frame, locked rows.</summary>
    public static Color Deep { get; } = new Color(0.086275f, 0.129412f, 0.243137f, 1f);

    /// <summary>Neon magenta. Rims, the primary key, the live pay line.</summary>
    public static Color Magenta { get; } = new Color(1f, 0f, 0.431373f, 1f);

    /// <summary>Neon cyan. The second voice: near-win teases, selected state, pay lines.</summary>
    public static Color Cyan { get; } = new Color(0f, 0.960784f, 1f, 1f);

    /// <summary>Amber. Credits, payouts, the feather meter, the feature frame. Nothing
    /// that is not a number the player earned is ever drawn in it.</summary>
    public static Color Amber { get; } = new Color(1f, 0.690196f, 0.125490f, 1f);

    /// <summary>Headings and values.</summary>
    public static Color TextHi { get; } = new Color(0.949020f, 0.956863f, 1f, 1f);

    /// <summary>Body copy.</summary>
    public static Color TextBody { get; } = new Color(0.839216f, 0.854902f, 0.949020f, 1f);

    /// <summary>Labels, captions and empty-state copy.</summary>
    public static Color TextSoft { get; } = new Color(0.662745f, 0.690196f, 0.839216f, 1f);

    /// <summary>The caption of a control that cannot be used yet.</summary>
    public static Color TextMuted { get; } = new Color(0.501961f, 0.537255f, 0.705882f, 1f);

    /// <summary>Something completed or claimed.</summary>
    public static Color Positive { get; } = new Color(0.231373f, 0.878431f, 0.541176f, 1f);

    /// <summary>A FILL for spent pips, locked rows and disabled plates. Never a text
    /// colour.</summary>
    public static Color Locked { get; } = new Color(0.290196f, 0.309804f, 0.431373f, 1f);

    /// <summary>The disabled plate of a control that is busy or out of reach.</summary>
    public static Color Dim { get; } = new Color(0.164706f, 0.164706f, 0.227451f, 1f);

    public static Color WithAlpha(Color source, float alpha)
    {
        return new Color(source.r, source.g, source.b, alpha);
    }

    /// <summary>Pull a colour toward the ground. A resting reel cell is the same cell as a
    /// paying one with the light taken out of it, so the two read as one object in two
    /// states rather than as two unrelated tiles.</summary>
    public static Color Cooled(Color source, float amount)
    {
        float keep = Mathf.Clamp01(1f - amount);
        return new Color(source.r * keep + Ink.r * amount,
                         source.g * keep + Ink.g * amount,
                         source.b * keep + Ink.b * amount,
                         source.a);
    }

    public static Color Blend(Color from, Color to, float amount)
    {
        return Color.Lerp(from, to, Mathf.Clamp01(amount));
    }

    /// <summary>
    /// The reel frame's colour. A completed charm unlocks its own face colour as a frame
    /// skin; -1 is the house frame nobody has to earn, so a new install is never looking
    /// at a placeholder.
    /// </summary>
    public static Color Frame(int skin)
    {
        if (skin < 0 || skin >= 5)
        {
            return Magenta;
        }

        return Face(skin);
    }

    /// <summary>The six faces each own a colour, but colour is never the only cue: every
    /// face also carries its own picture and its own three-letter key.</summary>
    public static Color Face(int index)
    {
        if (index == 1)
        {
            return Cyan;
        }

        if (index == 2)
        {
            return Positive;
        }

        if (index == 3)
        {
            return Amber;
        }

        if (index == 4)
        {
            return Magenta;
        }

        if (index == 5)
        {
            return TextHi;
        }

        return new Color(0.780392f, 0.701961f, 0.439216f, 1f);
    }
}
