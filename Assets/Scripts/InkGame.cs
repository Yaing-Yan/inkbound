// 《墨界 INKBOUND · 墨潮篇》—— 由 index.html 逐函数转译的 Unity 版本（逻辑部分）。
// 数值一律用 double，与网页版 JS 数值语义保持一致。
using System;
using System.Collections.Generic;
using UnityEngine;

public class Settings
{
    public string theme = "auto", quality = "high";
    public double res = 1, decalCap = 150, boil = 9, shake = 1;
    public bool trail = true, showFps = true;
    public double btn = 1;
    public bool lefty = false, vibe = true, grid = true;
    public double autosave = 20, bossfx = 1;
}

public class Theme { public Color ink, paper, g, d; }
public class QP { public double p, grain; }
public class Vec { public double x, y; }
public class Mouse { public double x, y; public bool down; }
public class Stick { public int id; public double sx, sy, x, y; }
public class Drag { public int id = -1; public bool hasId; public double y0, py, sy; }
public class View { public double y = 0, max = 0, moved = 0; public Drag drag = null; }
public class Btn { public double x, y, r, w, h; }
public class RectD { public double x, y, w, h; }

public class Stats
{
    public double shots = 1, frate = 1, dmg = 1, mspd = 1, dcd = 1;
    public double pierce = 0, bounce = 0, splash = 0, magnet = 90, trate = 1, shp = 1;
}

public class TrailPt { public double x, y; }

public class Player
{
    public double x, y, r, hp, maxhp, inv, dashT, dashCd, fireCd;
    public double dx = 1, dy = 0, vx, vy, buffRate = 1, buffDmg = 0;
    public List<TrailPt> trail = new List<TrailPt>();
    public Stats stats = new Stats();
}

public class Seg { public double x, y, r; }

public class Enemy
{
    public string type;
    public double x, y, r, hp, maxhp, spd, val, dmg, t, flash, kbx, kby, sHit, tier;
    public double slowF = 1, bt;
    public double hitT = -1, hitA = 0;
    public bool phaseFx;
    public bool elite;
    public double t1, t2, t3;
    public string st;
    public double stT, ta, chT, chDur, chD, chX, chY, pvD;
    public double aim, ft, wind;
    public Vec lead;
    public double sw, swWind, swA, swDone, swCd;
    public bool sweeping;
    public double orb;
    public List<Seg> segs;
}

public class Bullet { public double x, y, vx, vy, r, life, dmg, pierce, bounce, t; public string kind; }
public class EBullet { public double x, y, vx, vy, life, dmg; public bool soft; public string kind = "normal"; }
public class Part { public double x, y, vx, vy, life, r; }
public class DecalPt { public double x, y, r, sq, rot; }
public class Decal { public List<DecalPt> pts; public double a; }
public class Pickup { public double x, y; public string kind; public double vx, vy; }
public class Warn { public double x, y, t; public string type; }
public class FloatTxt { public bool scr; public double x, y; public string txt; public double life; }
public class Structure { public string type; public double x, y, r, hp, maxhp, cd, a, flash, atkCd; }
public class Wave { public double x, y, r, max, dmg; public HashSet<Enemy> hit; }
public class Mote { public double x, y, vx, vy, r, life; public bool free; }
public class FxRing { public double x, y, r0, r1, r, t, life, lw; }
public class Scenery { public double x, y, r, sq, rot, a, s; public string k; }
public class MLife { public string k; public double x, y, a, t, sp, wob, r, al; public List<Seg> segs = new List<Seg>(); }

public class BuildDef { public string n, ic, type, d; public double cost, r, hp, unlock; }
public class WeaponDef { public string id, n, ic, d; public double unlock, rate, cost; }
public class UltDef { public string n, ic, key, d; public double cost, cd; }
public class UpgradeDef { public string n, d; public Action<Stats> f; }
public class SetRow { public string n, d; public Func<string> get; public Action tap; }
public class LogItem { public string h, s, p, li; public bool hr; }
public class LogLine { public string t; public double y, f; public int b; public bool hr; public double ind; }

public partial class InkGame
{
    public const string VER = "version-080126";

    // ---------------- 设置（体验 / 性能） ----------------
    public bool storeOK = true;
    public const string SETKEY = "inkbound_settings_v2";
    public Settings S = new Settings();
    static readonly QP QP_HIGH = new QP { p = 1, grain = 1 };
    static readonly QP QP_MED = new QP { p = 0.6, grain = 0.55 };
    static readonly QP QP_LOW = new QP { p = 0.3, grain = 0.25 };
    public QP qp()
    {
        if (S.quality == "med") return QP_MED;
        if (S.quality == "low") return QP_LOW;
        return QP_HIGH;
    }

    public void buzz(double ms)
    {
        if (!S.vibe) return;
#if UNITY_WEBGL && !UNITY_EDITOR
        InkFileIO.Vibrate((int)ms);
#elif (UNITY_IOS || UNITY_ANDROID) && !UNITY_EDITOR
        try { Handheld.Vibrate(); } catch { }
#endif
    }

    // ---------------- 主题（含夜间） ----------------
    public Color INK = Hex("#181512"), PAPER = Hex("#f7f3e8");
    public Theme THEMES_light, THEMES_dark;
    public Color bodyBackground = Hex("#e7e2d4");

    public static Color Hex(string h)
    {
        string s = h.Replace("#", "");
        int n = Convert.ToInt32(s, 16);
        return new Color(((n >> 16) & 255) / 255f, ((n >> 8) & 255) / 255f, (n & 255) / 255f, 1f);
    }

    public static Color Rgba(Color c, double a)
    {
        c.a = (float)a;
        return c;
    }

    public Color paperA(double a) { return Rgba(PAPER, a); }
    public Color inkA(double a) { return Rgba(INK, a); }

    public bool sysDark()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        return InkFileIO.SysDark();
#elif UNITY_IOS && !UNITY_EDITOR
        return InkFileIO.IOSDark();
#elif UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
            using (var resolver = activity.Call<AndroidJavaObject>("getContentResolver"))
            using (var settings = new AndroidJavaClass("android.provider.Settings$System"))
            {
                int mode = settings.CallStatic<int>("getInt", resolver, "ui_night_mode", 0);
                return mode == 2 || mode == 3;
            }
        }
        catch { return false; }
#else
        return false;
#endif
    }

    public string effTheme()
    {
        if (S.theme == "auto") return sysDark() ? "dark" : "light";
        return S.theme;
    }

    public void applyTheme()
    {
        Theme t = effTheme() == "dark" ? THEMES_dark : THEMES_light;
        INK = t.ink; PAPER = t.paper;
        bodyBackground = t.paper;
        InkFileIO.SetPageColor(t.paper);   // 网页版：document.body.style.background = t.paper
        makeGrain();
    }

    // ---------------- 基本量 ----------------
    public double W = 0, H = 0, BS = 1, M = 36;
    public InkGrain grain = null;
    public const double GRID = 44;
    public bool touchMode = false;
    public double boil = 0;

    static readonly System.Random RNG = new System.Random();
    public static double rnd() { return RNG.NextDouble(); }
    public static double rand(double a, double b) { return a + rnd() * (b - a); }
    public static double JRound(double v) { return Math.Floor(v + 0.5); }
    public static double Hypot(double x, double y) { return Math.Sqrt(x * x + y * y); }
    public static string Ns(double v) { return InkJson.Fmt(v); }

    public double srnd(double s)
    {
        double x = Math.Sin(s * 127.1 + boil * 311.7 + 74.7) * 43758.5453;
        return x - Math.Floor(x);
    }

    public double h2(double x, double y, double s)
    {
        double n = Math.Sin(x * 127.1 + y * 311.7 + s * 74.7) * 43758.5453;
        return n - Math.Floor(n);
    }

    // ---------------- 状态 ----------------
    public string mode = "menu";
    public double time = 0, last = 0, rawLast = 0, hitstop = 0, shakeMag = 0, bannerT = 0;
    public string bannerTxt = "";
    public double score = 0, best = 0, combo = 0, comboT = 0, ink = 0;
    public double lvl = 1, xp = 0, skillPts = 0, nextBoss = 800, spawnT = 1, saveT = 20, aimA = 0;
    public bool camClose = false;
    public double cs = 1, cox = 0, coy = 0, rdtG = 0.016;
    public List<Enemy> enemies = new List<Enemy>();
    public List<Bullet> bullets = new List<Bullet>();
    public List<EBullet> ebullets = new List<EBullet>();
    public List<Part> parts = new List<Part>();
    public List<Decal> decals = new List<Decal>();
    public List<Pickup> pickups = new List<Pickup>();
    public List<Warn> warns = new List<Warn>();
    public List<FloatTxt> floats = new List<FloatTxt>();
    public List<Structure> structures = new List<Structure>();
    public List<Wave> waves = new List<Wave>();
    public List<Mote> motes = new List<Mote>();
    public List<FxRing> fxRings = new List<FxRing>();
    public List<Scenery> scenery = new List<Scenery>();
    public List<MLife> mlife = new List<MLife>();
    public double bossFX = 0, bossPulse = 0;
    public List<UpgradeDef> cardChoices = new List<UpgradeDef>();
    public int? blueprint = null;
    public string tray = null;
    public int weapon = 0;
    public double[] ultCd = new double[] { 0, 0, 0 };
    public double barrageT = 0, barCd = 0, barA = 0, wardT = 0, enemyTS = 1;
    public Mouse mouse = new Mouse();
    public Vec wm = new Vec();
    public Stick sticksMove = null, sticksAim = null;
    public Dictionary<string, bool> keys = new Dictionary<string, bool>();
    public Player P = new Player();
    public const double MAX_NORMAL = 20, MAX_BOSS = 3, BOSS_CD = 12;
    public const double DRAGON_LV = 45;
    public double bossSpawnCD = 0;
    public string settingsFrom = "pause";
    public View view = new View();
    public double fps = 0, msAvg = 16.7, fpsLow = 0, fAcc = 0;
    public int fCnt = 0;
    public List<double> worstWin = new List<double>();
    public double worstT = 0;
    public string menuMsg = "";
    public double menuMsgT = 0;

    public void shake(double m)
    {
        if (S.shake == 0) return;
        shakeMag = Math.Max(shakeMag, m * S.shake);
    }

    public double worldScale() { return Math.Min(2.3, 1 + 0.13 * (lvl - 1)); }
    public double WW() { return W * worldScale(); }
    public double HH() { return H * worldScale(); }
    public double curTier() { return Math.Floor(score / 1500); }
    public double bossTier() { return Math.Floor(score / 3000); }

    public double xpNeed()
    {
        if (lvl <= 20) return 100 + (lvl - 1) * 90;
        double bas = 100 + 19 * 90;
        return Math.Floor(bas + Math.Pow(lvl - 20, 2.4) * 60 + Math.Pow(1.12, lvl - 20) * 180);
    }

    public bool isBoss(Enemy e) { return e.type == "boss" || e.type == "dragon" || e.type == "shot"; }

    public static readonly Dictionary<string, string> BOSSNAME = new Dictionary<string, string>
    {
        { "boss", "墨瞳" }, { "dragon", "墨龙" }, { "shot", "射者" }
    };

    // ---------------- 建筑图纸 ----------------
    public static readonly BuildDef[] BUILDS = new BuildDef[]
    {
        new BuildDef{n="墨塔",ic="塔",cost=45,r=15,hp=12,type="turret",unlock=1,d="自动点射近敌"},
        new BuildDef{n="城墙",ic="墙",cost=20,r=20,hp=30,type="wall",unlock=1,d="阻挡敌兵与针弹"},
        new BuildDef{n="墨侍",ic="侍",cost=60,r=11,hp=10,type="ally",unlock=3,d="随行近战友方"},
        new BuildDef{n="墨泉",ic="泉",cost=70,r=14,hp=10,type="spring",unlock=5,d="回血并修缮周围"},
        new BuildDef{n="墨雷",ic="雷",cost=30,r=9,hp=4,type="mine",unlock=7,d="触发爆裂"},
        new BuildDef{n="弩台",ic="弩",cost=90,r=16,hp=14,type="sniper",unlock=9,d="远程重击，优先强敌"},
        new BuildDef{n="墨盾",ic="盾",cost=80,r=14,hp=16,type="aegis",unlock=6,d="截落范围内针弹"},
        new BuildDef{n="冰砚",ic="砚",cost=65,r=13,hp=12,type="frost",unlock=8,d="冻缓周围敌兵四成半"},
        new BuildDef{n="焚墨炉",ic="焚",cost=85,r=13,hp=14,type="flame",unlock=11,d="近身持续灼烧"},
        new BuildDef{n="聚墨阵",ic="聚",cost=55,r=12,hp=10,type="well",unlock=10,d="每三息生墨六点"},
        new BuildDef{n="墨鼓",ic="鼓",cost=75,r=12,hp=12,type="drum",unlock=13,d="鼓舞：射速与友方伤害"},
    };

    public static readonly HashSet<string> BLOCKING = new HashSet<string>
    { "wall", "turret", "sniper", "spring", "aegis", "frost", "flame", "well", "drum" };

    // ---------------- 武器 ----------------
    public static readonly WeaponDef[] WEAPONS = new WeaponDef[]
    {
        new WeaponDef{id="brush", n="墨笔",ic="笔",unlock=1, rate=0.22,cost=0,d="快速单发，随技升级可分多道"},
        new WeaponDef{id="scatter",n="散墨",ic="散",unlock=2, rate=0.52,cost=0,d="一泼六粒，近身爆发"},
        new WeaponDef{id="heavy", n="重砚",ic="砚",unlock=4, rate=0.72,cost=0,d="巨墨弹，命中溅散"},
        new WeaponDef{id="needle",n="银针",ic="针",unlock=6, rate=0.10,cost=0,d="极速细针，天生贯穿"},
        new WeaponDef{id="ring",  n="环墨",ic="环",unlock=8, rate=0.62,cost=0,d="回旋墨环，往复削敌"},
        new WeaponDef{id="spray", n="焦墨",ic="焦",unlock=11,rate=0.06,cost=0,d="贴身喷墨，持续压制"},
    };

    public bool weaponOK(int i) { return lvl >= WEAPONS[i].unlock; }

    public void cycleWeapon(int dir)
    {
        for (int k = 1; k <= WEAPONS.Length; k++)
        {
            int i = ((weapon + dir * k + WEAPONS.Length * 2) % WEAPONS.Length);
            if (weaponOK(i))
            {
                weapon = i;
                floats.Add(new FloatTxt { scr = true, x = W / 2, y = H * 0.62, txt = "执械 · " + WEAPONS[i].n, life = 1 });
                return;
            }
        }
    }

    // ---------------- 大招 ----------------
    public static readonly UltDef[] ULTS = new UltDef[]
    {
        new UltDef{n="泼墨天罗",ic="泼",key="J",cost=40,cd=18,d="环形墨浪，荡开四方"},
        new UltDef{n="万笔归一",ic="笔",key="K",cost=60,cd=26,d="螺旋弹幕，倾泻两息"},
        new UltDef{n="留白结界",ic="白",key="L",cost=50,cd=30,d="缓时护身，回血修缮"},
    };

    // ============================================================
    // 场地（已取消地形障碍，仅余点景）
    // ============================================================
    public double gridCols() { return Math.Max(6, Math.Floor((WW() - 2 * M) / GRID)); }
    public double gridRows() { return Math.Max(6, Math.Floor((HH() - 2 * M) / GRID)); }
    public Vec cellCenter(double gx, double gy) { return new Vec { x = M + gx * GRID + GRID / 2, y = M + gy * GRID + GRID / 2 }; }
    public Vec cellAt(double x, double y) { return new Vec { x = Math.Floor((x - M) / GRID), y = Math.Floor((y - M) / GRID) }; }
    public void mv(Enemy o, double dx, double dy) { o.x += dx; o.y += dy; }
    public void mvP(Player o, double dx, double dy) { o.x += dx; o.y += dy; }
    public void mvS(Structure o, double dx, double dy) { o.x += dx; o.y += dy; }

    public double rayLimit(double x, double y, double a, double pad)
    {
        double cx = Math.Cos(a), cy = Math.Sin(a);
        double lim = 1e9;
        if (cx > 1e-4) lim = Math.Min(lim, (WW() - M - pad - x) / cx);
        if (cx < -1e-4) lim = Math.Min(lim, (M + pad - x) / cx);
        if (cy > 1e-4) lim = Math.Min(lim, (HH() - M - pad - y) / cy);
        if (cy < -1e-4) lim = Math.Min(lim, (M + pad - y) / cy);
        return Math.Max(0, Math.Min(1e9, lim));
    }

    public void genScenery()
    {
        scenery.Clear();
        int n = 11;
        for (int i = 0; i < n; i++)
        {
            scenery.Add(new Scenery
            {
                x = rand(M + 40, WW() - M - 40),
                y = rand(M + 40, HH() - M - 40),
                r = rand(70, 240),
                sq = rand(0.24, 0.7),
                rot = rand(0, 3),
                a = rand(0.018, 0.05),
                k = rnd() < 0.38 ? "reed" : "wash",
                s = rand(0, 99)
            });
        }
    }

    // ============================================================
    // 存档
    // ============================================================
    public const string SKEY = "inkbound_save_v4", BKEY = "inkbound_best_v4";
    public static readonly string[] LEGACY = { "inkbound_save_v4", "inkbound_save_v3", "inkbound_save_v2", "inkbound_save", "INKBOUND_SAVE" };
    public JVal memSave = null, saveInfo = null;

    static bool Truthy(JVal v)
    {
        if (v == null) return false;
        switch (v.kind)
        {
            case JVal.KNull: return false;
            case JVal.KNum: return v.num != 0 && !double.IsNaN(v.num);
            case JVal.KStr: return !string.IsNullOrEmpty(v.str);
            case JVal.KBool: return v.boolean;
            default: return true;
        }
    }

    static double OrNum(JVal v, double d)
    {
        if (v == null || !v.IsNum) return d;
        return v.num != 0 ? v.num : d;
    }

    static JVal StatsToJson(Stats st)
    {
        JVal o = JVal.Obj();
        o.Set("shots", JVal.Num(st.shots));
        o.Set("frate", JVal.Num(st.frate));
        o.Set("dmg", JVal.Num(st.dmg));
        o.Set("mspd", JVal.Num(st.mspd));
        o.Set("dcd", JVal.Num(st.dcd));
        o.Set("pierce", JVal.Num(st.pierce));
        o.Set("bounce", JVal.Num(st.bounce));
        o.Set("splash", JVal.Num(st.splash));
        o.Set("magnet", JVal.Num(st.magnet));
        o.Set("trate", JVal.Num(st.trate));
        o.Set("shp", JVal.Num(st.shp));
        return o;
    }

    static void AssignStats(Stats st, JVal o)
    {
        if (o == null || !o.IsObj) return;
        foreach (var kv in o.obj)
        {
            if (!kv.Value.IsNum) continue;
            switch (kv.Key)
            {
                case "shots": st.shots = kv.Value.num; break;
                case "frate": st.frate = kv.Value.num; break;
                case "dmg": st.dmg = kv.Value.num; break;
                case "mspd": st.mspd = kv.Value.num; break;
                case "dcd": st.dcd = kv.Value.num; break;
                case "pierce": st.pierce = kv.Value.num; break;
                case "bounce": st.bounce = kv.Value.num; break;
                case "splash": st.splash = kv.Value.num; break;
                case "magnet": st.magnet = kv.Value.num; break;
                case "trate": st.trate = kv.Value.num; break;
                case "shp": st.shp = kv.Value.num; break;
            }
        }
    }

    public void saveGame(bool note)
    {
        JVal data = JVal.Obj();
        data.Set("score", JVal.Num(score));
        data.Set("ink", JVal.Num(ink));
        data.Set("hp", JVal.Num(P.hp));
        data.Set("maxhp", JVal.Num(P.maxhp));
        data.Set("stats", StatsToJson(P.stats));
        data.Set("lvl", JVal.Num(lvl));
        data.Set("xp", JVal.Num(xp));
        data.Set("skillPts", JVal.Num(skillPts));
        JVal arr = JVal.Arr();
        foreach (var s in structures)
        {
            if (s.hp <= 0) continue;
            JVal o = JVal.Obj();
            o.Set("type", JVal.Str(s.type));
            o.Set("x", JVal.Num(s.x));
            o.Set("y", JVal.Num(s.y));
            o.Set("r", JVal.Num(s.r));
            o.Set("hp", JVal.Num(s.hp));
            o.Set("maxhp", JVal.Num(s.maxhp));
            arr.arr.Add(o);
        }
        data.Set("structures", arr);
        data.Set("v", JVal.Str(VER));
        data.Set("weapon", JVal.Num(weapon));
        memSave = data; saveInfo = data;
        if (storeOK)
        {
            try { PlayerPrefs.SetString(SKEY, InkJson.Stringify(data)); } catch { }
        }
        if (note) floats.Add(new FloatTxt { scr = true, x = W / 2, y = H - M - 160, txt = "已自动存档", life = 1.3 });
    }

    public JVal loadSaveData()
    {
        if (storeOK)
        {
            foreach (var k in LEGACY)
            {
                try
                {
                    string s = PlayerPrefs.GetString(k, "");
                    if (!string.IsNullOrEmpty(s))
                    {
                        JVal d = InkJson.Parse(s);
                        if (d != null && Truthy(d.Get("stats"))) return d;
                    }
                }
                catch { }
            }
        }
        return memSave;
    }

    public void saveBest()
    {
        if (storeOK) { try { PlayerPrefs.SetString(BKEY, Ns(best)); } catch { } }
    }

    public double loadBest()
    {
        if (storeOK)
        {
            try
            {
                string s = PlayerPrefs.GetString(BKEY, "");
                double v;
                if (!string.IsNullOrEmpty(s) && double.TryParse(s, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out v))
                    return v;
            }
            catch { }
        }
        return 0;
    }

    public string ExportPath()
    {
        return System.IO.Path.Combine(Application.persistentDataPath, "inkbound_save.json");
    }

    public void exportSave()
    {
        if (saveInfo == null) { menuMsg = "暂无存档可导出"; menuMsgT = 2.5; return; }
        try
        {
            string json = InkJson.Stringify(saveInfo);
#if UNITY_WEBGL && !UNITY_EDITOR
            InkFileIO.Download("inkbound_save.json", json);
#else
            System.IO.File.WriteAllText(ExportPath(), json);
#endif
            menuMsg = "存档已导出"; menuMsgT = 3.5;
        }
        catch { menuMsg = "导出失败：当前环境不支持下载"; menuMsgT = 3; }
    }

    public void importSave()
    {
        try
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            InkFileIO.PickFile();
#else
            if (!System.IO.File.Exists(ExportPath())) { menuMsg = "导入失败：存档文件无效"; menuMsgT = 3; return; }
            ImportFromJson(System.IO.File.ReadAllText(ExportPath()));
#endif
        }
        catch { menuMsg = "当前环境不支持选择文件"; menuMsgT = 3; }
    }

    public void ImportFromJson(string txt)
    {
        try
        {
            JVal d = InkJson.Parse(txt);
            JVal sc = d != null ? d.Get("score") : null;
            JVal st = d != null ? d.Get("stats") : null;
            JVal mh = d != null ? d.Get("maxhp") : null;
            if (sc == null || !sc.IsNum || !Truthy(st) || mh == null || !mh.IsNum) throw new Exception("invalid");
            memSave = d; saveInfo = d;
            if (storeOK) { try { PlayerPrefs.SetString(SKEY, InkJson.Stringify(d)); } catch { } }
            menuMsg = "导入成功 · Lv " + Ns(OrNum(d.Get("lvl"), 1)) + " · 得分 " + Ns(sc.num);
            menuMsgT = 4;
        }
        catch { menuMsg = "导入失败：存档文件无效"; menuMsgT = 3; }
    }

    public void loadSettings()
    {
        if (!storeOK) return;
        try
        {
            string txt = PlayerPrefs.GetString(SETKEY, "");
            if (string.IsNullOrEmpty(txt)) return;
            JVal o = InkJson.Parse(txt);
            if (o == null || !o.IsObj) return;
            foreach (var kv in o.obj)
            {
                JVal v = kv.Value;
                switch (kv.Key)
                {
                    case "theme": if (v.kind == JVal.KStr) S.theme = v.str; break;
                    case "quality": if (v.kind == JVal.KStr) S.quality = v.str; break;
                    case "res": if (v.IsNum) S.res = v.num; break;
                    case "decalCap": if (v.IsNum) S.decalCap = v.num; break;
                    case "boil": if (v.IsNum) S.boil = v.num; break;
                    case "shake": if (v.IsNum) S.shake = v.num; break;
                    case "trail": if (v.kind == JVal.KBool) S.trail = v.boolean; break;
                    case "showFps": if (v.kind == JVal.KBool) S.showFps = v.boolean; break;
                    case "btn": if (v.IsNum) S.btn = v.num; break;
                    case "lefty": if (v.kind == JVal.KBool) S.lefty = v.boolean; break;
                    case "autosave": if (v.IsNum) S.autosave = v.num; break;
                    case "vibe": if (v.kind == JVal.KBool) S.vibe = v.boolean; break;
                    case "grid": if (v.kind == JVal.KBool) S.grid = v.boolean; break;
                    case "bossfx": if (v.IsNum) S.bossfx = v.num; break;
                }
            }
        }
        catch { }
    }

    public void saveSettings()
    {
        if (!storeOK) return;
        try
        {
            JVal o = JVal.Obj();
            o.Set("theme", JVal.Str(S.theme));
            o.Set("quality", JVal.Str(S.quality));
            o.Set("res", JVal.Num(S.res));
            o.Set("decalCap", JVal.Num(S.decalCap));
            o.Set("boil", JVal.Num(S.boil));
            o.Set("shake", JVal.Num(S.shake));
            o.Set("trail", JVal.Bool(S.trail));
            o.Set("showFps", JVal.Bool(S.showFps));
            o.Set("btn", JVal.Num(S.btn));
            o.Set("lefty", JVal.Bool(S.lefty));
            o.Set("autosave", JVal.Num(S.autosave));
            o.Set("vibe", JVal.Bool(S.vibe));
            o.Set("grid", JVal.Bool(S.grid));
            o.Set("bossfx", JVal.Num(S.bossfx));
            PlayerPrefs.SetString(SETKEY, InkJson.Stringify(o));
        }
        catch { }
    }

    // ---------------- 初始化 ----------------
    public void resetPlayer()
    {
        P.x = WW() / 2; P.y = HH() / 2; P.r = 12; P.hp = 20; P.maxhp = 20;
        P.inv = 0; P.dashT = 0; P.dashCd = 0; P.fireCd = 0;
        P.trail = new List<TrailPt>();
        P.dx = 1; P.dy = 0; P.vx = 0; P.vy = 0; P.buffRate = 1; P.buffDmg = 0;
        P.stats = new Stats
        {
            shots = 1, frate = 1, dmg = 1, mspd = 1, dcd = 1,
            pierce = 0, bounce = 0, splash = 0, magnet = 90, trate = 1, shp = 1
        };
    }

    public void clearField()
    {
        enemies.Clear(); bullets.Clear(); ebullets.Clear(); parts.Clear(); decals.Clear();
        pickups.Clear(); warns.Clear(); floats.Clear(); structures.Clear(); waves.Clear();
        motes.Clear(); fxRings.Clear(); bossFX = 0;
        blueprint = null; tray = null; hitstop = 0; combo = 0; comboT = 0;
        sticksMove = null; sticksAim = null; mouse.down = false;
        ultCd = new double[] { 0, 0, 0 };
        barrageT = 0; wardT = 0; enemyTS = 1; bossSpawnCD = 0;
    }

    public void newGame()
    {
        score = 0; ink = 60; lvl = 1; xp = 0; skillPts = 0;
        cardChoices = new List<UpgradeDef>(); weapon = 0;
        nextBoss = 800; spawnT = 1.2; saveT = S.autosave != 0 ? S.autosave : 1e9; camClose = false;
        clearField(); resetPlayer(); genScenery();
        bannerT = 1.6; bannerTxt = "墨潮将至 · 落笔迎战";
        mode = "play"; saveGame(false);
    }

    public bool loadGame()
    {
        JVal d = loadSaveData();
        if (d == null) return false;
        clearField(); resetPlayer();
        AssignStats(P.stats, d.Get("stats"));
        lvl = OrNum(d.Get("lvl"), 1);
        xp = OrNum(d.Get("xp"), 0);
        skillPts = OrNum(d.Get("skillPts"), 0);
        P.maxhp = OrNum(d.Get("maxhp"), 20);
        P.hp = Math.Max(10, OrNum(d.Get("hp"), P.maxhp));
        score = OrNum(d.Get("score"), 0);
        ink = OrNum(d.Get("ink"), 0);
        P.x = WW() / 2; P.y = HH() / 2;
        JVal st = d.Get("structures");
        if (st != null && st.IsArr)
        {
            foreach (var s in st.arr)
            {
                if (s == null || !s.IsObj) continue;
                structures.Add(new Structure
                {
                    type = s.Get("type") != null ? s.Get("type").StrOr("") : "",
                    x = OrNum(s.Get("x"), 0),
                    y = OrNum(s.Get("y"), 0),
                    r = OrNum(s.Get("r"), 10),
                    hp = OrNum(s.Get("hp"), 1),
                    maxhp = OrNum(s.Get("maxhp"), 1),
                    cd = 0, a = 0, flash = 0, atkCd = 0
                });
            }
        }
        JVal w = d.Get("weapon");
        if (w != null && w.IsNum && w.num >= 0 && w.num < WEAPONS.Length && lvl >= WEAPONS[(int)Math.Floor(w.num)].unlock)
            weapon = (int)Math.Floor(w.num);
        else weapon = 0;
        genScenery();
        nextBoss = score + 1400; spawnT = 1.8; saveT = S.autosave != 0 ? S.autosave : 1e9; camClose = false;
        cardChoices = new List<UpgradeDef>();
        if (skillPts > 0) rollCards();
        bannerT = 1.6; bannerTxt = "自存档续战";
        mode = "play";
        return true;
    }

    public void revive()
    {
        P.hp = P.maxhp; P.inv = 2.5;
        enemies = new List<Enemy>(); ebullets = new List<EBullet>(); warns = new List<Warn>();
        bullets = new List<Bullet>(); waves = new List<Wave>(); motes = new List<Mote>();
        combo = 0; comboT = 0; hitstop = 0;
        P.x = Math.Max(M + P.r, Math.Min(WW() - M - P.r, P.x));
        P.y = Math.Max(M + P.r, Math.Min(HH() - M - P.r, P.y));
        spawnT = 2.6; nextBoss = Math.Max(nextBoss, score + 1500);
        bannerT = 1.8; bannerTxt = "重 整 旗 鼓";
        splat(P.x, P.y, 18); burst(P.x, P.y, 20);
        mode = "play"; saveGame(true);
    }

    // ---------------- 相机 ----------------
    public void updateCam(double dtr)
    {
        double ww = WW(), hh = HH();
        double fit = Math.Min(W / ww, H / hh);
        double tz = camClose ? Math.Max(1, fit * 1.9) : fit;
        cs += (tz - cs) * (1 - Math.Exp(-9 * Math.Min(0.05, dtr)));
        if (bossIntroT >= 0) cs *= 1 - 0.05 * bossIntroPulse();
        if (!camClose && Math.Abs(cs - fit) < 0.003) cs = fit;
        if (ww * cs <= W) cox = (W - ww * cs) / 2;
        else { cox = W / 2 - P.x * cs; cox = Math.Min(0, Math.Max(W - ww * cs, cox)); }
        if (hh * cs <= H) coy = (H - hh * cs) / 2;
        else { coy = H / 2 - P.y * cs; coy = Math.Min(0, Math.Max(H - hh * cs, coy)); }
    }

    public Vec toWorld(double sx, double sy) { return new Vec { x = (sx - cox) / cs, y = (sy - coy) / cs }; }

    // ---------------- 建造 ----------------
    public bool cellBuildable(double gx, double gy)
    {
        if (gx < 0 || gy < 0 || gx >= gridCols() || gy >= gridRows()) return false;
        Vec c = cellCenter(gx, gy);
        double inset = 40;
        return c.x > M + inset && c.x < WW() - M - inset && c.y > M + inset && c.y < HH() - M - inset;
    }

    public string canPlace(BuildDef b, double gx, double gy)
    {
        if (!cellBuildable(gx, gy)) return "此格不可建造";
        if (ink < b.cost) return "墨量不足";
        Vec c = cellCenter(gx, gy);
        foreach (var s in structures)
        {
            if (s.type == "ally")
            {
                if (Hypot(c.x - s.x, c.y - s.y) < s.r + b.r + 6) return "被墨侍阻挡";
            }
            else
            {
                Vec sc = cellAt(s.x, s.y);
                if (sc.x == gx && sc.y == gy) return "格子已占用";
            }
        }
        if (Hypot(c.x - P.x, c.y - P.y) < b.r + P.r + 8) return "离自身太近";
        foreach (var e in enemies) if (Hypot(c.x - e.x, c.y - e.y) < e.r + b.r + 10) return "被敌人占据";
        return null;
    }

    public void placeBuildAt(double x, double y)
    {
        if (blueprint == null || mode != "play") return;
        BuildDef b = BUILDS[blueprint.Value];
        Vec cell = cellAt(x, y);
        string err = canPlace(b, cell.x, cell.y);
        Vec c = cellCenter(cell.x, cell.y);
        if (err != null) { floats.Add(new FloatTxt { x = x, y = y - 20, txt = err, life = 0.9 }); return; }
        ink -= b.cost;
        double hp = JRound(b.hp * P.stats.shp);
        structures.Add(new Structure { type = b.type, x = c.x, y = c.y, r = b.r, hp = hp, maxhp = hp, cd = 0, a = rand(0, 7), flash = 0, atkCd = 0 });
        splat(c.x, c.y, 8); buzz(12);
    }

    // ---------------- 右下按钮布局 · 无暂停托盘 ----------------
    public Btn dashBtnPos() { return new Btn { x = W - M - 54 * S.btn, y = H - M - 54 * S.btn, r = 38 * S.btn }; }
    public Btn weapBtnPos() { return new Btn { x = W - M - 128 * S.btn, y = H - M - 38 * S.btn, r = 24 * S.btn }; }
    public Btn buildBtnPos() { return new Btn { x = W - M - 128 * S.btn, y = H - M - 96 * S.btn, r = 24 * S.btn }; }
    public Btn zoomBtnPos() { return new Btn { x = W - M - 30 * S.btn, y = H - M - 134 * S.btn, r = 23 * S.btn }; }
    public Btn cancelBtnPos() { return new Btn { x = W - M - 190 * S.btn, y = H - M - 64 * S.btn, r = 21 * S.btn }; }
    public Btn pauseBtnPos() { return new Btn { x = W - M - 22, y = M + (narrowUI() ? 58 : 66), r = 22 }; }

    public Btn ultBtnPos(int i)
    {
        double r = (narrowUI() ? 25 : 29) * S.btn;
        return new Btn { x = M + r + 4 + i * (r * 2 + 12), y = H - M - r - 14, r = r };
    }

    public List<Btn> trayItems()
    {
        var outp = new List<Btn>();
        if (tray == null) return outp;
        int listLen = tray == "weapon" ? WEAPONS.Length : BUILDS.Length;
        double r = (narrowUI() ? 19 : 22) * S.btn, gap = r * 2 + 9;
        double cols = Math.Max(2, Math.Min(listLen, Math.Floor((W - 2 * M - 56) / gap)));
        double rows = Math.Ceiling(listLen / cols);
        double x0 = W - M - 28 * S.btn - r;
        double yb = H - M - 182 * S.btn - r;
        for (int i = 0; i < listLen; i++)
        {
            double c = i % cols, rw = Math.Floor(i / cols);
            outp.Add(new Btn { x = x0 - c * gap, y = yb - (rows - 1 - rw) * gap, r = r });
            outp[outp.Count - 1].w = i;   // 复用 w 字段保存序号
        }
        return outp;
    }

    public RectD trayBox(List<Btn> items)
    {
        double x0 = 1e9, y0 = 1e9, x1 = -1e9, y1 = -1e9;
        foreach (var it in items)
        {
            x0 = Math.Min(x0, it.x - it.r); y0 = Math.Min(y0, it.y - it.r);
            x1 = Math.Max(x1, it.x + it.r); y1 = Math.Max(y1, it.y + it.r);
        }
        return new RectD { x = x0 - 11, y = y0 - 30, w = x1 - x0 + 22, h = y1 - y0 + 52 };
    }

    public RectD skillPanelRect()
    {
        double w = Math.Min(520, W - 2 * M - 16), h = narrowUI() ? 98 : 90;
        double bb = 0;
        foreach (var e in enemies) if (isBoss(e)) bb++;
        return new RectD { x = W / 2 - w / 2, y = M + 56 + bb * 30, w = w, h = h };
    }

    public int skillCardAt(double mx, double my)
    {
        if (skillPts <= 0 || cardChoices.Count == 0) return -1;
        RectD r = skillPanelRect();
        double cw = (r.w - 16) / 3;
        for (int i = 0; i < 3; i++)
        {
            double x = r.x + 4 + i * (cw + 4);
            if (mx >= x && mx <= x + cw && my >= r.y + 4 && my <= r.y + r.h - 4) return i;
        }
        return -1;
    }

    public bool narrowUI() { return W < 860; }

    // ---------------- 泼墨与粒子 ----------------
    public void splat(double x, double y, double size)
    {
        var pts = new List<DecalPt>();
        pts.Add(new DecalPt { x = x, y = y, r = size * rand(0.7, 1), sq = rand(0.6, 1), rot = rand(0, 3) });
        int n = (int)Math.Max(2, Math.Floor((3 + size / 5) * qp().p));
        for (int i = 0; i < n; i++)
        {
            double a = rand(0, 7), d = size * rand(0.8, 2.2);
            pts.Add(new DecalPt { x = x + Math.Cos(a) * d, y = y + Math.Sin(a) * d, r = rand(1.5, size * 0.35), sq = rand(0.5, 1), rot = rand(0, 3) });
        }
        decals.Add(new Decal { pts = pts, a = rand(0.5, 0.8) });
        while (decals.Count > S.decalCap) decals.RemoveAt(0);
    }

    public void burst(double x, double y, double n)
    {
        n = Math.Max(1, JRound(n * qp().p));
        for (int i = 0; i < n; i++)
        {
            double a = rand(0, 7), s = rand(60, 320);
            parts.Add(new Part { x = x, y = y, vx = Math.Cos(a) * s, vy = Math.Sin(a) * s, life = rand(0.25, 0.6), r = rand(1.5, 3.5) });
        }
    }

    public void fxRing(double x, double y, double r0, double r1, double life, double lw)
    {
        if (S.bossfx == 0 && fxRings.Count > 6) return;
        fxRings.Add(new FxRing { x = x, y = y, r0 = r0, r1 = r1, r = r0, t = 0, life = life != 0 ? life : 0.6, lw = lw != 0 ? lw : 5 });
    }

    public void moteBurst(double x, double y, double n, double spd)
    {
        n = JRound(n * qp().p * (S.bossfx != 0 ? S.bossfx : 0.4));
        for (int i = 0; i < n; i++)
        {
            double a = rand(0, 7), s = rand(spd * 0.3, spd);
            motes.Add(new Mote { x = x, y = y, vx = Math.Cos(a) * s, vy = Math.Sin(a) * s, r = rand(1.2, 3.6), life = rand(0.8, 2.2), free = true });
        }
    }

    // ---------------- 刷怪导演 ----------------
    public double normalAlive()
    {
        double n = 0;
        foreach (var e in enemies) if (!isBoss(e)) n++;
        return n + warns.Count;
    }

    public double bossAlive()
    {
        double n = 0;
        foreach (var e in enemies) if (isBoss(e)) n++;
        return n;
    }

    public double dragonAlive()
    {
        double n = 0;
        foreach (var e in enemies) if (e.type == "dragon") n++;
        return n;
    }

    public double[] ringPos(double dmin, double dmax)
    {
        for (int t = 0; t < 18; t++)
        {
            double a = rand(0, 7), d = rand(dmin, dmax);
            double x = P.x + Math.Cos(a) * d, y = P.y + Math.Sin(a) * d;
            x = Math.Max(M + 70, Math.Min(WW() - M - 70, x));
            y = Math.Max(M + 70, Math.Min(HH() - M - 70, y));
            if (Hypot(x - P.x, y - P.y) > 260) return new double[] { x, y };
        }
        return new double[] { WW() / 2, HH() / 2 };
    }

    public void queueSpawn()
    {
        if (normalAlive() >= MAX_NORMAL) return;
        double[] p = ringPos(380, 650);
        double t = curTier();
        var pool = new List<string> { "spiker" };
        if (t >= 1) { pool.Add("mini"); pool.Add("spiker"); }
        if (t >= 2) pool.Add("shooter");
        if (t >= 3) { pool.Add("worm"); pool.Add("shooter"); }
        if (t >= 4) pool.Add("splitter");
        warns.Add(new Warn { x = p[0], y = p[1], t = 0.9, type = pool[(int)Math.Floor(rnd() * pool.Count)] });
    }

    public Enemy makeEnemy(string type, double x, double y)
    {
        double t = curTier();
        double hm = 1 + 0.38 * t, rm = 1 + Math.Min(0.45, 0.05 * t), vm = 1 + 0.3 * t;
        double dbonus = t >= 8 ? 1 : 0;
        var e = new Enemy { type = type, x = x, y = y, t = rnd() * 10, flash = 0, elite = false, kbx = 0, kby = 0, sHit = 0, tier = t, slowF = 1 };
        switch (type)
        {
            case "spiker": e.r = 14 * rm; e.hp = Math.Ceiling(3 * hm); e.spd = 85; e.val = JRound(10 * vm); e.dmg = 2 + dbonus; break;
            case "mini": e.r = 8 * rm; e.hp = Math.Ceiling(1 + t * 0.35); e.spd = 175; e.val = JRound(6 * vm); e.dmg = 1 + (t >= 10 ? 1 : 0); break;
            case "shooter": e.r = 13 * rm; e.hp = Math.Ceiling(4 * hm); e.spd = 75; e.val = JRound(14 * vm); e.dmg = 1 + dbonus; e.ft = rand(1.4, 2.6); e.wind = 0; break;
            case "worm":
                {
                    var segs = new List<Seg>();
                    for (int i = 0; i < 6; i++) segs.Add(new Seg { x = x, y = y });
                    e.r = 12 * rm; e.hp = Math.Ceiling(9 * hm); e.spd = 115; e.val = JRound(22 * vm); e.dmg = 2 + dbonus; e.segs = segs;
                }
                break;
            case "splitter": e.r = 20 * rm; e.hp = Math.Ceiling(6 * hm); e.spd = 55; e.val = JRound(16 * vm); e.dmg = 2 + dbonus; break;
        }
        if (type != "mini" && rnd() < Math.Min(0.2, 0.05 + 0.012 * t))
        {
            e.elite = true; e.hp = Math.Ceiling(e.hp * 3); e.r *= 1.2; e.val *= 3; e.spd *= 1.1; e.dmg += 1;
        }
        e.maxhp = e.hp;
        return e;
    }

    public void bossIntroFX(Enemy e)
    {
        bossIntroStart(e);
        fxRing(e.x, e.y, e.r * 0.6, e.r * 7, 0.85, 7);
        fxRing(e.x, e.y, e.r * 0.4, e.r * 4, 0.55, 3);
        for (int k = 0; k < 6; k++) splat(e.x + rand(-70, 70), e.y + rand(-70, 70), rand(12, 30));
        moteBurst(e.x, e.y, 34, 520);
        shake(16); hitstop = 0.12; buzz(45);
    }

    public void spawnBossWave()
    {
        if (bossSpawnCD > 0) { nextBoss = score + 250; return; }
        if (bossAlive() >= MAX_BOSS) { nextBoss = score + 700; return; }
        double bt = bossTier();
        double count = Math.Max(1, Math.Min(MAX_BOSS - bossAlive(), 1 + Math.Floor(score / 15000)));
        var names = new List<string>();
        bool dragonUsed = dragonAlive() > 0;
        for (int i = 0; i < count; i++)
        {
            double[] p = ringPos(520, 820);
            var pool = new List<string> { "boss" };
            if (lvl >= 10 || score >= 3500) { pool.Add("shot"); pool.Add("shot"); }
            if (lvl >= DRAGON_LV && !dragonUsed) pool.Add("dragon");
            string t = pool[(int)Math.Floor(rnd() * pool.Count)];
            if (t == "dragon") { spawnDragon(p[0], p[1], bt); dragonUsed = true; }
            else if (t == "shot") spawnShotBoss(p[0], p[1], bt);
            else spawnBoss(p[0], p[1], bt);
            names.Add(BOSSNAME[t]);
        }
        nextBoss = score + Math.Max(1400, 2800 - score * 0.03) + count * 600;
        bannerT = 2.2;
        bannerTxt = names.Count > 1 ? ("群 魔 并 至 · " + string.Join("、", names.ToArray())) : (names[0] + " 现 身");
        bossSpawnCD = BOSS_CD;
    }

    public void spawnBoss(double x, double y, double bt)
    {
        double hp = JRound(90 * (1 + 0.45 * bt));
        var e = new Enemy
        {
            type = "boss", x = x, y = y, r = 54 * Math.Min(1.9, 1 + 0.07 * bt), hp = hp, maxhp = hp, spd = 36,
            val = JRound(250 * (1 + 0.4 * bt)), dmg = 3,
            t = 0, flash = 0, t1 = 2.8, t2 = 5, kbx = 0, kby = 0, elite = false, sHit = 0, bt = bt, slowF = 1
        };
        enemies.Add(e); bossIntroFX(e);
    }

    public void spawnDragon(double x, double y, double bt)
    {
        double hp = JRound(300 * (1 + 0.42 * bt));
        var segs = new List<Seg>();
        double r = 32 * Math.Min(1.6, 1 + 0.05 * bt);
        for (int i = 0; i < 14; i++) { segs.Add(new Seg { x = x, y = y, r = Math.Max(7, r) }); r -= 2; }
        var e = new Enemy
        {
            type = "dragon", x = x, y = y, r = 40 * Math.Min(1.6, 1 + 0.05 * bt), hp = hp, maxhp = hp, spd = 92,
            val = JRound(900 * (1 + 0.4 * bt)), dmg = 4,
            t = 0, flash = 0, st = "roam", stT = 0, ta = 1.57, t1 = 2.6, t2 = 5.5, t3 = 7.5, segs = segs, kbx = 0, kby = 0,
            elite = false, sHit = 0, bt = bt, slowF = 1, chT = 0, chDur = 1, chD = 0, chX = x, chY = y, pvD = 0
        };
        enemies.Add(e); bossIntroFX(e); shake(22);
        bannerT = 2.4; bannerTxt = "墨 龙 出 渊";
    }

    public void spawnShotBoss(double x, double y, double bt)
    {
        double hp = JRound(170 * (1 + 0.4 * bt));
        var e = new Enemy
        {
            type = "shot", x = x, y = y, r = 46, hp = hp, maxhp = hp, spd = 76,
            val = JRound(430 * (1 + 0.35 * bt)), dmg = 3,
            t = 0, flash = 0, kbx = 0, kby = 0, elite = false, sHit = 0, bt = bt, slowF = 1,
            aim = 0, ft = 2.2, wind = 0, lead = new Vec { x = x, y = y },
            sw = 12, swWind = 0, sweeping = false, swA = 0, swDone = 0, swCd = 0,
            orb = rnd() < 0.5 ? 1 : -1, t2 = 9
        };
        enemies.Add(e); bossIntroFX(e);
    }

    // ---------------- 预测瞄准 ----------------
    public double predictAim(double sx, double sy, double spd, Vec lead)
    {
        double vx = P.vx, vy = P.vy;
        double sp = Hypot(vx, vy), cap = 330;
        if (sp > cap) { vx = vx / sp * cap; vy = vy / sp * cap; }
        double tx = P.x, ty = P.y;
        for (int k = 0; k < 3; k++)
        {
            double t = Math.Min(2.4, Hypot(tx - sx, ty - sy) / spd);
            tx = P.x + vx * t * 0.92; ty = P.y + vy * t * 0.92;
        }
        tx = Math.Max(M + 12, Math.Min(WW() - M - 12, tx));
        ty = Math.Max(M + 12, Math.Min(HH() - M - 12, ty));
        if (lead != null) { lead.x = tx; lead.y = ty; }
        return Math.Atan2(ty - sy, tx - sx);
    }

    // ---------------- 技能 ----------------
    public UpgradeDef[] UPGRADES;

    void InitUpgrades()
    {
        UPGRADES = new UpgradeDef[]
        {
            new UpgradeDef{n="双锋笔尖",d="墨弹 +1 道",f=s=>s.shots++},
            new UpgradeDef{n="疾书",d="射速 +30%",f=s=>s.frate*=1.3},
            new UpgradeDef{n="重墨",d="墨弹伤害 +1",f=s=>s.dmg++},
            new UpgradeDef{n="飞白身法",d="移速 +15%",f=s=>s.mspd*=1.15},
            new UpgradeDef{n="回锋",d="冲刺冷却 -25%",f=s=>s.dcd*=0.75},
            new UpgradeDef{n="洇染",d="贯穿 +1 敌",f=s=>s.pierce++},
            new UpgradeDef{n="补墨",d="墨心上限+6 回6",f=s=>{P.maxhp+=6;P.hp=Math.Min(P.maxhp,P.hp+6);}},
            new UpgradeDef{n="溅射",d="击杀波及周围",f=s=>s.splash++},
            new UpgradeDef{n="磁石",d="吸附范围 +60%",f=s=>s.magnet*=1.6},
            new UpgradeDef{n="弹墨",d="撞墙反弹 +1",f=s=>s.bounce++},
            new UpgradeDef{n="塔铳",d="塔/弩射速 +30%",f=s=>s.trate*=1.3},
            new UpgradeDef{n="筑基",d="建筑耐久+30%全修",f=s=>{s.shp*=1.3;foreach(var o in structures){o.maxhp=JRound(o.maxhp*1.3);o.hp=o.maxhp;}}},
            new UpgradeDef{n="蓄墨",d="立得 80 墨",f=s=>{ink+=80;}},
        };
    }

    public void rollCards()
    {
        var pool = new List<UpgradeDef>(UPGRADES);
        cardChoices = new List<UpgradeDef>();
        for (int i = 0; i < 3; i++)
        {
            int k = (int)Math.Floor(rnd() * pool.Count);
            cardChoices.Add(pool[k]);
            pool.RemoveAt(k);
        }
    }

    public void pickSkill(int i)
    {
        if (skillPts <= 0 || i < 0 || i >= cardChoices.Count) return;
        cardChoices[i].f(P.stats); skillPts--;
        splat(P.x, P.y, 14); buzz(15);
        if (skillPts > 0) rollCards(); else cardChoices = new List<UpgradeDef>();
        saveGame(true);
    }

    public void gainXp(double v)
    {
        xp += v;
        while (xp >= xpNeed())
        {
            xp -= xpNeed(); lvl++; skillPts++;
            P.hp = Math.Min(P.maxhp, P.hp + 2);
            bannerT = 1.6; bannerTxt = "等 阶 提 升 · Lv " + Ns(lvl);
            shake(4);
            if (cardChoices.Count == 0) rollCards();
            BuildDef nb = null;
            foreach (var b in BUILDS) if (b.unlock == lvl) { nb = b; break; }
            if (nb != null) floats.Add(new FloatTxt { scr = true, x = W / 2, y = H / 2 + 60, txt = "新图纸解锁 · " + nb.n, life = 2 });
            int nw = -1;
            for (int i = 0; i < WEAPONS.Length; i++) if (WEAPONS[i].unlock == lvl) { nw = i; break; }
            if (nw >= 0) floats.Add(new FloatTxt { scr = true, x = W / 2, y = H / 2 + 86, txt = "新械解锁 · " + WEAPONS[nw].n, life = 2 });
            if (lvl == DRAGON_LV) floats.Add(new FloatTxt { scr = true, x = W / 2, y = H / 2 + 112, txt = "渊下有龙 · 墨龙将现", life = 3 });
        }
    }

    // ---------------- 射击 / 大招 ----------------
    public Bullet mkB(double a, double sp, double r, double life, double dmg, double pierce, double bounce, string kind)
    {
        return new Bullet
        {
            x = P.x + Math.Cos(a) * 15, y = P.y + Math.Sin(a) * 15,
            vx = Math.Cos(a) * sp, vy = Math.Sin(a) * sp,
            r = r, life = life, dmg = dmg, pierce = pierce, bounce = bounce, kind = kind, t = 0
        };
    }

    public void shoot()
    {
        WeaponDef wp = WEAPONS[weapon];
        Stats st = P.stats;
        double a = aimA;
        int n = (int)st.shots;
        P.fireCd = wp.rate / (st.frate * (P.buffRate != 0 ? P.buffRate : 1));
        if (wp.id == "brush")
        {
            for (int i = 0; i < n; i++)
            {
                double off = (i - (n - 1) / 2.0) * 0.13;
                bullets.Add(mkB(a + off, 540, 4, 1.6, st.dmg, st.pierce, st.bounce, "brush"));
            }
            shake(1.2);
        }
        else if (wp.id == "scatter")
        {
            int c = 5 + n;
            for (int i = 0; i < c; i++) bullets.Add(mkB(a + rand(-0.28, 0.28), rand(430, 620), 3.5, 0.42, st.dmg, st.pierce, st.bounce, "scatter"));
            shake(3);
        }
        else if (wp.id == "heavy")
        {
            bullets.Add(mkB(a, 330, 9, 1.9, st.dmg + 2, st.pierce + 1, st.bounce, "heavy"));
            shake(4);
        }
        else if (wp.id == "needle")
        {
            bullets.Add(mkB(a + rand(-0.04, 0.04), 980, 2.6, 0.9, Math.Max(1, JRound(st.dmg * 0.7)), st.pierce + 2, 0, "needle"));
            shake(0.6);
        }
        else if (wp.id == "ring")
        {
            int c = Math.Min(3, 1 + (int)Math.Floor(n / 2.0));
            for (int i = 0; i < c; i++)
            {
                double off = (i - (c - 1) / 2.0) * 0.5;
                bullets.Add(mkB(a + off, 520, 7, 2.5, st.dmg + 1, st.pierce + 3, 0, "ring"));
            }
            shake(2);
        }
        else
        {
            for (int i = 0; i < 1 + (int)Math.Floor(n / 3.0); i++)
                bullets.Add(mkB(a + rand(-0.22, 0.22), rand(330, 440), 6, 0.22, Math.Max(1, JRound(st.dmg * 0.6)), 0, 0, "spray"));
            shake(0.4);
        }
    }

    public void tryDash()
    {
        if (mode != "play" || P.dashCd > 0) return;
        P.dashT = 0.16; P.dashCd = 1.5 * P.stats.dcd;
        shake(2); buzz(10);
    }

    public void boom(double x, double y, double rad, double dmg)
    {
        splat(x, y, rad * 0.32); burst(x, y, 18); shake(6); fxRing(x, y, 6, rad * 1.2, 0.35, 3);
        playerDashFx();
        for (int j = enemies.Count - 1; j >= 0; j--)
        {
            if (j >= enemies.Count) continue;
            Enemy e = enemies[j];
            if (e == null) continue;
            if (Hypot(e.x - x, e.y - y) < rad + e.r)
            {
                e.hp -= dmg; e.flash = 0.12; enemyHitFx(e, Math.Atan2(e.y - y, e.x - x));
                double a = Math.Atan2(e.y - y, e.x - x);
                if (!isBoss(e)) { e.kbx += Math.Cos(a) * 220; e.kby += Math.Sin(a) * 220; }
                if (e.hp <= 0) killEnemy(e, j);
            }
        }
    }

    public void castUlt(int i)
    {
        if (mode != "play") return;
        UltDef u = ULTS[i];
        if (ultCd[i] > 0) { floats.Add(new FloatTxt { scr = true, x = W / 2, y = H * 0.66, txt = u.n + " 未成 · 余 " + Ns(Math.Ceiling(ultCd[i])) + " 息", life = 1 }); return; }
        if (ink < u.cost) { floats.Add(new FloatTxt { scr = true, x = W / 2, y = H * 0.66, txt = "墨量不足（需 " + Ns(u.cost) + "）", life = 1 }); return; }
        ink -= u.cost; ultCd[i] = u.cd;
        bannerT = 1.1; bannerTxt = u.n; buzz(30);
        if (i == 0)
        {
            waves.Add(new Wave { x = P.x, y = P.y, r = 24, max = 540, dmg = 14 + JRound(lvl * 1.2), hit = new HashSet<Enemy>() });
            splat(P.x, P.y, 44); burst(P.x, P.y, 44); shake(14); hitstop = 0.1; moteBurst(P.x, P.y, 26, 560);
        }
        else if (i == 1)
        {
            barrageT = 2.2; barCd = 0; barA = rnd() * 7; shake(6);
        }
        else
        {
            wardT = 4.2; P.inv = Math.Max(P.inv, 4.2); shake(4); fxRing(P.x, P.y, 20, 300, 0.6, 4);
            for (int k = ebullets.Count - 1; k >= 0; k--)
                if (Hypot(ebullets[k].x - P.x, ebullets[k].y - P.y) < 420) { burst(ebullets[k].x, ebullets[k].y, 2); ebullets.RemoveAt(k); }
        }
    }

    // ---------------- 命中判定 ----------------
    public bool enemyHitP(Enemy e)
    {
        if (Hypot(e.x - P.x, e.y - P.y) < e.r + P.r) return true;
        if (e.type == "worm" && e.segs != null) foreach (var s in e.segs) if (Hypot(s.x - P.x, s.y - P.y) < 10 + P.r) return true;
        if (e.type == "dragon" && e.segs != null) foreach (var s in e.segs) if (Hypot(s.x - P.x, s.y - P.y) < s.r + P.r) return true;
        return false;
    }

    public bool enemyHitB(Enemy e, Bullet b)
    {
        if (e.type == "dragon" || e.type == "shot") return Hypot(e.x - b.x, e.y - b.y) < e.r + b.r;
        if (Hypot(e.x - b.x, e.y - b.y) < e.r + b.r) return true;
        if (e.type == "worm" && e.segs != null) foreach (var s in e.segs) if (Hypot(s.x - b.x, s.y - b.y) < 10 + b.r) return true;
        return false;
    }

    // 单次伤害上限：最大墨心的 18%，杜绝暴毙
    public double capDmg(double d)
    {
        return Math.Max(1, Math.Min(JRound(d), Math.Max(2, Math.Ceiling(P.maxhp * 0.18))));
    }

    public void hurtPlayer(double dmg, double sx, double sy)
    {
        if (P.inv > 0 || P.dashT > 0 || wardT > 0) return;
        dmg = capDmg(dmg);
        P.hp -= dmg; P.inv = 1.0; combo = 0; comboT = 0;
        hitstop = 0.14; shake(8 + dmg * 2); buzz(40);
        splat(P.x, P.y, 12 + dmg * 2); burst(P.x, P.y, 12 + dmg * 2);
        floats.Add(new FloatTxt { x = P.x, y = P.y - 20, txt = "-" + Ns(dmg), life = 0.8 });
        double a = Math.Atan2(P.y - sy, P.x - sx);
        playerHurtFx(a);
        mvP(P, Math.Cos(a) * 28, Math.Sin(a) * 28);
        if (P.hp <= 0)
        {
            mode = "over"; best = Math.Max(best, score); saveBest();
            for (int k = 0; k < 8; k++) splat(P.x + rand(-50, 50), P.y + rand(-50, 50), rand(10, 30));
            shake(22);
        }
    }

    public void killEnemy(Enemy e, int i)
    {
        if (i >= 0 && i < enemies.Count) enemies.RemoveAt(i);
        combo++; comboT = 3;
        double gain = JRound(e.val * (1 + Math.Min(combo, 25) * 0.1));
        score += gain;
        ink += Math.Max(1, JRound(e.val / 4));
        gainXp(JRound(e.val * 0.6));
        floats.Add(new FloatTxt { x = e.x, y = e.y - e.r, txt = "+" + Ns(gain), life = 0.9 });
        splat(e.x, e.y, e.r * 1.05); burst(e.x, e.y, 10 + Math.Floor(e.r / 2)); deathFx(e);
        if ((e.type == "worm" || e.type == "dragon") && e.segs != null) foreach (var s in e.segs) splat(s.x, s.y, 7);
        if (e.type == "splitter")
        {
            double room = Math.Max(0, MAX_NORMAL - normalAlive());
            for (int k = 0; k < Math.Min(3, room); k++)
                enemies.Add(makeEnemy("mini", e.x + rand(-16, 16), e.y + rand(-16, 16)));
        }
        if (e.elite || isBoss(e) || rnd() < 0.05)
            pickups.Add(new Pickup { x = e.x, y = e.y, kind = "heart", vx = rand(-40, 40), vy = rand(-40, 40) });
        else if (rnd() < 0.5)
            pickups.Add(new Pickup { x = e.x, y = e.y, kind = "ink", vx = rand(-70, 70), vy = rand(-70, 70) });
        if (P.stats.splash > 0)
        {
            for (int j = enemies.Count - 1; j >= 0; j--)
            {
                if (j >= enemies.Count) continue;
                Enemy o = enemies[j];
                if (o == null) continue;
                if (Hypot(o.x - e.x, o.y - e.y) < 95)
                {
                    o.hp -= P.stats.splash; o.flash = 0.1; enemyHitFx(o, Math.Atan2(o.y - e.y, o.x - e.x));
                    if (o.hp <= 0) killEnemy(o, j);
                }
            }
            burst(e.x, e.y, 14);
        }
        shake(3);
        if (isBoss(e))
        {
            shake(24); hitstop = 0.34;
            fxRing(e.x, e.y, e.r, e.r * 9, 1, 8);
            fxRing(e.x, e.y, e.r * 0.5, e.r * 5, 0.6, 4);
            moteBurst(e.x, e.y, 48, 700);
            for (int k = 0; k < 8; k++) splat(e.x + rand(-70, 70), e.y + rand(-70, 70), rand(14, 34));
            floats.Add(new FloatTxt { x = e.x, y = e.y - e.r - 20, txt = BOSSNAME[e.type] + " 已 诛", life = 2.2 });
            if (e.type == "dragon" && e.segs != null)
            {
                foreach (var s in e.segs) splat(s.x + rand(-20, 20), s.y + rand(-20, 20), rand(12, 26));
                for (int k = 0; k < 2; k++) pickups.Add(new Pickup { x = e.x + rand(-30, 30), y = e.y + rand(-30, 30), kind = "heart", vx = rand(-60, 60), vy = rand(-60, 60) });
            }
            saveGame(true);
        }
    }

    public void mineBoom(Structure s) { s.hp = 0; boom(s.x, s.y, 110, 12); shake(8); }

    // ---------------- 墨气粒子（BOSS 环节） ----------------
    public List<Enemy> bossList()
    {
        var a = new List<Enemy>();
        foreach (var e in enemies) if (isBoss(e)) a.Add(e);
        return a;
    }

    public void updateMotes(double dt, List<Enemy> bl)
    {
        double want = bl.Count > 0 ? JRound((40 + 16 * bl.Count) * qp().p * S.bossfx) : 0;
        double field = 0;
        foreach (var m in motes) if (!m.free) field++;
        while (field < want)
        {
            Enemy b = bl[(int)Math.Floor(rnd() * bl.Count)];
            double a = rand(0, 7), d = rand(150, 460);
            motes.Add(new Mote { x = b.x + Math.Cos(a) * d, y = b.y + Math.Sin(a) * d, vx = 0, vy = 0, r = rand(1.2, 3.4), life = rand(3, 9), free = false });
            field++;
        }
        for (int i = motes.Count - 1; i >= 0; i--)
        {
            Mote m = motes[i];
            m.life -= dt;
            if (m.life <= 0) { motes.RemoveAt(i); continue; }
            if (!m.free)
            {
                if (bl.Count == 0) { m.free = true; m.life = Math.Min(m.life, 0.8); }
                else
                {
                    Enemy b = bl[0];
                    double bd = 1e18;
                    foreach (var e in bl)
                    {
                        double d2 = (e.x - m.x) * (e.x - m.x) + (e.y - m.y) * (e.y - m.y);
                        if (d2 < bd) { bd = d2; b = e; }
                    }
                    double d = Math.Sqrt(bd);
                    if (d == 0) d = 1;
                    double ax = (b.x - m.x) / d, ay = (b.y - m.y) / d;
                    double shell = b.r + 70;
                    double pull = d > shell ? 190 : -300;
                    m.vx += (ax * pull - ay * 220) * dt;
                    m.vy += (ay * pull + ax * 220) * dt;
                }
            }
            double pdx = m.x - P.x, pdy = m.y - P.y, pd = Hypot(pdx, pdy);
            if (pd == 0) pd = 1;
            if (pd < 140)
            {
                double f = (1 - pd / 140) * (P.dashT > 0 ? 1900 : 200);
                m.vx += pdx / pd * f * dt; m.vy += pdy / pd * f * dt;
            }
            m.vx *= Math.Pow(0.22, dt); m.vy *= Math.Pow(0.22, dt);
            m.x += m.vx * dt; m.y += m.vy * dt;
        }
        if (motes.Count > 420) motes.RemoveRange(0, motes.Count - 420);
    }
}