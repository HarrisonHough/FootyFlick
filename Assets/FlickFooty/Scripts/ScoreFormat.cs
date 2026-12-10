public static class ScoreFormat
{
    /// <summary>AFL scoreboard format, e.g. "10.7 (67)".</summary>
    public static string Afl(PlayerScoreData data)
    {
        return Afl(data.GoalCount, data.PointCount, data.Score);
    }

    public static string Afl(int goals, int behinds, int total)
    {
        return $"{goals}.{behinds} ({total})";
    }

    /// <summary>The score as the given mode shows it: AFL format, or a bin count for In the Bin.</summary>
    public static string ForMode(GameModeEnum mode, PlayerScoreData data)
    {
        return mode == GameModeEnum.InTheBin ? Bins(data.BinGoalCount) : Afl(data);
    }

    public static string Bins(int count)
    {
        return count == 1 ? "1 BIN" : $"{count} BINS";
    }
}
