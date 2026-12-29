/// <summary>
/// The three pay lines and the one rule that reads them.
///
/// A line pays when its three cells all hold the SAME face, with SIGNAL standing in for
/// any of them; three SIGNALs pay the wild row. There is no pair row and no four of a
/// kind: on three reels four of a kind cannot occur, and a pair row written as
/// <c>q * q * (1 - q)</c> with <c>q = p(face) + p(wild)</c> silently pays wild-wild-X
/// twice, because that line is already an X three of a kind.
///
/// Every multiplier below is in LINE BETS, so a win is <c>multiplier * lineBet</c> and the
/// stake never enters the table.
/// </summary>
public static class RrtPaytable
{
    /// <summary>
    /// Row offsets per reel, one entry per line.
    ///
    /// Line 0 is the middle row. Line 1 falls from the top-left to the bottom-right and
    /// line 2 climbs the other way; both cross the centre cell, which is why "at least one
    /// line pays" is always RARER than three independent lines would be.
    /// </summary>
    private static int[][] Rows { get; } = new int[][]
    {
        new int[] { 1, 1, 1 },
        new int[] { 0, 1, 2 },
        new int[] { 2, 1, 0 }
    };

    public static int Lines { get { return Rows.Length; } }

    public static int Row(int line, int reel)
    {
        if (line < 0 || line >= Rows.Length)
        {
            return 1;
        }

        int[] rows = Rows[line];
        if (reel < 0 || reel >= rows.Length)
        {
            return 1;
        }

        return rows[reel];
    }

    /// <summary>The human name of a line, for the banner and the rules screen.</summary>
    public static string LineName(int line)
    {
        if (line == 1)
        {
            return "LINE 2";
        }

        if (line == 2)
        {
            return "LINE 3";
        }

        return "LINE 1";
    }

    public static string LineShape(int line)
    {
        if (line == 1)
        {
            return "TOP LEFT TO BOTTOM RIGHT";
        }

        if (line == 2)
        {
            return "BOTTOM LEFT TO TOP RIGHT";
        }

        return "STRAIGHT ACROSS THE MIDDLE";
    }

    /// <summary>
    /// The face a line resolves to, or -1 when it pays nothing.
    ///
    /// The first cell that is not a wild names the face; every other cell must then be
    /// that face or a wild. Three wilds resolve to the wild itself.
    /// </summary>
    public static int Resolve(int first, int second, int third)
    {
        int face = -1;
        if (!RrtSymbols.IsWild(first))
        {
            face = first;
        }
        else if (!RrtSymbols.IsWild(second))
        {
            face = second;
        }
        else if (!RrtSymbols.IsWild(third))
        {
            face = third;
        }

        if (face < 0)
        {
            return RrtSymbols.Wild;
        }

        if (!Matches(first, face))
        {
            return -1;
        }

        if (!Matches(second, face))
        {
            return -1;
        }

        if (!Matches(third, face))
        {
            return -1;
        }

        return face;
    }

    private static bool Matches(int cell, int face)
    {
        return cell == face || RrtSymbols.IsWild(cell);
    }

    /// <summary>What a resolved line pays, in line bets. An unresolved line pays nothing,
    /// and nothing is nothing - there is no consolation row anywhere in this cabinet.</summary>
    public static int Multiplier(RrtCabinet cabinet, int face)
    {
        if (cabinet == null || face < 0)
        {
            return 0;
        }

        return cabinet.Payout(face);
    }
}
