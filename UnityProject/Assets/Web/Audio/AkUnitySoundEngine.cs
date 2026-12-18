using UnityEngine;

// The Wwise integration in this project has no web plugin, so its assemblies are
// excluded from WebGL. This class offers the calls the game uses under the same name.
public static class AkUnitySoundEngine
{
    public static uint PostEvent(string eventName, GameObject emitter)
    {
        return WebAudioPlayer.Instance.Post(eventName, emitter);
    }

    public static void StopAll()
    {
        WebAudioPlayer.Instance.StopAll();
    }

    public static void StopAll(GameObject emitter)
    {
        WebAudioPlayer.Instance.StopAll(emitter);
    }

    public static void SetRTPCValue(string name, float value, GameObject emitter = null)
    {
        WebAudioPlayer.Instance.SetParameter(name, value);
    }
}
