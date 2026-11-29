using DG.Tweening;
using UnityEngine;

public class ZoomCamera : MonoBehaviour
{
    public void CameraZoom(Camera camera,Vector3 pos,float duration)
    {
        camera.transform.DOMove(pos,duration).SetEase(Ease.OutQuad);
    }
}
