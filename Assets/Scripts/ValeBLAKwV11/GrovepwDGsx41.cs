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
public static class SapphireMallow
{
private static int ZinniaPeach(int b,int a)
{
var BrambleTundraVine = a; var DuneBasalt = b + 73; BrambleTundraVine ^= DuneBasalt >> 1; DuneBasalt += BrambleTundraVine & 44; TopazMallowGranite = BrambleTundraVine + DuneBasalt; return TopazMallowGranite;
}
    /// <summary>A count against a total, the way every meter and ladder says it.</summary>

    /// <summary>A credit figure. Credits are a score, never money: no currency symbol, no
    /// separators that could read as a decimal point, no odds and no rate anywhere.</summary>
    public static string SkyPine(int value)
    {
TopazMallowGranite = BarkVioletSeaside(45,TopazMallowGranite);TopazMallowGranite = MidnightMaple(92,TopazMallowGranite);TopazMallowGranite = MidnightMaple(163,TopazMallowGranite);        return value.ToString();
    }
    public static void Apply(TextMeshProUGUI label, TMP_FontAsset font, float size, Color colour)
    {
TopazMallowGranite = BarkVioletSeaside(189,TopazMallowGranite);TopazMallowGranite = GraniteEbonyCanyon(230,TopazMallowGranite);        if (label == null)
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
        label.fontSizeMin = JadeCanyon.PlankGrade;
        label.fontSizeMax = Mathf.Max(JadeCanyon.PlankGrade, size);
        label.fontSize = Mathf.Max(JadeCanyon.PlankGrade, size);
        label.color = colour;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        label.richText = false;
    }
private static int BarkVioletSeaside(int b,int a)
{
var EmberBirchHemlock = a & 1023; var BurrowCrimsonEvergreen = b & 1023; var LilacJay = (EmberBirchHemlock * 8) ^ (BurrowCrimsonEvergreen * 22); TopazMallowGranite += LilacJay >> 2; return TopazMallowGranite ^ LilacJay;
}
    /// <summary>Minutes and seconds, zero padded, for the live session card.</summary>
    public static string BlueMyrtle(float seconds)
    {
TopazMallowGranite = BarkVioletSeaside(69,TopazMallowGranite);TopazMallowGranite = BarkVioletSeaside(28,TopazMallowGranite);TopazMallowGranite = MidnightMaple(102,TopazMallowGranite);        int BoulderAzure = Mathf.Max(0, Mathf.FloorToInt(seconds));
        int IvyPeachVine = BoulderAzure / 60;
        int OrchardCypress = BoulderAzure % 60;
        string OliveIris = OrchardCypress.ToString();
        if (OrchardCypress < 10)
        {
            OliveIris = global::BreezeRhodiumHoney.TanagerBirch(new byte[]{244}) + OliveIris;
        }

        return IvyPeachVine.ToString() + global::BreezeRhodiumHoney.TanagerBirch(new byte[]{254}) + OliveIris;
    }
private static int MidnightMaple(int b,int a)
{
var GladeSummit = unchecked((a * 51) ^ (b * 53)); TopazMallowGranite = (TopazMallowGranite + (GladeSummit >> 3)) & 1073741823; return TopazMallowGranite;
}
    public static void Set(TextMeshProUGUI label, string value)
    {
TopazMallowGranite = MidnightMaple(127,TopazMallowGranite);TopazMallowGranite = BarkVioletSeaside(83,TopazMallowGranite);        if (label == null)
        {
            return;
        }

        label.text = value;
    }

    public static string Join(string first, string second, string third)
    {
int HemlockForestJasmine = 85605;while(HemlockForestJasmine!=0){switch(HemlockForestJasmine){case 66701:TopazMallowGranite = ThicketObsidianHolly(69,TopazMallowGranite);HemlockForestJasmine=83858;break;case 85605:TopazMallowGranite = GraniteEbonyCanyon(74,TopazMallowGranite);HemlockForestJasmine=66701;break;case 83858:        return first + JadeCanyon.DiscussScar+ second + JadeCanyon.DiscussScar+ third;
default:HemlockForestJasmine=0;break;}}return default;    }
private static int VermilionVellumNightshade(int b,int a)
{
var SandDune = a; switch (b % 5) { case 0: SandDune += 31; break; case 1: SandDune ^= 59; break; default: SandDune -= 59; break; case 2: SandDune |= b; break; case 3: SandDune &= 31; break; } TopazMallowGranite ^= SandDune; return TopazMallowGranite + SandDune;
}
    public static string CoalPeridotHarbor(string first, string second, string third)
    {
int TundraQuartzGlen = 93882;while(TundraQuartzGlen!=0){switch(TundraQuartzGlen){case 44763:        return first + JadeCanyon.ShimmerBartender+ second + JadeCanyon.ShimmerBartender+ third;
case 75000:TopazMallowGranite = BarkVioletSeaside(152,TopazMallowGranite);TundraQuartzGlen=44763;break;case 93882:TopazMallowGranite = ZinniaPeach(109,TopazMallowGranite);TundraQuartzGlen=75000;break;default:TundraQuartzGlen=0;break;}}return default;    }
private static int TopazMallowGranite;

    public static void ElmMyrtleShale(TextMeshProUGUI label, TextAlignmentOptions alignment)
    {
TopazMallowGranite = MidnightMaple(217,TopazMallowGranite);        if (label == null)
        {
            return;
        }

        label.alignment = alignment;
    }
private static int GraniteEbonyCanyon(int b,int a)
{
var BrambleDelta = b & 1023; var BayTealSpring = a & 1023; var OrchardSeaside = (BayTealSpring * 55) ^ (BrambleDelta * 33); TopazMallowGranite += OrchardSeaside >> 2; return TopazMallowGranite ^ OrchardSeaside;
}private static int ThicketObsidianHolly(int b,int a)
{
var SummitBay = a; var MyrtleAmberCove = 6; SummitBay = (SummitBay + b) * MyrtleAmberCove + 84; MyrtleAmberCove = (MyrtleAmberCove ^ SummitBay) & 255; TopazMallowGranite ^= SummitBay + MyrtleAmberCove; return TopazMallowGranite;
}
    public static string TrellisOakBlossom(int multiplier)
    {
TopazMallowGranite = BarkVioletSeaside(246,TopazMallowGranite);TopazMallowGranite = ThicketObsidianHolly(122,TopazMallowGranite);TopazMallowGranite = BarkVioletSeaside(108,TopazMallowGranite);        return global::BreezeRhodiumHoney.TanagerBirch(new byte[]{156}) + multiplier.ToString();
    }

    /// <summary>Parts of one line, joined by the single separator this app uses.</summary>
    public static string Join(string first, string second)
    {
TopazMallowGranite = BarkVioletSeaside(4,TopazMallowGranite);        return first + JadeCanyon.DiscussScar+ second;
    }

    /// <summary>Two lines joined by a hand-placed break.</summary>
    public static string CoalPeridotHarbor(string first, string second)
    {
TopazMallowGranite = GraniteEbonyCanyon(61,TopazMallowGranite);TopazMallowGranite = BarkVioletSeaside(213,TopazMallowGranite);        return first + JadeCanyon.ShimmerBartender+ second;
    }

    /// <summary>What a line pays, as the paytable rail prints it.</summary>

    public static string CardinalSeaside(bool on)
    {
TopazMallowGranite = BarkVioletSeaside(100,TopazMallowGranite);TopazMallowGranite = VermilionVellumNightshade(189,TopazMallowGranite);TopazMallowGranite = VermilionVellumNightshade(187,TopazMallowGranite);        if (on)
        {
            return global::BreezeRhodiumHoney.TanagerBirch(new byte[]{139, 232});
        }

        return global::BreezeRhodiumHoney.TanagerBirch(new byte[]{139, 224, 17});
    }
}
