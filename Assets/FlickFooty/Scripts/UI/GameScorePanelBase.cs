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
        scoreText.text = FormatScore(default);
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

    /// <summary>How the HUD shows the running score. AFL format unless a mode overrides it.</summary>
    protected virtual string FormatScore(PlayerScoreData data) => ScoreFormat.Afl(data);

    protected virtual void OnScoreUpdated(PlayerScoreData playerScoreData)
    {
        if (playerScoreData.Score == 0)
        {
            scoreText.text = FormatScore(playerScoreData);
            return;
        }
        // Unscaled so the score ticks over on time even during goal slow motion.
        var rt = scoreText.rectTransform;
        rt.DOKill(true);
        rt.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.3f).SetUpdate(true).OnComplete(() =>
        {
            scoreText.text = FormatScore(playerScoreData);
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
        
        var headline = Headline(kickData);
        feedbackText.text = headline + BuildSubline(kickData);

        // Unscaled so the pop still snaps during goal slow motion.
        PopFeedback(kickData);
        StopAllCoroutines();
        StartCoroutine(DelayClearNotificationText(2f));
    }

    /// <summary>Big banner text for a kick result. Modes can override it.</summary>
    protected virtual string Headline(KickData kickData)
    {
        return kickData.Result switch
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
    }

    private void PopFeedback(KickData kickData)
    {
        var isGoal = kickData.Result is KickResult.Goal or KickResult.BinGoal;
        var rt = feedbackText.rectTransform;
        rt.DOKill();
        rt.localScale = Vector3.one * (isGoal ? 0.4f : 0.7f);
        rt.DOScale(Vector3.one, isGoal ? 0.45f : 0.3f).SetEase(Ease.OutBack, isGoal ? 2.5f : 1.7f).SetUpdate(true);
    }
    
    /// <summary>Second, smaller line under the headline, e.g. "38m - 3 IN A ROW".</summary>
    private static string BuildSubline(KickData kickData)
    {
        var parts = new System.Collections.Generic.List<string>(2);
        if (kickData.DistanceMetres > 0f && kickData.Result is KickResult.Goal or KickResult.Point or KickResult.HitGoalPost or KickResult.BinGoal)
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
        scoreText.text = FormatScore(default);
    }
    
    IEnumerator DelayClearNotificationText(float delay)
    {
        yield return new WaitForSeconds(delay);
        feedbackText.text = "";
    }
}
