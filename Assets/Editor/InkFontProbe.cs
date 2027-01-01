// 临时探测：字体图集格式与像素内容，确认文字着色器应取 alpha 还是 rgb。
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class InkFontProbe
{
    public static void Run()
    {
        Font f = Resources.Load<Font>("Fonts/InkFontRegular");
        if (f == null) { Debug.Log("[PROBE] no font"); return; }
        f.RequestCharactersInTexture("墨A", 16, FontStyle.Normal);
        Texture tex = f.material != null ? f.material.mainTexture : null;
        Debug.Log("[PROBE] tex=" + tex + " type=" + (tex != null ? tex.GetType().Name : "-"));
        Texture2D t2 = tex as Texture2D;
        if (t2 == null) return;
        Debug.Log("[PROBE] format=" + t2.format + " size=" + t2.width + "x" + t2.height + " readable=" + t2.isReadable);
        CharacterInfo ci;
        if (!f.GetCharacterInfo('A', out ci, 16, FontStyle.Normal)) { Debug.Log("[PROBE] no char info"); return; }
        float u0 = Mathf.Min(ci.uvBottomLeft.x, ci.uvTopLeft.x), u1 = Mathf.Max(ci.uvBottomRight.x, ci.uvTopRight.x);
        float v0 = Mathf.Min(ci.uvBottomLeft.y, ci.uvTopLeft.y), v1 = Mathf.Max(ci.uvBottomRight.y, ci.uvTopRight.y);
        Debug.Log("[PROBE] glyph uv u=[" + u0 + "," + u1 + "] v=[" + v0 + "," + v1 + "]");
        try
        {
            for (int i = 0; i <= 4; i++)
            {
                float u = Mathf.Lerp(u0, u1, i / 4f), v = Mathf.Lerp(v0, v1, 0.5f);
                Color c = t2.GetPixel(Mathf.Clamp(Mathf.RoundToInt(u * t2.width), 0, t2.width - 1),
                                     Mathf.Clamp(Mathf.RoundToInt(v * t2.height), 0, t2.height - 1));
                Debug.Log("[PROBE] px(" + i + ") = " + c);
            }
        }
        catch (System.Exception e) { Debug.Log("[PROBE] GetPixel failed: " + e.Message); }
    }
}
#endif
