using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameplayPanel : BasePanel
{
    [Header("Zone Info")]
    [SerializeField] private TextMeshProUGUI zoneNumberText;
    [SerializeField] private TextMeshProUGUI zoneTypeText;
    [SerializeField] private TextMeshProUGUI nextSafeZoneText;
    [SerializeField] private TextMeshProUGUI nextSuperZoneText;

    [Header("Rewards")]
    [SerializeField] private TextMeshProUGUI totalRewardText;
    [SerializeField] private RewardScrollView rewardScrollView;

    [SerializeField] private Button spinButton;

    #region Initialization
    public override void Initialize()
    {
        base.Initialize();

        if (spinButton != null)
            spinButton.onClick.AddListener(OnSpinClicked);

        RegisterGameEvents();

        if (rewardScrollView != null)
            rewardScrollView.Initialize();
    }

    private void OnDisable()
    {
        if (spinButton != null)
            spinButton.onClick.RemoveListener(OnSpinClicked);


        UnregisterGameEvents();
    }

    private void RegisterGameEvents()
    {
        var gm = GameManager.Instance;
        if (gm != null)
        {
            gm.ZoneManager.OnZoneChanged += UpdateZoneInfo;
            gm.RewardManager.OnRewardAdded += OnRewardAdded;
            gm.RewardManager.OnRewardsCleared += OnRewardsCleared;
            gm.OnGameStateChanged += OnGameStateChanged;
        }
    }

    private void UnregisterGameEvents()
    {
        var gm = GameManager.Instance;
        if (gm != null)
        {
            gm.ZoneManager.OnZoneChanged -= UpdateZoneInfo;
            gm.RewardManager.OnRewardAdded -= OnRewardAdded;
            gm.RewardManager.OnRewardsCleared -= OnRewardsCleared;
            gm.OnGameStateChanged -= OnGameStateChanged;
        }
    }
    #endregion

    #region UI Updates
    private void UpdateZoneInfo(int zoneNumber, ZoneType zoneType)
    {
        if (zoneNumberText != null)
            zoneNumberText.text = zoneNumber.ToString();

        if (zoneTypeText != null)
        {
            zoneTypeText.text = zoneType switch
            {
                ZoneType.Normal => "NORMAL",
                ZoneType.Safe => "SAFE",
                ZoneType.Super => "SUPER",
                _ => "UNKNOWN"
            };

            zoneTypeText.color = zoneType switch
            {
                ZoneType.Normal => Color.red,
                ZoneType.Safe => Color.cyan,
                ZoneType.Super => Color.yellow,
                _ => Color.white
            };
        }

        var settings = GameManager.Instance.GameSettings;
        if (nextSafeZoneText != null)
        {
            int nextSafe = settings.GetNextSafeZone(zoneNumber);
            nextSafeZoneText.text = "Next Safe Zone: " + nextSafe.ToString();
        }

        if (nextSuperZoneText != null)
        {
            int nextSuper = settings.GetNextSuperZone(zoneNumber);
            nextSuperZoneText.text = "Next Super Zone: " + nextSuper.ToString();
        }
    }

    private void UpdateTotalReward()
    {
        if (totalRewardText != null)
        {
            int total = GameManager.Instance.RewardManager.TotalRewardValue;
            totalRewardText.text = total.ToString();
        }
    }
    private void UpdateButtonStates(GameState state)
    {
        bool canSpin = state == GameState.WaitingForSpin;
        bool canCashOut = GameManager.Instance.CanCashOut();

        if (spinButton != null)
            spinButton.interactable = canSpin;
    }
    #endregion

    #region Event Handlers
    private void OnRewardAdded(RewardDataSO reward)
    {
        Debug.Log($"{this} RewardAdded");
        if (rewardScrollView != null)
            rewardScrollView.AddReward(reward);

        UpdateTotalReward();
    }

    private void OnRewardsCleared()
    {
        if (rewardScrollView != null)
            rewardScrollView.ClearRewards();

        UpdateTotalReward();
    }

    private void OnGameStateChanged(GameState state)
    {
        UpdateButtonStates(state);
    }
    #endregion

    #region Button Callbacks
    private void OnSpinClicked()
    {
        GameManager.Instance.RequestSpin();
    }

    //private void OnCashOutClicked()
    //{
    //    GameManager.Instance.RequestCashOut();
    //}
    #endregion

    #region Overrides
    protected override void OnShown()
    {
        base.OnShown();

        var gm = GameManager.Instance;
        UpdateZoneInfo(gm.ZoneManager.CurrentZone, gm.ZoneManager.CurrentZoneType);
        UpdateTotalReward();
        UpdateButtonStates(gm.CurrentState);
    }
    #endregion

    private void OnValidate()
    {
        spinButton = FindButtonByName("ui_wheel_button_spin");
    }

    private Button FindButtonByName(string buttonName)
    {
        Button[] allButtons = GetComponentsInChildren<Button>(true);

        foreach (Button btn in allButtons)
        {
            if (btn.gameObject.name == buttonName)
            {
                return btn;
            }
        }

        Debug.LogWarning($"Button '{buttonName}' not found!");
        return null;
    }
}
