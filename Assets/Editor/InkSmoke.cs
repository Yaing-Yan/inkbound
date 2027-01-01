// 无头冒烟：不开窗口，用一个自动打怪的 bot 把菜单 / 战斗 / 升级 / 建造 / BOSS / 结算 / 暂停 /
// 设置 / 更新日志 / 存档导入导出全部驱动一遍，用来抓转译代码里的运行时异常。
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class InkSmoke
{
    static void Log(string s) { Debug.Log("[SMOKE] " + s); }

    static string StructKinds(InkGame g)
    {
        var set = new HashSet<string>();
        foreach (var s in g.structures) set.Add(s.type);
        var l = new List<string>(set);
        l.Sort();
        return string.Join(",", l);
    }

    public static void Run()
    {
        int errors = 0;
        try
        {
            // 触发 InkBoot 的静态构造，避免只在运行时才暴露的类型初始化错误。
            System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(InkBoot).TypeHandle);
            Log("InkBoot static init ok");

            // 探测 Unity 字形信息的方向约定（vert 的 y 是从基线向上还是向下）。
            Font pf = Resources.Load<Font>("Fonts/InkFontRegular");
            if (pf != null)
            {
                pf.RequestCharactersInTexture("墨Ag", 16, FontStyle.Normal);
                foreach (char ch in new[] { '墨', 'A', 'g' })
                {
                    CharacterInfo ci;
                    if (pf.GetCharacterInfo(ch, out ci, 16, FontStyle.Normal))
                        Log("char '" + ch + "' vert=(" + ci.vert.xMin + "," + ci.vert.yMin + "," + ci.vert.width + "," + ci.vert.height +
                            ") advance=" + ci.advance + " glyph=" + ci.glyphWidth + "x" + ci.glyphHeight +
                            " bearing=" + ci.bearing +
                            " uvBL=" + ci.uvBottomLeft + " uvTL=" + ci.uvTopLeft);
                    else Log("char '" + ch + "' no info");
                }
            }

            var game = new InkGame();
            var cv = new InkCanvas();
            game.ctx = cv;
            cv.fonts.fonts[0] = Resources.Load<Font>("Fonts/InkFontRegular");
            cv.fonts.fonts[1] = Resources.Load<Font>("Fonts/InkFontMedium");
            cv.devH = 720;
            game.touchMode = false;
            game.Startup(1280, 720);
            game.skipSplash();
            Log("startup ok, fonts=" + (cv.fonts.fonts[0] != null) + "/" + (cv.fonts.fonts[1] != null));

            int maxVerts = 0, maxOps = 0, frames = 0, deaths = 0, lvlMax = 1, skills = 0, builds = 0, ults = 0;
            var kinds = new HashSet<string>();
            var bulletsKinds = new HashSet<string>();

            Action<int> step = n =>
            {
                for (int i = 0; i < n; i++)
                {
                    cv.BeginFrame();
                    game.Frame(1.0 / 60.0);
                    cv.Flush();
                    if (cv.verts.Count > maxVerts) maxVerts = cv.verts.Count;
                    if (cv.ops.Count > maxOps) maxOps = cv.ops.Count;
                    frames++;
                }
            };

            string[] moveKeys = { "KeyA", "KeyD", "KeyW", "KeyS" };

            Action<int> bot = n =>
            {
                for (int i = 0; i < n; i++)
                {
                    if (game.mode == "over")
                    {
                        deaths++;
                        if (deaths % 2 == 0) game.revive(); else game.newGame();
                        continue;
                    }
                    if (game.mode != "play") { game.mode = "play"; continue; }

                    Enemy near = null;
                    double bd = 1e18;
                    foreach (var e in game.enemies)
                    {
                        kinds.Add(e.type);
                        double d = InkGame.Hypot(e.x - game.P.x, e.y - game.P.y);
                        if (d < bd) { bd = d; near = e; }
                    }
                    if (near != null) { game.wm.x = near.x; game.wm.y = near.y; }
                    else { game.wm.x = game.P.x + 120; game.wm.y = game.P.y; }
                    game.mouse.down = true;

                    if (i % 90 == 0)
                    {
                        foreach (var k in moveKeys) game.OnKeyUp(k);
                        game.OnKeyDown(moveKeys[(i / 90) % 4]);
                    }
                    if (i % 240 == 0) { game.castUlt(i % 3); ults++; }
                    if (i % 400 == 0) { game.cycleWeapon(1); }
                    if (i % 600 == 0) { game.tryDash(); }
                    if (game.skillPts > 0 && game.cardChoices != null && game.cardChoices.Count > 0)
                    {
                        game.pickSkill(0); skills++;
                    }
                    if (i % 300 == 0)
                    {
                        game.ink = 9999;
                        game.selectBlueprint((i / 300) % 11);
                        game.placeBuildAt(game.P.x + 90, game.P.y + 40);
                        builds++;
                    }
                    if (game.lvl > lvlMax) lvlMax = (int)game.lvl;
                    foreach (var b in game.bullets) bulletsKinds.Add(b.kind);

                    cv.BeginFrame();
                    game.Frame(1.0 / 60.0);
                    cv.Flush();
                    if (cv.verts.Count > maxVerts) maxVerts = cv.verts.Count;
                    if (cv.ops.Count > maxOps) maxOps = cv.ops.Count;
                    frames++;
                }
            };

            step(30);
            Log("menu frames ok");

            game.openSettings("menu"); step(10);
            for (int i = 0; i < game.SETROWS.Count; i++) game.SETROWS[i].tap();
            game.saveSettings(); step(5);
            Log("settings ok, rows=" + game.SETROWS.Count);
            game.mode = "log"; game.view.y = 0; step(10);
            game.OnWheel(400); step(5);
            Log("log ok, viewMax=" + game.view.max);
            game.mode = "menu"; step(5);

            game.newGame();
            step(60);
            game.saveGame(false);
            game.exportSave();
            game.importSave();
            Log("export/import ok, msg=" + game.menuMsg);

            // 结算界面：把无敌帧清掉再打死
            game.mode = "pause"; step(10);
            game.openSettings("pause"); step(10);
            game.mode = "play";
            game.P.inv = 0; game.P.dashT = 0; game.wardT = 0;
            game.hurtPlayer(9999, game.P.x + 10, game.P.y);
            step(20);
            Log("over? mode=" + game.mode);
            game.revive(); step(20);
            Log("revive ok, mode=" + game.mode + " hp=" + game.P.hp);

            game.mode = "menu"; game.saveInfo = game.loadSaveData(); game.mlife = new List<MLife>();
            step(20);

            // 自动打怪：让刷怪 / 各类敌人 / BOSS / 掉落 / 升级 / 建造都跑起来
            bot(60 * 240);
            Log("bot run ok, score=" + game.score + " lvl=" + game.lvl + " lvlMax=" + lvlMax + " deaths=" + deaths +
                " skills=" + skills + " builds=" + builds + " ults=" + ults +
                " enemies=" + game.enemies.Count + " decals=" + game.decals.Count + " structures=" + game.structures.Count);
            Log("enemy kinds=" + string.Join(",", kinds));
            Log("bullet kinds=" + string.Join(",", bulletsKinds));

            // 后期覆盖：把等级与分数拉高，让 BOSS / 龙 / 分裂体 / 蠕虫等后期敌人类型也跑到。
            game.lvl = 60; game.score = 600000; game.nextBoss = 0;
            bot(60 * 300);
            Log("late run ok, score=" + game.score + " lvl=" + game.lvl + " deaths=" + deaths +
                " enemies=" + game.enemies.Count + " structures=" + game.structures.Count);
            Log("enemy kinds=" + string.Join(",", kinds));
            Log("bullet kinds=" + string.Join(",", bulletsKinds));
            Log("structure kinds=" + string.Join(",", StructKinds(game)));

            // 触屏路径
            game.touchMode = true;
            if (game.mode != "play") game.newGame();
            step(30);
            game.OnTouchStart(1, 200, 400); step(10);
            game.OnTouchMove(1, 260, 430); step(10);
            game.OnTouchStart(2, 900, 400); step(10);
            game.OnTouchMove(2, 960, 430); step(30);
            game.OnTouchEnd(1, 260, 430); game.OnTouchEnd(2, 960, 430); step(10);
            Log("touch ok");

            Log("frames=" + frames + " maxVerts=" + maxVerts + " maxOps=" + maxOps);

            // 清掉测试写入的存档与设置，避免污染使用者的真实数据。
            try
            {
                PlayerPrefs.DeleteKey(InkGame.SKEY);
                PlayerPrefs.DeleteKey(InkGame.BKEY);
                PlayerPrefs.DeleteKey(InkGame.SETKEY);
                PlayerPrefs.Save();
                if (System.IO.File.Exists(game.ExportPath())) System.IO.File.Delete(game.ExportPath());
                Log("cleanup ok");
            }
            catch (Exception ce) { Log("cleanup failed: " + ce.Message); }
        }
        catch (Exception e)
        {
            errors++;
            Debug.LogError("[SMOKE] EXCEPTION: " + e);
        }
        Log("errors=" + errors);
        if (errors > 0) EditorApplication.Exit(1);
    }
}
#endif
