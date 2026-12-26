using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayScreen : Window
{
    [SerializeField] private Button _restartButton;
    [SerializeField] private Button _mainMenuButton;
    [SerializeField] private Button _settingsButton;
    
    public event Action RestartButtonClicked;
    public event Action MainMenuButtonClicked;
    public event Action SettingsButtonClicked;

    private void OnEnable()
    {
        _restartButton.onClick.AddListener(HandleRestartButtonClick);
        _mainMenuButton.onClick.AddListener(HandleMainMenuButtonClick);
        _settingsButton.onClick.AddListener(HandleSettingsButtonClick);
        
    }

    private void OnDisable()
    {
        _restartButton.onClick.RemoveListener(HandleRestartButtonClick);
        _mainMenuButton.onClick.RemoveListener(HandleMainMenuButtonClick);
        _settingsButton.onClick.RemoveListener(HandleSettingsButtonClick);
    }
    
    private void HandleRestartButtonClick()
    {
        RestartButtonClicked?.Invoke();
    }
    
    private void HandleMainMenuButtonClick()
    {
        MainMenuButtonClicked?.Invoke();
    }

    private void HandleSettingsButtonClick()
    {
        SettingsButtonClicked?.Invoke();
    }
}
