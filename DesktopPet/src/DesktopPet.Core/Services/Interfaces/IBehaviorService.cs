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
