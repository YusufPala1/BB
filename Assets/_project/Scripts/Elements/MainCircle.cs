using TMPro;
using UnityEngine;

public class MainCircle : MonoBehaviour
{
    public TextMeshPro LevelTMP;
    public float SpinSpeed = 85;
    private void Update()
    {
        transform.Rotate(0, 0, SpinSpeed * Time.deltaTime);
        LevelTMP.transform.rotation = Quaternion.identity;
    }
    public void UpdateLevelTMP(int levelNo)
    {
        LevelTMP.text = levelNo.ToString();
    }
}
