using WildPoker.Models;
using WildPoker.Models.Enums;
using WildPoker.ViewModels;

namespace WildPoker;

public partial class MainPage : ContentPage
{
    public MainPageViewModel _viemModel;

    public MainPage()
    {
        InitializeComponent();

        _viemModel = new MainPageViewModel();
        BindingContext = _viemModel;

        _viemModel.InitializeGame("Player 1");
    }
}
