/// <summary>
/// The feather meter and the DAWN RUN it opens.
///
/// This is the balance DIAL of the whole cabinet, not the paytable. MEASURED over
/// 2,000,000 paid spins per cabinet, the gauge fills every 12.7 to 13.2 paid spins and the
/// free legs are 30 to 32 per cent of everything the cabinet pays - so the gauge size and
/// the pip rules are tuned together with the table, and moving a payout row is the coarse
/// lever by comparison.
///
/// Free legs charge NOTHING. A meter that is charged by the spins it paid for would run a
/// cycle of "fill plus the feature", and the measured trigger share would quietly sit
/// below one over the cycle length while the arithmetic said otherwise.
/// </summary>
public sealed class RrtMeter
{
    private int _pips;

    private int _legIndex = -1;

    private int _bestLegWin;

    private int _bestLegMultiplier;

    private int _runTotal;

    private bool _running;

    public RrtMeter Init(int pips)
    {
        this._pips = pips;
        if (this._pips > RrtConfig.GaugeSize)
        {
            this._pips = RrtConfig.GaugeSize;
        }

        return this;
    }

    public int Pips { get { return this._pips; } }

    public int Size { get { return RrtConfig.GaugeSize; } }

    public float Share
    {
        get { return (float)this._pips / (float)RrtConfig.GaugeSize; }
    }

    /// <summary>The meter is full and the run has not been taken yet.</summary>
    public bool Ready
    {
        get { return this._pips >= RrtConfig.GaugeSize && !this._running; }
    }

    public bool Running { get { return this._running; } }

    /// <summary>Which leg is live, counted from one, or zero when no run is on.</summary>
    public int Leg
    {
        get
        {
            if (!this._running)
            {
                return 0;
            }

            return this._legIndex + 1;
        }
    }

    public int Legs { get { return RrtConfig.FeatureLegs; } }

    /// <summary>The multiplier the NEXT leg pays at: x1, then x2, then x3.</summary>
    public int NextMultiplier
    {
        get
        {
            int leg = this._legIndex + 1;
            if (leg < 0)
            {
                leg = 0;
            }

            if (leg >= RrtConfig.FeatureLegs)
            {
                leg = RrtConfig.FeatureLegs - 1;
            }

            return leg + 1;
        }
    }

    public bool LegsLeft
    {
        get { return this._running && this._legIndex + 1 < RrtConfig.FeatureLegs; }
    }

    /// <summary>The headline of the run report comes from the best SINGLE leg, never from
    /// the accumulated total: a total grows with every leg, so a total-based headline
    /// calls every long run a big one.</summary>
    public int BestLegWin { get { return this._bestLegWin; } }

    public int BestLegMultiplier { get { return this._bestLegMultiplier; } }

    public int RunTotal { get { return this._runTotal; } }

    /// <summary>
    /// What one paid spin feeds the meter.
    ///
    /// A plain spin gives one pip, a near win two more, a paying spin two more, and a run
    /// of consecutive wins adds one per step up to a small cap - so a hot streak visibly
    /// accelerates the next feature instead of only moving a number.
    /// </summary>
    public int PipsFor(RrtSpinReport report, int winStreak)
    {
        int pips = RrtConfig.PipPerSpin;
        if (report == null)
        {
            return pips;
        }

        if (report.Tease)
        {
            pips = pips + RrtConfig.PipPerTease;
        }

        if (report.Paid)
        {
            pips = pips + RrtConfig.PipPerWin;
            int streak = winStreak - 1;
            if (streak > RrtConfig.PipStreakCap)
            {
                streak = RrtConfig.PipStreakCap;
            }

            if (streak > 0)
            {
                pips = pips + streak;
            }
        }

        return pips;
    }

    public void Charge(int pips)
    {
        if (this._running)
        {
            return;
        }

        this._pips = this._pips + pips;
        if (this._pips > RrtConfig.GaugeSize)
        {
            this._pips = RrtConfig.GaugeSize;
        }
    }

    /// <summary>Spend the full meter and open a run.</summary>
    public void BeginRun()
    {
        this._pips = 0;
        this._running = true;
        this._legIndex = -1;
        this._bestLegWin = 0;
        this._bestLegMultiplier = 0;
        this._runTotal = 0;
    }

    /// <summary>Record a finished leg and step to the next one.</summary>
    public void RecordLeg(RrtSpinReport report)
    {
        if (!this._running || report == null)
        {
            return;
        }

        this._legIndex = this._legIndex + 1;
        this._runTotal = this._runTotal + report.Win;
        if (report.Win <= this._bestLegWin)
        {
            return;
        }

        this._bestLegWin = report.Win;
        this._bestLegMultiplier = report.LegMultiplier;
    }

    public void EndRun()
    {
        this._running = false;
        this._legIndex = -1;
    }
}
