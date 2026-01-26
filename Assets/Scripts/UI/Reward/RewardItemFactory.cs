using TMPro;
using UnityEngine;
using UnityEngine.UI;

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

    public void UpdateRewardItem(GameObject item, int newTotalValue, RewardDataSO reward)
    {
        if (item == null)
        {
            Debug.LogError("Item is null!");
            return;
        }

        TextMeshProUGUI valueText = item.transform.Find("ui_text_reward_value")?.GetComponent<TextMeshProUGUI>();
        if (valueText != null)
        {
            valueText.text = $"+{newTotalValue}";
            valueText.color = reward.GetRarityColor();

            Debug.Log($"Updated item value to: {newTotalValue}");
        }
    }

    private void SetupRewardItem(GameObject item, int value, RewardDataSO reward)
    {
        Debug.Log($"SetupRewardItem: {reward.rewardName}, Value: {value}");

        Image iconImage = item.transform.Find("ui_image_reward_icon")?.GetComponent<Image>();
        if (iconImage != null && reward.icon != null)
        {
            iconImage.sprite = reward.icon;
            iconImage.SetNativeSize();
        }

        TextMeshProUGUI valueText = item.transform.Find("ui_text_reward_value")?.GetComponent<TextMeshProUGUI>();
        if (valueText != null)
        {
            valueText.text = $"+{value}";
            valueText.color = reward.GetRarityColor();
        }
    }
}