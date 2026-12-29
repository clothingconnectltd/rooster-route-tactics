using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One reel column: a masked window with a five-cell track inside it, three of which are
/// on screen.
///
/// The column is driven by ONE scalar. <c>_pos</c> is a float position along the strip
/// that only ever increases; its whole part picks the symbol in the middle row and its
/// fraction is how far the track has slid, so the picture and the state can never
/// disagree - there is no separate "which symbol is showing" to fall out of step with the
/// animation.
///
/// Every cell holds a finished glyph for EVERY face and switches one on. Rebuilding a
/// glyph on each wrap would allocate twenty times a second per column while the reels are
/// running, and a slot's whole job is to run smoothly.
/// </summary>
public sealed class RrtReelView
{
    private const int Cells = 5;

    private RrtStrip _strip;

    private int _reel;

    private RectTransform _track;

    private Image[] _plates = new Image[Cells];

    private GameObject[][] _faces = new GameObject[Cells][];

    private int[] _shown = new int[Cells];

    private int _base;

    private float _pos;

    private float _speed;

    private float _brakeFrom;

    private float _brakeTo;

    private float _brakeClock;

    private float _brakeSpan;

    private const int StateIdle = 0;

    private const int StateFree = 1;

    private const int StateBrake = 2;

    private int _state;

    /// <summary>The symbol standing in the middle row right now.</summary>
    public int Stop
    {
        get { return this.StopFor(Mathf.FloorToInt(this._pos)); }
    }

    public bool Running { get { return this._state != StateIdle; } }

    /// <summary>
    /// Build the column inside its window. The window carries the mask, so a cell sliding
    /// past the top or bottom row is cut off by the frame rather than drawn over the HUD.
    /// </summary>
    public RrtReelView Build(Transform parent, RrtStrip strip, int reel, int stop, float cell, float pitch)
    {
        this._strip = strip;
        this._reel = reel;
        this._base = stop;

        RectTransform window = RrtUi.At(parent, "Reel" + reel.ToString(),
                                        RrtConfig.ReelX(reel), RrtConfig.FrameCentreY,
                                        cell, pitch * 3f - RrtConfig.CellGapY);
        window.gameObject.AddComponent<RectMask2D>();

        this._track = RrtUi.Local(window, "Track", 0f, 0f, cell, pitch * Cells);
        for (int i = 0; i < Cells; i++)
        {
            this.BuildCell(i, cell, pitch);
        }

        this.Render();
        return this;
    }

    private void BuildCell(int index, float cell, float pitch)
    {
        float down = (index - 2) * pitch;
        RectTransform rect = RrtUi.Local(this._track, "Cell" + index.ToString(), 0f, down, cell, cell);
        this._plates[index] = RrtUi.Plate(rect, this.Plate(), RrtPalette.Raised, 22f);
        this._faces[index] = new GameObject[RrtSymbols.Count];
        for (int face = 0; face < RrtSymbols.Count; face++)
        {
            RectTransform host = RrtUi.Local(rect, "Face" + face.ToString(), 0f, 0f, cell, cell);
            RrtWidgets.FaceGlyph(host, face, cell, true);
            host.gameObject.SetActive(false);
            this._faces[index][face] = host.gameObject;
        }

        this._shown[index] = -1;
    }

    /// <summary>Jump straight to a stop with no motion: what happens when a cabinet is
    /// opened and the resting board has to be correct on the first frame.</summary>
    public void SetStop(int stop)
    {
        this._pos = 0f;
        this._base = stop;
        this._state = StateIdle;
        this.Render();
    }

    public void StartSpin(float speed)
    {
        this._speed = speed;
        this._state = StateFree;
    }

    /// <summary>
    /// Brake onto a stop.
    ///
    /// The landing position is the first whole step at least <paramref name="minTurns"/>
    /// strips further on that shows the wanted symbol, so a column always travels forward
    /// and never snaps backwards onto its target.
    /// </summary>
    public void BrakeTo(int stop, float seconds, int minTurns)
    {
        int total = this._strip.Stops;
        int from = Mathf.FloorToInt(this._pos) + minTurns * total;
        int step = from;
        for (int i = 0; i < total; i++)
        {
            if (this.StopFor(step) == stop)
            {
                break;
            }

            step = step + 1;
        }

        this._brakeFrom = this._pos;
        this._brakeTo = step;
        this._brakeClock = 0f;
        this._brakeSpan = Mathf.Max(0.1f, seconds);
        this._state = StateBrake;
    }

    public void Tick(float delta)
    {
        if (this._state == StateFree)
        {
            this.TickFree(delta);
            return;
        }

        if (this._state == StateBrake)
        {
            this.TickBrake(delta);
        }
    }

    private void TickFree(float delta)
    {
        this._pos = this._pos + this._speed * delta;
        this.Render();
    }

    private void TickBrake(float delta)
    {
        this._brakeClock = this._brakeClock + delta;
        float t = Mathf.Clamp01(this._brakeClock / this._brakeSpan);
        float eased = 1f - (1f - t) * (1f - t) * (1f - t);
        this._pos = Mathf.Lerp(this._brakeFrom, this._brakeTo, eased);
        this.Render();
        if (t < 1f)
        {
            return;
        }

        this.Settle();
    }

    /// <summary>Land, then rebase the scalar to zero around the stop it landed on. A
    /// position that only grew would lose the precision its own fraction needs after a
    /// few thousand spins, and the track would start jittering between cells.</summary>
    private void Settle()
    {
        int landed = this.StopFor(Mathf.RoundToInt(this._brakeTo));
        this._base = landed;
        this._pos = 0f;
        this._state = StateIdle;
        this.Render();
    }

    /// <summary>The symbol the middle row shows for a whole position.</summary>
    private int StopFor(int whole)
    {
        int total = this._strip.Stops;
        int index = (this._base - whole) % total;
        if (index < 0)
        {
            index = index + total;
        }

        return index;
    }

    private void Render()
    {
        int whole = Mathf.FloorToInt(this._pos);
        float frac = this._pos - whole;
        int middle = this.StopFor(whole);
        this._track.anchoredPosition = new Vector2(0f, -frac * (RrtConfig.Cell + RrtConfig.CellGapY));
        for (int i = 0; i < Cells; i++)
        {
            int face = this._strip.Face(this._reel, middle + (i - 2));
            this.ShowFace(i, face);
        }
    }

    private void ShowFace(int index, int face)
    {
        if (this._shown[index] == face)
        {
            return;
        }

        GameObject[] set = this._faces[index];
        for (int i = 0; i < set.Length; i++)
        {
            bool wanted = i == face;
            if (set[i].activeSelf != wanted)
            {
                set[i].SetActive(wanted);
            }
        }

        this._shown[index] = face;
    }

    /// <summary>Light the cells a pay line crosses and cool the rest, so a paying board
    /// shows WHICH cells paid rather than only a number changing in the HUD.</summary>
    public void PaintWin(RrtSpinReport report, Color win, Color rest)
    {
        for (int row = 0; row < RrtConfig.Rows; row++)
        {
            Image plate = this._plates[row + 1];
            if (plate == null)
            {
                continue;
            }

            bool pays = report != null && report.CellPays(this._reel, row);
            if (pays)
            {
                plate.color = win;
                continue;
            }

            plate.color = rest;
        }
    }

    public void ResetPaint(Color rest)
    {
        for (int i = 0; i < Cells; i++)
        {
            Image plate = this._plates[i];
            if (plate == null)
            {
                continue;
            }

            plate.color = rest;
        }
    }

    private Sprite Plate()
    {
        RrtArt art = RrtArt.Instance;
        if (art == null)
        {
            return null;
        }

        return art.Plate;
    }
}
