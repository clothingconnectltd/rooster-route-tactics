using TMPro;
using UnityEngine;

/// <summary>
/// The hub: the screen the app settles on after the brand card, and the only place in the
/// game that carries the token PLAY.
///
/// It answers three questions without being asked - what the balance is, what there is to
/// do today, and how far the route has been lit - and it opens every other screen in one
/// tap. The crate strip and the standings card both carry their own empty state, so a
/// brand new install sees a hub with something to read rather than three blank plates.
///
/// There is no title text anywhere on it. The brand is the abstract crossing mark, the
/// palette and the shape of the plates; the app's name lives in the project settings and
/// nowhere on screen.
/// </summary>
public sealed class RrtMenuView : MonoBehaviour
{
    private void OnEnable()
    {
        this.Rebuild();
    }

    private void Rebuild()
    {
        this.Clear();
        this.Build();
    }

    private void Clear()
    {
        PointerRouter router = PointerRouter.Instance;
        if (router != null)
        {
            router.UnregisterUnder(this.transform);
        }

        RrtUi.Clear(this.transform);
    }

    private void Build()
    {
        RrtStore.EnsureReady();
        RrtArt art = RrtArt.Instance;
        RectTransform frame = RrtWidgets.Screen(this.transform,
            art == null ? null : art.BgMain,
            RrtPalette.WithAlpha(RrtPalette.Ink, 0.52f));

        this.BuildTopBar(frame);
        this.BuildMark(frame, art);
        this.BuildCrate(frame);
        this.BuildStandings(frame);
        this.BuildPlay(frame);
        this.BuildRoutes(frame);
        this.BuildProgress(frame);
        this.BuildFooter(frame);
        this.PlayEntry(frame);
    }

    private void PlayEntry(RectTransform frame)
    {
        CanvasGroup group = RrtUi.Group(frame.gameObject);
        this.StartCoroutine(RrtUi.SlideIn(frame, group, RrtConfig.PanelRise, RrtConfig.PanelFade));
    }

    private void BuildTopBar(RectTransform frame)
    {
        RrtWidgets.Chip(frame, "CreditChip", RrtConfig.HubCreditX, RrtConfig.HubTopY,
                        520f, 132f, "CREDITS", RrtText.Credits(RrtStore.Credits), RrtPalette.Amber);
        RrtWidgets.Chip(frame, "TierChip", RrtConfig.HubTierX, RrtConfig.HubTopY,
                        436f, 132f, "LANE",
                        RrtText.OutOf(RrtStore.Nodes, RrtConfig.RouteNodes), RrtPalette.Cyan);
    }

    private void BuildMark(RectTransform frame, RrtArt art)
    {
        RectTransform mark = RrtUi.At(frame, "BrandMark", RrtConfig.CanvasHalf,
                                      RrtConfig.HubMarkY, RrtConfig.HubMarkSize, RrtConfig.HubMarkSize);
        RrtUi.Picture(mark, art == null ? null : art.Logo, Color.white);
    }

    /// <summary>The daily crate strip. Claimed, it becomes a read-out rather than a key
    /// that does nothing - a control with no effect left is not a control.</summary>
    private void BuildCrate(RectTransform frame)
    {
        RectTransform body = RrtWidgets.Card(frame, "CrateCard", RrtConfig.CanvasHalf,
                                             RrtConfig.HubCrateY, RrtConfig.WideCard, 200f,
                                             RrtPalette.Amber);
        int step = RrtStore.CrateStep;
        bool claimed = RrtStore.CrateClaimedToday;
        RrtWidgets.Left(body, "Title", 520f, 50f, 34f, -34f,
                        "DAILY CRATE  -  DAY " + (step + 1).ToString(),
                        RrtConfig.HeadSize, RrtPalette.TextHi);
        if (claimed)
        {
            RrtWidgets.Left(body, "Note", 560f, 42f, 34f, 30f, "CLAIMED  -  NEXT CRATE AT DAWN",
                            RrtConfig.CaptionSize, RrtPalette.TextSoft);
            RrtWidgets.DeadLocalKey(body, "CrateKey", 318f, 0f, 250f, 120f, "CLAIMED");
            return;
        }

        RrtWidgets.Left(body, "Note", 560f, 42f, 34f, 30f,
                        RrtText.Credits(RrtConfig.CrateAmount(step)) + " CREDITS WAITING",
                        RrtConfig.CaptionSize, RrtPalette.Amber);
        RrtWidgets.LocalKey(body, "CrateKey", 318f, 0f, 250f, 120f, "CLAIM",
                            RrtPalette.Amber, RrtPalette.Ink, RrtWidgets.LayerScreen,
                            () => this.ClaimCrate());
    }

    private void ClaimCrate()
    {
        if (RrtStore.CrateClaimedToday)
        {
            return;
        }

        RrtStore.SetCredits(RrtStore.Credits + RrtConfig.CrateAmount(RrtStore.CrateStep));
        RrtStore.ClaimCrate();
        this.Rebuild();
    }

    /// <summary>The standings card. It says LOCAL on its own face: the handles are
    /// fictional and generated from the day, there is no account and no network anywhere
    /// in this app.</summary>
    private void BuildStandings(RectTransform frame)
    {
        RectTransform body = RrtWidgets.Card(frame, "StandCard", RrtConfig.CanvasHalf,
                                             RrtConfig.HubStandY, RrtConfig.WideCard, 360f,
                                             RrtPalette.Cyan);
        RrtWidgets.Left(body, "Title", 620f, 48f, 34f, -126f, "COOP STANDINGS  -  LOCAL",
                        RrtConfig.HeadSize, RrtPalette.TextHi);
        if (RrtStore.BestRun <= 0)
        {
            RectTransform empty = RrtUi.Local(body, "Empty", 0f, 30f, RrtConfig.WideCard - 120f, 120f);
            RrtUi.Label(empty, this.Font(),
                        RrtText.Lines("NO RUNS LOGGED YET", "SPIN TO POST ONE"),
                        RrtConfig.BodySize, RrtPalette.TextSoft);
            return;
        }

        RrtRosterRow[] rows = RrtRoster.ForDay(RrtStore.Today, RrtStore.BestRun);
        int rank = RrtRoster.RankOf(rows);
        this.BuildStandingRow(body, 0, rows[0], -40f, 1);
        this.BuildStandingRow(body, 1, rows[1], 32f, 2);
        this.BuildStandingRow(body, 2, rows[rank - 1], 104f, rank);
    }

    private void BuildStandingRow(RectTransform body, int index, RrtRosterRow row, float down, int rank)
    {
        Color ink = RrtPalette.TextBody;
        if (row.Player)
        {
            ink = RrtPalette.Cyan;
        }

        RrtWidgets.Left(body, "Rank" + index.ToString(), 90f, 44f, 34f, down,
                        rank.ToString(), RrtConfig.BodySize, RrtPalette.TextMuted);
        RrtWidgets.Left(body, "Handle" + index.ToString(), 470f, 44f, 148f, down,
                        row.Handle, RrtConfig.BodySize, ink);
        RrtWidgets.Right(body, "Score" + index.ToString(), 240f, 44f, 34f, down,
                         RrtText.Credits(row.Score), RrtConfig.BodySize, RrtPalette.Amber);
    }

    private void BuildPlay(RectTransform frame)
    {
        RrtWidgets.Slab(frame, "PlayKey", RrtConfig.CanvasHalf, RrtConfig.HubPlayY,
                        "PLAY NOW", RrtWidgets.LayerScreen, () => this.OpenGame());
    }

    private void OpenGame()
    {
        RrtApp app = RrtApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenGame();
    }

    /// <summary>The route grid. Every key states what is waiting behind it, so the hub is
    /// a map rather than six identical plates.</summary>
    private void BuildRoutes(RectTransform frame)
    {
        this.BuildRoute(frame, 0, "LOBBY", this.LobbyNote(), RrtPalette.Magenta);
        this.BuildRoute(frame, 1, "COLLECTION", this.CharmNote(), RrtPalette.Cyan);
        this.BuildRoute(frame, 2, "MISSIONS", this.MissionNote(), RrtPalette.Amber);
        this.BuildRoute(frame, 3, "REWARDS", this.CrateNote(), RrtPalette.Amber);
        this.BuildRoute(frame, 4, "RESPONSIBLE", "18+ AND LIMITS", RrtPalette.Cyan);
        this.BuildRoute(frame, 5, "SETTINGS", "SPIN AND DISPLAY", RrtPalette.Magenta);
    }

    private void BuildRoute(RectTransform frame, int index, string caption, string note, Color accent)
    {
        int captured = index;
        RrtWidgets.RouteKey(frame, "Route" + index.ToString(),
                            RrtConfig.RouteX(index), RrtConfig.RouteY(index),
                            RrtConfig.HubRouteWidth, RrtConfig.HubRouteHeight,
                            caption, note, accent, RrtWidgets.LayerScreen,
                            () => this.OpenRoute(captured));
    }

    private void OpenRoute(int index)
    {
        RrtApp app = RrtApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenRoute(index);
    }

    private string LobbyNote()
    {
        int open = 0;
        for (int i = 0; i < RrtCabinet.Count; i++)
        {
            if (RrtStore.CabinetOpen(i))
            {
                open = open + 1;
            }
        }

        return RrtText.OutOf(open, RrtCabinet.Count) + " OPEN";
    }

    private string CharmNote()
    {
        return RrtText.OutOf(RrtStore.CharmsDone, RrtSymbols.Wild) + " CHARMS";
    }

    private string MissionNote()
    {
        int left = 0;
        for (int i = 0; i < RrtConfig.MissionCount; i++)
        {
            if (!RrtStore.MissionClaimed(i))
            {
                left = left + 1;
            }
        }

        if (left == 0)
        {
            return "ALL DONE";
        }

        return left.ToString() + " TASKS LEFT";
    }

    private string CrateNote()
    {
        if (RrtStore.CrateClaimedToday)
        {
            return "BACK AT DAWN";
        }

        return "DAY " + (RrtStore.CrateStep + 1).ToString() + " READY";
    }

    /// <summary>The route map: twelve nodes on a lane with the next one named. Lit, next
    /// and dark differ in SHAPE as well as colour, so the map survives being read in
    /// greyscale.</summary>
    private void BuildProgress(RectTransform frame)
    {
        RectTransform body = RrtWidgets.Card(frame, "ProgressCard", RrtConfig.CanvasHalf,
                                             RrtConfig.HubProgressY, RrtConfig.WideCard, 160f,
                                             RrtPalette.Amber);
        int lit = RrtStore.Nodes;
        float pitch = (RrtConfig.WideCard - 130f) / (RrtConfig.RouteNodes - 1);
        float first = -(RrtConfig.WideCard - 130f) * 0.5f;
        for (int i = 0; i < RrtConfig.RouteNodes; i++)
        {
            RrtWidgets.RouteNode(body, "Node" + i.ToString(), first + pitch * i, -22f, 34f,
                                 i < lit, i == lit);
        }

        RectTransform note = RrtUi.Local(body, "Note", 0f, 40f, RrtConfig.WideCard - 90f, 44f);
        RrtUi.Label(note, this.Font(), this.NextUnlock(lit), RrtConfig.CaptionSize, RrtPalette.TextSoft);
    }

    private string NextUnlock(int lit)
    {
        for (int i = 1; i < RrtCabinet.Count; i++)
        {
            RrtCabinet cabinet = RrtCabinet.At(i);
            if (lit < cabinet.UnlockNodes)
            {
                return cabinet.Name + " OPENS AT "
                    + RrtText.OutOf(cabinet.UnlockNodes, RrtConfig.RouteNodes) + " MARKERS";
            }
        }

        if (lit >= RrtConfig.RouteNodes)
        {
            return "THE WHOLE LANE IS LIT";
        }

        return "COMPLETE A CHARM OR A TASK TO LIGHT THE NEXT MARKER";
    }

    private void BuildFooter(RectTransform frame)
    {
        RectTransform foot = RrtUi.At(frame, "Foot", RrtConfig.CanvasHalf,
                                      RrtConfig.HubFootY, RrtConfig.WideCard, 90f);
        RrtUi.Label(foot, this.Font(),
                    RrtText.Lines("18+  -  VIRTUAL CREDITS ONLY",
                                  "NO CASH PRIZES  -  NO DEPOSITS"),
                    RrtConfig.CaptionSize, RrtPalette.TextMuted);
        RrtWidgets.Key(frame, "PayTableKey", RrtConfig.CanvasHalf, RrtConfig.HubRulesY,
                       420f, 100f, "PAY TABLE", RrtPalette.Raised, RrtPalette.TextHi,
                       RrtWidgets.LayerScreen, () => this.OpenPays());
    }

    private void OpenPays()
    {
        RrtApp app = RrtApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenPays();
    }

    private TMP_FontAsset Font()
    {
        RrtArt art = RrtArt.Instance;
        if (art == null)
        {
            return null;
        }

        return art.Font;
    }
}
