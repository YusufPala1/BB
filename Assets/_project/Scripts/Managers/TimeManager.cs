using TMPro;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public string UpdateTimerDisplay(float timeToDisplay)
    {
        int minutes = Mathf.FloorToInt(timeToDisplay / 60f);
        int seconds = Mathf.FloorToInt(timeToDisplay % 60f);

        return $"{minutes:00}:{seconds:00}";
    }
}
