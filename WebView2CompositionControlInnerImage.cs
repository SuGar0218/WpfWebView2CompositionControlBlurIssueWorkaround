using Microsoft.Web.WebView2.Wpf;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WebView2CompositionControlBlurIssueWorkaround;

public class WebView2CompositionControlInnerImage
{
    public static Stretch GetStretch(WebView2CompositionControl target) => (Stretch)target.GetValue(StretchProperty);
    public static void SetStretch(WebView2CompositionControl target, Stretch value) => target.SetValue(StretchProperty, value);

    public static readonly DependencyProperty StretchProperty = DependencyProperty.RegisterAttached(
        "Stretch",
        typeof(Stretch),
        typeof(WebView2CompositionControlInnerImage),
        new PropertyMetadata(default(Stretch), OnStretchChanged)
    );
    
    private static void OnStretchChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        WebView2CompositionControl target = (WebView2CompositionControl)d;
        Stretch stretch = (Stretch)e.NewValue;
        if (target.IsLoaded)
        {
            SetInnerImageStretch(target, stretch);
        }
        else
        {
            target.Loaded += SetInnerImageStretchOnLoaded;
        }
    }

    private static void SetInnerImageStretchOnLoaded(object sender, RoutedEventArgs e)
    {
        WebView2CompositionControl webView2CompositionControl = (WebView2CompositionControl)sender;
        webView2CompositionControl.Loaded -= SetInnerImageStretchOnLoaded;
        SetInnerImageStretch(webView2CompositionControl, GetStretch(webView2CompositionControl));
    }

    private static void SetInnerImageStretch(WebView2CompositionControl target, Stretch stretch)
    {
        Image? image = FindInnerImage(target);
        if (image is not null)
        {
            image.Stretch = stretch;
        }
    }

    private static Image? FindInnerImage(DependencyObject root)
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            DependencyObject child = VisualTreeHelper.GetChild(root, i);
            Image? image = child as Image ?? FindInnerImage(child);
            if (image is not null)
                return image;
        }
        return null;
    }
}
