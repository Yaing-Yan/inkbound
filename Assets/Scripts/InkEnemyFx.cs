// Stage 3.3 敌人反馈：受击方向性、按类型死亡、Boss 基础反馈。只改视觉。
using System;
using System.Collections.Generic;
using UnityEngine;

public partial class InkGame
{
    class DeathMark { public double x, y, a, len, t, life, w; public bool ring; }
    readonly List<DeathMark> deathMarks = new List<DeathMark>();

    public void enemyHitFx(Enemy e, double ang)
    {
        e.hitT = 0; e.hitA = ang;
        if (e.type == "boss" && e.hitT < 0.01) fxRing(e.x, e.y, e.r * 0.6, e.r * 1.6, 0.3, 3);
    }

    public void updateEnemyFx(double dt)
    {
        for (int i = deathMarks.Count - 1; i >= 0; i--)
        {
            deathMarks[i].t += dt;
            if (deathMarks[i].t > deathMarks[i].life) deathMarks.RemoveAt(i);
        }
    }

    // 死亡按类型区分：尖刺类放射、链节类沿身、射者朝瞄向、Boss 大放射
    public void deathFx(Enemy e)
    {
        double r = e.r;
        if (e.type == "spiker" || e.type == "splitter" || e.type == "mini")
        {
            int n = e.type == "mini" ? 4 : 7;
            for (int k = 0; k < n; k++)
                deathMarks.Add(new DeathMark { x = e.x, y = e.y, a = k / (double)n * Math.PI * 2 + e.t, len = r * (1.1 + 0.4 * (k % 3)), t = 0, life = 0.28, w = 2.2 });
        }
        else if (e.type == "worm" || e.type == "dragon")
        {
            if (e.segs != null)
                for (int i = 0; i < e.segs.Count; i += 2)
                    deathMarks.Add(new DeathMark { x = e.segs[i].x, y = e.segs[i].y, t = 0, life = 0.30, ring = true });
        }
        else if (e.type == "shooter" || e.type == "shot")
        {
            for (int k = 0; k < 5; k++)
                deathMarks.Add(new DeathMark { x = e.x, y = e.y, a = e.aim + (k - 2) * 0.22, len = r * 2.2, t = 0, life = 0.26, w = 1.8 });
        }
        else if (e.type == "boss")
        {
            for (int k = 0; k < 12; k++)
                deathMarks.Add(new DeathMark { x = e.x, y = e.y, a = k / 12.0 * Math.PI * 2, len = r * 2.6, t = 0, life = 0.5, w = 3.0 });
        }
    }

    public void drawDeathMarks()
    {
        ctx.strokeStyle = INK; ctx.fillStyle = INK;
        foreach (var d in deathMarks)
        {
            double u = d.t / d.life;
            ctx.globalAlpha = (float)((1 - u) * 0.9);
            if (d.ring)
            {
                ctx.lineWidth = 2f;
                sCircle(d.x, d.y, 6 + 10 * u, 1.5, d.x);
            }
            else
            {
                ctx.lineWidth = (float)(d.w * (1 - 0.5 * u));
                double r0 = d.len * 0.35 * u, r1 = d.len * (0.5 + 0.6 * u);
                sLine(d.x + Math.Cos(d.a) * r0, d.y + Math.Sin(d.a) * r0,
                      d.x + Math.Cos(d.a) * r1, d.y + Math.Sin(d.a) * r1, 1.4, d.x);
            }
        }
        ctx.globalAlpha = 1f;
        ctx.lineWidth = 2f;
    }

    // 受击：朝受击方向的短裂痕 + 三粒飞溅（替代整片填充）
    public void drawEnemyHit(Enemy e)
    {
        if (e.hitT < 0) return;
        double u = e.hitT / 0.22;
        if (u >= 1) return;
        double a = e.hitA;
        ctx.strokeStyle = INK; ctx.fillStyle = INK;
        ctx.globalAlpha = (float)((1 - u) * 0.95);
        ctx.lineWidth = 2.4f;
        double r0 = e.r * 0.5, r1 = e.r * (1.0 + 0.55 * u);
        sLine(e.x + Math.Cos(a) * r0, e.y + Math.Sin(a) * r0, e.x + Math.Cos(a) * r1, e.y + Math.Sin(a) * r1, 1.6, e.x);
        for (int k = 0; k < 3; k++)
        {
            double aa = a + (k - 1) * 0.5;
            double d = e.r * (0.9 + 0.9 * u);
            fillCircle(e.x + Math.Cos(aa) * d, e.y + Math.Sin(aa) * d, 1.8 * (1 - 0.5 * u));
        }
        ctx.globalAlpha = 1f;
        ctx.lineWidth = 2f;
    }
}
