using TipCalculator.Gui.ViewModels;

namespace TipCalculator.Gui.Views;

public partial class SingleAccountPage : ContentPage
{
	public SingleAccountPage()
	{
		InitializeComponent();
		BindingContext = new SingleAccountViewModel();
	}
}