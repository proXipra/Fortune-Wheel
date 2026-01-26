using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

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

    private SliceData currentSliceData;
    private int sliceIndex;
    private bool isHighlighted = false;

    #region Setup
    public void Setup(SliceData sliceData, int index)
    {
        currentSliceData = sliceData;
        sliceIndex = index;
        Debug.Log("Setup in WheelSliceView called!");

        UpdateVisual();
    }

    private void UpdateVisual()
    {
        if (currentSliceData == null)
        {
            Debug.LogWarning($"Slice {sliceIndex}: Slice data is null!");
            return;
        }

        if (sliceBackgroundImage != null)
        {
            sliceBackgroundImage.color = currentSliceData.sliceColor;
        }

        if (currentSliceData.isBomb)
        {
            SetupBombVisual();
        }
        else
        {
            SetupRewardVisual();
        }

        if (highlightEffect != null)
        {
            highlightEffect.SetActive(false);
        }
    }

    private void SetupBombVisual()
    {
        Debug.Log("Bomb visual is setting up");
        if (bombIcon != null)
        {
            bombIcon.SetActive(true);
        }

        if (rewardIconImage != null)
        {
            rewardIconImage.gameObject.SetActive(false);
        }

        if (rewardText != null)
        {
            rewardText.gameObject.SetActive(false);
        }

        if (sliceBackgroundImage != null)
        {
            sliceBackgroundImage.color = bombColor;
        }
    }

    private void SetupRewardVisual()
    {
        if (bombIcon != null)
        {
            bombIcon.SetActive(false);
        }

        if (currentSliceData.reward == null)
        {
            Debug.LogError($"Slice {sliceIndex}: No reward assigned!");
            return;
        }

        Debug.Log($"Slice {sliceIndex}: Setting up reward '{currentSliceData.reward.rewardName}', Icon={currentSliceData.reward.icon != null}");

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

        if (rewardText != null)
        {
            rewardText.gameObject.SetActive(true);
            rewardText.text = $"{currentSliceData.reward.value}";
            rewardText.color = currentSliceData.reward.GetRarityColor();
        }
    }
    #endregion

    #region Highlight Effects

    public void Highlight()
    {
        if (isHighlighted) return;

        isHighlighted = true;

        if (highlightEffect != null)
        {
            highlightEffect.SetActive(true);
        }

        transform.DOScale(Vector3.one * highlightScale, highlightDuration)
            .SetEase(Ease.OutBack)
            .SetLoops(2, LoopType.Yoyo);

        if (sliceBackgroundImage != null)
        {
            sliceBackgroundImage.DOFade(1f, highlightDuration * 0.5f)
                .SetLoops(4, LoopType.Yoyo);
        }
    }

    public void ClearHighlight()
    {
        if (!isHighlighted) return;

        isHighlighted = false;

        transform.DOKill();
        if (sliceBackgroundImage != null)
        {
            sliceBackgroundImage.DOKill();
        }

        transform.localScale = Vector3.one;

        if (highlightEffect != null)
        {
            highlightEffect.SetActive(false);
        }

        if (sliceBackgroundImage != null && currentSliceData != null)
        {
            sliceBackgroundImage.color = currentSliceData.isBomb ? bombColor : currentSliceData.sliceColor;
        }
    }
    #endregion

    #region Public Queries
    public bool IsBomb()
    {
        return currentSliceData != null && currentSliceData.isBomb;
    }

    public RewardDataSO GetReward()
    {
        return currentSliceData?.reward;
    }

    public int GetSliceIndex()
    {
        return sliceIndex;
    }
    #endregion

    #region Editor Helpers
    private void OnValidate()
    {
        if (sliceBackgroundImage == null)
        {
            sliceBackgroundImage = GetComponent<Image>();
        }
    }
    #endregion
}
