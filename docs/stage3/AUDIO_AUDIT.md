# Stage 3.6.1 — Audio Audit（只读）

依据：当前提交 `9e830b7` 的源码、`Packages/manifest.json`、`ProjectSettings`、`Builds/WebGL/Build/WebGL.framework.js` 实测。
本轮未改任何代码。

---

## 1. 现状

| 检查项 | 结果 |
| --- | --- |
| 音频资源 | **0 个**（wav/mp3/ogg/aiff 均无） |
| 音频代码 | **0 处**（无 `AudioSource` / `AudioClip` / `AudioListener` / `AudioMixer`） |
| 场景 | `Main.unity` 无 AudioListener |
| 设置项 | 14 项，**无任何音量/静音项** |
| WebGL 构建 | framework.js 中 `AudioContext` / `decodeAudioData` / `createGain` 出现次数 **0** → 音频后端根本没打包进去 |
| 触觉 | 唯一非视觉反馈是 `buzz()` → `navigator.vibrate` |

**结论**：项目当前是"静音"的。不是"有音频但没接上"，而是音频模块被裁掉（没有 AudioListener → Unity WebGL 不初始化音频）。

## 2. 现有资源清单

无。无音乐、无音效、无环境声。

## 3. 缺失的声音类型

| 类别 | 具体 |
| --- | --- |
| UI | 悬停、点击、选择、页面切换、新战、续战、设置项切换、音量调整、错误/不可用、重要信息出现 |
| 玩家 | 受击、无敌进入、技能释放/命中/结束、冲刺、墨量不足 |
| 敌人 | 出现、受击、死亡（按类型区分）、精英出现 |
| 弹幕 | 生成、高危险弹幕预警、命中、消失（**普通弹幕不得逐颗出声**） |
| Boss | 登场、战斗态、狂暴切换、受击、击杀 |
| 音乐 | 主菜单、普通战斗、Boss 战、Boss 狂暴 |
| 环境 | 纸张、墨迹、笔锋、低频空间（不可持续噪声） |

## 4. 建议的声音系统结构

```
InkAudio.cs（新增，单例）
├─ 总线：Master / Music / UI / Combat / Environment / Special
│   └─ 用 AudioMixer 或代码增益（WebGL 下两者都可用；优先代码增益，避免额外资源）
├─ 播放：Play(id, vol, pitch)
│   ├─ 去重：同 id 60ms 内忽略
│   ├─ 并发：Combat ≤ 12，UI ≤ 4，Special ≤ 4；超出按优先级丢弃
│   └─ 池：预建 16 个 AudioSource 复用，禁止每帧 new
├─ 音乐：菜单 / 战斗 / Boss / 狂暴 四态
│   └─ 交叉淡入淡出 0.8s；狂暴叠加层而非硬切
└─ 解锁：首次 pointerdown / keydown / touchstart 时初始化（AudioListener + AudioContext.resume）
```

**合成优先**：`AudioClip.Create` + PCM 运行时生成（零包体），符合 data 23.09 MiB / 上限 25 MiB 的现状。
音乐若需外部素材，走流式加载或极小 ogg。

**接入点**（只加调用，不改逻辑）：
- UI：`InkMenu.updateMenuAnim`（悬停/按压边沿）、`InkGameInput.handleTap`、`InkPan` 转场开始
- 玩家：`hurtPlayer`、`tryDash`、`castUlt`
- 敌人：`enemyHitFx`（受击）、`killEnemy`（死亡）、`spawnBossWave`
- Boss：`bossIntroStart`、`bossPhaseFx`
- 弹幕：`ebullets.Add` 附近按 kind 分级（仅 ring 预警出声，普通弹幕不出声）

## 5. 资源预算与 WebGL 风险

| 项 | 现状/上限 | 结论 |
| --- | --- | --- |
| WebGL data | 23.09 MiB / 25 MiB | **只剩 ~1.9 MiB** → 音效必须程序化合成或极小资源 |
| 音频后端 | 未打包 | 需加 AudioListener 并重建；需验证 framework.js 出现 AudioContext |
| 自动播放策略 | 浏览器要求用户手势 | 首次点击/按键/触摸时解锁；在此之前静音且不报错 |
| 并发 | 无上限概念 | 必须做并发上限与去重，否则密集弹幕会爆音 |
| 内存 | 每音效 PCM 常驻 | 合成音效缓存为 AudioClip，总时长控制在 ~20s 内 |
| 帧率 | 软件渲染 25–33 FPS | 音频应走独立线程，避免主线程解码；不在每帧创建对象 |

## 6. 建议实施顺序

| 步骤 | 内容 | 验收 |
| --- | --- | --- |
| 3.6.2 | 音频架构（总线/池/去重/解锁/设置项） | 静音与音量真实生效 |
| 3.6.3 | UI 音效 | UI 操作录屏含声 |
| 3.6.4 | 战斗音效 | 受击/技能/普通战斗/Boss 录屏含声 |
| 3.6.5 | 音乐与环境 | 菜单/战斗/Boss 切换自然 |
| 3.6.6 | 整合 QA | 性能与资源报告 |
