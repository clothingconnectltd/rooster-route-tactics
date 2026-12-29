/// <summary>
/// The three cabinets. A cabinet is a strip COMPOSITION plus a paytable SHAPE; nothing
/// else about it differs, so a player who learns one has learned all three.
///
/// Volatility here is the shape of the table, not the hit rate. A skewed composition
/// RAISES the chance of three of a kind, so "rarer and larger" cannot be built by skewing
/// the weights - the cabinet with the biggest top row also pays most often. GOLDEN MILE
/// therefore says what it really is: tiny low rows and a huge top row.
/// </summary>
public sealed class RrtCabinet
{
    private string _name = "";

    private string _shape = "";

    private string _blurb = "";

    private int[] _weights = new int[RrtSymbols.Count];

    private int[] _payouts = new int[RrtSymbols.Count];

    private int _unlockNodes;

    /// <summary>No constructor anywhere in this project: a data object is built by field
    /// initialisers and filled by an Init that returns itself.</summary>
    public RrtCabinet Init(string name, string shape, string blurb, int[] weights, int[] payouts, int unlockNodes)
    {
        this._name = name;
        this._shape = shape;
        this._blurb = blurb;
        this._weights = weights;
        this._payouts = payouts;
        this._unlockNodes = unlockNodes;
        return this;
    }

    public string Name { get { return this._name; } }

    /// <summary>One word for the table's shape, shown on the lobby card.</summary>
    public string Shape { get { return this._shape; } }

    public string Blurb { get { return this._blurb; } }

    /// <summary>Route nodes that must be lit before this cabinet opens. Zero means it is
    /// open from the first session.</summary>
    public int UnlockNodes { get { return this._unlockNodes; } }

    public int Weight(int face)
    {
        if (face < 0 || face >= this._weights.Length)
        {
            return 0;
        }

        return this._weights[face];
    }

    /// <summary>What three of this face pays, in LINE BETS.</summary>
    public int Payout(int face)
    {
        if (face < 0 || face >= this._payouts.Length)
        {
            return 0;
        }

        return this._payouts[face];
    }

    /// <summary>
    /// The best-paying ordinary faces plus the wild - the scope the near-win tease is read
    /// over, chosen by RANK and never by a payout threshold.
    ///
    /// Rank selects the same NUMBER of faces on every cabinet, so the tease rate does not
    /// drift between them; a threshold would select two faces here and four there, and the
    /// cabinets would then charge their meters at different speeds and quietly end up with
    /// different returns.
    /// </summary>
    public int[] TopFaces()
    {
        int ordinary = RrtSymbols.Wild;
        int[] order = new int[ordinary];
        for (int i = 0; i < ordinary; i++)
        {
            order[i] = i;
        }

        for (int i = 1; i < ordinary; i++)
        {
            int value = order[i];
            int j = i - 1;
            while (j >= 0 && this.Payout(order[j]) < this.Payout(value))
            {
                order[j + 1] = order[j];
                j = j - 1;
            }

            order[j + 1] = value;
        }

        int take = RrtConfig.TeaseFaces;
        if (take > ordinary)
        {
            take = ordinary;
        }

        int[] scope = new int[take + 1];
        for (int i = 0; i < take; i++)
        {
            scope[i] = order[i];
        }

        scope[take] = RrtSymbols.Wild;
        return scope;
    }

    // -- the table ---------------------------------------------------------

    private static RrtCabinet[] _all;

    public static int Count { get { return All().Length; } }

    public static RrtCabinet[] All()
    {
        if (_all == null)
        {
            _all = Build();
        }

        return _all;
    }

    public static RrtCabinet At(int index)
    {
        RrtCabinet[] all = All();
        if (index < 0 || index >= all.Length)
        {
            return all[0];
        }

        return all[index];
    }

    /// <summary>
    /// Weights are per 20-stop strip and always sum to 20, so a weight IS a stop count and
    /// the composition can be read straight off the card.
    ///
    /// Payouts are in line bets for three of a kind.
    ///
    /// MEASURED on this exact table by the offline balance harness - exact enumeration of all 8000
    /// stop triples over 400 shuffles, then 2,000,000 paid spins per cabinet over two
    /// disjoint seed banks. Any-win is per BOARD, with the three lines sharing the centre
    /// cell, so it is lower than three independent lines would give; the played figure is
    /// higher than the enumerated one because the dry-run guard lifts it.
    ///
    ///   cabinet         any-win (board)  per line   EV/line   played any-win   return
    ///   DAWN LANE          31.56%         12.47%     0.6224       33.1%       0.914-0.930
    ///   NEON CROSSING      31.71%         12.62%     0.6350       33.2%       0.939-0.959
    ///   GOLDEN MILE        33.59%         13.45%     0.6374       34.9%       0.940-0.942
    ///
    /// Those return figures are an INTERNAL pacing target. Nothing in the app claims a
    /// return, a rate or odds of any kind, and the credits are not money.
    /// </summary>
    private static RrtCabinet[] Build()
    {
        RrtCabinet dawn = new RrtCabinet().Init(
            "DAWN LANE", "STEADY",
            "EVEN ROWS. THE SHAPE TO LEARN THE CROSSING ON.",
            new int[] { 5, 5, 4, 2, 2, 2 },
            new int[] { 2, 3, 5, 10, 24, 45 },
            0);

        RrtCabinet neon = new RrtCabinet().Init(
            "NEON CROSSING", "MIXED",
            "CHEAPER LOWS, A HEAVIER TOP. THE MIDDLE ROAD.",
            new int[] { 6, 4, 3, 3, 2, 2 },
            new int[] { 2, 2, 6, 10, 24, 55 },
            RrtConfig.TierTwoNodes);

        RrtCabinet golden = new RrtCabinet().Init(
            "GOLDEN MILE", "SPIKY",
            "TINY LOW ROWS AND ONE ENORMOUS TOP ROW.",
            new int[] { 6, 5, 3, 2, 2, 2 },
            new int[] { 1, 1, 4, 12, 40, 110 },
            RrtConfig.TierThreeNodes);

        return new RrtCabinet[] { dawn, neon, golden };
    }
}
