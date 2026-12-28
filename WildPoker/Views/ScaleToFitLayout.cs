namespace WildPoker.Views;

// Gives its child the whole window. If the window is smaller than the minimum size, the child keeps
// the minimum size and is scaled down as a whole, so nothing overlaps or gets cut off.
public class ScaleToFitLayout : AbsoluteLayout
{
    public double MinContentWidth { get; set; }
    public double MinContentHeight { get; set; }

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);

        if (width <= 0 || height <= 0 || Children.FirstOrDefault() is not View content)
        {
            return;
        }

        double scale = Math.Min(1, Math.Min(width / MinContentWidth, height / MinContentHeight));

        content.AnchorX = 0;
        content.AnchorY = 0;
        content.Scale = scale;
        SetLayoutBounds((BindableObject)content, new Rect(0, 0, width / scale, height / scale));
    }
}
