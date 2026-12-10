public static class GameModeInfo
{
    public static string DisplayName(GameModeEnum mode) => mode switch
    {
        GameModeEnum.Practice => "PRACTICE",
        GameModeEnum.TimeAttack => "MINUTE TO WIN IT",
        GameModeEnum.GoalOrNothing => "ONLY SNAGS",
        GameModeEnum.RoundTheWorld => "ROUND THE WORLD",
        GameModeEnum.InTheBin => "IN THE BIN",
        GameModeEnum.DailyChallenge => "DAILY CHALLENGE",
        _ => mode.ToString().ToUpperInvariant()
    };

    public static readonly GameModeEnum[] UnlockableModes =
    {
        GameModeEnum.TimeAttack,
        GameModeEnum.GoalOrNothing,
    };
}
