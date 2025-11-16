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
}