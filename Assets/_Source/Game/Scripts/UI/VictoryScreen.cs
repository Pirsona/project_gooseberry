using System;
using UnityEngine;
using UnityEngine.UI;

public class VictoryScreen : Window
{
    [SerializeField] private Button _nextLevelButton;
    [SerializeField] private Button _tryAgainButton;

    public event Action NextLevelClicked;
    public event Action TryAgainClicked;

    private void OnEnable()
    {
        _nextLevelButton.onClick.AddListener(HandleNextLevelClicked);
        _tryAgainButton.onClick.AddListener(HandleTryAgainClicked);
    }

    private void OnDisable()
    {
        _nextLevelButton.onClick.RemoveListener(HandleNextLevelClicked);
        _tryAgainButton.onClick.RemoveListener(HandleTryAgainClicked);
    }

    public void HandleNextLevelClicked()
    {
        NextLevelClicked?.Invoke();
    }

    public void HandleTryAgainClicked()
    {
        TryAgainClicked?.Invoke();
    }
}
