namespace TipCalculator.Gui.Models
{
    public class CuentaConsumoSeparada :
        CuentaConsumo
    {
        public string Nombre { get; set; }

        public CuentaConsumoSeparada(
            string nombre,
            decimal importeDelConsumo,
            decimal porcentajeDePropina) : 
            base(importeDelConsumo, porcentajeDePropina)
        {
            Nombre = nombre;
        }
    }
}
