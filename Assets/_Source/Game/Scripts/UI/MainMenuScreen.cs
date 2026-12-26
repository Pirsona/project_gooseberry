
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuScreen : Window
{
    [Header("Buttons")]
    [SerializeField] private Button _playButton;
    [SerializeField] private Button _nextLevelButton;
    [SerializeField] private Button _previousLevelButton;
    [SerializeField] private Button _settingsButton;

    [Header("Level Display")]
    [SerializeField] private TextMeshProUGUI _currentLevelText;

    private int _selectedLevelIndex;
    private int _levelCount;

    public event Action OnPlayClicked;
    public event Action OnSettingsClicked;
    public event Action<int> OnLevelChanged;

    private void OnEnable()
    {
        _playButton.onClick.AddListener(HandlePlayClick);
        _settingsButton.onClick.AddListener(HandleSettingsClicked);
        _nextLevelButton.onClick.AddListener(HandleNextLevelClicked);
        _previousLevelButton.onClick.AddListener(HandlePreviousLevelClicked);
    }

    private void OnDisable()
    {
        _playButton.onClick.RemoveListener(HandlePlayClick);
        _settingsButton.onClick.RemoveListener(HandleSettingsClicked);
        _nextLevelButton.onClick.RemoveListener(HandleNextLevelClicked);
        _previousLevelButton.onClick.RemoveListener(HandlePreviousLevelClicked);
    }

    public void InitializeLevelSelection(int levelCount)
    {
        _levelCount = Mathf.Max(0, levelCount);
        _selectedLevelIndex = 0;

        UpdateLevelDisplay();
    }

    private void HandlePlayClick()
    {
        OnPlayClicked?.Invoke();
    }

    private void HandleSettingsClicked()
    {
        OnSettingsClicked?.Invoke();
    }

    private void HandleNextLevelClicked()
    {
        if (_selectedLevelIndex >= _levelCount - 1)
            return;

        _selectedLevelIndex++;

        UpdateLevelDisplay();
        OnLevelChanged?.Invoke(_selectedLevelIndex);
    }

    private void HandlePreviousLevelClicked()
    {
        if (_selectedLevelIndex <= 0)
            return;

        _selectedLevelIndex--;

        UpdateLevelDisplay();
        OnLevelChanged?.Invoke(_selectedLevelIndex);
    }

    private void UpdateLevelDisplay()
    {
        _currentLevelText.text = (_selectedLevelIndex + 1).ToString();

        _previousLevelButton.interactable = _selectedLevelIndex > 0;
        _nextLevelButton.interactable = _selectedLevelIndex < _levelCount - 1;
    }
}
