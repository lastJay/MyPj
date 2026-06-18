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

        // 互动量 → Affinity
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
