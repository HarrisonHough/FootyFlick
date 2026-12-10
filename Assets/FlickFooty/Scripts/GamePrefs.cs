using UnityEngine;

public static class GamePrefs 
{
    private const string GOAL_OR_NOTHING_BEST_SCORE = "OnlySnags_BestScore";
    private const string GOAL_OR_NOTHING_TUTORIAL_COMPLETE = "OnlySnags_Tutorial_Complete";
    private const string TIME_ATTACK_BEST_SCORE = "TimeAttack_Tutorial_BestScore";
    private const string TIME_ATTACK_TUTORIAL_COMPLETE = "TimeAttack_Tutorial_Complete";
    private const string PRACTICE_TUTORIAL_COMPLETE = "Practice_Tutorial_Complete";
    private const string PRACTICE_BEST_SCORE = "Practice_BestScore";
    private const string IN_THE_BIN_BEST_SCORE = "InTheBin_BestScore";
    private const string IN_THE_BIN_TUTORIAL_COMPLETE = "InTheBin_Tutorial_Complete";
    private const string DAILY_TUTORIAL_COMPLETE = "Daily_Tutorial_Complete";
    
    public const string TUTORIAL_COMPLETE_PREFS = "TutorialComplete";
    public static int GetBestScore(GameModeEnum gameMode)
    {
        switch (gameMode)
        {
            case GameModeEnum.GoalOrNothing:
                return PlayerPrefs.GetInt(GOAL_OR_NOTHING_BEST_SCORE, 0);
            case GameModeEnum.TimeAttack:
                return PlayerPrefs.GetInt(TIME_ATTACK_BEST_SCORE, 0);
            case GameModeEnum.Practice:
                return PlayerPrefs.GetInt(PRACTICE_BEST_SCORE, 0);
            case GameModeEnum.InTheBin:
                return PlayerPrefs.GetInt(IN_THE_BIN_BEST_SCORE, 0);
            case GameModeEnum.DailyChallenge:
                return DailyChallenge.BestToday;
            default:
                return 0;
        }
    }
    
    public static void SetBestScore(GameModeEnum gameMode, int score)
    {
        switch (gameMode)
        {
            case GameModeEnum.GoalOrNothing:
                PlayerPrefs.SetInt(GOAL_OR_NOTHING_BEST_SCORE, score);
                break;
            case GameModeEnum.TimeAttack:
                PlayerPrefs.SetInt(TIME_ATTACK_BEST_SCORE, score);
                break;
            case GameModeEnum.Practice:
                PlayerPrefs.SetInt(PRACTICE_BEST_SCORE, score);
                break;
            case GameModeEnum.InTheBin:
                PlayerPrefs.SetInt(IN_THE_BIN_BEST_SCORE, score);
                break;
            case GameModeEnum.DailyChallenge:
                DailyChallenge.SetBestToday(score);
                break;
        }
        PlayerPrefs.Save();
    }
    
    public static bool GetTutorialComplete(GameModeEnum gameMode)
    {
        switch (gameMode)
        {
            case GameModeEnum.Practice:
                return PlayerPrefs.GetInt(PRACTICE_TUTORIAL_COMPLETE, 0) == 1;
            case GameModeEnum.GoalOrNothing:
                return PlayerPrefs.GetInt(GOAL_OR_NOTHING_TUTORIAL_COMPLETE, 0) == 1;
            case GameModeEnum.TimeAttack:
                return PlayerPrefs.GetInt(TIME_ATTACK_TUTORIAL_COMPLETE, 0) == 1;
            case GameModeEnum.InTheBin:
                return PlayerPrefs.GetInt(IN_THE_BIN_TUTORIAL_COMPLETE, 0) == 1;
            case GameModeEnum.DailyChallenge:
                return PlayerPrefs.GetInt(DAILY_TUTORIAL_COMPLETE, 0) == 1;
            default:
                Debug.LogError($"Game mode {gameMode} not found.");
                return false;
        }
    }

    public static void SetTutorialComplete(GameModeEnum gameMode)
    {
        
        switch (gameMode)
        {
            case GameModeEnum.Practice:
                PlayerPrefs.SetInt(PRACTICE_TUTORIAL_COMPLETE, 1);
                break;
            case GameModeEnum.GoalOrNothing:
                PlayerPrefs.SetInt(GOAL_OR_NOTHING_TUTORIAL_COMPLETE, 1);
                break;
            case GameModeEnum.TimeAttack:
                PlayerPrefs.SetInt(TIME_ATTACK_TUTORIAL_COMPLETE, 1);
                break;
            case GameModeEnum.InTheBin:
                PlayerPrefs.SetInt(IN_THE_BIN_TUTORIAL_COMPLETE, 1);
                break;
            case GameModeEnum.DailyChallenge:
                PlayerPrefs.SetInt(DAILY_TUTORIAL_COMPLETE, 1);
                break;
        }
        PlayerPrefs.Save();
    }
    
    public static bool IsGameModeUnlocked(GameModeEnum gameMode)
    {
        if (gameMode is GameModeEnum.Practice or GameModeEnum.InTheBin) return true;
        var progress = GetUnlockProgress(gameMode);
        return progress.Target > 0 && progress.Current >= progress.Target;
    }

    public struct UnlockProgress
    {
        public GameModeEnum RequiredMode;
        public int Current;
        public int Target;
        public float Normalized => Target <= 0 ? 0f : Mathf.Clamp01((float)Current / Target);
    }

    /// <summary>Best score in the prerequisite mode versus the score needed to unlock this mode.</summary>
    public static UnlockProgress GetUnlockProgress(GameModeEnum gameMode)
    {
        return gameMode switch
        {
            GameModeEnum.TimeAttack => new UnlockProgress
            {
                RequiredMode = GameModeEnum.Practice,
                Current = GetBestScore(GameModeEnum.Practice),
                Target = 100
            },
            GameModeEnum.GoalOrNothing => new UnlockProgress
            {
                RequiredMode = GameModeEnum.TimeAttack,
                Current = GetBestScore(GameModeEnum.TimeAttack),
                Target = 66
            },
            _ => new UnlockProgress { RequiredMode = gameMode, Current = 0, Target = 0 }
        };
    }
    
    public static bool GetBool(string key)
    {
        return PlayerPrefs.GetInt(key, 0) == 1;
    }
    
    public static void SetBool(string key, bool value)
    {
        PlayerPrefs.SetInt(key, value ? 1 : 0);
        PlayerPrefs.Save();
    }
}
