/// <summary>
/// Every number the cabinet is laid out and balanced by, in one place.
///
/// The CanvasScaler matches on HEIGHT at 1080 x 2400, so the canvas is exactly 2400 units
/// tall on every device and only its width moves with the aspect. Each screen opens a
/// fixed 1080-wide column centred in the canvas and places boxes by their CENTRE: x from
/// the column's left edge, y measured DOWN from the top. The review capture phone is
/// forced to 1080 x 2400, so on it those two numbers ARE the screenshot scenario's tap
/// fractions - which is why that scenario is derived from this file rather than estimated
/// from a picture.
///
/// Content is kept inside y 100 .. 2300 so a notch or a gesture bar never eats a control.
/// </summary>
public static class RrtConfig
{
    // -- canvas ------------------------------------------------------------

    public static float CanvasWidth { get; } = 1080f;

    public static float CanvasHeight { get; } = 2400f;

    public static float CanvasHalf { get; } = 540f;

    /// <summary>The smallest a tappable control is ever laid out at.</summary>
    public static float TouchFloor { get; } = 132f;

    /// <summary>A backdrop narrower than this was never drawn as one; stretching it over
    /// 2400 units is a smear, so the art holder refuses it and uses a real one instead.</summary>
    public static int BackdropFloorPx { get; } = 400;

    // -- type --------------------------------------------------------------

    /// <summary>The readability floor. Autosize shrinks a line that does not fit down to
    /// exactly this, so this - not the maximum - is the size that ships.</summary>
    public static float FontMin { get; } = 30f;

    public static float DisplaySize { get; } = 84f;

    public static float TitleSize { get; } = 58f;

    public static float HeadSize { get; } = 44f;

    public static float KeySize { get; } = 46f;

    public static float ValueSize { get; } = 50f;

    public static float BodySize { get; } = 36f;

    public static float CaptionSize { get; } = 30f;

    /// <summary>The hand-placed line break: every multi-line string in this game names its
    /// own breaks, so the engine never decides where a line ends. Built from the character
    /// code rather than an escape so the literal survives every tool that rewrites this
    /// file.</summary>
    public static string Br { get; } = ((char)10).ToString();

    /// <summary>The one separator used between parts of a line. ASCII only: the generated
    /// TMP atlas carries no middle dot and no arrow.</summary>
    public static string Sep { get; } = "  -  ";

    // -- chrome ------------------------------------------------------------

    public static float CardRadius { get; } = 28f;

    public static float ChipRadius { get; } = 20f;

    public static float KeyRadius { get; } = 24f;

    public static float RimWidth { get; } = 3f;

    public static float SheetPad { get; } = 32f;

    public static float WideCard { get; } = 960f;

    /// <summary>The primary key. 700 x 224 is the aspect the drawn rectangular button face
    /// is delivered at, and 224 units is well under a quarter of the screen height.</summary>
    public static float SlabWidth { get; } = 700f;

    public static float SlabHeight { get; } = 224f;

    // -- the sheet header every secondary screen opens with ------------------

    public static float SheetHomeX { get; } = 150f;

    public static float SheetHomeY { get; } = 200f;

    public static float SheetHomeSize { get; } = 148f;

    public static float SheetTitleY { get; } = 190f;

    /// <summary>The MENU key at the foot of every sheet: the second way back, so a player
    /// who never looks at the top bar still has one.</summary>
    public static float SheetFootY { get; } = 2210f;

    public static float SheetFootWidth { get; } = 420f;

    public static float SheetFootHeight { get; } = 132f;

    // -- splash --------------------------------------------------------------

    /// <summary>The worst-case clock. Whichever comes first - the template reporting
    /// start-up finished, or this - ends the brand card.</summary>
    public static float SplashBackstop { get; } = 120f;

    public static float SplashFinish { get; } = 0.3f;

    public static int SplashSegments { get; } = 8;

    public static float SplashSegmentGap { get; } = 12f;

    public static float SplashBandCycle { get; } = 1.1f;

    public static string Loading { get; } = "WARMING UP THE CROSSING";

    // -- hub -----------------------------------------------------------------

    public static float HubCreditX { get; } = 300f;

    public static float HubTierX { get; } = 826f;

    public static float HubTopY { get; } = 190f;

    public static float HubMarkY { get; } = 430f;

    public static float HubMarkSize { get; } = 300f;

    public static float HubCrateY { get; } = 730f;

    public static float HubStandY { get; } = 1040f;

    public static float HubPlayY { get; } = 1340f;

    public static float HubRouteFirstY { get; } = 1610f;

    public static float HubRoutePitch { get; } = 176f;

    public static float HubRouteWidth { get; } = 320f;

    public static float HubRouteHeight { get; } = 152f;

    public static float HubProgressY { get; } = 1990f;

    public static float HubFootY { get; } = 2130f;

    public static float HubRulesY { get; } = 2240f;

    /// <summary>The six route keys of the hub grid, two rows of three.</summary>
    public static float RouteX(int index)
    {
        int column = index % 3;
        if (column == 0)
        {
            return 196f;
        }

        if (column == 1)
        {
            return CanvasHalf;
        }

        return 884f;
    }

    public static float RouteY(int index)
    {
        int row = index / 3;
        return HubRouteFirstY + HubRoutePitch * row;
    }

    // -- the reels -----------------------------------------------------------

    public static float GameTopY { get; } = 200f;

    public static float GameHomeX { get; } = 150f;

    /// <summary>
    /// The pause key sits a little in from the edge and is wider than the touch floor on
    /// purpose. The review scenario taps it by a screen FRACTION, and a fraction solved
    /// for one aspect lands a few tens of units off on another - so the key is sized to
    /// swallow that error rather than sitting exactly where only one phone would find it.
    /// </summary>
    public static float GamePauseX { get; } = 930f;

    public static float GameTopKeySize { get; } = 148f;

    public static float GameCreditY { get; } = 190f;

    public static float GameCabinetY { get; } = 310f;

    public static float GameMeterY { get; } = 420f;

    public static float GameBannerY { get; } = 544f;

    public static float GamePayRailY { get; } = 1680f;

    public static float GameSpinY { get; } = 1930f;

    public static float GameSpinSize { get; } = 300f;

    public static float GameAutoX { get; } = 170f;

    public static float GameQuickX { get; } = 910f;

    public static float GameChipWidth { get; } = 268f;

    public static float GameChipHeight { get; } = 132f;

    public static float GameFootY { get; } = 2160f;

    public static float GameNoteY { get; } = 2250f;

    // The reel frame. Every figure below is derived from the cell, so moving the cell
    // moves the frame, the columns and the capture scenario together.

    public static int Reels { get; } = 3;

    public static int Rows { get; } = 3;

    public static float Cell { get; } = 300f;

    public static float CellGapX { get; } = 14f;

    public static float CellGapY { get; } = 10f;

    public static float FramePad { get; } = 18f;

    public static float FrameRim { get; } = 4f;

    public static float FrameCentreY { get; } = 1076f;

    public static float ColumnsWidth { get; } = Cell * 3f + CellGapX * 2f;

    public static float ColumnsHeight { get; } = Cell * 3f + CellGapY * 2f;

    public static float FrameWidth { get; } = ColumnsWidth + FramePad * 2f + FrameRim * 2f;

    public static float FrameHeight { get; } = ColumnsHeight + FramePad * 2f + FrameRim * 2f;

    /// <summary>Centre x of a reel column, in canvas units.</summary>
    public static float ReelX(int reel)
    {
        return CanvasHalf + (reel - 1) * (Cell + CellGapX);
    }

    /// <summary>Centre y of a window row, measured down from the canvas top.</summary>
    public static float RowY(int row)
    {
        return FrameCentreY + (row - 1) * (Cell + CellGapY);
    }

    /// <summary>The offset a column's strip is scrolled by to bring a stop to the middle
    /// row. One stop is one cell plus its gap.</summary>
    public static float StopPitch { get; } = Cell + CellGapY;

    // -- the lobby -----------------------------------------------------------

    public static float LobbyFirstY { get; } = 540f;

    public static float LobbyPitch { get; } = 490f;

    public static float LobbyCardWidth { get; } = 960f;

    public static float LobbyCardHeight { get; } = 440f;

    public static float LobbyEnterWidth { get; } = 250f;

    public static float LobbyEnterHeight { get; } = 124f;

    /// <summary>The ENTER key sits inside the card body, offset from the body CENTRE - a
    /// card body is a stretched rect, so its top-left corner is not where anything is
    /// measured from.</summary>
    public static float LobbyEnterOffsetX { get; } = 318f;

    public static float LobbyEnterOffsetY { get; } = 140f;

    public static float LobbyCardY(int index)
    {
        return LobbyFirstY + LobbyPitch * index;
    }

    /// <summary>Canvas-space centre of a cabinet card's ENTER key, which is what the
    /// review scenario taps.</summary>
    public static float LobbyEnterX { get; } = CanvasHalf + LobbyEnterOffsetX;

    public static float LobbyEnterY(int index)
    {
        return LobbyCardY(index) + LobbyEnterOffsetY;
    }

    // -- the modal card ------------------------------------------------------

    // A card grows with the number of keys it carries, so a two-key card is not a
    // three-key card with a hole in it. Everything inside is measured DOWN FROM THE
    // CARD'S TOP, which is the only edge that does not move when the height changes.

    public static float PopWidth { get; } = 900f;

    public static float PopCentreY { get; } = 1150f;

    public static float PopHeightBase { get; } = 678f;

    public static float PopHeadFromTop { get; } = 91f;

    public static float PopBodyFromTop { get; } = 261f;

    public static float PopValueFromTop { get; } = 427f;

    public static float PopFirstKeyFromTop { get; } = 574f;

    public static float PopCrossFromTop { get; } = 82f;

    public static float PopKeyPitch { get; } = 152f;

    public static float PopKeyWidth { get; } = 380f;

    public static float PopKeyHeight { get; } = 136f;

    public static float PopCrossOffsetX { get; } = 366f;

    public static float PopCrossSize { get; } = 92f;

    public static float PopHeight(int keys)
    {
        int extra = keys - 1;
        if (extra < 0)
        {
            extra = 0;
        }

        return PopHeightBase + PopKeyPitch * extra;
    }

    /// <summary>An offset from the card's CENTRE, which is what the layout helper takes.</summary>
    public static float PopOffset(int keys, float fromTop)
    {
        return fromTop - PopHeight(keys) * 0.5f;
    }

    /// <summary>Canvas-space centre y of the n-th action key: what the review scenario
    /// taps, derived from the same figures the card is built with.</summary>
    public static float PopKeyY(int keys, int index)
    {
        return PopCentreY + PopOffset(keys, PopFirstKeyFromTop + PopKeyPitch * index);
    }

    /// <summary>Every card's keys are centred and stacked, so the x never moves.</summary>
    public static float PopKeyX { get; } = CanvasHalf;

    // -- balance -------------------------------------------------------------

    public static int StartCredits { get; } = 2500;

    public static int LineBet { get; } = 10;

    public static int PayLines { get; } = 3;

    public static int Stake { get; } = LineBet * PayLines;

    /// <summary>The free top-up offered when the balance will not cover a spin. The player
    /// is never dead-ended.</summary>
    public static int Refill { get; } = 500;

    public static int StripStops { get; } = 20;

    /// <summary>Pips in the feather meter. Together with the pip rules this is the pacing
    /// dial, and it is worth about a third of the whole return - far more than any single
    /// payout row.</summary>
    public static int GaugeSize { get; } = 24;

    public static int PipPerSpin { get; } = 1;

    public static int PipPerTease { get; } = 2;

    public static int PipPerWin { get; } = 2;

    public static int PipStreakCap { get; } = 3;

    /// <summary>Legs of a DAWN RUN, paid at x1, x2 and x3 with no stake deducted.</summary>
    public static int FeatureLegs { get; } = 3;

    /// <summary>A single spin paying this many line bets or more raises the win card.</summary>
    public static int BigWinLineBets { get; } = 12;

    /// <summary>After this many payless paid spins the stops are re-drawn, each attempt on
    /// its own salt, and the smallest winner is kept. It SHORTENS a cold run; it does not
    /// cap one.</summary>
    public static int DryGuardArmAt { get; } = 7;

    public static int DryGuardTries { get; } = 6;

    /// <summary>How many of the best-paying ordinary faces the near-win tease is read
    /// over. Rank, not a payout threshold: a threshold selects a different number of faces
    /// on each cabinet and pulls their meter speeds - and so their returns - apart.</summary>
    public static int TeaseFaces { get; } = 2;

    /// <summary>The meter the very first session opens on, so a new player - and the
    /// review capture - sees a feature inside the first handful of spins. It is excluded
    /// from the measured return.</summary>
    public static int WelcomePips { get; } = 22;

    /// <summary>The paid spin of the very first session that is constructed to pay big.
    /// Counted from one.</summary>
    public static int WelcomeWinSpin { get; } = 2;

    public static int CharmShards { get; } = 8;

    public static int CharmReward { get; } = 250;

    public static int RouteNodes { get; } = 12;

    public static int CrateDays { get; } = 7;

    public static int MissionCount { get; } = 3;

    /// <summary>The daily crate ladder, one amount per step. Seven steps, then it starts
    /// again - and a missed day restarts it at the first, which the rewards screen says
    /// in words rather than leaving the player to work out.</summary>
    public static int CrateAmount(int step)
    {
        int[] ladder = new int[] { 100, 150, 200, 300, 400, 600, 1000 };
        if (step < 0 || step >= ladder.Length)
        {
            return ladder[0];
        }

        return ladder[step];
    }

    /// <summary>Route nodes lit before the second and third cabinets open.</summary>
    public static int TierTwoNodes { get; } = 3;

    public static int TierThreeNodes { get; } = 6;

    // -- motion ---------------------------------------------------------------

    public static float SpinSeconds { get; } = 2.4f;

    public static float SpinSecondsQuick { get; } = 1.1f;

    public static float StopStagger { get; } = 0.32f;

    public static float StopStaggerQuick { get; } = 0.15f;

    public static float WinFlashSeconds { get; } = 0.95f;

    public static float TeaseSeconds { get; } = 1.2f;

    public static float CountUpSeconds { get; } = 1.1f;

    public static float PanelRise { get; } = 40f;

    public static float PanelFade { get; } = 0.26f;

    /// <summary>The cabinet plays itself if nobody touches it. The first wait has to stay
    /// above the review capture's own latency - it needs twelve to twenty seconds to reach
    /// its first game frame, and a shorter backstop would spin the reels under the capture
    /// and leave the album photographing a win card as the idle board.</summary>
    public static float IdleFirst { get; } = 26f;

    public static float IdleLater { get; } = 8f;
}
