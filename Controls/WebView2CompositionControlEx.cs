using Microsoft.Web.WebView2.Wpf;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WebView2CompositionControlBlurIssueWorkaround.Controls;

internal class WebView2CompositionControlEx : WebView2CompositionControl
{
    public Stretch InnerImageStretch
    {
        get => (Stretch)GetValue(InnerImageStretchProperty);
        set => SetValue(InnerImageStretchProperty, value);
    }

    public static readonly DependencyProperty InnerImageStretchProperty = DependencyProperty.Register(
        nameof(InnerImageStretch),
        typeof(Stretch),
        typeof(WebView2CompositionControlEx),
        new FrameworkPropertyMetadata(
            default(Stretch),
            (d, e) => ((WebView2CompositionControlEx)d).OnStretchChanged(e))
    );

    private void OnStretchChanged(DependencyPropertyChangedEventArgs e)
    {
        if (PART_image is not null)
        {
            PART_image.Stretch = (Stretch)e.NewValue;
        }
    }

    private Image? PART_image;

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        PART_image = GetTemplateChild(nameof(PART_image)) as Image;
        if (PART_image is not null)
        {
            PART_image.Stretch = InnerImageStretch;
            SizeChanged += OnSizeChanged;
        }
    }

    /// <summary>
    /// Fit the size of PART_image to captured images from underlying browser processes.
    /// </summary>
    /// <remarks>
    /// WebView2CompositionControl sets its image source like this:
    /// <code>
    /// _d3dImage.UpdateSize((int)(base.ActualWidth * _dpiScale), (int)(base.ActualHeight * _dpiScale));
    /// </code>
    /// which rounds numbers like 99.999...8 to 99 instead of 100.
    /// There is also a ScaleTransform with the scale of 1/dpiScale set to RenderTransform of PART_image.
    /// </remarks>
    private void OnSizeChanged(object sender, SizeChangedEventArgs e)
    {
        double dpiScale = VisualTreeHelper.GetDpi(this).DpiScaleX;
        PART_image!.Width = (int)(e.NewSize.Width * dpiScale) + 0.5;
        PART_image!.Height = (int)(e.NewSize.Height * dpiScale) + 0.5;
    }
}
