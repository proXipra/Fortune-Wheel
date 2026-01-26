using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Tüm UI panel'lerini yönetir
/// Panel açma/kapama iþlemlerini koordine eder
/// </summary>
public class UIManager : MonoBehaviour
{
    [Header("Panel References")]
    [SerializeField] private MainMenuPanel mainMenuPanel;
    [SerializeField] private GameplayPanel gameplayPanel;
    [SerializeField] private ResultPanel resultPanel;

    #region Initialization
    public void Initialize()
    {
        // Panel'leri baþlat
        mainMenuPanel?.Initialize();
        gameplayPanel?.Initialize();
        resultPanel?.Initialize();

        GameManager.Instance.OnGameOver += () => ShowResult(true, 1);

        // Baþlangýçta sadece ana menü açýk
        ShowMainMenu();

        Debug.Log("UIManager initialized");
        //GameManager.Instance.StartGame();
        Debug.Log("Game is started!");
    }
    #endregion

    #region Panel Management
    /// <summary>
    /// Ana menüyü göster
    /// </summary>
    public void ShowMainMenu()
    {
        mainMenuPanel?.Show();
        gameplayPanel?.Hide();
        resultPanel?.Hide();
    }

    /// <summary>
    /// Oyun ekranýný göster
    /// </summary>
    public void ShowGameplay()
    {
        mainMenuPanel?.Hide();
        gameplayPanel?.Show();
        resultPanel?.Hide();
    }

    /// <summary>
    /// Sonuç ekranýný göster
    /// </summary>
    public void ShowResult(bool isWin, int totalValue)
    {
        resultPanel?.Show(isWin, totalValue);
        // Gameplay panel açýk kalýr, result üstüne gelir
    }

    /// <summary>
    /// Tüm panel'leri gizle
    /// </summary>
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
