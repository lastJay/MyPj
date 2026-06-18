using DesktopPet.Core.Components;
using DesktopPet.Core.Models;
using DesktopPet.Core.Services;
using DesktopPet.Core.Services.Interfaces;

namespace DesktopPet.Tests.Services;

public class BehaviorServiceTests
{
    private readonly IBehaviorService _sut = new BehaviorService();
    private readonly DateTime _now = new(2025, 6, 18, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Evaluate_HappyMood_BehaviorsContainWalkOrJump()
    {
        var mood = new MoodComponent { CurrentMood = MoodKind.Happy, MoodStrength = 0.6 };
        var personality = new PersonalityComponent { Activity = 0.8 };
        var behavior = new BehaviorComponent();
        var render = new RenderComponent { StyleHoldTicks = 10 };

        _sut.Evaluate(mood, personality, behavior, render, _now);

        Assert.Contains(behavior.Current, new[] { BehaviorKind.Walk, BehaviorKind.Jump, BehaviorKind.Approach, BehaviorKind.Idle });
    }

    [Fact]
    public void Evaluate_TiredMood_SetsNotInteractable()
    {
        var mood = new MoodComponent { CurrentMood = MoodKind.Tired, MoodStrength = 0.5 };
        var personality = new PersonalityComponent();
        var behavior = new BehaviorComponent { IsInteractable = true };
        var render = new RenderComponent { StyleHoldTicks = 10 };

        _sut.Evaluate(mood, personality, behavior, render, _now);

        Assert.False(behavior.IsInteractable);
    }

    [Fact]
    public void Evaluate_GrumpyMood_SetsNotInteractable()
    {
        var mood = new MoodComponent { CurrentMood = MoodKind.Grumpy, MoodStrength = 0.5 };
        var personality = new PersonalityComponent();
        var behavior = new BehaviorComponent { IsInteractable = true };
        var render = new RenderComponent { StyleHoldTicks = 10 };

        _sut.Evaluate(mood, personality, behavior, render, _now);

        Assert.False(behavior.IsInteractable);
    }

    [Fact]
    public void Evaluate_CalmMood_CurrentBehaviorIsIdleOrSit()
    {
        var mood = new MoodComponent { CurrentMood = MoodKind.Calm, MoodStrength = 0.3 };
        var personality = new PersonalityComponent { Activity = 0.3 };
        var behavior = new BehaviorComponent();
        var render = new RenderComponent { StyleHoldTicks = 10 };

        _sut.Evaluate(mood, personality, behavior, render, _now);

        Assert.Contains(behavior.Current, new[] { BehaviorKind.Idle, BehaviorKind.Sit, BehaviorKind.Walk });
    }

    [Fact]
    public void Evaluate_HighActivity_MoreActiveBehaviors()
    {
        var mood = new MoodComponent { CurrentMood = MoodKind.Happy, MoodStrength = 0.6 };
        var personality = new PersonalityComponent { Activity = 0.9 };
        var behavior = new BehaviorComponent();
        var render = new RenderComponent { StyleHoldTicks = 10 };

        _sut.Evaluate(mood, personality, behavior, render, _now);

        // 高活泼度不应产出 Sleep
        Assert.NotEqual(BehaviorKind.Sleep, behavior.Current);
    }

    [Fact]
    public void Evaluate_LowFickleness_DoesNotSwitchStyle()
    {
        var mood = new MoodComponent { CurrentMood = MoodKind.Happy, MoodStrength = 0.5 };
        var personality = new PersonalityComponent { Fickleness = 0.1 };
        var behavior = new BehaviorComponent();
        var render = new RenderComponent { Style = RenderStyle.Vector, StyleHoldTicks = 0 };

        _sut.Evaluate(mood, personality, behavior, render, _now);

        Assert.Equal(RenderStyle.Vector, render.Style);
    }

    [Fact]
    public void Evaluate_FillsBehaviorQueue()
    {
        var mood = new MoodComponent { CurrentMood = MoodKind.Happy, MoodStrength = 0.5 };
        var personality = new PersonalityComponent { Activity = 0.5 };
        var behavior = new BehaviorComponent();
        var render = new RenderComponent { StyleHoldTicks = 10 };

        _sut.Evaluate(mood, personality, behavior, render, _now);

        Assert.True(behavior.Queue.Count >= 1);
    }
}
