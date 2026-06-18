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
