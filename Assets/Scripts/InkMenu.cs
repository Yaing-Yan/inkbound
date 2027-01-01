// 首页（P1 视觉原型）：背景层次、标题入场、按钮反馈、墨渍转场。
// 设计依据：纸上墨戏——纸（底）/ 墨（实体）/ 笔（界面）。
using System;
using System.Collections.Generic;
using UnityEngine;

public partial class InkGame
{
    // ---------------- 动效状态 ----------------
    public double menuT = 0;                     // 进入首页后的秒数
    readonly double[] btnHov = new double[8];
    readonly double[] btnPress = new double[8];
    public const double TRANS_DUR = 0.55;        // 墨渍转场时长（秒）
    public double transT = -1;                   // <0 表示当前不在转场
    public double transX = 0, transY = 0;
    string transMode = "";

    class Wash { public double x, y, r, sq, rot, a, vx; }
    List<Wash> washes = null;

    void addWash(double cx, double cy, double r, double a, double vx)
    {
        // 一簇墨晕由三片椭圆叠成，避免出现规整的椭圆轮廓
        washes.Add(new Wash { x = cx, y = cy, r = r, sq = 0.55, rot = -0.30, a = a, vx = vx });
        washes.Add(new Wash { x = cx + r * 0.36, y = cy + r * 0.18, r = r * 0.72, sq = 0.60, rot = 0.35, a = a * 0.85, vx = vx });
        washes.Add(new Wash { x = cx - r * 0.32, y = cy - r * 0.22, r = r * 0.58, sq = 0.50, rot = 0.10, a = a * 0.75, vx = vx });
        washes.Add(new Wash { x = cx + r * 0.05, y = cy - r * 0.40, r = r * 0.42, sq = 0.45, rot = -0.5, a = a * 0.6, vx = vx });
    }

    void initWashes()
    {
        washes = new List<Wash>();
        double s = Math.Min(W, H);
        addWash(W * 0.16, H * 0.30, s * 0.46, 0.050, 6);
        addWash(W * 0.84, H * 0.64, s * 0.40, 0.042, -5);
        addWash(W * 0.58, H * 0.14, s * 0.28, 0.032, 3);
        addWash(W * 0.28, H * 0.90, s * 0.34, 0.036, 4);
    }

    public void updateMenuBg(double dt)
    {
        if (washes == null) initWashes();
        double pad = Math.Min(W, H) * 0.6;
        double span = W + pad;
        foreach (var w in washes)
        {
            w.x += w.vx * dt;
            if (w.x > span) w.x = -pad;
            if (w.x < -pad) w.x = span;
        }
    }

    public void drawMenuBg()
    {
        if (washes == null) initWashes();
        ctx.fillStyle = INK;
        for (int wi = 0; wi < washes.Count; wi++)
        {
            Wash w = washes[wi];
            ctx.globalAlpha = (float)w.a;
            // 边缘带起伏的墨团，而不是规整椭圆
            const int n = 40;
            ctx.BeginPath();
            for (int i = 0; i <= n; i++)
            {
                double a = i / (double)n * Math.PI * 2;
                double wob = 1 + 0.16 * Math.Sin(a * 3 + w.rot * 5) + 0.10 * Math.Sin(a * 5 - w.rot * 3) + 0.05 * Math.Sin(a * 7 + wi);
                double px = w.x + Math.Cos(a) * w.r * wob;
                double py = w.y + Math.Sin(a) * w.r * w.sq * wob;
                if (i == 0) ctx.MoveTo((float)px, (float)py); else ctx.LineTo((float)px, (float)py);
            }
            ctx.ClosePath();
            ctx.Fill();
        }
        ctx.globalAlpha = 1f;
    }

    // 首页动画状态推进（由 update() 在 menu 模式调用）
    public void updateMenuAnim(double dt)
    {
        menuT += dt;
        updateMenuBg(dt);
        MenuBtns b = menuBtns();
        // 与 drawMenu 的绘制顺序一致：无存档时跳过「续档」，索引才不会错位
        var rs = new List<RectD>();
        if (b.cont != null) rs.Add(b.cont);
        rs.Add(b.start); rs.Add(b.exp); rs.Add(b.imp); rs.Add(b.log); rs.Add(b.set);
        for (int i = 0; i < rs.Count; i++)
        {
            bool hov = !touchMode && mouse.x >= rs[i].x && mouse.x <= rs[i].x + rs[i].w && mouse.y >= rs[i].y && mouse.y <= rs[i].y + rs[i].h;
            double target = hov ? 1 : 0;
            btnHov[i] += (target - btnHov[i]) * (1 - Math.Exp(-dt * 18));
            if (hov && mouse.down) btnPress[i] = 1;
            btnPress[i] = Math.Max(0, btnPress[i] - dt / 0.35);
        }
    }

    // 页面切换的墨渍转场：覆盖 → 揭开
    public void drawTrans()
    {
        if (transT < 0) return;
        double u = transT / TRANS_DUR;
        if (u >= 1) return;
        double cx = transX, cy = transY;
        double maxR = Hypot(Math.Max(cx, W - cx), Math.Max(cy, H - cy)) + 48;
        double p = u < 0.5 ? InkDesign.OutExpo(u / 0.5) : 1 - InkDesign.InOutCubic((u - 0.5) / 0.5);
        double r = maxR * p;
        if (r <= 0.5) return;
        ctx.fillStyle = PAPER;
        ctx.globalAlpha = 1f;
        ctx.BeginPath();
        ctx.Arc((float)cx, (float)cy, (float)r, 0f, 7f);
        ctx.Fill();
        ctx.strokeStyle = INK;
        ctx.lineWidth = 3f;
        ctx.globalAlpha = 0.45f;
        sCircle(cx, cy, r, 3.2, 7);
        ctx.globalAlpha = 1f;
    }

    public MenuBtns menuBtns()
    {
        bool wide = W >= 880;
        var b = new MenuBtns { wide = wide };
        if (wide)
        {
            // 宽屏：按钮排成一行居中，主按钮更宽
            double h = 56, gap = 12;
            double[] ww = saveInfo != null
                ? new[] { 236.0, 200.0, 128.0, 128.0, 150.0, 118.0 }
                : new[] { 200.0, 128.0, 128.0, 150.0, 118.0 };
            double total = 0;
            foreach (var w in ww) total += w;
            total += gap * (ww.Length - 1);
            double avail = W - 2 * M;
            double sc = total > avail ? avail / total : 1;
            total *= sc;
            double x = (W - total) / 2;
            double y = H - M - h - 44;
            var items = new List<RectD>();
            for (int i = 0; i < ww.Length; i++)
            {
                items.Add(new RectD { x = x, y = y, w = ww[i] * sc, h = h });
                x += (ww[i] + gap) * sc;
            }
            int k = 0;
            if (saveInfo != null) b.cont = items[k++];
            b.start = items[k++];
            b.exp = items[k++];
            b.imp = items[k++];
            b.log = items[k++];
            b.set = items[k++];
            b.bottom = y + h;
            return b;
        }
        // 窄屏：竖排（保持原布局）
        double w2 = Math.Min(400, W - 52);
        double x2 = W / 2 - w2 / 2;
        int rows = saveInfo != null ? 5 : 4;
        double rowH = Math.Min(54, Math.Max(36, (H * 0.44) / rows - 9));
        double gap2 = rowH * 0.22;
        double total2 = rows * rowH + (rows - 1) * gap2;
        double y2 = H - M - total2 - 22;
        if (saveInfo != null) { b.cont = new RectD { x = x2, y = y2, w = w2, h = rowH }; y2 += rowH + gap2; }
        b.start = new RectD { x = x2, y = y2, w = w2, h = rowH }; y2 += rowH + gap2;
        double hw = (w2 - 10) / 2;
        b.exp = new RectD { x = x2, y = y2, w = hw, h = rowH };
        b.imp = new RectD { x = x2 + hw + 10, y = y2, w = hw, h = rowH }; y2 += rowH + gap2;
        b.log = new RectD { x = x2, y = y2, w = w2, h = rowH }; y2 += rowH + gap2;
        b.set = new RectD { x = x2, y = y2, w = w2, h = rowH };
        b.bottom = y2 + rowH;
        return b;
    }

    public void drawMenu()
    {
        MenuBtns b = menuBtns();
        bool wide = b.wide;
        double t = menuT;

        // —— 题名 ——
        double tx = wide ? M + 56 : W / 2;
        double ty = wide ? H * 0.42 : H * 0.25;
        double fs = Math.Min(wide ? 170 : 112, wide ? W * 0.12 : W * 0.32);
        double aTitle = InkDesign.OutExpo(InkDesign.Staged(t, 0.05, 0.5));
        double sc = 0.94 + 0.06 * InkDesign.OutExpo(InkDesign.Staged(t, 0.05, 0.7));

        ctx.textAlign = wide ? 0 : 1;
        ctx.fillStyle = INK; ctx.strokeStyle = INK;
        font(fs * sc, 700);
        ctx.globalAlpha = (float)(0.16 * aTitle);
        ctx.FillText("墨 界", (float)(tx + 8 * sc), (float)(ty + 7 * sc));
        ctx.globalAlpha = (float)aTitle;
        ctx.FillText("墨 界", (float)tx, (float)ty);
        double twd = ctx.MeasureText("墨 界");

        // 题名下墨线：自左向右写出，笔头带一点浓墨
        double uLine = InkDesign.OutExpo(InkDesign.Staged(t, 0.38, 0.55));
        if (uLine > 0)
        {
            double x0 = wide ? tx : W / 2 - twd / 2;
            ctx.lineWidth = 3.4f;
            ctx.Save();
            ctx.BeginPath();
            ctx.Rect((float)(x0 - 6), (float)(ty + 18), (float)(twd + 12), 16f);
            ctx.Clip();
            sLine(x0, ty + 26, x0 + twd * 0.98, ty + 26, 3.4, 2);
            ctx.Restore();
            if (uLine < 1)
            {
                ctx.globalAlpha = (float)(0.9 * aTitle * (1 - uLine));
                fillCircle(x0 + twd * 0.98 * uLine, ty + 26, 4.5);
                ctx.globalAlpha = (float)aTitle;
            }
        }

        double aSub = InkDesign.OutExpo(InkDesign.Staged(t, 0.5, 0.45));
        font(Math.Min(15, W / 34));
        ctx.globalAlpha = (float)(0.62 * aSub);
        ctx.FillText("v1.0.0（2027）", (float)tx, (float)(ty + 56));
        font(Math.Min(21, W / 23), 700);
        ctx.globalAlpha = (float)(0.82 * aSub);
        ctx.FillText("INKBOUND · 墨 潮 篇", (float)tx, (float)(ty + 88));
        ctx.globalAlpha = 1f;

        // —— 印章 ——
        double aSeal = InkDesign.OutExpo(InkDesign.Staged(t, 0.75, 0.4));
        if (aSeal > 0)
        {
            ctx.globalAlpha = (float)aSeal;
            drawSeal(W - M - 34, M + 40, 54);
            ctx.globalAlpha = 1f;
        }

        // —— 按钮 ——
        ctx.textAlign = 1;
        int idx = 0;
        Action<RectD, string, double, bool> drawB = (r, txt, alpha, strong) =>
        {
            if (r == null) return;
            int i = idx++;
            double h = btnHov[i], pr = btnPress[i];
            double aIn = InkDesign.OutExpo(InkDesign.Staged(t, 0.55 + i * 0.06, 0.45));
            if (aIn <= 0) return;
            double dy = (1 - aIn) * 16 - h * 3.0;   // 入场下落 + 悬停上提
            double y = r.y + dy;

            ctx.globalAlpha = (float)(alpha * aIn);
            if (h > 0.01) { ctx.fillStyle = inkA(0.14 * h); ctx.FillRect((float)r.x, (float)y, (float)r.w, (float)r.h); ctx.fillStyle = INK; }
            if (pr > 0.01) { ctx.fillStyle = inkA(0.20 * pr); ctx.FillRect((float)(r.x + 3), (float)(y + 3), (float)(r.w - 6), (float)(r.h - 6)); ctx.fillStyle = INK; }

            ctx.lineWidth = (float)((strong ? 2.6 : 1.6) + h * 1.2);
            sRect(r.x, y, r.w, r.h, 2, r.y * 0.07);
            if (h > 0.01)
            {
                // 悬停：再描一遍，叠出草稿般的重笔
                ctx.globalAlpha = (float)(alpha * aIn * 0.6 * h);
                ctx.lineWidth = 1.8f;
                sRect(r.x + 1.5, y - 1.2, r.w - 0.6, r.h - 0.8, 2.4, r.y * 0.07 + 31);
                // 左侧落一笔浓墨，提示"此刻被选中"
                ctx.globalAlpha = (float)(alpha * aIn * h);
                ctx.lineWidth = 3.2f;
                sLine(r.x - 10, y + r.h * 0.5 - 12, r.x - 10, y + r.h * 0.5 + 12, 1.6, 5);
            }

            ctx.globalAlpha = (float)(alpha * aIn);
            double fsz = Math.Min(strong ? 19 : 16, W / 24);
            font(fsz, 700);
            double mw = ctx.MeasureText(txt);
            if (mw > r.w - 26) { fsz *= (r.w - 26) / mw; font(fsz, 700); }
            ctx.FillText(txt, (float)(r.x + r.w / 2), (float)(y + r.h / 2 + 6));
            ctx.globalAlpha = 1f;
        };

        if (b.cont != null)
        {
            double sl = saveInfo.Get("lvl") != null ? OrNum(saveInfo.Get("lvl"), 1) : 1;
            double ss = saveInfo.Get("score") != null ? saveInfo.Get("score").NumOr(0) : 0;
            drawB(b.cont, (touchMode ? "" : "C · ") + "续档 · Lv " + Ns(sl) + " · " + Ns(ss), 0.95, true);
        }
        drawB(b.start, (touchMode ? "" : "Enter · ") + "新 战", 0.9, true);
        drawB(b.exp, "导出存档", saveInfo != null ? 0.75 : 0.3, false);
        drawB(b.imp, "导入存档", 0.75, false);
        drawB(b.log, "更 新 日 志", 0.85, false);
        drawB(b.set, "设 置", 0.8, false);

        if (menuMsgT > 0)
        {
            ctx.globalAlpha = (float)Math.Min(1, menuMsgT);
            font(Math.Min(14, W / 28), 700);
            ctx.FillText(menuMsg, (float)(b.set.x + b.set.w / 2), (float)(b.bottom + 22));
            ctx.globalAlpha = 1f;
        }
        if (best > 0)
        {
            ctx.textAlign = 0; font(14); ctx.globalAlpha = (float)(0.5 * InkDesign.OutExpo(InkDesign.Staged(t, 0.8, 0.4)));
            ctx.FillText("历史最佳 " + Ns(best) + (storeOK ? "" : " ·（此环境存档仅本次会话有效）"), (float)(M + 4), (float)(M + 22));
            ctx.globalAlpha = 1f;
        }
        ctx.lineWidth = 2f;
    }
}
