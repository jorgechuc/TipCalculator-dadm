using System.ComponentModel;

namespace TipCalculator.Gui.Models
{
    public class CuentaConsumo : INotifyPropertyChanged
	{
        private decimal _importeDelConsumo;
        private decimal _numeroDePersonas;
        private decimal _porcentajeDePropina;
		private decimal _importePropina;
		private decimal _propinaPorPersona;
		private decimal _importeTotal;
		private decimal _importeTotalPorPersona;

		public event PropertyChangedEventHandler? PropertyChanged;

		public decimal ImporteDelConsumo
		{
			get => _importeDelConsumo;
			set
			{
				if (_importeDelConsumo != value)
				{
					_importeDelConsumo = value;
					OnPropertyChanged(nameof(ImporteDelConsumo));
				}
			}
		}

		public decimal NumeroDePersonas
		{
			get => _numeroDePersonas;
			set
			{
				if (_numeroDePersonas != value)
				{
					_numeroDePersonas = value;
					OnPropertyChanged(nameof(NumeroDePersonas));
				}
			}
		}

		public decimal PorcentajeDePropina
		{
			get => _porcentajeDePropina;
			set
			{
				if (_porcentajeDePropina != value)
				{
					_porcentajeDePropina = value;
					OnPropertyChanged(nameof(PorcentajeDePropina));
				}
			}
		}

		public decimal ImportePropina
		{
			get => _importePropina;
			set
			{
				if (_importePropina  != value)
				{
					_importePropina = value;
					OnPropertyChanged(nameof(ImportePropina));
				}
			}
		}

		public decimal PropinaPorPersona
		{
			get => _propinaPorPersona;
			set
			{
				if (value != _propinaPorPersona)
				{
					_propinaPorPersona = value;
					OnPropertyChanged(nameof(PropinaPorPersona));
				}
			}
		}

		public decimal ImporteTotal
		{
			get => _importeTotal;
			set
			{
				if (value != _importeTotal)
				{
					_importeTotal = value;
					OnPropertyChanged(nameof(ImporteTotal));
				}
			}
		}

		public decimal ImporteTotalPorPersona
		{
			get => _importeTotalPorPersona;
			set
			{
				if (_importeTotalPorPersona != value)
				{
					_importeTotalPorPersona = value;
					OnPropertyChanged(nameof(ImporteTotalPorPersona));
				}
			}
		}

		public CuentaConsumo(
			decimal importeDelConsumo,
			decimal porcentajeDePropina,
			decimal numeroDePersonas = 1)
		{
			ImporteDelConsumo = importeDelConsumo;
			NumeroDePersonas = numeroDePersonas;
			PorcentajeDePropina = porcentajeDePropina;
		}

		public void Calcular()
		{
			ImportePropina = 
				ImporteDelConsumo * PorcentajeDePropina / 100.0m;
			PropinaPorPersona = 
				ImportePropina / NumeroDePersonas;
			ImporteTotal =
				ImporteDelConsumo + ImportePropina;
			ImporteTotalPorPersona =
				ImporteTotal / NumeroDePersonas;
		}

		public void Limpiar()
		{
			ImporteDelConsumo = 0;
			NumeroDePersonas = 1;
			PorcentajeDePropina = 0;

			ImportePropina = 0;
			PropinaPorPersona = 0;
			ImporteTotal = 0;
			ImporteTotalPorPersona = 0;
		}

		private void OnPropertyChanged(string propertyName)
		{
			PropertyChanged?.Invoke(
				this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
