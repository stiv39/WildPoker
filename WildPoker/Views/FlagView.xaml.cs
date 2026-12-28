namespace WildPoker.Views;

public partial class FlagView : ContentView
{
    public static readonly BindableProperty IsTextVisibleProperty = BindableProperty.Create(
        nameof(IsTextVisible),
        typeof(bool),
        typeof(FlagView),
        true,
        propertyChanged: (view, _, isVisible) => ((FlagView)view).TextPanel.IsVisible = (bool)isVisible);

    // Turn off for small flags, where the text would be too small to read.
    public bool IsTextVisible
    {
        get => (bool)GetValue(IsTextVisibleProperty);
        set => SetValue(IsTextVisibleProperty, value);
    }

    public FlagView()
    {
        InitializeComponent();
    }
}
