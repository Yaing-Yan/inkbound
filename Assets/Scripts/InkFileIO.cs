// 存档导入导出与运行环境探测的跨平台封装。
// WebGL：经 jslib 走浏览器下载 / 选择文件，并读取 CSS 尺寸与系统昼夜；
// iOS：经 .mm 读取系统深浅色；其余平台：导出/导入由 InkGame 直接读写 persistentDataPath。
using System;
using System.Runtime.InteropServices;
using UnityEngine;

public static class InkFileIO
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] static extern void InkDownload(string name, string json);
    [DllImport("__Internal")] static extern void InkPickFile();
    [DllImport("__Internal")] static extern int InkPickedLen();
    [DllImport("__Internal")] static extern int InkPickedCopy(byte[] buf, int maxLen);
    [DllImport("__Internal")] static extern int InkBotOn();
    [DllImport("__Internal")] static extern void InkSetState(string s);
    [DllImport("__Internal")] static extern int InkCssWidth();
    [DllImport("__Internal")] static extern int InkCssHeight();
    [DllImport("__Internal")] static extern int InkSysDark();
    [DllImport("__Internal")] static extern void InkVibrate(int ms);
    [DllImport("__Internal")] static extern void InkSetPageColor(int rgb);

    public static int BotOn() { try { return InkBotOn(); } catch { return 0; } }
    public static void SetState(string s) { try { InkSetState(s); } catch { } }
    public static void Download(string name, string json) { InkDownload(name, json); }
    public static void PickFile() { InkPickFile(); }
    // 未就绪返回 null；就绪则把文本拷进托管缓冲区（空文件返回 ""）。
    public static string PollPicked()
    {
        try
        {
            int n = InkPickedLen();
            if (n < 0) return null;
            byte[] buf = new byte[Math.Max(1, n + 1)];
            int got = InkPickedCopy(buf, buf.Length);
            if (got <= 0) return "";
            return System.Text.Encoding.UTF8.GetString(buf, 0, got);
        }
        catch { return null; }
    }
    public static bool TryCssSize(out int w, out int h)
    {
        w = 0; h = 0;
        try { w = InkCssWidth(); h = InkCssHeight(); } catch { }
        return w > 0 && h > 0;
    }
    public static bool SysDark() { try { return InkSysDark() != 0; } catch { return false; } }
    public static void Vibrate(int ms) { try { InkVibrate(ms); } catch { } }
    public static void SetPageColor(Color c)
    {
        try
        {
            int rgb = (Mathf.RoundToInt(c.r * 255f) << 16) | (Mathf.RoundToInt(c.g * 255f) << 8) | Mathf.RoundToInt(c.b * 255f);
            InkSetPageColor(rgb);
        }
        catch { }
    }
#else
    public static void Download(string name, string json) { }
    public static void PickFile() { }
    public static string PollPicked() { return null; }
    public static bool TryCssSize(out int w, out int h) { w = 0; h = 0; return false; }
    public static bool SysDark() { return false; }
    public static void Vibrate(int ms) { }
    public static void SetPageColor(Color c) { }
#endif

#if UNITY_IOS && !UNITY_EDITOR
    [DllImport("__Internal")] static extern bool InkIOSDark();
    public static bool IOSDark() { try { return InkIOSDark(); } catch { return false; } }
#else
    public static bool IOSDark() { return false; }
#endif
}
