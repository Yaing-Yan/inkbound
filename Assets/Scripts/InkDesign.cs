// 设计系统（P1 初版）：字号阶梯、8pt 栅格、缓动库。
// 规范是默认值而非铁律——标题、战斗数字与特殊演出可以突破。
using System;

public static class InkDesign
{
    // 8pt 栅格
    public const float G = 8f;
    // 字号阶梯（默认）
    public const float T12 = 12f, T14 = 14f, T16 = 16f, T20 = 20f, T28 = 28f, T40 = 40f, T64 = 64f, T96 = 96f, T150 = 150f;

    public static double Clamp01(double t) { return t < 0 ? 0 : (t > 1 ? 1 : t); }
    public static double Lerp(double a, double b, double t) { return a + (b - a) * t; }

    // —— 缓动 ——
    public static double OutExpo(double t) { t = Clamp01(t); return t >= 1 ? 1 : 1 - Math.Pow(2, -10 * t); }
    public static double OutCubic(double t) { t = Clamp01(t); double u = 1 - t; return 1 - u * u * u; }
    public static double InOutCubic(double t) { t = Clamp01(t); return t < 0.5 ? 4 * t * t * t : 1 - Math.Pow(-2 * t + 2, 3) / 2; }
    public static double BackOut(double t) { t = Clamp01(t); const double c1 = 1.70158, c3 = c1 + 1; double u = t - 1; return 1 + c3 * u * u * u + c1 * u * u; }
    public static double Spring(double t) { t = Clamp01(t); if (t >= 1) return 1; return 1 - Math.Exp(-6 * t) * Math.Cos(10 * t); }

    // 分段：delay 之前为 0，之后按 ease 推进（返回 0..1 的进度）
    public static double Staged(double t, double delay, double dur)
    {
        if (t <= delay) return 0;
        return Clamp01((t - delay) / Math.Max(1e-6, dur));
    }
}
