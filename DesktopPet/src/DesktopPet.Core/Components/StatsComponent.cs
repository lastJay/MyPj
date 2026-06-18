namespace DesktopPet.Core.Components;

/// <summary>
/// 状态组件。跟踪宠物的生理状态和互动统计数据。
/// </summary>
public class StatsComponent
{
    /// <summary>精力值 0.0~1.0。随时间自然下降，互动/喂食可恢复</summary>
    public double Energy { get; set; } = 0.8;

    /// <summary>上次互动时间。距离越久，部分心情概率变化</summary>
    public DateTime? LastInteractionAt { get; set; } = null;

    /// <summary>今日互动次数。每天0点重置</summary>
    public int TodayInteractCount { get; set; } = 0;

    /// <summary>连续不互动天数。影响 Affinity 下降速率</summary>
    public int ConsecutiveIgnoreDays { get; set; } = 0;
}
