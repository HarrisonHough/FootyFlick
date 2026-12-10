using System.Collections;
using UnityEngine;

/// <summary>
/// In the Bin: kick the ball into a wheelie bin. Each bin moves you further back and to a new
/// angle, with more wind as you go. A miss costs a life and you retry from the same spot.
/// </summary>
public class InTheBinMode : GameModeBase
{
    [SerializeField] private ResultsPanel resultsPanel;
    [SerializeField] private BinScorePanel scorePanel;
    [SerializeField] private Transform bin;

    [Header("Bin")]
    [SerializeField] private Vector3 binPosition = new(0f, 0f, -2f);

    [Header("Difficulty")]
    [SerializeField] private int startingLives = 3;
    [SerializeField] private float startDistanceMetres = 15f;
    [SerializeField] private float distanceStepMetres = 2f;
    [SerializeField] private float maxDistanceMetres = 35f;
    [Tooltip("Degrees either side of straight on. Grows with each bin up to this.")]
    [SerializeField] private float maxAngle = 30f;
    [SerializeField] private float anglePerBin = 6f;
    [Tooltip("Bins before the wind starts.")]
    [SerializeField] private int calmBins = 2;
    [SerializeField] private float maxWind = 3.5f;
    [SerializeField] private float delayAfterKick = 1.2f;

    private PlayerScore playerScore;
    private int lives;
    private int binsMade;
    private float distanceMetres;
    private bool gameOver;

    public override void Initialize(GameManager gameManager)
    {
        base.Initialize(gameManager);
        playerScore = gameManager.GetPlayerScore();
        resultsPanel.Hide();
        resultsPanel.OnHomeButtonClicked += OnHomeButtonClicked;
        resultsPanel.OnRetryButtonClicked += OnRetryButtonClicked;
        Ball.OnKickComplete += OnKickResult;
        bin.SetPositionAndRotation(binPosition, Quaternion.identity);
        bin.gameObject.SetActive(true);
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
        lives = startingLives;
        binsMade = 0;
        gameOver = false;
        distanceMetres = startDistanceMetres;
        scorePanel.SetLives(lives, false);
        PlaceKicker();
        GameManager.SetGameState(GameStateEnum.GameKicking);
    }

    private void PlaceKicker()
    {
        var spread = Mathf.Min(maxAngle, binsMade * anglePerBin);
        var angle = Random.Range(-spread, spread);
        var direction = Quaternion.Euler(0f, angle, 0f) * Vector3.back;
        var position = binPosition + direction * (distanceMetres / KickData.MetresPerUnit);
        position.y = 0f;
        gameManager.MovePlayerToPosition(position, binPosition);
        // Open side towards the kicker, lid hinged away from them.
        bin.rotation = Quaternion.LookRotation(-direction);

        var wind = 0f;
        if (binsMade >= calmBins)
        {
            var strength = Mathf.Lerp(1f, maxWind, (binsMade - calmBins) / 8f);
            wind = Random.Range(-strength, strength);
        }
        WindControl.Instance.SetWindStrength(wind);
    }

    public override void OnKickResult(KickData kickData)
    {
        if (gameOver) return;
        // Only bins count here: a goal over the bin is still a miss, so it earns no score or coins.
        var counted = kickData;
        if (counted.Result != KickResult.BinGoal) counted.Result = KickResult.None;
        playerScore.AddKickData(counted);
        StopAllCoroutines();

        if (kickData.Result == KickResult.BinGoal)
        {
            binsMade++;
            distanceMetres = Mathf.Min(maxDistanceMetres, distanceMetres + distanceStepMetres);
            StartCoroutine(NextKick(true));
            return;
        }

        lives--;
        scorePanel.SetLives(lives, true);
        if (lives <= 0)
        {
            gameOver = true;
            StartCoroutine(DelayGameOver());
            return;
        }
        StartCoroutine(NextKick(false));
    }

    private IEnumerator NextKick(bool moveBack)
    {
        yield return new WaitForSeconds(delayAfterKick);
        if (gameOver) yield break;
        if (moveBack) PlaceKicker();
        GameManager.SetGameState(GameStateEnum.GameKicking);
    }

    private IEnumerator DelayGameOver()
    {
        yield return new WaitForSeconds(delayAfterKick);
        GameManager.SetGameState(GameStateEnum.GameOver);
        resultsPanel.Show(gameMode, playerScore.GetScoreData, "BINNED!");
    }

    public override void EndMode()
    {
        StopAllCoroutines();
        resultsPanel.Hide();
        resultsPanel.OnHomeButtonClicked -= OnHomeButtonClicked;
        resultsPanel.OnRetryButtonClicked -= OnRetryButtonClicked;
        Ball.OnKickComplete -= OnKickResult;
        if (WindControl.Instance != null) WindControl.Instance.SetWindStrength(0f);
        // Other modes expect the kicker facing the goals.
        gameManager.MovePlayerToRandomPosition();
    }

    private void OnDestroy()
    {
        Ball.OnKickComplete -= OnKickResult;
    }
}
