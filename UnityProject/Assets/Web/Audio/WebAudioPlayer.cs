using System.Collections.Generic;
using UnityEngine;

public class WebAudioPlayer : MonoBehaviour
{
    private class Voice
    {
        public AudioSource Source;
        public WebSound Sound;
        public GameObject Emitter;
        public float Gain;
    }

    private class Repeater
    {
        public WebSound Sound;
        public GameObject Emitter;
        public float NextTime;
        public int LastClip = -1;
    }

    private const string ClipFolder = "WebAudio/";

    private static WebAudioPlayer instance;

    private readonly List<Voice> voices = new List<Voice>();
    private readonly List<Repeater> repeaters = new List<Repeater>();
    private readonly Stack<AudioSource> idleSources = new Stack<AudioSource>();
    private readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
    private AudioListener listener;
    private float playerSpeed;
    private uint nextId = 1;

    public static WebAudioPlayer Instance
    {
        get
        {
            if (instance == null)
            {
                var host = new GameObject("WebAudioPlayer");
                DontDestroyOnLoad(host);
                instance = host.AddComponent<WebAudioPlayer>();
            }
            return instance;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Preload()
    {
        foreach (var sound in WebSoundLibrary.Events.Values)
            foreach (var clip in sound.Clips)
                Instance.GetClip(clip);
    }

    public uint Post(string eventName, GameObject emitter)
    {
        if (string.IsNullOrEmpty(eventName)) return 0;

        if (WebSoundLibrary.StopEvents.TryGetValue(eventName, out var target))
        {
            Stop(WebSoundLibrary.Events[target], emitter);
            return nextId++;
        }

        if (!WebSoundLibrary.Events.TryGetValue(eventName, out var sound))
        {
            Debug.LogWarning("No web sound for event " + eventName);
            return 0;
        }

        if (sound.Mode == WebSoundMode.Repeat)
        {
            repeaters.Add(new Repeater
            {
                Sound = sound,
                Emitter = emitter,
                NextTime = Time.unscaledTime + Random.Range(0f, sound.MaxDelay)
            });
        }
        else
        {
            Play(sound, sound.Clips[Random.Range(0, sound.Clips.Length)], emitter);
        }
        return nextId++;
    }

    public void StopAll()
    {
        repeaters.Clear();
        for (int i = voices.Count - 1; i >= 0; i--) Release(i);
    }

    public void StopAll(GameObject emitter)
    {
        repeaters.RemoveAll(r => r.Emitter == emitter);
        for (int i = voices.Count - 1; i >= 0; i--)
            if (voices[i].Emitter == emitter) Release(i);
    }

    public void SetParameter(string parameter, float value)
    {
        if (parameter == "MasterVolume") AudioListener.volume = Mathf.Clamp01(value / 100f);
        else if (parameter == "player_speed") playerSpeed = value;
    }

    private void Stop(WebSound sound, GameObject emitter)
    {
        repeaters.RemoveAll(r => r.Sound == sound && r.Emitter == emitter);
        for (int i = voices.Count - 1; i >= 0; i--)
            if (voices[i].Sound == sound && voices[i].Emitter == emitter) Release(i);
    }

    private void LateUpdate()
    {
        float now = Time.unscaledTime;

        for (int i = repeaters.Count - 1; i >= 0; i--)
        {
            var repeater = repeaters[i];
            if (repeater.Emitter == null)
            {
                repeaters.RemoveAt(i);
                continue;
            }
            if (now < repeater.NextTime) continue;

            var sound = repeater.Sound;
            int index = Random.Range(0, sound.Clips.Length);
            if (index == repeater.LastClip) index = (index + 1) % sound.Clips.Length;
            repeater.LastClip = index;

            float length = 0.1f;
            if (!sound.DrivenBySpeed || playerSpeed > 0f)
                length = Play(sound, sound.Clips[index], repeater.Emitter);

            repeater.NextTime = now + (sound.Interval > 0f
                ? sound.Interval
                : length + Random.Range(0f, sound.MaxDelay));
        }

        for (int i = voices.Count - 1; i >= 0; i--)
        {
            var voice = voices[i];
            bool orphaned = voice.Emitter == null;
            if (!voice.Source.isPlaying || (orphaned && voice.Source.loop))
            {
                Release(i);
                continue;
            }
            if (!orphaned) voice.Source.transform.position = voice.Emitter.transform.position;
            voice.Source.volume = CurrentVolume(voice);
        }
    }

    private float Play(WebSound sound, string clipName, GameObject emitter)
    {
        var clip = GetClip(clipName);
        if (clip == null) return 1f;

        var source = idleSources.Count > 0 ? idleSources.Pop() : CreateSource();
        float cents = sound.PitchCents + Random.Range(sound.PitchMinCents, sound.PitchMaxCents);
        var voice = new Voice
        {
            Source = source,
            Sound = sound,
            Emitter = emitter,
            Gain = Mathf.Pow(10f, sound.VolumeDb / 20f)
        };

        if (emitter != null) source.transform.position = emitter.transform.position;
        source.clip = clip;
        source.loop = sound.Mode == WebSoundMode.LoopClip;
        source.pitch = Mathf.Pow(2f, cents / 1200f);
        source.spatialBlend = sound.Is3D ? 1f : 0f;
        source.volume = CurrentVolume(voice);
        source.Play();
        voices.Add(voice);
        return clip.length / source.pitch;
    }

    private float CurrentVolume(Voice voice)
    {
        float gain = voice.Gain;
        if (voice.Sound.Radius > 0f)
        {
            if (listener == null || !listener.isActiveAndEnabled) listener = FindFirstObjectByType<AudioListener>();
            if (listener == null) return 0f;

            float distance = Vector3.Distance(listener.transform.position, voice.Source.transform.position);
            float falloff = Mathf.Clamp01(1f - distance / voice.Sound.Radius);
            gain *= voice.Sound.SteepFalloff ? falloff * falloff * falloff : falloff;
        }
        return Mathf.Clamp01(gain);
    }

    private AudioSource CreateSource()
    {
        var child = new GameObject("Voice");
        child.transform.SetParent(transform);
        var source = child.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.dopplerLevel = 0f;
        // Falloff is computed in CurrentVolume, so the engine must not attenuate as well.
        source.rolloffMode = AudioRolloffMode.Linear;
        source.minDistance = 10000f;
        source.maxDistance = 10001f;
        return source;
    }

    private void Release(int index)
    {
        var source = voices[index].Source;
        source.Stop();
        source.clip = null;
        voices.RemoveAt(index);
        idleSources.Push(source);
    }

    private AudioClip GetClip(string clipName)
    {
        if (!clips.TryGetValue(clipName, out var clip))
        {
            clip = Resources.Load<AudioClip>(ClipFolder + clipName);
            if (clip == null) Debug.LogWarning("Missing web audio clip " + clipName);
            clips[clipName] = clip;
        }
        return clip;
    }
}
