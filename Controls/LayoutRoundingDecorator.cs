using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WebView2CompositionControlBlurIssueWorkaround.Controls;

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
        Rect originalRect = new Rect(0, 0, finalSize.Width, finalSize.Height);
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
        Point bottomRightLocal = rect.BottomRight;
        Point topLeftRoot = localToRoot.Transform(topLeftLocal);
        Point bottomRightRoot = localToRoot.Transform(bottomRightLocal);
        Point topLeftDevice = toDevice.Transform(topLeftRoot);
        Point bottomRightDevice = toDevice.Transform(bottomRightRoot);
        double snappedLeft = Math.Round(topLeftDevice.X * 2.0, MidpointRounding.AwayFromZero) / 2.0;
        double snappedTop = Math.Round(topLeftDevice.Y * 2.0, MidpointRounding.AwayFromZero) / 2.0;
        double snappedRight = Math.Round(bottomRightDevice.X * 2.0, MidpointRounding.AwayFromZero) / 2.0;
        double snappedBottom = Math.Round(bottomRightDevice.Y * 2.0, MidpointRounding.AwayFromZero) / 2.0;
        Point snappedTopLeftDevice = new Point(snappedLeft, snappedTop);
        Point snappedBottomRightDevice = new Point(snappedRight, snappedBottom);
        Point snappedTopLeftRoot = fromDevice.Transform(snappedTopLeftDevice);
        Point snappedBottomRightRoot = fromDevice.Transform(snappedBottomRightDevice);
        Point snappedTopLeftLocal = rootToLocal.Transform(snappedTopLeftRoot);
        Point snappedBottomRightLocal = rootToLocal.Transform(snappedBottomRightRoot);
        double snappedWidth = Math.Max(0, snappedBottomRightLocal.X - snappedTopLeftLocal.X);
        double snappedHeight = Math.Max(0, snappedBottomRightLocal.Y - snappedTopLeftLocal.Y);
        return new Rect(snappedTopLeftLocal, new Size(snappedWidth, snappedHeight));
    }
}
