// 四平台构建：WebGL / Linux / Android / iOS。
#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildAll
{
    const string SCENE = "Assets/Main.unity";

    static void Log(string s) { Debug.Log("[INK] " + s); }

    static string Root { get { return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Builds")); } }

    [MenuItem("Ink/Build All")]
    public static void BuildEvery() { BuildWebGL(); BuildLinux(); BuildAndroid(); BuildIOS(); }

    public static void BuildWebGL() { Build(BuildTarget.WebGL, Path.Combine(Root, "WebGL")); }
    public static void BuildLinux() { Build(BuildTarget.StandaloneLinux64, Path.Combine(Root, "Linux", "InkBound.x86_64")); }
    public static void BuildAndroid() { Build(BuildTarget.Android, Path.Combine(Root, "Android", "InkBound.apk")); }
    public static void BuildIOS() { Build(BuildTarget.iOS, Path.Combine(Root, "iOS")); }

    static void Build(BuildTarget target, string path)
    {
        ConfigureAndroidSdk();
        var grp = BuildPipeline.GetBuildTargetGroup(target);
        if (!BuildPipeline.IsBuildTargetSupported(grp, target))
        {
            Log("target not supported on this editor: " + target);
            return;
        }
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        var opts = new BuildPlayerOptions
        {
            scenes = new[] { SCENE },
            locationPathName = path,
            target = target,
            options = BuildOptions.None
        };
        var rep = BuildPipeline.BuildPlayer(opts);
        Log("build " + target + " result=" + rep.summary.result + " size=" + rep.summary.totalSize +
            " errors=" + rep.summary.totalErrors + " out=" + rep.summary.outputPath);
        if (rep.summary.result != BuildResult.Succeeded)
            throw new Exception("build failed: " + target);
    }

    // Linux 上用本机 Android SDK；其它平台/CI 上若环境变量已给则不覆盖。
    static void ConfigureAndroidSdk()
    {
        try
        {
            string sdk = Environment.GetEnvironmentVariable("ANDROID_SDK_ROOT");
            if (string.IsNullOrEmpty(sdk)) sdk = "/home/yanshangxuan/Android/Sdk";
            if (!Directory.Exists(sdk)) return;
            EditorPrefs.SetString("AndroidSdkRoot", sdk);
            string ndkDir = Path.Combine(sdk, "ndk");
            if (Directory.Exists(ndkDir))
            {
                string ndk = Directory.GetDirectories(ndkDir).OrderBy(d => d).LastOrDefault();
                if (ndk != null) EditorPrefs.SetString("AndroidNdkRoot", ndk);
            }
            string jdk = Path.Combine(EditorApplication.applicationContentsPath, "PlaybackEngines/AndroidPlayer/OpenJDK");
            if (Directory.Exists(jdk)) EditorPrefs.SetString("JdkPath", jdk);
        }
        catch (Exception e) { Log("android prefs error: " + e.Message); }
    }
}
#endif
