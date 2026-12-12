using System;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuScreen :  Window
{
    [SerializeField] private Button _playButton;

    public event Action OnPlayClicked;
    private void OnEnable()
    {
        _playButton.onClick.AddListener(HandlePlayClick);
    }

    private void OnDisable()
    {
        _playButton.onClick.RemoveListener(HandlePlayClick);
    }

    private void HandlePlayClick()
    {
        OnPlayClicked?.Invoke();
    }
}