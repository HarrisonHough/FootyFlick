using System.Collections.Generic;
using DG.Tweening;
using Lofelt.NiceVibrations;
using TMPro;
using UnityEngine;

/// <summary>
/// End-of-game screen shared by every mode: score, best, stats, coins earned, newly unlocked modes,
/// and Kick Again / Home buttons (wired to GameOverPanelBase.Retry / Home).
/// </summary>
public class ResultsPanel : GameOverPanelBase
{
    [SerializeField] private RectTransform card;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private GameObject newBestBadge;
    [SerializeField] private TMP_Text bestText;
    [SerializeField] private TMP_Text accuracyText;
    [SerializeField] private TMP_Text longestText;
    [SerializeField] private TMP_Text streakText;
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private TMP_Text unlockText;
    [SerializeField] private RectTransform kickAgainButton;

    /// <summary>Show results, save the best score and award coins. A bonus (e.g. the daily streak) is added on top.</summary>
    public void Show(GameModeEnum mode, PlayerScoreData data, string title, int bonusCoins = 0, string bonusLine = null)
    {
        var lockedBefore = new List<GameModeEnum>();
        foreach (var m in GameModeInfo.UnlockableModes)
        {
            if (!GamePrefs.IsGameModeUnlocked(m)) lockedBefore.Add(m);
        }

        var previousBest = GamePrefs.GetBestScore(mode);
        var isNewBest = data.Score > 0 && data.Score > previousBest;
        if (isNewBest) GamePrefs.SetBestScore(mode, data.Score);

        var coins = CoinRewards.ForGame(data, isNewBest);
        coins += bonusCoins;
        Coins.Add(coins);

        var newlyUnlocked = new List<string>();
        foreach (var m in lockedBefore)
        {
            if (GamePrefs.IsGameModeUnlocked(m)) newlyUnlocked.Add(GameModeInfo.DisplayName(m));
        }

        gameObject.SetActive(true);
        titleText.text = title;
        scoreText.text = ScoreFormat.ForMode(mode, data);
        newBestBadge.SetActive(isNewBest);
        bestText.gameObject.SetActive(!isNewBest);
        bestText.text = $"BEST {Mathf.Max(previousBest, data.Score)}";
        accuracyText.text = data.KickCount > 0 ? $"{Mathf.RoundToInt(data.Accuracy)}%" : "-";
        longestText.text = data.LongestGoalMetres > 0 ? $"{Mathf.RoundToInt(data.LongestGoalMetres)}m" : "-";
        streakText.text = data.BestStreak > 0 ? $"x{data.BestStreak}" : "-";
        var extraLine = newlyUnlocked.Count > 0 ? $"UNLOCKED: {string.Join(", ", newlyUnlocked)}!" : bonusLine;
        unlockText.gameObject.SetActive(!string.IsNullOrEmpty(extraLine));
        unlockText.text = extraLine ?? "";

        Animate(coins, isNewBest, !string.IsNullOrEmpty(extraLine));
    }

    private void Animate(int coins, bool isNewBest, bool unlockedSomething)
    {
        // Everything uses unscaled time in case the game ended during slow motion.
        DOTween.Kill(this);
        canvasGroup.alpha = 0f;
        canvasGroup.DOFade(1f, 0.2f).SetUpdate(true).SetId(this);
        card.localScale = Vector3.one * 0.85f;
        card.DOScale(1f, 0.35f).SetEase(Ease.OutBack).SetUpdate(true).SetId(this);

        coinsText.text = "+0";
        var shown = 0;
        DOTween.To(() => shown, v => { shown = v; coinsText.text = $"+{v}"; }, coins, 0.8f)
            .SetDelay(0.35f).SetEase(Ease.OutCubic).SetUpdate(true).SetId(this);

        if (isNewBest)
        {
            var badge = newBestBadge.transform;
            badge.localScale = Vector3.zero;
            badge.DOScale(1f, 0.4f).SetDelay(0.3f).SetEase(Ease.OutBack, 3f).SetUpdate(true).SetId(this)
                .OnComplete(() => badge.DOScale(1.08f, 0.5f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine)
                    .SetUpdate(true).SetId(this));
        }

        if (unlockedSomething)
        {
            unlockText.transform.localScale = Vector3.zero;
            unlockText.transform.DOScale(1f, 0.4f).SetDelay(0.6f).SetEase(Ease.OutBack).SetUpdate(true).SetId(this);
        }

        kickAgainButton.localScale = Vector3.one;
        kickAgainButton.DOScale(1.05f, 0.6f).SetDelay(1f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine)
            .SetUpdate(true).SetId(this);

        if ((isNewBest || unlockedSomething) && KickFeedback.HapticsEnabled)
        {
            HapticPatterns.PlayPreset(HapticPatterns.PresetType.Success);
        }
    }

    public void Hide()
    {
        DOTween.Kill(this);
        gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        DOTween.Kill(this);
    }
}
