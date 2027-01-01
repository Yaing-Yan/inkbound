// 页面间的镜头平移转场（非线性）：旧页滑出、新页滑入。
// 墨迹转场只用于「新战」与「自存档续战」；其余页面切换走这里。
using System;
using UnityEngine;

public partial class InkGame
{
    public const double PAN_DUR = 0.30;
    public double panT = -1;
    string panFrom = "";
    int panDir = 0;                       // 0 水平 / 1 垂直
    int panSign = 1;                      // +1 前进 / -1 后退

    public bool panBusy { get { return panT >= 0; } }

    public void startPan(string from, string to)
    {
        if (string.IsNullOrEmpty(from) || from == to) return;
        bool pageFrom = from == "menu" || from == "settings" || from == "log";
        bool pageTo = to == "menu" || to == "settings" || to == "log";
        if (pageFrom && pageTo)
        {
            panDir = 0;                                           // [A]B → A[B]
            int fi = from == "menu" ? 0 : (from == "settings" ? 1 : 2);
            int ti = to == "menu" ? 0 : (to == "settings" ? 1 : 2);
            panSign = ti > fi ? 1 : -1;
        }
        else if ((from == "pause" || from == "over") && to == "menu")
        {
            panDir = 1;                                           // 垂直
            panSign = 1;
        }
        else return;                                              // play 相关不平移
        panFrom = from;
        panT = 0;
    }

    void drawPage(string m)
    {
        if (m == "menu") { drawMenuBg(); drawMenuLife(); drawMenu(); }
        else if (m == "log") drawLog();
        else if (m == "settings") drawSettings();
        else if (m == "pause") drawPause();
        else if (m == "over") drawOver();
    }

    public void drawPan()
    {
        if (panT < 0) return;
        double u = InkDesign.InOutCubic(panT / PAN_DUR);
        double off = panSign > 0 ? 1.0 : -1.0;
        if (panDir == 0)
        {
            ctx.Save(); ctx.Translate((float)(-W * u * off), 0f); drawPage(panFrom); ctx.Restore();
            ctx.Save(); ctx.Translate((float)(W * (1 - u) * off), 0f); drawPage(mode); ctx.Restore();
        }
        else
        {
            ctx.Save(); ctx.Translate(0f, (float)(-H * u * off)); drawPage(panFrom); ctx.Restore();
            ctx.Save(); ctx.Translate(0f, (float)(H * (1 - u) * off)); drawPage(mode); ctx.Restore();
        }
    }
}
