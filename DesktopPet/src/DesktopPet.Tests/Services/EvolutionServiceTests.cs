using DesktopPet.Core.Components;
using DesktopPet.Core.Models;
using DesktopPet.Core.Services;
using DesktopPet.Core.Services.Interfaces;

namespace DesktopPet.Tests.Services;

public class EvolutionServiceTests
{
    private readonly IEvolutionService _sut = new EvolutionService();
    private readonly DateTime _today = new(2025, 6, 19, 0, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Evolve_HighInteractionCount_IncreasesAffinity()
    {
        var personality = new PersonalityComponent { Affinity = 0.5 };
        var mood = new MoodComponent();
        var stats = new StatsComponent { TodayInteractCount = 20 };

        _sut.Evolve(personality, mood, stats, _today);

        Assert.True(personality.Affinity > 0.5);
    }

    [Fact]
    public void Evolve_NoInteraction_DecreasesAffinity()
    {
        var personality = new PersonalityComponent { Affinity = 0.5 };
        var mood = new MoodComponent();
        var stats = new StatsComponent { TodayInteractCount = 0 };

        _sut.Evolve(personality, mood, stats, _today);

        Assert.True(personality.Affinity < 0.5);
    }

    [Fact]
    public void Evolve_GrumpyDominant_DecreasesAffinityIncreasesMoodiness()
    {
        var personality = new PersonalityComponent { Affinity = 0.5, Moodiness = 0.4 };
        var mood = new MoodComponent();
        // 填充心情历史，Grumpy 占多数
        var baseTime = _today.AddHours(-12);
        for (int i = 0; i < 10; i++)
        {
            var m = i < 4 ? MoodKind.Grumpy : MoodKind.Happy;
            mood.MoodHistory.Enqueue(new MoodRecord(baseTime.AddHours(i), m, 0.5));
        }
        var stats = new StatsComponent();

        _sut.Evolve(personality, mood, stats, _today);

        Assert.True(personality.Affinity < 0.5);
        Assert.True(personality.Moodiness > 0.4);
    }

    [Fact]
    public void Evolve_ExcitedDominant_IncreasesActivity()
    {
        var personality = new PersonalityComponent { Activity = 0.5 };
        var mood = new MoodComponent();
        var baseTime = _today.AddHours(-12);
        for (int i = 0; i < 10; i++)
        {
            var m = i < 5 ? MoodKind.Excited : MoodKind.Happy;
            mood.MoodHistory.Enqueue(new MoodRecord(baseTime.AddHours(i), m, 0.5));
        }
        var stats = new StatsComponent();

        _sut.Evolve(personality, mood, stats, _today);

        Assert.True(personality.Activity > 0.5);
    }

    [Fact]
    public void Evolve_IsLocked_DoesNotChangePersonality()
    {
        var personality = new PersonalityComponent { Affinity = 0.5, IsLocked = true };
        var mood = new MoodComponent();
        var stats = new StatsComponent { TodayInteractCount = 20 };

        _sut.Evolve(personality, mood, stats, _today);

        Assert.Equal(0.5, personality.Affinity);
    }

    [Fact]
    public void Evolve_ClearsMoodHistory()
    {
        var personality = new PersonalityComponent();
        var mood = new MoodComponent();
        mood.MoodHistory.Enqueue(new MoodRecord(_today.AddHours(-1), MoodKind.Happy, 0.5));
        var stats = new StatsComponent();

        _sut.Evolve(personality, mood, stats, _today);

        Assert.Empty(mood.MoodHistory);
    }

    [Fact]
    public void Evolve_ResetsTodayInteractCount()
    {
        var personality = new PersonalityComponent();
        var mood = new MoodComponent();
        var stats = new StatsComponent { TodayInteractCount = 15 };

        _sut.Evolve(personality, mood, stats, _today);

        Assert.Equal(0, stats.TodayInteractCount);
    }
}
