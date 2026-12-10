using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Home screen: pick a mode from the cards, then press Play. Replaces the old
/// "mode button -> carousel -> select -> tap to play" flow.
/// </summary>
public class HomeModeSelector : MonoBehaviour
{
    private const string SELECTED_MODE_PREF = "Home_SelectedMode";

    [SerializeField] private GameManager gameManager;
    [SerializeField] private ModeCard[] cards;
    [SerializeField] private Button playButton;
    [SerializeField] private RectTransform playButtonPulse;

    private ModeCard selected;

    private void Awake()
    {
        foreach (var card in cards) card.Clicked += OnCardClicked;
        if (playButton != null) playButton.onClick.AddListener(OnPlayClicked);
    }

    private void OnDestroy()
    {
        foreach (var card in cards) if (card != null) card.Clicked -= OnCardClicked;
    }

    private void OnEnable()
    {
        RefreshCards();
        if (playButtonPulse != null)
        {
            playButtonPulse.DOKill();
            playButtonPulse.localScale = Vector3.one;
            playButtonPulse.DOScale(1.05f, 0.6f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
        }
    }

    private void OnDisable()
    {
        if (playButtonPulse != null) playButtonPulse.DOKill();
    }

    private void RefreshCards()
    {
        foreach (var card in cards) card.Refresh();

        var savedMode = (GameModeEnum)PlayerPrefs.GetInt(SELECTED_MODE_PREF, (int)GameModeEnum.Practice);
        ModeCard toSelect = null;
        foreach (var card in cards)
        {
            if (card.GameMode == savedMode && card.IsUnlocked) toSelect = card;
        }
        if (toSelect == null) toSelect = cards.Length > 0 ? cards[0] : null;
        Select(toSelect, false);
    }

    private void OnCardClicked(ModeCard card)
    {
        if (!card.IsUnlocked)
        {
            card.PlayLockedFeedback();
            if (AudioController.Instance != null) AudioController.Instance.PlaySFX(AudioId.Fail);
            return;
        }
        Select(card, true);
    }

    private void Select(ModeCard card, bool animate)
    {
        selected = card;
        foreach (var c in cards) c.SetSelected(c == card, animate);
        if (card == null) return;
        PlayerPrefs.SetInt(SELECTED_MODE_PREF, (int)card.GameMode);
    }

    private void OnPlayClicked()
    {
        if (selected == null || !selected.IsUnlocked) return;
        gameManager.SetGameMode(selected.GameMode);
        gameManager.StartGame();
    }
}
