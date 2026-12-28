using WildPoker.Views;

namespace WildPoker.Services;

public interface IToastService
{
    void Show(string text);
}

public class ToastService : IToastService
{
    private static readonly TimeSpan Duration = TimeSpan.FromSeconds(3);

    private ToastOverlay? _toast;

    public void Show(string text)
    {
        if (Application.Current?.Windows.FirstOrDefault() is not { } window)
        {
            return;
        }

        // A new message replaces the one that is still visible.
        _toast?.Close();
        _toast = new ToastOverlay(window, text, Duration);
        _toast.Show();

        // The toast is only drawn, so screen readers have to be told about it.
        SemanticScreenReader.Announce(text);
    }
}
