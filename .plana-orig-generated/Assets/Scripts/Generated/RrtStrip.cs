/// <summary>
/// The three reel strips of one session on one cabinet.
///
/// A strip is the cabinet's composition written out one stop per weight - so a weight IS a
/// stop count and the card can state it honestly - and then SHUFFLED once from the session
/// seed. The shuffle is what keeps two sessions on the same cabinet from repeating the
/// same stop order; without it the neighbour of every symbol would be a constant, and the
/// near-win tease would fire in the same places every single run.
/// </summary>
public sealed class RrtStrip
{
    private int[][] _reels = new int[RrtConfig.Reels][];

    private int _stops = RrtConfig.StripStops;

    /// <summary>Each reel gets its own shuffle salt, so the three never march in step.</summary>
    public RrtStrip Init(RrtCabinet cabinet, int sessionSeed, int cabinetIndex)
    {
        this._stops = RrtConfig.StripStops;
        this._reels = new int[RrtConfig.Reels][];
        for (int reel = 0; reel < RrtConfig.Reels; reel++)
        {
            int[] strip = this.Compose(cabinet);
            System.Random random = RrtRng.Open(sessionSeed, 7001 + cabinetIndex * 31 + reel);
            RrtRng.Shuffle(strip, random);
            this._reels[reel] = strip;
        }

        return this;
    }

    public int Stops { get { return this._stops; } }

    /// <summary>The face at a stop, wrapped, so a window never has to bounds-check.</summary>
    public int Face(int reel, int stop)
    {
        int[] strip = this.Reel(reel);
        int index = stop % strip.Length;
        if (index < 0)
        {
            index = index + strip.Length;
        }

        return strip[index];
    }

    /// <summary>
    /// The face shown in one cell of the 3 x 3 window. Row 0 is the top cell, 1 the
    /// middle, 2 the bottom; the stop a reel lands on is always the MIDDLE cell, which is
    /// what makes the middle row the first pay line and keeps the view and the evaluator
    /// speaking the same language.
    /// </summary>
    public int Cell(int reel, int stop, int row)
    {
        return this.Face(reel, stop + row - 1);
    }

    /// <summary>How many stops of a face a reel carries. The view prints this on the
    /// paytable chip, so the composition the player reads is the one being played.</summary>
    public int StopsOf(int reel, int face)
    {
        int[] strip = this.Reel(reel);
        int total = 0;
        for (int i = 0; i < strip.Length; i++)
        {
            if (strip[i] == face)
            {
                total = total + 1;
            }
        }

        return total;
    }

    private int[] Reel(int reel)
    {
        if (reel < 0 || reel >= this._reels.Length || this._reels[reel] == null)
        {
            return this._reels[0];
        }

        return this._reels[reel];
    }

    private int[] Compose(RrtCabinet cabinet)
    {
        int[] strip = new int[RrtConfig.StripStops];
        int at = 0;
        for (int face = 0; face < RrtSymbols.Count; face++)
        {
            int weight = cabinet.Weight(face);
            for (int i = 0; i < weight && at < strip.Length; i++)
            {
                strip[at] = face;
                at = at + 1;
            }
        }

        // A composition that does not sum to the strip length would leave zeroed tail
        // stops reading as GRAIN and quietly change the cabinet. Pad with the wild's
        // neighbour face instead of pretending the table was right.
        while (at < strip.Length)
        {
            strip[at] = RrtSymbols.Grain;
            at = at + 1;
        }

        return strip;
    }
}
