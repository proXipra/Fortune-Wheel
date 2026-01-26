using UnityEngine;

/// <summary>
/// Wheel animasyon ve davranýþ ayarlarý
/// </summary>
[CreateAssetMenu(fileName = "WheelConfig", menuName = "Wheel Of Fortune/Wheel Configuration")]
public class WheelConfigurationSO : ScriptableObject
{
    [Header("Rotation Settings")]
    [Tooltip("Animasyon eðrisi (ease in/out için)")]
    public AnimationCurve spinCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Tooltip("Maksimum dönüþ hýzý (derece/saniye)")]
    [Range(360f, 3600f)]
    public float maxSpinSpeed = 1800f;

    [Header("Visual Feedback")]
    [Tooltip("Tick sesi çalma eþiði (derece)")]
    [Range(10f, 90f)]
    public float tickAngleThreshold = 45f;

    [Tooltip("Highlight efekti aktif mi?")]
    public bool enableHighlight = true;

    [Tooltip("Pointer bounce efekti")]
    public bool enablePointerBounce = true;

    [Header("Audio")]
    [Tooltip("Spin baþlama sesi")]
    public AudioClip spinStartSound;

    [Tooltip("Tick sesi")]
    public AudioClip tickSound;

    [Tooltip("Spin bitiþ sesi")]
    public AudioClip spinEndSound;

    [Tooltip("Bomba sesi")]
    public AudioClip bombSound;

    [Tooltip("Ödül kazanma sesi")]
    public AudioClip rewardSound;

    [Header("Particle Effects")]
    [Tooltip("Spin particle prefab'ý")]
    public GameObject spinParticlePrefab;

    [Tooltip("Bomba patlama particle prefab'ý")]
    public GameObject bombExplosionPrefab;

    [Tooltip("Ödül kazanma particle prefab'ý")]
    public GameObject rewardParticlePrefab;
}
