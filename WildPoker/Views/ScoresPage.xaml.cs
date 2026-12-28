using WildPoker.ViewModels;

namespace WildPoker.Views;

public partial class ScoresPage : ContentPage
{
    public ScoresPage(ScoresPageViewModel vm)
    {
        InitializeComponent();

        BindingContext = vm;
    }
}
