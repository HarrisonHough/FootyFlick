using UnityEngine;

public struct KickData
{
    /// <summary>World units to metres. Goal posts are 3.2 units apart; real AFL goal posts are 6.4m apart.</summary>
    public const float MetresPerUnit = 2f;

    public KickResult Result;
    public KickStyle Style;
    public Vector3 CollisionPoint;
    /// <summary>Where the ball was kicked from.</summary>
    public Vector3 LaunchPosition;
    /// <summary>Ground distance from the kick to where it scored or hit a post, in metres. 0 if it didn't reach the goals.</summary>
    public float DistanceMetres;
    /// <summary>Consecutive goals including this kick (0 if this kick wasn't a goal).</summary>
    public int GoalStreak;
}
