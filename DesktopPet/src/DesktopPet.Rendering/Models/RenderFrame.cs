using System.Windows;
using System.Windows.Media;

namespace DesktopPet.Rendering.Models;

/// <summary>
/// 单帧渲染数据，包含位图和位置信息。
/// </summary>
/// <param name="Bitmap">当前帧位图</param>
/// <param name="Position">在桌面坐标系中的位置</param>
/// <param name="Size">帧尺寸</param>
public readonly record struct RenderFrame(
    ImageSource? Bitmap,
    Point Position,
    Size Size
);
