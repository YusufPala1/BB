using DG.Tweening;
using TMPro;
using UnityEngine;

public class LevelUI : MonoBehaviour
{
    public TextMeshProUGUI LevelTMP;
    public CanvasGroup canvasGroup;
    public void Show(float delay)
    {
        gameObject.SetActive(true);

        canvasGroup.DOFade(1, 0.2f).SetDelay(delay);
    }
    public void Hide()
    {
        canvasGroup.DOFade(0, 0.2f).OnComplete(() => gameObject.SetActive(false));
    }
    public void UpdateLoseUILevel(int levelNo)
    {
        LevelTMP.text = "LEVEL " + levelNo.ToString();
    }
}
