# 墨界 INKBOUND · 墨潮篇 —— Unity 转译版

由网页版 `index.html`（`VER = version-080126`）逐函数转译而成的 Unity 工程，游戏内容（文案、数值、玩法、
界面、存档格式）与网页版一致。改动记录见 [CHANGELOG.md](CHANGELOG.md)。

## 目录

| 路径 | 说明 |
| --- | --- |
| `Assets/Scripts/` | 游戏源码（Canvas 2D 兼容层 `InkCanvas`、逻辑 `InkGame*`、开屏 `InkSplash` 等） |
| `Assets/Shaders/` → `Assets/Resources/Shaders/` | `Ink/Solid`、`Ink/Textured` |
| `Assets/Resources/Fonts/` | 霞鹜文楷 LXGW WenKai v1.530（SIL OFL 1.1，见 `OFL.txt`） |
| `Assets/Plugins/WebGL/` | jslib：下载 / 选择文件 / 系统昼夜 / 震动 / 页面底色 |
| `Assets/Plugins/iOS/` | `InkNative.mm`：`InkIOSDark()` |
| `Assets/Editor/` | `InkSetup`（工程配置）、`BuildAll`（四平台构建）、`InkSmoke`（无头冒烟） |
| `Builds/iOS/` | 由 Unity 生成的 Xcode 工程（GitHub Actions 直接用它编译） |
| `.github/workflows/ios.yml` | macOS runner 上 `xcodebuild` 编译出未签名 `.app` |

## 本地构建（Linux）

```bash
U=/path/to/Unity-6000.6.10f1/Editor/Unity
P=$(pwd)

# 一次性工程配置（色彩空间、播放器设置、字体导入、主场景、开屏设置）
$U -batchmode -nographics -quit -projectPath $P -executeMethod InkSetup.Run

$U -batchmode -nographics -quit -projectPath $P -executeMethod BuildAll.BuildWebGL
$U -batchmode -nographics -quit -projectPath $P -executeMethod BuildAll.BuildLinux
$U -batchmode -nographics -quit -projectPath $P -executeMethod BuildAll.BuildAndroid
$U -batchmode -nographics -quit -projectPath $P -executeMethod BuildAll.BuildIOS
```

产物：`Builds/WebGL/`、`Builds/Linux/InkBound.x86_64`、`Builds/Android/InkBound.apk`、`Builds/iOS/`（Xcode 工程）。

## iOS

Linux 只能生成 Xcode 工程，最终编译在 macOS 上完成：推送到 GitHub 后手动触发
**Actions → iOS → Run workflow**（或打 `v*` 标签）。工作流只跑 `xcodebuild`，不需要 Unity 许可证；
产物是未签名 `.app`，需要真机安装或上架时自行用 Xcode 签名。
