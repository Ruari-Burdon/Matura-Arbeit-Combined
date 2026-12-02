using System.Collections;
using UnityEngine;
using UnityEngine.Video;

// start start screen vid
public class MenuVideoStarter : MonoBehaviour
{
    VideoPlayer vp;

    IEnumerator Start()
    {
        vp = GetComponent<VideoPlayer>();
        vp.playOnAwake = false;
        vp.isLooping = true;
        vp.skipOnDrop = true;
        yield return null;
        yield return new WaitForSeconds(0.3f);

        // prepare so minimal stutter or black frame
        vp.Prepare();
        while (!vp.isPrepared)
            yield return null;

        vp.Play();
    }
}