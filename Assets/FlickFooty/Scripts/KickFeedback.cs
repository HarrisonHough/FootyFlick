using System.Collections;
using Lofelt.NiceVibrations;
using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// Game feel for kicks: haptics, camera shake, slow motion on goals and a brief hit-stop on posts.
/// Lives on the GameController alongside GameManager.
/// </summary>
public class KickFeedback : MonoBehaviour
{
    public const string HAPTICS_ENABLED_PREF = "HapticsEnabled";

    [Header("Camera shake (Cinemachine impulse)")]
    [SerializeField] private CinemachineImpulseSource impulseSource;
    [SerializeField] private float kickShake = 0.08f;
    [SerializeField] private float goalShake = 0.35f;
    [SerializeField] private float bigGoalShake = 0.6f;
    [SerializeField] private float postShake = 0.8f;

    [Header("Time effects")]
    [Tooltip("Time scale while the ball sails through for a goal.")]
    [SerializeField] private float goalSlowMoScale = 0.3f;
    [Tooltip("Real seconds spent in slow motion.")]
    [SerializeField] private float goalSlowMoDuration = 0.6f;
    [Tooltip("Real seconds to ease back to normal speed.")]
    [SerializeField] private float slowMoRecovery = 0.25f;
    [Tooltip("Real seconds the game freezes when the ball hits a post.")]
    [SerializeField] private float postHitStop = 0.07f;

    [Header("What counts as a big goal")]
    [SerializeField] private float bigGoalDistanceMetres = 35f;
    [SerializeField] private int bigGoalStreak = 3;

    private float baseFixedDeltaTime;
    private Coroutine timeRoutine;

    public static bool HapticsEnabled
    {
        get => PlayerPrefs.GetInt(HAPTICS_ENABLED_PREF, 1) == 1;
        set { PlayerPrefs.SetInt(HAPTICS_ENABLED_PREF, value ? 1 : 0); PlayerPrefs.Save(); }
    }

    private void Awake()
    {
        baseFixedDeltaTime = Time.fixedDeltaTime;
        if (impulseSource == null) impulseSource = GetComponent<CinemachineImpulseSource>();
    }

    private void OnEnable()
    {
        Ball.OnKickComplete += OnKickComplete;
        BallLauncher.OnBallLaunched += OnBallLaunched;
        GameManager.OnGameStateChanged += OnGameStateChanged;
    }

    private void OnDisable()
    {
        Ball.OnKickComplete -= OnKickComplete;
        BallLauncher.OnBallLaunched -= OnBallLaunched;
        GameManager.OnGameStateChanged -= OnGameStateChanged;
        RestoreTime();
    }

    private void OnBallLaunched()
    {
        Haptic(HapticPatterns.PresetType.LightImpact);
        Shake(kickShake);
    }

    private void OnKickComplete(KickData kick)
    {
        switch (kick.Result)
        {
            case KickResult.Goal:
            case KickResult.BinGoal:
                var big = kick.DistanceMetres >= bigGoalDistanceMetres || kick.GoalStreak >= bigGoalStreak;
                Haptic(HapticPatterns.PresetType.Success);
                Shake(big ? bigGoalShake : goalShake);
                PlayTimeEffect(SlowMo(big ? goalSlowMoScale * 0.7f : goalSlowMoScale,
                    big ? goalSlowMoDuration * 1.4f : goalSlowMoDuration));
                break;
            case KickResult.Point:
                Haptic(HapticPatterns.PresetType.SoftImpact);
                break;
            case KickResult.HitGoalPost:
            case KickResult.HitPointPost:
                Haptic(HapticPatterns.PresetType.HeavyImpact);
                Shake(postShake);
                PlayTimeEffect(HitStop(postHitStop));
                break;
            default:
                Haptic(HapticPatterns.PresetType.Warning);
                break;
        }
    }

    private void OnGameStateChanged(GameStateEnum state)
    {
        if (state is GameStateEnum.GameOver or GameStateEnum.Home) RestoreTime();
    }

    private void Shake(float force)
    {
        if (impulseSource == null || force <= 0f) return;
        impulseSource.GenerateImpulseWithForce(force);
    }

    private static void Haptic(HapticPatterns.PresetType preset)
    {
        if (!HapticsEnabled) return;
        HapticPatterns.PlayPreset(preset);
    }

    private void PlayTimeEffect(IEnumerator effect)
    {
        if (timeRoutine != null) StopCoroutine(timeRoutine);
        timeRoutine = StartCoroutine(effect);
    }

    private IEnumerator SlowMo(float scale, float duration)
    {
        SetTimeScale(scale);
        yield return new WaitForSecondsRealtime(duration);
        var t = 0f;
        while (t < slowMoRecovery)
        {
            t += Time.unscaledDeltaTime;
            SetTimeScale(Mathf.Lerp(scale, 1f, t / slowMoRecovery));
            yield return null;
        }
        RestoreTime();
    }

    private IEnumerator HitStop(float duration)
    {
        SetTimeScale(0.02f);
        yield return new WaitForSecondsRealtime(duration);
        RestoreTime();
    }

    private void SetTimeScale(float scale)
    {
        Time.timeScale = scale;
        // Keep physics smooth in slow motion.
        Time.fixedDeltaTime = baseFixedDeltaTime * scale;
    }

    private void RestoreTime()
    {
        if (timeRoutine != null)
        {
            StopCoroutine(timeRoutine);
            timeRoutine = null;
        }
        Time.timeScale = 1f;
        Time.fixedDeltaTime = baseFixedDeltaTime;
    }
}
