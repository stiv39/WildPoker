using System.Diagnostics;
using Font = Microsoft.Maui.Graphics.Font;

namespace WildPoker.Views;

// Short message drawn above everything in the window, so it stays visible while pages change.
// It slides in at the top right, waits and slides back out. Clicks go through it.
public class ToastOverlay : WindowOverlay, IWindowOverlayElement
{
    private const double SlideInMs = 600;
    private const double SlideOutMs = 400;
    private const int FrameMs = 16;

    private const float ToastWidth = 260;
    private const float ToastHeight = 44;
    private const float ToastMargin = 16;
    private const float MinWindowWidth = 100;

    private static readonly Color BackgroundColor = Color.FromArgb("#2F8A34");
    private static readonly Color BorderColor = Color.FromArgb("#F2D9A0");
    private static readonly Color FlagColor = Color.FromArgb("#F4C542");

    private readonly string _text;
    private readonly double _durationMs;
    private readonly Stopwatch _time = new();
    private readonly IDispatcherTimer _timer;

    public ToastOverlay(Window window, string text, TimeSpan duration) : base(window)
    {
        _text = text;
        _durationMs = duration.TotalMilliseconds;
        _timer = window.Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromMilliseconds(FrameMs);
        _timer.Tick += (_, _) => ShowNextFrame();

        AddWindowElement(this);
    }

    public void Show()
    {
        Window.AddOverlay(this);
        _time.Restart();
        _timer.Start();
    }

    public void Close()
    {
        _timer.Stop();
        Window.RemoveOverlay(this);
    }

    private void ShowNextFrame()
    {
        if (_time.Elapsed.TotalMilliseconds >= _durationMs)
        {
            Close();
            return;
        }

        Invalidate();
    }

    public bool Contains(Point point) => false;

    public void Draw(ICanvas canvas, RectF windowArea)
    {
        // The first frame can come before the layer gets its size, and drawing text without any room crashes the app.
        if (windowArea.Width < MinWindowWidth || windowArea.Height < ToastHeight)
        {
            return;
        }

        double time = _time.Elapsed.TotalMilliseconds;
        double timeLeft = _durationMs - time;

        // 0 is outside the window on the right, 1 is in place.
        double position = time < SlideInMs
            ? Easing.SpringOut.Ease(time / SlideInMs)
            : timeLeft < SlideOutMs ? 1 - Easing.CubicIn.Ease(1 - Math.Max(0, timeLeft) / SlideOutMs) : 1;

        float width = Math.Min(ToastWidth, windowArea.Width - 2 * ToastMargin);
        float x = (float)(windowArea.Right - (width + ToastMargin) * position);
        float y = GetPageTop(windowArea) + ToastMargin;
        var toast = new RectF(x, y, width, ToastHeight);

        canvas.SaveState();
        canvas.SetShadow(new SizeF(0, 3), 6, Colors.Black.WithAlpha(0.5f));
        canvas.FillColor = BackgroundColor;
        canvas.FillRoundedRectangle(toast, 10);
        canvas.RestoreState();

        canvas.StrokeColor = BorderColor;
        canvas.StrokeSize = 3;
        canvas.DrawRoundedRectangle(toast, 10);

        DrawFlag(canvas, toast.X + 20, toast.Y + 11, time);

        canvas.Font = Font.DefaultBold;
        canvas.FontSize = 17;
        canvas.FontColor = Colors.White;
        canvas.DrawString(_text, toast.X + 54, toast.Y, toast.Width - 64, toast.Height, HorizontalAlignment.Center, VerticalAlignment.Center);
    }

    // Below the title bar, so the toast does not cover the buttons that close or minimize the window.
    private static float GetPageTop(RectF windowArea)
    {
        double pageHeight = Shell.Current?.CurrentPage?.Height ?? 0;

        return pageHeight > 0 ? (float)Math.Max(0, windowArea.Height - pageHeight) : 0;
    }

    private static void DrawFlag(ICanvas canvas, float x, float y, double time)
    {
        const float flagWidth = 22;
        const float flagHeight = 13;
        const int steps = 8;

        float Wave(int step) => (float)Math.Sin(time / 150 - step * 0.8) * 2.5f * step / steps;

        var flag = new PathF(x, y);

        for (int i = 1; i <= steps; i++)
        {
            flag.LineTo(x + flagWidth * i / steps, y + Wave(i));
        }

        for (int i = steps; i >= 0; i--)
        {
            flag.LineTo(x + flagWidth * i / steps, y + flagHeight + Wave(i));
        }

        flag.Close();
        canvas.FillColor = FlagColor;
        canvas.FillPath(flag);

        canvas.StrokeColor = BorderColor;
        canvas.StrokeSize = 3;
        canvas.DrawLine(x, y - 2, x, y + 22);
    }
}
