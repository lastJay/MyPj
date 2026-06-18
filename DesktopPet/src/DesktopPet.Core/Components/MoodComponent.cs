using DesktopPet.Core.Models;

namespace DesktopPet.Core.Components;

/// <summary>
/// 心情组件。记录宠物当前心情状态及历史。
/// </summary>
public class MoodComponent
{
    /// <summary>当前心情</summary>
    public MoodKind CurrentMood { get; set; } = MoodKind.Happy;

    /// <summary>当前心情强度 0.0~1.0。强度越高行为表现越明显</summary>
    public double MoodStrength { get; set; } = 0.5;

    /// <summary>最近24小时的心情记录，用于演化计算。键为记录时间戳</summary>
    public Queue<MoodRecord> MoodHistory { get; init; } = new();

    /// <summary>上次心情变化时间。null 表示从未变化</summary>
    public DateTime? LastChangedAt { get; set; } = null;
}
