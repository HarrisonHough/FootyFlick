using System.Collections;
using UnityEngine;

public class PracticeGameMode : GameModeBase
{
    [SerializeField]
    private ResultsPanel resultsPanel;
    private PlayerScore playerScore;
    
    public override void Initialize(GameManager gameManager)
    {        
        base.Initialize(gameManager);
        playerScore = this.gameManager.GetPlayerScore();
        Ball.OnKickComplete += OnKickResult;
        resultsPanel.OnHomeButtonClicked += OnHomeButtonClicked;
        resultsPanel.OnRetryButtonClicked += OnRetryButtonClicked;
        WindControl.Instance.RandomizeWindStrength();
    }

    private void OnRetryButtonClicked()
    {
        resultsPanel.Hide();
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
    }

    public override void OnKickResult(KickData kickData)
    {
        playerScore.AddKickData(kickData);
        StartCoroutine(StartNextKick(1f));
    }

    private IEnumerator StartNextKick(float delay)
    {
        yield return new WaitForSeconds(delay);
        gameManager.MovePlayerToRandomPosition();
        WindControl.Instance.RandomizeWindStrength();
        GameManager.SetGameState(GameStateEnum.GameKicking);
    }

    public override void EndMode()
    {
        Ball.OnKickComplete -= OnKickResult;
        resultsPanel.OnHomeButtonClicked -= OnHomeButtonClicked;
        resultsPanel.OnRetryButtonClicked -= OnRetryButtonClicked;
    }
    
    public void GameOver()
    {
        StopAllCoroutines();
        GameManager.SetGameState(GameStateEnum.GameOver);
        resultsPanel.Show(gameMode, playerScore.GetScoreData, "SESSION OVER");
    }
}
