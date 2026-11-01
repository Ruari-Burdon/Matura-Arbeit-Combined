using System.Collections;
using UnityEngine;

// Keeps a purely visual object for a while, then fades it out and removes it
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