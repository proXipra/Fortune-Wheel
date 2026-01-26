using System.Collections.Generic;
using UnityEngine;

public class RewardScrollView : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField] private GameObject rewardItemPrefab;

    [Header("Container")]
    [SerializeField] private Transform contentContainer;

    [Header("Settings")]
    [SerializeField] private int maxVisibleItems = 10;

    private Dictionary<string, RewardItemData> rewardDictionary = new Dictionary<string, RewardItemData>();
    private RewardItemFactory itemFactory;

    #region Initialization
    public void Initialize()
    {
        itemFactory = new RewardItemFactory(rewardItemPrefab, contentContainer);
        ClearRewards();
    }
    #endregion

    #region Reward Management
    public void AddReward(RewardDataSO reward)
    {
        Debug.Log($"AddReward called: {reward.rewardName}");

        if (reward == null || itemFactory == null)
        {
            Debug.LogError("Cannot add reward: null data or factory not initialized!");
            return;
        }

        string key = GetRewardKey(reward);

        if (rewardDictionary.ContainsKey(key))
        {
            RewardItemData existingData = rewardDictionary[key];
            existingData.totalValue += reward.value;

            itemFactory.UpdateRewardItem(existingData.itemObject, existingData.totalValue, reward);

            Debug.Log($"Updated existing reward: {key}, New total: {existingData.totalValue}");
        }
        else
        {
            GameObject item = itemFactory.CreateRewardItem(reward);

            if (item != null)
            {
                RewardItemData newData = new RewardItemData
                {
                    itemObject = item,
                    totalValue = reward.value,
                    rewardKey = key
                };

                rewardDictionary.Add(key, newData);

                Debug.Log($"Created new reward: {key}, Value: {reward.value}");

                CheckMaxItems();
            }
        }
    }

    private string GetRewardKey(RewardDataSO reward)
    {
        return reward.rewardType.ToString();

    }

    private void CheckMaxItems()
    {
        if (rewardDictionary.Count > maxVisibleItems)
        {
            string oldestKey = null;
            foreach (var key in rewardDictionary.Keys)
            {
                oldestKey = key;
                break;
            }

            if (oldestKey != null)
            {
                RewardItemData oldestData = rewardDictionary[oldestKey];
                if (oldestData.itemObject != null)
                {
                    Destroy(oldestData.itemObject);
                }
                rewardDictionary.Remove(oldestKey);

                Debug.Log($"Removed oldest reward: {oldestKey}");
            }
        }
    }

    public void ClearRewards()
    {
        foreach (var data in rewardDictionary.Values)
        {
            if (data.itemObject != null)
                Destroy(data.itemObject);
        }

        rewardDictionary.Clear();
        Debug.Log("All rewards cleared");
    }
    #endregion

    #region Queries
    public int GetRewardCount() => rewardDictionary.Count;

    public int GetTotalValue()
    {
        int total = 0;
        foreach (var data in rewardDictionary.Values)
        {
            total += data.totalValue;
        }
        return total;
    }
    #endregion
}