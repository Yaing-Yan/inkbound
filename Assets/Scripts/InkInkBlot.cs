// 点击墨迹：多瓣墨点叠加——不规则轮廓、浓淡不均、边缘墨丝与溅墨，扩散是逐瓣生长而非整体缩放。
using System;
using System.Collections.Generic;
using UnityEngine;

public partial class InkGame
{
    public const double INK_DUR = 1.15;

    class InkDrop
    {
        public double ang, dist, r, delay, dur, a, seed, wob;
        public bool streak, speck;
    }

    List<InkDrop> inkDrops = null;
    public double inkT = -1;
    double inkX, inkY, inkR;

    public void spawnInkBlot(double x, double y, double size)
    {
        inkDrops = new List<InkDrop>();
        inkX = x; inkY = y; inkR = size;
        // 湿墨核心：几片低透明度的大墨团，形成柔和的墨晕
        for (int i = 0; i < 6; i++)
        {
            inkDrops.Add(new InkDrop
            {
                ang = rnd() * Math.PI * 2, dist = size * 0.18 * rnd(),
                r = size * (0.30 + 0.18 * rnd()), delay = 0.0, dur = 0.35,
                a = 0.055, seed = rnd() * 1000
            });
        }
        // 渗开的淡晕
        for (int i = 0; i < 3; i++)
        {
            inkDrops.Add(new InkDrop
            {
                ang = rnd() * Math.PI * 2, dist = size * 0.10 * rnd(),
                r = size * (0.55 + 0.25 * rnd()), delay = 0.05, dur = 0.50,
                a = 0.035, seed = rnd() * 1000
            });
        }
        // 主体：大量小墨瓣，近密远疏
        for (int i = 0; i < 110; i++)
        {
            double d01 = Math.Pow(rnd(), 0.7);
            inkDrops.Add(new InkDrop
            {
                ang = rnd() * Math.PI * 2,
                dist = size * (0.06 + 0.92 * d01),
                r = size * (0.045 + 0.085 * rnd()) * (1.0 - 0.25 * d01),
                delay = 0.02 + 0.30 * d01 + 0.06 * rnd(),
                dur = 0.30 + 0.30 * rnd(),
                a = 0.05 + 0.09 * rnd(),
                seed = rnd() * 1000
            });
        }
        // 边缘毛边：更小的墨点，更晚出现
        for (int i = 0; i < 60; i++)
        {
            double d01 = 0.85 + 0.25 * rnd();
            inkDrops.Add(new InkDrop
            {
                ang = rnd() * Math.PI * 2, dist = size * d01,
                r = size * (0.012 + 0.03 * rnd()),
                delay = 0.22 + 0.22 * rnd(), dur = 0.22 + 0.16 * rnd(),
                a = 0.12 + 0.14 * rnd(), seed = rnd() * 1000
            });
        }
        // 墨丝（细短的笔锋）
        for (int i = 0; i < 6; i++)
        {
            inkDrops.Add(new InkDrop
            {
                ang = rnd() * Math.PI * 2, dist = size * (0.45 + 0.4 * rnd()),
                r = size * (0.012 + 0.012 * rnd()), delay = 0.18 + 0.2 * rnd(), dur = 0.26 + 0.16 * rnd(),
                a = 0.22 + 0.16 * rnd(), seed = rnd() * 1000, streak = true, wob = (rnd() - 0.5) * 0.4
            });
        }
        // 溅墨
        for (int i = 0; i < 30; i++)
        {
            inkDrops.Add(new InkDrop
            {
                ang = rnd() * Math.PI * 2, dist = size * (0.95 + 0.30 * rnd()),
                r = size * (0.006 + 0.010 * rnd()), delay = 0.30 + 0.20 * rnd(), dur = 0.22 + 0.12 * rnd(),
                a = 0.30 + 0.25 * rnd(), seed = rnd() * 1000, speck = true
            });
        }
        inkT = 0;
    }

    public void updateInkBlot(double dt)
    {
        if (inkT < 0) return;
        inkT += dt;
        if (inkT > INK_DUR) inkT = -1;
    }

    public void drawInkBlot()
    {
        if (inkT < 0 || inkDrops == null) return;
        double t = inkT;
        double env = t > INK_DUR * 0.72 ? Math.Max(0, 1 - (t - INK_DUR * 0.72) / (INK_DUR * 0.28)) : 1;
        if (env <= 0) return;
        int boil = S.boil != 0 ? (int)Math.Floor(time * S.boil) : 0;
        ctx.fillStyle = INK;
        for (int i = 0; i < inkDrops.Count; i++)
        {
            InkDrop d = inkDrops[i];
            double p = (t - d.delay) / d.dur;
            if (p <= 0) continue;
            if (p > 1) p = 1;
            double g = 1 - Math.Pow(1 - p, 2.4);
            double dist = d.dist * g;
            double cx = inkX + Math.Cos(d.ang) * dist;
            double cy = inkY + Math.Sin(d.ang) * dist;
            if (d.streak)
            {
                double len = d.r * 6.0 * g;
                double w = d.r * (1 - 0.6 * p);
                double tx = Math.Cos(d.ang + d.wob), ty = Math.Sin(d.ang + d.wob);
                double nx = -ty, ny = tx;
                ctx.globalAlpha = (float)(d.a * env * p);
                ctx.BeginPath();
                ctx.MoveTo((float)(cx - tx * len * 0.3), (float)(cy - ty * len * 0.3));
                ctx.LineTo((float)(cx + nx * w), (float)(cy + ny * w));
                ctx.LineTo((float)(cx + tx * len), (float)(cy + ty * len));
                ctx.LineTo((float)(cx - nx * w), (float)(cy - ny * w));
                ctx.ClosePath();
                ctx.Fill();
                continue;
            }
            double rad = d.r * g;
            if (rad <= 0.35) continue;
            ctx.globalAlpha = (float)(d.a * (0.55 + 0.45 * p) * env);
            if (d.speck)
            {
                ctx.BeginPath();
                ctx.Arc((float)cx, (float)cy, (float)rad, 0f, 7f);
                ctx.Fill();
                continue;
            }
            int n = 14;
            ctx.BeginPath();
            for (int k = 0; k <= n; k++)
            {
                double th = k / (double)n * Math.PI * 2;
                double wob = 1 + 0.15 * Math.Sin(th * 3 + d.seed) + 0.08 * Math.Sin(th * 5 + d.seed * 1.7 + boil * 0.7);
                double px = cx + Math.Cos(th) * rad * wob;
                double py = cy + Math.Sin(th) * rad * wob;
                if (k == 0) ctx.MoveTo((float)px, (float)py); else ctx.LineTo((float)px, (float)py);
            }
            ctx.ClosePath();
            ctx.Fill();
        }
        ctx.globalAlpha = 1f;
    }
}
