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
