using UnityEngine;

// old code to fix blurry movement (ignore)
public class PixelSnap : MonoBehaviour
{
    [SerializeField] float pixelsPerUnit = 32f; 

    void LateUpdate()
    {
        Vector3 pos = transform.parent.position;
        pos.x = Mathf.Round(pos.x * pixelsPerUnit) / pixelsPerUnit;
        pos.y = Mathf.Round(pos.y * pixelsPerUnit) / pixelsPerUnit;
        transform.position = pos;
    }
}