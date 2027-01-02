// 绘制部分：手绘勾线工具、纸纹、场景与实体绘制、render()。
using System;
using System.Collections.Generic;
using UnityEngine;

public partial class InkGame
{
    public InkCanvas ctx;

    // ---------------- 手绘勾线工具 ----------------
    public void sLine(double x1, double y1, double x2, double y2, double amp, double seed)
    {
        if (amp == 0) amp = 2;
        double dx = x2 - x1, dy = y2 - y1, len = Hypot(dx, dy);
        if (len == 0) len = 1;
        int n = (int)Math.Max(2, Math.Floor(len / 14));
        double nx = -dy / len, ny = dx / len;
        ctx.BeginPath();
        for (int i = 0; i <= n; i++)
        {
            double t = (double)i / n;
            double o = (i == 0 || i == n) ? 0 : (srnd(seed + i * 7.3) - 0.5) * 2 * amp;
            double px = x1 + dx * t + nx * o, py = y1 + dy * t + ny * o;
            if (i != 0) ctx.LineTo((float)px, (float)py); else ctx.MoveTo((float)px, (float)py);
        }
        ctx.Stroke();
    }

    public void sCircle(double x, double y, double r, double amp, double seed)
    {
        if (amp == 0) amp = 2;
        int n = (int)Math.Max(9, Math.Floor(r * 0.8));
        ctx.BeginPath();
        for (int i = 0; i <= n; i++)
        {
            double a = (double)(i % n) / n * Math.PI * 2;
            double rr = r + (srnd(seed + (i % n) * 3.7) - 0.5) * 2 * amp;
            double px = x + Math.Cos(a) * rr, py = y + Math.Sin(a) * rr;
            if (i != 0) ctx.LineTo((float)px, (float)py); else ctx.MoveTo((float)px, (float)py);
        }
        ctx.Stroke();
    }

    public void sArc(double x, double y, double r, double a0, double a1, double amp, double seed)
    {
        if (amp == 0) amp = 1.5;
        int n = (int)Math.Max(4, Math.Floor(Math.Abs(a1 - a0) * r / 12));
        ctx.BeginPath();
        for (int i = 0; i <= n; i++)
        {
            double t = (double)i / n, a = a0 + (a1 - a0) * t;
            double rr = r + (srnd(seed + i * 2.7) - 0.5) * 2 * amp;
            double px = x + Math.Cos(a) * rr, py = y + Math.Sin(a) * rr;
            if (i != 0) ctx.LineTo((float)px, (float)py); else ctx.MoveTo((float)px, (float)py);
        }
        ctx.Stroke();
    }

    public void sRect(double x, double y, double w, double h, double amp, double seed)
    {
        sLine(x, y, x + w, y, amp, seed);
        sLine(x + w, y, x + w, y + h, amp, seed + 11);
        sLine(x + w, y + h, x, y + h, amp, seed + 23);
        sLine(x, y + h, x, y, amp, seed + 37);
    }

    public void fillCircle(double x, double y, double r)
    {
        ctx.BeginPath();
        ctx.Arc((float)x, (float)y, (float)r, 0f, 7f);
        ctx.Fill();
    }

    public void hatchCircle(double x, double y, double r, double gap)
    {
        if (gap == 0) gap = 6;
        ctx.Save();
        ctx.BeginPath();
        ctx.Arc((float)x, (float)y, (float)r, 0f, 7f);
        ctx.Clip();
        ctx.lineWidth = 1f;
        ctx.BeginPath();
        for (double i = -3 * r; i < r; i += gap)
        {
            ctx.MoveTo((float)(x + i), (float)(y - r));
            ctx.LineTo((float)(x + i + 2 * r), (float)(y + r));
        }
        ctx.Stroke();
        ctx.Restore();
    }

    public void font(double sz, int w = 500) { ctx.SetFont((float)sz, w); }

    public void wrapText(string txt, double x, double y, double maxw, double lh)
    {
        string line = "";
        double yy = y;
        foreach (char ch in txt)
        {
            if (ctx.MeasureText(line + ch) > maxw)
            {
                ctx.FillText(line, (float)x, (float)yy);
                line = ch.ToString();
                yy += lh;
            }
            else line += ch;
        }
        if (line.Length > 0) ctx.FillText(line, (float)x, (float)yy);
    }

    // ---------------- 纸纹 ----------------
    public void makeGrain()
    {
        if (W == 0 || H == 0) return;
        Theme t = effTheme() == "dark" ? THEMES_dark : THEMES_light;
        var g = new InkGrain { w = (float)W, h = (float)H, paper = PAPER, lineColor = t.g, dotColor = t.d, lineWidth = 1f };
        double dens = qp().grain;
        int n1 = (int)(W * H / 6000 * dens);
        for (int i = 0; i < n1; i++)
        {
            double x = rnd() * W, y = rnd() * H, a = rnd() * Math.PI, l = rand(4, 16);
            g.lines.Add(new Vector4((float)x, (float)y, (float)(x + Math.Cos(a) * l), (float)(y + Math.Sin(a) * l)));
        }
        int n2 = (int)(W * H / 1100 * dens);
        for (int i = 0; i < n2; i++) g.dots.Add(new Vector2((float)(rnd() * W), (float)(rnd() * H)));
        grain = g;
    }

    public void resize(double w, double h)
    {
        W = w; H = h; BS = S.res;
        M = Math.Min(W, H) < 620 ? 18 : 36;
        logLay = null; mlife = new List<MLife>();
        makeGrain();
    }

    public void drawScenery()
    {
        foreach (var o in scenery)
        {
            ctx.globalAlpha = (float)o.a;
            if (o.k == "wash")
            {
                ctx.fillStyle = INK;
                ctx.BeginPath();
                ctx.Ellipse((float)o.x, (float)o.y, (float)o.r, (float)(o.r * o.sq), (float)o.rot, 0f, 7f);
                ctx.Fill();
            }
            else
            {
                ctx.strokeStyle = INK; ctx.lineWidth = 2f;
                for (int k = 0; k < 5; k++)
                {
                    double bx = o.x + (k - 2) * 14;
                    sLine(bx, o.y + o.r * 0.3, bx + Math.Cos(o.rot + k) * 22, o.y - o.r * 0.5, 3, o.s + k);
                }
            }
        }
        ctx.globalAlpha = 1f;
    }

    // ---------------- 绘制 ----------------
    public void drawBorder()
    {
        ctx.strokeStyle = INK; ctx.lineWidth = 2.5f;
        sRect(M, M, WW() - 2 * M, HH() - 2 * M, 2.5, 1);
        ctx.lineWidth = 1f; ctx.globalAlpha = 0.45f;
        sRect(M - 7, M - 7, WW() - 2 * M + 14, HH() - 2 * M + 14, 2, 55);
        ctx.globalAlpha = 1f;
    }

    public void drawWarn(Warn w)
    {
        double u = Math.Max(0, Math.Min(1, w.t / 0.9));   // 1 → 0（倒计时）
        ctx.strokeStyle = INK; ctx.fillStyle = INK;
        // 外圈固定、不闪烁
        ctx.globalAlpha = 0.85f;
        ctx.lineWidth = 2.6f;
        sCircle(w.x, w.y, 22, 2, 1);
        // 内圆随时间收缩，给出倒计时
        ctx.globalAlpha = 0.55f;
        fillCircle(w.x, w.y, 20 * u);
        // 中心十字固定
        ctx.globalAlpha = 0.7f;
        ctx.lineWidth = 2f;
        sLine(w.x - 8, w.y, w.x + 8, w.y, 1, 2);
        sLine(w.x, w.y - 8, w.x, w.y + 8, 1, 3);
        ctx.globalAlpha = 1f;
    }

    public void drawStructure(Structure s, bool ghost)
    {
        ctx.strokeStyle = INK; ctx.fillStyle = INK; ctx.lineWidth = 2f;
        bool fl = !ghost && s.flash > 0;
        if (s.type == "wall")
        {
            double hs = s.r * 0.92;
            sRect(s.x - hs, s.y - hs, hs * 2, hs * 2, 2, s.x * 0.13);
            ctx.lineWidth = 1f;
            sLine(s.x - hs, s.y - hs * 0.33, s.x + hs, s.y - hs * 0.33, 1.5, s.x * 0.3 + 1);
            sLine(s.x - hs, s.y + hs * 0.33, s.x + hs, s.y + hs * 0.33, 1.5, s.x * 0.3 + 2);
            sLine(s.x - hs * 0.3, s.y - hs, s.x - hs * 0.3, s.y - hs * 0.33, 1, 3);
            sLine(s.x + hs * 0.35, s.y - hs * 0.33, s.x + hs * 0.35, s.y + hs * 0.33, 1, 4);
            if (!ghost && s.hp < s.maxhp * 0.5) { ctx.lineWidth = 1.2f; sLine(s.x - hs * 0.5, s.y - hs * 0.7, s.x + hs * 0.2, s.y + hs * 0.4, 3, 7); }
            if (fl) { ctx.globalAlpha = 0.6f; ctx.FillRect((float)(s.x - hs), (float)(s.y - hs), (float)(hs * 2), (float)(hs * 2)); ctx.globalAlpha = 1f; }
        }
        else if (s.type == "turret")
        {
            sCircle(s.x, s.y, s.r, 2, s.x * 0.17);
            hatchCircle(s.x, s.y, s.r, 8);
            ctx.lineWidth = 2f; sCircle(s.x, s.y, 7, 1.5, s.x * 0.17 + 5);
            ctx.lineWidth = 3f;
            sLine(s.x + Math.Cos(s.a) * 6, s.y + Math.Sin(s.a) * 6, s.x + Math.Cos(s.a) * (s.r + 9), s.y + Math.Sin(s.a) * (s.r + 9), 1, 2);
            ctx.lineWidth = 2f;
            if (fl) fillCircle(s.x, s.y, s.r); else fillCircle(s.x, s.y, 2.5);
        }
        else if (s.type == "sniper")
        {
            sRect(s.x - 12, s.y - 12, 24, 24, 1.5, s.x * 0.11);
            sCircle(s.x, s.y, 6, 1.2, s.x * 0.11 + 3);
            ctx.lineWidth = 3.5f;
            sLine(s.x + Math.Cos(s.a) * 6, s.y + Math.Sin(s.a) * 6, s.x + Math.Cos(s.a) * (s.r + 14), s.y + Math.Sin(s.a) * (s.r + 14), 1, 2);
            ctx.lineWidth = 1.2f;
            sLine(s.x - 12, s.y + 12, s.x - 18, s.y + 18, 1, 5); sLine(s.x + 12, s.y + 12, s.x + 18, s.y + 18, 1, 6);
            ctx.lineWidth = 2f;
            if (fl) fillCircle(s.x, s.y, 12); else fillCircle(s.x, s.y, 2.5);
        }
        else if (s.type == "spring")
        {
            sCircle(s.x, s.y, s.r, 2, s.x * 0.21);
            ctx.lineWidth = 1.3f; sCircle(s.x, s.y, s.r * 0.55, 1.5, s.x * 0.21 + 4);
            if (!ghost)
            {
                double ph = 1 - Math.Max(0, s.cd) / 1.6;
                ctx.globalAlpha = (float)((1 - ph) * 0.5); sCircle(s.x, s.y, s.r + ph * 30, 2, 9); ctx.globalAlpha = 1f;
            }
            ctx.lineWidth = 2f;
            if (fl) fillCircle(s.x, s.y, s.r);
            else { fillCircle(s.x, s.y - 2, 3); sLine(s.x, s.y - 2, s.x, s.y - 9, 1, 2); }
        }
        else if (s.type == "mine")
        {
            sCircle(s.x, s.y, s.r, 1.5, s.x * 0.23);
            for (int k = 0; k < 4; k++)
            {
                double a = k * Math.PI / 2 + 0.78;
                sLine(s.x + Math.Cos(a) * s.r, s.y + Math.Sin(a) * s.r, s.x + Math.Cos(a) * (s.r + 6), s.y + Math.Sin(a) * (s.r + 6), 1, k);
            }
            if (fl || (!ghost && Math.Floor(time * 4) % 2 == 0)) fillCircle(s.x, s.y, 3.5); else fillCircle(s.x, s.y, 1.5);
        }
        else if (s.type == "aegis")
        {
            sCircle(s.x, s.y, s.r, 2, s.x * 0.29);
            ctx.lineWidth = 1.4f; sCircle(s.x, s.y, s.r * 0.6, 1.4, s.x * 0.29 + 3); ctx.lineWidth = 2f;
            for (int k = 0; k < 4; k++)
            {
                double a = k * Math.PI / 2;
                sLine(s.x + Math.Cos(a) * s.r, s.y + Math.Sin(a) * s.r, s.x + Math.Cos(a) * (s.r + 5), s.y + Math.Sin(a) * (s.r + 5), 1, k + 3);
            }
            if (!ghost) { ctx.globalAlpha = (float)(0.16 + 0.1 * Math.Sin(time * 3)); sCircle(s.x, s.y, 110, 3.5, 7); ctx.globalAlpha = 1f; }
            if (fl) fillCircle(s.x, s.y, s.r); else fillCircle(s.x, s.y, 2.4);
        }
        else if (s.type == "frost")
        {
            sRect(s.x - s.r * 0.85, s.y - s.r * 0.85, s.r * 1.7, s.r * 1.7, 1.6, s.x * 0.31);
            for (int k = 0; k < 3; k++)
            {
                double a = k * Math.PI / 3;
                sLine(s.x - Math.Cos(a) * s.r * 0.6, s.y - Math.Sin(a) * s.r * 0.6, s.x + Math.Cos(a) * s.r * 0.6, s.y + Math.Sin(a) * s.r * 0.6, 1, k + 2);
            }
            if (!ghost) { ctx.globalAlpha = 0.13f; sCircle(s.x, s.y, 150, 4.5, 3); ctx.globalAlpha = 1f; }
            if (fl) fillCircle(s.x, s.y, s.r * 0.7);
        }
        else if (s.type == "flame")
        {
            sLine(s.x - s.r, s.y + s.r * 0.6, s.x + s.r, s.y + s.r * 0.6, 1.5, 1);
            sLine(s.x - s.r * 0.8, s.y - s.r * 0.2, s.x + s.r * 0.8, s.y - s.r * 0.2, 1.5, 2);
            sLine(s.x - s.r * 0.8, s.y - s.r * 0.2, s.x - s.r, s.y + s.r * 0.6, 1.5, 3);
            sLine(s.x + s.r * 0.8, s.y - s.r * 0.2, s.x + s.r, s.y + s.r * 0.6, 1.5, 4);
            double fh = s.r * (1.1 + 0.28 * Math.Sin(time * 7));
            sLine(s.x, s.y - s.r * 0.2, s.x - 4, s.y - fh, 2, 5);
            sLine(s.x, s.y - s.r * 0.2, s.x + 5, s.y - fh * 0.85, 2, 6);
            if (!ghost) { ctx.globalAlpha = 0.12f; sCircle(s.x, s.y, 95, 4, 11); ctx.globalAlpha = 1f; }
            if (fl) fillCircle(s.x, s.y, s.r * 0.6);
        }
        else if (s.type == "well")
        {
            sLine(s.x, s.y - s.r, s.x + s.r, s.y, 1.5, 1); sLine(s.x + s.r, s.y, s.x, s.y + s.r, 1.5, 2);
            sLine(s.x, s.y + s.r, s.x - s.r, s.y, 1.5, 3); sLine(s.x - s.r, s.y, s.x, s.y - s.r, 1.5, 4);
            ctx.lineWidth = 1.3f; sCircle(s.x, s.y, s.r * 0.45, 1.2, 5); ctx.lineWidth = 2f;
            fillCircle(s.x, s.y, fl ? s.r * 0.6 : 2.4);
        }
        else if (s.type == "drum")
        {
            sCircle(s.x, s.y, s.r, 2, s.x * 0.37);
            ctx.lineWidth = 1.4f;
            sLine(s.x - s.r * 0.35, s.y - s.r * 0.92, s.x - s.r * 0.35, s.y + s.r * 0.92, 1.2, 2);
            sLine(s.x + s.r * 0.35, s.y - s.r * 0.92, s.x + s.r * 0.35, s.y + s.r * 0.92, 1.2, 3);
            ctx.lineWidth = 2f;
            if (!ghost)
            {
                double ph = 1 - Math.Max(0, s.cd) / 1.8;
                ctx.globalAlpha = (float)((1 - ph) * 0.4); sCircle(s.x, s.y, s.r + ph * 70, 3, 9); ctx.globalAlpha = 1f;
            }
            if (fl) fillCircle(s.x, s.y, s.r); else fillCircle(s.x, s.y, 2.2);
        }
        else
        {
            double a = s.a;
            ctx.lineWidth = 2f;
            sCircle(s.x, s.y - 9, 5, 1.2, s.x * 0.19);
            sLine(s.x, s.y - 4, s.x, s.y + 6, 1, 1);
            sLine(s.x, s.y + 6, s.x - 5, s.y + 13, 1, 2);
            sLine(s.x, s.y + 6, s.x + 5, s.y + 13, 1, 3);
            sLine(s.x, s.y, s.x + Math.Cos(a) * 7, s.y + Math.Sin(a) * 7, 1, 4);
            ctx.lineWidth = 2.5f;
            double sw = (!ghost && s.atkCd > 0.4) ? 1 : 0;
            sLine(s.x + Math.Cos(a) * 7, s.y + Math.Sin(a) * 7,
                s.x + Math.Cos(a + (sw != 0 ? 0.7 : 0)) * 22, s.y + Math.Sin(a + (sw != 0 ? 0.7 : 0)) * 22, 1, 5);
            ctx.lineWidth = 2f;
            if (fl) fillCircle(s.x, s.y - 9, 5); else fillCircle(s.x + 1, s.y - 10, 1.3);
        }
        if (!ghost && s.hp < s.maxhp)
        {
            ctx.lineWidth = 2f; ctx.globalAlpha = 0.7f;
            double bw = s.r * 1.6;
            ctx.BeginPath(); ctx.MoveTo((float)(s.x - bw / 2), (float)(s.y + s.r + 8)); ctx.LineTo((float)(s.x - bw / 2 + bw * s.hp / s.maxhp), (float)(s.y + s.r + 8)); ctx.Stroke();
            ctx.globalAlpha = 0.2f;
            ctx.BeginPath(); ctx.MoveTo((float)(s.x - bw / 2), (float)(s.y + s.r + 8)); ctx.LineTo((float)(s.x + bw / 2), (float)(s.y + s.r + 8)); ctx.Stroke();
            ctx.globalAlpha = 1f;
        }
    }

    public void drawEnemy(Enemy e)
    {
        ctx.strokeStyle = INK; ctx.fillStyle = INK; ctx.lineWidth = 2f;
        bool fl = e.flash > 0;
        if (e.slowF != 0 && e.slowF < 1)
        {
            ctx.globalAlpha = 0.3f; ctx.lineWidth = 1f;
            sCircle(e.x, e.y, e.r + 6, 2, e.t + 3);
            ctx.globalAlpha = 1f; ctx.lineWidth = 2f;
        }
        switch (e.type)
        {
            case "spiker":
                {
                    sCircle(e.x, e.y, e.r, 2, e.t);
                    if (fl) fillCircle(e.x, e.y, e.r * 0.55);
                    else { fillCircle(e.x, e.y, 3); if (e.elite) hatchCircle(e.x, e.y, e.r, 5); }
                    for (int k = 0; k < 8; k++)
                    {
                        double a = e.t * 1.6 + k / 8.0 * Math.PI * 2;
                        sLine(e.x + Math.Cos(a) * e.r, e.y + Math.Sin(a) * e.r, e.x + Math.Cos(a) * (e.r + 9), e.y + Math.Sin(a) * (e.r + 9), 1, k);
                    }
                }
                break;
            case "mini":
                {
                    sCircle(e.x, e.y, e.r, 1.5, e.t);
                    if (fl) fillCircle(e.x, e.y, e.r * 0.55); else fillCircle(e.x, e.y, 2);
                }
                break;
            case "shooter":
                {
                    double a = Math.Atan2(P.y - e.y, P.x - e.x);
                    var p = new double[3][];
                    foreach (var off in new double[] { 0, 2.5, -2.5 })
                    {
                        int idx = off == 0 ? 0 : (off > 0 ? 1 : 2);
                        p[idx] = new double[] { e.x + Math.Cos(a + off) * e.r * 1.2, e.y + Math.Sin(a + off) * e.r * 1.2 };
                    }
                    sLine(p[0][0], p[0][1], p[1][0], p[1][1], 1.5, e.t);
                    sLine(p[1][0], p[1][1], p[2][0], p[2][1], 1.5, e.t + 3);
                    sLine(p[2][0], p[2][1], p[0][0], p[0][1], 1.5, e.t + 7);
                    if (fl)
                    {
                        ctx.BeginPath(); ctx.MoveTo((float)p[0][0], (float)p[0][1]); ctx.LineTo((float)p[1][0], (float)p[1][1]); ctx.LineTo((float)p[2][0], (float)p[2][1]); ctx.Fill();
                    }
                    else fillCircle(e.x, e.y, 2.5);
                    if (e.elite) hatchCircle(e.x, e.y, e.r, 5);
                    if (e.wind > 0)
                    {
                        ctx.globalAlpha = 0.35f; ctx.lineWidth = 1f;
                        for (double s = 20; s < 360; s += 24)
                            sLine(e.x + Math.Cos(a) * s, e.y + Math.Sin(a) * s, e.x + Math.Cos(a) * (s + 12), e.y + Math.Sin(a) * (s + 12), 1, s);
                        ctx.globalAlpha = 1f; ctx.lineWidth = 2f;
                    }
                }
                break;
            case "worm":
                {
                    if (e.segs != null)
                        for (int i = e.segs.Count - 1; i >= 0; i--)
                        {
                            Seg s = e.segs[i];
                            double r = 10 - i * 0.9;
                            ctx.lineWidth = 1.5f; sCircle(s.x, s.y, r, 1.5, i * 3 + e.t);
                        }
                    ctx.lineWidth = 2f;
                    sCircle(e.x, e.y, e.r, 2, e.t);
                    if (fl) fillCircle(e.x, e.y, e.r * 0.55);
                    else
                    {
                        double a = Math.Atan2(P.y - e.y, P.x - e.x);
                        fillCircle(e.x + Math.Cos(a - 0.5) * 5, e.y + Math.Sin(a - 0.5) * 5, 2);
                        fillCircle(e.x + Math.Cos(a + 0.5) * 5, e.y + Math.Sin(a + 0.5) * 5, 2);
                        if (e.elite) hatchCircle(e.x, e.y, e.r, 5);
                    }
                }
                break;
            case "splitter":
                {
                    sCircle(e.x, e.y, e.r, 4, e.t);
                    if (fl) fillCircle(e.x, e.y, e.r * 0.55);
                    else
                    {
                        ctx.lineWidth = 1.5f; sCircle(e.x, e.y, e.r * 0.55, 3, e.t + 5); ctx.lineWidth = 2f;
                        fillCircle(e.x + 4, e.y - 3, 2); fillCircle(e.x - 5, e.y + 4, 2);
                        if (e.elite) hatchCircle(e.x, e.y, e.r, 5);
                    }
                }
                break;
            case "boss":
                {
                    sCircle(e.x, e.y, e.r, 3, e.t);
                    ctx.lineWidth = 1.5f; sCircle(e.x, e.y, e.r + 8, 3, e.t + 9); ctx.lineWidth = 2f;
                    for (int k = 0; k < 14; k++)
                    {
                        double a = e.t * 0.5 + k / 14.0 * Math.PI * 2;
                        sLine(e.x + Math.Cos(a) * (e.r + 8), e.y + Math.Sin(a) * (e.r + 8), e.x + Math.Cos(a) * (e.r + 20), e.y + Math.Sin(a) * (e.r + 20), 1, k);
                    }
                    double aa = Math.Atan2(P.y - e.y, P.x - e.x);
                    double ix = e.x + Math.Cos(aa) * 12, iy = e.y + Math.Sin(aa) * 12;
                    sCircle(ix, iy, e.r * 0.45, 2, e.t + 3);
                    if (fl) fillCircle(e.x, e.y, e.r * 0.55); else fillCircle(ix + Math.Cos(aa) * 5, iy + Math.Sin(aa) * 5, 7);
                }
                break;
            case "shot":
                {
                    double a = e.aim;
                    // 外圈游丝
                    ctx.globalAlpha = 0.5f; ctx.lineWidth = 1.4f;
                    for (int k = 0; k < 10; k++)
                    {
                        double aa = e.t * 0.5 + k / 10.0 * Math.PI * 2;
                        sLine(e.x + Math.Cos(aa) * (e.r + 10), e.y + Math.Sin(aa) * (e.r + 10),
                              e.x + Math.Cos(aa) * (e.r + 23), e.y + Math.Sin(aa) * (e.r + 23), 1.2, k);
                    }
                    ctx.globalAlpha = 1f;
                    // 巨型三棱身
                    ctx.lineWidth = 3f;
                    var p = new double[3][];
                    foreach (var off in new double[] { 0, 2.5, -2.5 })
                    {
                        int idx = off == 0 ? 0 : (off > 0 ? 1 : 2);
                        p[idx] = new double[] { e.x + Math.Cos(a + off) * e.r * 1.25, e.y + Math.Sin(a + off) * e.r * 1.25 };
                    }
                    sLine(p[0][0], p[0][1], p[1][0], p[1][1], 2.6, e.t);
                    sLine(p[1][0], p[1][1], p[2][0], p[2][1], 2.6, e.t + 3);
                    sLine(p[2][0], p[2][1], p[0][0], p[0][1], 2.6, e.t + 7);
                    if (fl)
                    {
                        ctx.BeginPath(); ctx.MoveTo((float)p[0][0], (float)p[0][1]); ctx.LineTo((float)p[1][0], (float)p[1][1]);
                        ctx.LineTo((float)p[2][0], (float)p[2][1]); ctx.ClosePath(); ctx.Fill();
                    }
                    ctx.lineWidth = 1.8f;
                    sCircle(e.x, e.y, e.r * 0.52, 2, e.t + 5);
                    hatchCircle(e.x, e.y, e.r * 0.52, 7);
                    if (!fl) fillCircle(e.x + Math.Cos(a) * e.r * 0.42, e.y + Math.Sin(a) * e.r * 0.42, 7);
                    // 预判准星
                    if (e.wind > 0)
                    {
                        Vec L = e.lead;
                        ctx.globalAlpha = (float)(0.45 + 0.3 * Math.Sin(time * 22)); ctx.lineWidth = 1.6f;
                        sLine(e.x, e.y, L.x, L.y, 3, 4);
                        double rr = 10 + 18 * (e.wind / 0.6);
                        sCircle(L.x, L.y, rr, 1.5, 7);
                        sLine(L.x - rr - 6, L.y, L.x + rr + 6, L.y, 1, 8);
                        sLine(L.x, L.y - rr - 6, L.x, L.y + rr + 6, 1, 9);
                        ctx.globalAlpha = 1f;
                    }
                    // 蓄环 / 环射
                    if (e.swWind > 0)
                    {
                        ctx.globalAlpha = (float)(0.3 + 0.4 * Math.Sin(time * 18)); ctx.lineWidth = 3f;
                        double rr = e.r + 30 + e.swWind * 120;
                        sCircle(e.x, e.y, rr, 4, 3);
                        ctx.lineWidth = 1.4f;
                        for (int k = 0; k < 12; k++)
                        {
                            double aa = k / 12.0 * Math.PI * 2 + time * 3;
                            sLine(e.x + Math.Cos(aa) * (rr - 14), e.y + Math.Sin(aa) * (rr - 14),
                                  e.x + Math.Cos(aa) * (rr + 8), e.y + Math.Sin(aa) * (rr + 8), 1, k);
                        }
                        ctx.globalAlpha = 1f;
                    }
                    if (e.sweeping)
                    {
                        ctx.globalAlpha = 0.7f; ctx.lineWidth = 3f;
                        for (int k = 0; k < 2; k++)
                        {
                            double aa = e.swA + k * Math.PI;
                            sLine(e.x + Math.Cos(aa) * e.r * 0.5, e.y + Math.Sin(aa) * e.r * 0.5,
                                  e.x + Math.Cos(aa) * (e.r + 34), e.y + Math.Sin(aa) * (e.r + 34), 2, k + 1);
                        }
                        ctx.globalAlpha = 0.25f; ctx.lineWidth = 2f;
                        sCircle(e.x, e.y, e.r + 34, 3, 5);
                        ctx.globalAlpha = 1f;
                    }
                    ctx.lineWidth = 2f;
                }
                break;
            case "dragon":
                {
                    if (e.segs != null)
                        for (int i = e.segs.Count - 1; i >= 0; i--)
                        {
                            Seg s = e.segs[i];
                            ctx.lineWidth = 1.6f; sCircle(s.x, s.y, s.r, 2, i * 4 + e.t);
                            if (i % 2 == 0)
                            {
                                double px = i == 0 ? e.x : e.segs[i - 1].x;
                                double py = i == 0 ? e.y : e.segs[i - 1].y;
                                double aa = Math.Atan2(s.y - py, s.x - px) + Math.PI / 2;
                                sLine(s.x + Math.Cos(aa) * s.r, s.y + Math.Sin(aa) * s.r, s.x + Math.Cos(aa) * (s.r + 7), s.y + Math.Sin(aa) * (s.r + 7), 1, i);
                            }
                        }
                    ctx.lineWidth = 2.4f;
                    sCircle(e.x, e.y, e.r, 3, e.t);
                    hatchCircle(e.x, e.y, e.r, 7);
                    double a = Math.Atan2(P.y - e.y, P.x - e.x);
                    sLine(e.x + Math.Cos(a + 2.4) * e.r, e.y + Math.Sin(a + 2.4) * e.r, e.x + Math.Cos(a + 2.7) * (e.r + 26), e.y + Math.Sin(a + 2.7) * (e.r + 26), 2, 1);
                    sLine(e.x + Math.Cos(a - 2.4) * e.r, e.y + Math.Sin(a - 2.4) * e.r, e.x + Math.Cos(a - 2.7) * (e.r + 26), e.y + Math.Sin(a - 2.7) * (e.r + 26), 2, 2);
                    if (fl) fillCircle(e.x, e.y, e.r * 0.5);
                    else
                    {
                        ctx.fillStyle = PAPER; fillCircle(e.x + Math.Cos(a) * 14, e.y + Math.Sin(a) * 14, 11);
                        ctx.fillStyle = INK; ctx.lineWidth = 1.5f;
                        sCircle(e.x + Math.Cos(a) * 14, e.y + Math.Sin(a) * 14, 11, 1, 5);
                        fillCircle(e.x + Math.Cos(a) * 18, e.y + Math.Sin(a) * 18, 5);
                        ctx.lineWidth = 2.4f;
                    }
                    if (e.st == "tele")
                    {
                        double L = e.pvD;
                        double tx = e.x + Math.Cos(e.ta) * L, ty = e.y + Math.Sin(e.ta) * L;
                        ctx.globalAlpha = (float)(0.22 + 0.3 * Math.Sin(time * 20)); ctx.lineWidth = 3f;
                        sLine(e.x, e.y, tx, ty, 4, 9);
                        ctx.lineWidth = 2f;
                        sCircle(tx, ty, e.r * 0.8, 3, 11);
                        sLine(tx - e.r * 0.5, ty - e.r * 0.5, tx + e.r * 0.5, ty + e.r * 0.5, 2, 12);
                        sLine(tx + e.r * 0.5, ty - e.r * 0.5, tx - e.r * 0.5, ty + e.r * 0.5, 2, 13);
                        ctx.globalAlpha = 1f;
                    }
                    if (e.st == "charge")
                    {
                        ctx.globalAlpha = 0.5f; ctx.lineWidth = 2f;
                        for (int k = 1; k <= 3; k++)
                            sArc(e.x, e.y, e.r + k * 7, e.ta + 2.2, e.ta + 4.1, 2, k * 4);
                        ctx.globalAlpha = 1f;
                    }
                    ctx.lineWidth = 2f;
                }
                break;
        }
        drawEnemyHit(e);
    }

    public void drawFxRings()
    {
        ctx.strokeStyle = INK;
        foreach (var r in fxRings)
        {
            double u = Math.Min(1, r.t / r.life);
            ctx.globalAlpha = (float)((1 - u) * 0.75);
            ctx.lineWidth = (float)(r.lw * (1 - u * 0.6));
            sCircle(r.x, r.y, Math.Max(2, r.r), 4, 7);
            ctx.globalAlpha = (float)((1 - u) * 0.35);
            ctx.lineWidth = 1.6f;
            sCircle(r.x, r.y, Math.Max(2, r.r * 0.86), 3, 3);
        }
        ctx.globalAlpha = 1f; ctx.lineWidth = 2f;
    }

    public void drawPlayer()
    {
        if (mode == "over") return;
        ctx.strokeStyle = INK; ctx.fillStyle = INK;
        if (S.trail) drawPlayerTrail();
        if (wardT > 0)
        {
            ctx.fillStyle = paperA(0.5);
            fillCircle(P.x, P.y, 150);
            ctx.fillStyle = INK; ctx.strokeStyle = INK; ctx.lineWidth = 2f;
            ctx.globalAlpha = (float)(0.55 + 0.25 * Math.Sin(time * 6));
            sCircle(P.x, P.y, 150, 4, 7);
            ctx.globalAlpha = 1f;
        }
        drawPlayerInv();
        double nx = Math.Cos(aimA), ny = Math.Sin(aimA);
        ctx.lineWidth = 2.2f;
        sCircle(P.x, P.y, P.r, 1.6, 1);
        double t1x = P.x + nx * (P.r + 10), t1y = P.y + ny * (P.r + 10);
        double bx = P.x + nx * P.r * 0.8, by = P.y + ny * P.r * 0.8;
        double px = -ny * 6, py = nx * 6;
        ctx.BeginPath();
        ctx.MoveTo((float)t1x, (float)t1y); ctx.LineTo((float)(bx + px), (float)(by + py)); ctx.LineTo((float)(bx - px), (float)(by - py));
        ctx.ClosePath(); ctx.Fill();
        fillCircle(P.x + nx * 4, P.y + ny * 4, 3);
        // 受击瞬间：本体圆闪白，描边保持墨色
        if (pHurtT >= 0 && pHurtT < 0.09)
        {
            ctx.fillStyle = PAPER;
            fillCircle(P.x, P.y, P.r - 0.8);
            ctx.fillStyle = INK;
        }
        drawPlayerHurt();
        drawPlayerDash();
        if (P.dashCd > 0 && mode == "play")
        {
            double f = 1 - P.dashCd / (1.5 * P.stats.dcd);
            ctx.globalAlpha = 0.45f; ctx.lineWidth = 1.5f;
            ctx.BeginPath();
            ctx.Arc((float)P.x, (float)P.y, (float)(P.r + 8), (float)(-Math.PI / 2), (float)(-Math.PI / 2 + f * Math.PI * 2));
            ctx.Stroke();
            ctx.globalAlpha = 1f; ctx.lineWidth = 2f;
        }
    }

    public void heartDrop(double x, double y, double r, bool filled)
    {
        ctx.BeginPath();
        ctx.MoveTo((float)x, (float)(y - r * 1.6));
        ctx.BezierCurveTo((float)(x + r * 1.1), (float)(y - r * 0.2), (float)(x + r * 0.9), (float)(y + r), (float)x, (float)(y + r));
        ctx.BezierCurveTo((float)(x - r * 0.9), (float)(y + r), (float)(x - r * 1.1), (float)(y - r * 0.2), (float)x, (float)(y - r * 1.6));
        if (filled) ctx.Fill();
        else { ctx.lineWidth = 1.5f; ctx.Stroke(); ctx.lineWidth = 2f; }
    }

    public void drawGhost()
    {
        if (blueprint == null || mode != "play") return;
        double wx0 = (0 - cox) / cs, wy0 = (0 - coy) / cs, wx1 = (W - cox) / cs, wy1 = (H - coy) / cs;
        if (S.grid)
        {
            ctx.strokeStyle = inkA(0.1); ctx.lineWidth = 1f;
            Vec a = cellAt(wx0, wy0), b2 = cellAt(wx1, wy1);
            for (double gy = Math.Max(0, a.y); gy <= Math.Min(gridRows() - 1, b2.y); gy++)
                for (double gx = Math.Max(0, a.x); gx <= Math.Min(gridCols() - 1, b2.x); gx++)
                {
                    if (!cellBuildable(gx, gy)) continue;
                    Vec c = cellCenter(gx, gy);
                    ctx.StrokeRect((float)(c.x - GRID / 2 + 2), (float)(c.y - GRID / 2 + 2), (float)(GRID - 4), (float)(GRID - 4));
                }
        }
        ctx.strokeStyle = INK;
        BuildDef b = BUILDS[blueprint.Value];
        Vec cell = cellAt(wm.x, wm.y);
        string err = canPlace(b, cell.x, cell.y);
        Vec cc = cellCenter(cell.x, cell.y);
        ctx.lineWidth = 2f;
        sRect(cc.x - GRID / 2, cc.y - GRID / 2, GRID, GRID, 1.5, 3);
        ctx.globalAlpha = 0.45f;
        drawStructure(new Structure { type = b.type, x = cc.x, y = cc.y, r = b.r, hp = 1, maxhp = 1, a = 0, flash = 0, atkCd = 0, cd = 0 }, true);
        ctx.globalAlpha = 1f;
        if (err != null)
        {
            ctx.lineWidth = 2.5f;
            sLine(cc.x - 12, cc.y - 12, cc.x + 12, cc.y + 12, 1, 1);
            sLine(cc.x + 12, cc.y - 12, cc.x - 12, cc.y + 12, 1, 2);
            ctx.textAlign = 1; font(14, 700);
            ctx.FillText(err, (float)cc.x, (float)(cc.y - GRID / 2 - 8));
        }
        ctx.lineWidth = 2f;
    }

    public void drawMotes()
    {
        ctx.fillStyle = INK;
        foreach (var m in motes)
        {
            ctx.globalAlpha = (float)Math.Min(0.42, m.life * 0.25);
            fillCircle(m.x, m.y, m.r);
        }
        ctx.globalAlpha = 1f;
    }

    public void drawBossAura(Enemy e)
    {
        if (S.bossfx == 0) return;
        bool rage = e.hp < e.maxhp * 0.5;
        ctx.strokeStyle = INK;
        for (int i = 0; i < 3; i++)
        {
            ctx.globalAlpha = (float)((0.16 + 0.09 * Math.Sin(time * (rage ? 7 : 3) + i * 2 + e.t)) * S.bossfx);
            ctx.lineWidth = i == 0 ? 3f : 1.6f;
            double rr = e.r + 16 + i * 14 + Math.Sin(time * (1.4 + i * 0.5) + i) * 5;
            double a0 = time * (0.55 + i * 0.4) * (i % 2 != 0 ? -1 : 1) + e.t;
            sArc(e.x, e.y, rr, a0, a0 + 2.0 + 0.4 * Math.Sin(time * 1.3 + i), 1.6, i * 9 + 1);
        }
        ctx.globalAlpha = 1f; ctx.lineWidth = 2f;
    }

    public void drawInkRain()
    {
        if (bossFX < 0.06 || S.bossfx == 0) return;
        ctx.strokeStyle = inkA(0.09 * bossFX * S.bossfx); ctx.lineWidth = 1.4f;
        int n = (int)JRound(30 * qp().p * bossFX);
        for (int i = 0; i < n; i++)
        {
            double sx = (h2(i, 1, 3) * 1.2 - 0.1) * W;
            double sy = (((h2(i, 2, 5) + time * (0.12 + h2(i, 3, 7) * 0.22)) % 1.2) - 0.1) * H;
            ctx.BeginPath(); ctx.MoveTo((float)sx, (float)sy); ctx.LineTo((float)(sx + 5), (float)(sy + 36)); ctx.Stroke();
        }
    }

    public void drawBossVignette()
    {
        if (bossFX < 0.04 || S.bossfx == 0) return;
        double pul = 0.5 + 0.5 * Math.Sin(bossPulse);
        double a = (0.20 + 0.12 * pul) * bossFX * S.bossfx;
        InkGradient g = ctx.CreateRadialGradient((float)(W / 2), (float)(H / 2), (float)(Math.Min(W, H) * 0.3),
                                                (float)(W / 2), (float)(H / 2), (float)(Math.Max(W, H) * 0.78));
        g.AddColorStop(0f, inkA(0));
        g.AddColorStop(1f, inkA(a));
        ctx.fillStyle = g;
        ctx.FillRect(0f, 0f, (float)W, (float)H);
    }

    // ---------------- 主渲染 ----------------
    public void render()
    {
        ctx.SetTransform((float)BS, 0f, 0f, (float)BS, 0f, 0f);
        if (grain != null) ctx.DrawImage(grain, 0f, 0f);
        else { ctx.fillStyle = PAPER; ctx.FillRect(0f, 0f, (float)W, (float)H); }
        if (!splashDone) { drawSplash(); return; }
        if (panT >= 0) { drawPan(); drawCursor(); return; }
        if (mode == "menu") { drawMenuBg(); drawMenuLife(); drawMenu(); drawInkBlot(); drawCursor(); return; }
        if (mode == "log") { drawLog(); drawTrans(); drawCursor(); return; }
        if (mode == "settings") { drawSettings(); drawTrans(); drawCursor(); return; }
        updateCam(rdtG);
        double shx = shakeMag > 0.2 ? rand(-1, 1) * shakeMag : 0;
        double shy = shakeMag > 0.2 ? rand(-1, 1) * shakeMag : 0;
        ctx.SetTransform((float)(cs * BS), 0f, 0f, (float)(cs * BS), (float)((cox + shx) * BS), (float)((coy + shy) * BS));
        drawScenery();
        ctx.fillStyle = INK;
        foreach (var d in decals)
        {
            ctx.globalAlpha = (float)d.a;
            foreach (var p in d.pts)
            {
                ctx.BeginPath();
                ctx.Ellipse((float)p.x, (float)p.y, (float)p.r, (float)(p.r * p.sq), (float)p.rot, 0f, 7f);
                ctx.Fill();
            }
        }
        ctx.globalAlpha = 1f;
        drawBorder();
        drawGhost();
        ctx.strokeStyle = INK; ctx.fillStyle = INK; ctx.lineWidth = 2f;
        foreach (var p in pickups)
        {
            double bob = Math.Sin(time * 5 + p.x) * 2;
            if (p.kind == "heart") heartDrop(p.x, p.y + bob, 7, true);
            else { sCircle(p.x, p.y + bob, 5, 1, p.x); fillCircle(p.x, p.y + bob, 2); }
        }
        foreach (var s in structures) drawStructure(s, false);
        foreach (var w in warns) drawWarn(w);
        drawMotes();
        foreach (var e in enemies) if (isBoss(e)) drawBossAura(e);
        foreach (var e in enemies) drawEnemy(e);
        drawDeathMarks();
        drawFxRings();
        foreach (var wv in waves)
        {
            ctx.globalAlpha = (float)(Math.Max(0, 1 - wv.r / wv.max) * 0.85);
            ctx.lineWidth = 6f; sCircle(wv.x, wv.y, wv.r, 6, 3);
            ctx.lineWidth = 2f; sCircle(wv.x, wv.y, wv.r * 0.86, 4, 7);
            ctx.globalAlpha = 1f; ctx.lineWidth = 2f;
        }
        drawPlayer();
        ctx.fillStyle = INK; ctx.strokeStyle = INK;
        foreach (var b in bullets)
        {
            double s = Hypot(b.vx, b.vy);
            if (s == 0) s = 1;
            if (b.kind == "spray")
            {
                ctx.globalAlpha = (float)Math.Min(0.75, b.life * 3.2);
                fillCircle(b.x, b.y, b.r * (1.4 - b.life));
                ctx.globalAlpha = 1f;
            }
            else if (b.kind == "needle")
            {
                ctx.lineWidth = 2f;
                sLine(b.x - b.vx / s * 22, b.y - b.vy / s * 22, b.x, b.y, 1, b.x);
                fillCircle(b.x, b.y, 2);
            }
            else if (b.kind == "heavy")
            {
                fillCircle(b.x, b.y, b.r);
                ctx.strokeStyle = PAPER; ctx.lineWidth = 1.2f;
                sCircle(b.x, b.y, b.r * 0.55, 1, b.x);
                ctx.strokeStyle = INK; ctx.lineWidth = 2f;
            }
            else if (b.kind == "ring")
            {
                ctx.lineWidth = 2.6f; sCircle(b.x, b.y, b.r, 1.6, b.t * 7);
                ctx.lineWidth = 2f; fillCircle(b.x, b.y, 1.6);
            }
            else if (b.kind == "ult")
            {
                // 技能弹：环 + 核心
                ctx.lineWidth = 2f;
                sCircle(b.x, b.y, b.r, 1.4, b.x);
                fillCircle(b.x, b.y, b.r * 0.42);
            }
            else
            {
                fillCircle(b.x, b.y, b.r);
                ctx.globalAlpha = 0.4f; ctx.lineWidth = 1.5f;
                ctx.BeginPath();
                ctx.MoveTo((float)(b.x - b.vx / s * 12), (float)(b.y - b.vy / s * 12));
                ctx.LineTo((float)b.x, (float)b.y);
                ctx.Stroke();
                ctx.globalAlpha = 1f; ctx.lineWidth = 2f;
            }
        }
        ctx.lineWidth = 2f;
        foreach (var b in ebullets)
        {
            double s = Hypot(b.vx, b.vy);
            if (s == 0) s = 1;
            double hx = b.x + b.vx / s * 4, hy = b.y + b.vy / s * 4;
            if (b.kind == "ring")
            {
                // 高危险：加粗弹体 + 外环
                ctx.lineWidth = 2.4f;
                sLine(b.x - b.vx / s * 12, b.y - b.vy / s * 12, hx, hy, 1, b.x);
                fillCircle(hx, hy, 3.0);
                ctx.lineWidth = 1.6f;
                sCircle(hx, hy, 6.5, 1.2, b.x);
                ctx.lineWidth = 2f;
                continue;
            }
            if (b.kind == "soft")
            {
                // 特殊（环射）：空心环 + 小点
                ctx.lineWidth = 2f;
                sCircle(hx, hy, 5.5, 1.2, b.x);
                fillCircle(hx, hy, 1.6);
                continue;
            }
            // 普通：细尾 + 点
            sLine(b.x - b.vx / s * 10, b.y - b.vy / s * 10, hx, hy, 1, b.x);
            fillCircle(hx, hy, 2);
        }
        ctx.globalAlpha = 1f; ctx.lineWidth = 2f;
        foreach (var p in parts)
        {
            ctx.globalAlpha = (float)Math.Min(1, p.life * 3);
            fillCircle(p.x, p.y, p.r * Math.Min(1, p.life * 2 + 0.3));
        }
        ctx.globalAlpha = 1f;
        ctx.textAlign = 1;
        foreach (var f in floats)
        {
            if (f.scr) continue;
            ctx.globalAlpha = (float)Math.Min(1, f.life * 2);
            font(16, 700); ctx.FillText(f.txt, (float)f.x, (float)f.y);
        }
        ctx.globalAlpha = 1f;
        ctx.SetTransform((float)BS, 0f, 0f, (float)BS, 0f, 0f);
        drawBossVignette();
        drawInkRain();
        foreach (var f in floats)
        {
            if (!f.scr) continue;
            ctx.globalAlpha = (float)Math.Min(1, f.life * 2);
            ctx.textAlign = 1; font(16, 700); ctx.fillStyle = INK;
            ctx.FillText(f.txt, (float)f.x, (float)f.y);
        }
        ctx.globalAlpha = 1f;
        drawBossIntro();
        drawHUD();
        if (mode == "over") drawOver();
        if (mode == "pause") drawPause();
        drawInkBlot();
        drawCursor();
    }
}