using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;


/// <summary>
/// Sonuç ekraný
/// Kazandýn/Kaybettin mesajý ve butonlar
/// </summary>
public class ResultPanel : BasePanel
{
    [Header("Result Display")]
    [SerializeField] private TextMeshProUGUI resultTitleText;
    [SerializeField] private TextMeshProUGUI resultValueText;
    [SerializeField] private GameObject winVisuals;
    [SerializeField] private GameObject loseVisuals;

    private Button restartButton;
    private Button exitButton;

    private bool isWin;
    private int totalValue;
    private Tween tween;

    #region Initialization
    public override void Initialize()
    {
        base.Initialize();

        // Buton event'lerini baðla
        if (restartButton != null)
            restartButton.onClick.AddListener(OnRestartClicked);

        if (exitButton != null)
            exitButton.onClick.AddListener(OnMenuClicked);

        // Baþlangýçta gizli
        HideImmediate();
    }

    private void OnDestroy()
    {
        if (restartButton != null)
            restartButton.onClick.RemoveListener(OnRestartClicked);

        if (exitButton != null)
            exitButton.onClick.RemoveListener(OnMenuClicked);
    }
    #endregion

    #region Show/Hide
    /// <summary>
    /// Sonuç panel'ini göster
    /// </summary>
    public void Show(bool win, int value)
    {
        isWin = win;
        totalValue = value;

        UpdateDisplay();
        tween.Kill();
        tween = transform.DOScale(1f, .5f);
        base.Show();
    }

    public override void Hide()
    {
        base.Hide();
        tween.Kill();
        tween = transform.DOScale(1f, .5f);
    }

    /// <summary>
    /// Ekraný güncelle
    /// </summary>
    private void UpdateDisplay()
    {
        if (isWin)
        {
            // Kazandýn!
            if (resultTitleText != null)
            {
                resultTitleText.text = "CONGRATULATIONS!";
                resultTitleText.color = Color.yellow;
            }

            if (resultValueText != null)
                resultValueText.text = $"You won: {totalValue}";

            if (winVisuals != null)
                winVisuals.SetActive(true);

            if (loseVisuals != null)
                loseVisuals.SetActive(false);
        }
        else
        {
            // Kaybettin!
            if (resultTitleText != null)
            {
                resultTitleText.text = "GAME OVER!";
                resultTitleText.color = Color.red;
            }

            if (resultValueText != null)
                resultValueText.text = "You hit the bomb!";

            if (winVisuals != null)
                winVisuals.SetActive(false);

            if (loseVisuals != null)
                loseVisuals.SetActive(true);
        }
    }
    #endregion

    #region Button Callbacks
    private void OnRestartClicked()
    {
        Hide();
        GameManager.Instance.RestartGame();
    }

    private void OnMenuClicked()
    {
        Hide();
        Application.Quit(); 
    }
    #endregion

    private void OnValidate()
    {
        // Tüm child'larý recursive olarak ara
        restartButton = FindButtonByName("ui_panel_result_restart_button");
        exitButton = FindButtonByName("ui_panel_result_exit_button");
        //leaveButton = FindButtonByName("ui_button_leave");
        //restartButton = FindButtonByName("ui_button_restart");
    }

    private Button FindButtonByName(string buttonName)
    {
        // GetComponentsInChildren tüm alt hierarchy'yi tarar
        Button[] allButtons = GetComponentsInChildren<Button>(true);

        foreach (Button btn in allButtons)
        {
            if (btn.gameObject.name == buttonName)
            {
                return btn;
            }
        }

        Debug.LogWarning($"Button '{buttonName}' not found!");
        return null;
    }
}
