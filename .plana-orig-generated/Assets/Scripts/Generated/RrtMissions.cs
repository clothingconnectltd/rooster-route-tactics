/// <summary>
/// The three daily tasks, GENERATED from the day rather than written out.
///
/// A generated target is only shown once it has been checked completable inside a normal
/// session: every kind carries the rate it really occurs at, measured by driving the
/// shipped engine, and a target above a fifth more than a hundred spins would produce is
/// thrown away and redrawn. Twenty redraws without a usable set and the hardcoded set
/// ships instead - the fallback is a guarantee, not the game.
/// </summary>
public sealed class RrtMission
{
    private int _kind;

    private int _target;

    private int _reward;

    public RrtMission Init(int kind, int target, int reward)
    {
        this._kind = kind;
        this._target = target;
        this._reward = reward;
        return this;
    }

    public int Kind { get { return this._kind; } }

    public int Target { get { return this._target; } }

    public int Reward { get { return this._reward; } }

    public string Title { get { return RrtMissions.Title(this._kind); } }

    public string Note { get { return RrtMissions.Note(this._kind); } }
}

public static class RrtMissions
{
    public static int KindSpins { get; } = 0;

    public static int KindWins { get; } = 1;

    public static int KindTeases { get; } = 2;

    public static int KindRuns { get; } = 3;

    public static int KindCredits { get; } = 4;

    public static int KindTopLine { get; } = 5;

    private static int Kinds { get; } = 6;

    /// <summary>
    /// How often each kind really happens per hundred paid spins, MEASURED by driving the
    /// shipped engine over two million spins per cabinet. These are the numbers the
    /// completability check is made against, so a task can never ask for something the
    /// cabinet does not produce.
    /// </summary>
    private static float[] RatePer100 { get; } = new float[]
    {
        100f, 33f, 5.3f, 7.6f, 2760f, 2.1f
    };

    private static string[] Titles { get; } = new string[]
    {
        "KEEP THE LANE BUSY",
        "LIGHT UP THE LINES",
        "RIDE THE NEAR MISSES",
        "OPEN THE DAWN RUNS",
        "BANK THE CREDITS",
        "LAND THE TOP FACE"
    };

    private static string[] Notes { get; } = new string[]
    {
        "PAID SPINS TAKEN",
        "SPINS THAT PAID A LINE",
        "SO CLOSE CHIPS SEEN",
        "DAWN RUNS OPENED",
        "CREDITS WON",
        "TOP FACE LINES LANDED"
    };

    public static string Title(int kind)
    {
        if (kind < 0 || kind >= Titles.Length)
        {
            return Titles[0];
        }

        return Titles[kind];
    }

    public static string Note(int kind)
    {
        if (kind < 0 || kind >= Notes.Length)
        {
            return Notes[0];
        }

        return Notes[kind];
    }

    /// <summary>
    /// The day's set.
    ///
    /// Three DIFFERENT kinds, so a day never asks the same thing three times, and the
    /// order itself is drawn - two consecutive days differ in the tasks AND in the order
    /// they are read in, not only in a number.
    /// </summary>
    public static RrtMission[] ForDay(int day)
    {
        for (int attempt = 0; attempt < 20; attempt++)
        {
            RrtMission[] set = Draw(day, attempt);
            if (Completable(set))
            {
                return set;
            }
        }

        return Fallback();
    }

    private static RrtMission[] Draw(int day, int attempt)
    {
        System.Random random = RrtRng.Open(day * 7919, attempt * 104729 + 17);
        int[] order = new int[Kinds];
        for (int i = 0; i < Kinds; i++)
        {
            order[i] = i;
        }

        RrtRng.Shuffle(order, random);

        RrtMission[] set = new RrtMission[RrtConfig.MissionCount];
        for (int i = 0; i < RrtConfig.MissionCount; i++)
        {
            int kind = order[i];
            int target = DrawTarget(kind, random);
            set[i] = new RrtMission().Init(kind, target, RewardFor(kind, target));
        }

        return set;
    }

    private static int DrawTarget(int kind, System.Random random)
    {
        if (kind == KindSpins)
        {
            return 20 + random.Next(5) * 5;
        }

        if (kind == KindWins)
        {
            return 8 + random.Next(5) * 3;
        }

        if (kind == KindTeases)
        {
            return 2 + random.Next(4);
        }

        if (kind == KindRuns)
        {
            return 2 + random.Next(5);
        }

        if (kind == KindCredits)
        {
            return 400 + random.Next(9) * 150;
        }

        return 1 + random.Next(2);
    }

    private static int RewardFor(int kind, int target)
    {
        float rate = RatePer100[kind];
        float share = target / rate;
        int reward = (int)(share * 900f);
        reward = reward / 50 * 50;
        if (reward < 150)
        {
            reward = 150;
        }

        if (reward > 900)
        {
            reward = 900;
        }

        return reward;
    }

    /// <summary>A set is usable only if every target sits inside what a hundred-spin
    /// session really produces, with a fifth of headroom.</summary>
    private static bool Completable(RrtMission[] set)
    {
        for (int i = 0; i < set.Length; i++)
        {
            RrtMission mission = set[i];
            float ceiling = RatePer100[mission.Kind] * 1.2f;
            if (mission.Target > ceiling)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>The guarantee behind the generator, never the game itself.</summary>
    private static RrtMission[] Fallback()
    {
        return new RrtMission[]
        {
            new RrtMission().Init(KindSpins, 25, 250),
            new RrtMission().Init(KindWins, 10, 300),
            new RrtMission().Init(KindRuns, 2, 350)
        };
    }
}
