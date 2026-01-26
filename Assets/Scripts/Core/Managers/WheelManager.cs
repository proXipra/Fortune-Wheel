using UnityEngine;
using System;

public class WheelManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WheelController wheelController;
    [SerializeField] private WheelConfigurationSO wheelConfig;

    public event Action OnSpinStarted;
    public event Action<SliceData, int> OnSpinCompleted;
    public event Action OnBombHit;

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
    public void SetupWheel(ZoneDataSO zoneData)
    {
        if (zoneData == null)
        {
            Debug.LogError("Zone data is null!");
            return;
        }

        currentZoneData = zoneData;

        wheelController.SetupWheel(zoneData, wheelConfig);

        Debug.Log($"Wheel setup for Zone {zoneData.zoneNumber} ({zoneData.zoneType})");
    }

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

        wheelController.Spin();

        Debug.Log("Spin started");
    }

    private void HandleSpinComplete(int sliceIndex)
    {
        currentState = WheelState.Stopped;

        if (sliceIndex < 0 || sliceIndex >= currentZoneData.Slices.Count)
        {
            Debug.LogError($"Invalid slice index: {sliceIndex}");
            return;
        }

        SliceData resultSlice = currentZoneData.Slices[sliceIndex];

        OnSpinCompleted?.Invoke(resultSlice, sliceIndex);

        if (resultSlice.isBomb)
        {
            OnBombHit?.Invoke();
            Debug.Log("BOMB HIT!");
        }
        else
        {
            Debug.Log($"Reward won: {resultSlice.reward?.rewardName ?? "Unknown"}");
        }

        Invoke(nameof(ResetToIdle), 0.5f);
    }

    private void ResetToIdle()
    {
        currentState = WheelState.Idle;
    }
    #endregion

    #region Public Queries
    public ZoneDataSO GetCurrentZoneData()
    {
        return currentZoneData;
    }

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
