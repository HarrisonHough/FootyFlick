using System.Collections.Generic;
using DG.Tweening;
using Lofelt.NiceVibrations;
using UnityEngine;

/// <summary>Ball skin shop: tap a ball to buy it with coins, or to equip one you own.</summary>
public class ShopPanel : MonoBehaviour
{
    [SerializeField] private BallSkinCatalog catalog;
    [SerializeField] private ShopItem itemTemplate;
    [SerializeField] private Transform grid;
    [SerializeField] private RectTransform card;
    [SerializeField] private GameObject homePanel;

    private readonly List<ShopItem> items = new();

    private void Awake()
    {
        itemTemplate.gameObject.SetActive(false);
        foreach (var skin in catalog.skins)
        {
            if (skin == null) continue;
            var item = Instantiate(itemTemplate, grid);
            item.gameObject.SetActive(true);
            item.name = "Item_" + skin.id;
            item.Setup(skin, this);
            items.Add(item);
        }
    }

    private void OnEnable()
    {
        RefreshAll();
        Coins.OnBalanceChanged += OnBalanceChanged;
        if (card != null)
        {
            card.DOKill(true);
            card.localScale = Vector3.one * 0.9f;
            card.DOScale(1f, 0.25f).SetEase(Ease.OutBack).SetUpdate(true);
        }
    }

    private void OnDisable()
    {
        Coins.OnBalanceChanged -= OnBalanceChanged;
    }

    private void OnBalanceChanged(int _) => RefreshAll();

    private void RefreshAll()
    {
        foreach (var item in items) item.Refresh(catalog);
    }

    public void OnItemClicked(ShopItem item)
    {
        var skin = item.Skin;
        if (BallSkins.IsOwned(skin))
        {
            BallSkins.Equip(skin);
            AudioController.Instance.PlaySFX(AudioId.Kick);
        }
        else if (BallSkins.TryBuy(skin))
        {
            BallSkins.Equip(skin);
            item.PlayBoughtFeedback();
            AudioController.Instance.PlaySFX(AudioId.Score);
            if (KickFeedback.HapticsEnabled) HapticPatterns.PlayPreset(HapticPatterns.PresetType.Success);
        }
        else
        {
            item.PlayCantAffordFeedback();
            AudioController.Instance.PlaySFX(AudioId.Fail);
            if (KickFeedback.HapticsEnabled) HapticPatterns.PlayPreset(HapticPatterns.PresetType.Warning);
        }
        RefreshAll();
    }

    /// <summary>Wired to the home screen's Store button.</summary>
    public void Open()
    {
        gameObject.SetActive(true);
        if (homePanel != null) homePanel.SetActive(false);
    }

    /// <summary>Wired to the shop's Back button.</summary>
    public void Close()
    {
        gameObject.SetActive(false);
        if (homePanel != null) homePanel.SetActive(true);
    }
}
