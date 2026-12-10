using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class GameModePanel : CarouselElement
{
    [SerializeField] private GameModeEnum gameMode;
    [SerializeField]
    private GameObject unlockedPanel;
    [SerializeField]
    private GameObject lockedPanel;
    [Tooltip("Optional: shows e.g. \"67 / 100\" while the mode is locked.")]
    [SerializeField]
    private TMP_Text unlockProgressText;
    [Tooltip("Optional: a Filled image used as a progress bar while the mode is locked.")]
    [SerializeField]
    private Image unlockProgressFill;
    public UnityEvent<GameModeEnum> OnGameModeSelected;

    private void OnEnable()
    {
        var unlocked = GamePrefs.IsGameModeUnlocked(gameMode);
        unlockedPanel.SetActive(unlocked);
        lockedPanel.SetActive(!unlocked);
        if (!unlocked) UpdateUnlockProgress();
    }

    private void UpdateUnlockProgress()
    {
        var progress = GamePrefs.GetUnlockProgress(gameMode);
        if (unlockProgressText != null)
        {
            unlockProgressText.text = $"{Mathf.Min(progress.Current, progress.Target)} / {progress.Target}";
        }
        if (unlockProgressFill != null)
        {
            unlockProgressFill.fillAmount = progress.Normalized;
        }
    }

    public void SelectGameMode()
    {
        OnGameModeSelected?.Invoke(gameMode);
    }
}
