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
