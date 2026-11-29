using DG.Tweening;
using TMPro;
using UnityEngine;

public class LoseUI : MonoBehaviour
{
    public UIManager uiManager;
    public CanvasGroup canvasGroup;
    public void Show(float delay)
    {
        gameObject.SetActive(true);
        canvasGroup.DOKill();
        canvasGroup.alpha = 0f;
        canvasGroup.DOFade(1,0.2f).SetDelay(delay);
    }   
    public void Hide()
    {
        canvasGroup.DOKill();
        canvasGroup.alpha = 1f;
        canvasGroup.DOFade(0, 0.1f).OnComplete(()=>gameObject.SetActive(false));
    }
    public void TryAgainButtonPressed()
    {
        uiManager.TryAgainButtonPressed();
    }
    
}
