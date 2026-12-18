using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

// Builds the browser version. Sounds come from the Wwise source files, so they are
// imported only for the duration of the build and stay out of the desktop builds.
public static class WebBuild
{
    private const string SourceFolder = "UnityProject_WwiseProject/Originals/SFX";
    private const string ClipFolder = "Assets/Resources/WebAudio";
    private const string EnemyFolder = "Assets/Prefabs/Zombies";
    private const string RenderPipeline = "Assets/Settings/Mobile_RPAsset.asset";
    private const string DefaultOutput = "Builds/WebGL";

    private static readonly Dictionary<string, string> Clips = new Dictionary<string, string>
    {
        ["main_music"] = "main_music.wav",
        ["lake_ambience"] = "waves lake or ocean medium gentle splashing along low wall path to Ganpati shrine on water +distant ocean hiss3 movement like Scotland lake +distant crows India.flac.wav",
        ["shot_pistol"] = "pistol_shot.wav",
        ["shot_ak"] = "ak_47_shot.wav",
        ["shot_blaster"] = "blaster shot single 4.wav",
        ["reload_pistol"] = "Pistol (magazine reload only).wav",
        ["reload_ak"] = "AK-47 Assault Rifle being unloaded and reloaded.wav",
        ["footstep_player"] = "Footsteps_Mountain_Boots_Grass_Mono.wav",
        ["jump"] = "land a jump.wav",
        ["hitmarker"] = "Hitmarker Sound Effect.wav",
        ["player_hit"] = "hit_sound.wav",
        ["pickup_item"] = "inspect item.wav",
        ["footstep_enemy_1"] = "Left Gravel Footstep 4.wav",
        ["footstep_enemy_2"] = "Left Gravel Footstep 5.wav",
        ["enemy_growl_1"] = "169837__missozzy__zombie-18.wav",
        ["enemy_growl_2"] = "zombie_growl_2.wav",
        ["enemy_attack"] = "Zombie Hit 1.wav",
        ["enemy_death"] = "Zombie Pain 5.wav",
        ["barrel_explosion"] = "fx_explosion.wav",
        ["zombie_wave"] = "ZombieWave.wav",
        ["click"] = "button.wav",
    };

    [MenuItem("Tools/Build Web Version")]
    public static void Build()
    {
        string output = GetArgument("-webOutput") ?? DefaultOutput;
        string productName = PlayerSettings.productName;
        bool copySoundBanks = AkWwiseEditorSettings.Instance.CopySoundBanksAsPreBuildStep;
        bool succeeded = false;
        var enemyPrefabs = AssetDatabase.FindAssets("t:Prefab", new[] { EnemyFolder })
            .Select(AssetDatabase.GUIDToAssetPath).ToArray();
        var originals = enemyPrefabs.Append(RenderPipeline).ToDictionary(path => path, File.ReadAllBytes);

        try
        {
            PlayerSettings.productName = "Deadwood";
            AkWwiseEditorSettings.Instance.CopySoundBanksAsPreBuildStep = false;
            SetUnityAudioDisabled(false);
            ImportClips();
            foreach (var path in enemyPrefabs)
                using (var prefab = new PrefabUtility.EditPrefabContentsScope(path))
                    WebSceneProcessor.ReplaceWwise(new[] { prefab.prefabContentsRoot });

            ConfigureRendering();

            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                locationPathName = output,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            });
            succeeded = report.summary.result == BuildResult.Succeeded;
            Debug.Log($"Web build {report.summary.result}: {report.summary.totalSize / 1048576} MB, {report.summary.totalErrors} errors");
        }
        finally
        {
            AssetDatabase.DeleteAsset(ClipFolder);
            SetUnityAudioDisabled(true);
            AkWwiseEditorSettings.Instance.CopySoundBanksAsPreBuildStep = copySoundBanks;
            PlayerSettings.productName = productName;
            AssetDatabase.SaveAssets();
            foreach (var original in originals)
                File.WriteAllBytes(original.Key, original.Value);
            AssetDatabase.Refresh();
        }

        if (Application.isBatchMode) EditorApplication.Exit(succeeded ? 0 : 1);
    }

    private static void ImportClips()
    {
        Directory.CreateDirectory(ClipFolder);
        foreach (var clip in Clips)
            File.Copy(Path.Combine(SourceFolder, clip.Value), $"{ClipFolder}/{clip.Key}.wav", true);
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

        foreach (var name in Clips.Keys)
        {
            var importer = (AudioImporter)AssetImporter.GetAtPath($"{ClipFolder}/{name}.wav");
            bool isAmbience = name == "lake_ambience";
            importer.forceToMono = name != "main_music";
            var settings = importer.defaultSampleSettings;
            settings.loadType = isAmbience ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.quality = isAmbience ? 0.4f : 0.7f;
            settings.preloadAudioData = true;
            importer.defaultSampleSettings = settings;
            importer.SaveAndReimport();
        }
    }

    // WebGL uses the mobile quality level, which lacks the textures the water shader reads.
    private static void ConfigureRendering()
    {
        var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(RenderPipeline);
        pipeline.supportsCameraDepthTexture = true;
        pipeline.supportsCameraOpaqueTexture = true;
        pipeline.renderScale = 1f;
        EditorUtility.SetDirty(pipeline);
        AssetDatabase.SaveAssetIfDirty(pipeline);
    }

    private static void SetUnityAudioDisabled(bool disabled)
    {
        var manager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/AudioManager.asset")[0]);
        manager.FindProperty("m_DisableAudio").boolValue = disabled;
        manager.ApplyModifiedPropertiesWithoutUndo();
    }

    private static string GetArgument(string name)
    {
        var args = Environment.GetCommandLineArgs();
        int index = Array.IndexOf(args, name);
        return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
    }
}

// Swaps the Wwise components in the built scenes for components that work in the browser.
public class WebSceneProcessor : IProcessSceneWithReport
{
    public int callbackOrder => 0;

    public void OnProcessScene(Scene scene, BuildReport report)
    {
        if (report == null || report.summary.platform != BuildTarget.WebGL) return;

        var roots = scene.GetRootGameObjects();
        var wwiseListeners = roots.SelectMany(r => r.GetComponentsInChildren<AkAudioListener>(true)).ToArray();
        var ears = (wwiseListeners.FirstOrDefault(l => l.GetComponent<Camera>() != null) ?? wwiseListeners.FirstOrDefault())?.gameObject;

        ReplaceWwise(roots);

        if (ears != null && !roots.Any(r => r.GetComponentInChildren<AudioListener>(true) != null))
            ears.AddComponent<AudioListener>();
    }

    public static void ReplaceWwise(GameObject[] roots)
    {
        foreach (var ambient in roots.SelectMany(r => r.GetComponentsInChildren<AkAmbient>(true)).ToArray())
        {
            string eventName = ambient.data.Name;
            if (!IsLooping(eventName)) continue;

            var emitters = ambient.multiPositionTypeLabel == MultiPositionTypeLabel.Large_Mode && ambient.LargeModePositions.Any(p => p != null)
                ? ambient.LargeModePositions.Where(p => p != null).Select(p => p.gameObject)
                : new[] { ambient.gameObject };
            foreach (var emitter in emitters)
                emitter.AddComponent<WebSoundOnStart>().eventName = eventName;
        }

        foreach (var root in roots)
        {
            RemoveAll<AkAmbient>(root);
            RemoveAll<AkAmbientLargeModePositioner>(root);
            RemoveAll<AkBank>(root);
            RemoveAll<AkAudioListener>(root);
            RemoveAll<AkGameObj>(root);
            RemoveAll<AkInitializer>(root);
        }
    }

    // Only looping events belong on start. The player prefab also triggers a few one-shots on spawn by accident.
    private static bool IsLooping(string eventName)
    {
        return eventName == "Play_main_music" || eventName == "Play_lake_ambience"
            || eventName == "Play_footsteps" || eventName.StartsWith("Play_enemy_growling");
    }

    private static void RemoveAll<T>(GameObject root) where T : Component
    {
        foreach (var component in root.GetComponentsInChildren<T>(true))
            UnityEngine.Object.DestroyImmediate(component);
    }
}
