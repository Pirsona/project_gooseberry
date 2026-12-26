
using System;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private MainMenuScreen _mainMenuScreen;
    [SerializeField] private VictoryScreen _victoryScreen;
    [SerializeField] private PlayScreen _playScreen;
    [SerializeField] private SettingScreen _settingScreen;

    public event Action PlayClicked;
    public event Action RestartClicked;
    public event Action NextLevelClicked;
    public event Action ReturnMainMenuClicked;
    public event Action<int> LevelIndexChanged;
    
    private void Awake()
    {
        _mainMenuScreen.OnPlayClicked += HandlePlayClicked;
        _mainMenuScreen.OnSettingsClicked += HandleMainMenuSettingsClicked;
        _mainMenuScreen.OnLevelChanged += HandleLevelChanged;

        _playScreen.RestartButtonClicked += HandleRestartClicked;
        _playScreen.MainMenuButtonClicked += HandleReturnMainMenuClicked;
        _playScreen.SettingsButtonClicked += HandlePlaySettingsClicked;

        _settingScreen.OnCloseButtonClick += HandleCloseSettings;

        _victoryScreen.NextLevelClicked += HandleNextLevelClicked;
        _victoryScreen.TryAgainClicked += HandleRestartClicked;
    }

    private void OnDestroy()
    {
        _mainMenuScreen.OnPlayClicked -= HandlePlayClicked;
        _mainMenuScreen.OnSettingsClicked -= HandleMainMenuSettingsClicked;
        _mainMenuScreen.OnLevelChanged -= HandleLevelChanged;
        
        _playScreen.RestartButtonClicked -= HandleRestartClicked;
        _playScreen.MainMenuButtonClicked -= HandleReturnMainMenuClicked;
        _playScreen.SettingsButtonClicked -= HandlePlaySettingsClicked;

        _settingScreen.OnCloseButtonClick -= HandleCloseSettings;

        _victoryScreen.NextLevelClicked -= HandleNextLevelClicked;
        _victoryScreen.TryAgainClicked -= HandleRestartClicked;
    }
    
    public void InitializeLevelSelection(int levelCount)
    {
        _mainMenuScreen.InitializeLevelSelection(levelCount);
    }
    
    

    public void ShowMainMenu()
    {
        HideAllWindows();
        _mainMenuScreen.Show();
    }

    public void ShowPlayScreen()
    {
        HideAllWindows();
        _playScreen.Show();
    }

    public void ShowVictoryScreen()
    {
        HideAllWindows();
        _victoryScreen.Show();
    }

    private void HandleLevelChanged(int levelIndex)
    {
        LevelIndexChanged?.Invoke(levelIndex);
    }
    
    private void ShowSettings(Window previousScreen)
    {
        _settingScreen.Show();
    }

    private void HandleCloseSettings()
    {
        _settingScreen.Hide();
    }

    private void HideAllWindows()
    {
        _mainMenuScreen.Hide();
        _victoryScreen.Hide();
        _playScreen.Hide();
        _settingScreen.Hide();
    }

    private void HandlePlayClicked()
    {
        PlayClicked?.Invoke();
    }

    private void HandleRestartClicked()
    {
        RestartClicked?.Invoke();
    }

    private void HandleNextLevelClicked()
    {
        NextLevelClicked?.Invoke();
    }

    private void HandleReturnMainMenuClicked()
    {
        ReturnMainMenuClicked?.Invoke();
    }

    private void HandleMainMenuSettingsClicked()
    {
        ShowSettings(_mainMenuScreen);
    }

    private void HandlePlaySettingsClicked()
    {
        ShowSettings(_playScreen);
    }
    
    
}
