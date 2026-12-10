using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class GameScorePanelBase : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI feedbackText;
    [SerializeField]
    private TextMeshProUGUI scoreText;
    
    private void Start()
    {
        Ball.OnKickComplete += OnKickComplete;
        PlayerScore.OnScoreUpdated += OnScoreUpdated;
        GameManager.OnGameStateChanged += OnGameStateChanged;
        // The panel is created after GameStarted has already fired, so set the initial text here.
        scoreText.text = ScoreFormat.Afl(0, 0, 0);
    }

    public void OnDestroy()
    {
        Ball.OnKickComplete -= OnKickComplete;
        PlayerScore.OnScoreUpdated -= OnScoreUpdated;
        GameManager.OnGameStateChanged -= OnGameStateChanged;
    }
    
    private void SetUIVisibility(bool isVisible)
    {
        feedbackText.gameObject.SetActive(isVisible);
        scoreText.gameObject.SetActive(isVisible);
    }
    
    protected virtual void OnGameStateChanged(GameStateEnum gameState)
    {
        switch (gameState)
        {
            case GameStateEnum.GameStarted:
                ResetUI();
                break;
            case GameStateEnum.GameOver:
                SetUIVisibility(false);
                break;
            default:
                break;
        }
    }

    protected virtual void OnScoreUpdated(PlayerScoreData playerScoreData)
    {
        if (playerScoreData.Score == 0)
        {
            scoreText.text = ScoreFormat.Afl(playerScoreData);
            return;
        }
        // Unscaled so the score ticks over on time even during goal slow motion.
        var rt = scoreText.rectTransform;
        rt.DOKill(true);
        rt.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.3f).SetUpdate(true).OnComplete(() =>
        {
            scoreText.text = ScoreFormat.Afl(playerScoreData);
            rt.DOScale(Vector3.one, 0.2f).SetUpdate(true);
        });
    }

    protected virtual void OnKickComplete(KickData kickData)
    {
        if(feedbackText == null)
        {
            Debug.LogWarning($"Notification text is not set on {gameObject.name}");
            return;
        }
        
        feedbackText.text = "";

        
        var headline = kickData.Result switch
        {
            KickResult.Goal => "GOAL!",
            KickResult.OutOfBounds => "OUT!",
            KickResult.Point => "BEHIND",
            KickResult.None => "NO SCORE!",
            KickResult.HitGoalPost => "POSTER!",
            KickResult.HitPointPost => "OUT ON THE FULL!",
            KickResult.BinGoal => "SWISH!",
            _ => ""
        };
        feedbackText.text = headline + BuildSubline(kickData);

        // Unscaled so the pop still snaps during goal slow motion.
        var isGoal = kickData.Result == KickResult.Goal;
        var rt = feedbackText.rectTransform;
        rt.DOKill();
        rt.localScale = Vector3.one * (isGoal ? 0.4f : 0.7f);
        rt.DOScale(Vector3.one, isGoal ? 0.45f : 0.3f).SetEase(Ease.OutBack, isGoal ? 2.5f : 1.7f).SetUpdate(true);
        StopAllCoroutines();
        StartCoroutine(DelayClearNotificationText(2f));
    }
    
    /// <summary>Second, smaller line under the headline, e.g. "38m - 3 IN A ROW".</summary>
    private static string BuildSubline(KickData kickData)
    {
        var parts = new System.Collections.Generic.List<string>(2);
        if (kickData.DistanceMetres > 0f && kickData.Result is KickResult.Goal or KickResult.Point or KickResult.HitGoalPost)
        {
            parts.Add($"{Mathf.RoundToInt(kickData.DistanceMetres)}m");
        }
        if (kickData.GoalStreak >= 2)
        {
            parts.Add($"{kickData.GoalStreak} IN A ROW");
        }
        return parts.Count == 0 ? "" : $"\n<size=45%>{string.Join(" - ", parts)}</size>";
    }

    private void ResetUI()
    {
        SetUIVisibility(true);
        feedbackText.text = "";
        scoreText.text = ScoreFormat.Afl(0, 0, 0);
    }
    
    IEnumerator DelayClearNotificationText(float delay)
    {
        yield return new WaitForSeconds(delay);
        feedbackText.text = "";
    }
}
