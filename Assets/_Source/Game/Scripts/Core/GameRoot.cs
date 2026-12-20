using UnityEngine;

public class GameRoot : MonoBehaviour
{
    [Header("Camera Settings")]
    [SerializeField] private Camera _camera;
    
    [Header("Ground Layer")]
    [SerializeField] private LayerMask _groundLayer;
    [SerializeField] private LayerMask _obstacleLayer;
    [SerializeField] private LayerMask _colorDoorLayer;
    
    [Header("UI")]
    [SerializeField] private MainMenuScreen _mainMenuScreen;
    [SerializeField] private VictoryScreen _victoryScreen;
    
    [Header("Level")]
    [SerializeField] private LevelManager _levelManager;
    
    private IInputProvider _inputProvider;
    private IPathDrawer _pathDrawer;
    private Level _currentLevel;
    
    private void Awake()
    {
        InputService inputService = new InputService();
        _inputProvider = inputService;

        PathDrawerSystem pathDrawerSystem = new PathDrawerSystem(_inputProvider, _camera, _groundLayer,  _obstacleLayer, _colorDoorLayer);
        _pathDrawer = pathDrawerSystem;
        
        _victoryScreen.NextLevelClicked += HandleNextLevel;
        _victoryScreen.TryAgainClicked += HandleTryAgain;
        
        _mainMenuScreen.OnPlayClicked += StartGameplay;
        _levelManager.LevelLoaded += HandleLevelLoaded;
        _levelManager.AllLevelsCompleted += HandleAllLevelsCompleted;
        
        _pathDrawer.Disable();
        _mainMenuScreen.Show();

    }

    private void Start()
    { 
        _levelManager.LoadLevel(0);
    }

    private void Update()
    {
        _pathDrawer.Tick();
    }

    private void OnDestroy()
    {
        _inputProvider?.Cleanup();   
        _pathDrawer?.Cleanup();
        
        _mainMenuScreen.OnPlayClicked -= StartGameplay;
        _victoryScreen.NextLevelClicked -= HandleNextLevel;
        _victoryScreen.TryAgainClicked -= HandleTryAgain;
        _levelManager.LevelLoaded -= HandleLevelLoaded; 
        
        if (_currentLevel != null)
            _currentLevel.LevelCompleted -= HandleLevelCompleted;
        
        _levelManager.AllLevelsCompleted -= HandleAllLevelsCompleted;
    }
    
    private void StartGameplay()
    {
        _mainMenuScreen?.Hide();
        _pathDrawer?.Enable();
    }

    private void HandleLevelLoaded(Level level)
    {
        if (_currentLevel != null)
            _currentLevel.LevelCompleted -= HandleLevelCompleted;

        _currentLevel = level;

        if (_currentLevel == null)
            return;

        _currentLevel.LevelCompleted += HandleLevelCompleted;
    }
    
    private void HandleTryAgain()
    {
        if(!_levelManager.RestartLevel())
            return;
        
        _victoryScreen?.Hide();
        _pathDrawer?.Enable();
    }

    private void HandleNextLevel()
    {
        if (!_levelManager.LoadNextLevel())
            return;
        
        _victoryScreen?.Hide();
        _pathDrawer?.Enable();
    }
    
    private void HandleLevelCompleted()
    {
        _victoryScreen?.Show();
        _pathDrawer?.Disable();
    }
    
    private void HandleAllLevelsCompleted()
    {
        _victoryScreen?.Hide();
        _pathDrawer?.Disable();
        _mainMenuScreen?.Show();
    }
}