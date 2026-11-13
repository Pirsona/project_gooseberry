using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameRoot : MonoBehaviour
{
    [SerializeField] private Camera _camera;
    [SerializeField] private LayerMask _groundLayer;
    
    [Header("UI")]
    [SerializeField] private MainMenuScreen _mainMenuScreen;
    
    private IInputProvider _inputProvider;
    private IPathDrawer _pathDrawer;
    private bool _isPlaying;
    
    private void Awake()
    {
        InputService inputService = new InputService();
        _inputProvider = inputService;

        PathDrawerSystem pathDrawerSystem = new PathDrawerSystem(_inputProvider, _camera, _groundLayer);
        _pathDrawer = pathDrawerSystem;
        
        _mainMenuScreen.OnPlayClicked += StartGameplay;
        
        _isPlaying = false;
        _mainMenuScreen.Show();

    }
    private void Update()
    {
        if (!_isPlaying)
            return;
        
        _pathDrawer?.Tick();
    }

    private void OnDestroy()
    {
        _inputProvider?.Cleanup();   
        _pathDrawer?.Cleanup();
        _mainMenuScreen.OnPlayClicked -= StartGameplay;
    }

    private void StartGameplay()
    {
        _isPlaying = true;
        _mainMenuScreen.Hide();
    }
}
