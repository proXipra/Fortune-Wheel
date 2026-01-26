using UnityEngine;

[CreateAssetMenu(fileName = "New Reward", menuName = "Wheel Of Fortune/Reward Data")]
public class RewardDataSO : ScriptableObject
{
    [Header("Reward Identity")]
    [Tooltip("Benzersiz ödül ID'si")]
    public string rewardID;
        
    [Tooltip("Ödül görünen adý")]
    public string rewardName;

    [Header("Reward Properties")]
    [Tooltip("Ödül tipi")]
    public RewardType rewardType;
        
    [Tooltip("Ödül deðeri")]
    [Min(0)]
    public int value;
        
    [Tooltip("Ödül nadir derecesi")]
    public Rarity rarity;

    [Header("Visual")]
    [Tooltip("Ödül ikonu")]
    public Sprite icon;
        
    [Tooltip("Ödül rengi")]
    public Color color = Color.white;

    [Header("Optional")]
    [Tooltip("Ödül açýklamasý")]
    [TextArea(2, 4)]
    public string description;

    public Color GetRarityColor()
    {
        return rarity switch
        {
            Rarity.Common => new Color(0.7f, 0.7f, 0.7f), 
            Rarity.Rare => new Color(0.2f, 0.5f, 1f),    
            Rarity.Epic => new Color(0.6f, 0.2f, 0.8f),  
            Rarity.Legendary => new Color(1f, 0.8f, 0f), 
            _ => Color.white
        };
    }

    private void OnValidate()
    {
        if (string.IsNullOrEmpty(rewardID))
        {
            rewardID = $"reward_{name}_{System.Guid.NewGuid().ToString().Substring(0, 8)}";
        }
    }
}