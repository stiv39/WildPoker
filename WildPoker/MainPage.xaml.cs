using WildPoker.ViewModels;
using WildPoker.Views;

namespace WildPoker;

public partial class MainPage : ContentPage
{
    public MainPage(MainPageViewModel vm)
    {
        InitializeComponent();

        BindingContext = vm;

    }

    private void OnExitClicked(object sender, EventArgs e)
    {
        System.Diagnostics.Process.GetCurrentProcess().Kill();
    }
}
