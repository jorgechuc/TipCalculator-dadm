using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using TipCalculator.Gui.Models;
using TipCalculator.Gui.Views;

namespace TipCalculator.Gui.ViewModels
{
    public partial class SeparatedAccountsViewModel : 
		ObservableObject
    {
        public ObservableCollection<CuentaConsumoSeparada> 
			Cuentas { get; }

		public SeparatedAccountsViewModel()
		{
			Cuentas = new ObservableCollection<CuentaConsumoSeparada>();
			CargarDatos();
		}

		private void CargarDatos()
		{
			Cuentas.Add(
				new CuentaConsumoSeparada(
					"Persona 1",
					1560m, 
					10
				)
			);
			Cuentas.Add(
				new CuentaConsumoSeparada(
					"Persona 2",
					575,
					10
				)
			);
			Cuentas.Add(
				new CuentaConsumoSeparada(
					"Persona 3",
					680,
					10
				)
			);
		}

		[RelayCommand]
		public void AddSeparatedAccount()
		{
			Shell.Current.Navigation.PushAsync(
				new SingleAccountPage()
				);
		}
	}
}
