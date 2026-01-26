using UnityEngine;
using System;
 
public class ZoneManager : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private GameSettingsSO gameSettings;

    [Header("Zone Data")]
    [SerializeField] private ZoneDataSO[] zoneDatas; 

    public event Action<int, ZoneType> OnZoneChanged;
    public event Action<int> OnSafeZoneReached;
    public event Action<int> OnSuperZoneReached;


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
    public void NextZone()
    {
        currentZone++;
        UpdateZoneType();

        OnZoneChanged?.Invoke(currentZone, currentZoneType);

        if (currentZoneType == ZoneType.Safe)
            OnSafeZoneReached?.Invoke(currentZone);
        else if (currentZoneType == ZoneType.Super)
            OnSuperZoneReached?.Invoke(currentZone);

        Debug.Log($"Advanced to Zone {currentZone} ({currentZoneType})");
    }

    private void UpdateZoneType()
    {
        currentZoneType = gameSettings.GetZoneType(currentZone);
    }
    #endregion

    #region Zone Queries
    public bool IsSafeZone()
    {
        return currentZoneType == ZoneType.Safe || currentZoneType == ZoneType.Super;
    }

    public bool IsSuperZone()
    {
        return currentZoneType == ZoneType.Super;
    }

    public bool IsNormalZone()
    {
        return currentZoneType == ZoneType.Normal;
    }

    public int GetNextSafeZone()
    {
        return gameSettings.GetNextSafeZone(currentZone);
    }

    public int GetNextSuperZone()
    {
        return gameSettings.GetNextSuperZone(currentZone);
    }

    public ZoneDataSO GetCurrentZoneData()
    {
        if (zoneDatas != null && currentZone <= zoneDatas.Length && currentZone > 0)
        {
            return zoneDatas[currentZone - 1];
        }

        Debug.LogWarning($"No zone data found for zone {currentZone}");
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
