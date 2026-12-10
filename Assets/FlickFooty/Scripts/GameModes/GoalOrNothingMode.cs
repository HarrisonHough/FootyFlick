using System.Collections;
using UnityEngine;

public class GoalOrNothingMode : GameModeBase
{
    [SerializeField]
    private ResultsPanel resultsPanel;
    [SerializeField]
    private GameScorePanelBase gameScorePanel;
    
    private bool gameOver = false;
    private PlayerScore playerScore;
    
    public override void Initialize(GameManager gameManager)
    {
        base.Initialize(gameManager);
        playerScore = gameManager.GetPlayerScore();
        resultsPanel.Hide();
        resultsPanel.OnHomeButtonClicked += OnHomeButtonClicked;
        resultsPanel.OnRetryButtonClicked += OnRetryButtonClicked;
        Ball.OnKickComplete += OnKickResult;
        WindControl.Instance.RandomizeWindStrength();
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
        gameCanvasObject.SetActive(true);
        GameManager.SetGameState(GameStateEnum.GameKicking);
        resultsPanel.Hide();
        gameOver = false;
        gameCanvasObject.SetActive(true);
    }

    public override void OnKickResult(KickData kickData)
    {
        playerScore.AddKickData(kickData);
        if (kickData.Result != KickResult.Goal)
        {
            gameOver = true;
            StopAllCoroutines();
            StartCoroutine( DelayGameOver(1f));
            return;
        }
        StopAllCoroutines();
        StartCoroutine(DelayMovePlayer (1f));
    }

    public override void EndMode()
    {
        resultsPanel.Hide();
        resultsPanel.OnHomeButtonClicked -= OnHomeButtonClicked;
        resultsPanel.OnRetryButtonClicked -= OnRetryButtonClicked;
        Ball.OnKickComplete -= OnKickResult;
    }
    
    private IEnumerator DelayMovePlayer(float delay)
    {
        yield return new WaitForSeconds(delay);
        gameManager.MovePlayerToRandomPosition();
        WindControl.Instance.RandomizeWindStrength();
        GameManager.SetGameState(GameStateEnum.GameKicking);
    }
    
    private IEnumerator DelayGameOver(float delay)
    {
        yield return new WaitForSeconds(delay);
        GameManager.SetGameState(GameStateEnum.GameOver);
        resultsPanel.Show(gameMode, playerScore.GetScoreData, "MISSED IT!");
    }
    
    private void OnDestroy()
    {
        Ball.OnKickComplete -= OnKickResult;
    }
}
