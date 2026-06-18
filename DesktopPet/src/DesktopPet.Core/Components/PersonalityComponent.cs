using DesktopPet.Core.Models;

namespace DesktopPet.Core.Components;

/// <summary>
/// 个性组件。定义宠物的核心性格维度，决定行为倾向和演化方向。
/// 所有维度值范围 0.0~1.0。
/// </summary>
public class PersonalityComponent
{
    /// <summary>活泼度。越高越爱动（跳、走），越低越爱安静（趴、睡）</summary>
    public double Activity { get; set; } = 0.5;

    /// <summary>黏人度。越高越爱靠近鼠标/寻求互动，越低越倾向独处</summary>
    public double Affinity { get; set; } = 0.5;

    /// <summary>善变度。越高行为/风格切换越频繁，越低越稳定一致</summary>
    public double Fickleness { get; set; } = 0.3;

    /// <summary>情绪化。越高心情波动幅度越大，越低心情越平稳</summary>
    public double Moodiness { get; set; } = 0.4;

    /// <summary>宠物出生时间</summary>
    public DateTime BornAt { get; init; } = DateTime.UtcNow;

    /// <summary>累计互动总次数</summary>
    public long TotalInteractions { get; set; } = 0;

    /// <summary>
    /// 是否锁定个性（暂停演化）。
    /// 用户手动开关，锁定后 EvolutionService 跳过该宠物。
    /// </summary>
    public bool IsLocked { get; set; } = false;
}
