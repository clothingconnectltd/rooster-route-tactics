using TMPro;
using UnityEngine;

/// <summary>
/// The one place every label in this game is configured: word wrap OFF so the engine never
/// decides where a line ends, breaks placed by hand in the string, autosize ALWAYS on, and
/// the minimum held at the readability floor.
///
/// The minimum is the size that actually ships, because autosize shrinks a line that does
/// not fit down to exactly it - a low minimum turns "too long" into "unreadable in
/// release". A line that will not fit at the floor gets a hand-placed break instead.
///
/// Nothing here reads fontMaterial: on a label whose first frame has not run that throws
/// rather than returning null. The outline lives in the one shared font material, themed
/// to asphalt for this palette, so no label needs an instance of its own - and every text
/// colour in this project is light.
///
/// Every string the game shows is ASCII. The generated atlas carries nothing else, so a
/// middle dot or an arrow would arrive as a box.
/// </summary>
public static class RrtText
{
    public static void Apply(TextMeshProUGUI label, TMP_FontAsset font, float size, Color colour)
    {
        if (label == null)
        {
            return;
        }

        if (font != null)
        {
            label.font = font;
        }

        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.overflowMode = TextOverflowModes.Overflow;
        label.enableAutoSizing = true;
        label.fontSizeMin = RrtConfig.FontMin;
        label.fontSizeMax = Mathf.Max(RrtConfig.FontMin, size);
        label.fontSize = Mathf.Max(RrtConfig.FontMin, size);
        label.color = colour;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        label.richText = false;
    }

    public static void Set(TextMeshProUGUI label, string value)
    {
        if (label == null)
        {
            return;
        }

        label.text = value;
    }

    public static void Tint(TextMeshProUGUI label, Color colour)
    {
        if (label == null)
        {
            return;
        }

        label.color = colour;
    }

    public static void Align(TextMeshProUGUI label, TextAlignmentOptions alignment)
    {
        if (label == null)
        {
            return;
        }

        label.alignment = alignment;
    }

    /// <summary>Two lines joined by a hand-placed break.</summary>
    public static string Lines(string first, string second)
    {
        return first + RrtConfig.Br + second;
    }

    public static string Lines(string first, string second, string third)
    {
        return first + RrtConfig.Br + second + RrtConfig.Br + third;
    }

    /// <summary>Parts of one line, joined by the single separator this app uses.</summary>
    public static string Join(string first, string second)
    {
        return first + RrtConfig.Sep + second;
    }

    public static string Join(string first, string second, string third)
    {
        return first + RrtConfig.Sep + second + RrtConfig.Sep + third;
    }

    /// <summary>A count against a total, the way every meter and ladder says it.</summary>
    public static string OutOf(int value, int total)
    {
        return value.ToString() + " / " + total.ToString();
    }

    /// <summary>A credit figure. Credits are a score, never money: no currency symbol, no
    /// separators that could read as a decimal point, no odds and no rate anywhere.</summary>
    public static string Credits(int value)
    {
        return value.ToString();
    }

    public static string Times(int multiplier)
    {
        return "X" + multiplier.ToString();
    }

    /// <summary>What a line pays, as the paytable rail prints it.</summary>
    public static string Pays(int lineBets)
    {
        return "X" + lineBets.ToString();
    }

    public static string Switch(bool on)
    {
        if (on)
        {
            return "ON";
        }

        return "OFF";
    }

    /// <summary>Minutes and seconds, zero padded, for the live session card.</summary>
    public static string Clock(float seconds)
    {
        int whole = Mathf.Max(0, Mathf.FloorToInt(seconds));
        int minutes = whole / 60;
        int rest = whole % 60;
        string tail = rest.ToString();
        if (rest < 10)
        {
            tail = "0" + tail;
        }

        return minutes.ToString() + ":" + tail;
    }
}
