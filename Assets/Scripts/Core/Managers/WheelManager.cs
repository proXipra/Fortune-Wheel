using UnityEngine;
using System;


/// <summary>
/// Wheel iþlemlerini yöneten manager
/// SOLID: Single Responsibility - Sadece wheel state ve koordinasyonunu yönetir
/// Gerçek spin iþlemi WheelController'da yapýlýr
/// </summary>
public class WheelManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WheelController wheelController;
    [SerializeField] private WheelConfigurationSO wheelConfig;

    // Events
    public event Action OnSpinStarted;
    public event Action<SliceData, int> OnSpinCompleted; // SliceData ve slice index
    public event Action OnBombHit;

    // Private fields
    private WheelState currentState = WheelState.Idle;
    private ZoneDataSO currentZoneData;

    #region Properties
    public WheelState CurrentState => currentState;
    public bool CanSpin => currentState == WheelState.Idle;
    #endregion

    #region Initialization
    public void Initialize()
    {
        currentState = WheelState.Idle;

        if (wheelController == null)
        {
            Debug.LogError("WheelController reference is missing!");
            return;
        }

        // WheelController event'lerini dinle
        wheelController.OnSpinComplete += HandleSpinComplete;

        Debug.Log("WheelManager initialized");
    }

    private void OnDestroy()
    {
        if (wheelController != null)
        {
            wheelController.OnSpinComplete -= HandleSpinComplete;
        }
    }
    #endregion

    #region Wheel Operations
    /// <summary>
    /// Mevcut zone için wheel'i ayarlar
    /// </summary>
    public void SetupWheel(ZoneDataSO zoneData)
    {
        if (zoneData == null)
        {
            Debug.LogError("Zone data is null!");
            return;
        }

        currentZoneData = zoneData;

        // WheelController'a zone data'yý gönder
        wheelController.SetupWheel(zoneData, wheelConfig);

        Debug.Log($"Wheel setup for Zone {zoneData.zoneNumber} ({zoneData.zoneType})");
    }

    /// <summary>
    /// Wheel'i döndürür
    /// </summary>
    public void SpinWheel()
    {
        if (!CanSpin)
        {
            Debug.LogWarning($"Cannot spin! Current state: {currentState}");
            return;
        }

        if (currentZoneData == null)
        {
            Debug.LogError("Zone data not set! Call SetupWheel first.");
            return;
        }

        currentState = WheelState.Spinning;
        OnSpinStarted?.Invoke();

        // WheelController'a spin komutunu gönder
        wheelController.Spin();

        Debug.Log("Spin started");
    }

    /// <summary>
    /// Spin tamamlandýðýnda çaðrýlýr
    /// </summary>
    private void HandleSpinComplete(int sliceIndex)
    {
        currentState = WheelState.Stopped;

        // Slice data'yý al
        if (sliceIndex < 0 || sliceIndex >= currentZoneData.Slices.Count)
        {
            Debug.LogError($"Invalid slice index: {sliceIndex}");
            return;
        }

        SliceData resultSlice = currentZoneData.Slices[sliceIndex];

        // Event'leri fýrlat
        OnSpinCompleted?.Invoke(resultSlice, sliceIndex);

        // Bomba kontrolü
        if (resultSlice.isBomb)
        {
            OnBombHit?.Invoke();
            Debug.Log("BOMB HIT!");
        }
        else
        {
            Debug.Log($"Reward won: {resultSlice.reward?.rewardName ?? "Unknown"}");
        }

        // State'i idle'a döndür (animasyon bittiðinde)
        Invoke(nameof(ResetToIdle), 0.5f);
    }

    private void ResetToIdle()
    {
        currentState = WheelState.Idle;
    }
    #endregion

    #region Public Queries
    /// <summary>
    /// Mevcut zone data'yý döndürür
    /// </summary>
    public ZoneDataSO GetCurrentZoneData()
    {
        return currentZoneData;
    }

    /// <summary>
    /// Wheel spinning mi kontrol eder
    /// </summary>
    public bool IsSpinning()
    {
        return currentState == WheelState.Spinning;
    }
    #endregion

    #region Debug
    [ContextMenu("Test Spin")]
    private void TestSpin()
    {
        if (CanSpin)
        {
            SpinWheel();
        }
        else
        {
            Debug.Log($"Cannot spin. Current state: {currentState}");
        }
    }
    #endregion
}
