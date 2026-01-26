using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{
    #region Singleton
    private static GameManager instance;
    public static GameManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindObjectOfType<GameManager>();
                if (instance == null)
                {
                    GameObject go = new GameObject("GameManager");
                    instance = go.AddComponent<GameManager>();
                }
            }
            return instance;
        }
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }
    #endregion

    [Header("Manager References")]
    [SerializeField] private ZoneManager zoneManager;
    [SerializeField] private RewardManager rewardManager;
    [SerializeField] private WheelManager wheelManager;
    [SerializeField] private UIManager uiManager;

    [Header("Settings")]
    [SerializeField] private GameSettingsSO gameSettings;

    public event Action<GameState> OnGameStateChanged;
    public event Action OnGameStarted;
    public event Action OnGameOver;
    public event Action<int> OnGameWon;

    private GameState currentState = GameState.MainMenu;

    #region Properties
    public GameState CurrentState => currentState;
    public ZoneManager ZoneManager => zoneManager;
    public RewardManager RewardManager => rewardManager;
    public WheelManager WheelManager => wheelManager;
    public GameSettingsSO GameSettings => gameSettings;
    #endregion

    #region Initialization
    private void Start()
    {
        InitializeGame();
    }

    private void InitializeGame()
    {
        Debug.Log("=== Game Initialization Started ===");

        ValidateManagers();

        zoneManager?.Initialize();
        rewardManager?.Initialize();
        wheelManager?.Initialize();
        uiManager?.Initialize();

        RegisterEventListeners();

        ChangeState(GameState.MainMenu);

        Debug.Log("=== Game Initialization Completed ===");

        GameManager.Instance.StartGame();

        Debug.Log("=== Game is Ready ===");


    }

    private void ValidateManagers()
    {
        if (zoneManager == null) Debug.LogError("ZoneManager is missing!");
        if (rewardManager == null) Debug.LogError("RewardManager is missing!");
        if (wheelManager == null) Debug.LogError("WheelManager is missing!");
        if (uiManager == null) Debug.LogError("UIManager is missing!");
        if (gameSettings == null) Debug.LogError("GameSettings is missing!");
    }

    private void RegisterEventListeners()
    {
        if (zoneManager != null)
        {
            zoneManager.OnZoneChanged += HandleZoneChanged;
            zoneManager.OnSafeZoneReached += HandleSafeZoneReached;
            zoneManager.OnSuperZoneReached += HandleSuperZoneReached;
        }

        if (wheelManager != null)
        {
            wheelManager.OnSpinStarted += HandleSpinStarted;
            wheelManager.OnSpinCompleted += HandleSpinCompleted;
            wheelManager.OnBombHit += HandleBombHit;
        }

        if (rewardManager != null)
        {
            rewardManager.OnRewardAdded += HandleRewardAdded;
            rewardManager.OnRewardsCleared += HandleRewardsCleared;
            rewardManager.OnCashOut += HandleCashOut;
        }
    }

    private void OnDestroy()
    {
        UnregisterEventListeners();
    }

    private void UnregisterEventListeners()
    {
        if (zoneManager != null)
        {
            zoneManager.OnZoneChanged -= HandleZoneChanged;
            zoneManager.OnSafeZoneReached -= HandleSafeZoneReached;
            zoneManager.OnSuperZoneReached -= HandleSuperZoneReached;
        }

        if (wheelManager != null)
        {
            wheelManager.OnSpinStarted -= HandleSpinStarted;
            wheelManager.OnSpinCompleted -= HandleSpinCompleted;
            wheelManager.OnBombHit -= HandleBombHit;
        }

        if (rewardManager != null)
        {
            rewardManager.OnRewardAdded -= HandleRewardAdded;
            rewardManager.OnRewardsCleared -= HandleRewardsCleared;
            rewardManager.OnCashOut -= HandleCashOut;
        }
    }
    #endregion

    #region Game Flow
    public void StartGame()
    {
        Debug.Log("Starting new game...");

        zoneManager.ResetToStart();
        rewardManager.Initialize();

        PrepareCurrentZone();

        ChangeState(GameState.WaitingForSpin);

        OnGameStarted?.Invoke();
    }

    private void PrepareCurrentZone()
    {
        ZoneDataSO currentZoneData = zoneManager.GetCurrentZoneData();

        if (currentZoneData != null)
        {
            wheelManager.SetupWheel(currentZoneData);
            Debug.Log("WheelManager.SetupWheel is called!");
        }
        else
        {
            Debug.LogError("Failed to get zone data!");
        }
    }

    private void ChangeState(GameState newState)
    {
        if (currentState == newState) return;

        currentState = newState;
        OnGameStateChanged?.Invoke(newState);

        Debug.Log($"Game State Changed: {newState}");
    }

    public void EndGame()
    {
        ChangeState(GameState.CashingOut);
        rewardManager.CashOut();
    }

    public void RestartGame()
    {
        StartGame();
    }

    public void ReturnToMainMenu()
    {
        ChangeState(GameState.MainMenu);
    }
    #endregion

    #region Player Actions
    public void RequestSpin()
    {
        if (currentState != GameState.WaitingForSpin)
        {
            Debug.LogWarning($"Cannot spin in state: {currentState}");
            return;
        }

        if (!wheelManager.CanSpin)
        {
            Debug.LogWarning("Wheel is not ready to spin!");
            return;
        }

        wheelManager.SpinWheel();
    }

    public void RequestCashOut()
    {
        if (currentState != GameState.WaitingForSpin)
        {
            Debug.LogWarning("Cannot cash out while spinning!");
            return;
        }

        if (!rewardManager.HasRewards())
        {
            Debug.LogWarning("No rewards to cash out!");
            return;
        }

        if (!zoneManager.IsSafeZone() && zoneManager.CurrentZone != 1)
        {
            Debug.LogWarning("Can only cash out in safe zones!");
            return;
        }

        EndGame();
    }
    #endregion

    #region Event Handlers
    private void HandleZoneChanged(int zoneNumber, ZoneType zoneType)
    {
        Debug.Log($"Zone Changed: {zoneNumber} ({zoneType})");
        PrepareCurrentZone();
    }

    private void HandleSafeZoneReached(int zoneNumber)
    {
        Debug.Log($"Safe Zone Reached: {zoneNumber}");
    }

    private void HandleSuperZoneReached(int zoneNumber)
    {
        Debug.Log($"Super Zone Reached: {zoneNumber}");
    }

    private void HandleSpinStarted()
    {
        ChangeState(GameState.Spinning);
    }

    private void HandleSpinCompleted(SliceData sliceData, int sliceIndex)
    {
        ChangeState(GameState.ShowingResult);

        if (sliceData.isBomb)
        {
            return;
        }

        if (sliceData.reward != null)
        {
            rewardManager.AddReward(sliceData.reward);
        }

        Invoke(nameof(AdvanceToNextZone), gameSettings.resultDisplayDuration);
    }

    private void HandleBombHit()
    {
        Debug.Log("GAME OVER - Bomb Hit!");

        rewardManager.ClearRewards();
        ChangeState(GameState.GameOver);

        OnGameOver?.Invoke();
    }

    private void HandleRewardAdded(RewardDataSO reward)
    {
        Debug.Log($"Reward Added: {reward.rewardName}");
    }

    private void HandleRewardsCleared()
    {
        Debug.Log("All rewards cleared!");
    }

    private void HandleCashOut(System.Collections.Generic.List<RewardDataSO> rewards, int totalValue)
    {
        Debug.Log($"Cash Out: {rewards.Count} rewards, Total Value: {totalValue}");
        OnGameWon?.Invoke(totalValue);

        Invoke(nameof(ReturnToMainMenu), 2f);
    }

    private void AdvanceToNextZone()
    {
        zoneManager.NextZone();
        ChangeState(GameState.WaitingForSpin);
    }
    #endregion

    #region Public Utilities
    public bool CanCashOut()
    {
        return currentState == GameState.WaitingForSpin &&
                (zoneManager.IsSafeZone() || zoneManager.CurrentZone == 1) &&
                rewardManager.HasRewards();
    }

    public bool CanSpin()
    {
        return currentState == GameState.WaitingForSpin && wheelManager.CanSpin;
    }
    #endregion

    #region Debug
    [ContextMenu("Debug - Start Game")]
    private void DebugStartGame()
    {
        StartGame();
    }

    [ContextMenu("Debug - Request Spin")]
    private void DebugRequestSpin()
    {
        RequestSpin();
    }

    #endregion
}
