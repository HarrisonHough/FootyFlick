using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// A game mode card on the home screen: shows the mode name, best score or unlock progress,
/// and highlights when selected.
/// </summary>
public class ModeCard : MonoBehaviour
{
    [SerializeField] private GameModeEnum gameMode;
    [SerializeField] private string displayName = "PRACTICE";
    [SerializeField] private string lockedHint = "";
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text detailText;
    [SerializeField] private Image progressFill;
    [SerializeField] private GameObject progressBar;
    [SerializeField] private GameObject lockIcon;
    [SerializeField] private Graphic selectionOutline;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float selectedScale = 1.06f;

    public GameModeEnum GameMode => gameMode;
    public bool IsUnlocked { get; private set; }
    public event Action<ModeCard> Clicked;

    private void Awake()
    {
        if (button != null) button.onClick.AddListener(() => Clicked?.Invoke(this));
    }

    public void Refresh()
    {
        IsUnlocked = GamePrefs.IsGameModeUnlocked(gameMode);
        if (titleText != null) titleText.text = displayName;
        if (lockIcon != null) lockIcon.SetActive(!IsUnlocked);
        if (progressBar != null) progressBar.SetActive(!IsUnlocked);
        if (canvasGroup != null) canvasGroup.alpha = IsUnlocked ? 1f : 0.85f;

        if (IsUnlocked)
        {
            var best = GamePrefs.GetBestScore(gameMode);
            if (detailText != null) detailText.text = best > 0 ? $"BEST {best}" : "NEW";
        }
        else
        {
            var progress = GamePrefs.GetUnlockProgress(gameMode);
            if (detailText != null)
            {
                var current = Mathf.Min(progress.Current, progress.Target);
                detailText.text = string.IsNullOrEmpty(lockedHint)
                    ? $"{current} / {progress.Target}"
                    : $"{lockedHint}\n{current} / {progress.Target}";
            }
            if (progressFill != null) progressFill.fillAmount = progress.Normalized;
        }
    }

    public void SetSelected(bool selected, bool animate = true)
    {
        if (selectionOutline != null) selectionOutline.enabled = selected;
        var target = Vector3.one * (selected ? selectedScale : 1f);
        transform.DOKill();
        if (animate) transform.DOScale(target, 0.15f).SetEase(Ease.OutBack);
        else transform.localScale = target;
    }

    /// <summary>Little shake when a locked card is tapped.</summary>
    public void PlayLockedFeedback()
    {
        transform.DOKill(true);
        transform.DOPunchRotation(new Vector3(0, 0, 6f), 0.3f, 12);
    }
}
