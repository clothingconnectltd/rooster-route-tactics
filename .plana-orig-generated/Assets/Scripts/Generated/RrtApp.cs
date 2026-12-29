using UnityEngine;

/// <summary>
/// The screen state machine. Everything lives in ONE scene; a screen is a full-screen
/// panel under the canvas and a transition is SetActive - no index-based or name-based
/// scene switch happens anywhere in this project.
///
/// No game logic can run before the template reports start-up finished, and that is a
/// property of the HIERARCHY rather than a rule someone has to remember: every panel
/// except the brand card ships inactive, and a deactivated panel gives its MonoBehaviours
/// neither OnEnable nor Start until this controller switches them on.
///
/// It also carries the handful of facts that outlive one panel - the live session, the
/// cabinet in play and how the last run closed - because a result card has to be correct
/// on the very first frame anyone sees of it, which means it must be filled before it is
/// shown.
/// </summary>
public sealed class RrtApp : MonoBehaviour
{
    [SerializeField] private GameObject _splashPanel;

    [SerializeField] private GameObject _menuPanel;

    [SerializeField] private GameObject _gamePanel;

    [SerializeField] private GameObject _resultPanel;

    [SerializeField] private GameObject _lobbyPanel;

    [SerializeField] private GameObject _collectionPanel;

    [SerializeField] private GameObject _missionsPanel;

    [SerializeField] private GameObject _rewardsPanel;

    [SerializeField] private GameObject _paysPanel;

    [SerializeField] private GameObject _responsiblePanel;

    [SerializeField] private GameObject _settingsPanel;

    public static RrtApp Instance { get; private set; }

    /// <summary>The seed every draw of this session is mixed from. It is logged once, so
    /// a report of "this board was wrong" is reproducible from one number.</summary>
    public int SessionSeed { get; private set; }

    /// <summary>
    /// True while this install has never taken a paid spin: the meter opens nearly full
    /// and the second paid spin is constructed to pay, so a new player meets the win
    /// dressing and the feature early.
    ///
    /// It is keyed off SPINS rather than off sessions on purpose. A session count is
    /// consumed by any launch at all - including one that opens the app and closes it
    /// again - so the welcome would be spent before the player ever pressed anything.
    /// Keyed off spins it cannot be spent without playing, and it cannot be farmed by
    /// restarting either, because the first spin ends it for good.
    /// </summary>
    public bool FirstSession { get; private set; }

    /// <summary>The cabinet the reels will open on.</summary>
    public int Cabinet { get; private set; }

    // -- the live session, read by the responsible-play card ----------------

    public float SessionSeconds { get; private set; }

    public int SessionSpins { get; private set; }

    public int SessionStaked { get; private set; }

    public int SessionWon { get; private set; }

    public int SessionRuns { get; private set; }

    public int SessionTeases { get; private set; }

    public int SessionTopLines { get; private set; }

    /// <summary>How many reminders have already been shown, so the next one is due at the
    /// next whole interval rather than every frame after the first.</summary>
    public int RemindersShown { get; private set; }

    // -- how the last run closed, read by the result card -------------------

    public int LastSpins { get; private set; }

    public int LastStaked { get; private set; }

    public int LastWon { get; private set; }

    public int LastBestWin { get; private set; }

    public int LastRuns { get; private set; }

    public string LastCabinet { get; private set; }

    /// <summary>Which charm the collection sheet is showing in detail, or -1 for the
    /// shelf.</summary>
    public int ShownCharm { get; private set; }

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
        this.Prepare();
        this.OpenSplash();
    }

    private void Update()
    {
        this.TickSession();
        this.TickBackKey();
    }

    private void BindInstance()
    {
        Instance = this;
        this.ShownCharm = -1;
        this.LastCabinet = "";
    }

    private void DropInstance()
    {
        if (ReferenceEquals(Instance, this))
        {
            Instance = null;
        }
    }

    private void Prepare()
    {
        RrtStore.EnsureReady();
        this.FirstSession = RrtStore.Spins == 0;
        RrtStore.CountSession();
        this.SessionSeed = RrtRng.Mix(System.Environment.TickCount, RrtStore.Sessions * 7919);
        this.Cabinet = RrtStore.Cabinet;
        if (!RrtStore.CabinetOpen(this.Cabinet))
        {
            this.Cabinet = 0;
            RrtStore.SetCabinet(0);
        }

        this.RollDailies();
        this.LogSeed();
    }

    /// <summary>The day's tasks and crate step are opened once, here, so every screen that
    /// reads them sees the same day.</summary>
    private void RollDailies()
    {
        int today = RrtStore.Today;
        if (RrtStore.MissionDay != today)
        {
            RrtStore.OpenMissionDay(today);
        }

        if (RrtStore.CrateDay != today)
        {
            RrtStore.OpenCrateDay(today);
        }
    }

    private void LogSeed()
    {
#if B_LOGS
        Debug.Log("[rrt] session seed=" + this.SessionSeed.ToString()
            + " cabinet=" + this.Cabinet.ToString()
            + " first=" + this.FirstSession.ToString());
#endif
    }

    private void TickSession()
    {
        this.SessionSeconds = this.SessionSeconds + Time.unscaledDeltaTime;
    }

    // -- session book-keeping ------------------------------------------------

    public void NoteSpin(int stake, RrtSpinReport report)
    {
        this.SessionSpins = this.SessionSpins + 1;
        this.SessionStaked = this.SessionStaked + stake;
        this.NoteWin(report);
    }

    public void NoteWin(RrtSpinReport report)
    {
        if (report == null)
        {
            return;
        }

        this.SessionWon = this.SessionWon + report.Win;
        if (report.Tease)
        {
            this.SessionTeases = this.SessionTeases + 1;
        }

        if (report.BestFace == RrtSymbols.Crest)
        {
            this.SessionTopLines = this.SessionTopLines + 1;
        }
    }

    public void NoteRun()
    {
        this.SessionRuns = this.SessionRuns + 1;
    }

    public void NoteReminder()
    {
        this.RemindersShown = this.RemindersShown + 1;
    }

    /// <summary>Close the books on a sitting before the result card is raised, so the card
    /// is right on the very first frame it is drawn.</summary>
    public void RecordRun(int spins, int staked, int won, int bestWin, int runs, string cabinet)
    {
        this.LastSpins = spins;
        this.LastStaked = staked;
        this.LastWon = won;
        this.LastBestWin = bestWin;
        this.LastRuns = runs;
        this.LastCabinet = cabinet;
        RrtStore.RecordRun(won);
    }

    public void SelectCabinet(int index)
    {
        this.Cabinet = index;
        RrtStore.SetCabinet(index);
    }

    public void ShowCharm(int face)
    {
        this.ShownCharm = face;
    }

    // -- screens --------------------------------------------------------------

    public void OpenSplash()
    {
        this.SetPanel(this._splashPanel);
    }

    public void OpenMenu()
    {
        this.SetPanel(this._menuPanel);
    }

    public void OpenResult()
    {
        this.SetPanel(this._resultPanel);
    }

    public void OpenLobby()
    {
        this.SetPanel(this._lobbyPanel);
    }

    public void OpenCollection()
    {
        this.SetPanel(this._collectionPanel);
    }

    public void OpenMissions()
    {
        this.SetPanel(this._missionsPanel);
    }

    public void OpenRewards()
    {
        this.SetPanel(this._rewardsPanel);
    }

    public void OpenPays()
    {
        this.SetPanel(this._paysPanel);
    }

    public void OpenResponsible()
    {
        this.SetPanel(this._responsiblePanel);
    }

    public void OpenSettings()
    {
        this.SetPanel(this._settingsPanel);
    }

    /// <summary>
    /// Open the reels. The panel is switched OFF first even when it is already the open
    /// one, because SetActive(true) on an active object raises no OnEnable - and without
    /// that, SPIN AGAIN, the one key every finishing player reaches, would be dead.
    /// </summary>
    public void OpenGame()
    {
        this.HideAll();
        this.SetPanel(this._gamePanel);
    }

    /// <summary>Route a hub key by its index, so the grid is a table rather than six
    /// branches that can drift apart.</summary>
    public void OpenRoute(int route)
    {
        if (route == 0)
        {
            this.OpenLobby();
            return;
        }

        if (route == 1)
        {
            this.OpenCollection();
            return;
        }

        if (route == 2)
        {
            this.OpenMissions();
            return;
        }

        if (route == 3)
        {
            this.OpenRewards();
            return;
        }

        if (route == 4)
        {
            this.OpenResponsible();
            return;
        }

        this.OpenSettings();
    }

    private void HideAll()
    {
        this.SetPanel(null);
    }

    private void SetPanel(GameObject target)
    {
        this.Toggle(this._splashPanel, target);
        this.Toggle(this._menuPanel, target);
        this.Toggle(this._gamePanel, target);
        this.Toggle(this._resultPanel, target);
        this.Toggle(this._lobbyPanel, target);
        this.Toggle(this._collectionPanel, target);
        this.Toggle(this._missionsPanel, target);
        this.Toggle(this._rewardsPanel, target);
        this.Toggle(this._paysPanel, target);
        this.Toggle(this._responsiblePanel, target);
        this.Toggle(this._settingsPanel, target);
    }

    private void Toggle(GameObject panel, GameObject target)
    {
        if (panel == null)
        {
            return;
        }

        bool wanted = target != null && ReferenceEquals(panel, target);
        if (panel.activeSelf != wanted)
        {
            panel.SetActive(wanted);
        }
    }

    /// <summary>The device Back key reaches the Input System as the keyboard escape key.
    /// Forward navigation returns to the hub; Back on the hub leaves the app to the
    /// system, and the brand card never answers at all - start-up belongs to the
    /// template.</summary>
    private void TickBackKey()
    {
        if (!this.BackPressed())
        {
            return;
        }

        this.HandleBack();
    }

    private bool BackPressed()
    {
        UnityEngine.InputSystem.Keyboard keyboard = UnityEngine.InputSystem.Keyboard.current;
        if (keyboard == null)
        {
            return false;
        }

        return keyboard.escapeKey.wasPressedThisFrame;
    }

    private void HandleBack()
    {
        if (this._splashPanel != null && this._splashPanel.activeSelf)
        {
            return;
        }

        if (this._menuPanel != null && this._menuPanel.activeSelf)
        {
            return;
        }

        this.OpenMenu();
    }
}
