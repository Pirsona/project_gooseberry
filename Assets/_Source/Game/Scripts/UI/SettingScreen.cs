using System;
using UnityEngine;
using UnityEngine.UI;

public class SettingScreen : Window
{
    [SerializeField] private Button _closeButton;
    [SerializeField] private Slider _soundSlider;
    [SerializeField] private Slider _volumeSlider;

    public event Action OnCloseButtonClick;
    public event Action _soundChanged;
    public event Action _volumeChanged;

    private void OnEnable()
    {
        _closeButton.onClick.AddListener(ButtonCloseSetting);
    }

    private void OnDisable()
    {
        _closeButton.onClick.RemoveListener(ButtonCloseSetting);
    }

    private void ButtonCloseSetting()
    {
        OnCloseButtonClick?.Invoke();
    }
}
