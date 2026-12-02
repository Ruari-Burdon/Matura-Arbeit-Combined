using System.Collections;
using UnityEngine;

// fade sprite then destroy it (arrows in walls)
[RequireComponent(typeof(SpriteRenderer))]
public class FadeAndDestroy : MonoBehaviour
{
    public void Begin(float holdTime, float fadeTime)
    {
        StartCoroutine(Run(holdTime, fadeTime));
    }

    IEnumerator Run(float holdTime, float fadeTime)
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        yield return new WaitForSeconds(holdTime);

        Color start = sr.color;
        float t = 0f;
        while (t < fadeTime)
        {
            t += Time.deltaTime;
            sr.color = new Color(start.r, start.g, start.b, Mathf.Lerp(start.a, 0f, t / fadeTime));
            yield return null;
        }
        Destroy(gameObject);
    }
}