using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

/// <summary>
/// Ana menü panel'i
/// Play, Settings, Exit butonlarýný içerir
/// </summary>
public class MainMenuPanel : BasePanel
{
    [Header("Buttons")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button exitButton;

    #region Initialization
    public override void Initialize()
    {
        base.Initialize();

        // Buton event'lerini baðla
        if (playButton != null)
            playButton.onClick.AddListener(OnPlayClicked);

        if (settingsButton != null)
            settingsButton.onClick.AddListener(OnSettingsClicked);

        if (exitButton != null)
            exitButton.onClick.AddListener(OnExitClicked);
    }

    private void OnDestroy()
    {
        // Event'leri temizle
        if (playButton != null)
            playButton.onClick.RemoveListener(OnPlayClicked);

        if (settingsButton != null)
            settingsButton.onClick.RemoveListener(OnSettingsClicked);

        if (exitButton != null)
            exitButton.onClick.RemoveListener(OnExitClicked);
    }
    #endregion

    #region Button Callbacks
    private void OnPlayClicked()
    {
        Debug.Log("Play button clicked");
        GameManager.Instance.StartGame();
    }

    private void OnSettingsClicked()
    {
        Debug.Log("Settings button clicked");
        // Settings panel aç (opsiyonel)
    }

    private void OnExitClicked()
    {
        Debug.Log("Exit button clicked");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }
    #endregion
}
