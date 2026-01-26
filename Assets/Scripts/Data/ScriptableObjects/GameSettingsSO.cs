using UnityEngine;

/// <summary>
/// Global oyun ayarlarýný tutan ScriptableObject
/// </summary>
[CreateAssetMenu(fileName = "GameSettings", menuName = "Wheel Of Fortune/Game Settings")]
public class GameSettingsSO : ScriptableObject
{
    [Header("Zone Settings")]
    [Tooltip("Güvenli zone aralýðý (her x zone'da)")]
    [Min(1)]
    public int safeZoneInterval = 5;

    [Tooltip("Süper zone aralýðý (her x zone'da)")]
    [Min(1)]
    public int superZoneInterval = 30;

    [Tooltip("Baþlangýç zone'u")]
    [Min(1)]
    public int startingZone = 1;

    [Header("Wheel Settings")]
    [Tooltip("Çark dönüþ süresi (saniye)")]
    [Range(2f, 10f)]
    public float spinDuration = 4f;

    [Tooltip("Minimum dönüþ sayýsý")]
    [Range(2, 10)]
    public int minSpinRotations = 3;

    [Tooltip("Maximum dönüþ sayýsý")]
    [Range(3, 15)]
    public int maxSpinRotations = 7;

    [Header("Continue System")]
    [Tooltip("Continue sistemi aktif mi?")]
    public bool enableContinueSystem = true;

    [Tooltip("Continue fiyatý (gem)")]
    [Min(0)]
    public int continuePrice = 100;

    [Header("UI Settings")]
    [Tooltip("Sonuç gösterim süresi (saniye)")]
    [Range(1f, 5f)]
    public float resultDisplayDuration = 2f;

    [Tooltip("Zone geçiþ animasyon süresi")]
    [Range(0.3f, 2f)]
    public float zoneTransitionDuration = 0.5f;

    [Header("Audio Settings")]
    [Tooltip("Müzik aktif mi?")]
    public bool musicEnabled = true;

    [Tooltip("Ses efektleri aktif mi?")]
    public bool sfxEnabled = true;

    [Tooltip("Master ses seviyesi")]
    [Range(0f, 1f)]
    public float masterVolume = 1f;

    /// <summary>
    /// Zone'un tipini hesaplar
    /// </summary>
    public ZoneType GetZoneType(int zoneNumber)
    {
        if (zoneNumber % superZoneInterval == 0)
            return ZoneType.Super;
        else if (zoneNumber % safeZoneInterval == 0)
            return ZoneType.Safe;
        else
            return ZoneType.Normal;
    }

    /// <summary>
    /// Bir sonraki safe zone'u hesaplar
    /// </summary>
    public int GetNextSafeZone(int currentZone)
    {
        int remainder = currentZone % safeZoneInterval;
        if (remainder == 0)
            return currentZone + safeZoneInterval;
        else
            return currentZone + (safeZoneInterval - remainder);
    }

    /// <summary>
    /// Bir sonraki super zone'u hesaplar
    /// </summary>
    public int GetNextSuperZone(int currentZone)
    {
        int remainder = currentZone % superZoneInterval;
        if (remainder == 0)
            return currentZone + superZoneInterval;
        else
            return currentZone + (superZoneInterval - remainder);
    }

    private void OnValidate()
    {
        // Super zone interval, safe zone interval'in katý olmalý
        if (superZoneInterval % safeZoneInterval != 0)
        {
            Debug.LogWarning("Super zone interval should be a multiple of safe zone interval for better game design!");
        }
    }
}
