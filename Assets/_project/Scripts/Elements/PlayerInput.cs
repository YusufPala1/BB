using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    public float ThrowForce;
    public int unusedCount;
    private List<Stick> unUsedSticks = new List<Stick>();
    public LevelManager levelManager;
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            ThrowStick();
        }
    }
    public void SetStickList(List<Stick> sticks)
    {
        unUsedSticks = new List<Stick>(sticks);
    }
    private void ThrowStick()
    {
        if (unUsedSticks.Count == 0) return;
        Stick stick = unUsedSticks[unUsedSticks.Count-1];
        unUsedSticks.Remove(stick);
        UpdateStickCount(unUsedSticks.Count);
        if (unUsedSticks.Count > 0)
        {
            unUsedSticks[unUsedSticks.Count - 1].SetTextActive(true);
        }
        stick.rb.AddForce(Vector2.up * ThrowForce,ForceMode2D.Impulse);
        stick.col.enabled = true;
        DOVirtual.DelayedCall(0.5f, () => { levelManager.CheckStickCount(); });
    }
    public void UpdateStickCount(int remainingCount)
    {
        unusedCount = remainingCount;
    }
}
