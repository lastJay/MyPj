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
