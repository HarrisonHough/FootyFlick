using TMPro;
using UnityEngine;

public class WindPanel : MonoBehaviour
{
    // The arrow sprite points up by default; it is rotated to point left or right.
    [SerializeField]
    private RectTransform windArrow;
    [SerializeField]
    private Animator animator;
    [SerializeField]
    private TMP_Text windText;
    [Tooltip("Wind speed shown to the player at the maximum wind force.")]
    [SerializeField]
    private float maxDisplaySpeedKmh = 30f;
    [Tooltip("Below this speed the wind is shown as calm.")]
    [SerializeField]
    private float calmThresholdKmh = 2f;
    [SerializeField]
    private Vector2 arrowScaleRange = new(0.6f, 1.2f);

    private void OnEnable()
    {
        WindControl.OnWindChanged += OnWindChanged;
        BallLauncher.OnBallLaunched += OnBallLaunched;
        if (WindControl.Instance == null) return;
        OnWindChanged(new WindData
        {
            Force = WindControl.Instance.WindForce,
            Direction = WindControl.Instance.WindDirection
        });
    }

    private void OnDisable()
    {
        WindControl.OnWindChanged -= OnWindChanged;
        BallLauncher.OnBallLaunched -= OnBallLaunched;
    }

    private void OnBallLaunched()
    {
        if (animator != null) animator.speed = 0f;
    }

    public void OnWindChanged(WindData windData)
    {
        if (animator != null) animator.speed = 1f;

        var range = Mathf.Max(0.01f, WindControl.Instance.WindStrengthRange);
        var strength01 = Mathf.Clamp01(Mathf.Abs(windData.Force) / range);
        var speedKmh = Mathf.RoundToInt(strength01 * maxDisplaySpeedKmh);
        var isCalm = speedKmh < calmThresholdKmh;
        var blowsRight = windData.Force > 0f;

        if (windArrow != null)
        {
            windArrow.gameObject.SetActive(!isCalm);
            // Positive force blows toward camera-right.
            windArrow.localEulerAngles = new Vector3(0, 0, blowsRight ? -90f : 90f);
            var scale = Mathf.Lerp(arrowScaleRange.x, arrowScaleRange.y, strength01);
            windArrow.localScale = new Vector3(scale, scale, 1f);
        }

        if (windText != null)
        {
            windText.text = isCalm ? "CALM" : $"{speedKmh} KM/H";
        }
    }
}
