using UnityEngine;
using System;
 
/// <summary>
/// Zone yönetiminden sorumlu manager
/// SOLID: Single Responsibility - Sadece zone iþlemlerini yönetir
/// </summary>
public class ZoneManager : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private GameSettingsSO gameSettings;

    [Header("Zone Data")]
    [SerializeField] private ZoneDataSO[] zoneDatas; // Inspector'dan atanacak

    // Events
    public event Action<int, ZoneType> OnZoneChanged;
    public event Action<int> OnSafeZoneReached;
    public event Action<int> OnSuperZoneReached;

    // Private fields
    private int currentZone;
    private ZoneType currentZoneType;

    #region Properties
    public int CurrentZone => currentZone;
    public ZoneType CurrentZoneType => currentZoneType;
    #endregion

    #region Initialization
    public void Initialize()
    {
        currentZone = gameSettings.startingZone;
        UpdateZoneType();
        Debug.Log($"ZoneManager initialized at zone {currentZone}");
    }

    public void ResetToStart()
    {
        currentZone = gameSettings.startingZone;
        UpdateZoneType();
        OnZoneChanged?.Invoke(currentZone, currentZoneType);
    }
    #endregion

    #region Zone Operations
    /// <summary>
    /// Bir sonraki zone'a geçer
    /// </summary>
    public void NextZone()
    {
        currentZone++;
        UpdateZoneType();

        // Event'leri fýrlat
        OnZoneChanged?.Invoke(currentZone, currentZoneType);

        // Özel zone event'leri
        if (currentZoneType == ZoneType.Safe)
            OnSafeZoneReached?.Invoke(currentZone);
        else if (currentZoneType == ZoneType.Super)
            OnSuperZoneReached?.Invoke(currentZone);

        Debug.Log($"Advanced to Zone {currentZone} ({currentZoneType})");
    }

    /// <summary>
    /// Zone tipini günceller
    /// </summary>
    private void UpdateZoneType()
    {
        currentZoneType = gameSettings.GetZoneType(currentZone);
    }
    #endregion

    #region Zone Queries
    /// <summary>
    /// Mevcut zone güvenli mi?
    /// </summary>
    public bool IsSafeZone()
    {
        return currentZoneType == ZoneType.Safe || currentZoneType == ZoneType.Super;
    }

    /// <summary>
    /// Mevcut zone süper zone mu?
    /// </summary>
    public bool IsSuperZone()
    {
        return currentZoneType == ZoneType.Super;
    }

    /// <summary>
    /// Mevcut zone normal mi?
    /// </summary>
    public bool IsNormalZone()
    {
        return currentZoneType == ZoneType.Normal;
    }

    /// <summary>
    /// Bir sonraki safe zone numarasýný döndürür
    /// </summary>
    public int GetNextSafeZone()
    {
        return gameSettings.GetNextSafeZone(currentZone);
    }

    /// <summary>
    /// Bir sonraki super zone numarasýný döndürür
    /// </summary>
    public int GetNextSuperZone()
    {
        return gameSettings.GetNextSuperZone(currentZone);
    }

    /// <summary>
    /// Mevcut zone için zone data'yý döndürür
    /// </summary>
    public ZoneDataSO GetCurrentZoneData()
    {
        // Önce kontrol et
        if (zoneDatas != null && currentZone <= zoneDatas.Length && currentZone > 0)
        {
            return zoneDatas[currentZone - 1];
        }

        Debug.LogWarning($"No zone data found for zone {currentZone}");
        return null;
    }

    /// <summary>
    /// Generic zone data oluþturur (runtime için)
    /// </summary>
    private ZoneDataSO CreateGenericZoneData()
    {
        // Bu metod runtime'da zone data oluþturmak için kullanýlabilir
        // Þimdilik null döndürüyoruz, ileride geniþletilebilir
        Debug.LogWarning($"No zone data found for zone {currentZone}. Returning null.");
        return null;
    }
    #endregion

    #region Debug
    [ContextMenu("Test Next Zone")]
    private void TestNextZone()
    {
        NextZone();
    }

    [ContextMenu("Test Reset")]
    private void TestReset()
    {
        ResetToStart();
    }
    #endregion
}
