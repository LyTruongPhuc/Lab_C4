using UnityEngine;

public class GlobalAudioController : MonoBehaviour
{
    bool muted = false;
    bool paused = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            muted = !muted;
            AudioListener.volume = muted ? 0 : 1;
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            paused = !paused;
            AudioListener.pause = paused;
        }
    }
}
