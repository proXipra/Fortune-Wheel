using UnityEngine;
using UnityEngine.UI;
using TMPro;


/// <summary>
/// Ana oyun ekraný
/// Zone bilgisi, wheel, rewards ve butonlarý içerir
/// </summary>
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

    private Button spinButton;
    //[SerializeField] private Button cashOutButton;

    #region Initialization
    public override void Initialize()
    {
        base.Initialize();

        // Buton event'lerini baðla
        if (spinButton != null)
            spinButton.onClick.AddListener(OnSpinClicked);

        //if (cashOutButton != null)
        //    cashOutButton.onClick.AddListener(OnCashOutClicked);

        // GameManager event'lerini dinle
        RegisterGameEvents();

        // Scroll view'ý baþlat
        if (rewardScrollView != null)
            rewardScrollView.Initialize();
    }

    private void OnDisable()
    {
        // Event'leri temizle
        if (spinButton != null)
            spinButton.onClick.RemoveListener(OnSpinClicked);

        //if (cashOutButton != null)
        //    cashOutButton.onClick.RemoveListener(OnCashOutClicked);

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
    /// <summary>
    /// Zone bilgilerini günceller
    /// </summary>
    private void UpdateZoneInfo(int zoneNumber, ZoneType zoneType)
    {
        // Zone numarasý
        if (zoneNumberText != null)
            zoneNumberText.text = zoneNumber.ToString();

        // Zone tipi
        if (zoneTypeText != null)
        {
            zoneTypeText.text = zoneType switch
            {
                ZoneType.Normal => "NORMAL",
                ZoneType.Safe => "SAFE",
                ZoneType.Super => "SUPER",
                _ => "UNKNOWN"
            };

            // Renge göre renklendirme
            zoneTypeText.color = zoneType switch
            {
                ZoneType.Normal => Color.red,
                ZoneType.Safe => Color.cyan,
                ZoneType.Super => Color.yellow,
                _ => Color.white
            };
        }

        // Sonraki safe zone
        var settings = GameManager.Instance.GameSettings;
        if (nextSafeZoneText != null)
        {
            int nextSafe = settings.GetNextSafeZone(zoneNumber);
            nextSafeZoneText.text = "Next Safe Zone: " + nextSafe.ToString();
        }

        // Sonraki super zone
        if (nextSuperZoneText != null)
        {
            int nextSuper = settings.GetNextSuperZone(zoneNumber);
            nextSuperZoneText.text = "Next Super Zone: " + nextSuper.ToString();
        }
    }

    /// <summary>
    /// Toplam ödül deðerini günceller
    /// </summary>
    private void UpdateTotalReward()
    {
        if (totalRewardText != null)
        {
            int total = GameManager.Instance.RewardManager.TotalRewardValue;
            totalRewardText.text = total.ToString();
        }
    }

    /// <summary>
    /// Buton durumlarýný günceller
    /// </summary>
    private void UpdateButtonStates(GameState state)
    {
        bool canSpin = state == GameState.WaitingForSpin;
        bool canCashOut = GameManager.Instance.CanCashOut();

        if (spinButton != null)
            spinButton.interactable = canSpin;

        //if (cashOutButton != null)
        //    cashOutButton.interactable = canCashOut;
    }
    #endregion

    #region Event Handlers
    private void OnRewardAdded(RewardDataSO reward)
    {
        Debug.Log($"{this} RewardAdded");
        // Scroll view'a ekle
        if (rewardScrollView != null)
            rewardScrollView.AddReward(reward);

        // Total'i güncelle
        UpdateTotalReward();
    }

    private void OnRewardsCleared()
    {
        // Scroll view'ý temizle
        if (rewardScrollView != null)
            rewardScrollView.ClearRewards();

        // Total'i güncelle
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

    private void OnCashOutClicked()
    {
        GameManager.Instance.RequestCashOut();
    }
    #endregion

    #region Overrides
    protected override void OnShown()
    {
        base.OnShown();

        // Panel açýldýðýnda güncel bilgileri göster
        var gm = GameManager.Instance;
        UpdateZoneInfo(gm.ZoneManager.CurrentZone, gm.ZoneManager.CurrentZoneType);
        UpdateTotalReward();
        UpdateButtonStates(gm.CurrentState);
    }
    #endregion

    private void OnValidate()
    {
        // Tüm child'larý recursive olarak ara
        spinButton = FindButtonByName("ui_wheel_button_spin");
        //leaveButton = FindButtonByName("ui_button_leave");
        //restartButton = FindButtonByName("ui_button_restart");
    }

    private Button FindButtonByName(string buttonName)
    {
        // GetComponentsInChildren tüm alt hierarchy'yi tarar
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
