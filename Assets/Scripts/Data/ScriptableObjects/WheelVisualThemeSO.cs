using UnityEngine;

/// <summary>
/// Zone tipine göre wheel görsel temasý
/// </summary>
[CreateAssetMenu(fileName = "WheelVisualTheme", menuName = "Wheel Of Fortune/Wheel Visual Theme")]
public class WheelVisualThemeSO : ScriptableObject
{
    [Header("Wheel Assets")]
    [Tooltip("Çark arkaplan sprite'ý")]
    public Sprite wheelSpinnerSprite;

    [Header("Indicator Assets")]
    [Tooltip("Ýbre/pointer sprite'ý")]
    public Sprite indicatorSprite;

}