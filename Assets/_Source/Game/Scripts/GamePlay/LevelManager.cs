using System;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private Level[] _levelsPrefabs;
    [SerializeField] private Transform _levelContainer;
    
    private Level _currentLevel;
    private int _currentLevelIndex;

    public Level CurrentLevel => _currentLevel;
    public int LevelCount => _levelsPrefabs == null ? 0 : _levelsPrefabs.Length;
    
    public event Action<Level> LevelLoaded;
    public event Action AllLevelsCompleted;

    public bool LoadLevel(int levelIndex)
    {
        if (_levelsPrefabs == null)
            return false;

        if (_levelsPrefabs.Length == 0)
            return false;
        
        if (levelIndex < 0 || levelIndex >= _levelsPrefabs.Length)
            return false;
        
        if(_levelContainer == null)
            return false;
        
        if(_levelsPrefabs[levelIndex] == null)
            return false;
        
        UnloadCurrentLevel();
        
        _currentLevelIndex = levelIndex;
        _currentLevel = Instantiate(_levelsPrefabs[levelIndex], _levelContainer);
        
        LevelLoaded?.Invoke(_currentLevel);
        
        return true;
    }
    
    public bool RestartLevel()
    {
        return LoadLevel(_currentLevelIndex);
    }

    public bool LoadNextLevel()
    {
        int nextLevelIndex = _currentLevelIndex + 1;

        if (nextLevelIndex >= _levelsPrefabs.Length)
        {
            AllLevelsCompleted?.Invoke();
            return false;
        }
        
        return LoadLevel(nextLevelIndex);
    }
    
    
    private void UnloadCurrentLevel()
    {
        if (_currentLevel == null)
            return;
        
        Destroy(_currentLevel.gameObject);
        
        _currentLevel = null;
    }
}