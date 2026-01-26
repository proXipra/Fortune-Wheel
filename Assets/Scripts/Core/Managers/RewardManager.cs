using UnityEngine;
using System;
using System.Collections.Generic;

public class RewardManager : MonoBehaviour
{
    public event Action<RewardDataSO> OnRewardAdded;
    public event Action OnRewardsCleared;
    public event Action<List<RewardDataSO>, int> OnCashOut;

    private List<RewardDataSO> collectedRewards = new List<RewardDataSO>();
    private int totalRewardValue = 0;

    #region Properties
    public int TotalRewardValue => totalRewardValue;
    public int RewardCount => collectedRewards.Count;
    public List<RewardDataSO> CollectedRewards => new List<RewardDataSO>(collectedRewards); 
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

    public void ClearRewards()
    {
        int lostValue = totalRewardValue;
        collectedRewards.Clear();
        totalRewardValue = 0;

        OnRewardsCleared?.Invoke();
        Debug.Log($"All rewards cleared! Lost value: {lostValue}");
    }

    public void CashOut()
    {
        if (!HasRewards())
        {
            Debug.LogWarning("No rewards to cash out!");
            return;
        }

        OnCashOut?.Invoke(new List<RewardDataSO>(collectedRewards), totalRewardValue);

        SaveCashOutStats();

        Debug.Log($"Cashed out {collectedRewards.Count} rewards with total value: {totalRewardValue}");

        collectedRewards.Clear();
        totalRewardValue = 0;
    }
    #endregion

    #region Queries
    public bool HasRewards()
    {
        return collectedRewards.Count > 0;
    }

    public bool HasRewardType(RewardType type)
    {
        return collectedRewards.Exists(r => r.rewardType == type);
    }


    public int GetRewardCountByType(RewardType type)
    {
        return collectedRewards.FindAll(r => r.rewardType == type).Count;
    }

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
