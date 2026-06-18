# 桌面电子宠物 — 设计文档

> 版本：v1.0
> 日期：2025-06-18
> 平台：Windows / C# WPF (.NET 8)

---

## 1. 概述

构建一个运行在 Windows 桌面的高自主性电子宠物应用。宠物拥有动态演化的个性、真实的心情系统，以及三种可自行切换的视觉风格（像素风 / 2D 动漫风 / 简约矢量风）。用户可以与宠物互动，但宠物可能拒绝互动。

### 核心理念

- **高自主性**：宠物自行决定做什么、何时做、是否回应
- **个性演化**：性格随互动历史动态变化，不依赖预设
- **风格自由**：视觉风格由宠物个性决定，随时可能切换
- **组件化架构**：通过 Component-Based Architecture 实现高可扩展性

---

## 2. 架构总览

### 2.1 三层架构

```
┌──────────────────────────────────────────────────────────────────┐
│                    WPF UI Layer (DesktopPet.App)                   │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐            │
│  │ PixelRender  │  │  Anime2DRender │  │ VectorRender │            │
│  └──────┬───────┘  └──────┬───────┘  └──────┬───────┘            │
│         └──────────────────┼──────────────────┘                   │
│                    ┌───────┴────────┐                             │
│                    │  PetViewModel  │                             │
│                    └───────┬────────┘                             │
├────────────────────────────┼──────────────────────────────────────┤
│                 Service Layer (DesktopPet.Core)                    │
│  ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌─────────────┐          │
│  │ MoodSvc  │ │BehaviorSvc│ │Evolution │ │InteractionSvc│          │
│  └────┬─────┘ └────┬─────┘ └────┬──────┘ └──────┬──────┘          │
│       └──────┬──────┘            │               │                 │
│         ┌────┴────┐              │               │                 │
│         │  Timer  ◄──────────────┘               │                 │
│         └─────────┘                              │                 │
│              │                                   │                 │
├──────────────┼───────────────────────────────────┼─────────────────┤
│         Data Layer (Components)                   │                 │
│  ┌──────────┐ ┌──────────┐ ┌──────────┐          │                 │
│  │Personality│ │   Mood   │ │  Stats   │          │                 │
│  └──────────┘ └──────────┘ └──────────┘          │                 │
│  ┌──────────┐ ┌──────────┐                        │                 │
│  │ Behavior │ │  Render  │                        │                 │
│  └──────────┘ └──────────┘                        │                 │
└──────────────────────────────────────────────────────────────────┘
```

### 2.2 核心原则

- **Components = 纯数据**：可序列化，无业务逻辑，仅存储状态
- **Services = 纯逻辑**：无状态（或仅调度状态），可独立单元测试
- **ViewModel = 适配绑定**：不做业务决策，只做 UI 状态映射
- **依赖倒置**：Service 通过接口依赖，换实现不影响上下游

---

## 3. Component 定义（数据层）

### 3.1 PersonalityComponent — 个性组件

宠物的核心"灵魂"。四个维度决定行为倾向。

| 字段 | 类型 | 范围 | 说明 |
|------|------|------|------|
| Activity | double | 0.0~1.0 | 活泼度。越高越爱动（跳、走），越低越爱安静（趴、睡） |
| Affinity | double | 0.0~1.0 | 黏人度。越高越爱靠近鼠标/互动，越低越倾向独处 |
| Fickleness | double | 0.0~1.0 | 善变度。越高行为/风格切换越频繁，越低越稳定一致 |
| Moodiness | double | 0.0~1.0 | 情绪化。越高心情波动幅度越大，越低心情越平稳 |
| BornAt | DateTime | — | 创建时间，用于计算"年龄"及某些行为阈值 |
| TotalInteractions | long | — | 累计互动次数，影响某些演化路径的解锁 |

### 3.2 MoodComponent — 心情组件

| 字段 | 类型 | 说明 |
|------|------|------|
| CurrentMood | MoodKind | 当前心情（见 4.1 枚举定义） |
| MoodStrength | double | 当前心情强度 0.0~1.0。强度越高行为表现越明显 |
| MoodHistory | Queue\<MoodRecord\> | 最近 24 小时的心情记录，用于演化计算。每条含(时间戳,心情,强度) |
| LastChangedAt | DateTime? | 上次心情变化时间，用于善变度判定 |

### 3.3 StatsComponent — 状态组件

| 字段 | 类型 | 说明 |
|------|------|------|
| Energy | double | 精力值 0.0~1.0。随时间自然下降，互动/喂食可恢复 |
| LastInteractionAt | DateTime? | 上次互动时间。距离越久，部分心情概率变化 |
| TodayInteractCount | int | 今日互动次数。每天 0 点重置 |
| ConsecutiveIgnoreDays | int | 连续不互动天数。影响 Affinity 下降速率 |

### 3.4 BehaviorComponent — 行为组件

| 字段 | 类型 | 说明 |
|------|------|------|
| Current | BehaviorKind | 当前正在执行的行为（见 4.2 枚举定义） |
| Queue | Queue\<BehaviorKind\> | 自主行为队列，BehaviorService 预填的下几步行为 |
| LastAt | DateTime? | 上次行为切换时间 |
| IsInteractable | bool | 是否接受互动。Grumpy/Sleep 时为 false |
| InteractRefusalCount | int | 今日拒绝互动次数（用于 Grumpy 信心积累） |

### 3.5 RenderComponent — 渲染组件

| 字段 | 类型 | 说明 |
|------|------|------|
| Style | RenderStyle | 当前视觉风格（Pixel / Anime2D / Vector），见 4.3 |
| AnimationState | string | 当前动画名称，如 "idle_01", "walk_03" |
| AnimationProgress | double | 当前动画进度 0.0~1.0 |
| Position | Point | 在桌面坐标系中的位置 |
| ZOrder | int | 图层层级（默认 0，与其他窗口关系由系统控制） |

---

## 4. 枚举定义

### 4.1 MoodKind — 心情类型

```csharp
public enum MoodKind
{
    Happy,   // 开心：默认状态，活跃好动
    Bored,   // 无聊：缺互动，行为平淡
    Tired,   // 疲惫：精力低，想休息
    Excited, // 兴奋：刚互动完/精力充沛
    Grumpy,  // 暴躁：多次被骚扰/精力低+被互动
    Calm     // 平静：温和状态，不悲不喜
}
```

### 4.2 BehaviorKind — 行为类型

```csharp
public enum BehaviorKind
{
    Idle,    // 待机：最小幅度动作，适合任何状态
    Walk,    // 行走：在桌面上水平移动
    Jump,    // 跳跃：表达兴奋或引起注意
    Sit,     // 坐下：安静状态
    Sleep,   // 睡觉：精力极低时进入
    Approach,// 靠近：向鼠标位置移动（黏人表现）
    Retreat, // 退避：远离鼠标（不爽表现）
    Interact// 互动：对用户操作的主动回应
}
```

### 4.3 RenderStyle — 视觉风格

```csharp
public enum RenderStyle
{
    Pixel,    // 像素风：经典精灵图逐帧切换
    Anime2D,  // 2D 动漫风：分层骨骼动画
    Vector    // 简约矢量风：WPF DrawingContext 实时绘制
}
```

---

## 5. Service 定义（逻辑层）

### 5.1 MoodService — 心情计算引擎

**职责**：根据个性 + 状态 + 环境计算出当前心情及强度。

**输入**：
- PersonalityComponent（个性维度）
- StatsComponent（精力值、互动记录）
- 环境信息（当前时间、距上次互动时长）

**处理流程**：
1. **基准心情计算**：
   - Energy < 0.2 → Tired
   - 距上次互动 > 4h + Energy > 0.5 → Bored
   - 距上次互动 < 5min + Energy > 0.6 → Excited
   - 默认 → 取最近心情做平滑过渡
2. **个性偏移**：
   - Moodiness 越高，上述基准判定越容易偏移到相邻心情
   - Activity 低时更倾向 Calm/Bored，高时更倾向 Happy/Excited
3. **强度计算**：
   - 心情越"极端"（Excited/Grumpy），MoodStrength 越高
   - Calm 的强度天然偏低
4. **记录**：每次新心情产生，写入 MoodHistory

**输出**：(MoodKind currentMood, double strength)

### 5.2 BehaviorService — 自主行为调度器

**职责**：根据当前心情编排行为序列，驱动宠物自主活动。

**核心循环**（每 1~2 秒 tick 一次）：

1. 从 MoodService 获取当前心情及强度
2. 根据心情查行为偏好表：

| 心情 | 高频行为 | 低频行为 | 是否可互动 |
|------|----------|----------|-----------|
| Happy | Walk, Jump, Approach | Idle | true |
| Bored | Walk, Idle | 任何活跃行为 | true |
| Tired | Sleep, Idle | Walk | false |
| Excited | Jump, Approach, Walk | Idle | true |
| Grumpy | Retreat, Idle | 任何亲近行为 | false |
| Calm | Idle, Sit, Walk | Jump | true |

3. **行为组合**：每次 tick 往 Queue 放入 2-3 个连续行为（如 [Walk, Idle, Jump]），避免生硬单帧切换
4. **风格切换判定**：
   - 每次生成行为时，以 Fickleness 概率判定是否切换 RenderStyle
   - 切换后锁定该风格至少 N 个 tick（善变度越低，N 越大）
5. **位置边界**：行为生成时确保 Position 不超出屏幕可视范围

**输出**：BehaviorComponent 更新（Current + Queue + IsInteractable）

### 5.3 InteractionService — 用户交互处理

**职责**：处理用户与宠物的所有互动，更新状态并触发反馈。

**交互类型**：

| 操作 | 条件 | 反应 |
|------|------|------|
| 左键点击 | IsInteractable=true | 播放互动动画，Stats.Energy↑ 0.05，Stats.InteractCount++ |
| 左键点击 | IsInteractable=false | 宠物"扭头走开"或缩一下，InteractRefusalCount++ |
| 拖拽 | 总是 | 跟随鼠标移动，松开后播放落地动画 |
| 拖拽+甩 | 拖拽后快速松开 | 根据心情：Happy→旋转落地 Excited→弹跳 Grumpy→不理 |
| 右键菜单 | 总是 | 弹出操作菜单（暂定：互动/喂食/查看状态/设置） |
| 鼠标悬停 | IsInteractable=true | 宠物转头看鼠标方向 |
| 鼠标悬停 | IsInteractable=false | 无反应或背对鼠标 |

**边界处理**：
- 点击到非互动区域 → 鼠标穿透（WS_EX_TRANSPARENT）
- 连续快速点击 → 超过阈值后自动进入 Grumpy + 拒绝互动冷却期

### 5.4 EvolutionService — 性格演化引擎

**职责**：每日根据互动历史微调 PersonalityComponent 各维度。

**触发时机**：应用程序启动时检测跨天。

**演化规则**：

| 条件 | 影响 |
|------|------|
| YesterdayInteractCount > 高阈值 | Affinity += 0.003 |
| YesterdayInteractCount == 0 | Affinity -= 0.005 |
| 心情历史中 Grumpy 占比 > 30% | Affinity -= 0.008，Moodiness += 0.005 |
| 心情历史中 Excited 占比 > 40% | Activity += 0.005 |
| 风格切换次数 > 高阈值 | Fickleness += 0.003 |
| 连续 3 天互动量稳定 | 所有维度变化幅度衰减（"成熟"机制） |
| ConsecutiveIgnoreDays > 3 | Affinity 下降速度翻倍 |

**安全约束**：
- 所有维度的值 clamp 到 [0.0, 1.0]
- 单次调整幅度 < 0.01，避免突变
- 可设置 PersonalityLock = true 暂停演化（用户手动开关）

### 5.5 RenderService — 渲染调度

**职责**：将行为转换为具体动画渲染。

**核心接口**：
```csharp
public interface IRenderEngine
{
    /// <summary>
    /// 渲染指定行为在当前心情下的动画帧
    /// </summary>
    /// <param name="behavior">当前行为</param>
    /// <param name="mood">当前心情</param>
    /// <param name="strength">心情强度，影响动画幅度</param>
    /// <param name="progress">动画进度 0.0~1.0</param>
    /// <returns>渲染后的位图</returns>
    BitmapSource RenderFrame(BehaviorKind behavior, MoodKind mood, double strength, double progress);

    /// <summary>
    /// 切换动画时重置内部状态
    /// </summary>
    void ResetAnimation();

    /// <summary>
    /// 获取引擎偏好尺寸
    /// </summary>
    Size PreferredSize { get; }
}
```

**各引擎说明**：

| 引擎 | 实现方式 | 资源形式 | 特点 |
|------|----------|----------|------|
| PixelRenderEngine | 预渲染精灵图，按行为/心情索引帧 | PNG 精灵表 (spritesheet) | 帧切换最快，最轻量 |
| Anime2DRenderEngine | 分层部位组合（身体/眼睛/嘴/尾巴），每层独立变换 | PNG 素材部件 | 表情丰富，动画平滑 |
| VectorRenderEngine | WPF DrawingContext / PathGeometry 实时绘制 | C# 代码定义形状 | 无外部资源，无限缩放 |

---

## 6. 桌面窗口与穿透

### 6.1 DesktopOverlayWindow

```csharp
/// <summary>
/// 桌面覆盖窗口。特性：
/// - 无边框、透明背景、始终置顶
/// - 宠物区域响应交互，其余区域鼠标穿透
/// - 不阻挡桌面图标点击
/// </summary>
public class DesktopOverlayWindow : Window
{
    // WindowStyle = None
    // AllowsTransparency = true
    // Topmost = true
    // ShowInTaskbar = false
    
    // 通过 Win32 WS_EX_TRANSPARENT + 自定义 HitTest 实现区域穿透
}
```

### 6.2 穿透机制

- 标记 `WS_EX_TRANSPARENT | WS_EX_LAYERED` 扩展样式
- 在 `HitTest` 中判断点击位置是否在宠物渲染区域内
- 在区域内 → 正常路由事件
- 在区域外 → 返回 `HitTestResultBehavior.Stop` + 让窗口透明穿透

---

## 7. 主数据流

### 7.1 自主行为循环

```
System.Timers.Timer (每 1500ms)
  │
  ├─ MoodService.Calculate(personality, stats, env)
  │     └─→ MoodComponent.CurrentMood + MoodStrength
  │
  ├─ BehaviorService.Evaluate(mood, personality, behavior)
  │     └─→ BehaviorComponent.Current + Queue + IsInteractable
  │         └─→ RenderComponent.Style (Fickleness 判定是否需要切换)
  │
  └─ RenderService.RenderFrame(behavior, mood, strength, progress)
        └─→ BitmapSource → PetViewModel → UI 绑定更新
```

### 7.2 互动响应循环

```
用户操作 (MouseDown/MouseMove/MouseUp)
  │
  ├─ InteractionService.HandleInput(event, petEntity)
  │     ├─ StatsComponent (Energy, InteractCount 等)
  │     ├─ BehaviorComponent.IsInteractable 判定
  │     └─ BehaviorComponent (拒绝互动时的响应行为)
  │
  └─ MoodService.Reevaluate(triggeredByInteraction=true)
        └─ 立即重新计算心情（非等待 tick）
```

### 7.3 演化流程

```
每次启动时 → 检测跨天
  │
  └─ EvolutionService.Evolve(personality, moodHistory, stats)
        ├─ 读取 MoodHistory 24h 统计数据
        ├─ 按演化规则微调 Personality 各维度
        └─ 清空 MoodHistory（已归档到演化日志）
```

---

## 8. 项目结构

```
DesktopPet/
├── DesktopPet.sln
│
├── src/
│   ├── DesktopPet.Core/                    // .NET 8 类库（无 WPF 依赖）
│   │   ├── Components/
│   │   │   ├── PersonalityComponent.cs
│   │   │   ├── MoodComponent.cs
│   │   │   ├── StatsComponent.cs
│   │   │   ├── BehaviorComponent.cs
│   │   │   └── RenderComponent.cs
│   │   ├── Services/
│   │   │   ├── Interfaces/
│   │   │   │   ├── IMoodService.cs
│   │   │   │   ├── IBehaviorService.cs
│   │   │   │   ├── IInteractionService.cs
│   │   │   │   ├── IEvolutionService.cs
│   │   │   │   └── IRenderService.cs
│   │   │   ├── MoodService.cs
│   │   │   ├── BehaviorService.cs
│   │   │   ├── InteractionService.cs
│   │   │   └── EvolutionService.cs
│   │   ├── Models/
│   │   │   ├── MoodKind.cs
│   │   │   ├── BehaviorKind.cs
│   │   │   ├── RenderStyle.cs
│   │   │   └── MoodRecord.cs
│   │   └── DesktopPet.Core.csproj
│   │
│   ├── DesktopPet.Rendering/               // .NET 8 WPF 类库
│   │   ├── IRenderEngine.cs
│   │   ├── Pixel/
│   │   │   └── PixelRenderEngine.cs
│   │   ├── Anime2D/
│   │   │   └── Anime2DRenderEngine.cs
│   │   ├── Vector/
│   │   │   └── VectorRenderEngine.cs
│   │   └── DesktopPet.Rendering.csproj
│   │
│   └── DesktopPet.App/                     // WPF 主程序
│       ├── MainWindow.xaml(.cs)
│       ├── ViewModels/
│       │   └── PetViewModel.cs
│       ├── Controls/
│       │   └── PetCanvas.cs
│       └── App.xaml(.cs)
│       └── DesktopPet.App.csproj
│
├── assets/
│   ├── pixel-sprites/
│   │   └── (TODO: 逐帧精灵图)
│   ├── anime2d-parts/
│   │   └── (TODO: 部位素材)
│   └── vector-defs/
│       └── (TODO: 矢量形状定义)
│
└── docs/
    └── superpowers/
        └── specs/
            └── 2025-06-18-desktop-pet-design.md
```

---

## 9. 边界情况与防御处理

| 场景 | 处理策略 |
|------|----------|
| 宠物被拖拽到屏幕外 | 限制 Position 在屏幕可见区域内 |
| 系统进入锁屏/睡眠 | 暂停行为 tick，恢复时快速演化补偿 |
| 多显示器环境 | 限制在主显示器或启动时让用户选择 |
| 性能低功耗模式 | 降低 tick 频率 (1500ms → 3000ms)，暂停动画 |
| 用户连续暴力点击 | 超过阈值自动进入 Grumpy 并短暂锁定 IsInteractable=false |
| 首次启动无历史数据 | 随机生成 Personality 初始值，所有历史为空时使用默认心情 Happy |

---

## 10. MVP 范围确认

**P0 — 核心必须有**：
- [x] 宠物桌面显示与区域穿透
- [x] 6 种心情驱动系统
- [x] 4 个个性维度的演化系统
- [x] 自主行为调度（走动、 idle、跳跃、睡觉）
- [x] 鼠标交互（点击、拖拽、悬停、右键菜单）
- [x] 3 种视觉风格切换
- [ ] ~~助手功能（天气、系统状态）~~ → P1
- [ ] ~~多角色/多皮肤~~ → P2

---

## 11. 非功能需求

- **内存占用**：Idle 状态 < 80MB
- **CPU 占用**：Idle 状态 CPU < 2%（无动画时暂停渲染 tick）
- **启动时间**：从点击到桌面出现 < 3s
- **帧率**：动画时 30fps，Idle 时 10fps
