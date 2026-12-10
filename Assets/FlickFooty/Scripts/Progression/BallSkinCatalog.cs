using UnityEngine;

/// <summary>Every ball skin in shop order. The first one is the default.</summary>
[CreateAssetMenu(menuName = "Flick Footy/Ball Skin Catalog", fileName = "BallSkinCatalog")]
public class BallSkinCatalog : ScriptableObject
{
    public BallSkin[] skins;

    public BallSkin DefaultSkin => skins.Length > 0 ? skins[0] : null;

    public BallSkin Find(string id)
    {
        foreach (var skin in skins)
        {
            if (skin != null && skin.id == id) return skin;
        }
        return null;
    }

    public BallSkin Equipped
    {
        get
        {
            var skin = Find(BallSkins.EquippedId);
            return skin != null && BallSkins.IsOwned(skin) ? skin : DefaultSkin;
        }
    }
}
