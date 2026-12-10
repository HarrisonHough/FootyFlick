using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Which ball skins the player owns and which one is equipped, saved locally.</summary>
public static class BallSkins
{
    private const string OWNED_PREF = "Skins_Owned";
    private const string EQUIPPED_PREF = "Skins_Equipped";

    /// <summary>Raised after a skin is bought or equipped.</summary>
    public static event Action OnChanged;

    public static string EquippedId => PlayerPrefs.GetString(EQUIPPED_PREF, "");

    public static bool IsOwned(BallSkin skin)
    {
        return skin != null && (skin.price <= 0 || OwnedIds().Contains(skin.id));
    }

    public static bool IsEquipped(BallSkin skin, BallSkinCatalog catalog)
    {
        return skin != null && catalog.Equipped == skin;
    }

    /// <summary>Buys the skin if the player can afford it. Returns true if they own it afterwards.</summary>
    public static bool TryBuy(BallSkin skin)
    {
        if (skin == null) return false;
        if (IsOwned(skin)) return true;
        if (!Coins.TrySpend(skin.price)) return false;

        var owned = OwnedIds();
        owned.Add(skin.id);
        PlayerPrefs.SetString(OWNED_PREF, string.Join(",", owned));
        PlayerPrefs.Save();
        OnChanged?.Invoke();
        return true;
    }

    public static bool Equip(BallSkin skin)
    {
        if (!IsOwned(skin)) return false;
        PlayerPrefs.SetString(EQUIPPED_PREF, skin.id);
        PlayerPrefs.Save();
        OnChanged?.Invoke();
        return true;
    }

    private static HashSet<string> OwnedIds()
    {
        var saved = PlayerPrefs.GetString(OWNED_PREF, "");
        return new HashSet<string>(saved.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries));
    }
}
