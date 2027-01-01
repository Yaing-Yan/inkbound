// 一次性工程配置：Gamma 色彩空间、播放器设置、字体动态导入、主场景。
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class InkSetup
{
    const string SCENE = "Assets/Main.unity";

    [MenuItem("Ink/Setup Project")]
    public static void Run()
    {
        // Canvas 2D 的颜色混合发生在 sRGB/Gamma 空间，工程必须用 Gamma 才逐像素一致。
        PlayerSettings.colorSpace = ColorSpace.Gamma;
        PlayerSettings.companyName = "InkBound";
        PlayerSettings.productName = "墨界 INKBOUND";
        PlayerSettings.applicationIdentifier = "com.inkbound.inkbound";
        PlayerSettings.bundleVersion = "1.0.0";
        // 网页版失焦只是进入暂停界面、仍然继续渲染（rAF 不停），所以这里必须允许后台运行；
        // 失焦时的暂停由 InkBoot.OnApplicationFocus → InkGame.OnBlur() 负责。
        PlayerSettings.runInBackground = true;
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
        PlayerSettings.allowFullscreenSwitch = true;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.WebGL, ScriptingImplementation.IL2CPP);
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.iOS, ScriptingImplementation.IL2CPP);

        // WebGL：任意静态托管即可运行（启用解压回退，不依赖 Content-Encoding 头）。
        // 用 Brotli 而非 Gzip：data 文件 gzip 后 25.8 MiB，超过 Cloudflare Pages 单文件 25 MiB 上限。
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Brotli;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.dataCaching = true;
        // 自定义模板：画布铺满窗口、无 Unity 标志与白边，页面样式与原网页一致。
        PlayerSettings.WebGL.template = "PROJECT:InkBound";

        // Android
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

        // iOS：GitHub Actions 上以无签名方式编译，签名由使用者自行决定。
        PlayerSettings.iOS.appleEnableAutomaticSigning = false;
        PlayerSettings.iOS.appleDeveloperTeamID = "";
        PlayerSettings.iOS.targetOSVersionString = "13.0";

        ImportFont("Assets/Resources/Fonts/InkFontRegular.ttf");
        ImportFont("Assets/Resources/Fonts/InkFontMedium.ttf");

        AssetDatabase.Refresh();

        // 开屏由游戏自身绘制（Assets/Scripts/InkSplash.cs）：先「UpFuture」工作室图标，再「MADE WITH UNITY」署名。
        // 引擎自带开屏关闭——Unity 6.6 在 WebGL 上无法让自定义徽标与引擎标志分先后，只能同屏出现。
        PlayerSettings.SplashScreen.show = false;
        PlayerSettings.SplashScreen.showUnityLogo = false;
        PlayerSettings.SplashScreen.logos = new PlayerSettings.SplashScreenLogo[0];
        Debug.Log("[INK] splash show=" + PlayerSettings.SplashScreen.show +
                  " unityLogo=" + PlayerSettings.SplashScreen.showUnityLogo +
                  " logos=" + PlayerSettings.SplashScreen.logos.Length);

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var go = new GameObject("InkBoot");
        if (go.scene != scene) EditorSceneManager.MoveGameObjectToScene(go, scene);
        go.AddComponent<InkBoot>();
        EditorSceneManager.MarkSceneDirty(scene);
        bool saved = EditorSceneManager.SaveScene(scene, SCENE, false);

        // 复核：重新打开场景，确认物体确实写进了文件。
        var reopened = EditorSceneManager.OpenScene(SCENE, OpenSceneMode.Single);
        int roots = reopened.GetRootGameObjects().Length;
        Debug.Log("[INK] scene saved=" + saved + " roots=" + roots);
        if (roots == 0) throw new System.Exception("Main.unity 里没有物体，构建会得到空场景");

        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(SCENE, true) };

        AssetDatabase.SaveAssets();
        Debug.Log("[INK] setup done");
    }

    static void ImportFont(string path)
    {
        var imp = AssetImporter.GetAtPath(path) as TrueTypeFontImporter;
        if (imp == null) { Debug.LogWarning("[INK] font importer not found: " + path); return; }
        imp.fontTextureCase = FontTextureCase.Dynamic;
        imp.includeFontData = true;
        imp.fontRenderingMode = FontRenderingMode.Smooth;
        imp.SaveAndReimport();
    }
}
#endif
