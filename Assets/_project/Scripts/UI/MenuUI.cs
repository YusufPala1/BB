using DG.Tweening;
using UnityEngine;

public class MenuUI : MonoBehaviour
{
    public UIManager uiManager;
    public CanvasGroup canvasGroup;
    public void Show()
    {
        gameObject.SetActive(true);
        canvasGroup.DOFade(1, 0.5f);
    }
    public void Hide()
    {
        canvasGroup.DOFade(0, 0.1f).OnComplete(() => gameObject.SetActive(false));
    }
    public void PlayButtonPressed()
    {
        uiManager.PlayButtonPressed();
        Hide();
    }
}
