using System.Collections.Generic;

public enum WebSoundMode
{
    OneShot,
    LoopClip,
    Repeat
}

public class WebSound
{
    public string[] Clips;
    public WebSoundMode Mode = WebSoundMode.OneShot;
    public float VolumeDb;
    public float PitchCents;
    public float PitchMinCents;
    public float PitchMaxCents;
    public bool Is3D;
    public float Radius;          // 0 means no distance falloff
    public bool SteepFalloff;
    public float Interval;        // Repeat: seconds between starts, 0 waits for the clip to end
    public float MaxDelay;        // Repeat: random silence before each clip
    public bool DrivenBySpeed;
}

// Values are taken from the Wwise project (UnityProject_WwiseProject).
public static class WebSoundLibrary
{
    public static readonly Dictionary<string, WebSound> Events = new Dictionary<string, WebSound>
    {
        ["Play_main_music"] = new WebSound { Clips = new[] { "main_music" }, Mode = WebSoundMode.LoopClip },
        ["Play_lake_ambience"] = new WebSound
        {
            Clips = new[] { "lake_ambience" }, Mode = WebSoundMode.LoopClip,
            VolumeDb = -4f, Is3D = true, Radius = 15f, SteepFalloff = true
        },

        ["Play_shot_pistol"] = new WebSound { Clips = new[] { "shot_pistol" }, VolumeDb = -2f, PitchMinCents = -50f, PitchMaxCents = 50f },
        ["Play_shot_ak"] = new WebSound { Clips = new[] { "shot_ak" }, VolumeDb = -2f, PitchMinCents = -50f, PitchMaxCents = 50f },
        ["Play_shot_blaster"] = new WebSound { Clips = new[] { "shot_blaster" }, VolumeDb = -4f, PitchMinCents = -100f, PitchMaxCents = 50f },
        ["Play_reload_pistol"] = new WebSound { Clips = new[] { "reload_pistol" } },
        ["Play_reload_ak"] = new WebSound { Clips = new[] { "reload_ak" } },

        ["Play_footsteps"] = new WebSound
        {
            Clips = new[] { "footstep_player" }, Mode = WebSoundMode.Repeat, Interval = 0.5f,
            VolumeDb = -4f, PitchMinCents = -200f, PitchMaxCents = 125f, DrivenBySpeed = true
        },
        ["Play_jump"] = new WebSound { Clips = new[] { "jump" }, VolumeDb = -4f, PitchMinCents = -200f, PitchMaxCents = 150f },
        ["Play_Hitmarker_Sound_Effect"] = new WebSound { Clips = new[] { "hitmarker" }, VolumeDb = 6f },
        ["Play_hit_sound"] = new WebSound { Clips = new[] { "player_hit" }, VolumeDb = -2f },
        ["Play_pickup_item"] = new WebSound { Clips = new[] { "pickup_item" } },

        ["Play_footsteps_enemies"] = new WebSound
        {
            Clips = new[] { "footstep_enemy_1", "footstep_enemy_2" }, Mode = WebSoundMode.Repeat, Interval = 1f,
            VolumeDb = -1f, PitchCents = -500f, PitchMinCents = -250f, PitchMaxCents = 250f,
            Is3D = true, Radius = 15f, SteepFalloff = true
        },
        ["Play_enemy_growling"] = new WebSound
        {
            Clips = new[] { "enemy_growl_1" }, Mode = WebSoundMode.Repeat, MaxDelay = 10f,
            PitchMinCents = -150f, PitchMaxCents = 150f, Is3D = true, Radius = 20f
        },
        ["Play_enemy_growling_01"] = new WebSound
        {
            Clips = new[] { "enemy_growl_2" }, Mode = WebSoundMode.Repeat, MaxDelay = 10f,
            VolumeDb = -8f, PitchMinCents = -250f, PitchMaxCents = 150f, Is3D = true, Radius = 20f
        },
        ["Play_enemy_attack"] = new WebSound { Clips = new[] { "enemy_attack" }, PitchMinCents = -400f, PitchMaxCents = 50f, Is3D = true },
        ["Play_enemy_death"] = new WebSound { Clips = new[] { "enemy_death" }, Is3D = true },
        ["Play_barrel_explosion"] = new WebSound { Clips = new[] { "barrel_explosion" }, VolumeDb = -5f, Is3D = true },
        ["Play_ZombieWave"] = new WebSound { Clips = new[] { "zombie_wave" }, VolumeDb = -7f },
        ["Play_click_sound"] = new WebSound { Clips = new[] { "click" } },
    };

    public static readonly Dictionary<string, string> StopEvents = new Dictionary<string, string>
    {
        ["Stop_footsteps_enemies"] = "Play_footsteps_enemies",
        ["Stop_enemy_growling"] = "Play_enemy_growling",
    };
}
