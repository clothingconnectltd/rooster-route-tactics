/// <summary>
/// The standings board on the hub.
///
/// It is LOCAL and says so on screen: seven fictional handles generated from the day, plus
/// the player's own best run, sorted together. There is no account, no server and no
/// network code anywhere in this app - the board is a target to beat, not a claim about
/// anybody else.
/// </summary>
public sealed class RrtRosterRow
{
    private string _handle = "";

    private int _score;

    private bool _player;

    public RrtRosterRow Init(string handle, int score, bool player)
    {
        this._handle = handle;
        this._score = score;
        this._player = player;
        return this;
    }

    public string Handle { get { return this._handle; } }

    public int Score { get { return this._score; } }

    public bool Player { get { return this._player; } }
}

public static class RrtRoster
{
    /// <summary>The handle is built from two halves, so the day's roster reads as a set of
    /// regulars rather than as a word list with the index appended.</summary>
    private static string[] Heads { get; } = new string[]
    {
        "NIGHT", "LANTERN", "COOP", "ASPHALT", "DAWN", "NEON", "GRAVEL", "FEATHER",
        "SIGNAL", "CREST", "BARN", "MILE"
    };

    private static string[] Tails { get; } = new string[]
    {
        "RUNNER", "WALKER", "KEEPER", "RIDER", "PILOT", "SCOUT", "HAND", "WARDEN"
    };

    public static int Size { get; } = 7;

    /// <summary>
    /// The day's board with the player's own best run folded in and the whole thing
    /// re-ranked. A better run really does move the player up, which is the visible
    /// confirmation the standings card owes its reader.
    /// </summary>
    public static RrtRosterRow[] ForDay(int day, int playerBest)
    {
        System.Random random = RrtRng.Open(day * 15485863, 31);
        RrtRosterRow[] rows = new RrtRosterRow[Size + 1];
        for (int i = 0; i < Size; i++)
        {
            string handle = Heads[random.Next(Heads.Length)] + " " + Tails[random.Next(Tails.Length)];
            int score = 900 + random.Next(42) * 180;
            rows[i] = new RrtRosterRow().Init(handle, score, false);
        }

        rows[Size] = new RrtRosterRow().Init("YOU", playerBest, true);
        Sort(rows);
        return rows;
    }

    /// <summary>Where the player sits, counted from one.</summary>
    public static int RankOf(RrtRosterRow[] rows)
    {
        for (int i = 0; i < rows.Length; i++)
        {
            if (rows[i].Player)
            {
                return i + 1;
            }
        }

        return rows.Length;
    }

    private static void Sort(RrtRosterRow[] rows)
    {
        for (int i = 1; i < rows.Length; i++)
        {
            RrtRosterRow value = rows[i];
            int j = i - 1;
            while (j >= 0 && rows[j].Score < value.Score)
            {
                rows[j + 1] = rows[j];
                j = j - 1;
            }

            rows[j + 1] = value;
        }
    }
}
