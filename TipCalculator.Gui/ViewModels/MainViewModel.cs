using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TipCalculator.Gui.Models;

namespace TipCalculator.Gui.ViewModels
{
	public partial class MainViewModel : ObservableObject
	{
		[ObservableProperty]
		private string _importeDelConsumo = string.Empty;
		[ObservableProperty]
		private string _numeroDePersonas = "1";
		[ObservableProperty]
		private string _porcentajeDePropina = "10";
		[ObservableProperty]
		private string _importePropina = string.Empty;
		[ObservableProperty]
		private string _propinaPorPersona = string.Empty;
		[ObservableProperty]
		private string _importeTotal = string.Empty;
		[ObservableProperty]
		private string _importeTotalPorPersona = string.Empty;

		private CuentaConsumo _cuenta;

		public MainViewModel()
		{
			_cuenta = new CuentaConsumo(0, 0);
		}

		[RelayCommand]
		private void Calcular()
		{
			_cuenta.ImporteDelConsumo = Convert.ToDecimal(ImporteDelConsumo);
			_cuenta.NumeroDePersonas = Convert.ToDecimal(NumeroDePersonas);
			_cuenta.PorcentajeDePropina = 
				Convert.ToDecimal(PorcentajeDePropina);
			ImportePropina = _cuenta.ImportePropina.ToString("C2");
			PropinaPorPersona = _cuenta.PropinaPorPersona.ToString("C2");
			ImporteTotal = _cuenta.ImporteTotal.ToString("C2");
			ImporteTotalPorPersona = 
				_cuenta.ImporteTotalPorPersona.ToString("C2");
		}

		[RelayCommand]
		private void Limpiar()
		{
			ImporteDelConsumo = string.Empty;
			NumeroDePersonas = "1";
			PorcentajeDePropina = "10";
			ImportePropina = string.Empty;
			PropinaPorPersona = string.Empty;
			ImporteTotal = string.Empty;
			ImporteTotalPorPersona = string.Empty;
		}

		[RelayCommand]
		private void SetPropina(string porcentaje)
		{
			PorcentajeDePropina = porcentaje;
		} 
	}
}
