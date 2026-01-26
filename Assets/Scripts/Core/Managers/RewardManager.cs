using UnityEngine;
using System;
using System.Collections.Generic;

/// <summary>
/// Ödül yönetiminden sorumlu manager
/// SOLID: Single Responsibility - Sadece reward iþlemlerini yönetir
/// </summary>
public class RewardManager : MonoBehaviour
{
    // Events
    public event Action<RewardDataSO> OnRewardAdded;
    public event Action OnRewardsCleared;
    public event Action<List<RewardDataSO>, int> OnCashOut;

    // Private fields
    private List<RewardDataSO> collectedRewards = new List<RewardDataSO>();
    private int totalRewardValue = 0;

    #region Properties
    public int TotalRewardValue => totalRewardValue;
    public int RewardCount => collectedRewards.Count;
    public List<RewardDataSO> CollectedRewards => new List<RewardDataSO>(collectedRewards); // Copy döndür
    #endregion

    #region Initialization
    public void Initialize()
    {
        collectedRewards.Clear();
        totalRewardValue = 0;
        Debug.Log("RewardManager initialized");
    }
    #endregion

    #region Reward Operations
    /// <summary>
    /// Yeni ödül ekler
    /// </summary>
    public void AddReward(RewardDataSO reward)
    {
        if (reward == null)
        {
            Debug.LogError("Attempted to add null reward!");
            return;
        }

        collectedRewards.Add(reward);
        totalRewardValue += reward.value;

        OnRewardAdded?.Invoke(reward);
        Debug.Log($"Reward added: {reward.rewardName} (+{reward.value}). Total: {totalRewardValue}");
    }

    /// <summary>
    /// Tüm ödülleri temizler (bomba durumu)
    /// </summary>
    public void ClearRewards()
    {
        int lostValue = totalRewardValue;
        collectedRewards.Clear();
        totalRewardValue = 0;

        OnRewardsCleared?.Invoke();
        Debug.Log($"All rewards cleared! Lost value: {lostValue}");
    }

    /// <summary>
    /// Cash out iþlemi - ödülleri topla ve temizle
    /// </summary>
    public void CashOut()
    {
        if (!HasRewards())
        {
            Debug.LogWarning("No rewards to cash out!");
            return;
        }

        // Event'i fýrlat (UI güncellemesi için)
        OnCashOut?.Invoke(new List<RewardDataSO>(collectedRewards), totalRewardValue);

        // Ýstatistikleri kaydet (opsiyonel)
        SaveCashOutStats();

        Debug.Log($"Cashed out {collectedRewards.Count} rewards with total value: {totalRewardValue}");

        // Ödülleri temizle
        collectedRewards.Clear();
        totalRewardValue = 0;
    }
    #endregion

    #region Queries
    /// <summary>
    /// Ödül var mý kontrol eder
    /// </summary>
    public bool HasRewards()
    {
        return collectedRewards.Count > 0;
    }

    /// <summary>
    /// Belirli tipte ödül var mý kontrol eder
    /// </summary>
    public bool HasRewardType(RewardType type)
    {
        return collectedRewards.Exists(r => r.rewardType == type);
    }

    /// <summary>
    /// Belirli tipte ödül sayýsýný döndürür
    /// </summary>
    public int GetRewardCountByType(RewardType type)
    {
        return collectedRewards.FindAll(r => r.rewardType == type).Count;
    }

    /// <summary>
    /// Belirli tipte ödül deðer toplamýný döndürür
    /// </summary>
    public int GetRewardValueByType(RewardType type)
    {
        int total = 0;
        foreach (var reward in collectedRewards)
        {
            if (reward.rewardType == type)
                total += reward.value;
        }
        return total;
    }

    /// <summary>
    /// Son eklenen ödülü döndürür
    /// </summary>
    public RewardDataSO GetLastReward()
    {
        if (collectedRewards.Count == 0)
            return null;

        return collectedRewards[collectedRewards.Count - 1];
    }
    #endregion

    #region Statistics (Optional)
    private void SaveCashOutStats()
    {
        // PlayerPrefs veya baþka bir sistem kullanarak istatistikleri kaydet
        // Örnek: Total earned, best cash out, etc.
        int totalEarned = PlayerPrefs.GetInt("TotalEarned", 0);
        PlayerPrefs.SetInt("TotalEarned", totalEarned + totalRewardValue);

        int bestCashOut = PlayerPrefs.GetInt("BestCashOut", 0);
        if (totalRewardValue > bestCashOut)
        {
            PlayerPrefs.SetInt("BestCashOut", totalRewardValue);
        }

        PlayerPrefs.Save();
    }
    #endregion

    #region Debug
    [ContextMenu("Test Add Random Reward")]
    private void TestAddRandomReward()
    {
        // Test için dummy reward oluþtur
        // Gerçek kullanýmda ScriptableObject kullanýlýr
        Debug.Log("Add a RewardDataSO from inspector to test");
    }

    [ContextMenu("Test Clear Rewards")]
    private void TestClearRewards()
    {
        ClearRewards();
    }

    [ContextMenu("Test Cash Out")]
    private void TestCashOut()
    {
        CashOut();
    }

    [ContextMenu("Show Stats")]
    private void ShowStats()
    {
        Debug.Log($"=== Reward Manager Stats ===");
        Debug.Log($"Collected Rewards: {collectedRewards.Count}");
        Debug.Log($"Total Value: {totalRewardValue}");
        Debug.Log($"Money Rewards: {GetRewardCountByType(RewardType.Money)} (Value: {GetRewardValueByType(RewardType.Money)})");
        Debug.Log($"Gold Rewards: {GetRewardCountByType(RewardType.Gold)} (Value: {GetRewardValueByType(RewardType.Gold)})");
        Debug.Log($"Weapon Rewards: {GetRewardCountByType(RewardType.Weapon)} (Value: {GetRewardValueByType(RewardType.Weapon)})");
        Debug.Log($"Case Rewards: {GetRewardCountByType(RewardType.Case)} (Value: {GetRewardValueByType(RewardType.Case)})");
    }
    #endregion
}
