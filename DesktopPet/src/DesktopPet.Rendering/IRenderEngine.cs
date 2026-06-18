using System.Windows;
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
