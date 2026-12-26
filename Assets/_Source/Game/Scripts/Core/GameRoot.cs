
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
    [SerializeField] private UIManager _uiManager;

    [Header("Level")]
    [SerializeField] private LevelManager _levelManager;

    private IInputProvider _inputProvider;
    private IPathDrawer _pathDrawer;

    private Level _currentLevel;
    private int _levelIndex;

    private void Awake()
    {
        InputService inputService = new InputService();
        _inputProvider = inputService;

        PathDrawerSystem pathDrawerSystem = new PathDrawerSystem(
            _inputProvider,
            _camera,
            _groundLayer,
            _obstacleLayer,
            _colorDoorLayer
        );

        _pathDrawer = pathDrawerSystem;

        _uiManager.PlayClicked += StartGameplay;
        _uiManager.RestartClicked += HandleTryAgain;
        _uiManager.NextLevelClicked += HandleNextLevel;
        _uiManager.ReturnMainMenuClicked += HandleReturnMainMenu;
        _uiManager.LevelIndexChanged += UpdateLevelIndex;

        _levelManager.LevelLoaded += HandleLevelLoaded;
        _levelManager.AllLevelsCompleted += HandleReturnMainMenu;
        
        _uiManager.InitializeLevelSelection(_levelManager.LevelCount);

        _uiManager.ShowMainMenu();
        _pathDrawer.Disable();
    }

    private void Update()
    {
        _pathDrawer.Tick();
    }

    private void OnDestroy()
    {
        _inputProvider?.Cleanup();
        _pathDrawer?.Cleanup();

        _uiManager.PlayClicked -= StartGameplay;
        _uiManager.RestartClicked -= HandleTryAgain;
        _uiManager.NextLevelClicked -= HandleNextLevel;
        _uiManager.ReturnMainMenuClicked -= HandleReturnMainMenu;
        _uiManager.LevelIndexChanged -= UpdateLevelIndex;
        
        _levelManager.LevelLoaded -= HandleLevelLoaded;
        _levelManager.AllLevelsCompleted -= HandleReturnMainMenu;

        if (_currentLevel != null)
            _currentLevel.LevelCompleted -= HandleLevelCompleted;
    }

    private void StartGameplay()
    {
        if (!_levelManager.LoadLevel(_levelIndex))
            return;

        _uiManager.ShowPlayScreen();
        _pathDrawer.Enable();
    }

    private void HandleTryAgain()
    {
        if (!_levelManager.RestartLevel())
            return;

        _uiManager.ShowPlayScreen();
        _pathDrawer.Enable();
    }

    private void HandleNextLevel()
    {
        if (!_levelManager.LoadNextLevel())
            return;

        _uiManager.ShowPlayScreen();
        _pathDrawer.Enable();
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

    private void HandleLevelCompleted()
    {
        _uiManager.ShowVictoryScreen();
        _pathDrawer.Disable();
    }

    private void HandleReturnMainMenu()
    {
        _pathDrawer.Disable();
        _uiManager.ShowMainMenu();
    }
    
    private void UpdateLevelIndex(int index)
    {
        _levelIndex = index;
    }
}