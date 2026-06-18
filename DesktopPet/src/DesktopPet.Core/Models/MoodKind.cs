namespace DesktopPet.Core.Models;

/// <summary>
/// 宠物心情类型。每种心情影响行为选择和动画表现。
/// </summary>
public enum MoodKind
{
    /// <summary>开心：默认状态，活跃好动</summary>
    Happy = 0,
    /// <summary>无聊：缺乏互动，行为平淡</summary>
    Bored = 1,
    /// <summary>疲惫：精力低，倾向休息</summary>
    Tired = 2,
    /// <summary>兴奋：刚互动完或精力充沛</summary>
    Excited = 3,
    /// <summary>暴躁：多次被骚扰或精力低时被互动</summary>
    Grumpy = 4,
    /// <summary>平静：温和状态，不悲不喜</summary>
    Calm = 5
}
