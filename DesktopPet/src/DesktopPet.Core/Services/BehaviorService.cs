using DesktopPet.Core.Components;
using DesktopPet.Core.Models;
using DesktopPet.Core.Services.Interfaces;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("DesktopPet.Tests")]
namespace DesktopPet.Core.Services;

/// <summary>
/// 自主行为调度器。根据心情和个性编排行为序列，管理风格切换。
/// </summary>
public class BehaviorService : IBehaviorService
{
    private static readonly Random Rng = new();
    private const int QueueSize = 3;
    private const int MinStyleHoldTicks = 5;
    private const double StyleSwitchBaseProbability = 0.15;

    /// <inheritdoc />
    public void Evaluate(
        MoodComponent mood,
        PersonalityComponent personality,
        BehaviorComponent behavior,
        RenderComponent render,
        DateTime currentTime)
    {
        var (primaryBehaviors, secondaryBehaviors, isInteractable) = GetBehaviorTable(mood.CurrentMood);

        // 选择行为
        behavior.Current = SelectBehavior(primaryBehaviors, secondaryBehaviors, personality);
        behavior.IsInteractable = isInteractable;
        behavior.LastAt = currentTime;

        // 填充队列
        behavior.Queue.Clear();
        for (int i = 0; i < QueueSize; i++)
        {
            behavior.Queue.Enqueue(SelectBehavior(primaryBehaviors, secondaryBehaviors, personality));
        }

        // 风格切换判定
        TrySwitchStyle(personality, render);
    }

    internal static (BehaviorKind[] primary, BehaviorKind[] secondary, bool interactable) GetBehaviorTable(MoodKind mood)
    {
        return mood switch
        {
            MoodKind.Happy => (new[] { BehaviorKind.Walk, BehaviorKind.Jump, BehaviorKind.Approach },
                               new[] { BehaviorKind.Idle },
                               true),
            MoodKind.Bored => (new[] { BehaviorKind.Walk, BehaviorKind.Idle },
                               new[] { BehaviorKind.Sit, BehaviorKind.Jump },
                               true),
            MoodKind.Tired => (new[] { BehaviorKind.Sleep, BehaviorKind.Idle },
                               new[] { BehaviorKind.Sit },
                               false),
            MoodKind.Excited => (new[] { BehaviorKind.Jump, BehaviorKind.Approach, BehaviorKind.Walk },
                                 new[] { BehaviorKind.Interact },
                                 true),
            MoodKind.Grumpy => (new[] { BehaviorKind.Retreat, BehaviorKind.Idle, BehaviorKind.Refuse },
                                new[] { BehaviorKind.Sit },
                                false),
            MoodKind.Calm => (new[] { BehaviorKind.Idle, BehaviorKind.Sit },
                              new[] { BehaviorKind.Walk },
                              true),
            _ => (new[] { BehaviorKind.Idle }, new[] { BehaviorKind.Walk }, true)
        };
    }

    internal static BehaviorKind SelectBehavior(
        BehaviorKind[] primary, BehaviorKind[] secondary, PersonalityComponent personality)
    {
        // 活泼度影响选择活跃行为的概率
        var activeRoll = Rng.NextDouble();
        if (activeRoll < personality.Activity && primary.Length > 0)
        {
            return primary[Rng.Next(primary.Length)];
        }

        // 否则从 secondary 选
        if (secondary.Length > 0 && Rng.NextDouble() < 0.3)
        {
            return secondary[Rng.Next(secondary.Length)];
        }

        return primary[Rng.Next(primary.Length)];
    }

    internal static void TrySwitchStyle(PersonalityComponent personality, RenderComponent render)
    {
        render.StyleHoldTicks++;

        if (render.StyleHoldTicks < MinStyleHoldTicks)
            return;

        var switchProbability = StyleSwitchBaseProbability * (personality.Fickleness * 2.0);
        if (Rng.NextDouble() < switchProbability)
        {
            var current = (int)render.Style;
            var styles = Enum.GetValues<RenderStyle>();
            var next = (current + 1 + Rng.Next(styles.Length - 1)) % styles.Length;
            render.Style = styles[next];
            render.StyleHoldTicks = 0;
        }
    }
}
