// HUD 原型（Stage 2）：信息层级、动效反馈、可读性。数据来源与命中区域不变。
using System;
using System.Collections.Generic;
using UnityEngine;

public partial class InkGame
{
    // ---------------- HUD 动效状态 ----------------
    double hudHpShow = 0, hudHpFlash = 0, hudHpShake = 0, hudHpPrev = -1;
    double hudScorePop = 0, hudLvlPop = 0, hudComboPop = 0, hudTierPop = 0;
    double hudPrevScore = -1, hudPrevLvl = -1, hudPrevCombo = 0, hudPrevTier = -1;
    double hudSkillT = 0, hudSkillPrev = -1;
    readonly double[] hudUltReady = new double[3];
    readonly double[] hudUltPrevCd = new double[3];

    public void updateHud(double dt)
    {
        hudHpShow += (P.hp - hudHpShow) * (1 - Math.Exp(-dt * 16));
        if (hudHpPrev >= 0 && P.hp < hudHpPrev - 0.5) { hudHpFlash = 1; hudHpShake = 1; }
        hudHpPrev = P.hp;
        if (hudPrevScore >= 0 && score != hudPrevScore) hudScorePop = 1;
        hudPrevScore = score;
        if (hudPrevLvl >= 0 && lvl != hudPrevLvl) hudLvlPop = 1;
        hudPrevLvl = lvl;
        if (combo >= 2 && combo != hudPrevCombo) hudComboPop = 1;
        hudPrevCombo = combo;
        double tier = curTier();
        if (hudPrevTier >= 0 && tier != hudPrevTier) hudTierPop = 1;
        hudPrevTier = tier;
        if (hudSkillPrev != skillPts) { hudSkillT = 0; hudSkillPrev = skillPts; }
        hudSkillT += dt;
        for (int i = 0; i < 3; i++)
        {
            if (hudUltPrevCd[i] > 0 && ultCd[i] <= 0) hudUltReady[i] = 1;
            hudUltPrevCd[i] = ultCd[i];
            hudUltReady[i] = Math.Max(0, hudUltReady[i] - dt * 2.0);
        }
        hudHpFlash = Math.Max(0, hudHpFlash - dt * 3.5);
        hudHpShake = Math.Max(0, hudHpShake - dt * 7);
        hudScorePop = Math.Max(0, hudScorePop - dt * 4);
        hudLvlPop = Math.Max(0, hudLvlPop - dt * 3.5);
        hudComboPop = Math.Max(0, hudComboPop - dt * 4);
        hudTierPop = Math.Max(0, hudTierPop - dt * 2.5);
    }

    public void drawHUD()
    {
        ctx.strokeStyle = INK; ctx.fillStyle = INK; ctx.textAlign = 0; ctx.textBaseline = 0;
        double bx = M + 14, by = M + 14, bw = Math.Min(180, W * 0.3), bh = 16;

        // ---- 血量 ----
        double hpF = Math.Max(0, hudHpShow / Math.Max(1, P.maxhp));
        double low = Math.Max(0, 1 - P.hp / Math.Max(1, P.maxhp) / 0.35);        // 低血程度
        double pulse = low > 0 ? (0.5 + 0.5 * Math.Sin(time * 6.5)) * low : 0;
        double sx = hudHpShake * 3.0 * Math.Sin(time * 91.0);
        double sy = hudHpShake * 3.0 * Math.Cos(time * 83.0);
        heartDrop(bx - 2 + sx, by + bh / 2 + sy, 6 + pulse * 1.4, true);
        ctx.lineWidth = 2f;
        sRect(bx + 12 + sx, by + sy, bw, bh, 1.5, 4);
        ctx.Save();
        ctx.BeginPath();
        ctx.Rect((float)(bx + 12 + sx), (float)(by + sy), (float)(bw * hpF), (float)bh);
        ctx.Clip();
        ctx.lineWidth = 1f; ctx.BeginPath();
        for (double i = 0; i < bw + 30; i += 4)
        {
            ctx.MoveTo((float)(bx + 12 + sx + i - 15), (float)(by + sy));
            ctx.LineTo((float)(bx + 12 + sx + i), (float)(by + sy + bh));
        }
        ctx.Stroke(); ctx.Restore();
        if (hudHpFlash > 0.01)
        {
            ctx.fillStyle = inkA(0.30 * hudHpFlash);
            ctx.FillRect((float)(bx + 12 + sx), (float)(by + sy), (float)(bw * hpF), (float)bh);
            ctx.fillStyle = INK;
        }
        if (pulse > 0.01)
        {
            ctx.globalAlpha = (float)(0.20 + 0.40 * pulse);
            ctx.lineWidth = 3.2f;
            sRect(bx + 12 + sx, by + sy, bw, bh, 1.5, 4);
            ctx.globalAlpha = 1f; ctx.lineWidth = 2f;
        }
        ctx.textAlign = 0;
        font(14 * (1 + hudHpFlash * 0.18), 700);
        ctx.FillText(Ns(Math.Max(0, P.hp)) + "/" + Ns(P.maxhp), (float)(bx + bw + 20), (float)(by + bh - 2));

        // ---- 等级 / 经验 ----
        double ey = by + bh + 10;
        font(13 * (1 + hudLvlPop * 0.30), 700);
        ctx.FillText("Lv " + Ns(lvl), (float)(bx - 2), (float)(ey + 8));
        ctx.lineWidth = 1.5f;
        sRect(bx + 34, ey, bw - 20, 7, 1, 8);
        ctx.FillRect((float)(bx + 34), (float)ey, (float)((bw - 20) * Math.Min(1, xp / xpNeed())), 7f);
        if (hudLvlPop > 0.01)
        {
            ctx.globalAlpha = (float)(0.55 * hudLvlPop);
            ctx.lineWidth = 3f;
            sRect(bx + 34, ey, bw - 20, 7, 1, 8);
            ctx.globalAlpha = 1f;
        }
        ctx.lineWidth = 2f;

        // ---- 墨 / 械 / 筑 ----
        font(13, 700); ctx.globalAlpha = 0.9f;
        ctx.FillText("墨 " + Ns(ink) + " · 械 " + WEAPONS[weapon].n + " · 筑 " + structures.Count +
            (blueprint != null ? (" · 图纸「" + BUILDS[blueprint.Value].n + "」") : ""), (float)(bx - 2), (float)(ey + 28));
        ctx.globalAlpha = 1f;
        if (combo >= 2)
        {
            font(Math.Min(22 + combo, 38) * (1 + hudComboPop * 0.35), 700);
            ctx.FillText("连击 ×" + Ns(combo), (float)(bx - 2), (float)(ey + 58));
        }

        // ---- 右上：得分 / 墨潮阶 ----
        double wf = narrowUI() ? 17 : 22;
        ctx.textAlign = 2;
        font(wf * (1 + hudScorePop * 0.14), 700);
        ctx.FillText("得分 " + Ns(score), (float)(W - M - 12), (float)(M + 24));
        font((narrowUI() ? 12 : 15) * (1 + hudTierPop * 0.25));
        ctx.FillText("墨潮 · 第 " + Ns(curTier() + 1) + " 阶", (float)(W - M - 12), (float)(M + 24 + wf));
        if (hudTierPop > 0.01)
        {
            ctx.globalAlpha = (float)(0.55 * hudTierPop);
            ctx.lineWidth = 2.6f;
            double x2 = W - M - 12, x1 = x2 - 120 * hudTierPop;
            sLine(x1, M + 24 + wf + 7, x2, M + 24 + wf + 7, 2.2, 9);
            ctx.globalAlpha = 1f; ctx.lineWidth = 2f;
        }

        // ---- Boss ----
        List<Enemy> bosses = bossList();
        double bbw = Math.Min(320, W * 0.42);
        for (int i = 0; i < bosses.Count; i++)
        {
            Enemy b = bosses[i];
            double bby = M + 18 + i * 30, bbx = W / 2 - bbw / 2;
            ctx.lineWidth = 2f; sRect(bbx, bby, bbw, 12, 1.5, i * 3);
            ctx.Save();
            ctx.BeginPath();
            ctx.Rect((float)bbx, (float)bby, (float)(bbw * Math.Max(0, b.hp / b.maxhp)), 12f);
            ctx.Clip();
            ctx.lineWidth = 1f; ctx.BeginPath();
            for (double k = 0; k < bbw + 26; k += 5)
            {
                ctx.MoveTo((float)(bbx + k - 13), (float)bby);
                ctx.LineTo((float)(bbx + k), (float)(bby + 12));
            }
            ctx.Stroke(); ctx.Restore();
            // 阶段刻度（50% / 25%）
            ctx.globalAlpha = 0.55f; ctx.lineWidth = 1.4f;
            sLine(bbx + bbw * 0.5, bby - 3, bbx + bbw * 0.5, bby + 15, 1, 3);
            sLine(bbx + bbw * 0.25, bby - 3, bbx + bbw * 0.25, bby + 15, 1, 5);
            ctx.globalAlpha = 1f;
            ctx.textAlign = 2; font(14, 700);
            ctx.FillText(BOSSNAME[b.type], (float)(bbx - 8), (float)(bby + 11));
            ctx.textAlign = 0;
            string tag = "";
            if (b.type == "shot") tag = b.sweeping ? "环射中" : (b.swWind > 0 ? "蓄环" : ("环射 " + Ns(Math.Ceiling(b.sw)) + "息"));
            if (b.type == "dragon") tag = b.st == "charge" ? "疾冲" : (b.st == "tele" ? "锁定" : "游走");
            bool rage = b.hp < b.maxhp * 0.5;
            if (rage) tag += (tag.Length > 0 ? " · " : "") + "狂暴";
            ctx.globalAlpha = (float)(rage ? 0.75 + 0.25 * Math.Sin(time * 9) : 0.85);
            font(12, 700);
            ctx.FillText(tag, (float)(bbx + bbw + 8), (float)(bby + 11));
            ctx.globalAlpha = 1f; ctx.lineWidth = 2f;
        }

        drawSkillPanel();
        roundBtn(pauseBtnPos(), "歇", touchMode ? "" : "Esc", 0.85);
        Btn d = dashBtnPos();
        roundBtn(d, "冲", touchMode ? "" : "空格", P.dashCd > 0 ? 0.35 : 0.9,
            P.dashCd > 0 ? (double?)(1 - P.dashCd / (1.5 * P.stats.dcd)) : null);
        roundBtn(zoomBtnPos(), camClose ? "远" : "近", touchMode ? "" : "C", 0.8);
        roundBtn(buildBtnPos(), "筑", touchMode ? "" : "B", tray == "build" ? 1 : 0.85);
        roundBtn(weapBtnPos(), "械", touchMode ? "" : "F", tray == "weapon" ? 1 : 0.85);
        if (blueprint != null) roundBtn(cancelBtnPos(), "弃", touchMode ? "" : "Esc", 0.8);
        drawTray();
        drawUltBtns();
        if (touchMode)
        {
            if (sticksMove != null)
            {
                ctx.globalAlpha = 0.35f;
                sCircle(sticksMove.sx, sticksMove.sy, 46, 2, 1);
                fillCircle(sticksMove.x, sticksMove.y, 16);
                ctx.globalAlpha = 1f;
            }
            if (sticksAim != null)
            {
                ctx.globalAlpha = 0.35f;
                sCircle(sticksAim.sx, sticksAim.sy, 46, 2, 2);
                fillCircle(sticksAim.x, sticksAim.y, 16);
                ctx.globalAlpha = 1f;
            }
        }
        ctx.textAlign = 0;
        if (bannerT > 0 && mode == "play" && bossIntroT < 0)
        {
            ctx.globalAlpha = (float)Math.Min(1, bannerT); ctx.textAlign = 1;
            font(Math.Min(48, W / 10), 700); ctx.FillText(bannerTxt, (float)(W / 2), (float)(H / 2 - 100));
            ctx.globalAlpha = 1f;
        }
        if (S.showFps)
        {
            ctx.textAlign = 1; ctx.textBaseline = 1; ctx.globalAlpha = 0.55f;
            font(12, 500);
            ctx.FillText("FPS " + fps.ToString("F0", System.Globalization.CultureInfo.InvariantCulture) + " · " +
                msAvg.ToString("F1", System.Globalization.CultureInfo.InvariantCulture) + "ms · 低 " +
                fpsLow.ToString("F0", System.Globalization.CultureInfo.InvariantCulture) + " · 敌 " + enemies.Count + "/" + Ns(MAX_NORMAL) +
                "+" + Ns(bossAlive()) + "/" + Ns(MAX_BOSS) + " · 墨气 " + motes.Count, (float)(W / 2), (float)(H - 6));
            ctx.globalAlpha = 1f; ctx.textBaseline = 0;
        }
    }
}
