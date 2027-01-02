// Stage 3.5 Boss 演出：登场（墨幕 + 名号 + 镜头脉冲）与阶段切换。只改视觉。
using System;
using UnityEngine;

public partial class InkGame
{
    double bossIntroT = -1;
    string bossIntroName = "";
    double bossIntroR = 60;

    public void bossIntroStart(Enemy e)
    {
        bossIntroT = 0;
        bossIntroName = BOSSNAME[e.type];
        bossIntroR = e.r;
    }

    public void bossPhaseFx(Enemy e)
    {
        fxRing(e.x, e.y, e.r, e.r * 3.2, 0.7, 6);
        shake(6);
        bannerT = 1.4;
        bannerTxt = BOSSNAME[e.type] + " · 狂 暴";
    }

    public void updateBossFx(double dt)
    {
        if (bossIntroT >= 0) { bossIntroT += dt; if (bossIntroT > 1.9) bossIntroT = -1; }
    }

    public double bossIntroPulse()
    {
        if (bossIntroT < 0) return 0;
        return Math.Sin(Math.Min(1, bossIntroT / 1.9) * Math.PI);
    }

    public void drawBossIntro()
    {
        if (bossIntroT < 0) return;
        double t = bossIntroT;
        double a = Math.Min(1, t / 0.15) * Math.Min(1, (1.9 - t) / 0.35);
        if (a <= 0) return;
        ctx.fillStyle = INK; ctx.strokeStyle = INK;

        // 上下墨幕（只压边缘，不挡中央弹幕）
        double bandH = Math.Min(H * 0.18, 130) * a;
        ctx.globalAlpha = (float)(0.92 * a);
        for (int k = 0; k < 2; k++)
        {
            int n = 26;
            ctx.BeginPath();
            double baseY = k == 0 ? 0 : H;
            double edge = k == 0 ? bandH : H - bandH;
            ctx.MoveTo(0f, (float)baseY);
            for (int i = 0; i <= n; i++)
            {
                double x = W * i / n;
                double wob = Math.Sin(x * 0.021 + t * 3.1 + k) * 7 + Math.Sin(x * 0.047 - t * 2.3) * 4;
                ctx.LineTo((float)x, (float)(edge + wob));
            }
            ctx.LineTo((float)W, (float)baseY);
            ctx.ClosePath();
            ctx.Fill();
        }

        // 名号
        double na = InkDesign.OutExpo(InkDesign.Staged(t, 0.08, 0.35));
        double nb = Math.Min(1, (1.9 - t) / 0.4);
        ctx.textAlign = 1;
        ctx.fillStyle = INK;
        double fs = Math.Min(64, W / 9) * (0.92 + 0.08 * na);
        font(fs, 700);
        ctx.globalAlpha = (float)(na * nb);
        double ny = H * 0.30;
        ctx.FillText(bossIntroName, (float)(W / 2), (float)ny);
        // 名号下墨线
        double uw = Math.Min(W * 0.34, 320) * na;
        ctx.lineWidth = 3.2f;
        ctx.globalAlpha = (float)(0.8 * na * nb);
        sLine(W / 2 - uw, ny + 18, W / 2 + uw, ny + 18, 2.4, 5);
        // 副题
        font(18, 700);
        ctx.globalAlpha = (float)(0.72 * na * nb);
        ctx.FillText("强敌现身 · 第 " + Ns(bossAlive()) + " 位", (float)(W / 2), (float)(ny + 50));
        ctx.globalAlpha = 1f;
        ctx.lineWidth = 2f;
    }
}
