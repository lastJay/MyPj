using DesktopPet.Core.Components;
using DesktopPet.Core.Models;
using DesktopPet.Core.Services.Interfaces;

namespace DesktopPet.Core.Services;

/// <summary>
/// 心情计算引擎。根据精力、互动时间和个性维度计算心情。
/// </summary>
public class MoodService : IMoodService
{
    private const double LowEnergyThreshold = 0.2;
    private const double BoredomHours = 4.0;
    private const double RecentInteractionHours = 5.0 / 60.0;
    private const double HighEnergyThreshold = 0.5;

    private static readonly Random Rng = new();

    /// <summary>
    /// 计算宠物当前心情。
    /// </summary>
    /// <param name="personality">个性组件</param>
    /// <param name="stats">状态组件</param>
    /// <param name="mood">心情组件（用于历史写入）</param>
    /// <param name="currentTime">当前时间</param>
    /// <param name="triggeredByInteraction">是否由用户互动触发重新计算</param>
    /// <returns>(心情, 强度) 元组</returns>
    public (MoodKind mood, double strength) Calculate(
        PersonalityComponent personality,
        StatsComponent stats,
        MoodComponent mood,
        DateTime currentTime,
        bool triggeredByInteraction = false)
    {
        ArgumentNullException.ThrowIfNull(personality);
        ArgumentNullException.ThrowIfNull(stats);
        ArgumentNullException.ThrowIfNull(mood);

        var baseMood = DetermineBaseMood(stats, currentTime, triggeredByInteraction);
        var finalMood = ApplyPersonalityShift(baseMood, personality);
        var strength = CalculateStrength(finalMood, stats, personality);

        mood.CurrentMood = finalMood;
        mood.MoodStrength = strength;
        mood.LastChangedAt = currentTime;
        mood.MoodHistory.Enqueue(new MoodRecord(currentTime, finalMood, strength));

        // 只保留最近24小时的历史
        while (mood.MoodHistory.Count > 0 &&
               mood.MoodHistory.Peek().Timestamp < currentTime.AddHours(-24))
        {
            mood.MoodHistory.Dequeue();
        }

        return (finalMood, strength);
    }

    private static MoodKind DetermineBaseMood(
        StatsComponent stats, DateTime currentTime, bool triggeredByInteraction)
    {
        if (stats.Energy < LowEnergyThreshold)
            return MoodKind.Tired;

        if (triggeredByInteraction && stats.Energy > HighEnergyThreshold)
            return MoodKind.Excited;

        if (stats.LastInteractionAt.HasValue &&
            stats.Energy > HighEnergyThreshold)
        {
            var hoursSinceLastInteraction = (currentTime - stats.LastInteractionAt.Value).TotalHours;

            // 最近互动（5分钟内）且精力充沛 -> 兴奋
            if (hoursSinceLastInteraction < RecentInteractionHours)
                return MoodKind.Excited;

            // 超过4小时未互动且精力充沛 -> 无聊
            if (hoursSinceLastInteraction > BoredomHours)
                return MoodKind.Bored;
        }

        return MoodKind.Happy;
    }

    private static MoodKind ApplyPersonalityShift(MoodKind baseMood, PersonalityComponent personality)
    {
        if (personality.Moodiness < 0.3)
            return baseMood;

        // 情绪化越高，越有可能偏移到相邻心情
        if (Rng.NextDouble() < personality.Moodiness * 0.3)
        {
            return baseMood switch
            {
                MoodKind.Happy => Rng.Next(2) == 0 ? MoodKind.Excited : MoodKind.Calm,
                MoodKind.Bored => Rng.Next(2) == 0 ? MoodKind.Calm : MoodKind.Tired,
                _ => baseMood
            };
        }

        return baseMood;
    }

    private static double CalculateStrength(
        MoodKind mood, StatsComponent stats, PersonalityComponent personality)
    {
        var baseStrength = mood switch
        {
            MoodKind.Excited => 0.8 + (stats.Energy * 0.2),
            MoodKind.Grumpy => 0.7 + ((1.0 - stats.Energy) * 0.3),
            MoodKind.Tired => 0.3 + ((1.0 - stats.Energy) * 0.3),
            MoodKind.Bored => 0.4,
            MoodKind.Calm => 0.3,
            MoodKind.Happy => 0.5 + (stats.Energy * 0.2),
            _ => 0.5
        };

        // 情绪化放大强度波动
        var moodFactor = 1.0 + (personality.Moodiness - 0.5) * 0.4;
        var strength = baseStrength * moodFactor;

        return Math.Clamp(strength, 0.0, 1.0);
    }
}
