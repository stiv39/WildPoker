using WildPoker.ViewModels;

namespace WildPoker.Views;

public partial class ShopPage : ContentPage
{
	public ShopPage(ShopPageViewModel vm)
	{
		InitializeComponent();

		BindingContext = vm;

		vm.Initialize();
	}

	// The back button of an Android phone does not use the back arrow's command.
	protected override bool OnBackButtonPressed()
	{
		((ShopPageViewModel)BindingContext).GoBackCommand.Execute(null);
		return true;
	}
}