using UnityEngine;

public class GameRoot : MonoBehaviour
{
    [SerializeField] private Camera _camera;
    [SerializeField] private LayerMask _groundLayer;
    [SerializeField] private LayerMask _obstacleLayer;
    
    [Header("UI")]
    [SerializeField] private MainMenuScreen _mainMenuScreen;
    
    [Header("Level")]
    [SerializeField] private Level _currentLevel;
    
    private IInputProvider _inputProvider;
    private IPathDrawer _pathDrawer;
    
    private void Awake()
    {
        InputService inputService = new InputService();
        _inputProvider = inputService;

        PathDrawerSystem pathDrawerSystem = new PathDrawerSystem(_inputProvider, _camera, _groundLayer,  _obstacleLayer);
        _pathDrawer = pathDrawerSystem;
        
        _mainMenuScreen.OnPlayClicked += StartGameplay;
        _currentLevel.LevelCompleted += HandleLevelCompleted;
        
        _pathDrawer.Disable();
        _mainMenuScreen.Show();

    }
    private void Update()
    {
        _pathDrawer?.Tick();
    }

    private void OnDestroy()
    {
        _inputProvider?.Cleanup();   
        _pathDrawer?.Cleanup();
        _mainMenuScreen.OnPlayClicked -= StartGameplay;
        _currentLevel.LevelCompleted -= HandleLevelCompleted;
    }
    
    private void StartGameplay()
    {
        _mainMenuScreen.Hide();
        _pathDrawer.Enable();
    }
    
    private void HandleLevelCompleted()
    {
        _mainMenuScreen.Show();
        _pathDrawer.Disable();
    }
}