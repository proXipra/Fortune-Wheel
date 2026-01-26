using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// SOLID: Factory Pattern - Item oluþturma sorumluluðu
/// PDF requirement: Separation of concerns
/// </summary>
public class RewardItemFactory
{
    private readonly GameObject prefab;
    private readonly Transform container;

    public RewardItemFactory(GameObject itemPrefab, Transform parentContainer)
    {
        prefab = itemPrefab;
        container = parentContainer;
    }

    public GameObject CreateRewardItem(RewardDataSO reward)
    {
        if (prefab == null || container == null)
        {
            Debug.LogError("Factory not properly initialized!");
            return null;
        }

        GameObject item = Object.Instantiate(prefab, container);
        SetupRewardItem(item, reward.value, reward);
        return item;
    }

    /// <summary>
    /// Mevcut item'ý güncelle
    /// </summary>
    public void UpdateRewardItem(GameObject item, int newTotalValue, RewardDataSO reward)
    {
        if (item == null)
        {
            Debug.LogError("Item is null!");
            return;
        }

        // Sadece value'yu güncelle
        TextMeshProUGUI valueText = item.transform.Find("ui_text_reward_value")?.GetComponent<TextMeshProUGUI>();
        if (valueText != null)
        {
            valueText.text = $"+{newTotalValue}";
            valueText.color = reward.GetRarityColor();

            Debug.Log($"Updated item value to: {newTotalValue}");
        }
    }

    /// <summary>
    /// PDF requirement: Naming convention ui_elementtype_name_value
    /// </summary>
    private void SetupRewardItem(GameObject item, int value, RewardDataSO reward)
    {
        Debug.Log($"SetupRewardItem: {reward.rewardName}, Value: {value}");

        // Icon - PDF: ui_image_reward_icon
        Image iconImage = item.transform.Find("ui_image_reward_icon")?.GetComponent<Image>();
        if (iconImage != null && reward.icon != null)
        {
            iconImage.sprite = reward.icon;
            iconImage.SetNativeSize();
        }

        // Value - PDF: ui_text_reward_value (changeable element)
        TextMeshProUGUI valueText = item.transform.Find("ui_text_reward_value")?.GetComponent<TextMeshProUGUI>();
        if (valueText != null)
        {
            valueText.text = $"+{value}";
            valueText.color = reward.GetRarityColor();
        }
    }
}