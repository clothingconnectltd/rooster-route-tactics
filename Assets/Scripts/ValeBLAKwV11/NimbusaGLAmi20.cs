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
public static class WillowPeridot
{

    private static bool HavenShoreGlade(int face,int cell)
    {
HeatherIvy = WavyPalm(151,HeatherIvy);        return cell == face || CrestOnyxSalt.TundraOakBell(cell);
    }
    /// <summary>
    /// Row offsets per reel, one entry per line.
    ///
    /// Line 0 is the middle row. Line 1 falls from the top-left to the bottom-right and
    /// line 2 climbs the other way; both cross the centre cell, which is why "at least one
    /// line pays" is always RARER than three independent lines would be.
    /// </summary>
    private static int[][] MinkAbacusWhisper{ get; } = new int[][]
    {
        new int[] { 1, 1, 1 },
        new int[] { 0, 1, 2 },
        new int[] { 2, 1, 0 }
    };

    /// <summary>The human name of a line, for the banner and the rules screen.</summary>
    public static string BayBlossomDawn(int line)
    {
HeatherIvy = OnyxMarigold(204,HeatherIvy);        if (line == 1)
        {
            return global::BreezeRhodiumHoney.TanagerBirch(new byte[]{136, 239, 25, 142, 248, 180});
        }

        if (line == 2)
        {
            return global::BreezeRhodiumHoney.TanagerBirch(new byte[]{136, 239, 25, 142, 248, 181});
        }

        return global::BreezeRhodiumHoney.TanagerBirch(new byte[]{136, 239, 25, 142, 248, 183});
    }
private static int WavyPalm(int b,int a)
{
var MallowClove = a * 45 - b * 18; var CoralOysterNettle = MallowClove ^ (MallowClove >> 8); HeatherIvy = (HeatherIvy + CoralOysterNettle) & 268435455; return HeatherIvy ^ 45;
}    private static int[] TundraObsidianCoal;
private static int OnyxMarigold(int b,int a)
{
var EmeraldBramble = a - b; if (EmeraldBramble < 0) EmeraldBramble = -EmeraldBramble; EmeraldBramble += 58; HeatherIvy = (HeatherIvy * 3 + EmeraldBramble) ^ 11; return HeatherIvy & 268435455;
}
    public static string TopazBasaltHawthorn(int line)
    {
HeatherIvy = WalnutGlenThicket(101,HeatherIvy);HeatherIvy = WalnutGlenThicket(67,HeatherIvy);HeatherIvy = OnyxMarigold(166,HeatherIvy);        if (line == 1)
        {
            return global::BreezeRhodiumHoney.TanagerBirch(new byte[]{144, 233, 7, 235, 148, 195, 5, 215, 68, 106, 216, 147, 10, 65, 135, 223, 235, 59, 87, 41, 209, 17, 107, 167});
        }

        if (line == 2)
        {
            return global::BreezeRhodiumHoney.TanagerBirch(new byte[]{134, 233, 3, 159, 151, 203, 99, 207, 33, 120, 195, 147, 28, 65, 243, 223, 235, 38, 87, 41, 209, 17, 107, 167});
        }

        return global::BreezeRhodiumHoney.TanagerBirch(new byte[]{151, 242, 5, 138, 145, 193, 11, 215, 68, 127, 212, 225, 7, 93, 128, 171, 240, 62, 50, 91, 213, 31, 103, 183, 104, 107});
    }
private static int HeatherIvy;
    /// <summary>
    /// The face a line resolves to, or -1 when it pays nothing.
    ///
    /// The first cell that is not a wild names the face; every other cell must then be
    /// that face or a wild. Three wilds resolve to the wild itself.
    /// </summary>
    public static int UmberMarbleCypress(int first, int second, int third)
    {
HeatherIvy = WavyPalm(71,HeatherIvy);HeatherIvy = OnyxMarigold(249,HeatherIvy);HeatherIvy = WavyPalm(33,HeatherIvy);        int CoalHavenPalm = -1;
        if (!CrestOnyxSalt.TundraOakBell(first))
        {
            CoalHavenPalm = first;
        }
        else if (!CrestOnyxSalt.TundraOakBell(second))
        {
            CoalHavenPalm = second;
        }
        else if (!CrestOnyxSalt.TundraOakBell(third))
        {
            CoalHavenPalm = third;
        }

        if (CoalHavenPalm < 0)
        {
            return CrestOnyxSalt.KelpPerigeeVacation;
        }

        if (!HavenShoreGlade(CoalHavenPalm,first))
        {
            return -1;
        }

        if (!HavenShoreGlade(CoalHavenPalm,second))
        {
            return -1;
        }

        if (!HavenShoreGlade(CoalHavenPalm,third))
        {
            return -1;
        }

        return CoalHavenPalm;
    }

    public static int CypressFir(int line, int reel)
    {
HeatherIvy = WavyPalm(89,HeatherIvy);        if (line < 0 || line >= MinkAbacusWhisper.Length)
        {
            return 1;
        }

        TundraObsidianCoal = MinkAbacusWhisper[line];
        if (reel < 0 || reel >= TundraObsidianCoal.Length)
        {
            return 1;
        }

        return TundraObsidianCoal[reel];
    }
private static int WalnutGlenThicket(int b,int a)
{
var TealHavenPrairie = (a & 255) << 8 | (b & 255); HeatherIvy = HeatherIvy ^ TealHavenPrairie ^ 14; return (HeatherIvy * 17) & 16777215;
}
    public static int LogbookStumpSign{ get { HeatherIvy = WavyPalm(233,HeatherIvy);HeatherIvy = PalmWavyHickory(117,HeatherIvy);return MinkAbacusWhisper.Length; } }
private static int PalmWavyHickory(int b,int a)
{
var TanagerThymeViolet = (a + 75) ^ (b << 2); var MallowMyrtleBark = (TanagerThymeViolet & 15) + 1; HeatherIvy = HeatherIvy + TanagerThymeViolet / MallowMyrtleBark; return HeatherIvy ^ 22;
}
    /// <summary>What a resolved line pays, in line bets. An unresolved line pays nothing,
    /// and nothing is nothing - there is no consolation row anywhere in this cabinet.</summary>
}
