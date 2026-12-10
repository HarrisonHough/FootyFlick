using System;
using UnityEngine;

/// <summary>The player's coin balance, saved locally.</summary>
public static class Coins
{
    private const string BALANCE_PREF = "Coins_Balance";

    public static event Action<int> OnBalanceChanged;

    public static int Balance => PlayerPrefs.GetInt(BALANCE_PREF, 0);

    public static void Add(int amount)
    {
        if (amount <= 0) return;
        PlayerPrefs.SetInt(BALANCE_PREF, Balance + amount);
        PlayerPrefs.Save();
        OnBalanceChanged?.Invoke(Balance);
    }

    public static bool TrySpend(int amount)
    {
        if (amount < 0 || Balance < amount) return false;
        PlayerPrefs.SetInt(BALANCE_PREF, Balance - amount);
        PlayerPrefs.Save();
        OnBalanceChanged?.Invoke(Balance);
        return true;
    }
}

/// <summary>How many coins a finished game is worth. Tune the numbers here.</summary>
public static class CoinRewards
{
    public const int PerGoal = 5;
    public const int PerBehind = 1;
    public const int PerStreakGoal = 2;      // for each goal in the best streak, once it reaches MinStreak
    public const int MinStreak = 3;
    public const int LongGoalBonus = 10;
    public const float LongGoalMetres = 35f;
    public const int NewBestBonus = 20;

    public static int ForGame(PlayerScoreData data, bool isNewBest)
    {
        var coins = (data.GoalCount + data.BinGoalCount) * PerGoal + data.PointCount * PerBehind;
        if (data.BestStreak >= MinStreak) coins += data.BestStreak * PerStreakGoal;
        if (data.LongestGoalMetres >= LongGoalMetres) coins += LongGoalBonus;
        if (isNewBest) coins += NewBestBonus;
        return coins;
    }
}
