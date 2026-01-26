using UnityEngine;
using UnityEngine.UI;


public class UIManager : MonoBehaviour
{
    [Header("Panel References")]
    [SerializeField] private MainMenuPanel mainMenuPanel;
    [SerializeField] private GameplayPanel gameplayPanel;
    [SerializeField] private ResultPanel resultPanel;

    #region Initialization
    public void Initialize()
    {
        mainMenuPanel?.Initialize();
        gameplayPanel?.Initialize();
        resultPanel?.Initialize();

        GameManager.Instance.OnGameOver += () => ShowResult(true, 1);

        ShowMainMenu();

        Debug.Log("UIManager initialized");
        Debug.Log("Game is started!");
    }
    #endregion

    #region Panel Management
    public void ShowMainMenu()
    {
        mainMenuPanel?.Show();
        gameplayPanel?.Hide();
        resultPanel?.Hide();
    }

    public void ShowGameplay()
    {
        mainMenuPanel?.Hide();
        gameplayPanel?.Show();
        resultPanel?.Hide();
    }

    public void ShowResult(bool isWin, int totalValue)
    {
        resultPanel?.Show(isWin, totalValue);
    }

    public void HideAllPanels()
    {
        mainMenuPanel?.Hide();
        gameplayPanel?.Hide();
        resultPanel?.Hide();
    }
    #endregion

    #region Public Accessors
    public GameplayPanel GetGameplayPanel() => gameplayPanel;
    public MainMenuPanel GetMainMenuPanel() => mainMenuPanel;
    public ResultPanel GetResultPanel() => resultPanel;
    #endregion
}
