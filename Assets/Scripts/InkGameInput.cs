// 输入处理：点击命中、键盘、鼠标、触屏。
using System;
using System.Collections.Generic;
using UnityEngine;

public partial class InkGame
{
    public bool inRect(double x, double y, RectD r)
    {
        return r != null && x >= r.x && x <= r.x + r.w && y >= r.y && y <= r.y + r.h;
    }

    public bool inCircle(double x, double y, Btn b, double pad = 8)
    {
        return Hypot(x - b.x, y - b.y) < b.r + pad;
    }

    public void openSettings(string from) { settingsFrom = from; mode = "settings"; view.y = 0; }

    public void selectBlueprint(int i)
    {
        if (lvl < BUILDS[i].unlock)
        {
            floats.Add(new FloatTxt { scr = true, x = W / 2, y = H * 0.66, txt = "需 Lv " + Ns(BUILDS[i].unlock) + " 解锁", life = 1 });
            return;
        }
        blueprint = (blueprint != null && blueprint.Value == i) ? (int?)null : i;
    }

    public void selectWeapon(int i)
    {
        if (!weaponOK(i))
        {
            floats.Add(new FloatTxt { scr = true, x = W / 2, y = H * 0.66, txt = "需 Lv " + Ns(WEAPONS[i].unlock) + " 解锁", life = 1 });
            return;
        }
        weapon = i; tray = null;
        floats.Add(new FloatTxt { scr = true, x = W / 2, y = H * 0.62, txt = "执械 · " + WEAPONS[i].n, life = 1 });
    }

    public bool handleTap(double x, double y)
    {
        if (inkBusy || panBusy) return true;   // 转场期间吞掉所有输入
        if (mode == "menu")
        {
            MenuBtns b = menuBtns();
            if (b.cont != null && inRect(x, y, b.cont)) { startInkTransition(x, y, "loadGame"); return true; }
            if (inRect(x, y, b.start)) { startInkTransition(x, y, "newGame"); return true; }
            if (inRect(x, y, b.exp)) { exportSave(); return true; }
            if (inRect(x, y, b.imp)) { importSave(); return true; }
            if (inRect(x, y, b.log)) { mode = "log"; view.y = 0; return true; }
            if (inRect(x, y, b.set)) { openSettings("menu"); return true; }
            return true;
        }
        if (mode == "log")
        {
            if (inRect(x, y, setBackBtn())) mode = "menu";
            return true;
        }
        if (mode == "settings")
        {
            if (inRect(x, y, setBackBtn())) { saveSettings(); mode = settingsFrom == "pause" ? "pause" : "menu"; return true; }
            for (int i = 0; i < SETROWS.Count; i++)
            {
                RectD r = setRowRect(i);
                if (inRect(x, y, r)) { SETROWS[i].tap(); saveSettings(); return true; }
            }
            return true;
        }
        if (mode == "over")
        {
            OverBtns b = overBtns();
            if (inRect(x, y, b.cont)) revive();
            else if (inRect(x, y, b.restart)) newGame();
            else if (inRect(x, y, b.menu)) { mode = "menu"; saveInfo = loadSaveData(); mlife = new List<MLife>(); }
            return true;
        }
        if (mode == "pause")
        {
            PauseBtns b = pauseBtns();
            if (inRect(x, y, b.resume)) mode = "play";
            else if (inRect(x, y, b.set)) openSettings("pause");
            else if (inRect(x, y, b.save)) { saveGame(true); bannerT = 1; bannerTxt = "已 存 档"; }
            else if (inRect(x, y, b.menu)) { saveGame(false); mode = "menu"; saveInfo = loadSaveData(); mlife = new List<MLife>(); }
            return true;
        }
        // mode === 'play' —— 托盘优先
        if (tray != null)
        {
            foreach (var it in trayItems())
            {
                if (inCircle(x, y, it, 4))
                {
                    if (tray == "weapon") selectWeapon((int)it.w); else selectBlueprint((int)it.w);
                    return true;
                }
            }
        }
        int sk = skillCardAt(x, y);
        if (sk >= 0) { pickSkill(sk); return true; }
        if (inCircle(x, y, pauseBtnPos())) { mode = "pause"; return true; }
        for (int i = 0; i < 3; i++) if (inCircle(x, y, ultBtnPos(i))) { castUlt(i); return true; }
        if (inCircle(x, y, dashBtnPos())) { tryDash(); return true; }
        if (inCircle(x, y, zoomBtnPos())) { camClose = !camClose; return true; }
        if (inCircle(x, y, buildBtnPos())) { tray = tray == "build" ? null : "build"; return true; }
        if (inCircle(x, y, weapBtnPos())) { tray = tray == "weapon" ? null : "weapon"; return true; }
        if (blueprint != null && inCircle(x, y, cancelBtnPos())) { blueprint = null; return true; }
        if (blueprint != null)
        {
            Vec w = toWorld(x, y);
            mouse.x = x; mouse.y = y; wm.x = w.x; wm.y = w.y;
            placeBuildAt(w.x, w.y);
            return true;
        }
        return false;
    }

    public void OnKeyUp(string code) { keys[code] = false; }

    public void OnKeyDown(string code)
    {
        if (!splashDone) { splashDone = true; return; }
        if (inkBusy || panBusy) return;
        keys[code] = true;
        if (code == "Space" || code == "ShiftLeft" || code == "ShiftRight")
        {
            if (mode == "menu") { startInkTransition(W / 2, H / 2, saveInfo != null ? "loadGame" : "newGame"); }
            else tryDash();
        }
        if (code == "Enter" && mode == "menu") startInkTransition(W / 2, H / 2, "newGame");
        if (code == "KeyC")
        {
            if (mode == "menu" && saveInfo != null) startInkTransition(W / 2, H / 2, "loadGame");
            else if (mode == "over") revive();
            else if (mode == "play") camClose = !camClose;
        }
        if (code == "KeyR" && mode == "over") newGame();
        if (code == "Escape")
        {
            if (mode == "settings") { saveSettings(); mode = settingsFrom == "pause" ? "pause" : "menu"; }
            else if (mode == "log") mode = "menu";
            else if (mode == "play")
            {
                if (tray != null) tray = null;
                else if (blueprint != null) blueprint = null;
                else mode = "pause";
            }
            else if (mode == "pause") mode = "play";
        }
        if (mode == "play")
        {
            if (code == "KeyE") placeBuildAt(wm.x, wm.y);
            if (code == "KeyP") saveGame(true);
            if (code == "KeyB") tray = tray == "build" ? null : "build";
            if (code == "KeyG") tray = tray == "weapon" ? null : "weapon";
            if (code == "KeyF") cycleWeapon(1);
            if (code == "KeyJ") castUlt(0);
            if (code == "KeyK") castUlt(1);
            if (code == "KeyL") castUlt(2);
            if (code == "KeyZ") pickSkill(0);
            if (code == "KeyX") pickSkill(1);
            if (code == "KeyV") pickSkill(2);
            string[] digits = { "Digit1", "Digit2", "Digit3", "Digit4", "Digit5", "Digit6", "Digit7", "Digit8", "Digit9", "Digit0", "Minus" };
            int di = Array.IndexOf(digits, code);
            if (di >= 0 && di < BUILDS.Length) selectBlueprint(di);
        }
    }

    public void OnWheel(double deltaY)
    {
        if (mode == "log" || mode == "settings")
            view.y = Math.Max(0, Math.Min(view.max, view.y + deltaY));
        else if (mode == "play") cycleWeapon(deltaY > 0 ? 1 : -1);
    }

    public void OnMouseMove(double x, double y, bool moved)
    {
        mouse.x = x; mouse.y = y;
        if (view.drag != null && (mode == "log" || mode == "settings") && moved)
        {
            view.y = Math.Max(0, Math.Min(view.max, view.drag.y0 + (view.drag.py - y)));
            view.moved += Math.Abs(y - view.drag.py);
            view.drag.py = y;
        }
    }

    public void OnMouseDown(int button, double x, double y)
    {
        if (!splashDone) { splashDone = true; return; }
        if (inkBusy || panBusy) return;
        touchMode = false;
        mouse.x = x; mouse.y = y;
        Vec w = toWorld(mouse.x, mouse.y);
        wm.x = w.x; wm.y = w.y;
        if (mode == "log" || mode == "settings")
        {
            view.drag = new Drag { y0 = view.y, py = y, sy = y };
            view.moved = 0;
            return;
        }
        if (button == 2)
        {
            if (mode == "play" && blueprint != null) placeBuildAt(wm.x, wm.y);
            return;
        }
        if (handleTap(mouse.x, mouse.y)) return;
        mouse.down = true;
    }

    public void OnMouseUp(int button, double x, double y)
    {
        if (view.drag != null && !view.drag.hasId)
        {
            view.drag = null;
            if (view.moved < 8) handleTap(mouse.x, mouse.y);
            return;
        }
        if (button == 0) mouse.down = false;
    }

    public void OnTouchStart(int id, double x, double y)
    {
        if (!splashDone) { splashDone = true; return; }
        if (inkBusy || panBusy) return;
        touchMode = true;
        if (mode == "log" || mode == "settings")
        {
            if (view.drag == null) { view.drag = new Drag { id = id, hasId = true, y0 = view.y, py = y, sy = y }; view.moved = 0; }
            return;
        }
        if (handleTap(x, y)) return;
        bool leftIsMove = !S.lefty;
        if (((x < W / 2) == leftIsMove) && sticksMove == null)
            sticksMove = new Stick { id = id, sx = x, sy = y, x = x, y = y };
        else if (sticksAim == null)
            sticksAim = new Stick { id = id, sx = x, sy = y, x = x, y = y };
    }

    public void OnTouchMove(int id, double x, double y)
    {
        if (view.drag != null && view.drag.hasId && view.drag.id == id)
        {
            view.y = Math.Max(0, Math.Min(view.max, view.drag.y0 + (view.drag.sy - y)));
            view.moved = Math.Max(view.moved, Math.Abs(y - view.drag.sy));
            return;
        }
        foreach (var s in new[] { sticksMove, sticksAim })
        {
            if (s != null && s.id == id)
            {
                s.x = x; s.y = y;
                double dx = s.x - s.sx, dy = s.y - s.sy, d = Hypot(dx, dy);
                if (d > 52) { s.x = s.sx + dx / d * 52; s.y = s.sy + dy / d * 52; }
            }
        }
    }

    public void OnTouchEnd(int id, double x, double y)
    {
        if (view.drag != null && view.drag.hasId && view.drag.id == id)
        {
            if (view.moved < 10) handleTap(x, y);
            view.drag = null;
            return;
        }
        if (sticksMove != null && sticksMove.id == id) sticksMove = null;
        if (sticksAim != null && sticksAim.id == id) sticksAim = null;
    }

    public void OnBlur()
    {
        var ks = new List<string>(keys.Keys);
        foreach (var k in ks) keys[k] = false;
        mouse.down = false;
        if (mode == "play") mode = "pause";
    }

    // ---------------- 启动 ----------------
    public void Startup(double w, double h)
    {
        THEMES_light = new Theme
        {
            ink = Hex("#181512"), paper = Hex("#f7f3e8"),
            g = new Color(70 / 255f, 58 / 255f, 42 / 255f, 0.05f),
            d = new Color(70 / 255f, 58 / 255f, 42 / 255f, 0.07f)
        };
        THEMES_dark = new Theme
        {
            ink = Hex("#ded8c6"), paper = Hex("#15171c"),
            g = new Color(222 / 255f, 216 / 255f, 198 / 255f, 0.05f),
            d = new Color(222 / 255f, 216 / 255f, 198 / 255f, 0.055f)
        };
        InitUpgrades();
        InitSetRows();
        loadSettings();
        screenW = w; screenH = h;
        resize(w, h);
        applyTheme();
        best = loadBest();
        saveInfo = loadSaveData();
        resetPlayer();
        genScenery();
        initMenuLife();
        transMode = mode;
        mouse.x = w / 2; mouse.y = h / 2;
    }

    // ---------------- 主循环（对应网页版 loop） ----------------
    bool firstFrame = true;

    public void Frame(double raw)
    {
        if (firstFrame) { firstFrame = false; return; }
        if (raw > 0)
        {
            fAcc += raw; fCnt++;
            msAvg = msAvg * 0.9 + raw * 1000 * 0.1;
            if (fAcc >= 0.5) { fps = fCnt / fAcc; fAcc = 0; fCnt = 0; }
            worstT += raw; worstWin.Add(raw);
            if (worstT > 3)
            {
                double s = 0;
                while (worstWin.Count > 0 && s < raw) { s += worstWin[0]; worstWin.RemoveAt(0); }
                worstT -= s;
            }
            double mx = 0;
            foreach (var v in worstWin) if (v > mx) mx = v;
            fpsLow = mx > 0 ? 1 / mx : 0;
        }
        rdtG = raw;
        // 开屏：两屏依次播完（或任意点击跳过）后才进入游戏。
        if (!splashDone)
        {
            splashT += raw > 0 ? raw : 0.016;
            if (splashT >= SPLASH_STAGE * 2) splashDone = true;
            render();
            return;
        }
        double rdt = Math.Min(0.033, raw > 0 ? raw : 0.016);
        double dt = rdt;
        if (hitstop > 0) { hitstop -= rdt; dt *= 0.12; }
        shakeMag *= Math.Pow(0.0005, rdt);
        update(dt);
        updateInkTransition(dt);
        if (panT >= 0)
        {
            panT += raw > 0 ? raw : 0.016;
            if (panT > PAN_DUR) panT = -1;
        }
        if (mode != transMode)
        {
            string prev = transMode;
            transMode = mode;
            transT = -1;
            if (mode == "menu") menuT = 0;
            // 非墨迹转场：页面间用镜头平移
            if (!inkBusy) startPan(prev, mode);
        }
        render();
    }
}