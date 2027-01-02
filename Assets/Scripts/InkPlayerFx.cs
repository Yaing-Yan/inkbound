// Stage 3.2 玩家反馈：受击分层、无敌可辨认、笔触拖尾、冲刺残影。
// 只改视觉：不动移动、碰撞、无敌时长、技能数值与存档。
using System;
using UnityEngine;

public partial class InkGame
{
    double pHurtT = -1;            // 受击动画已播时间（<0 无）
    double pHurtA = 0;             // 受击方向（背离伤害来源）
    double pDashT = -1;            // 冲刺残影
    double pDashX0, pDashY0;

    public void playerHurtFx(double dir) { pHurtT = 0; pHurtA = dir; }
    public void playerDashFx() { pDashT = 0; pDashX0 = P.x; pDashY0 = P.y; }

    public void updatePlayerFx(double dt)
    {
        if (pHurtT >= 0) { pHurtT += dt; if (pHurtT > 0.5) pHurtT = -1; }
        if (pDashT >= 0) { pDashT += dt; if (pDashT > 0.3) pDashT = -1; }
    }

    // 拖尾：渐细的笔触带，带干笔浓淡；宽度随速度变化
    public void drawPlayerTrail()
    {
        int n = P.trail.Count;
        if (n < 3) return;
        double sp = Math.Min(1.5, Math.Max(0.3, Math.Sqrt(P.vx * P.vx + P.vy * P.vy) / 260.0));
        ctx.fillStyle = INK;
        for (int i = 1; i < n; i++)
        {
            double t0 = (double)(i - 1) / (n - 1), t1 = (double)i / (n - 1);
            double w0 = P.r * 0.85 * Math.Pow(t0, 0.8) * sp;
            double w1 = P.r * 0.85 * Math.Pow(t1, 0.8) * sp;
            if (w1 < 0.05) continue;
            float ax = (float)P.trail[i - 1].x, ay = (float)P.trail[i - 1].y;
            float bx = (float)P.trail[i].x, by = (float)P.trail[i].y;
            float dx = bx - ax, dy = by - ay;
            float len = Mathf.Sqrt(dx * dx + dy * dy);
            if (len < 0.01f) continue;
            dx /= len; dy /= len;
            float nx = -dy, ny = dx;
            double dry = 0.5 + 0.5 * Math.Abs(Math.Sin(i * 2.3 + 0.7));
            ctx.globalAlpha = (float)(0.30 * Math.Pow(t1, 1.15) * dry);
            ctx.BeginPath();
            ctx.MoveTo(ax + nx * (float)w0, ay + ny * (float)w0);
            ctx.LineTo(bx + nx * (float)w1, by + ny * (float)w1);
            ctx.LineTo(bx - nx * (float)w1, by - ny * (float)w1);
            ctx.LineTo(ax - nx * (float)w0, ay - ny * (float)w0);
            ctx.ClosePath();
            ctx.Fill();
        }
        ctx.globalAlpha = 1f;
    }

    // 无敌：外圈呼吸环 + 断续弧，本体始终绘制
    public void drawPlayerInv()
    {
        if (P.inv <= 0 || wardT > 0) return;
        double pulse = 0.5 + 0.5 * Math.Sin(time * 5.0);
        ctx.strokeStyle = INK;
        ctx.lineWidth = 2f;
        ctx.globalAlpha = (float)(0.30 + 0.30 * pulse);
        sCircle(P.x, P.y, P.r + 6 + 1.6 * pulse, 1.8, 11);
        ctx.lineWidth = 1.4f;
        ctx.globalAlpha = (float)(0.18 + 0.18 * pulse);
        for (int k = 0; k < 4; k++)
        {
            double a0 = time * 2.2 + k * Math.PI * 0.5;
            sArc(P.x, P.y, P.r + 11 + 1.2 * pulse, a0, a0 + 0.7, 1.6, k * 3 + 1);
        }
        ctx.globalAlpha = 1f;
        ctx.lineWidth = 2f;
    }

    // 受击：朝受击方向的弧 + 墨点扩散
    public void drawPlayerHurt()
    {
        if (pHurtT < 0) return;
        double t = pHurtT, a = pHurtA;
        ctx.strokeStyle = INK; ctx.fillStyle = INK;
        if (t < 0.30)
        {
            double u = t / 0.30;
            double al = (1 - u) * 0.9;
            ctx.lineWidth = 3.2f;
            ctx.globalAlpha = (float)al;
            sArc(P.x, P.y, P.r + 12 + 14 * u, a - 0.9, a + 0.9, 2.2, 3);
            ctx.lineWidth = 1.6f;
            ctx.globalAlpha = (float)(al * 0.6);
            sArc(P.x, P.y, P.r + 22 + 18 * u, a - 0.5, a + 0.5, 1.8, 7);
        }
        if (t < 0.45)
        {
            double u = t / 0.45;
            for (int k = 0; k < 5; k++)
            {
                double ang = a + (k - 2) * 0.42 + Math.Sin(k * 7.1) * 0.18;
                double d0 = P.r + 8 + 24 * u;
                ctx.globalAlpha = (float)((1 - u) * 0.5);
                fillCircle(P.x + Math.Cos(ang) * d0, P.y + Math.Sin(ang) * d0, 2.2 * (1 - 0.5 * u));
            }
        }
        ctx.globalAlpha = 1f;
        ctx.lineWidth = 2f;
    }

    // 冲刺：起点到当前位置的一段渐隐笔触
    public void drawPlayerDash()
    {
        if (pDashT < 0) return;
        double u = pDashT / 0.30;
        ctx.strokeStyle = INK;
        ctx.lineWidth = (float)(5.0 * (1 - u) + 1.2);
        ctx.globalAlpha = (float)((1 - u) * 0.55);
        sLine(pDashX0, pDashY0, P.x, P.y, 2.2, 5);
        ctx.globalAlpha = 1f;
        ctx.lineWidth = 2f;
    }
}
