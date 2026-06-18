using DesktopPet.Core.Models;

namespace DesktopPet.Core.Components;

/// <summary>
/// 行为组件。跟踪宠物当前行为及行为队列。
/// </summary>
public class BehaviorComponent
{
    /// <summary>当前正在执行的行为</summary>
    public BehaviorKind Current { get; set; } = BehaviorKind.Idle;

    /// <summary>自主行为队列，BehaviorService预填的下几步行为</summary>
    public Queue<BehaviorKind> Queue { get; init; } = new();

    /// <summary>上次行为切换时间。null表示从未切换</summary>
    public DateTime? LastAt { get; set; } = null;

    /// <summary>是否接受用户互动。Grumpy/Tired时为false</summary>
    public bool IsInteractable { get; set; } = true;

    /// <summary>今日拒绝互动次数（用于Grumpy信心积累）</summary>
    public int TodayRefusalCount { get; set; } = 0;
}
