using UnityEngine;

/// <summary>
/// The one place anything is written to disk.
///
/// Only the directors call it; no view ever writes. Everything is PlayerPrefs - there is
/// no account, no server and no network code anywhere in this app - and a save whose
/// version does not match is DISCARDED rather than half-read, with the screens saying so
/// instead of quietly starting a player over with no explanation.
/// </summary>
public static class RrtStore
{
    private const int Version = 3;

    private const string KeyVersion = "rrt.version";

    private const string KeyCredits = "rrt.credits";

    private const string KeyCabinet = "rrt.cabinet";

    private const string KeyNodes = "rrt.nodes";

    private const string KeyShard = "rrt.shard.";

    private const string KeySkin = "rrt.skin";

    private const string KeySpins = "rrt.spins";

    private const string KeySessions = "rrt.sessions";

    private const string KeyBestWin = "rrt.bestwin";

    private const string KeyBestRun = "rrt.bestrun";

    private const string KeyStaked = "rrt.staked";

    private const string KeyMissionDay = "rrt.missionday";

    private const string KeyMissionProgress = "rrt.mission.p.";

    private const string KeyMissionClaimed = "rrt.mission.c.";

    private const string KeyCrateDay = "rrt.crateday";

    private const string KeyCrateStep = "rrt.cratestep";

    private const string KeyCrateClaimed = "rrt.crateclaimed";

    private const string KeyQuick = "rrt.quick";

    private const string KeyTease = "rrt.tease";

    private const string KeyReminder = "rrt.reminder";

    private static bool _ready;

    private static bool _recovered;

    /// <summary>True when the save on disk could not be read and defaults were written
    /// over it. Every screen that can show it says so, rather than leaving a player to
    /// work out on their own why their credits moved.</summary>
    public static bool Recovered { get { return _recovered; } }

    /// <summary>Called by the directors before the first read. There is no Awake anywhere
    /// in this project that depends on another object having run first; whoever needs the
    /// store ready asks for it.</summary>
    public static void EnsureReady()
    {
        if (_ready)
        {
            return;
        }

        _ready = true;
        int stored = PlayerPrefs.GetInt(KeyVersion, 0);
        if (stored == Version)
        {
            return;
        }

        _recovered = stored != 0;
        WriteDefaults();
    }

    private static void WriteDefaults()
    {
        PlayerPrefs.SetInt(KeyVersion, Version);
        PlayerPrefs.SetInt(KeyCredits, RrtConfig.StartCredits);
        PlayerPrefs.SetInt(KeyCabinet, 0);
        PlayerPrefs.SetInt(KeyNodes, 0);
        PlayerPrefs.SetInt(KeySkin, -1);
        PlayerPrefs.SetInt(KeySpins, 0);
        PlayerPrefs.SetInt(KeySessions, 0);
        PlayerPrefs.SetInt(KeyBestWin, 0);
        PlayerPrefs.SetInt(KeyBestRun, 0);
        PlayerPrefs.SetInt(KeyStaked, 0);
        PlayerPrefs.SetInt(KeyCrateStep, 0);
        PlayerPrefs.SetInt(KeyCrateDay, 0);
        PlayerPrefs.SetInt(KeyCrateClaimed, 0);
        PlayerPrefs.SetInt(KeyMissionDay, 0);
        PlayerPrefs.SetInt(KeyQuick, 0);
        PlayerPrefs.SetInt(KeyTease, 1);
        PlayerPrefs.SetInt(KeyReminder, 0);
        for (int face = 0; face < RrtSymbols.Wild; face++)
        {
            PlayerPrefs.SetInt(KeyShard + face.ToString(), 0);
        }

        for (int i = 0; i < RrtConfig.MissionCount; i++)
        {
            PlayerPrefs.SetInt(KeyMissionProgress + i.ToString(), 0);
            PlayerPrefs.SetInt(KeyMissionClaimed + i.ToString(), 0);
        }

        PlayerPrefs.Save();
    }

    public static void Reset()
    {
        _recovered = false;
        WriteDefaults();
    }

    /// <summary>A whole-day index, so "a new day" is one subtraction and the crate ladder
    /// can tell "tomorrow" from "a week later".</summary>
    public static int Today
    {
        get
        {
            System.DateTime now = System.DateTime.UtcNow;
            return now.Year * 400 + now.DayOfYear;
        }
    }

    // -- credits -----------------------------------------------------------

    public static int Credits
    {
        get { return PlayerPrefs.GetInt(KeyCredits, RrtConfig.StartCredits); }
    }

    public static void SetCredits(int value)
    {
        int clamped = value;
        if (clamped < 0)
        {
            clamped = 0;
        }

        PlayerPrefs.SetInt(KeyCredits, clamped);
        PlayerPrefs.Save();
    }

    // -- cabinets and progress ---------------------------------------------

    public static int Cabinet { get { return PlayerPrefs.GetInt(KeyCabinet, 0); } }

    public static void SetCabinet(int index)
    {
        PlayerPrefs.SetInt(KeyCabinet, index);
        PlayerPrefs.Save();
    }

    public static int Nodes { get { return PlayerPrefs.GetInt(KeyNodes, 0); } }

    public static void LightNode()
    {
        int lit = Nodes + 1;
        if (lit > RrtConfig.RouteNodes)
        {
            lit = RrtConfig.RouteNodes;
        }

        PlayerPrefs.SetInt(KeyNodes, lit);
        PlayerPrefs.Save();
    }

    public static bool CabinetOpen(int index)
    {
        return Nodes >= RrtCabinet.At(index).UnlockNodes;
    }

    /// <summary>Tier is one plus the number of unlock thresholds already passed, which is
    /// what the hub badge says and what a lobby card's condition line is measured against.</summary>
    public static int Tier
    {
        get
        {
            int tier = 1;
            for (int i = 1; i < RrtCabinet.Count; i++)
            {
                if (Nodes >= RrtCabinet.At(i).UnlockNodes)
                {
                    tier = tier + 1;
                }
            }

            return tier;
        }
    }

    // -- charms ------------------------------------------------------------

    public static int Shards(int face)
    {
        return PlayerPrefs.GetInt(KeyShard + face.ToString(), 0);
    }

    /// <summary>Returns true when this shard completed the charm, which is the moment the
    /// reward is paid and a route node lights.</summary>
    public static bool AddShard(int face)
    {
        int held = Shards(face);
        if (held >= RrtConfig.CharmShards)
        {
            return false;
        }

        held = held + 1;
        PlayerPrefs.SetInt(KeyShard + face.ToString(), held);
        PlayerPrefs.Save();
        return held >= RrtConfig.CharmShards;
    }

    public static bool CharmDone(int face)
    {
        return Shards(face) >= RrtConfig.CharmShards;
    }

    public static int CharmsDone
    {
        get
        {
            int done = 0;
            for (int face = 0; face < RrtSymbols.Wild; face++)
            {
                if (CharmDone(face))
                {
                    done = done + 1;
                }
            }

            return done;
        }
    }

    /// <summary>The equipped frame skin, keyed by the charm face that unlocked it, or
    /// -1 for the house frame.</summary>
    public static int Skin { get { return PlayerPrefs.GetInt(KeySkin, -1); } }

    public static void SetSkin(int index)
    {
        PlayerPrefs.SetInt(KeySkin, index);
        PlayerPrefs.Save();
    }

    // -- the ledger --------------------------------------------------------

    public static int Spins { get { return PlayerPrefs.GetInt(KeySpins, 0); } }

    public static int Sessions { get { return PlayerPrefs.GetInt(KeySessions, 0); } }

    public static int BestWin { get { return PlayerPrefs.GetInt(KeyBestWin, 0); } }

    public static int BestRun { get { return PlayerPrefs.GetInt(KeyBestRun, 0); } }

    public static int Staked { get { return PlayerPrefs.GetInt(KeyStaked, 0); } }

    public static void CountSession()
    {
        PlayerPrefs.SetInt(KeySessions, Sessions + 1);
        PlayerPrefs.Save();
    }

    public static void CountSpin(int stake, int win)
    {
        PlayerPrefs.SetInt(KeySpins, Spins + 1);
        PlayerPrefs.SetInt(KeyStaked, Staked + stake);
        if (win > BestWin)
        {
            PlayerPrefs.SetInt(KeyBestWin, win);
        }

        PlayerPrefs.Save();
    }

    public static void RecordRun(int total)
    {
        if (total <= BestRun)
        {
            return;
        }

        PlayerPrefs.SetInt(KeyBestRun, total);
        PlayerPrefs.Save();
    }

    // -- missions ----------------------------------------------------------

    public static int MissionDay { get { return PlayerPrefs.GetInt(KeyMissionDay, 0); } }

    public static void OpenMissionDay(int day)
    {
        PlayerPrefs.SetInt(KeyMissionDay, day);
        for (int i = 0; i < RrtConfig.MissionCount; i++)
        {
            PlayerPrefs.SetInt(KeyMissionProgress + i.ToString(), 0);
            PlayerPrefs.SetInt(KeyMissionClaimed + i.ToString(), 0);
        }

        PlayerPrefs.Save();
    }

    public static int MissionProgress(int index)
    {
        return PlayerPrefs.GetInt(KeyMissionProgress + index.ToString(), 0);
    }

    public static void AddMissionProgress(int index, int amount)
    {
        PlayerPrefs.SetInt(KeyMissionProgress + index.ToString(), MissionProgress(index) + amount);
        PlayerPrefs.Save();
    }

    public static bool MissionClaimed(int index)
    {
        return PlayerPrefs.GetInt(KeyMissionClaimed + index.ToString(), 0) == 1;
    }

    public static void ClaimMission(int index)
    {
        PlayerPrefs.SetInt(KeyMissionClaimed + index.ToString(), 1);
        PlayerPrefs.Save();
    }

    // -- the daily crate ---------------------------------------------------

    public static int CrateStep { get { return PlayerPrefs.GetInt(KeyCrateStep, 0); } }

    public static int CrateDay { get { return PlayerPrefs.GetInt(KeyCrateDay, 0); } }

    public static bool CrateClaimedToday
    {
        get { return PlayerPrefs.GetInt(KeyCrateClaimed, 0) == 1 && CrateDay == Today; }
    }

    /// <summary>Open the ladder for a new day. One day missed and the streak restarts at
    /// the first step - which the rewards screen states in words.</summary>
    public static void OpenCrateDay(int day)
    {
        int gap = day - CrateDay;
        int step = CrateStep;
        if (CrateDay == 0 || gap > 1)
        {
            step = 0;
        }

        PlayerPrefs.SetInt(KeyCrateStep, step);
        PlayerPrefs.SetInt(KeyCrateDay, day);
        PlayerPrefs.SetInt(KeyCrateClaimed, 0);
        PlayerPrefs.Save();
    }

    public static void ClaimCrate()
    {
        int step = CrateStep + 1;
        if (step >= RrtConfig.CrateDays)
        {
            step = 0;
        }

        PlayerPrefs.SetInt(KeyCrateStep, step);
        PlayerPrefs.SetInt(KeyCrateClaimed, 1);
        PlayerPrefs.Save();
    }

    // -- settings ----------------------------------------------------------

    public static bool QuickSpin { get { return PlayerPrefs.GetInt(KeyQuick, 0) == 1; } }

    public static void SetQuickSpin(bool on)
    {
        PlayerPrefs.SetInt(KeyQuick, on ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static bool TeaseHighlight { get { return PlayerPrefs.GetInt(KeyTease, 1) == 1; } }

    public static void SetTeaseHighlight(bool on)
    {
        PlayerPrefs.SetInt(KeyTease, on ? 1 : 0);
        PlayerPrefs.Save();
    }

    /// <summary>Minutes between session reminders, or zero for off.</summary>
    public static int Reminder { get { return PlayerPrefs.GetInt(KeyReminder, 0); } }

    public static void SetReminder(int minutes)
    {
        PlayerPrefs.SetInt(KeyReminder, minutes);
        PlayerPrefs.Save();
    }
}
