// 开屏：先「UpFuture」工作室图标，再「MADE WITH UNITY」署名，两屏都由游戏自身的笔法绘制。
// 引擎自带的开屏（Made with Unity 标志）已关闭——Unity 6.6 在 WebGL 上无法让自定义徽标与引擎标志分先后，
// 故改为全程在游戏画面内呈现，四端一致。
using System;
using UnityEngine;

public partial class InkGame
{
    public const double SPLASH_STAGE = 2.2;   // 每屏时长（秒）
    public double splashT = 0;                // 开屏已播时长
    public bool splashDone = false;           // 开屏是否已结束

    public void skipSplash() { splashDone = true; }

    // 淡入淡出包络：首尾各占 22%。
    static double SplashFade(double u)
    {
        double a = Math.Min(1.0, u / 0.22);
        double b = Math.Min(1.0, (1.0 - u) / 0.22);
        double v = Math.Min(a, b);
        return v < 0 ? 0 : (v > 1 ? 1 : v);
    }

    public void drawSplash()
    {
        double u = splashT / SPLASH_STAGE;
        if (u < 1) { drawSplashStudio(u); return; }
        drawSplashUnity(u - 1);
    }

    // 第一屏：朱印「上挑之箭」+ 名号
    void drawSplashStudio(double u)
    {
        double a = SplashFade(u);
        if (a <= 0) return;
        double cx = W / 2, cy = H / 2;
        double s = Math.Min(W, H) * 0.19;
        double top = cy - s * 0.62;
        Color seal = Hex("#b8332a");
        Color cream = Hex("#f2ede0");

        ctx.textAlign = 1;
        ctx.globalAlpha = (float)a;

        // 朱印
        ctx.fillStyle = seal;
        ctx.BeginPath();
        ctx.Rect((float)(cx - s / 2), (float)(top - s / 2), (float)s, (float)s);
        ctx.Fill();
        // 印内细框
        ctx.strokeStyle = cream;
        ctx.lineWidth = (float)Math.Max(1.5, s * 0.035);
        sRect(cx - s / 2 + s * 0.12, top - s / 2 + s * 0.12, s * 0.76, s * 0.76, s * 0.012, 3);
        // 上挑之箭
        ctx.fillStyle = cream;
        ctx.BeginPath();
        ctx.MoveTo((float)cx, (float)(top - s * 0.27));
        ctx.LineTo((float)(cx + s * 0.24), (float)(top + s * 0.02));
        ctx.LineTo((float)(cx + s * 0.11), (float)(top + s * 0.02));
        ctx.LineTo((float)(cx + s * 0.11), (float)(top + s * 0.29));
        ctx.LineTo((float)(cx - s * 0.11), (float)(top + s * 0.29));
        ctx.LineTo((float)(cx - s * 0.11), (float)(top + s * 0.02));
        ctx.LineTo((float)(cx - s * 0.24), (float)(top + s * 0.02));
        ctx.ClosePath();
        ctx.Fill();

        // 名号
        double fs = Math.Min(s * 0.42, W * 0.085);
        ctx.fillStyle = INK;
        font(fs, 700);
        ctx.FillText("「UpFuture」", (float)cx, (float)(top + s / 2 + fs * 1.02));
        // 墨线
        double yLine = top + s / 2 + fs * 1.02 + fs * 0.44;
        double hw = Math.Min(W * 0.28, fs * 3.4);
        ctx.strokeStyle = INK;
        ctx.lineWidth = (float)Math.Max(2, fs * 0.06);
        ctx.globalAlpha = (float)(a * 0.55);
        sLine(cx - hw, yLine, cx + hw, yLine, 2.4, 9);
        ctx.globalAlpha = 1f;
    }

    // 第二屏：MADE WITH UNITY
    void drawSplashUnity(double u)
    {
        double a = SplashFade(u);
        if (a <= 0) return;
        double cx = W / 2, cy = H / 2;
        double fs = Math.Min(W * 0.085, 74);

        ctx.textAlign = 1;
        ctx.fillStyle = INK;
        font(fs, 700);
        ctx.globalAlpha = (float)a;
        ctx.FillText("MADE WITH UNITY", (float)cx, (float)(cy + fs * 0.32));

        double hw = Math.Min(W * 0.3, fs * 3.6);
        ctx.strokeStyle = INK;
        ctx.lineWidth = (float)Math.Max(2, fs * 0.06);
        ctx.globalAlpha = (float)(a * 0.55);
        sLine(cx - hw, cy + fs * 0.9, cx + hw, cy + fs * 0.9, 2.4, 13);
        ctx.globalAlpha = 1f;
    }
}
