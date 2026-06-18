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
