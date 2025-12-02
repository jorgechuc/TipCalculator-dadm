using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace TipCalculator.Gui.ViewModels
{
    public partial class SingleAccountViewModel : 
        ObservableObject
    {
        [ObservableProperty]
        private string _persona = string.Empty;
        [ObservableProperty]
        private string _importeDelConsumo = string.Empty;
        [ObservableProperty]
        private string _porcentajeDePropina = "10";

        [RelayCommand]
        public void Guardar()
        {
            Shell.Current.Navigation.PopAsync();
        }

        [RelayCommand]
        public void Cancelar()
        {
            Shell.Current.Navigation.PopAsync();
        }

        [RelayCommand]
        private void SetPropina(string porcentaje)
        {
            PorcentajeDePropina = porcentaje;
        }

    }
}
