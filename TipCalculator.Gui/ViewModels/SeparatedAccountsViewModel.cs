using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TipCalculator.Gui.Models;

namespace TipCalculator.Gui.ViewModels
{
    public partial class SeparatedAccountsViewModel : ObservableObject
    {
        public ObservableCollection<CuentaConsumoSeparada> Cuentas { get; }

		public SeparatedAccountsViewModel()
		{
			Cuentas = new ObservableCollection<CuentaConsumoSeparada>();
			CargarDatos();
		}

		private void CargarDatos()
		{
			Cuentas.Add(
				new CuentaConsumoSeparada
				{
					Nombre = "Persona 1",
					Cuenta = new CuentaConsumo(
						importeDelConsumo: 1560, 
						porcentajeDePropina: 10
					)
				}
			);
			Cuentas.Add(
				new CuentaConsumoSeparada
				{
					Nombre = "Persona 2",
					Cuenta = new CuentaConsumo(
						importeDelConsumo: 575,
						porcentajeDePropina: 10
					)
				}
			);
			Cuentas.Add(
				new CuentaConsumoSeparada
				{
					Nombre = "Persona 3",
					Cuenta = new CuentaConsumo(
						importeDelConsumo: 680,
						porcentajeDePropina: 10
					)
				}
			);
		}

		public void AddSeparatedAccount()
		{

		}
	}
}
