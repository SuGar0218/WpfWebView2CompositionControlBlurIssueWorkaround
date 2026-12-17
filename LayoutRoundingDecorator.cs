using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WebView2CompositionControlBlurIssueWorkaround;

public class LayoutRoundingDecorator : Decorator
{
    protected override Size MeasureOverride(Size constraint)
    {
        if (Child is null)
            return new Size(0, 0);

        Child.Measure(constraint);
        return Child.DesiredSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        if (Child is null)
            return finalSize;

        Child.Measure(finalSize);
        Rect originalRect = new(0, 0, finalSize.Width, finalSize.Height);
        Rect snappedRect = Fix(originalRect);
        Child.Arrange(snappedRect);
        return snappedRect.Size;
    }

    private Rect Fix(Rect rect)
    {
        if (rect.IsEmpty ||
            double.IsNaN(rect.X) || double.IsNaN(rect.Y) ||
            double.IsNaN(rect.Width) || double.IsNaN(rect.Height) ||
            double.IsInfinity(rect.X) || double.IsInfinity(rect.Y) ||
            double.IsInfinity(rect.Width) || double.IsInfinity(rect.Height))
            return rect;

        PresentationSource source = PresentationSource.FromVisual(this);
        Visual? root = source?.RootVisual;
        if (source is null || source.CompositionTarget is null || root is null)
            return rect;

        GeneralTransform localToRoot = TransformToAncestor(root);
        GeneralTransform rootToLocal = root.TransformToDescendant(this);
        if (localToRoot is null || rootToLocal is null)
            return rect;

        Matrix toDevice = source.CompositionTarget.TransformToDevice;
        Matrix fromDevice = source.CompositionTarget.TransformFromDevice;
        Point topLeftLocal = rect.TopLeft;
        Point topLeftRoot = localToRoot.Transform(topLeftLocal);
        Point topLeftDevice = toDevice.Transform(topLeftRoot);
        int snappedLeft = (int)(topLeftDevice.X + 0.5);
        int snappedTop = (int)(topLeftDevice.Y + 0.5);
        int snappedWidth = (int)(rect.Width * toDevice.M11 + 0.5);
        int snappedHeight = (int)(rect.Height * toDevice.M22 + 0.5);
        Point snappedTopLeftDevice = new(snappedLeft, snappedTop);
        Point snappedTopLeftRoot = fromDevice.Transform(snappedTopLeftDevice);
        Point snappedTopLeftLocal = rootToLocal.Transform(snappedTopLeftRoot);
        return new Rect(snappedTopLeftLocal, new Size(snappedWidth * fromDevice.M11, snappedHeight * fromDevice.M22));
    }
}
