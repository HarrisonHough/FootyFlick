using System;
using UnityEngine;

/// <summary>
/// The daily challenge: the same 10 kicks for everyone each day (seeded by the date), and a streak
/// for finishing it on consecutive days. The first finish each day pays a streak bonus.
/// </summary>
public static class DailyChallenge
{
    private const string LAST_DAY_PREF = "Daily_LastDay";
    private const string STREAK_PREF = "Daily_Streak";
    private const string LONGEST_STREAK_PREF = "Daily_LongestStreak";
    private const string BEST_PREF = "Daily_BestScore";
    private const string BEST_DAY_PREF = "Daily_BestDay";

    public const int KickCount = 10;
    private const int BaseReward = 25;
    private const int RewardPerStreakDay = 5;
    private const int MaxReward = 75;

    private static readonly DateTime Epoch = new(2024, 1, 1);

    /// <summary>Local calendar day, so the challenge resets at the player's midnight.</summary>
    public static int Today => (int)(DateTime.Now.Date - Epoch).TotalDays;

    public static int Seed => Today * 7919 + 17;

    public static bool DoneToday => PlayerPrefs.GetInt(LAST_DAY_PREF, int.MinValue) == Today;

    /// <summary>Current streak; 0 once a day has been missed.</summary>
    public static int Streak
    {
        get
        {
            var last = PlayerPrefs.GetInt(LAST_DAY_PREF, int.MinValue);
            return last >= Today - 1 ? PlayerPrefs.GetInt(STREAK_PREF, 0) : 0;
        }
    }

    public static int LongestStreak => PlayerPrefs.GetInt(LONGEST_STREAK_PREF, 0);

    public static int RewardFor(int streak) =>
        Mathf.Min(BaseReward + RewardPerStreakDay * Mathf.Max(0, streak - 1), MaxReward);

    /// <summary>Bonus for finishing today, or 0 if already claimed.</summary>
    public static int TodaysReward => DoneToday ? 0 : RewardFor(Streak + 1);

    public static TimeSpan TimeUntilNext => DateTime.Now.Date.AddDays(1) - DateTime.Now;

    /// <summary>Record today's finish. Returns the streak bonus, or 0 if today was already done.</summary>
    public static int Complete()
    {
        if (DoneToday) return 0;
        var streak = Streak + 1;
        PlayerPrefs.SetInt(STREAK_PREF, streak);
        PlayerPrefs.SetInt(LAST_DAY_PREF, Today);
        if (streak > LongestStreak) PlayerPrefs.SetInt(LONGEST_STREAK_PREF, streak);
        PlayerPrefs.Save();
        return RewardFor(streak);
    }

    /// <summary>Best score today; resets each day.</summary>
    public static int BestToday =>
        PlayerPrefs.GetInt(BEST_DAY_PREF, int.MinValue) == Today ? PlayerPrefs.GetInt(BEST_PREF, 0) : 0;

    public static void SetBestToday(int score)
    {
        PlayerPrefs.SetInt(BEST_PREF, score);
        PlayerPrefs.SetInt(BEST_DAY_PREF, Today);
        PlayerPrefs.Save();
    }
}
