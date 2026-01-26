using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// Toplanan ödülleri liste olarak gösterir
/// SOLID: Single Responsibility - Sadece scroll view UI yönetimi
/// </summary>
public class RewardScrollView : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField] private GameObject rewardItemPrefab;

    [Header("Container")]
    [SerializeField] private Transform contentContainer;

    [Header("Settings")]
    [SerializeField] private int maxVisibleItems = 10;

    // Private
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
    /// <summary>
    /// Yeni ödül ekle veya mevcut olanı güncelle
    /// </summary>
    public void AddReward(RewardDataSO reward)
    {
        Debug.Log($"AddReward called: {reward.rewardName}");

        if (reward == null || itemFactory == null)
        {
            Debug.LogError("Cannot add reward: null data or factory not initialized!");
            return;
        }

        // Unique key oluştur (reward tipine göre)
        string key = GetRewardKey(reward);

        // Zaten var mı kontrol et
        if (rewardDictionary.ContainsKey(key))
        {
            // Varsa: Değeri güncelle
            RewardItemData existingData = rewardDictionary[key];
            existingData.totalValue += reward.value;

            // UI'ı güncelle
            itemFactory.UpdateRewardItem(existingData.itemObject, existingData.totalValue, reward);

            Debug.Log($"Updated existing reward: {key}, New total: {existingData.totalValue}");
        }
        else
        {
            // Yoksa: Yeni item oluştur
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

                // Max item kontrolü
                CheckMaxItems();
            }
        }
    }

    /// <summary>
    /// Ödül için unique key oluştur
    /// Aynı tipteki ödüller birleştirilsin
    /// </summary>
    private string GetRewardKey(RewardDataSO reward)
    {
        // Sadece reward type'a göre birleştir
        // Örnek: "Money" → Tüm paralar birleşir
        //        "Gold" → Tüm altınlar birleşir
        return reward.rewardType.ToString();

        // Alternatif: Hem type hem ID'ye göre
        // return $"{reward.rewardType}_{reward.rewardID}";
    }

    /// <summary>
    /// Max item sayısını kontrol et
    /// </summary>
    private void CheckMaxItems()
    {
        if (rewardDictionary.Count > maxVisibleItems)
        {
            // En eski item'ı bul ve sil
            string oldestKey = null;
            foreach (var key in rewardDictionary.Keys)
            {
                oldestKey = key; // İlk eleman en eski (insertion order)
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

    /// <summary>
    /// Tüm ödülleri temizle
    /// </summary>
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