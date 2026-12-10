using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>One ball tile in the shop: preview, name, and a price / EQUIP / EQUIPPED label.</summary>
public class ShopItem : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image preview;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private GameObject coinIcon;
    [SerializeField] private Graphic selectionOutline;
    [SerializeField] private Color affordableColor = new(0.85f, 0.55f, 0.05f);
    [SerializeField] private Color tooExpensiveColor = new(0.8f, 0.25f, 0.25f);
    [SerializeField] private Color ownedColor = new(0.1f, 0.6f, 0.3f);

    private BallSkin skin;
    private ShopPanel shop;

    public BallSkin Skin => skin;

    public void Setup(BallSkin skin, ShopPanel shop)
    {
        this.skin = skin;
        this.shop = shop;
        preview.sprite = skin.preview;
        preview.enabled = skin.preview != null;
        nameText.text = skin.displayName;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => shop.OnItemClicked(this));
    }

    public void Refresh(BallSkinCatalog catalog)
    {
        var owned = BallSkins.IsOwned(skin);
        var equipped = BallSkins.IsEquipped(skin, catalog);

        coinIcon.SetActive(!owned);
        selectionOutline.enabled = equipped;
        if (equipped)
        {
            statusText.text = "EQUIPPED";
            statusText.color = ownedColor;
        }
        else if (owned)
        {
            statusText.text = "EQUIP";
            statusText.color = ownedColor;
        }
        else
        {
            statusText.text = skin.price.ToString();
            statusText.color = Coins.Balance >= skin.price ? affordableColor : tooExpensiveColor;
        }
    }

    public void PlayBoughtFeedback()
    {
        transform.DOKill(true);
        transform.DOPunchScale(Vector3.one * 0.15f, 0.35f, 6).SetUpdate(true);
    }

    public void PlayCantAffordFeedback()
    {
        transform.DOKill(true);
        transform.DOShakePosition(0.3f, new Vector3(12f, 0f, 0f), 20).SetUpdate(true);
    }
}
