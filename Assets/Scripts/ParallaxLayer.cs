using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    // 0 = moves with the level, 1 = sticks to the camera (infinitely far away)
    [SerializeField] float parallaxFactor = 0.5f;
    [SerializeField] bool loop = true;

    // Used by every layer when VFX are off, so they all move the same
    static float flatFactor = 0.5f;

    Transform cam;
    Vector3 lastCamPos;
    float tileWidth;

    void Start()
    {
        cam = Camera.main.transform;
        lastCamPos = cam.position;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        tileWidth = sr.sprite.bounds.size.x * transform.localScale.x;
    }

    void LateUpdate()
    {
        Vector3 delta = cam.position - lastCamPos;
        float factor = VFXSettings.Enabled ? parallaxFactor : flatFactor;
        transform.position += new Vector3(delta.x * factor, delta.y * factor, 0f);
        lastCamPos = cam.position;

        if (!loop) return;

        float distance = cam.position.x - transform.position.x;
        if (distance >= tileWidth)
            transform.position += new Vector3(tileWidth, 0f, 0f);
        else if (distance <= -tileWidth)
            transform.position -= new Vector3(tileWidth, 0f, 0f);
    }
}