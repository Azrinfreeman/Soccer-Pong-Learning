using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// One-click portfolio WebGL setup + headless build entry point.
/// Menu: Tools > Portfolio Demo > ...
/// Headless: Unity -batchmode -projectPath . -executeMethod PortfolioDemoSetup.BuildWebGL -quit
/// GitHub Pages has no custom headers, so: Gzip + Decompression Fallback ON, Data Caching OFF.
/// </summary>
public static class PortfolioDemoSetup
{
    private const string ResourcesDir = "Assets/Pong/Resources";
    private const string ProductionPath = ResourcesDir + "/BackendConfigProduction.asset";
    private const string DemoPath = ResourcesDir + "/BackendConfigDemo.asset";
    private const string ProductionBaseUrl = "https://app-hanana.com/pong2d/";

    [MenuItem("Tools/Portfolio Demo/Create Backend Configs")]
    public static void CreateBackendConfigs()
    {
        Directory.CreateDirectory(ResourcesDir);

        var prod = AssetDatabase.LoadAssetAtPath<BackendConfig>(ProductionPath);
        if (prod == null)
        {
            prod = ScriptableObject.CreateInstance<BackendConfig>();
            AssetDatabase.CreateAsset(prod, ProductionPath);
        }
        prod.mode = BackendMode.Remote;
        prod.baseUrl = ProductionBaseUrl;
        prod.insertMarkEndpoint = "insertmark.php";
        prod.fetchRankingEndpoint = "fetchRanking.php";
        prod.fetchDeleteEndpoint = "fetchDelete.php";
        prod.timeoutSeconds = 10;
        EditorUtility.SetDirty(prod);

        var demo = AssetDatabase.LoadAssetAtPath<BackendConfig>(DemoPath);
        if (demo == null)
        {
            demo = ScriptableObject.CreateInstance<BackendConfig>();
            AssetDatabase.CreateAsset(demo, DemoPath);
        }
        demo.mode = BackendMode.Local;
        demo.baseUrl = "";
        EditorUtility.SetDirty(demo);

        AssetDatabase.SaveAssets();
        Debug.Log($"[PortfolioDemo] Backend configs ready: {ProductionPath} (Remote), {DemoPath} (Local)");
    }

    [MenuItem("Tools/Portfolio Demo/Apply Web Release Settings")]
    public static void ApplyWebReleaseSettings()
    {
        var target = NamedBuildTarget.WebGL;

        PlayerSettings.SetIl2CppCodeGeneration(target, Il2CppCodeGeneration.OptimizeSize);
        PlayerSettings.SetManagedStrippingLevel(target, ManagedStrippingLevel.High);
        PlayerSettings.SetApiCompatibilityLevel(target, ApiCompatibilityLevel.NET_Standard); // .NET Standard 2.1 in Unity 6
        PlayerSettings.stripUnusedMeshComponents = true;

        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true; // GitHub Pages cannot send Content-Encoding
        PlayerSettings.WebGL.dataCaching = false;          // IndexedDB unavailable in sandboxed iframe
        PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.None;
        PlayerSettings.WebGL.debugSymbolMode = WebGLDebugSymbolMode.Off;
        PlayerSettings.WebGL.wasm2023 = true;
        // targetFrameRate=-1 is a runtime setting (Application.targetFrameRate);
        // WebGL already paces via requestAnimationFrame by default.

        // Offline-demo scripting define for the WebGL group only (Android untouched).
        PlayerSettings.SetScriptingDefineSymbolsForGroup(BuildTargetGroup.WebGL, "PORTFOLIO_DEMO");

        if (Directory.Exists("Assets/WebGLTemplates/Portfolio"))
            PlayerSettings.WebGL.template = "PROJECT:Portfolio";

        AssetDatabase.SaveAssets();

        Debug.Log(
            "[PortfolioDemo] Web settings saved:\n"
            + $"  compression={PlayerSettings.WebGL.compressionFormat} decompressionFallback={PlayerSettings.WebGL.decompressionFallback}\n"
            + $"  dataCaching={PlayerSettings.WebGL.dataCaching} exceptions={PlayerSettings.WebGL.exceptionSupport} wasm2023={PlayerSettings.WebGL.wasm2023}\n"
            + $"  template={PlayerSettings.WebGL.template}\n"
            + $"  defines={PlayerSettings.GetScriptingDefineSymbolsForGroup(BuildTargetGroup.WebGL)}");
    }

    [MenuItem("Tools/Portfolio Demo/Optimize WebGL Media (large files)")]
    public static void OptimizeWebGLMedia()
    {
        int texCount = 0;
        string[] texDirs = { "Assets/assets/pictures", "Assets/Alphabets", "Assets/200ppi" };
        foreach (string dir in texDirs)
        {
            if (!Directory.Exists(dir)) continue;
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { dir }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var info = new FileInfo(path);
                if (info.Length < 50 * 1024) continue; // skip tiny icons only
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;
                importer.isReadable = false;
                var settings = importer.GetPlatformTextureSettings("WebGL");
                settings.overridden = true;
                // Full-screen pitch/backgrounds live directly under pictures; icons/cards get 512.
                bool fullScreen = path.Contains("pictures/") && !path.Contains("/cards/") && !path.Contains("/icons/");
                settings.maxTextureSize = fullScreen ? 1024 : 512;
                settings.textureCompression = TextureImporterCompression.CompressedHQ;
                settings.crunchedCompression = true;
                settings.compressionQuality = 70;
                importer.SetPlatformTextureSettings(settings);
                importer.SaveAndReimport();
                texCount++;
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"[PortfolioDemo] WebGL texture overrides applied: {texCount} textures (audio is applied only during BuildWebGL).");
    }

    // Unity 6000.6 rejects WebGL audio platform overrides, and the repo keeps main's
    // default audio import settings (used by Android). So the smaller web audio
    // settings are applied only for the duration of a WebGL build, then the original
    // .meta files are restored byte-for-byte.
    static Dictionary<string, string> ApplyWebAudioTemporarily()
    {
        var originals = new Dictionary<string, string>();
        string[] audioDirs = { "Assets/assets/sfx", "Assets/assets/pictures/audio", "Assets/Sounds", "Assets/Pong/Audio", "Assets/Alphabets" };
        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (string dir in audioDirs)
            {
                if (!Directory.Exists(dir)) continue;
                foreach (string guid in AssetDatabase.FindAssets("t:AudioClip", new[] { dir }))
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    if (originals.ContainsKey(path)) continue;
                    if (new FileInfo(path).Length < 20 * 1024) continue; // skip tiny UI blips only
                    var importer = AssetImporter.GetAtPath(path) as AudioImporter;
                    if (importer == null) continue;
                    originals[path] = File.ReadAllText(path + ".meta");

                    var settings = importer.defaultSampleSettings;
                    settings.loadType = AudioClipLoadType.CompressedInMemory;
                    settings.compressionFormat = AudioCompressionFormat.Vorbis;
                    string lower = path.ToLowerInvariant();
                    bool isMusic = lower.Contains("pong/audio") || lower.Contains("music");
                    settings.quality = isMusic ? 0.45f : 0.35f;
                    if (isMusic)
                        settings.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate;
                    else // voice clips & SFX: speech stays clear at 22 kHz
                    {
                        settings.sampleRateSetting = AudioSampleRateSetting.OverrideSampleRate;
                        settings.sampleRateOverride = 22050;
                    }
                    importer.defaultSampleSettings = settings;
                    importer.forceToMono = true;
                    importer.SaveAndReimport();
                }
            }
        }
        finally { AssetDatabase.StopAssetEditing(); }
        Debug.Log($"[PortfolioDemo] Web audio settings applied temporarily to {originals.Count} clips.");
        return originals;
    }

    static void RestoreAudio(Dictionary<string, string> originals)
    {
        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (var kv in originals)
            {
                File.WriteAllText(kv.Key + ".meta", kv.Value);
                AssetDatabase.ImportAsset(kv.Key, ImportAssetOptions.ForceUpdate);
            }
        }
        finally { AssetDatabase.StopAssetEditing(); }
        Debug.Log($"[PortfolioDemo] Restored original audio import settings on {originals.Count} clips.");
    }

    // Headless entry point: -executeMethod PortfolioDemoSetup.BuildWebGL
    public static void BuildWebGL()
    {
        CreateBackendConfigs();
        ApplyWebReleaseSettings();

        var scenes = new List<string>();
        foreach (var s in EditorBuildSettings.scenes)
            if (s.enabled) scenes.Add(s.path);
        if (scenes.Count == 0)
        {
            Debug.LogError("[PortfolioDemo] No enabled scenes in Build Settings.");
            if (Application.isBatchMode) EditorApplication.Exit(2);
            return;
        }

        string outDir = Path.GetFullPath("Build/WebGL");
        // BuildPipeline creates the folder; log the report total size at the end.
        var options = new BuildPlayerOptions
        {
            scenes = scenes.ToArray(),
            locationPathName = outDir,
            target = BuildTarget.WebGL,
            targetGroup = BuildTargetGroup.WebGL,
            options = BuildOptions.None,
        };

        var audioOriginals = ApplyWebAudioTemporarily();
        BuildReport report;
        try { report = BuildPipeline.BuildPlayer(options); }
        finally { RestoreAudio(audioOriginals); }
        var summary = report.summary;
        Debug.Log($"[PortfolioDemo] Build result={summary.result} totalSize={report.summary.totalSize} errors={summary.totalErrors} warnings={summary.totalWarnings}");
        foreach (var step in report.steps)
            if (step.messages != null)
                foreach (var m in step.messages)
                    if (m.type == LogType.Error || m.type == LogType.Warning)
                        Debug.LogWarning($"[PortfolioDemo] {m.type} {m.content}");

        if (Application.isBatchMode) // never close an interactive editor
            EditorApplication.Exit(summary.result == BuildResult.Succeeded ? 0 : 1);
    }
}
