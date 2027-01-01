// 墨迹转场：点击 → 墨迹生长 → 覆盖全屏 → 切页 → 墨迹退散 → 显露新页面。
// 墨迹由大量不规则墨瓣叠加：近密远疏、浓淡不均、边缘毛边与溅墨；生长按「到点击点的距离」错峰，非整体缩放。
using System;
using System.Collections.Generic;
using UnityEngine;

public partial class InkGame
{
    public const double INK_COVER_DUR = 1.10;     // 覆盖阶段时长（秒）
    public const double INK_RETREAT_DUR = 0.85;   // 退散阶段时长

    class InkDrop
    {
        public double ang, dist, r, delay, dur, a, seed, wob;
        public double rdelay, rdur;               // 退散阶段的延迟与时长
        public bool streak, speck;
    }

    List<InkDrop> inkDrops = null;
    public double inkT = -1;
    public int inkPhase = 0;                      // 0 空闲 / 1 覆盖 / 2 退散
    string inkAction = "";
    double inkCx, inkCy, inkR;

    public bool inkBusy { get { return inkPhase != 0; } }

    // 从 (x, y) 起一次墨迹转场；action 在覆盖完成、切页那一刻执行
    public void startInkTransition(double x, double y, string action)
    {
        if (inkPhase != 0) return;                // 防止叠加
        inkPhase = 1; inkT = 0; inkAction = action;
        inkCx = x; inkCy = y;
        inkR = Math.Max(Math.Max(Hypot(x, y), Hypot(W - x, y)), Math.Max(Hypot(x, H - y), Hypot(W - x, H - y))) + 56;
        buildInk();
    }

    void buildInk()
    {
        inkDrops = new List<InkDrop>();
        // 主体墨团：按面积均匀铺满整个覆盖圆盘（sqrt 分布），延迟随距离错峰
        for (int i = 0; i < 900; i++)
        {
            double u = Math.Sqrt(rnd());
            double ang = rnd() * Math.PI * 2;
            inkDrops.Add(new InkDrop
            {
                ang = ang, dist = inkR * u,
                r = inkR * (0.075 + 0.050 * rnd()),
                delay = 0.02 + 0.50 * u + 0.12 * rnd(),
                dur = 0.20 + 0.22 * rnd(),
                a = 0.50 + 0.35 * rnd(),
                seed = rnd() * 1000,
                rdelay = 0.05 + 0.45 * (1 - u) + 0.10 * rnd(),
                rdur = 0.28 + 0.20 * rnd()
            });
        }
        // 边缘墨瓣：让覆盖边界不规则
        for (int i = 0; i < 160; i++)
        {
            double u = 0.86 + 0.20 * rnd();
            inkDrops.Add(new InkDrop
            {
                ang = rnd() * Math.PI * 2, dist = inkR * u,
                r = inkR * (0.022 + 0.030 * rnd()),
                delay = 0.02 + 0.50 * u + 0.12 * rnd(),
                dur = 0.18 + 0.20 * rnd(),
                a = 0.35 + 0.25 * rnd(),
                seed = rnd() * 1000,
                rdelay = 0.05 + 0.45 * (1 - u) + 0.10 * rnd(),
                rdur = 0.26 + 0.18 * rnd()
            });
        }
        // 溅墨
        for (int i = 0; i < 60; i++)
        {
            double u = 0.95 + 0.16 * rnd();
            inkDrops.Add(new InkDrop
            {
                ang = rnd() * Math.PI * 2, dist = inkR * u,
                r = inkR * (0.004 + 0.006 * rnd()),
                delay = 0.15 + 0.45 * u + 0.12 * rnd(),
                dur = 0.16 + 0.10 * rnd(),
                a = 0.40 + 0.30 * rnd(),
                seed = rnd() * 1000, speck = true,
                rdelay = 0.05 + 0.45 * (1 - u), rdur = 0.25
            });
        }
        // 细墨丝（笔锋）
        for (int i = 0; i < 16; i++)
        {
            double u = 0.55 + 0.40 * rnd();
            inkDrops.Add(new InkDrop
            {
                ang = rnd() * Math.PI * 2, dist = inkR * u,
                r = inkR * (0.008 + 0.008 * rnd()),
                delay = 0.05 + 0.50 * u,
                dur = 0.20 + 0.15 * rnd(),
                a = 0.30 + 0.20 * rnd(),
                seed = rnd() * 1000, streak = true, wob = (rnd() - 0.5) * 0.4,
                rdelay = 0.05 + 0.45 * (1 - u), rdur = 0.25
            });
        }
    }

    public void updateInkTransition(double dt)
    {
        if (inkPhase == 0) return;
        inkT += dt;
        if (inkPhase == 1 && inkT >= INK_COVER_DUR)
        {
            // 覆盖充分：此刻才切页
            string act = inkAction; inkAction = "";
            inkPhase = 2; inkT = 0;
            if (act == "newGame") newGame();
            else if (act == "loadGame") loadGame();
        }
        else if (inkPhase == 2 && inkT >= INK_RETREAT_DUR)
        {
            inkPhase = 0; inkT = -1; inkDrops = null;
        }
    }

    public void drawInkBlot()
    {
        if (inkPhase == 0 || inkDrops == null) return;
        double t = inkT;
        int boil = S.boil != 0 ? (int)Math.Floor(time * S.boil) : 0;
        ctx.fillStyle = INK;
        for (int i = 0; i < inkDrops.Count; i++)
        {
            InkDrop d = inkDrops[i];
            double g, am = 1, shrink = 1;
            if (inkPhase == 1)
            {
                double p = (t - d.delay) / d.dur;
                if (p <= 0) continue;
                if (p > 1) p = 1;
                g = 1 - Math.Pow(1 - p, 2.4);
            }
            else
            {
                g = 1;
                double p = (t - d.rdelay) / d.rdur;
                if (p >= 1) continue;
                if (p > 0) { am = 1 - p; shrink = 1 - 0.45 * p; }
            }
            double dist = d.dist * g;
            double cx = inkCx + Math.Cos(d.ang) * dist;
            double cy = inkCy + Math.Sin(d.ang) * dist;
            if (d.streak)
            {
                double len = d.r * 6.0 * g;
                double w = d.r * (1 - 0.6 * g) * shrink;
                double tx = Math.Cos(d.ang + d.wob), ty = Math.Sin(d.ang + d.wob);
                double nx = -ty, ny = tx;
                ctx.globalAlpha = (float)(d.a * am * g);
                ctx.BeginPath();
                ctx.MoveTo((float)(cx - tx * len * 0.3), (float)(cy - ty * len * 0.3));
                ctx.LineTo((float)(cx + nx * w), (float)(cy + ny * w));
                ctx.LineTo((float)(cx + tx * len), (float)(cy + ty * len));
                ctx.LineTo((float)(cx - nx * w), (float)(cy - ny * w));
                ctx.ClosePath();
                ctx.Fill();
                continue;
            }
            double rad = d.r * g * shrink;
            if (rad <= 0.35) continue;
            ctx.globalAlpha = (float)(d.a * am * (0.55 + 0.45 * g));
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
