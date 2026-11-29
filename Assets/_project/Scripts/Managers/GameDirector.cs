using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;

public class GameDirector : MonoBehaviour
{
    public Camera camera;
    public Color startColor;
    public bool isFailed = false;
    [Header("MANAGERS")]
    public LevelManager levelManager;
    public AudioManager audioManager;
    public TimeManager timeManager;
    public UIManager uiManager;
    private void Start()
    {
        uiManager.GameStarted();
        audioManager.PlayMusic();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            RestartLevel();
        }
        if(Input.GetKeyDown(KeyCode.E))
        {
            LoadNextLevel();
        }
        if(Input.GetKeyDown(KeyCode.Q))
        {
            LoadPreviousLevel();
        }
    }

    public void RestartLevel()
    {
        isFailed = false;
        camera.DOKill();
        camera.DOColor(startColor,0.05f);
        levelManager.RestartLevelManager();
        uiManager.ReturnGame();
        levelManager.playerInput.enabled = true;

    }
    public void LoadNextLevel()
    {
        levelManager.currentLevelNo++;
        RestartLevel();
    }
    private void LoadPreviousLevel()
    {
        levelManager.currentLevelNo = Mathf.Max(levelManager.currentLevelNo - 1, 1);
        RestartLevel();
    }

    public void Lose()
    {
        isFailed = true;
        camera.DOColor(Color.red, .3f);
        uiManager.LevelFailedUI(levelManager.currentLevelNo);
        levelManager.playerInput.enabled = false;
    }
    public void Win()
    {
        camera.DOColor(Color.green, .3f);
        uiManager.LevelCompletedUI(levelManager.currentLevelNo);
        levelManager.playerInput.enabled = false;
    }
}
