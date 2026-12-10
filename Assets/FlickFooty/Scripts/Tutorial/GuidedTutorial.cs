using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// First-run tutorial: three guided kicks (straight, into wind, long), each from a set spot.
/// Misses get a hint based on how the kick went; after a few misses the player moves on anyway.
/// </summary>
public class GuidedTutorial : MonoBehaviour
{
    [System.Serializable]
    private class Step
    {
        public string instruction;
        public Vector3 kickPosition;
        public float wind;
        public bool showSwipeHint;
        public bool showWind;
        public bool showScoringLabels;
    }

    [SerializeField] private BallLauncher ballLauncher;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private WindControl windControl;

    [Header("UI")]
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private Image[] progressPips;
    [SerializeField] private TMP_Text instructionText;
    [SerializeField] private TMP_Text hintText;
    [SerializeField] private GameObject swipeHint;
    [SerializeField] private GameObject windWidget;
    [SerializeField] private GameObject scoringLabels;
    [SerializeField] private GameObject finishPanel;
    [Tooltip("Hidden when the finish panel shows (progress pill, pips, skip).")]
    [SerializeField] private GameObject[] hideOnFinish;
    [SerializeField] private Color pipDone = new(0.13f, 0.8f, 0.4f);
    [SerializeField] private Color pipCurrent = Color.white;
    [SerializeField] private Color pipTodo = new(1f, 1f, 1f, 0.3f);

    [Header("Flow")]
    [SerializeField] private int missesBeforeMovingOn = 3;
    [SerializeField] private float delayAfterKick = 1.2f;

    [SerializeField]
    private Step[] steps =
    {
        new() { instruction = "SWIPE UP TO KICK A GOAL", kickPosition = new Vector3(0f, 0f, -10.66f), showSwipeHint = true, showScoringLabels = true },
        new() { instruction = "AIM INTO THE WIND", kickPosition = new Vector3(0f, 0f, -12f), wind = 3f, showWind = true },
        new() { instruction = "LONGER SWIPE = MORE POWER", kickPosition = new Vector3(-5f, 0f, -15f), wind = -1.5f, showWind = true },
    };

    private int stepIndex;
    private int misses;
    private bool waitingForKick;
    private KickData lastKick;
    private bool kickLanded;

    private void Start()
    {
        Ball.OnKickComplete += OnKickComplete;
        BallLauncher.OnBallLaunched += OnBallLaunched;
        finishPanel.SetActive(false);
        hintText.text = "";
        StartCoroutine(Run());
    }

    private void OnDestroy()
    {
        Ball.OnKickComplete -= OnKickComplete;
        BallLauncher.OnBallLaunched -= OnBallLaunched;
    }

    private IEnumerator Run()
    {
        // Let WindControl and the launcher finish their own Start first.
        yield return null;
        for (stepIndex = 0; stepIndex < steps.Length; stepIndex++)
        {
            var step = steps[stepIndex];
            misses = 0;
            ShowStep(step);

            while (true)
            {
                ballLauncher.KickReady();
                kickLanded = false;
                waitingForKick = true;
                yield return new WaitUntil(() => kickLanded);
                waitingForKick = false;

                if (lastKick.Result == KickResult.Goal)
                {
                    SetHint(stepIndex == steps.Length - 1 ? "WHAT A KICK!" : "GOAL! NICE ONE", Good);
                    AudioController.Instance.PlaySFX(AudioId.Score);
                    yield return new WaitForSecondsRealtime(delayAfterKick);
                    break;
                }

                misses++;
                AudioController.Instance.PlaySFX(AudioId.Fail);
                if (misses >= missesBeforeMovingOn)
                {
                    SetHint("CLOSE ENOUGH - LET'S MOVE ON", Good);
                    yield return new WaitForSecondsRealtime(delayAfterKick);
                    break;
                }

                SetHint(HintFor(lastKick, step), Bad);
                yield return new WaitForSeconds(delayAfterKick);
            }
        }

        Finish();
    }

    private void ShowStep(Step step)
    {
        playerController.MoveToPosition(step.kickPosition);
        windControl.SetWindStrength(step.wind);
        swipeHint.SetActive(step.showSwipeHint);
        windWidget.SetActive(step.showWind);
        scoringLabels.SetActive(step.showScoringLabels);

        progressText.text = $"KICK {stepIndex + 1} OF {steps.Length}";
        for (var i = 0; i < progressPips.Length; i++)
        {
            progressPips[i].color = i < stepIndex ? pipDone : i == stepIndex ? pipCurrent : pipTodo;
            progressPips[i].transform.localScale = Vector3.one * (i == stepIndex ? 1.25f : 1f);
        }

        instructionText.text = step.instruction;
        instructionText.transform.DOKill(true);
        instructionText.transform.localScale = Vector3.one * 0.6f;
        instructionText.transform.DOScale(1f, 0.35f).SetEase(Ease.OutBack).SetUpdate(true);
        hintText.text = "";
    }

    private string HintFor(KickData kick, Step step)
    {
        switch (kick.Result)
        {
            case KickResult.Point:
                return "THAT'S A BEHIND (1 POINT)\nAIM BETWEEN THE TALL POSTS";
            case KickResult.HitGoalPost:
                return "OFF THE POST! SO CLOSE";
            case KickResult.OutOfBounds:
            case KickResult.HitPointPost:
                return Mathf.Abs(step.wind) > 0.5f
                    ? "THE WIND PUSHED IT WIDE\nAIM A BIT AGAINST THE ARROW"
                    : "TOO WIDE - SWIPE STRAIGHT AT THE POSTS";
            default:
                return "FELL SHORT - SWIPE LONGER FOR MORE POWER";
        }
    }

    private static readonly Color Good = new(0.55f, 1f, 0.6f);
    private static readonly Color Bad = new(1f, 0.85f, 0.4f);

    private void SetHint(string text, Color color)
    {
        hintText.text = text;
        hintText.color = color;
        hintText.transform.DOKill(true);
        hintText.transform.localScale = Vector3.one;
        hintText.transform.DOPunchScale(Vector3.one * 0.15f, 0.3f, 6).SetUpdate(true);
    }

    private void OnBallLaunched()
    {
        // The hand hint has done its job once they've swiped.
        swipeHint.SetActive(false);
        hintText.text = "";
    }

    private void OnKickComplete(KickData kick)
    {
        if (!waitingForKick) return;
        lastKick = kick;
        kickLanded = true;
    }

    private void Finish()
    {
        windControl.SetWindStrength(0f);
        windWidget.SetActive(false);
        scoringLabels.SetActive(false);
        instructionText.text = "";
        hintText.text = "";
        progressText.text = "";
        foreach (var go in hideOnFinish) go.SetActive(false);
        finishPanel.SetActive(true);
        finishPanel.transform.localScale = Vector3.one * 0.8f;
        finishPanel.transform.DOScale(1f, 0.35f).SetEase(Ease.OutBack).SetUpdate(true);
    }

    /// <summary>Wired to the Let's Go and Skip buttons.</summary>
    public void GoToGameScene()
    {
        GamePrefs.SetBool(GamePrefs.TUTORIAL_COMPLETE_PREFS, true);
        StopAllCoroutines();
        DOTween.KillAll();
        Time.timeScale = 1f;
        SceneManager.LoadScene(2);
    }
}
