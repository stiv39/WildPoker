using WildPoker.ViewModels;

namespace WildPoker.Views;

public partial class GamePage : ContentPage
{
	public GamePage(GamePageViewModel viewModel)
	{
		InitializeComponent();

        BindingContext = viewModel;

        viewModel.InitializeGame("Player");
	}
}