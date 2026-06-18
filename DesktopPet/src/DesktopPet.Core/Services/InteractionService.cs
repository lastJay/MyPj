using DesktopPet.Core.Components;
using DesktopPet.Core.Models;
using DesktopPet.Core.Services.Interfaces;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("DesktopPet.Tests")]
namespace DesktopPet.Core.Services;

/// <summary>
/// 用户交互处理服务。管理点击、拖拽、悬停等交互逻辑。
/// </summary>
public class InteractionService : IInteractionService
{
    private const double ClickEnergyRestore = 0.05;
    private const double DragEnergyRestore = 0.05;
    private const int MaxInteractPerSession = 5;
    private static readonly TimeSpan RapidClickWindow = TimeSpan.FromSeconds(3);

    // 快速点击检测
    private readonly Queue<DateTime> _recentClicks = new();

    /// <inheritdoc />
    public bool HandleClick(
        StatsComponent stats,
        BehaviorComponent behavior,
        PersonalityComponent personality,
        DateTime currentTime)
    {
        // 防快速点击
        _recentClicks.Enqueue(currentTime);
        while (_recentClicks.Count > 0 && _recentClicks.Peek() < currentTime - RapidClickWindow)
        {
            _recentClicks.Dequeue();
        }

        if (_recentClicks.Count > MaxInteractPerSession)
        {
            // 过度互动：拒绝并降低精力
            behavior.IsInteractable = false;
            behavior.TodayRefusalCount++;
            stats.Energy = Math.Max(0, stats.Energy - 0.1);
            return false;
        }

        if (!behavior.IsInteractable)
        {
            behavior.TodayRefusalCount++;
            return false;
        }

        // 正常互动响应
        stats.Energy = Math.Clamp(stats.Energy + ClickEnergyRestore, 0.0, 1.0);
        stats.TodayInteractCount++;
        stats.LastInteractionAt = currentTime;
        personality.TotalInteractions++;

        return true;
    }

    /// <inheritdoc />
    /// <param name="mood">Reserved for future use — currently ignored.</param>
    /// <param name="velocityX">Reserved for future use — currently ignored.</param>
    /// <param name="velocityY">Reserved for future use — currently ignored.</param>
    public void HandleDragEnd(
        BehaviorComponent behavior,
        StatsComponent stats,
        MoodComponent mood,
        double velocityX,
        double velocityY,
        DateTime currentTime)
    {
        stats.Energy = Math.Clamp(stats.Energy + DragEnergyRestore, 0.0, 1.0);
        stats.LastInteractionAt = currentTime;
        stats.TodayInteractCount++;
        behavior.IsInteractable = true;
    }

    /// <inheritdoc />
    public bool HandleHover(BehaviorComponent behavior)
    {
        return behavior.IsInteractable;
    }
}
