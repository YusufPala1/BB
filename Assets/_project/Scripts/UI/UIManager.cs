using DG.Tweening;
using System;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameDirector gameDirector;
    public MenuUI menuUI;
    public LoseUI loseUI;
    public WinUI winUI;
    public TimerUI timerUI;
    public LevelUI levelUI;
    public void GameStarted()
    {
        menuUI.Show();
        loseUI.Hide();
        winUI.Hide();
        levelUI.Hide();
        timerUI.Hide();
    }
    public void ReturnGame()
    {
        loseUI.Hide();
        winUI.Hide();
        levelUI.Hide();
        menuUI.Hide();
        timerUI.Show(.3f);
    }
    public void LevelFailedUI(int levelNo)
    {
        loseUI.Show(.35f);
        timerUI.Hide();
        levelUI.UpdateLoseUILevel(levelNo);
        levelUI.Show(.35f);
    }
    public void LevelCompletedUI(int levelNo)
    {
        timerUI.Hide();
        winUI.Show(0.3f);
        levelUI.UpdateLoseUILevel(levelNo);
        levelUI.Show(.35f);
    }

    public void TryAgainButtonPressed()
    {
        gameDirector.RestartLevel();
    }

    public void NextLevelButtonPressed()
    {
        gameDirector.LoadNextLevel();
    }
    public void PlayButtonPressed()
    {
        gameDirector.RestartLevel();
    }
}
