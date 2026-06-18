using DesktopPet.Core.Components;
using DesktopPet.Core.Models;
using DesktopPet.Core.Services;
using DesktopPet.Core.Services.Interfaces;

namespace DesktopPet.Tests.Services;

public class MoodServiceTests
{
    private readonly IMoodService _sut = new MoodService();
    private readonly DateTime _now = new(2025, 6, 18, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Calculate_EnergyBelow0_2_ReturnsTired()
    {
        var personality = new PersonalityComponent();
        var stats = new StatsComponent { Energy = 0.15 };
        var mood = new MoodComponent();

        var result = _sut.Calculate(personality, stats, mood, _now);

        Assert.Equal(MoodKind.Tired, result.mood);
    }

    [Fact]
    public void Calculate_LastInteractionOver4HoursAndEnergyAbove0_5_ReturnsBored()
    {
        var personality = new PersonalityComponent { Moodiness = 0.2 };
        var stats = new StatsComponent
        {
            Energy = 0.6,
            LastInteractionAt = _now.AddHours(-5)
        };
        var mood = new MoodComponent();

        var result = _sut.Calculate(personality, stats, mood, _now);

        Assert.Equal(MoodKind.Bored, result.mood);
    }

    [Fact]
    public void Calculate_RecentInteractionAndHighEnergy_ReturnsExcited()
    {
        var personality = new PersonalityComponent();
        var stats = new StatsComponent
        {
            Energy = 0.7,
            LastInteractionAt = _now.AddMinutes(-2)
        };
        var mood = new MoodComponent();

        var result = _sut.Calculate(personality, stats, mood, _now);

        Assert.Equal(MoodKind.Excited, result.mood);
    }

    [Fact]
    public void Calculate_DefaultCondition_ReturnsHappy()
    {
        var personality = new PersonalityComponent { Moodiness = 0.2 };
        var stats = new StatsComponent { Energy = 0.5 };
        var mood = new MoodComponent();

        var result = _sut.Calculate(personality, stats, mood, _now);

        Assert.Equal(MoodKind.Happy, result.mood);
    }

    [Fact]
    public void Calculate_StrengthWithinRange()
    {
        var personality = new PersonalityComponent { Moodiness = 0.8 };
        var stats = new StatsComponent { Energy = 0.5 };
        var mood = new MoodComponent();

        var result = _sut.Calculate(personality, stats, mood, _now);

        Assert.InRange(result.strength, 0.0, 1.0);
    }

    [Fact]
    public void Calculate_RecordsMoodHistory()
    {
        var personality = new PersonalityComponent();
        var stats = new StatsComponent { Energy = 0.15 };
        var mood = new MoodComponent();

        _sut.Calculate(personality, stats, mood, _now);

        Assert.Contains(mood.MoodHistory, r => r.Mood == MoodKind.Tired && r.Timestamp == _now);
    }

    [Fact]
    public void Calculate_TriggeredByInteraction_ReturnsExcitedWhenEnergyHigh()
    {
        var personality = new PersonalityComponent();
        var stats = new StatsComponent { Energy = 0.9 };
        var mood = new MoodComponent();

        var result = _sut.Calculate(personality, stats, mood, _now, triggeredByInteraction: true);

        Assert.Equal(MoodKind.Excited, result.mood);
    }
}
