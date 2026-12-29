/// <summary>
/// Everything one spin did, handed from the engine to the view in a single object.
///
/// The view never re-reads the strips to work out what happened: if the banner, the cells
/// that flash, the credits and the charm shard could each be derived separately, they
/// could each be derived differently.
/// </summary>
public sealed class RrtSpinReport
{
    private int[] _stops = new int[RrtConfig.Reels];

    private int[] _lineFace = new int[] { -1, -1, -1 };

    private int[] _lineMult = new int[] { 0, 0, 0 };

    private int _totalMult;

    private int _win;

    private int _bestLine = -1;

    private int _bestMult;

    private int _legMultiplier = 1;

    private bool _tease;

    private int _teaseFace = -1;

    private bool _guardArmed;

    private bool _guardMissed;

    private bool _welcome;

    private bool _feature;

    public RrtSpinReport Begin(int[] stops, int legMultiplier, bool feature)
    {
        this._stops = stops;
        this._legMultiplier = legMultiplier;
        this._feature = feature;
        this._lineFace = new int[] { -1, -1, -1 };
        this._lineMult = new int[] { 0, 0, 0 };
        this._totalMult = 0;
        this._win = 0;
        this._bestLine = -1;
        this._bestMult = 0;
        this._tease = false;
        this._teaseFace = -1;
        this._guardArmed = false;
        this._guardMissed = false;
        this._welcome = false;
        return this;
    }

    public void SetLine(int line, int face, int multiplier)
    {
        this._lineFace[line] = face;
        this._lineMult[line] = multiplier;
        this._totalMult = this._totalMult + multiplier;
        this._win = this._totalMult * RrtConfig.LineBet;
        if (multiplier <= this._bestMult)
        {
            return;
        }

        this._bestMult = multiplier;
        this._bestLine = line;
    }

    public void SetTease(int face)
    {
        this._tease = true;
        this._teaseFace = face;
    }

    public void SetGuard(bool armed, bool missed)
    {
        this._guardArmed = armed;
        this._guardMissed = missed;
    }

    public void SetWelcome()
    {
        this._welcome = true;
    }

    public int Stop(int reel)
    {
        if (reel < 0 || reel >= this._stops.Length)
        {
            return 0;
        }

        return this._stops[reel];
    }

    public int[] Stops { get { return this._stops; } }

    /// <summary>The face a line resolved to, or -1 when it paid nothing.</summary>
    public int LineFace(int line)
    {
        if (line < 0 || line >= this._lineFace.Length)
        {
            return -1;
        }

        return this._lineFace[line];
    }

    public int LineMultiplier(int line)
    {
        if (line < 0 || line >= this._lineMult.Length)
        {
            return 0;
        }

        return this._lineMult[line];
    }

    public int TotalMultiplier { get { return this._totalMult; } }

    /// <summary>Credits won by this spin, feature multiplier already applied.</summary>
    public int Win { get { return this._win; } }

    public bool Paid { get { return this._totalMult > 0; } }

    public int BestLine { get { return this._bestLine; } }

    public int BestMultiplier { get { return this._bestMult; } }

    public int BestFace { get { return this.LineFace(this._bestLine); } }

    public int LegMultiplier { get { return this._legMultiplier; } }

    public bool Feature { get { return this._feature; } }

    public bool Tease { get { return this._tease; } }

    public int TeaseFace { get { return this._teaseFace; } }

    public bool GuardArmed { get { return this._guardArmed; } }

    public bool GuardMissed { get { return this._guardMissed; } }

    public bool Welcome { get { return this._welcome; } }

    /// <summary>A win worth raising a card for, judged on THIS spin and never on a running
    /// total: a leg accumulates, so a total-based test calls every long leg big.</summary>
    public bool BigWin
    {
        get { return this._totalMult >= RrtConfig.BigWinLineBets; }
    }

    /// <summary>Whether a line crosses this cell - what the view flashes.</summary>
    public bool CellPays(int reel, int row)
    {
        for (int line = 0; line < RrtPaytable.Lines; line++)
        {
            if (this._lineMult[line] <= 0)
            {
                continue;
            }

            if (RrtPaytable.Row(line, reel) == row)
            {
                return true;
            }
        }

        return false;
    }
}
