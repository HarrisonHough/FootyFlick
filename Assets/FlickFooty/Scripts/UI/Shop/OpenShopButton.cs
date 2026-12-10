using UnityEngine;
using UnityEngine.UI;

/// <summary>Opens the ball shop. Wired in code because the Store button is a nested prefab instance.</summary>
[RequireComponent(typeof(Button))]
public class OpenShopButton : MonoBehaviour
{
    [SerializeField] private ShopPanel shop;

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(() => shop.Open());
    }
}
