using UnityEngine;

/// <summary>On the football prefab: shows the equipped skin's material and trail colour.</summary>
public class BallSkinView : MonoBehaviour
{
    [SerializeField] private BallSkinCatalog catalog;
    [SerializeField] private Renderer ballRenderer;
    [SerializeField] private TrailRenderer trail;

    private void OnEnable()
    {
        Apply();
        BallSkins.OnChanged += Apply;
    }

    private void OnDisable()
    {
        BallSkins.OnChanged -= Apply;
    }

    private void Apply()
    {
        if (catalog == null) return;
        var skin = catalog.Equipped;
        if (skin == null) return;
        if (skin.material != null && ballRenderer != null) ballRenderer.sharedMaterial = skin.material;
        if (trail != null) trail.colorGradient = skin.trail;
    }
}
