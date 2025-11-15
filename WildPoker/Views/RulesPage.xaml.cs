using WildPoker.ViewModels;

namespace WildPoker.Views;

public partial class RulesPage : ContentPage
{
	public RulesPage(RulesPageViewModel vm)
	{
		InitializeComponent();

		BindingContext = vm;
	}
}