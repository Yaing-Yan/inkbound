// 主更新循环 update(dt) —— 与网页版逐句对应。
using System;
using System.Collections.Generic;
using UnityEngine;

public partial class InkGame
{
    bool K(string code)
    {
        bool v;
        return keys.TryGetValue(code, out v) && v;
    }

    double drumNear(List<Structure> drums, double x, double y)
    {
        foreach (var d in drums) if (Hypot(d.x - x, d.y - y) < 180) return 1.35;
        return 1;
    }

    public void update(double dt)
    {
        time += dt; boil = S.boil != 0 ? Math.Floor(time * S.boil) : 0;
        if (menuMsgT > 0) menuMsgT -= dt;
        for (int i = parts.Count - 1; i >= 0; i--)
        {
            Part p = parts[i];
            p.life -= dt;
            p.x += p.vx * dt; p.y += p.vy * dt;
            p.vx *= Math.Pow(0.005, dt); p.vy *= Math.Pow(0.005, dt);
            if (p.life <= 0) parts.RemoveAt(i);
        }
        for (int i = floats.Count - 1; i >= 0; i--)
        {
            FloatTxt f = floats[i];
            f.life -= dt; f.y -= 30 * dt;
            if (f.life <= 0) floats.RemoveAt(i);
        }
        for (int i = decals.Count - 1; i >= 0; i--)
        {
            decals[i].a -= dt * 0.015;
            if (decals[i].a <= 0.03) decals.RemoveAt(i);
        }
        for (int i = fxRings.Count - 1; i >= 0; i--)
        {
            FxRing r = fxRings[i];
            r.t += dt;
            double u = Math.Min(1, r.t / r.life);
            r.r = r.r0 + (r.r1 - r.r0) * (1 - Math.Pow(1 - u, 2.6));
            if (u >= 1) fxRings.RemoveAt(i);
        }
        if (bannerT > 0) bannerT -= dt;
        if (mode == "menu") { updateMenuAnim(dt); updateMenuLife(dt); return; }
        if (mode != "play") return;
        updateHud(dt);
        updatePlayerFx(dt);
        updateEnemyFx(dt);

        bossSpawnCD = Math.Max(0, bossSpawnCD - dt);
        for (int i = 0; i < 3; i++) if (ultCd[i] > 0) ultCd[i] = Math.Max(0, ultCd[i] - dt);

        Vec w = toWorld(mouse.x, mouse.y);
        wm.x = w.x; wm.y = w.y;
        comboT -= dt; if (comboT <= 0) combo = 0;
        if (S.autosave != 0) { saveT -= dt; if (saveT <= 0) { saveT = S.autosave; saveGame(true); } }

        // ---- 留白结界 ----
        if (wardT > 0)
        {
            wardT -= dt; enemyTS = 0.35;
            P.inv = Math.Max(P.inv, 0.2);
            if (Math.Floor(wardT * 2) != Math.Floor((wardT + dt) * 2))
            {
                if (P.hp < P.maxhp)
                {
                    P.hp = Math.Min(P.maxhp, P.hp + 1);
                    floats.Add(new FloatTxt { x = P.x, y = P.y - 22, txt = "+1", life = 0.5 });
                }
                foreach (var s in structures) if (s.hp < s.maxhp) s.hp = Math.Min(s.maxhp, s.hp + 2);
            }
            for (int k = ebullets.Count - 1; k >= 0; k--)
                if (Hypot(ebullets[k].x - P.x, ebullets[k].y - P.y) < 150) ebullets.RemoveAt(k);
        }
        else enemyTS = 1;

        // ---- 万笔归一 ----
        if (barrageT > 0)
        {
            barrageT -= dt; barCd -= dt;
            if (barCd <= 0)
            {
                barCd = 0.07; barA += 0.55;
                for (int k = 0; k < 4; k++)
                {
                    double aa = barA + k * Math.PI / 2;
                    bullets.Add(new Bullet
                    {
                        x = P.x + Math.Cos(aa) * 16, y = P.y + Math.Sin(aa) * 16,
                        vx = Math.Cos(aa) * 640, vy = Math.Sin(aa) * 640,
                        r = 5, pierce = 2, bounce = 1, life = 1.5,
                        dmg = Math.Max(3, P.stats.dmg * 2), kind = "ult", t = 0
                    });
                }
            }
        }

        // ---- 泼墨天罗波 ----
        for (int i = waves.Count - 1; i >= 0; i--)
        {
            Wave wv = waves[i];
            double pr = wv.r;
            wv.r += 760 * dt;
            for (int j = enemies.Count - 1; j >= 0; j--)
            {
                if (j >= enemies.Count) continue;
                Enemy e = enemies[j];
                if (e == null || wv.hit.Contains(e)) continue;
                double d = Hypot(e.x - wv.x, e.y - wv.y);
                if (d <= wv.r + e.r && d >= pr - 40)
                {
                    wv.hit.Add(e);
                    e.hp -= wv.dmg; e.flash = 0.15; enemyHitFx(e, Math.Atan2(e.y - wv.y, e.x - wv.x));
                    double a = Math.Atan2(e.y - wv.y, e.x - wv.x);
                    if (!isBoss(e)) { e.kbx += Math.Cos(a) * 420; e.kby += Math.Sin(a) * 420; }
                    burst(e.x, e.y, 6);
                    if (e.hp <= 0) killEnemy(e, j);
                }
            }
            for (int k = ebullets.Count - 1; k >= 0; k--)
            {
                EBullet b = ebullets[k];
                double d = Hypot(b.x - wv.x, b.y - wv.y);
                if (d <= wv.r && d >= pr - 40) ebullets.RemoveAt(k);
            }
            if (wv.r > wv.max) waves.RemoveAt(i);
        }

        // ---- 玩家 ----
        double px0 = P.x, py0 = P.y;
        double mx2 = (K("KeyD") || K("ArrowRight") ? 1 : 0) - (K("KeyA") || K("ArrowLeft") ? 1 : 0);
        double my2 = (K("KeyS") || K("ArrowDown") ? 1 : 0) - (K("KeyW") || K("ArrowUp") ? 1 : 0);
        double ml = Hypot(mx2, my2);
        if (ml == 0) ml = 1;
        mx2 /= ml; my2 /= ml;
        if (sticksMove != null)
        {
            double dx = sticksMove.x - sticksMove.sx, dy = sticksMove.y - sticksMove.sy, d = Hypot(dx, dy);
            if (d > 10) { mx2 = dx / d; my2 = dy / d; }
        }
        if (mx2 != 0 || my2 != 0) { P.dx = mx2; P.dy = my2; }
        double spd = 230 * P.stats.mspd;
        if (P.dashT > 0)
        {
            P.dashT -= dt; spd = 780; mx2 = P.dx; my2 = P.dy;
            if (S.trail && rnd() < 0.8)
            {
                var pts = new List<DecalPt> { new DecalPt { x = P.x + rand(-4, 4), y = P.y + rand(-4, 4), r = rand(2, 5), sq = rand(0.4, 0.9), rot = rand(0, 3) } };
                decals.Add(new Decal { pts = pts, a = 0.3 });
            }
        }
        mvP(P, mx2 * spd * dt, my2 * spd * dt);
        P.x = Math.Max(M + P.r, Math.Min(WW() - M - P.r, P.x));
        P.y = Math.Max(M + P.r, Math.Min(HH() - M - P.r, P.y));
        P.inv -= dt; P.dashCd -= dt; P.fireCd -= dt;
        if (dt > 0)
        {
            double nvx = (P.x - px0) / dt, nvy = (P.y - py0) / dt, kk = Math.Min(1, dt * 8);
            P.vx += (nvx - P.vx) * kk; P.vy += (nvy - P.vy) * kk;
        }
        if (S.trail)
        {
            P.trail.Add(new TrailPt { x = P.x, y = P.y });
            if (P.trail.Count > 12) P.trail.RemoveAt(0);
        }
        else P.trail.Clear();

        // ---- 瞄准与开火 ----
        bool aiming = false;
        if (sticksAim != null)
        {
            double dx = sticksAim.x - sticksAim.sx, dy = sticksAim.y - sticksAim.sy, d = Hypot(dx, dy);
            if (d > 14) { aimA = Math.Atan2(dy, dx); aiming = true; }
        }
        else
        {
            aimA = Math.Atan2(wm.y - P.y, wm.x - P.x);
        }
        if ((mouse.down || aiming) && P.fireCd <= 0) shoot();

        // ---- 刷怪 ----
        double tier = curTier();
        double maxAlive = Math.Min(MAX_NORMAL, 10 + tier * 5 + lvl * 2);
        spawnT -= dt;
        if (spawnT <= 0)
        {
            spawnT = Math.Max(0.4, 1.6 - 0.2 * Math.Log(score / 100 + 1)) * rand(0.7, 1.3);
            if (normalAlive() < maxAlive)
            {
                int n = 1 + (int)Math.Floor(rnd() * Math.Min(3, 1 + tier * 0.6));
                for (int k = 0; k < n; k++) queueSpawn();
            }
        }
        if (score >= nextBoss) spawnBossWave();
        for (int i = warns.Count - 1; i >= 0; i--)
        {
            Warn w2 = warns[i];
            w2.t -= dt;
            if (w2.t <= 0) { enemies.Add(makeEnemy(w2.type, w2.x, w2.y)); warns.RemoveAt(i); }
        }

        // ---- 建筑行为 ----
        P.buffRate = 1; P.buffDmg = 0;
        foreach (var e in enemies) e.slowF = 1;
        var drums = new List<Structure>();
        foreach (var s in structures) if (s.type == "drum") drums.Add(s);
        P.buffRate = drumNear(drums, P.x, P.y);
        if (P.buffRate > 1) P.buffDmg = 1;
        for (int si = 0; si < structures.Count; si++)
        {
            Structure s = structures[si];
            s.flash -= dt;
            double boost = drumNear(drums, s.x, s.y);
            if (s.type == "turret")
            {
                s.cd -= dt;
                Enemy tg = null; double td = 340;
                foreach (var e in enemies) { double d = Hypot(e.x - s.x, e.y - s.y); if (d < td) { td = d; tg = e; } }
                if (tg != null)
                {
                    s.a = Math.Atan2(tg.y - s.y, tg.x - s.x);
                    if (s.cd <= 0)
                    {
                        s.cd = 0.55 / (P.stats.trate * boost);
                        bullets.Add(new Bullet
                        {
                            x = s.x + Math.Cos(s.a) * 20, y = s.y + Math.Sin(s.a) * 20,
                            vx = Math.Cos(s.a) * 480, vy = Math.Sin(s.a) * 480,
                            r = 3.5, pierce = 0, bounce = 0, life = 1.2, dmg = 1, kind = "brush", t = 0
                        });
                    }
                }
            }
            if (s.type == "sniper")
            {
                s.cd -= dt;
                Enemy tg = null; double td = 650;
                foreach (var e in enemies)
                {
                    double d = Hypot(e.x - s.x, e.y - s.y);
                    double pri = isBoss(e) ? d - 400 : d;
                    if (pri < td) { td = pri; tg = e; }
                }
                if (tg != null)
                {
                    s.a = Math.Atan2(tg.y - s.y, tg.x - s.x);
                    if (s.cd <= 0)
                    {
                        s.cd = 1.7 / (P.stats.trate * boost);
                        bullets.Add(new Bullet
                        {
                            x = s.x + Math.Cos(s.a) * 26, y = s.y + Math.Sin(s.a) * 26,
                            vx = Math.Cos(s.a) * 780, vy = Math.Sin(s.a) * 780,
                            r = 4.5, pierce = 2, bounce = 0, life = 1.4, dmg = 5, kind = "needle", t = 0
                        });
                        burst(s.x + Math.Cos(s.a) * 26, s.y + Math.Sin(s.a) * 26, 3);
                    }
                }
            }
            if (s.type == "spring")
            {
                s.cd -= dt;
                if (s.cd <= 0)
                {
                    s.cd = 1.6;
                    bool did = false;
                    if (Hypot(P.x - s.x, P.y - s.y) < 140 && P.hp < P.maxhp)
                    {
                        P.hp = Math.Min(P.maxhp, P.hp + 1);
                        floats.Add(new FloatTxt { x = P.x, y = P.y - 18, txt = "+1", life = 0.6 });
                        did = true;
                    }
                    foreach (var o in structures)
                        if (o != s && o.hp < o.maxhp && Hypot(o.x - s.x, o.y - s.y) < 140) { o.hp = Math.Min(o.maxhp, o.hp + 2); did = true; }
                    if (did) burst(s.x, s.y, 5);
                }
            }
            if (s.type == "mine")
            {
                foreach (var e in enemies)
                    if (Hypot(e.x - s.x, e.y - s.y) < e.r + s.r + 4) { mineBoom(s); break; }
            }
            if (s.type == "aegis")
            {
                s.cd -= dt;
                if (s.cd <= 0)
                {
                    s.cd = 0.14; int cnt = 0;
                    for (int k = ebullets.Count - 1; k >= 0 && cnt < 2; k--)
                    {
                        if (Hypot(ebullets[k].x - s.x, ebullets[k].y - s.y) < 110)
                        {
                            burst(ebullets[k].x, ebullets[k].y, 3); ebullets.RemoveAt(k); cnt++;
                        }
                    }
                    if (cnt > 0) s.flash = 0.08;
                }
            }
            if (s.type == "frost")
            {
                foreach (var e in enemies)
                    if (Hypot(e.x - s.x, e.y - s.y) < 150) e.slowF = Math.Min(e.slowF, 0.55);
            }
            if (s.type == "flame")
            {
                s.cd -= dt;
                if (s.cd <= 0)
                {
                    s.cd = 0.7; bool any = false;
                    for (int j = enemies.Count - 1; j >= 0; j--)
                    {
                        if (j >= enemies.Count) continue;
                        Enemy e = enemies[j];
                        if (e == null) continue;
                        if (Hypot(e.x - s.x, e.y - s.y) < 95 + e.r)
                        {
                            e.hp -= 3; e.flash = 0.1; burst(e.x, e.y, 3); enemyHitFx(e, Math.Atan2(e.y - s.y, e.x - s.x)); any = true;
                            if (e.hp <= 0) killEnemy(e, j);
                        }
                    }
                    if (any) splat(s.x, s.y, 7);
                }
            }
            if (s.type == "well")
            {
                s.cd -= dt;
                if (s.cd <= 0) { s.cd = 3; ink += 6; floats.Add(new FloatTxt { x = s.x, y = s.y - 16, txt = "+6墨", life = 0.7 }); }
            }
            if (s.type == "drum")
            {
                s.cd -= dt; if (s.cd <= 0) { s.cd = 1.8; burst(s.x, s.y, 3); }
            }
            if (s.type == "ally")
            {
                s.atkCd -= dt;
                Enemy tg = null; double td = 1e9;
                foreach (var e in enemies) { double d = Hypot(e.x - s.x, e.y - s.y); if (d < td) { td = d; tg = e; } }
                if (tg != null)
                {
                    s.a = Math.Atan2(tg.y - s.y, tg.x - s.x);
                    if (td > tg.r + s.r + 4) mvS(s, Math.Cos(s.a) * 180 * dt, Math.Sin(s.a) * 180 * dt);
                    else if (s.atkCd <= 0)
                    {
                        s.atkCd = 0.6;
                        double dmg = 2 + (drumNear(drums, s.x, s.y) > 1 ? 1 : 0);
                        tg.hp -= dmg; tg.flash = 0.1; enemyHitFx(tg, Math.Atan2(tg.y - s.y, tg.x - s.x));
                        if (!isBoss(tg)) { tg.kbx += Math.Cos(s.a) * 120; tg.kby += Math.Sin(s.a) * 120; }
                        burst(tg.x, tg.y, 4);
                        if (tg.hp <= 0) { int j = enemies.IndexOf(tg); if (j >= 0) killEnemy(tg, j); }
                    }
                }
                else
                {
                    double d = Hypot(P.x - s.x, P.y - s.y);
                    if (d > 70)
                    {
                        double a = Math.Atan2(P.y - s.y, P.x - s.x);
                        s.a = a;
                        mvS(s, Math.Cos(a) * 150 * dt, Math.Sin(a) * 150 * dt);
                    }
                }
                s.x = Math.Max(M + s.r, Math.Min(WW() - M - s.r, s.x));
                s.y = Math.Max(M + s.r, Math.Min(HH() - M - s.r, s.y));
            }
        }

        // ---- 敌人 AI ----
        for (int ei = 0; ei < enemies.Count; ei++)
        {
            Enemy e = enemies[ei];
            if (e == null) continue;
            if (e.hitT >= 0) { e.hitT += dt; if (e.hitT > 0.22) e.hitT = -1; }
            if (e.hp < e.maxhp * 0.5 && !e.phaseFx) { e.phaseFx = true; fxRing(e.x, e.y, e.r, e.r * 3.2, 0.7, 6); shake(6); }
            double edt = dt * enemyTS * (e.slowF != 0 ? e.slowF : 1);
            e.t += dt; e.flash -= dt; e.sHit -= dt;
            mv(e, e.kbx * dt, e.kby * dt);
            e.kbx *= Math.Pow(0.0001, dt); e.kby *= Math.Pow(0.0001, dt);
            double dx = P.x - e.x, dy = P.y - e.y, d = Hypot(dx, dy);
            if (d == 0) d = 1;
            double a = Math.Atan2(dy, dx);
            switch (e.type)
            {
                case "spiker": case "mini": case "splitter":
                    mv(e, Math.Cos(a) * e.spd * edt, Math.Sin(a) * e.spd * edt);
                    break;
                case "worm":
                    {
                        double wa = a + Math.Sin(e.t * 4) * 0.7;
                        mv(e, Math.Cos(wa) * e.spd * edt, Math.Sin(wa) * e.spd * edt);
                        double px = e.x, py = e.y;
                        if (e.segs != null)
                            foreach (var s in e.segs)
                            {
                                double sx = px - s.x, sy = py - s.y, sd = Hypot(sx, sy);
                                if (sd == 0) sd = 1;
                                if (sd > 13) { s.x += sx / sd * (sd - 13); s.y += sy / sd * (sd - 13); }
                                px = s.x; py = s.y;
                            }
                    }
                    break;
                case "shooter":
                    {
                        double mvd = 0; if (d > 310) mvd = 1; else if (d < 210) mvd = -1;
                        mv(e,
                            (Math.Cos(a) * mvd * e.spd + Math.Cos(a + Math.PI / 2) * Math.Sin(e.t * 1.7) * 45) * edt,
                            (Math.Sin(a) * mvd * e.spd + Math.Sin(a + Math.PI / 2) * Math.Sin(e.t * 1.7) * 45) * edt);
                        if (e.wind > 0)
                        {
                            e.wind -= edt;
                            if (e.wind <= 0)
                            {
                                double[] spread = e.tier >= 6 ? new double[] { -0.2, 0, 0.2 } : new double[] { 0 };
                                foreach (var off in spread)
                                    ebullets.Add(new EBullet
                                    {
                                        x = e.x + Math.Cos(a + off) * 16, y = e.y + Math.Sin(a + off) * 16,
                                        vx = Math.Cos(a + off) * (320 + e.tier * 8), vy = Math.Sin(a + off) * (320 + e.tier * 8),
                                        life = 4, dmg = 2
                                    });
                            }
                        }
                        else { e.ft -= edt; if (e.ft <= 0) { e.ft = 2.6; e.wind = 0.5; } }
                    }
                    break;

                // ============ BOSS · 墨瞳 ============
                case "boss":
                    {
                        mv(e, Math.Cos(a) * e.spd * edt, Math.Sin(a) * e.spd * edt);
                        e.t1 -= edt; e.t2 -= edt;
                        bool rage = e.hp < e.maxhp / 2;
                        if (e.t1 <= 0)
                        {
                            e.t1 = rage ? 1.9 : 2.8;
                            int n = (int)Math.Min(18, (rage ? 14 : 10) + Math.Floor(e.bt * 0.7));
                            double bas = time * 2;
                            for (int k = 0; k < n; k++)
                            {
                                double aa = bas + k / (double)n * Math.PI * 2;
                                ebullets.Add(new EBullet
                                {
                                    x = e.x + Math.Cos(aa) * e.r, y = e.y + Math.Sin(aa) * e.r,
                                    vx = Math.Cos(aa) * 225, vy = Math.Sin(aa) * 225, life = 4.5, dmg = 2, kind = "ring"
                                });
                            }
                            fxRing(e.x, e.y, e.r, e.r + 120, 0.45, 3); shake(6);
                        }
                        if (e.t2 <= 0)
                        {
                            e.t2 = 6.5;
                            double room = Math.Max(0, MAX_NORMAL - normalAlive());
                            for (int k = 0; k < Math.Min(room, 2 + Math.Floor(e.bt / 3)); k++)
                            {
                                double[] p = ringPos(300, 500);
                                warns.Add(new Warn { x = p[0], y = p[1], t = 0.8, type = "spiker" });
                            }
                        }
                    }
                    break;

                // ============ BOSS · 射者（预测射击 + 三十息环射） ============
                case "shot":
                    {
                        e.aim = Math.Atan2(P.y - e.y, P.x - e.x);
                        if (e.sweeping)
                        {
                            double cr = Hypot(e.x - P.x, e.y - P.y);
                            if (cr == 0) cr = 1;
                            double ca = Math.Atan2(e.y - P.y, e.x - P.x) + e.orb * 0.85 * edt;
                            double nr = cr + (320 - cr) * Math.Min(1, edt * 1.1);
                            e.x = P.x + Math.Cos(ca) * nr; e.y = P.y + Math.Sin(ca) * nr;
                            e.swCd -= edt;
                            int guard = 0;
                            while (e.swCd <= 0 && e.sweeping && guard++ < 8)
                            {
                                e.swCd += 0.045;
                                double sdmg = Math.Max(1, JRound(2 * 0.6));   // 常规 0.6×
                                for (int k = 0; k < 2; k++)
                                {
                                    double aa = e.swA + k * Math.PI;
                                    ebullets.Add(new EBullet
                                    {
                                        x = e.x + Math.Cos(aa) * e.r, y = e.y + Math.Sin(aa) * e.r,
                                        vx = Math.Cos(aa) * 250, vy = Math.Sin(aa) * 250, life = 5, dmg = sdmg, soft = true, kind = "soft"
                                    });
                                }
                                e.swA += e.orb * 0.16; e.swDone += 0.16;
                                if (e.swDone >= Math.PI * 2)
                                {
                                    e.sweeping = false; e.sw = 30; e.ft = 1.6;
                                    fxRing(e.x, e.y, e.r, e.r + 260, 0.6, 4); shake(7);
                                }
                            }
                        }
                        else if (e.swWind > 0)
                        {
                            e.swWind -= edt;
                            double hold = a;
                            mv(e, Math.Cos(hold + Math.PI) * 20 * edt, Math.Sin(hold + Math.PI) * 20 * edt);
                            if (e.swWind <= 0)
                            {
                                e.sweeping = true; e.swDone = 0; e.swCd = 0; e.swA = a;
                                shake(10); buzz(35); fxRing(e.x, e.y, e.r + 40, e.r + 10, 0.35, 5);
                                floats.Add(new FloatTxt { x = e.x, y = e.y - e.r - 24, txt = "环 射", life = 1.2 });
                                moteBurst(e.x, e.y, 26, 320);
                            }
                        }
                        else
                        {
                            double mvd = 0; if (d > 430) mvd = 1; else if (d < 270) mvd = -1;
                            mv(e,
                                (Math.Cos(a) * mvd * e.spd + Math.Cos(a + Math.PI / 2) * Math.Sin(e.t * 1.1) * 70) * edt,
                                (Math.Sin(a) * mvd * e.spd + Math.Sin(a + Math.PI / 2) * Math.Sin(e.t * 1.1) * 70) * edt);
                            e.sw -= edt;
                            if (e.sw <= 0)
                            {
                                e.swWind = 1.25;
                                fxRing(e.x, e.y, e.r * 6, e.r + 16, 0.9, 3);
                                bannerT = 1.1; bannerTxt = "射者 · 蓄 环";
                            }
                            if (e.wind > 0)
                            {
                                e.wind -= edt;
                                predictAim(e.x, e.y, 420, e.lead);
                                if (e.wind <= 0)
                                {
                                    double aa = predictAim(e.x, e.y, 420, e.lead);
                                    foreach (var off in new double[] { -0.12, 0, 0.12 })
                                        ebullets.Add(new EBullet
                                        {
                                            x = e.x + Math.Cos(aa + off) * e.r, y = e.y + Math.Sin(aa + off) * e.r,
                                            vx = Math.Cos(aa + off) * 420, vy = Math.Sin(aa + off) * 420, life = 4, dmg = 2
                                        });
                                    shake(4);
                                }
                            }
                            else
                            {
                                e.ft -= edt;
                                if (e.ft <= 0) { e.ft = 2.4; e.wind = 0.6; }
                            }
                            e.t2 -= edt;
                            if (e.t2 <= 0)
                            {
                                e.t2 = 11;
                                double room = Math.Max(0, MAX_NORMAL - normalAlive());
                                for (int k = 0; k < Math.Min(room, 2); k++)
                                {
                                    double[] p = ringPos(300, 520);
                                    warns.Add(new Warn { x = p[0], y = p[1], t = 0.8, type = "mini" });
                                }
                            }
                        }
                    }
                    break;

                // ============ BOSS · 墨龙（非线性冲刺，收势停住） ============
                case "dragon":
                    {
                        e.t1 -= edt; e.t2 -= edt; e.t3 -= edt;
                        bool rage = e.hp < e.maxhp * 0.5;
                        if (e.st == "roam")
                        {
                            double wa = a + Math.Sin(e.t * 2) * 0.8;
                            double sp = e.spd * (rage ? 1.25 : 1);
                            e.x += Math.Cos(wa) * sp * edt; e.y += Math.Sin(wa) * sp * edt;
                            if (e.t2 <= 0) { e.st = "tele"; e.stT = rage ? 0.75 : 0.95; e.ta = a; }
                        }
                        else if (e.st == "tele")
                        {
                            e.stT -= edt;
                            double da = a - e.ta;
                            while (da > Math.PI) da -= 2 * Math.PI;
                            while (da < -Math.PI) da += 2 * Math.PI;
                            e.ta += da * edt * 2.4;
                            double want = Math.Min(1040, Math.Max(300, d + 180));
                            e.pvD = Math.Min(want, rayLimit(e.x, e.y, e.ta, e.r + 80));
                            if (e.stT <= 0)
                            {
                                e.chD = e.pvD; e.chT = 0;
                                e.chDur = Math.Max(0.55, Math.Min(1.3, e.chD / (rage ? 900 : 760)));
                                e.chX = e.x; e.chY = e.y; e.st = "charge";
                                shake(11); buzz(30); fxRing(e.x, e.y, e.r, e.r * 4, 0.5, 5);
                            }
                        }
                        else
                        {
                            e.chT += edt;
                            double u = Math.Min(1, e.chT / e.chDur);
                            // easeInOutCubic：起势—疾冲—收势归静
                            double ez = u < 0.5 ? 4 * u * u * u : 1 - Math.Pow(-2 * u + 2, 3) / 2;
                            e.x = e.chX + Math.Cos(e.ta) * e.chD * ez;
                            e.y = e.chY + Math.Sin(e.ta) * e.chD * ez;
                            if (rnd() < 0.7)
                            {
                                var pts = new List<DecalPt> { new DecalPt { x = e.x + rand(-16, 16), y = e.y + rand(-16, 16), r = rand(2, 7), sq = rand(0.4, 1), rot = rand(0, 3) } };
                                decals.Add(new Decal { pts = pts, a = 0.3 });
                            }
                            if (S.bossfx != 0 && rnd() < 0.6)
                                motes.Add(new Mote { x = e.x + rand(-20, 20), y = e.y + rand(-20, 20), vx = rand(-90, 90), vy = rand(-90, 90), r = rand(1.4, 3.4), life = rand(0.5, 1.2), free = true });
                            if (u >= 1)
                            {
                                // 收势：刹住并炸出墨环
                                e.st = "roam"; e.t2 = rage ? 4.2 : 6;
                                fxRing(e.x, e.y, e.r * 0.7, e.r * 6, 0.7, 6);
                                splat(e.x, e.y, 26); burst(e.x, e.y, 26); moteBurst(e.x, e.y, 22, 420);
                                shake(9); buzz(20);
                            }
                        }
                        if (e.t1 <= 0)
                        {
                            e.t1 = rage ? 1.8 : 2.6;
                            int n = (int)Math.Min(11, (rage ? 9 : 6) + Math.Floor(e.bt * 0.5));
                            for (int k = 0; k < n; k++)
                            {
                                double aa = a + (k - (n - 1) / 2.0) * 0.17;
                                ebullets.Add(new EBullet
                                {
                                    x = e.x + Math.Cos(aa) * e.r, y = e.y + Math.Sin(aa) * e.r,
                                    vx = Math.Cos(aa) * 275, vy = Math.Sin(aa) * 275, life = 4.5, dmg = 2
                                });
                            }
                            shake(4);
                        }
                        if (e.t3 <= 0)
                        {
                            e.t3 = 9;
                            double room = Math.Max(0, MAX_NORMAL - normalAlive());
                            for (int k = 0; k < Math.Min(room, 2); k++)
                            {
                                double[] p = ringPos(300, 500);
                                warns.Add(new Warn { x = p[0], y = p[1], t = 0.8, type = rnd() < 0.5 ? "mini" : "spiker" });
                            }
                        }
                        double px = e.x, py = e.y;
                        if (e.segs != null)
                            foreach (var s in e.segs)
                            {
                                double sx = px - s.x, sy = py - s.y, sd = Hypot(sx, sy);
                                if (sd == 0) sd = 1;
                                if (sd > 24) { s.x += sx / sd * (sd - 24); s.y += sy / sd * (sd - 24); }
                                px = s.x; py = s.y;
                            }
                    }
                    break;
            }
            e.x = Math.Max(M + e.r, Math.Min(WW() - M - e.r, e.x));
            e.y = Math.Max(M + e.r, Math.Min(HH() - M - e.r, e.y));

            for (int si = 0; si < structures.Count; si++)
            {
                Structure s = structures[si];
                if (s.type == "mine") continue;
                double rr = e.r + s.r, dd = Hypot(e.x - s.x, e.y - s.y);
                if (dd < rr)
                {
                    if (!isBoss(e) && BLOCKING.Contains(s.type))
                    {
                        double nx = (e.x - s.x) / (dd != 0 ? dd : 1), ny = (e.y - s.y) / (dd != 0 ? dd : 1);
                        e.x = s.x + nx * rr; e.y = s.y + ny * rr;
                    }
                    if (e.sHit <= 0)
                    {
                        double dmg = e.type == "dragon" ? 4 : (isBoss(e) ? 3 : 1);
                        s.hp -= dmg; s.flash = 0.12; e.sHit = 0.5;
                        burst(s.x, s.y, 3);
                    }
                }
            }
            if (enemyHitP(e)) hurtPlayer(e.dmg != 0 ? e.dmg : 1, e.x, e.y);
        }

        for (int i = structures.Count - 1; i >= 0; i--)
        {
            if (structures[i].hp <= 0)
            {
                Structure s = structures[i];
                splat(s.x, s.y, s.r); burst(s.x, s.y, 12); shake(4);
                structures.RemoveAt(i);
            }
        }

        // ---- 我方子弹 ----
        for (int i = bullets.Count - 1; i >= 0; i--)
        {
            Bullet b = bullets[i];
            if (b.kind == "ring")
            {
                b.t += dt;
                if (b.t > 0.35)
                {
                    double aa = Math.Atan2(P.y - b.y, P.x - b.x), sp = Hypot(b.vx, b.vy);
                    if (sp == 0) sp = 1;
                    double tx = Math.Cos(aa) * sp, ty = Math.Sin(aa) * sp, kk = Math.Min(1, dt * 4.2);
                    b.vx += (tx - b.vx) * kk; b.vy += (ty - b.vy) * kk;
                }
            }
            b.x += b.vx * dt; b.y += b.vy * dt; b.life -= dt;
            bool dead = b.life <= 0;
            if (!dead && b.kind == "ring" && b.t > 0.8 && Hypot(b.x - P.x, b.y - P.y) < P.r + 8) dead = true;
            if (!dead && (b.x < M || b.x > WW() - M || b.y < M || b.y > HH() - M))
            {
                if (b.bounce > 0)
                {
                    b.bounce--;
                    if (b.x < M || b.x > WW() - M) b.vx *= -1;
                    if (b.y < M || b.y > HH() - M) b.vy *= -1;
                    b.x = Math.Max(M, Math.Min(WW() - M, b.x)); b.y = Math.Max(M, Math.Min(HH() - M, b.y));
                }
                else { splat(b.x, b.y, 3); dead = true; }
            }
            if (!dead)
            {
                for (int j = enemies.Count - 1; j >= 0; j--)
                {
                    if (j >= enemies.Count) continue;
                    Enemy e = enemies[j];
                    if (e == null) continue;
                    if (enemyHitB(e, b))
                    {
                        e.hp -= b.dmg; e.flash = 0.09; enemyHitFx(e, Math.Atan2(b.vy, b.vx));
                        if (!isBoss(e)) { e.kbx += b.vx * 0.12; e.kby += b.vy * 0.12; }
                        burst(b.x, b.y, 3);
                        if (isBoss(e) && S.bossfx != 0 && rnd() < 0.5)
                        {
                            double sp = Hypot(b.vx, b.vy);
                            if (sp == 0) sp = 1;
                            motes.Add(new Mote { x = b.x, y = b.y, vx = -b.vx / sp * rand(60, 220), vy = -b.vy / sp * rand(60, 220), r = rand(1.2, 3), life = rand(0.4, 1), free = true });
                        }
                        if (b.kind == "heavy") boom(b.x, b.y, 90, Math.Max(2, JRound(b.dmg * 0.8)));
                        if (e.hp <= 0) killEnemy(e, j);
                        if (b.pierce > 0) b.pierce--; else dead = true;
                        break;
                    }
                }
            }
            if (dead) bullets.RemoveAt(i);
        }

        // ---- 敌方针弹 ----
        for (int i = ebullets.Count - 1; i >= 0; i--)
        {
            EBullet b = ebullets[i];
            b.x += b.vx * dt * enemyTS; b.y += b.vy * dt * enemyTS; b.life -= dt;
            bool dead = false;
            if (b.life <= 0) dead = true;
            else if (b.x < M || b.x > WW() - M || b.y < M || b.y > HH() - M) { splat(b.x, b.y, 2.5); dead = true; }
            if (!dead)
            {
                foreach (var s in structures)
                {
                    if (s.type == "wall" && Hypot(b.x - s.x, b.y - s.y) < s.r + 3)
                    {
                        s.hp -= 1; s.flash = 0.1; splat(b.x, b.y, 2.5); dead = true; break;
                    }
                }
            }
            if (!dead && Hypot(b.x - P.x, b.y - P.y) < P.r + 4) { hurtPlayer(b.dmg != 0 ? b.dmg : 1, b.x, b.y); dead = true; }
            if (dead) ebullets.RemoveAt(i);
        }

        // ---- 拾取 ----
        for (int i = pickups.Count - 1; i >= 0; i--)
        {
            Pickup p = pickups[i];
            p.vx *= Math.Pow(0.01, dt); p.vy *= Math.Pow(0.01, dt);
            double dx2 = P.x - p.x, dy2 = P.y - p.y, d2 = Hypot(dx2, dy2);
            if (d2 == 0) d2 = 1;
            if (d2 < P.stats.magnet) { p.vx += dx2 / d2 * 900 * dt; p.vy += dy2 / d2 * 900 * dt; }
            p.x += p.vx * dt; p.y += p.vy * dt;
            if (d2 < P.r + 9)
            {
                if (p.kind == "heart") { P.hp = Math.Min(P.maxhp, P.hp + 6); floats.Add(new FloatTxt { x = p.x, y = p.y, txt = "+6", life = 0.8 }); }
                else { ink += 5; floats.Add(new FloatTxt { x = p.x, y = p.y, txt = "+5墨", life = 0.6 }); }
                pickups.RemoveAt(i);
            }
        }

        // ---- BOSS 气场 ----
        List<Enemy> bl = bossList();
        updateMotes(dt, bl);
        bool rageOn = false;
        foreach (var b in bl) if (b.hp < b.maxhp * 0.5) rageOn = true;
        double tgt = bl.Count > 0 ? Math.Min(1, 0.55 + 0.22 * bl.Count) : 0;
        bossFX += (tgt - bossFX) * Math.Min(1, dt * 2.2);
        bossPulse += dt * (rageOn ? 5.2 : 2.4);
    }
}