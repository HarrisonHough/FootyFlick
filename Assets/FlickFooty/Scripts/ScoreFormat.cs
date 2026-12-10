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
}
