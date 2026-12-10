using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Home screen banner for the Daily Challenge: streak, today's bonus, or time until the next one.</summary>
public class DailyBanner : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text detailText;
    [SerializeField] private RectTransform pulse;

    private float nextRefresh;

    private void Awake()
    {
        button.onClick.AddListener(OnClicked);
    }

    private void OnEnable()
    {
        Refresh();
    }

    private void OnDisable()
    {
        if (pulse != null) pulse.DOKill();
    }

    private void Update()
    {
        // Keeps the countdown ticking and flips to "ready" at midnight.
        if (Time.unscaledTime < nextRefresh) return;
        Refresh();
    }

    private void Refresh()
    {
        nextRefresh = Time.unscaledTime + 1f;
        var streak = DailyChallenge.Streak;
        var done = DailyChallenge.DoneToday;
        var streakText = streak > 0 ? $"{streak} DAY STREAK" : "START A STREAK";

        if (done)
        {
            var wait = DailyChallenge.TimeUntilNext;
            titleText.text = "DAILY DONE!";
            detailText.text = $"{streakText} - NEXT IN {(int)wait.TotalHours}H {wait.Minutes:00}M";
        }
        else
        {
            titleText.text = "DAILY CHALLENGE";
            detailText.text = $"{streakText} - +{DailyChallenge.TodaysReward} COINS";
        }

        if (pulse == null) return;
        var pulsing = DOTween.IsTweening(pulse);
        if (!done && !pulsing)
        {
            pulse.localScale = Vector3.one;
            pulse.DOScale(1.04f, 0.7f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
        }
        else if (done && pulsing)
        {
            pulse.DOKill();
            pulse.localScale = Vector3.one;
        }
    }

    private void OnClicked()
    {
        gameManager.SetGameMode(GameModeEnum.DailyChallenge);
        gameManager.StartGame();
    }
}
