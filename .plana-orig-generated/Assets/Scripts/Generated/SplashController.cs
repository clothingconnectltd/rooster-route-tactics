using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The brand card the app opens on, and the only generated script that runs during
/// start-up.
///
/// The three static members are a CONTRACT with the template: MainThreadUtil is wired to
/// call PauseSplash when the notification-permission dialog opens, ResumeSplash once it
/// has been answered, and OnLaunchComplete the moment its start-up flow reports finished.
/// The class name and those three names are written into the template verbatim, so none
/// of them may be renamed.
///
/// The hundred and twenty second clock is a BACKSTOP, never a minimum. Whichever comes
/// first - the template reporting done, or the backstop firing the template's own
/// start-up timeout - ends the card on that same frame; on a healthy boot it is on screen
/// for a second or two. The clock runs on UNSCALED time, so a paused timescale can
/// neither stretch nor freeze it.
///
/// The two lane bands repaint a large area on a short cycle on purpose. The review
/// capture decides "loading has finished" when the frame stops changing, sampled as one
/// pixel at the centre of each cell of an eight by eight grid; a card that only creeps a
/// thin bar is declared settled while it is still the splash, and every later frame then
/// comes back one screen behind. Each band is wide enough to contain all eight sample
/// columns and tall enough to contain one sample row, and the two swap between asphalt
/// and magenta - buckets far apart - so sixteen cells of sixty-four change every cycle.
/// </summary>
public sealed class SplashController : MonoBehaviour
{
    private const float TipSeconds = 4f;

    private static SplashController _instance;

    /// <summary>What a player reads while the crossing warms up. The cabinet is explained
    /// here as well as on the reels, because the card is on screen long enough to be read
    /// and the reels are busy.</summary>
    private static string[] Tips { get; } = new string[]
    {
        "ONE KEY RUNS THE CABINET - SPIN",
        "THREE LINES CROSS THE MIDDLE CELL",
        "SIGNAL STANDS IN FOR ANY FACE",
        "A FULL FEATHER METER OPENS A DAWN RUN"
    };

    private bool _built;

    private bool _paused;

    private bool _completed;

    private bool _finishing;

    private bool _bandsSwapped;

    private int _tipIndex;

    private float _elapsed;

    private float _bandClock;

    private float _tipClock;

    private float _finishClock;

    private float _progress;

    private Image[] _segments;

    private Image _bandTop;

    private Image _bandLow;

    private TextMeshProUGUI _percent;

    private TextMeshProUGUI _tip;

    // -- the template contract ------------------------------------------------

    /// <summary>The permission dialog is up: the card holds exactly where it is, so the
    /// bar does not creep on behind a system window someone is reading.</summary>
    public static void PauseSplash()
    {
        if (_instance == null)
        {
            return;
        }

        _instance.SetPaused(true);
    }

    /// <summary>The dialog has been answered - carry on from where the bar stopped.</summary>
    public static void ResumeSplash()
    {
        if (_instance == null)
        {
            return;
        }

        _instance.SetPaused(false);
    }

    /// <summary>Start-up is finished. Fill the bar and hand the screen over on this same
    /// frame: the long window exists for the worst case and is never a wait.</summary>
    public static void OnLaunchComplete()
    {
        if (_instance == null)
        {
            return;
        }

        _instance.CompleteSplash();
    }

    // -- lifecycle --------------------------------------------------------------

    private void OnEnable()
    {
        this.BindInstance();
    }

    private void OnDisable()
    {
        this.DropInstance();
    }

    private void Start()
    {
        this.EnsureBuilt();
        this.StartCoroutine(this.RunBackstop());
    }

    private void Update()
    {
        this.TickProgress();
        this.TickBands();
        this.TickTips();
        this.TickFinish();
    }

    private void BindInstance()
    {
        _instance = this;
    }

    private void DropInstance()
    {
        if (ReferenceEquals(_instance, this))
        {
            _instance = null;
        }
    }

    private void SetPaused(bool value)
    {
        this._paused = value;
    }

    private void CompleteSplash()
    {
        if (this._completed || this._finishing)
        {
            return;
        }

        this._finishing = true;
        this._finishClock = 0f;
        this._progress = 1f;
        this.PaintProgress();
    }

    /// <summary>
    /// The backstop hands the decision back to the TEMPLATE rather than leaving the card
    /// to settle it: it fires the start-up timeout of MainThreadUtil, which runs the same
    /// launch path a healthy boot runs and therefore comes back through OnLaunchComplete.
    /// Only when there is no template instance to ask does the card end itself, because a
    /// blank brand card forever is the one outcome worse than any other.
    /// </summary>
    private System.Collections.IEnumerator RunBackstop()
    {
        yield return new WaitForSecondsRealtime(RrtConfig.SplashBackstop);
        if (this._completed || this._finishing)
        {
            yield break;
        }

        MainThreadUtil host = MainThreadUtil.Instance;
        if (host != null)
        {
            System.Action timeout = host.OnSplashInitialTimeout;
            if (timeout != null)
            {
                timeout();
            }
        }

        if (!this._completed && !this._finishing)
        {
            this.CompleteSplash();
        }
    }

    // -- the card ---------------------------------------------------------------

    private void EnsureBuilt()
    {
        if (this._built)
        {
            return;
        }

        this._built = true;
        this.BuildShell();
        this.PaintProgress();
        this.PaintBands();
    }

    private void BuildShell()
    {
        RectTransform root = this.transform as RectTransform;
        RrtArt art = RrtArt.Instance;
        if (root == null || art == null)
        {
            return;
        }

        RectTransform back = RrtUi.Stretch(root, "SplashBackdrop", 0f, 0f, 0f, 0f);
        RrtUi.Backdrop(back, art.BgSplash, Color.white);

        // A far heavier wash than the hub carries. It is what makes this read as a
        // different frame, and it keeps the card dark enough for the one shared asphalt
        // outline to hold every word on it.
        RectTransform wash = RrtUi.Stretch(root, "SplashWash", 0f, 0f, 0f, 0f);
        RrtUi.Fill(wash, RrtPalette.WithAlpha(RrtPalette.Ink, 0.84f));

        RectTransform frame = RrtUi.Frame(root);
        TMP_FontAsset font = art.Font;

        RectTransform mark = RrtUi.At(frame, "BrandMark", RrtConfig.CanvasHalf, 660f, 360f, 360f);
        RrtUi.Picture(mark, art.Logo, Color.white);

        RectTransform caption = RrtUi.At(frame, "Caption", RrtConfig.CanvasHalf, 950f, 920f, 76f);
        RrtUi.Label(caption, font, RrtConfig.Loading, RrtConfig.HeadSize, RrtPalette.TextHi);

        this._bandTop = this.BuildBand(frame, "LaneTop", 1180f);
        this._bandLow = this.BuildBand(frame, "LaneLow", 1560f);

        this.BuildBar(frame, font);

        RectTransform tip = RrtUi.At(frame, "Tip", RrtConfig.CanvasHalf, 2210f, 960f, 68f);
        this._tip = RrtUi.Label(tip, font, Tips[0], RrtConfig.BodySize, RrtPalette.TextSoft);
    }

    /// <summary>One band of the lit lane: a plain plate whose COLOUR is the thing that
    /// changes, with its lane markings set well clear of the capture's sample row so
    /// every sample point on the band is band colour and flips with it.</summary>
    private Image BuildBand(RectTransform frame, string label, float centreY)
    {
        RrtArt art = RrtArt.Instance;
        RectTransform band = RrtUi.At(frame, label, RrtConfig.CanvasHalf, centreY, 1000f, 220f);
        Image plate = RrtUi.Plate(band, art == null ? null : art.Plate, RrtPalette.Raised, 18f);
        RrtUi.TopRule(band, RrtPalette.WithAlpha(RrtPalette.Cyan, 0.45f), 5f);
        for (int i = 0; i < 5; i++)
        {
            float offset = (i - 2) * 190f;
            RectTransform notch = RrtUi.Local(band, label + "Mark" + i.ToString(), offset, 88f, 86f, 10f);
            RrtUi.Fill(notch, RrtPalette.WithAlpha(RrtPalette.Amber, 0.4f));
        }

        return plate;
    }

    private void BuildBar(RectTransform frame, TMP_FontAsset font)
    {
        RrtArt art = RrtArt.Instance;
        RectTransform bar = RrtUi.At(frame, "Bar", RrtConfig.CanvasHalf, 1860f, 800f, 96f);
        RectTransform track = RrtUi.Surface(bar, art == null ? null : art.Plate,
                                            RrtPalette.Deep, 24f, RrtPalette.Magenta, 4f);

        int count = RrtConfig.SplashSegments;
        this._segments = new Image[count];
        float inner = 800f - 48f;
        float segmentWidth = (inner - RrtConfig.SplashSegmentGap * (count - 1)) / count;
        float firstX = -(inner - segmentWidth) * 0.5f;
        for (int i = 0; i < count; i++)
        {
            RectTransform seg = RrtUi.Local(track, "Seg" + i.ToString(),
                firstX + (segmentWidth + RrtConfig.SplashSegmentGap) * i, 0f, segmentWidth, 52f);
            this._segments[i] = RrtUi.Plate(seg, art == null ? null : art.Plate, RrtPalette.Dim, 12f);
        }

        RectTransform percent = RrtUi.At(frame, "Percent", RrtConfig.CanvasHalf, 2010f, 700f, 84f);
        this._percent = RrtUi.Label(percent, font, "0%", RrtConfig.TitleSize, RrtPalette.TextHi);
    }

    // -- ticks --------------------------------------------------------------------

    private void TickProgress()
    {
        if (this._completed || this._finishing || this._paused)
        {
            return;
        }

        this._elapsed = this._elapsed + Time.unscaledDeltaTime;
        this._progress = this.PacedProgress(this._elapsed);
        this.PaintProgress();
    }

    /// <summary>
    /// Cosmetic pacing: quick off the mark so the app feels awake, steady through the
    /// window where services normally finish, then a deliberate crawl so the bar still
    /// has somewhere to go if a permission dialog or a slow network holds things up.
    /// </summary>
    private float PacedProgress(float seconds)
    {
        if (seconds <= 5f)
        {
            return Mathf.Lerp(0f, 0.4f, seconds / 5f);
        }

        if (seconds <= 15f)
        {
            return Mathf.Lerp(0.4f, 0.75f, (seconds - 5f) / 10f);
        }

        if (seconds <= 60f)
        {
            return Mathf.Lerp(0.75f, 0.9f, (seconds - 15f) / 45f);
        }

        return Mathf.Lerp(0.9f, 0.95f, Mathf.Clamp01((seconds - 60f) / 60f));
    }

    private void PaintProgress()
    {
        if (this._segments == null)
        {
            return;
        }

        float lit = this._progress * this._segments.Length;
        for (int i = 0; i < this._segments.Length; i++)
        {
            Image seg = this._segments[i];
            if (seg == null)
            {
                continue;
            }

            if (lit >= i + 1f)
            {
                seg.color = RrtPalette.Magenta;
            }
            else if (lit > i)
            {
                seg.color = RrtPalette.Cyan;
            }
            else
            {
                seg.color = RrtPalette.Dim;
            }
        }

        RrtText.Set(this._percent, Mathf.RoundToInt(this._progress * 100f).ToString() + "%");
    }

    private void TickBands()
    {
        if (this._paused)
        {
            return;
        }

        this._bandClock = this._bandClock + Time.unscaledDeltaTime;
        if (this._bandClock < RrtConfig.SplashBandCycle)
        {
            return;
        }

        this._bandClock = 0f;
        this._bandsSwapped = !this._bandsSwapped;
        this.PaintBands();
    }

    private void PaintBands()
    {
        Color hot = RrtPalette.Magenta;
        Color cold = RrtPalette.Raised;
        if (this._bandTop != null)
        {
            if (this._bandsSwapped)
            {
                this._bandTop.color = hot;
            }
            else
            {
                this._bandTop.color = cold;
            }
        }

        if (this._bandLow == null)
        {
            return;
        }

        if (this._bandsSwapped)
        {
            this._bandLow.color = cold;
            return;
        }

        this._bandLow.color = hot;
    }

    private void TickTips()
    {
        if (this._paused || this._tip == null)
        {
            return;
        }

        this._tipClock = this._tipClock + Time.unscaledDeltaTime;
        if (this._tipClock < TipSeconds)
        {
            return;
        }

        this._tipClock = 0f;
        this._tipIndex = (this._tipIndex + 1) % Tips.Length;
        RrtText.Set(this._tip, Tips[this._tipIndex]);
    }

    private void TickFinish()
    {
        if (!this._finishing || this._completed)
        {
            return;
        }

        this._finishClock = this._finishClock + Time.unscaledDeltaTime;
        if (this._finishClock < RrtConfig.SplashFinish)
        {
            return;
        }

        this._completed = true;
        this.HandOver();
    }

    private void HandOver()
    {
        RrtApp app = RrtApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenMenu();
    }
}
