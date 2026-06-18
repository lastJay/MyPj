namespace DesktopPet.Core.Models;

/// <summary>
/// 心情历史记录条目，用于演化计算。
/// </summary>
public readonly record struct MoodRecord(
    /// <summary>记录时间</summary>
    DateTime Timestamp,
    /// <summary>当时心情</summary>
    MoodKind Mood,
    /// <summary>当时心情强度 0.0~1.0</summary>
    double Strength
);
