using System.Windows;
using System.Windows.Media;

namespace DesktopPet.Controls;

/// <summary>
/// 宠物渲染画布。接收渲染帧并绘制到屏幕。
/// </summary>
public class PetCanvas : FrameworkElement
{
    /// <summary>当前要绘制的位图</summary>
    public static readonly DependencyProperty RenderBitmapProperty =
        DependencyProperty.Register(nameof(RenderBitmap), typeof(ImageSource), typeof(PetCanvas),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    public ImageSource? RenderBitmap
    {
        get => (ImageSource?)GetValue(RenderBitmapProperty);
        set => SetValue(RenderBitmapProperty, value);
    }

    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);
        if (RenderBitmap != null)
        {
            dc.DrawImage(RenderBitmap, new Rect(RenderSize));
        }
    }
}
