// 极简 JSON 读写：用于存档 / 设置的导入导出，保持与原网页版字段格式一致。
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

public class JVal
{
    public const int KNull = 0, KNum = 1, KStr = 2, KBool = 3, KObj = 4, KArr = 5;
    public int kind = KNull;
    public double num;
    public string str;
    public bool boolean;
    public Dictionary<string, JVal> obj;
    public List<JVal> arr;

    public static JVal Num(double v) { return new JVal { kind = KNum, num = v }; }
    public static JVal Str(string v) { return new JVal { kind = KStr, str = v }; }
    public static JVal Bool(bool v) { return new JVal { kind = KBool, boolean = v }; }
    public static JVal Obj() { return new JVal { kind = KObj, obj = new Dictionary<string, JVal>() }; }
    public static JVal Arr() { return new JVal { kind = KArr, arr = new List<JVal>() }; }

    public bool IsNum { get { return kind == KNum; } }
    public bool IsObj { get { return kind == KObj && obj != null; } }
    public bool IsArr { get { return kind == KArr && arr != null; } }

    public JVal Get(string key)
    {
        if (kind != KObj || obj == null) return null;
        JVal v;
        return obj.TryGetValue(key, out v) ? v : null;
    }

    public double NumOr(double d) { return kind == KNum ? num : d; }
    public string StrOr(string d) { return kind == KStr ? str : d; }
    public bool BoolOr(bool d) { return kind == KBool ? boolean : d; }

    public void Set(string key, JVal v) { obj[key] = v; }
}

public static class InkJson
{
    private class Parser
    {
        public string s;
        public int i;
        public Parser(string s) { this.s = s; i = 0; }

        public void Ws()
        {
            while (i < s.Length)
            {
                char c = s[i];
                if (c == ' ' || c == '\t' || c == '\n' || c == '\r') i++;
                else break;
            }
        }

        public JVal Value()
        {
            Ws();
            if (i >= s.Length) throw new Exception("unexpected end of json");
            char c = s[i];
            if (c == '{') return ObjV();
            if (c == '[') return ArrV();
            if (c == '"') return JVal.Str(StrV());
            if (c == 't') { Expect("true"); return JVal.Bool(true); }
            if (c == 'f') { Expect("false"); return JVal.Bool(false); }
            if (c == 'n') { Expect("null"); return new JVal(); }
            return JVal.Num(NumV());
        }

        void Expect(string w)
        {
            if (i + w.Length > s.Length || string.CompareOrdinal(s, i, w, 0, w.Length) != 0)
                throw new Exception("bad token");
            i += w.Length;
        }

        JVal ObjV()
        {
            var o = JVal.Obj();
            i++; // {
            Ws();
            if (i < s.Length && s[i] == '}') { i++; return o; }
            while (true)
            {
                Ws();
                if (i >= s.Length || s[i] != '"') throw new Exception("bad key");
                string k = StrV();
                Ws();
                if (i >= s.Length || s[i] != ':') throw new Exception("expected :");
                i++;
                o.obj[k] = Value();
                Ws();
                if (i >= s.Length) throw new Exception("unterminated object");
                if (s[i] == ',') { i++; continue; }
                if (s[i] == '}') { i++; break; }
                throw new Exception("bad object");
            }
            return o;
        }

        JVal ArrV()
        {
            var a = JVal.Arr();
            i++; // [
            Ws();
            if (i < s.Length && s[i] == ']') { i++; return a; }
            while (true)
            {
                a.arr.Add(Value());
                Ws();
                if (i >= s.Length) throw new Exception("unterminated array");
                if (s[i] == ',') { i++; continue; }
                if (s[i] == ']') { i++; break; }
                throw new Exception("bad array");
            }
            return a;
        }

        string StrV()
        {
            i++; // "
            var sb = new StringBuilder();
            while (true)
            {
                if (i >= s.Length) throw new Exception("unterminated string");
                char c = s[i++];
                if (c == '"') break;
                if (c == '\\')
                {
                    if (i >= s.Length) throw new Exception("bad escape");
                    char e = s[i++];
                    switch (e)
                    {
                        case '"': sb.Append('"'); break;
                        case '\\': sb.Append('\\'); break;
                        case '/': sb.Append('/'); break;
                        case 'b': sb.Append('\b'); break;
                        case 'f': sb.Append('\f'); break;
                        case 'n': sb.Append('\n'); break;
                        case 'r': sb.Append('\r'); break;
                        case 't': sb.Append('\t'); break;
                        case 'u':
                            if (i + 4 > s.Length) throw new Exception("bad unicode escape");
                            int code = int.Parse(s.Substring(i, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                            i += 4;
                            sb.Append((char)code);
                            break;
                        default: throw new Exception("bad escape");
                    }
                }
                else sb.Append(c);
            }
            return sb.ToString();
        }

        double NumV()
        {
            int start = i;
            if (i < s.Length && (s[i] == '-' || s[i] == '+')) i++;
            while (i < s.Length)
            {
                char c = s[i];
                if ((c >= '0' && c <= '9') || c == '.' || c == 'e' || c == 'E' || c == '+' || c == '-') i++;
                else break;
            }
            if (start == i) throw new Exception("bad number");
            return double.Parse(s.Substring(start, i - start), CultureInfo.InvariantCulture);
        }
    }

    public static JVal Parse(string s)
    {
        if (s == null) throw new Exception("null");
        var p = new Parser(s);
        return p.Value();
    }

    public static string Fmt(double d)
    {
        if (double.IsNaN(d) || double.IsInfinity(d)) return "null";
        if (d == Math.Floor(d) && Math.Abs(d) < 1e15)
            return ((long)d).ToString(CultureInfo.InvariantCulture);
        return d.ToString("R", CultureInfo.InvariantCulture);
    }

    static void WriteStr(StringBuilder sb, string v)
    {
        sb.Append('"');
        foreach (char c in v)
        {
            switch (c)
            {
                case '"': sb.Append("\\\""); break;
                case '\\': sb.Append("\\\\"); break;
                case '\n': sb.Append("\\n"); break;
                case '\r': sb.Append("\\r"); break;
                case '\t': sb.Append("\\t"); break;
                default:
                    if (c < 0x20) sb.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                    else sb.Append(c);
                    break;
            }
        }
        sb.Append('"');
    }

    public static void Write(StringBuilder sb, JVal v)
    {
        if (v == null) { sb.Append("null"); return; }
        switch (v.kind)
        {
            case JVal.KNull: sb.Append("null"); break;
            case JVal.KNum: sb.Append(Fmt(v.num)); break;
            case JVal.KStr: WriteStr(sb, v.str); break;
            case JVal.KBool: sb.Append(v.boolean ? "true" : "false"); break;
            case JVal.KObj:
                sb.Append('{');
                bool first = true;
                foreach (var kv in v.obj)
                {
                    if (!first) sb.Append(',');
                    first = false;
                    WriteStr(sb, kv.Key);
                    sb.Append(':');
                    Write(sb, kv.Value);
                }
                sb.Append('}');
                break;
            case JVal.KArr:
                sb.Append('[');
                for (int i = 0; i < v.arr.Count; i++)
                {
                    if (i > 0) sb.Append(',');
                    Write(sb, v.arr[i]);
                }
                sb.Append(']');
                break;
        }
    }

    public static string Stringify(JVal v)
    {
        var sb = new StringBuilder();
        Write(sb, v);
        return sb.ToString();
    }
}