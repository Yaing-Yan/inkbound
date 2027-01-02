# 墨界 INKBOUND · 墨潮篇 —— Unity 转译更新日志

源网页：`index.html`（2764 行，`VER = version-080126`）。本文件记录 Unity 转译工程自身的改动；
游戏内容（文案、数值、玩法、界面、存档格式）一律与网页版一致，不做改动。

## 2027-01-01 · Unity 转译版

### 新增
- 从 `index.html` 逐函数转译为 Unity 工程（`InkBound/`），数值全部使用 double，
  `Math.round` 统一转译为 `floor(x + 0.5)`。
- 自研 Canvas 2D 兼容渲染层（`InkCanvas.cs`）：变换栈、路径、裁剪、描边斜接、耳切填充、
  径向渐变、延迟文字提交；配合两个着色器（`Ink/Solid`、`Ink/Textured`）与离屏
  RenderTexture，保真网页版的 `S.res` 渲染倍率（画布尺寸 = `round(W*BS) × round(H*BS)`）。
- 存档与设置改用自写 JSON（`InkJson.cs`），保留原版的字段存在性校验与旧档兼容；
  `localStorage` → `PlayerPrefs`；桌面与移动端导出/导入读写
  `Application.persistentDataPath/inkbound_save.json`。
- WebGL 端经 jslib 保持浏览器行为：Blob 下载导出、`input[type=file]` + `FileReader` 导入、
  `navigator.vibrate` 震动、`prefers-color-scheme` 昼夜跟随、`innerWidth/innerHeight` 作为逻辑尺寸。
- 打包开源楷体风格字体「霞鹜文楷 LXGW WenKai v1.530」（SIL OFL 1.1，许可证见
  `Assets/Resources/Fonts/OFL.txt`），对应原网页字体栈 `'Kaiti SC','KaiTi','STKaiti','FangSong',serif`；
  常规体对应字重 500，中等体对应字重 700。
- 四平台构建脚本 `Editor/BuildAll.cs`（WebGL / Linux / Android / iOS）与一次性工程配置
  `Editor/InkSetup.cs`；无头冒烟测试 `Editor/InkSmoke.cs`（自动打怪 bot，覆盖全部敌人与子弹类型）。
- iOS 编译工作流 `.github/workflows/ios.yml`：macOS runner 上由 Unity 生成 Xcode 工程，
  再用 `xcodebuild` 编译出 `.app`（无签名）。

### 修复
- 文字上下颠倒：Unity 的 `Rect` 在高度为负时不做归一化，动态字体的 `CharacterInfo.vert`
  形如 `(x, 顶边 y, 宽, -高)`，原实现误用 `vert.yMax / vert.yMin`（实际是底边 / 顶边）。
  改为直接使用 `vert.y` 与 `vert.y + vert.height`。
- 夜间主题文字恒为黑色：Unity 动态字体图集格式为 `Alpha8`，RGB 无意义。
  `Ink/Textured` 改为只取 alpha、颜色完全由顶点色决定。
- WebGL 页面出现白框与 Unity 标志：改用自定义模板 `Assets/WebGLTemplates/InkBound`，
  画布铺满窗口，页面样式与原网页一致（`background:#e7e2d4`、禁用选中与点按高亮、
  `touch-action:none`），并随主题同步页面底色。
- WebGL 编译失败：`Handheld` 在 WebGL 不存在，震动改为 `navigator.vibrate`（与原网页一致）。
- 失焦即冻结：`runInBackground` 改为 true。网页版失焦只是进入暂停界面、仍然继续渲染，
  失焦暂停由 `OnApplicationFocus → InkGame.OnBlur()` 负责。
- 空场景：批量模式下新建的 GameObject 未写入场景文件，构建出的游戏无法启动；
  `InkSetup` 现在会重新打开场景复核物体数量。
- 键盘映射：`KeyCode` 的字母成员名是 `A…Z` 而非 `KeyA…KeyZ`，静态构造在运行时抛异常。

### 已知差异（非内容改动）
- 渲染目标按网页版逻辑取 `W*BS`，移动端不做超采样，因此在高分屏上与网页版一样会略微发虚。
- 移动端帧率上限设为 60（网页版跟随浏览器刷新率）。
- 打包字体为完整字库（约 26 MB × 2），WebGL 首次加载体积因此偏大。

## 2027-01-01 · 开屏、更新日志与 iOS 发布

### 新增
- 开屏两屏，皆在游戏画面内以游戏自身笔法绘制（`Assets/Scripts/InkSplash.cs`）：
  第一屏「UpFuture」工作室图标（朱印「上挑之箭」+ 名号 + 墨线），第二屏以抖笔墨线勾勒 Unity 徽标
  （立方体轮廓，几何取自官方徽标，`Assets/Scripts/InkSplashLogo.cs`）并署「MADE WITH UNITY」；
  每屏 2.2 秒，首尾淡入淡出，任意点击 / 按键可跳过。四端一致。
- 游戏内「更新日志」界面新增「Unity 转译版」条目（用户确认加入），列明四端同出、
  内置霞鹜文楷、存档相通、输入与主题等事项；原有条目一字未动。
- iOS 编译工作流改为「提交 Xcode 工程 + macOS runner 直接 `xcodebuild`」：
  不跑 Unity、不需要 `UNITY_LICENSE`，产出未签名 `.app`（`.github/workflows/ios.yml`）。
- 仓库配置 `.gitignore`（忽略 Library/Temp 与各平台构建产物，仅提交 `Builds/iOS`）、
  `.gitattributes`（`UnityRuntime` 234 MB 走 Git LFS）。

### 修复
- WebGL 载入期间在深色系统下会先闪一片亮纸：模板按 `prefers-color-scheme` 预设页面底色。
- WebGL 数据文件改为 Brotli 压缩：gzip 后为 25.8 MiB，超过 Cloudflare Pages 单文件 25 MiB 上限；
  Brotli 约 22 MiB，可正常部署（仍保留解压回退，任意静态托管都能跑）。

### 说明
- 引擎自带开屏（Made with Unity 标志）已关闭：Unity 6.6 在 WebGL 上无法让自定义徽标与引擎标志
  分先后（实测总是同屏出现），故改为全程在游戏画面内自行绘制，顺序固定为「UpFuture」→「MADE WITH UNITY」。
- 许可证为 Unity Personal，但 Unity 6 已允许关闭 / 自定义开屏。

## 2027-01-01 · 界面整理（用户要求）

### 改动
- 首页「墨界」正下方新增版本号「v1.0.0（2027）」，取代原先的 `version-080126` 一行；
  播放器 `bundleVersion` 同步设为 `1.0.0`。
- 删除各处注释小字（均属界面提示文字，非玩法内容）：
  首页三行操作提示、设置页副标题与各行右侧说明、设置页底部与更新日志页底部的操作提示、
  结算页「续战将保留等级…」说明、战斗中底部键位提示行、笔意精进标题后的括号提示。

## 2027-01-01 · P1 视觉原型（设计系统 + 首页）

### 新增
- 设计系统初版 `Assets/Scripts/InkDesign.cs`：8pt 栅格、字号阶梯、缓动库
  （OutExpo / OutCubic / InOutCubic / BackOut / Spring / Staged）。
- 新版首页 `Assets/Scripts/InkMenu.cs`：
  - 背景：四簇抖动边缘墨团缓慢漂移（叠加在纸纹之上、生灵之下）；
  - 题名：入场缩放 + 墨线自左向右写出（笔头带浓墨）；
  - 按钮：宽屏横排居中、窄屏竖排；悬停时上提 + 墨底 + 重描一遍 + 左侧落一笔；按压墨晕；
  - 页面切换：墨渍覆盖→揭开的转场（`drawTrans`）。
- 回退基线：git 标签 `p0-baseline`（P1 之前的状态）。

## 2027-01-02 · Stage 2 HUD 原型 + P1 转场收尾

### HUD 原型（`Assets/Scripts/InkHud.cs`）
- 血量：平滑填充、受击闪白与抖动、低血呼吸（<35%）、数值变化放大。
- 等级 / 经验：升级时数字放大、经验框一闪。
- 得分：变化放大；墨潮阶数变化时一道墨线划过。
- Boss 血条：50% / 25% 阶段刻度；狂暴时状态字呼吸。
- 技能面板：BackOut 上浮入场；大招按钮冷却结束时墨圈扩散。
- 可读性：墨/械/筑行 12→13px、α 0.85→0.9；其余关键信息保持 ≥14px。

### 转场收尾
- 「新战」与「自存档续战」使用墨迹转场（点击 / 键盘 Enter、C、空格均触发）。
- 其余页面切换改为镜头平移（`InkPan.cs`）：菜单↔设置↔日志水平 0.30s InOutCubic，
  前进右进左出、后退反向；暂停/结算→菜单为垂直平移；play 相关不平移。
- 转场期间（`inkBusy` / `panBusy`）吞掉全部输入。






## 2027-01-02 · Stage 3.5 Boss 演出

### 改动（`Assets/Scripts/InkBossFx.cs` 新增）
- **登场**：`bossIntroStart`（在 `bossIntroFX` 里触发）——上下两条抖动墨幕（只压边缘，不挡中央弹幕）、
  名号 64px（OutExpo 入场）+ 墨线 + 「强敌现身 · 第 N 位」，镜头脉冲（`cs × (1 - 0.05·sin)`），持续 1.9s。
- **阶段切换**：血量跌破 50% 时 `bossPhaseFx`——墨环 + 震屏 + 横幅「XX · 狂 暴」（只触发一次）。
- 不改 Boss 行为、数值、碰撞与存档。

## 2027-01-02 · Stage 3.4 弹幕视觉分级

### 改动
- `EBullet` 增加视觉字段 `kind`：Boss「墨瞳」环射弹 → `ring`（高危险）；射者环射弹 → `soft`（特殊）；其余 `normal`。
- 敌弹绘制分类：
  - 普通：细尾（10px）+ 点（2px）；
  - 高危险：加粗弹体（3px）+ 外环（6.5px）；
  - 特殊（环射）：空心环（5.5px）+ 小点。
- 玩家技能弹（`ult`）改为「环 + 核心」。
- 预警 `drawWarn` 重做：外圈固定不闪烁（2.6px），内圆随时间收缩作倒计时，中心十字固定。
- 不改弹幕速度、伤害、碰撞、数量。

## 2027-01-02 · Stage 3.3 敌人反馈

### 改动（`Assets/Scripts/InkEnemyFx.cs` 新增）
- **受击**：`Enemy` 增加 `hitT/hitA`（视觉字段）；命中时记录弹道方向（子弹取 `b.vx/vy`，其余取背离来源方向）。
  绘制改为：整片实心圆闪 → 缩为 0.55r 的核心填充（Boss 0.45r、龙 0.5r）+ 朝受击方向的一道短裂痕 + 3 粒飞溅。
- **死亡**：`deathFx` 按类型加死亡标记（`deathMarks`）：尖刺/分裂/迷你放射 4–7 条短线；蠕虫/墨龙沿身节圆环；
  射者/射尊朝瞄向 5 条针线；Boss 12 条大放射。原有 splat/burst 保留。
- **Boss 基础**：受击时（空闲后首次）加一圈墨环；血量跌破 50% 时一圈大环 + 震屏（`phaseFx` 标记，只触发一次）。
- 不改敌人行为、数值、碰撞与存档。

## 2027-01-02 · Stage 3.2 玩家反馈

### 改动（`Assets/Scripts/InkPlayerFx.cs` 新增）
- **无敌**：删除 `floor(time*14)%2` 整帧跳过；本体始终绘制；外圈为手绘呼吸环（`sCircle` 噪声 + 平滑 sin，α 0.3–0.6）加 4 段断续弧。
- **受击**：本体圆闪白 0.09s（描边保持墨色）→ 朝受击方向的两道抖动弧（0.30s）→ 沿受击方向 5 粒墨点扩散（0.45s）；方向取 `hurtPlayer` 已算好的 `a`。
- **拖尾**：12 点折线改为渐细笔触带（四边填充、干笔浓淡），宽度随速度 `P.vx/vy` 变化，α ≤ 0.30。
- **冲刺**：起点到当前位置的渐隐笔触（0.30s）。
- 不改移动、碰撞、无敌时长、技能数值、存档。

## 2027-01-01 · 统一画面缩放（锁定逻辑高度）

### 改动
- 逻辑坐标不再直接取 CSS 像素，而是锁定为「设计高度 720」：`H = 720`、`W = 720 × 宽高比`。
  浏览器缩放与窗口大小只改变画面的物理大小，不改变游戏内部的相对尺度。
- 原因：世界尺寸 `WW()/HH() = W/H × worldScale()`，此前 W/H 取 `innerWidth/innerHeight`，
  浏览器缩放会改变可活动区域与版式；锁定后缩放不再影响游戏。
- 渲染倍率仍按设备像素取（`S.res × Screen.width / W`，上限由 3 提高到 4，覆盖高分屏手机）。


## 2027-01-01 · 清晰度与导入修复

### 修复
- **WebGL 画面发糊（像蒙了一层纱）**：离屏渲染目标原先按 CSS 像素取尺寸（840×913），而 WebGL 的 canvas 会按
  devicePixelRatio 放大（1400×1521），整幅画面被 GPU 双线性放大。现在渲染倍率 = `S.res` × 设备像素比，
  渲染目标与 canvas 1:1；实测清晰度指标 46.6 → 157.6（网页版同条件 170.9）。
- **文字发虚**：Unity 动态字体按逻辑字号光栅化，放大后必然发虚；现按「字号 × 当前变换缩放」光栅化字形，
  再折算回逻辑坐标，与浏览器在 devicePixelRatio 下的做法一致。
- **导入存档报 `ReferenceError: allocate is not defined` 并卡死**：jslib 的 `InkPollPicked` 用了 Emscripten 的
  `allocate / intArrayFromString / ALLOC_NORMAL`，Unity 6 的运行时里取不到这些符号。改为
  `InkPickedLen` + `InkPickedCopy`，由 C# 提供缓冲区拷贝；已实测导入成功与无效存档两种提示均正常。
- 画质三档的差异此前被发糊掩盖（纸纹密度、粒子数量、首页墨虫数 14/10/6 其实都有变化），修复后可见。



