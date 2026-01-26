using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class ResultPanel : BasePanel
{
    [Header("Result Display")]
    [SerializeField] private TextMeshProUGUI resultTitleText;
    [SerializeField] private TextMeshProUGUI resultValueText;
    [SerializeField] private GameObject winVisuals;
    [SerializeField] private GameObject loseVisuals;

    [SerializeField] private Button restartButton;
    [SerializeField] private Button exitButton;

    private bool isWin;
    private int totalValue;
    private Tween tween;

    #region Initialization
    public override void Initialize()
    {
        base.Initialize();

        if (restartButton != null)
            restartButton.onClick.AddListener(OnRestartClicked);

        if (exitButton != null)
            exitButton.onClick.AddListener(OnMenuClicked);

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
    private void UpdateDisplay()
    {
        if (isWin)
        {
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
        restartButton = FindButtonByName("ui_panel_result_restart_button");
        exitButton = FindButtonByName("ui_panel_result_exit_button");
    }

    private Button FindButtonByName(string buttonName)
    {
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
