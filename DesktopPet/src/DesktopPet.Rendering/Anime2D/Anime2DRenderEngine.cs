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
