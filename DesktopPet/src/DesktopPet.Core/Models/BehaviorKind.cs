namespace DesktopPet.Core.Models;

/// <summary>
/// 宠物行为类型。每种行为对应一组动画序列。
/// </summary>
public enum BehaviorKind
{
    /// <summary>待机：最小幅度动作，适合任何心情</summary>
    Idle = 0,
    /// <summary>行走：在桌面上水平移动</summary>
    Walk = 1,
    /// <summary>跳跃：表达兴奋或引起注意</summary>
    Jump = 2,
    /// <summary>坐下：安静状态</summary>
    Sit = 3,
    /// <summary>睡觉：精力极低时进入</summary>
    Sleep = 4,
    /// <summary>靠近：向鼠标位置移动（黏人表现）</summary>
    Approach = 5,
    /// <summary>退避：远离鼠标（不爽表现）</summary>
    Retreat = 6,
    /// <summary>互动：对用户操作的主动回应</summary>
    Interact = 7,
    /// <summary>拒绝：明确拒绝互动时的特殊表现</summary>
    Refuse = 8
}
