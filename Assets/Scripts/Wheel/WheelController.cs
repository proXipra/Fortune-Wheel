using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;
using System;
using Unity.Burst.CompilerServices;
using UnityEngine.UI;

/// <summary>
/// Wheel of Fortune çarkını kontrol eder
/// WheelManager ile uyumlu event-based yapı
/// </summary>
public class WheelController : MonoBehaviour
{
    [Header("Wheel Settings")]
    [SerializeField] private Transform wheelTransform;
    [SerializeField] private List<WheelSliceView> slices = new List<WheelSliceView>();

    [Header("Visual Components")] // ← YENİ
    [SerializeField] private Image wheelBackgroundImage;  // Çark arkaplan image
    [SerializeField] private Image indicatorImage;        // İbre image
    [SerializeField] private Image glowEffectImage;       // Glow efekti (opsiyonel)

    [Header("Visual Themes")] // ← YENİ
    [SerializeField] private WheelVisualThemeSO normalTheme;
    [SerializeField] private WheelVisualThemeSO safeTheme;
    [SerializeField] private WheelVisualThemeSO superTheme;

    [Header("Spin Settings")]
    [SerializeField] private float spinDuration = 3f;
    [SerializeField] private int minRotations = 3;
    [SerializeField] private int maxRotations = 5;
    [SerializeField] private Ease spinEase = Ease.OutQuart;

    [Header("Angle Calibration")]
    [SerializeField] private float slice0CalibrationAngle = 0f;
    [SerializeField] private bool isClockwise = false;

    // Events
    public event Action<int> OnSpinComplete;

    private bool isSpinning = false;
    private int sliceCount;
    private float anglePerSlice;
    private ZoneDataSO currentZoneData;
    private WheelConfigurationSO wheelConfig;

    #region Initialization
    private void Start()
    {
        if (slices.Count > 0)
        {
            sliceCount = slices.Count;
            anglePerSlice = 360f / sliceCount;
        }
    }
    #endregion

    #region Setup
    public void SetupWheel(ZoneDataSO zoneData, WheelConfigurationSO config)
    {
        if (zoneData == null)
        {
            Debug.LogError("ZoneData is null!");
            return;
        }

        currentZoneData = zoneData;
        wheelConfig = config;
        sliceCount = currentZoneData.Slices.Count;
        anglePerSlice = 360f / sliceCount;

        SetupSlices();

        // Visual temayı uygula ← YENİ
        ApplyVisualTheme(zoneData.zoneType);

        Debug.Log($"Wheel setup: {sliceCount} slices, Zone: {zoneData.zoneType}");
    }

    private void SetupSlices()
    {
        if (currentZoneData == null)
        {
            Debug.LogWarning("Zone Data yok, slice'lar güncellenemiyor.");
            return;
        }

        if (slices.Count != sliceCount)
        {
            Debug.LogWarning($"Slice count mismatch! View slices: {slices.Count}, Data slices: {sliceCount}");
        }

        for (int i = 0; i < slices.Count && i < sliceCount; i++)
        {
            if (slices[i] != null)
            {
                slices[i].Setup(currentZoneData.Slices[i], i);
            }
        }
    }
    #endregion

    #region Visual Theme System ← YENİ BÖLÜM
    /// <summary>
    /// Zone tipine göre visual temayı uygula
    /// </summary>
    private void ApplyVisualTheme(ZoneType zoneType)
    {
        WheelVisualThemeSO theme = GetThemeForZone(zoneType);

        if (theme == null)
        {
            Debug.LogWarning($"No theme found for {zoneType}");
            return;
        }

        // Wheel arkaplanını güncelle
        if (wheelBackgroundImage != null)
        {
            if (theme.wheelSpinnerSprite != null)
            {
                wheelBackgroundImage.sprite = theme.wheelSpinnerSprite;
            }
        }

        // İbreyi güncelle
        if (indicatorImage != null)
        {
            if (theme.indicatorSprite != null)
            {
                indicatorImage.sprite = theme.indicatorSprite;
            }
        }

        Debug.Log($"Applied visual theme: {zoneType}");
    }

    /// <summary>
    /// Zone tipine göre temayı döndür
    /// </summary>
    private WheelVisualThemeSO GetThemeForZone(ZoneType zoneType)
    {
        return zoneType switch
        {
            ZoneType.Normal => normalTheme,
            ZoneType.Safe => safeTheme,
            ZoneType.Super => superTheme,
            _ => normalTheme
        };
    }
    #endregion

    #region Spin Logic
    // ... Mevcut spin kodun aynen kalacak ...
    public void Spin()
    {
        if (isSpinning)
        {
            Debug.LogWarning("Wheel is already spinning!");
            return;
        }

        if (slices.Count == 0)
        {
            Debug.LogError("No slices found!");
            return;
        }

        int targetSliceIndex;

        if (currentZoneData != null)
        {
            targetSliceIndex = SelectWeightedRandomSlice();
        }
        else
        {
            targetSliceIndex = UnityEngine.Random.Range(0, slices.Count);
            Debug.LogWarning("Zone data yok, basit rastgele seçim yapılıyor.");
        }

        SpinToSlice(targetSliceIndex);
    }

    private void SpinToSlice(int targetSliceIndex)
    {
        if (targetSliceIndex < 0 || targetSliceIndex >= sliceCount)
        {
            Debug.LogError($"Invalid slice index: {targetSliceIndex}");
            return;
        }

        isSpinning = true;
        ClearAllHighlights();

        float targetAngle = CalculateTargetAngle(targetSliceIndex);
        int rotations = UnityEngine.Random.Range(minRotations, maxRotations + 1);
        float finalAngle = (rotations * 360f) + targetAngle;

        Debug.Log($"[SPIN] Target Slice: {targetSliceIndex}, Target Angle: {targetAngle:F1}°, Final: {finalAngle:F1}°");

        wheelTransform.DORotate(new Vector3(0, 0, finalAngle), spinDuration, RotateMode.FastBeyond360)
            .SetEase(spinEase)
            .OnComplete(() =>
            {
                isSpinning = false;

                if (targetSliceIndex < slices.Count)
                {
                    slices[targetSliceIndex].Highlight();
                }

                float finalZ = wheelTransform.eulerAngles.z;
                Debug.Log($"[STOPPED] Final Z Rotation: {finalZ:F1}° (Target was Slice {targetSliceIndex})");

                OnSpinComplete?.Invoke(targetSliceIndex);
            });
    }

    private int SelectWeightedRandomSlice()
    {
        float totalWeight = 0f;
        foreach (var slice in currentZoneData.Slices)
        {
            totalWeight += slice.spinChance;
        }

        float randomValue = UnityEngine.Random.Range(0f, totalWeight);
        float currentWeight = 0f;

        for (int i = 0; i < currentZoneData.Slices.Count; i++)
        {
            currentWeight += currentZoneData.Slices[i].spinChance;
            if (randomValue <= currentWeight)
            {
                return i;
            }
        }

        return UnityEngine.Random.Range(0, sliceCount);
    }

    private float CalculateTargetAngle(int sliceIndex)
    {
        float targetAngle = slice0CalibrationAngle;

        if (isClockwise)
        {
            targetAngle -= (sliceIndex * anglePerSlice);
        }
        else
        {
            targetAngle += (sliceIndex * anglePerSlice);
        }

        targetAngle = targetAngle % 360f;
        if (targetAngle < 0) targetAngle += 360f;

        Debug.Log($"Slice {sliceIndex}: Base={slice0CalibrationAngle:F1}°, Offset={(sliceIndex * anglePerSlice):F1}°, Final={targetAngle:F1}°");

        return targetAngle;
    }
    #endregion

    #region Highlight Management
    public void ClearAllHighlights()
    {
        foreach (var slice in slices)
        {
            if (slice != null)
            {
                slice.ClearHighlight();
            }
        }
    }
    #endregion

    #region Public Queries
    public bool IsSpinning()
    {
        return isSpinning;
    }

    public WheelSliceView GetSlice(int index)
    {
        if (index >= 0 && index < slices.Count)
        {
            return slices[index];
        }
        return null;
    }
    #endregion

    #region Editor Helpers & Calibration
    [ContextMenu("Auto Find Slices")]
    private void AutoFindSlices()
    {
        slices.Clear();
        slices.AddRange(GetComponentsInChildren<WheelSliceView>());
        Debug.Log($"Found {slices.Count} slices");

        sliceCount = slices.Count;
        if (sliceCount > 0)
        {
            anglePerSlice = 360f / sliceCount;
        }
    }

    [ContextMenu("READ CURRENT ROTATION (for calibration)")]
    private void ReadCurrentRotation()
    {
        if (wheelTransform != null)
        {
            float currentZ = wheelTransform.eulerAngles.z;
            Debug.Log($"═══════════════════════════════════════");
            Debug.Log($"CURRENT WHEEL Z ROTATION: {currentZ:F2}°");
            Debug.Log($"Eğer şu an Slice 0 ibreye hizalıysa,");
            Debug.Log($"'Slice 0 Calibration Angle' değerini {currentZ:F2} yapın!");
            Debug.Log($"═══════════════════════════════════════");
        }
    }

    [ContextMenu("Test Spin to Slice 0")]
    private void TestSpinToSlice0()
    {
        TestSpinToIndex(0);
    }

    [ContextMenu("Test Spin to Slice 1")]
    private void TestSpinToSlice1()
    {
        TestSpinToIndex(1);
    }

    [ContextMenu("Test Spin to Slice 2")]
    private void TestSpinToSlice2()
    {
        TestSpinToIndex(2);
    }

    [ContextMenu("Test Spin Randomized")]
    private void TestSpinRandomized()
    {
        int r = UnityEngine.Random.Range(0, WheelConstants.SLICE_COUNT);
        TestSpinToIndex(r);
    }

    private void TestSpinToIndex(int index)
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning("Test Spin sadece Play Mode'da çalışır!");
            return;
        }

        if (isSpinning)
        {
            Debug.LogWarning("Çark zaten dönüyor!");
            return;
        }

        if (slices.Count == 0)
        {
            Debug.LogError("Slice bulunamadı!");
            return;
        }

        if (sliceCount == 0)
        {
            sliceCount = slices.Count;
            anglePerSlice = 360f / sliceCount;
        }

        Debug.Log($"═══ TEST SPIN: Slice {index} ═══");
        SpinToSlice(index);
    }

    private void OnValidate()
    {
        if (wheelTransform == null)
        {
            wheelTransform = transform;
        }

        if (slices.Count > 0 && sliceCount != slices.Count)
        {
            sliceCount = slices.Count;
            anglePerSlice = 360f / sliceCount;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (wheelTransform == null) return;

        Vector3 center = wheelTransform.position;
        float radius = 100f;

        // Mevcut rotasyonu göster
        float currentRotation = Application.isPlaying ? wheelTransform.eulerAngles.z : 0f;

        // Her slice için çizgi çek
        if (sliceCount > 0)
        {
            for (int i = 0; i < sliceCount; i++)
            {
                // Slice sınırları
                float boundaryAngle = (i * anglePerSlice);
                if (!isClockwise) boundaryAngle = -boundaryAngle;
                boundaryAngle += slice0CalibrationAngle + currentRotation;

                float rad = boundaryAngle * Mathf.Deg2Rad;
                Vector3 dir = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0);

                Gizmos.color = new Color(1f, 1f, 0f, 0.5f);
                Gizmos.DrawLine(center, center + dir * radius);

                // Slice merkezi
                float centerAngle = boundaryAngle + (anglePerSlice / 2f);
                if (!isClockwise) centerAngle = boundaryAngle - (anglePerSlice / 2f);

                float centerRad = centerAngle * Mathf.Deg2Rad;
                Vector3 centerDir = new Vector3(Mathf.Cos(centerRad), Mathf.Sin(centerRad), 0);

                Gizmos.color = Color.green;
                Gizmos.DrawLine(center, center + centerDir * (radius * 0.8f));
                Gizmos.DrawSphere(center + centerDir * (radius * 0.8f), 0.1f);

                // Index numarası (sadece ilk 3 slice)
                if (i < 3)
                {
#if UNITY_EDITOR
                    UnityEditor.Handles.Label(center + centerDir * (radius * 0.9f), $"S{i}");
#endif
                }
            }
        }

        // İbre pozisyonunu göster (yukarı - kırmızı ok)
        Gizmos.color = Color.red;
        Vector3 needleDir = new Vector3(0, 1, 0); // Yukarı yön
        Gizmos.DrawLine(center, center + needleDir * (radius * 1.2f));
        Gizmos.DrawSphere(center + needleDir * (radius * 1.2f), 0.15f);
    }
    #endregion
}