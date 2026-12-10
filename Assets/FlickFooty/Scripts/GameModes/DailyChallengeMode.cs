using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// Daily Challenge: 10 set kicks, the same for everyone today, getting longer, wider and windier.
/// Score is the AFL score. Finishing extends the daily streak and pays a bonus once a day.
/// </summary>
public class DailyChallengeMode : GameModeBase
{
    private struct Kick
    {
        public Vector3 Position;
        public float Wind;
    }

    [SerializeField] private ResultsPanel resultsPanel;
    [SerializeField] private TMP_Text kickCounterText;

    [Header("Kicks")]
    [SerializeField] private Vector3 goalCentre = new(0f, 0f, 2.5f);
    [SerializeField] private float firstDistanceMetres = 18f;
    [SerializeField] private float lastDistanceMetres = 42f;
    [SerializeField] private float firstMaxAngle = 10f;
    [SerializeField] private float lastMaxAngle = 40f;
    [SerializeField] private float lastMaxWind = 3.5f;
    [SerializeField] private float delayAfterKick = 1.2f;

    private PlayerScore playerScore;
    private Kick[] kicks;
    private int kickIndex;
    private bool finished;

    public override void Initialize(GameManager gameManager)
    {
        base.Initialize(gameManager);
        playerScore = gameManager.GetPlayerScore();
        resultsPanel.Hide();
        resultsPanel.OnHomeButtonClicked += OnHomeButtonClicked;
        resultsPanel.OnRetryButtonClicked += OnRetryButtonClicked;
        Ball.OnKickComplete += OnKickResult;
    }

    private void OnRetryButtonClicked()
    {
        GameManager.SetGameState(GameStateEnum.GameStarted);
        StartMode();
    }

    private void OnHomeButtonClicked()
    {
        resultsPanel.Hide();
        GameManager.SetGameState(GameStateEnum.Home);
    }

    public override void StartMode()
    {
        StopAllCoroutines();
        gameCanvasObject.SetActive(true);
        resultsPanel.Hide();
        kicks = BuildKicks(DailyChallenge.Seed);
        kickIndex = 0;
        finished = false;
        SetUpKick();
        GameManager.SetGameState(GameStateEnum.GameKicking);
    }

    private Kick[] BuildKicks(int seed)
    {
        var random = new System.Random(seed);
        float Range(float min, float max) => min + (float)random.NextDouble() * (max - min);

        var result = new Kick[DailyChallenge.KickCount];
        for (var i = 0; i < result.Length; i++)
        {
            var t = result.Length > 1 ? i / (float)(result.Length - 1) : 0f;
            var distance = Mathf.Lerp(firstDistanceMetres, lastDistanceMetres, t) + Range(-2f, 2f);
            var maxAngle = Mathf.Lerp(firstMaxAngle, lastMaxAngle, t);
            var angle = Range(-maxAngle, maxAngle);
            var direction = Quaternion.Euler(0f, angle, 0f) * Vector3.back;
            var position = goalCentre + direction * (distance / KickData.MetresPerUnit);
            position.y = 0f;
            // First two kicks are calm, then the wind builds.
            var windStrength = i < 2 ? 0f : Mathf.Lerp(0.8f, lastMaxWind, t);
            var wind = windStrength * (random.Next(2) == 0 ? -1f : 1f) * Range(0.7f, 1f);
            result[i] = new Kick { Position = position, Wind = wind };
        }
        return result;
    }

    private void SetUpKick()
    {
        var kick = kicks[kickIndex];
        gameManager.MovePlayerToPosition(kick.Position);
        WindControl.Instance.SetWindStrength(kick.Wind);
        kickCounterText.text = $"KICK {kickIndex + 1}/{kicks.Length}";
    }

    public override void OnKickResult(KickData kickData)
    {
        if (finished) return;
        playerScore.AddKickData(kickData);
        kickIndex++;
        StopAllCoroutines();
        if (kickIndex >= kicks.Length)
        {
            finished = true;
            StartCoroutine(DelayFinish());
            return;
        }
        StartCoroutine(DelayNextKick());
    }

    private IEnumerator DelayNextKick()
    {
        yield return new WaitForSeconds(delayAfterKick);
        if (finished) yield break;
        SetUpKick();
        GameManager.SetGameState(GameStateEnum.GameKicking);
    }

    private IEnumerator DelayFinish()
    {
        yield return new WaitForSeconds(delayAfterKick);
        GameManager.SetGameState(GameStateEnum.GameOver);
        var bonus = DailyChallenge.Complete();
        var streak = DailyChallenge.Streak;
        var bonusLine = bonus > 0
            ? $"{streak} DAY STREAK! +{bonus} BONUS"
            : "BONUS CLAIMED - BACK TOMORROW";
        resultsPanel.Show(gameMode, playerScore.GetScoreData, "DAILY DONE!", bonus, bonusLine);
    }

    public override void EndMode()
    {
        StopAllCoroutines();
        resultsPanel.Hide();
        resultsPanel.OnHomeButtonClicked -= OnHomeButtonClicked;
        resultsPanel.OnRetryButtonClicked -= OnRetryButtonClicked;
        Ball.OnKickComplete -= OnKickResult;
        if (WindControl.Instance != null) WindControl.Instance.SetWindStrength(0f);
    }

    private void OnDestroy()
    {
        Ball.OnKickComplete -= OnKickResult;
    }
}
