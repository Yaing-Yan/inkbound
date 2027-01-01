// UpFuture 工作室图标：矢量重绘 upfuture-icon-animated.svg（512×512），
// 并按其 CSS 关键帧实现入场与 3.6s 循环动画（墨池描线生长 → 墨珠升起 → 溅墨迸出 → 箭头跃出 → 悬浮）。
// 纯矢量绘制，不占贴图体积，任何分辨率下都清晰。
using System;
using UnityEngine;

public static class InkStudioIcon
{
    const double TAU = Math.PI * 2.0;

    struct Mat { public double a, b, c, d, e, f; }
    static Mat Tr(double x, double y) { return new Mat { a = 1, d = 1, e = x, f = y }; }
    static Mat Sc(double sx, double sy) { return new Mat { a = sx, d = sy }; }
    static Mat Ro(double deg) { double r = deg * Math.PI / 180.0; double c = Math.Cos(r), s = Math.Sin(r); return new Mat { a = c, b = s, c = -s, d = c }; }
    static Mat Mul(Mat m, Mat n)
    {
        return new Mat
        {
            a = m.a * n.a + m.c * n.b, b = m.b * n.a + m.d * n.b,
            c = m.a * n.c + m.c * n.d, d = m.b * n.c + m.d * n.d,
            e = m.a * n.e + m.c * n.f + m.e, f = m.b * n.e + m.d * n.f + m.f
        };
    }
    static void Apply(InkCanvas ctx, double bs, Mat m)
    {
        ctx.SetTransform((float)(bs * m.a), (float)(bs * m.b), (float)(bs * m.c), (float)(bs * m.d), (float)(bs * m.e), (float)(bs * m.f));
    }

    // cubic-bezier(x1,y1,x2,y2) 缓动
    static double Ease(double u, double x1, double y1, double x2, double y2)
    {
        if (u <= 0) return 0;
        if (u >= 1) return 1;
        double lo = 0, hi = 1, s = u;
        for (int i = 0; i < 26; i++)
        {
            s = (lo + hi) * 0.5;
            double x = 3 * (1 - s) * (1 - s) * s * x1 + 3 * (1 - s) * s * s * x2 + s * s * s;
            if (x < u) lo = s; else hi = s;
        }
        return 3 * (1 - s) * (1 - s) * s * y1 + 3 * (1 - s) * s * s * y2 + s * s * s;
    }

    // 单次动画进度（delay 之前为 0：对应 backwards 填充）
    static double Once(double t, double delay, double dur)
    {
        double lt = t - delay;
        if (lt <= 0) return 0;
        if (lt >= dur) return 1;
        return lt / dur;
    }
    // 无限循环相位 0..1（delay 之前为 0）
    static double Loop(double t, double delay, double dur)
    {
        double lt = t - delay;
        if (lt < 0) return 0;
        return (lt % dur) / dur;
    }
    // 0 → 1 → 0 的呼吸
    static double Ping(double u) { return 0.5 - 0.5 * Math.Cos(u * TAU); }

    // ---- 静态折线（SVG 坐标） ----
    static Vector2[] pool;      // 墨池轮廓（闭合）
    static double poolLen;
    static Vector2[] rip1, rip2;

    static void AddCubic(System.Collections.Generic.List<Vector2> l, double x0, double y0, double x1, double y1, double x2, double y2, double x3, double y3, int n = 12)
    {
        for (int i = 1; i <= n; i++)
        {
            double t = (double)i / n, u = 1 - t;
            double x = u * u * u * x0 + 3 * u * u * t * x1 + 3 * u * t * t * x2 + t * t * t * x3;
            double y = u * u * u * y0 + 3 * u * u * t * y1 + 3 * u * t * t * y2 + t * t * t * y3;
            l.Add(new Vector2((float)x, (float)y));
        }
    }
    static void AddQuad(System.Collections.Generic.List<Vector2> l, double x0, double y0, double qx, double qy, double x1, double y1, int n = 12)
    {
        AddCubic(l, x0, y0, x0 + 2.0 / 3 * (qx - x0), y0 + 2.0 / 3 * (qy - y0), x1 + 2.0 / 3 * (qx - x1), y1 + 2.0 / 3 * (qy - y1), x1, y1, n);
    }
    static void Ensure()
    {
        if (pool != null) return;
        var l = new System.Collections.Generic.List<Vector2>();
        l.Add(new Vector2(325.1f, 440.7f));
        AddCubic(l, 325.1, 440.7, 323.9, 444.2, 317.3, 443.6, 307.9, 445.8);
        AddCubic(l, 307.9, 445.8, 298.6, 448.0, 278.2, 453.1, 269.1, 453.9);
        AddCubic(l, 269.1, 453.9, 260.1, 454.7, 262.0, 452.9, 253.5, 450.7);
        AddCubic(l, 253.5, 450.7, 245.0, 448.5, 222.8, 443.7, 217.9, 440.8);
        AddCubic(l, 217.9, 440.8, 213.0, 437.9, 220.3, 436.9, 224.2, 433.1);
        AddCubic(l, 224.2, 433.1, 228.2, 429.2, 235.4, 420.4, 241.8, 417.6);
        AddCubic(l, 241.8, 417.6, 248.1, 414.8, 252.0, 416.1, 262.5, 416.1);
        AddCubic(l, 262.5, 416.1, 272.9, 416.1, 295.6, 416.3, 304.4, 417.7);
        AddCubic(l, 304.4, 417.7, 313.2, 419.1, 311.8, 420.7, 315.2, 424.5);
        AddCubic(l, 315.2, 424.5, 318.7, 428.3, 326.3, 437.1, 325.1, 440.7);
        pool = l.ToArray();
        double len = 0;
        for (int i = 1; i < pool.Length; i++) len += Vector2.Distance(pool[i - 1], pool[i]);
        poolLen = len;

        var r1 = new System.Collections.Generic.List<Vector2>();
        AddQuad(r1, 212, 461, 276, 480, 340, 459);
        rip1 = r1.ToArray();
        var r2 = new System.Collections.Generic.List<Vector2>();
        AddQuad(r2, 236, 479, 278, 488, 320, 476);
        rip2 = r2.ToArray();
    }

    // 沿折线截取前 frac 比例（墨池描线生长）
    static void StrokePrefix(InkCanvas ctx, Vector2[] pts, double frac)
    {
        if (frac <= 0) return;
        double total = 0;
        for (int i = 1; i < pts.Length; i++) total += Vector2.Distance(pts[i - 1], pts[i]);
        double want = total * Math.Min(1, frac);
        ctx.BeginPath();
        ctx.MoveTo(pts[0].x, pts[0].y);
        double acc = 0;
        for (int i = 1; i < pts.Length; i++)
        {
            double d = Vector2.Distance(pts[i - 1], pts[i]);
            if (acc + d <= want) { ctx.LineTo(pts[i].x, pts[i].y); acc += d; }
            else
            {
                float k = (float)((want - acc) / d);
                Vector2 p = Vector2.Lerp(pts[i - 1], pts[i], k);
                ctx.LineTo(p.x, p.y);
                break;
            }
        }
        ctx.Stroke();
    }

    // 沿折线画虚线（ripple2 的 stroke-dasharray="16 15"）
    static void StrokeDashed(InkCanvas ctx, Vector2[] pts, double dash, double gap)
    {
        ctx.BeginPath();
        double acc = 0, period = dash + gap;
        for (int i = 1; i < pts.Length; i++)
        {
            Vector2 a = pts[i - 1], b = pts[i];
            double d = Vector2.Distance(a, b);
            if (d < 1e-6) continue;
            double pos = 0;
            while (pos < d)
            {
                double phase = (acc + pos) % period;
                double step = phase < dash ? Math.Min(d - pos, dash - phase) : Math.Min(d - pos, period - phase);
                if (step <= 1e-6) break;
                if (phase < dash)
                {
                    Vector2 p0 = Vector2.Lerp(a, b, (float)(pos / d));
                    Vector2 p1 = Vector2.Lerp(a, b, (float)((pos + step) / d));
                    ctx.MoveTo(p0.x, p0.y);
                    ctx.LineTo(p1.x, p1.y);
                }
                pos += step;
            }
            acc += d;
        }
        ctx.Stroke();
    }

    // 水滴路径（局部坐标，描边）
    static void DropPath(InkCanvas ctx)
    {
        ctx.BeginPath();
        ctx.MoveTo(0f, -19f);
        ctx.BezierCurveTo(6f, -8f, 15f, -1f, 15f, 8f);
        ctx.Arc(0f, 8f, 15f, 0f, Mathf.PI);
        ctx.BezierCurveTo(-15f, -1f, -6f, -8f, 0f, -19f);
        ctx.ClosePath();
    }

    // 箭头路径（填充）
    static void ArrowPath(InkCanvas ctx)
    {
        ctx.BeginPath();
        ctx.MoveTo(140f, 174f);
        ctx.BezierCurveTo(172f, 123.33f, 209f, 77.67f, 251f, 37f);
        ctx.BezierCurveTo(255.67f, 33f, 260.33f, 33f, 265f, 37f);
        ctx.BezierCurveTo(301.67f, 73.67f, 336.67f, 114f, 370f, 158f);
        ctx.BezierCurveTo(330f, 142f, 297.67f, 122.67f, 273f, 100f);
        ctx.BezierCurveTo(277.67f, 173.33f, 258.33f, 245.33f, 267f, 316f);
        ctx.BezierCurveTo(258.33f, 324f, 249.67f, 324f, 241f, 316f);
        ctx.BezierCurveTo(235.67f, 245.33f, 236.33f, 173.33f, 243f, 100f);
        ctx.BezierCurveTo(203.67f, 134.67f, 110.67f, 159.33f, 140f, 174f);
        ctx.ClosePath();
    }

    // 关键帧插值（分段线性）
    static double Kf(double u, double[] ts, double[] vs)
    {
        if (u <= ts[0]) return vs[0];
        for (int i = 1; i < ts.Length; i++)
        {
            if (u <= ts[i])
            {
                double k = (u - ts[i - 1]) / (ts[i] - ts[i - 1]);
                return vs[i - 1] + (vs[i] - vs[i - 1]) * k;
            }
        }
        return vs[vs.Length - 1];
    }

    /// <summary>在 (cx, cy) 画图标，size 为图标边长（512 坐标映射到 size），t 为已播秒数。</summary>
    public static void Draw(InkCanvas ctx, double t, double cx, double cy, double size, double alpha, double bs, Color col)
    {
        Ensure();
        double k = size / 512.0;
        Mat baseM = Mul(Tr(cx - 256 * k, cy - 256 * k), Sc(k, k));
        ctx.Save();
        ctx.strokeStyle = col;
        ctx.fillStyle = col;

        // ---- 墨池（含描线生长与左右呼吸） ----
        double drawU = Ease(Once(t, 0, 0.7), 0.0, 0.0, 0.58, 1.0);
        double wobU = Loop(t, 0, 3.6);
        double wob = 1 + 0.045 * Ping(wobU);
        ctx.globalAlpha = (float)alpha;
        ctx.lineWidth = 13f;
        Apply(ctx, bs, Mul(baseM, Mul(Tr(269.5, 435), Mul(Sc(wob, 1), Tr(-269.5, -435)))));
        StrokePrefix(ctx, pool, drawU);

        // ---- 涟漪 ----
        double r1a = Ease(Once(t, 0.75, 0.45), 0.0, 0.0, 0.58, 1.0);
        double r1y = 2 * Ping(Loop(t, 0.6, 3.6));
        ctx.globalAlpha = (float)(alpha * r1a);
        ctx.lineWidth = 8f;
        Apply(ctx, bs, Mul(baseM, Tr(0, r1y)));
        ctx.BeginPath();
        ctx.MoveTo(rip1[0].x, rip1[0].y);
        for (int i = 1; i < rip1.Length; i++) ctx.LineTo(rip1[i].x, rip1[i].y);
        ctx.Stroke();

        double r2a = Ease(Once(t, 0.9, 0.45), 0.0, 0.0, 0.58, 1.0);
        double r2y = 2.5 * Ping(Loop(t, 1.2, 3.6));
        ctx.globalAlpha = (float)(alpha * r2a);
        ctx.lineWidth = 7f;
        Apply(ctx, bs, Mul(baseM, Tr(0, r2y)));
        StrokeDashed(ctx, rip2, 16, 15);

        // ---- 两粒墨珠 ----
        double aIn = Ease(Once(t, 0.35, 0.6), 0.2, 0.85, 0.3, 1.15);
        double aFloat = -6 * Ping(Loop(t, 0.45, 3.6));
        ctx.globalAlpha = (float)(alpha * aIn);
        ctx.lineWidth = 10f;
        Apply(ctx, bs, Mul(baseM, Mul(Tr(176, 380 + 46 * (1 - aIn) + aFloat), Ro(-16))));
        DropPath(ctx); ctx.Stroke();

        double bIn = Ease(Once(t, 0.5, 0.6), 0.2, 0.85, 0.3, 1.15);
        double bFloat = -9 * Ping(Loop(t, 0.9, 3.6));
        ctx.globalAlpha = (float)(alpha * bIn);
        ctx.lineWidth = 13.9f;
        Apply(ctx, bs, Mul(baseM, Mul(Tr(310, 324 + 46 * (1 - bIn) + bFloat), Mul(Ro(13), Sc(0.72, 0.72)))));
        DropPath(ctx); ctx.Stroke();

        // ---- 箭头（跃出 + 悬浮） ----
        double leap = Ease(Once(t, 0.62, 0.9), 0.16, 0.84, 0.3, 1.14);
        double hover = -10 * Ping(Loop(t, 1.35, 3.6));
        ctx.globalAlpha = (float)(alpha * leap);
        Apply(ctx, bs, Mul(baseM, Tr(0, 120 * (1 - leap) + hover)));
        ArrowPath(ctx); ctx.Fill();

        // ---- 溅墨四粒（弹出 + 明灭） ----
        double[] spX = { 206, 234, 250, 332 }, spY = { 318, 340, 378, 394 }, spR = { 3.5, 4, 4.5, 5.5 };
        double[] spDelay = { 0.60, 0.72, 0.84, 0.96 }, twDelay = { 1.2, 1.8, 2.4, 3.0 };
        for (int i = 0; i < 4; i++)
        {
            double pop = Ease(Once(t, spDelay[i], 0.45), 0.34, 1.56, 0.64, 1.0);
            double tw = 1 - 0.55 * Ping(Loop(t, twDelay[i], 3.6));
            ctx.globalAlpha = (float)(alpha * tw);
            Apply(ctx, bs, Mul(baseM, Mul(Tr(spX[i], spY[i]), Mul(Sc(pop, pop), Tr(-spX[i], -spY[i])))));
            ctx.BeginPath();
            ctx.Arc((float)spX[i], (float)spY[i], (float)spR[i], 0f, 7f);
            ctx.Fill();
        }

        // ---- 池边升起的墨点 ----
        double u1 = Loop(t, 1.7, 3.6);
        double s1x = Kf(u1, new[] { 0.0, 0.5, 0.8, 1.0 }, new[] { 0.0, -20.0, 0.0, 0.0 });
        double s1y = Kf(u1, new[] { 0.0, 0.5, 0.8, 1.0 }, new[] { 0.0, -48.0, -80.0, -80.0 });
        double s1o = Kf(u1, new[] { 0.0, 0.14, 0.5, 0.8, 1.0 }, new[] { 0.0, 0.85, 0.7, 0.0, 0.0 });
        if (s1o > 0)
        {
            ctx.globalAlpha = (float)(alpha * s1o);
            Apply(ctx, bs, Mul(baseM, Tr(s1x, s1y)));
            ctx.BeginPath();
            ctx.Arc(234f, 418f, 5f, 0f, 7f);
            ctx.Fill();
        }
        double u2 = Loop(t, 2.5, 3.6);
        double s2x = Kf(u2, new[] { 0.0, 0.5, 0.78, 1.0 }, new[] { 0.0, -4.0, -8.0, -8.0 });
        double s2y = Kf(u2, new[] { 0.0, 0.5, 0.78, 1.0 }, new[] { 0.0, -48.0, -74.0, -74.0 });
        double s2o = Kf(u2, new[] { 0.0, 0.12, 0.5, 0.78, 1.0 }, new[] { 0.0, 0.8, 0.7, 0.0, 0.0 });
        if (s2o > 0)
        {
            ctx.globalAlpha = (float)(alpha * s2o);
            Apply(ctx, bs, Mul(baseM, Tr(s2x, s2y)));
            ctx.BeginPath();
            ctx.Arc(314f, 418f, 4f, 0f, 7f);
            ctx.Fill();
        }

        ctx.Restore();
        ctx.globalAlpha = 1f;
    }
}
