using System.Collections;
using UnityEngine;
using UnityEngine.Video;

public class MenuVideoStarter : MonoBehaviour
{
    VideoPlayer vp;

    IEnumerator Start()
    {
        vp = GetComponent<VideoPlayer>();
        vp.playOnAwake = false;
        vp.isLooping = true;
        vp.skipOnDrop = true;

        // let the scene finish loading first
        yield return null;
        yield return new WaitForSeconds(0.3f);

        vp.Prepare();
        while (!vp.isPrepared)
            yield return null;

        vp.Play();
    }
}