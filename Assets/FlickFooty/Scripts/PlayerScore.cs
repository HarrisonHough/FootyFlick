using System;
using UnityEngine;

public struct PlayerScoreData
{
    public int Score;
    public int KickCount;
    public float Accuracy;
    public int GoalCount;
    public int PointCount;
    public int OutOfBoundsCount;
    public int HitGoalPostCount;
    public int HitPointPostCount;
    public int BinGoalCount;
    public int DropPuntKickCount;
    public int BananaKickCount;
    /// <summary>Longest goal this game, in metres.</summary>
    public float LongestGoalMetres;
    /// <summary>Most goals in a row this game.</summary>
    public int BestStreak;
}

public class PlayerScore : MonoBehaviour
{
    private PlayerScoreData playerScoreData;
    
    public static Action<PlayerScoreData> OnScoreUpdated;
    
    private void Start()
    {
        playerScoreData = new PlayerScoreData();
        GameManager.OnGameStateChanged += OnGameStateChanged;
    }

    private void OnGameStateChanged(GameStateEnum gameState)
    {
        if (gameState == GameStateEnum.GameStarted)
        {
            ResetScore();
        }
    }

    private void OnDestroy()
    {
        GameManager.OnGameStateChanged -= OnGameStateChanged;
    }
    
    public void AddKickData(KickData kickData)
    {
        playerScoreData.KickCount++;
        switch (kickData.Result)
        {
            case KickResult.Goal:
                playerScoreData.GoalCount++;
                playerScoreData.LongestGoalMetres = Mathf.Max(playerScoreData.LongestGoalMetres, kickData.DistanceMetres);
                playerScoreData.BestStreak = Mathf.Max(playerScoreData.BestStreak, kickData.GoalStreak);
                AddToScore(6);
                AudioController.Instance.PlaySFX(AudioId.Score);
                break;
            case KickResult.Point:
                playerScoreData.PointCount++;
                AudioController.Instance.PlaySFX(AudioId.Score);
                AddToScore(1);
                break;
            case KickResult.OutOfBounds:
                playerScoreData.OutOfBoundsCount++;
                AudioController.Instance.PlaySFX(AudioId.OutOfBounds);
                break;
            case KickResult.HitGoalPost:
                playerScoreData.HitGoalPostCount++;
                AudioController.Instance.PlaySFX( AudioId.BallHitGoalPost);
                break;
            case KickResult.HitPointPost:
                playerScoreData.HitPointPostCount++;
                AudioController.Instance.PlaySFX( AudioId.BallHitGoalPost);
                break;
            case KickResult.BinGoal:
                playerScoreData.BinGoalCount++;
                playerScoreData.LongestGoalMetres = Mathf.Max(playerScoreData.LongestGoalMetres, kickData.DistanceMetres);
                playerScoreData.BestStreak = Mathf.Max(playerScoreData.BestStreak, kickData.GoalStreak);
                AudioController.Instance.PlaySFX(AudioId.Score);
                AddToScore(1);
                break;
            case KickResult.None:
                AudioController.Instance.PlaySFX(AudioId.OutOfBounds);
                break;
        }
        playerScoreData.Accuracy = (float)(playerScoreData.GoalCount + playerScoreData.BinGoalCount) / playerScoreData.KickCount * 100f;

        switch (kickData.Style)
        {
            case KickStyle.DropPunt:
                playerScoreData.DropPuntKickCount++;
                break;
            case KickStyle.SnapLeft:case KickStyle.SnapRight:
                playerScoreData.BananaKickCount++;
                break;
            default:
                break;
        }
    }

    public PlayerScoreData GetScoreData
    {
        get => playerScoreData;
        set => playerScoreData = value;
    }

    public void AddToScore(int score)
    {
        playerScoreData.Score += score;
        OnScoreUpdated?.Invoke(GetScoreData);
    }

    public void ResetScore()
    {
        GetScoreData = new PlayerScoreData();
        Ball.ResetGoalStreak();
        OnScoreUpdated?.Invoke(GetScoreData);
    }
}
