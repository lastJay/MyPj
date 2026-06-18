using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using System.Windows.Threading;
using DesktopPet.Core.Components;
using DesktopPet.Core.Services.Interfaces;
using DesktopPet.Rendering;
using DesktopPet.Rendering.Models;

namespace DesktopPet.ViewModels;

/// <summary>
/// 宠物 ViewModel。协调服务层与 UI 绑定，驱动主循环。
/// </summary>
public class PetViewModel : INotifyPropertyChanged
{
    private readonly IMoodService _moodService;
    private readonly IBehaviorService _behaviorService;
    private readonly IInteractionService _interactionService;
    private readonly IEvolutionService _evolutionService;
    private readonly IRenderEngine _renderEngine;
    private readonly DispatcherTimer _tickTimer;
    private DateTime _lastEvolutionDate;

    // Components
    public PersonalityComponent Personality { get; } = new();
    public MoodComponent Mood { get; } = new();
    public StatsComponent Stats { get; } = new();
    public BehaviorComponent Behavior { get; } = new();
    public RenderComponent Render { get; } = new();

    // 渲染输出
    private ImageSource? _currentFrame;
    public ImageSource? CurrentFrame
    {
        get => _currentFrame;
        set { _currentFrame = value; OnPropertyChanged(); }
    }

    public PetViewModel(
        IMoodService moodService,
        IBehaviorService behaviorService,
        IInteractionService interactionService,
        IEvolutionService evolutionService,
        IRenderEngine renderEngine)
    {
        _moodService = moodService;
        _behaviorService = behaviorService;
        _interactionService = interactionService;
        _evolutionService = evolutionService;
        _renderEngine = renderEngine;
        _lastEvolutionDate = DateTime.UtcNow.Date;

        _tickTimer = new DispatcherTimer(DispatcherPriority.Normal)
        {
            Interval = TimeSpan.FromMilliseconds(1500)
        };
        _tickTimer.Tick += OnTick;
    }

    /// <summary>启动宠物主循环</summary>
    public void Start()
    {
        // 检查演化
        CheckEvolution();

        _tickTimer.Start();
    }

    /// <summary>停止宠物主循环</summary>
    public void Stop()
    {
        _tickTimer.Stop();
    }

    private void OnTick(object? sender, EventArgs e)
    {
        var now = DateTime.UtcNow;

        // 1. 降低精力
        Stats.Energy = Math.Clamp(Stats.Energy - 0.01, 0.0, 1.0);

        // 2. 计算心情
        _moodService.Calculate(Personality, Stats, Mood, now);

        // 3. 评估行为
        _behaviorService.Evaluate(Mood, Personality, Behavior, Render, now);

        // 4. 渲染帧
        var frame = _renderEngine.RenderFrame(
            Behavior.Current, Mood.CurrentMood, Mood.MoodStrength, Render.AnimationProgress);
        CurrentFrame = frame.Bitmap;
        Render.X = frame.Position.X;
        Render.Y = frame.Position.Y;

        // 更新动画进度
        Render.AnimationProgress = (Render.AnimationProgress + 0.1) % 1.0;

        // 5. 检查跨天演化
        CheckEvolution();
    }

    /// <summary>处理鼠标点击（从 UI 事件调用）</summary>
    public bool HandleClick(DateTime clickTime)
    {
        var accepted = _interactionService.HandleClick(Stats, Behavior, Personality, clickTime);
        if (accepted)
        {
            // 触发互动后的心情重算
            _moodService.Calculate(Personality, Stats, Mood, clickTime, triggeredByInteraction: true);
        }
        return accepted;
    }

    private void CheckEvolution()
    {
        var today = DateTime.UtcNow.Date;
        if (today > _lastEvolutionDate)
        {
            _evolutionService.Evolve(Personality, Mood, Stats, today);
            _lastEvolutionDate = today;
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
