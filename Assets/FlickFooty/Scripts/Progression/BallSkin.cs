using UnityEngine;

/// <summary>One ball look: its material, trail colour, shop preview and price.</summary>
[CreateAssetMenu(menuName = "Flick Footy/Ball Skin", fileName = "BallSkin")]
public class BallSkin : ScriptableObject
{
    [Tooltip("Saved in PlayerPrefs. Never change it once the game is released.")]
    public string id;
    public string displayName;
    [Tooltip("0 = free and always owned.")]
    public int price;
    public Material material;
    public Gradient trail = new();
    public Sprite preview;
}
