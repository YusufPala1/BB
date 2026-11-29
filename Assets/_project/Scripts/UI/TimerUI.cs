using DG.Tweening;
using System;
using TMPro;
using UnityEngine;

public class TimerUI : MonoBehaviour
{
    [Header("UI")]
    public CanvasGroup canvasGroup;
    public TextMeshProUGUI timerTMP;
    [Header("TimeManager")]
    public TimeManager timeManager;
    private float gameTime;

    public void Show(float delay)
    {
        gameTime = 0f;
        gameObject.SetActive(true);

        canvasGroup.DOFade(1, 0.2f).SetDelay(delay);

    }
    public void Hide()
    {
        canvasGroup.DOFade(0, 0.2f).OnComplete(() => gameObject.SetActive(false));
    }

    private void Update()
    {
        gameTime += Time.deltaTime;
        timerTMP.text = timeManager.UpdateTimerDisplay(gameTime);
    }
}
