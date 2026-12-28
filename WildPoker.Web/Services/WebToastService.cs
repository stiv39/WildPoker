using WildPoker.Services;

namespace WildPoker.Web.Services;

public class WebToastService : IToastService
{
    private static readonly TimeSpan Duration = TimeSpan.FromSeconds(3);

    public string? Text { get; private set; }

    // Different for every message, so its animation starts again.
    public int Id { get; private set; }

    public event Action? Changed;

    public async void Show(string text)
    {
        int id = ++Id;
        Text = text;
        Changed?.Invoke();

        await Task.Delay(Duration);

        // A new message replaced this one in the meantime.
        if (id != Id)
        {
            return;
        }

        Text = null;
        Changed?.Invoke();
    }
}
