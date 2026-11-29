using DG.Tweening;
using UnityEngine.UI;
using UnityEngine;

public class WinUI : MonoBehaviour
{
    public UIManager uiManager;
    public CanvasGroup canvasGroup;
    public Button NextLevelButton;
    public void Show(float delay)
    {
        gameObject.SetActive(true);
        canvasGroup.DOKill();
        canvasGroup.DOFade(1, delay).OnComplete(() => NextLevelButton.interactable = true);
    }
    public void Hide()
    {
        canvasGroup.DOKill();
        canvasGroup.alpha = 1f;
        canvasGroup.DOFade(0, 0.1f).OnComplete(() => gameObject.SetActive(false));
    }
    public void NextLevelButtonPressed()
    {
        uiManager.NextLevelButtonPressed();
        NextLevelButton.interactable = false;
    }
}
