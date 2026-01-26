using UnityEngine;
using DG.Tweening;


public abstract class BasePanel : MonoBehaviour
{
    [Header("Base Panel Settings")]
    [SerializeField] protected CanvasGroup canvasGroup;
    [SerializeField] protected float fadeDuration = 0.3f;

    protected bool isVisible = false;

    #region Lifecycle
    protected virtual void Awake()
    {
        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
        }
    }

    public virtual void Initialize()
    {
    }
    #endregion

    #region Show/Hide
    public virtual void Show()
    {
        if (isVisible) return;

        gameObject.SetActive(true);
        isVisible = true;

        canvasGroup.DOKill();
        canvasGroup.alpha = 0;
        canvasGroup.DOFade(1f, fadeDuration);

        OnShown();
    }

    public virtual void Hide()
    {
        if (!isVisible) return;

        isVisible = false;

        canvasGroup.DOKill();
        canvasGroup.DOFade(0f, fadeDuration)
            .OnComplete(() => gameObject.SetActive(false));

        OnHidden();
    }

    public virtual void ShowImmediate()
    {
        gameObject.SetActive(true);
        canvasGroup.alpha = 1;
        isVisible = true;
        OnShown();
    }

    public virtual void HideImmediate()
    {
        gameObject.SetActive(false);
        canvasGroup.alpha = 0;
        isVisible = false;
        OnHidden();
    }
    #endregion

    #region Virtual Events
    protected virtual void OnShown()
    {
    }

    protected virtual void OnHidden()
    {
    }
    #endregion

    #region Queries
    public bool IsVisible() => isVisible;
    #endregion
}
