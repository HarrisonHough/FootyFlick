using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>In the Bin HUD: bin count instead of an AFL score, plus remaining lives.</summary>
public class BinScorePanel : GameScorePanelBase
{
    [SerializeField] private Image[] lifeIcons;
    [SerializeField] private Color lifeLostColor = new(1f, 1f, 1f, 0.2f);

    protected override string FormatScore(PlayerScoreData data) => ScoreFormat.Bins(data.BinGoalCount);

    protected override string Headline(KickData kickData)
    {
        return kickData.Result switch
        {
            KickResult.BinGoal => kickData.GoalStreak >= 3 ? "ON FIRE!" : "IN THE BIN!",
            KickResult.Goal => "OVER THE BIN!",
            _ => "MISSED!"
        };
    }

    public void SetLives(int lives, bool animate)
    {
        for (var i = 0; i < lifeIcons.Length; i++)
        {
            var icon = lifeIcons[i];
            var alive = i < lives;
            var wasAlive = icon.color != lifeLostColor;
            icon.color = alive ? Color.white : lifeLostColor;
            icon.transform.DOKill(true);
            if (animate && wasAlive && !alive)
            {
                icon.transform.DOPunchScale(Vector3.one * 0.5f, 0.4f, 8).SetUpdate(true);
            }
        }
    }
}
