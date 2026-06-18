# 桌面电子宠物 - 实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 构建一个运行在 Windows 桌面的高自主性电子宠物，具备动态演化的个性、真实的心情系统，以及3种可自行切换的视觉风格。

**Architecture:** Component-Based Architecture (CBA) —— Components 为纯数据对象，Services 为无状态业务逻辑，通过 WPF MVVM 绑定到 UI。5 个 Component 类型、5 个 Service 模块、3 个 RenderEngine 插拔实现。

**Tech Stack:** .NET 8 / C# 12 / WPF / xUnit + NSubstitute

## Global Constraints

- 所有 Component 为纯数据类，不可包含业务逻辑
- Service 方法必须可独立单元测试
- DesktopPet.Core 不得引用 WPF 程序集
- 所有数值属性必须 clamp 到 [0.0, 1.0]
- 所有 public 字段/属性必须包含 XML 文档注释（`/// <summary>`）
- 枚举定义使用 `int` 作为底层类型

---
## File Structure

```
DesktopPet/
├── DesktopPet.sln
├── src/
│   ├── DesktopPet.Core/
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
│   │   │   │   └── IEvolutionService.cs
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
│   ├── DesktopPet.Rendering/
│   │   ├── IRenderEngine.cs
│   │   ├── Models/
│   │   │   └── RenderFrame.cs
│   │   ├── Pixel/
│   │   │   └── PixelRenderEngine.cs
│   │   ├── Anime2D/
│   │   │   └── Anime2DRenderEngine.cs
│   │   ├── Vector/
│   │   │   └── VectorRenderEngine.cs
│   │   └── DesktopPet.Rendering.csproj
│   ├── DesktopPet.App/
│   │   ├── MainWindow.xaml
│   │   ├── MainWindow.xaml.cs
│   │   ├── ViewModels/
│   │   │   └── PetViewModel.cs
│   │   ├── Controls/
│   │   │   └── PetCanvas.cs
│   │   ├── App.xaml
│   │   ├── App.xaml.cs
│   │   └── DesktopPet.App.csproj
│   └── DesktopPet.Tests/
│       ├── Services/
│       │   ├── MoodServiceTests.cs
│       │   ├── BehaviorServiceTests.cs
│       │   ├── InteractionServiceTests.cs
│       │   └── EvolutionServiceTests.cs
│       └── DesktopPet.Tests.csproj
├── assets/
│   ├── pixel-sprites/
│   ├── anime2d-parts/
│   └── vector-defs/
└── docs/
    └── superpowers/
        ├── specs/
        └── plans/
```

---

### Task 1: 项目脚手架 — 创建 Solution 和所有 Project

**Files:**
- Create: `DesktopPet.sln`
- Create: `src/DesktopPet.Core/DesktopPet.Core.csproj`
- Create: `src/DesktopPet.Rendering/DesktopPet.Rendering.csproj`
- Create: `src/DesktopPet.App/DesktopPet.App.csproj`
- Create: `src/DesktopPet.Tests/DesktopPet.Tests.csproj`

**Interfaces:**
- Produces: 空的 .sln 和 .csproj，构建可通过

- [ ] **Step 1: 创建解决方案目录和 .sln 文件**

```bash
cd /d/claudeCodeCache/MyPj/DesktopPet
dotnet new sln -n DesktopPet
dotnet new classlib -n DesktopPet.Core -o src/DesktopPet.Core
dotnet new classlib -n DesktopPet.Rendering -o src/DesktopPet.Rendering
dotnet new wpf -n DesktopPet.App -o src/DesktopPet.App
dotnet new xunit -n DesktopPet.Tests -o src/DesktopPet.Tests

dotnet sln add src/DesktopPet.Core/DesktopPet.Core.csproj
dotnet sln add src/DesktopPet.Rendering/DesktopPet.Rendering.csproj
dotnet sln add src/DesktopPet.App/DesktopPet.App.csproj
dotnet sln add src/DesktopPet.Tests/DesktopPet.Tests.csproj
```

- [ ] **Step 2: 配置项目引用**

```bash
# Rendering 引用 Core
dotnet add src/DesktopPet.Rendering/DesktopPet.Rendering.csproj reference src/DesktopPet.Core/DesktopPet.Core.csproj

# App 引用 Core + Rendering
dotnet add src/DesktopPet.App/DesktopPet.App.csproj reference src/DesktopPet.Core/DesktopPet.Core.csproj
dotnet add src/DesktopPet.App/DesktopPet.App.csproj reference src/DesktopPet.Rendering/DesktopPet.Rendering.csproj

# Tests 引用 Core
dotnet add src/DesktopPet.Tests/DesktopPet.Tests.csproj reference src/DesktopPet.Core/DesktopPet.Core.csproj
dotnet add src/DesktopPet.Tests/DesktopPet.Tests.csproj package NSubstitute
```

- [ ] **Step 3: 删除默认模板文件并验证构建**

```bash
rm src/DesktopPet.Core/Class1.cs
rm src/DesktopPet.Rendering/Class1.cs
rm src/DesktopPet.App/MainWindow.xaml
rm src/DesktopPet.App/MainWindow.xaml.cs
rm src/DesktopPet.Tests/UnitTest1.cs
dotnet build
```

Expected: 构建成功，无错误

- [ ] **Step 4: 设置 Core csproj 启用 nullable + 隐式引用**

编辑 `src/DesktopPet.Core/DesktopPet.Core.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
</Project>
```

编辑 `src/DesktopPet.Tests/DesktopPet.Tests.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <IsPackable>false</IsPackable>
    <IsTestProject>true</IsTestProject>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.8.0" />
    <PackageReference Include="xunit" Version="2.6.0" />
    <PackageReference Include="xunit.runner.visualstudio" Version="2.5.0" />
    <PackageReference Include="NSubstitute" Version="5.1.0" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\DesktopPet.Core\DesktopPet.Core.csproj" />
  </ItemGroup>
</Project>
```

- [ ] **Step 5: 验证最终构建**

```bash
dotnet build
```

Expected: 构建成功，4个项目全部编译通过

- [ ] **Step 6: Commit**

```bash
git add DesktopPet.sln src/
git commit -m "chore: scaffold solution with Core/Rendering/App/Test projects"
```

---

### Task 2: 枚举定义 — Models 层

**Files:**
- Create: `src/DesktopPet.Core/Models/MoodKind.cs`
- Create: `src/DesktopPet.Core/Models/BehaviorKind.cs`
- Create: `src/DesktopPet.Core/Models/RenderStyle.cs`
- Create: `src/DesktopPet.Core/Models/MoodRecord.cs`

**Interfaces:**
- Produces: 四个类型，所有后续 Component 和 Service 的枚举依赖

- [ ] **Step 1: 创建 MoodKind.cs**

```csharp
namespace DesktopPet.Core.Models;

/// <summary>
/// 宠物心情类型。每种心情影响行为选择和动画表现。
/// </summary>
public enum MoodKind
{
    /// <summary>开心：默认状态，活跃好动</summary>
    Happy = 0,
    /// <summary>无聊：缺乏互动，行为平淡</summary>
    Bored = 1,
    /// <summary>疲惫：精力低，倾向休息</summary>
    Tired = 2,
    /// <summary>兴奋：刚互动完或精力充沛</summary>
    Excited = 3,
    /// <summary>暴躁：多次被骚扰或精力低时被互动</summary>
    Grumpy = 4,
    /// <summary>平静：温和状态，不悲不喜</summary>
    Calm = 5
}
```

- [ ] **Step 2: 创建 BehaviorKind.cs**

```csharp
namespace DesktopPet.Core.Models;

/// <summary>
/// 宠物行为类型。每种行为对应一组动画序列。
/// </summary>
public enum BehaviorKind
{
    /// <summary>待机：最小幅度动作，适合任何心情</summary>
    Idle = 0,
    /// <summary>行走：在桌面上水平移动</summary>
    Walk = 1,
    /// <summary>跳跃：表达兴奋或引起注意</summary>
    Jump = 2,
    /// <summary>坐下：安静状态</summary>
    Sit = 3,
    /// <summary>睡觉：精力极低时进入</summary>
    Sleep = 4,
    /// <summary>靠近：向鼠标位置移动（黏人表现）</summary>
    Approach = 5,
    /// <summary>退避：远离鼠标（不爽表现）</summary>
    Retreat = 6,
    /// <summary>互动：对用户操作的主动回应</summary>
    Interact = 7,
    /// <summary>拒绝：明确拒绝互动时的特殊表现</summary>
    Refuse = 8
}
```

- [ ] **Step 3: 创建 RenderStyle.cs**

```csharp
namespace DesktopPet.Core.Models;

/// <summary>
/// 视觉风格类型。宠物可根据个性和心情自行切换。
/// </summary>
public enum RenderStyle
{
    /// <summary>像素风：经典精灵图逐帧切换</summary>
    Pixel = 0,
    /// <summary>2D动漫风：分层骨骼动画</summary>
    Anime2D = 1,
    /// <summary>简约矢量风：WPF DrawingContext 实时绘制</summary>
    Vector = 2
}
```

- [ ] **Step 4: 创建 MoodRecord.cs**

```csharp
namespace DesktopPet.Core.Models;

/// <summary>
/// 心情历史记录条目，用于演化计算。
/// </summary>
public readonly record struct MoodRecord(
    /// <summary>记录时间</summary>
    DateTime Timestamp,
    /// <summary>当时心情</summary>
    MoodKind Mood,
    /// <summary>当时心情强度 0.0~1.0</summary>
    double Strength
);
```

- [ ] **Step 5: 验证构建**

```bash
dotnet build src/DesktopPet.Core
```

Expected: 构建成功

- [ ] **Step 6: Commit**

```bash
git add src/DesktopPet.Core/Models/
git commit -m "feat: add core enum types (MoodKind/BehaviorKind/RenderStyle) and MoodRecord"
```

---

### Task 3: Components — 五个纯数据组件

**Files:**
- Create: `src/DesktopPet.Core/Components/PersonalityComponent.cs`
- Create: `src/DesktopPet.Core/Components/MoodComponent.cs`
- Create: `src/DesktopPet.Core/Components/StatsComponent.cs`
- Create: `src/DesktopPet.Core/Components/BehaviorComponent.cs`
- Create: `src/DesktopPet.Core/Components/RenderComponent.cs`
- Test: 隐式验证（编译即通过）

**Interfaces:**
- Produces: 5 个 Component 类，所有 Service 的输入/输出类型

- [ ] **Step 1: 创建 PersonalityComponent.cs**

```csharp
using DesktopPet.Core.Models;

namespace DesktopPet.Core.Components;

/// <summary>
/// 个性组件。定义宠物的核心性格维度，决定行为倾向和演化方向。
/// 所有维度值范围 0.0~1.0。
/// </summary>
public class PersonalityComponent
{
    /// <summary>活泼度。越高越爱动（跳、走），越低越爱安静（趴、睡）</summary>
    public double Activity { get; set; } = 0.5;

    /// <summary>黏人度。越高越爱靠近鼠标/寻求互动，越低越倾向独处</summary>
    public double Affinity { get; set; } = 0.5;

    /// <summary>善变度。越高行为/风格切换越频繁，越低越稳定一致</summary>
    public double Fickleness { get; set; } = 0.3;

    /// <summary>情绪化。越高心情波动幅度越大，越低心情越平稳</summary>
    public double Moodiness { get; set; } = 0.4;

    /// <summary>宠物出生时间</summary>
    public DateTime BornAt { get; init; } = DateTime.UtcNow;

    /// <summary>累计互动总次数</summary>
    public long TotalInteractions { get; set; } = 0;

    /// <summary>
    /// 是否锁定个性（暂停演化）。
    /// 用户手动开关，锁定后 EvolutionService 跳过该宠物。
    /// </summary>
    public bool IsLocked { get; set; } = false;
}
```

- [ ] **Step 2: 创建 MoodComponent.cs**

```csharp
using DesktopPet.Core.Models;

namespace DesktopPet.Core.Components;

/// <summary>
/// 心情组件。记录宠物当前心情状态及历史。
/// </summary>
public class MoodComponent
{
    /// <summary>当前心情</summary>
    public MoodKind CurrentMood { get; set; } = MoodKind.Happy;

    /// <summary>当前心情强度 0.0~1.0。强度越高行为表现越明显</summary>
    public double MoodStrength { get; set; } = 0.5;

    /// <summary>最近24小时的心情记录，用于演化计算。键为记录时间戳</summary>
    public Queue<MoodRecord> MoodHistory { get; init; } = new();

    /// <summary>上次心情变化时间。null 表示从未变化</summary>
    public DateTime? LastChangedAt { get; set; } = null;
}
```

- [ ] **Step 3: 创建 StatsComponent.cs**

```csharp
namespace DesktopPet.Core.Components;

/// <summary>
/// 状态组件。跟踪宠物的生理状态和互动统计数据。
/// </summary>
public class StatsComponent
{
    /// <summary>精力值 0.0~1.0。随时间自然下降，互动/喂食可恢复</summary>
    public double Energy { get; set; } = 0.8;

    /// <summary>上次互动时间。距离越久，部分心情概率变化</summary>
    public DateTime? LastInteractionAt { get; set; } = null;

    /// <summary>今日互动次数。每天0点重置</summary>
    public int TodayInteractCount { get; set; } = 0;

    /// <summary>连续不互动天数。影响 Affinity 下降速率</summary>
    public int ConsecutiveIgnoreDays { get; set; } = 0;
}
```

- [ ] **Step 4: 创建 BehaviorComponent.cs**

```csharp
using DesktopPet.Core.Models;

namespace DesktopPet.Core.Components;

/// <summary>
/// 行为组件。跟踪宠物当前行为及行为队列。
/// </summary>
public class BehaviorComponent
{
    /// <summary>当前正在执行的行为</summary>
    public BehaviorKind Current { get; set; } = BehaviorKind.Idle;

    /// <summary>自主行为队列，BehaviorService预填的下几步行为</summary>
    public Queue<BehaviorKind> Queue { get; init; } = new();

    /// <summary>上次行为切换时间。null表示从未切换</summary>
    public DateTime? LastAt { get; set; } = null;

    /// <summary>是否接受用户互动。Grumpy/Tired时为false</summary>
    public bool IsInteractable { get; set; } = true;

    /// <summary>今日拒绝互动次数（用于Grumpy信心积累）</summary>
    public int TodayRefusalCount { get; set; } = 0;
}
```

- [ ] **Step 5: 创建 RenderComponent.cs**

```csharp
using DesktopPet.Core.Models;

namespace DesktopPet.Core.Components;

/// <summary>
/// 渲染组件。定义宠物当前的视觉表现状态。
/// </summary>
public class RenderComponent
{
    /// <summary>当前视觉风格</summary>
    public RenderStyle Style { get; set; } = RenderStyle.Pixel;

    /// <summary>当前动画名称，如 "idle_01", "walk_03"</summary>
    public string AnimationState { get; set; } = "idle_00";

    /// <summary>当前动画进度 0.0~1.0</summary>
    public double AnimationProgress { get; set; } = 0.0;

    /// <summary>桌面X坐标</summary>
    public double X { get; set; } = 100;

    /// <summary>桌面Y坐标</summary>
    public double Y { get; set; } = 100;

    /// <summary>当前风格已保持的 tick 数（用于善变度冷却判定）</summary>
    public int StyleHoldTicks { get; set; } = 0;

    /// <summary>更新桌面坐标</summary>
    public void MoveTo(double x, double y)
    {
        X = x;
        Y = y;
    }
}
```

- [ ] **Step 6: 验证构建**

```bash
dotnet build src/DesktopPet.Core
```

Expected: 构建成功

- [ ] **Step 7: Commit**

```bash
git add src/DesktopPet.Core/Components/
git commit -m "feat: add 5 data components (Personality/Mood/Stats/Behavior/Render)"
```

---

### Task 4: 服务接口定义

**Files:**
- Create: `src/DesktopPet.Core/Services/Interfaces/IMoodService.cs`
- Create: `src/DesktopPet.Core/Services/Interfaces/IBehaviorService.cs`
- Create: `src/DesktopPet.Core/Services/Interfaces/IInteractionService.cs`
- Create: `src/DesktopPet.Core/Services/Interfaces/IEvolutionService.cs`

**Interfaces:**
- Produces: 4 个 Service 接口，各 Service 实现的契约

- [ ] **Step 1: 创建 IMoodService.cs**

```csharp
using DesktopPet.Core.Components;
using DesktopPet.Core.Models;

namespace DesktopPet.Core.Services.Interfaces;

/// <summary>
/// 心情计算引擎。根据个性、状态和环境计算当前心情及强度。
/// </summary>
public interface IMoodService
{
    /// <summary>
    /// 计算宠物当前心情。
    /// </summary>
    /// <param name="personality">个性组件</param>
    /// <param name="stats">状态组件</param>
    /// <param name="mood">心情组件（用于历史写入）</param>
    /// <param name="currentTime">当前时间</param>
    /// <param name="triggeredByInteraction">是否由用户互动触发重新计算</param>
    /// <returns>(心情, 强度) 元组</returns>
    (MoodKind mood, double strength) Calculate(
        PersonalityComponent personality,
        StatsComponent stats,
        MoodComponent mood,
        DateTime currentTime,
        bool triggeredByInteraction = false);
}
```

- [ ] **Step 2: 创建 IBehaviorService.cs**

```csharp
using DesktopPet.Core.Components;
using DesktopPet.Core.Models;

namespace DesktopPet.Core.Services.Interfaces;

/// <summary>
/// 自主行为调度器。根据心情编排行为序列。
/// </summary>
public interface IBehaviorService
{
    /// <summary>
    /// 评估并更新宠物的行为。
    /// </summary>
    /// <param name="mood">心情组件</param>
    /// <param name="personality">个性组件</param>
    /// <param name="behavior">行为组件（会被修改）</param>
    /// <param name="render">渲染组件（可能触发风格切换）</param>
    /// <param name="currentTime">当前时间</param>
    void Evaluate(
        MoodComponent mood,
        PersonalityComponent personality,
        BehaviorComponent behavior,
        RenderComponent render,
        DateTime currentTime);
}
```

- [ ] **Step 3: 创建 IInteractionService.cs**

```csharp
using DesktopPet.Core.Components;
using DesktopPet.Core.Models;

namespace DesktopPet.Core.Services.Interfaces;

/// <summary>
/// 用户交互处理。处理点击、拖拽等操作并更新状态。
/// </summary>
public interface IInteractionService
{
    /// <summary>
    /// 处理鼠标点击事件。
    /// </summary>
    /// <param name="stats">状态组件（会被修改）</param>
    /// <param name="behavior">行为组件（会被修改）</param>
    /// <param name="personality">个性组件</param>
    /// <param name="currentTime">当前时间</param>
    /// <returns>是否接受了互动</returns>
    bool HandleClick(
        StatsComponent stats,
        BehaviorComponent behavior,
        PersonalityComponent personality,
        DateTime currentTime);

    /// <summary>
    /// 处理拖拽结束事件。
    /// </summary>
    /// <param name="behavior">行为组件（会被修改）</param>
    /// <param name="stats">状态组件（会被修改）</param>
    /// <param name="mood">心情组件</param>
    /// <param name="velocityX">松手时水平速度（模拟甩动）</param>
    /// <param name="velocityY">松手时垂直速度（模拟甩动）</param>
    /// <param name="currentTime">当前时间</param>
    void HandleDragEnd(
        BehaviorComponent behavior,
        StatsComponent stats,
        MoodComponent mood,
        double velocityX,
        double velocityY,
        DateTime currentTime);

    /// <summary>
    /// 处理鼠标悬停事件。
    /// </summary>
    /// <param name="behavior">行为组件</param>
    /// <returns>宠物是否应看向鼠标</returns>
    bool HandleHover(BehaviorComponent behavior);
}
```

- [ ] **Step 4: 创建 IEvolutionService.cs**

```csharp
using DesktopPet.Core.Components;
using DesktopPet.Core.Models;

namespace DesktopPet.Core.Services.Interfaces;

/// <summary>
/// 性格演化引擎。每日根据互动历史微调个性维度。
/// </summary>
public interface IEvolutionService
{
    /// <summary>
    /// 执行个性演化。
    /// </summary>
    /// <param name="personality">个性组件（会被修改）</param>
    /// <param name="mood">心情组件（读取历史后清空）</param>
    /// <param name="stats">状态组件（读取统计信息）</param>
    /// <param name="currentDate">当前日期</param>
    void Evolve(
        PersonalityComponent personality,
        MoodComponent mood,
        StatsComponent stats,
        DateTime currentDate);
}
```

- [ ] **Step 5: 验证构建**

```bash
dotnet build src/DesktopPet.Core
```

Expected: 构建成功

- [ ] **Step 6: Commit**

```bash
git add src/DesktopPet.Core/Services/Interfaces/
git commit -m "feat: add 4 service interfaces (Mood/Behavior/Interaction/Evolution)"
```

---

### Task 5: MoodService 实现 + 单元测试

**Files:**
- Create: `src/DesktopPet.Core/Services/MoodService.cs`
- Create: `src/DesktopPet.Tests/Services/MoodServiceTests.cs`

**Interfaces:**
- Consumes: `PersonalityComponent`, `StatsComponent`, `MoodComponent`
- Produces: `IMoodService.Calculate()` 实现

- [ ] **Step 1: 编写 MoodService 测试**

```csharp
using DesktopPet.Core.Components;
using DesktopPet.Core.Models;
using DesktopPet.Core.Services;
using DesktopPet.Core.Services.Interfaces;

namespace DesktopPet.Tests.Services;

public class MoodServiceTests
{
    private readonly IMoodService _sut = new MoodService();
    private readonly DateTime _now = new(2025, 6, 18, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Calculate_EnergyBelow0_2_ReturnsTired()
    {
        var personality = new PersonalityComponent();
        var stats = new StatsComponent { Energy = 0.15 };
        var mood = new MoodComponent();

        var result = _sut.Calculate(personality, stats, mood, _now);

        Assert.Equal(MoodKind.Tired, result.mood);
    }

    [Fact]
    public void Calculate_LastInteractionOver4HoursAndEnergyAbove0_5_ReturnsBored()
    {
        var personality = new PersonalityComponent();
        var stats = new StatsComponent
        {
            Energy = 0.6,
            LastInteractionAt = _now.AddHours(-5)
        };
        var mood = new MoodComponent();

        var result = _sut.Calculate(personality, stats, mood, _now);

        Assert.Equal(MoodKind.Bored, result.mood);
    }

    [Fact]
    public void Calculate_RecentInteractionAndHighEnergy_ReturnsExcited()
    {
        var personality = new PersonalityComponent();
        var stats = new StatsComponent
        {
            Energy = 0.7,
            LastInteractionAt = _now.AddMinutes(-2)
        };
        var mood = new MoodComponent();

        var result = _sut.Calculate(personality, stats, mood, _now);

        Assert.Equal(MoodKind.Excited, result.mood);
    }

    [Fact]
    public void Calculate_DefaultCondition_ReturnsHappy()
    {
        var personality = new PersonalityComponent();
        var stats = new StatsComponent { Energy = 0.5 };
        var mood = new MoodComponent();

        var result = _sut.Calculate(personality, stats, mood, _now);

        Assert.Equal(MoodKind.Happy, result.mood);
    }

    [Fact]
    public void Calculate_StrengthWithinRange()
    {
        var personality = new PersonalityComponent { Moodiness = 0.8 };
        var stats = new StatsComponent { Energy = 0.5 };
        var mood = new MoodComponent();

        var result = _sut.Calculate(personality, stats, mood, _now);

        Assert.InRange(result.strength, 0.0, 1.0);
    }

    [Fact]
    public void Calculate_RecordsMoodHistory()
    {
        var personality = new PersonalityComponent();
        var stats = new StatsComponent { Energy = 0.15 };
        var mood = new MoodComponent();

        _sut.Calculate(personality, stats, mood, _now);

        Assert.Contains(mood.MoodHistory, r => r.Mood == MoodKind.Tired && r.Timestamp == _now);
    }

    [Fact]
    public void Calculate_TriggeredByInteraction_ReturnsExcitedWhenEnergyHigh()
    {
        var personality = new PersonalityComponent();
        var stats = new StatsComponent { Energy = 0.9 };
        var mood = new MoodComponent();

        var result = _sut.Calculate(personality, stats, mood, _now, triggeredByInteraction: true);

        Assert.Equal(MoodKind.Excited, result.mood);
    }
}
```

- [ ] **Step 2: 运行测试 — 预期全部失败**

```bash
dotnet test src/DesktopPet.Tests --filter "MoodServiceTests"
```

Expected: 6 个测试全部失败（MoodService 未实现）

- [ ] **Step 3: 实现 MoodService.cs**

```csharp
using DesktopPet.Core.Components;
using DesktopPet.Core.Models;
using DesktopPet.Core.Services.Interfaces;

namespace DesktopPet.Core.Services;

/// <summary>
/// 心情计算引擎。根据精力、互动时间和个性维度计算心情。
/// </summary>
public class MoodService : IMoodService
{
    private const double LowEnergyThreshold = 0.2;
    private const double BoredomHours = 4.0;
    private const double RecentInteractionMinutes = 5.0;
    private const double HighEnergyThreshold = 0.5;

    private static readonly Random Rng = new();

    public (MoodKind mood, double strength) Calculate(
        PersonalityComponent personality,
        StatsComponent stats,
        MoodComponent mood,
        DateTime currentTime,
        bool triggeredByInteraction = false)
    {
        var baseMood = DetermineBaseMood(stats, currentTime, triggeredByInteraction);
        var finalMood = ApplyPersonalityShift(baseMood, personality);
        var strength = CalculateStrength(finalMood, stats, personality);

        mood.CurrentMood = finalMood;
        mood.MoodStrength = strength;
        mood.LastChangedAt = currentTime;
        mood.MoodHistory.Enqueue(new MoodRecord(currentTime, finalMood, strength));

        // 只保留最近24小时的历史
        while (mood.MoodHistory.Count > 0 &&
               mood.MoodHistory.Peek().Timestamp < currentTime.AddHours(-24))
        {
            mood.MoodHistory.Dequeue();
        }

        return (finalMood, strength);
    }

    private static MoodKind DetermineBaseMood(
        StatsComponent stats, DateTime currentTime, bool triggeredByInteraction)
    {
        if (stats.Energy < LowEnergyThreshold)
            return MoodKind.Tired;

        if (triggeredByInteraction && stats.Energy > HighEnergyThreshold)
            return MoodKind.Excited;

        if (stats.LastInteractionAt.HasValue &&
            (currentTime - stats.LastInteractionAt.Value).TotalHours > BoredomHours &&
            stats.Energy > HighEnergyThreshold)
            return MoodKind.Bored;

        return MoodKind.Happy;
    }

    private static MoodKind ApplyPersonalityShift(MoodKind baseMood, PersonalityComponent personality)
    {
        if (personality.Moodiness < 0.3)
            return baseMood;

        // 情绪化越高，越有可能偏移到相邻心情
        if (Rng.NextDouble() < personality.Moodiness * 0.3)
        {
            return baseMood switch
            {
                MoodKind.Happy => Rng.Next(2) == 0 ? MoodKind.Excited : MoodKind.Calm,
                MoodKind.Bored => Rng.Next(2) == 0 ? MoodKind.Calm : MoodKind.Tired,
                _ => baseMood
            };
        }

        return baseMood;
    }

    private static double CalculateStrength(
        MoodKind mood, StatsComponent stats, PersonalityComponent personality)
    {
        var baseStrength = mood switch
        {
            MoodKind.Excited => 0.8 + (stats.Energy * 0.2),
            MoodKind.Grumpy => 0.7 + ((1.0 - stats.Energy) * 0.3),
            MoodKind.Tired => 0.3 + ((1.0 - stats.Energy) * 0.3),
            MoodKind.Bored => 0.4,
            MoodKind.Calm => 0.3,
            MoodKind.Happy => 0.5 + (stats.Energy * 0.2),
            _ => 0.5
        };

        // 情绪化放大强度波动
        var moodFactor = 1.0 + (personality.Moodiness - 0.5) * 0.4;
        var strength = baseStrength * moodFactor;

        return Math.Clamp(strength, 0.0, 1.0);
    }
}
```

- [ ] **Step 4: 运行测试 — 预期全部通过**

```bash
dotnet test src/DesktopPet.Tests --filter "MoodServiceTests"
```

Expected: 6 passed

- [ ] **Step 5: Commit**

```bash
git add src/DesktopPet.Core/Services/MoodService.cs src/DesktopPet.Tests/Services/MoodServiceTests.cs
git commit -m "feat: implement MoodService with full test coverage (6 tests)"
```

---

### Task 6: BehaviorService 实现 + 单元测试

**Files:**
- Create: `src/DesktopPet.Core/Services/BehaviorService.cs`
- Create: `src/DesktopPet.Tests/Services/BehaviorServiceTests.cs`

**Interfaces:**
- Consumes: `MoodComponent`, `PersonalityComponent`, `BehaviorComponent`, `RenderComponent`
- Produces: `IBehaviorService.Evaluate()` 实现

- [ ] **Step 1: 编写 BehaviorService 测试**

```csharp
using DesktopPet.Core.Components;
using DesktopPet.Core.Models;
using DesktopPet.Core.Services;
using DesktopPet.Core.Services.Interfaces;

namespace DesktopPet.Tests.Services;

public class BehaviorServiceTests
{
    private readonly IBehaviorService _sut = new BehaviorService();
    private readonly DateTime _now = new(2025, 6, 18, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Evaluate_HappyMood_BehaviorsContainWalkOrJump()
    {
        var mood = new MoodComponent { CurrentMood = MoodKind.Happy, MoodStrength = 0.6 };
        var personality = new PersonalityComponent { Activity = 0.8 };
        var behavior = new BehaviorComponent();
        var render = new RenderComponent { StyleHoldTicks = 10 };

        _sut.Evaluate(mood, personality, behavior, render, _now);

        Assert.Contains(behavior.Current, new[] { BehaviorKind.Walk, BehaviorKind.Jump, BehaviorKind.Approach, BehaviorKind.Idle });
    }

    [Fact]
    public void Evaluate_TiredMood_SetsNotInteractable()
    {
        var mood = new MoodComponent { CurrentMood = MoodKind.Tired, MoodStrength = 0.5 };
        var personality = new PersonalityComponent();
        var behavior = new BehaviorComponent { IsInteractable = true };
        var render = new RenderComponent { StyleHoldTicks = 10 };

        _sut.Evaluate(mood, personality, behavior, render, _now);

        Assert.False(behavior.IsInteractable);
    }

    [Fact]
    public void Evaluate_GrumpyMood_SetsNotInteractable()
    {
        var mood = new MoodComponent { CurrentMood = MoodKind.Grumpy, MoodStrength = 0.5 };
        var personality = new PersonalityComponent();
        var behavior = new BehaviorComponent { IsInteractable = true };
        var render = new RenderComponent { StyleHoldTicks = 10 };

        _sut.Evaluate(mood, personality, behavior, render, _now);

        Assert.False(behavior.IsInteractable);
    }

    [Fact]
    public void Evaluate_CalmMood_CurrentBehaviorIsIdleOrSit()
    {
        var mood = new MoodComponent { CurrentMood = MoodKind.Calm, MoodStrength = 0.3 };
        var personality = new PersonalityComponent { Activity = 0.3 };
        var behavior = new BehaviorComponent();
        var render = new RenderComponent { StyleHoldTicks = 10 };

        _sut.Evaluate(mood, personality, behavior, render, _now);

        Assert.Contains(behavior.Current, new[] { BehaviorKind.Idle, BehaviorKind.Sit, BehaviorKind.Walk });
    }

    [Fact]
    public void Evaluate_HighActivity_MoreActiveBehaviors()
    {
        var mood = new MoodComponent { CurrentMood = MoodKind.Happy, MoodStrength = 0.6 };
        var personality = new PersonalityComponent { Activity = 0.9 };
        var behavior = new BehaviorComponent();
        var render = new RenderComponent { StyleHoldTicks = 10 };

        _sut.Evaluate(mood, personality, behavior, render, _now);

        // 高活泼度不应产出 Sleep
        Assert.NotEqual(BehaviorKind.Sleep, behavior.Current);
    }

    [Fact]
    public void Evaluate_LowFickleness_DoesNotSwitchStyle()
    {
        var mood = new MoodComponent { CurrentMood = MoodKind.Happy, MoodStrength = 0.5 };
        var personality = new PersonalityComponent { Fickleness = 0.1 };
        var behavior = new BehaviorComponent();
        var render = new RenderComponent { Style = RenderStyle.Vector, StyleHoldTicks = 0 };

        _sut.Evaluate(mood, personality, behavior, render, _now);

        Assert.Equal(RenderStyle.Vector, render.Style);
    }

    [Fact]
    public void Evaluate_FillsBehaviorQueue()
    {
        var mood = new MoodComponent { CurrentMood = MoodKind.Happy, MoodStrength = 0.5 };
        var personality = new PersonalityComponent { Activity = 0.5 };
        var behavior = new BehaviorComponent();
        var render = new RenderComponent { StyleHoldTicks = 10 };

        _sut.Evaluate(mood, personality, behavior, render, _now);

        Assert.True(behavior.Queue.Count >= 1);
    }
}
```

- [ ] **Step 2: 运行测试 — 预期全部失败**

```bash
dotnet test src/DesktopPet.Tests --filter "BehaviorServiceTests"
```

Expected: 7 个测试全部失败

- [ ] **Step 3: 实现 BehaviorService.cs**

```csharp
using DesktopPet.Core.Components;
using DesktopPet.Core.Models;
using DesktopPet.Core.Services.Interfaces;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("DesktopPet.Tests")]
namespace DesktopPet.Core.Services;

/// <summary>
/// 自主行为调度器。根据心情和个性编排行为序列，管理风格切换。
/// </summary>
public class BehaviorService : IBehaviorService
{
    private static readonly Random Rng = new();
    private const int QueueSize = 3;
    private const int MinStyleHoldTicks = 5;
    private const double StyleSwitchBaseProbability = 0.15;

    public void Evaluate(
        MoodComponent mood,
        PersonalityComponent personality,
        BehaviorComponent behavior,
        RenderComponent render,
        DateTime currentTime)
    {
        var (primaryBehaviors, secondaryBehaviors, isInteractable) = GetBehaviorTable(mood.CurrentMood);

        // 选择行为
        behavior.Current = SelectBehavior(primaryBehaviors, secondaryBehaviors, personality);
        behavior.IsInteractable = isInteractable;
        behavior.LastAt = currentTime;

        // 填充队列
        behavior.Queue.Clear();
        for (int i = 0; i < QueueSize; i++)
        {
            behavior.Queue.Enqueue(SelectBehavior(primaryBehaviors, secondaryBehaviors, personality));
        }

        // 风格切换判定
        TrySwitchStyle(personality, render);
    }

    internal static (BehaviorKind[] primary, BehaviorKind[] secondary, bool interactable) GetBehaviorTable(MoodKind mood)
    {
        return mood switch
        {
            MoodKind.Happy => (new[] { BehaviorKind.Walk, BehaviorKind.Jump, BehaviorKind.Approach },
                               new[] { BehaviorKind.Idle },
                               true),
            MoodKind.Bored => (new[] { BehaviorKind.Walk, BehaviorKind.Idle },
                               new[] { BehaviorKind.Sit, BehaviorKind.Jump },
                               true),
            MoodKind.Tired => (new[] { BehaviorKind.Sleep, BehaviorKind.Idle },
                               new[] { BehaviorKind.Sit },
                               false),
            MoodKind.Excited => (new[] { BehaviorKind.Jump, BehaviorKind.Approach, BehaviorKind.Walk },
                                 new[] { BehaviorKind.Interact },
                                 true),
            MoodKind.Grumpy => (new[] { BehaviorKind.Retreat, BehaviorKind.Idle, BehaviorKind.Refuse },
                                new[] { BehaviorKind.Sit },
                                false),
            MoodKind.Calm => (new[] { BehaviorKind.Idle, BehaviorKind.Sit },
                              new[] { BehaviorKind.Walk },
                              true),
            _ => (new[] { BehaviorKind.Idle }, new[] { BehaviorKind.Walk }, true)
        };
    }

    internal static BehaviorKind SelectBehavior(
        BehaviorKind[] primary, BehaviorKind[] secondary, PersonalityComponent personality)
    {
        // 活泼度影响选择活跃行为的概率
        var activeRoll = Rng.NextDouble();
        if (activeRoll < personality.Activity && primary.Length > 0)
        {
            return primary[Rng.Next(primary.Length)];
        }

        // 否则从 secondary 选
        if (secondary.Length > 0 && Rng.NextDouble() < 0.3)
        {
            return secondary[Rng.Next(secondary.Length)];
        }

        return primary[Rng.Next(primary.Length)];
    }

    internal static void TrySwitchStyle(PersonalityComponent personality, RenderComponent render)
    {
        render.StyleHoldTicks++;

        if (render.StyleHoldTicks < MinStyleHoldTicks)
            return;

        var switchProbability = StyleSwitchBaseProbability * (personality.Fickleness * 2.0);
        if (Rng.NextDouble() < switchProbability)
        {
            var current = (int)render.Style;
            var styles = Enum.GetValues<RenderStyle>();
            var next = (current + 1 + Rng.Next(styles.Length - 1)) % styles.Length;
            render.Style = styles[next];
            render.StyleHoldTicks = 0;
        }
    }
}
```

- [ ] **Step 4: 运行测试 — 预期全部通过**

```bash
dotnet test src/DesktopPet.Tests --filter "BehaviorServiceTests"
```

Expected: 7 passed

- [ ] **Step 5: Commit**

```bash
git add src/DesktopPet.Core/Services/BehaviorService.cs src/DesktopPet.Tests/Services/BehaviorServiceTests.cs
git commit -m "feat: implement BehaviorService with full test coverage (7 tests)"
```

---

### Task 7: InteractionService 实现 + 单元测试

**Files:**
- Create: `src/DesktopPet.Core/Services/InteractionService.cs`
- Create: `src/DesktopPet.Tests/Services/InteractionServiceTests.cs`

**Interfaces:**
- Consumes: `StatsComponent`, `BehaviorComponent`, `PersonalityComponent`, `MoodComponent`
- Produces: `IInteractionService` 实现

- [ ] **Step 1: 编写 InteractionService 测试**

```csharp
using DesktopPet.Core.Components;
using DesktopPet.Core.Models;
using DesktopPet.Core.Services;
using DesktopPet.Core.Services.Interfaces;

namespace DesktopPet.Tests.Services;

public class InteractionServiceTests
{
    private readonly IInteractionService _sut = new InteractionService();
    private readonly DateTime _now = new(2025, 6, 18, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void HandleClick_WhenInteractable_ReturnsTrueAndUpdatesStats()
    {
        var stats = new StatsComponent { Energy = 0.5, TodayInteractCount = 0 };
        var behavior = new BehaviorComponent { IsInteractable = true };
        var personality = new PersonalityComponent { Affinity = 0.5 };

        var result = _sut.HandleClick(stats, behavior, personality, _now);

        Assert.True(result);
        Assert.Equal(0.55, stats.Energy, 2); // 原 0.5 + 0.05
        Assert.Equal(1, stats.TodayInteractCount);
        Assert.NotNull(stats.LastInteractionAt);
    }

    [Fact]
    public void HandleClick_WhenNotInteractable_ReturnsFalseAndIncrementsRefusal()
    {
        var stats = new StatsComponent { Energy = 0.5 };
        var behavior = new BehaviorComponent { IsInteractable = false, TodayRefusalCount = 0 };
        var personality = new PersonalityComponent();

        var result = _sut.HandleClick(stats, behavior, personality, _now);

        Assert.False(result);
        Assert.Equal(1, behavior.TodayRefusalCount);
    }

    [Fact]
    public void HandleClick_ExcessiveClicks_ReducesEnergy()
    {
        var stats = new StatsComponent { Energy = 0.5 };
        var behavior = new BehaviorComponent { IsInteractable = true, TodayRefusalCount = 0 };
        var personality = new PersonalityComponent();
        var tooMany = DateTime.UtcNow;

        // 快速点击6次
        for (int i = 0; i < 6; i++)
        {
            _sut.HandleClick(stats, behavior, personality, tooMany);
        }

        // 第6次应该被判定为过度交互，触发拒绝行为
        // 此时今日互动次数 >= 5，Energy 应该设置到低值
        Assert.True(stats.Energy < 0.5 || behavior.TodayRefusalCount > 0);
    }

    [Fact]
    public void HandleDragEnd_DropVelocity_HappyMood_Reactivate()
    {
        var behavior = new BehaviorComponent { IsInteractable = true };
        var stats = new StatsComponent { Energy = 0.5 };
        var mood = new MoodComponent { CurrentMood = MoodKind.Happy, MoodStrength = 0.5 };

        _sut.HandleDragEnd(behavior, stats, mood, 0, 0, _now);

        Assert.Equal(0.55, stats.Energy, 2); // 拖拽也恢复少量精力
    }

    [Fact]
    public void HandleHover_WhenNotInteractable_ReturnsFalse()
    {
        var behavior = new BehaviorComponent { IsInteractable = false };

        var result = _sut.HandleHover(behavior);

        Assert.False(result);
    }

    [Fact]
    public void HandleHover_WhenInteractable_ReturnsTrue()
    {
        var behavior = new BehaviorComponent { IsInteractable = true };

        var result = _sut.HandleHover(behavior);

        Assert.True(result);
    }
}
```

- [ ] **Step 2: 运行测试 — 预期全部失败**

```bash
dotnet test src/DesktopPet.Tests --filter "InteractionServiceTests"
```

Expected: 7 个测试全部失败

- [ ] **Step 3: 实现 InteractionService.cs**

```csharp
using DesktopPet.Core.Components;
using DesktopPet.Core.Models;
using DesktopPet.Core.Services.Interfaces;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("DesktopPet.Tests")]
namespace DesktopPet.Core.Services;

/// <summary>
/// 用户交互处理服务。管理点击、拖拽、悬停等交互逻辑。
/// </summary>
public class InteractionService : IInteractionService
{
    private const double ClickEnergyRestore = 0.05;
    private const double DragEnergyRestore = 0.05;
    private const int MaxInteractPerSession = 5;
    private static readonly TimeSpan RapidClickWindow = TimeSpan.FromSeconds(3);

    // 快速点击检测
    private readonly Queue<DateTime> _recentClicks = new();

    public bool HandleClick(
        StatsComponent stats,
        BehaviorComponent behavior,
        PersonalityComponent personality,
        DateTime currentTime)
    {
        // 防快速点击
        _recentClicks.Enqueue(currentTime);
        while (_recentClicks.Count > 0 && _recentClicks.Peek() < currentTime - RapidClickWindow)
        {
            _recentClicks.Dequeue();
        }

        if (_recentClicks.Count > MaxInteractPerSession)
        {
            // 过度互动：拒绝并降低精力
            behavior.IsInteractable = false;
            behavior.TodayRefusalCount++;
            stats.Energy = Math.Max(0, stats.Energy - 0.1);
            return false;
        }

        if (!behavior.IsInteractable)
        {
            behavior.TodayRefusalCount++;
            return false;
        }

        // 正常互动响应
        stats.Energy = Math.Clamp(stats.Energy + ClickEnergyRestore, 0.0, 1.0);
        stats.TodayInteractCount++;
        stats.LastInteractionAt = currentTime;
        personality.TotalInteractions++;

        return true;
    }

    public void HandleDragEnd(
        BehaviorComponent behavior,
        StatsComponent stats,
        MoodComponent mood,
        double velocityX,
        double velocityY,
        DateTime currentTime)
    {
        stats.Energy = Math.Clamp(stats.Energy + DragEnergyRestore, 0.0, 1.0);
        stats.LastInteractionAt = currentTime;
        stats.TodayInteractCount++;
        behavior.IsInteractable = true;
    }

    public bool HandleHover(BehaviorComponent behavior)
    {
        return behavior.IsInteractable;
    }
}
```

- [ ] **Step 4: 运行测试 — 预期全部通过**

```bash
dotnet test src/DesktopPet.Tests --filter "InteractionServiceTests"
```

Expected: 7 passed

- [ ] **Step 5: Commit**

```bash
git add src/DesktopPet.Core/Services/InteractionService.cs src/DesktopPet.Tests/Services/InteractionServiceTests.cs
git commit -m "feat: implement InteractionService with rapid-click protection (7 tests)"
```

---

### Task 8: EvolutionService 实现 + 单元测试

**Files:**
- Create: `src/DesktopPet.Core/Services/EvolutionService.cs`
- Create: `src/DesktopPet.Tests/Services/EvolutionServiceTests.cs`

**Interfaces:**
- Consumes: `PersonalityComponent`, `MoodComponent`, `StatsComponent`
- Produces: `IEvolutionService.Evolve()` 实现

- [ ] **Step 1: 编写 EvolutionService 测试**

```csharp
using DesktopPet.Core.Components;
using DesktopPet.Core.Models;
using DesktopPet.Core.Services;
using DesktopPet.Core.Services.Interfaces;

namespace DesktopPet.Tests.Services;

public class EvolutionServiceTests
{
    private readonly IEvolutionService _sut = new EvolutionService();
    private readonly DateTime _today = new(2025, 6, 19, 0, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Evolve_HighInteractionCount_IncreasesAffinity()
    {
        var personality = new PersonalityComponent { Affinity = 0.5 };
        var mood = new MoodComponent();
        var stats = new StatsComponent { TodayInteractCount = 20 };

        _sut.Evolve(personality, mood, stats, _today);

        Assert.True(personality.Affinity > 0.5);
    }

    [Fact]
    public void Evolve_NoInteraction_DecreasesAffinity()
    {
        var personality = new PersonalityComponent { Affinity = 0.5 };
        var mood = new MoodComponent();
        var stats = new StatsComponent { TodayInteractCount = 0 };

        _sut.Evolve(personality, mood, stats, _today);

        Assert.True(personality.Affinity < 0.5);
    }

    [Fact]
    public void Evolve_GrumpyDominant_DecreasesAffinityIncreasesMoodiness()
    {
        var personality = new PersonalityComponent { Affinity = 0.5, Moodiness = 0.4 };
        var mood = new MoodComponent();
        // 填充心情历史，Grumpy 占多数
        var baseTime = _today.AddHours(-12);
        for (int i = 0; i < 10; i++)
        {
            var m = i < 4 ? MoodKind.Grumpy : MoodKind.Happy;
            mood.MoodHistory.Enqueue(new MoodRecord(baseTime.AddHours(i), m, 0.5));
        }
        var stats = new StatsComponent();

        _sut.Evolve(personality, mood, stats, _today);

        Assert.True(personality.Affinity < 0.5);
        Assert.True(personality.Moodiness > 0.4);
    }

    [Fact]
    public void Evolve_ExcitedDominant_IncreasesActivity()
    {
        var personality = new PersonalityComponent { Activity = 0.5 };
        var mood = new MoodComponent();
        var baseTime = _today.AddHours(-12);
        for (int i = 0; i < 10; i++)
        {
            var m = i < 5 ? MoodKind.Excited : MoodKind.Happy;
            mood.MoodHistory.Enqueue(new MoodRecord(baseTime.AddHours(i), m, 0.5));
        }
        var stats = new StatsComponent();

        _sut.Evolve(personality, mood, stats, _today);

        Assert.True(personality.Activity > 0.5);
    }

    [Fact]
    public void Evolve_IsLocked_DoesNotChangePersonality()
    {
        var personality = new PersonalityComponent { Affinity = 0.5, IsLocked = true };
        var mood = new MoodComponent();
        var stats = new StatsComponent { TodayInteractCount = 20 };

        _sut.Evolve(personality, mood, stats, _today);

        Assert.Equal(0.5, personality.Affinity);
    }

    [Fact]
    public void Evolve_ClearsMoodHistory()
    {
        var personality = new PersonalityComponent();
        var mood = new MoodComponent();
        mood.MoodHistory.Enqueue(new MoodRecord(_today.AddHours(-1), MoodKind.Happy, 0.5));
        var stats = new StatsComponent();

        _sut.Evolve(personality, mood, stats, _today);

        Assert.Empty(mood.MoodHistory);
    }

    [Fact]
    public void Evolve_ResetsTodayInteractCount()
    {
        var personality = new PersonalityComponent();
        var mood = new MoodComponent();
        var stats = new StatsComponent { TodayInteractCount = 15 };

        _sut.Evolve(personality, mood, stats, _today);

        Assert.Equal(0, stats.TodayInteractCount);
    }
}
```

- [ ] **Step 2: 运行测试 — 预期全部失败**

```bash
dotnet test src/DesktopPet.Tests --filter "EvolutionServiceTests"
```

Expected: 8 个测试全部失败

- [ ] **Step 3: 实现 EvolutionService.cs**

```csharp
using DesktopPet.Core.Components;
using DesktopPet.Core.Models;
using DesktopPet.Core.Services.Interfaces;

namespace DesktopPet.Core.Services;

/// <summary>
/// 性格演化引擎。每日根据互动历史微调个性维度。
/// </summary>
public class EvolutionService : IEvolutionService
{
    private const double HighInteractThreshold = 15;
    private const double GrumpyRatioThreshold = 0.3;
    private const double ExcitedRatioThreshold = 0.4;

    private const double AffinityIncreaseRate = 0.003;
    private const double AffinityDecreaseRate = 0.005;
    private const double GrumpyAffinityPenalty = 0.008;
    private const double MoodinessIncreaseFromGrumpy = 0.005;
    private const double ActivityIncreaseFromExcited = 0.005;
    private const double FicklenessIncreaseRate = 0.003;

    public void Evolve(
        PersonalityComponent personality,
        MoodComponent mood,
        StatsComponent stats,
        DateTime currentDate)
    {
        if (personality.IsLocked)
            return;

        // 统计心情历史
        var historyArray = mood.MoodHistory.ToArray();
        var grumpyCount = historyArray.Count(r => r.Mood == MoodKind.Grumpy);
        var excitedCount = historyArray.Count(r => r.Mood == MoodKind.Excited);
        var totalRecords = historyArray.Length;

        // 互动量→Affinity
        if (stats.TodayInteractCount > HighInteractThreshold)
            personality.Affinity = Clamp(personality.Affinity + AffinityIncreaseRate);
        else if (stats.TodayInteractCount == 0)
            personality.Affinity = Clamp(personality.Affinity - AffinityDecreaseRate);

        // Grumpy 处罚
        if (totalRecords > 0 && (double)grumpyCount / totalRecords > GrumpyRatioThreshold)
        {
            personality.Affinity = Clamp(personality.Affinity - GrumpyAffinityPenalty);
            personality.Moodiness = Clamp(personality.Moodiness + MoodinessIncreaseFromGrumpy);
        }

        // Excited → Activity
        if (totalRecords > 0 && (double)excitedCount / totalRecords > ExcitedRatioThreshold)
        {
            personality.Activity = Clamp(personality.Activity + ActivityIncreaseFromExcited);
        }

        // 连续忽略加速
        if (stats.ConsecutiveIgnoreDays > 3)
        {
            personality.Affinity = Clamp(personality.Affinity - AffinityDecreaseRate * 2);
        }

        // 重置日数据
        stats.TodayInteractCount = 0;
        mood.MoodHistory.Clear();
    }

    private static double Clamp(double value) => Math.Clamp(value, 0.0, 1.0);
}
```

- [ ] **Step 4: 运行测试 — 预期全部通过**

```bash
dotnet test src/DesktopPet.Tests --filter "EvolutionServiceTests"
```

Expected: 8 passed

- [ ] **Step 5: Commit**

```bash
git add src/DesktopPet.Core/Services/EvolutionService.cs src/DesktopPet.Tests/Services/EvolutionServiceTests.cs
git commit -m "feat: implement EvolutionService with full test coverage (8 tests)"
```

---

### Task 9: Rendering 基础设施 — IRenderEngine + RenderFrame + 空实现

**Files:**
- Create: `src/DesktopPet.Rendering/IRenderEngine.cs`
- Create: `src/DesktopPet.Rendering/Models/RenderFrame.cs`
- Create: `src/DesktopPet.Rendering/Pixel/PixelRenderEngine.cs`
- Create: `src/DesktopPet.Rendering/Vector/VectorRenderEngine.cs`
- Create: `src/DesktopPet.Rendering/Anime2D/Anime2DRenderEngine.cs`

**Interfaces:**
- Consumes: `MoodKind`, `BehaviorKind`, `RenderStyle` (from Core)
- Produces: `IRenderEngine` 接口 + 3 个占位实现

- [ ] **Step 1: 准备渲染模型**

创建 `src/DesktopPet.Rendering/Models/RenderFrame.cs`:

```csharp
using System.Windows;
using System.Windows.Media;

namespace DesktopPet.Rendering.Models;

/// <summary>
/// 单帧渲染数据，包含位图和位置信息。
/// </summary>
/// <param name="Bitmap">当前帧位图</param>
/// <param name="Position">在桌面坐标系中的位置</param>
/// <param name="Size">帧尺寸</param>
public readonly record struct RenderFrame(
    ImageSource? Bitmap,
    Point Position,
    Size Size
);
```

- [ ] **Step 2: 创建 IRenderEngine.cs**

```csharp
using DesktopPet.Core.Models;
using DesktopPet.Rendering.Models;

namespace DesktopPet.Rendering;

/// <summary>
/// 渲染引擎接口。每种视觉风格独立实现。
/// </summary>
public interface IRenderEngine
{
    /// <summary>
    /// 渲染指定行为在当前心情下的动画帧。
    /// </summary>
    /// <param name="behavior">当前行为</param>
    /// <param name="mood">当前心情</param>
    /// <param name="strength">心情强度，影响动画幅度</param>
    /// <param name="progress">动画进度 0.0~1.0</param>
    /// <returns>渲染帧数据</returns>
    RenderFrame RenderFrame(BehaviorKind behavior, MoodKind mood, double strength, double progress);

    /// <summary>
    /// 切换动画时重置内部状态。
    /// </summary>
    void ResetAnimation();

    /// <summary>
    /// 获取引擎偏好的渲染尺寸。
    /// </summary>
    Size PreferredSize { get; }
}
```

- [ ] **Step 3: 创建 PixelRenderEngine.cs（占位实现）**

```csharp
using System.Windows;
using DesktopPet.Core.Models;
using DesktopPet.Rendering.Models;

namespace DesktopPet.Rendering.Pixel;

/// <summary>
/// 像素风渲染引擎。使用精灵图切换帧。
/// 当前为占位实现，返回基础色块。精灵图资源后续添加。
/// </summary>
public class PixelRenderEngine : IRenderEngine
{
    public Size PreferredSize => new(64, 64);

    public void ResetAnimation() { }

    public RenderFrame RenderFrame(BehaviorKind behavior, MoodKind mood, double strength, double progress)
    {
        // TODO: 替换为从精灵图读取对应帧
        return new RenderFrame(null, new Point(0, 0), PreferredSize);
    }
}
```

- [ ] **Step 4: 创建 VectorRenderEngine.cs（占位实现）**

```csharp
using System.Windows;
using System.Windows.Media;
using DesktopPet.Core.Models;
using DesktopPet.Rendering.Models;

namespace DesktopPet.Rendering.Vector;

/// <summary>
/// 简约矢量风渲染引擎。使用 DrawingContext 实时绘制。
/// 当前为占位实现，绘制基础几何图形代表宠物。
/// </summary>
public class VectorRenderEngine : IRenderEngine
{
    private readonly Size _size = new(80, 80);

    public Size PreferredSize => _size;
    public void ResetAnimation() { }

    public RenderFrame RenderFrame(BehaviorKind behavior, MoodKind mood, double strength, double progress)
    {
        // TODO: 实现完整的矢量宠物绘制（几何组合、颜色根据心情变化）
        return new RenderFrame(null, new Point(0, 0), _size);
    }
}
```

- [ ] **Step 5: 创建 Anime2DRenderEngine.cs（占位实现）**

```csharp
using System.Windows;
using DesktopPet.Core.Models;
using DesktopPet.Rendering.Models;

namespace DesktopPet.Rendering.Anime2D;

/// <summary>
/// 2D 动漫风渲染引擎。使用分层部位组合动画。
/// 当前为占位实现，返回基础色块。部位素材后续添加。
/// </summary>
public class Anime2DRenderEngine : IRenderEngine
{
    public Size PreferredSize => new(96, 96);

    public void ResetAnimation() { }

    public RenderFrame RenderFrame(BehaviorKind behavior, MoodKind mood, double strength, double progress)
    {
        // TODO: 替换为分层部位组合渲染
        return new RenderFrame(null, new Point(0, 0), PreferredSize);
    }
}
```

- [ ] **Step 6: 验证构建**

```bash
dotnet build
```

Expected: 所有项目构建成功

- [ ] **Step 7: Commit**

```bash
git add src/DesktopPet.Rendering/
git commit -m "feat: add IRenderEngine interface and 3 placeholder render engines"
```

---

### Task 10: WPF 主窗口 — DesktopOverlayWindow + 桌面穿透

**Files:**
- Create: `src/DesktopPet.App/MainWindow.xaml`
- Create: `src/DesktopPet.App/MainWindow.xaml.cs`
- Create: `src/DesktopPet.App/App.xaml`
- Create: `src/DesktopPet.App/App.xaml.cs`

**Interfaces:**
- Consumes: WPF 窗口系统
- Produces: 桌面覆盖窗口（透明、置顶、区域穿透）

- [ ] **Step 1: 创建 App.xaml**

```xml
<Application x:Class="DesktopPet.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             StartupUri="MainWindow.xaml">
</Application>
```

- [ ] **Step 2: 创建 App.xaml.cs**

```csharp
using System.Windows;

namespace DesktopPet;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        // TODO: 注册 DI 容器，初始化核心服务
    }
}
```

- [ ] **Step 3: 创建 MainWindow.xaml**

```xml
<Window x:Class="DesktopPet.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:controls="clr-namespace:DesktopPet.Controls"
        Title="桌面电子宠物"
        WindowStyle="None"
        AllowsTransparency="True"
        Background="Transparent"
        Topmost="True"
        ShowInTaskbar="False"
        Width="120" Height="120"
        ResizeMode="NoResize"
        WindowStartupLocation="Manual"
        Left="100" Top="100">

    <Grid>
        <controls:PetCanvas x:Name="PetCanvas"
                            Width="120" Height="120" />
    </Grid>
</Window>
```

- [ ] **Step 4: 创建 MainWindow.xaml.cs（含 Win32 穿透）**

```csharp
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace DesktopPet;

public partial class MainWindow : Window
{
    private const int WS_EX_TRANSPARENT = 0x00000020;
    private const int WS_EX_LAYERED = 0x00080000;
    private const int GWL_EXSTYLE = -20;

    [DllImport("user32.dll")]
    private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

    public MainWindow()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        var hwnd = new WindowInteropHelper(this).Handle;
        var exStyle = GetWindowLong(hwnd, GWL_EXSTYLE);
        SetWindowLong(hwnd, GWL_EXSTYLE, exStyle | WS_EX_TRANSPARENT | WS_EX_LAYERED);
    }
}
```

- [ ] **Step 5: 创建 PetCanvas.cs（自定义控件）**

```csharp
using System.Windows;
using System.Windows.Media;

namespace DesktopPet.Controls;

/// <summary>
/// 宠物渲染画布。接收渲染帧并绘制到屏幕。
/// </summary>
public class PetCanvas : FrameworkElement
{
    /// <summary>当前要绘制的位图</summary>
    public static readonly DependencyProperty RenderBitmapProperty =
        DependencyProperty.Register(nameof(RenderBitmap), typeof(ImageSource), typeof(PetCanvas),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    public ImageSource? RenderBitmap
    {
        get => (ImageSource?)GetValue(RenderBitmapProperty);
        set => SetValue(RenderBitmapProperty, value);
    }

    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);
        if (RenderBitmap != null)
        {
            dc.DrawImage(RenderBitmap, new Rect(RenderSize));
        }
    }
}
```

- [ ] **Step 6: 验证构建**

```bash
dotnet build src/DesktopPet.App
```

Expected: 构建成功

- [ ] **Step 7: Commit**

```bash
git add src/DesktopPet.App/
git commit -m "feat: add desktop overlay window with Win32 transparency and PetCanvas control"
```

---

### Task 11: PetViewModel 核心

**Files:**
- Create: `src/DesktopPet.App/ViewModels/PetViewModel.cs`

**Interfaces:**
- Consumes: 所有 Service 接口 + Component + IRenderEngine
- Produces: ViewModel，作为 WPF DataContext 绑定

- [ ] **Step 1: 创建 PetViewModel.cs**

```csharp
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using DesktopPet.Core.Components;
using DesktopPet.Core.Services.Interfaces;
using DesktopPet.Rendering;
using DesktopPet.Rendering.Models;

namespace DesktopPet.ViewModels;

/// <summary>
/// 宠物 ViewModel。协调服务层与 UI 绑定，驱动主循环。
/// </summary>
public class PetViewModel : INotifyPropertyChanged
{
    private readonly IMoodService _moodService;
    private readonly IBehaviorService _behaviorService;
    private readonly IInteractionService _interactionService;
    private readonly IEvolutionService _evolutionService;
    private readonly IRenderEngine _renderEngine;
    private readonly DispatcherTimer _tickTimer;
    private DateTime _lastEvolutionDate;

    // Components
    public PersonalityComponent Personality { get; } = new();
    public MoodComponent Mood { get; } = new();
    public StatsComponent Stats { get; } = new();
    public BehaviorComponent Behavior { get; } = new();
    public RenderComponent Render { get; } = new();

    // 渲染输出
    private ImageSource? _currentFrame;
    public ImageSource? CurrentFrame
    {
        get => _currentFrame;
        set { _currentFrame = value; OnPropertyChanged(); }
    }

    public PetViewModel(
        IMoodService moodService,
        IBehaviorService behaviorService,
        IInteractionService interactionService,
        IEvolutionService evolutionService,
        IRenderEngine renderEngine)
    {
        _moodService = moodService;
        _behaviorService = behaviorService;
        _interactionService = interactionService;
        _evolutionService = evolutionService;
        _renderEngine = renderEngine;
        _lastEvolutionDate = DateTime.UtcNow.Date;

        _tickTimer = new DispatcherTimer(DispatcherPriority.Normal)
        {
            Interval = TimeSpan.FromMilliseconds(1500)
        };
        _tickTimer.Tick += OnTick;
    }

    /// <summary>启动宠物主循环</summary>
    public void Start()
    {
        // 检查演化
        CheckEvolution();

        _tickTimer.Start();
    }

    /// <summary>停止宠物主循环</summary>
    public void Stop()
    {
        _tickTimer.Stop();
    }

    private void OnTick(object? sender, EventArgs e)
    {
        var now = DateTime.UtcNow;

        // 1. 降低精力
        Stats.Energy = Math.Clamp(Stats.Energy - 0.01, 0.0, 1.0);

        // 2. 计算心情
        _moodService.Calculate(Personality, Stats, Mood, now);

        // 3. 评估行为
        _behaviorService.Evaluate(Mood, Personality, Behavior, Render, now);

        // 4. 渲染帧
        var frame = _renderEngine.RenderFrame(
            Behavior.Current, Mood.CurrentMood, Mood.MoodStrength, Render.AnimationProgress);
        CurrentFrame = frame.Bitmap;
        Render.X = frame.Position.X;
        Render.Y = frame.Position.Y;

        // 更新动画进度
        Render.AnimationProgress = (Render.AnimationProgress + 0.1) % 1.0;

        // 5. 检查跨天演化
        CheckEvolution();
    }

    /// <summary>处理鼠标点击（从 UI 事件调用）</summary>
    public bool HandleClick(DateTime clickTime)
    {
        var accepted = _interactionService.HandleClick(Stats, Behavior, Personality, clickTime);
        if (accepted)
        {
            // 触发互动后的心情重算
            _moodService.Calculate(Personality, Stats, Mood, clickTime, triggeredByInteraction: true);
        }
        return accepted;
    }

    private void CheckEvolution()
    {
        var today = DateTime.UtcNow.Date;
        if (today > _lastEvolutionDate)
        {
            _evolutionService.Evolve(Personality, Mood, Stats, today);
            _lastEvolutionDate = today;
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
```

- [ ] **Step 2: 验证构建**

```bash
dotnet build src/DesktopPet.App
```

Expected: 构建成功

- [ ] **Step 3: Commit**

```bash
git add src/DesktopPet.App/ViewModels/
git commit -m "feat: add PetViewModel with main tick loop orchestration"
```

---

### Task 12: 主程序集成 — DI 注册 + 窗口绑定

**Files:**
- Modify: `src/DesktopPet.App/App.xaml.cs`
- Modify: `src/DesktopPet.App/MainWindow.xaml`
- Modify: `src/DesktopPet.App/MainWindow.xaml.cs`

**Interfaces:**
- Consumes: `PetViewModel`, `MainWindow`, `PetCanvas`
- Produces: 完整可启动的应用

- [ ] **Step 1: 更新 App.xaml.cs（添加 DI + 启动逻辑）**

```csharp
using System.Windows;
using DesktopPet.Core.Services;
using DesktopPet.Core.Services.Interfaces;
using DesktopPet.Rendering.Pixel;
using DesktopPet.ViewModels;

namespace DesktopPet;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // 手动 DI（MVP 阶段无需引入第三方容器）
        var moodService = new MoodService();
        var behaviorService = new BehaviorService();
        var interactionService = new InteractionService();
        var evolutionService = new EvolutionService();
        var renderEngine = new PixelRenderEngine(); // MVP 暂用像素引擎

        var viewModel = new PetViewModel(
            moodService, behaviorService, interactionService, evolutionService, renderEngine);

        var mainWindow = new MainWindow(viewModel);
        mainWindow.Show();

        viewModel.Start();
    }
}
```

- [ ] **Step 2: 更新 MainWindow.xaml（绑定 ViewModel）**

```xml
<Window x:Class="DesktopPet.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:controls="clr-namespace:DesktopPet.Controls"
        Title="桌面电子宠物"
        WindowStyle="None"
        AllowsTransparency="True"
        Background="Transparent"
        Topmost="True"
        ShowInTaskbar="False"
        Width="120" Height="120"
        ResizeMode="NoResize"
        WindowStartupLocation="Manual"
        Left="100" Top="100">

    <Grid>
        <controls:PetCanvas x:Name="PetCanvas"
                            Width="120" Height="120"
                            RenderBitmap="{Binding CurrentFrame}" />
    </Grid>
</Window>
```

- [ ] **Step 3: 更新 MainWindow.xaml.cs（接收 ViewModel + 鼠标事件）**

```csharp
using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using DesktopPet.ViewModels;

namespace DesktopPet;

public partial class MainWindow : Window
{
    private const int WS_EX_TRANSPARENT = 0x00000020;
    private const int WS_EX_LAYERED = 0x00080000;
    private const int GWL_EXSTYLE = -20;

    private readonly PetViewModel _viewModel;
    private bool _isDragging;
    private Point _dragStart;

    [DllImport("user32.dll")]
    private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

    public MainWindow(PetViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = _viewModel;

        Loaded += OnLoaded;
        MouseDown += OnMouseDown;
        MouseMove += OnMouseMove;
        MouseUp += OnMouseUp;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        var hwnd = new WindowInteropHelper(this).Handle;
        var exStyle = GetWindowLong(hwnd, GWL_EXSTYLE);
        SetWindowLong(hwnd, GWL_EXSTYLE, exStyle | WS_EX_TRANSPARENT | WS_EX_LAYERED);
    }

    private void OnMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left)
        {
            var accepted = _viewModel.HandleClick(DateTime.UtcNow);
            if (accepted)
            {
                _isDragging = true;
                _dragStart = e.GetPosition(this);
                CaptureMouse();
            }
        }
        else if (e.ChangedButton == MouseButton.Right)
        {
            ShowContextMenu(e.GetPosition(this));
        }
    }

    private void OnMouseMove(object sender, MouseEventArgs e)
    {
        if (_isDragging && e.LeftButton == MouseButton.Pressed)
        {
            var pos = e.GetPosition(this);
            Left += pos.X - _dragStart.X;
            Top += pos.Y - _dragStart.Y;
        }
    }

    private void OnMouseUp(object sender, MouseButtonEventArgs e)
    {
        if (_isDragging)
        {
            _isDragging = false;
            ReleaseMouseCapture();
            _viewModel.HandleClick(DateTime.UtcNow); // 拖拽结束也视为一次互动
        }
    }

    private void ShowContextMenu(Point position)
    {
        var menu = new ContextMenu();
        var exitItem = new MenuItem { Header = "退出" };
        exitItem.Click += (s, e) => Application.Current.Shutdown();
        menu.Items.Add(exitItem);
        menu.IsOpen = true;
    }
}
```

- [ ] **Step 4: 验证构建**

```bash
dotnet build
```

Expected: 所有项目构建成功

- [ ] **Step 5: 运行验证**

```bash
dotnet run --project src/DesktopPet.App
```

Expected: 窗口正常显示，无崩溃。可以通过 dotnet test 确认所有测试通过

- [ ] **Step 6: 最终确认所有测试通过**

```bash
dotnet test
```

Expected: 全部测试 passed

- [ ] **Step 7: Commit**

```bash
git add src/DesktopPet.App/
git commit -m "feat: wire up DI, ViewModel binding, and mouse interaction in MainWindow"
```

---

### Task 13: 最终自检与清理

**Files:**
- Modify: 确保所有文件一致

- [ ] **Step 1: 检查所有 Component 注释完整性**

检查 `src/DesktopPet.Core/Components/` 下所有文件，确保每个 public 字段有 XML doc 注释。

- [ ] **Step 2: 检查所有 enum 注释完整性**

检查 `src/DesktopPet.Core/Models/` 下所有枚举，确保每个枚举值有 `/// <summary>` 注释。

- [ ] **Step 3: 最终构建 + 测试**

```bash
dotnet build --verbosity quiet 2>&1 | tail -5
dotnet test --verbosity quiet 2>&1 | tail -10
```

Expected: 0 warnings，0 errors，所有测试通过

- [ ] **Step 4: 最终 Commit（如有修复）**

```bash
git add -A
git commit -m "chore: code cleanup and final self-review fixes"
```
