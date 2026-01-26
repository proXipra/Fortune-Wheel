using UnityEngine;
using DG.Tweening;


/// <summary>
/// Tüm panel'lerin base class'ý
/// Ortak Show/Hide/Initialize metodlarýný içerir
/// </summary>
public abstract class BasePanel : MonoBehaviour
{
    [Header("Base Panel Settings")]
    [SerializeField] protected CanvasGroup canvasGroup;
    [SerializeField] protected float fadeDuration = 0.3f;

    protected bool isVisible = false;

    #region Lifecycle
    protected virtual void Awake()
    {
        // CanvasGroup yoksa ekle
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
        // Alt sýnýflar override edebilir
    }
    #endregion

    #region Show/Hide
    /// <summary>
    /// Panel'i göster
    /// </summary>
    public virtual void Show()
    {
        if (isVisible) return;

        gameObject.SetActive(true);
        isVisible = true;

        // Fade in animasyonu
        canvasGroup.DOKill();
        canvasGroup.alpha = 0;
        canvasGroup.DOFade(1f, fadeDuration);

        OnShown();
    }

    /// <summary>
    /// Panel'i gizle
    /// </summary>
    public virtual void Hide()
    {
        if (!isVisible) return;

        isVisible = false;

        // Fade out animasyonu
        canvasGroup.DOKill();
        canvasGroup.DOFade(0f, fadeDuration)
            .OnComplete(() => gameObject.SetActive(false));

        OnHidden();
    }

    /// <summary>
    /// Anýnda göster (animasyonsuz)
    /// </summary>
    public virtual void ShowImmediate()
    {
        gameObject.SetActive(true);
        canvasGroup.alpha = 1;
        isVisible = true;
        OnShown();
    }

    /// <summary>
    /// Anýnda gizle (animasyonsuz)
    /// </summary>
    public virtual void HideImmediate()
    {
        gameObject.SetActive(false);
        canvasGroup.alpha = 0;
        isVisible = false;
        OnHidden();
    }
    #endregion

    #region Virtual Events
    /// <summary>
    /// Panel gösterildiðinde çaðrýlýr
    /// </summary>
    protected virtual void OnShown()
    {
        // Alt sýnýflar override edebilir
    }

    /// <summary>
    /// Panel gizlendiðinde çaðrýlýr
    /// </summary>
    protected virtual void OnHidden()
    {
        // Alt sýnýflar override edebilir
    }
    #endregion

    #region Queries
    public bool IsVisible() => isVisible;
    #endregion
}
