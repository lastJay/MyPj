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
