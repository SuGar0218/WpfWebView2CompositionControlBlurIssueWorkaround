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
        }
    }
}
