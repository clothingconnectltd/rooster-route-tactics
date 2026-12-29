using TMPro;
using UnityEngine;

/// <summary>
/// The day's tasks. Three of them, generated from the date and checked completable
/// inside a normal session before they are ever shown.
///
/// A row that is not finished shows how far along it is; a row that is finished offers
/// its reward; a row already claimed becomes a read-out instead of a key that would do
/// nothing. Claiming pays credits and lights a route node, which is what ties the daily
/// loop to the progression the hub draws.
/// </summary>
public sealed class RrtMissionsView : MonoBehaviour
{
    private RrtMission[] _missions;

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
        this._missions = RrtMissions.ForDay(RrtStore.Today);
        RrtArt art = RrtArt.Instance;
        RectTransform frame = RrtWidgets.Screen(this.transform,
            art == null ? null : art.BgMain,
            RrtPalette.WithAlpha(RrtPalette.Ink, 0.68f));

        RrtWidgets.SheetHead(frame, "DAILY TASKS", () => this.Menu());
        RectTransform note = RrtUi.At(frame, "Note", RrtConfig.CanvasHalf, 330f, 960f, 56f);
        RrtUi.Label(note, this.Font(), "A NEW SET ARRIVES AT DAWN", RrtConfig.BodySize,
                    RrtPalette.TextSoft);

        if (this.AllClaimed())
        {
            RrtWidgets.EmptyState(frame, "AllDone", RrtConfig.CanvasHalf, 560f,
                                  RrtConfig.WideCard, 240f,
                                  "ALL TASKS DONE", "NEW TASKS AT DAWN");
            this.BuildSummary(frame, 880f);
            RrtWidgets.SheetFoot(frame, () => this.Menu());
            return;
        }

        for (int i = 0; i < this._missions.Length; i++)
        {
            this.BuildRow(frame, i, 520f + i * 300f);
        }

        this.BuildSummary(frame, 1500f);
        RrtWidgets.SheetFoot(frame, () => this.Menu());
        CanvasGroup group = RrtUi.Group(frame.gameObject);
        this.StartCoroutine(RrtUi.SlideIn(frame, group, RrtConfig.PanelRise, RrtConfig.PanelFade));
    }

    private bool AllClaimed()
    {
        for (int i = 0; i < this._missions.Length; i++)
        {
            if (!RrtStore.MissionClaimed(i))
            {
                return false;
            }
        }

        return true;
    }

    private void BuildRow(RectTransform frame, int index, float centreY)
    {
        RrtMission mission = this._missions[index];
        bool claimed = RrtStore.MissionClaimed(index);
        int progress = RrtStore.MissionProgress(index);
        if (progress > mission.Target)
        {
            progress = mission.Target;
        }

        bool done = progress >= mission.Target;
        Color rim = RrtPalette.Cyan;
        if (done)
        {
            rim = RrtPalette.Positive;
        }

        RectTransform body = RrtWidgets.Card(frame, "Task" + index.ToString(), RrtConfig.CanvasHalf,
                                             centreY, RrtConfig.WideCard, 260f, rim);
        RrtWidgets.Left(body, "Title", 560f, 50f, 34f, -78f, mission.Title,
                        RrtConfig.HeadSize, RrtPalette.TextHi);
        RrtWidgets.Right(body, "Reward", 280f, 46f, 34f, -78f,
                         RrtText.Credits(mission.Reward), RrtConfig.BodySize, RrtPalette.Amber);
        RrtWidgets.Left(body, "Note", 560f, 40f, 34f, -22f, mission.Note,
                        RrtConfig.CaptionSize, RrtPalette.TextSoft);
        RrtWidgets.Right(body, "Count", 280f, 40f, 34f, -22f,
                         RrtText.OutOf(progress, mission.Target),
                         RrtConfig.CaptionSize, RrtPalette.TextBody);

        float share = (float)progress / (float)mission.Target;
        UnityEngine.UI.Image fill = RrtWidgets.LocalMeter(body, "Bar", -150f, 40f, 600f, 28f,
                                                          done ? RrtPalette.Positive : RrtPalette.Cyan);
        RrtUi.SetMeter(fill, share);

        if (claimed)
        {
            RrtWidgets.DeadLocalKey(body, "Claim" + index.ToString(), 318f, 40f, 250f, 92f, "CLAIMED");
            return;
        }

        if (!done)
        {
            RrtWidgets.DeadLocalKey(body, "Claim" + index.ToString(), 318f, 40f, 250f, 92f, "IN PLAY");
            return;
        }

        int captured = index;
        RrtWidgets.LocalKey(body, "Claim" + index.ToString(), 318f, 40f, 250f, 92f, "CLAIM",
                            RrtPalette.Amber, RrtPalette.Ink, RrtWidgets.LayerScreen,
                            () => this.ClaimTask(captured));
    }

    private void ClaimTask(int index)
    {
        if (RrtStore.MissionClaimed(index))
        {
            return;
        }

        RrtMission mission = this._missions[index];
        if (RrtStore.MissionProgress(index) < mission.Target)
        {
            return;
        }

        RrtStore.ClaimMission(index);
        RrtStore.SetCredits(RrtStore.Credits + mission.Reward);
        RrtStore.LightNode();
        this.Rebuild();
    }

    private void BuildSummary(RectTransform frame, float centreY)
    {
        RectTransform body = RrtWidgets.Card(frame, "Summary", RrtConfig.CanvasHalf, centreY,
                                             RrtConfig.WideCard, 200f, RrtPalette.Amber);
        RrtWidgets.Left(body, "CreditLabel", 520f, 44f, 34f, -34f, "CREDITS IN HAND",
                        RrtConfig.BodySize, RrtPalette.TextSoft);
        RrtWidgets.Right(body, "CreditValue", 300f, 44f, 34f, -34f,
                         RrtText.Credits(RrtStore.Credits), RrtConfig.BodySize, RrtPalette.Amber);
        RrtWidgets.Left(body, "NodeLabel", 520f, 44f, 34f, 34f, "LANE MARKERS LIT",
                        RrtConfig.BodySize, RrtPalette.TextSoft);
        RrtWidgets.Right(body, "NodeValue", 300f, 44f, 34f, 34f,
                         RrtText.OutOf(RrtStore.Nodes, RrtConfig.RouteNodes),
                         RrtConfig.BodySize, RrtPalette.Cyan);
    }

    private void Menu()
    {
        RrtApp app = RrtApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenMenu();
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
