using UnityEngine;

// Starts a looping sound in the browser build, where the Wwise components are not available.
public class WebSoundOnStart : MonoBehaviour
{
    public string eventName;

#if UNITY_WEBGL && !UNITY_EDITOR
    void Start()
    {
        AkUnitySoundEngine.PostEvent(eventName, gameObject);
    }
#endif
}
