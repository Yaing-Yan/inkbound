// 界面部分：首页、暂停、结算、设置、更新日志、HUD、托盘、首页生灵。
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class MenuBtns { public bool wide; public RectD cont, start, exp, imp, log, set; public double bottom; }
public class OverBtns { public RectD cont, restart, menu; }
public class PauseBtns { public RectD resume, set, save, menu; }

public partial class InkGame
{
    public double screenW = 0, screenH = 0;
    public void resizeScreen() { resize(screenW, screenH); }

    static string F2(double v) { return v.ToString("F2", CultureInfo.InvariantCulture); }

    // ---------------- 设置界面 ----------------
    public List<SetRow> SETROWS = new List<SetRow>();

    void InitSetRows()
    {
        SETROWS = new List<SetRow>
        {
            new SetRow{n="昼夜主题",get=()=>{ if(S.theme=="auto") return "随系统"; if(S.theme=="light") return "素纸（昼）"; if(S.theme=="dark") return "夜墨（夜）"; return S.theme; },
                tap=()=>{S.theme=S.theme=="auto"?"light":(S.theme=="light"?"dark":"auto");applyTheme();},d="默认跟随系统昼夜"},
            new SetRow{n="画质",get=()=>{ if(S.quality=="high") return "精"; if(S.quality=="med") return "中"; if(S.quality=="low") return "简"; return S.quality; },
                tap=()=>{S.quality=S.quality=="high"?"med":(S.quality=="med"?"low":"high");makeGrain();mlife=new List<MLife>();},d="粒子与纸纹密度"},
            new SetRow{n="BOSS墨气",get=()=>S.bossfx>=1?"盛":(S.bossfx>0?"淡":"关"),
                tap=()=>{S.bossfx=S.bossfx>=1?0.5:(S.bossfx>0?0:1);},d="强敌粒子、墨雨与暗角"},
            new SetRow{n="渲染倍率",get=()=>F2(S.res)+"×",
                tap=()=>{S.res=S.res>=1?0.85:(S.res>=0.85?0.7:1);resizeScreen();},d="降低可显著提帧"},
            new SetRow{n="墨渍上限",get=()=>Ns(S.decalCap)+" 片",
                tap=()=>{S.decalCap=S.decalCap>=200?60:(S.decalCap>=150?200:(S.decalCap>=100?150:100));},d="场上残留墨迹数量"},
            new SetRow{n="抖笔",get=()=>S.boil!=0?(S.boil>=9?"活":"缓"):"静",
                tap=()=>{S.boil=S.boil>=9?4:(S.boil>=4?0:9);},d="手绘线条颤动频率"},
            new SetRow{n="震屏",get=()=>S.shake!=0?(S.shake>=1?"强":"弱"):"关",
                tap=()=>{S.shake=S.shake>=1?0.5:(S.shake>0?0:1);}},
            new SetRow{n="拖影",get=()=>S.trail?"开":"关",tap=()=>{S.trail=!S.trail;}},
            new SetRow{n="帧率显示",get=()=>S.showFps?"开":"关",tap=()=>{S.showFps=!S.showFps;}},
            new SetRow{n="触键大小",get=()=>S.btn==0.85?"小":(S.btn==1?"中":(S.btn==1.2?"大":"中")),
                tap=()=>{S.btn=S.btn>=1.2?0.85:(S.btn>=1?1.2:1);}},
            new SetRow{n="左手模式",get=()=>S.lefty?"开":"关",tap=()=>{S.lefty=!S.lefty;},d="左右摇杆互换"},
            new SetRow{n="建造网格",get=()=>S.grid?"显示":"隐藏",tap=()=>{S.grid=!S.grid;}},
            new SetRow{n="自动存档",get=()=>S.autosave!=0?(Ns(S.autosave)+" 息"):"关",
                tap=()=>{S.autosave=S.autosave==20?60:(S.autosave==60?0:20);saveT=S.autosave!=0?S.autosave:1e9;}},
            new SetRow{n="触感震动",get=()=>S.vibe?"开":"关",tap=()=>{S.vibe=!S.vibe;buzz(20);}},
        };
    }

    public RectD setBackBtn() { return new RectD { x = M, y = M, w = 76, h = 40 }; }

    public RectD setRowRect(int i)
    {
        double w = Math.Min(620, W - 2 * M), rh = 52;
        return new RectD { x = W / 2 - w / 2, y = M + 70 + i * rh - view.y, w = w, h = rh - 6 };
    }

    public void drawSettings()
    {
        ctx.fillStyle = INK; ctx.strokeStyle = INK;
        double cH = H - M - 80;
        view.max = Math.Max(0, SETROWS.Count * 52 - cH);
        view.y = Math.Max(0, Math.Min(view.max, view.y));
        ctx.textAlign = 0; font(Math.Min(30, W * 0.07), 700);
        ctx.FillText("设  置", (float)(M + 96), (float)(M + 30));
        font(12); ctx.globalAlpha = 0.55f;
        ctx.FillText("仅关体验与性能，不涉玩法", (float)(M + 96), (float)(M + 50));
        ctx.globalAlpha = 1f;
        RectD bk = setBackBtn();
        ctx.lineWidth = 2f; sRect(bk.x, bk.y, bk.w, bk.h, 2, 3);
        ctx.textAlign = 1; font(16, 700); ctx.FillText("返 回", (float)(bk.x + bk.w / 2), (float)(bk.y + 26));
        ctx.Save();
        ctx.BeginPath(); ctx.Rect(0f, (float)(M + 66), (float)W, (float)(cH + 6)); ctx.Clip();
        for (int i = 0; i < SETROWS.Count; i++)
        {
            RectD r = setRowRect(i);
            SetRow it = SETROWS[i];
            if (r.y > H || r.y + r.h < M + 60) continue;
            ctx.globalAlpha = 0.9f; ctx.lineWidth = 1.4f;
            sRect(r.x, r.y, r.w, r.h, 1.4, i * 7);
            ctx.textAlign = 0; font(17, 700);
            ctx.FillText(it.n, (float)(r.x + 14), (float)(r.y + r.h / 2 + 6));
            if (it.d != null)
            {
                font(11); ctx.globalAlpha = 0.5f;
                ctx.FillText(it.d, (float)(r.x + 14 + ctx.MeasureText(it.n) + 70), (float)(r.y + r.h / 2 + 6));
                ctx.globalAlpha = 0.9f;
            }
            ctx.textAlign = 2; font(17, 700);
            ctx.FillText(it.get(), (float)(r.x + r.w - 16), (float)(r.y + r.h / 2 + 6));
            ctx.globalAlpha = 1f;
        }
        ctx.Restore();
        if (view.max > 0)
        {
            ctx.globalAlpha = 0.3f;
            double bh = Math.Max(30, cH * cH / (cH + view.max));
            ctx.FillRect((float)(W - M + 2), (float)(M + 70 + (cH - bh) * (view.y / view.max)), 3f, (float)bh);
            ctx.globalAlpha = 1f;
        }
        ctx.textAlign = 1; font(12); ctx.globalAlpha = 0.45f;
        ctx.FillText(touchMode ? "点行切换 · 上下拖动可滚" : "点行切换 · 滚轮滚动 · Esc 返回", (float)(W / 2), (float)(H - 12));
        ctx.globalAlpha = 1f;
    }

    // ---------------- 更新日志 ----------------
    public static readonly LogItem[] CHANGELOG = new LogItem[]
    {
        new LogItem{h="Unity 转译版"},
        new LogItem{p="〈墨界·墨潮篇〉自网页一版逐字转译为 Unity 工程，文案、数值、玩法、界面与存档格式一概未改。"},
        new LogItem{hr=true},
        new LogItem{s="甲 · 四端同出"},
        new LogItem{li="同一工程编译出 WebGL、iOS、Android、Linux 四版，画面与手感皆如网页版。"},
        new LogItem{s="乙 · 墨字如初"},
        new LogItem{li="随包内置开源楷体「霞鹜文楷」，各端皆得同一笔意，不复因系统缺字而走样。"},
        new LogItem{s="丙 · 存档相通"},
        new LogItem{li="设置与存档仍用旧键旧式；导出、导入之 JSON 与网页版相同，可互相通用。"},
        new LogItem{s="丁 · 其余细务"},
        new LogItem{li="触屏、鼠标、键盘、滚轮皆如网页版；失焦不冻结，昼夜主题可随系统或自行设定。"},
        new LogItem{hr=true},
        new LogItem{h=VER},
        new LogItem{p="〈墨界·墨潮篇〉修笔录 —— 平沙无碍，三尊并立。"},
        new LogItem{hr=true},
        new LogItem{s="一 · 换械选筑，不再停笔"},
        new LogItem{li="撤去全屏面板：右下「械」「筑」二印一按即展半透托盘，边打边选，战局分毫不停。"},
        new LogItem{li="托盘依屏宽自动折行，右起向左、由下向上排列；所选者加粗描边，墨量不足者暗淡，未解锁者标其等阶。"},
        new LogItem{li="鼠标可悬停看名与释义；滚轮亦可循环换械；F 换械、B 开图纸、Esc 收托盘。"},
        new LogItem{li="图纸选定后托盘常驻，连筑数座不必重开；执械选定即收，还画面于战场。"},
        new LogItem{s="二 · 墨龙出渊，收势而止"},
        new LogItem{li="墨龙不再随处现身：须行者臻至 Lv45 方启渊门，且同场只此一条，绝无双龙。"},
        new LogItem{li="狂暴冲刺改作三段非线性（起势—疾冲—收势），末段自行减速，稳稳停住。"},
        new LogItem{li="冲刺前以射线量地，落点预留八十步余量，故其止于半途，不复撞壁。"},
        new LogItem{li="锁定之际画出落点朱印，看得清、躲得开；刹住时炸开墨环与飞屑。"},
        new LogItem{s="三 · 新尊 · 射者"},
        new LogItem{li="形如寻常射手而巨数倍，三棱之身、外绕游丝。"},
        new LogItem{li="常态三连点射，弹道取「预判之位」而非当下之位——依行者速度反复迭代求解，蓄力时更以准星示之。"},
        new LogItem{li="每三十息蓄一环射：环绕一周，旋泼整整一圈投掷物；此圈之伤，止常规六成。"},
        new LogItem{s="四 · 伤害不随等阶暴涨"},
        new LogItem{li="诸尊接触与弹幕之伤改为定数（墨瞳三、墨龙四、射者三，弹二），不再随得分层阶层层加码。"},
        new LogItem{li="另设通例：单次所受之伤不逾墨心上限一成八，纵有疏漏亦无瞬殁之厄。"},
        new LogItem{li="同场强敌由五降三，弹幕密度略减，喘息之机稍复。"},
        new LogItem{s="五 · 尽去地形之碍"},
        new LogItem{li="崎岖岩岸尽数撤去，四界坦荡，走位无阻，子弹通行。"},
        new LogItem{li="另生远山墨渍与芦苇点景以充画意——只入眼，不阻身。"},
        new LogItem{s="六 · 首页重排"},
        new LogItem{li="背景自生半透之生灵：墨虫、墨龙、射手、孤点，各循其道游走不息，遇界自转。"},
        new LogItem{li="宽屏左题右榜、窄屏上题下榜；另添「墨潮」印章与鼠标悬停微光。"},
        new LogItem{s="七 · 强敌之际，墨气盈野"},
        new LogItem{li="墨气浮游：数十点墨尘绕尊而旋，聚散有序。"},
        new LogItem{li="可互动：行者疾冲穿行，墨尘四散；击中强敌，反溅墨屑；诸尊陨落，墨气炸列成环。"},
        new LogItem{li="另添旋转墨晕、墨雨细丝、随残血加速的呼吸暗角与多重冲击波环。"},
        new LogItem{li="凡此皆可于设置「BOSS墨气」中调作盛／淡／关，以顾旧机。"},
        new LogItem{s="八 · 其余细务"},
        new LogItem{li="新增「BOSS墨气」一档设置；暂停页改列强敌数目。"},
        new LogItem{li="存档格式如故，旧档可直接续战；地形之种既废，不再写入。"},
        new LogItem{li="强敌血条旁标其态：蓄环／环射／锁定／疾冲／狂暴，一望而知。"},
        new LogItem{hr=true},
        new LogItem{p="—— 笔未干，潮未平。愿君落笔从容。"},
    };

    public List<LogLine> logLay = null;
    public double logW = 0;

    public List<LogLine> logLayout()
    {
        double pad = M + 16, maxw = Math.Min(720, W - 2 * pad);
        if (logLay != null && logW == W) return logLay;
        var outp = new List<LogLine>();
        double y = 0;
        foreach (var it in CHANGELOG)
        {
            if (it.h != null) { y += 40; outp.Add(new LogLine { t = it.h, y = y, f = Math.Min(28, W * 0.065), b = 700 }); y += 10; }
            else if (it.s != null) { y += 32; outp.Add(new LogLine { t = it.s, y = y, f = 18, b = 700 }); y += 4; }
            else if (it.hr) { y += 16; outp.Add(new LogLine { hr = true, y = y }); y += 10; }
            else
            {
                string txt = (it.li != null ? "· " : "") + (it.p ?? it.li);
                font(15, 500);
                var lines = new List<string>();
                string line = "";
                double lim = maxw - (it.li != null ? 14 : 0);
                foreach (char ch in txt)
                {
                    if (ctx.MeasureText(line + ch) > lim) { lines.Add(line); line = ch.ToString(); }
                    else line += ch;
                }
                if (line.Length > 0) lines.Add(line);
                foreach (var l in lines) { y += 23; outp.Add(new LogLine { t = l, y = y, f = 15, b = 500, ind = it.li != null ? 14 : 0 }); }
                y += 8;
            }
        }
        logLay = outp; logW = W;
        logMaxW = maxw; logPad = pad; logH = y + 40;
        return logLay;
    }

    double logMaxW = 0, logPad = 0, logH = 0;

    public void drawLog()
    {
        List<LogLine> lay = logLayout();
        ctx.fillStyle = INK; ctx.strokeStyle = INK;
        double top = M + 62, cH = H - top - M - 8;
        view.max = Math.Max(0, logH - cH);
        view.y = Math.Max(0, Math.Min(view.max, view.y));
        ctx.textAlign = 0; font(Math.Min(26, W * 0.06), 700);
        ctx.FillText("更 新 日 志", (float)(M + 96), (float)(M + 30));
        RectD bk = setBackBtn();
        ctx.lineWidth = 2f; sRect(bk.x, bk.y, bk.w, bk.h, 2, 3);
        ctx.textAlign = 1; font(16, 700); ctx.FillText("返 回", (float)(bk.x + bk.w / 2), (float)(bk.y + 26));
        ctx.Save();
        ctx.BeginPath(); ctx.Rect(0f, (float)(top - 6), (float)W, (float)(cH + 10)); ctx.Clip();
        ctx.textAlign = 0;
        foreach (var it in lay)
        {
            double yy = top + it.y - view.y;
            if (yy < top - 40 || yy > H + 20) continue;
            if (it.hr)
            {
                ctx.globalAlpha = 0.4f; ctx.lineWidth = 1.5f;
                sLine(logPad, yy, logPad + logMaxW, yy, 2, yy * 0.11);
                ctx.globalAlpha = 1f; continue;
            }
            font(it.f, it.b);
            ctx.globalAlpha = it.b == 700 ? 1f : 0.85f;
            ctx.FillText(it.t, (float)(logPad + it.ind), (float)yy);
            ctx.globalAlpha = 1f;
        }
        ctx.Restore();
        if (view.max > 0)
        {
            ctx.globalAlpha = 0.3f;
            double bh = Math.Max(30, cH * cH / (cH + view.max));
            ctx.FillRect((float)(W - M + 2), (float)(top + (cH - bh) * (view.y / view.max)), 3f, (float)bh);
            ctx.globalAlpha = 1f;
        }
        ctx.textAlign = 1; font(12); ctx.globalAlpha = 0.45f;
        ctx.FillText(touchMode ? "上下拖动可滚 · 点「返回」回首页" : "滚轮滚动 · Esc 返回", (float)(W / 2), (float)(H - 10));
        ctx.globalAlpha = 1f;
    }

    // ---------------- 首页：半透明生物活背景 ----------------
    public MLife newMLife()
    {
        string[] kinds = { "spiker", "mini", "worm", "dragon", "shooter", "blob", "splitter" };
        string k = kinds[(int)Math.Floor(rnd() * kinds.Length)];
        var o = new MLife
        {
            k = k, x = rand(0, W), y = rand(0, H), a = rand(0, 7), t = rand(0, 99),
            sp = rand(13, 44) * (k == "dragon" ? 1.7 : 1), wob = rand(0.3, 1.2),
            r = k == "dragon" ? rand(20, 32) : (k == "worm" ? rand(9, 15) : rand(7, 22)),
            al = rand(0.06, 0.19)
        };
        if (k == "worm" || k == "dragon")
        {
            int n = k == "dragon" ? 12 : 7;
            for (int i = 0; i < n; i++) o.segs.Add(new Seg { x = o.x, y = o.y, r = Math.Max(3, o.r * (1 - (double)i / (n + 3))) });
        }
        return o;
    }

    public void initMenuLife()
    {
        mlife = new List<MLife>();
        int n = (int)Math.Max(5, JRound(11 * qp().p) + 3);
        for (int i = 0; i < n; i++) mlife.Add(newMLife());
    }

    public void updateMenuLife(double dt)
    {
        if (mlife.Count == 0) initMenuLife();
        double pad = 140;
        foreach (var o in mlife)
        {
            o.t += dt;
            o.a += Math.Sin(o.t * o.wob) * dt * 0.85;
            o.x += Math.Cos(o.a) * o.sp * dt; o.y += Math.Sin(o.a) * o.sp * dt;
            bool jump = false;
            if (o.x < -pad) { o.x = W + pad; jump = true; }
            else if (o.x > W + pad) { o.x = -pad; jump = true; }
            if (o.y < -pad) { o.y = H + pad; jump = true; }
            else if (o.y > H + pad) { o.y = -pad; jump = true; }
            if (jump) foreach (var s in o.segs) { s.x = o.x; s.y = o.y; }
            if (o.segs.Count > 0)
            {
                double px = o.x, py = o.y;
                double gd = o.k == "dragon" ? 18 : 11;
                foreach (var s in o.segs)
                {
                    double dx = px - s.x, dy = py - s.y, d = Hypot(dx, dy);
                    if (d == 0) d = 1;
                    if (d > gd) { s.x += dx / d * (d - gd); s.y += dy / d * (d - gd); }
                    px = s.x; py = s.y;
                }
            }
        }
    }

    public void drawMenuLife()
    {
        foreach (var o in mlife)
        {
            ctx.globalAlpha = (float)o.al;
            ctx.strokeStyle = INK; ctx.fillStyle = INK; ctx.lineWidth = 2f;
            double a = o.a;
            if (o.k == "blob")
            {
                ctx.BeginPath(); ctx.Ellipse((float)o.x, (float)o.y, (float)o.r, (float)(o.r * 0.66), (float)a, 0f, 7f); ctx.Fill();
                ctx.globalAlpha = (float)(o.al * 0.7);
                ctx.BeginPath(); ctx.Ellipse((float)(o.x + o.r * 0.9), (float)(o.y - o.r * 0.4), (float)(o.r * 0.3), (float)(o.r * 0.24), (float)a, 0f, 7f); ctx.Fill();
            }
            else if (o.k == "spiker" || o.k == "splitter")
            {
                sCircle(o.x, o.y, o.r, 2.4, o.t);
                for (int k = 0; k < 8; k++)
                {
                    double aa = o.t * 0.7 + k / 8.0 * Math.PI * 2;
                    sLine(o.x + Math.Cos(aa) * o.r, o.y + Math.Sin(aa) * o.r,
                          o.x + Math.Cos(aa) * (o.r + 8), o.y + Math.Sin(aa) * (o.r + 8), 1, k);
                }
                if (o.k == "splitter") { ctx.lineWidth = 1.4f; sCircle(o.x, o.y, o.r * 0.5, 2, o.t + 4); }
            }
            else if (o.k == "mini")
            {
                sCircle(o.x, o.y, o.r, 1.6, o.t); fillCircle(o.x, o.y, 2);
            }
            else if (o.k == "shooter")
            {
                var p = new double[3][];
                foreach (var off in new double[] { 0, 2.5, -2.5 })
                {
                    int idx = off == 0 ? 0 : (off > 0 ? 1 : 2);
                    p[idx] = new double[] { o.x + Math.Cos(a + off) * o.r, o.y + Math.Sin(a + off) * o.r };
                }
                sLine(p[0][0], p[0][1], p[1][0], p[1][1], 1.6, o.t);
                sLine(p[1][0], p[1][1], p[2][0], p[2][1], 1.6, o.t + 3);
                sLine(p[2][0], p[2][1], p[0][0], p[0][1], 1.6, o.t + 7);
            }
            else
            {
                for (int i = o.segs.Count - 1; i >= 0; i--)
                {
                    Seg s = o.segs[i];
                    ctx.lineWidth = 1.6f; sCircle(s.x, s.y, s.r, 1.8, i * 3 + o.t);
                }
                ctx.lineWidth = 2f; sCircle(o.x, o.y, o.r, 2.2, o.t);
                if (o.k == "dragon")
                {
                    hatchCircle(o.x, o.y, o.r, 8);
                    sLine(o.x + Math.Cos(a + 2.4) * o.r, o.y + Math.Sin(a + 2.4) * o.r,
                          o.x + Math.Cos(a + 2.7) * (o.r + 18), o.y + Math.Sin(a + 2.7) * (o.r + 18), 2, 1);
                    sLine(o.x + Math.Cos(a - 2.4) * o.r, o.y + Math.Sin(a - 2.4) * o.r,
                          o.x + Math.Cos(a - 2.7) * (o.r + 18), o.y + Math.Sin(a - 2.7) * (o.r + 18), 2, 2);
                }
            }
        }
        ctx.globalAlpha = 1f;
    }

    public MenuBtns menuBtns()
    {
        bool wide = W >= 880;
        double w = wide ? Math.Min(340, W * 0.34) : Math.Min(400, W - 52);
        double x = wide ? W - M - 44 - w : W / 2 - w / 2;
        int rows = saveInfo != null ? 5 : 4;
        double rowH = Math.Min(54, Math.Max(36, ((wide ? H * 0.66 : H * 0.44)) / rows - 9));
        double gap = rowH * 0.22;
        double total = rows * rowH + (rows - 1) * gap;
        double y = wide ? H / 2 - total / 2 + 8 : H - M - total - 22;
        var b = new MenuBtns { wide = wide };
        if (saveInfo != null) { b.cont = new RectD { x = x, y = y, w = w, h = rowH }; y += rowH + gap; }
        b.start = new RectD { x = x, y = y, w = w, h = rowH }; y += rowH + gap;
        double hw = (w - 10) / 2;
        b.exp = new RectD { x = x, y = y, w = hw, h = rowH };
        b.imp = new RectD { x = x + hw + 10, y = y, w = hw, h = rowH }; y += rowH + gap;
        b.log = new RectD { x = x, y = y, w = w, h = rowH }; y += rowH + gap;
        b.set = new RectD { x = x, y = y, w = w, h = rowH };
        b.bottom = y + rowH;
        return b;
    }

    public void drawSeal(double x, double y, double s)
    {
        ctx.Save();
        ctx.Translate((float)x, (float)y); ctx.Rotate(-0.06f);
        ctx.strokeStyle = INK; ctx.fillStyle = INK; ctx.lineWidth = 3f;
        ctx.globalAlpha = 0.85f;
        sRect(-s / 2, -s / 2, s, s, 2.4, 9);
        ctx.textAlign = 1; font(s * 0.4, 700);
        ctx.FillText("墨", 0f, (float)(-s * 0.04));
        ctx.FillText("潮", 0f, (float)(s * 0.4));
        ctx.globalAlpha = 1f; ctx.Restore();
    }

    public void drawMenu()
    {
        MenuBtns b = menuBtns();
        bool wide = b.wide;
        ctx.fillStyle = INK; ctx.strokeStyle = INK;
        // —— 题名 ——
        double tx = wide ? M + 52 : W / 2, ty = wide ? H * 0.46 : H * 0.27;
        ctx.textAlign = wide ? 0 : 1;
        double fs = Math.Min(wide ? 150 : 112, wide ? W * 0.26 : W * 0.32);
        font(fs, 700);
        ctx.globalAlpha = 0.16f; ctx.FillText("墨 界", (float)(tx + 8), (float)(ty + 7));
        ctx.globalAlpha = 1f; ctx.FillText("墨 界", (float)tx, (float)ty);
        double twd = ctx.MeasureText("墨 界");
        ctx.lineWidth = 3.4f;
        if (wide) sLine(tx, ty + 26, tx + twd * 0.98, ty + 26, 3.4, 2);
        else sLine(W / 2 - twd / 2, ty + 26, W / 2 + twd / 2, ty + 26, 3.4, 2);
        font(Math.Min(21, W / 23), 700); ctx.globalAlpha = 0.82f;
        ctx.FillText("INKBOUND · 墨 潮 篇", (float)tx, (float)(ty + 58));
        font(13); ctx.globalAlpha = 0.5f;
        ctx.FillText(VER, (float)tx, (float)(ty + 80));
        ctx.globalAlpha = 0.62f; font(Math.Min(14, W / 30));
        string[] tips = touchMode
            ? new[] { "左半屏移动 · 右半屏瞄准", "右下「械」「筑」可即时切换，不停战局", "左下三印为大招 · Lv45 后墨龙出渊" }
            : new[] { "WASD 移动 · 鼠标射击 · 空格冲刺", "F/滚轮换械 · B 图纸 · J K L 大招", "Lv45 后墨龙出渊 · 射者每三十息环射" };
        if (H > 520 || wide) for (int i = 0; i < tips.Length; i++) ctx.FillText(tips[i], (float)tx, (float)(ty + 108 + i * 21));
        ctx.globalAlpha = 1f;
        drawSeal(W - M - 34, M + 40, 54);
        // —— 按钮 ——
        ctx.textAlign = 1;
        Action<RectD, string, double, bool> drawB = (r, txt, alpha, strong) =>
        {
            bool hov = !touchMode && mouse.x >= r.x && mouse.x <= r.x + r.w && mouse.y >= r.y && mouse.y <= r.y + r.h;
            if (hov) { ctx.fillStyle = inkA(0.07); ctx.FillRect((float)r.x, (float)r.y, (float)r.w, (float)r.h); ctx.fillStyle = INK; }
            ctx.globalAlpha = (float)alpha; ctx.lineWidth = (float)((strong ? 2.6 : 1.6) + (hov ? 0.8 : 0));
            sRect(r.x, r.y, r.w, r.h, 2, r.y * 0.07);
            font(Math.Min(strong ? 19 : 16, W / 24), 700);
            ctx.FillText(txt, (float)(r.x + r.w / 2), (float)(r.y + r.h / 2 + 6));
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
            ctx.textAlign = 0; font(14); ctx.globalAlpha = 0.5f;
            ctx.FillText("历史最佳 " + Ns(best) + (storeOK ? "" : " ·（此环境存档仅本次会话有效）"), (float)(M + 4), (float)(M + 22));
            ctx.globalAlpha = 1f;
        }
        ctx.lineWidth = 2f;
    }

    public OverBtns overBtns()
    {
        double w = Math.Min(300, W - 60), h = 52;
        return new OverBtns
        {
            cont = new RectD { x = W / 2 - w / 2, y = H / 2 + 120, w = w, h = h },
            restart = new RectD { x = W / 2 - w / 2, y = H / 2 + 186, w = w, h = h },
            menu = new RectD { x = W / 2 - w / 2, y = H / 2 + 248, w = w, h = 42 }
        };
    }

    public void drawOver()
    {
        ctx.fillStyle = paperA(0.55); ctx.FillRect(0f, 0f, (float)W, (float)H);
        ctx.fillStyle = INK; ctx.strokeStyle = INK; ctx.textAlign = 1;
        ctx.globalAlpha = 0.9f;
        ctx.BeginPath();
        ctx.Ellipse((float)(W / 2), (float)(H / 2 - 90), (float)(Math.Min(120, W * 0.2) + srnd(1) * 20), (float)(90 + srnd(3) * 15), 0.3f, 0f, 7f);
        ctx.Fill();
        ctx.globalAlpha = 1f;
        ctx.fillStyle = PAPER; font(Math.Min(80, W * 0.14), 700);
        ctx.FillText("笔  折", (float)(W / 2), (float)(H / 2 - 65));
        ctx.fillStyle = INK;
        font(Math.Min(26, W / 17)); ctx.FillText("得分 " + Ns(score) + " · 最佳 " + Ns(best) + " · 现居 Lv " + Ns(lvl), (float)(W / 2), (float)(H / 2 + 40));
        font(Math.Min(15, W / 26)); ctx.globalAlpha = 0.65f;
        ctx.FillText("续战将保留等级、技能、得分与建筑，生命回满", (float)(W / 2), (float)(H / 2 + 72));
        ctx.globalAlpha = 1f;
        OverBtns b = overBtns();
        ctx.lineWidth = 2.4f; font(Math.Min(21, W / 20), 700);
        sRect(b.cont.x, b.cont.y, b.cont.w, b.cont.h, 2, 3);
        ctx.FillText((touchMode ? "点此" : "按 C ") + "满血续战", (float)(W / 2), (float)(b.cont.y + 33));
        ctx.globalAlpha = 0.7f; ctx.lineWidth = 2f;
        sRect(b.restart.x, b.restart.y, b.restart.w, b.restart.h, 2, 7);
        ctx.FillText((touchMode ? "点此" : "按 R ") + "重新起笔", (float)(W / 2), (float)(b.restart.y + 33));
        ctx.globalAlpha = 0.55f; font(Math.Min(16, W / 26), 700);
        sRect(b.menu.x, b.menu.y, b.menu.w, b.menu.h, 2, 11);
        ctx.FillText("回到首页", (float)(W / 2), (float)(b.menu.y + 27));
        ctx.globalAlpha = 1f;
    }

    public PauseBtns pauseBtns()
    {
        double w = Math.Min(300, W - 70), h = Math.Min(50, (H * 0.45) / 4 - 8), g = h * 0.24;
        double y = H * 0.42;
        var b = new PauseBtns();
        b.resume = new RectD { x = W / 2 - w / 2, y = y, w = w, h = h }; y += h + g;
        b.set = new RectD { x = W / 2 - w / 2, y = y, w = w, h = h }; y += h + g;
        b.save = new RectD { x = W / 2 - w / 2, y = y, w = w, h = h }; y += h + g;
        b.menu = new RectD { x = W / 2 - w / 2, y = y, w = w, h = h };
        return b;
    }

    public void drawPause()
    {
        ctx.fillStyle = paperA(0.68); ctx.FillRect(0f, 0f, (float)W, (float)H);
        ctx.fillStyle = INK; ctx.strokeStyle = INK; ctx.textAlign = 1;
        font(Math.Min(64, W * 0.13), 700); ctx.FillText("暂  停", (float)(W / 2), (float)(H * 0.3));
        font(14); ctx.globalAlpha = 0.6f;
        ctx.FillText("得分 " + Ns(score) + " · Lv " + Ns(lvl) + " · 墨 " + Ns(ink) + " · 强敌 " + Ns(bossAlive()) + "/" + Ns(MAX_BOSS), (float)(W / 2), (float)(H * 0.35));
        ctx.globalAlpha = 1f;
        PauseBtns b = pauseBtns();
        Action<RectD, string, double> drawB = (r, t, a) =>
        {
            ctx.globalAlpha = (float)(a != 0 ? a : 0.9); ctx.lineWidth = 2.2f;
            sRect(r.x, r.y, r.w, r.h, 2, r.y * 0.05);
            font(Math.Min(20, W / 22), 700); ctx.FillText(t, (float)(r.x + r.w / 2), (float)(r.y + r.h / 2 + 7));
            ctx.globalAlpha = 1f;
        };
        drawB(b.resume, (touchMode ? "" : "Esc · ") + "继续行笔", 0);
        drawB(b.set, "设 置", 0);
        drawB(b.save, "即刻存档", 0);
        drawB(b.menu, "回到首页", 0.7);
    }

    // ---------------- HUD ----------------
    public void roundBtn(Btn b, string label, string sub, double alpha, double? arc = null)
    {
        ctx.globalAlpha = (float)alpha;
        ctx.lineWidth = 2.2f;
        ctx.fillStyle = paperA(0.55);
        fillCircle(b.x, b.y, b.r);
        ctx.fillStyle = INK; ctx.strokeStyle = INK;
        sCircle(b.x, b.y, b.r, 2, (b.x + b.y) * 0.07);
        ctx.textAlign = 1;
        font(JRound(b.r * 0.82), 700);
        ctx.FillText(label, (float)b.x, (float)(b.y + b.r * 0.3));
        if (!string.IsNullOrEmpty(sub)) { font(Math.Max(9, JRound(b.r * 0.36))); ctx.FillText(sub, (float)b.x, (float)(b.y + b.r + 12)); }
        ctx.globalAlpha = 1f;
        if (arc != null && arc.Value > 0)
        {
            ctx.globalAlpha = 0.55f; ctx.lineWidth = 3f;
            ctx.BeginPath();
            ctx.Arc((float)b.x, (float)b.y, (float)(b.r - 4), (float)(-Math.PI / 2), (float)(-Math.PI / 2 + arc.Value * Math.PI * 2));
            ctx.Stroke();
            ctx.globalAlpha = 1f;
        }
        ctx.lineWidth = 2f;
    }

    public void drawUltBtns()
    {
        for (int i = 0; i < 3; i++)
        {
            Btn b = ultBtnPos(i);
            UltDef u = ULTS[i];
            bool ready = ultCd[i] <= 0 && ink >= u.cost;
            roundBtn(b, u.ic, Ns(u.cost) + "墨" + (touchMode ? "" : " " + u.key), ready ? 0.95 : 0.4,
                ultCd[i] > 0 ? (double?)(1 - ultCd[i] / u.cd) : null);
        }
    }

    public void drawTray()
    {
        List<Btn> items = trayItems();
        if (items.Count == 0) return;
        bool isW = tray == "weapon";
        RectD bx = trayBox(items);
        ctx.fillStyle = paperA(0.62); ctx.FillRect((float)bx.x, (float)bx.y, (float)bx.w, (float)bx.h);
        ctx.strokeStyle = INK; ctx.fillStyle = INK; ctx.lineWidth = 1.6f;
        sRect(bx.x, bx.y, bx.w, bx.h, 1.6, 7);
        ctx.textAlign = 2; font(13, 700);
        ctx.FillText(isW ? ("执 械 · " + WEAPONS[weapon].n)
            : ("图 纸 · 墨 " + Ns(ink) + (blueprint != null ? (" · " + BUILDS[blueprint.Value].n) : "")),
            (float)(bx.x + bx.w - 10), (float)(bx.y + 20));
        int hov = -1;
        foreach (var it in items)
        {
            int idx = (int)it.w;
            string dn = isW ? WEAPONS[idx].n : BUILDS[idx].n;
            string dic = isW ? WEAPONS[idx].ic : BUILDS[idx].ic;
            string dd = isW ? WEAPONS[idx].d : BUILDS[idx].d;
            double dunlock = isW ? WEAPONS[idx].unlock : BUILDS[idx].unlock;
            double dcost = isW ? 0 : BUILDS[idx].cost;
            bool locked = lvl < dunlock;
            bool cur = isW ? (weapon == idx) : (blueprint != null && blueprint.Value == idx);
            bool poor = (!isW) && ink < dcost;
            if (!touchMode && Hypot(mouse.x - it.x, mouse.y - it.y) < it.r + 3) hov = idx;
            ctx.globalAlpha = locked ? 0.3f : (poor ? 0.55f : 1f);
            ctx.fillStyle = cur ? inkA(0.16) : paperA(0.8); fillCircle(it.x, it.y, it.r);
            ctx.fillStyle = INK; ctx.strokeStyle = INK; ctx.lineWidth = cur ? 3f : 1.6f;
            sCircle(it.x, it.y, it.r, 1.6, idx * 5 + 1);
            ctx.textAlign = 1; font(JRound(it.r * 0.95), 700);
            ctx.FillText(dic, (float)it.x, (float)(it.y + it.r * 0.34));
            font(Math.Max(9, JRound(it.r * 0.44)));
            ctx.FillText(locked ? ("L" + Ns(dunlock)) : (isW ? F2(WEAPONS[idx].rate) : Ns(dcost)), (float)it.x, (float)(it.y + it.r + 11));
            ctx.globalAlpha = 1f;
        }
        if (hov >= 0)
        {
            string dn = isW ? WEAPONS[hov].n : BUILDS[hov].n;
            string dd = isW ? WEAPONS[hov].d : BUILDS[hov].d;
            ctx.textAlign = 2; font(12, 700); ctx.globalAlpha = 0.9f;
            ctx.FillText(dn + " · " + dd, (float)(bx.x + bx.w - 10), (float)(bx.y - 8));
            ctx.globalAlpha = 1f;
        }
        ctx.lineWidth = 2f;
    }

    public void drawSkillPanel()
    {
        if (skillPts <= 0 || cardChoices.Count == 0 || mode != "play") return;
        RectD r = skillPanelRect();
        ctx.fillStyle = paperA(0.94);
        ctx.FillRect((float)r.x, (float)r.y, (float)r.w, (float)r.h);
        ctx.fillStyle = INK; ctx.strokeStyle = INK;
        ctx.lineWidth = 2.2f; sRect(r.x, r.y, r.w, r.h, 2, 5);
        ctx.textAlign = 0; font(14, 700);
        ctx.globalAlpha = (float)(0.7 + 0.3 * Math.Sin(time * 5));
        ctx.FillText("◆ 笔意精进 · 剩 " + Ns(skillPts) + " 点" + (touchMode ? "（点选）" : "（点选或 Z/X/V）"), (float)(r.x + 2), (float)(r.y - 8));
        ctx.globalAlpha = 1f;
        double cw = (r.w - 16) / 3;
        int hov = skillCardAt(mouse.x, mouse.y);
        for (int i = 0; i < 3; i++)
        {
            if (i >= cardChoices.Count) break;
            UpgradeDef c = cardChoices[i];
            double x = r.x + 4 + i * (cw + 4);
            ctx.lineWidth = hov == i ? 2.8f : 1.3f;
            sRect(x, r.y + 4, cw, r.h - 8, 1.5, i * 7);
            ctx.textAlign = 1;
            font(Math.Min(17, cw / 5), 700); ctx.FillText(c.n, (float)(x + cw / 2), (float)(r.y + 32));
            font(Math.Min(12, cw / 8)); wrapText(c.d, x + cw / 2, r.y + 54, cw - 10, 14);
            if (!touchMode) { font(11); ctx.globalAlpha = 0.5f; ctx.FillText(new[] { "Z", "X", "V" }[i], (float)(x + cw / 2), (float)(r.y + r.h - 12)); ctx.globalAlpha = 1f; }
        }
        ctx.lineWidth = 2f;
    }

    public void drawHUD()
    {
        ctx.strokeStyle = INK; ctx.fillStyle = INK; ctx.textAlign = 0; ctx.textBaseline = 0;
        double bx = M + 14, by = M + 14, bw = Math.Min(180, W * 0.3), bh = 16;
        heartDrop(bx - 2, by + bh / 2, 6, true);
        ctx.lineWidth = 2f;
        sRect(bx + 12, by, bw, bh, 1.5, 4);
        double f = Math.Max(0, P.hp / P.maxhp);
        ctx.Save(); ctx.BeginPath(); ctx.Rect((float)(bx + 12), (float)by, (float)(bw * f), (float)bh); ctx.Clip();
        ctx.lineWidth = 1f; ctx.BeginPath();
        for (double i = 0; i < bw + 30; i += 4)
        {
            ctx.MoveTo((float)(bx + 12 + i - 15), (float)by);
            ctx.LineTo((float)(bx + 12 + i), (float)(by + bh));
        }
        ctx.Stroke(); ctx.Restore();
        ctx.lineWidth = 2f;
        font(14, 700); ctx.FillText(Ns(Math.Max(0, P.hp)) + "/" + Ns(P.maxhp), (float)(bx + bw + 20), (float)(by + bh - 2));
        double ey = by + bh + 10;
        font(13, 700); ctx.FillText("Lv " + Ns(lvl), (float)(bx - 2), (float)(ey + 8));
        ctx.lineWidth = 1.5f;
        sRect(bx + 34, ey, bw - 20, 7, 1, 8);
        ctx.FillRect((float)(bx + 34), (float)ey, (float)((bw - 20) * Math.Min(1, xp / xpNeed())), 7f);
        ctx.lineWidth = 2f;
        font(12, 700); ctx.globalAlpha = 0.85f;
        ctx.FillText("墨 " + Ns(ink) + " · 械 " + WEAPONS[weapon].n + " · 筑 " + structures.Count +
            (blueprint != null ? (" · 图纸「" + BUILDS[blueprint.Value].n + "」") : ""), (float)(bx - 2), (float)(ey + 28));
        ctx.globalAlpha = 1f;
        if (combo >= 2) { font(Math.Min(22 + combo, 38), 700); ctx.FillText("连击 ×" + Ns(combo), (float)(bx - 2), (float)(ey + 58)); }
        double wf = narrowUI() ? 17 : 22;
        ctx.textAlign = 2; font(wf, 700);
        ctx.FillText("得分 " + Ns(score), (float)(W - M - 12), (float)(M + 24));
        font(narrowUI() ? 12 : 15);
        ctx.FillText("墨潮 · 第 " + Ns(curTier() + 1) + " 阶", (float)(W - M - 12), (float)(M + 24 + wf));
        List<Enemy> bosses = bossList();
        double bbw = Math.Min(320, W * 0.42);
        for (int i = 0; i < bosses.Count; i++)
        {
            Enemy b = bosses[i];
            double bby = M + 18 + i * 30, bbx = W / 2 - bbw / 2;
            ctx.lineWidth = 2f; sRect(bbx, bby, bbw, 12, 1.5, i * 3);
            ctx.Save(); ctx.BeginPath(); ctx.Rect((float)bbx, (float)bby, (float)(bbw * Math.Max(0, b.hp / b.maxhp)), 12f); ctx.Clip();
            ctx.lineWidth = 1f; ctx.BeginPath();
            for (double k = 0; k < bbw + 26; k += 5)
            {
                ctx.MoveTo((float)(bbx + k - 13), (float)bby);
                ctx.LineTo((float)(bbx + k), (float)(bby + 12));
            }
            ctx.Stroke(); ctx.Restore();
            ctx.textAlign = 2; font(13, 700);
            ctx.FillText(BOSSNAME[b.type], (float)(bbx - 8), (float)(bby + 11));
            ctx.textAlign = 0; font(11, 700); ctx.globalAlpha = 0.7f;
            string tag = "";
            if (b.type == "shot") tag = b.sweeping ? "环射中" : (b.swWind > 0 ? "蓄环" : ("环射 " + Ns(Math.Ceiling(b.sw)) + "息"));
            if (b.type == "dragon") tag = b.st == "charge" ? "疾冲" : (b.st == "tele" ? "锁定" : "游走");
            if (b.hp < b.maxhp * 0.5) tag += (tag.Length > 0 ? " · " : "") + "狂暴";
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
        else
        {
            ctx.textAlign = 1; font(12); ctx.globalAlpha = 0.42f;
            ctx.FillText("WASD移动 左键射击 空格冲刺 · 数字键选图纸/点格建造 · J K L 大招 · F/滚轮换械 B图纸 C视距 Esc暂停", (float)(W / 2), (float)(H - 26));
            ctx.globalAlpha = 1f;
        }
        ctx.textAlign = 0;
        if (bannerT > 0 && mode == "play")
        {
            ctx.globalAlpha = (float)Math.Min(1, bannerT); ctx.textAlign = 1;
            font(Math.Min(48, W / 10), 700); ctx.FillText(bannerTxt, (float)(W / 2), (float)(H / 2 - 100));
            ctx.globalAlpha = 1f;
        }
        if (S.showFps)
        {
            ctx.textAlign = 1; ctx.textBaseline = 1; ctx.globalAlpha = 0.55f;
            font(12, 500);
            ctx.FillText("FPS " + fps.ToString("F0", CultureInfo.InvariantCulture) + " · " + msAvg.ToString("F1", CultureInfo.InvariantCulture) + "ms · 低 " +
                fpsLow.ToString("F0", CultureInfo.InvariantCulture) + " · 敌 " + enemies.Count + "/" + Ns(MAX_NORMAL) + "+" + Ns(bossAlive()) + "/" + Ns(MAX_BOSS) +
                " · 墨气 " + motes.Count, (float)(W / 2), (float)(H - 6));
            ctx.globalAlpha = 1f; ctx.textBaseline = 0;
        }
    }

    public void drawCursor()
    {
        if (touchMode) return;
        ctx.strokeStyle = INK; ctx.fillStyle = INK; ctx.lineWidth = 1.5f;
        sCircle(mouse.x, mouse.y, 9, 1, 2);
        fillCircle(mouse.x, mouse.y, 1.5);
    }
}