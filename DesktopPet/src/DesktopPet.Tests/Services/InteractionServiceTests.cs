using DesktopPet.Core.Components;
using DesktopPet.Core.Models;
using DesktopPet.Core.Services;
using DesktopPet.Core.Services.Interfaces;

namespace DesktopPet.Tests.Services;

public class InteractionServiceTests
{
    private readonly IInteractionService _sut = new InteractionService();
    private readonly DateTime _now = new(2025, 6, 18, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void HandleClick_WhenInteractable_ReturnsTrueAndUpdatesStats()
    {
        var stats = new StatsComponent { Energy = 0.5, TodayInteractCount = 0 };
        var behavior = new BehaviorComponent { IsInteractable = true };
        var personality = new PersonalityComponent { Affinity = 0.5 };

        var result = _sut.HandleClick(stats, behavior, personality, _now);

        Assert.True(result);
        Assert.Equal(0.55, stats.Energy, 2); // 原 0.5 + 0.05
        Assert.Equal(1, stats.TodayInteractCount);
        Assert.NotNull(stats.LastInteractionAt);
    }

    [Fact]
    public void HandleClick_WhenNotInteractable_ReturnsFalseAndIncrementsRefusal()
    {
        var stats = new StatsComponent { Energy = 0.5 };
        var behavior = new BehaviorComponent { IsInteractable = false, TodayRefusalCount = 0 };
        var personality = new PersonalityComponent();

        var result = _sut.HandleClick(stats, behavior, personality, _now);

        Assert.False(result);
        Assert.Equal(1, behavior.TodayRefusalCount);
    }

    [Fact]
    public void HandleClick_ExcessiveClicks_ReducesEnergy()
    {
        var stats = new StatsComponent { Energy = 0.5 };
        var behavior = new BehaviorComponent { IsInteractable = true, TodayRefusalCount = 0 };
        var personality = new PersonalityComponent();
        var tooMany = DateTime.UtcNow;

        // 快速点击6次
        for (int i = 0; i < 6; i++)
        {
            _sut.HandleClick(stats, behavior, personality, tooMany);
        }

        // 第6次应该被判定为过度交互，触发拒绝行为
        // 前5次正常互动（+0.05 每次），第6次触发拒绝（-0.1）
        // Energy = 0.5 + 5*0.05 - 0.1 = 0.65
        Assert.Equal(0.65, stats.Energy, 2);
        Assert.Equal(1, behavior.TodayRefusalCount);
        Assert.False(behavior.IsInteractable);
        Assert.Equal(5, stats.TodayInteractCount);
    }

    [Fact]
    public void HandleDragEnd_DropVelocity_HappyMood_Reactivate()
    {
        var behavior = new BehaviorComponent { IsInteractable = true };
        var stats = new StatsComponent { Energy = 0.5 };
        var mood = new MoodComponent { CurrentMood = MoodKind.Happy, MoodStrength = 0.5 };

        _sut.HandleDragEnd(behavior, stats, mood, 0, 0, _now);

        Assert.Equal(0.55, stats.Energy, 2); // 拖拽也恢复少量精力
    }

    [Fact]
    public void HandleHover_WhenNotInteractable_ReturnsFalse()
    {
        var behavior = new BehaviorComponent { IsInteractable = false };

        var result = _sut.HandleHover(behavior);

        Assert.False(result);
    }

    [Fact]
    public void HandleHover_WhenInteractable_ReturnsTrue()
    {
        var behavior = new BehaviorComponent { IsInteractable = true };

        var result = _sut.HandleHover(behavior);

        Assert.True(result);
    }
}
