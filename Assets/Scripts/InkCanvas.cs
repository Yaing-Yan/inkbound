// Canvas 2D 兼容渲染层：把网页版用到的 ctx 全部 API 以「即时模式 + 动态网格」的方式实现。
// 坐标为逻辑像素（原网页的 CSS px），y 轴向下；devH 用于把 y 翻转到 Unity 相机空间。
using System;
using System.Collections.Generic;
using UnityEngine;

public class InkGradient
{
    public float x0, y0, r0, x1, y1, r1;
    public readonly List<float> stopT = new List<float>();
    public readonly List<Color> stopC = new List<Color>();

    public void AddColorStop(float t, Color c) { stopT.Add(t); stopC.Add(c); }

    public Color Sample(float x, float y)
    {
        float dx = x - x0, dy = y - y0;
        float d = Mathf.Sqrt(dx * dx + dy * dy);
        float span = r1 - r0;
        float t = span > 1e-6f ? Mathf.Clamp01((d - r0) / span) : 0f;
        if (stopT.Count == 0) return Color.clear;
        if (t <= stopT[0]) return stopC[0];
        for (int i = 1; i < stopT.Count; i++)
        {
            if (t <= stopT[i])
            {
                float u = (t - stopT[i - 1]) / Mathf.Max(1e-6f, stopT[i] - stopT[i - 1]);
                return Color.Lerp(stopC[i - 1], stopC[i], u);
            }
        }
        return stopC[stopT.Count - 1];
    }
}

public class InkPaint
{
    public Color color = Color.black;
    public InkGradient grad;

    public static implicit operator InkPaint(Color c) { return new InkPaint { color = c }; }
    public static implicit operator InkPaint(InkGradient g) { return new InkPaint { grad = g }; }
}

public class InkGrain
{
    public float w, h;
    public Color paper;
    public Color lineColor, dotColor;
    public float lineWidth = 1f;
    public readonly List<Vector4> lines = new List<Vector4>();
    public readonly List<Vector2> dots = new List<Vector2>();
}

public class InkFonts
{
    public Font[] fonts = new Font[2];   // 0 = 常规(500)，1 = 粗体(700)

    public int IndexFor(int weight) { return weight >= 600 ? 1 : 0; }

    public void Request(int idx, string s, int size)
    {
        for (int i = 0; i < fonts.Length; i++)
            if (fonts[i] != null) fonts[i].RequestCharactersInTexture(s, size, FontStyle.Normal);
    }

    public bool GetInfo(int idx, char ch, int size, out CharacterInfo ci)
    {
        ci = default(CharacterInfo);
        if (idx < 0 || idx >= fonts.Length) idx = 0;
        if (fonts[idx] != null && fonts[idx].GetCharacterInfo(ch, out ci, size, FontStyle.Normal)) return true;
        int other = idx == 0 ? 1 : 0;
        if (fonts[other] != null && fonts[other].GetCharacterInfo(ch, out ci, size, FontStyle.Normal)) return true;
        return false;
    }

    public Texture Tex(int idx)
    {
        if (idx < 0 || idx >= fonts.Length) idx = 0;
        if (fonts[idx] == null) idx = 0;
        return fonts[idx] != null && fonts[idx].material != null ? fonts[idx].material.mainTexture : null;
    }
}

public class InkCanvas
{
    public class Op
    {
        public int mat;                 // 0 = 纯色，1.. = 字体
        public List<int> tris = new List<int>();
        public TextRec text;
    }

    public class TextRec
    {
        public string s;
        public float x, y;
        public float a, b, c, d, e, f;
        public int size;
        public int fontIdx;
        public int align, baseline;
        public Color color;
        public List<Vector2> clip;
        public List<int> tris;
    }

    struct PV
    {
        public Vector2 p;
        public Color c;
        public Vector2 uv;
    }

    struct State
    {
        public float a, b, c, d, e, f;
        public InkPaint ss, fs;
        public float ga, lw;
        public int ta, tb;
        public float fsz;
        public int fw;
        public List<Vector2> clip;
    }

    // ---------------- 绘制状态 ----------------
    float ma = 1, mb = 0, mc = 0, md = 1, me = 0, mf = 0;
    public InkPaint strokeStyle = new InkPaint();
    public InkPaint fillStyle = new InkPaint();
    public float globalAlpha = 1f;
    public float lineWidth = 1f;
    public int textAlign = 0;        // 0 left / 1 center / 2 right
    public int textBaseline = 0;     // 0 alphabetic / 1 bottom
    public float fontSize = 16f;
    public int fontWeight = 500;
    List<Vector2> clip = null;
    readonly List<State> stateStack = new List<State>();

    // ---------------- 路径 ----------------
    readonly List<List<Vector2>> subs = new List<List<Vector2>>();
    readonly List<bool> subClosed = new List<bool>();

    // ---------------- 输出 ----------------
    public readonly List<Vector3> verts = new List<Vector3>();
    public readonly List<Color32> cols = new List<Color32>();
    public readonly List<Vector2> uvs = new List<Vector2>();
    public readonly List<Op> ops = new List<Op>();
    public float devH = 1f;
    public InkFonts fonts = new InkFonts();

    public int FontSizeInt { get { return Mathf.Max(1, Mathf.RoundToInt(fontSize)); } }

    public void Clear()
    {
        verts.Clear(); cols.Clear(); uvs.Clear(); ops.Clear();
        subs.Clear(); subClosed.Clear();
        stateStack.Clear();
        clip = null;
        ma = 1; mb = 0; mc = 0; md = 1; me = 0; mf = 0;
        globalAlpha = 1f; lineWidth = 1f;
        textAlign = 0; textBaseline = 0; fontSize = 16f; fontWeight = 500;
        strokeStyle = new InkPaint(); fillStyle = new InkPaint();
    }

    // 每帧开始：只清空输出缓冲与路径，绘制状态（变换 / 样式 / 裁剪）按网页版 ctx 的语义跨帧保留。
    public void BeginFrame()
    {
        verts.Clear(); cols.Clear(); uvs.Clear(); ops.Clear();
        subs.Clear(); subClosed.Clear();
        stateStack.Clear();
        clip = null;
    }

    // ---------------- 变换 ----------------
    public void SetTransform(float a, float b, float c, float d, float e, float f)
    { ma = a; mb = b; mc = c; md = d; me = e; mf = f; }

    public void Save()
    {
        State s;
        s.a = ma; s.b = mb; s.c = mc; s.d = md; s.e = me; s.f = mf;
        s.ss = strokeStyle; s.fs = fillStyle;
        s.ga = globalAlpha; s.lw = lineWidth;
        s.ta = textAlign; s.tb = textBaseline;
        s.fsz = fontSize; s.fw = fontWeight;
        s.clip = clip;
        stateStack.Add(s);
    }

    public void Restore()
    {
        if (stateStack.Count == 0) return;
        State s = stateStack[stateStack.Count - 1];
        stateStack.RemoveAt(stateStack.Count - 1);
        ma = s.a; mb = s.b; mc = s.c; md = s.d; me = s.e; mf = s.f;
        strokeStyle = s.ss; fillStyle = s.fs;
        globalAlpha = s.ga; lineWidth = s.lw;
        textAlign = s.ta; textBaseline = s.tb;
        fontSize = s.fsz; fontWeight = s.fw;
        clip = s.clip;
    }

    public void Translate(float tx, float ty)
    {
        me = ma * tx + mc * ty + me;
        mf = mb * tx + md * ty + mf;
    }

    public void Rotate(float ang)
    {
        float cs = Mathf.Cos(ang), sn = Mathf.Sin(ang);
        float na = ma * cs + mc * sn;
        float nc = -ma * sn + mc * cs;
        float nb = mb * cs + md * sn;
        float nd = -mb * sn + md * cs;
        ma = na; mc = nc; mb = nb; md = nd;
    }

    Vector2 Tx(float x, float y) { return new Vector2(ma * x + mc * y + me, mb * x + md * y + mf); }

    // ---------------- 路径 ----------------
    public void BeginPath() { subs.Clear(); subClosed.Clear(); }

    List<Vector2> Cur()
    {
        if (subs.Count == 0)
        {
            subs.Add(new List<Vector2>());
            subClosed.Add(false);
        }
        return subs[subs.Count - 1];
    }

    public void MoveTo(float x, float y)
    {
        subs.Add(new List<Vector2>());
        subClosed.Add(false);
        subs[subs.Count - 1].Add(new Vector2(x, y));
    }

    public void LineTo(float x, float y)
    {
        Cur().Add(new Vector2(x, y));
    }

    public void ClosePath()
    {
        if (subs.Count > 0) subClosed[subClosed.Count - 1] = true;
    }

    public void Rect(float x, float y, float w, float h)
    {
        subs.Add(new List<Vector2>());
        subClosed.Add(true);
        var l = subs[subs.Count - 1];
        l.Add(new Vector2(x, y));
        l.Add(new Vector2(x + w, y));
        l.Add(new Vector2(x + w, y + h));
        l.Add(new Vector2(x, y + h));
    }

    public void Arc(float x, float y, float r, float a0, float a1)
    {
        float span = a1 - a0;
        if (span >= Mathf.PI * 2f) span = Mathf.PI * 2f;
        if (span <= -Mathf.PI * 2f) span = -Mathf.PI * 2f;
        int n = Mathf.Clamp(Mathf.CeilToInt(Mathf.Abs(span) * Mathf.Max(r, 2f) / 2.5f), 8, 128);
        var cur = Cur();
        if (cur.Count > 0) cur.Add(new Vector2(x + Mathf.Cos(a0) * r, y + Mathf.Sin(a0) * r));
        else cur.Add(new Vector2(x + Mathf.Cos(a0) * r, y + Mathf.Sin(a0) * r));
        for (int i = 1; i <= n; i++)
        {
            float a = a0 + span * i / n;
            cur.Add(new Vector2(x + Mathf.Cos(a) * r, y + Mathf.Sin(a) * r));
        }
    }

    public void Ellipse(float x, float y, float rx, float ry, float rot, float a0, float a1)
    {
        float span = a1 - a0;
        if (span >= Mathf.PI * 2f) span = Mathf.PI * 2f;
        if (span <= -Mathf.PI * 2f) span = -Mathf.PI * 2f;
        int n = Mathf.Clamp(Mathf.CeilToInt(Mathf.Abs(span) * Mathf.Max(Mathf.Max(rx, ry), 2f) / 2.5f), 8, 128);
        float cr = Mathf.Cos(rot), sr = Mathf.Sin(rot);
        var cur = Cur();
        for (int i = 0; i <= n; i++)
        {
            float a = a0 + span * i / n;
            float lx = Mathf.Cos(a) * rx, ly = Mathf.Sin(a) * ry;
            cur.Add(new Vector2(x + lx * cr - ly * sr, y + lx * sr + ly * cr));
        }
    }

    public void BezierCurveTo(float c1x, float c1y, float c2x, float c2y, float x, float y)
    {
        var cur = Cur();
        Vector2 p0 = cur.Count > 0 ? cur[cur.Count - 1] : new Vector2(c1x, c1y);
        const int n = 16;
        for (int i = 1; i <= n; i++)
        {
            float t = (float)i / n, u = 1f - t;
            float b0 = u * u * u, b1 = 3f * u * u * t, b2 = 3f * u * t * t, b3 = t * t * t;
            cur.Add(new Vector2(b0 * p0.x + b1 * c1x + b2 * c2x + b3 * x,
                                b0 * p0.y + b1 * c1y + b2 * c2y + b3 * y));
        }
    }

    // ---------------- 裁剪 ----------------
    public void Clip()
    {
        if (subs.Count == 0) return;
        var pts = subs[0];
        if (pts.Count < 3) return;
        var poly = new List<Vector2>(pts.Count);
        for (int i = 0; i < pts.Count; i++) poly.Add(Tx(pts[i].x, pts[i].y));
        clip = clip == null ? poly : IntersectConvex(clip, poly);
    }

    static float Cross(Vector2 u, Vector2 v) { return u.x * v.y - u.y * v.x; }

    static float SignedArea(List<Vector2> p)
    {
        float a = 0f;
        for (int i = 0; i < p.Count; i++)
        {
            Vector2 p0 = p[i], p1 = p[(i + 1) % p.Count];
            a += p0.x * p1.y - p1.x * p0.y;
        }
        return a * 0.5f;
    }

    static List<Vector2> IntersectConvex(List<Vector2> subject, List<Vector2> clipPoly)
    {
        var src = new List<Vector2>(subject);
        float sgn = SignedArea(clipPoly) >= 0f ? 1f : -1f;
        for (int i = 0; i < clipPoly.Count && src.Count > 0; i++)
        {
            Vector2 e0 = clipPoly[i], e1 = clipPoly[(i + 1) % clipPoly.Count];
            Vector2 ab = e1 - e0;
            var dst = new List<Vector2>();
            for (int j = 0; j < src.Count; j++)
            {
                Vector2 cur = src[j], prev = src[(j + src.Count - 1) % src.Count];
                float dc = sgn * Cross(ab, cur - e0);
                float dp = sgn * Cross(ab, prev - e0);
                if (dc >= 0f)
                {
                    if (dp < 0f) dst.Add(Vector2.Lerp(prev, cur, dp / (dp - dc)));
                    dst.Add(cur);
                }
                else if (dp >= 0f)
                {
                    dst.Add(Vector2.Lerp(prev, cur, dp / (dp - dc)));
                }
            }
            src = dst;
        }
        return src;
    }

    // ---------------- 发射 ----------------
    Op SolidOp()
    {
        if (ops.Count == 0 || ops[ops.Count - 1].text != null)
            ops.Add(new Op { mat = 0 });
        return ops[ops.Count - 1];
    }

    void EmitConvex(List<PV> poly, Op target)
    {
        List<PV> cur = poly;
        if (clip != null)
        {
            var src = new List<PV>(poly);
            float sgn = SignedArea(clip) >= 0f ? 1f : -1f;
            for (int i = 0; i < clip.Count && src.Count > 0; i++)
            {
                Vector2 e0 = clip[i], e1 = clip[(i + 1) % clip.Count];
                Vector2 ab = e1 - e0;
                var dst = new List<PV>();
                for (int j = 0; j < src.Count; j++)
                {
                    PV cp = src[j], pp = src[(j + src.Count - 1) % src.Count];
                    float dc = sgn * Cross(ab, cp.p - e0);
                    float dp = sgn * Cross(ab, pp.p - e0);
                    if (dc >= 0f)
                    {
                        if (dp < 0f) dst.Add(LerpPV(pp, cp, dp / (dp - dc)));
                        dst.Add(cp);
                    }
                    else if (dp >= 0f)
                    {
                        dst.Add(LerpPV(pp, cp, dp / (dp - dc)));
                    }
                }
                src = dst;
            }
            cur = src;
        }
        int n = cur.Count;
        if (n < 3) return;
        int baseIdx = verts.Count;
        for (int i = 0; i < n; i++)
        {
            PV v = cur[i];
            verts.Add(new Vector3(v.p.x, devH - v.p.y, 0f));
            cols.Add(v.c);
            uvs.Add(v.uv);
        }
        for (int i = 1; i < n - 1; i++)
        {
            target.tris.Add(baseIdx);
            target.tris.Add(baseIdx + i);
            target.tris.Add(baseIdx + i + 1);
        }
    }

    static PV LerpPV(PV a, PV b, float t)
    {
        PV r;
        r.p = Vector2.Lerp(a.p, b.p, t);
        r.c = Color.Lerp(a.c, b.c, t);
        r.uv = Vector2.Lerp(a.uv, b.uv, t);
        return r;
    }

    void EmitQuad(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Color c)
    {
        var l = new List<PV>(4);
        PV v;
        v.p = Tx(p0.x, p0.y); v.c = c; v.uv = Vector2.zero; l.Add(v);
        v.p = Tx(p1.x, p1.y); l.Add(v);
        v.p = Tx(p2.x, p2.y); l.Add(v);
        v.p = Tx(p3.x, p3.y); l.Add(v);
        EmitConvex(l, SolidOp());
    }

    // ---------------- 描边 / 填充 ----------------
    public void Stroke()
    {
        Color col = strokeStyle.color;
        col.a *= globalAlpha;
        float hw = lineWidth * 0.5f;
        for (int s = 0; s < subs.Count; s++)
        {
            var raw = subs[s];
            bool closed = subClosed[s];
            var pts = new List<Vector2>(raw.Count);
            for (int i = 0; i < raw.Count; i++)
            {
                if (pts.Count > 0 && (raw[i] - pts[pts.Count - 1]).sqrMagnitude < 1e-10f) continue;
                pts.Add(raw[i]);
            }
            if (closed && pts.Count > 2 && (pts[0] - pts[pts.Count - 1]).sqrMagnitude < 1e-10f)
                pts.RemoveAt(pts.Count - 1);
            int n = pts.Count;
            if (n < 2) continue;
            var L = new Vector2[n];
            var R = new Vector2[n];
            for (int i = 0; i < n; i++)
            {
                Vector2 p = pts[i];
                Vector2 d1 = Vector2.zero, d2 = Vector2.zero;
                bool h1 = false, h2 = false;
                if (i > 0 || closed)
                {
                    d1 = p - pts[(i - 1 + n) % n];
                    if (d1.sqrMagnitude > 1e-12f) { d1.Normalize(); h1 = true; }
                }
                if (i < n - 1 || closed)
                {
                    d2 = pts[(i + 1) % n] - p;
                    if (d2.sqrMagnitude > 1e-12f) { d2.Normalize(); h2 = true; }
                }
                Vector2 n1 = new Vector2(-d1.y, d1.x), n2 = new Vector2(-d2.y, d2.x);
                if (h1 && h2)
                {
                    Vector2 m = n1 + n2;
                    float ml = m.magnitude;
                    if (ml < 1e-6f) m = n1; else m /= ml;
                    float dot = Vector2.Dot(m, n1);
                    float len = hw / Mathf.Max(0.1f, dot);
                    if (len > hw * 10f) len = hw * 10f;
                    L[i] = p + m * len; R[i] = p - m * len;
                }
                else if (h1) { L[i] = p + n1 * hw; R[i] = p - n1 * hw; }
                else if (h2) { L[i] = p + n2 * hw; R[i] = p - n2 * hw; }
                else { L[i] = p; R[i] = p; }
            }
            int segs = closed ? n : n - 1;
            for (int i = 0; i < segs; i++)
            {
                int j = (i + 1) % n;
                EmitQuad(L[i], L[j], R[j], R[i], col);
            }
        }
    }

    public void Fill()
    {
        for (int s = 0; s < subs.Count; s++)
        {
            var pts = subs[s];
            if (pts.Count < 3) continue;
            if (fillStyle.grad != null) { FillGradient(pts); continue; }
            Color col = fillStyle.color;
            col.a *= globalAlpha;
            var idx = EarClip(pts);
            for (int i = 0; i + 2 < idx.Count; i += 3)
            {
                Vector2 a = pts[idx[i]], b = pts[idx[i + 1]], c = pts[idx[i + 2]];
                var l = new List<PV>(3);
                PV v;
                v.c = col; v.uv = Vector2.zero;
                v.p = Tx(a.x, a.y); l.Add(v);
                v.p = Tx(b.x, b.y); l.Add(v);
                v.p = Tx(c.x, c.y); l.Add(v);
                EmitConvex(l, SolidOp());
            }
        }
    }

    // 渐变填充：以路径包围盒做网格细分，逐顶点取样（网页版仅用于全屏暗角）。
    void FillGradient(List<Vector2> pts)
    {
        float x0 = 1e9f, y0 = 1e9f, x1 = -1e9f, y1 = -1e9f;
        for (int i = 0; i < pts.Count; i++)
        {
            x0 = Mathf.Min(x0, pts[i].x); y0 = Mathf.Min(y0, pts[i].y);
            x1 = Mathf.Max(x1, pts[i].x); y1 = Mathf.Max(y1, pts[i].y);
        }
        const int N = 18;
        InkGradient g = fillStyle.grad;
        for (int i = 0; i < N; i++)
        {
            for (int j = 0; j < N; j++)
            {
                float ax = x0 + (x1 - x0) * i / N, bx = x0 + (x1 - x0) * (i + 1) / N;
                float ay = y0 + (y1 - y0) * j / N, by = y0 + (y1 - y0) * (j + 1) / N;
                var l = new List<PV>(4);
                PV v; v.uv = Vector2.zero;
                v.p = Tx(ax, ay); v.c = g.Sample(ax, ay); v.c.a *= globalAlpha; l.Add(v);
                v.p = Tx(bx, ay); v.c = g.Sample(bx, ay); v.c.a *= globalAlpha; l.Add(v);
                v.p = Tx(bx, by); v.c = g.Sample(bx, by); v.c.a *= globalAlpha; l.Add(v);
                v.p = Tx(ax, by); v.c = g.Sample(ax, by); v.c.a *= globalAlpha; l.Add(v);
                EmitConvex(l, SolidOp());
            }
        }
    }

    public void FillRect(float x, float y, float w, float h)
    {
        BeginPath();
        Rect(x, y, w, h);
        Fill();
    }

    public void StrokeRect(float x, float y, float w, float h)
    {
        BeginPath();
        Rect(x, y, w, h);
        Stroke();
    }

    static bool PointInTri(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
    {
        float d1 = Cross(b - a, p - a), d2 = Cross(c - b, p - b), d3 = Cross(a - c, p - c);
        bool neg = (d1 < 0f) || (d2 < 0f) || (d3 < 0f);
        bool pos = (d1 > 0f) || (d2 > 0f) || (d3 > 0f);
        return !(neg && pos);
    }

    static List<int> EarClip(List<Vector2> poly)
    {
        int n = poly.Count;
        var idx = new List<int>(n);
        for (int i = 0; i < n; i++) idx.Add(i);
        var res = new List<int>();
        if (SignedArea(poly) < 0f) idx.Reverse();
        int guard = 0;
        while (idx.Count > 3 && guard++ < 20000)
        {
            bool clipped = false;
            for (int i = 0; i < idx.Count; i++)
            {
                int i0 = idx[(i + idx.Count - 1) % idx.Count], i1 = idx[i], i2 = idx[(i + 1) % idx.Count];
                Vector2 a = poly[i0], b = poly[i1], c = poly[i2];
                if (Cross(b - a, c - a) <= 1e-9f) continue;
                bool ok = true;
                for (int j = 0; j < idx.Count; j++)
                {
                    int ij = idx[j];
                    if (ij == i0 || ij == i1 || ij == i2) continue;
                    if (PointInTri(poly[ij], a, b, c)) { ok = false; break; }
                }
                if (!ok) continue;
                res.Add(i0); res.Add(i1); res.Add(i2);
                idx.RemoveAt(i);
                clipped = true;
                break;
            }
            if (!clipped) break;
        }
        if (idx.Count == 3) { res.Add(idx[0]); res.Add(idx[1]); res.Add(idx[2]); }
        else for (int i = 1; i + 1 < idx.Count; i++) { res.Add(idx[0]); res.Add(idx[i]); res.Add(idx[i + 1]); }
        return res;
    }

    // ---------------- 文字 ----------------
    public void SetFont(float size, int weight)
    {
        fontSize = size;
        fontWeight = weight;
    }

    // 字形按「字号 × 当前变换缩放」光栅化，再按该缩放折算回逻辑坐标：
    // 浏览器在 devicePixelRatio 下就是按设备像素栅格化文字的，Unity 动态字体需显式这样做，
    // 否则字形位图只有逻辑像素那么大，放大后必然发糊。
    static float TransformScale(float a, float b)
    {
        float k = Mathf.Sqrt(a * a + b * b);
        return k < 1e-4f ? 1f : k;
    }

    static int TextPixelSize(TextRec t)
    {
        return Mathf.Max(1, Mathf.RoundToInt(t.size * TransformScale(t.a, t.b)));
    }

    public float MeasureText(string s)
    {
        if (string.IsNullOrEmpty(s)) return 0f;
        float k = TransformScale(ma, mb);
        int size = Mathf.Max(1, Mathf.RoundToInt(fontSize * k));
        int fi = fonts.IndexFor(fontWeight);
        float w = 0f;
        for (int i = 0; i < s.Length; i++)
        {
            CharacterInfo ci;
            if (fonts.GetInfo(fi, s[i], size, out ci)) w += ci.advance;
        }
        return w / k;
    }

    public void FillText(string s, float x, float y)
    {
        if (string.IsNullOrEmpty(s)) return;
        Color col = fillStyle.color;
        col.a *= globalAlpha;
        var rec = new TextRec
        {
            s = s, x = x, y = y,
            a = ma, b = mb, c = mc, d = md, e = me, f = mf,
            size = FontSizeInt,
            fontIdx = fonts.IndexFor(fontWeight),
            align = textAlign,
            baseline = textBaseline,
            color = col,
            clip = clip,
            tris = new List<int>()
        };
        ops.Add(new Op { mat = 1 + rec.fontIdx, text = rec, tris = rec.tris });
    }

    void BuildText(TextRec t)
    {
        int n = t.s.Length;
        float k = TransformScale(t.a, t.b);
        float inv = 1f / k;
        int px = TextPixelSize(t);
        var infos = new CharacterInfo[n];
        var has = new bool[n];
        float total = 0f;
        for (int i = 0; i < n; i++)
        {
            has[i] = fonts.GetInfo(t.fontIdx, t.s[i], px, out infos[i]);
            if (has[i]) total += infos[i].advance;
        }
        float pen = t.align == 1 ? t.x - total * inv * 0.5f : (t.align == 2 ? t.x - total * inv : t.x);
        float baseY = t.baseline == 1 ? t.y - t.size * 0.2f : t.y;
        float sa = t.a, sb = t.b, sc = t.c, sd = t.d, se = t.e, sf = t.f;
        var op = new Op { mat = 1 + t.fontIdx, tris = t.tris };
        List<Vector2> savedClip = clip;
        clip = t.clip;
        for (int i = 0; i < n; i++)
        {
            if (!has[i]) continue;
            CharacterInfo ci = infos[i];
            // 注意：Unity 的 Rect 在高度为负时不做归一化，vert.yMax 其实是底边、vert.yMin 才是顶边。
            // 动态字体的 vert 形如 (x, 顶边 y, 宽, -高)，y 以基线为 0、向上为正。
            float gx0 = pen + ci.vert.x * inv, gx1 = pen + (ci.vert.x + ci.vert.width) * inv;
            float gyTop = baseY - ci.vert.y * inv, gyBot = baseY - (ci.vert.y + ci.vert.height) * inv;
            var l = new List<PV>(4);
            PV v; v.c = t.color;
            v.p = new Vector2(sa * gx0 + sc * gyTop + se, sb * gx0 + sd * gyTop + sf); v.uv = ci.uvTopLeft; l.Add(v);
            v.p = new Vector2(sa * gx1 + sc * gyTop + se, sb * gx1 + sd * gyTop + sf); v.uv = ci.uvTopRight; l.Add(v);
            v.p = new Vector2(sa * gx1 + sc * gyBot + se, sb * gx1 + sd * gyBot + sf); v.uv = ci.uvBottomRight; l.Add(v);
            v.p = new Vector2(sa * gx0 + sc * gyBot + se, sb * gx0 + sd * gyBot + sf); v.uv = ci.uvBottomLeft; l.Add(v);
            EmitConvex(l, op);
            pen += ci.advance * inv;
        }
        clip = savedClip;
    }

    // ---------------- 其它 ----------------
    public InkGradient CreateRadialGradient(float x0, float y0, float r0, float x1, float y1, float r1)
    {
        return new InkGradient { x0 = x0, y0 = y0, r0 = r0, x1 = x1, y1 = y1, r1 = r1 };
    }

    public void DrawImage(InkGrain g, float x, float y)
    {
        if (g == null) return;
        Color pc = g.paper; pc.a *= globalAlpha;
        EmitQuad(new Vector2(x, y), new Vector2(x + g.w, y), new Vector2(x + g.w, y + g.h), new Vector2(x, y + g.h), pc);
        Color lc = g.lineColor; lc.a *= globalAlpha;
        float hw = g.lineWidth * 0.5f;
        for (int i = 0; i < g.lines.Count; i++)
        {
            Vector4 v = g.lines[i];
            Vector2 p0 = new Vector2(v.x, v.y), p1 = new Vector2(v.z, v.w);
            Vector2 d = p1 - p0;
            float len = d.magnitude;
            if (len < 1e-5f) continue;
            d /= len;
            Vector2 nn = new Vector2(-d.y, d.x) * hw;
            EmitQuad(p0 + nn, p1 + nn, p1 - nn, p0 - nn, lc);
        }
        Color dc = g.dotColor; dc.a *= globalAlpha;
        for (int i = 0; i < g.dots.Count; i++)
        {
            Vector2 p = g.dots[i];
            EmitQuad(new Vector2(p.x, p.y), new Vector2(p.x + 1f, p.y), new Vector2(p.x + 1f, p.y + 1f), new Vector2(p.x, p.y + 1f), dc);
        }
    }

    // 提交：先请求全部字形（避免中途重建图集导致 UV 失效），再生成文字三角形。
    public void Flush()
    {
        for (int i = 0; i < ops.Count; i++)
        {
            var t = ops[i].text;
            if (t != null) fonts.Request(t.fontIdx, t.s, TextPixelSize(t));
        }
        for (int i = 0; i < ops.Count; i++)
        {
            var t = ops[i].text;
            if (t != null) BuildText(t);
        }
    }
}