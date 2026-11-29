using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public GameDirector gameDirector;
    public PlayerInput playerInput;
    public Level _currentLevel;
    public int currentLevelNo;
    [Header("Lists")]
    public List<Level> Levels;
    public void RestartLevelManager()
    {
        DeletePreviousSticks();
        DeletePreviousMainCircle();
        DeletePreviousLevel();
        CreateNewLevel();
    }
    
    private void DeletePreviousMainCircle()
    {
        if(_currentLevel != null&&_currentLevel.mainCirclePrefab != null)
        {
            Destroy(_currentLevel.mainCirclePrefab.gameObject);
        }
    }

    private void DeletePreviousSticks()
    {
        if(_currentLevel != null&&_currentLevel.Sticks != null )
        {
            foreach (var stick in _currentLevel.Sticks)
            {
                Destroy(stick.gameObject);
            }
            _currentLevel.Sticks.Clear();
        }
    }

    private void CreateNewLevel()
    {
        var normalizedLevelNo = (currentLevelNo-1) % Levels.Count;
        _currentLevel = Instantiate(Levels[normalizedLevelNo]);
        _currentLevel.transform.position = Vector3.zero;
        _currentLevel.StartLevel(currentLevelNo);
        playerInput.SetStickList(_currentLevel.Sticks);
    }
    public void OnStickCollision()
    {
        gameDirector.Lose();
    }
    private void DeletePreviousLevel()
    {
        if( _currentLevel != null)
        {
            Destroy(_currentLevel.gameObject);
        }
    }
    public void CheckStickCount()
    {
        if(gameDirector.isFailed || playerInput == null) return;
        if(_currentLevel.Sticks.Count>0&&playerInput.unusedCount == 0)
        {
            gameDirector.Win();
        }
    }
}
