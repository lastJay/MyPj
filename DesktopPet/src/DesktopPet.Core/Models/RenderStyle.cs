namespace DesktopPet.Core.Models;

/// <summary>
/// 视觉风格类型。宠物可根据个性和心情自行切换。
/// </summary>
public enum RenderStyle
{
    /// <summary>像素风：经典精灵图逐帧切换</summary>
    Pixel = 0,
    /// <summary>2D动漫风：分层骨骼动画</summary>
    Anime2D = 1,
    /// <summary>简约矢量风：WPF DrawingContext 实时绘制</summary>
    Vector = 2
}
