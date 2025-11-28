using TipCalculator.Gui.ViewModels;

namespace TipCalculator.Gui.Views;

public partial class SeparatedAccountsPage : ContentPage
{
	public SeparatedAccountsPage()
	{
		InitializeComponent();
		BindingContext = new SeparatedAccountsViewModel();
	}
}