using DG.Tweening;
using TMPro;
using UnityEngine;

/// <summary>Shows the coin balance and animates when it changes.</summary>
public class CoinCounter : MonoBehaviour
{
    [SerializeField] private TMP_Text amountText;
    [SerializeField] private Transform punchTarget;

    private int shown;
    private Tween countTween;

    private void OnEnable()
    {
        shown = Coins.Balance;
        amountText.text = shown.ToString();
        Coins.OnBalanceChanged += OnBalanceChanged;
    }

    private void OnDisable()
    {
        Coins.OnBalanceChanged -= OnBalanceChanged;
        countTween?.Kill();
    }

    private void OnBalanceChanged(int balance)
    {
        countTween?.Kill();
        countTween = DOTween.To(() => shown, v => { shown = v; amountText.text = v.ToString(); }, balance, 0.5f)
            .SetEase(Ease.OutCubic).SetUpdate(true);
        var target = punchTarget != null ? punchTarget : transform;
        target.DOKill(true);
        target.DOPunchScale(Vector3.one * 0.15f, 0.3f, 6).SetUpdate(true);
    }
}
