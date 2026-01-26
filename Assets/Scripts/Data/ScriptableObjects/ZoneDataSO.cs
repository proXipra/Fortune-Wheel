using UnityEngine;
using System.Collections.Generic;
using Unity.Collections;

[CreateAssetMenu(fileName = "New Zone", menuName = "Wheel Of Fortune/Zone Data")]
public class ZoneDataSO : ScriptableObject
{
    [Header("Zone Info")]
    [Tooltip("Zone numarasý")]
    public int zoneNumber = 1;

    [Tooltip("Zone tipi (otomatik hesaplanýr)")]
    [ReadOnly]
    public ZoneType zoneType;

    [Header("Wheel Configuration - 8 Slices Fixed")]
    [Tooltip("8 slice için ödül daðýlýmý (max 8 eleman)")]
    [SerializeField]
    private List<SliceData> slices = new List<SliceData>(8);

    [Header("Visual")]
    [Tooltip("Wheel arkaplan rengi")]
    public Color wheelColor = Color.white;

    [Tooltip("Wheel arkaplan sprite'ý")]
    public Sprite wheelBackground;

    public List<SliceData> Slices => slices;

    public void CalculateZoneType()
    {
        if (zoneNumber % 30 == 0)
            zoneType = ZoneType.Super;
        else if (zoneNumber % 5 == 0)
            zoneType = ZoneType.Safe;
        else
            zoneType = ZoneType.Normal;
    }

    public bool HasBomb()
    {
        return zoneType == ZoneType.Normal;
    }

    private void OnValidate()
    {
        CalculateZoneType();

        if (slices.Count > 8)
        {
            slices.RemoveRange(8, slices.Count - 8);
            Debug.LogWarning($"Zone {zoneNumber}: Slice count limited to 8!");
        }

        while (slices.Count < 8)
        {
            slices.Add(new SliceData());
        }
    }
}

[System.Serializable]
public class SliceData
{
    [Tooltip("Bu slice bomba mý?")]
    public bool isBomb;

    [Tooltip("Bu slice'ýn ödülü (bomba deðilse)")]
    public RewardDataSO reward;

    [Tooltip("Slice görsel rengi")]
    public Color sliceColor = Color.white;

    [Tooltip("Bu slice'ýn çýkma olasýlýðý (aðýrlýk) - Yüksek deðer = Daha sýk çýkar")]
    [Range(0.1f, 100f)]
    public float spinChance = 10f;
}

