using TMPro;
using UnityEngine;

public class PracticeGameOverPanel : GameOverPanelBase
{
    [SerializeField]
    private TMP_Text scoreText;
    [SerializeField]
    private TMP_Text accuracyText;
    
    public void UpdateText(PlayerScoreData scoreData)
    {
        scoreText.text = ScoreFormat.Afl(scoreData);
        accuracyText.text = scoreData.Accuracy.ToString("0") + "%";

        var score = scoreData.Score;
        var bestScore = GamePrefs.GetBestScore(GameModeEnum.Practice);
        if(score > bestScore)
        {
            bestScore = score;
            GamePrefs.SetBestScore(GameModeEnum.Practice, bestScore);
        }
    }
}
