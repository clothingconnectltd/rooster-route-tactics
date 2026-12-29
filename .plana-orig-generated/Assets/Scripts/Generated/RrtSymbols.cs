/// <summary>
/// The ONE shared face pool. Every reel cell, every paytable chip, every charm socket and
/// every mission line reads this table; there is never a second pool anywhere in the
/// project, so a face cannot mean one thing on the reels and another on the shelf.
///
/// SIGNAL is the wild. It substitutes for any face when a line is read, and three of them
/// pay the wild row of the cabinet in play.
/// </summary>
public static class RrtSymbols
{
    public static int Grain { get; } = 0;

    public static int Feather { get; } = 1;

    public static int Egg { get; } = 2;

    public static int Lantern { get; } = 3;

    public static int Crest { get; } = 4;

    /// <summary>The wild. It is the last index on purpose: every loop that walks the
    /// ordinary faces runs to <see cref="Wild"/> and stops.</summary>
    public static int Wild { get; } = 5;

    public static int Count { get; } = 6;

    private static string[] Names { get; } = new string[]
    {
        "GRAIN", "FEATHER", "EGG", "LANTERN", "CREST", "SIGNAL"
    };

    /// <summary>The three-letter key printed on a reel cell and on a paytable chip. It is
    /// the cue that still works when the colour does not, and it is ASCII, because the
    /// generated font atlas carries nothing else.</summary>
    private static string[] Keys { get; } = new string[]
    {
        "GRN", "FTH", "EGG", "LTN", "CRS", "SIG"
    };

    private static string[] Roles { get; } = new string[]
    {
        "LOW", "LOW", "MID", "MID HIGH", "TOP", "WILD"
    };

    public static string Name(int face)
    {
        if (face < 0 || face >= Names.Length)
        {
            return Names[0];
        }

        return Names[face];
    }

    public static string Key(int face)
    {
        if (face < 0 || face >= Keys.Length)
        {
            return Keys[0];
        }

        return Keys[face];
    }

    public static string Role(int face)
    {
        if (face < 0 || face >= Roles.Length)
        {
            return Roles[0];
        }

        return Roles[face];
    }

    public static bool IsWild(int face)
    {
        return face == Wild;
    }
}
