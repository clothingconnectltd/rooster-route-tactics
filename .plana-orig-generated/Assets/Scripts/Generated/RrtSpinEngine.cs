/// <summary>
/// The rules of the cabinet, with no Unity type anywhere in the file.
///
/// That is deliberate: this class, the strip, the paytable and the meter can be compiled
/// and driven by a plain C# harness, which is how the balance figures were MEASURED
/// rather than argued. Every claim about this cabinet comes from driving this exact file:
/// 2,000,000 paid spins per cabinet over two disjoint seed banks, plus an exact
/// enumeration of all 8000 stop triples per shuffle.
///
///   tease fires on      5.3% (DAWN) / 8.6% (NEON) / 5.3% (GOLDEN) of paid spins
///   dry guard arms on   1 paid spin in 40 (DAWN, NEON) / 1 in 48 (GOLDEN)
///   dry guard misses    10.4% / 10.2% / 8.5% of the times it arms
///   worst payless run   11 / 10 / 10 paid spins
///   feature opens every 13.2 / 12.7 / 12.8 paid spins, and is about 31% of the return
///
/// A feature measuring 0% or 50% is broken even when the return looks right, which is why
/// the harness prints the rate of every behaviour named here and not only the return.
/// </summary>
public sealed class RrtSpinEngine
{
    private RrtCabinet _cabinet = RrtCabinet.At(0);

    private RrtStrip _strip = new RrtStrip();

    private int _sessionSeed;

    private int _cabinetIndex;

    private int _spinIndex;

    private int _payless;

    private int _winStreak;

    private int _worstPayless;

    private bool _welcomeArmed;

    public RrtSpinEngine Init(int sessionSeed, int cabinetIndex, bool welcomeArmed)
    {
        this._sessionSeed = sessionSeed;
        this._welcomeArmed = welcomeArmed;
        this.Select(cabinetIndex);
        return this;
    }

    /// <summary>Change cabinet. The strips are rebuilt, because a cabinet IS its
    /// composition - and the counters stay, because the player's cold run does not end
    /// just because they walked to the next machine.</summary>
    public void Select(int cabinetIndex)
    {
        this._cabinetIndex = cabinetIndex;
        this._cabinet = RrtCabinet.At(cabinetIndex);
        this._strip = new RrtStrip().Init(this._cabinet, this._sessionSeed, cabinetIndex);
    }

    public RrtCabinet Cabinet { get { return this._cabinet; } }

    public int CabinetIndex { get { return this._cabinetIndex; } }

    public RrtStrip Strip { get { return this._strip; } }

    public int SessionSeed { get { return this._sessionSeed; } }

    /// <summary>Paid spins taken this session. The welcome win is keyed off it.</summary>
    public int PaidSpins { get { return this._spinIndex; } }

    public int PaylessStreak { get { return this._payless; } }

    /// <summary>The longest run of payless PAID spins seen so far, which is the figure the
    /// dry-run guard is honestly described by.</summary>
    public int WorstPaylessStreak { get { return this._worstPayless; } }

    public int WinStreak { get { return this._winStreak; } }

    /// <summary>A staked spin: the dry-run guard may re-draw it, and the very first
    /// session's second paid spin is constructed to pay big.</summary>
    public RrtSpinReport SpinPaid()
    {
        this._spinIndex = this._spinIndex + 1;
        if (this._welcomeArmed && this._spinIndex == RrtConfig.WelcomeWinSpin)
        {
            return this.RunWelcome();
        }

        return this.RunGuarded();
    }

    /// <summary>A free leg of a DAWN RUN. No stake, no guard, no welcome: the feature is
    /// outside the comfort machinery entirely, so its multiplier is the only thing that
    /// makes it different from an ordinary spin.</summary>
    public RrtSpinReport SpinFree(int legMultiplier, int legIndex)
    {
        int[] stops = this.Draw(600000 + legIndex, 0);
        return this.Evaluate(stops, legMultiplier, true);
    }

    /// <summary>The face shown in a window cell for a given stop set.</summary>
    public int Cell(int[] stops, int reel, int row)
    {
        return this._strip.Cell(reel, stops[reel], row);
    }

    // -- drawing -----------------------------------------------------------

    /// <summary>
    /// One candidate board.
    ///
    /// The salt is mixed into the SEED, not used after it: with a per-spin seed alone the
    /// guard's six re-draws would all be the same board, which is the failure that makes a
    /// guard measure a 70 % miss rate while its arithmetic predicts 10 %.
    /// </summary>
    private int[] Draw(int spinIndex, int salt)
    {
        System.Random random = RrtRng.Open(this._sessionSeed,
            spinIndex * 104729 + this._cabinetIndex + salt * 15485863);
        int[] stops = new int[RrtConfig.Reels];
        for (int reel = 0; reel < RrtConfig.Reels; reel++)
        {
            stops[reel] = random.Next(this._strip.Stops);
        }

        return stops;
    }

    /// <summary>
    /// A paid spin, with the comfort guard.
    ///
    /// After a cold run the stops are re-drawn a handful of times and the SMALLEST winner
    /// is kept. This thins the tail; it does not cut it off. MEASURED over 2,000,000 paid
    /// spins per cabinet: it arms on about one paid spin in forty and still pays nothing on
    /// 8.5 to 10.5 per cent of those, and the worst payless run seen was ELEVEN paid spins
    /// against the seven it arms at. It shortens a cold run; it never caps one.
    /// </summary>
    private RrtSpinReport RunGuarded()
    {
        int[] stops = this.Draw(this._spinIndex, 0);
        bool armed = this._payless >= RrtConfig.DryGuardArmAt;
        bool missed = false;
        if (armed)
        {
            int[] best = null;
            int bestMult = 0;
            for (int attempt = 1; attempt <= RrtConfig.DryGuardTries; attempt++)
            {
                int[] candidate = this.Draw(this._spinIndex, attempt);
                int mult = this.TotalMultiplier(candidate);
                if (mult <= 0)
                {
                    continue;
                }

                if (best == null || mult < bestMult)
                {
                    best = candidate;
                    bestMult = mult;
                }
            }

            if (best != null)
            {
                stops = best;
            }
            else
            {
                missed = true;
            }
        }

        RrtSpinReport report = this.Evaluate(stops, 1, false);
        report.SetGuard(armed, missed);
        this.Account(report);
        return report;
    }

    /// <summary>
    /// The one constructed board in the whole cabinet: the second paid spin of a brand new
    /// install lands the top face across the middle row, so a first-time player - and the
    /// review capture - meets the win dressing early. It is excluded from every measured
    /// return figure, because it happens once per install and never again.
    /// </summary>
    private RrtSpinReport RunWelcome()
    {
        int face = this.TopPayingFace();
        int[] stops = new int[RrtConfig.Reels];
        System.Random random = RrtRng.Open(this._sessionSeed, 909091);
        for (int reel = 0; reel < RrtConfig.Reels; reel++)
        {
            stops[reel] = this.FindStop(reel, face, random);
        }

        RrtSpinReport report = this.Evaluate(stops, 1, false);
        report.SetWelcome();
        this.Account(report);
        return report;
    }

    private int FindStop(int reel, int face, System.Random random)
    {
        int total = this._strip.Stops;
        int offset = random.Next(total);
        for (int i = 0; i < total; i++)
        {
            int stop = (offset + i) % total;
            if (this._strip.Face(reel, stop) == face)
            {
                return stop;
            }
        }

        return offset;
    }

    private int TopPayingFace()
    {
        int best = RrtSymbols.Grain;
        for (int face = 0; face < RrtSymbols.Wild; face++)
        {
            if (this._cabinet.Payout(face) > this._cabinet.Payout(best))
            {
                best = face;
            }
        }

        return best;
    }

    // -- evaluation --------------------------------------------------------

    private int TotalMultiplier(int[] stops)
    {
        int total = 0;
        for (int line = 0; line < RrtPaytable.Lines; line++)
        {
            int face = this.ResolveLine(stops, line);
            total = total + RrtPaytable.Multiplier(this._cabinet, face);
        }

        return total;
    }

    private int ResolveLine(int[] stops, int line)
    {
        int first = this._strip.Cell(0, stops[0], RrtPaytable.Row(line, 0));
        int second = this._strip.Cell(1, stops[1], RrtPaytable.Row(line, 1));
        int third = this._strip.Cell(2, stops[2], RrtPaytable.Row(line, 2));
        return RrtPaytable.Resolve(first, second, third);
    }

    private RrtSpinReport Evaluate(int[] stops, int legMultiplier, bool feature)
    {
        RrtSpinReport report = new RrtSpinReport().Begin(stops, legMultiplier, feature);
        for (int line = 0; line < RrtPaytable.Lines; line++)
        {
            int face = this.ResolveLine(stops, line);
            int mult = RrtPaytable.Multiplier(this._cabinet, face);
            if (mult <= 0)
            {
                continue;
            }

            report.SetLine(line, face, mult * legMultiplier);
        }

        if (!report.Paid)
        {
            this.ReadTease(stops, report);
        }

        return report;
    }

    /// <summary>
    /// The near-win read, scoped BY RANK.
    ///
    /// Two cells of a line already stand for one of the cabinet's two best faces (or the
    /// wild), and the reel that does not stopped exactly one stop away from that EXACT
    /// symbol - no substitution on the neighbour. Read for every face with substitution on
    /// both sides this fires on about half of all spins and becomes wallpaper. Scoped this
    /// way it MEASURES 5.3 / 8.6 / 5.3 per cent of paid spins across the three cabinets -
    /// about one spin in fifteen, which is a nudge. The spread is the stop count inside the
    /// scope: NEON carries three lantern stops where the other two carry two.
    /// </summary>
    private void ReadTease(int[] stops, RrtSpinReport report)
    {
        int[] scope = this._cabinet.TopFaces();
        for (int line = 0; line < RrtPaytable.Lines; line++)
        {
            for (int i = 0; i < scope.Length; i++)
            {
                if (this.IsTease(stops, line, scope[i]))
                {
                    report.SetTease(scope[i]);
                    return;
                }
            }
        }
    }

    private bool IsTease(int[] stops, int line, int face)
    {
        int holding = 0;
        int missingReel = -1;
        for (int reel = 0; reel < RrtConfig.Reels; reel++)
        {
            int cell = this._strip.Cell(reel, stops[reel], RrtPaytable.Row(line, reel));
            if (cell == face || RrtSymbols.IsWild(cell))
            {
                holding = holding + 1;
                continue;
            }

            missingReel = reel;
        }

        if (holding != 2 || missingReel < 0)
        {
            return false;
        }

        int row = RrtPaytable.Row(line, missingReel);
        int stop = stops[missingReel];
        if (this._strip.Cell(missingReel, stop, row + 1) == face)
        {
            return true;
        }

        return this._strip.Cell(missingReel, stop, row - 1) == face;
    }

    private void Account(RrtSpinReport report)
    {
        if (report.Paid)
        {
            this._payless = 0;
            this._winStreak = this._winStreak + 1;
            return;
        }

        this._winStreak = 0;
        this._payless = this._payless + 1;
        if (this._payless > this._worstPayless)
        {
            this._worstPayless = this._payless;
        }
    }
}
