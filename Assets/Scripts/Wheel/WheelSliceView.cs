using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;


/// <summary>
/// Wheel'daki tek bir slice'ýn görsel temsilini yönetir
/// Her slice için reward icon, text ve highlight efektlerini içerir
/// </summary>
public class WheelSliceView : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image sliceBackgroundImage;
    [SerializeField] private Image rewardIconImage;
    [SerializeField] private TextMeshProUGUI rewardText;
    [SerializeField] private GameObject highlightEffect;

    [Header("Bomb Visual")]
    [SerializeField] private GameObject bombIcon;
    [SerializeField] private Color bombColor = Color.red;

    [Header("Highlight Settings")]
    [SerializeField] private float highlightDuration = 0.5f;
    [SerializeField] private float highlightScale = 1.1f;

    // Private fields
    private SliceData currentSliceData;
    private int sliceIndex;
    private bool isHighlighted = false;

    #region Setup
    /// <summary>
    /// Slice'ý slice data'ya göre ayarlar
    /// </summary>
    public void Setup(SliceData sliceData, int index)
    {
        currentSliceData = sliceData;
        sliceIndex = index;
        Debug.Log("Setup in WheelSliceView called!");

        UpdateVisual();
    }

    /// <summary>
    /// Görsel elemanlarý günceller
    /// </summary>
    private void UpdateVisual()
    {
        if (currentSliceData == null)
        {
            Debug.LogWarning($"Slice {sliceIndex}: Slice data is null!");
            return;
        }

        // Arkaplan rengini ayarla
        if (sliceBackgroundImage != null)
        {
            sliceBackgroundImage.color = currentSliceData.sliceColor;
        }

        // Bomba mý yoksa ödül mü?
        if (currentSliceData.isBomb)
        {
            SetupBombVisual();
        }
        else
        {
            SetupRewardVisual();
        }

        // Highlight'ý kapat
        if (highlightEffect != null)
        {
            highlightEffect.SetActive(false);
        }
    }

    /// <summary>
    /// Bomba görselini ayarlar
    /// </summary>
    private void SetupBombVisual()
    {
        Debug.Log("Bomb visual is setting up");
        // Bomba icon'unu aktif et
        if (bombIcon != null)
        {
            bombIcon.SetActive(true);
        }

        // Reward elemanlarýný gizle
        if (rewardIconImage != null)
        {
            rewardIconImage.gameObject.SetActive(false);
        }

        if (rewardText != null)
        {
            rewardText.gameObject.SetActive(false);
        }

        // Arkaplan rengini bombaya özel yap
        if (sliceBackgroundImage != null)
        {
            sliceBackgroundImage.color = bombColor;
        }
    }

    /// <summary>
    /// Ödül görselini ayarlar
    /// </summary>
    private void SetupRewardVisual()
    {
        // Bomba icon'unu kapat
        if (bombIcon != null)
        {
            bombIcon.SetActive(false);
        }

        // Reward var mý kontrol et
        if (currentSliceData.reward == null)
        {
            Debug.LogError($"Slice {sliceIndex}: No reward assigned!");
            return;
        }

        Debug.Log($"Slice {sliceIndex}: Setting up reward '{currentSliceData.reward.rewardName}', Icon={currentSliceData.reward.icon != null}");

        // Reward icon'unu ayarla
        if (rewardIconImage != null)
        {
            if (currentSliceData.reward.icon != null)
            {
                rewardIconImage.gameObject.SetActive(true);
                rewardIconImage.sprite = currentSliceData.reward.icon;
                rewardIconImage.color = Color.white;
                rewardIconImage.SetNativeSize();
                Debug.Log($"Slice {sliceIndex}: Icon assigned successfully!");
            }
            else
            {
                Debug.LogError($"Slice {sliceIndex}: Reward icon is NULL in RewardDataSO!");
            }
        }
        else
        {
            Debug.LogError($"Slice {sliceIndex}: rewardIconImage component is NULL!");
        }

        // Reward text'ini ayarla
        if (rewardText != null)
        {
            rewardText.gameObject.SetActive(true);
            rewardText.text = $"{currentSliceData.reward.value}";
            rewardText.color = currentSliceData.reward.GetRarityColor();
        }
    }
    #endregion

    #region Highlight Effects
    /// <summary>
    /// Slice'ý vurgular (kazandýðýnda)
    /// </summary>
    public void Highlight()
    {
        if (isHighlighted) return;

        isHighlighted = true;

        // Highlight efektini aktif et
        if (highlightEffect != null)
        {
            highlightEffect.SetActive(true);
        }

        // Scale animasyonu
        transform.DOScale(Vector3.one * highlightScale, highlightDuration)
            .SetEase(Ease.OutBack)
            .SetLoops(2, LoopType.Yoyo);

        // Glow efekti (opsiyonel)
        if (sliceBackgroundImage != null)
        {
            sliceBackgroundImage.DOFade(1f, highlightDuration * 0.5f)
                .SetLoops(4, LoopType.Yoyo);
        }
    }

    /// <summary>
    /// Highlight'ý temizler
    /// </summary>
    public void ClearHighlight()
    {
        if (!isHighlighted) return;

        isHighlighted = false;

        // Tween'leri durdur
        transform.DOKill();
        if (sliceBackgroundImage != null)
        {
            sliceBackgroundImage.DOKill();
        }

        // Normal duruma döndür
        transform.localScale = Vector3.one;

        if (highlightEffect != null)
        {
            highlightEffect.SetActive(false);
        }

        // Rengi orijinal haline döndür
        if (sliceBackgroundImage != null && currentSliceData != null)
        {
            sliceBackgroundImage.color = currentSliceData.isBomb ? bombColor : currentSliceData.sliceColor;
        }
    }
    #endregion

    #region Public Queries
    /// <summary>
    /// Bu slice bomba mý?
    /// </summary>
    public bool IsBomb()
    {
        return currentSliceData != null && currentSliceData.isBomb;
    }

    /// <summary>
    /// Bu slice'ýn ödülünü döndürür
    /// </summary>
    public RewardDataSO GetReward()
    {
        return currentSliceData?.reward;
    }

    /// <summary>
    /// Slice index'ini döndürür
    /// </summary>
    public int GetSliceIndex()
    {
        return sliceIndex;
    }
    #endregion

    #region Editor Helpers
    private void OnValidate()
    {
        // Inspector'da component'leri otomatik bul
        if (sliceBackgroundImage == null)
        {
            sliceBackgroundImage = GetComponent<Image>();
        }
    }
    #endregion
}
