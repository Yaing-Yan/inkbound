// 引导：正交相机 + 离屏 RenderTexture（渲染倍率 = S.res × 设备像素比）+ 动态网格 + 贴回屏幕。
// 逻辑坐标 = CSS 像素（对应网页版 innerWidth / innerHeight）；渲染目标按设备像素取尺寸
// （round(W*BS) × round(H*BS)，其中 BS 已含 devicePixelRatio），否则在 2× 屏上会被 GPU 放大发糊。
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class InkBlitter : MonoBehaviour
{
    public RenderTexture source;

    void OnRenderImage(RenderTexture src, RenderTexture dest)
    {
        Graphics.Blit(source != null ? source : src, dest);
    }
}

public class InkBoot : MonoBehaviour
{
    const int LAYER_INK = 8;

    public InkGame game;
    InkCanvas cv;

    Camera camInk;
    InkBlitter blitter;
    RenderTexture rt;
    int rtW, rtH;
    double lastW = -1, lastH = -1;

    Mesh mesh;
    MeshRenderer mr;
    Material matSolid;
    readonly Material[] matFont = new Material[2];
    readonly List<Material> matList = new List<Material>();
    readonly List<List<int>> subList = new List<List<int>>();

    float themeT;
    bool lastSysDark;
    bool diagDone;
    Vector3 lastMousePos = new Vector3(-1f, -1f, -1f);

    static readonly Dictionary<KeyCode, string> KEYMAP = BuildKeyMap();

    static Dictionary<KeyCode, string> BuildKeyMap()
    {
        var d = new Dictionary<KeyCode, string>();
        // KeyCode 的字母成员名是 A…Z（97…122 连续），网页版的 e.code 则是 KeyA…KeyZ。
        for (int i = 0; i < 26; i++)
        {
            char c = (char)('A' + i);
            d[(KeyCode)((int)KeyCode.A + i)] = "Key" + c;
        }
        for (int i = 0; i <= 9; i++)
        {
            string n = "Alpha" + i;
            d[(KeyCode)Enum.Parse(typeof(KeyCode), n)] = "Digit" + i;
        }
        d[KeyCode.Space] = "Space";
        d[KeyCode.Return] = "Enter";
        d[KeyCode.KeypadEnter] = "Enter";
        d[KeyCode.Escape] = "Escape";
        d[KeyCode.LeftShift] = "ShiftLeft";
        d[KeyCode.RightShift] = "ShiftRight";
        d[KeyCode.Minus] = "Minus";
        d[KeyCode.UpArrow] = "ArrowUp";
        d[KeyCode.DownArrow] = "ArrowDown";
        d[KeyCode.LeftArrow] = "ArrowLeft";
        d[KeyCode.RightArrow] = "ArrowRight";
        return d;
    }

    void Awake()
    {
        Application.targetFrameRate = Application.isMobilePlatform ? 60 : -1;
        QualitySettings.vSyncCount = Application.isMobilePlatform ? 0 : 1;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        Input.multiTouchEnabled = true;
        Input.simulateMouseWithTouches = false;

        game = new InkGame();
        cv = new InkCanvas();
        game.ctx = cv;
        LoadFonts();

        Shader solid = LoadShader("Shaders/InkSolid", "Ink/Solid");
        Shader tex = LoadShader("Shaders/InkTextured", "Ink/Textured");
        matSolid = new Material(solid);
        matFont[0] = new Material(tex);
        matFont[1] = new Material(tex);

        mesh = new Mesh { name = "InkMesh" };
        mesh.MarkDynamic();
        var inkGo = new GameObject("InkMesh");
        inkGo.layer = LAYER_INK;
        inkGo.transform.SetParent(transform, false);
        inkGo.AddComponent<MeshFilter>().sharedMesh = mesh;
        mr = inkGo.AddComponent<MeshRenderer>();
        mr.shadowCastingMode = ShadowCastingMode.Off;
        mr.receiveShadows = false;
        mr.lightProbeUsage = LightProbeUsage.Off;
        mr.reflectionProbeUsage = ReflectionProbeUsage.Off;
        mr.sharedMaterials = new[] { matSolid };

        var camGo = new GameObject("InkCamera");
        camGo.transform.SetParent(transform, false);
        camInk = camGo.AddComponent<Camera>();
        camInk.orthographic = true;
        camInk.clearFlags = CameraClearFlags.SolidColor;
        camInk.backgroundColor = Color.black;
        camInk.nearClipPlane = 0.1f;
        camInk.farClipPlane = 100f;
        camInk.cullingMask = 1 << LAYER_INK;
        camInk.useOcclusionCulling = false;
        camInk.allowHDR = false;
        camInk.depth = -10;

        var blitGo = new GameObject("InkBlitCamera");
        blitGo.transform.SetParent(transform, false);
        Camera camBlit = blitGo.AddComponent<Camera>();
        camBlit.orthographic = true;
        camBlit.clearFlags = CameraClearFlags.SolidColor;
        camBlit.backgroundColor = Color.black;
        camBlit.cullingMask = 0;
        camBlit.depth = 0;
        camBlit.useOcclusionCulling = false;
        blitter = blitGo.AddComponent<InkBlitter>();
    }

    static Shader LoadShader(string resPath, string shaderName)
    {
        Shader s = Resources.Load<Shader>(resPath);
        if (s == null) s = Shader.Find(shaderName);
        return s;
    }

    void LoadFonts()
    {
        Font f0 = Resources.Load<Font>("Fonts/InkFontRegular");
        Font f1 = Resources.Load<Font>("Fonts/InkFontMedium");
        if (f0 == null || f1 == null)
        {
            // 退回网页版的字体栈：'Kaiti SC','KaiTi','STKaiti','FangSong',serif
            Font os = null;
            try { os = Font.CreateDynamicFontFromOSFont(new[] { "Kaiti SC", "KaiTi", "STKaiti", "FangSong" }, 16); }
            catch { }
            if (f0 == null) f0 = os;
            if (f1 == null) f1 = os;
        }
        cv.fonts.fonts[0] = f0;
        cv.fonts.fonts[1] = f1;
    }

    void Start()
    {
        game.touchMode = Input.touchSupported || Application.isMobilePlatform;
        game.screenW = LogicalW();
        game.screenH = LogicalH();
        game.Startup(game.screenW, game.screenH);
        lastW = game.screenW; lastH = game.screenH;
        EnsureRT();
        lastSysDark = game.sysDark();
    }

    // ---------------- 逻辑尺寸（CSS 像素） ----------------
    static double Dpr()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        return 1;
#else
        if (!Application.isMobilePlatform) return 1;
#if UNITY_IOS && !UNITY_EDITOR
        int mx = Mathf.Max(Screen.width, Screen.height), mn = Mathf.Min(Screen.width, Screen.height);
        if (mn <= 0) return 2;
        if ((double)mx / mn < 1.5) return 2;          // iPad
        return mx >= 2200 ? 3 : 2;                     // iPhone
#else
        float dpi = Screen.dpi;
        return dpi > 0f ? Mathf.Clamp(dpi / 160f, 1f, 4f) : 2;
#endif
#endif
    }

    // 逻辑坐标锁定到「设计高度 720」：窗口大小与浏览器缩放只改变画面的物理大小，
    // 不改变游戏内部的相对尺度（世界尺寸、UI 版式、字号比例），因此各端、各缩放级别表现一致。
    // 设计基准 1280×720：16:9 窗口即 W=1280、H=720；宽度随宽高比变化（竖屏手机 W≈332）。
    public const double REF_H = 720.0;

    static bool CssSize(out double w, out double h)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        int iw, ih;
        if (InkFileIO.TryCssSize(out iw, out ih) && iw > 0 && ih > 0) { w = iw; h = ih; return true; }
        if (Screen.width > 0 && Screen.height > 0) { w = Screen.width; h = Screen.height; return true; }
        w = 0; h = 0; return false;
#else
        double d = Dpr();
        if (Screen.width > 0 && Screen.height > 0) { w = Screen.width / d; h = Screen.height / d; return true; }
        w = 0; h = 0; return false;
#endif
    }

    static double LogicalH() { return REF_H; }

    static double LogicalW()
    {
        double cw, ch;
        if (!CssSize(out cw, out ch)) return REF_H;
        return REF_H * cw / ch;
    }

    // 渲染倍率 = S.res × 设备像素比。WebGL 的 canvas 按 devicePixelRatio 放大（Screen.width 就是它的像素宽），
    // 若离屏目标仍按 CSS 像素取尺寸，整幅画面会被 GPU 双线性放大而发糊——网页版由浏览器放大，同样发虚。
    void SyncRenderScale()
    {
        double dev = (game.W > 0 && Screen.width > 0) ? (double)Screen.width / game.W : 1.0;
        if (dev < 0.5) dev = 0.5;
        if (dev > 4.0) dev = 4.0;
        game.BS = game.S.res * dev;
    }

    // ---------------- 离屏渲染目标 ----------------
    void EnsureRT()
    {
        SyncRenderScale();
        int w = Mathf.Max(1, Mathf.RoundToInt((float)(game.W * game.BS)));
        int h = Mathf.Max(1, Mathf.RoundToInt((float)(game.H * game.BS)));
        if (rt != null && w == rtW && h == rtH) { cv.devH = rtH; return; }
        if (rt != null)
        {
            camInk.targetTexture = null;
            rt.Release();
            Destroy(rt);
            rt = null;
        }
        rtW = w; rtH = h;
        rt = new RenderTexture(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default);
        // 高分辨率下把 MSAA 降到 2×，免得显存与填充率吃紧。
        rt.antiAliasing = (long)w * h > 2500000 ? 2 : 4;
        rt.filterMode = FilterMode.Bilinear;
        rt.wrapMode = TextureWrapMode.Clamp;
        rt.name = "InkRT";
        rt.Create();
        camInk.targetTexture = rt;
        camInk.orthographicSize = h * 0.5f;
        camInk.aspect = (float)w / h;
        camInk.transform.position = new Vector3(w * 0.5f, h * 0.5f, -10f);
        camInk.transform.rotation = Quaternion.identity;
        blitter.source = rt;
        cv.devH = rtH;
        cv.BeginFrame();
    }

    // ---------------- 主循环 ----------------
    void Update()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        string picked = InkFileIO.PollPicked();
        if (picked != null) game.ImportFromJson(picked);
#endif
        PollSize();
        PollTheme(Time.unscaledDeltaTime);
        PollInput();
        SyncRenderScale();

        cv.BeginFrame();
        game.Frame(Time.unscaledDeltaTime);
        cv.Flush();
        BuildMesh();

#if UNITY_WEBGL && !UNITY_EDITOR
        if (++botFrame % 3 == 0 && InkFileIO.BotOn() != 0) PushBotState();
#endif
        if (!diagDone && cv.verts.Count > 0)
        {
            diagDone = true;
            float minY = 1e9f, maxY = -1e9f, minX = 1e9f, maxX = -1e9f;
            for (int i = 0; i < cv.verts.Count; i++)
            {
                Vector3 v = cv.verts[i];
                if (v.x < minX) minX = v.x; if (v.x > maxX) maxX = v.x;
                if (v.y < minY) minY = v.y; if (v.y > maxY) maxY = v.y;
            }
            Debug.Log("[INKDIAG] screen=" + Screen.width + "x" + Screen.height +
                      " game=" + game.W + "x" + game.H + " BS=" + game.BS +
                      " rt=" + rtW + "x" + rtH + " devH=" + cv.devH +
                      " verts=" + cv.verts.Count + " ops=" + cv.ops.Count +
                      " x=[" + minX + "," + maxX + "] y=[" + minY + "," + maxY + "]" +
                      " theme=" + game.S.theme + " eff=" + game.effTheme() +
                      " paper=" + game.PAPER + " ink=" + game.INK +
                      " camSize=" + camInk.orthographicSize + " aspect=" + camInk.aspect +
                      " camPos=" + camInk.transform.position);
        }
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    int botFrame = 0;
    readonly System.Text.StringBuilder botSb = new System.Text.StringBuilder(512);

    // 测试用状态桥：把玩家 / 敌人 / 敌弹 / 镜头推给页面，供自动游玩 bot 读取
    void PushBotState()
    {
        var sb = botSb;
        sb.Length = 0;
        sb.Append((int)game.P.x).Append(',').Append((int)game.P.y).Append(',').Append((int)game.P.hp).Append('|');
        for (int i = 0; i < game.enemies.Count && i < 24; i++)
        {
            var e = game.enemies[i];
            if (i > 0) sb.Append(';');
            sb.Append((int)e.x).Append(',').Append((int)e.y).Append(',').Append((int)e.r).Append(',').Append(e.type);
        }
        sb.Append('|');
        for (int i = 0; i < game.ebullets.Count && i < 80; i++)
        {
            var b = game.ebullets[i];
            if (i > 0) sb.Append(';');
            sb.Append((int)b.x).Append(',').Append((int)b.y).Append(',').Append((int)b.vx).Append(',').Append((int)b.vy);
        }
        sb.Append('|').Append((int)(game.cs * 1000)).Append(',').Append((int)game.cox).Append(',').Append((int)game.coy);
        InkFileIO.SetState(sb.ToString());
    }
#endif

    void PollSize()
    {
        double w = LogicalW(), h = LogicalH();
        if (w != lastW || h != lastH)
        {
            lastW = w; lastH = h;
            game.screenW = w; game.screenH = h;
            game.resizeScreen();
        }
        EnsureRT();
    }

    void PollTheme(float dt)
    {
        themeT -= dt;
        if (themeT > 0f) return;
        themeT = 0.5f;
        bool d = game.sysDark();
        if (d != lastSysDark)
        {
            lastSysDark = d;
            if (game.S.theme == "auto") game.applyTheme();
        }
    }

    void PollInput()
    {
        foreach (var kv in KEYMAP)
        {
            if (Input.GetKeyDown(kv.Key)) game.OnKeyDown(kv.Value);
            else if (Input.GetKeyUp(kv.Key)) game.OnKeyUp(kv.Value);
        }

        double sx = Screen.width > 0 ? game.W / Screen.width : 1;
        double sy = Screen.height > 0 ? game.H / Screen.height : 1;

        int n = Input.touchCount;
        if (n > 0)
        {
            for (int i = 0; i < n; i++)
            {
                Touch t = Input.GetTouch(i);
                double x = t.position.x * sx, y = (Screen.height - t.position.y) * sy;
                switch (t.phase)
                {
                    case TouchPhase.Began:
                        game.OnTouchStart(t.fingerId, x, y); break;
                    case TouchPhase.Moved:
                    case TouchPhase.Stationary:
                        game.OnTouchMove(t.fingerId, x, y); break;
                    case TouchPhase.Ended:
                    case TouchPhase.Canceled:
                        game.OnTouchEnd(t.fingerId, x, y); break;
                }
            }
            return;
        }

        if (!Input.mousePresent) return;

        Vector3 mp = Input.mousePosition;
        double mx = mp.x * sx, my = (Screen.height - mp.y) * sy;
        if (mp != lastMousePos)
        {
            lastMousePos = mp;
            game.OnMouseMove(mx, my, true);
        }
        for (int b = 0; b < 3; b++)
        {
            if (Input.GetMouseButtonDown(b)) game.OnMouseDown(b, mx, my);
            if (Input.GetMouseButtonUp(b)) game.OnMouseUp(b, mx, my);
        }
        float wheel = Input.mouseScrollDelta.y;
        if (wheel != 0f) game.OnWheel(-wheel * 100.0);
    }

    void OnApplicationFocus(bool focus)
    {
        if (!focus && game != null) game.OnBlur();
    }

    void OnApplicationPause(bool paused)
    {
        if (paused && game != null) game.OnBlur();
    }

    // ---------------- 网格提交 ----------------
    void BuildMesh()
    {
        int vc = cv.verts.Count;
        matList.Clear();
        subList.Clear();
        for (int i = 0; i < cv.ops.Count; i++)
        {
            InkCanvas.Op op = cv.ops[i];
            if (op.tris == null || op.tris.Count == 0) continue;
            Material m = op.mat == 0 ? matSolid : matFont[Mathf.Clamp(op.mat - 1, 0, 1)];
            if (matList.Count > 0 && matList[matList.Count - 1] == m) subList[subList.Count - 1].AddRange(op.tris);
            else { matList.Add(m); subList.Add(new List<int>(op.tris)); }
        }
        if (vc == 0 || subList.Count == 0)
        {
            mesh.Clear();
            return;
        }
        matFont[0].mainTexture = cv.fonts.Tex(0);
        matFont[1].mainTexture = cv.fonts.Tex(1);

        mesh.Clear();
        mesh.indexFormat = vc > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16;
        mesh.SetVertices(cv.verts);
        mesh.SetColors(cv.cols);
        mesh.SetUVs(0, cv.uvs);
        mesh.subMeshCount = subList.Count;
        for (int i = 0; i < subList.Count; i++) mesh.SetTriangles(subList[i], i, false);
        mesh.bounds = new Bounds(new Vector3(rtW * 0.5f, rtH * 0.5f, 0f), new Vector3(rtW * 2f, rtH * 2f, 10f));
        mr.sharedMaterials = matList.ToArray();
    }
}
