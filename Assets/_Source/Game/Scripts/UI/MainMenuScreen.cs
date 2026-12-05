using System;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuScreen : MonoBehaviour
{
    [SerializeField] private Button _playButton;

    public event Action OnPlayClicked;

    private void Awake()
    {
       _playButton.onClick.AddListener(HandlePlayClick);
    }

    private void HandlePlayClick()
    {
        OnPlayClicked?.Invoke();
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        _playButton.onClick.RemoveListener(HandlePlayClick);
    }
}
